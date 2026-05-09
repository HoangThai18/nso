package com.nsoz.server;

import com.nsoz.util.Log;
import com.nsoz.util.StringUtils;

import java.io.File;
import java.io.FileInputStream;
import java.io.IOException;
import java.io.InputStreamReader;
import java.nio.charset.StandardCharsets;
import java.util.Properties;
import lombok.Getter;
import lombok.Setter;

/**
 *
 * @author Administrator
 */
@Getter
public class Config {

    private static final Config instance = new Config();

    public static Config getInstance() {
        return instance;
    }

    // Version
    private int dataVersion = 26;
    private int itemVersion = 26;
    private int mapVersion = 26;
    private int skillVersion = 26;

    // Server
    private int serverID;
    private int port;

    // MySql
    private String dbHost;
    private int dbPort;
    private String dbUser;
    private String dbPassword;
    private String dbName;
    private String dbDriver;
    private int dbMinConnections;
    private int dbMaxConnections;

    // MongoDB
    private String mongodbHost;
    private int mongodbPort;
    private String mongodbName;
    private String mongodbUser;
    private String mongodbPassword;

    // Socket.IO
    private String websocketHost;
    private int websocketPort;

    // Game (admin-tunable knobs marked @Setter)
    @Setter private double maxPercentAdd;
    @Setter private int sale;
    private boolean showLog;
    @Setter private boolean shinwa;
    @Setter private int shinwaFee;
    private int auctionMax;
    private int shinwaMax;
    @Setter private boolean arena;
    @Setter private int ipAddressLimit;
    private int maxQuantity;
    private String serverDir;
    @Setter private String notification;
    private int messageSizeMax;
    private String event;
    @Setter private int EXP;
    @Setter private double dropRate = 1.0;

    // AutoPlayer / LLM planner
    private boolean botLlmEnabled;
    private String botLlmProvider = "deepseek";
    private String botLlmModel = "deepseek-chat";
    private String botLlmEndpoint = "https://api.deepseek.com/v1/chat/completions";
    private String botLlmApiKey = "";
    private int botLlmPlanIntervalSec = 60;
    private int botMax = 200;
    /** Mẫu số chia exp giả lập farm. Càng cao càng chậm. 0 = tắt simulateKill. */
    private int botSimExpDivisor = 200;
    /** Khoảng cách giữa 2 lần simulateKill, ms. */
    private int botSimExpIntervalMs = 30000;

    public boolean load() {
        try {
            FileInputStream input = new FileInputStream(new File("config.properties"));
            Properties props = new Properties();
            props.load(new InputStreamReader(input, StandardCharsets.UTF_8));
            props.forEach((t, u) -> {
                Log.info(String.format("Config - %s: %s", t, u));
            });
            showLog = Boolean.parseBoolean(props.getProperty("server.log.display"));
            serverID = Integer.parseInt(props.getProperty("server.id"));
            port = Integer.parseInt(props.getProperty("server.port"));
            dbDriver = props.getProperty("db.driver");
            dbHost = props.getProperty("db.host");
            dbPort = Integer.parseInt(props.getProperty("db.port"));
            dbUser = props.getProperty("db.user");
            dbPassword = props.getProperty("db.password");
            dbName = props.getProperty("db.dbname");
            dbMaxConnections = Integer.parseInt(props.getProperty("db.maxconnections"));
            dbMinConnections = Integer.parseInt(props.getProperty("db.minconnections"));
            mongodbHost = props.getProperty("mongodb.host");
            mongodbPort = Integer.parseInt(props.getProperty("mongodb.port"));
            mongodbUser = props.getProperty("mongodb.user");
            mongodbPassword = props.getProperty("mongodb.password");
            mongodbName = props.getProperty("mongodb.dbname");
            websocketHost = props.getProperty("websocket.host");
            websocketPort = Integer.parseInt(props.getProperty("websocket.port"));
            maxPercentAdd = Integer.parseInt(props.getProperty("game.upgrade.percent.add"));
            sale = Integer.parseInt(props.getProperty("game.store.discount"));
            shinwa = Boolean.parseBoolean(props.getProperty("game.shinwa.active"));
            shinwaFee = Integer.parseInt(props.getProperty("game.shinwa.fee"));
            auctionMax = Integer.parseInt(props.getProperty("game.shinwa.max"));
            shinwaMax = Integer.parseInt(props.getProperty("game.shinwa.player.max"));
            arena = Boolean.parseBoolean(props.getProperty("game.arena.active"));
            ipAddressLimit = Integer.parseInt(props.getProperty("game.login.limit"));
            maxQuantity = Integer.parseInt(props.getProperty("game.quantity.display.max"));
            if (props.containsKey("server.resources.dir")) {
                serverDir = props.getProperty("server.resources.dir");
            } else {
                serverDir = System.getProperty("user.dir");
            }
            if (props.containsKey("server.notification")) {
                notification = props.getProperty("server.notification");
            }
            if (props.containsKey("game.data.version")) {
                dataVersion = Integer.parseInt(props.getProperty("game.data.version"));
            }
            if (props.containsKey("game.item.version")) {
                itemVersion = Integer.parseInt(props.getProperty("game.item.version"));
            }
            if (props.containsKey("game.map.version")) {
                mapVersion = Integer.parseInt(props.getProperty("game.map.version"));
            }
            if (props.containsKey("game.skill.version")) {
                skillVersion = Integer.parseInt(props.getProperty("game.skill.version"));
            }
            if (props.containsKey("client.data.size.max")) {
                messageSizeMax = Integer.parseInt(props.getProperty("client.data.size.max"));
            } else {
                messageSizeMax = 1024;
            }
            if (props.containsKey("game.event")) {
                event = props.getProperty("game.event");
            }
            if (props.containsKey("game.EXP")) {
                EXP = Integer.parseInt(props.getProperty("game.EXP"));
            } else {
                EXP = 1;
            }
            if (props.containsKey("game.drop.rate")) {
                dropRate = Double.parseDouble(props.getProperty("game.drop.rate"));
            }
            if (props.containsKey("bot.llm.enabled")) {
                botLlmEnabled = Boolean.parseBoolean(props.getProperty("bot.llm.enabled"));
            }
            if (props.containsKey("bot.llm.provider")) {
                botLlmProvider = props.getProperty("bot.llm.provider");
            }
            if (props.containsKey("bot.llm.model")) {
                botLlmModel = props.getProperty("bot.llm.model");
            }
            if (props.containsKey("bot.llm.endpoint")) {
                botLlmEndpoint = props.getProperty("bot.llm.endpoint");
            }
            if (props.containsKey("bot.llm.api.key")) {
                botLlmApiKey = props.getProperty("bot.llm.api.key");
            }
            if (props.containsKey("bot.llm.plan.interval.sec")) {
                botLlmPlanIntervalSec = Integer.parseInt(props.getProperty("bot.llm.plan.interval.sec"));
            }
            if (props.containsKey("bot.max")) {
                botMax = Integer.parseInt(props.getProperty("bot.max"));
            }
            if (props.containsKey("bot.sim.exp.divisor")) {
                botSimExpDivisor = Integer.parseInt(props.getProperty("bot.sim.exp.divisor"));
            }
            if (props.containsKey("bot.sim.exp.interval.ms")) {
                botSimExpIntervalMs = Integer.parseInt(props.getProperty("bot.sim.exp.interval.ms"));
            }
        } catch (IOException | NumberFormatException ex) {
            Log.error("load config err: " + ex.getMessage(), ex);
            return false;
        }
        return true;
    }

    public String getJdbcUrl() {
        return "jdbc:mysql://" + dbHost + ":" + dbPort + "/" + dbName;
    }

    public String getMongodbUrl() {
        if (!StringUtils.isNullOrEmpty(mongodbUser) && !StringUtils.isNullOrEmpty(mongodbPassword)) {
            return String.format("mongodb://%s:%s@%s:%d/%s", mongodbUser, mongodbPassword, mongodbHost, mongodbPort, mongodbName);
        }
        return String.format("mongodb://%s:%d", mongodbHost, mongodbPort);
    }
}
