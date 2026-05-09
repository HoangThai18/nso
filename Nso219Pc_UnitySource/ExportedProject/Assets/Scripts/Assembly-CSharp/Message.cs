public class Message
{
	public sbyte command;

	private myReader dis;

	private myWriter dos;

	public Message(int command)
	{
	}

	public Message()
	{
	}

	public Message(sbyte command)
	{
	}

	public Message(sbyte command, sbyte[] data)
	{
	}

	public sbyte[] getData()
	{
		return null;
	}

	public myReader reader()
	{
		return null;
	}

	public myWriter writer()
	{
		return null;
	}

	public void cleanup()
	{
	}
}
