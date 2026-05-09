using System.Collections;
using UnityEngine;

public class mGraphics
{
	public static int HCENTER;

	public static int VCENTER;

	public static int LEFT;

	public static int RIGHT;

	public static int TOP;

	public static int BOTTOM;

	private float r;

	private float g;

	private float b;

	private float a;

	public int clipX;

	public int clipY;

	public int clipW;

	public int clipH;

	private bool isClip;

	private bool isTranslate;

	private int translateX;

	private int translateY;

	public static int zoomLevel;

	public const int BASELINE = 64;

	public const int SOLID = 0;

	public const int DOTTED = 1;

	public const int TRANS_MIRROR = 2;

	public const int TRANS_MIRROR_ROT180 = 1;

	public const int TRANS_MIRROR_ROT270 = 4;

	public const int TRANS_MIRROR_ROT90 = 7;

	public const int TRANS_NONE = 0;

	public const int TRANS_ROT180 = 3;

	public const int TRANS_ROT270 = 6;

	public const int TRANS_ROT90 = 5;

	public static Hashtable cachedTextures;

	private int clipTX;

	private int clipTY;

	private int currentBGColor;

	private Vector2 pos;

	private Rect rect;

	private Matrix4x4 matrixBackup;

	private Vector2 pivot;

	public Vector2 size;

	public Vector2 relativePosition;

	private void cache(string key, Texture value)
	{
	}

	public void translate(int tx, int ty)
	{
	}

	public int getTranslateX()
	{
		return 0;
	}

	public int getTranslateY()
	{
		return 0;
	}

	public void setClip(int x, int y, int w, int h)
	{
	}

	public void drawLine(int x1, int y1, int x2, int y2)
	{
	}

	public Color setColorMiniMap(int rgb)
	{
		return default(Color);
	}

	public float[] getRGB(Color cl)
	{
		return null;
	}

	public void drawRect(int x, int y, int w, int h)
	{
	}

	public void fillRect(int x, int y, int w, int h)
	{
	}

	public void setColor(int rgb)
	{
	}

	public void setColor(Color color)
	{
	}

	public void setBgColor(int rgb)
	{
	}

	public void drawString(string s, int x, int y, GUIStyle style)
	{
	}

	public void setColor(int rgb, float alpha)
	{
	}

	public void drawString(string s, int x, int y, GUIStyle style, int w)
	{
	}

	private void UpdatePos(int anchor)
	{
	}

	public void drawRegion(Image arg0, int x0, int y0, int w0, int h0, int arg5, int x, int y, int arg8)
	{
	}

	public void _drawRegion(Image image, float x0, float y0, int w, int h, int transform, int x, int y, int anchor)
	{
	}

	public void drawImage(Image image, int x, int y, int anchor)
	{
	}

	public void drawImage(Image image, int x, int y)
	{
	}

	public void drawRoundRect(int x, int y, int w, int h, int arcWidth, int arcHeight)
	{
	}

	public void fillRoundRect(int x, int y, int width, int height, int arcWidth, int arcHeight)
	{
	}

	public void reset()
	{
	}

	public Rect intersectRect(Rect r1, Rect r2)
	{
		return default(Rect);
	}

	public void drawImageScale(Image image, int x, int y, int w, int h, int tranform)
	{
	}

	public void drawImageSimple(Image image, int x, int y)
	{
	}

	public static int getImageWidth(Image image)
	{
		return 0;
	}

	public static int getImageHeight(Image image)
	{
		return 0;
	}
}
