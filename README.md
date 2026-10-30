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
Server/      SushiGo.Server.slnx — SushiGo.Host, SushiGo.Services, ScriptsBD
SushiGov3/   SushiGov3.slnx — WPF client
readMe/      project notes and coding standard
```
