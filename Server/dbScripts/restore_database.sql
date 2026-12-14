SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF DB_ID(N'sushi_go_backup') IS NULL
    THROW 50000, N'sushi_go_backup does not exist. Run backup_and_drop_database.sql first.', 1;
GO

USE sushi_go_db;
GO

SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO

SET XACT_ABORT ON;
GO

BEGIN TRY
    IF EXISTS (SELECT 1 FROM Account)
        THROW 50002, N'sushi_go_db is not empty. Drop it, run create_tables.sql, then run this script again.', 1;

    IF EXISTS (SELECT 1 FROM sushi_go_backup.dbo.Room) OR EXISTS (SELECT 1 FROM sushi_go_backup.dbo.Player)
        THROW 50003, N'sushi_go_backup has match records. This script does not restore Room and Player.', 1;

    BEGIN TRANSACTION;

    DECLARE @verified_source NVARCHAR(20) =
        CASE
            WHEN COL_LENGTH(N'sushi_go_backup.dbo.Account', N'is_verified') IS NULL THEN N'1'
            ELSE N'is_verified'
        END;

    DECLARE @insert_accounts NVARCHAR(MAX) =
        N'SET IDENTITY_INSERT Account ON; '
        + N'INSERT INTO Account (id, email, password_hash, is_deactivated, is_verified, created_at, last_login_at) '
        + N'SELECT id, email, password_hash, is_deactivated, ' + @verified_source + N', created_at, last_login_at '
        + N'FROM sushi_go_backup.dbo.Account; '
        + N'SET IDENTITY_INSERT Account OFF;';

    EXEC sp_executesql @insert_accounts;

    DECLARE @avatar_source NVARCHAR(20) =
        CASE
            WHEN COL_LENGTH(N'sushi_go_backup.dbo.Profile', N'avatar_id') IS NULL THEN N'1'
            ELSE N'avatar_id'
        END;

    DECLARE @insert_profiles NVARCHAR(MAX) =
        N'SET IDENTITY_INSERT Profile ON; '
        + N'INSERT INTO Profile (id, account_id, username, fav_color, avatar_id, created_at) '
        + N'SELECT id, account_id, username, fav_color, ' + @avatar_source + N', created_at '
        + N'FROM sushi_go_backup.dbo.Profile; '
        + N'SET IDENTITY_INSERT Profile OFF;';

    EXEC sp_executesql @insert_profiles;

    INSERT INTO ProfileStats (profile_id, games_played, games_won, total_points, highest_score)
    SELECT profile_id, games_played, games_won, total_points, highest_score
    FROM sushi_go_backup.dbo.ProfileStats;

    SET IDENTITY_INSERT Friendship ON;
    INSERT INTO Friendship (id, requester_id, receiver_id, status, requested_at, responded_at)
    SELECT id, requester_id, receiver_id, status, requested_at, responded_at
    FROM sushi_go_backup.dbo.Friendship;
    SET IDENTITY_INSERT Friendship OFF;

    SET IDENTITY_INSERT Report ON;
    INSERT INTO Report (id, reporter_id, reported_id, reason, reported_at)
    SELECT id, reporter_id, reported_id, reason, reported_at
    FROM sushi_go_backup.dbo.Report;
    SET IDENTITY_INSERT Report OFF;

    SET IDENTITY_INSERT Card ON;
    INSERT INTO Card (id, text_key, [type], base_value, default_quantity, image_key)
    SELECT id, text_key, [type], base_value, default_quantity, image_key
    FROM sushi_go_backup.dbo.Card;
    SET IDENTITY_INSERT Card OFF;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
GO

SELECT p.id AS profile_id, p.username, a.email, p.fav_color, p.avatar_id
FROM Profile p
INNER JOIN Account a ON a.id = p.account_id
ORDER BY p.username;
GO

USE master;
GO

IF (SELECT COUNT(*) FROM sushi_go_db.dbo.Account) <> (SELECT COUNT(*) FROM sushi_go_backup.dbo.Account)
    OR (SELECT COUNT(*) FROM sushi_go_db.dbo.Profile) <> (SELECT COUNT(*) FROM sushi_go_backup.dbo.Profile)
    OR (SELECT COUNT(*) FROM sushi_go_db.dbo.ProfileStats) <> (SELECT COUNT(*) FROM sushi_go_backup.dbo.ProfileStats)
    OR (SELECT COUNT(*) FROM sushi_go_db.dbo.Friendship) <> (SELECT COUNT(*) FROM sushi_go_backup.dbo.Friendship)
    OR (SELECT COUNT(*) FROM sushi_go_db.dbo.Report) <> (SELECT COUNT(*) FROM sushi_go_backup.dbo.Report)
    OR (SELECT COUNT(*) FROM sushi_go_db.dbo.Card) <> (SELECT COUNT(*) FROM sushi_go_backup.dbo.Card)
    OR (SELECT COUNT(*) FROM sushi_go_db.dbo.Room) <> (SELECT COUNT(*) FROM sushi_go_backup.dbo.Room)
    OR (SELECT COUNT(*) FROM sushi_go_db.dbo.Player) <> (SELECT COUNT(*) FROM sushi_go_backup.dbo.Player)
    THROW 50001, N'The row counts in sushi_go_db and sushi_go_backup differ. sushi_go_backup was kept.', 1;

DROP DATABASE sushi_go_backup;
GO
