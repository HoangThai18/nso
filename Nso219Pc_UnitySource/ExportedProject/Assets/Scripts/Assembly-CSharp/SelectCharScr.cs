public class SelectCharScr : mScreen, IActionListener
{
	public static SelectCharScr instance;

	public int w1char;

	public int h1char;

	public int padchar;

	public int x;

	public int y;

	public int indexSelect;

	public int[] parthead;

	public int[] partleg;

	public int[] partbody;

	public int[] partWp;

	public int[] level;

	public string[] name;

	public string[] phai;

	public sbyte[] gender;

	public static bool isPlayMusic;

	private Command cmdSelect;

	private int waitToPerform;

	public bool isNullChar;

	private int moveUp;

	private int moveDow;

	private bool isstarOpen;

	public static SelectCharScr gI()
	{
		return null;
	}

	public void initSelectChar()
	{
	}

	protected void doSelect()
	{
	}

	public override void updateKey()
	{
	}

	public override void update()
	{
	}

	public override void switchToMe()
	{
	}

	public override void paint(mGraphics g)
	{
	}

	public void updateOpen()
	{
	}

	public void perform(int idAction, object p)
	{
	}
}
