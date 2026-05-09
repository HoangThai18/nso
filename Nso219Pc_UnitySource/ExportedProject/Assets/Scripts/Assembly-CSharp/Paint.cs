public class Paint
{
	public static int COLORBACKGROUND;

	public static int COLORLIGHT;

	public static int COLORDARK;

	public static int COLORBORDER;

	public static int COLORFOCUS;

	public static Image imgBg;

	public static Image imgLogo;

	public static Image imgLB;

	public static Image imgLT;

	public static Image imgRB;

	public static Image imgRT;

	public static Image imgChuong;

	public static Image imgSelectBoard;

	public static Image imgtoiSmall;

	public static Image imgTayTren;

	public static Image imgTayDuoi;

	public static Image imgCheckPass;

	public static Image[] imgTick;

	public static Image[] imgMsg;

	public static int hTab;

	public static int lenCaption;

	public int[] color;

	public void paintDefaultBg(mGraphics g)
	{
	}

	public void paintfillDefaultBg(mGraphics g)
	{
	}

	public void repaintCircleBg()
	{
	}

	public void paintSolidBg(mGraphics g)
	{
	}

	public void paintDefaultPopup(mGraphics g, int x, int y, int w, int h)
	{
	}

	public void paintWhitePopup(mGraphics g, int y, int x, int width, int height)
	{
	}

	public void paintDefaultPopupH(mGraphics g, int h)
	{
	}

	public void paintCmdBar(mGraphics g, Command left, Command center, Command right)
	{
	}

	public void paintSelect(mGraphics g, int x, int y, int w, int h)
	{
	}

	public void paintLogo(mGraphics g, int x, int y)
	{
	}

	public void paintHotline(mGraphics g, string number)
	{
	}

	public void paintInputTf(mGraphics g, bool isz, int x, int y, int w, int h, int xText, int yText, string text)
	{
	}

	public void paintInputTf_new(mGraphics g, bool isz, int x, int y, int w, int h, int xText, int yText, string text)
	{
	}

	public void paintBackMenu(mGraphics g, int x, int y, int w, int h, bool isz)
	{
	}

	public void paintMsgBG(mGraphics g, int x, int y, int w, int h, string title, string subTitle, string check)
	{
	}

	public void paintDefaultScrList(mGraphics g, string title, string subTitle, string check)
	{
	}

	public void paintCheck(mGraphics g, int x, int y, int index)
	{
	}

	public void paintImgMsg(mGraphics g, int x, int y, int index)
	{
	}

	public void paintTitleBoard(mGraphics g, int roomId)
	{
	}

	public void paintCheckPass(mGraphics g, int x, int y, bool check, bool focus)
	{
	}

	public void paintInputDlg(mGraphics g, int x, int y, int w, int h, string[] str, Image imgCapcha)
	{
	}

	public void paintIconMainMenu(mGraphics g, int x, int y, bool isz, bool isSe, int i, int wStr)
	{
	}

	public void paintLineRoom(mGraphics g, int x, int y, int xTo, int yTo)
	{
	}

	public void paintCellContaint(mGraphics g, int x, int y, int w, int h, bool isz)
	{
	}

	public void paintScroll(mGraphics g, int x, int y, int h)
	{
	}

	public int[] getColorMsg()
	{
		return null;
	}

	public void paintLogo(mGraphics g)
	{
	}

	public void paintTextLogin(mGraphics g, bool isRes)
	{
	}

	public void paintSellectBoard(mGraphics g, int x, int y, int w, int h)
	{
	}

	public int isRegisterUsingWAP()
	{
		return 0;
	}

	public string getCard()
	{
		return null;
	}

	public void paintSellectedShop(mGraphics g, int x, int y, int w, int h)
	{
	}

	public string getUrlUpdateGame()
	{
		return null;
	}

	public void doSelect(int focus)
	{
	}

	public void paintFrame(int x, int y, int w, int h, mGraphics g)
	{
	}

	public void paintFrameBorder(int x, int y, int w, int h, mGraphics g)
	{
	}

	public void paintFrameInside(int x, int y, int w, int h, mGraphics g)
	{
	}

	public void paintFrameInsideSelected(int x, int y, int w, int h, mGraphics g)
	{
	}
}
