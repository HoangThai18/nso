public class Clan
{
	public const int CREATE_CLAN = 0;

	public const int MOVE_OUT_MEM = 1;

	public const int MOVE_INPUT_MONEY = 2;

	public const int MOVE_OUT_MONEY = 3;

	public const int FREE_MONEY = 4;

	public const int UP_LEVEL = 5;

	public const int TYPE_NORMAL = 0;

	public const int TYPE_UUTU = 1;

	public const int TYPE_TRUONGLAO = 2;

	public const int TYPE_TOCPHO = 3;

	public const int TYPE_TOCTRUONG = 4;

	public string name;

	public int exp;

	public int expNext;

	public int level;

	public int itemLevel;

	public int icon;

	public int coin;

	public int freeCoin;

	public int coinUp;

	public string main_name;

	public string assist_name;

	public string elder1_name;

	public string elder2_name;

	public string elder3_name;

	public string elder4_name;

	public string elder5_name;

	public string reg_date;

	public string log;

	public string alert;

	public int total;

	public int use_card;

	public int openDun;

	public MyVector members;

	public Item[] items;

	public void writeLog(string data)
	{
	}
}
