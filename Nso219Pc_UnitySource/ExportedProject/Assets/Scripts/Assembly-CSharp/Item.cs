public class Item
{
	public const int TYPE_BODY_MIN = 0;

	public const int TYPE_BODY_MAX = 15;

	public const int TYPE_NON = 0;

	public const int TYPE_VUKHI = 1;

	public const int TYPE_AO = 2;

	public const int TYPE_LIEN = 3;

	public const int TYPE_GANGTAY = 4;

	public const int TYPE_NHAN = 5;

	public const int TYPE_QUAN = 6;

	public const int TYPE_NGOCBOI = 7;

	public const int TYPE_GIAY = 8;

	public const int TYPE_PHU = 9;

	public const int TYPE_THUNUOI = 10;

	public const int TYPE_MATNA = 11;

	public const int TYPE_AOCHOANG = 12;

	public const int TYPE_BAOTAY = 13;

	public const int TYPE_UNKNOW2 = 14;

	public const int TYPE_BIKIP = 15;

	public const int TYPE_HP = 16;

	public const int TYPE_MP = 17;

	public const int TYPE_EAT = 18;

	public const int TYPE_MONEY = 19;

	public const int TYPE_TUI_TIEN = 20;

	public const int TYPE_MEAT = 21;

	public const int TYPE_DRAGONBALL = 22;

	public const int TYPE_TASK_SAVE = 23;

	public const int TYPE_TASK_WAIT = 24;

	public const int TYPE_TASK = 25;

	public const int TYPE_CRYSTAL = 26;

	public const int TYPE_ORDER = 27;

	public const int TYPE_PROTECT = 28;

	public const int TYPE_MON0 = 29;

	public const int TYPE_MON1 = 30;

	public const int TYPE_MON2 = 31;

	public const int TYPE_MON3 = 32;

	public const int TYPE_MON4 = 33;

	public const int TYPE_NGOCKHAM = 34;

	public const sbyte UI_WEAPON = 2;

	public const sbyte UI_BAG = 3;

	public const sbyte UI_BOX = 4;

	public const sbyte UI_BODY = 5;

	public const sbyte UI_STACK = 6;

	public const sbyte UI_STACK_LOCK = 7;

	public const sbyte UI_GROCERY = 8;

	public const sbyte UI_GROCERY_LOCK = 9;

	public const sbyte UI_UPGRADE = 10;

	public const sbyte UI_UPPEARL = 11;

	public const sbyte UI_UPPEARL_LOCK = 12;

	public const sbyte UI_SPLIT = 13;

	public const sbyte UI_STORE = 14;

	public const sbyte UI_BOOK = 15;

	public const sbyte UI_LIEN = 16;

	public const sbyte UI_NHAN = 17;

	public const sbyte UI_NGOCBOI = 18;

	public const sbyte UI_PHU = 19;

	public const sbyte UI_NONNAM = 20;

	public const sbyte UI_NONNU = 21;

	public const sbyte UI_AONAM = 22;

	public const sbyte UI_AONU = 23;

	public const sbyte UI_GANGTAYNAM = 24;

	public const sbyte UI_GANGTAYNU = 25;

	public const sbyte UI_QUANNAM = 26;

	public const sbyte UI_QUANNU = 27;

	public const sbyte UI_GIAYNAM = 28;

	public const sbyte UI_GIAYNU = 29;

	public const sbyte UI_TRADE = 30;

	public const sbyte UI_UPGRADE_GOLD = 31;

	public const sbyte UI_FASHION = 32;

	public const sbyte UI_CONVERT = 33;

	public const sbyte UI_CLANSHOP = 34;

	public const sbyte UI_ELITES = 35;

	public const sbyte UI_AUCTION_SALE = 36;

	public const sbyte UI_AUCTION_BUY = 37;

	public const sbyte UI_LUCKY_SPIN = 38;

	public const sbyte UI_CLAN = 39;

	public const sbyte UI_AUTO = 40;

	public const sbyte UI_MON = 41;

	public const sbyte UI_NAP_GOOGLE = 42;

	public const sbyte UI_LUYEN_THACH = 43;

	public const sbyte UI_TINH_LUYEN_AO = 44;

	public const sbyte UI_TINH_LUYEN_THU = 45;

	public const sbyte UI_LUYEN_NGOC = 46;

	public const sbyte UI_KHAM_NGOC = 47;

	public const sbyte UI_GIAO_DO = 48;

	public const sbyte UI_GOT_NGOC = 49;

	public const sbyte UI_THAO_NGOC = 50;

	public const sbyte UI_SHOP_ONLINE = 52;

	public const sbyte UI_ViThu = 51;

	public const sbyte UI_CHE_DO = 53;

	public int indexFrame;

	public ItemTemplate template;

	public MyVector options;

	public int itemId;

	public int playerId;

	public int indexUI;

	public int quantity;

	public long expires;

	public bool isLock;

	public int sys;

	public int upgrade;

	public int buyCoin;

	public int buyCoinLock;

	public int buyGold;

	public int buyGoldLock;

	public int saleCoinLock;

	public int typeUI;

	public bool isExpires;

	public EffectCharPaint eff;

	public int indexEff;

	public Image img;

	public Item clone()
	{
		return null;
	}

	public Item viewNext(int up)
	{
		return null;
	}

	public int getPecentUpgradeVuKhi(int updrade)
	{
		return 0;
	}

	public int getPecentUpgradeDoLeft(int updrade)
	{
		return 0;
	}

	public bool isTypeBody()
	{
		return false;
	}

	public bool isTypeNgocKham()
	{
		return false;
	}

	public bool isTypeMounts()
	{
		return false;
	}

	public string getLockString()
	{
		return null;
	}

	public string getUpgradeString()
	{
		return null;
	}

	public string getExpiresString()
	{
		return null;
	}

	public string getExpiresShopString()
	{
		return null;
	}

	public void clearExpire()
	{
	}

	public bool isTypeUIMe()
	{
		return false;
	}

	public bool isTypeUIShopView()
	{
		return false;
	}

	public bool isTypeUIShop()
	{
		return false;
	}

	public bool isTypeUIShopLock()
	{
		return false;
	}

	public bool isTypeUIStore()
	{
		return false;
	}

	public bool isTypeUIBook()
	{
		return false;
	}

	public bool isTypeUIFashion()
	{
		return false;
	}

	public bool isTypeUIClanShop()
	{
		return false;
	}

	public bool isTypeUIClan()
	{
		return false;
	}

	public bool isUpMax()
	{
		return false;
	}

	public int getUpMax()
	{
		return 0;
	}

	public bool isTypeClothe()
	{
		return false;
	}

	public bool isTypeAdorn()
	{
		return false;
	}

	public bool isTypeStack()
	{
		return false;
	}

	public bool isTypeCrystal()
	{
		return false;
	}

	public bool isTypeWeapon()
	{
		return false;
	}

	public bool isItemClass0()
	{
		return false;
	}

	public bool isItemClass1()
	{
		return false;
	}

	public bool isItemClass2()
	{
		return false;
	}

	public bool isItemClass3()
	{
		return false;
	}

	public bool isItemClass4()
	{
		return false;
	}

	public bool isItemClass5()
	{
		return false;
	}

	public bool isItemClass6()
	{
		return false;
	}

	public bool isNewitem()
	{
		return false;
	}
}
