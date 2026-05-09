using UnityEngine;

public class Sound
{
	private const int INTERVAL = 5;

	private const int MAXTIME = 100;

	public static int status;

	public static int postem;

	public static int timestart;

	private static string filenametemp;

	private static float volumetem;

	public static bool isSound;

	public static AudioSource SoundWater;

	public static AudioSource SoundRun;

	public static AudioSource SoundBGLoop;

	public static AudioClip[] mysound;

	public static GameObject[] player;

	public static string[] fileName;

	public static sbyte MLogin;

	public static sbyte MBClick;

	public static sbyte MTone;

	public static sbyte MSanzu;

	public static sbyte MChakumi;

	public static sbyte MChai;

	public static sbyte MOshin;

	public static sbyte MEchigo;

	public static sbyte MKojin;

	public static sbyte MHaruna;

	public static sbyte MHirosaki;

	public static sbyte MOokaza;

	public static sbyte MGiotuyet;

	public static sbyte MHangdong;

	public static sbyte MDeKeu;

	public static sbyte MChimKeu;

	public static sbyte MBuocChan;

	public static sbyte MNuocChay;

	public static sbyte MBomMau;

	public static sbyte MKiemGo;

	public static sbyte MKiem;

	public static sbyte MTieu;

	public static sbyte MKunai;

	public static sbyte MCung;

	public static sbyte MDao;

	public static sbyte MQuat;

	public static sbyte MCung2;

	public static sbyte MTieu2;

	public static sbyte MTieu3;

	public static sbyte MKiem2;

	public static sbyte MKiem3;

	public static sbyte MDao2;

	public static sbyte MDao3;

	public static sbyte MCung3;

	public static bool bMuzikDisable;

	public static void stop()
	{
	}

	public static void init()
	{
	}

	public static void getAssetSoundFile(string fileName, int type)
	{
	}

	public static void stopAll()
	{
	}

	public static void stopAllBg()
	{
	}

	public static void update()
	{
	}

	public static void stopMusic(int x)
	{
	}

	public static void play(int id, float volume)
	{
	}

	public static void playSoundRun(int id, float volume)
	{
	}

	public static void sTopSoundRun()
	{
	}

	public static bool isPlayingSound()
	{
		return false;
	}

	public static void playSoundNatural(int id, float volume, bool isLoop)
	{
	}

	public static void stopSoundNatural(int id)
	{
	}

	public static bool isPlayingSoundatural(int id)
	{
		return false;
	}

	public static void playSoundBGLoop(int id, float volume)
	{
	}

	public static void sTopSoundBG(int id)
	{
	}

	public static bool isPlayingSoundBG(int id)
	{
		return false;
	}

	public static void load(string filename, int pos)
	{
	}

	private static void _load(string filename, int pos)
	{
	}

	private static void __load(string filename, int pos)
	{
	}

	public static void start(float volume, int pos)
	{
	}

	public static void _start(float volume, int pos)
	{
	}

	public static void __start(float volume, int pos)
	{
	}

	public static void stop(int pos)
	{
	}

	public static void _stop(int pos)
	{
	}

	public static void __stop(int pos)
	{
	}
}
