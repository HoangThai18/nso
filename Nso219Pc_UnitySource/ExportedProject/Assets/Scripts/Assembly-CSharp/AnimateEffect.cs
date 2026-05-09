public class AnimateEffect : Effect2
{
	private static FrameImage img;

	private static FrameImage imgSnow;

	private static Image imgTuyet;

	private static Image imgCoBay;

	public const sbyte RAIN = 0;

	public const sbyte FALLING_LEAVES = 1;

	public const sbyte SNOW = 3;

	private sbyte type;

	private int number;

	private MyVector list;

	private bool isStop;

	public AnimateEffect(sbyte type, bool isStart, int number, int timeLimit)
	{
	}

	public static void loadAni()
	{
	}

	public void stop()
	{
	}

	public override void paint(mGraphics g)
	{
	}

	public override void update()
	{
	}

	private void updateFallingLeaves()
	{
	}

	private void paintFallingLeaves(mGraphics g)
	{
	}

	private void setLeaveFall(int x0, int y0)
	{
	}

	private void rndPos(Position pos)
	{
	}

	private void setLimitX(Position pos)
	{
	}

	private void updateSnow()
	{
	}
}
