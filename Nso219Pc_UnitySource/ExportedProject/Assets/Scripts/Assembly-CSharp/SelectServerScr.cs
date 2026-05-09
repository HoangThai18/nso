public class SelectServerScr : mScreen, IActionListener
{
	private int popupW;

	private int popupH;

	private int popupX;

	private int popupY;

	private static LanguageScr gI;

	private int indexRow;

	public static bool isFromLogin;

	public static string[] menu;

	public static string uname;

	public static string pass;

	public static string unameChange;

	public static string passChange;

	public static Command cmdChoiMoi;

	public static Command cmdDoiTaiKhoan;

	public static Command cmdChoiTiep;

	public static Command cmdChonServer;

	public static Command cmdUpdLinkSv;

	public static Command[][] cmd;

	public static int ipSelect;

	public bool isFAQ;

	public string listFAQ;

	public string titleFAQ;

	public string subtitleFAQ;

	public string randomResuft;

	public static void loadIP()
	{
	}

	public static void loadInfoIp(int index)
	{
	}

	public override void switchToMe()
	{
	}

	public override void paint(mGraphics g)
	{
	}

	public override void update()
	{
	}

	public override void updateKey()
	{
	}

	protected void doSelectServer()
	{
	}

	public static void saveIndexServer(int index)
	{
	}

	public static int loadIndexServer()
	{
		return 0;
	}

	public void doViewFAQ()
	{
	}

	public static bool isVirtualAcc()
	{
		return false;
	}

	public static string randomNumberlist()
	{
		return null;
	}

	public void perform(int idAction, object p)
	{
	}
}
