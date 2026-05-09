using UnityEngine;

public class Main : MonoBehaviour
{
	public static Main main;

	public static GameCanvas canvas;

	public static mGraphics g;

	public static GameMidlet midlet;

	public static string res;

	public static string mainThreadName;

	public static bool started;

	public static bool isIpod;

	public static bool isAppTeam;

	public static bool isPC;

	public static bool isWp;

	public static bool IphoneVersionApp;

	public static string IMEI;

	public static int versionIp;

	public static int level;

	public bool isWorldver;

	private int updateCount;

	private int paintCount;

	private Vector2 lastMousePos;

	public static int a;

	public static bool isCompactDevice;

	private void Start()
	{
	}

	public void doClearRMS()
	{
	}

	private void OnGUI()
	{
	}

	private void FixedUpdate()
	{
	}

	private void Update()
	{
	}

	private void checkInput()
	{
	}

	private void OnApplicationQuit()
	{
	}

	public static void exit()
	{
	}

	public static bool detectCompactDevice()
	{
		return false;
	}

	public static bool checkCanSendSMS()
	{
		return false;
	}
}
