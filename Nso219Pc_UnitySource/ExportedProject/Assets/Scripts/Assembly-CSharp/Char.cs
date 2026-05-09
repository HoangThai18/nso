public class Char : MainObject
{
	public bool isPantEffclonechar;

	public short[] idpartThoitrang;

	public bool isHuman;

	public bool isNhanban;

	public bool isCaptcha;

	private int tickEffWolf;

	private int timeBocdau;

	public long lastUpdateTime;

	public const sbyte A_STAND = 1;

	public const sbyte A_RUN = 2;

	public const sbyte A_JUMP = 3;

	public const sbyte A_FALL = 4;

	public const sbyte A_DEADFLY = 5;

	public const sbyte A_NOTHING = 6;

	public const sbyte A_ATTK = 7;

	public const sbyte A_INJURE = 8;

	public const sbyte A_AUTOJUMP = 9;

	public const sbyte A_WATERRUN = 10;

	public const sbyte A_WATERDOWN = 11;

	public const sbyte SKILL_STAND = 12;

	public const sbyte SKILL_FALL = 13;

	public const sbyte A_DEAD = 14;

	public const sbyte A_HIDE = 15;

	public ChatPopup chatPopup;

	public long cEXP;

	public long cExpDown;

	public long cExpR;

	public int lcx;

	public int lcy;

	public int cx;

	public int cy;

	public int cvx;

	public int cvy;

	public int cp1;

	public int cp2;

	public int cp3;

	public int statusMe;

	public int cdir;

	public int charID;

	public int cgender;

	public int ctaskId;

	public int cBonusSpeed;

	public int cspeed;

	public int ccurrentAttack;

	public int cdame;

	public int cdameDown;

	public int clevel;

	public int cMP;

	public int cMaxMP;

	public int cHP;

	public int cHpNew;

	public int cMaxHP;

	public int cMaxEXP;

	public int HPShow;

	public int xReload;

	public int yReload;

	public int cyStartFall;

	public int saveStatus;

	public int eff5BuffHp;

	public int eff5BuffMp;

	public int autoUpHp;

	public int pPoint;

	public int sPoint;

	public int pointUydanh;

	public int pointNon;

	public int pointVukhi;

	public int pointAo;

	public int pointLien;

	public int pointGangtay;

	public int pointNhan;

	public int pointQuan;

	public int pointNgocboi;

	public int pointGiay;

	public int pointPhu;

	public int pointTinhTu;

	public int countFinishDay;

	public int countLoopBoos;

	public int limitTiemnangso;

	public int limitKynangso;

	public int limitPhongLoi;

	public int limitBangHoa;

	public int countPB;

	public int[] potential;

	public int bijuuPoint;

	public int bijuuSkillPoint;

	public int[] bijuupotential;

	public MyVector vSkillBijuu;

	public string cName;

	public int cw;

	public int ch;

	public int chw;

	public int chh;

	public bool canJumpHigh;

	public bool cmtoChar;

	public bool me;

	public bool cchistlast;

	public bool isAttack;

	public bool isAttFly;

	public int cf;

	public int tick;

	public static bool fallAttack;

	public bool isJump;

	public bool autoFall;

	public bool isMoto;

	public bool isWolf;

	public bool isMotoBehind;

	public bool isBocdau;

	public bool isNewMount;

	public int xu;

	public int xuInBox;

	public int yen;

	public int gold_lock;

	public int luong;

	public NClass nClass;

	public MyVector vSkill;

	public MyVector vSkillFight;

	public MyVector vEff;

	public MyVector vDomsang;

	public Skill myskill;

	public Task taskMaint;

	public bool paintName;

	public Item[] arrItemBag;

	public Item[] arrItemBox;

	public Item[] arrItemBody;

	public Item[] arrItemMounts;

	public Item[] arrItemViThu;

	public sbyte[] mountsPoint;

	public Item[] arrItemBijuu;

	public short cResFire;

	public short cResIce;

	public short cResWind;

	public short cMiss;

	public short cExactly;

	public short cFatal;

	public sbyte cPk;

	public sbyte cTypePk;

	public short cReactDame;

	public short sysUp;

	public short sysDown;

	public int skillTemplateId;

	public Mob mobFocus;

	public Mob mobMe;

	public Mob mobVithu;

	public Npc npcFocus;

	public Char charFocus;

	public ItemMap itemFocus;

	public MyVector focus;

	public Mob[] attMobs;

	public Char[] attChars;

	public short[] moveFast;

	public int testCharId;

	public int killCharId;

	public sbyte resultTest;

	public int countKill;

	public int countKillMax;

	public int tickCoat;

	public int tickEffmoto;

	public int tickEffFireW;

	public bool isInvisible;

	public long timeStartBlink;

	public static bool isAHP;

	public static bool isAMP;

	public static bool isAFood;

	public static bool isABuff;

	public static bool isAResuscitate;

	public static bool isAPickYen;

	public static bool isAPickYHM;

	public static bool isAPickYHMS;

	public static bool isANoPick;

	public static bool isAFocusDie;

	public static int aHpValue;

	public static int aMpValue;

	public static int aFoodValue;

	public static int aCID;

	public long lastTimeUseSkill;

	public const sbyte PK_NORMAL = 0;

	public static sbyte PK_NHOM;

	public const sbyte PK_PHE = 1;

	public const sbyte PK_BANG = 2;

	public const sbyte PK_DOSAT = 3;

	public static sbyte PK_PHE1;

	public static sbyte PK_PHE2;

	public static sbyte PK_PHE3;

	public static sbyte PK_PHE4;

	public MyVector taskOrders;

	public string cClanName;

	public sbyte ctypeClan;

	public static Clan clan;

	public static int pointPB;

	public static int pointChienTruong;

	public long timeSummon;

	public long timeChatReturn;

	public bool isPolycy;

	public static readonly int[][][] CharInfo;

	public int[] CHAR_WEAPONX;

	public int[] CHAR_WEAPONY;

	private static Char myChar;

	public static int[] listAttack;

	public static int[][] listIonC;

	public int cvyJump;

	private int indexUseSkill;

	public int cxSend;

	public int cySend;

	public int cdirSend;

	public int cxFocus;

	public int cyFocus;

	public int cxMoveLast;

	public int cyMoveLast;

	public int cactFirst;

	public MyVector vMovePoints;

	public static bool flag;

	public static bool ischangingMap;

	public static bool isLockKey;

	public bool isLockMove;

	public bool isLockAttack;

	public bool isBlinking;

	public MovePoint currentMovePoint;

	public int bom;

	public int count;

	public bool isEffBatTu;

	public long lastUseHP;

	public bool beginSound;

	public long timeBeGinRun;

	public int vitaWolf;

	public long timeSendmove;

	public static bool isSendMove;

	public long time;

	private int cX0;

	private int cY0;

	private int fbyhorse;

	private int FramecharRideHorse;

	private int inAir;

	private long currMove;

	public bool isLastMove;

	public static sbyte[] locate;

	private long timeLastCheck;

	public long timelastSendmove;

	public static short delaySendmove;

	public short head;

	public short leg;

	public short body;

	public short wp;

	public short coat;

	public short glove;

	public int indexEff;

	public int indexEffTask;

	public EffectCharPaint eff;

	public EffectCharPaint effTask;

	public int indexSkill;

	public int i0;

	public int i1;

	public int i2;

	public int dx0;

	public int dx1;

	public int dx2;

	public int dy0;

	public int dy1;

	public int dy2;

	public EffectCharPaint eff0;

	public EffectCharPaint eff1;

	public EffectCharPaint eff2;

	public Arrow arr;

	public SkillPaint skillPaint;

	public EffectPaint[] effPaints;

	public int sType;

	public sbyte isInjure;

	public static mHashtable ALL_PART_EFF;

	private int heightCharName;

	private int dxHead;

	private int dyHead;

	private int dxBody;

	private int dyBody;

	private int tickWolf;

	private int dy;

	private int hdx;

	private int hdy;

	private int[] idWolfW;

	public int FrameName;

	public int fName;

	public int FrameRank;

	public int fRank;

	public int FrameMatna;

	public int fMatNa;

	public int FrameBienHinh;

	public int fBienhinh;

	public int FrameWeaPone;

	public int fWeapone;

	public int FrameSusan;

	public int fsusan;

	public int FrameLeg;

	public int fLeg;

	public int FrameBody;

	public int fBody;

	public int FrameHair;

	public int fHair;

	public short ID_Body;

	public short ID_PP;

	public short ID_HAIR;

	public short ID_LEG;

	public short ID_HORSE;

	public short ID_NAME;

	public short ID_RANK;

	public short ID_MAT_NA;

	public short ID_Bien_Hinh;

	public short ID_WEA_PONE;

	public short ID_SUSANO;

	public int FramePP;

	public int fPP;

	public int FrameHorse;

	public int fho;

	private sbyte[] ActionHorse;

	public sbyte ColorName;

	public static mFont[] color_font_name;

	public sbyte inDexActionn;

	private int fHorseUI;

	private sbyte[] fhorseui;

	private int fhorsetrangbi;

	public short[] fRun_PP;

	private int FbodyUI;

	private int FlegUI;

	private int fHeadUI;

	private int fPPUI;

	private byte fWeaponUI;

	private byte fMatNaUI;

	private int dynewhhorse;

	private int dxnewhorse;

	private sbyte frameFix;

	public static bool isManualFocus;

	private int nInjure;

	public short wdx;

	public short wdy;

	public bool isDirtyPostion;

	public Skill lastNormalSkill;

	public bool currentFireByShortcut;

	private int EffdefautX;

	private int EffdefautY;

	private int Effx;

	private int Effy;

	private int tickEffyesWolfmove;

	private int EffdefautX1;

	private int EffdefautY1;

	private bool isPaintNo;

	private FrameImage img;

	private static Image imgNo;

	private int f;

	private int countNo;

	private int dyNo;

	private int dxNo;

	private int[][] frameMount;

	private int tickNewMount;

	private int fNewMount;

	private int dxMount;

	private int dyMount;

	public int getdxSkill()
	{
		return 0;
	}

	public int getdySkill()
	{
		return 0;
	}

	public int getSys()
	{
		return 0;
	}

	public int getSpeed()
	{
		return 0;
	}

	public bool isUseLongRangeWeapon()
	{
		return false;
	}

	public static Char getMyChar()
	{
		return null;
	}

	public static void clearMyChar()
	{
	}

	public void readParam(Message msg, string pos)
	{
	}

	public void bagSort()
	{
	}

	public void boxSort()
	{
	}

	public void useItem(int indexUI)
	{
	}

	public Skill getSkill(SkillTemplate skillTemplate)
	{
		return null;
	}

	public bool isInWaypoint()
	{
		return false;
	}

	private void updateCharSound()
	{
	}

	public static TaskOrder FindTask(int taskId)
	{
		return null;
	}

	public static void PickNpc(int npcID, int menuID, int optionID)
	{
	}

	public static Npc FindNpc(int var0)
	{
		return null;
	}

	public static int pFidnNpc(int paramInt1, int paramInt2, int paramInt3, int paramInt4)
	{
		return 0;
	}

	public static bool b(int paramInt1, int paramInt2)
	{
		return false;
	}

	public static bool Move(int cxSend, int cySend)
	{
		return false;
	}

	public void sendMove()
	{
	}

	public static int getDistance(int x, int x2)
	{
		return 0;
	}

	public void updateFramecharByhorse()
	{
	}

	public void updateFrameSuSan()
	{
	}

	public void updateFrameRank()
	{
	}

	public void updateFrameName()
	{
	}

	public virtual void update()
	{
	}

	public void fixMove()
	{
	}

	private void autoPickItemMap()
	{
	}

	public void updateNew_MobVithu()
	{
	}

	public void updateNew_NobMe()
	{
	}

	private void updateMobMe()
	{
	}

	private void updateSkillPaint()
	{
	}

	public void saveLoadPreviousSkill()
	{
	}

	private void updateCharDeadFly()
	{
	}

	public void setAttk()
	{
	}

	private void playSound(SkillPaint skillPaint)
	{
	}

	public void updateSkillFall()
	{
	}

	public void updateSkillStand()
	{
	}

	public void updateCharAutoJump()
	{
	}

	public int getVx(int size, int dx, int dy)
	{
		return 0;
	}

	public int getVy(int size, int dx, int dy)
	{
		return 0;
	}

	public int returnAct(int xFirst, int yFirst, int xEnd, int yEnd)
	{
		return 0;
	}

	public void setAutoJump()
	{
	}

	public void updateCharStand()
	{
	}

	public void updateCharRun()
	{
	}

	private void stop()
	{
	}

	public static int abs(int i)
	{
		return 0;
	}

	public void updateCharJump()
	{
	}

	public bool checkInRangeJump(int x1, int xw1, int xmob, int y1, int yh1, int ymob)
	{
		return false;
	}

	public void setCharFallFromJump()
	{
	}

	public void updateCharFall()
	{
	}

	public void updateCharWaterRun()
	{
	}

	public void updateCharWaterDown()
	{
	}

	public void setDefaultPart()
	{
	}

	public void setDefaultWeapon()
	{
	}

	public Part getDefaultHead(int gender)
	{
		return null;
	}

	public void setDefaultBody()
	{
	}

	public void setDefaultLeg()
	{
	}

	public void setSkillPaint(SkillPaint skillPaint, int sType)
	{
	}

	public void setAutoSkillPaint(SkillPaint skillPaint, int sType)
	{
	}

	public SkillInfoPaint[] skillInfoPaint1()
	{
		return null;
	}

	public void paintHead(mGraphics g, int xStart, int yStart)
	{
	}

	public void setAttack()
	{
	}

	public bool isHaveWolf()
	{
		return false;
	}

	public bool isHaveMoto()
	{
		return false;
	}

	public bool isPaint()
	{
		return false;
	}

	public static DataSkillEff getPartEff(short id, bool ishorse)
	{
		return null;
	}

	public static void SetRemove()
	{
	}

	public virtual void paint(mGraphics g)
	{
	}

	private void paintArrowAttack(mGraphics g)
	{
	}

	public void paintHp(mGraphics g, int px, int py)
	{
	}

	public void startCoatEffect(int x, int y)
	{
	}

	public int[] getClassCoat()
	{
		return null;
	}

	public int getClassColor()
	{
		return 0;
	}

	public void paintNameInSameParty(mGraphics g)
	{
	}

	public void paintCharName_HP_MP_Overhead(mGraphics g)
	{
	}

	public void loadFromServer()
	{
	}

	public sbyte getFrameHores()
	{
		return 0;
	}

	public int getFrameHorseui(int fr)
	{
		return 0;
	}

	public void updatefHorseui()
	{
	}

	public void paintHorseUI(mGraphics g, int x, int y)
	{
	}

	public int getFrameBienHinh()
	{
		return 0;
	}

	public int getFrameLeg()
	{
		return 0;
	}

	public void paintMatna(mGraphics g, int cx, int cy, int f)
	{
	}

	public int getFrameMatna()
	{
		return 0;
	}

	public int getFrameWeapone()
	{
		return 0;
	}

	public int getFrameBody()
	{
		return 0;
	}

	public int getFrameHair()
	{
		return 0;
	}

	public int getFramePP()
	{
		return 0;
	}

	public void paintLeg(mGraphics g, int cx, int cy, int f)
	{
	}

	public int getFramePP(int fr)
	{
		return 0;
	}

	public int getFrameHeadUI(int fr)
	{
		return 0;
	}

	public int getFrameBodyUI(int fr)
	{
		return 0;
	}

	public int getFrameLegUI(int fr)
	{
		return 0;
	}

	public void paintPPUIBot(mGraphics g, int cx, int cy, int f)
	{
	}

	public void paintPPUITop(mGraphics g, int cx, int cy, int f)
	{
	}

	public int getFrameWeaponUI(int fr)
	{
		return 0;
	}

	public int getFrameMatNaUI(int fr)
	{
		return 0;
	}

	public void paintMatNaUI(mGraphics g, int cx, int cy, int f)
	{
	}

	public void paintWeaponUITop(mGraphics g, int cx, int cy, int f)
	{
	}

	public void paintWeaponUIBot(mGraphics g, int cx, int cy, int f)
	{
	}

	public void paintHeadUI(mGraphics g, int cx, int cy, int f)
	{
	}

	public void paintLegUI(mGraphics g, int cx, int cy, int f)
	{
	}

	public void paintBodyUI(mGraphics g, int cx, int cy, int f)
	{
	}

	public void paintMatNaBot(mGraphics g, int cx, int cy, int f, DataSkillEff partMatNa)
	{
	}

	public void paintMatNaTop(mGraphics g, int cx, int cy, int f, DataSkillEff partMatNa)
	{
	}

	public void paintWeaponBot(mGraphics g, int cx, int cy, int f, DataSkillEff partWeapon)
	{
	}

	public void paintWeaponTop(mGraphics g, int cx, int cy, int f, DataSkillEff partWeapon)
	{
	}

	public void paintBody(mGraphics g, int cx, int cy, int f)
	{
	}

	public int getys()
	{
		return 0;
	}

	public int getxs()
	{
		return 0;
	}

	public void paintHair(mGraphics g, int cx, int cy, int f)
	{
	}

	public bool isoldHorse()
	{
		return false;
	}

	public void paintPP_Bot(mGraphics g)
	{
	}

	public void paintPP_Top(mGraphics g)
	{
	}

	public int getDyHorse()
	{
		return 0;
	}

	private void paintCharWithoutSkill(mGraphics g)
	{
	}

	private int getLegId()
	{
		return 0;
	}

	private int getBodyPaintId()
	{
		return 0;
	}

	private int getHeadId()
	{
		return 0;
	}

	private int[] getClanEffect()
	{
		return null;
	}

	public void paintClanEffect(mGraphics g, int x, int y)
	{
	}

	private void paintClanEffectRun(mGraphics g, int x, int y)
	{
	}

	public void paintClanEffect2(mGraphics g, int x, int y)
	{
	}

	private void paintCharWithSkill(mGraphics g)
	{
	}

	public static bool isCharInScreen(Char c)
	{
		return false;
	}

	public void callEff(int effId)
	{
	}

	public void callEffTask(int effId)
	{
	}

	public static int getIndexChar(int ID)
	{
		return 0;
	}

	public void moveTo(int toX, int toY)
	{
	}

	public static void getcharInjure(int cID, int dx, int dy, int HP)
	{
	}

	public void searchFocus()
	{
	}

	public void clearFocus(int index)
	{
	}

	public void findNextFocusByKey()
	{
	}

	public void deFocusNPC()
	{
	}

	public void updateCharInBridge()
	{
	}

	public static void sort(int[] data)
	{
	}

	public static bool setInsc(int cmX, int cmWx, int x, int cmy, int cmyH, int y)
	{
		return false;
	}

	public void itemMonToBag(Message msg)
	{
	}

	public void itemBodyToBag(Message msg)
	{
	}

	public void itemBagToBox(Message msg)
	{
	}

	public void itemBoxToBag(Message msg)
	{
	}

	public void crystalCollect(Message msg, bool isCoin)
	{
	}

	public void kickOption(Item item, int maxKick)
	{
	}

	public void updateKickOption()
	{
	}

	public void doInjure(int HPShow, int MPShow, bool isBoss, int idBoss)
	{
	}

	public void doInjure()
	{
	}

	public void startDie(short toX, short toY)
	{
	}

	public void waitToDie(short toX, short toY)
	{
	}

	public void changeStatusStand()
	{
	}

	public void liveFromDead()
	{
	}

	public bool doUsePotion(int type)
	{
		return false;
	}

	public bool isLang()
	{
		return false;
	}

	public bool isMeCanAttackOtherPlayer(Char cAtt)
	{
		return false;
	}

	public bool isTeam(Char c)
	{
		return false;
	}

	public void clearTask()
	{
	}

	public static int getCT()
	{
		return 0;
	}

	private void updateEffectWolf()
	{
	}

	private void updateEffwolfMove()
	{
	}

	private void updateEffmotoMove()
	{
	}

	public int[] geteffOngbo()
	{
		return null;
	}

	public int[] getEffmoto()
	{
		return null;
	}

	public int[] getEffwolf()
	{
		return null;
	}

	public bool isHumanz()
	{
		return false;
	}

	public bool isNhanbanz()
	{
		return false;
	}

	public void paint_No(mGraphics g)
	{
	}

	public void update_No()
	{
	}

	public void GetNewMount()
	{
	}

	public bool isHaveNewMount()
	{
		return false;
	}

	public void updNewMount()
	{
	}

	public void paintBehindNewMount(mGraphics g)
	{
	}

	public void paintNewMount(mGraphics g, Part pW, Part ph, int[] idCoat, DataSkillEff partMatna)
	{
	}

	public override void setThoiTrang(short[] arr)
	{
	}
}
