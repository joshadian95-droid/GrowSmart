using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace GrowSmart3
{
    internal sealed record UserAccount(int UserId, string Username, string Email);

    // who is logged in right now (use Session.Current.UserId later to filter plants per user)
    internal static class Session
    {
        public static UserAccount? Current { get; set; }
    }

    internal static class AuthRepository
    {
        private const int Iterations = 210_000;

        // use the same connection string your UserPlantRepository uses
        private static string ConnStr => Db.ConnectionString;

        private static byte[] Hash(string password, byte[] salt, int iterations) =>
            Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, iterations,
                                      HashAlgorithmName.SHA256, 32);

        public static async Task<(UserAccount? User, string? Error)> RegisterAsync(
            string username, string email, string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Hash(password, salt, Iterations);

            try
            {
                await using var con = new SqlConnection(ConnStr);
                await con.OpenAsync();
                await using var cmd = new SqlCommand(@"
                    INSERT INTO Users (Username, Email, PasswordHash, PasswordSalt, Iterations)
                    OUTPUT INSERTED.UserId
                    VALUES (@u, @e, @h, @s, @i)", con);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@h", hash);
                cmd.Parameters.AddWithValue("@s", salt);
                cmd.Parameters.AddWithValue("@i", Iterations);

                int id = (int)(await cmd.ExecuteScalarAsync())!;
                return (new UserAccount(id, username, email), null);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)   // unique index violation
            {
                return (null, "That username or email is already registered.");
            }
        }

        // userOrEmail: the person can type either one
        public static async Task<UserAccount?> LoginAsync(string userOrEmail, string password)
        {
            await using var con = new SqlConnection(ConnStr);
            await con.OpenAsync();
            await using var cmd = new SqlCommand(@"
                SELECT TOP 1 UserId, Username, Email, PasswordHash, PasswordSalt, Iterations
                FROM Users WHERE Username = @x OR Email = @x", con);
            cmd.Parameters.AddWithValue("@x", userOrEmail);

            await using var r = await cmd.ExecuteReaderAsync();
            if (!await r.ReadAsync()) return null;

            byte[] stored = (byte[])r["PasswordHash"];
            byte[] salt = (byte[])r["PasswordSalt"];
            byte[] test = Hash(password, salt, (int)r["Iterations"]);

            if (!CryptographicOperations.FixedTimeEquals(stored, test)) return null;
            return new UserAccount((int)r["UserId"], (string)r["Username"], (string)r["Email"]);
        }
        public static async Task<bool> EmailExistsAsync(string email)
        {
            await using var con = new SqlConnection(ConnStr);
            await con.OpenAsync();
            await using var cmd = new SqlCommand("SELECT COUNT(1) FROM Users WHERE Email = @e", con);
            cmd.Parameters.AddWithValue("@e", email);
            return (int)(await cmd.ExecuteScalarAsync())! > 0;
        }

        // Creates a fresh salt and hash, the same way RegisterAsync does
        public static async Task ResetPasswordAsync(string email, string newPassword)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Hash(newPassword, salt, Iterations);

            await using var con = new SqlConnection(ConnStr);
            await con.OpenAsync();
            await using var cmd = new SqlCommand(@"
        UPDATE Users
        SET PasswordHash = @h, PasswordSalt = @s, Iterations = @i
        WHERE Email = @e", con);
            cmd.Parameters.AddWithValue("@h", hash);
            cmd.Parameters.AddWithValue("@s", salt);
            cmd.Parameters.AddWithValue("@i", Iterations);
            cmd.Parameters.AddWithValue("@e", email);

            if (await cmd.ExecuteNonQueryAsync() == 0)
                throw new InvalidOperationException("Account not found.");
        }
    }
}