public class mScreen
{
	public Command left;

	public Command center;

	public Command right;

	public Command cmdClose;

	public static int ITEM_HEIGHT;

	public static int cmdW;

	public static int cmdH;

	public static int keyTouch;

	public static int height;

	public static int width;

	public virtual void switchToMe()
	{
	}

	public virtual void unLoad()
	{
	}

	public static void initPos()
	{
	}

	public virtual void keyPress(int keyCode)
	{
	}

	public virtual void update()
	{
	}

	public virtual void updateKey()
	{
	}

	public static bool getCmdPointerLast(Command cmd)
	{
		return false;
	}

	public virtual void paint(mGraphics g)
	{
	}
}
