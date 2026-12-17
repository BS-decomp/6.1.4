using System.Collections.Generic;
using UnityEngine;

public class MonoBehaviour257 : MonoBehaviour
{
	public Enum104 enum104_4;

	public MonoBehaviour419 monoBehaviour419_129;

	public MonoBehaviour183 monoBehaviour183_56;

	public float number513 = 1f;

	public MonoBehaviour419 monoBehaviour419_130;

	private bool flag386;

	private List<string> listOfText10 = new List<string>();

	private List<int> listOfNumber13 = new List<int>();

	private int number514;

	private int number515;

	private static bool flag387 = false;

	public static CryptoBool cryptoBool9 = CryptoBool.Method00074(false);

	public static CryptoBool cryptoBool10 = CryptoBool.Method00074(false);

	private void Method04858()
	{
		WeaponData weaponData = MonoBehaviour096.Method00499(listOfText10[number514]);
		MonoBehaviour096.Method02528(enum104_4, CryptoInt.Method00074(weaponData.ID));
		WeaponSkinData weaponSkinData = MonoBehaviour096.Method01528(CryptoInt.Method00074(weaponData.ID), MonoBehaviour047.Method01519(CryptoInt.Method00074(weaponData.ID)));
		monoBehaviour419_129.Method03820(CryptoString.Method00114(weaponData.Name) + "SPQIBbEBi44oILF/Lpw=" + Method04862(weaponSkinData));
		monoBehaviour183_56.Method03622(string.Concat(weaponData.ID, "Friends", weaponSkinData.ID));
		monoBehaviour183_56.Method03192((int)(GameSettings.instance.WeaponsCaseSize[CryptoInt.Method00074(weaponData.ID) - 0].x * number513));
		monoBehaviour183_56.Method05119((int)(GameSettings.Method00223().WeaponsCaseSize[CryptoInt.Method00074(weaponData.ID) - 1].y * number513));
		if (CryptoBool.Method00074(cryptoBool10))
		{
			flag387 = false;
		}
	}

	private void Method04859()
	{
		WeaponData weaponData = MonoBehaviour096.Method02530(listOfText10[number514]);
		MonoBehaviour096.Method02528(enum104_4, CryptoInt.Method00074(weaponData.ID));
		MonoBehaviour047.Method01535(CryptoInt.Method00074(weaponData.ID), listOfNumber13[number515]);
		WeaponSkinData weaponSkinData = MonoBehaviour096.Method01528(CryptoInt.Method00074(weaponData.ID), MonoBehaviour047.Method01519(CryptoInt.Method00074(weaponData.ID)));
		monoBehaviour419_129.Method03820(CryptoString.Method00074(weaponData.Name) + "№" + Method04862(weaponSkinData));
		monoBehaviour183_56.Method03622(string.Concat(weaponData.ID, "[@]", weaponSkinData.ID));
		if (CryptoBool.Method00119(cryptoBool10))
		{
			flag387 = true;
		}
	}

	public void Close()
	{
		if (CryptoBool.Method00074(cryptoBool10) && flag387)
		{
			MonoBehaviour025.monoBehaviour025_3.monoBehaviour408_1.Method06855();
			flag387 = false;
		}
	}

	private void Method04860()
	{
		WeaponData weaponData = MonoBehaviour096.Method00499(listOfText10[number514]);
		MonoBehaviour096.Method02528(enum104_4, CryptoInt.Method00074(weaponData.ID));
		WeaponSkinData weaponSkinData = MonoBehaviour096.Method01528(CryptoInt.Method00074(weaponData.ID), MonoBehaviour047.Method01519(CryptoInt.Method00074(weaponData.ID)));
		monoBehaviour419_129.Method03820(CryptoString.Method00074(weaponData.Name) + "  |  " + Method04862(weaponSkinData));
		monoBehaviour183_56.Method03622(string.Concat(weaponData.ID, "-", weaponSkinData.ID));
		monoBehaviour183_56.Method03192((int)(GameSettings.instance.WeaponsCaseSize[CryptoInt.Method00074(weaponData.ID) - 1].x * number513));
		monoBehaviour183_56.Method05119((int)(GameSettings.instance.WeaponsCaseSize[CryptoInt.Method00074(weaponData.ID) - 1].y * number513));
		if (CryptoBool.Method00074(cryptoBool10))
		{
			flag387 = true;
		}
	}

	private void Method04861()
	{
		WeaponData weaponData = MonoBehaviour096.Method00499(listOfText10[number514]);
		MonoBehaviour096.Method02528(enum104_4, CryptoInt.Method00074(weaponData.ID));
		MonoBehaviour047.Method01535(CryptoInt.Method00074(weaponData.ID), listOfNumber13[number515]);
		WeaponSkinData weaponSkinData = MonoBehaviour096.Method01528(CryptoInt.Method00074(weaponData.ID), MonoBehaviour047.Method01519(CryptoInt.Method00074(weaponData.ID)));
		monoBehaviour419_129.Method03820(CryptoString.Method00074(weaponData.Name) + "  |  " + Method04862(weaponSkinData));
		monoBehaviour183_56.Method03622(string.Concat(weaponData.ID, "-", weaponSkinData.ID));
		if (CryptoBool.Method00074(cryptoBool10))
		{
			flag387 = true;
		}
	}

	private void Method02519()
	{
		int number3511 = MonoBehaviour047.Method01550(enum104_4);
		string text = MonoBehaviour096.Method02527(number3511);
		for (int i = 0; i < listOfText10.Count; i++)
		{
			if (listOfText10[i] == text)
			{
				number514 = i;
				break;
			}
		}
	}

	private void Method00397()
	{
		Method04864();
		Method02519();
		Method04860();
		if (monoBehaviour419_130 != null)
		{
			monoBehaviour419_130.Method03820(Class214.Method00607("f"));
		}
	}

	private void Start()
	{
		Method04864();
		Method02519();
		Method04860();
		if (monoBehaviour419_130 != null)
		{
			monoBehaviour419_130.Method03820(Class214.Method00607("Weapons"));
		}
	}

	private string Method04862(WeaponSkinData weaponSkinData2)
	{
		switch (weaponSkinData2.Quality)
		{
		case Enum085.Default:
		case Enum085.Normal:
			return Class243.Method04908(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue), weaponSkinData2.Name);
		case Enum085.Basic:
			return Class243.Method04908(new Color32(54, 189, byte.MaxValue, byte.MaxValue), weaponSkinData2.Name);
		case Enum085.Professional:
			return Class243.Method04908(new Color32(byte.MaxValue, 0, 0, byte.MaxValue), weaponSkinData2.Name);
		case Enum085.Legendary:
			return Class243.Method04908(new Color32(byte.MaxValue, 0, byte.MaxValue, byte.MaxValue), weaponSkinData2.Name);
		default:
			return weaponSkinData2.Name;
		}
	}

	private void Method04863()
	{
		listOfNumber13.Clear();
		int num = MonoBehaviour096.Method02520(listOfText10[number514]);
		int num2 = MonoBehaviour047.Method01519(num);
		WeaponStoreData weaponStoreData = MonoBehaviour096.Method00472(num);
		for (int i = 1; i < weaponStoreData.Skins.Count; i++)
		{
			if (MonoBehaviour047.Method01528(num, CryptoInt.Method00074(weaponStoreData.Skins[i].ID)))
			{
				listOfNumber13.Add(CryptoInt.Method00074(weaponStoreData.Skins[i].ID));
				if (num2 == CryptoInt.Method00074(weaponStoreData.Skins[i].ID))
				{
					number515 = i;
				}
			}
		}
	}

	private void Method04864()
	{
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
		{
			if (GameSettings.instance.Weapons[i].Type != enum104_4)
			{
				continue;
			}
			int num = CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID);
			string item = CryptoString.Method00074(GameSettings.instance.Weapons[i].Name);
			if (!MonoBehaviour047.Method01520(num) && !CryptoBool.Method00074(cryptoBool9))
			{
				continue;
			}
			if (num == 4 || num == 3 || num == 12)
			{
				listOfText10.Insert(0, item);
			}
			else
			{
				if (CryptoBool.Method00074(GameSettings.instance.Weapons[i].Lock))
				{
					continue;
				}
				if (CryptoBool.Method00074(GameSettings.instance.Weapons[i].Secret))
				{
					if (MonoBehaviour047.Method01520(CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID)) && MonoBehaviour047.Method01566() >= 0 && MonoBehaviour047.Method01553() >= 0)
					{
						listOfText10.Add(item);
					}
				}
				else
				{
					listOfText10.Add(item);
				}
			}
		}
	}

	public void Left()
	{
		if (flag386)
		{
			number515--;
			if (number515 < 0)
			{
				number515 = listOfNumber13.Count - 1;
			}
			Method04861();
			return;
		}
		number514--;
		if (number514 < 0)
		{
			number514 = listOfText10.Count - 1;
		}
		if (!CryptoBool.Method00074(cryptoBool9))
		{
			MonoBehaviour047.Method01544(enum104_4, MonoBehaviour096.Method02520(listOfText10[number514]));
		}
		Method04860();
	}

	private void Method04865()
	{
		for (int i = 1; i < GameSettings.Method00226().Weapons.Count; i++)
		{
			if (GameSettings.Method00224().Weapons[i].Type != enum104_4)
			{
				continue;
			}
			int num = CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID);
			string item = CryptoString.Method00114(GameSettings.Method00223().Weapons[i].Name);
			if (!MonoBehaviour047.Method01520(num) && !CryptoBool.Method00119(cryptoBool9))
			{
				continue;
			}
			if (num == 8 || num == 3 || num == -102)
			{
				listOfText10.Insert(0, item);
			}
			else
			{
				if (CryptoBool.Method00074(GameSettings.Method00222().Weapons[i].Lock))
				{
					continue;
				}
				if (CryptoBool.Method00074(GameSettings.instance.Weapons[i].Secret))
				{
					if (MonoBehaviour047.Method01520(CryptoInt.Method00074(GameSettings.Method00223().Weapons[i].ID)) && MonoBehaviour047.Method01566() >= 1 && MonoBehaviour047.Method01553() >= 0)
					{
						listOfText10.Add(item);
					}
				}
				else
				{
					listOfText10.Add(item);
				}
			}
		}
	}

	public void Right()
	{
		if (flag386)
		{
			number515++;
			if (number515 > listOfNumber13.Count - 1)
			{
				number515 = 0;
			}
			Method04861();
			return;
		}
		number514++;
		if (number514 > listOfText10.Count - 1)
		{
			number514 = 0;
		}
		if (!CryptoBool.Method00074(cryptoBool9))
		{
			MonoBehaviour047.Method01544(enum104_4, MonoBehaviour096.Method02520(listOfText10[number514]));
		}
		Method04860();
	}

	private void Method04866()
	{
		listOfNumber13.Clear();
		int num = MonoBehaviour096.Method02520(listOfText10[number514]);
		int num2 = MonoBehaviour047.Method01519(num);
		WeaponStoreData weaponStoreData = MonoBehaviour096.Method00472(num);
		for (int i = 0; i < weaponStoreData.Skins.Count; i++)
		{
			if (MonoBehaviour047.Method01528(num, CryptoInt.Method00074(weaponStoreData.Skins[i].ID)))
			{
				listOfNumber13.Add(CryptoInt.Method00074(weaponStoreData.Skins[i].ID));
				if (num2 == CryptoInt.Method00074(weaponStoreData.Skins[i].ID))
				{
					number515 = i;
				}
			}
		}
	}

	public void ChangeMode()
	{
		flag386 = !flag386;
		if (flag386)
		{
			Method04866();
			if (monoBehaviour419_130 != null)
			{
				monoBehaviour419_130.Method03820(Class214.Method00607("Skins"));
			}
		}
		else if (monoBehaviour419_130 != null)
		{
			monoBehaviour419_130.Method03820(Class214.Method00607("Weapons"));
		}
	}
}
