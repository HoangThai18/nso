package com.nsoz.bot;

import com.nsoz.ability.AbilityCustom;
import com.nsoz.bot.attack.AttackMob;
import com.nsoz.bot.move.MoveToMob;
import com.nsoz.fashion.FashionCustom;
import com.nsoz.map.Map;
import com.nsoz.map.zones.Zone;
import com.nsoz.mob.Mob;
import com.nsoz.model.Char;
import com.nsoz.skill.Skill;
import com.nsoz.skill.SkillFactory;
import com.nsoz.util.NinjaUtils;
import com.nsoz.util.TimeUtils;

import java.util.List;

/**
 * Bot ninja tự đi farm: di chuyển tới mob gần nhất cùng level, đánh, gain exp, level up.
 * Tự respawn sau ~5s khi chết. Tự chuyển zone nếu zone hiện tại không còn mob phù hợp.
 */
public class FarmingNinja extends Bot {

    private static final long RESPAWN_DELAY_MS = 5000L;
    private static final long ZONE_SWITCH_IDLE_MS = 20000L;

    private long deadAt;
    private long lastKillOrAttack;
    private final short spawnX;
    private final short spawnY;
    private final int spawnMapId;

    /** Tắt nhảy zone random — subclass (AutoPlayer) tự quản lý movement qua questTick. */
    protected boolean disableAutoSwitchZone = false;

    public FarmingNinja(int id, String name, int level, byte classId,
                        short head, short body, short leg, short weapon,
                        short spawnX, short spawnY, int spawnMapId) {
        super(id, name, level, Char.PK_NORMAL, classId);
        this.spawnX = spawnX;
        this.spawnY = spawnY;
        this.spawnMapId = spawnMapId;
        this.lastKillOrAttack = System.currentTimeMillis();

        setDefault();
        FashionCustom fashionCustom = FashionCustom.builder()
                .head(head)
                .body(body)
                .leg(leg)
                .weapon(weapon)
                .build();
        setFashionStrategy(fashionCustom);

        long hp = 5000L + level * 800L;
        long mp = 2000L + level * 200L;
        int dame = 200 + level * 25;
        AbilityCustom ability = AbilityCustom.builder()
                .hp((int) Math.min(Integer.MAX_VALUE, hp))
                .mp((int) Math.min(Integer.MAX_VALUE, mp))
                .damage(dame)
                .damage2(dame - dame / 10)
                .miss(50)
                .exactly(120)
                .fatal(80)
                .build();
        setAbilityStrategy(ability);

        setAbility();
        setFashion();
        recovery();
    }

    /**
     * Equip 1 chiêu tấn công + 1 chiêu buff theo class để strategy AttackMob sử dụng.
     */
    public AttackMob buildAttackStrategy() {
        AttackMob attack = new AttackMob();
        // Luôn thêm skill 0 (Cơ Bản) — class nào cũng dùng được, không yêu cầu level.
        try {
            Skill basic = SkillFactory.getInstance().newSkill(0, 1);
            if (basic != null) attack.addSkill(basic);
        } catch (Exception ignore) {}
        // Skill class-specific chỉ thêm khi đủ level (tránh skill không cast được ở lv 1)
        if (this.level >= 10) {
            int[] skillIds = pickSkillsForClass(this.classId);
            for (int sid : skillIds) {
                if (sid == 0) continue; // đã thêm
                try {
                    Skill sk = SkillFactory.getInstance().newSkill(sid, 1);
                    if (sk != null) attack.addSkill(sk);
                } catch (Exception ignore) {}
            }
        }
        return attack;
    }

    private int[] pickSkillsForClass(byte classId) {
        switch (classId) {
            case 0: return new int[]{0, 6};        // Kunoichi: Co Ban + Raikou
            case 1: return new int[]{10, 12};      // Tieu Long: Otama + Kasoushuriken
            case 2: return new int[]{20, 22};      // Kage: chuong tu / sat thu
            case 3: return new int[]{30, 32};      // Tiamat: lua
            case 4: return new int[]{40, 42};      // Magma: dat
            case 5: return new int[]{50, 52};      // Phong
            default: return new int[]{0};
        }
    }

    @Override
    public void updateEveryHalfSecond() {
        try {
            if (this.isDead) {
                long now = System.currentTimeMillis();
                if (deadAt == 0) {
                    deadAt = now;
                    return;
                }
                if (now - deadAt >= RESPAWN_DELAY_MS) {
                    respawn();
                    deadAt = 0;
                }
                return;
            }

            super.updateEveryHalfSecond();

            Zone z = this.zone;
            if (z != null && !disableAutoSwitchZone) {
                if (TimeUtils.canDoWithTime(lastKillOrAttack, ZONE_SWITCH_IDLE_MS)) {
                    if (!hasFarmableMob(z)) {
                        switchZone();
                    }
                    lastKillOrAttack = System.currentTimeMillis();
                }
            }
        } catch (Exception e) {
            // swallow to avoid killing the zone tick
        }
    }

    private boolean hasFarmableMob(Zone z) {
        List<Mob> mobs = z.getMonsters();
        for (Mob m : mobs) {
            if (m == null || m.isDead || m.template == null) continue;
            if (m.isBoss || m.levelBoss > 0) continue;
            if (Math.abs(m.level - this.level) <= 10) return true;
        }
        return false;
    }

    private void switchZone() {
        if (this.zone == null || this.zone.map == null) return;
        Map map = this.zone.map;
        Zone target = map.rand();
        if (target == null || target == this.zone) return;
        outZone();
        target.join(this);
    }

    private void respawn() {
        this.isDead = false;
        recovery();
        if (this.zone == null) {
            // re-join spawn map
            try {
                Map map = com.nsoz.map.MapManager.getInstance().find(spawnMapId);
                if (map != null) {
                    Zone z = map.rand();
                    setXY(spawnX, spawnY);
                    z.join(this);
                }
            } catch (Exception ignored) {
            }
        } else {
            try {
                this.zone.getService().refreshHP(this);
            } catch (Exception ignored) {
            }
        }
    }
}
