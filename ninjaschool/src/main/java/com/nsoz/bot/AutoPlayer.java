package com.nsoz.bot;

import com.nsoz.bot.attack.AttackMob;
import com.nsoz.constants.TaskName;
import com.nsoz.item.Equip;
import com.nsoz.item.ItemFactory;
import com.nsoz.item.ItemManager;
import com.nsoz.item.ItemTemplate;
import com.nsoz.map.MapManager;
import com.nsoz.map.zones.Zone;
import com.nsoz.server.Config;
import com.nsoz.task.TaskTemplate;
import com.nsoz.util.Log;
import com.nsoz.util.NinjaUtils;

import java.lang.reflect.Field;
import java.lang.reflect.Method;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

/**
 * Bot tài khoản thật, tự chơi như người chơi: nhận nhiệm vụ, farm mob,
 * cộng điểm tiềm năng, đập đồ, mua phụ kiện + mặc đồ, tham gia sự kiện
 * khi đang mở. Kế hoạch chiến lược (mục tiêu cấp cao) được tham vấn từ
 * LLM (DeepSeek) qua {@link LlmPlanner} — nếu LLM tắt/lỗi thì heuristic
 * mặc định vẫn chạy bình thường.
 */
public class AutoPlayer extends FarmingNinja {

    private static volatile Method TAKING_TASK;
    private static volatile Method UPDATE_TASK;

    private static Method getTakingTask() {
        if (TAKING_TASK == null) {
            try {
                Method m = com.nsoz.model.Char.class.getDeclaredMethod("takingTask");
                m.setAccessible(true);
                TAKING_TASK = m;
            } catch (NoSuchMethodException e) {
                Log.error("[AutoPlayer] takingTask not found: " + e.getMessage(), e);
            }
        }
        return TAKING_TASK;
    }

    private static Method getUpdateTask() {
        if (UPDATE_TASK == null) {
            try {
                Method m = com.nsoz.model.Char.class.getDeclaredMethod("updateTask");
                m.setAccessible(true);
                UPDATE_TASK = m;
            } catch (NoSuchMethodException e) {
                Log.error("[AutoPlayer] updateTask not found: " + e.getMessage(), e);
            }
        }
        return UPDATE_TASK;
    }

    private static final byte UPGRADE_CAP = 7;
    private static final long QUEST_TICK_MS = 3000L;
    private static final long UPGRADE_TICK_MS = 30_000L;
    private static final long DAPDO_CHAT_MS = 60_000L;
    private static final long GEAR_TICK_MS = 45_000L;
    private static final long EVENT_TICK_MS = 90_000L;

    // Mua phụ kiện mặc định khi xu > ngưỡng
    private static final long BUY_GOLD_MIN = 50_000L;
    private static final long ACCESSORY_PRICE = 20_000L;

    private long lastQuestTick;
    private long lastDapDoChat;
    private long lastTeleportTry;
    private long lastUpgradeAt;
    private long lastGearTick;
    private long lastEventTick;
    private long lastPlanAt;
    private long forcedFarmUntil;
    private long lastVillageCheck;
    private int villageStuckCount;
    private long lastKillAt;
    private int lastKnownLevel;
    private long lastSimKillAt;
    private long lastSaveAt;
    private long lastSocialAt;
    private long lastPickupAt;
    private long deadStartedAt;

    private int noMobTicks;
    private AttackMob attackRef;

    private volatile LlmPlanner.Plan plan = LlmPlanner.Plan.fallback();

    /** Hoạt động gần nhất, hiển thị real-time trên admin web. */
    private volatile String lastAction = "vừa spawn";
    private volatile long lastActionAt = System.currentTimeMillis();
    private volatile int killsTotal = 0;

    public String getLastAction() { return lastAction; }
    public long getLastActionAt() { return lastActionAt; }
    public int getKillsTotal() { return killsTotal; }
    public LlmPlanner.Plan getPlan() { return plan; }

    private void setLastAction(String action) {
        this.lastAction = action;
        this.lastActionAt = System.currentTimeMillis();
    }

    public void setAttackRef(AttackMob atk) { this.attackRef = atk; }

    public AutoPlayer(int id, String name, int level, byte classId,
                      short head, short body, short leg, short weapon,
                      short spawnX, short spawnY, int spawnMapId) {
        this(id, name, level, classId, head, body, leg, weapon, spawnX, spawnY, spawnMapId,
                /*restoredTaskId*/ 1, /*restoredXu*/ 0L, /*restoredYen*/ 0L, /*restoredExp*/ -1L);
    }

    public AutoPlayer(int id, String name, int level, byte classId,
                      short head, short body, short leg, short weapon,
                      short spawnX, short spawnY, int spawnMapId,
                      int restoredTaskId, long restoredXu, long restoredYen, long restoredExp) {
        super(id, name, level, classId, head, body, leg, weapon, spawnX, spawnY, spawnMapId);
        this.isBot = true;
        this.taskId = (short) (restoredTaskId > 0 ? restoredTaskId : 1);
        this.coin = restoredXu;
        this.yen = restoredYen;
        this.disableAutoSwitchZone = true;
        // FashionFromEquip: visual sync với equipment[] khi thay đồ.
        // AbilityFromEquip: dame/HP tính từ potential + option của gear thật.
        try {
            setFashionStrategy(new com.nsoz.fashion.FashionFromEquip());
            setAbilityStrategy(new com.nsoz.ability.AbilityFromEquip());
        } catch (Exception e) {
            Log.error("[AutoPlayer] strategy switch err: " + e.getMessage(), e);
        }
        // Buff potential theo level để dame/HP đủ kill mob cùng level.
        if (this.potential != null && this.potential.length >= 4) {
            int factor = Math.max(1, level);
            this.potential[0] = 15 + factor * 4;
            this.potential[1] = 5 + factor * 2;
            this.potential[2] = 5 + factor * 5;
            this.potential[3] = 5 + factor * 3;
        }
        // Init exp: ưu tiên giá trị restored từ DB; nếu không có thì derive từ level.
        try {
            this.exp = restoredExp > 0
                    ? restoredExp
                    : NinjaUtils.getExpFromLevel(Math.max(1, level));
            this.level = NinjaUtils.getLevel(this.exp);
            if (this.level < 1) this.level = 1;
        } catch (Exception ignored) {}
        // Jitter từng tick timer để 2 bot không bao giờ tick cùng lúc
        // → quan sát thấy hành vi khác nhau real-time.
        long now = System.currentTimeMillis();
        java.util.Random r = new java.util.Random(id ^ now);
        this.lastQuestTick     = now - r.nextInt((int) QUEST_TICK_MS);
        this.lastUpgradeAt     = now - r.nextInt((int) UPGRADE_TICK_MS);
        this.lastDapDoChat     = now - r.nextInt((int) DAPDO_CHAT_MS);
        this.lastGearTick      = now - r.nextInt((int) GEAR_TICK_MS);
        this.lastEventTick     = now - r.nextInt((int) EVENT_TICK_MS);
        this.lastVillageCheck  = now - r.nextInt(15_000);
        this.lastPlanAt        = now - r.nextInt(60_000);
        try { equipStarterGear(); } catch (Exception e) {
            Log.error("[AutoPlayer] equipStarterGear: " + e.getMessage(), e);
        }
    }

    @Override
    public void updateEveryHalfSecond() {
        super.updateEveryHalfSecond();
        if (this.isDead) return;

        long now = System.currentTimeMillis();
        // Track kill activity: nếu level tăng → có farm thực; reset stuck timer.
        if (lastKnownLevel == 0) lastKnownLevel = this.level;
        if (this.level > lastKnownLevel) {
            lastKnownLevel = this.level;
            killsTotal++;
            lastKillAt = now;
        }
        if (lastKillAt == 0) lastKillAt = now;

        // Hard stuck detector: 2 phút không kill / không lên cấp → ép farm 5 phút.
        if (now < forcedFarmUntil) {
            // đang trong forced farm
        } else if (now - lastKillAt >= 120_000L) {
            int target = pickFarmMapForLevel(this.level);
            if (target > 0 && target != this.mapId) {
                forcedFarmUntil = now + 5 * 60_000L;
                lastKillAt = now; // reset để không trigger liên tục
                try {
                    com.nsoz.map.Map fm = MapManager.getInstance().find(target);
                    if (fm != null) {
                        Zone z = pickStableZone(fm);
                        if (z != null) {
                            short[] xy = NinjaUtils.getFirstPosition((short) target);
                            if (xy != null && xy.length >= 2) this.setXY(xy[0], xy[1]);
                            outZone();
                            z.join(this);
                            announce("Kẹt 2 phút không lên cấp — đi farm map " + target);
                            setLastAction("hard-stuck → farm map " + target + " (5 phút)");
                        }
                    }
                } catch (Exception e) {
                    Log.error("[AutoPlayer] hard-stuck farm err: " + e.getMessage(), e);
                }
            }
        }

        // Detect "đang kẹt ở village" (zone hiện tại không có mob nhưng map có)
        if (now - lastVillageCheck >= 15_000L) {
            lastVillageCheck = now;
            try { villageStuckCheck(); } catch (Exception ignored) {}
        }
        // Simulated kill (tunable qua config). Mặc định 30s/tick, divisor 200
        // → ~100 phút/level early. divisor=0 tắt hẳn.
        int simInterval = Config.getInstance().getBotSimExpIntervalMs();
        int simDivisor = Config.getInstance().getBotSimExpDivisor();
        if (simDivisor > 0 && now - lastSimKillAt >= simInterval) {
            lastSimKillAt = now;
            try { simulateKill(simDivisor); } catch (Exception ignored) {}
        }
        // Persistence: lưu state về DB mỗi 60s.
        if (now - lastSaveAt >= 60_000L) {
            lastSaveAt = now;
            try { saveBotState(); } catch (Exception ignored) {}
        }
        if (now - lastQuestTick >= QUEST_TICK_MS) {
            lastQuestTick = now;
            try { questTick(); } catch (Exception ignored) {}
        }
        if (now - lastUpgradeAt >= UPGRADE_TICK_MS) {
            lastUpgradeAt = now;
            try { dapDoReal(); } catch (Exception ignored) {}
        }
        if (now - lastDapDoChat >= DAPDO_CHAT_MS) {
            lastDapDoChat = now;
            try { dapDoFlavor(); } catch (Exception ignored) {}
        }
        if (now - lastGearTick >= GEAR_TICK_MS) {
            lastGearTick = now;
            try { gearTick(); } catch (Exception ignored) {}
        }
        if (now - lastEventTick >= EVENT_TICK_MS) {
            lastEventTick = now;
            try { eventTick(); } catch (Exception ignored) {}
        }
        try { autoSpendPotential(); } catch (Exception ignored) {}
        try { plannerTick(now); } catch (Exception ignored) {}
        // Auto class change tại lv ≥ 10 cho bot class 0 (Tân thủ).
        if (this.classId == 0 && this.level >= 10) {
            try { tryClassChange(); } catch (Exception ignored) {}
        }
        // Social: chat ngẫu nhiên 2-5 phút/lần để bot trông sống động.
        if (now - lastSocialAt >= 120_000L + NinjaUtils.nextInt(180_000)) {
            lastSocialAt = now;
            try { socialTick(); } catch (Exception ignored) {}
        }
        // Pickup item drop (xu/yen/items rơi từ mob bot kill được)
        if (now - lastPickupAt >= 2_000L) {
            lastPickupAt = now;
            try { pickupTick(); } catch (Exception ignored) {}
        }
        // Friend invite auto-accept (10s tick)
        if (now - lastFriendCheckAt >= 10_000L) {
            lastFriendCheckAt = now;
            try { friendInviteTick(); } catch (Exception ignored) {}
        }
    }

    private long lastFriendCheckAt;

    /**
     * Quét ServerManager.chars cho real player có bot.name trong friends type=0
     * (pending). Auto-reciprocate → upgrade type=1 cả 2 phía.
     */
    private void friendInviteTick() {
        java.util.List<com.nsoz.model.Char> chars = com.nsoz.server.ServerManager.getChars();
        for (com.nsoz.model.Char p : chars) {
            if (p == null || p == this || p.isBot()) continue;
            if (p.friends == null) continue;
            try {
                com.nsoz.model.Friend f = p.friends.get(this.name);
                if (f != null && f.type == 0) {
                    f.type = 1;
                    this.friends.put(p.name, new com.nsoz.model.Friend(p.name, (byte) 1));
                    p.getService().addFriend(this.name, 1);
                    setLastAction("accept friend từ " + p.name);
                }
            } catch (Exception ignored) {}
        }
    }

    /**
     * Hook gọi từ Char.chatPrivate khi real player whisper bot. Async gọi LLM
     * và reply ngắn. Tránh spam: rate-limit per sender 30s.
     */
    private final java.util.Map<String, Long> lastWhisperReplyAt = new java.util.HashMap<>();
    public void onWhisper(String fromName, String text) {
        long now = System.currentTimeMillis();
        Long last = lastWhisperReplyAt.get(fromName);
        if (last != null && now - last < 30_000L) return; // rate-limit
        lastWhisperReplyAt.put(fromName, now);

        if (!Config.getInstance().isBotLlmEnabled()
                || Config.getInstance().getBotLlmApiKey() == null
                || Config.getInstance().getBotLlmApiKey().isEmpty()) {
            // Không có LLM — reply heuristic ngắn
            sendWhisperBack(fromName, defaultWhisperReply(text));
            return;
        }
        // Async call DeepSeek với role: bạn là một game player, reply ngắn ≤ 30 ký tự
        new Thread(() -> {
            try {
                String reply = LlmPlanner.chatReply(this.name, fromName, text);
                if (reply == null || reply.isEmpty()) reply = defaultWhisperReply(text);
                if (reply.length() > 100) reply = reply.substring(0, 100);
                sendWhisperBack(fromName, reply);
            } catch (Exception e) {
                Log.error("[AutoPlayer] whisper reply err: " + e.getMessage(), e);
            }
        }, "whisper-" + this.id).start();
    }

    private void sendWhisperBack(String toName, String text) {
        try {
            com.nsoz.model.Char target = com.nsoz.server.ServerManager.findCharByName(toName);
            if (target == null) return;
            target.getService().chat(com.nsoz.model.Char.setNameVip(this.name), text);
            setLastAction("reply whisper to " + toName);
        } catch (Exception ignored) {}
    }

    private String defaultWhisperReply(String text) {
        String t = text == null ? "" : text.toLowerCase();
        if (t.contains("hi") || t.contains("chào") || t.contains("hello")) return "Chào bạn!";
        if (t.contains("?")) return "Không rõ lắm bạn ơi";
        if (t.contains("clan") || t.contains("gia tộc")) return "Chưa vào gia tộc nào";
        if (t.contains("trade") || t.contains("trao đổi")) return "Tạm thời không trade";
        return "ok bạn";
    }

    private static final int TYPE_MONEY = 19;
    private static final int TYPE_TASK = com.nsoz.item.ItemTemplate.TYPE_TASK;
    private static final int TYPE_TASK_WAIT = com.nsoz.item.ItemTemplate.TYPE_TASK_WAIT;
    private static final int TYPE_TASK_SAVE = com.nsoz.item.ItemTemplate.TYPE_TASK_SAVE;

    /** Nhặt items rơi gần bot trong zone — bypass message flow.  */
    private void pickupTick() {
        if (this.zone == null) return;
        java.util.List<com.nsoz.map.item.ItemMap> items = this.zone.getItemMaps();
        if (items == null || items.isEmpty()) return;
        int picked = 0;
        long xuGain = 0L, yenGain = 0L;
        for (com.nsoz.map.item.ItemMap im : items) {
            try {
                if (im == null || im.isPickedUp()) continue;
                int d = NinjaUtils.getDistance(this.x, this.y, im.getX(), im.getY());
                if (d > 150) continue;
                int owner = im.getOwnerID();
                if (owner != -1 && owner != this.id && !im.isCanPickup()) continue;
                if (im.getRequireItemID() != -1) continue; // bỏ qua item cần key
                com.nsoz.item.Item it = im.getItem();
                if (it == null || it.template == null) continue;
                int t = it.template.type;
                // Skip task-specific items (chỉ nhặt khi đúng quest — bot bỏ qua cho an toàn)
                if (t == TYPE_TASK || t == TYPE_TASK_WAIT || t == TYPE_TASK_SAVE) continue;

                im.setPickedUp(true);
                if (t == TYPE_MONEY) {
                    long sum = this.yen + it.getQuantity();
                    if (sum > 1500000000L) sum = 1500000000L;
                    if (sum < 0) sum = 0;
                    yenGain += (sum - this.yen);
                    this.yen = sum;
                } else {
                    int slot = getSlotNull();
                    if (slot == 0) {
                        // Bag full — vứt chiếc cũ thấp giá nhất ở slot 0 để có chỗ
                        try {
                            removeItem(0, this.bag[0] != null ? this.bag[0].getQuantity() : 1, false);
                        } catch (Exception ignored) {}
                        if (getSlotNull() == 0) {
                            im.setPickedUp(false); // không nhặt được, trả lại
                            continue;
                        }
                    }
                    addItemToBag(it);
                }
                this.zone.removeItem(im);
                this.zone.getService().pickItem(this, im);
                picked++;
            } catch (Exception e) {
                Log.error("[AutoPlayer] pickup err: " + e.getMessage(), e);
            }
        }
        if (picked > 0) {
            String msg = "Nhặt " + picked + " món";
            if (yenGain > 0) msg += " (+" + yenGain + " yên)";
            setLastAction(msg);
        }
    }

    private static final String[] SOCIAL_LINES = new String[] {
            "Có ai farm chung không?",
            "Map này quái nhiều ghê",
            "Lên cấp rồi 🎉",
            "Đang thiếu xu, ai bán đồ rẻ k",
            "Sắp lên class mới",
            "Hôm nay đập đồ xui quá",
            "Đập đồ ai may mắn share kinh nghiệm với",
            "Có guild nào tuyển thành viên k",
            "Event hôm nay làm chưa",
            "Map này boss spawn lúc nào v",
            "Ai đi cùng phụ bản với",
            "Cần ngọc 3 đỏ giao lưu",
            "Có ai bán mặt nạ k",
    };

    private void socialTick() {
        if (this.zone == null) return;
        String line = (String) NinjaUtils.randomObject((Object[]) SOCIAL_LINES);
        announce(line);
        setLastAction("chat: " + line);
    }

    /**
     * Auto đổi lớp khi class 0 đạt lv 10. Ép kiểm tra điều kiện admission():
     * taskId >= 9 + taskMain == null + equipment[1] == null. Random class 1-5.
     */
    private static volatile java.lang.reflect.Method ADMISSION;
    private void tryClassChange() {
        if (this.classId != 0 || this.level < 10) return;
        // Đảm bảo điều kiện
        if (this.taskMain != null) return;
        if (this.taskId < TaskName.NV_GIA_TANG_SUC_MANH) return;
        // Tháo vũ khí slot 1 nếu có
        if (this.equipment != null && this.equipment.length > 1 && this.equipment[1] != null) {
            this.equipment[1] = null;
        }
        // Pick lớp ngẫu nhiên 1..5; school NPC tương ứng (9=Hirosaki cho 1,2 / 10=Ookaza cho 3,4 / 11=Haruna cho 5)
        byte sys = (byte) (1 + NinjaUtils.nextInt(5));
        short npc;
        switch (sys) {
            case 1: case 2: npc = 9;  break;
            case 3: case 4: npc = 10; break;
            default:        npc = 11; break;
        }
        try {
            if (ADMISSION == null) {
                ADMISSION = com.nsoz.model.Char.class.getDeclaredMethod("admission", byte.class, short.class);
                ADMISSION.setAccessible(true);
            }
            ADMISSION.invoke(this, sys, npc);
            announce("Đã đổi lớp #" + sys + "!");
            setLastAction("đổi lớp #" + sys);
            // Re-equip starter gear cho lớp mới
            try { equipStarterGear(); } catch (Exception ignored) {}
        } catch (Exception e) {
            Log.error("[AutoPlayer] tryClassChange err: " + e.getMessage(), e);
        }
    }

    // ============= QUEST =============

    /**
     * Logic chống "kẹt zone không mob":
     *   1. Nếu zone hiện tại 0 mob nhưng map có mob ở zone khác → switch sang zone đó.
     *   2. Nếu cả map 0 mob (village thuần như Làng Tone) → ép teleport sang map
     *      farm theo level và khoá ở đó 3 phút.
     */
    private void villageStuckCheck() {
        long now = System.currentTimeMillis();
        if (now < forcedFarmUntil) return; // đang trong forced farm
        Zone curZone = this.zone;
        com.nsoz.map.Map m = curZone == null ? null : curZone.map;
        if (m == null) return;

        boolean curHasMob = !curZone.getLivingMonsters().isEmpty();
        if (curHasMob) {
            villageStuckCount = 0;
            return;
        }

        Zone bestZone = null;
        try {
            java.util.List<Zone> zs = m.getZones();
            if (zs != null) {
                for (Zone z : zs) {
                    if (z == null || z == curZone) continue;
                    if (!z.getLivingMonsters().isEmpty()) {
                        bestZone = z;
                        break;
                    }
                }
            }
        } catch (Exception ignored) {}

        // Có zone khác có mob → switch sang đó (giữ nguyên map).
        if (bestZone != null) {
            try {
                outZone();
                bestZone.join(this);
                villageStuckCount = 0;
                setLastAction("đổi sang zone " + bestZone.id + " (có quái)");
                return;
            } catch (Exception e) {
                Log.error("[AutoPlayer] switch zone err: " + e.getMessage(), e);
            }
        }

        // Cả map không có mob → ép sang map farm 3 phút.
        villageStuckCount++;
        if (villageStuckCount >= 2) {
            int target = pickFarmMapForLevel(this.level);
            if (target > 0 && target != this.mapId) {
                forcedFarmUntil = now + 3 * 60_000L;
                villageStuckCount = 0;
                try {
                    com.nsoz.map.Map fm = MapManager.getInstance().find(target);
                    if (fm != null) {
                        Zone z = pickStableZone(fm);
                        if (z != null) {
                            short[] xy = NinjaUtils.getFirstPosition((short) target);
                            if (xy != null && xy.length >= 2) this.setXY(xy[0], xy[1]);
                            outZone();
                            z.join(this);
                            announce("Map này không có quái — đi farm map " + target + " để lên cấp.");
                            setLastAction("ép farm map " + target + " (3 phút)");
                        }
                    }
                } catch (Exception e) {
                    Log.error("[AutoPlayer] forced farm err: " + e.getMessage(), e);
                }
            }
        }
    }

    private void questTick() {
        // Đang ở chế độ ép farm — bỏ qua quest tick để đứng yên ở map farm.
        if (System.currentTimeMillis() < forcedFarmUntil) {
            updateAttackPreference(null); // attack mob bất kỳ
            setLastAction("farm để lên cấp (còn " + ((forcedFarmUntil - System.currentTimeMillis()) / 1000) + "s)");
            return;
        }
        // Force skip toàn bộ chuỗi quest tân thủ (taskId 0..9) — đều là NPC talk / use weapon /
        // class change mà bot không thể làm. Ép updateTask cho tới khi taskId >= 10.
        if (this.taskId <= TaskName.NV_GIA_TANG_SUC_MANH) {
            Method updM = getUpdateTask();
            if (updM != null) {
                try {
                    if (this.taskMain == null) {
                        Method takeM = getTakingTask();
                        if (takeM != null) takeM.invoke(this);
                    }
                    updM.invoke(this);
                    setLastAction("force skip tutorial quest #" + (this.taskId - 1));
                } catch (Exception ignored) {}
            }
            return;
        }

        Method takeM = getTakingTask();
        if (takeM == null) return;
        if (this.taskMain == null) {
            try { takeM.invoke(this); } catch (Exception e) { return; }
            if (this.taskMain == null) return;
            String tname = safeName(this.taskMain.template);
            announce("Nhận nhiệm vụ: " + tname);
            setLastAction("nhận quest: " + tname);
            noMobTicks = 0;
            return;
        }

        TaskTemplate tpl = this.taskMain.template;
        if (tpl == null) return;
        short[][] mobs = tpl.getMobs();
        int idx = this.taskMain.index;

        boolean noMobReq = (mobs == null || mobs.length == 0
                || idx >= mobs.length
                || mobs[idx] == null || mobs[idx].length == 0
                || mobs[idx][0] == 0);

        if (noMobReq) {
            // (b) Bot không click NPC được — skip CẢ QUEST này, đi sang quest kế tiếp.
            // Nếu quest sau cũng là NPC-talk thì lần tick sau sẽ tiếp tục skip.
            Method updM = getUpdateTask();
            if (updM != null) {
                try {
                    updM.invoke(this);
                    announce("Skip quest cần NPC, sang quest kế tiếp.");
                    setLastAction("skip quest #" + this.taskId + " (cần NPC, không kill)");
                } catch (Exception e) {
                    // updateTask invoke thất bại → fallback advance subtask
                    this.taskNext();
                    setLastAction("fallback taskNext");
                }
            } else {
                this.taskNext();
                setLastAction("taskNext (no updateTask reflect)");
            }
            updateAttackPreference(null);
            noMobTicks = 0;
            return;
        }

        Set<Integer> ids = new HashSet<>();
        for (short[] pair : mobs) {
            if (pair != null && pair.length > 0 && pair[0] != 0) {
                ids.add((int) pair[0]);
            }
        }
        updateAttackPreference(ids);

        if (!hasMobInZone(ids)) {
            noMobTicks++;
            if (System.currentTimeMillis() - lastTeleportTry > 8000) {
                lastTeleportTry = System.currentTimeMillis();
                boolean moved = tryGotoTaskMap();
                if (!moved && noMobTicks >= 5) {
                    announce("Bỏ qua mục tiêu hiện tại (không thấy quái phù hợp).");
                    setLastAction("skip mục tiêu (không có quái)");
                    this.taskNext();
                    noMobTicks = 0;
                }
            }
        } else {
            noMobTicks = 0;
            setLastAction("đi giết quái cho quest (mob ids=" + ids + ")");
        }
    }

    private void updateAttackPreference(Set<Integer> ids) {
        if (attackRef != null) attackRef.setPreferredMobIds(ids);
    }

    private boolean hasMobInZone(Set<Integer> ids) {
        Zone z = this.zone;
        if (z == null) return false;
        for (com.nsoz.mob.Mob m : z.getMonsters()) {
            if (m == null || m.isDead || m.template == null) continue;
            if (ids.contains(Integer.valueOf(m.template.id))) return true;
        }
        return false;
    }

    private boolean tryGotoTaskMap() {
        try {
            byte rawMid = this.getTaskMapId();
            int mid;
            if (rawMid < 0) {
                // Quest không có map cụ thể → đi map farm theo level bracket
                mid = pickFarmMapForLevel(this.level);
                setLastAction("farm fallback (cấp " + this.level + " → map " + mid + ")");
            } else {
                mid = rawMid & 0xff;
            }
            if (mid <= 0 || mid == this.mapId) return false;
            com.nsoz.map.Map map = MapManager.getInstance().find(mid);
            if (map == null) return false;
            // Ưu tiên zone 0; nếu zone 0 đông quá thì pick zone đầu tiên có sẵn
            Zone z = pickStableZone(map);
            if (z == null) return false;
            short[] xy = NinjaUtils.getFirstPosition((short) mid);
            if (xy != null && xy.length >= 2) this.setXY(xy[0], xy[1]);
            outZone();
            z.join(this);
            announce("Đi tới map " + mid + " (zone " + z.id + ").");
            setLastAction("teleport sang map " + mid + " zone " + z.id);
            return true;
        } catch (Exception ignored) { return false; }
    }

    /**
     * Pick zone có nhiều mob sống nhất; nếu cả map không mob trả về zone 0.
     * Tránh việc tryGotoTaskMap luôn đẩy bot vào zone 0 = trung tâm làng (không mob).
     */
    private Zone pickStableZone(com.nsoz.map.Map map) {
        try {
            java.util.List<Zone> zs = map.getZones();
            if (zs == null || zs.isEmpty()) return null;
            Zone best = null;
            int bestCount = -1;
            for (Zone z : zs) {
                if (z == null) continue;
                int n = z.getLivingMonsters().size();
                if (n > bestCount) {
                    bestCount = n;
                    best = z;
                }
            }
            if (best != null && bestCount > 0) return best;
            // Cả map không có mob — trả zone 0 (rồi villageStuckCheck sẽ ép sang map farm)
            for (Zone z : zs) {
                if (z != null && z.id == 0) return z;
            }
            return zs.get(0);
        } catch (Exception e) {
            return map.rand();
        }
    }

    /**
     * Map farm gợi ý theo level bracket — fallback khi không có quest hoặc quest
     * không yêu cầu mob cụ thể. ID map dựa trên schema NSO Hashirama, có thể
     * cần chỉnh theo dataset thật.
     */
    private int pickFarmMapForLevel(int lv) {
        if (lv < 5)   return 1;    // Khu vực luyện tập / ngoại ô làng
        if (lv < 15)  return 2;
        if (lv < 25)  return 3;
        if (lv < 40)  return 5;
        if (lv < 60)  return 12;
        if (lv < 80)  return 17;
        if (lv < 100) return 50;
        return 80;
    }

    // ============= POTENTIAL POINTS =============

    private void autoSpendPotential() {
        if (this.potentialPoint <= 0 || this.potential == null || this.potential.length == 0) return;
        int slots = this.potential.length;
        int per = Math.max(1, this.potentialPoint / slots);
        int remaining = this.potentialPoint;
        for (int i = 0; i < slots && remaining > 0; i++) {
            int give = Math.min(per, remaining);
            this.potential[i] += give;
            remaining -= give;
        }
        if (remaining > 0) this.potential[0] += remaining;
        this.potentialPoint = 0;
        try { setAbility(); } catch (Exception ignored) {}
    }

    // ============= DAP DO =============

    private void dapDoFlavor() {
        if (this.zone == null) return;
        int max = highestEquippedUpgrade();
        if (max <= 0) return;
        String[] msgs = new String[]{
                "Vừa đập đồ +" + max + " thành công 🔥",
                "Đập +" + max + " ngon ơ!",
                "Cường hoá +" + max + " hên quá."
        };
        try {
            this.zone.getService().chat(this.id, (String) NinjaUtils.randomObject((Object[]) msgs));
        } catch (Exception ignored) {}
    }

    private int highestEquippedUpgrade() {
        if (this.equipment == null) return 0;
        int max = 0;
        for (Equip eq : this.equipment) if (eq != null && eq.upgrade > max) max = eq.upgrade;
        return max;
    }

    private void dapDoReal() {
        if (this.equipment == null) return;
        boolean changed = false;
        int bumped = 0;
        for (Equip eq : this.equipment) {
            if (eq == null) continue;
            if (eq.upgrade < UPGRADE_CAP) { eq.upgrade++; changed = true; bumped++; }
        }
        if (changed) {
            try { setAbility(); } catch (Exception ignored) {}
            setLastAction("đập đồ +1 cho " + bumped + " món");
        }
    }

    // ============= GEAR (mua phụ kiện + mặc đồ) =============

    /**
     * Định kỳ kiểm tra/cập nhật gear: nếu level đã vượt qua bộ đồ hiện tại,
     * chuyển sang bộ cao hơn; nếu thiếu phụ kiện và đủ xu, "mua" + mặc.
     */
    private void gearTick() {
        if (this.equipment == null) return;
        int[] slotTypes = new int[]{0, 1, 2, 3, 4, 5, 6, 7, 8};
        int upgraded = 0;
        int bought = 0;
        for (int slotType : slotTypes) {
            ItemTemplate cur = currentTemplateAt(slotType);
            ItemTemplate best = pickBestForSlot(slotType, this.level);
            if (best == null) continue;
            // chỉ thay nếu best mới hơn (level cao hơn) hoặc slot đang trống
            if (cur == null) {
                if (slotIsAccessory(slotType)) {
                    // phụ kiện: cần "mua" — trừ xu
                    if (this.coin < ACCESSORY_PRICE) continue;
                    this.coin -= ACCESSORY_PRICE;
                    bought++;
                }
                Equip eq = ItemFactory.getInstance().newEquipment(best.id);
                eq.sys = (byte) Math.max(0, this.classId);
                if (slotType < this.equipment.length) this.equipment[slotType] = eq;
            } else if (best.level > cur.level + 5) {
                // up đời gear cũ
                Equip eq = ItemFactory.getInstance().newEquipment(best.id);
                eq.sys = (byte) Math.max(0, this.classId);
                if (slotType < this.equipment.length) this.equipment[slotType] = eq;
                upgraded++;
            }
        }
        // Plan từ LLM có gợi ý mua thêm? — best-effort, chỉ chấp nhận id tồn tại
        LlmPlanner.Plan p = this.plan;
        if (p != null && p.buyItemIds != null && this.coin >= BUY_GOLD_MIN) {
            for (int id : p.buyItemIds) {
                if (id <= 0) continue;
                try {
                    ItemTemplate t = ItemManager.getInstance().getItemTemplate(id);
                    if (t == null) continue;
                    if (t.level > this.level) continue;
                    if (this.coin < ACCESSORY_PRICE) break;
                    Equip eq = ItemFactory.getInstance().newEquipment(t.id);
                    eq.sys = (byte) Math.max(0, this.classId);
                    int slot = Math.min(t.type, this.equipment.length - 1);
                    if (slot >= 0 && this.equipment[slot] == null) {
                        this.equipment[slot] = eq;
                        this.coin -= ACCESSORY_PRICE;
                        bought++;
                    }
                } catch (Exception ignored) {}
            }
        }
        if (upgraded > 0 || bought > 0) {
            try { setAbility(); setFashion(); } catch (Exception ignored) {}
            if (bought > 0) {
                announce("Mua " + bought + " phụ kiện và mặc luôn.");
                setLastAction("mua " + bought + " phụ kiện + mặc");
            }
            if (upgraded > 0) {
                announce("Cập nhật " + upgraded + " món đồ lên bộ cao hơn.");
                setLastAction("đổi " + upgraded + " món gear lên bộ cao hơn");
            }
        }
    }

    private boolean slotIsAccessory(int slotType) {
        // phụ kiện: ngọc bội/liên/nhẫn — slotType 3,4,5,7
        return slotType == 3 || slotType == 4 || slotType == 5 || slotType == 7;
    }

    private ItemTemplate currentTemplateAt(int slotType) {
        if (this.equipment == null) return null;
        if (slotType < 0 || slotType >= this.equipment.length) return null;
        Equip eq = this.equipment[slotType];
        return eq == null ? null : eq.template;
    }

    private ItemTemplate pickBestForSlot(int slotType, int forLevel) {
        List<ItemTemplate> all = readItemTemplates();
        if (all == null) return null;
        ItemTemplate best = null;
        for (ItemTemplate t : all) {
            if (t == null) continue;
            if (t.type != slotType) continue;
            if (t.level > forLevel) continue;
            if (t.fashion != -1) continue;
            if (t.gender != -1 && t.gender != this.gender) continue;
            if (slotType == 1 && !t.checkSys((int) this.classId)) continue;
            if (best == null || t.level > best.level) best = t;
        }
        return best;
    }

    private void equipStarterGear() {
        List<ItemTemplate> all = readItemTemplates();
        if (all == null || all.isEmpty()) return;
        int[] slotTypes = new int[]{0, 1, 2, 6, 8};
        for (int slotType : slotTypes) {
            ItemTemplate best = pickBestForSlot(slotType, this.level);
            if (best != null) {
                Equip eq = ItemFactory.getInstance().newEquipment(best.id);
                eq.sys = (byte) Math.max(0, this.classId);
                if (slotType < this.equipment.length) this.equipment[slotType] = eq;
            }
        }
        try { setAbility(); setFashion(); } catch (Exception ignored) {}
    }

    @SuppressWarnings("unchecked")
    private static List<ItemTemplate> readItemTemplates() {
        try {
            Field f = ItemManager.class.getDeclaredField("itemTemplates");
            f.setAccessible(true);
            return (List<ItemTemplate>) f.get(ItemManager.getInstance());
        } catch (Exception e) {
            Log.error("[AutoPlayer] readItemTemplates: " + e.getMessage(), e);
            return null;
        }
    }

    // ============= EVENT =============

    /**
     * Stub cho tham gia event. Detect event hiện tại qua Config.event (FQN class).
     * Triển khai chi tiết theo từng event class — hiện log + chat để bot trông sống động.
     */
    private void eventTick() {
        String evt = Config.getInstance().getEvent();
        if (evt == null || evt.isEmpty()) return;
        String shortName = evt.contains(".") ? evt.substring(evt.lastIndexOf('.') + 1) : evt;
        LlmPlanner.Plan p = this.plan;
        if (p != null && "join_event".equals(p.goal)) {
            announce("Đang chuẩn bị tham gia event " + shortName + " — " + p.reason);
            setLastAction("join event " + shortName);
        } else {
            if (NinjaUtils.nextInt(0, 100) < 30) {
                announce("Event " + shortName + " đang mở!");
            }
        }
    }

    // ============= LLM PLANNER =============

    private void plannerTick(long now) {
        if (!Config.getInstance().isBotLlmEnabled()) return;
        long intervalMs = Math.max(15, Config.getInstance().getBotLlmPlanIntervalSec()) * 1000L;
        if (now - lastPlanAt < intervalMs) return;
        lastPlanAt = now;

        LlmPlanner.Snapshot snap = new LlmPlanner.Snapshot(
                this.id,
                this.name,
                this.classId,
                this.level,
                this.hp,
                this.maxHP,
                (int) this.mapId,
                this.coin,
                this.yen,
                this.equipment != null && this.equipment.length > 1 && this.equipment[1] != null,
                this.equipment != null && this.equipment.length > 2 && this.equipment[2] != null,
                this.equipment != null && this.equipment.length > 6 && this.equipment[6] != null,
                this.taskId,
                Config.getInstance().getEvent());

        LlmPlanner.planAsync(snap, p -> {
            if (p != null) {
                this.plan = p;
                setLastAction("plan: " + p.goal + " — " + truncate(p.reason, 60));
            }
        });
    }

    private static String truncate(String s, int max) {
        if (s == null) return "";
        return s.length() <= max ? s : s.substring(0, max) + "...";
    }

    // ============= MISC =============

    private void announce(String text) {
        try { if (this.zone != null) this.zone.getService().chat(this.id, text); }
        catch (Exception ignored) {}
    }

    /**
     * Persist state về DB: exp (trong data JSON), class, head/body/leg/weapon, xu/yen,
     * taskId, map [mapId,x,y], last_logout_time. Chỉ update các trường thay đổi thường,
     * không serialize bag/equipment/skill JSON (nặng và có thể fail).
     */
    public void saveBotState() {
        try {
            java.sql.Connection conn = com.nsoz.db.jdbc.DbManager.getInstance()
                    .getConnection(com.nsoz.db.jdbc.DbManager.SAVE_DATA);
            String sql = "UPDATE `players` SET `class`=?, `head`=?, `head2`=?, `body`=?, "
                    + "`weapon`=?, `leg`=?, `xu`=?, `yen`=?, `taskId`=?, `map`=?, "
                    + "`data`=JSON_REPLACE(`data`, '$.exp', ?), `last_logout_time`=?, "
                    + "`online`=? WHERE id=?";
            try (java.sql.PreparedStatement ps = conn.prepareStatement(sql)) {
                int i = 1;
                ps.setByte(i++, this.classId);
                ps.setShort(i++, this.original_head);
                ps.setShort(i++, this.head);
                ps.setShort(i++, this.body);
                ps.setShort(i++, this.weapon);
                ps.setShort(i++, this.leg);
                ps.setLong(i++, this.coin);
                ps.setLong(i++, this.yen);
                ps.setInt(i++, this.taskId);
                ps.setString(i++, "[" + ((int) this.mapId) + "," + this.x + "," + this.y + "]");
                ps.setLong(i++, this.exp);
                ps.setLong(i++, System.currentTimeMillis());
                ps.setShort(i++, this.online ? (short) 1 : (short) 0);
                ps.setInt(i++, this.id);
                ps.executeUpdate();
            }
        } catch (Exception e) {
            Log.error("[AutoPlayer] saveBotState err: " + e.getMessage(), e);
        }
    }

    /**
     * Cộng exp định kỳ để bot có tiến trình level. Bypass physics combat —
     * giả lập thành quả farm. Tốc độ tunable qua config bot.sim.exp.divisor
     * (mặc định 200 = ~100 phút/level early).
     */
    private void simulateKill(int divisor) {
        try {
            long expToNext = NinjaUtils.getExpFromLevel(Math.max(1, this.level + 1));
            long delta = Math.max(50L, expToNext / Math.max(1, divisor));
            int preLevel = this.level;
            addExp(delta);
            killsTotal++;
            lastKillAt = System.currentTimeMillis();
            if (this.level > preLevel) {
                setLastAction("LÊN CẤP " + this.level + "!");
                announce("Lên cấp " + this.level + "!");
                // Lên cấp → gear cũ có thể out, force gearTick lần tới
                lastGearTick = 0L;
            }
        } catch (Exception ignored) {}
    }

    private static String safeName(TaskTemplate t) {
        try { return t == null ? "?" : (t.getName() != null ? t.getName() : ("#" + t.getTaskId())); }
        catch (Exception e) { return "?"; }
    }
}
