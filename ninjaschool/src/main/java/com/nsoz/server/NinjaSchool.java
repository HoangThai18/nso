package com.nsoz.server;

import java.awt.BorderLayout;
import java.awt.Dimension;
import java.awt.FlowLayout;
import java.awt.Font;
import java.awt.GridLayout;
import java.awt.event.ActionEvent;
import java.awt.event.ActionListener;
import java.awt.event.WindowAdapter;
import java.awt.event.WindowEvent;
import java.io.IOException;
import java.io.InputStream;
import java.io.RandomAccessFile;
import java.nio.charset.StandardCharsets;
import java.util.List;
import java.util.logging.Level;
import java.util.logging.Logger;

import javax.swing.BorderFactory;
import javax.swing.Box;
import javax.swing.BoxLayout;
import javax.swing.ImageIcon;
import javax.swing.JButton;
import javax.swing.JCheckBox;
import javax.swing.JComboBox;
import javax.swing.JFrame;
import javax.swing.JLabel;
import javax.swing.JPanel;
import javax.swing.JScrollPane;
import javax.swing.JSlider;
import javax.swing.JSpinner;
import javax.swing.JTabbedPane;
import javax.swing.JTextArea;
import javax.swing.JTextField;
import javax.swing.SpinnerNumberModel;
import javax.swing.SwingUtilities;
import javax.swing.Timer;

import com.nsoz.bot.FarmingBotManager;
import com.nsoz.bot.FarmingNinja;
import com.nsoz.clan.Clan;
import com.nsoz.db.jdbc.DbManager;
import com.nsoz.model.Char;
import com.nsoz.stall.StallManager;
import com.nsoz.util.Log;
import com.nsoz.util.NinjaUtils;

/**
 * Admin panel: 6 tabs covering server management, rates, boss spawn,
 * player tools, event/feature toggles, and live log tailing.
 */
public class NinjaSchool extends WindowAdapter implements ActionListener {

    private JFrame frame;
    private JLabel onlineCountLbl;
    private JTextArea logArea;
    private Timer onlineTimer;
    private Timer logTimer;
    private long lastLogPos = 0;
    private static final int LOG_MAX_LINES = 500;
    private static final String LOG_PATH = "logs/nso.log";

    public static boolean isStop = false;

    public NinjaSchool() {
        try {
            frame = new JFrame("Ninja School Admin");
            InputStream is = getClass().getClassLoader().getResourceAsStream("icon.png");
            if (is != null) {
                byte[] data = new byte[is.available()];
                is.read(data);
                ImageIcon img = new ImageIcon(data);
                frame.setIconImage(img.getImage());
            }
            frame.setSize(640, 800);
            frame.setMinimumSize(new Dimension(560, 700));
            frame.setLayout(new BorderLayout());
            frame.addWindowListener(this);

            JTabbedPane tabs = new JTabbedPane();
            tabs.addTab("Quản lý", buildManageTab());
            tabs.addTab("Tỷ lệ", buildRateTab());
            tabs.addTab("Boss", buildBossTab());
            tabs.addTab("Người chơi", buildPlayerTab());
            tabs.addTab("Sự kiện", buildEventTab());
            tabs.addTab("Bot", buildBotTab());
            tabs.addTab("Logs", buildLogTab());
            frame.add(tabs, BorderLayout.CENTER);

            frame.setLocationRelativeTo(null);
            frame.setVisible(true);

            onlineTimer = new Timer(2000, e -> updateOnlineCount());
            onlineTimer.start();
            logTimer = new Timer(1500, e -> appendNewLogs());
            logTimer.start();
        } catch (IOException ex) {
            Logger.getLogger(NinjaSchool.class.getName()).log(Level.SEVERE, null, ex);
        }
    }

    // ============ Tab 1: Quản lý ============
    private JPanel buildManageTab() {
        JPanel p = new JPanel(new GridLayout(7, 1, 6, 8));
        p.setBorder(BorderFactory.createEmptyBorder(20, 30, 20, 30));
        p.add(makeButton("Bảo trì", "stop"));
        p.add(makeButton("Lưu Shinwa", "shinwa"));
        p.add(makeButton("Lưu dữ liệu gia tộc", "clan"));
        p.add(makeButton("Lưu dữ liệu người chơi", "player"));
        p.add(makeButton("Làm mới TOP", "rank"));
        p.add(makeButton("Restart DB", "restartDB"));
        p.add(makeButton("Gửi Đồ", "sendItem"));
        return p;
    }

    // ============ Tab 2: Tỷ lệ ============
    private JPanel buildRateTab() {
        JPanel p = new JPanel();
        p.setLayout(new BoxLayout(p, BoxLayout.Y_AXIS));
        p.setBorder(BorderFactory.createEmptyBorder(16, 24, 16, 24));
        Config cfg = Config.getInstance();

        addSlider(p, "Tỷ lệ đập đồ (+%)", 0, 100,
                clamp((int) Math.round(cfg.getMaxPercentAdd() * 100), 0, 100),
                20, 5, v -> cfg.setMaxPercentAdd(v / 100.0));

        addSlider(p, "Tỷ lệ rớt đồ (x lần)", 1, 10,
                clamp((int) Math.round(cfg.getDropRate()), 1, 10),
                1, 1, v -> cfg.setDropRate(v));

        addSlider(p, "Tỷ lệ EXP (x lần)", 1, 50,
                clamp(cfg.getEXP(), 1, 50),
                10, 1, v -> cfg.setEXP(v));

        addSlider(p, "Chiết khấu shop (%)", 0, 90,
                clamp(cfg.getSale(), 0, 90),
                10, 5, v -> cfg.setSale(v));

        addSlider(p, "Phí giao dịch Shinwa", 0, 100000,
                clamp(cfg.getShinwaFee(), 0, 100000),
                20000, 5000, v -> cfg.setShinwaFee(v));

        addSlider(p, "Giới hạn login / IP", 1, 100,
                clamp(cfg.getIpAddressLimit(), 1, 100),
                20, 5, v -> cfg.setIpAddressLimit(v));

        p.add(Box.createVerticalGlue());
        return p;
    }

    private interface IntApply { void apply(int v); }

    private void addSlider(JPanel parent, String title, int min, int max, int init,
                           int majorTick, int minorTick, IntApply onChange) {
        JLabel lbl = new JLabel(title + ": " + init);
        JSlider s = new JSlider(min, max, init);
        s.setMajorTickSpacing(majorTick);
        s.setMinorTickSpacing(minorTick);
        s.setPaintTicks(true);
        s.setPaintLabels(majorTick >= (max - min) / 10);
        s.addChangeListener(e -> {
            int v = s.getValue();
            onChange.apply(v);
            lbl.setText(title + ": " + v);
            if (!s.getValueIsAdjusting()) {
                Log.info("[admin] " + title + " = " + v);
            }
        });
        parent.add(lbl);
        parent.add(s);
        parent.add(Box.createVerticalStrut(14));
    }

    private static int clamp(int v, int min, int max) {
        if (v < min) return min;
        if (v > max) return max;
        return v;
    }

    // ============ Tab 3: Boss ============
    private JPanel buildBossTab() {
        JPanel p = new JPanel();
        p.setLayout(new BoxLayout(p, BoxLayout.Y_AXIS));
        p.setBorder(BorderFactory.createEmptyBorder(12, 20, 12, 20));
        p.add(makeBossSection("Vùng Đất Ma Quỷ", SpawnBossManager.VUNG_DAT_MA_QUY));
        p.add(Box.createVerticalStrut(8));
        p.add(makeBossSection("Boss Thường", SpawnBossManager.THUONG));
        p.add(Box.createVerticalStrut(8));
        p.add(makeBossSection("Làng Truyền Thuyết", SpawnBossManager.LANG_TRUYEN_THUYET));
        p.add(Box.createVerticalStrut(8));
        p.add(makeBossSection("Hang Vĩ Thú", SpawnBossManager.HANG_VI_THU));
        p.add(Box.createVerticalGlue());
        return p;
    }

    private JPanel makeBossSection(String title, String key) {
        JPanel sec = new JPanel(new BorderLayout(8, 4));
        sec.setBorder(BorderFactory.createTitledBorder(title));
        JPanel btns = new JPanel(new GridLayout(1, 2, 8, 0));
        JButton bAll = new JButton("Spawn tất cả");
        bAll.addActionListener(e -> spawnBoss(key, true, title));
        JButton bRand = new JButton("Spawn ngẫu nhiên");
        bRand.addActionListener(e -> spawnBoss(key, false, title));
        btns.add(bAll);
        btns.add(bRand);
        sec.add(btns, BorderLayout.CENTER);
        return sec;
    }

    private void spawnBoss(String key, boolean all, String label) {
        if (!Server.start) {
            Log.info("Máy chủ chưa bật.");
            return;
        }
        try {
            if (all) {
                SpawnBossManager.getInstance().spawnAll(key);
                Log.info("[admin] spawnAll " + label);
            } else {
                SpawnBossManager.getInstance().spawnRandom(key);
                Log.info("[admin] spawnRandom " + label);
            }
        } catch (Exception ex) {
            Log.error("Lỗi spawn boss " + label, ex);
        }
    }

    // ============ Tab 4: Người chơi ============
    private JPanel buildPlayerTab() {
        JPanel p = new JPanel();
        p.setLayout(new BoxLayout(p, BoxLayout.Y_AXIS));
        p.setBorder(BorderFactory.createEmptyBorder(16, 20, 16, 20));

        onlineCountLbl = new JLabel("Online: 0");
        onlineCountLbl.setFont(onlineCountLbl.getFont().deriveFont(Font.BOLD, 14f));
        p.add(onlineCountLbl);
        p.add(Box.createVerticalStrut(12));

        // Kick / send to single player
        JPanel byNameSec = new JPanel(new BorderLayout(6, 6));
        byNameSec.setBorder(BorderFactory.createTitledBorder("Người chơi cụ thể (theo tên)"));
        JTextField nameFld = new JTextField();
        JTextField msgFld = new JTextField();
        JPanel btns1 = new JPanel(new GridLayout(1, 2, 8, 0));
        JButton bKick = new JButton("Kick");
        bKick.addActionListener(e -> kickPlayer(nameFld.getText().trim()));
        JButton bSend = new JButton("Gửi tin");
        bSend.addActionListener(e -> sendMessageTo(nameFld.getText().trim(), msgFld.getText()));
        btns1.add(bKick);
        btns1.add(bSend);
        JPanel form = new JPanel(new GridLayout(2, 2, 4, 4));
        form.add(new JLabel("Tên:"));
        form.add(nameFld);
        form.add(new JLabel("Nội dung:"));
        form.add(msgFld);
        byNameSec.add(form, BorderLayout.CENTER);
        byNameSec.add(btns1, BorderLayout.SOUTH);
        p.add(byNameSec);
        p.add(Box.createVerticalStrut(12));

        // Broadcast to all
        JPanel bcastSec = new JPanel(new BorderLayout(6, 6));
        bcastSec.setBorder(BorderFactory.createTitledBorder("Phát toàn server"));
        JTextField bcastFld = new JTextField();
        JPanel btns2 = new JPanel(new GridLayout(1, 2, 8, 0));
        JButton bChat = new JButton("Chat hệ thống");
        bChat.addActionListener(e -> broadcastChat(bcastFld.getText()));
        JButton bDlg = new JButton("Thông báo (popup)");
        bDlg.addActionListener(e -> broadcastServerMessage(bcastFld.getText()));
        btns2.add(bChat);
        btns2.add(bDlg);
        bcastSec.add(bcastFld, BorderLayout.CENTER);
        bcastSec.add(btns2, BorderLayout.SOUTH);
        p.add(bcastSec);
        p.add(Box.createVerticalGlue());
        return p;
    }

    private void updateOnlineCount() {
        try {
            int n = ServerManager.getChars().size();
            onlineCountLbl.setText("Online: " + n);
        } catch (Exception ignore) {
        }
    }

    private void kickPlayer(String name) {
        if (name.isEmpty()) {
            Log.info("Vui lòng nhập tên người chơi.");
            return;
        }
        Char c = ServerManager.findCharByName(name);
        if (c == null) {
            Log.info("Không tìm thấy người chơi: " + name);
            return;
        }
        try {
            if (c.user != null && c.user.session != null) {
                c.user.session.disconnect();
            } else {
                c.close();
            }
            Log.info("[admin] kicked " + name);
        } catch (Exception ex) {
            Log.error("Kick err", ex);
        }
    }

    private void sendMessageTo(String name, String msg) {
        if (name.isEmpty() || msg.isEmpty()) {
            Log.info("Cần nhập cả tên và nội dung.");
            return;
        }
        Char c = ServerManager.findCharByName(name);
        if (c == null) {
            Log.info("Không tìm thấy người chơi: " + name);
            return;
        }
        try {
            c.serverMessage(msg);
            Log.info("[admin] msg -> " + name + ": " + msg);
        } catch (Exception ex) {
            Log.error("Send err", ex);
        }
    }

    private void broadcastChat(String text) {
        if (text == null || text.isEmpty()) return;
        try {
            GlobalService.getInstance().chat("Hệ thống", text);
            Log.info("[admin] broadcast chat: " + text);
        } catch (Exception ex) {
            Log.error("Broadcast err", ex);
        }
    }

    private void broadcastServerMessage(String text) {
        if (text == null || text.isEmpty()) return;
        try {
            int n = 0;
            for (Char c : ServerManager.getChars()) {
                try {
                    if (c != null && !c.isCleaned) {
                        c.serverMessage(text);
                        n++;
                    }
                } catch (Exception ignore) {
                }
            }
            Log.info("[admin] popup -> " + n + " players: " + text);
        } catch (Exception ex) {
            Log.error("Popup broadcast err", ex);
        }
    }

    // ============ Tab 5: Sự kiện ============
    private JPanel buildEventTab() {
        JPanel p = new JPanel();
        p.setLayout(new BoxLayout(p, BoxLayout.Y_AXIS));
        p.setBorder(BorderFactory.createEmptyBorder(16, 20, 16, 20));
        Config cfg = Config.getInstance();

        // Toggles
        JPanel toggles = new JPanel(new GridLayout(2, 1, 0, 6));
        toggles.setBorder(BorderFactory.createTitledBorder("Bật / tắt tính năng"));
        JCheckBox cbShinwa = new JCheckBox("Shinwa (giao dịch)", cfg.isShinwa());
        cbShinwa.addActionListener(e -> {
            cfg.setShinwa(cbShinwa.isSelected());
            Log.info("[admin] shinwa = " + cbShinwa.isSelected());
        });
        JCheckBox cbArena = new JCheckBox("Lôi đài (Arena)", cfg.isArena());
        cbArena.addActionListener(e -> {
            cfg.setArena(cbArena.isSelected());
            Log.info("[admin] arena = " + cbArena.isSelected());
        });
        toggles.add(cbShinwa);
        toggles.add(cbArena);
        p.add(toggles);
        p.add(Box.createVerticalStrut(12));

        // Lucky draw triggers
        JPanel ldSec = new JPanel(new GridLayout(1, 2, 8, 0));
        ldSec.setBorder(BorderFactory.createTitledBorder("Vòng quay may mắn"));
        JButton ldNormal = new JButton("Quay thường");
        ldNormal.addActionListener(e -> startLuckyDraw(LuckyDrawManager.NORMAL, "thường"));
        JButton ldVip = new JButton("Quay VIP");
        ldVip.addActionListener(e -> startLuckyDraw(LuckyDrawManager.VIP, "VIP"));
        ldSec.add(ldNormal);
        ldSec.add(ldVip);
        p.add(ldSec);
        p.add(Box.createVerticalStrut(12));

        // Notification text
        JPanel notiSec = new JPanel(new BorderLayout(6, 6));
        notiSec.setBorder(BorderFactory.createTitledBorder("Thông báo (server.notification)"));
        JTextField notiFld = new JTextField(cfg.getNotification() == null ? "" : cfg.getNotification());
        JButton notiSave = new JButton("Lưu");
        notiSave.addActionListener(e -> {
            cfg.setNotification(notiFld.getText());
            Log.info("[admin] notification = " + notiFld.getText());
        });
        notiSec.add(notiFld, BorderLayout.CENTER);
        notiSec.add(notiSave, BorderLayout.EAST);
        p.add(notiSec);
        p.add(Box.createVerticalStrut(12));

        // Info
        JPanel info = new JPanel(new GridLayout(0, 2, 4, 4));
        info.setBorder(BorderFactory.createTitledBorder("Thông tin runtime"));
        info.add(new JLabel("Event class:"));
        info.add(new JLabel(cfg.getEvent() == null ? "(none)" : cfg.getEvent()));
        info.add(new JLabel("Server ID:"));
        info.add(new JLabel(String.valueOf(cfg.getServerID())));
        info.add(new JLabel("Server port:"));
        info.add(new JLabel(String.valueOf(cfg.getPort())));
        info.add(new JLabel("Data version:"));
        info.add(new JLabel(String.valueOf(cfg.getDataVersion())));
        info.add(new JLabel("Item version:"));
        info.add(new JLabel(String.valueOf(cfg.getItemVersion())));
        info.add(new JLabel("Map version:"));
        info.add(new JLabel(String.valueOf(cfg.getMapVersion())));
        info.add(new JLabel("Skill version:"));
        info.add(new JLabel(String.valueOf(cfg.getSkillVersion())));
        p.add(info);
        p.add(Box.createVerticalGlue());
        return p;
    }

    private void startLuckyDraw(byte type, String label) {
        try {
            new Thread(LuckyDrawManager.getInstance()::run).start();
            Log.info("[admin] LuckyDraw " + label + " started");
        } catch (Exception ex) {
            Log.error("LuckyDraw err", ex);
        }
    }

    // ============ Tab 6: Bot ============
    private JLabel botCountLbl;

    private JPanel buildBotTab() {
        JPanel p = new JPanel();
        p.setLayout(new BoxLayout(p, BoxLayout.Y_AXIS));
        p.setBorder(BorderFactory.createEmptyBorder(16, 20, 16, 20));

        botCountLbl = new JLabel("Đang chạy: 0 bot");
        botCountLbl.setFont(botCountLbl.getFont().deriveFont(Font.BOLD, 14f));
        p.add(botCountLbl);
        p.add(Box.createVerticalStrut(12));

        // Spawn config
        JPanel spawn = new JPanel(new GridLayout(0, 2, 6, 6));
        spawn.setBorder(BorderFactory.createTitledBorder("Spawn bot mới"));

        JSpinner spCount = new JSpinner(new SpinnerNumberModel(5, 1, 100, 1));
        JSpinner spLevel = new JSpinner(new SpinnerNumberModel(50, 1, 200, 5));
        String[] classes = {"1 - Kiếm", "2 - Tiêu", "3 - Kunai", "4 - Cung", "5 - Đao", "6 - Quạt"};
        JComboBox<String> cbClass = new JComboBox<>(classes);
        JSpinner spMap = new JSpinner(new SpinnerNumberModel(1, 0, 200, 1));
        JSpinner spX = new JSpinner(new SpinnerNumberModel(400, 0, 5000, 50));
        JSpinner spY = new JSpinner(new SpinnerNumberModel(300, 0, 2000, 50));
        JCheckBox cbQuest = new JCheckBox("Làm nhiệm vụ (quest)", false);
        JTextField fldName = new JTextField("Bot");

        spawn.add(new JLabel("Số lượng:"));      spawn.add(spCount);
        spawn.add(new JLabel("Level:"));         spawn.add(spLevel);
        spawn.add(new JLabel("Lớp:"));           spawn.add(cbClass);
        spawn.add(new JLabel("Map ID:"));        spawn.add(spMap);
        spawn.add(new JLabel("Toạ độ X:"));      spawn.add(spX);
        spawn.add(new JLabel("Toạ độ Y:"));      spawn.add(spY);
        spawn.add(new JLabel("Tên gốc:"));       spawn.add(fldName);
        spawn.add(new JLabel(""));               spawn.add(cbQuest);
        p.add(spawn);
        p.add(Box.createVerticalStrut(8));

        // Action buttons
        JPanel actions = new JPanel(new GridLayout(1, 3, 8, 0));
        JButton bSpawn = new JButton("Spawn");
        bSpawn.addActionListener(e -> spawnBots(
                (int) spCount.getValue(), (int) spLevel.getValue(),
                (byte) (cbClass.getSelectedIndex() + 1),
                (int) spMap.getValue(),
                ((Number) spX.getValue()).shortValue(),
                ((Number) spY.getValue()).shortValue(),
                cbQuest.isSelected(), fldName.getText().trim()));
        JButton bList = new JButton("Liệt kê");
        bList.addActionListener(e -> listBots());
        JButton bClear = new JButton("Gỡ tất cả");
        bClear.addActionListener(e -> clearBots());
        actions.add(bSpawn);
        actions.add(bList);
        actions.add(bClear);
        p.add(actions);
        p.add(Box.createVerticalGlue());

        // hook bot count update onto existing onlineTimer? simpler: reuse via separate label refresh
        new Timer(2000, e -> {
            try {
                int n = FarmingBotManager.getInstance().size();
                botCountLbl.setText("Đang chạy: " + n + " bot");
            } catch (Exception ignore) {
            }
        }).start();

        return p;
    }

    private void spawnBots(int count, int level, byte classId, int mapId, short x, short y,
                           boolean questing, String baseName) {
        if (!Server.start) {
            Log.info("Máy chủ chưa bật.");
            return;
        }
        if (baseName == null || baseName.isEmpty()) {
            baseName = "Bot";
        }
        FarmingBotManager mgr = FarmingBotManager.getInstance();
        int ok = 0;
        for (int i = 0; i < count; i++) {
            short dx = (short) (x + ((i % 2 == 0 ? 1 : -1) * (10 + i * 6)));
            try {
                FarmingNinja bot = mgr.randomName(baseName, level, classId, mapId, dx, y);
                if (bot != null) ok++;
            } catch (Exception ex) {
                Log.error("Spawn bot lỗi: " + ex.getMessage(), ex);
            }
        }
        Log.info("[admin] Spawn " + ok + "/" + count + " AutoPlayer"
                + " lv=" + level + " class=" + classId + " map=" + mapId);
    }

    private void listBots() {
        try {
            FarmingBotManager mgr = FarmingBotManager.getInstance();
            int n = mgr.size();
            Log.info("[admin] Đang chạy: " + n + " bot");
            int i = 0;
            for (FarmingNinja b : mgr.list()) {
                if (i++ >= 30) {
                    Log.info("  ... (cắt sau 30)");
                    break;
                }
                Log.info("  id=" + b.id + " name=" + b.name + " lv=" + b.level + " map=" + b.mapId);
            }
        } catch (Exception ex) {
            Log.error("List bot lỗi", ex);
        }
    }

    private void clearBots() {
        try {
            int n = FarmingBotManager.getInstance().despawnAll();
            Log.info("[admin] Đã gỡ " + n + " bot");
        } catch (Exception ex) {
            Log.error("Clear bot lỗi", ex);
        }
    }

    // ============ Tab 7: Logs ============
    private JPanel buildLogTab() {
        JPanel p = new JPanel(new BorderLayout(6, 6));
        p.setBorder(BorderFactory.createEmptyBorder(8, 8, 8, 8));
        logArea = new JTextArea();
        logArea.setEditable(false);
        logArea.setFont(new Font(Font.MONOSPACED, Font.PLAIN, 11));
        JScrollPane sp = new JScrollPane(logArea);
        p.add(sp, BorderLayout.CENTER);

        JPanel ctrl = new JPanel(new FlowLayout(FlowLayout.LEFT));
        JButton clr = new JButton("Xoá hiển thị");
        clr.addActionListener(e -> logArea.setText(""));
        JButton refresh = new JButton("Tải toàn bộ");
        refresh.addActionListener(e -> reloadLog());
        ctrl.add(clr);
        ctrl.add(refresh);
        p.add(ctrl, BorderLayout.SOUTH);
        return p;
    }

    private void reloadLog() {
        try (RandomAccessFile raf = new RandomAccessFile(LOG_PATH, "r")) {
            long len = raf.length();
            long start = Math.max(0, len - 64 * 1024); // last 64KB
            raf.seek(start);
            byte[] buf = new byte[(int) (len - start)];
            raf.readFully(buf);
            logArea.setText(new String(buf, StandardCharsets.UTF_8));
            lastLogPos = len;
            logArea.setCaretPosition(logArea.getDocument().getLength());
        } catch (Exception ignore) {
        }
    }

    private void appendNewLogs() {
        if (logArea == null) return;
        try (RandomAccessFile raf = new RandomAccessFile(LOG_PATH, "r")) {
            long len = raf.length();
            if (len < lastLogPos) lastLogPos = 0;
            if (len == lastLogPos) return;
            raf.seek(lastLogPos);
            byte[] buf = new byte[(int) (len - lastLogPos)];
            raf.readFully(buf);
            lastLogPos = len;
            logArea.append(new String(buf, StandardCharsets.UTF_8));

            String all = logArea.getText();
            int lines = 0;
            for (int i = all.length() - 1; i >= 0; i--) {
                if (all.charAt(i) == '\n') {
                    lines++;
                    if (lines > LOG_MAX_LINES) {
                        logArea.replaceRange("", 0, i + 1);
                        break;
                    }
                }
            }
            logArea.setCaretPosition(logArea.getDocument().getLength());
        } catch (Exception ignore) {
        }
    }

    // ============ Helpers / boilerplate ============
    private JButton makeButton(String text, String cmd) {
        JButton b = new JButton(text);
        b.setActionCommand(cmd);
        b.addActionListener(this);
        return b;
    }

    public static void main(String args[]) {
        if (Config.getInstance().load()) {
            if (!DbManager.getInstance().start()) {
                return;
            }
            if (NinjaUtils.availablePort(Config.getInstance().getPort())) {
                SwingUtilities.invokeLater(NinjaSchool::new);
                if (!Server.init()) {
                    Log.error("Khoi tao that bai!");
                    return;
                }
                Server.start();
            } else {
                Log.error("Port " + Config.getInstance().getPort() + " da duoc su dung!");
            }
        } else {
            Log.error("Vui long kiem tra lai cau hinh!");
        }
    }

    @Override
    public void actionPerformed(ActionEvent e) {
        String cmd = e.getActionCommand();
        if ("shinwa".equals(cmd)) {
            if (Server.start) {
                Log.info("Lưu Shinwa");
                StallManager.getInstance().save();
                Log.info("Lưu xong");
            } else {
                Log.info("Mãy chủ chưa bật");
            }
        } else if ("stop".equals(cmd)) {
            if (Server.start) {
                if (!isStop) {
                    new Thread(() -> {
                        try {
                            Server.maintance();
                            System.exit(0);
                        } catch (Exception ex) {
                            ex.printStackTrace();
                        }
                    }).start();
                }
            } else {
                Log.info("Máy chủ chưa bật.");
            }
        } else if ("clan".equals(cmd)) {
            Log.info("Lưu dữ liệu gia tộc.");
            List<Clan> clans = Clan.getClanDAO().getAll();
            synchronized (clans) {
                for (Clan clan : clans) {
                    Clan.getClanDAO().update(clan);
                }
            }
            Log.info("Lưu xong");
        } else if ("rank".equals(cmd)) {
            List<Char> chars = ServerManager.getChars();
            for (Char _char : chars) {
                _char.saveData();
            }
            Log.info("Làm mới bảng xếp hạng");
            Ranked.refresh();
        } else if ("player".equals(cmd)) {
            Log.info("Lưu dữ liệu người chơi");
            List<Char> chars = ServerManager.getChars();
            for (Char _char : chars) {
                try {
                    if (_char != null && !_char.isCleaned) {
                        _char.saveData();
                        if (_char.clone != null && !_char.clone.isCleaned) {
                            _char.clone.saveData();
                        }
                        if (_char.user != null && !_char.user.isCleaned) {
                            _char.user.saveData();
                        }
                    }
                } catch (Exception ex) {
                    ex.printStackTrace();
                }
            }
            Log.info("Lưu xong");
        } else if ("restartDB".equals(cmd)) {
            Log.info("Bắt đầu khởi động lại!");
            DbManager.getInstance().shutdown();
            DbManager.getInstance().start();
            Log.info("Khởi động xong!");
        } else if ("sendItem".equals(cmd)) {
            JFrameSendItem.run();
        }
    }

    @Override
    public void windowClosing(WindowEvent e) {
        if (onlineTimer != null) onlineTimer.stop();
        if (logTimer != null) logTimer.stop();
        frame.dispose();
        if (Server.start) {
            Log.info("Đóng máy chủ.");
            Server.stop();
            System.exit(0);
        }
    }
}
