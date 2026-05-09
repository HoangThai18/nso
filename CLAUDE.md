# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Repository Layout

Four loosely-coupled subprojects in one git repo, all serving a private **Ninja School (Teamobi)** PC port:

| Path | What | Source? | CLAUDE.md? |
|---|---|---|---|
| [ninjaschool/](ninjaschool/) | Java game server (`com.nsoz.*`) — port 14444 + AdminWeb 8088 | yes | [ninjaschool/CLAUDE.md](ninjaschool/CLAUDE.md) — read first for any server work |
| [ninjaschool/admin-web/](ninjaschool/admin-web/) | React 18 + Vite admin panel served by AdminWeb | yes | — |
| [NinjaScreenFix/](NinjaScreenFix/) | BepInEx 6 IL2CPP plugin (C#) — fixes Unity client resolution | yes | — |
| [Nso219Pc/](Nso219Pc/) | Built Unity 2022 IL2CPP PC client + BepInEx mod loader | binary | — |
| [Nso219Pc_UnitySource/](Nso219Pc_UnitySource/) | IL2CPP-decompiled Unity project (read-only reference) | exported | — |

The legacy `SRC5M/` (Hashirama/NSO server) tree was removed in commit `0d7b54e`. Anything referencing `SRC5M/`, `nro.*`, "Hashirama", or port 14445 in old docs is stale — current game server is `com.nsoz.*` on port 14444.

## Build & Run

### Game server — primary workflow
```cmd
cd /d D:\game\teamobi\nso\ninjaschool
run.bat       :: java -jar target/Nso-jar-with-dependencies.jar (JDK 21 hardcoded)
stop.bat      :: kills whoever is bound to 14444
```
Healthy boot ends with `Start server Success!` and `[AdminWeb] listening on http://127.0.0.1:8088`. Logs at [ninjaschool/logs/nso.log](ninjaschool/logs/nso.log) — `tail` it when diagnosing.

### Admin panel (React)
```sh
cd ninjaschool/admin-web
npm run dev      # Vite dev server on :5173 with /api proxy → :8088
npm run build    # → ninjaschool/admin-web/dist/ (served statically by AdminWeb)
```

### BepInEx plugin
```sh
dotnet build NinjaScreenFix/NinjaScreenFix.csproj -c Release
# Then copy bin/Release/NinjaScreenFix.dll into Nso219Pc/BepInEx/plugins/
```

### Game client
Run [Nso219Pc/run-fullscreen.bat](Nso219Pc/run-fullscreen.bat) or `run-portrait.bat`. Logs: `Nso219Pc/BepInEx/LogOutput.log` (BepInEx info), `Nso219Pc/BepInEx/ErrorLog.log` (fatal IL2CPP crashes), `Nso219Pc/preloader_*.log` (Doorstop).

There is **no test suite** in any subproject — `src/test/java` is empty, no `npm test`, no `dotnet test`. Don't claim "tests pass."

## Hot-patching the fat jar (no Maven on this box)

Maven isn't installed. For single-file Java edits the established pattern is **javac → `jar uf`** instead of a full rebuild. The previous server jar is preserved as a `*.bak` next to it (`preFarmBot.bak`, `preGiftPatch.bak`, `preDropFix.bak`, etc.) — keep that convention when patching.

```sh
# 1. Stop server first — jar is locked while server runs
# 2. Compile against the fat jar's classpath; Lombok 1.18.24 in pom is broken under JDK 21,
#    use the newer Lombok bundled with VS Code as an annotation processor:
"C:\Program Files\Microsoft\jdk-21.0.11.10-hotspot\bin\javac.exe" \
  -encoding UTF-8 \
  -cp "ninjaschool/target/Nso-jar-with-dependencies.jar;C:\Users\Thai\.vscode\extensions\redhat.java-1.54.0-win32-x64\lombok\lombok-1.18.39-4050.jar" \
  -processorpath "C:\Users\Thai\.vscode\extensions\redhat.java-1.54.0-win32-x64\lombok\lombok-1.18.39-4050.jar" \
  -d ninjaschool/target/patch-classes \
  ninjaschool/src/main/java/com/nsoz/model/Char.java

# 3. Backup, then inject the new class + every inner class (Char$1.class, Char$2.class, ...)
cp ninjaschool/target/Nso-jar-with-dependencies.jar ninjaschool/target/Nso-jar-with-dependencies.jar.preFOOFIX.bak
(cd ninjaschool/target/patch-classes && \
  "...\jar.exe" uf ../Nso-jar-with-dependencies.jar com/nsoz/model/Char*.class)

# 4. Restart via run.bat
```
**Don't omit the Lombok processorpath** — Char.java and many siblings are decorated with `@Getter`/`@Setter`. Compiling without it gives ~165 "cannot find symbol" errors against generated accessors.

## Local Setup

Already configured and verified working:

- **JDK 21** at `C:\Program Files\Microsoft\jdk-21.0.11.10-hotspot` — pinned in `ninjaschool/run.bat`, `start.bat`, `run-app.bat`. The system `java` is something older; never rely on `PATH`.
- **MySQL** at `D:/MAMP/bin/mysql/bin/mysql.exe`, listening `127.0.0.1:3306` (root/root). Database name **`nsozace`** (per `ninjaschool/config.properties:db.dbname`). Schema dump: [ninjaschool/nsoz.sql](ninjaschool/nsoz.sql).
- **MongoDB** is referenced in `config.properties` (port 27017) but the server boots without it on this box; MongoDB is optional unless a feature explicitly fails to load.
- **.NET SDK 10 preview** is available for building `NinjaScreenFix.dll`.
- **Node + npm** for `admin-web` (Vite 5.4 + React 18.3).

## Conventions / Gotchas

- **`config.properties` is UTF-8 with mojibake comments** (`Ã ¢...`). Don't edit in plain ASCII tools or you'll mangle the comment block. Server reads config through [server/Config.java](ninjaschool/src/main/java/com/nsoz/server/Config.java).
- **Game protocol is binary** — command bytes are in [constants/CMD.java](ninjaschool/src/main/java/com/nsoz/constants/CMD.java) and the central dispatcher is the giant switch in [network/Controller.java](ninjaschool/src/main/java/com/nsoz/network/Controller.java). Changing a CMD constant breaks every connected client.
- **BepInEx IL2CPP gotcha**: `Camera.allCameras` throws `AccessViolationException` via Il2CppInterop when the scene is mid-transition or empty, killing the whole game process. Use `FindObjectsOfType<Camera>()` inside try/catch instead. See [NinjaScreenFix/ScreenFix.cs](NinjaScreenFix/ScreenFix.cs) for the working pattern.
- **AdminWeb static fallback**: [web/AdminWeb.java](ninjaschool/src/main/java/com/nsoz/web/AdminWeb.java) serves [admin-web/dist/](ninjaschool/admin-web/dist/) when present, otherwise falls back to an embedded HTML. Always `npm run build` after editing React sources, or the deployed panel won't reflect changes.
- **AdminWeb has no auth token by default** (`admin.web.token=` empty in config). It binds to `localhost` only — never expose to the internet without setting the token.
- **Hardcoded JDK paths in `.bat` files**: if you upgrade the JDK, update `JAVA_HOME` in `run.bat`, `start.bat`, and `run-app.bat` together.
- The Vietnamese game-term glossary (phoban, doanh trai, kham ngoc, etc.) and architectural deep-dive live in [ninjaschool/CLAUDE.md](ninjaschool/CLAUDE.md). Read that before grepping.
