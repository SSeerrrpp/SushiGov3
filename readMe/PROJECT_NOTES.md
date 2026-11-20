# SushiGo — Project Notes

Video game recreation of the *Sushi Go!* card game. Team 8: **Serp** (lobby, WCF rooms, server) and **Leslie** (views and styling, statistics). Multiplayer over WCF, two to four players per room.

This file holds **what the game is and what the team decided**: requirements, architecture, database, cards and decisions. It changes when a decision is made, not when code is written.

Last updated: 19/11/2026, after the favorite color and player search features.

---

## 1. The three documents and which one wins

| Document | Holds | Wins when documents disagree about… |
|---|---|---|
| Coding standard, Revision 7 (`readMe/Coding_Standard_Team8_Gonzalez_Ortega.docx`) | How code is written, and the **target** solution structure (section 4.1) | Code rules, names, folders, project references |
| `PROJECT_NOTES.md` (this file) | Requirements, design, database, game rules, decisions | Design and game rules |
| `CLAUDE_NOTES.md` | Where the work stands, the gaps between the code and the standard, how sessions run | Nothing; it reports. The code on disk is the truth about what exists |

- Revision 7 (18/11/2026) is the **final** revision. It is the reference for the final review of the code. When the code and the standard differ, **the code changes**.
- The master copy of the standard is the Google Doc `Coding_Standard` (ID `1ZcgXVrralcfdgFVrDsbXxUdOJQDHqOyQIct47GVkV1M`). It is exported to Word over the .docx in `readMe`. After any edit to the Google Doc, export again so both match.
- Changing the standard after Revision 7 needs both team members to agree. Each change updates the Google Doc, its section 0 (Version History) and section 18, the exported .docx and this file, in the same commit.
- Section numbers cited below are sections of Revision 7.

## 2. Tech stack

Full list in standard section 4. In short: .NET Framework 4.8, C# 7.3 (LangVersion never changed), Visual Studio 2026, WPF client, WCF over net.tcp, Entity Framework 6 with SQL Server, log4net 3, MSTest 3.8+, BCrypt.Net-Next, Gmail SMTP through System.Net.Mail.

## 3. Architecture

### 3.1 Solutions and layers

- Two Visual Studio solutions in one repository: the client (`Client\SushiGo.Client.slnx`) and the server (`Server\SushiGo.Server.slnx`). The client never references a server project, Entity Framework or the database; it reaches the server only through its WCF service reference.
- The server has one project per layer. The tree, the allowed references and the libraries of each project are in **standard 4.1**; summary of the references (4.1 wins if this differs):

| Project | References |
|---|---|
| SushiGo.Host | SushiGo.Services |
| SushiGo.Services | SushiGo.Logic, SushiGo.DataAccess, SushiGo.Domain |
| SushiGo.Logic | SushiGo.Domain |
| SushiGo.DataAccess | SushiGo.Domain |
| SushiGo.Domain | nothing; contains only enums shared by two or more of Logic, DataAccess and Contracts |
| SushiGo.Server.Tests | Services, Logic, DataAccess, Domain |
| SushiGo.Client | nothing; service reference only |
| SushiGo.Client.Tests | SushiGo.Client |

- SushiGo.Services is the only project that combines Logic and DataAccess and the only one that turns their results into data contracts. Logic and DataAccess do not log; Host, Services and the client do (standard 11).
- The WCF contracts live in `SushiGo.Services\Contracts`, not in their own project: the client gets them from the service reference.
- The code does not fully match this target yet. The list of gaps and the order to close them are in CLAUDE_NOTES.md.

### 3.2 WCF

- One service class, `SushiGo.Services.SushiGoService`, a partial class with one file per contract (`SushiGoService.<Area>.cs`). Instance mode is the default per-session one: one instance per client session, calls from different players on different threads.
- Request-response contracts for accounts, friends and profiles; duplex contracts with one-way callbacks for rooms, chat and matches (standard 15.1, 15.3).
- `LogIn` returns a session token (`Guid`) that the server keeps in `SessionRegistry` with the player. Request-response operations take the token as their first parameter; duplex contracts take it only in their initiating operations and keep the player for the rest of the session. The server never trusts a profile ID sent by the client (standard 15.4).
- Errors cross WCF only as `FaultException<ServiceFault>` with a `ServiceErrorCode`: `DatabaseUnavailable`, `SessionExpired`, `Unexpected` (standard 15.5). Expected outcomes are status enums in the result, not faults (standard 10.1).
- State shared between players lives in static registries in SushiGo.Logic behind a lock or a concurrent collection; the service instance keeps only its own session's state (standard 15.6).

### 3.3 Server memory versus database

- **In memory only:** sessions, lobbies, matches in progress (hands, cards in play, readiness), invitations, chat, pending verification codes. They are held by `…Registry` and `…Store` classes.
- **In the database:** what must survive a restart: accounts, profiles, pictures, friendships, statistics, the card catalog and the result of every finished match.

## 4. Functional requirements

1. User registration
2. Login
3. Friends list
4. Lobby / room before the match
5. Join room
6. End-of-match screen (points leaderboard, winner declaration)
7. Player statistics
8. Password change
9. Profile customization (favorite color and profile picture)
10. Friend invitations
11. Kick a player from the room or the match
12. In-game chat
13. Custom game rules

| Requirement | Where it lives |
|---|---|
| Registration, login, password change | Account, Profile; verification codes in server memory |
| Friends list | Friendship |
| Profile customization | Profile, ProfilePicture |
| Player statistics | ProfileStats |
| End-of-match screen | Server memory; saved to Room, Player and ProfileStats when the match ends |
| Lobby, join room, friend invitations, kick, chat, custom rules | Server memory and WCF callbacks |

The status of each requirement is in CLAUDE_NOTES.md.

## 5. Database design principles

- **Live state in memory, history in the database** (section 3.3).
- **Crash recovery is deferred:** if the server stops, matches in progress are lost. Restoring them is planned for the end of the project; the schema allows it with new tables and columns, without changing the existing ones.
- **Match results in one transaction:** when a match ends, one DAO method inserts the `Room` row and one `Player` row per participant and updates each `ProfileStats`, inside a `TransactionScope` (standard 13.2). `context.Database.BeginTransaction()` is never used.
- **Rules in code, values in the database:** scoring formulas and card behavior live in C#; the card catalog (`Card`) lives in the database. The rules a host chooses for a room live in memory and are saved with the match result.
- **Dates:** all `DATETIME2` values are UTC (`SYSUTCDATETIME()`); the code uses `DateTime.UtcNow` and the client converts to local time.
- **Foreign keys:** all `ON DELETE NO ACTION`; deletes are done in order from code inside a transaction.
- **Collation:** the database is created case-insensitive, so queries compare names without `ToLower()` (standard 13.3). `create_tables.sql` states the collation explicitly in `CREATE DATABASE`.
- **Localization:** card names and descriptions are resolved on the client through `Card.text_key`; card images through `Card.image_key`.
- **Booleans:** `BIT NOT NULL DEFAULT 0`, mapped to `bool`.
- **Status enums:** every TINYINT status maps to a C# `enum` declared `: byte` with explicit values (standard 6.8). Values are never reordered or renumbered; new values go at the end. Enums shared by Logic, DataAccess and Contracts live in SushiGo.Domain and are marked `[DataContract]` / `[EnumMember]` when they cross WCF.
- **Verification codes:** registration and password-reset codes live only in server memory (planned `PendingRegistrationStore`). An account is created only after its code is confirmed, so the database has no unverified accounts and no code table. A server crash discards pending codes; the player requests a new one.

## 6. Database schema

Tables in creation order. The runnable scripts are `Server\dbScripts\create_tables.sql` (database `sushi_go_db` and every table) and `Server\dbScripts\insert_test_users.sql` (test users `test1`–`test4`).

```
Account
  id               INT IDENTITY        PK
  email            NVARCHAR(254)       NOT NULL  UNIQUE
  password_hash    NVARCHAR(255)       NOT NULL
  is_deactivated   BIT                 NOT NULL  DEFAULT 0
  created_at       DATETIME2           NOT NULL  DEFAULT SYSUTCDATETIME()
  last_login_at    DATETIME2           NULL

Profile
  id               INT IDENTITY        PK
  account_id       INT                 NOT NULL  UNIQUE  FK → Account(id)
  username         NVARCHAR(30)        NOT NULL  UNIQUE
  fav_color        CHAR(7)             NOT NULL
  created_at       DATETIME2           NOT NULL  DEFAULT SYSUTCDATETIME()
  CHECK (fav_color LIKE '#[0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f]')

ProfilePicture
  profile_id       INT                 PK  FK → Profile(id)
  image_data       VARBINARY(MAX)      NOT NULL
  content_type     VARCHAR(20)         NOT NULL
  updated_at       DATETIME2           NOT NULL  DEFAULT SYSUTCDATETIME()

ProfileStats
  profile_id       INT                 PK  FK → Profile(id)
  games_played     INT                 NOT NULL  DEFAULT 0
  games_won        INT                 NOT NULL  DEFAULT 0
  total_points     INT                 NOT NULL  DEFAULT 0
  highest_score    INT                 NOT NULL  DEFAULT 0

Friendship
  id               INT IDENTITY        PK
  requester_id     INT                 NOT NULL  FK → Profile(id)
  receiver_id      INT                 NOT NULL  FK → Profile(id)
  status           TINYINT             NOT NULL  DEFAULT 0
  requested_at     DATETIME2           NOT NULL  DEFAULT SYSUTCDATETIME()
  responded_at     DATETIME2           NULL
  profile_low      AS (CASE WHEN requester_id < receiver_id THEN requester_id ELSE receiver_id END) PERSISTED
  profile_high     AS (CASE WHEN requester_id < receiver_id THEN receiver_id ELSE requester_id END) PERSISTED
  CHECK (requester_id <> receiver_id)
  UNIQUE INDEX (profile_low, profile_high)
  INDEX (profile_high)

Card
  id                INT IDENTITY       PK
  text_key          NVARCHAR(100)      NOT NULL  UNIQUE
  type              TINYINT            NOT NULL
  base_value        TINYINT            NOT NULL  DEFAULT 0
  default_quantity  TINYINT            NOT NULL
  image_key         NVARCHAR(100)      NOT NULL

Room
  id                 INT IDENTITY      PK
  room_code          CHAR(6)           NOT NULL
  host_profile_id    INT               NOT NULL  FK → Profile(id)
  status             TINYINT           NOT NULL  DEFAULT 1
  max_players        TINYINT           NOT NULL
  total_rounds       TINYINT           NOT NULL
  turn_time_seconds  SMALLINT          NOT NULL
  started_at         DATETIME2         NOT NULL  DEFAULT SYSUTCDATETIME()
  finished_at        DATETIME2         NULL
  CHECK (max_players BETWEEN 2 AND 4)
  CHECK (total_rounds >= 1)
  CHECK (turn_time_seconds > 0)

Player
  id               INT IDENTITY        PK
  room_id          INT                 NOT NULL  FK → Room(id)
  profile_id       INT                 NOT NULL  FK → Profile(id)
  score            SMALLINT            NOT NULL  DEFAULT 0
  final_placement  TINYINT             NULL
  UNIQUE (room_id, profile_id)
  INDEX (profile_id)
```

- `Room` is the record of a match that was played, not the live lobby. `room_code` is not unique because codes are reused; while a room is open, its code is checked against the lobbies in memory.
- `Player` is one participant's result in that match. Hands, cards in play, readiness and mute live in memory.
- The `Card` table exists but has no rows yet (see Pending decisions).

### Relationships

- Account 1:1 Profile
- Profile 1:1 ProfileStats; Profile 1:1 ProfilePicture
- Profile N:N Profile through Friendship
- Profile 1:N Room, as host
- Room 1:N Player; Profile 1:N Player
- Card is a standalone catalog; its link to the cards in play exists only in memory

### TINYINT status values

| Column | C# enum | Values |
|---|---|---|
| `Friendship.status` | `FriendshipStatus` | 0 Pending · 1 Accepted · 2 Declined |
| `Room.status` | `RoomStatus` | 0 Waiting · 1 InProgress · 2 Finished · 3 Cancelled |
| `Card.type` | `CardType` | One value per card behavior; values not decided yet |

- `RoomStatus` is shared by the lobbies in memory and the match records. A database row is created as InProgress when the match starts and ends as Finished or Cancelled; Waiting exists only in memory.
- All three enums belong in SushiGo.Domain (standard 4.1, 6.8).

## 7. Game rules

### 7.1 Room settings

The host can change these per room; the limits are constants in `SushiGo.Logic.GameRules` (standard 6.7). The value chosen for a room is data in the `Lobby`, and is saved in `Room` when the match starts.

| Setting | Min | Max | Default |
|---|---|---|---|
| Players | 2 | 4 | 4 |
| Rounds | 1 | 5 | 3 |
| Turn time (seconds) | 5 | 60 | 15 |

- Room codes are 6 characters (`GameRules.RoomCodeLength`), generated by `RoomCodeGenerator` and compared in upper case.
- Players are listed in join order, so the host is always player 1. When the host leaves, the room closes for everyone.

### 7.2 Card catalog

The game uses 11 cards: 9 card types, with Maki Roll in three versions, 104 cards in total. Each card has one root name that is its `text_key` and its `image_key`, and names its texts and its image on the client: `<Root>CardName` and `<Root>CardDescription` in `Strings.resx` and `Strings.es.resx`, and `Resources/Images/Artwork/<Root>.jpeg` (Build Action Resource). The copies per deck are in `CardCatalog` (currently in SushiGo.Domain, moving to SushiGo.Logic). The full player-facing descriptions are in the resource files; the table summarizes the rules.

| Root | Copies | English name | Spanish name | Scores | Rule |
|---|---|---|---|---|---|
| `EggNigiri` | 5 | Egg Nigiri | Nigiri de huevo | When played | 1 point |
| `SalmonNigiri` | 10 | Salmon Nigiri | Nigiri de salmón | When played | 2 points |
| `SquidNigiri` | 5 | Squid Nigiri | Nigiri de calamar | When played | 3 points |
| `Tempura` | 14 | Tempura | Tempura | When played | 5 points after playing 2 copies |
| `Sashimi` | 14 | Sashimi | Sashimi | When played | 10 points after playing 3 copies |
| `Dumpling` | 14 | Dumpling | Dumpling | End of game | By copies played: 1 → 1, 2 → 3, 3 → 6, 4 → 10, 5 or more → 15 |
| `MakiRoll1` | 6 | Maki Roll (counts as 1 roll) | Rol de Maki (cuenta como 1 rol) | End of game | Rolls added across all Maki cards: most rolls 6 points, second most 3 points; tied players split the points |
| `MakiRoll2` | 12 | Maki Roll (counts as 2 rolls) | Rol de Maki (cuenta como 2 roles) | End of game | As MakiRoll1 |
| `MakiRoll3` | 8 | Maki Roll (counts as 3 rolls) | Rol de Maki (cuenta como 3 roles) | End of game | As MakiRoll1 |
| `Pudding` | 10 | Pudding | Pudding | End of game | Most copies +6 points, fewest −6 points; tied players split the points (2 tied for fewest lose 3 each, 3 tied lose 2 each) |
| `Wasabi` | 6 | Wasabi | Wasabi | Following round | The next Nigiri played in the following round scores triple; the bonus is kept until a Nigiri is played. Whether Wasabi is programmed is undecided |

- Chopsticks, Temaki Roll and Good/Evil Dumpling are not programmed. `Chopsticks.jpeg` is in the artwork folder but unused.

## 8. Decisions

Each line is settled. Reopen one only by agreement of both team members.

**Architecture and server**
- The server has one project per layer plus SushiGo.Domain for shared enums, as the professor suggested (standard 4.1). The client is renamed to `SushiGo.Client` in `Client\`.
- `SushiGo.Domain` holds only enums used by two or more of Logic, DataAccess and Contracts: `RoomStatus`, `FriendshipStatus`, `CardType`. Classes such as `Deck`, `CardCatalog` and `CardDefinition` belong in SushiGo.Logic.
- The lobby before a match lives only in server memory (`LobbyRegistry` in SushiGo.Logic).
- Room operations use a duplex contract (`IRoomService` with `IRoomServiceCallback`). The client keeps one `RoomServiceClient` open while it is in a room (`RoomConnectionStore`); the server notifies the other players when someone joins or leaves. `RoomPlayer` carries `Username` and `FavoriteColor`.
- Every service operation has a try/catch boundary that rethrows `FaultException<ServiceFault>`, maps `EntityException` to `DatabaseUnavailable` and anything else to `Unexpected`; its work is in a private `Try<Operation>` method. One-way operations such as `LeaveRoom` catch and log everything (standard 15.5).
- Multi-step writes use `TransactionScope`, never `BeginTransaction`, so integration tests can roll back (standard 13.2).
- `Account.is_banned` was removed: bans are not in the requirements and there is no admin role.
- A room holds at most 4 players.

**Logging**
- log4net 3 replaces Serilog. Server log `logs\server.log` plus the console; client log `logs\client.log` shared with `MinimalLock`; files roll at 5 MB with five backups; INFO when delivered, DEBUG while developing (standard 11.1).
- Logic and DataAccess never log; the place that handles an exception logs it once (standard 10.6, 11.4). Passwords, hashes, tokens, codes, emails and connection strings are never logged (standard 11.5).

**Client**
- One `MainWindow`; every screen and embedded control is a `…View` UserControl switched through `ViewNavigator.NavigateTo` (standard 14.1). Dialogs that ask for input are overlays; `MessageBox` only for single-OK messages.
- All player text comes from `Strings.resx` / `Strings.es.resx` with the same keys in both; views use `xmlns:resources` (standard 14.2).
- The client has a test project, SushiGo.Client.Tests, as the professor suggested; its tests are optional (standard 12).
- `StatisticsView` is the statistics screen (opened from the side panel); `ProfileStatsView` is unused and is deleted (19/11/2026).
- Profile editing lives in `AccountView` (opened by Edit Profile in the side panel). The favorite color is changed there in `FavoriteColorOverlay`, opened by Leslie's Change Color button.
- The side panel's username badge keeps Leslie's fixed green; the favorite color shows on AccountView, lobby slots and search results.
- Player search runs on Enter in the side panel's search box; results replace the friends list until the box is cleared or Esc is pressed. Each result shows username, favorite color and whether the player is already a friend, without avatars. Sending friend requests from the results is a later feature.
- In the side panel, `SearchInput` is made read-only during the search call instead of disabled (standard 14.4), because the panel stays open only while that box has keyboard focus or the mouse is over it.

**Data and naming**
- Data contracts have no Dto suffix, at the professor's request: they are named after the data they carry (`LogInResult`, `RoomPlayer`). When a data contract shares its name with an entity or a DAO model, the Services file that uses both gives the entity or model a using alias that adds its kind (`ProfileStatsEntity`).
- New profiles start with favorite color `#2A9D8F`, set by `AccountDao.CreateAccount`; registration does not ask for a color.
- The favorite color is free `#RRGGBB` input, not a palette. Client and server check only the format, the same as the database CHECK (`ProfileRules.FavoriteColorPattern`, with a copy in AccountView); it is saved in upper case. Changing it also updates the player's session, so the next room shows it without logging in again.
- `UpdateFavoriteColor` belongs to `IProfileService` (profile customization) and `SearchPlayers` to `IFriendshipService` (it feeds friend requests). Their rules live in `SushiGo.Logic.ProfileRules`: minimum search length 3 (copied in ProfileSidePanel) and at most 6 results; the maximum length is `RegistrationRules.MaxUsernameLength`.
- Player search matches any part of the username, is case-insensitive through the database collation, and excludes the caller and deactivated accounts.
- A method that only passes its work to a library, such as `PasswordHasher.PasswordMatches`, needs no unit test.

**Scope**
- Chat is not stored: messages, including system messages such as a player being kicked, travel through WCF callbacks and live only while the room exists.
- Message reporting is out of scope; there is no Message or MessageReport table.
- Restoring matches after a server crash is deferred to the end of the project.
- The game uses the 11 cards in section 7.2.

## 9. Pending decisions

- **Card catalog in the database:** the `CardType` values (one per card behavior), `base_value` of each card, and the script that fills the `Card` table. `CardType` must exist before the Domain move is complete (standard 4.1 names it).
- **Card rules:** whether Wasabi is programmed; whether Tempura and Sashimi score again for every further 2 or 3 copies; whether the Pudding penalty applies in a 2-player match; how split points are rounded when they do not divide evenly.
- **Email verification:** standard 4.1 lists `SushiGo.Services\Notifications` (SMTP emails) and `Settings` (App.config values). They are created with email verification. If verification is not built before delivery, the two folders are missing and the standard no longer matches; then either build it or agree to remove them from 4.1.
- **PlaytestView:** it uses `Deck` and `CardCatalog` from SushiGo.Domain, which the client must not reference. Remove it, or replace it with a screen fed by the server, before the Domain move.
- **Entity Framework in SushiGo.Services:** standard 15.5 catches `EntityException`, which only exists in EntityFramework.dll, so Services now installs Entity Framework 6.5.2 (19/11/2026). Standard 4.1 does not list it in the Services row. Either both team members agree to add it to 4.1, or the gap is accepted.
- **Session color and standard 15.6:** changing the favorite color writes `LoggedInPlayer.FavoriteColor` without a lock while `LobbyRegistry` can read it. Decide whether to move the change into a `SessionRegistry` method under a lock.
- **Match phases** (first draft in `Gameplay Phases.txt`, 19/11/2026):
  - Sushi Go deals full hands and players pass their remaining hand after each reveal; the draft deals one card per turn and never passes hands. Decide whether the game follows the real rule.
  - The 104-card deck is too small for 3 or 4 players with 5 rounds (135 and 160 cards). Choose: reshuffle the discarded cards each round, limit rounds by player count, or lower the maximum rounds.
  - When Maki, Dumpling, Tempura, Sashimi and Nigiri with Wasabi score (end of each round in the real game, against section 7.2), and which cards are discarded at the end of a round (all but Pudding in the real game).
  - Whether a player confirms their card (lock-in) or only selects it; what happens after repeated timeouts or a disconnect; how a tied winner is decided (the real game uses Pudding count); where players go when the match ends.
