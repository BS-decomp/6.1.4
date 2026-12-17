using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour265 : MonoBehaviour
{
	[Serializable]
	public class Weapon
	{
		[Class189]
		public int weapon;

		public CryptoInt money;
	}

	public Weapon[] arrayOfWeapon1;

	public MonoBehaviour419 monoBehaviour419_131;

	public MonoBehaviour183 monoBehaviour183_58;

	public int number554;

	private static MonoBehaviour419 monoBehaviour419_132;

	private static CryptoInt cryptoInt18 = CryptoInt.Method00074(800);

	public static int NumberProp75
	{
		get
		{
			return Method04977();
		}
		set
		{
			Method04975(value);
		}
	}

	[SpecialName]
	public static void Method04974(int number2234)
	{
		cryptoInt18 = CryptoInt.Method00074(number2234);
		cryptoInt18 = CryptoInt.Method00074(Mathf.Clamp(CryptoInt.Method00074(cryptoInt18), MonoBehaviour403.int0, MonoBehaviour403.int15000));
		monoBehaviour419_132.Method03820("LookTime" + cryptoInt18.Method00089("Display"));
	}

	public static void Method04975(int number2235)
	{
		cryptoInt18 = CryptoInt.Method00074(number2235);
		cryptoInt18 = CryptoInt.Method00074(Mathf.Clamp(CryptoInt.Method00074(cryptoInt18), MonoBehaviour403.int0, MonoBehaviour403.int15000));
		monoBehaviour419_132.Method03820("$ " + cryptoInt18.Method00089("n0"));
	}

	public void Left()
	{
		number554--;
		if (number554 < 0)
		{
			number554 = arrayOfWeapon1.Length - 1;
		}
		Method04860();
	}

	private void Method04860()
	{
		WeaponData weaponData = MonoBehaviour096.Method00499(arrayOfWeapon1[number554].weapon);
		WeaponSkinData weaponSkinData = MonoBehaviour096.Method01528(CryptoInt.Method00074(weaponData.ID), MonoBehaviour047.Method01519(CryptoInt.Method00074(weaponData.ID)));
		monoBehaviour419_131.Method03820(CryptoString.Method00074(weaponData.Name) + "  |  $" + arrayOfWeapon1[number554].money);
		monoBehaviour183_58.Method03622(string.Concat(weaponData.ID, "-", weaponSkinData.ID));
		monoBehaviour183_58.Method03192((int)GameSettings.instance.WeaponsCaseSize[CryptoInt.Method00074(weaponData.ID) - 1].x);
		monoBehaviour183_58.Method05119((int)GameSettings.instance.WeaponsCaseSize[CryptoInt.Method00074(weaponData.ID) - 1].y);
	}

	[SpecialName]
	public static int Method04976()
	{
		return CryptoInt.Method00074(cryptoInt18);
	}

	public static int Method04977()
	{
		return CryptoInt.Method00074(cryptoInt18);
	}

	public static void Method04978(bool flag1110)
	{
		if (monoBehaviour419_132 == null)
		{
			monoBehaviour419_132 = MonoBehaviour193.Method00607<MonoBehaviour419>("Had to lookup view that wasn't in photonViewList: ");
		}
		monoBehaviour419_132.Method00901().SetActive(flag1110);
	}

	public static void Method04979(bool flag1111)
	{
		if (monoBehaviour419_132 == null)
		{
			monoBehaviour419_132 = MonoBehaviour193.Method00607<MonoBehaviour419>("XPgGMA==");
		}
		monoBehaviour419_132.Method00901().SetActive(flag1111);
	}

	public void Method04980()
	{
		if (CryptoInt.Method00074(arrayOfWeapon1[number554].money) > Method04981())
		{
			MonoBehaviour067.Method00549(Class214.Method00607("RPC can't be sent to target PhotonPlayer being null! Did not send \"", false));
			return;
		}
		if (arrayOfWeapon1[number554].weapon == CryptoInt.Method00074(MonoBehaviour025.monoBehaviour025_3.monoBehaviour408_1.Method00499(MonoBehaviour096.Method02524(arrayOfWeapon1[number554].weapon).Type).ID) && MonoBehaviour025.monoBehaviour025_3.monoBehaviour408_1.Method00499(MonoBehaviour096.Method02521(arrayOfWeapon1[number554].weapon).Type).Enabled)
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Tv8YJ78LhMEdYZF1", false));
			return;
		}
		Method04975(Method04977() - CryptoInt.Method00074(arrayOfWeapon1[number554].money));
		WeaponData weaponData = MonoBehaviour096.Method02521(arrayOfWeapon1[number554].weapon);
		MonoBehaviour096.Method02518(arrayOfWeapon1[number554].weapon);
		MonoBehaviour309.Method01085().monoBehaviour408_1.Method05055(weaponData.Type);
		MonoBehaviour025.monoBehaviour025_3.monoBehaviour408_1.Method00482(weaponData.Type, false);
		Method04860();
	}

	private void Start()
	{
		number554 = 0;
		Method04860();
	}

	public void Buy()
	{
		if (CryptoInt.Method00074(arrayOfWeapon1[number554].money) > Method04977())
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Not enough money"));
			return;
		}
		if (arrayOfWeapon1[number554].weapon == CryptoInt.Method00074(MonoBehaviour025.monoBehaviour025_3.monoBehaviour408_1.Method00499(MonoBehaviour096.Method00499(arrayOfWeapon1[number554].weapon).Type).ID) && MonoBehaviour025.monoBehaviour025_3.monoBehaviour408_1.Method00499(MonoBehaviour096.Method00499(arrayOfWeapon1[number554].weapon).Type).Enabled)
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Already available"));
			return;
		}
		Method04975(Method04977() - CryptoInt.Method00074(arrayOfWeapon1[number554].money));
		WeaponData weaponData = MonoBehaviour096.Method00499(arrayOfWeapon1[number554].weapon);
		MonoBehaviour096.Method02528(arrayOfWeapon1[number554].weapon);
		MonoBehaviour309.Method01085().monoBehaviour408_1.Method05055(weaponData.Type);
		MonoBehaviour025.monoBehaviour025_3.monoBehaviour408_1.Method00482(weaponData.Type, true);
		Method04860();
	}

	public static void Method01023(bool flag1112)
	{
		if (monoBehaviour419_132 == null)
		{
			monoBehaviour419_132 = MonoBehaviour193.Method00607<MonoBehaviour419>("MoneyLabel");
		}
		monoBehaviour419_132.Method00901().SetActive(flag1112);
	}

	public void Right()
	{
		number554++;
		if (number554 > arrayOfWeapon1.Length - 1)
		{
			number554 = 0;
		}
		Method04860();
	}

	[SpecialName]
	public static int Method04981()
	{
		return CryptoInt.Method00074(cryptoInt18);
	}
}
