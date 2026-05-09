public class GameCanvas : IActionListener
{
	public static Image testCapcha;

	public static bool lowGraphic;

	public static bool isMoveNumberPad;

	public static bool isLoading;

	public static bool isChangMapKey;

	public static bool isGPRS;

	public static bool isBallEffect;

	public static bool isTouch;

	public static bool isTouchControl;

	public static bool isTouchControlSmallScreen;

	public static bool isTouchControlLargeScreen;

	public static GameCanvas instance;

	public static Readmsg readMessenge;

	public static bool bRun;

	public static bool[] keyPressedz;

	public static bool[] keyReleasedz;

	public static bool[] keyHold;

	public static bool isPointerDown;

	public static bool isPointerClick;

	public static bool isPointerJustRelease;

	public static int px;

	public static int py;

	public static int pxFirst;

	public static int pyFirst;

	public static int pxLast;

	public static int pyLast;

	public static Position[] arrPos;

	public static int gameTick;

	public static int taskTick;

	public static bool isEff1;

	public static bool isEff2;

	public static long timeTickEff1;

	public static long timeTickEff2;

	public static int w;

	public static int h;

	public static int hw;

	public static int hh;

	public static int wd3;

	public static int hd3;

	public static int w2d3;

	public static int h2d3;

	public static int w3d4;

	public static int h3d4;

	public static int wd6;

	public static int hd6;

	public static mScreen currentScreen;

	public static Menu menu;

	public static SelectServerScr selectsvScr;

	public static LoginScr loginScr;

	public static LanguageScr languageScr;

	public static Dialog currentDialog;

	public static MsgDlg msgdlg;

	public static InputDlg inputDlg;

	public static Input2Dlg input2Dlg;

	public static MyVector currentPopup;

	public static int requestLoseCount;

	public static MyVector listPoint;

	public static Paint paintz;

	public static Position pos;

	public static Image[] imgBG;

	public static int skyColor;

	public static int curPos;

	public static int timeBallEffect;

	public static int borderConnerW;

	public static int borderConnerH;

	public static int borderLineW;

	public static int borderLineH;

	public static int[] imgBGWidth;

	private mGraphics g;

	public static bool isConnectFail;

	public static Image efArr;

	public static Image[] imghealth;

	public static RegisterScr regScr;

	public static int himgShuriken;

	public static MyVector debugUpdate;

	public static MyVector debugPaint;

	public static MyVector debugSession;

	private static bool isShowErrorForm;

	public static bool paintBG;

	public static int gsskyHeight;

	public static int gsgreenField1Y;

	public static int gsgreenField2Y;

	public static int gshouseY;

	public static int gsmountainY;

	public static int bgLayer0y;

	public static int bgLayer1y;

	public static Image imgCloud1;

	public static Image imgCloud2;

	public static Image imgfog;

	public static Image imgfog1;

	public static Image imgfog2;

	public static Image imgCloud;

	public static Image imgSun;

	public static Image imgClear;

	public static Image[] imgBorder;

	public static int[] cloudX;

	public static int[] cloudY;

	public static int sunX;

	public static int sunY;

	public static int hImgimgBorder;

	public static int wImgimgBorder;

	public static int wImBd4;

	public static int hImgBd4;

	public static int typeBg;

	public static int saveIDBg;

	private static long lastTimePress;

	public static int keyAsciiPress;

	public static int timePutKeyPc;

	public int UP;

	public int DOWN;

	public int LEFT;

	public int RIGHT;

	private static Image imgSignal;

	public static MyVector flyTexts;

	public static bool isPointerJustDown;

	private int count;

	public static int[] bgSpeed;

	public static int cmdBarX;

	public static int cmdBarY;

	public static int cmdBarW;

	public static int cmdBarH;

	public static int cmdBarLeftW;

	public static int cmdBarRightW;

	public static int cmdBarCenterW;

	public static int hpBarX;

	public static int hpBarY;

	public static int hpBarW;

	public static int expBarW;

	public static int lvPosX;

	public static int moneyPosX;

	public static int hpBarH;

	public static int girlHPBarY;

	public int timeOut;

	public int[] dustX;

	public int[] dustY;

	public int[] dustState;

	public static int[] wsX;

	public static int[] wsY;

	public static int[] wsState;

	public static int[] wsF;

	public static Image[] imgWS;

	public static Image imgShuriken;

	public static Image[][] imgDust;

	private bool resetToLoginScrz;

	public static bool isKiemduyet;

	public static bool isKiemduyet_info;

	public static Image imgPlus12;

	public static Image backitem;

	public static int secondRemain;

	public static int xKd;

	public static int yKd;

	public static int wStr;

	public static long currT;

	public static long lastT;

	public static GameCanvas gI()
	{
		return null;
	}

	public void initPaint()
	{
	}

	public static void connect(int i)
	{
	}

	public void initGameCanvas()
	{
	}

	public static void debug(string s, int type)
	{
	}

	public static bool isHoldPress()
	{
		return false;
	}

	public void update()
	{
	}

	private void doResetToLoginScr()
	{
	}

	public static void showErrorForm(int type, string moreInfo)
	{
	}

	public void updateBallEffect()
	{
	}

	public static void updateBG()
	{
	}

	public static bool isPointerInRoll(int x, int y, int w, int h, Scroll scroll)
	{
		return false;
	}

	public static void paintBGGameScr(mGraphics g)
	{
	}

	public static void resetBg()
	{
	}

	public static void loadBG(int typeBG)
	{
	}

	public void keyPressed(int keyCode)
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

	public void mapKeyPress(int keyCode)
	{
	}

	public void keyReleased(int keyCode)
	{
	}

	public void mapKeyRelease(int keyCode)
	{
	}

	public void pointerDragged(int x, int y)
	{
	}

	public void pointerPressed(int x, int y)
	{
	}

	public void pointerReleased(int x, int y)
	{
	}

	public static bool isPointerInGame(int x, int y, int w, int h)
	{
		return false;
	}

	public static bool isPointerHoldIn(int x, int y, int w, int h)
	{
		return false;
	}

	public static void clearKeyPressed()
	{
	}

	public static void clearKeyHold()
	{
	}

	public void paint(mGraphics g)
	{
	}

	public static void resetTrans(mGraphics g)
	{
	}

	public static void endDlg()
	{
	}

	public static void startOKDlg(string info)
	{
	}

	public static void startWaitDlg(string info)
	{
	}

	public static void startWaitDlgIpad(string info, bool isIpad)
	{
	}

	public static void startOKDlg(string info, bool isError)
	{
	}

	public static void startWaitDlg()
	{
	}

	public static void startWaitDlgWithoutCancel()
	{
	}

	public void openWeb(string strLeft, string strRight, string url, string str)
	{
	}

	public void sendSms(string strLeft, string strRight, short port, string syntax, string str)
	{
	}

	public static void startOK(string info, int actionID, object p)
	{
	}

	public static void startYesNoDlg(string info, int iYes, object pYes, int iNo, object pNo)
	{
	}

	public static void startYesNoDlg(string info, Command cmdYes, Command cmdNo)
	{
	}

	public static void sendSms(string syntax, string firNum)
	{
	}

	public static Image loadImage(string path)
	{
		return null;
	}

	public bool startDust(int dir, int x, int y)
	{
		return false;
	}

	public void loadWaterSplash()
	{
	}

	public bool startWaterSplash(int x, int y)
	{
		return false;
	}

	public void updateWaterSplash()
	{
	}

	public void updateDust()
	{
	}

	public static bool isPaint(int x, int y)
	{
		return false;
	}

	public void paintDust(mGraphics g)
	{
	}

	public void loadDust()
	{
	}

	public static void paintShukiren(int x, int y, mGraphics g, bool noRotate)
	{
	}

	public void resetToLoginScr()
	{
	}

	public static bool isPointer(int x, int y, int w, int h)
	{
		return false;
	}

	public void perform(int idAction, object p)
	{
	}

	protected void sizeChanged(int w, int h)
	{
	}

	public static void updateTimeplay()
	{
	}

	public static void initTime()
	{
	}

	public static void paintKiemduyetTime(mGraphics g)
	{
	}

	public static string converSecon2hours(int totalSeconds)
	{
		return null;
	}
}
