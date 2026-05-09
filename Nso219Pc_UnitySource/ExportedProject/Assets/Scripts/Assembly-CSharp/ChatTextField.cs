using UnityEngine;

public class ChatTextField : IActionListener
{
	private static ChatTextField instance;

	public TField tfChat;

	public UnityEngine.TouchScreenKeyboardType kb;

	public bool isShow;

	public IChatable parentScreen;

	private long lastChatTime;

	public Command left;

	public Command right;

	public Command cmdChat;

	public Command cmdFireChat;

	public Command center;

	private string to;

	private bool isPublic;

	protected ChatTextField()
	{
	}

	public void keyPressed(int keyCode)
	{
	}

	public void close()
	{
	}

	public static ChatTextField gI()
	{
		return null;
	}

	public void startChat(int firstCharacter, IChatable parentScreen, string to)
	{
	}

	public void keyPresbs(int keyCode)
	{
	}

	public void startChat(IChatable parentScreen, string to)
	{
	}

	public void startChatPC(IChatable parentScreen, string to, bool isPublic)
	{
	}

	public void update()
	{
	}

	public void paint(mGraphics g)
	{
	}

	public void perform(int idAction, object p)
	{
	}
}
