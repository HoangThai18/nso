using UnityEngine;

public class TField : IActionListener
{
	public bool isFocus;

	public int x;

	public int y;

	public int width;

	public int height;

	public bool lockArrow;

	public bool justReturnFromTextBox;

	public bool paintFocus;

	public const sbyte KEY_LEFT = 14;

	public const sbyte KEY_RIGHT = 15;

	public const sbyte KEY_CLEAR = 19;

	public static int typeXpeed;

	private static readonly int[] MAX_TIME_TO_CONFIRM_KEY;

	private static int CARET_HEIGHT;

	private static readonly int CARET_WIDTH;

	private static readonly int CARET_SHOWING_TIME;

	private static readonly int TEXT_GAP_X;

	private static readonly int MAX_SHOW_CARET_COUNER;

	public static readonly int INPUT_TYPE_ANY;

	public static readonly int INPUT_TYPE_NUMERIC;

	public static readonly int INPUT_TYPE_PASSWORD;

	public static readonly int INPUT_ALPHA_NUMBER_ONLY;

	private static string[] print;

	private static string[] printA;

	private static string[] printBB;

	private string text;

	private string passwordText;

	private string paintedText;

	private int caretPos;

	private int counter;

	private int maxTextLenght;

	private int offsetX;

	private static int lastKey;

	private int keyInActiveState;

	private int indexOfActiveChar;

	private int showCaretCounter;

	private int inputType;

	public static bool isQwerty;

	public static int typingModeAreaWidth;

	public static int mode;

	public static long timeChangeMode;

	public static readonly string[] modeNotify;

	public static readonly int NOKIA;

	public static readonly int MOTO;

	public static readonly int ORTHER;

	public static readonly int BB;

	public static int changeModeKey;

	public static readonly sbyte abc;

	public static readonly sbyte Abc;

	public static readonly sbyte ABC;

	public static readonly sbyte number123;

	public static TField currentTField;

	public bool isTfield;

	public string name;

	public string title;

	public string title_Null;

	public Command cmdClear;

	public Command cmdDoneAction;

	private mScreen parentScr;

	private int timeDelayKyCode;

	private int holdCount;

	public static int changeDau;

	private int indexDau;

	private int indexTemplate;

	private int indexCong;

	private long timeDau;

	private static string printDau;

	public bool showSubTextField;

	public static UnityEngine.TouchScreenKeyboard kb;

	public static int[][] BBKEY;

	public TField(mScreen parentScr)
	{
	}

	public TField()
	{
	}

	public TField(int x, int y, int w, int h)
	{
	}

	public TField(string text, int maxLen, int inputType)
	{
	}

	public static bool setNormal(char ch)
	{
		return false;
	}

	public static void setVendorTypeMode(int mode)
	{
	}

	public void init()
	{
	}

	public void clearKeyWhenPutText(int keyCode)
	{
	}

	public void clear()
	{
	}

	public void clearAll()
	{
	}

	public void setOffset()
	{
	}

	private void keyPressedAny(int keyCode)
	{
	}

	private void keyPressedAscii(int keyCode)
	{
	}

	public static void setMode()
	{
	}

	private void setDau()
	{
	}

	public bool keyPressed(int keyCode)
	{
		return false;
	}

	public void setOffset(int index)
	{
	}

	public void paint(mGraphics g)
	{
	}

	public void paint_NonSetClip(mGraphics g)
	{
	}

	private bool isFocused()
	{
		return false;
	}

	public string subString(string str, int index, int indexTo)
	{
		return null;
	}

	private void setPasswordTest()
	{
	}

	public void update()
	{
	}

	public void setTextBox()
	{
	}

	public void setTextBox(int yCam)
	{
	}

	public void setFocus(bool isFocus)
	{
	}

	public void setFocusWithKb(bool isFocus)
	{
	}

	public string getText()
	{
		return null;
	}

	public void setText(string text)
	{
	}

	public void insertText(string text)
	{
	}

	public int getMaxTextLenght()
	{
		return 0;
	}

	public void setMaxTextLenght(int maxTextLenght)
	{
	}

	public int getIputType()
	{
		return 0;
	}

	public void setIputType(int iputType)
	{
	}

	public void perform(int idAction, object p)
	{
	}
}
