public class ServerEffect : Effect2
{
	public EffectCharPaint eff;

	private int i0;

	private int x;

	private int y;

	private int dir;

	private Char c;

	private short loopCount;

	private long endTime;

	public static void addServerEffect(int id, int cx, int cy, int loopCount)
	{
	}

	public static void addServerEffect(int id, int cx, int cy, int loopCount, sbyte dir)
	{
	}

	public static void addServerEffect(int id, Char c, int loopCount)
	{
	}

	public static void addServerEffectWithTime(int id, int cx, int cy, long timeLengthInSecond)
	{
	}

	public static void addServerEffectWithTime(int id, Char c, long timeLengthInSecond)
	{
	}

	public override void paint(mGraphics g)
	{
	}

	public override void update()
	{
	}
}
