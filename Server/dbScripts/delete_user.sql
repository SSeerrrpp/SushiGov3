SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

USE sushi_go_db;
GO

SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @username NVARCHAR(30) = N'Serpo';
    DECLARE @profile_id INT;
    DECLARE @account_id INT;

    SELECT @profile_id = p.id, @account_id = p.account_id
    FROM Profile p
    WHERE p.username = @username;

    IF @profile_id IS NULL
    BEGIN
        PRINT N'No profile found with username ' + @username + N'. Nothing was deleted.';
    END
    ELSE
    BEGIN
        DECLARE @hosted_rooms TABLE (id INT NOT NULL);

        INSERT INTO @hosted_rooms (id)
        SELECT r.id
        FROM Room r
        WHERE r.host_profile_id = @profile_id;

        DELETE FROM Player
        WHERE room_id IN (SELECT id FROM @hosted_rooms);
        PRINT N'Player rows in rooms hosted by the user: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

        DELETE FROM Room
        WHERE id IN (SELECT id FROM @hosted_rooms);
        PRINT N'Room rows hosted by the user: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

        DELETE FROM Player
        WHERE profile_id = @profile_id;
        PRINT N'Player rows of the user in other rooms: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

        DELETE FROM Friendship
        WHERE requester_id = @profile_id OR receiver_id = @profile_id;
        PRINT N'Friendship rows: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

        DELETE FROM Report
        WHERE reporter_id = @profile_id OR reported_id = @profile_id;
        PRINT N'Report rows: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

        DELETE FROM ProfileStats
        WHERE profile_id = @profile_id;
        PRINT N'ProfileStats rows: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

        DELETE FROM Profile
        WHERE id = @profile_id;
        PRINT N'Profile rows: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

        DELETE FROM VerificationCode
        WHERE account_id = @account_id;
        PRINT N'VerificationCode rows: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

        DELETE FROM Account
        WHERE id = @account_id;
        PRINT N'Account rows: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));
    END

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
GO
