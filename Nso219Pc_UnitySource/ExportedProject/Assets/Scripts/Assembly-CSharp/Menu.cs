public class Menu
{
	public bool showMenu;

	public MyVector menuItems;

	public int menuSelectedItem;

	public static int[] menuTemY;

	public int menuX;

	public int menuY;

	public int menuW;

	public int menuH;

	public int w;

	public static int cmtoX;

	public static int cmx;

	public static int cmdy;

	public static int cmvy;

	public static int cmxLim;

	public static int xc;

	private bool wantUpdateList;

	private Command left;

	private Command right;

	private Command center;

	public bool disableClose;

	private int pa;

	private bool trans;

	private bool touch;

	private bool close;

	public int tDelay;

	public bool showbyServer;

	private int pointerDownTime;

	private int pointerDownFirstX;

	private int[] pointerDownLastX;

	public bool pointerIsDowning;

	public bool isDownWhenRunning;

	private int waitToPerform;

	private int cmRun;

	public sbyte wait;

	private int cmvx;

	private int cmdx;

	private bool isClose;

	public bool[] isNotClose;

	public long timeStart;

	public void startWithoutCloseButton(MyVector menuItems, int pos)
	{
	}

	public void startAt(MyVector menuItems, int pos)
	{
	}

	public void updateMenuKey()
	{
	}

	public void moveCamera()
	{
	}

	public void paintMenu(mGraphics g)
	{
	}

	public void doCloseMenu()
	{
	}

	public bool isScrolling()
	{
		return false;
	}

	public void updateMenu()
	{
	}

	public void perform(int idAction, object p)
	{
	}

	public void performSelect()
	{
	}
}
