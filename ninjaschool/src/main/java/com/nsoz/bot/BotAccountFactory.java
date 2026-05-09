package com.nsoz.bot;

import com.nsoz.db.jdbc.DbManager;
import com.nsoz.server.Config;
import com.nsoz.util.Log;
import com.nsoz.util.NinjaUtils;

import java.sql.Connection;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.sql.SQLException;
import java.sql.Statement;
import java.util.ArrayList;
import java.util.List;

/**
 * Tạo (users, players) row cho bot — để bot tồn tại sau restart và hiển thị
 * như người chơi thật (TOP, danh sách bạn bè, v.v.).
 *
 * Quy ước:
 *   - users.username  : prefix "__botf_" cho farming, "__botq_" cho questing.
 *                        Dùng để quét và rehydrate khi server boot.
 *   - users.password  : placeholder cố định "__bot_no_login__" — không cho phép
 *                        đăng nhập, vì login flow so sánh equals chuỗi.
 *   - players.name    : desiredName, thêm suffix 4 chữ số nếu đụng (UNIQUE).
 *   - players.data    : JSON tối thiểu, override key "exp" theo level mong muốn.
 */
public class BotAccountFactory {

    public static final String USER_PREFIX = "__bot_";
    public static final String PASSWORD_PLACEHOLDER = "__bot_no_login__";

    private static final String DEFAULT_DATA_JSON =
            "{\"sevenbeasts_id\":-1,\"numberUseExpanedBag\":0,\"pointAo\":0,\"limitKyNangSo\":0,"
            + "\"auto\":{\"type_pick_item\":0,\"range\":-1},\"pointPhu\":0,\"not_received_exp\":false,"
            + "\"pointVuKhi\":0,\"countLoopBoss\":2,\"pointUyDanh\":0,\"type_sevenbeasts\":-1,"
            + "\"lastTimeOutClan\":-1,\"countGlory\":20,\"pointNon\":0,\"countPB\":1,\"timeCountDown\":0,"
            + "\"countUseItemGlory\":6,\"hieuChien\":0,\"limitBangHoa\":0,\"count_arena\":1,"
            + "\"pointNgocBoi\":0,\"exp\":%d,\"pointPB\":0,\"pointTinhTu\":0,"
            + "\"reward\":\"[false,false,false,false,false]\",\"limitPhongLoi\":0,\"pointGangTay\":0,"
            + "\"tayTiemNang\":0,\"tayKyNang\":0,\"war\":{\"rewarded\":false,\"faction\":-1,\"dead\":0,"
            + "\"time\":-1,\"kill\":0,\"point\":0},\"pointNhan\":0,\"maskId\":-1,\"pointLien\":0,"
            + "\"taskOrder\":\"[]\",\"countEnterFujukaSanctuary\":1,\"pointGiay\":0,"
            + "\"countUseItemDungeo\":1,\"countFinishDay\":20,\"levelUpTime\":-1,\"expDown\":0,"
            + "\"countUseItemBeast\":2,\"limitTiemNangSo\":0,\"coinMax\":1500000000,\"pointQuan\":0}";

    public static final class Created {
        public final int playerId;
        public final int userId;
        public final String username;
        public final String name;
        Created(int playerId, int userId, String username, String name) {
            this.playerId = playerId;
            this.userId = userId;
            this.username = username;
            this.name = name;
        }
    }

    public static final class StoredBot {
        public final int playerId;
        public final int userId;
        public final String username;
        public final String name;
        public final byte classId;
        public final int level;
        public final int mapId;
        public final short x;
        public final short y;
        public final int taskId;
        public final long xu;
        public final long yen;
        public final long exp;
        StoredBot(int playerId, int userId, String username, String name, byte classId,
                  int level, int mapId, short x, short y,
                  int taskId, long xu, long yen, long exp) {
            this.playerId = playerId;
            this.userId = userId;
            this.username = username;
            this.name = name;
            this.classId = classId;
            this.level = level;
            this.mapId = mapId;
            this.x = x;
            this.y = y;
            this.taskId = taskId;
            this.xu = xu;
            this.yen = yen;
            this.exp = exp;
        }
    }

    /**
     * Tạo cặp (users, players) row cho bot. Trả về Created hoặc null nếu thất bại.
     */
    public static Created create(String desiredName, byte gender, byte classId, int level,
                                 int mapId, short x, short y) {
        String username = USER_PREFIX + Long.toString(System.currentTimeMillis(), 36)
                + "_" + Integer.toString(NinjaUtils.nextInt(0, 999999), 36);
        String name = pickFreeName(desiredName);
        if (name == null) return null;
        try {
            Connection conn = DbManager.getInstance().getConnection(DbManager.CREATE_CHAR);
            int userId = insertUser(conn, username);
            if (userId <= 0) return null;
            int playerId = insertPlayer(conn, userId, name, gender, classId, level, mapId, x, y);
            if (playerId <= 0) return null;
            return new Created(playerId, userId, username, name);
        } catch (SQLException e) {
            Log.error("[BotAccountFactory] create err: " + e.getMessage(), e);
            return null;
        }
    }

    /**
     * Quét (users JOIN players) cho mọi tài khoản bot, trả về danh sách cần rehydrate.
     * Lấy 1 char đầu tiên mỗi user — bot chỉ tạo 1 char/account.
     */
    public static List<StoredBot> listForRehydrate() {
        List<StoredBot> out = new ArrayList<>();
        String sql = "SELECT u.id AS user_id, u.username AS username, "
                + "p.id AS player_id, p.name AS name, p.class AS class_id, p.map AS map_str, "
                + "p.taskId AS task_id, p.xu AS xu, p.yen AS yen, "
                + "CAST(JSON_EXTRACT(p.data, \"$.exp\") AS SIGNED) AS exp "
                + "FROM `users` u JOIN `players` p ON p.user_id = u.id "
                + "WHERE u.username LIKE ? "
                + "  AND p.server_id = ? "
                + "ORDER BY p.id ASC";
        try {
            Connection conn = DbManager.getInstance().getConnection(DbManager.LOAD_CHAR);
            try (PreparedStatement ps = conn.prepareStatement(sql)) {
                ps.setString(1, USER_PREFIX + "%");
                ps.setInt(2, Config.getInstance().getServerID());
                try (ResultSet rs = ps.executeQuery()) {
                    while (rs.next()) {
                        String username = rs.getString("username");
                        long exp = rs.getLong("exp");
                        int level = NinjaUtils.getLevel(exp);
                        int[] mapXY = parseMap(rs.getString("map_str"));
                        out.add(new StoredBot(
                                rs.getInt("player_id"),
                                rs.getInt("user_id"),
                                username,
                                rs.getString("name"),
                                rs.getByte("class_id"),
                                Math.max(1, level),
                                mapXY[0], (short) mapXY[1], (short) mapXY[2],
                                rs.getInt("task_id"),
                                rs.getLong("xu"),
                                rs.getLong("yen"),
                                exp));
                    }
                }
            }
        } catch (SQLException e) {
            Log.error("[BotAccountFactory] listForRehydrate err: " + e.getMessage(), e);
        }
        return out;
    }

    private static int[] parseMap(String mapJson) {
        // "[mapId,x,y]" → [mapId, x, y]
        if (mapJson == null) return new int[]{1, 100, 200};
        try {
            String s = mapJson.trim();
            if (s.startsWith("[")) s = s.substring(1);
            if (s.endsWith("]")) s = s.substring(0, s.length() - 1);
            String[] parts = s.split(",");
            return new int[]{
                    Integer.parseInt(parts[0].trim()),
                    Integer.parseInt(parts[1].trim()),
                    Integer.parseInt(parts[2].trim())
            };
        } catch (Exception e) {
            return new int[]{1, 100, 200};
        }
    }

    private static String pickFreeName(String base) {
        String b = (base == null || base.isEmpty()) ? "Bot" : base;
        for (int i = 0; i < 20; i++) {
            String candidate = i == 0 ? b : (b + NinjaUtils.nextInt(1000, 99999));
            if (candidate.length() > 15) candidate = candidate.substring(0, 15);
            if (!nameExists(candidate)) return candidate;
        }
        return null;
    }

    private static boolean nameExists(String name) {
        try {
            Connection conn = DbManager.getInstance().getConnection(DbManager.CREATE_CHAR);
            try (PreparedStatement ps = conn.prepareStatement(
                    "SELECT 1 FROM `players` WHERE `name` = ? LIMIT 1")) {
                ps.setString(1, name);
                try (ResultSet rs = ps.executeQuery()) {
                    return rs.next();
                }
            }
        } catch (SQLException e) {
            return true;
        }
    }

    private static int insertUser(Connection conn, String username) throws SQLException {
        String sql = "INSERT INTO `users`(`username`, `password`, `online`, `luong`, `tongnap`) VALUES (?, ?, ?, ?, ?)";
        try (PreparedStatement ps = conn.prepareStatement(sql, Statement.RETURN_GENERATED_KEYS)) {
            ps.setString(1, username);
            ps.setString(2, PASSWORD_PLACEHOLDER);
            ps.setInt(3, 0);
            ps.setInt(4, 0);
            ps.setInt(5, 0);
            ps.executeUpdate();
            try (ResultSet keys = ps.getGeneratedKeys()) {
                if (keys.next()) return (int) keys.getLong(1);
            }
        }
        return -1;
    }

    private static int insertPlayer(Connection conn, int userId, String name, byte gender, byte classId,
                                    int level, int mapId, short x, short y) throws SQLException {
        long exp = NinjaUtils.getExpFromLevel(Math.max(1, level));
        String dataJson = String.format(DEFAULT_DATA_JSON, exp);
        String mapStr = "[" + mapId + "," + x + "," + y + "]";
        short head = gender == 0 ? (short) 11 : (short) 2;

        String sql = "INSERT INTO `players`(`user_id`, `server_id`, `name`, `gender`, `class`, `data`, "
                + "`map`, `saveCoordinate`, `head`, `head2`, `body`, `weapon`, `leg`, `xu`, `yen`, "
                + "`skill`, `equiped`, `bag`, `box`, `mount`, `effect`, `friends`, `bijuu`, `fashion`, "
                + "`enemies`, `onCSkill`, `onOSkill`, `onKSkill`) "
                + "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";
        try (PreparedStatement ps = conn.prepareStatement(sql, Statement.RETURN_GENERATED_KEYS)) {
            int i = 1;
            ps.setInt(i++, userId);
            ps.setInt(i++, Config.getInstance().getServerID());
            ps.setString(i++, name);
            ps.setByte(i++, gender);
            ps.setByte(i++, classId);
            ps.setString(i++, dataJson);
            ps.setString(i++, mapStr);
            ps.setShort(i++, (short) mapId);
            ps.setShort(i++, head);
            ps.setShort(i++, (short) -1); // head2
            ps.setShort(i++, (short) -1); // body
            ps.setShort(i++, (short) -1); // weapon
            ps.setShort(i++, (short) -1); // leg
            ps.setLong(i++, 0L);           // xu
            ps.setLong(i++, 0L);           // yen
            ps.setString(i++, "[]"); // skill
            ps.setString(i++, "[]"); // equiped
            ps.setString(i++, "[]"); // bag
            ps.setString(i++, "[]"); // box
            ps.setString(i++, "[]"); // mount
            ps.setString(i++, "[]"); // effect
            ps.setString(i++, "[]"); // friends
            ps.setString(i++, "[]"); // bijuu
            ps.setString(i++, "[]"); // fashion
            ps.setString(i++, "[]"); // enemies
            ps.setString(i++, "[]"); // onCSkill
            ps.setString(i++, "[-1,-1,-1,-1,-1]"); // onOSkill
            ps.setString(i++, "[-1,-1,-1]"); // onKSkill
            ps.executeUpdate();
            try (ResultSet keys = ps.getGeneratedKeys()) {
                if (keys.next()) return (int) keys.getLong(1);
            }
        }
        return -1;
    }
}
