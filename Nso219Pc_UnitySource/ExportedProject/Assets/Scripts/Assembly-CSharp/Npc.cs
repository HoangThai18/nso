public class Npc : Char
{
	public const sbyte BINH_KHI = 0;

	public const sbyte PHONG_CU = 1;

	public const sbyte TRANG_SUC = 2;

	public const sbyte DUOC_PHAM = 3;

	public const sbyte TAP_HOA = 4;

	public const sbyte THU_KHO = 5;

	public const sbyte DA_LUYEN = 6;

	public const sbyte XA_PHU_LANG = 7;

	public const sbyte XA_PHU_TRUONG = 8;

	public const sbyte CHU_NHIEM_HOA = 9;

	public const sbyte CHU_NHIEM_THUY = 10;

	public const sbyte CHU_NHIEM_GIO = 11;

	public const sbyte TRUONG_LANG_TONE = 12;

	public const sbyte KHU_VUC = 13;

	public const sbyte GIAO_THU_1 = 14;

	public const sbyte GIAO_THU_2 = 15;

	public const sbyte GIAO_THU_3 = 16;

	public const sbyte CHAU_BA_REI = 17;

	public const sbyte TRUONG_LANG_CHAI = 18;

	public const sbyte TRUONG_LANG_KOJIN = 19;

	public const sbyte TRUONG_LANG_CHAKUMI = 20;

	public const sbyte TRUONG_LANG_ECHIGO = 21;

	public const sbyte TRUONG_LANG_SANZU = 22;

	public const sbyte TRUONG_LANG_OSHIN = 23;

	public const sbyte TIEN_TRANG = 24;

	public const sbyte DAU_TRUONG = 25;

	public const sbyte THUONG_NHAN = 26;

	public const sbyte TRU_CO_QUAN = 27;

	public const sbyte KY_TRAN = 28;

	public NpcTemplate template;

	public int npcId;

	public bool isFocus;

	public static NpcTemplate[] arrNpcTemplate;

	public int sys;

	public Npc(int npcId, int status, int cx, int cy, int templateId)
	{
	}

	public static void clearEffTask()
	{
	}

	public override void update()
	{
	}

	public void paintHead(mGraphics g)
	{
	}

	public override void paint(mGraphics g)
	{
	}

	public void hide()
	{
	}
}
