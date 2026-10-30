# SushiGo — Claude Handoff Notes

Working notes for continuing this project with Claude across chats. PROJECT_NOTES.md holds the design and the team's decisions; the coding standard (Revision 6) holds the code rules; this file holds **where the work stands, how the sessions are run, and what is half done**. Read all three before changing anything.

Last updated: 30/10/2026, end of the session that set up the WCF server, login and the start of registration.

---

## 1. How to start the next chat

1. Ask Claude to read `readMe/CLAUDE_NOTES.md`, `readMe/PROJECT_NOTES.md` and the coding standard, then **check the project on disk** before answering (files change between chats).
2. Say which item of section 7 (Next steps) to continue with.
3. Claude updates this file at the end of each session.

## 2. How Serp wants to work

- Learning C#, WPF, WCF and EF6 for the first time; strong Java background (Swing/JavaFX, JDBC DAOs). Java comparisons help (`using` ≈ try-with-resources, `:` ≈ extends/implements, `Guid` ≈ `UUID`, proxy ≈ RMI stub).
- Step by step: explain every new keyword and line, then pause at a checkpoint (build, run, test) before the next step.
- Complete files, not fragments. Code without comments, except `// TODO:` and `// FIXME:` (standard 9.1–9.2).
- When Serp asks a question, answer it; change code only when asked ("Don't change code" means explain only).
- Check what Serp actually wrote before suggesting the next step; Visual Studio often leaves project files unsaved (`Ctrl+Shift+S` before reviewing).
- Every rule cited by section number of the standard.

## 3. Repository as it is on disk

```
Sushi-Gov3/
├─ .gitignore, README.md            README's structure section is outdated (lists only Host, Services)
├─ readMe/                          PROJECT_NOTES.md, CLAUDE_NOTES.md, coding standard (.docx, Revision 6)
├─ Server/SushiGo.Server.slnx
│  ├─ SushiGo.Host/                 Program.cs (opens ServiceHost), App.config (WCF + connection string), EF6 installed
│  ├─ SushiGo.Services/             SushiGoService.Account.cs; Contracts/ IAccountService, LogInResult, LogInStatus, RegistrationStatus
│  ├─ SushiGo.Logic/                PasswordHasher, RegistrationRules, RegistrationValidator; BCrypt.Net-Next 4.2.0
│  ├─ SushiGo.DataAccess/           SushiGoContext, AccountDao, AccountCredentials, NewAccount; Entities/ Account, Profile, Stats; EF 6.5.2
│  └─ ScriptsBD/                    crear_bd_tablas.sql, insertar_usuarios_prueba.sql
└─ SushiGov3/SushiGov3.slnx         client, still named SushiGov3 (target: Client\SushiGo.Client)
   └─ SushiGov3/
      ├─ Views/                     MainWindow (frame with MainContent + NavigateTo), LogInMenuView, RegisterMenuView
      ├─ Localization/              LanguageManager.ToggleLanguage()
      ├─ ServiceAccess/             ServiceClientCloser
      ├─ Connected Services/        SushiGoServer service reference (generated)
      └─ Properties/                Strings.resx / Strings.es.resx (keys follow standard 14.2)
```

Runtime facts:
- SQL Server Express `localhost\SQLEXPRESS`, Windows Authentication, database `sushi_go_db`. Test users `test1`–`test4` (emails `testN@example.com`), all with the same password (Serp knows it; the script holds only the BCrypt hash).
- WCF: `net.tcp://localhost:8090/SushiGoService`, endpoint `AccountService` (`IAccountService`), metadata at `.../mex`. Service class `SushiGo.Services.SushiGoService` (one partial class, one file per contract).
- Client service reference namespace: `SushiGov3.SushiGoServer` (`AccountServiceClient`). Update it (server running) after every contract change.
- Run order: server solution with Ctrl+F5, then client with F5.

## 4. Tutorial roadmap and status

| Step | Topic | Status |
|---|---|---|
| 1 | Server solution and projects | Done (later restructured to one project per layer) |
| 2 | Contracts: `IAccountService`, `LogInResult`, `LogInStatus` | Done |
| 3 | `SushiGoService.Account.cs` | Done |
| 4 | Host: App.config + Program.cs | Done |
| 5 | Client: service reference, `ServiceClientCloser`, login call | Done; login works end to end |
| 6 | Faults (`ServiceFault`, `ServiceErrorCode`, `FaultFactory`, `[FaultContract]`, `TryLogIn` boundary) and Serilog on both sides, global handlers | **Not started** |
| 7 | DataAccess: EF6, entities, `SushiGoContext`, `AccountDao.FindCredentials` | Done |
| 8 | Logic: BCrypt `PasswordHasher.PasswordMatches`; real login | Done |
| 9 | Session registry so the login token identifies the player | **Not started** (token is created and discarded) |
| — | Views + navigation (`MainWindow.NavigateTo`) | Done |
| — | Registration (CU01) | **In progress, does not compile yet** (section 5) |

Login behavior: identifier is username **or** email (case-insensitive), wrong user and wrong password both return `InvalidCredentials` (no user enumeration), `AccountDeactivated` is only reported after the password matches.

## 5. Registration: exact state (does not compile)

Agreed design for the first version: one operation, no email verification yet (the code flow from CU01/PROJECT_NOTES comes later).

- `IAccountService` declares `bool Register(string username, string email, string password, string confirmPassword)`. **Agreed change:** `RegistrationStatus Register(string username, string email, string password)` — no `confirmPassword` (form-only check), a status enum instead of `bool` (standard 10.1).
- `RegistrationStatus` exists, but has both `InvalidData` and the per-field values. Agreed set: `Success, InvalidUsername, InvalidEmail, InvalidPassword, UsernameTaken, EmailTaken` (drop `InvalidData`, renumber while unused). Also: unused usings, blank lines between members.
- `SushiGoService.Register` errors: calls `PasswordHasher.HashPassword` (doesn't exist yet) and `accountDao.SaveCredentials(newCredentials)` (should be `accountDao.CreateAccount(newAccount)`); returns `bool`; doesn't use `RegistrationValidator`. Intended flow: validate with `RegistrationValidator.IsValidUsername/IsValidEmail/IsValidPassword` → check taken → `PasswordHasher.Hash` → `CreateAccount` → `Success`; catch `DbUpdateException` from a race on the UNIQUE constraints and return `UsernameTaken`/`EmailTaken` (standard 10.6).
- `PasswordHasher` needs `public static string Hash(string password)` (`BCrypt.Net.BCrypt.HashPassword`). Also remove its unused `using System.Data;`.
- `AccountDao.CreateAccount(NewAccount)` is written (Account + Profile + ProfileStats via navigation properties, one `SaveChanges`, default color constant), but **the `ProfileStats` entity doesn't exist**: `Entities/Stats.cs` is an empty `internal class Stats`. Needed: `Entities/ProfileStats.cs` (`[Table("ProfileStats")]`, key `ProfileId` with `[DatabaseGenerated(DatabaseGeneratedOption.None)]`, `[ForeignKey]` navigation to `Profile`, the four stat columns) and `public DbSet<ProfileStats> ProfileStats { get; set; }` in `SushiGoContext`. Delete `Stats.cs`.
- Taken checks: currently reuse `FindCredentials`; cleaner as `AccountDao.IsUsernameTaken` / `IsEmailTaken` returning `bool`.
- `RegistrationRules` / `RegistrationValidator` (Logic) are done: username 3–30 `[A-Za-z0-9_]`, email ≤ 254 simple pattern, password 8–64 with an uppercase letter, a digit and a symbol.
- Client `RegisterMenuView`: form (Username, Email, Password, Confirm password), empty-field and match checks done; `// TODO` where the server call goes. Still needed: the same rules as client constants (standard 6.8), the `RegisterAsync` call with the try/catch/finally pattern, one resource message per `RegistrationStatus` value, and navigating back to login on success.
- Formatting to fix: `AccountDao.cs` (leading blank line, usings order, constant between methods, blank lines), `NewAccount.cs` (blank lines between properties).

## 6. Decisions made in these sessions

Recorded in PROJECT_NOTES / standard:
- No `Dto` suffix on data contracts (standard Revision 5); a name shared with an entity or DAO model is resolved with a `using` alias in Services.
- Server split into Host, Services (with Contracts), Logic, DataAccess (standard Revision 6, PROJECT_NOTES Solution Structure). Client test project exists in the target structure. Thin library wrappers need no unit test.
- New profiles get the default favorite color `#2A9D8F` from `AccountDao.CreateAccount`.

Agreed in chat, not yet in PROJECT_NOTES:
- Registration v1 is a single `Register` call without email verification; the code flow is added later.
- `LogInStatus` has no `AccountBanned`; `Account.is_banned` is not mapped (still a pending decision in PROJECT_NOTES).
- Screens are `UserControl`s named `<Name>MenuView` in `Views/`, swapped with `MainWindow.NavigateTo`; language change re-creates the current view.
- DAO models describe one operation each (`AccountCredentials` for login, `NewAccount` = Username, Email, PasswordHash for registration).

## 7. Next steps, in order

1. Make registration compile and work (section 5), then test it from the client.
2. Add `.editorconfig` (standard Appendix A) at the repository root, so Visual Studio flags style issues.
3. Step 6: faults and Serilog (server boundary in every operation, client logging in catch blocks, global handlers).
4. Step 9: session registry for the login token; navigate to a main menu after login.
5. Housekeeping: delete `Views/RegisterMenu.xaml(.cs)` (orphans, not in the project), update README's structure, rename the client to `SushiGo.Client` in `Client\`, create the test projects.
6. Later: email verification for registration (PendingRegistrationStore, Gmail SMTP), shared-enums project decision, client `App.config` `userPrincipalName` is machine-specific (fix before testing across two PCs).

## 8. Notes for Claude

- The project lives on Serp's computer; read files through the device bridge and write with device_commit_files.
- **Stage each write under a new file name or folder.** On 29/10 two files committed from previously used staging paths (`outputs/PROJECT_NOTES.md`, `outputs/Coding_Standard_….docx`) arrived as older versions; they were restored on 30/10. After committing, re-stage and compare sizes.
- Old-style .NET Framework `.csproj` files list every file explicitly: when adding a file on disk, add its `<Compile>`/`<Page>` entry too, and tell Serp to choose Reload in Visual Studio.
- Editing a `.resx` on disk requires updating `Strings.Designer.cs` as well (or Serp runs the custom tool).
- The standard is a .docx; edit its XML (docx skill), keep both PROJECT_NOTES and the standard in step, and bump the revision with a line in section 18.
