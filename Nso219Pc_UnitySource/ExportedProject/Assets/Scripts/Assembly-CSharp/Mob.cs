public class Mob : MainObject
{
	public const sbyte TYPE_DUNG = 0;

	public const sbyte TYPE_DI = 1;

	public const sbyte TYPE_NHAY = 2;

	public const sbyte TYPE_LET = 3;

	public const sbyte TYPE_BAY = 4;

	public const sbyte TYPE_BAY_DAU = 5;

	public const sbyte TYPE_HIDE = 6;

	public static MobTemplate[] arrMobTemplate;

	public const sbyte MA_INHELL = 0;

	public const sbyte MA_DEADFLY = 1;

	public const sbyte MA_STANDWAIT = 2;

	public const sbyte MA_ATTACK = 3;

	public const sbyte MA_STANDFLY = 4;

	public const sbyte MA_WALK = 5;

	public const sbyte MA_FALL = 6;

	public const sbyte MA_INJURE = 7;

	public const sbyte MA_NOTACTIVE = 8;

	public const sbyte MA_DISSAPPEAR = 9;

	public const sbyte MA_REVIVAL = 10;

	public string flyString;

	public int flyx;

	public int flyy;

	public int flyIndex;

	public int hp;

	public int maxHp;

	public int x;

	public int y;

	public int frame;

	public int dir;

	public int dirV;

	public int status;

	public int p1;

	public int p2;

	public int p3;

	public int xFirst;

	public int yFirst;

	public int vy;

	public int exp;

	public int w;

	public int h;

	public int hpInjure;

	public int charIndex;

	public int timeStatus;

	public short mobId;

	public bool isx;

	public bool isy;

	public bool isDisable;

	public bool isDontMove;

	public bool isFire;

	public bool isIce;

	public bool isWind;

	public MyVector vMobMove;

	public bool isGo;

	public string mobName;

	public int templateId;

	public short pointx;

	public short pointy;

	public Char cFocus;

	public BuNhin bFocus;

	public int dame;

	public int dameMp;

	public int sys;

	public int typeAtt;

	public short levelBoss;

	public short level;

	public bool isBoss;

	private long timeStartDie;

	private int frameIndex;

	public static Char interestChar;

	public static Char CharAtt;

	public static MyVector vEggMonter;

	public static EggMonters egg;

	public static bool isdetrung;

	public static long timewait;

	private bool removeWhenDie;

	public bool isBusyAttackSomeOne;

	public long timeCurrent;

	public Char owner;

	private bool isright;

	private bool isleft;

	private sbyte[] cou;

	public Char injureBy;

	public bool injureThenDie;

	public Mob mobToAttack;

	public Char charToAttack;

	public short idSkill_atk;

	public sbyte typeAtk;

	public sbyte typeTool;

	private sbyte indexlongden;

	public static sbyte[][] idframe;

	public static sbyte[][] idframeAppear;

	public static sbyte[][] idframeDisappear;

	public bool isNotRangeMove;

	private int tt;

	public Mob(short mobId, bool isDisable, bool isDontMove, bool isFire, bool isIce, bool isWind, int templateId, int sys, int hp, int level, int maxhp, short pointx, short pointy, sbyte status, sbyte levelBoss, bool isBos, bool removeWhenDie)
	{
	}

	public int Absx()
	{
		return 0;
	}

	public int Absy()
	{
		return 0;
	}

	public static string MobName(int templateId)
	{
		return null;
	}

	public static bool MobContain(int templateId)
	{
		return false;
	}

	public void update()
	{
	}

	public void setInjure()
	{
	}

	public void setAttack(Char cFocus)
	{
	}

	public void setAttack(BuNhin bFocus)
	{
	}

	private void updateInjure()
	{
	}

	private void updateMobStandWait()
	{
	}

	private void updateMobNotActive()
	{
	}

	private void updateTypeMobAttk()
	{
	}

	private void updateMobAttack()
	{
	}

	public static int getDistance(int x, int y, int x2, int y2)
	{
		return 0;
	}

	public static int getDistance(int x, int y)
	{
		return 0;
	}

	public static int sqrt(int a)
	{
		return 0;
	}

	public void update_oldMob(int line)
	{
	}

	public void update_New_MOB(int line)
	{
	}

	public void updateMobWalk()
	{
	}

	public MobTemplate getTemplate()
	{
		return null;
	}

	public bool isPaint()
	{
		return false;
	}

	public bool isUpdate()
	{
		return false;
	}

	public void paint(mGraphics g)
	{
	}

	public int getHPColor()
	{
		return 0;
	}

	public void startDie()
	{
	}

	public void attackOtherMob(Mob mobToAttack)
	{
	}

	public void attackOtherChar(Char charToAttack)
	{
	}

	public void setatk_mob()
	{
	}

	public void setTypeAtk(short idSkill_atk, sbyte typeAtk, sbyte typeTool)
	{
	}

	public void attackOtherInRange()
	{
	}

	private int setFrameMove(int Gametick)
	{
		return 0;
	}

	private int setFrameAppear(int Gametick)
	{
		return 0;
	}

	private int setFrameAtt(int Gametick)
	{
		return 0;
	}

	private int setFrameDisappear(int Gametick)
	{
		return 0;
	}

	private void updateDissappare()
	{
	}

	public Image loadImg(string path)
	{
		return null;
	}

	public static int AttbyidSkill()
	{
		return 0;
	}

	public static void loadImagez(string path, int templateid)
	{
	}

	public bool isBossz()
	{
		return false;
	}

	public void updateAttmobFly(Char charFocus, int templateid)
	{
	}

	public void updateAttmobStand(Char charFocus, int templateid)
	{
	}

	public Image loadImageMob(int i)
	{
		return null;
	}

	public void updateAttk_Thunuoi()
	{
	}

	public static Mob get_Mob(int ID)
	{
		return null;
	}

	public void updWalk_NewBoss()
	{
	}

	public void updAtk_NewBoss()
	{
	}

	public void paintBottomMobNew(mGraphics g)
	{
	}

	public void paintTopMobNew(mGraphics g)
	{
	}

	public void paintBoTomMobNew(mGraphics g, int x, int y)
	{
	}

	public void paintTopMobNew(mGraphics g, int x, int y)
	{
	}
}
