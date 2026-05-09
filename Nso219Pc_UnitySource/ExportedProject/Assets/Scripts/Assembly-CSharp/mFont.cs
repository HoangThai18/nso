using System.Collections;
using UnityEngine;

public class mFont
{
	public static int LEFT;

	public static int RIGHT;

	public static int CENTER;

	public static int RED;

	public static int YELLOW;

	public static int GREEN;

	public static int FATAL;

	public static int MISS;

	public static int ORANGE;

	public static int ADDMONEY;

	public static int MISS_ME;

	public static int FATAL_ME;

	private int space;

	private Image imgFont;

	private string strFont;

	private int[][] fImages;

	public static mFont gI;

	public static mFont tahoma_7b_red;

	public static mFont tahoma_7b_blue;

	public static mFont tahoma_7b_purple;

	public static mFont tahoma_7b_yellow;

	public static mFont tahoma_7b_green;

	public static mFont tahoma_7b_white;

	public static mFont tahoma_7;

	public static mFont tahoma_7_blue1;

	public static mFont tahoma_7_white;

	public static mFont tahoma_7_yellow;

	public static mFont tahoma_7_grey;

	public static mFont tahoma_7_red;

	public static mFont tahoma_7_blue;

	public static mFont tahoma_7_green;

	public static mFont tahoma_8b;

	public static mFont number_yellow;

	public static mFont number_red;

	public static mFont number_green;

	public static mFont number_white;

	public static mFont number_orange;

	public static mFont numberb_yellow;

	public static mFont numberb_red;

	public static mFont numberb_green;

	public static mFont numberb_white;

	public static mFont numberb_orange;

	public static mFont tahoma_7_white_b;

	public static mFont number_fly_txt;

	public static mFont bigNumber_red;

	public static mFont bigNumber_While;

	public static mFont bigNumber_yellow;

	public static mFont bigNumber_green;

	public static mFont bigNumber_orange;

	public static mFont bigNumber_blue;

	public Font myFont;

	private int height;

	private int wO;

	public Color color1;

	public Color color2;

	public sbyte id;

	public int fstyle;

	public string st1;

	public string st2;

	public mFont(sbyte id)
	{
	}

	public static void init()
	{
	}

	public Color setColor(int rgb)
	{
		return default(Color);
	}

	public void setTypePaint(mGraphics g, string st, int x, int y, int align, sbyte idFont)
	{
	}

	public Color setColorFont(sbyte id)
	{
		return default(Color);
	}

	public void drawString(mGraphics g, string st, int x, int y, int align)
	{
	}

	public void drawString(mGraphics g, string st, int x, int y, int align, mFont font)
	{
	}

	public MyVector splitFontVector(string src, int lineWidth)
	{
		return null;
	}

	public string splitFirst(string str)
	{
		return null;
	}

	public string[] splitStrInLine(string src, int lineWidth)
	{
		return null;
	}

	public ArrayList splitStrInLineA(string src, int lineWidth)
	{
		return null;
	}

	public string[] splitFontArray(string src, int lineWidth)
	{
		return null;
	}

	public bool compare(string strSource, string str)
	{
		return false;
	}

	public int getWidth(string s)
	{
		return 0;
	}

	public int getWidthExactOf(string s)
	{
		return 0;
	}

	public int getWidthNotExactOf(string s)
	{
		return 0;
	}

	public int getHeight()
	{
		return 0;
	}

	public void _drawString(mGraphics g, string st, int x0, int y0, int align)
	{
	}

	public static string[] splitStringSv(string _text, string _searchStr)
	{
		return null;
	}

	public void reloadImage()
	{
	}

	public void freeImage()
	{
	}
}
