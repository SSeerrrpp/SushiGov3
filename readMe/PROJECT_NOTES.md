# SushiGo — Project Notes

Video game recreation of the *Sushi Go!* card game. Team 8: **Serp** (lobby, WCF rooms, server) and **Leslie** (views and styling, statistics). Multiplayer over WCF, two to four players per room.

This file holds **what the game is and what the team decided**: requirements, architecture, database, cards and decisions. It changes when a decision is made, not when code is written.

Last updated: 20/11/2026, after the match rules were decided (section 7.3).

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

- **In memory only:** sessions, lobbies, matches in progress (hands, cards in play, readiness), invitations, chat. They are held by `…Registry` and `…Store` classes.
- **In the database:** what must survive a restart: accounts (with their verification state and pending verification codes), profiles (with favorite color and avatar number), friendships, statistics, the card catalog and the result of every finished match.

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
| Registration, login, password change | Account (`is_verified`), Profile; codes in VerificationCode |
| Friends list | Friendship |
| Profile customization | Profile (`fav_color`, `avatar_id`); avatar images ship with the client |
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
- **Verification codes** (as built by Leslie, 19/11/2026; this replaced the earlier in-memory design, see section 9): registration creates the account with `is_verified = 0` and stores a 6-digit code in `VerificationCode` (one row per account, 15 minutes, 5 failed attempts). Login refuses unverified accounts. Unverified accounts older than 24 hours are deleted at the next registration.
- **Avatars:** the images live on the client (`Resources/Images/Avatars/Avatar01–25.png`); the database stores only the number (`Profile.avatar_id`, 1–25).

## 6. Database schema

Tables in creation order. The runnable scripts are `Server\dbScripts\create_tables.sql` (database `sushi_go_db` and every table) and `Server\dbScripts\insert_test_users.sql` (test users `test1`–`test4`).

```
Account
  id               INT IDENTITY        PK
  email            NVARCHAR(254)       NOT NULL  UNIQUE
  password_hash    NVARCHAR(255)       NOT NULL
  is_deactivated   BIT                 NOT NULL  DEFAULT 0
  is_verified      BIT                 NOT NULL  DEFAULT 0
  created_at       DATETIME2           NOT NULL  DEFAULT SYSUTCDATETIME()
  last_login_at    DATETIME2           NULL

VerificationCode
  id               INT IDENTITY        PK
  account_id       INT                 NOT NULL  FK → Account(id)
  code             CHAR(6)             NOT NULL
  expires_at       DATETIME2           NOT NULL
  failed_attempts  INT                 NOT NULL  DEFAULT 0
  UNIQUE (account_id)

Profile
  id               INT IDENTITY        PK
  account_id       INT                 NOT NULL  UNIQUE  FK → Account(id)
  username         NVARCHAR(30)        NOT NULL  UNIQUE
  fav_color        CHAR(7)             NOT NULL
  avatar_id        TINYINT             NOT NULL  DEFAULT 1
  created_at       DATETIME2           NOT NULL  DEFAULT SYSUTCDATETIME()
  CHECK (fav_color LIKE '#[0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f]')
  CHECK (avatar_id BETWEEN 1 AND 25)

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
- Account 1:N VerificationCode (at most one per account)
- Profile 1:1 ProfileStats
- Profile N:N Profile through Friendship
- Profile 1:N Room, as host
- Room 1:N Player; Profile 1:N Player
- Card is a standalone catalog; its link to the cards in play exists only in memory

### TINYINT status values

| Column | C# enum | Values |
|---|---|---|
| `Friendship.status` | `FriendshipStatus` | 0 Pending · 1 Accepted |
| `Room.status` | `RoomStatus` | 0 Waiting · 1 InProgress · 2 Finished · 3 Cancelled |
| `Card.type` | `CardType` | One value per card behavior; values not decided yet |

- `RoomStatus` is shared by the lobbies in memory and the match records. A database row is created as InProgress when the match starts and ends as Finished or Cancelled; Waiting exists only in memory.
- `RoomStatus` and `FriendshipStatus` are in SushiGo.Domain (20/11/2026); `CardType` goes there when its values are decided.

## 7. Game rules

### 7.1 Room settings

The host can change these per room; the limits are constants in `SushiGo.Logic.GameRules` (standard 6.7). The value chosen for a room is data in the `Lobby`, and is saved in `Room` when the match starts.

| Setting | Min | Max | Default |
|---|---|---|---|
| Players | 2 | 4 | 4 |
| Rounds | 1 | 3 | 3 |
| Turn time (seconds) | 5 | 60 | 15 |

- Room codes are 6 characters (`GameRules.RoomCodeLength`), generated by `RoomCodeGenerator` and compared in upper case.
- Players are listed in join order, so the host is always player 1. When the host leaves the room before or after a match, the room closes for everyone (during a match, rule 8.3 of section 7.3 applies).
- `GameRules.MaxRoundsPerMatch` is still 5 in the code; it becomes 3 with the match logic (rule 2.3).

### 7.2 Card catalog

The game uses 11 cards: 9 card types, with Maki Roll in three versions, 104 cards in total. Each card has one key that is its `text_key` and its `image_key`, and names its texts and its image on the client: `<Key>CardName` and `<Key>CardDescription` in `Strings.resx` and `Strings.es.resx`, and `Resources/Images/Artwork/<Key>.jpeg` (Build Action Resource). The copies per deck are in `CardCatalog` (SushiGo.Logic). The full player-facing descriptions are in the resource files; the table summarizes the rules.

| Key | Copies | English name | Spanish name | Scores | Rule |
|---|---|---|---|---|---|
| `EggNigiri` | 5 | Egg Nigiri | Nigiri de huevo | End of round | 1 point |
| `SalmonNigiri` | 10 | Salmon Nigiri | Nigiri de salmón | End of round | 2 points |
| `SquidNigiri` | 5 | Squid Nigiri | Nigiri de calamar | End of round | 3 points |
| `Tempura` | 14 | Tempura | Tempura | End of round | 5 points for each pair |
| `Sashimi` | 14 | Sashimi | Sashimi | End of round | 10 points for each set of three |
| `Dumpling` | 14 | Dumpling | Dumpling | End of round | By copies played: 1 → 1, 2 → 3, 3 → 6, 4 → 10, 5 or more → 15 |
| `MakiRoll1` | 6 | Maki Roll (counts as 1 roll) | Rol de Maki (cuenta como 1 rol) | End of round | Rolls added across all Maki cards: most rolls 6 points, second most 3 points (rule 6.6 in section 7.3) |
| `MakiRoll2` | 12 | Maki Roll (counts as 2 rolls) | Rol de Maki (cuenta como 2 roles) | End of round | As MakiRoll1 |
| `MakiRoll3` | 8 | Maki Roll (counts as 3 rolls) | Rol de Maki (cuenta como 3 roles) | End of round | As MakiRoll1 |
| `Pudding` | 10 | Pudding | Pudding | End of match | Most copies +6, fewest −6 (no −6 with 2 players); ties split, rounded down |
| `Wasabi` | 6 | Wasabi | Wasabi | End of round | The next Nigiri the same player plays in the same round scores triple; one Nigiri per Wasabi; 0 without a Nigiri |

- Chopsticks, Temaki Roll and Good/Evil Dumpling are not programmed. `Chopsticks.jpeg` is in the artwork folder but unused.
- The player-facing `<Key>CardDescription` texts in both resource files still describe the older rules ("immediately after playing", Dumpling and Maki "at the end of game", Wasabi "in the following round") and must be rewritten to match this table and section 7.3.

### 7.3 Match rules

Decided by Serp on 20/11/2026 from Claude's draft (real Sushi Go rules adapted to the 11 cards), with rule 4.2 changed by Serp. The numbers are used in code reviews and tests.

**1. Room and start**
- 1.1. A match needs 2 to 4 players. Only the host can start it, and only with at least 2 players in the room.
- 1.2. Before starting, the host can set rounds (1–3, default 3) and turn time (5–60 seconds, default 15); otherwise the defaults apply.
- 1.3. When the host presses Start, every player moves to the match screen. The server waits until every client reports its screen is ready, up to 10 seconds; a client not ready by then is treated as disconnected (rule 8).
- 1.4. Seat order is join order (the host is seat 1). It decides who passes hands to whom and the order players are listed in.

**2. The deck**
- 2.1. One deck of 104 cards (section 7.2). No Chopsticks.
- 2.2. The deck is shuffled once when the match starts. Each round is dealt from what is left; played cards never return to the deck.
- 2.3. With at most 3 rounds the deck always suffices (4 players × 8 cards × 3 rounds = 96).

**3. Rounds**
- 3.1. At the start of each round each player is dealt a hand: 10 cards with 2 players, 9 with 3, 8 with 4.
- 3.2. A round is a series of turns, which continues until every hand is empty.
- 3.3. At the end of each round cards score (rule 6). Then every played card except Pudding is discarded; Puddings stay with their owner until the end of the match.

**4. Turns**
- 4.1. In each turn all players choose at the same time.
- 4.2. A player who clicks a card is treated as Ready. The player can click any other card to change their selection, or click the selected card again to become Unready. The other players see who is ready, but not what they picked.
- 4.3. The turn ends when every connected player is Ready, or when the turn timer reaches 0. Then each player's selected card is played; a player with no selection plays a random card from their hand.
- 4.4. All chosen cards are revealed at the same time and placed face up in front of their owners.
- 4.5. Each player passes the rest of their hand to the next seat (the last seat passes to seat 1).
- 4.6. When a hand has one card left, it is played automatically after a 3-second pause.

**5. What each player sees**
- 5.1. Their own hand; everyone's face-up played cards for the round and their Puddings; how many cards are in each other hand; who is Ready; the timer; the scoreboard.
- 5.2. The scoreboard changes only at the end of each round.

**6. Scoring at the end of each round**
- 6.1. Nigiri: Egg 1, Salmon 2, Squid 3.
- 6.2. Wasabi: the next Nigiri the same player plays in the same round scores ×3 (Egg 3, Salmon 6, Squid 9). Each Wasabi triples one Nigiri. A Wasabi with no Nigiri after it scores 0.
- 6.3. Tempura: 5 points for each pair; a leftover single scores 0.
- 6.4. Sashimi: 10 points for each set of three; leftovers score 0.
- 6.5. Dumpling: 1 → 1, 2 → 3, 3 → 6, 4 → 10, 5 or more → 15.
- 6.6. Maki: each player adds up the rolls on their Maki cards. Most rolls: 6 points; if several tie for most they split 6 and nobody gets second place. Second-most rolls: 3 points, split among ties. A player with 0 rolls never scores Maki points.
- 6.7. Split points are divided and rounded down.

**7. End of the match**
- 7.1. After the last round, Pudding scores: most Puddings +6, fewest −6, each split among ties; with 2 players there is no −6; if everyone has the same number, nobody scores for Pudding.
- 7.2. Winner: highest total; if tied, more Puddings; if still tied, they share the win.
- 7.3. The results screen shows each player's placement, total, the points from each round and from Pudding, and the winners.
- 7.4. Saved for every player: games played +1; games won +1 for each winner (a shared win counts for all of them); total points + their score; highest score updated if beaten.
- 7.5. After the results screen (Back to room, or 15 seconds) everyone returns to the same room and the host can start another match.

**8. Disconnects and absent players**
- 8.1. A player whose connection drops stays in the match as away and plays a random card at once on every turn, so the game never waits for them.
- 8.2. A connected player who lets the timer run out gets a random card; nobody is kicked for being slow.
- 8.3. If the host disconnects during a match, the match continues; the room closes when it ends.
- 8.4. If fewer than 2 connected players remain, the match is cancelled: players see a message and return to the main menu, the match is recorded as Cancelled, and statistics do not change.

## 8. Decisions

Each line is settled. Reopen one only by agreement of both team members.

**Architecture and server**
- The server has one project per layer plus SushiGo.Domain for shared enums, as the professor suggested (standard 4.1). The client is `SushiGo.Client` in `Client\` (renamed 20/11/2026).
- `SushiGo.Domain` holds only enums used by two or more of Logic, DataAccess and Contracts: `RoomStatus`, `FriendshipStatus`, `CardType`. Classes such as `Deck`, `CardCatalog` and `Card` belong in SushiGo.Logic (moved 20/11/2026). The client never references Domain.
- The lobby before a match lives only in server memory (`LobbyRegistry` in SushiGo.Logic).
- Room operations use a duplex contract (`IRoomService` with `IRoomServiceCallback`). The client keeps one `RoomServiceClient` open while it is in a room (`RoomConnectionStore`); the server notifies the other players when someone joins or leaves. `RoomPlayer` carries `Username`, `FavoriteColor` and `AvatarId`.
- Every service operation has a try/catch boundary that rethrows `FaultException<ServiceFault>`, maps `EntityException` to `DatabaseUnavailable` and anything else to `Unexpected`; its work is in a private `Try<Operation>` method. One-way operations such as `LeaveRoom` catch and log everything (standard 15.5).
- Multi-step writes use `TransactionScope`, never `BeginTransaction`, so integration tests can roll back (standard 13.2).
- `Account.is_banned` was removed: bans are not in the requirements and there is no admin role.
- A room holds at most 4 players.
- The session (`Player` on the server, `SessionStore` on the client) keeps the favorite color and avatar from login; saving either updates both, so rooms show the new values without logging in again.
- The server class for a connected player is `Player` (it was `LoggedInPlayer`): the session, the lobby and the match all use it, and `MatchPlayer`, `RoomPlayer` and `ListedPlayer` share its root name (6.3). Only `FavoriteColor` and `AvatarId` have setters
- `CardDefinition` was renamed `Card` (cards are identical, so there is no separate card instance), `Root` became `Key` (it is the card's `text_key` and `image_key`) and `DefaultQuantity` became `Copies`. The contract members `SelectCard(cardKey)` and `RevealedCard.CardKey` changed with it, so the client needs Update Service Reference
- Friend requests (27/11/2026): one `Friendship` row per pair, kept unique by `UX_Friendship_Pair`. Sending a request to a player who already sent you a pending one accepts it instead of failing on the index. A declined request deletes its row, so either player can send a new one later. `FindFriends` still lists deactivated friends (accepted for now). `Friendship.RespondedAt` maps `responded_at` (it was `ReceivedAt` mapped to a column that does not exist). `FriendshipStatus.Declined` was removed because nothing writes it; removing a friend also deletes the row
- A visitor's AccountView shows `FriendshipActionsView` where the owner sees Log out. `GetPlayerProfile` returns `PlayerFriendshipStatus` (None, RequestSent, RequestReceived, Friends, seen from the viewer) and the button follows it: Add friend, Request sent (disabled), Accept request (with a Decline button next to it) or Remove friend (asks for confirmation). The operations are `SendFriendRequest`, `RemoveFriend` and `DeclineFriendRequest` in `IFriendshipService`, each with its status enum. The server checks that the other player exists, is verified, is not deactivated and is not the caller. Two requests at the same moment hit `UX_Friendship_Pair`; the `DbUpdateException` is caught and the existing row is answered instead. `GetPlayerProfile` now also hides unverified accounts, like the search
- Log-in lockout (27/11/2026): `LogInAttemptRegistry` (SushiGo.Logic.Accounts) counts wrong passwords per account ID and caller IP address in memory (the IP is read by the service from `RemoteEndpointMessageProperty`, so the client cannot fake it). After `AccountRules.MaxFailedLogInAttempts` (5) within `FailedLogInWindowMinutes` (15), `LogIn` returns `LogInStatus.TooManyAttempts` for `LogInLockMinutes` (15) without checking the password; a correct password clears the count. The username and the email share one count. A lock only blocks the PC that failed, so nobody can lock another player out from their own PC. Known trade-offs: an attacker with many IP addresses gets 5 attempts per address, players behind one shared public IP share a count, and a server restart clears the counts. `LogIn` now has the 15.5 fault boundary
- Verification code protection (27/11/2026): a new code can be asked for only `VerificationRules.ResendCooldownSeconds` (60) after the last one, per account, so it protects the victim's inbox; the send time is `ExpiresAt` minus `CodeLifetimeMinutes`, so no column was added. `ResendVerificationCode` returns `ResendVerificationCodeStatus` (Sent, TooSoon, EmailFailed) instead of `bool`, and still answers Sent for unknown or verified accounts. Each guess first takes an attempt with one `UPDATE ... WHERE failed_attempts < 5` (`VerificationCodeDao.TryAddAttempt`), so guesses sent at the same time cannot pass the limit. A new code still resets the count; with the cooldown that allows 5 guesses per minute, about 70 days on average for 1,000,000 codes. The code logic lives in `SushiGo.Services.Accounts.AccountVerifier`; `VerifyAccount` and `ResendVerificationCode` now have the 15.5 fault boundary
- Registration limit (27/11/2026): one IP address can create `AccountRules.MaxRegistrationsPerIpAddress` (2) accounts per `RegistrationWindowHours` (24), so the server cannot be used to send verification emails to strangers. Only registrations that pass every check count. `RegistrationLimiter` (SushiGo.Logic.Accounts) is an instance class held in a static field of the service, so its tests create their own limiter instead of sharing static state. `Register` returns `RegistrationStatus.TooManyRegistrations` and now has the 15.5 fault boundary. The caller IP comes from `CallerAddress.GetIpAddress()` (SushiGo.Services), shared with the log-in lockout
- Room invitations (27/11/2026): an empty `PlayerSlotView` is a button with a + and raises `InviteRequested`. RoomView then shows `InviteFriendsView` in an overlay the size of the game settings panel, listing the player's friends (`GetFriends`) with an "Invite to game" button. Every player in the room can open it. The avatar and username of a listed player are one shared control, `Views\Shared\ListedPlayerView`, used by the side panel and by the invite list. The copied-code popup timer moved to `Views\Shared\TimedPopup` to keep RoomView.xaml.cs under 300 lines
- Sending invitations: `InviteToRoom(username)` (IRoomService, uses the room session) only invites accepted friends who are not already in the room, while the room is joinable (not full, match not started). `RoomInvitationRegistry` (SushiGo.Logic.Lobbies) keeps them in memory for `GameRules.RoomInvitationLifetimeSeconds` (60); the same invitation cannot be sent twice while it is pending, and invitations to rooms that closed, filled up or started are not shown. The server sends `SecondsLeft` instead of a time because the PCs' clocks can differ, and the client removes each row when its time runs out. The invite button turns gray and reads Invited after it works
- Another player's profile comes from `GetPlayerProfile` (`IProfileService`), which never sends the email: the server decides what a visitor sees (standard 15.4).
- Email settings (Gmail sender and app password) live in `SushiGo.Host\MailSettings.config`, which is git-ignored and shared privately.

**Logging**
- log4net 3 replaces Serilog. Server log `logs\server.log` plus the console; client log `logs\client.log` shared with `MinimalLock`; files roll at 5 MB with five backups; INFO when delivered, DEBUG while developing (standard 11.1).
- Logic and DataAccess never log; the place that handles an exception logs it once (standard 10.6, 11.4). Passwords, hashes, tokens, codes, emails and connection strings are never logged (standard 11.5).

**Client**
- One `MainWindow`; every screen and embedded control is a `…View` UserControl switched through `ViewNavigator.Show` (standard 14.1). Dialogs that ask for input are overlays; `MessageBox` only for single-OK messages.
- All player text comes from `Strings.resx` / `Strings.es.resx` with the same keys in both; views use `xmlns:resources` (standard 14.2).
- The client has a test project, SushiGo.Client.Tests, as the professor suggested; its tests are optional (standard 12).
- `StatisticsView` is the statistics screen (opened from the side panel); `ProfileStatsView` is unused and is deleted (19/11/2026).
- `PlaytestView` was removed (20/11/2026); the match screen will be fed by the server.
- `AccountView` follows Serp's sketch (19/11/2026): avatar, username, email "(only you can see this)", statistics in the order Games played, Wins, Highscore, Total score, and the favorite color as the card's border only. It has two modes: owner (own account; email, edit pencil and Log Out visible) and visitor (another player's profile; none of those). Visitor mode will host Add/Remove Friend.
- Profile editing is in `AccountSettingsView`, an overlay opened by a pencil that fades in over the avatar: Change avatar (5×5 picker, select then Save), Change color (free `#RRGGBB`), Change password (shown disabled until it is built).
- The side panel shows the favorite color as the border of the avatar frame; the username has no colored badge (Serp, 19/11/2026). The favorite color also shows on AccountView, lobby slots and search results.
- Avatars: 25 images cut from `profile_pictures.png` (numbered row by row), shown in the side panel, AccountView, Statistics, the friends list, the search results and the lobby slots (inside a circle of the player's color, replacing the silhouette).
- MainMenuView anchors the menu to the left edge and the side panel to the right edge when the window is resized (one Viewbox per edge).
- Below the profile buttons, the side panel has three tabs: Friends (selected by default), Requests and Room Invites. Friends reloads `GetFriends` when clicked. Requests and Room Invites come from `GetNotifications` (IProfileService), which returns the pending friend requests (from active accounts) and the room invitations in one call; the panel asks for it when it loads, when one of those tabs is clicked and every 15 seconds while it is shown (`NotificationWatcher`). `GetFriendRequests` was removed because `GetNotifications` replaced it. `RequestIndicator` and `RoomInviteIndicator` (small brand-red dots on the tabs) show when the list has something, and `NotificationIndicator` (a bigger dot on the avatar square) shows when either does. A room invitation row is the `ListedPlayerView` of the player who sent it, the room code and a Copy button; the player pastes the code in the join box (joining from the invitation is not built yet)
- Player search runs on Enter in the side panel's search box; results replace the selected tab's list until the box is cleared, Esc is pressed or a tab is clicked. The friends list and the results use one row template (avatar on a circle of the player's favorite color, then the username), and clicking a row opens that player's AccountView in visitor mode. Search results are not marked as friends; when friend requests exist, the relationship will be added as a status, not a boolean. Sending friend requests is a later feature.
- In the side panel, `SearchInput` is made read-only during the search call instead of disabled (standard 14.4), because the panel stays open only while something inside it has keyboard focus or the mouse is over it.

**Data and naming**
- Data contracts have no Dto suffix, at the professor's request: they are named after the data they carry (`LogInResult`, `RoomPlayer`). When a data contract shares its name with an entity or a DAO model, the Services file that uses both gives the entity or model a using alias that adds its kind (`ProfileStatsEntity`).
- New profiles start with favorite color `#2A9D8F` and avatar 1, set by `AccountDao.CreateAccount`; registration asks for neither.
- The favorite color is free `#RRGGBB` input, not a palette. Client and server check only the format, the same as the database CHECK (`ProfileRules.FavoriteColorPattern`, with a copy in AccountView); it is saved in upper case. Changing it also updates the player's session, so the next room shows it without logging in again.
- `UpdateFavoriteColor` belongs to `IProfileService` (profile customization) and `SearchPlayers` to `IFriendshipService` (it feeds friend requests). A search is checked with `AccountValidator.IsValidUsername` (3 to 30 characters, same pattern as registration; the 3 is copied in ProfileSidePanelView) and returns at most `AccountRules.MaxSearchResults` (6). `ProfileRules` only holds the favorite color and avatar rules.
- `RegistrationRules` and `RegistrationValidator` were renamed `AccountRules` and `AccountValidator`, because login, search and profile lookup use the username rules too. `IsValidSearchQuery` was deleted because it repeated `IsValidUsername`.
- `SushiGo.Server.Tests\Logic\Accounts` tests `AccountValidator`, `ProfileValidator`, `VerificationCodeGenerator` and `SessionRegistry` (section 12: every Logic method with behavior has a test). `PasswordHasher` has none because it only calls BCrypt.
- `UpdateAvatar` and `GetPlayerProfile` belong to `IProfileService`. Avatar numbers are 1 to `ProfileRules.AvatarCount` (25), checked by the client, the server and the database CHECK.
- Operations whose only expected outcome is the data itself return it directly, without a `…Result`/`…Status` pair (professor's review, 25/11/2026; standard 10.1 asks for a status only for expected outcomes): `SearchPlayers` returns `List<ListedPlayer>` (an invalid query returns an empty list; the client checks the same length and pattern first and shows `InvalidSearchMessage`), and `GetPlayerProfile` returns `PlayerProfile`, or null when the username is not valid or no active player has it. `SearchPlayersResult`, `SearchPlayersStatus`, `PlayerProfileResult` and `PlayerProfileStatus` were deleted.
- Server and client classes are grouped in folders by feature (25/11/2026; standard 4.1, 6.9, 14.1 and 15.6 updated): `SushiGo.Logic` has `Accounts\` (sessions and the registration, profile and verification rules), `Cards\`, `Lobbies\` and `Matches\` (matches and scoring), with `GameRules` at its root; `SushiGo.DataAccess\Models\` holds the classes the DAOs take or return; `SushiGo.Services` has `Rooms\` (`RoomCallbackRegistry`, `RoomContractMapper`) next to `Matches\`, and registries of WCF callbacks live there because Logic cannot use WCF (15.6); `VerificationCode` has no `purpose` column or `VerificationPurpose` enum, because the account's `is_verified` flag already says what its single code is for: a verified account has no code (it is deleted when the account verifies) and verifying a verified account never reads one, so a future password change can reuse the same table (professor's review preparation, 25/11/2026; the database must be rebuilt, see README); `SushiGoService.Verification.cs` was merged into `SushiGoService.Account.cs`, because its operations belong to `IAccountService` (7.7); `Contracts\` stays flat, because the data contracts have no explicit `Namespace` and moving them would change the WCF wire names. The test project mirrors Logic (`Logic\Lobbies\`, `Logic\Matches\`). On the client, `Assets\`, `Converters\` and `Navigation\` and `ServiceErrorReporter` (which shows messages and navigates, so it is UI code) moved to `Views\Shared\`; `ProfileSidePanel` was renamed `ProfileSidePanelView` (14.1) and moved with `AccountView` and `StatisticsView` to `Views\Profile\`; `Client\changelog.txt` moved to `readMe\`. `GetFriends` and `SearchPlayers` both return the same `ListedPlayer` contract (username, favorite color, avatar ID), so friends and search results are displayed identically; `FriendSummary`, `FoundPlayerSummary`, `Friend`, `FoundPlayer` and the `IsFriend` flag were deleted (25/11/2026). In DataAccess, one `PlayerSummary` (profile ID, username, favorite color, avatar ID) is returned by `FindFriends`, `FindPlayers` and `FindPlayerProfile`; it replaced `ListedPlayerSummary` and `PlayerProfileSummary`. The profile ID stays on the server: `ListedPlayer` and `PlayerProfile` do not carry it, and the service uses it only to read statistics. `AccountSummary` stays separate because it holds the email. Standard 6.3 allows this: when one model feeds several data contracts, each contract keeps the root in its name (`PlayerSummary` feeds `ListedPlayer` and `PlayerProfile`).
- Player search matches any part of the username, is case-insensitive through the database collation, and excludes the caller and deactivated accounts.
- A method that only passes its work to a library, such as `PasswordHasher.IsPasswordMatch`, needs no unit test.

**Scope**
- Chat is not stored: messages, including system messages such as a player being kicked, travel through WCF callbacks and live only while the room exists.
- Message reporting is out of scope; there is no Message or MessageReport table.
- Restoring matches after a server crash is deferred to the end of the project.
- The game uses the 11 cards in section 7.2.
- After a schema change the database is rebuilt with `backup_and_drop_database.sql`, `create_tables.sql` and `restore_database.sql` (README), keeping accounts, profiles, statistics and friendships. There is no migration tool.

## 9. Pending decisions

- **Card catalog in the database:** the `CardType` values (one per card behavior), `base_value` of each card, and the script that fills the `Card` table. `CardType` goes in SushiGo.Domain (standard 4.1 names it); the rest of the Domain move is done.
- **Verification codes in the database:** the recorded design kept codes only in server memory and created accounts only after confirmation. Leslie built it with `Account.is_verified` and a `VerificationCode` table instead (19/11/2026), which survives a server restart and is ready for password change. Both team members should confirm this design so section 5 is final.
- **Entity Framework in SushiGo.Services:** standard 15.5 catches `EntityException`, which only exists in EntityFramework.dll, so Services now installs Entity Framework 6.5.2 (19/11/2026). Standard 4.1 does not list it in the Services row. Either both team members agree to add it to 4.1, or the gap is accepted.
- **Session color, avatar and standard 15.6:** changing the favorite color or the avatar writes `Player` without a lock while `LobbyRegistry` can read it. Decide whether to move the change into a `SessionRegistry` method under a lock.
