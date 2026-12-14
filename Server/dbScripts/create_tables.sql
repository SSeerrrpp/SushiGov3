SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF DB_ID(N'sushi_go_db') IS NULL
BEGIN
    CREATE DATABASE sushi_go_db COLLATE Latin1_General_CI_AS;
END
GO

USE sushi_go_db;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO

CREATE TABLE Account
(
    id              INT IDENTITY(1,1)   NOT NULL,
    email           NVARCHAR(254)       NOT NULL,
    password_hash   NVARCHAR(255)       NOT NULL,
    is_deactivated  BIT                 NOT NULL CONSTRAINT DF_Account_IsDeactivated DEFAULT 0,
    is_verified     BIT                 NOT NULL CONSTRAINT DF_Account_IsVerified DEFAULT 0,
    created_at      DATETIME2           NOT NULL CONSTRAINT DF_Account_CreatedAt DEFAULT SYSUTCDATETIME(),
    last_login_at   DATETIME2           NULL,
    CONSTRAINT PK_Account PRIMARY KEY (id),
    CONSTRAINT UQ_Account_Email UNIQUE (email)
);
GO

CREATE TABLE VerificationCode
(
    id              INT IDENTITY(1,1)   NOT NULL,
    account_id      INT                 NOT NULL,
    code            CHAR(6)             NOT NULL,
    expires_at      DATETIME2           NOT NULL,
    failed_attempts INT                 NOT NULL CONSTRAINT DF_VerificationCode_FailedAttempts DEFAULT 0,
    CONSTRAINT PK_VerificationCode PRIMARY KEY (id),
    CONSTRAINT UQ_VerificationCode_Account UNIQUE (account_id),
    CONSTRAINT FK_VerificationCode_Account FOREIGN KEY (account_id) REFERENCES Account (id)
);
GO

CREATE TABLE Profile
(
    id              INT IDENTITY(1,1)   NOT NULL,
    account_id      INT                 NOT NULL,
    username        NVARCHAR(30)        NOT NULL,
    fav_color       CHAR(7)             NOT NULL,
    avatar_id       TINYINT             NOT NULL CONSTRAINT DF_Profile_AvatarId DEFAULT 1,
    created_at      DATETIME2           NOT NULL CONSTRAINT DF_Profile_CreatedAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Profile PRIMARY KEY (id),
    CONSTRAINT UQ_Profile_AccountId UNIQUE (account_id),
    CONSTRAINT UQ_Profile_Username UNIQUE (username),
    CONSTRAINT FK_Profile_Account FOREIGN KEY (account_id) REFERENCES Account (id),
    CONSTRAINT CK_Profile_FavColor CHECK (fav_color LIKE '#[0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f]'),
    CONSTRAINT CK_Profile_AvatarId CHECK (avatar_id BETWEEN 1 AND 25)
);
GO

CREATE TABLE ProfileStats
(
    profile_id      INT                 NOT NULL,
    games_played    INT                 NOT NULL CONSTRAINT DF_ProfileStats_GamesPlayed DEFAULT 0,
    games_won       INT                 NOT NULL CONSTRAINT DF_ProfileStats_GamesWon DEFAULT 0,
    total_points    INT                 NOT NULL CONSTRAINT DF_ProfileStats_TotalPoints DEFAULT 0,
    highest_score   INT                 NOT NULL CONSTRAINT DF_ProfileStats_HighestScore DEFAULT 0,
    CONSTRAINT PK_ProfileStats PRIMARY KEY (profile_id),
    CONSTRAINT FK_ProfileStats_Profile FOREIGN KEY (profile_id) REFERENCES Profile (id)
);
GO

CREATE TABLE Friendship
(
    id              INT IDENTITY(1,1)   NOT NULL,
    requester_id    INT                 NOT NULL,
    receiver_id     INT                 NOT NULL,
    status          TINYINT             NOT NULL CONSTRAINT DF_Friendship_Status DEFAULT 0,
    requested_at    DATETIME2           NOT NULL CONSTRAINT DF_Friendship_RequestedAt DEFAULT SYSUTCDATETIME(),
    responded_at    DATETIME2           NULL,
    profile_low     AS (CASE WHEN requester_id < receiver_id THEN requester_id ELSE receiver_id END) PERSISTED,
    profile_high    AS (CASE WHEN requester_id < receiver_id THEN receiver_id ELSE requester_id END) PERSISTED,
    CONSTRAINT PK_Friendship PRIMARY KEY (id),
    CONSTRAINT FK_Friendship_Requester FOREIGN KEY (requester_id) REFERENCES Profile (id),
    CONSTRAINT FK_Friendship_Receiver FOREIGN KEY (receiver_id) REFERENCES Profile (id),
    CONSTRAINT CK_Friendship_NotSelf CHECK (requester_id <> receiver_id)
);
GO

CREATE UNIQUE INDEX UX_Friendship_Pair ON Friendship (profile_low, profile_high);
CREATE INDEX IX_Friendship_ProfileHigh ON Friendship (profile_high);
GO

CREATE TABLE Report
(
    id              INT IDENTITY(1,1)   NOT NULL,
    reporter_id     INT                 NOT NULL,
    reported_id     INT                 NOT NULL,
    reason          TINYINT             NOT NULL,
    reported_at     DATETIME2           NOT NULL CONSTRAINT DF_Report_ReportedAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Report PRIMARY KEY (id),
    CONSTRAINT UQ_Report_Pair UNIQUE (reporter_id, reported_id),
    CONSTRAINT FK_Report_Reporter FOREIGN KEY (reporter_id) REFERENCES Profile (id),
    CONSTRAINT FK_Report_Reported FOREIGN KEY (reported_id) REFERENCES Profile (id),
    CONSTRAINT CK_Report_NotSelf CHECK (reporter_id <> reported_id),
    CONSTRAINT CK_Report_Reason CHECK (reason BETWEEN 0 AND 3)
);
GO

CREATE INDEX IX_Report_Reported ON Report (reported_id);
GO

CREATE TABLE Card
(
    id                  INT IDENTITY(1,1)   NOT NULL,
    text_key            NVARCHAR(100)       NOT NULL,
    [type]              TINYINT             NOT NULL,
    base_value          TINYINT             NOT NULL CONSTRAINT DF_Card_BaseValue DEFAULT 0,
    default_quantity    TINYINT             NOT NULL,
    image_key           NVARCHAR(100)       NOT NULL,
    CONSTRAINT PK_Card PRIMARY KEY (id),
    CONSTRAINT UQ_Card_TextKey UNIQUE (text_key)
);
GO

CREATE TABLE Room
(
    id                  INT IDENTITY(1,1)   NOT NULL,
    room_code           CHAR(6)             NOT NULL,
    host_profile_id     INT                 NOT NULL,
    status              TINYINT             NOT NULL CONSTRAINT DF_Room_Status DEFAULT 1,
    max_players         TINYINT             NOT NULL,
    total_rounds        TINYINT             NOT NULL,
    turn_time_seconds   SMALLINT            NOT NULL,
    started_at          DATETIME2           NOT NULL CONSTRAINT DF_Room_StartedAt DEFAULT SYSUTCDATETIME(),
    finished_at         DATETIME2           NULL,
    CONSTRAINT PK_Room PRIMARY KEY (id),
    CONSTRAINT FK_Room_HostProfile FOREIGN KEY (host_profile_id) REFERENCES Profile (id),
    CONSTRAINT CK_Room_MaxPlayers CHECK (max_players BETWEEN 2 AND 4),
    CONSTRAINT CK_Room_TotalRounds CHECK (total_rounds >= 1),
    CONSTRAINT CK_Room_TurnTimeSeconds CHECK (turn_time_seconds > 0)
);
GO

CREATE TABLE Player
(
    id              INT IDENTITY(1,1)   NOT NULL,
    room_id         INT                 NOT NULL,
    profile_id      INT                 NOT NULL,
    score           SMALLINT            NOT NULL CONSTRAINT DF_Player_Score DEFAULT 0,
    final_placement TINYINT             NULL,
    CONSTRAINT PK_Player PRIMARY KEY (id),
    CONSTRAINT UQ_Player_RoomProfile UNIQUE (room_id, profile_id),
    CONSTRAINT FK_Player_Room FOREIGN KEY (room_id) REFERENCES Room (id),
    CONSTRAINT FK_Player_Profile FOREIGN KEY (profile_id) REFERENCES Profile (id)
);
GO

CREATE INDEX IX_Player_Profile ON Player (profile_id);
GO
