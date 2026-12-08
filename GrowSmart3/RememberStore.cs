using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace GrowSmart3
{
    // saves the username + an encrypted password for the "Remember me" checkbox
    internal static class RememberStore
    {
        private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("GrowSmart3.remember");

        private static string FilePath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GrowSmart3", "remember.dat");

        private sealed record Data(string User, string Pass);

        public static void Save(string user, string password)
        {
            try
            {
                byte[] enc = ProtectedData.Protect(Encoding.UTF8.GetBytes(password),
                                                   Entropy, DataProtectionScope.CurrentUser);
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
                File.WriteAllText(FilePath,
                    JsonSerializer.Serialize(new Data(user, Convert.ToBase64String(enc))));
            }
            catch { }   // not being able to remember should never block a login
        }

        public static (string User, string Pass)? Load()
        {
            try
            {
                if (!File.Exists(FilePath)) return null;
                var d = JsonSerializer.Deserialize<Data>(File.ReadAllText(FilePath));
                if (d == null) return null;
                byte[] raw = ProtectedData.Unprotect(Convert.FromBase64String(d.Pass),
                                                     Entropy, DataProtectionScope.CurrentUser);
                return (d.User, Encoding.UTF8.GetString(raw));
            }
            catch { return null; }
        }

        public static void Clear()
        {
            try { if (File.Exists(FilePath)) File.Delete(FilePath); } catch { }
        }
    }
}