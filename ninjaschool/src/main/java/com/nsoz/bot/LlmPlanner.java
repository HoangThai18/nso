package com.nsoz.bot;

import com.nsoz.server.Config;
import com.nsoz.util.Log;
import org.json.simple.JSONArray;
import org.json.simple.JSONObject;
import org.json.simple.parser.JSONParser;

import java.io.OutputStream;
import java.net.HttpURLConnection;
import java.net.URL;
import java.nio.charset.StandardCharsets;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import java.util.concurrent.atomic.AtomicLong;

/**
 * Lập kế hoạch chiến lược cho bot bằng DeepSeek (hoặc bất kỳ OpenAI-compatible
 * endpoint nào cấu hình ở `bot.llm.endpoint`). Gọi async, kết quả ghi vào
 * AutoPlayer.plan để state machine bám theo. Tick combat/move không phụ thuộc
 * LLM — nếu LLM tắt hoặc lỗi, bot vẫn chạy được bằng heuristic mặc định.
 *
 * Output schema (JSON object):
 * {
 *   "goal": "level_up" | "buy_gear" | "join_event" | "farm_gold" | "quest",
 *   "target_map": <int hoặc -1 nếu tự chọn>,
 *   "buy_item_ids": [<int>...],     // ưu tiên mua nếu có gold
 *   "use_skills": [<int>...],       // skill ưu tiên dùng
 *   "reason": "<câu giải thích ngắn — log debug>"
 * }
 */
public class LlmPlanner {

    public static final class Plan {
        public String goal = "quest";
        public int targetMap = -1;
        public int[] buyItemIds = new int[0];
        public int[] useSkills = new int[0];
        public String reason = "";
        public long createdAt = System.currentTimeMillis();

        public static Plan fallback() {
            Plan p = new Plan();
            p.goal = "quest";
            p.reason = "fallback: LLM tắt hoặc lỗi";
            return p;
        }
    }

    public static final class Snapshot {
        public final int playerId;
        public final String name;
        public final byte classId;
        public final int level;
        public final int hp;
        public final int maxHp;
        public final int mapId;
        public final long xu;
        public final long yen;
        public final boolean hasWeapon;
        public final boolean hasBody;
        public final boolean hasLeg;
        public final int taskId;
        public final String activeEvent;

        public Snapshot(int playerId, String name, byte classId, int level, int hp, int maxHp,
                        int mapId, long xu, long yen, boolean hasWeapon, boolean hasBody,
                        boolean hasLeg, int taskId, String activeEvent) {
            this.playerId = playerId;
            this.name = name;
            this.classId = classId;
            this.level = level;
            this.hp = hp;
            this.maxHp = maxHp;
            this.mapId = mapId;
            this.xu = xu;
            this.yen = yen;
            this.hasWeapon = hasWeapon;
            this.hasBody = hasBody;
            this.hasLeg = hasLeg;
            this.taskId = taskId;
            this.activeEvent = activeEvent == null ? "" : activeEvent;
        }
    }

    private static final ExecutorService POOL = Executors.newFixedThreadPool(4, r -> {
        Thread t = new Thread(r, "LlmPlanner");
        t.setDaemon(true);
        return t;
    });

    private static final AtomicLong CALLS = new AtomicLong();
    private static final AtomicLong ERRORS = new AtomicLong();

    public static long callCount() { return CALLS.get(); }
    public static long errorCount() { return ERRORS.get(); }

    /**
     * Gửi snapshot lên LLM, gọi callback(plan) trên thread pool. Không block.
     * Nếu cấu hình LLM tắt hoặc thiếu key → callback(fallback) ngay.
     */
    public static void planAsync(Snapshot snap, java.util.function.Consumer<Plan> callback) {
        Config c = Config.getInstance();
        if (!c.isBotLlmEnabled() || c.getBotLlmApiKey() == null || c.getBotLlmApiKey().isEmpty()) {
            callback.accept(Plan.fallback());
            return;
        }
        POOL.submit(() -> {
            try {
                Plan p = callOnce(snap);
                callback.accept(p == null ? Plan.fallback() : p);
            } catch (Exception e) {
                ERRORS.incrementAndGet();
                Log.error("[LlmPlanner] err: " + e.getMessage(), e);
                callback.accept(Plan.fallback());
            }
        });
    }

    @SuppressWarnings("unchecked")
    private static Plan callOnce(Snapshot snap) throws Exception {
        Config c = Config.getInstance();
        String prompt = buildPrompt(snap);

        JSONArray messages = new JSONArray();
        JSONObject sys = new JSONObject();
        sys.put("role", "system");
        sys.put("content",
                "Bạn là trợ lý game lập kế hoạch ngắn cho 1 bot Ninja School. "
                + "Trả lời DUY NHẤT bằng 1 JSON object hợp lệ, không markdown, không giải thích thêm. "
                + "Schema: {\"goal\":\"level_up|buy_gear|join_event|farm_gold|quest\","
                + "\"target_map\":int hoặc -1,"
                + "\"buy_item_ids\":[int],"
                + "\"use_skills\":[int],"
                + "\"reason\":\"string ngắn\"}.");
        messages.add(sys);

        JSONObject usr = new JSONObject();
        usr.put("role", "user");
        usr.put("content", prompt);
        messages.add(usr);

        JSONObject body = new JSONObject();
        body.put("model", c.getBotLlmModel());
        body.put("messages", messages);
        body.put("temperature", 0.3);
        body.put("max_tokens", 300);
        body.put("response_format", makeJsonObj("type", "json_object"));

        byte[] payload = body.toJSONString().getBytes(StandardCharsets.UTF_8);

        URL url = new URL(c.getBotLlmEndpoint());
        HttpURLConnection conn = (HttpURLConnection) url.openConnection();
        conn.setRequestMethod("POST");
        conn.setConnectTimeout(5000);
        conn.setReadTimeout(15000);
        conn.setDoOutput(true);
        conn.setRequestProperty("Content-Type", "application/json; charset=utf-8");
        conn.setRequestProperty("Authorization", "Bearer " + c.getBotLlmApiKey());
        try (OutputStream os = conn.getOutputStream()) {
            os.write(payload);
        }

        int code = conn.getResponseCode();
        java.io.InputStream is = (code >= 400) ? conn.getErrorStream() : conn.getInputStream();
        String raw = is == null ? "" : new String(is.readAllBytes(), StandardCharsets.UTF_8);
        CALLS.incrementAndGet();
        if (code >= 400) {
            ERRORS.incrementAndGet();
            Log.error("[LlmPlanner] HTTP " + code + ": " + truncate(raw, 200));
            return null;
        }

        JSONObject resp = (JSONObject) new JSONParser().parse(raw);
        JSONArray choices = (JSONArray) resp.get("choices");
        if (choices == null || choices.isEmpty()) return null;
        JSONObject first = (JSONObject) choices.get(0);
        JSONObject msg = (JSONObject) first.get("message");
        String content = msg == null ? null : (String) msg.get("content");
        if (content == null || content.isEmpty()) return null;

        return parsePlan(content);
    }

    @SuppressWarnings("unchecked")
    private static JSONObject makeJsonObj(String k, Object v) {
        JSONObject o = new JSONObject();
        o.put(k, v);
        return o;
    }

    private static Plan parsePlan(String content) {
        try {
            JSONObject j = (JSONObject) new JSONParser().parse(content);
            Plan p = new Plan();
            if (j.get("goal") != null) p.goal = j.get("goal").toString();
            if (j.get("target_map") != null) {
                try { p.targetMap = Integer.parseInt(j.get("target_map").toString()); }
                catch (NumberFormatException ignored) {}
            }
            p.buyItemIds = readIntArr(j, "buy_item_ids");
            p.useSkills = readIntArr(j, "use_skills");
            if (j.get("reason") != null) p.reason = j.get("reason").toString();
            return p;
        } catch (Exception e) {
            Log.error("[LlmPlanner] parse err: " + e.getMessage() + " body=" + truncate(content, 200));
            return null;
        }
    }

    private static int[] readIntArr(JSONObject j, String key) {
        Object v = j.get(key);
        if (!(v instanceof JSONArray)) return new int[0];
        JSONArray a = (JSONArray) v;
        int[] out = new int[a.size()];
        for (int i = 0; i < a.size(); i++) {
            try { out[i] = Integer.parseInt(a.get(i).toString()); }
            catch (Exception ignored) { out[i] = -1; }
        }
        return out;
    }

    private static String buildPrompt(Snapshot s) {
        StringBuilder sb = new StringBuilder(512);
        sb.append("Trạng thái bot:\n");
        sb.append("- name=").append(s.name).append(" id=").append(s.playerId).append('\n');
        sb.append("- class=").append((int) s.classId)
          .append(" (0=Kunoichi 1=TieuLong 2=Kage 3=Tiamat 4=Magma 5=Phong)\n");
        sb.append("- level=").append(s.level).append(" hp=").append(s.hp).append('/').append(s.maxHp).append('\n');
        sb.append("- mapId=").append(s.mapId).append('\n');
        sb.append("- xu=").append(s.xu).append(" yen=").append(s.yen).append('\n');
        sb.append("- gear: weapon=").append(s.hasWeapon ? 1 : 0)
          .append(" body=").append(s.hasBody ? 1 : 0)
          .append(" leg=").append(s.hasLeg ? 1 : 0).append('\n');
        sb.append("- taskId=").append(s.taskId).append('\n');
        sb.append("- event hiện tại: ").append(s.activeEvent.isEmpty() ? "(không)" : s.activeEvent).append('\n');
        sb.append("\nMục tiêu: chọn 1 GOAL ngắn (level_up | buy_gear | join_event | farm_gold | quest) ")
          .append("phù hợp tình huống bot. Nếu chưa có vũ khí và xu>=100k, ưu tiên buy_gear. ")
          .append("Nếu event != (không) và level>=20, ưu tiên join_event. Mặc định: quest.");
        return sb.toString();
    }

    private static String truncate(String s, int max) {
        if (s == null) return "";
        return s.length() <= max ? s : s.substring(0, max) + "...";
    }

    /**
     * Sync reply ngắn cho whisper chat. Trả null nếu lỗi → caller dùng fallback.
     * Block tối đa 15s. Phải gọi từ thread riêng.
     */
    @SuppressWarnings("unchecked")
    public static String chatReply(String botName, String fromName, String userMsg) {
        Config c = Config.getInstance();
        if (!c.isBotLlmEnabled() || c.getBotLlmApiKey() == null || c.getBotLlmApiKey().isEmpty()) {
            return null;
        }
        try {
            JSONArray messages = new JSONArray();
            JSONObject sys = new JSONObject();
            sys.put("role", "system");
            sys.put("content",
                    "Bạn đang đóng vai 1 người chơi game Ninja School tên \"" + botName
                    + "\". Reply tin nhắn riêng bằng tiếng Việt, NGẮN GỌN (≤ 50 ký tự), "
                    + "dùng văn nói game thủ Việt (vd: 'ok bạn', 'chưa biết', 'farm map nào v?'). "
                    + "Không emoji nhiều, không markdown, chỉ 1 câu duy nhất.");
            messages.add(sys);
            JSONObject usr = new JSONObject();
            usr.put("role", "user");
            usr.put("content", "Người chơi \"" + fromName + "\" nhắn: " + userMsg);
            messages.add(usr);

            JSONObject body = new JSONObject();
            body.put("model", c.getBotLlmModel());
            body.put("messages", messages);
            body.put("temperature", 0.8);
            body.put("max_tokens", 60);

            byte[] payload = body.toJSONString().getBytes(StandardCharsets.UTF_8);
            URL url = new URL(c.getBotLlmEndpoint());
            HttpURLConnection conn = (HttpURLConnection) url.openConnection();
            conn.setRequestMethod("POST");
            conn.setConnectTimeout(5000);
            conn.setReadTimeout(15000);
            conn.setDoOutput(true);
            conn.setRequestProperty("Content-Type", "application/json; charset=utf-8");
            conn.setRequestProperty("Authorization", "Bearer " + c.getBotLlmApiKey());
            try (java.io.OutputStream os = conn.getOutputStream()) { os.write(payload); }
            int code = conn.getResponseCode();
            java.io.InputStream is = (code >= 400) ? conn.getErrorStream() : conn.getInputStream();
            if (is == null) return null;
            String raw = new String(is.readAllBytes(), StandardCharsets.UTF_8);
            CALLS.incrementAndGet();
            if (code >= 400) { ERRORS.incrementAndGet(); return null; }
            JSONObject resp = (JSONObject) new JSONParser().parse(raw);
            JSONArray choices = (JSONArray) resp.get("choices");
            if (choices == null || choices.isEmpty()) return null;
            JSONObject first = (JSONObject) choices.get(0);
            JSONObject msg = (JSONObject) first.get("message");
            String content = msg == null ? null : (String) msg.get("content");
            if (content == null) return null;
            content = content.trim().replace("\"", "").replace("\n", " ");
            return content;
        } catch (Exception e) {
            ERRORS.incrementAndGet();
            Log.error("[LlmPlanner.chatReply] err: " + e.getMessage(), e);
            return null;
        }
    }
}
