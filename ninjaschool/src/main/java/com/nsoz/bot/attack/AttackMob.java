package com.nsoz.bot.attack;

import com.nsoz.bot.Bot;
import com.nsoz.bot.IAttack;
import com.nsoz.bot.IMove;
import com.nsoz.bot.move.MoveToMob;
import com.nsoz.map.zones.Zone;
import com.nsoz.mob.Mob;
import com.nsoz.model.Char;
import com.nsoz.skill.Skill;
import com.nsoz.util.Log;
import com.nsoz.util.NinjaUtils;

import java.lang.reflect.Method;
import java.util.ArrayList;
import java.util.List;

public class AttackMob implements IAttack {

    private static volatile Method ATTACK_MONSTER;

    private static Method getAttackMonster() {
        Method m = ATTACK_MONSTER;
        if (m != null) return m;
        synchronized (AttackMob.class) {
            if (ATTACK_MONSTER == null) {
                try {
                    Method found = Char.class.getDeclaredMethod("attackMonster", ArrayList.class);
                    found.setAccessible(true);
                    ATTACK_MONSTER = found;
                } catch (NoSuchMethodException e) {
                    Log.error("[AttackMob] reflect attackMonster: " + e.getMessage(), e);
                }
            }
            return ATTACK_MONSTER;
        }
    }

    private final ArrayList<Skill> skills = new ArrayList<>();
    private Mob target;
    private volatile java.util.Set<Integer> preferredMobIds;

    /**
     * Khi set, AttackMob ưu tiên chọn mob có template.id ∈ preferredMobIds (mob của task hiện tại).
     * Truyền null hoặc set rỗng để tắt filter và tấn công bất kỳ mob nào.
     */
    public void setPreferredMobIds(java.util.Set<Integer> ids) {
        this.preferredMobIds = (ids != null && !ids.isEmpty()) ? ids : null;
    }

    public void addSkill(Skill skill) {
        if (skill != null) skills.add(skill);
    }

    public void setSkills(List<Skill> sk) {
        skills.clear();
        if (sk != null) skills.addAll(sk);
    }

    @Override
    public void attack(Bot owner) {
        if (owner.isDead || owner.isDontAttack() || owner.zone == null) {
            return;
        }
        if (skills.isEmpty()) return;

        if (target == null || target.isDead || target.zone != owner.zone) {
            target = detect(owner);
            IMove move = owner.getMove();
            if (move instanceof MoveToMob) {
                ((MoveToMob) move).setTarget(target);
            }
        }
        if (target == null || target.isDead) return;

        for (Skill skill : skills) {
            if (!skill.isCooldown() && skill.template.type == Skill.SKILL_CLICK_USE_BUFF) {
                owner.useSkillBuff((byte) (target.x > owner.x ? 1 : -1), skill);
            }
        }

        Skill chosen = null;
        int bestLevel = -1;
        for (Skill s : skills) {
            if (s.isCooldown() || s.template.type != Skill.SKILL_CLICK_USE_ATTACK) continue;
            if (owner.mp < s.manaUse) continue;
            if (s.level > bestLevel) {
                bestLevel = s.level;
                chosen = s;
            }
        }
        if (chosen == null) return;

        // Set selectedSkill TRƯỚC isMeCanAttackNpc check — check đó đọc this.selectedSkill;
        // nếu null sẽ return false → bot không bao giờ attack được.
        owner.selectedSkill = chosen;

        int num = 0;
        if (owner.classId == 0 || owner.classId == 1 || owner.classId == 3 || owner.classId == 5) {
            num = 40;
        }
        int left = owner.x - chosen.dx;
        int right = owner.x + chosen.dx;
        int top = owner.y - chosen.dy - num;
        int bottom = owner.y + chosen.dy;
        if (target.x < left || target.x > right || target.y < top || target.y > bottom) {
            return;
        }
        if (!owner.isMeCanAttackNpc(target)) return;

        chosen.lastTimeUseThisSkill = System.currentTimeMillis();
        owner.addMp(-chosen.manaUse);

        ArrayList<Mob> mobs = new ArrayList<>();
        mobs.add(target);
        Method m = getAttackMonster();
        if (m == null) return;
        try {
            m.invoke(owner, mobs);
        } catch (Exception ex) {
            Log.error("[AttackMob] invoke: " + ex.getMessage(), ex);
        }
    }

    private Mob detect(Bot owner) {
        Zone z = owner.zone;
        if (z == null) return null;
        List<Mob> list = z.getMonsters();
        java.util.Set<Integer> pref = this.preferredMobIds;
        Mob best = null;
        int bestD = Integer.MAX_VALUE;
        Mob fallback = null;
        int fallbackD = Integer.MAX_VALUE;
        for (Mob m : list) {
            if (m == null || m.isDead || m.template == null) continue;
            if (m.isBoss || m.levelBoss > 0) continue;
            int dLevel = Math.abs(m.level - owner.level);
            if (dLevel > 10) continue;
            int d = NinjaUtils.getDistance(owner.x, owner.y, m.x, m.y);
            if (d > 600) continue;
            if (pref != null && pref.contains(Integer.valueOf(m.template.id))) {
                if (d < bestD) {
                    bestD = d;
                    best = m;
                }
            } else if (d < fallbackD) {
                fallbackD = d;
                fallback = m;
            }
        }
        return best != null ? best : fallback;
    }
}
