using UnityEngine;

public class Image
{
	private const int INTERVAL = 5;

	private const int MAXTIME = 500;

	public Texture2D texture;

	public static Image imgTemp;

	public static string filenametemp;

	public static byte[] datatemp;

	public static Image imgSrcTemp;

	public static int xtemp;

	public static int ytemp;

	public static int wtemp;

	public static int htemp;

	public static int transformtemp;

	public int w;

	public int h;

	public static int status;

	public static Image createEmptyImage()
	{
		return null;
	}

	public static Image createImage(string filename)
	{
		return null;
	}

	public static Image createImage(byte[] imageData)
	{
		return null;
	}

	public static Image createImage(Image src, int x, int y, int w, int h, int transform)
	{
		return null;
	}

	public static Image createImage(int w, int h)
	{
		return null;
	}

	public static Image createImage(sbyte[] imageData, int offset, int lenght)
	{
		return null;
	}

	public static byte convertSbyteToByte(sbyte var)
	{
		return 0;
	}

	public static byte[] convertArrSbyteToArrByte(sbyte[] var)
	{
		return null;
	}

	public static Image createRGBImage(int[] rbg, int w, int h, bool bl)
	{
		return null;
	}

	public static Color setColorFromRBG(int rgb)
	{
		return default(Color);
	}

	public static void update()
	{
	}

	private static Image _createEmptyImage()
	{
		return null;
	}

	private static Image _createImage(string filename)
	{
		return null;
	}

	private static Image _createImage(byte[] imageData)
	{
		return null;
	}

	private static Image _createImage(Image src, int x, int y, int w, int h, int transform)
	{
		return null;
	}

	private static Image _createImage(int w, int h)
	{
		return null;
	}

	private static Image __createImage(string filename)
	{
		return null;
	}

	private static Image __createImage(byte[] imageData)
	{
		return null;
	}

	private static Image __createImage(Image src, int x, int y, int w, int h, int transform)
	{
		return null;
	}

	private static Image __createEmptyImage()
	{
		return null;
	}

	public static Image __createImage(int w, int h)
	{
		return null;
	}

	public static int getImageWidth(Image image)
	{
		return 0;
	}

	public static int getImageHeight(Image image)
	{
		return 0;
	}

	public int getWidth()
	{
		return 0;
	}

	public int getHeight()
	{
		return 0;
	}

	private static void setTextureQuality(Image img)
	{
	}

	private static void setTextureQuality(Texture2D texture)
	{
	}
}
