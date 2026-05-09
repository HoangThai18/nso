public class GameScr : mScreen, IChatable, IActionListener
{
	public static GameScr instance;

	public static int gW;

	public static bool HutVatPham;

	public static bool HoiSinhLuong;

	public static bool CheDoDem;

	public static bool GiuLV;

	public static bool isTudanh;

	public static bool nhanvat;

	public static int gH;

	public static bool isLockKhu;

	public static int gW2;

	public static object objKhu;

	public static int gssw;

	public static long TimeAk;

	public static int gssh;

	public static int gH34;

	public static int gW3;

	public static int gH3;

	public static int gH23;

	public static int gW23;

	public static int gH2;

	public static int csPadMaxH;

	public static int cmdBarH;

	public static int gW34;

	public static int gW6;

	public static int gH6;

	public static int cmx;

	public static int cmy;

	public static int cmdx;

	public static int cmdy;

	public static int cmvx;

	public static int cmvy;

	public static int cmtoX;

	public static int cmtoY;

	public static int cmxLim;

	public static int cmyLim;

	public static int gssx;

	public static int gssy;

	public static int gssxe;

	public static int gssye;

	public Command cmdback;

	public Command cmdBag;

	public Command cmdSkill;

	public Command cmdTiemnang;

	public Command cmdtrangbi;

	public Command cmdInfo;

	public Command cmdFocus;

	public Command cmdFire;

	public Command cmdBijuu;

	public Command cmdTrangbi2;

	public static int d;

	public static int mpPotion;

	public static int hpPotion;

	public static SkillPaint[] sks;

	public static Arrowpaint[] arrs;

	public static Part[] parts;

	public static EffectCharPaint[] efs;

	public static CharCountDown charcountdonw;

	private int moveUp;

	private int moveDow;

	private int idTypeTask;

	private bool isstarOpen;

	private bool isChangeSkill;

	private bool isShortcut;

	public static MyVector vMobSoul;

	public static MyVector vClan;

	public static MyVector vParty;

	public static MyVector vPtMap;

	public static MyVector vFriend;

	public static MyVector vList;

	public static MyVector vFriendWait;

	public static MyVector vEnemies;

	public static MyVector vCharInMap;

	public static MyVector vItemMap;

	public static MyVector vMobAttack;

	public static MyVector vSet;

	public static MyVector vMob;

	public static MyVector vNpc;

	public static MyVector vBuNhin;

	public static MyVector vLanterns;

	public static NClass[] nClasss;

	public static int indexSize;

	public static int indexTitle;

	public static int indexSelect;

	public static int indexRow;

	public static int indexRowMax;

	public static int indexMenu;

	public static int indexCard;

	public Item itemFocus;

	public static ItemOptionTemplate[] iOptionTemplates;

	public static SkillOptionTemplate[] sOptionTemplates;

	private static Scroll scrInfo;

	public static Scroll scrMain;

	private static GamePad gamePad;

	public static Item[] arrItemNonNam;

	public static Item[] arrItemNonNu;

	public static Item[] arrItemAoNam;

	public static Item[] arrItemAoNu;

	public static Item[] arrItemGangTayNam;

	public static Item[] arrItemGangTayNu;

	public static Item[] arrItemQuanNam;

	public static Item[] arrItemQuanNu;

	public static Item[] arrItemGiayNam;

	public static Item[] arrItemGiayNu;

	public static Item[] arrItemLien;

	public static Item[] arrItemNhan;

	public static Item[] arrItemNgocBoi;

	public static Item[] arrItemPhu;

	public static Item[] arrItemWeapon;

	public static Item[] arrItemStack;

	public static Item[] arrItemStackLock;

	public static Item[] arrItemGrocery;

	public static Item[] arrItemGroceryLock;

	public static Item[] arrItemStore;

	public static Item[] arrItemElites;

	public static Item[] arrItemClanShop;

	public static Item[] arrItemBook;

	public static Item[] arrItemFashion;

	public static Item[] arrItemUpPeal;

	public static Item[] arrItemUpGrade;

	public static Item[] arrItemSplit;

	public static Item[] arrItemTradeMe;

	public static Item[] arrItemTradeOrder;

	public static Item[] arrItemConvert;

	public static ItemStands[] arrItemStands;

	public static Item itemUpGrade;

	public static Item itemSplit;

	public static Item itemSell;

	public static short[] arrItemSprin;

	public int numSprinLeft;

	public static MyVector vItemUpGrade;

	public static bool isTypeXu;

	public static bool isViewNext;

	public static bool isViewClanMemOnline;

	public static bool isSortClanByPointWeek;

	public static bool isViewClanInvite;

	public static bool isChop;

	public static bool isMessageMenu;

	public static string titleInputText;

	public static bool isPaintRankedList;

	public static bool isPaintAuctionSale;

	public static bool isPaintAlert;

	public static bool isPaintTask;

	public static bool isPaintTeam;

	public static bool isPaintFindTeam;

	public static bool isPaintFriend;

	public static bool isPaintList;

	public static bool isPaintEnemies;

	public static bool isPaintItemInfo;

	public static bool isPaintSelectSkill;

	public static bool isPaintInfoMe;

	public static bool isPaintStore;

	public static bool isPaintEliteShop;

	public static bool isPaintNonNam;

	public static bool isPaintNonNu;

	public static bool isPaintAoNam;

	public static bool isPaintAoNu;

	public static bool isPaintGangTayNam;

	public static bool isPaintGangTayNu;

	public static bool isPaintQuanNam;

	public static bool isPaintQuanNu;

	public static bool isPaintGiayNam;

	public static bool isPaintGiayNu;

	public static bool isPaintLien;

	public static bool isPaintNhan;

	public static bool isPaintNgocBoi;

	public static bool isPaintPhu;

	public static bool isPaintWeapon;

	public static bool isPaintStack;

	public static bool isPaintStackLock;

	public static bool isPaintGrocery;

	public static bool isPaintGroceryLock;

	public static bool isPaintUpGrade;

	public static bool isPaintConvert;

	public static bool isPaintUpGradeGold;

	public static bool isPaintUpPearl;

	public static bool isPaintBox;

	public static bool isPaintSplit;

	public static bool isPaintCharInMap;

	public static bool isPaintTrade;

	public static bool isPaintZone;

	public static bool isPaintAuto;

	public static bool isPaintMessage;

	public static bool isPaintClan;

	public static bool isRequestMember;

	public static bool isPaintLuckySpin;

	public static bool isPaintAuctionBuy;

	public static bool isPaintLuyenThach;

	public static bool isPaintTinhluyen;

	public static bool isPaintDichChuyen;

	public static bool isPaintLuyenNgoc;

	public static bool isPaintKhamNgoc;

	public static bool isPaintGotNgoc;

	public static bool isPaintThaoNgoc;

	public static bool isPaintLucky_Draw;

	public static bool isPaintGiaoDo;

	public static bool isShopOnline;

	public static Char currentCharViewInfo;

	public static long[] exps;

	public static int[] crystals;

	public static int[] upClothe;

	public static int[] upAdorn;

	public static int[] upWeapon;

	public static int[] coinUpCrystals;

	public static int[] coinUpClothes;

	public static int[] coinUpAdorns;

	public static int[] coinUpWeapons;

	public static int[] maxPercents;

	public static int[] goldUps;

	public static int[] coinGotngoc;

	public int zoneCol;

	public int[] zones;

	public int[] pts;

	public int typeTrade;

	public int typeTradeOrder;

	public int coinTrade;

	public int coinTradeOrder;

	public int timeTrade;

	public int typeSortPrice;

	public int typeSortLevel;

	public int typeSortName;

	public int indexItemUse;

	public int cLastFocusID;

	public int cPreFocusID;

	public bool isLockKey;

	public static sbyte[][] tasks;

	public static sbyte[][] mapTasks;

	public MyVector texts;

	public string textsTitle;

	public TField tfText;

	public static sbyte vcData;

	public static sbyte vcMap;

	public static sbyte vcSkill;

	public static sbyte vcItem;

	public static sbyte vsData;

	public static sbyte vsMap;

	public static sbyte vsSkill;

	public static sbyte vsItem;

	public static Image imgTopBar;

	public static Image imgArrow;

	public static Image imgArrow2;

	public static Image imgChat;

	public static Image imgMenu;

	public static Image imgFocus;

	public static Image imgButton;

	public static Image imgButton2;

	public static Image imgHpp;

	public static Image imgMpp;

	public static Image imgRight;

	public static Image imgRight2;

	public static Image imgSkill;

	public static Image imgMapBorder;

	public static Image imgLbtn;

	public static Image imgLbtnFocus;

	public static Image imgSelect;

	public static Image imgAnalog1;

	public static Image imgAnalog2;

	public static Image imgMenu1;

	public static Image imgMenu2;

	public static Image imgTf;

	public static Image imgMatcho;

	public static Image imgFiremoto;

	public string tradeName;

	public string tradeItemName;

	public int timeLengthMap;

	public int timeStartMap;

	public static sbyte typeViewInfo;

	public static sbyte typeActive;

	private int[] xM;

	private int[] yM;

	public long timePoint;

	private int[] xMounts;

	private int[] yMounts;

	public string[] YenCards;

	public int yenTemp;

	public int typeba;

	public string[] yenValue;

	public static MyVector vItemTreeFront;

	public static MyVector vItemTreeBehind;

	public static MyVector vItemTreeBetwen;

	private static GamePad tgamePad;

	public static bool isTouchKey;

	public int wColoerMp;

	public int hColorMp;

	public static Image imgEggMonters;

	public static Image imgEffMob;

	public static Image imgEffMob1;

	public static Image imgEffMob2;

	public static Image imgEffMob3;

	public static Image imgsmokeFollow;

	public static Command cmd240;

	public static Command cmd360;

	public static Command cmdallmap;

	public static bool isUseitemAuto;

	public static bool isAllmap;

	private static Skill[] keySkill;

	private static Skill[] onScreenSkill;

	public Command menu;

	private Command cmdPotentialAdd;

	private Command cmdSkillUp;

	private Command cmdAddFriend;

	private Command cmdBijuuAddPoint;

	private Command cmdBijuuSkillUp;

	public static int shaking;

	public static int count;

	private static int deltaY;

	private int saveAuto;

	private long lastMove;

	private long lastFire;

	public static int auto;

	public bool lockAutoMove;

	private int nSkill;

	private int selectedIndexSkill;

	private long longPress;

	public static bool isManualFocus;

	private long lastSendUpdatePostion;

	public int runArrow;

	private static int yTouchBar;

	private static int xL;

	private static int yL;

	private static int xC;

	private static int yC;

	private static int xR;

	private static int yR;

	private static int xF;

	private static int yF;

	private static int xU;

	private static int yU;

	private static int xHP;

	private static int yHP;

	private static int xMP;

	private static int yMP;

	private static int xTG;

	private static int yTG;

	private static int[] xS;

	private static int[] yS;

	private static int xSkill;

	private static int ySkill;

	private static int padSkill;

	public static string[] flyTextString;

	public static int[] flyTextX;

	public static int[] flyTextY;

	public static int[] flyTextDx;

	public static int[] flyTextDy;

	public static int[] flyTextState;

	public static int[] flyTextColor;

	public static int[] splashX;

	public static int[] splashY;

	public static int[] splashState;

	public static int[] splashF;

	public static int[] splashDir;

	public static Image[] imgSplash;

	public static int cmdBarX;

	public static int cmdBarY;

	public static int cmdBarW;

	public static int hpBarX;

	public static int hpBarY;

	public static int hpBarW;

	public static int mpBarW;

	public static int expBarW;

	public static int lvPosX;

	public static int moneyPosX;

	public static int hpBarH;

	public static int girlHPBarY;

	public static int popupY;

	public static int popupX;

	public static int isborderIndex;

	public static int isselectedRow;

	private static Image imgNolearn;

	public static int indextabTrangbi;

	private int fhorsetrangbi;

	private int indexMember;

	private string[] arrClanInfo;

	private string[] arrClanDongGop;

	public int cmxp;

	public int cmvxp;

	public int cmdxp;

	public int cmxLimp;

	public int cmyLimp;

	public int cmyp;

	public int cmvyp;

	public int cmdyp;

	private int indexTiemNang;

	protected Command cmdGiaoDoMoveOut;

	private Command cmdTradeLock;

	private Command cmdTradeAccept;

	protected Command cmdKhamNgocMoveOut_Ngoc;

	protected Command cmdKhamNgocMoveOut_Item;

	protected Command cmdKhamNgocMoveOut_Stone;

	protected Command cmdUpgradeMoveOut;

	protected Command cmdConvertMoveOut;

	protected Command cmdSplitMoveOut;

	private Command cmdTradeSendMoney;

	private Command cmdTradeMoveOut;

	private Command cmdTradeViewItemInfo;

	private Command cmdTradeSelectItem;

	private Command cmdTradeSelectInBag;

	private Command cmdTradeSelectInList;

	public Command cmdCloseAll;

	private Command cmdEliteShopBuy;

	private Command cmdEliteShopView;

	private Command cmdStoreBuy;

	private Command cmdStoreView;

	private Command cmdStoreLockBuy;

	private Command cmdStoreLockView;

	private Command cmdClanStoreBuy;

	private Command cmdClanStoreView;

	private Command cmdStoreFashionBuy;

	private Command cmdStoreFashionView;

	private Command cmdNonNamBuy;

	private Command cmdNonNamView;

	private Command cmdNonNuBuy;

	private Command cmdNonNuView;

	private Command cmdAoNamBuy;

	private Command cmdAoNamView;

	private Command cmdAoNuBuy;

	private Command cmdAoNuView;

	private Command cmdGangTayNamBuy;

	private Command cmdGangTayNamView;

	private Command cmdGangTayNuBuy;

	private Command cmdGangTayNuView;

	private static int pa;

	public static bool trans;

	private string alertURL;

	private string fnick;

	public static int xstart;

	public static int ystart;

	public static int popupW;

	public static int popupH;

	public static int cmySK;

	public static int cmtoYSK;

	public static int cmdySK;

	public static int cmvySK;

	public static int cmyLimSK;

	public static int columns;

	public static int rows;

	private int totalRowInfo;

	private int ypaintKill;

	private int ylimUp;

	private int ylimDow;

	private int yPaint;

	private int[] color;

	private int[][] colorBorder;

	private int[] size;

	public static string Name_store;

	public static MyVector vecShop;

	public static int indexEff;

	public static EffectCharPaint effUpok;

	private int yhelp;

	public bool isPaintInfoHelpNotIphone;

	public static int inforX;

	public static int inforY;

	public static int inforW;

	public static int inforH;

	public Command cmdDead;

	protected Command cmdBagUseItem;

	protected Command cmdBagSortItem;

	private Command cmdItemInfoClose;

	protected Command cmdBagThrowItem;

	protected Command cmdBagSplitItem;

	private Command cmdBagViewItemInfo;

	private Command cmdBagSelectItem;

	public static string svTitle;

	public static string svAction;

	public static int INFO;

	public static int STORE;

	public static int ZONE;

	public static int UPGRADE;

	private int Hitem;

	private int maxSizeRow;

	private int isTranKyNang;

	private bool isTran;

	private int cmY_Old;

	private int cmX_Old;

	private int step;

	private Input2Dlg ipError;

	private string strErrCard;

	private long timeLastBuff;

	public static long lastAutoMove;

	public static int index;

	public static int[] fardistandsX;

	public static int[] fardistandsY;

	public static bool isItemNearMe;

	public static int pointCenterX;

	public static int pointCenterY;

	public static int rangeSearch;

	public short timeLucky_Draw;

	public short percentWin1Lucky_Draw;

	public short numPlayerLucky_Draw;

	public string timeC;

	public string totalMoneyLucky_Draw;

	public string percentWin2Lucky_Draw;

	public string winnerInfoLucky_Draw;

	public string myMoneyLucky_Draw;

	public long timeStart;

	public bool isRefresh;

	public static sbyte typeLucky_Draw;

	private mFont fnt;

	private sbyte countCaptcha;

	private sbyte[] arrowCaptcha;

	public sbyte indexThanThu;

	public MyVector clan_thanthu;

	private int xThanThu;

	private int yThanThu;

	private int wThanThu;

	private int hThanThu;

	private int xExpThanThu;

	private int yExpThanThu;

	private int wExpThanThu;

	private int hExpThanThu;

	private int xSelectThanThu;

	private int ySelectThanThu;

	private int wSelectThanThu;

	private int xRecThanThu;

	private int yRecThanThu;

	private int wRecThanThu;

	private int hRecThanThu;

	private int countSendRequests;

	private string strTime;

	public bool hideInterface;

	private int[][] arrNgocKhamEXP;

	private const int CMD_BIJUU = 500;

	private const sbyte INDEXMENU_BIJUU = 6;

	private const sbyte INDEXMENU_BIJUU_NOPOINT = 0;

	private const sbyte INDEXMENU_BIJUU_POINT = 1;

	private const sbyte INDEXMENU_BIJUU_SKILL = 2;

	private static int indexBijuuMenu;

	private static long thoigian;

	static GameScr()
	{
	}

	public static void load_GameScr()
	{
	}

	public static long getMaxExp(int level)
	{
		return 0L;
	}

	public static void resetAllvector()
	{
	}

	public void loadSkillShortcut()
	{
	}

	public void loadSkillShortcutNhanban()
	{
	}

	public static void LockZone(int milisSeconds = 2000)
	{
	}

	public void onOSkill(sbyte[] oSkillID)
	{
	}

	public void onKSkill(sbyte[] kSkillID)
	{
	}

	public void onCSkill(sbyte[] cSkillID)
	{
	}

	private void loadDefaultOnScreenSkill()
	{
	}

	private void loadDefaultKeySkill()
	{
	}

	protected void doSetOnScreenSkill(SkillTemplate skillTemplate)
	{
	}

	private Member curMemberSelected()
	{
		return null;
	}

	protected void doSetKeySkill(SkillTemplate skillTemplate)
	{
	}

	protected void doMenusynthesis()
	{
	}

	protected void saveOnScreenSkillToRMS()
	{
	}

	protected void saveKeySkillToRMS()
	{
	}

	protected void saveRMSCurrentSkill(sbyte id)
	{
	}

	public void addSkillShortcut(Skill skill)
	{
	}

	public void createConfirm(string[] menu, Npc npc)
	{
	}

	public void createMenu(string[] menu, Npc npc)
	{
	}

	public void doBag()
	{
	}

	public void doskill()
	{
	}

	public void doTiemnangMe()
	{
	}

	public void doInfo()
	{
	}

	public void doTrangbi()
	{
	}

	public void doThucuoi()
	{
	}

	public void doBiJuu()
	{
	}

	public void doBiJuu_Point()
	{
	}

	public void doBiJuu_Skill()
	{
	}

	public void readPart()
	{
	}

	public void readEfect()
	{
	}

	public void readArrow()
	{
	}

	public void readSkill()
	{
	}

	public static long[] getLevelExp(long exp)
	{
		return null;
	}

	public static void setLevel_Exp(long exp, bool value)
	{
	}

	public static GameScr gI()
	{
		return null;
	}

	public static void clearGameScr()
	{
	}

	public void loadGameScr()
	{
	}

	private void initCommand()
	{
	}

	protected void doCloseItemInfo()
	{
	}

	public void doUpPotential()
	{
	}

	public void doUpSkill()
	{
	}

	public void doAddFriend()
	{
	}

	public void doMiniMenuInforMe()
	{
	}

	protected void doMenuInforMe()
	{
	}

	protected void actMenu()
	{
	}

	public void doShowTaskUI()
	{
	}

	public void doShowFindTeamUI()
	{
	}

	public void doShowCharInMap()
	{
	}

	public void doShowTeamUI()
	{
	}

	public void doShowRankedListUI()
	{
	}

	public void doShowListUI()
	{
	}

	public void doShowFriendUI()
	{
	}

	public void doShowEnemiesUI()
	{
	}

	public void refreshFindTeam()
	{
	}

	public void refreshTeam()
	{
	}

	public override void switchToMe()
	{
	}

	protected void doShowMap()
	{
	}

	public void openUIZone(Message message)
	{
	}

	public void openUITrade()
	{
	}

	public static void loadCamera(bool fullScreen)
	{
	}

	private static void updateCamera()
	{
	}

	public bool testAct()
	{
		return false;
	}

	public bool isAttack()
	{
		return false;
	}

	public bool checkExistFriend(string strName)
	{
		return false;
	}

	private bool checkSkillValid()
	{
		return false;
	}

	private bool checkSkillValid2()
	{
		return false;
	}

	public void resetButton()
	{
	}

	public override void keyPress(int keyCode)
	{
	}

	private void doFocusbyTouch()
	{
	}

	private void showCharList()
	{
	}

	private void checkAuto()
	{
	}

	private void resetAuto()
	{
	}

	public override void updateKey()
	{
	}

	public void resetKeyNotRelease()
	{
	}

	public void doUseHP()
	{
	}

	public void doUseMP()
	{
	}

	private bool isMobSameParty()
	{
		return false;
	}

	private void doFire(bool isFireByShortCut)
	{
	}

	public bool isBagFull()
	{
		return false;
	}

	private void doChangeSkill()
	{
	}

	public void doUseSkill(Skill skill, bool isShortcut, bool isSelectSkill)
	{
	}

	public void sortList(int type)
	{
	}

	public void sortClan()
	{
	}

	public void sortSkill()
	{
	}

	private void doViewMessagebyTouch()
	{
	}

	private int messageType()
	{
		return 0;
	}

	private void updateKeyTouchControl()
	{
	}

	private void autoFocus()
	{
	}

	public void setCharJumpAtt()
	{
	}

	public void setCharJump(int cvx)
	{
	}

	public void updateOpen()
	{
	}

	public override void update()
	{
	}

	public override void paint(mGraphics g)
	{
	}

	private void paintUIAuto(mGraphics g)
	{
	}

	private void paintCheckBox(mGraphics g, string title, bool isCheck, string value, int x, int y)
	{
	}

	public bool isOpeningUI()
	{
		return false;
	}

	private void paintList(mGraphics g)
	{
	}

	private void paintCharInMap(mGraphics g)
	{
	}

	private void paintFoodEffect(mGraphics g)
	{
	}

	private void paintWaypointArrow(mGraphics g)
	{
	}

	private void paintArrowPointToNPC(mGraphics g)
	{
	}

	public static void resetTranslate(mGraphics g)
	{
	}

	private void paintDebugInfo(mGraphics g)
	{
	}

	private void paintTouchControl(mGraphics g)
	{
	}

	public bool isPcLevelSmall()
	{
		return false;
	}

	private void paintInfoBar(mGraphics g)
	{
	}

	private void paintSelectedSkill(mGraphics g)
	{
	}

	public void paintOpen(mGraphics g)
	{
	}

	public static void startFlyText(string flyString, int x, int y, int dx, int dy, int color)
	{
	}

	public static void updateFlyText()
	{
	}

	public static void paintFlyText(mGraphics g)
	{
	}

	public static void startLanterns(int x, int y)
	{
	}

	public static void paintLanterns(mGraphics g)
	{
	}

	public static void updateLanterns()
	{
	}

	public static void loadSplash()
	{
	}

	public static bool startSplash(int x, int y, int dir)
	{
		return false;
	}

	public static void updateSplash()
	{
	}

	public static void paintSplash(mGraphics g)
	{
	}

	public void loadCmdBar()
	{
	}

	private void loadInforBar()
	{
	}

	public void paintTrangbi(mGraphics g)
	{
	}

	public void paintThongtin(mGraphics g)
	{
	}

	public void paintThuCuoi(mGraphics g)
	{
	}

	public void paintClanInfo(mGraphics g)
	{
	}

	private void paintNumCount(mGraphics g)
	{
	}

	public void updateKeyTask()
	{
	}

	public void updateKeyClanInfo()
	{
	}

	private void updateKeyClanInfoTouch()
	{
	}

	private void setClanComand()
	{
	}

	public void updateSS()
	{
	}

	public void updateKeyUIInforMe()
	{
	}

	private void updateKeyUIInforMeTouch()
	{
	}

	public void updateKeySelectZone()
	{
	}

	public void updateKeyAlert()
	{
	}

	public void updateKeyMessage()
	{
	}

	private void setCharFocusCommand()
	{
	}

	public void updateSelectList()
	{
	}

	private void setRankedListCommand()
	{
	}

	private void setDunListCommand()
	{
	}

	private void setEnemiesCommand()
	{
	}

	private void setFriendCommand()
	{
	}

	private void setPartyCommand()
	{
	}

	public bool isPaintPopup()
	{
		return false;
	}

	public bool isNotPaintTouchControl()
	{
		return false;
	}

	public bool isPaintUI()
	{
		return false;
	}

	public bool isOpenUI()
	{
		return false;
	}

	public static bool isSmallUI()
	{
		return false;
	}

	public void actionBuy(Item item)
	{
	}

	public void actionSale(Item item)
	{
	}

	public void actionCoinOut()
	{
	}

	public void actionCoinTrade()
	{
	}

	public void actionCoinIn()
	{
	}

	public void updateKeyBuyItemUI()
	{
	}

	private int getMaxIndexForCurrentStore()
	{
		return 0;
	}

	private void getCurrentStoreData()
	{
	}

	private void updateKeyBuyItemUITouch()
	{
	}

	private bool isCanLuyenThach()
	{
		return false;
	}

	private void updateKeyBuyItemUITitle()
	{
	}

	private void doTouchUpgrade()
	{
	}

	private void doUPPOINT()
	{
	}

	public void saleItem()
	{
	}

	public void updateCommandForUI()
	{
	}

	public static void setPopupSize(int w, int h)
	{
	}

	public void paintSkillInfo(mGraphics g, Skill skill)
	{
	}

	public void paintSkillOption(mGraphics g, Skill skill)
	{
	}

	public void paintKyNang(mGraphics g)
	{
	}

	public void paintHanhTrang(mGraphics g)
	{
	}

	public void paintBag(mGraphics g, string[] titles)
	{
	}

	private void paintBagItem(mGraphics g, Item[] items)
	{
	}

	private void paintSelectHighlight(int x, int y, mGraphics g)
	{
	}

	private void paintUpgradeEffect(int x, int y, int upgrade, mGraphics g)
	{
	}

	private int upgradeEffectY(int tick)
	{
		return 0;
	}

	private void paintItemFrame_shopOnline(mGraphics g, string titles, bool paintMoney)
	{
	}

	public void paintShopOnline(mGraphics g, Item[] items)
	{
	}

	private int upgradeEffectX(int tick)
	{
		return 0;
	}

	public void paintItemList(mGraphics g, string[] titles, Item[] items)
	{
	}

	private void paintItemFrame(mGraphics g, string[] titles, bool paintMoney)
	{
	}

	public void paintBox(mGraphics g, string[] titles)
	{
	}

	public void paintUpgrade(mGraphics g, string[] titles)
	{
	}

	private void paintItem(mGraphics g, Item item, int x, int y)
	{
	}

	public void paintStands(mGraphics g, string[] titles)
	{
	}

	public void paintConvert(mGraphics g, string[] titles)
	{
	}

	private void paintItem(mGraphics g, Item item, int x, int y, int dUpgrade, int dR)
	{
	}

	private void paintItemBackground(mGraphics g, Item item, int x, int y, int dR)
	{
	}

	public void paintSplit(mGraphics g, string[] titles)
	{
	}

	public void paintTrade(mGraphics g, string[] titles)
	{
	}

	public void paintInfoHelpCheNgoc(mGraphics g, string[] infoArr, int kc)
	{
	}

	public void paintInfoHelpCheNgoc1(mGraphics g, string[] infoArr, int kc)
	{
	}

	public void paintDetailHelpInfo(mGraphics g, mFont f, string str, int x, int y, int align, int inforW)
	{
	}

	public void paintUpPearl(mGraphics g, string[] titles)
	{
	}

	public void paintUIEliteShop(mGraphics g)
	{
	}

	public void paintUIStore(mGraphics g)
	{
	}

	public void paintUILuckySprin(mGraphics g)
	{
	}

	public void paintNonNam(mGraphics g)
	{
	}

	public void paintNonNu(mGraphics g)
	{
	}

	public void paintAoNam(mGraphics g)
	{
	}

	public void paintAoNu(mGraphics g)
	{
	}

	public void paintGangTayNam(mGraphics g)
	{
	}

	public void paintGangTayNu(mGraphics g)
	{
	}

	public void paintQuanNam(mGraphics g)
	{
	}

	public void paintQuanNu(mGraphics g)
	{
	}

	public void paintGiayNam(mGraphics g)
	{
	}

	public void paintGiayNu(mGraphics g)
	{
	}

	public void paintLien(mGraphics g)
	{
	}

	public void paintNhan(mGraphics g)
	{
	}

	public void paintNgocBoi(mGraphics g)
	{
	}

	public void paintPhu(mGraphics g)
	{
	}

	public void paintBinhkhi(mGraphics g)
	{
	}

	public void paintThuoc(mGraphics g)
	{
	}

	public void paintThuocKhoa(mGraphics g)
	{
	}

	public void paintTaphoa(mGraphics g)
	{
	}

	public void paintTaphoakhoa(mGraphics g)
	{
	}

	public void paintGianHang(mGraphics g)
	{
	}

	public void paintChuyenHoa(mGraphics g)
	{
	}

	public void paintCuonghoa(mGraphics g)
	{
	}

	public void paintTachHT(mGraphics g)
	{
	}

	public void paintLuyenThu(mGraphics g)
	{
	}

	public void paintLuyenAo(mGraphics g)
	{
	}

	public void paintItemTrade(mGraphics g)
	{
	}

	public void paintGhepngoc(mGraphics g)
	{
	}

	public void paintLuyenThach(mGraphics g)
	{
	}

	public void paintRuong(mGraphics g)
	{
	}

	public void paintTiemNang(mGraphics g)
	{
	}

	public static Item getItemFocus(int typeUI)
	{
		return null;
	}

	public static void loadImg()
	{
	}

	public void paintTitle(mGraphics g, string title, bool arrow)
	{
	}

	public void paintZone(mGraphics g)
	{
	}

	public void upPearl()
	{
	}

	public void doLuyenThach()
	{
	}

	public sbyte getTaskMapId()
	{
		return 0;
	}

	public sbyte getTaskNpcId()
	{
		return 0;
	}

	public void upGrade()
	{
	}

	public void doUpgrade()
	{
	}

	public void split()
	{
	}

	public void updateItemInfo(int typeUI, Item item, Command left, Command right)
	{
	}

	public void updateItemInfo(int typeUI, Item item)
	{
	}

	public void showAlert(string title, string str, bool withMenuShow)
	{
	}

	public void doCloseAlert()
	{
	}

	public void scrollDownAlert()
	{
	}

	public void paintAlert(mGraphics g)
	{
	}

	public void paintFindTeam(mGraphics g)
	{
	}

	public void paintTeam(mGraphics g)
	{
	}

	public void PaintAuctionBuy(mGraphics g)
	{
	}

	public void paintFriend(mGraphics g)
	{
	}

	public void paintTask(mGraphics g)
	{
	}

	public string[] splitMultiLine(mFont f, string str)
	{
		return null;
	}

	public void paintMultiLine(mGraphics g, mFont f, string[] arr, int x, int y, int align)
	{
	}

	public void paintMultiLine(mGraphics g, mFont f, string str, int x, int y, int align)
	{
	}

	public void paintMultiLine(mGraphics g, mFont f, string str, int x, int y, int align, int width)
	{
	}

	public void paintItemInfo(mGraphics g)
	{
	}

	private void paintInforFrame(mGraphics g)
	{
	}

	private void setInfoFrameForLargeScreen()
	{
	}

	public void setLCR()
	{
	}

	public void doOpenUI(int typeUI)
	{
	}

	private void openItemSaleUI()
	{
	}

	public static Char findCharInMap(int charId)
	{
		return null;
	}

	public static BuNhin findBuNhinInMap(int index)
	{
		return null;
	}

	public static void getdataEff()
	{
	}

	public void onChatFromMe(string text, string to)
	{
	}

	public void onCancelChat()
	{
	}

	public void openWeb(string strLeft, string strRight, string url, string title, string str)
	{
	}

	public void sendSms(string strLeft, string strRight, short port, string syntax, string title, string str)
	{
	}

	public void indexPointer(int x, int y, int numCols, int numRows, int title)
	{
	}

	private void domenuClan()
	{
	}

	private void changeTaskInfo()
	{
	}

	private void viewMemberInfo()
	{
	}

	private void doShowClan()
	{
	}

	private void doUnfocusChar()
	{
	}

	private void actTrangBiCenter()
	{
	}

	public void actionPerform(int idAction, object p)
	{
	}

	private void actDichChuyenTrangBiLeft()
	{
	}

	private void actTinhLuyenMoveOut()
	{
	}

	private void doAutoSelect()
	{
	}

	private void doviewCardsInfo()
	{
	}

	private void sortItemStand()
	{
	}

	private void domenuSortItemStand()
	{
	}

	private void domenuItemStand()
	{
	}

	private void doStandToBag()
	{
	}

	private void doBagToStand()
	{
	}

	private void actClanStoreBuy()
	{
	}

	private void domenuErrorAdim()
	{
	}

	private void domenuClanConfig()
	{
	}

	private void domenuEnemieLeft()
	{
	}

	private void doShowErrorInput()
	{
	}

	public void actRemoveWaitAcceptFriend(string strFWname)
	{
	}

	private void actItemConvertMoveOut2()
	{
	}

	private void actConvertLeft()
	{
	}

	private void actConvertMoveOut()
	{
	}

	private void Convert()
	{
	}

	public void convert(int index)
	{
	}

	private void actConvert_HanhTrang()
	{
	}

	private void actItemConvertMoveOut()
	{
	}

	private void actStoreFashionBuy()
	{
	}

	private void domenuClanNotice()
	{
	}

	private void domenuFindTeam()
	{
	}

	private void domenuClanPermission()
	{
	}

	private void viewMemberClanInfo()
	{
	}

	private void domenuFindTeamCenter()
	{
	}

	private void domenuClanLeader()
	{
	}

	private bool isHaveVanBienLenh()
	{
		return false;
	}

	private void actSetClanCommand(string mName)
	{
	}

	private void doCharFocusList()
	{
	}

	private void actBuyItemLeft2()
	{
	}

	private void actBuyItemUILeft()
	{
	}

	private void actgetLuyenThachItems()
	{
	}

	private void actUpPearlItems()
	{
	}

	private void actUpPearlMoveOut()
	{
	}

	private void actLuyenThachSelect()
	{
	}

	private void actUpPearlSelect()
	{
	}

	private void actSplitItemBag()
	{
	}

	private void actSplitItem()
	{
	}

	private void actUpgrade_HanhTrang()
	{
	}

	private void actItemUpgradeMoveOut()
	{
	}

	private void actUpgradeBag()
	{
	}

	private void actUpgradeLeft()
	{
	}

	private void actBuyLeft(Item itemBuy)
	{
	}

	private void actTrangBiRight()
	{
	}

	private void actBuyQuanNam(Item item)
	{
	}

	private void actdoUpPoint()
	{
	}

	private void actTrangBiSelect()
	{
	}

	private void actdoGan()
	{
	}

	private void actSetPartyCommand(string partyName)
	{
	}

	private void actdoKyNang()
	{
	}

	private void actSetDeleteFriend(string friendName)
	{
	}

	private void actSetFriendCommand()
	{
	}

	private void actSetRankedListCommand(sbyte index)
	{
	}

	private void actSetDunListCommand()
	{
	}

	private void actSetEnemiesCommand()
	{
	}

	private void actConfirmRemoveFriend(string strFriendNameDel)
	{
	}

	private void actSendSMSRight()
	{
	}

	private void actSendSMSLeft(short port, string syntax)
	{
	}

	private void actSaleItem()
	{
	}

	private void actRefresh_TeamLeader(Party pt)
	{
	}

	private void actOpenWebCancel()
	{
	}

	private void actOpenWeb(string url)
	{
	}

	private void actConfirmUpgrade()
	{
	}

	private void actSaleConfirm(Item item)
	{
	}

	private void actdoMiniInfo()
	{
	}

	private void actdoChooseSkill()
	{
	}

	private void doActionSaleOk(Item item)
	{
	}

	private void doActionBuy(Item item)
	{
	}

	private void doOpenUIZone()
	{
	}

	private void doItemChangeMap(Item itemBag)
	{
	}

	private void doShowBlockMessageMenu()
	{
	}

	private void doShowListChatTab()
	{
	}

	private void openUIChatTab()
	{
	}

	public void doShowChatTextFieldInMessage()
	{
	}

	private void actOpenAlertURL()
	{
	}

	private void actUseItem()
	{
	}

	private void actBoxSort()
	{
	}

	private void actCreateTeam()
	{
	}

	private void actRefreshFindTeam()
	{
	}

	private void actInputTeam()
	{
	}

	private void actsubMenuOrder_PK(int type)
	{
	}

	private void actCoinIn()
	{
	}

	private void actionCoinTradeAccept()
	{
	}

	private void actCoinOut()
	{
	}

	private void actsubMenuOrder()
	{
	}

	private void actOrder()
	{
	}

	private void actrightItemInfo()
	{
	}

	private void actleftItemInfo()
	{
	}

	private void actmenuAttack(int idAction)
	{
	}

	public void doRescuedOtherChar(int charID)
	{
	}

	private void actMenu41()
	{
	}

	private void actMenu4()
	{
	}

	private void actDead()
	{
	}

	private void actBagSortItem()
	{
	}

	private void actTradeMoveOut()
	{
	}

	private void actSplitMoveOut()
	{
	}

	private void actUpgradeMoveOut()
	{
	}

	private void actTradeAccept()
	{
	}

	private void actTradeLock()
	{
	}

	private void actTradeViewItemInfo()
	{
	}

	private void actTradeSelectItem()
	{
	}

	private void actTradeSelectInBag()
	{
	}

	private void actTradeSelectInList()
	{
	}

	private void actBagUseItem()
	{
	}

	private void actBagThrowItem()
	{
	}

	private void actBagViewItemInfo()
	{
	}

	private void actBagSelectItem()
	{
	}

	private void actEliteShopBuy()
	{
	}

	private void actStoreBuy()
	{
	}

	private void actStoreLockBuy()
	{
	}

	private void actNonNamBuy()
	{
	}

	private void actNonNuBuy()
	{
	}

	private void actAoNamBuy()
	{
	}

	private void actAoNuBuy()
	{
	}

	private void actGangTayNamBuy()
	{
	}

	private void actGangTayNuBuy()
	{
	}

	private void actBuy(sbyte itembuy)
	{
	}

	private void actBuys(sbyte itembuys)
	{
	}

	private void actView(sbyte itemview)
	{
	}

	private void actAddPotential()
	{
	}

	private void actSkillUpPoint()
	{
	}

	private void actAddFriendAccept()
	{
	}

	public void perform(int idAction, object p)
	{
	}

	public void showViewInfo()
	{
	}

	private void domenuPrivateLock()
	{
	}

	private void actBagSplitItem()
	{
	}

	private void domenuTeamLeft()
	{
	}

	private void domenuFriendLeft()
	{
	}

	public static void updateAutoMovetoMob()
	{
	}

	public static void autoPickItem()
	{
	}

	public static int findnearMe(int[] list)
	{
		return 0;
	}

	public static int findlocat(int[] list)
	{
		return 0;
	}

	public static void moveFast()
	{
	}

	private void paintListRanked(mGraphics g)
	{
	}

	private void domenuLucky_Draw()
	{
	}

	private void luckyDraw_refresh()
	{
	}

	private void luckyDraw_Tf()
	{
	}

	public void showLucky_Draw(string title, short time, string totalMoney, short percentWin1, string percentWin2, short numPlayer, string winnerInfo, string myMoney, sbyte typeLucky)
	{
	}

	public static string getDotNumber(long m)
	{
		return null;
	}

	public static string getTimeCountDown(long timeStart, int secondCount)
	{
		return null;
	}

	public void doCloseLucky_Draw()
	{
	}

	public void scrollDownLucky_Draw()
	{
	}

	public void updateLucky_Draw()
	{
	}

	public void paintPercent(mGraphics g, short percent, int x, int y, int w, int h, string percentStr)
	{
	}

	public void paintLucky_Draw(mGraphics g)
	{
	}

	public void resetCaptcha()
	{
	}

	public void updateKeyCaptcha()
	{
	}

	public void updateTouchCaptcha()
	{
	}

	public void doClickCaptcha(sbyte typeKey)
	{
	}

	public void paintCaptcha(mGraphics g)
	{
	}

	public void paintThanThu_Clan(mGraphics g)
	{
	}

	public void setInfoThanThu()
	{
	}

	public void addInfo_ThanThu(Clan_ThanThu thanthu)
	{
	}

	public void clearVecThanThu()
	{
	}

	public void updateKeyThanThu()
	{
	}

	public void updateTouchThanThu()
	{
	}

	public void paintLuyenNgoc(mGraphics g, string[] titles)
	{
	}

	public void paint_exp_luyenngoc_bar(mGraphics g, int x, int y)
	{
	}

	public void paintKhamNgoc(mGraphics g, string[] titles)
	{
	}

	private void setCMD_luyenngoc()
	{
	}

	private void actSplitItemBag_luyenngoc()
	{
	}

	private void setCMD_khamngoc()
	{
	}

	private void act_update_khamngoc()
	{
	}

	private void setCMD_act_KhamNgoc(int type)
	{
	}

	private void actKhamNgocMoveOut(int i)
	{
	}

	public void khamngoc()
	{
	}

	public void sendKhamNgoc()
	{
	}

	private void actConfirmKhamNgoc()
	{
	}

	public void paintLuyenNgoc(mGraphics g)
	{
	}

	public void paintKhamNgoc(mGraphics g)
	{
	}

	private void openGotNgocUI()
	{
	}

	private void openThaoNgocUI()
	{
	}

	public void paintGotNgoc(mGraphics g)
	{
	}

	public void paintThaoNgoc(mGraphics g)
	{
	}

	public void paintGotNgoc(mGraphics g, string[] titles, sbyte typemoney)
	{
	}

	private void setCMD_gotngoc()
	{
	}

	private void actSplitItemBag_gotngoc()
	{
	}

	public void paintGiaoDo(mGraphics g)
	{
	}

	public void paintGiaoDo(mGraphics g, string[] titles, Item[] items)
	{
	}

	private void act_update_giaodo()
	{
	}

	private void setCMD_giaodo()
	{
	}

	private void setCMD_act_GiaoDo()
	{
	}

	private void actGiaoDoMoveOut()
	{
	}

	public void sendGiaoDo()
	{
	}

	public void paintBijuu(mGraphics g)
	{
	}

	private void actBijuuSelect()
	{
	}

	private void actBijuuMenuPoint()
	{
	}

	public void doBijuuUpPoint()
	{
	}

	private void actBijuuUpPoint()
	{
	}

	private void actBijuuKyNang()
	{
	}

	public void doBijuuUpSkill()
	{
	}

	private void actBijSkillUpPoint()
	{
	}

	public static void HutVP()
	{
	}

	public static void TuDanhNguoi()
	{
	}

	public static void TuDanhQuai()
	{
	}

	public static void TuDanh()
	{
	}
}
