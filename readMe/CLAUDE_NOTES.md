# SushiGo — Claude Handoff Notes

This file is for Claude, read at the start of every chat. It holds **where the work stands, what still differs from the coding standard, how to work with the team, and the procedures that avoid known mistakes**. Design and decisions are in `PROJECT_NOTES.md`; code rules are in the coding standard (Revision 7). Chats restart often and have nothing but the project folder, so this file is written to be acted on without earlier context.

Last updated: 20/11/2026, after the avatars, AccountView redesign, Leslie's email verification, PlaytestView removal, the Domain move (A3) and the client rename (A2). The facts in sections 3–5 were checked against the disk on 20/11/2026; the rename and A3 were not committed or built yet at that moment.

---

## 0. Start of every chat

1. Read this file, then `PROJECT_NOTES.md`. For the standard, read the sections the task touches plus Appendix B (review checklist). The .docx in `readMe` is the copy to read on disk; check that its title page says **Revision 7**. If it still says Revision 6, the export has not been done yet: read the Google Doc (section 8.6) instead.
2. Check the disk before trusting these notes. Serp and Leslie both push between chats:
   - `git status` and `git log --oneline -10` (last commit seen here: `dc59eed Remove deleted ProfilePicture.cs from DataAccess project`, 19/11/2026, with the A2/A3 work uncommitted on top);
   - list the folders of section 3 and compare.
   When the disk and these notes differ, the disk is right: work from it and fix the notes.
3. If the user has not said what to do, propose the next unchecked item of section 6.
4. Before ending a session that changed anything, update sections 3–7 and the session log (section 9), and add any new decision to `PROJECT_NOTES.md`.

## 1. How Serp wants to work

- Serp is learning C#, WPF, WCF and EF6 for the first time, coming from Java (Swing/JavaFX, JDBC DAOs). Java comparisons help: `using` ≈ try-with-resources, `:` ≈ extends/implements, `Guid` ≈ `UUID`, proxy ≈ RMI stub, C# `event` ≈ a Swing listener list, `?.` ≈ `if (x != null)`, Style ≈ a JavaFX CSS class, `BasedOn` ≈ extends, Trigger ≈ `:hover`, `IValueConverter` ≈ `StringConverter`, Storyboard ≈ `FadeTransition`.
- Step by step: explain every new keyword and line, then stop at a checkpoint (build, run, test) before the next step. Every checkpoint covers English and Spanish.
- Complete files, not fragments. No comments in code except `// TODO:` and `// FIXME:` (standard 9), and none in XAML either.
- Read the request literally:
  - a question gets an answer, with no changes;
  - a reported error or screenshot is a question: explain the cause and show the fix, and change files only when asked ("fix", "implement");
  - "review", "analyze" or "what should we change" gets a list of proposals (keep / change / omit), with no changes; Serp picks, then says "implement";
  - "show me the code" or "write the code (don't implement)" means full files in the chat;
  - "write them", "make the changes", "implement" or "add …" means Claude writes into the project.
- Cite every rule by its section number in Revision 7.
- The standard is **permissive**: rules have no must/should levels. Do not reintroduce rule levels or ask about them.
- Serp edits XAML himself between requests (MainMenuView, ProfileSidePanel, AccountView, LogIn/Register were all changed by him on 19–20/11). Run `git diff` on a file before editing it, and never overwrite his changes.
- Before suggesting the next step, check what Serp actually wrote. Visual Studio often leaves project files unsaved; ask for `Ctrl+Shift+S` before reviewing, and after every Update Service Reference.
- Team: **Serp** (lobby, WCF rooms, server) and **Leslie** (views and styling, statistics, email verification). Leslie's layouts win on looks; logic stays as designed. Renames of Leslie's files are agreed with her first.
- Inconsistencies between the code and the standard cost points in the final review. When something is unclear, look it up in the standard and in the code rather than guess.

## 2. Environment and how to run

- Project on Serp's PC: `C:\Users\germa\Desktop\Sushi-Gov3`, reached through the device bridge (`$HOME/mnt/Sushi-Gov3` in the device shell). The device shell has Python 3 (with Pillow) but no .NET compiler: Claude cannot build; Serp's build is the check.
- Database: SQL Server Express `localhost\SQLEXPRESS`, Windows Authentication, database `sushi_go_db` (collation `Latin1_General_CI_AS`). New PC: `Server\dbScripts\create_tables.sql`, then `insert_test_users.sql`. Test users `test1`–`test4` (emails `testN@example.com`, already verified) share one password that Serp knows; the script holds only its BCrypt hash. After a schema change: section 8.7.
- Email: `Server\SushiGo.Host\MailSettings.config` holds the Gmail sender address and app password. It is git-ignored; each PC gets a copy privately from Leslie. `App.config` reads it with `<appSettings file="MailSettings.config">` and holds `MailHost`/`MailPort`. Without the file the Host build fails (the project copies it to the output) and no verification email is sent. Never commit it, quote it or log it.
- WCF:
  - base address `net.tcp://localhost:8090/SushiGoService`, binding `SushiGoTcpBinding` with `<security mode="None"/>`; the RoomService endpoint uses `SushiGoRoomBinding` instead (same security, plus `receiveTimeout="infinite"` and `<reliableSession enabled="true" inactivityTimeout="00:00:30" />`), and the client's `NetTcpBinding_IRoomService` must keep the same two settings or the connection is refused;
  - endpoints `AccountService`, `RoomService` (duplex), `ProfileService`, `FriendshipService`, `mex`;
  - `includeExceptionDetailInFaults="false"` in the Host `App.config` (standard 15.5); keep it false.
- Client service reference: namespace `SushiGo.Client.SushiGoServer`. Run Update Service Reference with the server running after every contract change. **Every update re-adds `<identity>` blocks and may change security in the client `App.config`**: delete the `<identity>` blocks and keep `<security mode="None">` on every binding. Then save all, rebuild the whole client and grep for type names that changed.
- Run order: server solution `Server\SushiGo.Server.slnx` with Ctrl+F5, then the client `Client\SushiGo.Client.slnx` with F5.

### Setup, running and the two-PC test

These steps are for people and live in `README.md` (repo root): new-PC setup, run order, daily git workflow, Update Service Reference cleanup, rebuilding the database after a schema change, the two-PC test and its connection troubleshooting. Point the user there instead of repeating them, and keep README.md correct when paths, names or scripts change. Standard 4.1 lists README.md at the root, so it is never deleted.

## 3. Code on disk (checked 20/11/2026)

Arrows (→) mark what must change to match standard 4.1 or the work plan. Everything else already matches its location.

```
Sushi-Gov3/                         git root: README.md, .gitignore (ignores MailSettings.config), profile_pictures.png
│                                     (source sheet of the 25 avatars) (→ add .editorconfig);
│                                     Gameplay Phases.txt (Serp's match-phase draft, untracked)
├─ readMe/                          PROJECT_NOTES.md, CLAUDE_NOTES.md, Coding_Standard_…docx (still Revision 6 → export Rev 7)
├─ Server/SushiGo.Server.slnx       DataAccess, Domain, Host, Logic, Server.Tests, Services
│  ├─ SushiGo.Domain/               RoomStatus, FriendshipStatus, CardType ([DataContract], [EnumMember], : byte)
│  ├─ SushiGo.Server.Tests/         MSTest 4.5.3 (only this project has MSTest); Logic\MatchScoringTests, MatchTests, MatchRegistryTests, TestMatches
│  ├─ SushiGo.Host/                 Program.cs (opens ServiceHost, Console.WriteLine), App.config, MailSettings.config (git-ignored)
│  ├─ SushiGo.Services/             SushiGoService.Account/Friendship/Profile/Room/Verification.cs, FaultFactory,
│  │  │                             RoomCallbackRegistry; packages.config: EntityFramework 6.5.2 (only for EntityException)
│  │  ├─ Contracts/                 IAccountService, IFriendshipService, IProfileService, IRoomService, IRoomServiceCallback,
│  │  │                             LogInResult/Status, RegistrationStatus, VerificationStatus, PlayerAccount, Friend,
│  │  │                             ProfileStats, PlayerProfile, PlayerProfileResult/Status, UpdateAvatarStatus,
│  │  │                             UpdateFavoriteColorStatus, SearchPlayersResult/Status, FoundPlayer,
│  │  │                             CreateRoomResult/Status, JoinRoomResult/Status, RoomPlayer, ServiceFault, ServiceErrorCode;
│  │  │                             match: StartMatchStatus, MatchSettings, MatchSetup, TurnState, RevealedCard, RoundResult,
│  │  │                             PlayerRoundScore, MatchResult, PlayerMatchResult
│  │  ├─ Notifications/             IEmailSender, SmtpEmailSender
│  │  └─ Settings/                  EmailSettings
│  ├─ SushiGo.Logic/                GameRules, RegistrationRules, RegistrationValidator, ProfileRules, ProfileValidator,
│  │                                VerificationRules, VerificationCodeGenerator, PasswordHasher, SessionRegistry,
│  │                                LoggedInPlayer, RoomCodeGenerator, Lobby, LobbyRegistry, JoinLobbyStatus,
│  │                                Deck, CardCatalog (FindByRoot), CardDefinition (Root, Type, Value, DefaultQuantity),
│  │                                ScoringRules, MatchScoring (FindPlacements), Match, MatchPlayer (internal),
│  │                                MatchRegistry, PlayedCard, RoundScore, MatchStanding
│  ├─ SushiGo.DataAccess/           SushiGoContext; AccountDao, FriendshipDao, ProfileDao, ProfileStatsDao, VerificationCodeDao;
│  │  │                             models AccountCredentials, AccountSummary, NewAccount, FriendSummary, FoundPlayerSummary,
│  │  │                             PlayerProfileSummary, ProfileStatsSummary
│  │  └─ Entities/                  Account, Profile, ProfileStats, Friendship, Room, VerificationCode; VerificationPurpose
│  │                                (used only by DataAccess and the service class, so it stays here, standard 4.1)
│  └─ dbScripts/                    create_tables.sql, insert_test_users.sql, backup_and_drop_database.sql, restore_database.sql
└─ Client/SushiGo.Client.slnx
   └─ SushiGo.Client/               namespace SushiGo.Client.*
      ├─ App.xaml(.cs)              (→ log4net setup and global handler)
      ├─ Views/                     MainWindow, ViewNavigator, LogInMenuView, RegisterMenuView, VerifyAccountView, MainMenuView,
      │                             AccountView, AccountSettingsView, RoomView, PlayerSlotView, StatisticsView,
      │                             ProfileStatsView (unused → delete, A10), ProfileSidePanel (→ …View, A10),
      │                             CardResources, AvatarResources, AvatarIdToImageConverter;
      │                             orphans not in the csproj: RegisterMenu.xaml(.cs)
      ├─ ServiceAccess/             SessionStore, ServiceClientCloser, ServiceErrorReporter, RoomConnectionStore,
      │                             RoomServiceCallback; orphan Session.cs (old duplicate of SessionStore)
      ├─ Localization/              LanguageManager
      ├─ Resources/                 Icons.xaml; Images/Artwork (one .jpeg per card root), Images/Avatars (Avatar01–25.png,
      │                             256×256), Images/Icons
      ├─ Fonts/                     ProtestStrike-Regular.ttf (→ Resources\Fonts: 4.1 lists no Fonts folder)
      ├─ Properties/                Strings.resx, Strings.es.resx, Strings.Designer.cs, Resources.resx (only the sample comment)
      └─ Connected Services/        SushiGoServer (generated; service2.xsd not in the csproj until the next update)
```

Service operations (15 request-response, 4 one-way):

| Contract | Operations |
|---|---|
| IAccountService | `LogIn(identifier, password)`, `Register(username, email, password)`, `GetAccount(token)`, `LogOut(token)`, `VerifyAccount(identifier, code)`, `ResendVerificationCode(identifier)` → `bool` |
| IFriendshipService | `GetFriends(token)`, `SearchPlayers(token, username)` |
| IProfileService | `GetStatistics(token)`, `UpdateFavoriteColor(token, favoriteColor)`, `UpdateAvatar(token, avatarId)`, `GetPlayerProfile(token, username)` |
| IRoomService (duplex) | `CreateRoom(token)`, `JoinRoom(token, roomCode)` (initiating); `LeaveRoom()` (one-way, terminating); `StartMatch(MatchSettings)` → `StartMatchStatus`, one-way `ReportMatchScreenReady()`, `SelectCard(cardRoot)`, `ClearSelection()` (match, stubs on the server) |
| IRoomServiceCallback | `NotifyPlayerJoined(RoomPlayer)`, `NotifyPlayerLeft(username)`, `NotifyRoomClosed()`; match: `NotifyMatchStarting(MatchSetup)`, `NotifyTurnStarted(TurnState)`, `NotifyPlayerReadyChanged(username, isReady)`, `NotifyCardsRevealed(List<RevealedCard>)`, `NotifyRoundScored(RoundResult)`, `NotifyMatchEnded(MatchResult)`, `NotifyPlayerAway(username)`, `NotifyMatchCancelled()` (all one-way) |

Every request-response operation declares `[FaultContract(typeof(ServiceFault))]`. Only `UpdateFavoriteColor`, `SearchPlayers`, `UpdateAvatar` and `GetPlayerProfile` are in the Revision 7 shape (15.5 boundary + private `Try<Operation>`).

## 4. Feature status

| Feature | Status |
|---|---|
| Login / logout | Done. Username or email; token in `SessionRegistry`; the client keeps token, username, favorite color and avatar in `SessionStore`. Unverified accounts get `AccountNotVerified` and go to `VerifyAccountView` |
| Registration with email verification | Done by Leslie 19/11/2026 (`VerifyAccount`, `ResendVerificationCode`, `VerifyAccountView`, Gmail SMTP). Not reviewed against Revision 7 yet (section 7) |
| Main menu | Done (Leslie's layout). Menu anchored to the left edge and side panel to the right edge when resizing (two Viewboxes, 19/11/2026) |
| Profile side panel | Avatar with favorite-color border, username, Edit profile, Statistics, friends list with avatars, player search. Stays open while the mouse is over it or anything inside it has keyboard focus |
| Account view (own) | Redesigned 19/11/2026 to Serp's sketch: avatar, username, email "(only you can see this)", statistics, color border. Pencil fades in over the avatar and opens the settings overlay |
| Account settings overlay | `AccountSettingsView`: menu, avatar picker (5×5, select then Save), color form (free `#RRGGBB`), Change password disabled ("Coming soon") |
| Other players' profiles | Done 19/11/2026: clicking a search result opens `AccountView(username)` in visitor mode (no email, pencil or Log Out) through `GetPlayerProfile` |
| Avatars | Done 19/11/2026: 25 images on the client; `Profile.avatar_id` (1–25, default 1); shown in side panel, Account, Statistics, friends list and lobby slots |
| Favorite color | Done; kept in the session (`LogInResult.FavoriteColor`, `SessionStore.FavoriteColor`) |
| Friends list | Read-only list (`GetFriends`). No requests, accept or remove yet; visitor mode will host Add/Remove Friend |
| Statistics | Done (`GetStatistics` → `StatisticsView`, with avatar); numbers stay 0 until matches are saved |
| Lobby: create, join by code, leave, live slots, host/guest controls | Works; slots show avatar in a circle of the favorite color. Start Game and Game settings buttons have no handler |
| Match | Logic written (scoring, `Match`, `MatchRegistry`, tests), not built yet; service and `MatchView` not started. Plan in section 6, Phase B |
| Faults | Only the four operations listed in section 3 have the 15.5 boundary (A6) |
| Logging, global handlers | **Not started.** `Console.WriteLine` in Program.cs and SushiGoService.Room.cs |
| Unit tests | **No test project** |
| Password change, friend requests/invitations, kick, chat, custom rules, end screen | Not started |

## 5. How the existing features work

**Session**
- `LogIn` checks the credentials (`AccountDao.FindCredentials`, `PasswordHasher.IsPasswordMatch`), refuses deactivated and unverified accounts, and returns a token from `SessionRegistry.Register(LoggedInPlayer)` plus username, favorite color and avatar. `LoggedInPlayer(profileId, username, favoriteColor, avatarId)`.
- Client: `SessionStore.Start(token, username, favoriteColor, avatarId)`; `UpdateFavoriteColor` and `UpdateAvatarId` keep it in step after a save; `Clear()` on logout. Views read the color and avatar from it in their constructors (every navigation creates a new view).
- An unknown token throws the `SessionExpired` fault and `ServiceErrorReporter` sends the client back to login.

**Avatars**
- Database `Profile.avatar_id TINYINT` 1–25, `CHECK` in the database and `ProfileRules.FirstAvatarId`/`AvatarCount` + `ProfileValidator.IsValidAvatarId` on the server. `AccountDao.CreateAccount` sets 1 explicitly (EF would insert 0 and break the CHECK).
- Client: `Resources/Images/Avatars/AvatarNN.png`, cut from `profile_pictures.png` (row by row, left to right). `AvatarResources.GetAvatar(byte)` builds the pack URI and falls back to avatar 1 for unknown IDs (the designer has 0). `AvatarIdToImageConverter` turns a bound `AvatarId` into an image in XAML (friends list, avatar picker). Changing the numbering later would swap players' avatars.

**Account view**
- `AccountView()` = own account (`GetAccount`); `AccountView(username)` = owner mode when the name matches `SessionStore.Username` (ignoring case), otherwise visitor mode (`GetPlayerProfile`, never receives an email). `PlayerNotFound` shows a MessageBox and returns to the menu.
- `AccountSettingsView` (embedded in `AccountSettingsOverlay`) holds the menu, avatar picker and color form, and raises `AvatarChanged`, `FavoriteColorChanged` and `Closed`; AccountView repaints or hides the overlay. While the overlay is open, AccountView's controls are disabled and BackButton's `IsCancel` is off; each visible page sets its own `IsDefault`/`IsCancel`.

**Player search**
- Server: `TrySearchPlayers` validates (3–30 characters, username pattern), `FriendshipDao.FindPlayers` matches any part of the username, excludes the caller and deactivated accounts, orders by name, at most `ProfileRules.MaxSearchResults` (6), with `IsFriend`. No avatars in search (decision).
- Client: Enter in `SearchInput` searches; Esc or an empty box returns to the friends list; results are buttons that open the player's AccountView. `SearchInput` is read-only during the call.

**Email verification (Leslie)**
- `Register` deletes unverified accounts older than `VerificationRules.UnverifiedAccountLifetimeHours` (24), creates the account with `is_verified = 0`, stores a 6-digit code in `VerificationCode` (15 minutes, 5 failed attempts) and emails it; `VerificationEmailFailed` when SMTP fails. `VerifyAccount(identifier, code)` → `VerificationStatus` (Success, InvalidCode, CodeExpired, TooManyAttempts). `VerificationPurpose` already has `PasswordChange` for the password feature.

**Lobby, server**
- `LobbyRegistry` (Logic): static `Dictionary<string, Lobby>` guarded by `lock (lobbiesLock)`. `TryCreateLobby`, `JoinLobby` → `JoinLobbyStatus`, `LeaveLobby` (host leaving closes the lobby).
- `SushiGoService.Room.cs` keeps the caller in `roomPlayer`, registers its callback in `RoomCallbackRegistry`, notifies the others after a join or leave. `RoomPlayer` carries username, favorite color and avatar.
- Disconnects (B1, 20/11/2026): after a successful create or join, `WatchRoomConnection` subscribes to the session channel's `Faulted` and `Closed`; both run `LeaveRoom`, whose work is in `LeaveCurrentRoom`. It takes the player with `Interlocked.Exchange(ref roomPlayer, null)`, so a normal leave plus the `Closed` that follows it run the leave logic once. The room binding's keep-alives fault a silent client after about 30 seconds; `receiveTimeout="infinite"` keeps idle players connected.

**Lobby, client**
- `RoomConnectionStore` keeps one `RoomServiceClient` and its `RoomServiceCallback` open while in a room; `RoomServiceCallback` turns callbacks into C# events; `RoomView` subscribes and shows `PlayerSlotView`s. `RoomConnectionStore.Leave()` (used by RoomView's Cancel/Exit and by `MainWindow_Closing`) calls `LeaveRoom` and closes the client. When the client's channel faults (server gone), it raises `ConnectionLost`; RoomView switches to the UI thread with `Dispatcher.Invoke`, shows `ServerConnectionErrorMessage` and returns to the main menu. Callbacks arrive on the UI thread because the client is created in a UI handler (14.4).

**Designer safety**
- Embedded views run their constructor and `Loaded` inside the Visual Studio designer. Anything that calls the server checks `DesignerProperties.GetIsInDesignMode(this)` first, and anything that reads `SessionStore` must accept null (ProfileSidePanel does both).

## 6. Work plan

Phase A makes the code match Revision 7. Tick items here when done.

### Phase A — make the code match Revision 7

- [ ] **A1. Clean starting point.** Still to do: export Revision 7 over the .docx (it still says Revision 6), and commit or ignore `Gameplay Phases.txt`.
- [x] **A2. Rename the client (4.1, 6.9, 14.2).** Done 20/11/2026: `Client\SushiGo.Client\`, `Client\SushiGo.Client.slnx`, namespace `SushiGo.Client.*`, README updated. Not committed or built at the time of writing; Leslie must close Visual Studio, pull and open the new solution.
- [x] **A3. SushiGo.Domain (4.1, 6.8).** Done 20/11/2026: project in `Server\SushiGo.Domain`, in the server solution, not referenced by the client; `Deck`, `CardCatalog`, `CardDefinition` in SushiGo.Logic; `RoomStatus`, `FriendshipStatus` in Domain with `[DataContract]`/`[EnumMember]`; references Logic/DataAccess/Services → Domain. `PlaytestView` removed. Still to add: `CardType` when its values are decided.
- [ ] **A4. log4net (11, 11.1–11.5).**
  - NuGet `log4net` 3.x in SushiGo.Host, SushiGo.Services and the client.
  - `log4net.config` (Copy if newer) in the Host and the client: server `logs\server.log` plus console; client `logs\client.log` with `MinimalLock`; RollingFileAppender, 5 MB, 5 backups; layout `%date %-5level %logger - %message%newline%exception`; level DEBUG while developing.
  - `Program.Main` and `App.OnStartup`: `XmlConfigurator.Configure(...)` first; `LogManager.Shutdown()` at the end (`OnExit` in the client).
  - One `private static readonly ILog logger = LogManager.GetLogger(typeof(X));` per class that logs; `SushiGoService` declares it in one partial file only (`SushiGoService.Account.cs`).
  - Replace every `Console.WriteLine` with `logger.Info` and delete the Serilog TODOs. `RoomCallbackRegistry`: log `Warn` when it drops a callback (15.3).
  - Replace every `// TODO: Log this error with log4net (Phase A4).`: server `SushiGoService.Profile.cs` (UpdateFavoriteColor, UpdateAvatar, GetPlayerProfile) and `SushiGoService.Friendship.cs` (SearchPlayers); client `AccountSettingsView.xaml.cs` (avatar and color), `AccountView.xaml.cs` (`LoadPlayerProfileAsync`), `ProfileSidePanel.xaml.cs` (`SearchPlayersAsync`). Each catch then needs an `ex` variable. Also the TODOs in `RoomView.xaml.cs`.
- [ ] **A5. Global handlers (10.6).** Host: `AppDomain.CurrentDomain.UnhandledException` → `logger.Fatal`. Client `App`: `DispatcherUnhandledException` → `logger.Error`, `MessageBox.Show(Strings.UnexpectedErrorMessage)`, `e.Handled = true`.
- [ ] **A6. Fault boundaries (15.5, 6.5).**
  - Server: the 10 operations without it (`LogIn`, `Register`, `GetAccount`, `LogOut`, `VerifyAccount`, `ResendVerificationCode`, `GetFriends`, `GetStatistics`, `CreateRoom`, `JoinRoom`) become `try { return Try<Operation>(…); }` with `catch (FaultException<ServiceFault>) { throw; }`, `catch (EntityException ex)` → log, `DatabaseUnavailable`, and `catch (Exception ex)` → log, `Unexpected`. `LeaveRoom` catches and logs everything. Consider a status enum instead of `bool` for `ResendVerificationCode` (10.1).
  - Client: each call catches `FaultException<ServiceFault>` first (`ServiceErrorReporter.Report`), then `catch (Exception ex) when (ex is CommunicationException || ex is TimeoutException)`, and closes the proxy in `finally` (10.2, 10.5). LogIn and Register still show `ServerConnectionErrorMessage` for a fault; `AccountView.LogOutAsync` has no fault catch.
- [ ] **A7. `.editorconfig` (Appendix A).** Copy Appendix A to the repo root, run Code Cleanup on both solutions, fix what it reports, check 120-character lines (7.1).
- [ ] **A8. SushiGo.Server.Tests (12).** Project created 20/11/2026 with MSTest.TestFramework/TestAdapter 4.5.3 ("3.8+" in the standard; v4 supports .NET Framework 4.6.2+). Installing it once added MSTest to every server project by mistake (Manage Packages for Solution with all projects ticked); only the test project may reference it. Still to do from this item: App.config with the connection string and the DataAccess/Services folders when integration tests start.
  - "Unit Test Project (.NET Framework)" 4.8; MSTest.TestFramework and MSTest.TestAdapter 3.8+, EntityFramework; `System.Transactions`; App.config with the Host's connection string; folders `Logic\`, `DataAccess\`, `Services\`.
  - Required unit tests: `RegistrationValidator`, `ProfileValidator` (including `IsValidAvatarId`: 1 and 25 true, 0 and 26 false), `Lobby`, `LobbyRegistry` (clean the static registry, 12.6), `SessionRegistry`, `Deck`, `VerificationCodeGenerator`, and the match scoring when it exists.
  - `ProfileValidator` cases with `[DataRow]` (12.5): `IsValidFavoriteColor`: `#2A9D8F`, `#2a9d8f` true; `2A9D8F`, `#2A9D8`, `#2A9D8F0`, `#GGGGGG`, null false. `IsValidSearchQuery`: `tes`, 30 characters true; `te`, 31 characters, `te st`, `te-st`, null false.
  - Names `<Method>_<Scenario>_<ExpectedResult>`, Arrange/Act/Assert separated by blank lines. SushiGo.Client.Tests appears in 4.1; create it (it may stay small).
- [x] **A9. Database collation (13.3).** Done 19/11/2026: `CREATE DATABASE sushi_go_db COLLATE Latin1_General_CI_AS;`.
- [ ] **A10. Client cleanup (14.1, 14.2, 6.10).**
  - Delete the orphans `Views/RegisterMenu.xaml(.cs)` and `ServiceAccess/Session.cs` (not in the csproj).
  - Rename `ProfileSidePanel` → `ProfileSidePanelView` (file, class, csproj, MainMenuView usage, handler `…View_Loaded`). Agree with Leslie.
  - `xmlns:p` → `xmlns:resources` in LogInMenuView, RegisterMenuView and VerifyAccountView (Leslie's), and ProfileStatsView until it is deleted. MainWindow was done with B1.
  - Delete the stale key `PlayButton` (`PlayButtonText` already exists and is used).
  - `Resources.resx` holds only Visual Studio's sample comment (`Name1`, `Color1`, `Bitmap1`, `Icon1` are inside that comment, not keys); delete it and `Resources.Designer.cs` if nothing uses them, and remove the same sample comment from both Strings files.
  - Delete `ProfileStatsView` and its keys (`GamesPlayedTitleText`, `GamesWonTitleText`, `TotalPointsTitleText`, `HighestScoreTitleText`, `StatNotFoundText`); tell Leslie.
  - Other unused keys found 19/11: `EditProfileButtonText`, `RoomCodeLabel`, `SeeStatsButtonText`, `NoRoomCodeText`, `RoomRulesButtonText`, `RoomCodeText`, `JoinRoomButtonText`, `ServerErrorMessage` (ask Leslie before deleting `RoomRulesButtonText`, `SeeStatsButtonText`).
  - Keys without a 14.2 ending: `SushiGoTitle` → `SushiGoTitleText`; `CopiedToolTip` is shown as a popup notice → `CopiedMessage`.
  - Names (6.10): `StatusLabel` (LogIn) → `StatusMessage`; `AccountCard` → `AccountCardBorder`.
- [ ] **A11. Checklist pass.** Appendix B for every file: one type per file, using order, member order (7.7), method size (8), no comments other than TODO/FIXME (9), files under 300 lines.
- [x] **A12. Email verification.** Done by Leslie 19/11/2026 with `Notifications\` and `Settings\` (4.1). Review pending (section 7).

### Phase B — the match

Estimated 9–14 sessions (19/11/2026). Order:
1. [x] **Rules decided** 20/11/2026: PROJECT_NOTES section 7.3 (numbered; cite them as "rule 4.3"). Clicking a card makes the player Ready; clicking it again makes them Unready (rule 4.2). `GameRules.MaxRoundsPerMatch` is 3 (20/11/2026). The eleven `<Root>CardDescription` texts were rewritten for these rules on 20/11/2026.
2. [ ] **B1 disconnects:** client half committed in `5b942b7`; the server half (`SushiGoService.Room.cs`, Host `App.config` room binding) was still uncommitted when the match contract was written. Written 20/11/2026 (section 5, "Lobby"); tick after Serp's checkpoint (guest closes window, host closes window, guest killed in Task Manager, Wi-Fi off on a second PC, more than 10 idle minutes in a room, server stopped). Rule 8 of PROJECT_NOTES 7.3 (away players in a match) builds on it.
3. [ ] **Logic** (step 3b) written 20/11/2026 after a Revision 7 review: `Match` (one lock per match; every property reads through `ReadLocked`; `GetHand` returns a copy; `TrySelectCard`, `TryClearSelection` (false if not Ready), `TryMarkAway`, `TryResolveTurn(expectedTurnNumber, out playedCards)` (false if that turn was already resolved or the round is over, so the timer and the last Ready click cannot resolve two turns), `ScoreRound` → `List<RoundScore>`, `FinishMatch` → `List<MatchStanding>` ordered by placement); `MatchPlayer` is `internal`, so the service only sees copies; `RoundScore`/`MatchStanding` mirror `PlayerRoundScore`/`PlayerMatchResult` with `internal set`; `MatchRegistry` (`TryAdd`, `TryGet`, `Remove`); `MatchScoring.FindPlacements` (placement = players strictly ahead on points, then Puddings, + 1). 23 `MatchTests`, 4 `MatchRegistryTests`, 6 new placement rows (79 tests in total). Tick after Serp runs them green.
4. [ ] **Scoring** (step 3a) written 20/11/2026: `CardType` in Domain; `CardDefinition.Type`/`Value` (Nigiri points, Maki rolls); `GameRules` hand sizes and waits; `ScoringRules` constants; `MatchScoring` pure functions on per-player lists (index = seat); 46 test cases in `MatchScoringTests`. Tick after Serp runs them green.
5. **Service:** the contract was written 20/11/2026 (section 3 table; design: settings travel with `StartMatch`, cards are identified by root name, hands are sent per player in `TurnState`, other hand sizes are not sent because all hands have the same size). The four server operations are stubs with TODOs (`StartMatch` throws `NotImplementedException`); the client's `RoomServiceCallback` raises one C# event per callback (lists arrive as arrays). Step 5a written 20/11/2026, not built: `StartMatch` (15.5 boundary + `TryStartMatch`) → `LobbyRegistry.StartMatch(profileId, MatchOptions, Random, out Match)`, which checks host, player count, `MatchOptions.IsWithinRules` and an earlier start, then creates the `Match` and adds it to `MatchRegistry`, all under `lobbiesLock`; `NotifyMatchStarting` goes to every seated player, host included; `Lobby.IsMatchStarted` makes `JoinLobby` return `MatchInProgress` (new value in `JoinLobbyStatus` and `JoinRoomStatus`; `Reference.cs` edited by hand to match); the host closing the lobby removes its match. `Match` now takes `MatchOptions` and exposes `SeatedPlayers` (a copy). Client: `StartGameButton` (defaults 3 rounds, 15 s until Game settings exists), status messages by Dictionary, `OnMatchStarting` → placeholder `MatchView` (title, settings line, players; for Leslie to replace). `SushiGoService.Room.cs` is at 292 lines: step 5b needs a decision (a `SushiGoService.Match.cs` file would break the one-file-per-contract rule of 7.7). Step 5b written 20/11/2026, not built: `Services\Matches\MatchFlow` (one per match: screen wait 1.3, per-player `NotifyTurnStarted`, ready changes 4.2, resolve on all Ready or timer 4.3, 3 s automatic last card 4.6, round and match scoring, away 8.1, cancel under 2 connected 8.4). One `System.Threading.Timer` per scheduled wait; a version number makes a stale timer callback do nothing; every `MatchFlow` method runs under `flowLock`; the timer callback catches everything (an exception on a timer thread would end the host). `MatchFlowRegistry` (static `ConcurrentDictionary`) finds a player's flow; `MatchContractMapper` and `RoomContractMapper` hold the conversions, which keeps `SushiGoService.Room.cs` at 275 lines (the three match operations only pass the call to `MatchFlow`). Rule 8.3 fixed: the host leaving mid-match no longer closes the room; `LobbyRegistry.EndMatch` (called when the flow finishes) removes the match and reopens the room, or closes it if the host is gone. `Match` takes the room code. Step 5c: `MatchView` placeholder controls (round/turn, countdown, seats with Ready/Away, score, played cards; last-round scores; hand of card buttons with a selected frame; results overlay with Back to menu) with `MatchBoard`, `MatchSeat`, `HandCard` holding the state. Not done: saving results (step 7), results screen back to the room (7.5), a pause between rounds, other hands' card counts (all equal, so not shown).
6. **Client `MatchView`** (Leslie): hand, played cards per player, scoreboard, countdown; uses `CardResources`.
7. **End of match:** results screen; save `Room`, `Player`, `ProfileStats` in one `TransactionScope` (13.2).
8. **Two-PC testing.** Later: game settings, kick, chat, friend requests and invitations, password change.

### Phase C — UI polish pass (proposed 19/11/2026, not approved yet)

The inventory and plan were given in the chat on 19/11; Serp has not approved them. Main points to bring back:
- `Resources\Theme.xaml` merged in App.xaml (one file: a `StaticResource` in one merged dictionary does not reliably see a sibling dictionary): named brushes for the repeated literals (`#FFF6E9` cream, `#BD4136` red, `#1C1C1C` ink, `#E0D4C0`, `#ADA79C`, `#F1EAD8`, `#E3DAC5`, `#5A72C4`, `#859BE2`, `#EBA85C`, `#51D86E`, `#D9D9D9`, `#8C8C8C`, overlay and placeholder blacks), `AppFontFamily` set once on MainWindow (Protest Strike repeated 18 times), button styles (`RoundedButtonStyle`, `IconButtonStyle`, `LinkButtonStyle`, `OverlayButtonStyle`) with hover, pressed, disabled (opacity 0.45) and focus states, `CardBorderStyle`, `MessageTextStyle`, one `PlaceholderTextStyle` through `Tag`. Move the font to `Resources\Fonts`.
- Sizing: MainWindow 1280×720 start, minimum 960×540; every screen a Viewbox on a 1920×1080 design, with edge elements in edge-aligned Viewboxes (as MainMenuView now does). LogIn and Register still use fixed pixels, `Inter` (not bundled) and `Segoe UI`, `#9B2424`: needs Leslie.
- Errors: inline `…Message` TextBlock for anything about a form; MessageBox (with title and icon) for notices without a form. LogIn uses a `Label` (`StatusLabel`).
- Keyboard: `IsDefault` on LogIn/Create account, focus on the first input on load, `IsCancel` on Back buttons (not in Room).
- Text fixes left: English capitalization (Title Case for buttons and titles), Spanish `SearchPlayersPlaceholder` lacks "...", one word for guest "Leave" vs main-menu "Exit". Spanish fits everywhere (measured with the font).
- RoomView has a duplicate local `FlatButtonStyle`; RoomView Start/Settings buttons have no handlers.

## 7. Known problems

- **Login sessions of crashed clients:** B1 removes a vanished player from their room, but their login token stays in `SessionRegistry` until the server restarts. Harmless for now; handle it with A6.
- **Uncommitted on 20/11/2026 (morning):** A2, A3, PlaytestView removal, `restore_database.sql` (`is_verified`), and Serp's XAML edits in LogInMenuView, RegisterMenuView, ProfileSidePanel. Serp must build both solutions, run Update Service Reference once (adds `service2.xsd` to the project), and commit.
- **Email verification not reviewed against Revision 7:** `VerifyAccount`/`ResendVerificationCode` have no 15.5 boundary; `ResendVerificationCode` returns `bool` (10.1 prefers a status enum); `SushiGoService.Verification.cs` has a double blank line after the usings; `Register` deletes expired unverified accounts (check it deletes their `VerificationCode` and `Profile` rows in order inside one transaction, PROJECT_NOTES section 5). Verification codes are in a database table, which reverses a recorded decision (PROJECT_NOTES section 9).
- **Search wildcard not verified:** `_` is valid in usernames and is a wildcard in SQL `LIKE`. If searching `t_st` returns `test` players, EF6 is not escaping it in `FindPlayers`.
- **Shared state (15.6):** `TryUpdateFavoriteColor` and `TryUpdateAvatar` write `LoggedInPlayer` without a lock while `LobbyRegistry` reads it. Proposed fix (not approved): a `SessionRegistry` method that makes the change under a lock.
- **Entity Framework in SushiGo.Services** (for `EntityException`) is not in the 4.1 Services row (PROJECT_NOTES section 9).
- **Mixed shapes:** files with Revision 7 methods next to older ones (A6). Open question for Serp: when editing an existing file, touch only the new lines or clean the whole file.
- **Visual Studio and .sql files:** with the scripts open, "Build + IntelliSense" lists false errors (`sushi_go_backup` does not exist, objects already exist, invalid column names). Run scripts in SSMS; close the tabs or use "Build Only".
- **Standard examples that differ from the code:** section 7.7's example uses `FriendshipDao.GetFriends`; the real method is `FindFriends`.

## 8. Procedures for Claude

### 8.1 Editing files through the device bridge

- Edit in place with small Python read-modify-writes that keep the encoding: C# and XAML files use a UTF-8 BOM and CRLF; `CLAUDE_NOTES.md` uses BOM and CRLF; `PROJECT_NOTES.md` and `README.md` use LF without a BOM; `create_tables.sql` and `insert_test_users.sql` use CRLF (Leslie), the two rebuild scripts LF. A helper that keeps BOM/CRLF and asserts each old text appears exactly once has worked well (`~/tools/fileedit.py` in the device shell; recreate it each session).
- Never rebuild a file from a tool output that may be truncated.
- Deleting is off by default and the permission lasts one session: ask with `device_request_delete_permission` when needed. `mv` works without it. Serp commits and pushes from Visual Studio.
- Visual Studio holds project files in memory. After Claude edits a `.csproj` on disk, Visual Studio may show "Conflicting File Modification Detected": the answer is **Discard** (reload from disk) once Claude has added any entries Visual Studio was holding (for example `.datasource` files from Update Service Reference). Never Overwrite.
- Files that hold secrets (`MailSettings.config`) are copied with `device_commit_files` and the temporary copy is deleted right after; never print them.

### 8.2 Visual Studio project files

- The .NET Framework `.csproj` files list every file. When adding, moving or renaming a file on disk, also update its `<Compile>`, `<Page>`, `<None>`, `<Resource>` or `<EmbeddedResource>` entry, and tell Serp to choose Reload.
- A new NuGet package also needs `packages.config` and the `<Reference>` with its `HintPath`; prefer asking Serp to install packages through the NuGet manager.
- Editing a `.resx` on disk requires the matching property in `Strings.Designer.cs` (alphabetical), and the key in both `Strings.resx` and `Strings.es.resx`.
- "It doesn't run": compare the times of `bin\Debug\*.exe` with the source files (the device clock is UTC; Serp is UTC−6). A fresh `obj\Debug\Views\*.g.cs` with an old exe means the XAML compiled and the C# did not.

### 8.3 After the client rename (A2, done 20/11/2026)

- Old paths `SushiGov3\SushiGov3` no longer exist; Leslie's PC may still have an untracked `SushiGov3` folder with `bin`/`obj` that she can delete.
- The service reference namespace was changed by text replacement; the next Update Service Reference regenerates it cleanly.

### 8.4 Code rules that are easy to miss

- Lines are at most 120 characters (7.1); check before writing.
- No comments except TODO/FIXME (9), in C# and XAML; no `var` (7.6); explicit access modifiers (7.5); Allman braces on every block (7.2).
- Member order (7.7): constants, static fields, instance fields, constructors, properties, events, methods; in a view, event handlers first, then the private methods in the order they are called.
- Names with a game meaning are constants in `GameRules`, `RegistrationRules`, `ProfileRules` or `VerificationRules` (6.7); the client declares its own copies of rules it checks (AccountSettingsView and AvatarResources copy `FirstAvatarId`/`AvatarCount`).
- Expected outcomes are status enums, not exceptions (10.1); `catch (Exception)` only in service operations (10.6).
- Only Dao classes create `SushiGoContext`, one per method in a `using` (13.1, 13.2).
- Player text only from the resource files; `string.Format` for values; interpolation only in logs (14.2, 11.2). Number formatting for file names uses `InvariantCulture`.
- Never `.Result` or `.Wait()` on the UI thread; disable the control during a call (14.4).
- Measure Spanish text with the real font before choosing sizes (fontTools works in the device shell on `Fonts\ProtestStrike-Regular.ttf`).

### 8.5 When a convention must change

Revision 7 is final. Before proposing a change to the standard, check whether the code can change instead. A change needs both team members; then update the Google Doc (version history row in section 0, a line in section 18), export the .docx, and update `PROJECT_NOTES.md` in the same commit.

### 8.6 Editing the standard (Google Doc)

- Document `Coding_Standard`, ID `1ZcgXVrralcfdgFVrDsbXxUdOJQDHqOyQIct47GVkV1M`, one tab. Edit through the Google Docs connector with the google-workspace skill; never through the .docx XML.
- A full read is about 7 MB: the result is saved to a file; parse its JSON (`content.tabs[0].documentTab.body`) with a script into plain text; do not page it through the chat.
- Send every batch with `requiredRevisionId` from a fresh read; the team edits the doc at the same time.
- Style in use: H1 14 pt bold, H2 12 pt bold, body justified, Consolas code blocks 8 pt with shading, green and red "Compliant" / "Non-compliant" labels, tables with 0.5 pt grey borders. Set `keepWithNext` false on the last line of each code block.
- Serp adds the table of contents himself; do not generate one.

### 8.7 Database schema changes

- `create_tables.sql` is the only definition of the tables. After changing it, the database is rebuilt with the procedure in README ("Rebuilding the database after a schema change"): stop the server, run `backup_and_drop_database.sql`, `create_tables.sql`, `restore_database.sql` in **SSMS**.
- `restore_database.sql` lists columns explicitly. A new NOT NULL column needs handling there: copy it when the backup has it, otherwise give the value existing rows should get (pattern: `COL_LENGTH` + `sp_executesql`, used for `avatar_id` → 1 and `is_verified` → 1). It does not restore `Room`/`Player` (it stops if the backup has any) or `VerificationCode` (temporary).
- T-SQL lessons: `IF … BEGIN THROW` confuses Visual Studio's parser; write `IF … THROW …;` without BEGIN/END. A `THROW` in one batch does not stop later `GO` batches; keep dependent steps in one batch. A compile error (invalid column) is not caught by `TRY…CATCH` in the same batch; `SET XACT_ABORT ON` rolls the transaction back. `DROP DATABASE` needs `ALTER DATABASE … SET SINGLE_USER WITH ROLLBACK IMMEDIATE` first when anything is connected.
- The server code must match the schema before the rebuild is useful: a removed table or a new mapped column breaks every query that touches it.

## 9. Session log

- 10–11/11/2026: multiplayer lobby (create, join by code from another PC, live slots); fixed a client build break after Leslie renamed the debug contract (the debug window was later removed).
- 12–13/11/2026: card texts in both resource files, card artwork, friends list, main menu changes, `ViewNavigator`, `PlaytestView`.
- 17–18/11/2026: coding standard Revision 7 written section by section with Serp in the Google Doc. No code changed. Both notes files and README.md rewritten for Revision 7.
- 19/11/2026 (morning): favorite color and player search in the Revision 7 shape; Entity Framework added to SushiGo.Services; committed as `201a8aa`. Reviewed the match-phase draft.
- 19/11/2026 (day): UI polish pass started: inventory of every view and a plan (Phase C) given, not approved. Then, at Serp's request: designer guard in ProfileSidePanel; edge-anchored MainMenuView layout; favorite color in `LogInResult`/`SessionStore`; AccountView border only; review list of client inconsistencies; avatars (25 files cut from `profile_pictures.png`, `avatar_id`, `ProfilePicture` removed, `UpdateAvatar`, `GetPlayerProfile`, `FindAccountSummary` profile-ID bug fixed); database rebuild scripts and README section; AccountView redesign with `AccountSettingsView`; visitor mode from search results. Committed as `642de0f` and `5bff80d`. Leslie pushed email verification (`058caed`, `3327097`, `dc59eed`); `restore_database.sql` updated so restored accounts stay verified; `MailSettings.config` placed on Serp's PC.
- 20/11/2026: step 3a (scoring) written and wired; MSTest removed from the production projects (restored to `8974d2c`); test project added to the server solution. Not built yet.
- 20/11/2026: match contract written (2 contract interfaces changed, 9 data contracts added, server stubs, client callback events); not built yet.
- 20/11/2026: card descriptions rewritten for the 7.3 rules (both languages); B1 written (server channel watching, room binding with keep-alives, client `Leave`/`ConnectionLost`, `MainWindow_Closing`), not built yet.
- 20/11/2026: match rules written as PROJECT_NOTES 7.3 and approved by Serp (rule 4.2 changed: clicking a card means Ready); section 7.2 table corrected; "Card rules" and "Match phases" pending decisions closed.
- 20/11/2026: steps 5b (server turn loop, `MatchFlow`) and 5c (placeholder match controls) written, not built; `LobbyRegistryTests` now 10 (the 5a test that expected the host to end the match was wrong under rule 8.3 and was replaced).
- 20/11/2026: step 5a (Start Game button to a placeholder `MatchView`) written, not built; 8 `LobbyRegistryTests` cases and 8 `MatchOptionsTests` rows added.
- 20/11/2026: step 3b (`Match`, `MatchPlayer`, `MatchRegistry`, `PlayedCard`, `RoundScore`, `MatchStanding`, `FindPlacements`, 33 new test cases) written after checking it against Revision 7 (fixed: 15.6 unlocked hand reads, 15.4 double turn resolution, 6.5 Try names, 12 untested members, 8.2 parameter count, 7.1 one long line). Not built yet.
- 20/11/2026: ProfileSidePanel avatar sizing explained (Image without fixed size inside a padded Border). PlaytestView removed; A3 (Domain to `Server\`, card classes to Logic, enums to Domain) and A2 (client renamed to `SushiGo.Client`) done on disk, not yet built or committed. Notes updated.
