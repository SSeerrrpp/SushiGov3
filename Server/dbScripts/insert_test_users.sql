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

    DECLARE @password_hash NVARCHAR(255) = N'$2b$11$AwBcpn6bZ8qBiqceVyJmZurvVkEhw.sSs1NdB6DEQVuDhlzZqq0Pu';

    DECLARE @usuarios TABLE
    (
        email       NVARCHAR(254) NOT NULL,
        username    NVARCHAR(30)  NOT NULL,
        fav_color   CHAR(7)       NOT NULL
    );

    INSERT INTO @usuarios (email, username, fav_color)
    VALUES
        (N'test1@example.com', N'test1', '#E63946'),
        (N'test2@example.com', N'test2', '#2A9D8F'),
        (N'test3@example.com', N'test3', '#F4A261'),
        (N'test4@example.com', N'test4', '#457B9D');

    INSERT INTO Account (email, password_hash, is_verified)
    SELECT u.email, @password_hash, 1
    FROM @usuarios u
    WHERE NOT EXISTS (SELECT 1 FROM Account a WHERE a.email = u.email);

    INSERT INTO Profile (account_id, username, fav_color)
    SELECT a.id, u.username, u.fav_color
    FROM @usuarios u
    INNER JOIN Account a ON a.email = u.email
    WHERE NOT EXISTS (SELECT 1 FROM Profile p WHERE p.account_id = a.id)
      AND NOT EXISTS (SELECT 1 FROM Profile p WHERE p.username = u.username);

    INSERT INTO ProfileStats (profile_id)
    SELECT p.id
    FROM @usuarios u
    INNER JOIN Account a ON a.email = u.email
    INNER JOIN Profile p ON p.account_id = a.id
    WHERE NOT EXISTS (SELECT 1 FROM ProfileStats s WHERE s.profile_id = p.id);

    COMMIT TRANSACTION;

    SELECT a.id AS account_id, a.email, p.id AS profile_id, p.username, p.fav_color
    FROM @usuarios u
    INNER JOIN Account a ON a.email = u.email
    INNER JOIN Profile p ON p.account_id = a.id
    ORDER BY p.username;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
GO
