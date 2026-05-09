public class LoginScr : mScreen, IActionListener
{
	public TField tfUser;

	public TField tfPass;

	public TField tfRegPass;

	public TField tfEmail;

	public static LoginScr gI;

	private int focus;

	private int wC;

	private int yL;

	private int defYL;

	public bool isCheck;

	public bool isRes;

	private Command cmdLogin;

	private Command cmdCheck;

	private Command cmdFogetPass;

	private Command cmdRes;

	private Command cmdChangePass;

	private Command cmdMenu;

	public string listFAQ;

	public string titleFAQ;

	public string subtitleFAQ;

	private string numSupport;

	private string strUser;

	private string strPass;

	public static int indexLocal;

	public static Image imgTitle;

	public static bool isAutoLogin;

	public static bool isPlayMusic;

	private int yt;

	private int yy;

	private string passRe;

	public bool isFAQ;

	private string[] currentTip;

	private int tipid;

	private int v;

	private int g;

	public string textkb;

	private int ylogo;

	private int dir;

	public static bool isLoggingIn;

	private string strNick;

	private string oldpass;

	private string newpass;

	public static LoginScr mgI()
	{
		return null;
	}

	protected void saveLastServer(string serverInfo)
	{
	}

	public override void switchToMe()
	{
	}

	public void switchToMe(bool isRes)
	{
	}

	public void updateTfWhenOpenKb()
	{
	}

	private void loadPass()
	{
	}

	public void savePass()
	{
	}

	private void doAskForGPRS()
	{
	}

	protected void doSetGPRS(bool isGPRS)
	{
	}

	protected void doMenu()
	{
	}

	protected void doRegister()
	{
	}

	protected void doRegister(string user)
	{
	}

	protected void doGetForgetPass(string user)
	{
	}

	protected void doGetForgetPassByIMEI(string user, string newpass)
	{
	}

	public void doViewFAQ()
	{
	}

	protected void doLogin()
	{
	}

	public void savePass(string user, string pass)
	{
	}

	public override void update()
	{
	}

	public void updateLogo()
	{
	}

	public override void keyPress(int keyCode)
	{
	}

	public override void paint(mGraphics g)
	{
	}

	public override void updateKey()
	{
	}

	public void resetLogo()
	{
	}

	public void perform(int idAction, object p)
	{
	}

	private void doResetToSelectLanguage()
	{
	}

	private void domenuConfig()
	{
	}

	private void doChangeScreen()
	{
	}

	private void AskChangeScreen()
	{
	}

	private void actRegisterLeft()
	{
	}

	private void actRegister()
	{
	}
}
