public class ChatPopup : Effect2, IActionListener
{
	public int sayWidth;

	public int delay;

	public int sayRun;

	public string[] says;

	private int cx;

	private int cy;

	private int ch;

	public Char c;

	private bool outSide;

	private int currentLine;

	private string[] lines;

	public Command cmdNextLine;

	public static ChatPopup currentMultilineChatPopup;

	public static void addChatPopupMultiLine(string chat, int howLong, Char c)
	{
	}

	public static ChatPopup addChatPopupOutSide(string chat, int howLong, Char c)
	{
		return null;
	}

	public static ChatPopup addChatPopup(string chat, int howLong, Char c)
	{
		return null;
	}

	public static void addChatPopup(string chat, int howLong, int x, int y)
	{
	}

	public override void update()
	{
	}

	public override void paint(mGraphics g)
	{
	}

	public void updateKey()
	{
	}

	public void paintCmd(mGraphics g)
	{
	}

	public void perform(int idAction, object p)
	{
	}
}
