public class MonsterDart : Effect2
{
	public int angle;

	public int vx;

	public int vy;

	public short va;

	public int x;

	public int y;

	public int z;

	private int life;

	public bool isSpeedUp;

	public int dame;

	public int dameMp;

	public int typeAtt;

	public Char c;

	public BuNhin b;

	public bool isBoss;

	public int idBoss;

	public short levelBoss;

	private int countangle;

	public static int level;

	public static MyVector vDomsang;

	public bool isEnd;

	public static int regMirro;

	private int frame;

	private int index;

	public static sbyte[] FRAME;

	public static int[] TRANSFORM;

	public static int[] ARROWINDEX;

	public MonsterDart(int x, int y, bool isBoss, short levelBoss, int idBoss, int dame, int dameMp, Char c)
	{
	}

	public MonsterDart(int x, int y, BuNhin b)
	{
	}

	public void setAngle(int angle)
	{
	}

	public static void addMonsterDart(int x, int y, bool isBoss, short levelBoss, int idBoss, int dame, int dameMp, Char c)
	{
	}

	public static void addMonsterDart(int x, int y, BuNhin b)
	{
	}

	public override void update()
	{
	}

	private int tickz(int time)
	{
		return 0;
	}

	private void updateAngle()
	{
	}

	public static int findDirIndexFromAngle(int angle)
	{
		return 0;
	}

	public override void paint(mGraphics g)
	{
	}
}
