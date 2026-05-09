package com.nsoz.web;

import com.nsoz.bot.FarmingBotManager;
import com.nsoz.bot.FarmingNinja;
import com.nsoz.clan.Clan;
import com.nsoz.db.jdbc.DbManager;
import com.nsoz.item.Item;
import com.nsoz.item.ItemFactory;
import com.nsoz.item.ItemManager;
import com.nsoz.item.ItemTemplate;
import com.nsoz.model.Char;
import com.nsoz.server.Config;
import com.nsoz.server.GlobalService;
import com.nsoz.server.LuckyDrawManager;
import com.nsoz.server.Ranked;
import com.nsoz.server.Server;
import com.nsoz.server.ServerManager;
import com.nsoz.server.SpawnBossManager;
import com.nsoz.stall.StallManager;
import com.nsoz.util.Log;
import com.sun.net.httpserver.HttpExchange;
import com.sun.net.httpserver.HttpHandler;
import com.sun.net.httpserver.HttpServer;
import org.json.simple.JSONArray;
import org.json.simple.JSONObject;
import org.json.simple.parser.JSONParser;

import java.io.File;
import java.io.IOException;
import java.io.OutputStream;
import java.io.RandomAccessFile;
import java.net.InetSocketAddress;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.Properties;

/**
 * Admin web panel embedded inside the game JVM.
 *  - GET /            → React SPA from admin-web/dist (fallback to embedded AdminHtml)
 *  - /assets/*        → built CSS/JS
 *  - /api/*           → REST endpoints (token-protected)
 *
 * Default bind: 127.0.0.1 only — flip `admin.web.bind=any` in config.properties to expose externally.
 */
public class AdminWeb {

    private static HttpServer server;
    private static String token;
    private static File distDir;
    private static final String LOG_PATH = "logs/nso.log";

    public static synchronized void start() {
        if (server != null) return;
        try {
            int port = readIntProp("admin.web.port", 8088);
            String bind = readStringProp("admin.web.bind", "localhost");
            token = readStringProp("admin.web.token", "");
            String host = "any".equalsIgnoreCase(bind) ? "0.0.0.0" : "127.0.0.1";
            File d = new File("admin-web/dist");
            distDir = d.isDirectory() && new File(d, "index.html").isFile() ? d : null;

            server = HttpServer.create(new InetSocketAddress(host, port), 0);
            server.createContext("/", AdminWeb::handleStatic);
            server.createContext("/api/info", auth(AdminWeb::handleInfo));
            server.createContext("/api/bots", auth(AdminWeb::handleBots));
            server.createContext("/api/players", auth(AdminWeb::handlePlayers));
            server.createContext("/api/players/kick", auth(AdminWeb::handleKick));
            server.createContext("/api/players/message", auth(AdminWeb::handleMessage));
            server.createContext("/api/players/broadcast", auth(AdminWeb::handleBroadcast));
            server.createContext("/api/players/gift", auth(AdminWeb::handleGift));
            server.createContext("/api/config", auth(AdminWeb::handleConfig));
            server.createContext("/api/admin/action", auth(AdminWeb::handleAdminAction));
            server.createContext("/api/boss", auth(AdminWeb::handleBoss));
            server.createContext("/api/lucky", auth(AdminWeb::handleLucky));
            server.createContext("/api/logs", auth(AdminWeb::handleLogs));
            server.createContext("/api/items", auth(AdminWeb::handleItemSearch));
            server.setExecutor(null);
            server.start();
            Log.info("[AdminWeb] listening on http://" + host + ":" + port
                    + (token.isEmpty() ? " (no token)" : " (token required)")
                    + (distDir != null ? " (React build)" : " (embedded HTML)"));
        } catch (Exception ex) {
            Log.error("[AdminWeb] start failed: " + ex.getMessage(), ex);
        }
    }

    public static synchronized void stop() {
        if (server != null) {
            server.stop(0);
            server = null;
        }
    }

    // ---------------- static / SPA ----------------

    private static void handleStatic(HttpExchange ex) throws IOException {
        String path = ex.getRequestURI().getPath();
        if (path.startsWith("/api/")) {
            send(ex, 404, "text/plain", "404");
            return;
        }
        if (distDir != null) {
            String rel = path.equals("/") ? "/index.html" : path;
            File f = new File(distDir, rel.substring(1));
            // Resolve symlinks/.. and ensure file is within distDir
            try {
                String canonRoot = distDir.getCanonicalPath();
                String canonFile = f.getCanonicalPath();
                if (!canonFile.startsWith(canonRoot)) {
                    send(ex, 403, "text/plain", "forbidden");
                    return;
                }
            } catch (IOException ioe) {
                send(ex, 404, "text/plain", "404");
                return;
            }
            if (f.isFile()) {
                byte[] bytes = Files.readAllBytes(f.toPath());
                ex.getResponseHeaders().add("Content-Type", contentTypeFor(f.getName()));
                ex.getResponseHeaders().add("Cache-Control", path.startsWith("/assets/") ? "public, max-age=86400" : "no-store");
                ex.sendResponseHeaders(200, bytes.length);
                try (OutputStream os = ex.getResponseBody()) { os.write(bytes); }
                return;
            }
            // SPA fallback: serve index.html for client-side routes
            File idx = new File(distDir, "index.html");
            if (idx.isFile()) {
                byte[] bytes = Files.readAllBytes(idx.toPath());
                ex.getResponseHeaders().add("Content-Type", "text/html; charset=utf-8");
                ex.getResponseHeaders().add("Cache-Control", "no-store");
                ex.sendResponseHeaders(200, bytes.length);
                try (OutputStream os = ex.getResponseBody()) { os.write(bytes); }
                return;
            }
        }
        // Fallback: embedded vanilla HTML
        if (path.equals("/") || path.equals("/index.html")) {
            send(ex, 200, "text/html; charset=utf-8", AdminHtml.PAGE);
            return;
        }
        send(ex, 404, "text/plain", "404");
    }

    private static String contentTypeFor(String name) {
        String n = name.toLowerCase();
        if (n.endsWith(".html")) return "text/html; charset=utf-8";
        if (n.endsWith(".js")) return "application/javascript; charset=utf-8";
        if (n.endsWith(".css")) return "text/css; charset=utf-8";
        if (n.endsWith(".json")) return "application/json; charset=utf-8";
        if (n.endsWith(".svg")) return "image/svg+xml";
        if (n.endsWith(".png")) return "image/png";
        if (n.endsWith(".jpg") || n.endsWith(".jpeg")) return "image/jpeg";
        if (n.endsWith(".ico")) return "image/x-icon";
        if (n.endsWith(".woff")) return "font/woff";
        if (n.endsWith(".woff2")) return "font/woff2";
        return "application/octet-stream";
    }

    // ---------------- /api/info ----------------

    @SuppressWarnings("unchecked")
    private static void handleInfo(HttpExchange ex) throws IOException {
        JSONObject o = new JSONObject();
        Runtime rt = Runtime.getRuntime();
        long total = rt.totalMemory();
        long free = rt.freeMemory();
        long used = total - free;
        Config c = Config.getInstance();
        o.put("online", ServerManager.getNumberOnline());
        o.put("botsActive", FarmingBotManager.getInstance().size());
        o.put("memUsedMB", used / (1024 * 1024));
        o.put("memTotalMB", total / (1024 * 1024));
        o.put("expRate", c.getEXP());
        o.put("dropRate", c.getDropRate());
        o.put("maxPercentAdd", c.getMaxPercentAdd());
        o.put("sale", c.getSale());
        o.put("shinwaFee", c.getShinwaFee());
        o.put("ipAddressLimit", c.getIpAddressLimit());
        o.put("notification", c.getNotification());
        o.put("shinwa", c.isShinwa());
        o.put("arena", c.isArena());
        o.put("event", c.getEvent());
        o.put("serverID", c.getServerID());
        o.put("serverPort", c.getPort());
        o.put("dataVersion", c.getDataVersion());
        o.put("itemVersion", c.getItemVersion());
        o.put("mapVersion", c.getMapVersion());
        o.put("skillVersion", c.getSkillVersion());
        o.put("serverStarted", Server.start);
        sendJson(ex, 200, o);
    }

    // ---------------- /api/bots ----------------

    @SuppressWarnings("unchecked")
    private static void handleBots(HttpExchange ex) throws IOException {
        FarmingBotManager mgr = FarmingBotManager.getInstance();
        if (ex.getRequestMethod().equals("GET")) {
            JSONArray arr = new JSONArray();
            for (FarmingNinja b : mgr.list()) {
                JSONObject o = new JSONObject();
                o.put("id", b.id);
                o.put("name", b.name);
                o.put("level", b.level);
                o.put("classId", (int) b.classId);
                o.put("mapId", (int) b.mapId);
                o.put("zoneId", b.zone != null ? b.zone.id : -1);
                o.put("hp", b.hp);
                o.put("maxHP", b.maxHP);
                o.put("xu", b.coin);
                o.put("yen", b.yen);
                o.put("taskId", (int) b.taskId);
                o.put("x", (int) b.x);
                o.put("y", (int) b.y);
                o.put("isDead", b.isDead);
                o.put("type", b.getClass().getSimpleName());
                if (b instanceof com.nsoz.bot.AutoPlayer) {
                    com.nsoz.bot.AutoPlayer ap = (com.nsoz.bot.AutoPlayer) b;
                    o.put("lastAction", ap.getLastAction());
                    o.put("lastActionAt", ap.getLastActionAt());
                    o.put("kills", ap.getKillsTotal());
                    com.nsoz.bot.LlmPlanner.Plan plan = ap.getPlan();
                    if (plan != null) {
                        o.put("goal", plan.goal);
                        o.put("goalReason", plan.reason);
                        o.put("planTargetMap", plan.targetMap);
                    }
                }
                arr.add(o);
            }
            sendJson(ex, 200, arr);
            return;
        }
        if (ex.getRequestMethod().equals("POST")) {
            JSONObject body = readJson(ex);
            String action = str(body, "action", "spawn");
            if ("clear".equals(action)) {
                JSONObject r = new JSONObject();
                r.put("removed", mgr.despawnAll());
                sendJson(ex, 200, r);
                return;
            }
            if ("despawn".equals(action)) {
                int id = num(body, "id", 0).intValue();
                boolean ok = mgr.despawn(id);
                JSONObject r = new JSONObject();
                r.put("ok", ok);
                sendJson(ex, ok ? 200 : 404, r);
                return;
            }
            String name = str(body, "name", "WebBot");
            int level = num(body, "level", 1).intValue();
            byte classId = num(body, "classId", 0).byteValue();
            int mapId = num(body, "mapId", 0).intValue();
            int x = num(body, "x", 100).intValue();
            int y = num(body, "y", 240).intValue();
            int count = num(body, "count", 1).intValue();
            int zoneId = num(body, "zoneId", -1).intValue();
            boolean persist = bool(body, "persist", true);
            // Khi spawn nhiều bot: random class (0-5) + level ±spread mặc định để
            // mỗi bot có hành vi khác nhau. Tắt với "randomize":false.
            boolean randomize = bool(body, "randomize", count > 1);
            int spread = num(body, "spread", 5).intValue();
            int ok = 0;
            java.util.Random rng = new java.util.Random();
            for (int i = 0; i < count; i++) {
                String n = count == 1 ? name : (name + (i + 1));
                int lv = level;
                byte cls = classId;
                if (randomize) {
                    int delta = spread <= 0 ? 0 : rng.nextInt(spread * 2 + 1) - spread;
                    lv = Math.max(1, Math.min(140, level + delta));
                    cls = (byte) rng.nextInt(6); // 0..5
                }
                // Class 1+ trong NSO yêu cầu lv 10 → ép class 0 (Tân thủ) cho bot lv thấp.
                if (lv < 10) cls = 0;
                FarmingNinja bot = mgr.spawn(n, lv, cls, mapId,
                        (short) (x + (i * 8 * (i % 2 == 0 ? 1 : -1))),
                        (short) y, zoneId, persist);
                if (bot != null) ok++;
            }
            JSONObject r = new JSONObject();
            r.put("spawned", ok);
            sendJson(ex, 200, r);
            return;
        }
        send(ex, 405, "text/plain", "method");
    }

    // ---------------- /api/players ----------------

    @SuppressWarnings("unchecked")
    private static void handlePlayers(HttpExchange ex) throws IOException {
        if (!ex.getRequestMethod().equals("GET")) { send(ex, 405, "text/plain", "method"); return; }
        JSONArray arr = new JSONArray();
        List<Char> chars = ServerManager.getChars();
        int n = 0;
        for (Char c : chars) {
            if (c == null) continue;
            JSONObject o = new JSONObject();
            o.put("id", c.id);
            o.put("name", c.name);
            o.put("level", c.level);
            o.put("classId", (int) c.classId);
            o.put("mapId", (int) c.mapId);
            o.put("hp", c.hp);
            o.put("isBot", c.isBot);
            arr.add(o);
            if (++n >= 200) break;
        }
        sendJson(ex, 200, arr);
    }

    @SuppressWarnings("unchecked")
    private static void handleKick(HttpExchange ex) throws IOException {
        if (!ex.getRequestMethod().equals("POST")) { send(ex, 405, "text/plain", "method"); return; }
        JSONObject body = readJson(ex);
        String name = str(body, "name", "").trim();
        JSONObject r = new JSONObject();
        if (name.isEmpty()) { r.put("ok", false); r.put("err", "name empty"); sendJson(ex, 400, r); return; }
        Char c = ServerManager.findCharByName(name);
        if (c == null) { r.put("ok", false); r.put("err", "not found"); sendJson(ex, 404, r); return; }
        try {
            if (c.user != null && c.user.session != null) {
                c.user.session.disconnect();
            } else {
                c.close();
            }
            Log.info("[admin/web] kicked " + name);
            r.put("ok", true);
            sendJson(ex, 200, r);
        } catch (Exception e) {
            r.put("ok", false); r.put("err", e.getMessage());
            sendJson(ex, 500, r);
        }
    }

    @SuppressWarnings("unchecked")
    private static void handleMessage(HttpExchange ex) throws IOException {
        if (!ex.getRequestMethod().equals("POST")) { send(ex, 405, "text/plain", "method"); return; }
        JSONObject body = readJson(ex);
        String name = str(body, "name", "").trim();
        String msg = str(body, "msg", "");
        JSONObject r = new JSONObject();
        if (name.isEmpty() || msg.isEmpty()) { r.put("ok", false); r.put("err", "name/msg empty"); sendJson(ex, 400, r); return; }
        Char c = ServerManager.findCharByName(name);
        if (c == null) { r.put("ok", false); r.put("err", "not found"); sendJson(ex, 404, r); return; }
        try {
            c.serverMessage(msg);
            Log.info("[admin/web] msg -> " + name + ": " + msg);
            r.put("ok", true);
            sendJson(ex, 200, r);
        } catch (Exception e) {
            r.put("ok", false); r.put("err", e.getMessage());
            sendJson(ex, 500, r);
        }
    }

    @SuppressWarnings("unchecked")
    private static void handleBroadcast(HttpExchange ex) throws IOException {
        if (!ex.getRequestMethod().equals("POST")) { send(ex, 405, "text/plain", "method"); return; }
        JSONObject body = readJson(ex);
        String type = str(body, "type", "chat");
        String text = str(body, "text", "");
        JSONObject r = new JSONObject();
        if (text.isEmpty()) { r.put("ok", false); r.put("err", "text empty"); sendJson(ex, 400, r); return; }
        try {
            int n = 0;
            if ("popup".equals(type)) {
                for (Char c : ServerManager.getChars()) {
                    try {
                        if (c != null && !c.isCleaned) { c.serverMessage(text); n++; }
                    } catch (Exception ignored) {}
                }
            } else {
                GlobalService.getInstance().chat("Hệ thống", text);
                n = ServerManager.getNumberOnline();
            }
            Log.info("[admin/web] broadcast " + type + " -> " + n + ": " + text);
            r.put("ok", true);
            r.put("recipients", n);
            sendJson(ex, 200, r);
        } catch (Exception e) {
            r.put("ok", false); r.put("err", e.getMessage());
            sendJson(ex, 500, r);
        }
    }

    @SuppressWarnings("unchecked")
    private static void handleGift(HttpExchange ex) throws IOException {
        if (!ex.getRequestMethod().equals("POST")) { send(ex, 405, "text/plain", "method"); return; }
        JSONObject body = readJson(ex);
        String name = str(body, "name", "").trim();
        int itemId = num(body, "itemId", -1).intValue();
        int qty = Math.max(1, num(body, "quantity", 1).intValue());
        JSONObject r = new JSONObject();
        if (name.isEmpty() || itemId < 0) { r.put("ok", false); r.put("err", "name/itemId required"); sendJson(ex, 400, r); return; }
        Char c = ServerManager.findCharByName(name);
        if (c == null) { r.put("ok", false); r.put("err", "player not found"); sendJson(ex, 404, r); return; }
        try {
            ItemTemplate tpl = ItemManager.getInstance().getItemTemplate(itemId);
            if (tpl == null) { r.put("ok", false); r.put("err", "item template not found"); sendJson(ex, 404, r); return; }
            Item itm;
            if ((itemId >= 618 && itemId <= 637)) {
                itm = ItemFactory.getInstance().newItem9X(itemId, true);
            } else if ((itemId >= 1094 && itemId <= 1113) || (itemId >= 1130 && itemId <= 1199)) {
                itm = ItemFactory.getInstance().newItem10X(itemId, true);
            } else {
                itm = ItemFactory.getInstance().newItem(itemId);
            }
            itm.setQuantity(qty);
            boolean ok = c.addItemToBag(itm);
            Log.info("[admin/web] gift " + name + " <- " + tpl.name + " x" + qty);
            r.put("ok", ok);
            r.put("itemName", tpl.name);
            sendJson(ex, ok ? 200 : 500, r);
        } catch (Exception e) {
            r.put("ok", false); r.put("err", e.getMessage());
            sendJson(ex, 500, r);
        }
    }

    // ---------------- /api/items ----------------

    @SuppressWarnings("unchecked")
    private static void handleItemSearch(HttpExchange ex) throws IOException {
        if (!ex.getRequestMethod().equals("GET")) { send(ex, 405, "text/plain", "method"); return; }
        String q = queryParam(ex, "q", "");
        int limit = parseIntSafe(queryParam(ex, "limit", "30"), 30);
        JSONArray arr = new JSONArray();
        try {
            java.lang.reflect.Field f = ItemManager.class.getDeclaredField("itemTemplates");
            f.setAccessible(true);
            @SuppressWarnings("rawtypes")
            List list = (List) f.get(ItemManager.getInstance());
            String ql = stripDiacritics(q.toLowerCase());
            int found = 0;
            for (Object o : list) {
                if (!(o instanceof ItemTemplate)) continue;
                ItemTemplate t = (ItemTemplate) o;
                if (!ql.isEmpty()) {
                    boolean nameMatch = t.name != null && stripDiacritics(t.name.toLowerCase()).contains(ql);
                    boolean idMatch = String.valueOf(t.id).equals(ql);
                    if (!nameMatch && !idMatch) continue;
                }
                JSONObject jo = new JSONObject();
                jo.put("id", t.id);
                jo.put("name", t.name);
                jo.put("type", (int) t.type);
                jo.put("level", (int) t.level);
                arr.add(jo);
                if (++found >= limit) break;
            }
        } catch (Exception e) {
            Log.error("[AdminWeb] items: " + e.getMessage(), e);
        }
        sendJson(ex, 200, arr);
    }

    // ---------------- /api/config ----------------

    @SuppressWarnings("unchecked")
    private static void handleConfig(HttpExchange ex) throws IOException {
        if (!ex.getRequestMethod().equals("POST")) { send(ex, 405, "text/plain", "method"); return; }
        JSONObject body = readJson(ex);
        Config c = Config.getInstance();
        JSONObject r = new JSONObject();
        if (body.containsKey("expRate")) { c.setEXP(num(body, "expRate", 1).intValue()); r.put("expRate", c.getEXP()); }
        if (body.containsKey("dropRate")) { c.setDropRate(num(body, "dropRate", 1.0).doubleValue()); r.put("dropRate", c.getDropRate()); }
        if (body.containsKey("maxPercentAdd")) { c.setMaxPercentAdd(num(body, "maxPercentAdd", 0).doubleValue()); r.put("maxPercentAdd", c.getMaxPercentAdd()); }
        if (body.containsKey("sale")) { c.setSale(num(body, "sale", 0).intValue()); r.put("sale", c.getSale()); }
        if (body.containsKey("shinwaFee")) { c.setShinwaFee(num(body, "shinwaFee", 0).intValue()); r.put("shinwaFee", c.getShinwaFee()); }
        if (body.containsKey("ipAddressLimit")) { c.setIpAddressLimit(num(body, "ipAddressLimit", 1).intValue()); r.put("ipAddressLimit", c.getIpAddressLimit()); }
        if (body.containsKey("notification")) { c.setNotification(str(body, "notification", c.getNotification())); r.put("notification", c.getNotification()); }
        if (body.containsKey("shinwa")) { c.setShinwa(bool(body, "shinwa", c.isShinwa())); r.put("shinwa", c.isShinwa()); }
        if (body.containsKey("arena")) { c.setArena(bool(body, "arena", c.isArena())); r.put("arena", c.isArena()); }
        Log.info("[admin/web] config update: " + r.toString());
        sendJson(ex, 200, r);
    }

    // ---------------- /api/admin/action ----------------

    @SuppressWarnings("unchecked")
    private static void handleAdminAction(HttpExchange ex) throws IOException {
        if (!ex.getRequestMethod().equals("POST")) { send(ex, 405, "text/plain", "method"); return; }
        JSONObject body = readJson(ex);
        String action = str(body, "action", "");
        JSONObject r = new JSONObject();
        try {
            switch (action) {
                case "stop": {
                    if (Server.start) {
                        new Thread(() -> {
                            try { Server.maintance(); System.exit(0); } catch (Exception ignored) {}
                        }, "admin-maintenance").start();
                        r.put("ok", true);
                        r.put("msg", "Bảo trì đã được kích hoạt — server sẽ tắt sau khi save xong");
                    } else { r.put("ok", false); r.put("err", "server not started"); }
                    break;
                }
                case "shinwa": {
                    StallManager.getInstance().save();
                    r.put("ok", true); r.put("msg", "Đã lưu Shinwa");
                    break;
                }
                case "clan": {
                    List<Clan> clans = Clan.getClanDAO().getAll();
                    int n = 0;
                    synchronized (clans) {
                        for (Clan clan : clans) { Clan.getClanDAO().update(clan); n++; }
                    }
                    r.put("ok", true); r.put("msg", "Đã lưu " + n + " gia tộc");
                    break;
                }
                case "player": {
                    int n = 0;
                    for (Char c : ServerManager.getChars()) {
                        try {
                            if (c != null && !c.isCleaned) {
                                c.saveData();
                                if (c.clone != null && !c.clone.isCleaned) c.clone.saveData();
                                if (c.user != null && !c.user.isCleaned) c.user.saveData();
                                n++;
                            }
                        } catch (Exception ignored) {}
                    }
                    r.put("ok", true); r.put("msg", "Đã lưu " + n + " người chơi");
                    break;
                }
                case "rank": {
                    for (Char c : ServerManager.getChars()) c.saveData();
                    Ranked.refresh();
                    r.put("ok", true); r.put("msg", "Đã làm mới TOP");
                    break;
                }
                case "restartDB": {
                    DbManager.getInstance().shutdown();
                    DbManager.getInstance().start();
                    r.put("ok", true); r.put("msg", "Đã restart DB");
                    break;
                }
                case "setLevel": {
                    String name = str(body, "name", "").trim();
                    int level = num(body, "level", 0).intValue();
                    if (name.isEmpty() || level < 1 || level > 200) {
                        r.put("ok", false); r.put("err", "name + level (1..200) required");
                        sendJson(ex, 400, r); return;
                    }
                    Char c = ServerManager.findCharByName(name);
                    if (c == null) {
                        r.put("ok", false); r.put("err", "player offline / not found");
                        sendJson(ex, 404, r); return;
                    }
                    com.nsoz.admin.AdminService.getInstance().setLevel(c, level);
                    r.put("ok", true); r.put("msg", "Đã set " + name + " lên level " + level);
                    break;
                }
                default:
                    r.put("ok", false); r.put("err", "unknown action: " + action);
                    sendJson(ex, 400, r);
                    return;
            }
            Log.info("[admin/web] action " + action + " -> " + r.get("msg"));
        } catch (Exception e) {
            r.put("ok", false); r.put("err", e.getMessage());
            sendJson(ex, 500, r);
            return;
        }
        sendJson(ex, 200, r);
    }

    // ---------------- /api/boss ----------------

    @SuppressWarnings("unchecked")
    private static void handleBoss(HttpExchange ex) throws IOException {
        JSONObject r = new JSONObject();
        if (ex.getRequestMethod().equals("GET")) {
            JSONArray arr = new JSONArray();
            String[][] zones = new String[][]{
                    {SpawnBossManager.VUNG_DAT_MA_QUY, "Vùng Đất Ma Quỷ"},
                    {SpawnBossManager.THUONG, "Boss Thường"},
                    {SpawnBossManager.LANG_TRUYEN_THUYET, "Làng Truyền Thuyết"},
                    {SpawnBossManager.HANG_VI_THU, "Hang Vĩ Thú"},
            };
            for (String[] z : zones) {
                JSONObject o = new JSONObject();
                o.put("key", z[0]);
                o.put("label", z[1]);
                arr.add(o);
            }
            sendJson(ex, 200, arr);
            return;
        }
        if (!ex.getRequestMethod().equals("POST")) { send(ex, 405, "text/plain", "method"); return; }
        JSONObject body = readJson(ex);
        String key = str(body, "key", "");
        String mode = str(body, "mode", "random");
        if (!Server.start) { r.put("ok", false); r.put("err", "server not started"); sendJson(ex, 503, r); return; }
        try {
            if ("all".equals(mode)) {
                SpawnBossManager.getInstance().spawnAll(key);
                r.put("msg", "spawnAll " + key);
            } else {
                SpawnBossManager.getInstance().spawnRandom(key);
                r.put("msg", "spawnRandom " + key);
            }
            r.put("ok", true);
            Log.info("[admin/web] boss " + mode + " " + key);
            sendJson(ex, 200, r);
        } catch (Exception e) {
            r.put("ok", false); r.put("err", e.getMessage());
            sendJson(ex, 500, r);
        }
    }

    // ---------------- /api/lucky ----------------

    @SuppressWarnings("unchecked")
    private static void handleLucky(HttpExchange ex) throws IOException {
        if (!ex.getRequestMethod().equals("POST")) { send(ex, 405, "text/plain", "method"); return; }
        JSONObject body = readJson(ex);
        String type = str(body, "type", "normal");
        JSONObject r = new JSONObject();
        try {
            new Thread(LuckyDrawManager.getInstance(), "admin-luckydraw").start();
            Log.info("[admin/web] LuckyDraw " + type);
            r.put("ok", true); r.put("msg", "LuckyDraw " + type + " started");
            sendJson(ex, 200, r);
        } catch (Exception e) {
            r.put("ok", false); r.put("err", e.getMessage());
            sendJson(ex, 500, r);
        }
    }

    // ---------------- /api/logs ----------------

    @SuppressWarnings("unchecked")
    private static void handleLogs(HttpExchange ex) throws IOException {
        if (!ex.getRequestMethod().equals("GET")) { send(ex, 405, "text/plain", "method"); return; }
        long bytes = parseLongSafe(queryParam(ex, "bytes", "65536"), 65536);
        long since = parseLongSafe(queryParam(ex, "since", "-1"), -1);
        File f = new File(LOG_PATH);
        JSONObject r = new JSONObject();
        if (!f.isFile()) { r.put("size", 0); r.put("text", ""); sendJson(ex, 200, r); return; }
        try (RandomAccessFile raf = new RandomAccessFile(f, "r")) {
            long len = raf.length();
            long start;
            if (since >= 0 && since <= len) {
                start = since;
            } else {
                start = Math.max(0, len - bytes);
            }
            raf.seek(start);
            int n = (int) Math.min(Integer.MAX_VALUE, len - start);
            byte[] buf = new byte[n];
            raf.readFully(buf);
            r.put("size", len);
            r.put("text", new String(buf, StandardCharsets.UTF_8));
            sendJson(ex, 200, r);
        } catch (Exception e) {
            r.put("size", 0); r.put("text", "log read err: " + e.getMessage());
            sendJson(ex, 500, r);
        }
    }

    // ---------------- middleware ----------------

    private static HttpHandler auth(HttpHandler inner) {
        return ex -> {
            if (!token.isEmpty()) {
                String supplied = ex.getRequestHeaders().getFirst("X-Admin-Token");
                if (supplied == null) supplied = queryParam(ex, "token", null);
                if (supplied == null || !supplied.equals(token)) {
                    send(ex, 401, "text/plain", "unauthorized");
                    return;
                }
            }
            try { inner.handle(ex); } catch (Exception e) {
                Log.error("[AdminWeb] route err: " + e.getMessage(), e);
                send(ex, 500, "text/plain", "err: " + e.getMessage());
            }
        };
    }

    // ---------------- helpers ----------------

    private static String queryParam(HttpExchange ex, String key, String def) {
        String q = ex.getRequestURI().getRawQuery();
        if (q == null) return def;
        for (String kv : q.split("&")) {
            int i = kv.indexOf('=');
            if (i > 0 && kv.substring(0, i).equals(key)) {
                try { return java.net.URLDecoder.decode(kv.substring(i + 1), StandardCharsets.UTF_8); }
                catch (Exception e) { return def; }
            }
        }
        return def;
    }

    private static int parseIntSafe(String s, int def) {
        try { return Integer.parseInt(s); } catch (Exception e) { return def; }
    }

    private static String stripDiacritics(String s) {
        if (s == null) return "";
        String n = java.text.Normalizer.normalize(s, java.text.Normalizer.Form.NFD);
        // Strip combining diacritical marks + map đ→d / Đ→d (NFD doesn't split those)
        return n.replaceAll("\\p{InCombiningDiacriticalMarks}+", "")
                .replace('đ', 'd').replace('Đ', 'd');
    }

    private static long parseLongSafe(String s, long def) {
        try { return Long.parseLong(s); } catch (Exception e) { return def; }
    }

    private static void sendJson(HttpExchange ex, int code, Object payload) throws IOException {
        send(ex, code, "application/json; charset=utf-8", payload.toString());
    }

    private static void send(HttpExchange ex, int code, String contentType, String body) throws IOException {
        byte[] bytes = body.getBytes(StandardCharsets.UTF_8);
        ex.getResponseHeaders().add("Content-Type", contentType);
        ex.getResponseHeaders().add("Cache-Control", "no-store");
        ex.sendResponseHeaders(code, bytes.length);
        try (OutputStream os = ex.getResponseBody()) {
            os.write(bytes);
        }
    }

    private static JSONObject readJson(HttpExchange ex) throws IOException {
        try {
            byte[] all = ex.getRequestBody().readAllBytes();
            if (all.length == 0) return new JSONObject();
            Object parsed = new JSONParser().parse(new String(all, StandardCharsets.UTF_8));
            return (parsed instanceof JSONObject) ? (JSONObject) parsed : new JSONObject();
        } catch (Exception e) {
            return new JSONObject();
        }
    }

    private static String str(JSONObject o, String k, String def) {
        Object v = o.get(k);
        return v == null ? def : v.toString();
    }

    private static Number num(JSONObject o, String k, Number def) {
        Object v = o.get(k);
        if (v instanceof Number) return (Number) v;
        if (v == null) return def;
        try { return Double.parseDouble(v.toString()); } catch (Exception e) { return def; }
    }

    private static boolean bool(JSONObject o, String k, boolean def) {
        Object v = o.get(k);
        if (v instanceof Boolean) return (Boolean) v;
        if (v == null) return def;
        return Boolean.parseBoolean(v.toString());
    }

    private static int readIntProp(String key, int def) {
        try {
            Properties p = new Properties();
            try (java.io.FileInputStream in = new java.io.FileInputStream("config.properties")) {
                p.load(new java.io.InputStreamReader(in, StandardCharsets.UTF_8));
            }
            return Integer.parseInt(p.getProperty(key, String.valueOf(def)));
        } catch (Exception e) { return def; }
    }

    private static String readStringProp(String key, String def) {
        try {
            Properties p = new Properties();
            try (java.io.FileInputStream in = new java.io.FileInputStream("config.properties")) {
                p.load(new java.io.InputStreamReader(in, StandardCharsets.UTF_8));
            }
            return p.getProperty(key, def);
        } catch (Exception e) { return def; }
    }
}
