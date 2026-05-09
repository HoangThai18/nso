# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

Private fork of **Ninja School (Teamobi)** game server in Java. Sibling project to the NSO/Hashirama server one level up (`../SRC5M/`) — same Vietnamese-mobile-MMORPG lineage but a different game and a more modern codebase: bcrypt passwords, HikariCP, optional MongoDB, WebSocket, i18n.

Maven project: `groupId=com.kitakeyos`, `artifactId=MaiHongDuc`. Top package: `com.nsoz.*`.

## Build & Run

**Java 19** required (`maven.compiler.source=19` in [pom.xml](pom.xml)) — *not* the Java 17 used by the Hashirama project next door. Pre-built fat jar already at [target/Nso-jar-with-dependencies.jar](target/Nso-jar-with-dependencies.jar).

```sh
mvn package           # rebuild
run.bat               # = java -server -Xms2G -Xmx2G -jar target/Nso-jar-with-dependencies.jar
```

Main class: `com.nsoz.server.NinjaSchool` (sets up the AWT admin window) — but the heavyweight startup logic is in `com.nsoz.server.NinjaSchooll` (note the double-L typo) / `com.nsoz.server.Server` / `com.nsoz.server.ServerManager`.

`@pause` at the end of `run.bat` keeps the cmd window open after exit. There is no test suite (`src/test/java` exists but is empty).

## Configuration

[config.properties](config.properties) is the only runtime config (single flat file — no per-environment overrides). Loaded by [Config.java](src/main/java/com/nsoz/server/Config.java) — note the file is read as **UTF-8** with escaped Vietnamese comments (`Ã...`), so editing in plain ASCII tools mangles the comment block.

Important keys:

| Key | Default | Notes |
|---|---|---|
| `server.port` | 14444 | TCP game server port |
| `db.host` / `db.port` / `db.dbname` | `localhost:3306/nsozace` | MySQL (HikariCP) |
| `db.user` / `db.password` | `root` / `` | |
| `db.minconnections` / `db.maxconnections` | 15 / 20 | HikariCP pool size |
| `mongodb.host` / `mongodb.port` / `mongodb.dbname` | `localhost:27017/admin` | **MongoDB connection is opened at startup** — server may fail boot if Mongo is unreachable; check `DbManager.start()` before assuming optional |
| `websocket.host` / `websocket.port` | `ws://localhost:8020` | Socket.IO via `io.socket:socket.io-client` outbound |
| `game.event` | `com.nsoz.event.LunarNewYear` | FQN of active event class — change to swap event |
| `game.data.version` / `game.item.version` / `game.map.version` / `game.skill.version` | 56 / 46 / 36 / 35 | Cache-busting versions; client refetches when these bump |
| `threadPoolSize` / `scheduledPoolSize` | 50 / 20 | Worker pools |
| `game.shinwa.*` | | "Shinwa" = the player auction/stall system (`com.nsoz.stall.*`) |
| `game.arena.active` | `true` | "Lôi đài" = Arena (`com.nsoz.thiendia.*` houses arena/sky-realm code) |
| `game.login.limit` | 20 | Max concurrent logins per IP |

Schema dump: [nsoz.sql](nsoz.sql) (~2.6 MB) — load into MySQL DB matching `db.dbname` before first run.

## Architecture

- **Network**: classic socket server in [server/Server.java](src/main/java/com/nsoz/server/Server.java) + Socket.IO client (outbound WebSocket bridge in [socket/SocketIO.java](src/main/java/com/nsoz/socket/SocketIO.java)). Each player session is a [network/Session.java](src/main/java/com/nsoz/network/Session.java); the central command dispatcher is [network/Controller.java](src/main/java/com/nsoz/network/Controller.java).
- **DB**: HikariCP pool managed by [db/jdbc/DbManager.java](src/main/java/com/nsoz/db/jdbc/DbManager.java). It also keeps **8 indexed `ZConnection` slots** (`GAME / LOGIN / SAVE_DATA / SERVER / UPDATE / GIFT_CODE / LOAD_CHAR / CREATE_CHAR / LOADTOP`) — same legacy single-purpose-connection pattern as the Hashirama project. Most code paths take an int index into `getConnection(int)`. SQL strings are centralized in `com.nsoz.constants.SQLStatement` and used with `PreparedStatement.setObject(...)`, so SQL injection surface is much smaller than Hashirama.
- **Auth**: passwords are bcrypt-hashed (`at.favre.lib:bcrypt:0.9.0`) — substantially better than Hashirama's plaintext.
- **Domain code** is split by concern under `com.nsoz.*`:
  - `model/` — entities (Char, Item, Mob, Map, Clan, etc.)
  - `network/`, `socket/` — protocol + dispatcher
  - `db/jdbc/` — persistence
  - `server/` — singletons (`Config`, `GameData`, `ServerManager`, `Events`, `AutoMaintenance`, `AutoSaveData`, `LuckyDraw*`, `SpawnBoss*`, `TX`, `Ranked`)
  - `event/` — time-based events; `game.event=com.nsoz.event.LunarNewYear` selects which one is active
  - `stall/` — Shinwa player auction/marketplace
  - `thiendia/` — Arena / sky-realm dungeon
  - `clan/`, `party/`, `task/`, `skill/`, `ability/`, `option/`, `fashion/`, `store/`, `effect/`
  - `bot/` — AI-controlled NPC players
  - `admin/`, `api/` — admin tooling (`api/Dao.java` is the HTTP-API DAO surface)
  - `convert/` — data migration helpers (one-off scripts)
- **Game data files** in [Data/](Data/) — `Img/{Effect,EffectAuto,Map,Mob,Object,Small}` (sprite atlases), `Lang/{vi,en}.properties` (i18n), `Map/` (map metadata). `Data/Lang/en.properties` exists, so this codebase already supports English alongside Vietnamese — easier base for non-VN deployment.
- **Logs** in [logs/](logs/), historical actions in [LichSu/](LichSu/) (`lichsu` = "history" in VN). Archive of patch screenshots in [new/](new/) (`new/image_*.png`) — irrelevant to runtime, ~MB-sized assets you can prune if cleaning up.
- **Admin UI**: `NinjaSchool` opens an AWT `Frame` titled "Manger" with 7 buttons: *Bảo trì* (maintenance), *Lưu Shinwa* (save auctions), *Lưu dữ liệu gia tộc* (save clans), *Lưu dữ liệu người chơi* (save players), *Làm mới TOP* (refresh leaderboards), *Restart DB*, *Gửi Đồ* (send items via [JFrameSendItem.java](src/main/java/com/nsoz/server/JFrameSendItem.java)). The admin frame is the only UI; running headless will throw `HeadlessException`.

## Conventions / Gotchas

- **Java 19 only**: `pom.xml` pins `maven.compiler.source/target=19`. The default JDK on this workstation (Microsoft OpenJDK 17) won't compile or run the pre-built jar — install JDK 19+ before building.
- **Two main classes**: `NinjaSchool.java` (admin frame entry — set as `Main-Class` in [pom.xml](pom.xml#L119)) and `NinjaSchooll.java` (note the double-L). Don't get them mixed up — the typo is intentional.
- **MongoDB at boot**: `DbManager` may open a Mongo connection at startup; if the local Mongo isn't running it can hang or warn. Check before starting.
- **i18n exists** — `Data/Lang/en.properties` has English copy. New player-facing strings should be added to both `vi.properties` and `en.properties`, not hardcoded.
- **Indexed `getConnection(int)` pattern**: prefer `DbManager.getInstance().getConnection()` (HikariCP) over the indexed slots when adding new code. The indexed slots are a legacy artifact (same as the Hashirama project).
- **Lombok**: dependency is `provided` scope — IDE must have the Lombok plugin or compilation will fail with "cannot find symbol" on `@Getter`/`@Setter`.
- **No git history**: `.gitignore` is committed but no `.git/` — file mtimes are the only "what changed recently" signal. Most-recent batch of edits dates Apr 2025 and May 23 2025 (`config.properties`, `target/`, `logs/`).

## Sibling project

This repo lives next to a different game server at [../SRC5M/Hashirama/](../SRC5M/Hashirama/) (NSO/Naruto/Ngọc Rồng). Common ground: same author lineage, similar singleton-heavy architecture, similar indexed-connection DB pattern. **Differences worth knowing**: this codebase uses bcrypt (Hashirama uses plaintext), supports i18n and MongoDB, has Java 19 vs 17, uses Socket.IO, and is generally more modern. Don't copy patterns blindly between them.

## Sprite system: items, masks, skins, equipment visuals

This is one of the trickiest parts of the codebase. **Read fully before modifying any sprite, mặt nạ, vũ khí, áo, etc.** — naive changes produce a "white sphere" placeholder on character.

### Two-tier atlas architecture (server vs client)

**Server side** — `Data/Img/Object/{1,2,3,4}/{N}.png`:
- N = 0..8 (9 atlases). Sizes are atlas-dependent: e.g. atlas 0=180×104, atlas 1=1284×872, atlas 3=688×480 (size 4).
- Each atlas has 4 zoom-level files (1=base, 4=highest). Coords stored in DB are size-4 absolute pixels; client divides by zoom level.
- Server-side atlases are READ from disk by `GameData.loadFile()` which **caches bytes for 1 hour with no eviction** — restart server after editing PNGs.

**Client side** — bundled in [`Nso219Pc/Ninja School 2.1.9_Data/resources.assets`](../Nso219Pc/Ninja School 2.1.9_Data/resources.assets):
- 5 atlases: `Big0..Big4`, each at 4 sizes (255², 510², 765², 1020²). Use [UnityPy](https://pypi.org/project/UnityPy/) (`pip install UnityPy`) to extract/inject.
- Client's atlas content is DIFFERENT from server's: e.g. `Big0` = character body (heads/hair/weapons/clothes), `Big1` = NPC heads + ornate masks, `Big2`/`Big3` = effects, `Big4` = inventory icons.
- **Client atlases and server atlases share NUMBERING but NOT content.** "Server atlas 3" ≠ "Client Big3".

### How a mask reaches the screen

1. Player equips item → [`Item.java`](src/main/java/com/nsoz/item/Item.java) `isUseSochi()` triggers fashion update.
2. [`FashionFromEquip.set()`](src/main/java/com/nsoz/fashion/FashionFromEquip.java) sets `owner.head = eMatNa.template.part`.
3. [`MapService.loadMask()`](src/main/java/com/nsoz/map/MapService.java) sends CMD.PLAYER_LOAD_MAT_NA with `_char.head` (= part id).
4. Client looks up `nj_part[head]`, which has 8 frames (type 0). Each frame `{id, dx, dy}` references an `nj_image` entry.
5. For each frame, client reads `nj_image[id] = {atlas, x, y, w, h}` and reads pixels from atlas at (x, y, w, h).
6. Atlas resolution: client checks `imgNew[atlas]` (server-pushed) first, falls back to `imgbig[atlas]` (bundled) — see `Assembly-CSharp/SmallImage.cs`.

### Server → client atlas push (`map.item` mechanism)

[`Service.sendItemMap()`](src/main/java/com/nsoz/network/Service.java#L171) pushes server atlases to client when player enters a map:
```sql
SELECT id, name, item FROM map WHERE id = ?;  -- item is JSON array of atlas IDs
-- e.g., [4,2,0] means push atlas 4, 2, 0 when entering this map
```
Client receives bytes via `SmallImage.reciveImage(id, data)` and stores in `imgNew[id]`. **Once stored, persists for the entire client session.** Killing the client process clears it.

`map.item` is INTENDED for map decoration atlases (trees etc), but it's the only push channel — it can also override `imgbig[N]` lookups for character body sprites IF the pushed atlas content matches what nj_image coords expect.

### DB tables

- `nj_image` (3192 rows, id 0..3191) — `smallImage` JSON: `{"id":atlas_num, "x":px, "y":px, "w":px, "h":px}`. **No gaps allowed**: server loads as ArrayList indexed by row order (no ID column in protocol). Adding entry id=N requires N rows 0..N-1 to exist.
- `nj_part` (283 rows, id 0..282) — `type` byte (0=mặt nạ/8 frames, 1=weapon/18, 2=clothes/10, 3=other/2) and `part` JSON array of frames.
- `item.type` codes: `0`=nón (stat-only, no visual), `1`=vũ khí, `2`=áo, `3`=quần, `11`=mặt nạ (head visual), etc. — see `ItemTemplate.TYPE_*`.
- `item.fashion`: `-1`=normal item, `>=0`=fashion item with special render path.
- `item.part`: links to `nj_part.id`.

### How to add a new mask/skin sprite — proper workflow

**Easiest (no atlas changes):** clone an existing nj_part — pick an unused mask sprite id from `nj_image`, add a new `nj_part` entry copying structure of e.g. `nj_part 139` (mặt nạ thợ) but with your chosen sprite ids. Item references new part. Visible immediately, no client-side work.

**Custom oni-style sprite (requires both server and client modification):**

⚠️ **DON'T blindly use UnityPy `data.save()` on resources.assets** — verified to corrupt the bundle, Unity boot then errors out with `NullReferenceException: Object reference not set to an instance of an object` on every frame. Restore from `.bak` immediately if this happens. The path forward for client-side sprite injection is a **BepInEx plugin that hot-patches Texture2D at runtime**, not pre-build bundle rewriting. Sibling [`NinjaScreenFix/`](../NinjaScreenFix/) is the working template for IL2CPP-side modifications.

The naive procedure (don't trust step 1 — it bricks the client):

1. ~~Inject into bundled atlas via UnityPy~~ → DOES NOT WORK. Either build a BepInEx plugin (preferred) or rely on server-pushed atlas (`map.item` mechanism).
2. **Mirror injection into server atlases** at same coords (`Data/Img/Object/{1,2,3,4}/{N}.png`).
3. **Add nj_image entry** — increment max id (currently 3191 → 3192): `INSERT INTO nj_image (id, smallImage) VALUES (3192, '{"id":N,"x":X,"y":Y,"w":W,"h":H}');`. **No gap allowed.**
4. **Add nj_part entry** — increment max id (currently 282 → 283): `INSERT INTO nj_part (id, type, part) VALUES (283, 0, '[{"dx":..,"dy":..,"id":3192}, ... 8 frames]');`. Frames 0–2 = your sprite, 3–7 typically reuse char face sprites (id 1, 2, 3, 4, 35) so back-of-head shows base hair when character turns.
5. **Add item entry** with `type=11`, `part=283`, `fashion=-1`.
6. **Bump `game.data.version`** so client refetches nj_image/nj_part bytes on next login.
7. **Restart server** (clears `loadFile` cache).
8. **User must close client process completely** (not just logout) to invalidate `imgbig`/`imgNew` cache, then re-login.

**Empirical finding** (from a long debugging session): even with proper server-side injection at coords inside server atlas dimensions + atlas 3 added to map.item + multiple `game.data.version` bumps + client process restart, custom sprites at coords NOT in client's bundled atlas content render as either the soccer-ball placeholder (no atlas ever delivered to client at runtime via this codebase's protocol) or a mismatched bundled sprite. The server-side push via `sendItemMap` reaches the client byte stream but does NOT replace the in-memory `imgbig` array used for character body rendering — it only populates `imgNew` for map decorations. **Conclusion: changing character body sprites requires modifying `resources.assets` content somehow** (not feasible via UnityPy without corruption), or building a BepInEx plugin.

**Practical fallback when stuck**: point your custom item's `part` field to an EXISTING `nj_part` (e.g., 139 = mặt nạ thợ). Item gets a mask visual using bundled assets — wrong art but functional. Used for items 1140–1181 (Hồn Đế / Thiên Vương / Cửu Vũ Thần Tuyến/Trâm) until BepInEx-based texture replacement is built.

### Pitfalls (these waste hours)

- **Coords stored in nj_image are size-4 absolute pixels.** Client divides by zoom for size-1/2/3 reads. Choose `x` and `y` divisible by 4 so integer division aligns cleanly across all 4 zoom levels — otherwise the lower-zoom reads land 1 pixel off.
- **Server's `Object/N/4.png` and client's `BigN_4_*.png` have DIFFERENT dimensions** (e.g. server atlas 3 is 688×480; client Big3 is 1020×1020). Coords land in different spots. Mirror the injection to BOTH sides.
- **Atlas push via map.item only fires on map enter.** The starter map (Trường Hirosaki, id=1) has `item='[]'` by default — no push. To force push, add the atlas id to the map's item array. Mass-update on the `map` table is sandboxed-blocked; use single-row UPDATEs.
- **`nj_image` and `nj_part` are loaded as ArrayList by SQL row order (no `ORDER BY`).** MySQL returns by primary key for InnoDB, so it works in practice — but a gap in id sequence breaks the array-index = id correspondence and silently corrupts every entry past the gap.
- **Client `loadFile` byte cache is 1-hour TTL with NO eviction loop** ([GameData.update()](src/main/java/com/nsoz/server/GameData.java#L134) is commented out). After editing a PNG, restart server.
- **Type 0 items (nón/hat) are stat-only, no character visual.** For visible head accessory use type 11 (mặt nạ).
- **Item.level > 127** displays negative on client — `ItemManager.setData()` writes level as signed byte. Cap at 127 for display, server still uses int internally.
- **`writeShort` for nj_image x/y means coords > 32767 break the protocol.** Stay within atlas dimensions anyway.

### Reusable Python scripts in [backup/](backup/)

- `find_empty_atlas.py` — scans an atlas for empty regions excluding referenced sprite boxes
- `extract_client_atlases.py` — dumps Big0..Big4 from `resources.assets` to PNGs for inspection
- `inject_mask_v*.py` — historical attempts at server-side atlas injection (V3 has correct size-4 coord alignment math)
- `modify_client_atlas.py` — UnityPy-based injection into resources.assets

These are the kind of one-off tools you'll rewrite per case, but they document the coord-alignment pitfalls.
