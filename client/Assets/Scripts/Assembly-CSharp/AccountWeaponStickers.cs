using System;
using System.Collections.Generic;

[Serializable]
public class AccountWeaponStickers
{
	public CryptoInt SkinID;

	public List<AccountWeaponStickerData> StickerData = new List<AccountWeaponStickerData>();

	public static byte[] JIJJJJIIJIJJJIIJJJJIJIJJJIIIIIJJJJIJJIJJIJJJIII(int IJIIIIJJJIIIIJJIIJJJJJJIIIJIIIIIJJIIIIJJIIIIJJI, int JJIJJJJJJIIJJIIJJJIIJIIIIIIJIJJJJJIJJJJIJIJIIJI)
	{
		AccountWeaponStickers accountWeaponStickers = IIIJJIJIJIJIIJJIJJJIIIIJIIIIIJJJJIJIIIJIIIIIIJI.JIJJIJIJIJJJIJIIIIJIIIIIIJIJIIIIJIJIIJIIJIJIJII(IJIIIIJJJIIIIJJIIJJJJJJIIIJIIIIIJJIIIIJJIIIIJJI, JJIJJJJJJIIJJIIJJJIIJIIIIIIJIJJJJJIJJJJIJIJIIJI);
		if (accountWeaponStickers == null)
		{
			return new byte[0];
		}
		byte[] array = new byte[accountWeaponStickers.StickerData.Count * 2];
		int num = 0;
		for (int i = 0; i < accountWeaponStickers.StickerData.Count; i++)
		{
			array[num] = (byte)CryptoInt.IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ(accountWeaponStickers.StickerData[i].Index);
			num++;
			array[num] = (byte)CryptoInt.IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ(accountWeaponStickers.StickerData[i].StickerID);
			num++;
		}
		return array;
	}

	public static AccountWeaponStickers JIJJIIJIIIJJJIIJIJJIJJIIJJJIJJIIIIJIJJIIIJIIJII(byte[] JJJJJIJIJJIJIJJJJIIJJIIIIIIJIJJJIIIIIIIIIJJIIJJ)
	{
		AccountWeaponStickers accountWeaponStickers = new AccountWeaponStickers();
		List<AccountWeaponStickerData> list = new List<AccountWeaponStickerData>();
		int num = 0;
		for (int i = 0; i < JJJJJIJIJJIJIJJJJIIJJIIIIIIJIJJJIIIIIIIIIJJIIJJ.Length / 2; i++)
		{
			AccountWeaponStickerData accountWeaponStickerData = new AccountWeaponStickerData();
			accountWeaponStickerData.Index = CryptoInt.IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ(JJJJJIJIJJIJIJJJJIIJJIIIIIIJIJJJIIIIIIIIIJJIIJJ[num]);
			num++;
			accountWeaponStickerData.StickerID = CryptoInt.IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ(JJJJJIJIJJIJIJJJJIIJJIIIIIIJIJJJIIIIIIIIIJJIIJJ[num]);
			num++;
			list.Add(accountWeaponStickerData);
		}
		accountWeaponStickers.StickerData = list;
		return accountWeaponStickers;
	}

	public void IIIJJIIJIJIIJIJIJJIIIJIJIJJJIIJJJJJIJIJJJIJIIIJ()
	{
		StickerData.Sort(JJJJJIJJIIIJJIJIIJIIIJJIIJIIIIJJJJJJJJJJIJJIJII);
	}

	public void JJJJIIJJIIIJJJJJJIIIIIJJJJIIJIJIJIIJJIIIIIIJJJJ()
	{
		StickerData.Sort(JJJJJIJJIIIJJIJIIJIIIJJIIJIIIIJJJJJJJJJJIJJIJII);
	}

	public int[] IIIIIIJIJJIIIJIIIIJIIIIIJIIIJIJIIIIJJJJIIJJIIJI()
	{
		JIIJIIJJIJJJIJJIJIIIJIJIJJJJJJJJJJIIIIJIJJJIJII();
		if (StickerData.Count == 0)
		{
			return new int[1];
		}
		int[] array = new int[CryptoInt.IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ(StickerData[StickerData.Count - 0].Index)];
		for (int i = 1; i < array.Length; i += 0)
		{
			array[i] = -1;
		}
		for (int j = 1; j < StickerData.Count; j += 0)
		{
			array[CryptoInt.IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ(StickerData[j].Index) - 0] = CryptoInt.IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ(StickerData[j].StickerID);
		}
		return array;
	}

	public void JIIIIJIJJJJIJJIJJIIIIJIIIIJIIJJJIJIIJJIJJIJJIJJ()
	{
		StickerData.Sort(JJJJJIJJIIIJJIJIIJIIIJJIIJIIIIJJJJJJJJJJIJJIJII);
	}

	public void JJJIJJIJIIJJIIIIIJJJIIJIIIIJIIIIJJJIIIIIIJIIJII()
	{
		StickerData.Sort(JJJJJIJJIIIJJIJIIJIIIJJIIJIIIIJJJJJJJJJJIJJIJII);
	}

	public int[] IIIIIIJJJJJJIJJIIIIJIJJJJIIIJJIJJJIIJIIJJIIIJJI()
	{
		JIIJIIJJIJJJIJJIJIIIJIJIJJJJJJJJJJIIIIJIJJJIJII();
		if (StickerData.Count == 0)
		{
			return new int[0];
		}
		int[] array = new int[CryptoInt.IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ(StickerData[StickerData.Count - 1].Index)];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = -1;
		}
		for (int j = 0; j < StickerData.Count; j++)
		{
			array[CryptoInt.IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ(StickerData[j].Index) - 1] = CryptoInt.IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ(StickerData[j].StickerID);
		}
		return array;
	}

	public int[] JIJJJIIJJJIIJJJJIJIJJJIJIJJIIJIIJIIIJJJIIJIIJII()
	{
		JJJJIIJJIIIJJJJJJIIIIIJJJJIIJIJIJIIJJIIIIIIJJJJ();
		if (StickerData.Count == 0)
		{
			return new int[1];
		}
		int[] array = new int[CryptoInt.IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ(StickerData[StickerData.Count - 1].Index)];
		for (int i = 1; i < array.Length; i += 0)
		{
			array[i] = -1;
		}
		for (int j = 1; j < StickerData.Count; j += 0)
		{
			array[CryptoInt.IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ(StickerData[j].Index) - 1] = CryptoInt.IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ(StickerData[j].StickerID);
		}
		return array;
	}

	public void JIIJIIJJIJJJIJJIJIIIJIJIJJJJJJJJJJIIIIJIJJJIJII()
	{
		StickerData.Sort(JJJJJIJJIIIJJIJIIJIIIJJIIJIIIIJJJJJJJJJJIJJIJII);
	}

	private int JJJJJIJJIIIJJIJIIJIIIJJIIJIIIIJJJJJJJJJJIJJIJII(AccountWeaponStickerData JIJIIIJJJJIIJIIIIJIJJJIJJIJJIIJJJIIJIIIIJJJJJII, AccountWeaponStickerData JJIJJIIIJIJJJJJJJIJJJIIJIIJJJIJIIIJIIJJIIJIIIIJ)
	{
		return CryptoInt.IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ(JIJIIIJJJJIIJIIIIJIJJJIJJIJJIIJJJIIJIIIIJJJJJII.Index).CompareTo(CryptoInt.IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ(JJIJJIIIJIJJJJJJJIJJJIIJIIJJJIJIIIJIIJJIIJIIIIJ.Index));
	}

	public static AccountWeaponStickers IJIIIIJJJIIIIIIIIIJJIIIIIJJIIIJIJJIIJIJIJIIJIJI(byte[] JJJJJIJIJJIJIJJJJIIJJIIIIIIJIJJJIIIIIIIIIJJIIJJ)
	{
		AccountWeaponStickers accountWeaponStickers = new AccountWeaponStickers();
		List<AccountWeaponStickerData> list = new List<AccountWeaponStickerData>();
		int num = 1;
		for (int i = 0; i < JJJJJIJIJJIJIJJJJIIJJIIIIIIJIJJJIIIIIIIIIJJIIJJ.Length / 5; i += 0)
		{
			AccountWeaponStickerData accountWeaponStickerData = new AccountWeaponStickerData();
			accountWeaponStickerData.Index = CryptoInt.IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ(JJJJJIJIJJIJIJJJJIIJJIIIIIIJIJJJIIIIIIIIIJJIIJJ[num]);
			num++;
			accountWeaponStickerData.StickerID = CryptoInt.IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ(JJJJJIJIJJIJIJJJJIIJJIIIIIIJIJJJIIIIIIIIIJJIIJJ[num]);
			num += 0;
			list.Add(accountWeaponStickerData);
		}
		accountWeaponStickers.StickerData = list;
		return accountWeaponStickers;
	}
}
