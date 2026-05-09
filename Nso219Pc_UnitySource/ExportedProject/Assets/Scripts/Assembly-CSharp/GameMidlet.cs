public class GameMidlet
{
	public static sbyte CLIENT_TYPE;

	public static sbyte indexClient;

	public static string IP;

	public static int PORT;

	public static sbyte userProvider;

	public static string clientAgent;

	public static bool isWorldver;

	public static sbyte serverLogin;

	public const string VERSION = "2.1.8";

	public static GameMidlet instance;

	public static int muzic;

	public static bool isPlaySound;

	public static string inFoSMS;

	public static string latitude;

	public static string longitude;

	public static string linkDefault;

	public static string java;

	public static string smartPhone;

	public static string[] nameServer;

	public static string[] ipList;

	public static short[] portList;

	public static sbyte[] serverLoginList;

	public static sbyte[] language;

	public static sbyte[] serverST;

	public void exit()
	{
	}

	public static void sendSMSRe(string data, string to, Command successAction, Command failAction)
	{
	}

	public static void sendSMS(string data, string to, Command successAction, Command failAction)
	{
	}

	public static void flatForm(string url)
	{
	}

	public void platformRequest(string url)
	{
	}

	public void notifyDestroyed()
	{
	}

	public string readFileText(string fileName)
	{
		return null;
	}

	public void CheckPerGPS()
	{
	}

	public void getLocation()
	{
	}

	public static void getServerList(string str)
	{
	}

	public static void saveIP()
	{
	}

	public static void getStrSv()
	{
	}

	public static void loadLinkRMS()
	{
	}

	public static int GetWorldIndex()
	{
		return 0;
	}

	public static int GetLastIndex()
	{
		return 0;
	}

	public static string connectHTTP(string link)
	{
		return null;
	}
}
