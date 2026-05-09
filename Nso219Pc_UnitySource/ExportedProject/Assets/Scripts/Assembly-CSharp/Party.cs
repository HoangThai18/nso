public class Party
{
	public int charId;

	public int level;

	public short iconId;

	public string name;

	public bool isLock;

	public Char c;

	public int size;

	public Party(sbyte classId, int level, string name, int size)
	{
	}

	public Party(int charId, sbyte classId, string name, bool isLock)
	{
	}

	public static void refreshAll()
	{
	}

	public static void refresh(Char cc)
	{
	}

	public static void clear(int charId)
	{
	}
}
