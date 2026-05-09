public class MapScr : mScreen, IActionListener
{
	private static MapScr instance;

	private bool modeCurrentMap;

	public static Image imgMap;

	public static Image imgX;

	public static Image imgPointer;

	public static int mapW;

	public static int mapH;

	public static int mfx;

	public static int mfy;

	public static int mpoint;

	public static int tick3;

	public static int mcmtoX;

	public static int mcmtoY;

	public static int mcmvx;

	public static int mcmvy;

	public static int mcmdx;

	public static int mcmdy;

	public static int mcmx;

	public static int mcmy;

	public static int mcmxLim;

	public static int mcmyLim;

	public static int taskmapId;

	private static int dx;

	private static int dy;

	public static int[] x;

	public static int[] y;

	private int maxPX;

	private int maxPY;

	private int xM;

	private int yM;

	private bool trans;

	private int lastX;

	private int lastY;

	public static int lastpoint;

	protected void resetCMLim()
	{
	}

	public static MapScr gI()
	{
		return null;
	}

	public override void switchToMe()
	{
	}

	public override void unLoad()
	{
	}

	public override void paint(mGraphics g)
	{
	}

	public override void updateKey()
	{
	}

	private static void findMapNearestPoint()
	{
	}

	public void perform(int idAction, object p)
	{
	}
}
