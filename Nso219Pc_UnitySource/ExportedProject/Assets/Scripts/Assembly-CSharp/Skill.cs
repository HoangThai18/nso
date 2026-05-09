public class Skill
{
	public const sbyte ATT_STAND = 0;

	public const sbyte ATT_FLY = 1;

	public const sbyte SKILL_AUTO_USE = 0;

	public const sbyte SKILL_CLICK_USE_ATTACK = 1;

	public const sbyte SKILL_CLICK_USE_BUFF = 2;

	public const sbyte SKILL_CLICK_NPC = 3;

	public const sbyte SKILL_CLICK_LIVE = 4;

	public SkillTemplate template;

	public short skillId;

	public int point;

	public int level;

	public int coolDown;

	public long lastTimeUseThisSkill;

	public int dx;

	public int dy;

	public int maxFight;

	public int manaUse;

	public SkillOption[] options;

	public bool paintCanNotUseSkill;

	public static Skill me;

	public static Skill gI()
	{
		return null;
	}

	public string strTimeReplay()
	{
		return null;
	}

	public void Paint(int type = 0)
	{
	}

	public void paint(int x, int y, mGraphics g)
	{
	}

	public bool isCooldown(long add)
	{
		return false;
	}

	public bool isCooldown()
	{
		return false;
	}
}
