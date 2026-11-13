# SushiGo — Project Notes

Video game recreation of the *Sushi Go!* card game.

## Tech Stack

| Area | Technology |
|---|---|
| IDE | Visual Studio |
| Framework | .NET Framework 4.8 |
| GUI | WPF |
| Communication | WCF |
| Database | SQL Server |
| Architecture | Client-Server, split into two separate solutions |

- The client never accesses the database directly; only the server does. Clients call WCF services.

## Solution Structure

The professor suggested this structure, and the coding standard describes it in sections 4.1 and 6.10 (Revision 6). The server follows it since late October 2026. Still missing: the client is still the SushiGov3 project in the SushiGov3\ folder and must be renamed to SushiGo.Client in Client\, and neither test project exists yet.

```
SushiGo/                       git root: .editorconfig, .gitignore, README.md
├─ readMe/                     PROJECT_NOTES.md, coding standard
├─ Server/
│  ├─ SushiGo.Server.slnx
│  ├─ SushiGo.Host/            console app that opens the ServiceHost; Logging/
│  ├─ SushiGo.Services/        SushiGoService (one partial file per contract)
│  │  ├─ Contracts/            WCF service contracts, callbacks, data contracts, enums, faults
│  │  ├─ Notifications/        emails sent through Gmail SMTP
│  │  └─ Settings/             configuration values read from App.config
│  ├─ SushiGo.Logic/           game rules and account rules (PasswordHasher); no WCF, no EF
│  ├─ SushiGo.DataAccess/      SushiGoContext, DAOs and their models
│  │  └─ Entities/             one EF6 entity per table
│  ├─ SushiGo.Server.Tests/    DataAccess/, Logic/, Services/
│  └─ ScriptsBD/               SQL scripts (crear_bd_tablas.sql, insertar_usuarios_prueba.sql)
└─ Client/
   ├─ SushiGo.Client.slnx
   ├─ SushiGo.Client/          WPF application
   └─ SushiGo.Client.Tests/
```

- The WCF contracts live inside SushiGo.Services, in a Contracts folder (namespace SushiGo.Services.Contracts), not in a project of their own: the services implement the contracts, and the client gets the service and data contracts from the service reference, never from a project reference.
- Each layer is its own project, so the compiler enforces the dependencies through project references: Host → Services; Services → Logic, DataAccess; Logic and DataAccess never reference Services or each other.
- NuGet packages: Entity Framework 6 in SushiGo.DataAccess and SushiGo.Host (the running program needs its configuration and provider); BCrypt.Net-Next in SushiGo.Logic. The Host's App.config holds the WCF configuration and the connection string.
- Namespaces follow the project names: SushiGo.Services, SushiGo.DataAccess, SushiGo.Logic, SushiGo.Host.
- One test project per solution: SushiGo.Server.Tests tests Logic, DataAccess and Services; SushiGo.Client.Tests tests the client's classes that do not touch the controls.

## Functional Requirements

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

## Database Design Principles

- **Live state in memory:** lobbies, rooms in progress, hands, cards in play, invitations and chat live only in server memory (Store and Registry classes). The database holds what must survive between sessions: accounts, profiles, friendships, statistics, the card catalog and the result of every match.
- **Crash recovery is deferred:** if the server stops, matches in progress are lost. Restoring them is planned for the end of the project; the schema is designed so it can be added with new tables and columns, without changing the existing ones.
- **Match results in one transaction:** when a match ends, the server inserts its `Room` row and one `Player` row per participant, and updates each participant's `ProfileStats`, in a single DAO method and transaction.
- **Rules in code, values in the database:** scoring formulas and card behavior live in C#; the card catalog (`Card`) lives in the database. The rules a host chooses for a room live in memory and are saved with the match result.
- **Dates:** all `DATETIME2` values are UTC (`SYSUTCDATETIME()`); the code uses `DateTime.UtcNow` and the client converts to local time.
- **Foreign keys:** all `ON DELETE NO ACTION`; deletes are done in order from code inside a transaction.
- **Localization:** card names and descriptions are resolved client-side through `Card.text_key`; card images through `Card.image_key`.
- **Booleans:** SQL Server has no `BOOLEAN`; use `BIT NOT NULL DEFAULT 0`, which maps to `bool` in C#.
- **Status enums:** every TINYINT status maps to a C# `enum` declared `: byte` with explicit values, shared by DataAccess, Logic and Contracts. Values are never reordered or renumbered; new values go at the end.
- **Verification codes:** registration and password-reset codes live only in server memory (`PendingRegistrationStore`). An account is created only after its code is confirmed, so the database has no unverified accounts and no code table. A server crash discards pending codes; the player requests a new one.

## Database Schema

Tables are listed in creation order. The runnable script is `Server\ScriptsBD\crear_bd_tablas.sql`.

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

- `Room` is the record of a match that was played, not the live lobby. `room_code` is not unique because codes are reused; while a room is open, its code is checked against the rooms in memory.
- `Player` is one participant's result in that match. Game state such as hands, cards in play, readiness and mute lives in memory.

## Relationships

- Account 1:1 Profile
- Profile 1:1 ProfileStats; Profile 1:1 ProfilePicture
- Profile N:N Profile through Friendship
- Profile 1:N Room, as host
- Room 1:N Player; Profile 1:N Player
- Card is a standalone catalog; its link to the cards in play exists only in memory

## TINYINT Status Values

Each column maps to a C# `enum` with these exact values.

| Column | Values |
|---|---|
| `Friendship.status` | 0 Pending · 1 Accepted · 2 Declined |
| `Room.status` | 0 Waiting · 1 InProgress · 2 Finished · 3 Cancelled |
| `Card.type` | One value per card behavior in the catalog |

- `RoomStatus` is shared by the rooms in memory and the match records in the database. A database row is created as InProgress when the match starts and ends as Finished or Cancelled; Waiting exists only in memory.

## Card Catalog

The game uses 11 cards: 9 card types, with Maki Roll in three versions. Each card has one root name that is its `text_key` and its `image_key`, and that names its texts and its image on the client: `<Root>CardName` and `<Root>CardDescription` in `Strings.resx` and `Strings.es.resx` (added 12/11/2026), and `Resources/Images/Artwork/<Root>.jpeg` (added 13/11/2026, Build Action Resource; `Chopsticks.jpeg` is also there but that card is not programmed). The full player-facing descriptions are in the resource files; the table below summarizes the rules.

| Root | English name | Spanish name | Scores | Rule |
|---|---|---|---|---|
| `EggNigiri` | Egg Nigiri | Nigiri de huevo | When played | 1 point |
| `SalmonNigiri` | Salmon Nigiri | Nigiri de salmón | When played | 2 points |
| `SquidNigiri` | Squid Nigiri | Nigiri de calamar | When played | 3 points |
| `Tempura` | Tempura | Tempura | When played | 5 points after playing 2 copies |
| `Sashimi` | Sashimi | Sashimi | When played | 10 points after playing 3 copies |
| `Dumpling` | Dumpling | Dumpling | End of game | By copies played: 1 → 1, 2 → 3, 3 → 6, 4 → 10, 5 or more → 15 (maximum 15) |
| `MakiRoll1` | Maki Roll (counts as 1 roll) | Rol de Maki (cuenta como 1 rol) | End of game | Rolls are added up across all Maki cards played: most rolls 6 points; second most 3 points. Tied players split the points |
| `MakiRoll2` | Maki Roll (counts as 2 rolls) | Rol de Maki (cuenta como 2 roles) | End of game | Rolls are added up across all Maki cards played: most rolls 6 points; second most 3 points. Tied players split the points |
| `MakiRoll3` | Maki Roll (counts as 3 rolls) | Rol de Maki (cuenta como 3 roles) | End of game | Rolls are added up across all Maki cards played: most rolls 6 points; second most 3 points. Tied players split the points |
| `Pudding` | Pudding | Pudding | End of game | Most copies: +6 points; fewest copies: −6 points. Tied players split the points (2 tied for fewest lose 3 each, 3 tied lose 2 each) |
| `Wasabi` | Wasabi | Wasabi | Following round | The next Nigiri played in the following round scores triple. The bonus is kept until a Nigiri is played. Whether Wasabi is programmed is still undecided |

## Coding Standard

- The team's C# coding standard is at Revision 6 (29/10/2026): it describes the server as one project per layer, adds the client test project, and exempts methods that only pass their work to a library from unit tests. Revision 5 (28/10/2026) removed the Dto suffix from WCF data contracts, and Revision 4 (22/10/2026) shortened the standard to the rules about how code is written and read.
- A change to a convention updates the standard and this file in the same commit.

## Decisions

- Chat is not stored: messages, including system messages such as a player being kicked, travel through WCF callbacks and live only while the room exists.
- Message reporting is out of scope, so there is no Message or MessageReport table.
- Restoring matches after a server crash is deferred to the end of the project.
- The client has a test project, SushiGo.Client.Tests, as the professor suggested (standard Revision 6). A method that only passes its work to a library, such as PasswordHasher.PasswordMatches, needs no unit test.
- New profiles start with a default favorite color (`#2A9D8F`), set by `AccountDao.CreateAccount`; registration does not ask for a color, and players change it later in profile customization.
- Data contracts have no Dto suffix, at the professor's request (standard Revision 5): they are named after the data they carry, such as LogInResult or PlayedCard. When a data contract shares its name with an entity or a DAO model, the Services file that uses both gives the entity or model a using alias that adds its kind (ProfileStatsEntity, PlayerSummaryModel).
- A room holds at most 4 players (`Room.max_players` between 2 and 4).
- The lobby before a match lives only in server memory (`LobbyRegistry` in SushiGo.Logic). Players are listed in join order, so the host is always player 1; when the host leaves, the room closes for everyone.
- Room operations use a duplex WCF contract (`IRoomService` with `IRoomServiceCallback`). The client keeps one `RoomServiceClient` open while it is in a room (`RoomConnectionStore`), and the server notifies the other players when someone joins or leaves.
- `Account.is_banned` was removed: bans are not in the functional requirements and there is no admin role to apply them.
- The game uses the 11 cards in Card Catalog (Egg, Salmon and Squid Nigiri, Tempura, Sashimi, Dumpling, Maki Roll with 1, 2 or 3 rolls, Pudding, Wasabi). Chopsticks, Temaki Roll and Good/Evil Dumpling are not programmed.

## Pending Decisions

- Where the shared status enums live now that the server is split into projects (see Solution Structure): Logic cannot reference DataAccess, so either add a small `SushiGo.Domain` project that every server project references (recommended), or put the enums in SushiGo.Logic and let DataAccess reference Logic.
- Card catalog values still to set for the cards in Card Catalog: `default_quantity` of each card (Serp will provide them), the `CardType` values for `Card.type`, and `base_value`.
- Card rules still open: whether Wasabi is programmed; whether Tempura and Sashimi score again for every further 2 or 3 copies; whether the Pudding penalty applies in a 2-player match; how split points are rounded when they do not divide evenly.
