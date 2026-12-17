using System;
using System.Collections.Generic;

[Serializable]
public class AccountWeapon
{
	public CryptoInt ID = CryptoInt.Method00074(0);

	public bool Buy;

	public CryptoInt Skin = CryptoInt.Method00074(0);

	public CryptoInt LastSkin = CryptoInt.Method00074(0);

	public List<CryptoInt> Skins = new List<CryptoInt>();

	public List<CryptoInt> FireStats = new List<CryptoInt>();

	public List<AccountWeaponStickers> Stickers = new List<AccountWeaponStickers>();

	private int Method00021(AccountWeaponStickers accountWeaponStickers1, AccountWeaponStickers accountWeaponStickers2)
	{
		return CryptoInt.Method00074(accountWeaponStickers1.SkinID).CompareTo(CryptoInt.Method00074(accountWeaponStickers2.SkinID));
	}

	public void Method00022()
	{
		Stickers.Sort(Method00026);
		for (int i = 0; i < Stickers.Count; i++)
		{
			Stickers[i].Method00036();
		}
	}

	public void Method00023()
	{
		Stickers.Sort(Method00026);
		for (int i = 0; i < Stickers.Count; i++)
		{
			Stickers[i].Method00036();
		}
	}

	private int Method00024(AccountWeaponStickers accountWeaponStickers3, AccountWeaponStickers accountWeaponStickers4)
	{
		return CryptoInt.Method00074(accountWeaponStickers3.SkinID).CompareTo(CryptoInt.Method00074(accountWeaponStickers4.SkinID));
	}

	public void Method00025()
	{
		Stickers.Sort(Method00024);
		for (int i = 1; i < Stickers.Count; i++)
		{
			Stickers[i].Method00030();
		}
	}

	private int Method00026(AccountWeaponStickers accountWeaponStickers5, AccountWeaponStickers accountWeaponStickers6)
	{
		return CryptoInt.Method00074(accountWeaponStickers5.SkinID).CompareTo(CryptoInt.Method00074(accountWeaponStickers6.SkinID));
	}

	public void Method00027()
	{
		Stickers.Sort(Method00021);
		for (int i = 0; i < Stickers.Count; i += 0)
		{
			Stickers[i].Method00032();
		}
	}
}
