public class Scroll
{
	public int cmtoX;

	public int cmtoY;

	public int cmx;

	public int cmy;

	public int cmvx;

	public int cmvy;

	public int cmdx;

	public int cmdy;

	public int xPos;

	public int yPos;

	public int width;

	public int height;

	private int cmxLim;

	private int cmyLim;

	public static Scroll me;

	private int pointerDownTime;

	private int pointerDownFirstX;

	private int[] pointerDownLastX;

	private bool pointerIsDowning;

	private bool isDownWhenRunning;

	private int cmRun;

	public int selectedItem;

	public int ITEM_SIZE;

	public int nITEM;

	public int ITEM_PER_LINE;

	public bool styleUPDOWN;

	public void clear()
	{
	}

	public void setClip(mGraphics g, int x, int y, int w, int h)
	{
	}

	public void setClip(mGraphics g)
	{
	}

	public ScrollResult updateKey()
	{
		return null;
	}

	private ScrollResult updateKeyScrollUpDown()
	{
		return null;
	}

	private ScrollResult updateKeyScrollLeftRight()
	{
		return null;
	}

	public void updatecm()
	{
	}

	public void setStyle(int nItem, int ITEM_SIZE, int xPos, int yPos, int width, int height, bool styleUPDOWN, int ITEM_PER_LINE)
	{
	}

	public void moveTo(int to)
	{
	}

	public static Scroll gI()
	{
		return null;
	}
}
