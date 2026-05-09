public class ItemMap
{
	public int x;

	public int y;

	public int xEnd;

	public int yEnd;

	public int f;

	public int vx;

	public int vy;

	public int itemMapID;

	public int IdCharMove;

	public ItemTemplate template;

	public sbyte status;

	public int sizeItem;

	public MyImage imgCaptcha;

	private int frame;

	public static int Da;

	public long TimeStart;

	public static object b;

	public static bool isb;

	public bool isWait;

	public ItemMap(short itemMapID, short itemTemplateID, int x, int y, int xEnd, int yEnd)
	{
	}

	public ItemMap(short itemMapID, short itemTemplateID, int x, int y)
	{
	}

	public void setPoint(int xEnd, int yEnd)
	{
	}

	public void update()
	{
	}

	public void paint(mGraphics g)
	{
	}

	public bool isNoMyItem()
	{
		return false;
	}

	public static void s(int milisSeconds = 1000)
	{
	}

	public static void d()
	{
	}

	static ItemMap()
	{
	}
}
