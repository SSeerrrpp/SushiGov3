SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

USE master;
GO

IF DB_ID(N'sushi_go_db') IS NULL
    THROW 50000, N'sushi_go_db does not exist. Nothing was backed up or dropped.', 1;

IF DB_ID(N'sushi_go_backup') IS NOT NULL
    THROW 50001, N'sushi_go_backup already exists. Run restore_database.sql or drop sushi_go_backup.', 1;

CREATE DATABASE sushi_go_backup;
GO

BEGIN TRY
    SELECT * INTO sushi_go_backup.dbo.Account FROM sushi_go_db.dbo.Account;
    SELECT * INTO sushi_go_backup.dbo.Profile FROM sushi_go_db.dbo.Profile;
    SELECT * INTO sushi_go_backup.dbo.ProfileStats FROM sushi_go_db.dbo.ProfileStats;
    SELECT * INTO sushi_go_backup.dbo.Friendship FROM sushi_go_db.dbo.Friendship;
    SELECT * INTO sushi_go_backup.dbo.Report FROM sushi_go_db.dbo.Report;
    SELECT * INTO sushi_go_backup.dbo.Card FROM sushi_go_db.dbo.Card;
    SELECT * INTO sushi_go_backup.dbo.Room FROM sushi_go_db.dbo.Room;
    SELECT * INTO sushi_go_backup.dbo.Player FROM sushi_go_db.dbo.Player;

    ALTER DATABASE sushi_go_db SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE sushi_go_db;
END TRY
BEGIN CATCH
    THROW;
END CATCH;
GO

SELECT N'Account' AS table_name, COUNT(*) AS saved_rows FROM sushi_go_backup.dbo.Account
UNION ALL SELECT N'Profile', COUNT(*) FROM sushi_go_backup.dbo.Profile
UNION ALL SELECT N'ProfileStats', COUNT(*) FROM sushi_go_backup.dbo.ProfileStats
UNION ALL SELECT N'Friendship', COUNT(*) FROM sushi_go_backup.dbo.Friendship
UNION ALL SELECT N'Report', COUNT(*) FROM sushi_go_backup.dbo.Report
UNION ALL SELECT N'Card', COUNT(*) FROM sushi_go_backup.dbo.Card
UNION ALL SELECT N'Room', COUNT(*) FROM sushi_go_backup.dbo.Room
UNION ALL SELECT N'Player', COUNT(*) FROM sushi_go_backup.dbo.Player;
GO
