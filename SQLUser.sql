ALTER TABLE dbo.UserPlants  ADD UserId INT NULL;
ALTER TABLE dbo.HarvestLogs ADD UserId INT NULL;
ALTER TABLE dbo.Plots       ADD UserId INT NULL;
GO

DECLARE @owner INT = (SELECT UserId FROM dbo.Users WHERE Username = N'Kunrado');
IF @owner IS NULL THROW 50000, 'That username was not found in dbo.Users.', 1;

UPDATE dbo.UserPlants  SET UserId = @owner WHERE UserId IS NULL;
UPDATE dbo.HarvestLogs SET UserId = @owner WHERE UserId IS NULL;
UPDATE dbo.Plots       SET UserId = @owner WHERE UserId IS NULL;
GO

ALTER TABLE dbo.UserPlants  ALTER COLUMN UserId INT NOT NULL;
ALTER TABLE dbo.HarvestLogs ALTER COLUMN UserId INT NOT NULL;
ALTER TABLE dbo.Plots       ALTER COLUMN UserId INT NOT NULL;

ALTER TABLE dbo.UserPlants  ADD CONSTRAINT FK_UserPlants_Users   FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId);
ALTER TABLE dbo.HarvestLogs ADD CONSTRAINT FK_HarvestLogs_Users  FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId);
ALTER TABLE dbo.Plots       ADD CONSTRAINT FK_Plots_Users        FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId);

CREATE INDEX IX_UserPlants_UserId  ON dbo.UserPlants(UserId);
CREATE INDEX IX_HarvestLogs_UserId ON dbo.HarvestLogs(UserId);
GO
