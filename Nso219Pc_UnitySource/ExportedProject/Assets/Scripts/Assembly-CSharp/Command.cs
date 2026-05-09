public class Command
{
	public string caption;

	public string[] subCaption;

	public ActionChat actionChat;

	public IActionListener actionListener;

	public int idAction;

	public Image back;

	public Image focus;

	public Image img;

	public int x;

	public int y;

	public int w;

	public int h;

	private int lenCaption;

	private bool isFocus;

	public object p;

	public Command(string caption, IActionListener actionListener, int action, object p, int x, int y)
	{
	}

	public Command()
	{
	}

	public Command(string caption)
	{
	}

	public Command(string caption, IActionListener actionListener, int action, object p)
	{
	}

	public Command(string caption, int action, object p)
	{
	}

	public Command(string caption, int action)
	{
	}

	public Command(string caption, int action, int x, int y)
	{
	}

	public void perform(string str)
	{
	}

	public void setpos(int x, int y)
	{
	}

	public void performAction()
	{
	}

	public void performAction(string str)
	{
	}

	public void paint(mGraphics g)
	{
	}

	public bool input()
	{
		return false;
	}

	public bool isPosCmd()
	{
		return false;
	}

	public void updatePointer()
	{
	}
}
