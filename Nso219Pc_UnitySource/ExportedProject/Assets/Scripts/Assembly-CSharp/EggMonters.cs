public class EggMonters
{
	public int x;

	public int y;

	public int frame;

	public sbyte status;

	public const sbyte EGG_NOTACTIVE = 2;

	public const sbyte EGG_FLY = 0;

	public const sbyte EGG_BREAK = 1;

	public int vy;

	public static Mob ownerEgg;

	public EggMonters(int x, int y)
	{
	}

	public bool isPaint()
	{
		return false;
	}

	public void update()
	{
	}

	public void paint(mGraphics g)
	{
	}
}
