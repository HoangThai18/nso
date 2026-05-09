public class Controller : IMessageHandler
{
	protected static Controller me;

	public Message messWait;

	private int move;

	private int total;

	public const int ID_NEWMOB = 236;

	public static Controller gI()
	{
		return null;
	}

	public void onConnectOK()
	{
	}

	public void onConnectionFail()
	{
	}

	public void onDisconnected()
	{
	}

	public void requestItemPlayer(Message msg)
	{
	}

	public void viewItemAuction(Message msg)
	{
	}

	public void onMessage(Message msg)
	{
	}

	private void createItem(myReader d)
	{
	}

	private void createSkill(myReader d)
	{
	}

	private void createMap(myReader d)
	{
	}

	private void createData(myReader d)
	{
	}

	public static Image createImage(sbyte[] arr)
	{
		return null;
	}

	public int[] arraysbyte2Int(sbyte[] b)
	{
		return null;
	}

	public void loadInfoMap(Message msg)
	{
	}

	public void messageNotMap(Message msg)
	{
	}

	public void messageNotLogin(Message msg)
	{
	}

	public void messageSubCommand(Message msg)
	{
	}

	public bool readCharInfo(Char c, Message msg)
	{
		return false;
	}

	public void requestItemInfo(Message msg)
	{
	}

	public void addMob(Message msg)
	{
	}

	public void addEffAuto(Message msg)
	{
	}

	public void getDataEffAuto(Message msg)
	{
	}

	public void getImgEffAuto(Message msg)
	{
	}

	public void khamngoc(Message msg)
	{
	}

	public void addEffect(Message msg)
	{
	}

	public void getImgEffect(Message msg)
	{
	}

	public void getDataEffect(Message msg)
	{
	}

	public void LoadBijuu(Message msg)
	{
	}

	private void readDataMobOld(Message msg, int mobTemplateId)
	{
	}

	private void readDataMobNew(Message msg, int mobTemplateId)
	{
	}

	public void readDataMobNew(sbyte[] data, int mobTemplateId)
	{
	}
}
