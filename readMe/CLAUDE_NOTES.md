# SushiGo — Claude Handoff Notes

Working notes for continuing this project with Claude across chats. PROJECT_NOTES.md holds the design and the team's decisions; the coding standard (Revision 6) holds the code rules; this file holds **where the work stands, how the sessions are run, and what is half done**. Read all three before changing anything.

Last updated: 11/11/2026, after the sessions that built the multiplayer lobby (create a room, join it by code from another PC, live player list).

---

## 1. How to start the next chat

1. Ask Claude to read `readMe/CLAUDE_NOTES.md`, `readMe/PROJECT_NOTES.md` and the coding standard, then **check the project on disk** (files and `git log`) before answering; Serp and Leslie both push between chats.
2. Say which item of section 8 (Next steps) to continue with.
3. Claude updates this file at the end of each session.

## 2. How Serp wants to work

- Learning C#, WPF, WCF and EF6 for the first time; strong Java background (Swing/JavaFX, JDBC DAOs). Java comparisons help (`using` ≈ try-with-resources, `:` ≈ extends/implements, `Guid` ≈ `UUID`, proxy ≈ RMI stub, C# `event` ≈ Swing listener list, `?.` ≈ `if (x != null)`).
- Step by step: explain every new keyword and line, then pause at a checkpoint (build, run, test) before the next step.
- Complete files, not fragments. Code without comments, except `// TODO:` and `// FIXME:` (standard 9.1–9.2).
- Read the request literally:
  - a question gets an answer, with no code changes;
  - "show me the code" or "write the code (don't implement)" means the full files go in the chat;
  - "write them", "make the changes" or "add …" means Claude writes into the project.
- Check what Serp actually wrote before suggesting the next step; Visual Studio often leaves project files unsaved (`Ctrl+Shift+S` before reviewing).
- Every rule cited by section number of the standard.
- Team of two: **Serp** (lobby, WCF rooms) and **Leslie** (views and styling, statistics, debug window). Leslie's layouts win on looks, our logic stays.

## 3. Repository as it is on disk

```
Sushi-Gov3/
├─ README.md                        setup, daily git workflow, two-PC test
├─ readMe/                          PROJECT_NOTES.md, CLAUDE_NOTES.md, coding standard (.docx, Revision 6)
├─ Server/SushiGo.Server.slnx
│  ├─ SushiGo.Host/                 Program.cs (opens ServiceHost), App.config (WCF + connection string)
│  ├─ SushiGo.Services/             SushiGoService partials: Account, Profile, Room, Debug
│  │  │                             FaultFactory.cs, RoomCallbackRegistry.cs
│  │  └─ Contracts/                 IAccountService, IProfileService, IRoomService + IRoomServiceCallback,
│  │                                IAccountMaintenanceService (file IDebugService.cs), data contracts, enums,
│  │                                ServiceFault, ServiceErrorCode
│  ├─ SushiGo.Logic/                PasswordHasher, RegistrationRules/Validator, SessionRegistry, LoggedInPlayer,
│  │                                GameRules, RoomCodeGenerator, Lobby, LobbyRegistry, JoinLobbyStatus
│  ├─ SushiGo.DataAccess/           SushiGoContext, AccountDao, ProfileStatsDao, DebugAccountDao, models;
│  │                                Entities/ Account, Profile, ProfileStats, Room, RoomStatus
│  └─ ScriptsBD/                    crear_bd_tablas.sql, insertar_usuarios_prueba.sql
└─ SushiGov3/SushiGov3.slnx         client, still named SushiGov3 (target: Client\SushiGo.Client)
   └─ SushiGov3/
      ├─ Views/                     MainWindow (NavigateTo), LogInMenuView, RegisterMenuView, MainMenuView,
      │                             RoomView, StatisticsView, ProfileStatsView
      ├─ Debugging/                 DebugWindow (lists and deletes accounts through AccountMaintenanceService)
      ├─ ServiceAccess/             SessionStore, ServiceClientCloser, RoomConnectionStore, RoomServiceCallback
      ├─ Localization/              LanguageManager.ToggleLanguage()
      ├─ Connected Services/        SushiGoServer service reference (generated)
      └─ Properties/                Strings.resx / Strings.es.resx / Strings.Designer.cs (keys follow standard 14.2)
```

Runtime facts:
- SQL Server Express `localhost\SQLEXPRESS`, Windows Authentication, database `sushi_go_db`. Test users `test1`–`test4` (emails `testN@example.com`), all with the same password (Serp knows it; the script holds only the BCrypt hash).
- WCF:
  - Base address `net.tcp://localhost:8090/SushiGoService`, binding `SushiGoTcpBinding` with `<security mode="None"/>`.
  - Endpoints: `AccountService`, `RoomService` (duplex), `ProfileService`, `AccountMaintenanceService` and `mex`.
  - Service class `SushiGo.Services.SushiGoService`, one partial class with one file per contract. Its instance mode is the default per-session one, so anything shared between players must be `static`.
- Client service reference:
  - Namespace `SushiGov3.SushiGoServer`.
  - Run Update Service Reference with the server running, after every contract change.
  - **Every update re-adds `<identity>` blocks and may change security in the client `App.config`.** Afterwards, delete the `<identity>` blocks and keep `<security mode="None">` on every binding.
- Run order: server solution with Ctrl+F5, then client with F5.

## 4. Feature status

| Feature | Status |
|---|---|
| Login | Done. Username or email; returns a session token registered in `SessionRegistry` (Logic); client keeps it in `SessionStore` |
| Registration (CU01, v1) | Done. `RegistrationStatus Register(username, email, password)`, no email verification yet |
| Main menu | Done. Leslie's layout; "Play" fades into a Create Room button and a Join Room text box (Enter joins) |
| Statistics | Done by Leslie. `IProfileService.GetStatistics(sessionToken)` → `StatisticsView` |
| Debug window | Done by Leslie. Server contract renamed from `IDebugService` to `IAccountMaintenanceService` on 10/11 |
| Lobby: create, join by code, leave | Works across two PCs |
| Lobby: live player list (slots 1–4, join/leave/room-closed callbacks) | Code finished 10/11; **builds after the 11/11 fix, not yet tested on two PCs** |
| Faults | `ServiceFault`, `ServiceErrorCode` (DatabaseUnavailable, SessionExpired, Unexpected), `FaultFactory` exist; Room throws `SessionExpired`. The try/catch boundary per operation is **not done** (TODOs) |
| Serilog, global exception handlers | **Not started**; `Console.WriteLine` placeholders with TODOs |

## 5. How the lobby works

**Server**
- `LobbyRegistry` (Logic) holds the lobbies:
  - a static `Dictionary<string, Lobby>` keyed by room code, guarded by `lock (lobbiesLock)`;
  - `TryCreateLobby(host, out lobby)`;
  - `JoinLobby(player, code, out lobbyPlayers)` returns a `JoinLobbyStatus` and a copy of the players;
  - `LeaveLobby(profileId, out isLobbyClosed)` returns the remaining players. When the host leaves, the lobby is removed and `isLobbyClosed = true`.
- `Lobby` keeps the players in join order; the host is always first. `GameRules` holds `RoomCodeLength` and the room limits.
- `IRoomService` (`SessionMode.Required`, `CallbackContract = IRoomServiceCallback`):
  - `CreateRoom` and `JoinRoom` are initiating;
  - `LeaveRoom` is one-way and terminating.
- `IRoomServiceCallback` has `NotifyPlayerJoined(username)`, `NotifyPlayerLeft(username)` and `NotifyRoomClosed()`, all one-way.
- `SushiGoService.Room.cs`:
  - stores the caller in the per-session field `roomPlayer`;
  - registers the caller's callback in `RoomCallbackRegistry`, a static `ConcurrentDictionary<int profileId, callback>` that drops dead callbacks;
  - after a join or leave, notifies the other players.
- `JoinRoomResult` = `Status` + `PlayerUsernames`, in order.

**Client**
- `RoomConnectionStore` keeps one `RoomServiceClient`, plus its `RoomServiceCallback` (`Callback` property), open while the player is in a room. `CreateClient()` opens it; `Close()` closes it.
- `RoomServiceCallback` turns each server call into a C# event: `PlayerJoined`, `PlayerLeft`, `RoomClosed`.
- `RoomView(roomCode, playerUsernames)`:
  - keeps a `List<string>` and an array of the four slot TextBlocks; `ShowPlayers()` puts player *i* in slot *i*;
  - subscribes to the events in the constructor and unsubscribes on Cancel or when the room closes;
  - on `RoomClosed`, shows `RoomClosedMessage` and goes back to the main menu.
- Callbacks arrive on the UI thread because the client is created inside a UI handler, so no `Dispatcher` is needed.
- `MainMenuView`:
  - Create opens `RoomView(code, [own username])`;
  - Join opens `RoomView(code, result.PlayerUsernames)`.

## 6. Testing on two PCs

- Server PC: run the Host. Windows Firewall needs an inbound rule for TCP 8090.
- Use the Wi-Fi IPv4 from `ipconfig`, **not** the VirtualBox adapter `192.168.56.1`.
- Check from the other PC with `Test-NetConnection <ip> -Port 8090`.
- Other PC (Leslie): build the client, or copy Serp's freshly built `SushiGov3\SushiGov3\bin\Debug` folder. In `bin\Debug\SushiGov3.exe.config`, replace `localhost` with the server IP in every endpoint, then run `SushiGov3.exe` by double-clicking it.
- **Never commit the IP.** `App.config` stays on `localhost`.
- "Could not connect to server" right after login usually means one of these:
  - an old client build without the RoomService endpoint;
  - `<identity>` blocks or security not set to None in the config;
  - the wrong IP.

## 7. Known problems and half-done work

- **11/11 build break (fixed, not yet committed):**
  - Cause: Leslie renamed the debug contract on the server (`IDebugService` → `IAccountMaintenanceService`, `GetAccounts` → `GetRegisteredAccounts`, `DebugAccount` → `RegisteredAccount`). After the service reference was updated on 10/11, `Debugging/DebugWindow.xaml.cs` still used `DebugServiceClient`, `DebugAccount` and `GetAccountsAsync`, so the client stopped compiling. The last good exe was from 10/11 09:18.
  - Fix: `DebugWindow.xaml.cs` now uses `AccountMaintenanceServiceClient`, `RegisteredAccount[]` and `GetRegisteredAccountsAsync()`.
  - Lesson: after Update Service Reference, rebuild the whole client and grep for the old type names.
- **Players who disconnect without leaving:** closing the window or a crash leaves the player in the lobby, and the host never gets `NotifyPlayerLeft`. Planned fix:
  - server: subscribe to `OperationContext.Current.Channel.Faulted`/`Closed` in Create/Join and run the same leave logic;
  - client: call `LeaveRoom` when `MainWindow` is closing.
- `SessionRegistry` never removes tokens (no logout yet).
- `LeaveRoom` is one-way, so an exception there cannot reach the client; it still needs a catch-and-log (TODO in the code).
- **Names that don't match their types (Leslie's rename; agree with her before renaming):**
  - `Contracts/IDebugService.cs` holds `IAccountMaintenanceService`;
  - `Contracts/DebugAccount.cs` holds `RegisteredAccount`;
  - `SushiGoService.Debug.cs` implements it;
  - DataAccess: `DebugAccountDao` and `DebugAccountSummary`.
- Orphan files on disk that are not in the csproj, to delete: `Views/RegisterMenu.xaml(.cs)` and `ServiceAccess/Session.cs` (an old duplicate of `SessionStore`). `Views/ProfileStatsView` is in the csproj but nothing opens it; ask Leslie whether `StatisticsView` replaced it.
- `.editorconfig` (standard Appendix A) is still missing.

## 8. Next steps, in order

1. Build both solutions, commit the DebugWindow fix, give Leslie the new client build and run the lobby test on two PCs:
   - the host sees themselves in slot 1;
   - the joiner sees host 1 and themselves in slot 2, and the host's screen fills slot 2 live;
   - the joiner presses Cancel and slot 2 clears on the host's screen;
   - the host presses Cancel and the joiner gets "The host closed the room." and returns to the menu.
2. Handle disconnects without `LeaveRoom` (section 7).
3. Faults and Serilog: the try/catch boundary in every operation (standard 15.5), client logging in the catch blocks, global handlers.
4. Room features, in this order:
   - the host edits the rules (`Lobby.MaxPlayers/TotalRounds/TurnTimeSeconds`, limits in `GameRules`);
   - start the match;
   - kick a player;
   - chat;
   - friend invitations.
5. Housekeeping:
   - delete the orphans, fix the debug file names, add `.editorconfig`;
   - rename the client to `SushiGo.Client` in `Client\`;
   - create the test projects;
   - decide where the shared enums live.
6. Later: email verification for registration (PendingRegistrationStore, Gmail SMTP), profile editing (MainMenuView TODO), logout.

## 9. Notes for Claude

- The project lives on Serp's computer at `C:\Users\germa\Desktop\Sushi-Gov3` and is reached through the device bridge.
  - With the device shell available, edit files in place with small Python or `sed` read-modify-writes. Keep the UTF-8 BOM and CRLF that the C# files use.
  - Deleting is off by default: `rm` fails, and so do git commands that replace files. Serp commits and pushes from Visual Studio.
  - With only the commit tool, stage each write under a new file name or folder and pass `expectedMtimeMs`. Older staged paths have delivered stale versions before.
- Old-style .NET Framework `.csproj` files list every file explicitly. When adding or moving a file on disk, also update its `<Compile>`/`<Page>` entry and tell Serp to choose Reload in Visual Studio.
- Editing a `.resx` on disk requires the matching entry in `Strings.Designer.cs` (alphabetical), in both `Strings.resx` and `Strings.es.resx`.
- Diagnosing "it doesn't run":
  - compare the mtimes of `bin\Debug\*.exe` with those of the source files;
  - fresh `obj\Debug\Views\*.g.cs` with an old exe means the XAML compiled and the C# did not.
- Lines are at most 120 characters (standard 7.1). Check before writing.
- The standard is a .docx; edit its XML (docx skill), keep PROJECT_NOTES and the standard in step, and bump the revision with a line in section 18.
