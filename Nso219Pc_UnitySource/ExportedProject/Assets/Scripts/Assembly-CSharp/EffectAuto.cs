public class EffectAuto : Effect2
{
	private short id;

	private MyImage img;

	private int x;

	private int y;

	private int f;

	private int dir;

	private sbyte loopCount;

	private long endTime;

	public static EffAtutoTemp[] arrEffAtutoTemplate;

	public static mHashtable imgEffAuto;

	public static mHashtable dataEffAuto;

	private bool isInfinite_loop;

	public static void addEffectAuto(short id, int x, int y, sbyte loopCount, short time, int dir)
	{
	}

	public EffAtutoTemp getTemplate()
	{
		return null;
	}

	public override void paint(mGraphics g)
	{
	}

	public override void update()
	{
	}

	public static void reciveData(short id, sbyte[] data)
	{
	}

	public static EffAtutoTemp creatDataEffauto(short idEff, sbyte[] data)
	{
		return null;
	}

	public static void reciveImage(short id, sbyte[] data)
	{
	}

	public static void checkTimeUseImg()
	{
	}

	public static void checkTimeUseData()
	{
	}
}
