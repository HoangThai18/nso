package com.nsoz.bot;

import com.nsoz.bot.attack.AttackMob;
import com.nsoz.bot.move.MoveToMob;
import com.nsoz.map.Map;
import com.nsoz.map.MapManager;
import com.nsoz.map.zones.Zone;
import com.nsoz.server.Config;
import com.nsoz.util.Log;
import com.nsoz.util.NinjaUtils;

import java.util.ArrayList;
import java.util.Collection;
import java.util.Collections;
import java.util.HashMap;
import java.util.List;
import java.util.concurrent.atomic.AtomicInteger;

/**
 * Đăng ký AutoPlayer (bot tài khoản thật) đang chạy. Tên giữ nguyên
 * `FarmingBotManager` để đỡ phải đụng nhiều callsite.
 */
public class FarmingBotManager {

    private static final FarmingBotManager INSTANCE = new FarmingBotManager();

    public static FarmingBotManager getInstance() {
        return INSTANCE;
    }

    private final java.util.Map<Integer, FarmingNinja> bots = Collections.synchronizedMap(new HashMap<>());
    private final AtomicInteger nextId = new AtomicInteger(-900000);

    private FarmingBotManager() {
    }

    public FarmingNinja spawn(String name, int level, byte classId, int mapId, short x, short y) {
        return spawn(name, level, classId, mapId, x, y, -1, true);
    }

    public FarmingNinja spawn(String name, int level, byte classId, int mapId, short x, short y, int zoneId) {
        return spawn(name, level, classId, mapId, x, y, zoneId, true);
    }

    /**
     * @param zoneId nếu >= 0 thì bot vào đúng zone đó của map; ngược lại random zone.
     * @param persist nếu true thì tạo (users, players) row trong DB để bot tồn tại sau restart;
     *                false dùng id âm in-memory cho test nhanh.
     */
    public FarmingNinja spawn(String name, int level, byte classId, int mapId, short x, short y,
                              int zoneId, boolean persist) {
        if (bots.size() >= Config.getInstance().getBotMax()) {
            Log.error("[Bot] đã chạm bot.max=" + Config.getInstance().getBotMax());
            return null;
        }
        Map map = MapManager.getInstance().find(mapId);
        if (map == null) return null;
        Zone zone = pickZone(map, zoneId);
        if (zone == null) return null;

        int id;
        String botName = name;
        if (persist) {
            BotAccountFactory.Created created = BotAccountFactory.create(
                    name, /*gender*/ (byte) 0, classId, level, mapId, x, y);
            if (created == null) {
                Log.error("[Bot] persist account create failed for name=" + name);
                return null;
            }
            id = created.playerId;
            botName = created.name;
        } else {
            id = nextId.decrementAndGet();
        }

        AutoPlayer bot = buildBot(id, botName, level, classId, mapId, x, y);
        zone.join(bot);
        bots.put(id, bot);
        Log.info("[Bot] spawned id=" + id + " name=" + botName + " level=" + level
                + " map=" + mapId + " zone=" + zone.id
                + (persist ? " persist=db" : " persist=mem"));
        return bot;
    }

    /** Quét users/players prefix `__bot_` và spawn lại sau khi server boot. */
    public int rehydrate() {
        List<BotAccountFactory.StoredBot> stored = BotAccountFactory.listForRehydrate();
        int ok = 0;
        for (BotAccountFactory.StoredBot s : stored) {
            try {
                if (bots.size() >= Config.getInstance().getBotMax()) break;
                Map map = MapManager.getInstance().find(s.mapId);
                if (map == null) continue;
                Zone zone = pickZone(map, -1);
                if (zone == null) continue;
                AutoPlayer bot = buildBotRestored(s);
                zone.join(bot);
                bots.put(s.playerId, bot);
                ok++;
            } catch (Exception e) {
                Log.error("[Bot] rehydrate err for player_id=" + s.playerId
                        + ": " + e.getMessage(), e);
            }
        }
        Log.info("[Bot] rehydrated " + ok + "/" + stored.size() + " bot từ DB");
        return ok;
    }

    private AutoPlayer buildBot(int id, String name, int level, byte classId, int mapId, short x, short y) {
        short[] look = pickFashion(classId);
        AutoPlayer bot = new AutoPlayer(id, name, level, classId,
                look[0], look[1], look[2], look[3], x, y, mapId);
        wireBotForOnline(bot, x, y);
        return bot;
    }

    private AutoPlayer buildBotRestored(BotAccountFactory.StoredBot s) {
        short[] look = pickFashion(s.classId);
        AutoPlayer bot = new AutoPlayer(s.playerId, s.name, s.level, s.classId,
                look[0], look[1], look[2], look[3], s.x, s.y, s.mapId,
                s.taskId, s.xu, s.yen, s.exp);
        wireBotForOnline(bot, s.x, s.y);
        return bot;
    }

    /** Đăng ký bot vào ServerManager.chars để findCharByName trả non-null
     *  (whisper, friend invite, view info đều check bot này "đang online"). */
    private void wireBotForOnline(AutoPlayer bot, short x, short y) {
        AttackMob attack = bot.buildAttackStrategy();
        bot.setAttack(attack);
        bot.setAttackRef(attack);
        bot.setMove(new MoveToMob());
        bot.setXY(x, y);
        bot.online = true;
        try {
            com.nsoz.server.ServerManager.addChar(bot);
        } catch (Exception e) {
            Log.error("[Bot] addChar err: " + e.getMessage(), e);
        }
    }

    private Zone pickZone(Map map, int zoneId) {
        if (zoneId >= 0) {
            try {
                List<Zone> zones = map.getZones();
                if (zones != null) {
                    for (Zone z : zones) {
                        if (z != null && z.id == zoneId) return z;
                    }
                }
            } catch (Exception ignored) {}
        }
        return map.rand();
    }

    private short[] pickFashion(byte classId) {
        switch (classId) {
            case 1: return new short[]{2, 3, 4, -1};
            case 2: return new short[]{5, 6, 7, -1};
            case 3: return new short[]{8, 9, 10, -1};
            case 4: return new short[]{11, 12, 13, -1};
            case 5: return new short[]{14, 15, 16, -1};
            case 0:
            default:
                return new short[]{0, 1, 2, -1};
        }
    }

    public boolean despawn(int id) {
        FarmingNinja bot = bots.remove(id);
        if (bot == null) return false;
        try {
            bot.online = false;
            if (bot instanceof AutoPlayer) ((AutoPlayer) bot).saveBotState();
            com.nsoz.server.ServerManager.removeChar(bot);
            bot.outZone();
        } catch (Exception e) {
            Log.error("[Bot] despawn err: " + e.getMessage(), e);
        }
        return true;
    }

    public int despawnAll() {
        List<FarmingNinja> snapshot;
        synchronized (bots) {
            snapshot = new ArrayList<>(bots.values());
            bots.clear();
        }
        int n = 0;
        for (FarmingNinja b : snapshot) {
            try {
                b.online = false;
                if (b instanceof AutoPlayer) ((AutoPlayer) b).saveBotState();
                com.nsoz.server.ServerManager.removeChar(b);
                b.outZone();
                n++;
            } catch (Exception ignored) {}
        }
        return n;
    }

    /** Save state cho mọi bot đang chạy — gọi từ admin save-all flow. */
    public int saveAll() {
        int n = 0;
        for (FarmingNinja b : list()) {
            if (b instanceof AutoPlayer) {
                try { ((AutoPlayer) b).saveBotState(); n++; } catch (Exception ignored) {}
            }
        }
        return n;
    }

    public Collection<FarmingNinja> list() {
        synchronized (bots) { return new ArrayList<>(bots.values()); }
    }

    public int size() { return bots.size(); }

    public FarmingNinja randomName(String baseName, int level, byte classId, int mapId, short x, short y) {
        return randomName(baseName, level, classId, mapId, x, y, -1, true);
    }

    public FarmingNinja randomName(String baseName, int level, byte classId, int mapId, short x, short y, int zoneId) {
        return randomName(baseName, level, classId, mapId, x, y, zoneId, true);
    }

    public FarmingNinja randomName(String baseName, int level, byte classId, int mapId, short x, short y,
                                   int zoneId, boolean persist) {
        String suffix = String.valueOf(NinjaUtils.nextInt(1000, 9999));
        return spawn(baseName + suffix, level, classId, mapId, x, y, zoneId, persist);
    }
}
