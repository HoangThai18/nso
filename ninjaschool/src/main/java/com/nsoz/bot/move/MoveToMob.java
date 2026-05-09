package com.nsoz.bot.move;

import com.nsoz.bot.IMove;
import com.nsoz.map.TileMap;
import com.nsoz.map.zones.Zone;
import com.nsoz.mob.Mob;
import com.nsoz.model.Char;
import com.nsoz.util.NinjaUtils;

import java.util.List;

public class MoveToMob implements IMove {

    private Mob target;

    public Mob getTarget() {
        return target;
    }

    public void setTarget(Mob target) {
        this.target = target;
    }

    @Override
    public void move(Char owner) {
        if (owner.isDead || owner.isDontMove() || owner.zone == null) {
            return;
        }
        Mob t = (target != null && !target.isDead && target.zone == owner.zone) ? target : findNearest(owner);
        target = t;
        if (t == null) {
            wander(owner);
            return;
        }
        int d = NinjaUtils.getDistance(owner.x, owner.y, t.x, t.y);
        // Teleport thẳng cạnh mob (bypass collision check) → skill range luôn cover.
        // Bot không cần render movement đẹp như client thật.
        if (d > 30) {
            short tx = (short) (t.x - 20 * (t.x > owner.x ? 1 : -1));
            short ty = t.y;
            owner.preX = owner.x;
            owner.preY = owner.y;
            owner.setXY(tx, ty);
            try {
                owner.zone.getService().playerMove(owner);
            } catch (Exception ignored) {}
        }
    }

    private Mob findNearest(Char owner) {
        Zone zone = owner.zone;
        if (zone == null) return null;
        List<Mob> mobs = zone.getMonsters();
        Mob best = null;
        int bestD = Integer.MAX_VALUE;
        for (Mob m : mobs) {
            if (m == null || m.isDead || m.template == null) continue;
            if (m.isBoss || m.levelBoss > 0) continue;
            int dLevel = Math.abs(m.level - owner.level);
            if (dLevel > 10) continue;
            int d = NinjaUtils.getDistance(owner.x, owner.y, m.x, m.y);
            if (d < bestD) {
                bestD = d;
                best = m;
            }
        }
        return best;
    }

    private void wander(Char owner) {
        Zone zone = owner.zone;
        int dir = NinjaUtils.nextBoolean() ? -1 : 1;
        short oX = (short) (owner.x + NinjaUtils.nextInt(40, 80) * dir);
        if (oX < 24) oX = 24;
        if (oX > zone.tilemap.pxw - 24) oX = (short) (zone.tilemap.pxw - 24);
        short oY = (short) (owner.y - 24);
        oY = zone.tilemap.collisionY(oX, oY);
        if (owner.isCrossMap(oX, oY)) return;
        zone.move(owner, oX, oY);
    }
}
