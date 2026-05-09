public class CreateCharScr : mScreen, IActionListener
{
	public static CreateCharScr instance;

	public static TField tAddName;

	public static int indexGender;

	public static int indexHair;

	public static int selected;

	private static int[][] hairID;

	private static int[] defaultLeg;

	private static int[] defaultBody;

	private Command cmdGender;

	private Command cmdHair;

	private int curIndex;

	public static CreateCharScr gI()
	{
		return null;
	}

	public override void switchToMe()
	{
	}

	public override void keyPress(int keyCode)
	{
	}

	public override void update()
	{
	}

	public override void updateKey()
	{
	}

	public override void paint(mGraphics g)
	{
	}

	public void perform(int idAction, object p)
	{
	}
}
