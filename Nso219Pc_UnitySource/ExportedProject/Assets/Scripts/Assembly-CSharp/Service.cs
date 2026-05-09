public class Service
{
	private ISession session;

	protected static Service instance;

	private int xx;

	private int yy;

	public const sbyte KHAMNGOC = 0;

	public const sbyte LUYENNGOC = 1;

	public const sbyte GOTNGOC = 2;

	public const sbyte THAONGOC = 3;

	public static Service gI()
	{
		return null;
	}

	public void chatClan(string text)
	{
	}

	public void clearTask()
	{
	}

	public void clanPlease(int charId)
	{
	}

	public void acceptInviteClan(int playerMapId)
	{
	}

	public void clanInvite(int charId)
	{
	}

	public void requestClanInfo()
	{
	}

	public Message messageNotLogin(sbyte command)
	{
		return null;
	}

	public Message messageNotMap(sbyte command)
	{
		return null;
	}

	public void changeName(string name, int id)
	{
	}

	public void requestIcon(int id)
	{
	}

	public static Message messageSubCommand(sbyte command)
	{
		return null;
	}

	public void setClientType()
	{
	}

	public void adminMove(int mapId)
	{
	}

	public void requestClanMember()
	{
	}

	public void login(string username, string pass, string version)
	{
	}

	public void requestRegisterNew(string username, string pass, string email)
	{
	}

	public void requestForgetPass(string username)
	{
	}

	public void requestForgetPassByIMEI(string username, string IMEI, string newpass)
	{
	}

	public void requestChangeMap()
	{
	}

	public void requestChangeZone(int zoneId, int indexUI)
	{
	}

	public void charMove(string pos, int xSend, int ySend)
	{
	}

	public void selectCharToPlay(string charname)
	{
	}

	public void selectZone(sbyte sub, int value)
	{
	}

	public void createChar(string name, int gender, int hair)
	{
	}

	public void requestModTemplate(int modTemplateId)
	{
	}

	public void requestNpcTemplate(int npcTemplateId)
	{
	}

	public void requestSkill(int skillId)
	{
	}

	public void requestItemInfo(int typeUI, int indexUI)
	{
	}

	public void requestItemPlayer(int charId, int indexUI)
	{
	}

	public void upPotential(int index, int point)
	{
	}

	public void upSkill(int skillTemplateId, int point)
	{
	}

	public void itemBodyToBag(int indexUI)
	{
	}

	public void itemMonToBag(int indexUI)
	{
	}

	public void itemBoxToBag(int indexUI)
	{
	}

	public void itemBagToBox(int indexUI)
	{
	}

	public void useItem(int indexUI)
	{
	}

	public void saleItem(int indexUI, int quantity)
	{
	}

	public void buyItem(int typeUI, int indexUI, int quantity)
	{
	}

	public void selectSkill(int skillTemplateId)
	{
	}

	public void openFindParty()
	{
	}

	public void openUIZone()
	{
	}

	public void useItemChangeMap(int indexUI, int indexMenu)
	{
	}

	public void openMenu(int npcId)
	{
	}

	public void menu(sbyte typeclose, int npcId, int menuId, int optionId)
	{
	}

	public void menuId(short menuId)
	{
	}

	public void textBoxId(short menuId, string str)
	{
	}

	public void requestItem(int typeUI)
	{
	}

	public void bagSort()
	{
	}

	public void boxSort()
	{
	}

	public void boxCoinIn(int coinIn)
	{
	}

	public void boxCoinOut(int coinOut)
	{
	}

	public void crystalCollect(Item[] items)
	{
	}

	public void upgradeItem(Item item, Item[] items, bool isGold)
	{
	}

	public void crystalCollectLock(Item[] items)
	{
	}

	public void splitItem(Item item)
	{
	}

	public void acceptInviteTrade(int playerMapId)
	{
	}

	public void acceptInviteTestDun(int playerMapId)
	{
	}

	public void acceptInviteTestGT(int playerMapId)
	{
	}

	public void sendUIConfirmID(int Id)
	{
	}

	public void acceptInviteTest(int playerMapId)
	{
	}

	public void cancelInviteTrade()
	{
	}

	public void cancelTrade()
	{
	}

	public void tradeAccept()
	{
	}

	public void tradeItemLock(int coin, Item[] items)
	{
	}

	public void sendPlayerAttack(MyVector vMob, MyVector vChar, int type)
	{
	}

	public void pickItem(int itemMapId)
	{
	}

	public void throwItem(int index)
	{
	}

	public void returnTownFromDead()
	{
	}

	public void wakeUpFromDead()
	{
	}

	public void getTask(int npcTemplateId, int menuId, int optionId)
	{
	}

	public void chat(string text)
	{
	}

	public void updateData()
	{
	}

	public void updateMap()
	{
	}

	public void updateSkill()
	{
	}

	public void updateItem()
	{
	}

	public void clientOk()
	{
	}

	public void tradeInvite(int charId)
	{
	}

	public void addFriend(string name)
	{
	}

	public void addPartyAccept(int charId)
	{
	}

	public void addPartyCancel(int charId)
	{
	}

	public void testInvite(int charId)
	{
	}

	public void addCuuSat(int charId)
	{
	}

	public void buffLive(int charId)
	{
	}

	public void addParty(string name)
	{
	}

	public void requestMaptemplate(int maptemplateId)
	{
	}

	public void changePk(int typePk)
	{
	}

	public void changeTeamLeader(int index)
	{
	}

	public void moveMember(int index)
	{
	}

	public void sendUseSkillMyBuff()
	{
	}

	public void createParty()
	{
	}

	public void lockParty(bool isLock)
	{
	}

	public void outParty()
	{
	}

	public void requestFriend()
	{
	}

	public void requestMatchInfo(int zoneid)
	{
	}

	public void requestPlayerInfo(MyVector chars)
	{
	}

	public void requestEnemies()
	{
	}

	public void removeFriend(string name)
	{
	}

	public void pleaseInputParty(string str)
	{
	}

	public void acceptPleaseParty(string str)
	{
	}

	public void chatParty(string text)
	{
	}

	public void chatGlobal(string text)
	{
	}

	public void chatPrivate(string to, string text)
	{
	}

	public void sendCardInfo(string NAP, string PIN)
	{
	}

	public void saveRms(string key, sbyte[] data, sbyte type)
	{
	}

	public void loadRMS(string key)
	{
	}

	public void acceptPleaseClan(int playerMapId)
	{
	}

	public void changeClanType(string name, int type)
	{
	}

	public void changeClanAlert(string str)
	{
	}

	public void inputCoinClan(int coin)
	{
	}

	public void outputCoinClan(int coin)
	{
	}

	public void requestClanItem()
	{
	}

	public void requestClanLog()
	{
	}

	public void moveOutClan(string name)
	{
	}

	public void outClan()
	{
	}

	public void clanUpLevel()
	{
	}

	public void viewInfo(string cName)
	{
	}

	public void inviteClanDun(string name)
	{
	}

	public void doConvertUpgrade(int index1, int index2, int index3)
	{
	}

	public void openLockAccProtect(int pass2)
	{
	}

	public void inviteClanBattlefield(string name)
	{
	}

	public void acceptClanBattlefield()
	{
	}

	public void inviteClanBattlefieldAll()
	{
	}

	public void unlockClanItem()
	{
	}

	public void inputNumSplit(int indexItem, int numSplit)
	{
	}

	public void activeAccProtect(int pass)
	{
	}

	public void updateActive(int passOld, int passNew)
	{
	}

	public void clearAccProtect(int pass)
	{
	}

	public void rewardPB()
	{
	}

	public void adminChat(string text)
	{
	}

	public void rewardCT()
	{
	}

	public void sendToSaleItem(Item item, int value)
	{
	}

	public void requestItemAuction(int itemId)
	{
	}

	public void buyItemAuction(int itemId)
	{
	}

	public void selectCard()
	{
	}

	public void sendClanItem(string name)
	{
	}

	public void useClanItem()
	{
	}

	public void luyenthach(Item[] items)
	{
	}

	public void tinhluyen(Item it, Item[] items)
	{
	}

	public void dichchuyen(Item it, Item[] items)
	{
	}

	public void sendCatkeo(int id)
	{
	}

	public void ChucTet(string to, string loichuc, byte type)
	{
	}

	public void SendCapcha(short idRe, string capcha)
	{
	}

	public void sendAttackMobFast(short idMonter)
	{
	}

	public void requestRegister(string username, string pass, string email)
	{
	}

	public void requestChangePass(string username, string oldpass, string newpass)
	{
	}

	public void requestForgetPassByIMEI(string username, string email, string IMEI2, string IMEI3, string IMEI4)
	{
	}

	public void requestRegister(string IMEI1)
	{
	}

	public void requestRegisterIME(string username, string pass, string email)
	{
	}

	public void requestRanked(sbyte index, string name)
	{
	}

	public void request_imgEffAuto(sbyte type, short id)
	{
	}

	public void luckyDraw(short type, string money, sbyte typeLucky)
	{
	}

	public void info_Kiemduyet(string name, string ngaysinh, string diachi, string cmnd, string ngaycap, string noicap, string email)
	{
	}

	public void send_Captcha(sbyte type)
	{
	}

	public void ngockham(sbyte type, Item item, Item ngoc, Item[] items)
	{
	}

	public void giaodo(Item[] items)
	{
	}

	public void doGetImgIcon(short id)
	{
	}

	public void doGetByteData(int id)
	{
	}

	public void sendGPS()
	{
	}

	public void doRemoveVithu(int id)
	{
	}
}
