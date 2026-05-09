using System;
using System.Runtime.CompilerServices;

public abstract class Auto
{
	public class Actions
	{
		public static bool reMap;

		public static bool isBuff;

		public static bool TanSatMapTrong;

		public static bool ChuyenMapHetBoss;

		public static bool AttackParty;

		public static bool isDieMP;

		public static bool isTinhAnh;

		public static bool isThuLinh;

		static Actions()
		{
		}
	}

	public int xMob;

	public int yMob;

	public int jdField_c_of_type_Int;

	public int jdField_d_of_type_Int;

	public static MyVector Quai;

	public static MyVector Nguoi;

	public Auto T;

	public long timeWaitHS;

	public static bool isHoiSinh;

	public int mapID;

	public int zoneID;

	public long timecall;

	public long timeUseHp;

	protected event EventHandler e
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public abstract void Run();

	protected void UseAuto()
	{
	}

	public static bool isDie(Char @char)
	{
		return false;
	}

	protected void c(Mob paramMob)
	{
	}

	static Auto()
	{
	}

	protected Mob mobMobFirst(int X, int Y, int templateID = -1, int mobID = -1)
	{
		return null;
	}

	protected Mob Fight(int templateId, int mobID)
	{
		return null;
	}

	protected void EndMob()
	{
	}

	protected void Attack(int templateId, int mobID)
	{
	}

	protected void Q(Mob mob)
	{
	}

	protected void Hoisinh(bool isWait)
	{
	}

	protected bool containFan()
	{
		return false;
	}

	protected void Default()
	{
	}

	protected void RandomZone()
	{
	}

	protected void Go(int mapID, int zone = -1, int cx = -1, int cy = -1)
	{
	}

	protected void ChuyenKhu(int zoneID)
	{
	}

	public void Update()
	{
	}

	protected void Check(int templateId, int mobID)
	{
	}

	public void PickItemNv()
	{
	}

	public void PickDa()
	{
	}
}
