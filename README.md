# Sushi Go

Multiplayer recreation of the *Sushi Go!* card game for two to four players. WPF client and WCF server on .NET Framework 4.8, with SQL Server. Team 8: Serp and Leslie.

## Documentation

| File | What it holds |
|---|---|
| [readMe/PROJECT_NOTES.md](readMe/PROJECT_NOTES.md) | Requirements, architecture, database, card rules and the team's decisions |
| [readMe/Coding_Standard_Team8_Gonzalez_Ortega.docx](readMe/Coding_Standard_Team8_Gonzalez_Ortega.docx) | The coding standard (Revision 7): how code is written and how the solutions are organized (section 4.1) |
| [readMe/CLAUDE_NOTES.md](readMe/CLAUDE_NOTES.md) | Where the work stands and what is next |

## Setting up on a new PC

1. Install **Visual Studio 2026** with the **.NET desktop development** workload. In the installer's *Individual components* tab, check **.NET Framework 4.8 targeting pack** and **Windows Communication Foundation**.
2. Install **SQL Server Express** (instance `localhost\SQLEXPRESS`, Windows Authentication) and **SQL Server Management Studio**.
3. Install **Git** (or GitHub Desktop) and clone:
   ```
   git clone https://github.com/SSeerrrpp/SushiGov3.git
   ```
4. In SSMS, run `Server/dbScripts/create_tables.sql`, then `Server/dbScripts/insert_test_users.sql`. This creates the `sushi_go_db` database and the test users `test1` to `test4`; ask Serp for their password.
5. Open `Server/SushiGo.Server.slnx` and `Client/SushiGo.Client.slnx` in Visual Studio and build both. NuGet restores the packages on the first build.

## Running

1. Start the server: in the server solution, set `SushiGo.Host` as the startup project and press **Ctrl+F5**. It listens on `net.tcp://localhost:8090/SushiGoService`.
2. Start the client: in the client solution, press **F5**. Several clients can run on the same PC.

## Daily workflow between PCs

- Before you start working: `git pull`.
- When you stop: build both solutions, then `git add -A`, `git commit -m "what you did"`, `git push`.
- After a change to a server contract, start the server and run **Update Service Reference** on the client's `SushiGoServer` reference. Then delete the `<identity>` blocks it adds to the client `App.config` and keep `<security mode="None">` on every binding.

## Rebuilding the database after a schema change

When `create_tables.sql` changes, rebuild `sushi_go_db` without losing the accounts, profiles and friendships it already has. Stop the server first, then run these three scripts in SSMS, in order:

1. `Server/dbScripts/backup_and_drop_database.sql` copies every table into a new `sushi_go_backup` database, then drops `sushi_go_db`. It stops without dropping anything if a copy fails or if `sushi_go_backup` already exists.
2. `Server/dbScripts/create_tables.sql` creates the new, empty `sushi_go_db`.
3. `Server/dbScripts/restore_database.sql` copies accounts, profiles, statistics, friendships and cards back with their original IDs and lists the restored profiles. It refuses to run if the new `sushi_go_db` already has accounts, or if the copy holds match records (`Room`, `Player`), which it does not restore yet. It drops `sushi_go_backup` only when every table has the same number of rows as the copy; otherwise it keeps it and shows an error.

Do not run `insert_test_users.sql` after a rebuild: the test users come back with the restore.

## Testing on two PCs

1. On the PC that runs the server, allow inbound TCP port 8090 in Windows Firewall and note its Wi-Fi IPv4 address (`ipconfig`; not the VirtualBox adapter `192.168.56.1`).
2. Start `SushiGo.Host` on that PC.
3. On the other PC, check the connection with `Test-NetConnection <ip> -Port 8090` in PowerShell.
4. On the other PC, build the client (or copy a fresh `Client/SushiGo.Client/bin/Debug` folder), open `bin/Debug/SushiGo.Client.exe.config`, replace `localhost` with the server's IP in every endpoint, and run `SushiGo.Client.exe`.
5. Never commit the IP: `App.config` stays on `localhost`.

If the client says it cannot connect right after login, check for an old client build, `<identity>` blocks or a security mode other than `None` in the config, or the wrong IP.
