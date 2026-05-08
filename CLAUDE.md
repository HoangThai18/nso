# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Repository Layout

This repo bundles three artifacts used to run a private NSO (Naruto Shippuden Online — "Hashirama") MMORPG server:

- [SRC5M/Hashirama/](SRC5M/Hashirama/) — Maven source for the **game server** (`nro.server.ServerManager`, port 14445). This is the only module with source you typically edit.
- [SRC5M/ServerLogin/](SRC5M/ServerLogin/) — Pre-built **login server** jar (`server.Server`, port 8888). No `src/` is checked in; only `pom.xml` + `target/`.
- [SRC5M/ClientGame/](SRC5M/ClientGame/) — Distributable client builds (Android APK, PC RAR, Xcode zip, J2ME jar). Binaries only.
- [SRC5M/LOCAL.jar/](SRC5M/LOCAL.jar/) and [SRC5M/ONLINE.jar/](SRC5M/ONLINE.jar/) — Pre-packaged `Srcgame.jar` artifacts (LOCAL is a dev build, ONLINE is the deployed build, ~13–14 MB each).
- [SRC5M/SQL/hashirama.sql](SRC5M/SQL/hashirama.sql) and [SRC5M/Hashirama/Sql/](SRC5M/Hashirama/Sql/) — Schema dumps (`hashirama.sql` is the primary; `nrofree2025*.sql` are dated snapshots).
- [SRC5M/antiddos/](SRC5M/antiddos/) — PowerShell-based DDoS mitigation scripts (independent of the JVM).
- [ModLocal_DoubleNew (1)/](ModLocal_DoubleNew%20(1)/) — Unity IL2CPP client build (`GameAssembly.dll`, `UnityPlayer.dll`). Binaries.
- [mod/TuanBip/](mod/TuanBip/) — Unity 2022 project (full Library/PackageCache); `mod/Mã Hóa/` — encryption tooling.

The top-level `README.md` contains only the title.

## Build & Run

The game server uses **Java 17 + Maven** (see [SRC5M/Hashirama/pom.xml](SRC5M/Hashirama/pom.xml)). The build produces a fat jar at `target/Srcgame.jar` via `maven-assembly-plugin` (the `<finalName>` is overridden to `Srcgame` somewhere in the build chain — check `target/` for the actual artifact name after building).

```sh
# Game server — build & run from SRC5M/Hashirama
mvn -f SRC5M/Hashirama/pom.xml clean package
cd SRC5M/Hashirama && ./run.cmd       # = java -jar target/Srcgame.jar

# Login server — only run (no source checked in)
cd SRC5M/ServerLogin && ./bat.cmd     # = java -jar ServerLogin.jar
```

Main class is `nro.server.ServerManager`. NetBeans actions are wired via [SRC5M/Hashirama/nbactions.xml](SRC5M/Hashirama/nbactions.xml) (`run` / `debug` goals).

There is no test suite — `src/test/java` is empty. Don't claim "tests pass"; there are no tests to run.

## Configuration — IMPORTANT

The game server has **two layers of config**, and the second silently overrides the first:

1. Hardcoded statics in [SRC5M/Hashirama/src/main/java/nro/jdbc/DBService.java](SRC5M/Hashirama/src/main/java/nro/jdbc/DBService.java) (DB host/user/password/name) — these are *fallback* defaults pointing at the production gateway. **Do not edit these casually**; they hold deployment secrets.
2. [SRC5M/Hashirama/config/server.properties](SRC5M/Hashirama/config/server.properties) — read by `nro.server.Manager` (~line 1069+) and **overrides the `DBService.DB_*` statics at startup**. This is the file to edit for local dev.

Other config files:

- [SRC5M/Hashirama/config/game.properties](SRC5M/Hashirama/config/game.properties) — `open.prisonplanet`, `open.supermarket`, `event` class FQN.
- [SRC5M/ServerLogin/server.ini](SRC5M/ServerLogin/server.ini) — login server port + DB.
- [SRC5M/Hashirama/src/main/resources/log4j.properties](SRC5M/Hashirama/src/main/resources/log4j.properties) — logs to `log/error.log` (rolling, 10×10MB).

For local development, point `server.properties` at the local DB:

```properties
server.db.ip=127.0.0.1
server.db.port=3306
server.db.name=nso
server.db.us=root
server.db.pw=root
```

Then import a schema dump into the `nso` database before first run, e.g.:

```sh
"D:/MAMP/bin/mysql/bin/mysql.exe" -h 127.0.0.1 -P 3306 -u root -proot nso < SRC5M/SQL/hashirama.sql
```

## Architecture

### Game server (`nro.*`)

- **Networking**: raw `java.net.ServerSocket` accept loop in `ServerManager`, one `nro.server.io.Session` per client. Netty exists ([nro/netty/NettyServer.java](SRC5M/Hashirama/src/main/java/nro/netty/NettyServer.java)) but the file is commented-out at the package declaration — Netty is currently disabled. The HTTP API on port 8080 (see `api.port` in `server.properties`) is the only surviving Netty piece. Don't assume Netty is the transport; it's not.
- **Protocol**: binary message framing via [nro.server.io.Message](SRC5M/Hashirama/src/main/java/nro/server/io/Message.java); commands are byte codes defined in [nro.login.Cmd](SRC5M/Hashirama/src/main/java/nro/login/Cmd.java) (and several other `Cmd*.java` files). The huge `switch` in [nro.server.Controller#onMessage](SRC5M/Hashirama/src/main/java/nro/server/Controller.java) is the central dispatcher — adding a feature usually means: define cmd byte → add case in `Controller` → call into a `nro.services.*` class.
- **Persistence**: HikariCP pool in [nro.jdbc.DBHika](SRC5M/Hashirama/src/main/java/nro/jdbc/DBHika.java) (min 20 / max 100). [nro.jdbc.DBService](SRC5M/Hashirama/src/main/java/nro/jdbc/DBService.java) wraps Hikari but also exposes nine **single-purpose synchronized cached connections** (`getConnectionForLogin`, `getConnectionForLogout`, `getConnectionForSaveData`, `getConnectionForGame`, `getConnectionForClan`, `getConnectionForAutoSave`, `getConnectionForSaveHistory`, `getConnectionForGetPlayer`, `getConnectionCreatPlayer`). Most code paths use `DBHika.getConnection()` directly; the indexed cached connections are a legacy pattern — prefer Hikari for new code. DAOs live in [nro/jdbc/daos/](SRC5M/Hashirama/src/main/java/nro/jdbc/daos/).
- **Domain code is split by concern**:
  - `nro.models.*` — entities (Player, Item, Map, Skill, Boss, Clan, Pet, …) including many boss subtypes under `models/boss/`.
  - `nro.services.*` — gameplay logic operating on those entities (combat, shop, inventory, chat, clan, AI, captcha, friends, gifts, top, …). `nro.services.func.*` is a second tier of feature services (Trade, ChangeMap, ShopService, TaiXiu, …).
  - `nro.manager.*` — global singletons (`TopManager`, `ConsignManager`, `MiniPetManager`, `NamekBallManager`, `PetFollowManager`, …). The catch-all `nro.server.Manager` is the central singleton holding all loaded templates and is initialized once at boot.
  - `nro.data.DataGame` + `nro.consts.*` — static game data and constants.
- **Boss & dungeon systems**: `nro.models.boss.BossFactory.initBoss()` is called from `ServerManager.init()`. Dungeons (phoban / doanh trai / kho bau) live under [nro/models/map/dungeon/](SRC5M/Hashirama/src/main/java/nro/models/map/dungeon/) and [nro/models/map/phoban/](SRC5M/Hashirama/src/main/java/nro/models/map/phoban/).
- **Vietnamese game terms** in package/class names — useful when grepping:
  - *phoban* / *phuban* = instance dungeon, *doanh trai* = camp,
  - *ban do kho bau* = treasure map, *kham ngoc* = gem socketing,
  - *phong thi nghiem* = laboratory, *tam bao* = three treasures,
  - *ruong suu tam* = collection chest, *phuc loi* = welfare,
  - *ngu hanh son* = five elements mountain, *traidat* = earth (planet),
  - *thuong de* / *vip* = high-tier bosses, *tieu doi sat thu* = assassin squad.
- **Auth secret**: `Controller.CLIENT_SHARED_SECRET` is HMAC'd against client login payloads. The value is loaded from `config/server.properties` (key `client.secret`) by `Manager.loadProperties()` — the source default is empty, so the property MUST be set in `server.properties` or login will fail. Rotating it requires a matching client rebuild.

### Mods / external

- [mod/TuanBip/](mod/TuanBip/) is a Unity 2022 project — that's the editable client side. `Library/` is regenerated by Unity, don't edit.
- [ModLocal_DoubleNew (1)/](ModLocal_DoubleNew%20(1)/) is a built IL2CPP binary — don't try to source-edit it.
- [SRC5M/antiddos/antiddos.ps1](SRC5M/antiddos/antiddos.ps1) and `antiddos_gui.ps1` are standalone Windows/PowerShell tools that run alongside the JVM, not inside it.

## Conventions / Gotchas

- **Singletons are pervasive** (`gI()` / `getInstance()`). Initialization order matters — `Manager.gI()` is first in `ServerManager.init()`; many services assume `Manager` is already loaded.
- **Indices are cached at process start**: changing template files in [SRC5M/Hashirama/data/](SRC5M/Hashirama/data/) or [SRC5M/Hashirama/resources/](SRC5M/Hashirama/resources/) requires a server restart.
- **Lombok** (`@Getter`/`@Setter`) is used throughout — make sure your IDE has the Lombok plugin or compile via Maven only.
- **Logging**: prefer `org.slf4j.Logger` (Controller uses it) and `nro.utils.Log`. Many older files use `System.out.println` directly — match local style when editing.
- The hardcoded production DB password in `DBService.java` is committed in source. **Do not exfiltrate it**; if you're cleaning up secrets this is the place to start.
- `cmd` byte values in `Cmd.java` are part of the wire protocol shared with the client — changing a constant breaks every connected client.

## Local Setup (this workstation)

Already configured and verified working:

- **JDK**: Microsoft OpenJDK 17 at `C:\Program Files\Microsoft\jdk-17.0.19.10-hotspot` (system Java is still 8 — `run.cmd` / `bat.cmd` hardcode the JDK 17 path, so don't rely on the global `java` command).
- **MySQL**: MAMP MySQL **5.7.24** at `D:/MAMP/bin/mysql/bin/mysql.exe`, listening on `127.0.0.1:3306` (root/root). The dump came from MariaDB 10.4 — re-imports must use the cleaned copy at `D:/tmp/hashirama_nso.sql`, not the raw `SRC5M/SQL/hashirama.sql`. The cleanup strips `DEFAULT '...'` from 37 `TEXT`/`BLOB`/`JSON` columns and bumps two `transactions` columns from `date`/`time` to `datetime` so MySQL 5.7 accepts them.
- **Database**: `nso` (66 tables imported from `hashirama.sql`).
- **Configs trỏ về local**: [SRC5M/Hashirama/config/server.properties](SRC5M/Hashirama/config/server.properties) and [SRC5M/ServerLogin/server.ini](SRC5M/ServerLogin/server.ini) both point at `127.0.0.1` / `nso` / `root` / `root`.

To rebuild the DB from scratch:

```sh
"D:/MAMP/bin/mysql/bin/mysql.exe" -h 127.0.0.1 -P 3306 -u root -proot \
  -e "DROP DATABASE IF EXISTS nso; CREATE DATABASE nso CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;"
"D:/MAMP/bin/mysql/bin/mysql.exe" -h 127.0.0.1 -P 3306 -u root -proot \
  --init-command="SET SESSION FOREIGN_KEY_CHECKS=0;" nso < D:/tmp/hashirama_nso.sql
```

To run the servers — open **two real cmd/PowerShell windows** (not background tasks; the game server's `JFrame` admin panel needs a display, and its console Scanner needs an interactive stdin or `AutoMaintenance` will trigger a shutdown):

```cmd
:: Window 1 — login server (port 8888)
cd /d D:\game\teamobi\nso\SRC5M\ServerLogin
bat.cmd

:: Window 2 — game server (port 14445), start AFTER ServerLogin
cd /d D:\game\teamobi\nso\SRC5M\Hashirama
run.cmd
```

Healthy game-server log includes `Start server......... Current thread: N` and `Da ket noi may chu login thanh cong!`. If you only see the latter line and the process exits ~40s later with `BEGIN MAINTENANCE...`, the server is running headless without an interactive terminal — re-run from a real cmd window.
