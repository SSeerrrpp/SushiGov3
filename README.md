# Sushi Go

Multiplayer recreation of the *Sushi Go!* card game. WPF client + WCF server, .NET Framework 4.8, SQL Server.

Full notes: [readMe/PROJECT_NOTES.md](readMe/PROJECT_NOTES.md)

## Setting up on a new PC

1. Install **Visual Studio 2026** (or the version that opens `.slnx` files) with the **.NET desktop development** workload. In the installer's *Individual components* tab, make sure **.NET Framework 4.8 targeting pack** and **Windows Communication Foundation** are checked.
2. Install **SQL Server** (Developer or Express) and **SQL Server Management Studio**.
3. Install **Git** (or GitHub Desktop) and clone:
   ```
   git clone https://github.com/<your-user>/Sushi-Gov3.git
   ```
4. In SSMS, run `Server/ScriptsBD/crear_bd_tablas.sql`, then `Server/ScriptsBD/insertar_usuarios_prueba.sql`.
5. Open `Server/SushiGo.Server.slnx` and `SushiGov3/SushiGov3.slnx` in Visual Studio and build.

## Daily workflow between PCs

- Before you start working: `git pull`
- When you stop: `git add -A`, `git commit -m "what you did"`, `git push`

## Structure

```
Server/      SushiGo.Server.slnx — SushiGo.Host, SushiGo.Services (Contracts/), SushiGo.Logic, SushiGo.DataAccess, ScriptsBD
SushiGov3/   SushiGov3.slnx — WPF client
readMe/      PROJECT_NOTES.md, CLAUDE_NOTES.md (where the work stands), coding standard
```

## Testing on two PCs

1. On the PC that runs the server, allow inbound TCP port 8090 in Windows Firewall and note its Wi-Fi IPv4 address (`ipconfig`; not the VirtualBox `192.168.56.1` adapter).
2. Start `SushiGo.Host` on that PC.
3. On the other PC, build the client (or copy a fresh `SushiGov3/SushiGov3/bin/Debug` folder), open `bin/Debug/SushiGov3.exe.config`, replace `localhost` with the server's IP in every endpoint, and run `SushiGov3.exe`.
4. Never commit the IP: `App.config` stays on `localhost`.
