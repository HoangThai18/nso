/*
 * To change this license header, choose License Headers in Project Properties.
 * To change this template file, choose Tools | Templates
 * and open the template in the editor.
 */
package com.nsoz.server;

import com.nsoz.lib.RandomCollection;
import com.nsoz.map.Map;
import com.nsoz.map.zones.Zone;
import com.nsoz.mob.Mob;
import com.nsoz.mob.MobManager;
import com.nsoz.mob.MobTemplate;
import com.nsoz.util.Log;
import com.nsoz.util.NinjaUtils;
import lombok.Getter;
import lombok.Setter;

/**
 *
 * @author kitakeyos - Hoàng Hữu Dũng
 */
@Setter
@Getter
public class SpawnBoss {

    private int id;
    private Map map;
    private final RandomCollection<Integer> mobs = new RandomCollection<>();
    private Mob currMonster;
    private short x, y;

    public SpawnBoss(int id, Map map, short x, short y) {
        this.id = id;
        this.map = map;
        this.x = x;
        this.y = y;
    }

    public void add(int rate, int mobID) {
        mobs.add(rate, mobID);
    }

    public void spawn() {
        if (currMonster != null) {
            currMonster.die();
            currMonster = null;
        }
        if (map == null || map.getZones() == null || map.getZones().isEmpty()) {
            Log.warn("SpawnBoss: bỏ qua - map không có zone (map=" + (map == null ? "null" : map.id) + ")");
            return;
        }
        int zoneId = NinjaUtils.nextInt(map.getZones().size());
        Zone z = map.getZoneById(zoneId);
        if (z == null) {
            Log.warn("SpawnBoss: zoneId " + zoneId + " trên map " + map.id + " trả về null");
            return;
        }
        int mobID = mobs.next();
        MobTemplate mobTemplate = MobManager.getInstance().find(mobID);
        if (mobTemplate == null) {
            Log.warn("SpawnBoss: mob template " + mobID + " không tồn tại");
            return;
        }
        Mob mob = z.getMobFactory().createBoss((short) mobTemplate.getId(), mobTemplate.getHp(), mobTemplate.getLevel(), x, y);
        z.addMob(mob);
        currMonster = mob;
        String text = mob.template.name + " đã xuất hiện ở " + z.tilemap.name;
        GlobalService.getInstance().chat("Hệ thống", text);
        Log.debug(text + " khu " + z.id);
    }
}
