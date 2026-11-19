# SushiGo — Claude Handoff Notes

This file is for Claude, read at the start of every chat. It holds **where the work stands, what still differs from the coding standard, how to work with the team, and the procedures that avoid known mistakes**. Design and decisions are in `PROJECT_NOTES.md`; code rules are in the coding standard (Revision 7). Chats restart often and have nothing but the project folder, so this file is written to be acted on without earlier context.

Last updated: 19/11/2026, after the favorite color and player search session (commit `201a8aa`). The facts in sections 3–5 were checked against the disk on 19/11/2026.

---

## 0. Start of every chat

1. Read this file, then `PROJECT_NOTES.md`. For the standard, read the sections the task touches plus Appendix B (review checklist). The .docx in `readMe` is the copy to read on disk; check that its title page says **Revision 7**. If it still says Revision 6, the export has not been done yet: read the Google Doc (section 8.6) instead.
2. Check the disk before trusting these notes. Serp and Leslie both push between chats:
   - `git status` and `git log --oneline -10` (last commit seen here: `201a8aa Color, Amistades y Busqueda de jugadores`, 19/11/2026);
   - list the folders of section 3 and compare.
   When the disk and these notes differ, the disk is right: work from it and fix the notes.
3. If the user has not said what to do, propose the next unchecked item of section 6.
4. Before ending a session that changed anything, update sections 3–7 and the session log (section 9), and add any new decision to `PROJECT_NOTES.md`.

## 1. How Serp wants to work

- Serp is learning C#, WPF, WCF and EF6 for the first time, coming from Java (Swing/JavaFX, JDBC DAOs). Java comparisons help: `using` ≈ try-with-resources, `:` ≈ extends/implements, `Guid` ≈ `UUID`, proxy ≈ RMI stub, C# `event` ≈ a Swing listener list, `?.` ≈ `if (x != null)`.
- Step by step: explain every new keyword and line, then stop at a checkpoint (build, run, test) before the next step.
- Complete files, not fragments. No comments in code except `// TODO:` and `// FIXME:` (standard 9).
- Read the request literally:
  - a question gets an answer, with no changes;
  - "review", "analyze" or "what should we change" gets a list of proposals (keep / change / omit), with no changes; Serp picks, then says "implement";
  - "show me the code" or "write the code (don't implement)" means full files in the chat;
  - "write them", "make the changes", "implement" or "add …" means Claude writes into the project.
- Cite every rule by its section number in Revision 7.
- The standard is **permissive**: rules have no must/should levels. Do not reintroduce rule levels or ask about them.
- Before suggesting the next step, check what Serp actually wrote. Visual Studio often leaves project files unsaved; ask for `Ctrl+Shift+S` before reviewing.
- Team: **Serp** (lobby, WCF rooms, server) and **Leslie** (views and styling, statistics). Leslie's layouts win on looks; logic stays as designed. Renames of Leslie's files are agreed with her first.
- Inconsistencies between the code and the standard cost points in the final review. When something is unclear, look it up in the standard and in the code rather than guess.

## 2. Environment and how to run

- Project on Serp's PC: `C:\Users\germa\Desktop\Sushi-Gov3`, reached through the device bridge (`$HOME/mnt/Sushi-Gov3` in the device shell).
- Database: SQL Server Express `localhost\SQLEXPRESS`, Windows Authentication, database `sushi_go_db`. Create it with `Server\dbScripts\create_tables.sql`, then `insert_test_users.sql`. Test users `test1`–`test4` (emails `testN@example.com`) share one password that Serp knows; the script holds only its BCrypt hash.
- WCF:
  - base address `net.tcp://localhost:8090/SushiGoService`, binding `SushiGoTcpBinding` with `<security mode="None"/>`;
  - endpoints `AccountService`, `RoomService` (duplex), `ProfileService`, `FriendshipService`, `mex`;
  - `includeExceptionDetailInFaults="false"` in the Host `App.config` (standard 15.5); keep it false.
- Client service reference: namespace `SushiGov3.SushiGoServer` (becomes `SushiGo.Client.SushiGoServer` after the rename). Run Update Service Reference with the server running after every contract change. **Every update re-adds `<identity>` blocks and may change security in the client `App.config`**: delete the `<identity>` blocks and keep `<security mode="None">` on every binding. Then rebuild the whole client and grep for type names that changed.
- Run order: server solution with Ctrl+F5, then the client with F5.

### Setup, running and the two-PC test

These steps are for people and live in `README.md` (repo root): new-PC setup, run order, daily git workflow, Update Service Reference cleanup, the two-PC test and its connection troubleshooting. Point the user there instead of repeating them, and keep README.md correct when paths, names or scripts change. Standard 4.1 lists README.md at the root, so it is never deleted.

## 3. Code on disk (checked 19/11/2026)

Arrows (→) mark what must change to match standard 4.1. Everything else already matches its location.

```
Sushi-Gov3/                         git root: README.md, profile_pictures.png (→ add .editorconfig);
│                                     Gameplay Phases.txt (Serp's match-phase draft, untracked)
├─ readMe/                          PROJECT_NOTES.md, CLAUDE_NOTES.md, Coding_Standard_…docx (still Revision 6 → export Rev 7)
├─ SushiGo.Domain/                  → Server\SushiGo.Domain; holds Deck, CardCatalog, CardDefinition (→ SushiGo.Logic);
│                                     in the client's .slnx, referenced only by the client (→ no client reference)
├─ Server/SushiGo.Server.slnx       DataAccess, Host, Logic, Services (→ add Domain, SushiGo.Server.Tests)
│  ├─ SushiGo.Host/                 Program.cs (opens ServiceHost, Console.WriteLine), App.config (WCF, connection string)
│  ├─ SushiGo.Services/             SushiGoService.Account/Friendship/Profile/Room.cs, FaultFactory, RoomCallbackRegistry
│  │  │                             packages.config: EntityFramework 6.5.2 (only for EntityException, see section 7)
│  │  └─ Contracts/                 IAccountService, IFriendshipService, IProfileService, IRoomService, IRoomServiceCallback,
│  │                                LogInResult/Status, RegistrationStatus, PlayerAccount, Friend, ProfileStats,
│  │                                CreateRoomResult/Status, JoinRoomResult/Status, RoomPlayer, ServiceFault, ServiceErrorCode,
│  │                                UpdateFavoriteColorStatus, SearchPlayersResult/Status, FoundPlayer
│  │                                (→ add Notifications\ and Settings\ with email verification)
│  ├─ SushiGo.Logic/                GameRules, RegistrationRules, RegistrationValidator, ProfileRules, ProfileValidator,
│  │                                PasswordHasher, SessionRegistry, LoggedInPlayer, RoomCodeGenerator, Lobby,
│  │                                LobbyRegistry, JoinLobbyStatus
│  ├─ SushiGo.DataAccess/           SushiGoContext; AccountDao, FriendshipDao, ProfileDao, ProfilePictureDao, ProfileStatsDao;
│  │                                models AccountCredentials, AccountSummary, NewAccount, FriendSummary, FoundPlayerSummary,
│  │                                ProfileStatsSummary
│  │  └─ Entities/                  Account, Profile, ProfilePicture, ProfileStats, Friendship, Room;
│  │                                RoomStatus, FriendshipStatus (→ SushiGo.Domain)
│  └─ dbScripts/                    create_tables.sql, insert_test_users.sql
└─ SushiGov3/SushiGov3.slnx         → Client\SushiGo.Client.slnx
   └─ SushiGov3/                    → Client\SushiGo.Client, namespace SushiGo.Client.*
      ├─ App.xaml(.cs)              (→ log4net setup and global handler)
      ├─ Views/                     MainWindow, ViewNavigator, LogInMenuView, RegisterMenuView, MainMenuView, AccountView,
      │                             RoomView, PlayerSlotView, StatisticsView, ProfileStatsView (unused → delete, A10), PlaytestView,
      │                             ProfileSidePanel (→ …View), CardResources;
      │                             orphans not in the csproj: RegisterMenu.xaml(.cs)
      ├─ ServiceAccess/             SessionStore, ServiceClientCloser, ServiceErrorReporter, RoomConnectionStore,
      │                             RoomServiceCallback; orphan Session.cs (old duplicate of SessionStore)
      ├─ Localization/              LanguageManager
      ├─ Resources/                 Icons.xaml; Images/Artwork (one .jpeg per card root), Images/Icons
      ├─ Properties/                Strings.resx, Strings.es.resx, Strings.Designer.cs, Resources.resx
      └─ Connected Services/        SushiGoServer (generated)
```

Service operations (10 request-response, 1 one-way):

| Contract | Operations |
|---|---|
| IAccountService | `LogIn(identifier, password)`, `Register(username, email, password)`, `GetAccount(token)`, `LogOut(token)` |
| IFriendshipService | `GetFriends(token)`, `SearchPlayers(token, username)` |
| IProfileService | `GetStatistics(token)`, `UpdateFavoriteColor(token, favoriteColor)` |
| IRoomService (duplex) | `CreateRoom(token)`, `JoinRoom(token, roomCode)` (initiating); `LeaveRoom()` (one-way, terminating) |
| IRoomServiceCallback | `NotifyPlayerJoined(RoomPlayer)`, `NotifyPlayerLeft(username)`, `NotifyRoomClosed()` (all one-way) |

Every request-response operation declares `[FaultContract(typeof(ServiceFault))]`. `UpdateFavoriteColor` and `SearchPlayers` are the only ones already in the Revision 7 shape (15.5 boundary + private `Try<Operation>`).

## 4. Feature status

| Feature | Status |
|---|---|
| Login / logout | Done. Username or email; token in `SessionRegistry`, kept by the client in `SessionStore`. `LogOut` removes the token |
| Registration (v1) | Done, without email verification |
| Main menu | Done (Leslie's layout). Play shows Create Room and a Join Room code box (Enter joins) |
| Account view, profile side panel | Done (`GetAccount`). Change Avatar and Change Password buttons have no handler yet |
| Favorite color | Done 19/11/2026 (`UpdateFavoriteColor`): Change Color in AccountView opens `FavoriteColorOverlay`. Manual checkpoint not reported yet |
| Player search | Done 19/11/2026 (`SearchPlayers`) in ProfileSidePanel. Manual checkpoint not reported yet; test `t_st` (section 7) |
| Friends list | Read-only list done (`GetFriends`, `FriendshipDao.FindFriends`). No requests, accept or remove yet |
| Statistics | Done (`GetStatistics` → `StatisticsView`) |
| Lobby: create, join by code, leave, live slots, host/guest controls | Works; `RoomView(roomCode, players, isHost)` with `PlayerSlotView` |
| Playtest screen | Local card-drawing test (`PlaytestView`); not connected to the server |
| Faults | Contracts and `FaultFactory` exist. Only `UpdateFavoriteColor` and `SearchPlayers` have the try/catch boundary; the other 8 operations do not (A6) |
| Logging, global handlers | **Not started.** `Console.WriteLine` in Program.cs and SushiGoService.Room.cs; TODOs mention Serilog |
| Unit tests | **No test project** |
| Email verification, password change, profile picture, friend requests/invitations, kick, chat, custom rules, match, end screen | Not started. Match phases: first draft in `Gameplay Phases.txt`, reviewed 19/11/2026 (PROJECT_NOTES section 9) |

## 5. How the existing features work

**Session**
- `LogIn` checks the credentials (`AccountDao.FindCredentials`, `PasswordHasher.PasswordMatches`) and returns a token from `SessionRegistry.Register(LoggedInPlayer)`. Every later call sends that token; an unknown token throws the `SessionExpired` fault and `ServiceErrorReporter` sends the client back to login.

**Lobby, server**
- `LobbyRegistry` (Logic): static `Dictionary<string, Lobby>` guarded by `lock (lobbiesLock)`. `TryCreateLobby(host, out lobby)`, `JoinLobby(player, code, out lobbyPlayers)` → `JoinLobbyStatus` (Success, LobbyNotFound, LobbyFull, AlreadyInLobby), `LeaveLobby(profileId, out isLobbyClosed)` → remaining players; when the host leaves, the lobby is removed and `isLobbyClosed` is true.
- `Lobby`: players in join order (host first), `MaxPlayers`, `TotalRounds`, `TurnTimeSeconds` (defaults from `GameRules`), `IsFull`.
- `SushiGoService.Room.cs`: keeps the caller in the per-session field `roomPlayer`; registers the caller's callback in `RoomCallbackRegistry` (static `ConcurrentDictionary<int, IRoomServiceCallback>`; `Notify` drops callbacks that throw `CommunicationException`, `TimeoutException` or `ObjectDisposedException`, without logging yet); notifies the others after a join or leave.
- Statuses sent to the client: `CreateRoomStatus` (Success, AlreadyInRoom), `JoinRoomStatus` (Success, RoomNotFound, RoomFull, AlreadyInRoom).

**Lobby, client**
- `RoomConnectionStore` keeps one `RoomServiceClient` and its `RoomServiceCallback` open while the player is in a room; `CreateClient()` opens it, `Close()` closes it.
- `RoomServiceCallback` turns each callback into a C# event: `PlayerJoined(RoomPlayer)`, `PlayerLeft(string)`, `RoomClosed`.
- `RoomView` subscribes in its constructor and unsubscribes on leave or room closed; on `RoomClosed` it shows `RoomClosedMessage` and returns to the main menu. Callbacks arrive on the UI thread because the client is created in a UI handler (standard 14.4).
- `MainMenuView`: Create → `RoomView(code, players, isHost: true)`; Join → `RoomView(CODE, result.Players, isHost: false)`.

**Favorite color**
- Server: `TryUpdateFavoriteColor` trims, checks `ProfileValidator.IsValidFavoriteColor` (`ProfileRules.FavoriteColorPattern`, the same as the database CHECK), saves the value in upper case with `ProfileDao.UpdateFavoriteColor`, and sets `player.FavoriteColor` on the session's `LoggedInPlayer`, so the next `CreateRoom`/`JoinRoom` shows the new color without logging in again. Invalid input returns `UpdateFavoriteColorStatus.InvalidColor`.
- Client: `ChangeColorButton` (Leslie's) opens `FavoriteColorOverlay` in AccountView, filled with the current color. `FavoriteColorPreviewBar` shows the color while the text is valid. AccountView keeps its own `FavoriteColorPattern` and checks before calling. While the overlay is open, the controls behind it are disabled and Save/Cancel become `IsDefault`/`IsCancel`. On success the card is repainted and the overlay closes.

**Player search**
- Server: `TrySearchPlayers` trims and checks `ProfileValidator.IsValidSearchQuery` (length `ProfileRules.MinSearchQueryLength` (3) to `RegistrationRules.MaxUsernameLength`, `UsernamePattern`); otherwise `SearchPlayersStatus.InvalidQuery`. `FriendshipDao.FindPlayers(profileId, username, maxResults)` uses `Username.Contains` (no `ToLower()`), excludes the caller and deactivated accounts, orders by username, `Take(ProfileRules.MaxSearchResults)` (6), and projects username, color and `IsFriend` (accepted friendship either way). No avatars.
- Client: Enter in `SearchInput` searches; below `MinSearchQueryLength` (client copy, 3) it shows `SearchTooShortMessage` without calling. Results go in `SearchResultsItemsControl` (color strip, username, green "Friend" tag) with `SearchMessage`; the friends list and `FriendsMessage` are hidden. Esc or an empty box brings the friends list back. During the call `SearchInput.IsReadOnly` is true instead of disabled, because the panel stays open only while the mouse is over it or `SearchInput` has focus; Enter and Esc are ignored meanwhile.

**Client errors today**
- Views catch `FaultException<ServiceFault>` and `CommunicationException` around service calls but do not log, because logging does not exist yet. The new calls in AccountView and ProfileSidePanel already use the 10.2 shape (fault, then one filtered catch for `CommunicationException`/`TimeoutException`) with log4net TODOs.

## 6. Work plan

Do the phases in order. Phase A makes the code match Revision 7; it comes first because every later feature would otherwise be written in the old shape and need fixing twice. Inside Phase A the order matters: the renames change namespaces in every file, so they go before the edits that touch many files. Tick items here when done.

### Phase A — make the code match Revision 7

- [ ] **A1. Clean starting point.** Pending changes were committed in `201a8aa` (19/11/2026); login opens `MainMenuView` again and `PlaytestView` has its own button on the login screen. Still to do: export Revision 7 over the .docx (it still says Revision 6), and commit or ignore `Gameplay Phases.txt`. README.md was rewritten on 18/11/2026 for the current layout (dbScripts, `SushiGov3` client paths).
- [ ] **A2. Rename the client (4.1, 6.9, 14.2).** Do this when Leslie has no uncommitted work, and tell her to pull and reopen. Steps in section 8.3.
- [ ] **A3. SushiGo.Domain (4.1, 6.8).**
  - Move `SushiGo.Domain\` to `Server\SushiGo.Domain\`; add it to `SushiGo.Server.slnx`; remove it from the client solution and the client's references.
  - Move `Deck`, `CardCatalog` and `CardDefinition` to SushiGo.Logic (namespace `SushiGo.Logic`). Resolve `PlaytestView` first (PROJECT_NOTES Pending decisions).
  - Move `RoomStatus` and `FriendshipStatus` from `DataAccess\Entities` to Domain (namespace `SushiGo.Domain`), add `[DataContract]` and `[EnumMember]`, keep `: byte` and the explicit values. Add `CardType` when its values are decided.
  - Project references: Logic → Domain, DataAccess → Domain, Services → Domain. Domain references only `System.Runtime.Serialization`.
- [ ] **A4. log4net (11, 11.1–11.5).**
  - NuGet `log4net` 3.x in SushiGo.Host, SushiGo.Services and the client.
  - `log4net.config` (Copy if newer) in the Host and the client: server `logs\server.log` plus console; client `logs\client.log` with `MinimalLock`; RollingFileAppender, 5 MB, 5 backups; layout `%date %-5level %logger - %message%newline%exception`; level DEBUG while developing.
  - `Program.Main` and `App.OnStartup`: `XmlConfigurator.Configure(...)` as the first statement; `LogManager.Shutdown()` at the end (`OnExit` in the client).
  - One `private static readonly ILog logger = LogManager.GetLogger(typeof(X));` per class that logs; `SushiGoService` declares it in one partial file only (use `SushiGoService.Account.cs`).
  - Replace every `Console.WriteLine` with `logger.Info` (Program.cs, SushiGoService.Room.cs) and delete the Serilog TODOs. Info for login, room created or joined, match started or ended.
  - `RoomCallbackRegistry`: log `Warn` when it drops a callback (15.3).
  - Client: log in every catch block (10.2 example) and resolve the TODOs in `RoomView.xaml.cs`.
  - Replace every `// TODO: Log this error with log4net (Phase A4).` added on 19/11/2026: two catch blocks each in `SushiGoService.Profile.cs` (`UpdateFavoriteColor`) and `SushiGoService.Friendship.cs` (`SearchPlayers`), where the catch needs an `ex` variable; two each in `AccountView.xaml.cs` (`UpdateFavoriteColorAsync`) and `ProfileSidePanel.xaml.cs` (`SearchPlayersAsync`).
- [ ] **A5. Global handlers (10.6).** Host: `AppDomain.CurrentDomain.UnhandledException` → `logger.Fatal`. Client `App`: `DispatcherUnhandledException` → `logger.Error`, `MessageBox.Show(Strings.UnexpectedErrorMessage)` (the key exists), `e.Handled = true`.
- [ ] **A6. Fault boundaries (15.5, 6.5).**
  - Server: each of the 8 older request-response operations (`UpdateFavoriteColor` and `SearchPlayers` already have it) becomes `try { return Try<Operation>(…); }`, then `catch (FaultException<ServiceFault>) { throw; }`, `catch (EntityException ex)` → log Error and `DatabaseUnavailable` (only operations that touch the database), and `catch (Exception ex)` → log Error and `Unexpected`. The public method holds only the boundary. `LeaveRoom` catches `Exception`, logs Error and never rethrows.
  - Client: each service call catches `FaultException<ServiceFault>` first (log, `ServiceErrorReporter.Report`), then `catch (Exception ex) when (ex is CommunicationException || ex is TimeoutException)` (log, `ServerConnectionErrorMessage`), and closes the proxy with `ServiceClientCloser.Close` in `finally` (10.2, 10.5).
- [ ] **A7. `.editorconfig` (Appendix A).** Copy Appendix A exactly to the repo root, run Code Cleanup on both solutions, fix what it reports, and check the 120-character lines (7.1).
- [ ] **A8. SushiGo.Server.Tests (12).**
  - "Unit Test Project (.NET Framework)", .NET Framework 4.8; NuGet MSTest.TestFramework and MSTest.TestAdapter 3.8+, EntityFramework; reference `System.Transactions`; App.config with the Host's connection string; folders `Logic\`, `DataAccess\`, `Services\`.
  - Required unit tests (every public Logic method with behavior): `RegistrationValidator`, `ProfileValidator`, `Lobby`, `LobbyRegistry` (clean the static registry after each test, 12.6), `SessionRegistry`, `Deck` once it is in Logic. Not needed: `GameRules`, `RegistrationRules`, `ProfileRules`, `PasswordHasher` (only calls BCrypt).
  - `ProfileValidator` cases with `[DataRow]` (12.5): `IsValidFavoriteColor`: `#2A9D8F` and `#2a9d8f` true; `2A9D8F`, `#2A9D8`, `#2A9D8F0`, `#GGGGGG` and null false. `IsValidSearchQuery`: `tes` and 30 characters true; `te`, 31 characters, `te st`, `te-st` and null false.
  - `RoomCodeGenerator.GenerateCode()` uses a static `RandomNumberGenerator`; test its length and allowed characters, or pass the generator as a parameter (12.8).
  - Names `<Method>_<Scenario>_<ExpectedResult>`, Arrange/Act/Assert separated by blank lines (12.3, 12.4). Integration tests are optional: `[TestCategory("Integration")]`, inside a `TransactionScope` that is never completed.
  - SushiGo.Client.Tests appears in 4.1; create it (it may stay small) so the structure matches.
- [ ] **A9. Database script (13.3).** `CREATE DATABASE sushi_go_db COLLATE Latin1_General_CI_AS;` in `create_tables.sql`.
- [ ] **A10. Client cleanup (14.1, 14.2, 6.10).**
  - Delete the orphans `Views/RegisterMenu.xaml(.cs)` and `ServiceAccess/Session.cs` (check the csproj first).
  - Rename `ProfileSidePanel` → `ProfileSidePanelView` (file, class, csproj, the `<views:ProfileSidePanel>` usage in MainMenuView.xaml). Agree with Leslie.
  - `xmlns:p` → `xmlns:resources` and every `p:Strings.` → `resources:Strings.` in LogInMenuView, MainWindow, ProfileStatsView and RegisterMenuView.
  - Resource key `PlayButton` → `PlayButtonText` (both .resx, Strings.Designer.cs, usages).
  - Delete the template entries `Name1`, `Color1`, `Bitmap1`, `Icon1` from Strings.resx, Strings.es.resx and Resources.resx; delete Resources.resx too if nothing uses it.
  - Delete `ProfileStatsView` (decided 19/11/2026: `StatisticsView` stays); tell Leslie.
- [ ] **A11. Checklist pass.** Go through Appendix B for every file: one type per file and file name, using order, members order (7.7), method size and complexity (8), no comments other than TODO/FIXME (9), files under 300 lines.
- [ ] **A12. Email verification or the standard.** Build email verification with `Notifications\` and `Settings\` (4.1, 5), or agree to remove those folders from the standard (PROJECT_NOTES Pending decisions).

### Phase B — features, after Phase A

1. Disconnects without `LeaveRoom` (section 7): server subscribes to the caller's channel `Faulted`/`Closed` in Create/Join and runs the leave logic, logging Warn; client calls `LeaveRoom` and closes the duplex client when `MainWindow` is closing.
2. Room: host edits the rules (limits in `GameRules`); start the match; kick; chat; friend invitations.
3. Match: dealing, turns, scoring per the card table in PROJECT_NOTES 7.2, end-of-match screen, saving `Room`, `Player`, `ProfileStats` in one `TransactionScope`.
4. Accounts: email verification (`PendingRegistrationStore`, Gmail SMTP), password change, profile customization (color, picture), friend requests.

## 7. Known problems

- **Disconnects:** closing the window or a crash leaves the player in the lobby, and the others never get `NotifyPlayerLeft`. Nothing handles `Faulted`/`Closed` yet (Phase B1).
- **Uncommitted on 19/11/2026:** `ProfileRules.MaxSearchResults` changed from 10 to 6 by Serp; `Gameplay Phases.txt` untracked.
- **Search wildcard not verified:** `_` is valid in usernames and is a wildcard in SQL `LIKE`. If searching `t_st` returns `test` players, EF6 is not escaping it in `FindPlayers`; fix it there.
- **Shared state (15.6):** `TryUpdateFavoriteColor` writes `LoggedInPlayer.FavoriteColor` without a lock, while `LobbyRegistry` reads the same object. A reference write is atomic, but 15.6 asks for a lock or a concurrent collection. Proposed fix (not approved yet): a `SessionRegistry` method that makes the change under a lock.
- **Entity Framework in SushiGo.Services:** installed on 19/11/2026 because 15.5 catches `EntityException`, which lives in EntityFramework.dll; standard 4.1 does not list Entity Framework for Services (PROJECT_NOTES section 9).
- **Mixed shapes:** `SushiGoService.Profile.cs`, `SushiGoService.Friendship.cs` and `AccountView.xaml.cs` hold new Revision 7 methods next to older ones (A6). Open question for Serp: when editing an existing file, touch only the new lines (leave the rest to A7) or clean the whole file. On 19/11/2026 the `using` lines of `SushiGoService.Friendship.cs` were sorted and two unused ones removed; nothing else old was changed.
- **Standard examples that differ from the code:** section 7.7's example uses `FriendshipDao.GetFriends`; the real method is `FindFriends`. It is only an example, but if a reviewer compares, either rename it in the standard (needs agreement, PROJECT_NOTES section 1) or accept it.
- Every gap in Phase A is a known mismatch with Revision 7 until its box is ticked.

## 8. Procedures for Claude

### 8.1 Editing files through the device bridge

- With the device shell, edit files in place with small Python or `sed` read-modify-writes. C# files use a UTF-8 BOM and CRLF; keep them. `CLAUDE_NOTES.md` uses a BOM and CRLF; `PROJECT_NOTES.md` uses LF without a BOM.
- Never rebuild a file from a tool output that may be truncated.
- Deleting is off by default: `rm` fails, and so do git commands that replace or delete files (commit, pull, checkout). Ask for delete permission when a task needs it; Serp commits and pushes from Visual Studio.
- `mv` works inside the connected folder, so renames and moves can be done here.

### 8.2 Visual Studio project files

- The .NET Framework `.csproj` files list every file. When adding, moving or renaming a file on disk, also update its `<Compile>`, `<Page>`, `<None>` or `<EmbeddedResource>` entry, and tell Serp to choose Reload in Visual Studio.
- A new NuGet package also needs `packages.config` and the `<Reference>` with its `HintPath`; prefer asking Serp to install packages through the NuGet manager.
- Editing a `.resx` on disk requires the matching property in `Strings.Designer.cs` (alphabetical), and the key in both `Strings.resx` and `Strings.es.resx`.
- "It doesn't run": compare the times of `bin\Debug\*.exe` with the source files; a fresh `obj\Debug\Views\*.g.cs` with an old exe means the XAML compiled and the C# did not.

### 8.3 Renaming the client (Phase A2)

1. Move `SushiGov3\SushiGov3\` to `Client\SushiGo.Client\` and `SushiGov3\SushiGov3.slnx` to `Client\SushiGo.Client.slnx`; rename the csproj to `SushiGo.Client.csproj` and fix the path in the .slnx. Delete the old `bin`, `obj` and `.csproj.user`.
2. In the csproj: `RootNamespace` and `AssemblyName` → `SushiGo.Client`.
3. Replace `SushiGov3` with `SushiGo.Client` in every `namespace`, `using`, `x:Class`, `clr-namespace:` and pack URI, in `Strings.Designer.cs` and `Resources.Designer.cs` (namespace and the `"SushiGov3.Properties.Strings"` resource name), and in `Properties\AssemblyInfo.cs`.
4. In Visual Studio: Update Service Reference (namespace becomes `SushiGo.Client.SushiGoServer`), clean the client `App.config` (section 2), rebuild, then grep for `SushiGov3` until nothing is left except history.
5. Update README.md: the client solution path in Setup, the `bin/Debug` folder, `SushiGo.Client.exe.config` and `SushiGo.Client.exe` in the two-PC test. Update section 3 of this file.

### 8.4 Code rules that are easy to miss

- Lines are at most 120 characters (7.1); check before writing.
- No comments except TODO/FIXME (9); no `var` (7.6); explicit access modifiers (7.5); Allman braces on every block (7.2).
- Names with a game meaning are constants in `GameRules` or `RegistrationRules` (6.7); the client declares its own copies of rules it checks.
- Expected outcomes are status enums, not exceptions (10.1); `catch (Exception)` only in service operations (10.6).
- Only Dao classes create `SushiGoContext`, one per method in a `using` (13.1, 13.2).
- Player text only from the resource files; `string.Format` for values; interpolation only in logs (14.2, 11.2).
- Never `.Result` or `.Wait()` on the UI thread; disable the control during a call (14.4).

### 8.5 When a convention must change

Revision 7 is final. Before proposing a change to the standard, check whether the code can change instead. A change needs both team members; then update the Google Doc (version history row in section 0, a line in section 18), export the .docx, and update `PROJECT_NOTES.md` in the same commit.

### 8.6 Editing the standard (Google Doc)

- Document `Coding_Standard`, ID `1ZcgXVrralcfdgFVrDsbXxUdOJQDHqOyQIct47GVkV1M`, one tab. Edit through the Google Docs connector with the google-workspace skill; never through the .docx XML.
- A full read is about 7 MB: save it and extract the text with a script; do not page it through the chat.
- Send every batch with `requiredRevisionId` from a fresh read; the team edits the doc at the same time.
- Style in use: H1 14 pt bold, H2 12 pt bold, body justified, Consolas code blocks 8 pt with shading, green and red "Compliant" / "Non-compliant" labels, tables with 0.5 pt grey borders. Set `keepWithNext` false on the last line of each code block, or blocks chain together.
- Serp adds the table of contents himself; do not generate one.

## 9. Session log

- 10–11/11/2026: multiplayer lobby (create, join by code from another PC, live slots); fixed a client build break after Leslie renamed the debug contract (the debug window was later removed).
- 12–13/11/2026: card texts in both resource files, card artwork, friends list, main menu changes, `ViewNavigator`, `PlaytestView`.
- 17–18/11/2026: coding standard Revision 7 written section by section with Serp in the Google Doc (log4net instead of Serilog, permissive rules, SushiGo.Domain, fault boundary that rethrows `FaultException<ServiceFault>`, `TransactionScope` only, shared server state 15.6, abbreviations 16, AI usage 18, Appendix B checklist). No code changed. Both notes files and README.md rewritten for Revision 7.
- 19/11/2026: favorite color (AccountView overlay, free `#RRGGBB` input) and player search (ProfileSidePanel, Enter) built in the Revision 7 shape, with log4net TODOs because A4 is not done; Entity Framework added to SushiGo.Services; committed as `201a8aa`. Reviewed the match-phase draft (`Gameplay Phases.txt`): open rule decisions in PROJECT_NOTES section 9. Wrote the prompt for the next session (UI polish pass, Leslie's views).
