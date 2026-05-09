public class ChatManager
{
	public MyVector chatTabs;

	public int isNewMessage;

	private static ChatManager instance;

	public int currentTabIndex;

	public static bool blockGlobalChat;

	public static bool blockPrivateChat;

	public static bool isMessageClan;

	public static bool isMessagePt;

	public MyVector waitList;

	public void switchToNextTab()
	{
	}

	public void switchToPreviousTab()
	{
	}

	public void switchToTab(int index)
	{
	}

	public void switchToTab(ChatTab t)
	{
	}

	public void switchToLastTab()
	{
	}

	public bool findWaitPerson(string nick)
	{
		return false;
	}

	public static ChatManager gI()
	{
		return null;
	}

	public ChatTab findTab(string ownerName)
	{
		return null;
	}

	public void addChat(string ownerName, string whoChat, string text)
	{
	}

	public void addPublicInfo(string text)
	{
	}

	public ChatTab getCurrentChatTab()
	{
		return null;
	}

	public ChatTab addNewTab(string friendName)
	{
		return null;
	}

	public void addWaitList(string nick)
	{
	}

	public int postWaitPerson()
	{
		return 0;
	}

	public void removeFromWaitList(string nick)
	{
	}

	public void clear()
	{
	}
}
