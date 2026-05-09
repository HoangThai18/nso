using UnityEngine;

public class TileMap
{
	public class PosWater
	{
		public int x;

		public int y;
	}

	public static int T_EMPTY;

	public static int T_TOP;

	public static int T_LEFT;

	public static int T_RIGHT;

	public static int T_TREE;

	public static int T_WATERFALL;

	public static int T_WATERFLOW;

	public static int T_TOPFALL;

	public static int T_OUTSIDE;

	public static int T_DOWN1PIXEL;

	public static int T_BRIDGE;

	public static int T_UNDERWATER;

	public static int T_SOLIDGROUND;

	public static int T_BOTTOM;

	public static int T_DIE;

	public static int T_HEBI;

	public static int T_BANG;

	public static int T_JUM8;

	public static int T_NT0;

	public static int T_NT1;

	public static int tmw;

	public static int tmh;

	public static int pxw;

	public static int pxh;

	public static int tileID;

	public static char[] maps;

	public static int[] types;

	public static Image imgTileSmall;

	public static Image imgMiniMap;

	public static Image imgWaterfall;

	public static Image imgTopWaterfall;

	public static Image imgWaterflow;

	public static Image imgLeaf;

	public static Image imgflowRiver;

	public static sbyte size;

	private static int bx;

	private static int dbx;

	private static int fx;

	private static int dfx;

	public static string[] instruction;

	public static int[] iX;

	public static int[] iY;

	public static int[] iW;

	public static int iCount;

	public static string mapName1;

	public static string mapName;

	public static sbyte versionMap;

	public static sbyte zoneID;

	public static sbyte bgID;

	public static sbyte typeMap;

	public static short mapID;

	public static short oldMapID;

	public static int cmtoYmini;

	public static int cmyMini;

	public static int cmdyMini;

	public static int cmvyMini;

	public static int cmtoXMini;

	public static int cmxMini;

	public static int cmdxMini;

	public static int cmvxMini;

	public static int wMiniMap;

	public static int hMiniMap;

	public static int posMiniMapX;

	public static int posMiniMapY;

	public static long timeTranMini;

	public static MyVector vGo;

	public static string[] mapNames;

	public static sbyte MAP_NORMAL;

	public static sbyte MAP_DAUTRUONG;

	public static sbyte MAP_PB;

	public static sbyte MAP_CHIENTRUONG;

	public static mHashtable locationStand;

	public static mHashtable itemMap;

	private static int defaultSolidTile;

	public static int totalTileLoad;

	public static MyVector totalWater;

	public static int[] totalTile;

	public static int sizeMiniMap;

	public static int gssx;

	public static int gssxe;

	public static int gssy;

	public static int gssye;

	public static int countx;

	public static int county;

	private static int[] colorMini;

	public static Image[] imgTileMap;

	public static Color[][][] colorMiniMap;

	public static Color[] blackAr;

	public static int miniSize;

	public static int saveTileId;

	public static bool isStopping;

	public static float volume;

	public static short[][] at2Short;

	private static bool[] atBool;

	private static int[] atInt;

	private static short[] atShort;

	public static bool cj;

	public static int ci;

	public static bool IsDangGoMap;

	public static int MapMod;

	public static int Time;

	public static bool isLockMap;

	public static object objLockMap;

	public static void setPosMiniMap(int x, int y, int w, int h)
	{
	}

	public static void updateMiniMap()
	{
	}

	public static void updateCmMiniMap()
	{
	}

	public static void freeTilemap()
	{
	}

	public static void loadTileImage()
	{
	}

	public static void resetDataImg()
	{
	}

	public static void loadTileUse(int id)
	{
	}

	public static void setPosWater()
	{
	}

	public static bool getPosVsMainChar()
	{
		return false;
	}

	public static void putPosIntoVector(int x, int y)
	{
	}

	public static bool isStand(int index)
	{
		return false;
	}

	public static void loadMap(int tileId)
	{
	}

	public static void loadColorMiniMap(int tileId)
	{
	}

	public static void loadMiniMap()
	{
	}

	public static void paintTilemapLOW(mGraphics g)
	{
	}

	public static void paintTilemap(mGraphics g)
	{
	}

	public static void paintMiniMap(mGraphics g)
	{
	}

	public static void paintOutTilemap(mGraphics g)
	{
	}

	public static int tileAt(int x, int y)
	{
		return 0;
	}

	public static int tileTypeAt(int x, int y)
	{
		return 0;
	}

	public static int tileTypeAtPixel(int px, int py)
	{
		return 0;
	}

	public static bool tileTypeAt(int px, int py, int t)
	{
		return false;
	}

	public static void setTileTypeAtPixel(int px, int py, int t)
	{
	}

	public static void setTileTypeAt(int x, int y, int t)
	{
	}

	public static void killTileTypeAt(int px, int py, int t)
	{
	}

	public static int tileYofPixel(int py)
	{
		return 0;
	}

	public static int tileXofPixel(int px)
	{
		return 0;
	}

	public static void loadMapFromResource(short mapID)
	{
	}

	public static void loadTileMapArr()
	{
	}

	public static void loadMusicBackground()
	{
	}

	public static void updateMusic()
	{
	}

	static TileMap()
	{
	}

	public static void LockMap(int milisSeconds = 1000)
	{
	}

	public static void HuyLockMap()
	{
	}

	public static int pMove(int n, int n2)
	{
		return 0;
	}

	public static bool isTruong(int paramInt)
	{
		return false;
	}

	public static bool isLang(int paramInt)
	{
		return false;
	}

	public static void FixMove(int n, int n2)
	{
	}

	public static void NextMap(int paramInt)
	{
	}

	public static bool GoMap(int mapGo)
	{
		return false;
	}

	public static bool a(int paramInt1, int paramInt2, int[] paramArrayOfInt)
	{
		return false;
	}

	public static bool FindMobnearPointXY(int cx, int cy)
	{
		return false;
	}

	public static int YDirtNeMob(int cx, int cy)
	{
		return 0;
	}

	public static bool W()
	{
		return false;
	}

	public static void Cool()
	{
	}

	public static bool isHD(int paramInt)
	{
		return false;
	}

	public static void NM(int paramInt)
	{
	}
}
