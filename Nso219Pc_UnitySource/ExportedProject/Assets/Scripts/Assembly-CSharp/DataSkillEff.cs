public class DataSkillEff
{
	public long timeRemove;

	public static mHashtable ALL_DATA_SKILL_EFF;

	public MyVector listFrame;

	public MyVector listAnima;

	public SmallImage[] smallImage;

	public sbyte[][] frameChar;

	public sbyte[] sequence;

	public sbyte Frame;

	public sbyte f;

	public bool IsStop;

	public MyVector mst;

	public static sbyte TYPE_EFFECT_END;

	public static sbyte TYPE_EFFECT_STARTSKILL;

	public static sbyte TYPE_EFFECT_BUFF;

	private int loop;

	public int[] arrDame;

	public sbyte leavelPaint;

	public short x;

	public short y;

	public bool isLoadData;

	public short idEff;

	public bool canremove;

	public bool canActorMove;

	public bool canPaintActor;

	public bool canActorFight;

	public static sbyte ACTOR_NORMAL;

	public static sbyte ACTOR_CAN_NOT_MOVE;

	public static sbyte ACTOR_CAN_NOT_PAINT;

	public sbyte typeupdate;

	public sbyte[] indexSplash;

	public const sbyte NORMAL = 0;

	public const sbyte REMOVE_BY_FRAME = 1;

	public const sbyte REMOVE_BY_TIME = 2;

	public const sbyte NO_REMOVE = 3;

	private bool isHorse;

	public bool isAddEffect;

	public bool isHead;

	public sbyte[] ActionStand;

	public sbyte[] ActionMove;

	public sbyte[] ActionJum;

	public sbyte[] ActionFall;

	public sbyte[] FrameChar;

	public sbyte[] Dx_Char;

	public sbyte[] Dy_Char;

	public sbyte nHorseFrame;

	public sbyte dxHorse;

	public sbyte dyHorse;

	private MyVector v1;

	private MyVector v2;

	private MyVector v3;

	private MyVector v4;

	private MyVector v5;

	private MyVector v6;

	private MyVector v7;

	public MyVector vecmySkil;

	public long timelive;

	public long timeWait;

	public int miliSecondWait;

	public bool wantDetroy;

	public bool wait;

	public int fw;

	public int fh;

	public DataSkillEff()
	{
	}

	public DataSkillEff(short id, bool isEff)
	{
	}

	public DataSkillEff(short id, long timelive, int miliSecondWait, bool isHead)
	{
	}

	public DataSkillEff(sbyte[] array)
	{
	}

	public void loadnew(sbyte[] array)
	{
	}

	public void loadData(sbyte[] array)
	{
	}

	public static void checkremove()
	{
	}

	public sbyte[] vector2arr(MyVector vec)
	{
		return null;
	}

	public void setTypeEff(long timelive)
	{
	}

	public void setInfodata(EffectData dinfo)
	{
	}

	public bool isHavedata()
	{
		return false;
	}

	public void paintBottomEff_new(mGraphics g, int x, int y, int Frame, int rotale)
	{
	}

	public void paintTopEff_new(mGraphics g, int x, int y, int Frame, int rotale)
	{
	}

	public void paintTopEff(mGraphics g, int x, int y)
	{
	}

	public void paintBottomEff(mGraphics g, int x, int y)
	{
	}

	public void setFrame(int fr)
	{
	}

	private void setWait(bool iss)
	{
	}

	public void updateEffCharDie()
	{
	}

	public void setLoop(int loop)
	{
	}

	public void update()
	{
	}

	public int getWidth()
	{
		return 0;
	}

	public int getHeight()
	{
		return 0;
	}

	public int getX()
	{
		return 0;
	}

	public int getY()
	{
		return 0;
	}
}
