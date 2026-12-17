using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour214 : MonoBehaviour
{
	public MonoBehaviour416 monoBehaviour416_18;

	public MonoBehaviour419 monoBehaviour419_116;

	public MonoBehaviour419 monoBehaviour419_117;

	public MonoBehaviour419 monoBehaviour419_118;

	public MonoBehaviour250 monoBehaviour250_18;

	public MonoBehaviour183 monoBehaviour183_38;

	public MonoBehaviour250 monoBehaviour250_19;

	public float number427 = 1f;

	private Dictionary<int, int> dictionary64 = new Dictionary<int, int>();

	private Dictionary<int, int> dictionary65 = new Dictionary<int, int>();

	private Dictionary<int, int> dictionary66 = new Dictionary<int, int>();

	private Dictionary<int, int> dictionary67 = new Dictionary<int, int>();

	private Dictionary<int, int> dictionary68 = new Dictionary<int, int>();

	private Dictionary<int, int> dictionary69 = new Dictionary<int, int>();

	private int number428;

	private static MonoBehaviour214 monoBehaviour214_1;

	[CompilerGenerated]
	private static TimerManager.Callback callback144;

	[CompilerGenerated]
	private static TimerManager.Callback callback145;

	public static void Method04283(int number2039, int number2040)
	{
		if (monoBehaviour214_1.dictionary66.ContainsKey(number2039))
		{
			Dictionary<int, int> dictionary171;
			Dictionary<int, int> dictionary = (dictionary171 = monoBehaviour214_1.dictionary66);
			int key2;
			int key = (key2 = number2039);
			key2 = dictionary171[key2];
			dictionary[key] = key2 + number2040;
			Dictionary<int, int> dictionary172;
			Dictionary<int, int> dictionary2 = (dictionary172 = monoBehaviour214_1.dictionary67);
			int key3 = (key2 = number2039);
			key2 = dictionary172[key2];
			dictionary2[key3] = key2 + 1;
		}
		else
		{
			monoBehaviour214_1.dictionary66.Add(number2039, number2040);
			monoBehaviour214_1.dictionary67.Add(number2039, 1);
		}
	}

	public static void Method00549(Struct016 struct016_41)
	{
		if (!struct016_41.Method02985() || struct016_41.number291 == 46)
		{
			return;
		}
		Method04296(struct016_41.number293);
		TimerManager.Cancel(monoBehaviour214_1.number428);
		monoBehaviour214_1.monoBehaviour416_18.Method00901().SetActive(true);
		monoBehaviour214_1.monoBehaviour416_18.Method00912(0f);
		MonoBehaviour184.Method00582(monoBehaviour214_1.monoBehaviour416_18.Method00901(), 0.2f, 1f);
		Class012 class012_196 = Class012.Method00589(struct016_41.number293);
		monoBehaviour214_1.monoBehaviour419_116.Method03820(class012_196.Method00596());
		monoBehaviour214_1.monoBehaviour250_18.Method00901().SetActive(struct016_41.flag197);
		monoBehaviour214_1.Method04287(struct016_41);
		int num = 0;
		int number3462 = 0;
		int num2 = 0;
		int jJJIJIIIJJIIJIJJJIIIIIJJJIJJJJIJJIJIJJIJJJJIJJI2 = 0;
		if (monoBehaviour214_1.dictionary66.ContainsKey(struct016_41.number293))
		{
			num = monoBehaviour214_1.dictionary66[struct016_41.number293];
			number3462 = monoBehaviour214_1.dictionary67[struct016_41.number293];
		}
		if (monoBehaviour214_1.dictionary68.ContainsKey(struct016_41.number293))
		{
			num2 = monoBehaviour214_1.dictionary68[struct016_41.number293];
			jJJIJIIIJJIIJIJJJIIIIIJJJIJJJJIJJIJIJJIJJJJIJJI2 = monoBehaviour214_1.dictionary69[struct016_41.number293];
		}
		monoBehaviour214_1.monoBehaviour419_118.Method03820(num + " " + Class214.Method00607("Damage taken").ToLower() + " | " + Class137.Method00607(number3462) + " " + Class214.Method00607("Hits").ToLower() + "\n" + num2 + " " + Class214.Method00607("Damage given").ToLower() + " | " + Class137.Method00607(jJJIJIIIJJIIJIJJJIIIIIJJJIJJJJIJJIJIJJIJJJJIJJI2) + " " + Class214.Method00607("Hits").ToLower());
		if (Class198.flag317)
		{
			monoBehaviour214_1.monoBehaviour250_19.Method02411(Class331.Method00607(class012_196.Method05809()));
		}
		else
		{
			monoBehaviour214_1.monoBehaviour250_19.Method02411(GameSettings.instance.NoAvatarTexture);
		}
		monoBehaviour214_1.number428 = TimerManager.In(3f, () =>
		{
			MonoBehaviour184.Method00582(monoBehaviour214_1.monoBehaviour416_18.Method00901(), 0.2f, 0f);
			TimerManager.In(0.2f, () =>
			{
				monoBehaviour214_1.monoBehaviour416_18.Method00901().SetActive(false);
			});
		});
	}

	private Color Method04284(Enum085 enum085_2)
	{
		switch (enum085_2)
		{
		case Enum085.Default:
		case Enum085.Normal:
			return new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		case Enum085.Basic:
			return new Color32(54, 189, byte.MaxValue, byte.MaxValue);
		case Enum085.Professional:
			return new Color32(byte.MaxValue, 0, 0, byte.MaxValue);
		case Enum085.Legendary:
			return new Color32(byte.MaxValue, 0, byte.MaxValue, byte.MaxValue);
		default:
			return Color.white;
		}
	}

	public static void Method04285()
	{
		monoBehaviour214_1.dictionary66.Clear();
		monoBehaviour214_1.dictionary67.Clear();
	}

	public static void Method04286()
	{
		monoBehaviour214_1.dictionary68.Clear();
		monoBehaviour214_1.dictionary69.Clear();
	}

	public static void Method04286(int number2041)
	{
		if (monoBehaviour214_1.dictionary68.ContainsKey(number2041))
		{
			monoBehaviour214_1.dictionary68[number2041] = 0;
			monoBehaviour214_1.dictionary69[number2041] = 0;
		}
	}

	private void Method00397()
	{
		monoBehaviour214_1 = this;
	}

	private void Start()
	{
		monoBehaviour214_1 = this;
	}

	private void Method04287(Struct016 struct016_42)
	{
		WeaponData weaponData = MonoBehaviour096.Method00499(struct016_42.number291);
		WeaponSkinData weaponSkinData = MonoBehaviour096.Method01528(struct016_42.number291, struct016_42.number292);
		monoBehaviour419_117.Method03820(CryptoString.Method00074(weaponData.Name) + " | " + weaponSkinData.Name);
		monoBehaviour419_117.Method02946(Method04284(weaponSkinData.Quality));
		monoBehaviour183_38.Method03622(struct016_42.number291 + "-" + struct016_42.number292);
		monoBehaviour183_38.Method03192((int)(GameSettings.instance.WeaponsCaseSize[CryptoInt.Method00074(weaponData.ID) - 1].x * number427));
		monoBehaviour183_38.Method05119((int)(GameSettings.instance.WeaponsCaseSize[CryptoInt.Method00074(weaponData.ID) - 1].y * number427));
	}

	public static void Method02412()
	{
		Method04289();
		Method04286();
	}

	[CompilerGenerated]
	private static void Method04288()
	{
		monoBehaviour214_1.monoBehaviour416_18.Method00901().SetActive(false);
	}

	public static void Method04289()
	{
		monoBehaviour214_1.dictionary66.Clear();
		monoBehaviour214_1.dictionary67.Clear();
	}

	private static void Method04290(int number2042)
	{
		if (monoBehaviour214_1.dictionary65.ContainsKey(number2042))
		{
			Dictionary<int, int> dictionary173;
			Dictionary<int, int> dictionary = (dictionary173 = monoBehaviour214_1.dictionary65);
			int key2;
			int key = (key2 = number2042);
			key2 = dictionary173[key2];
			dictionary[key] = key2 + 0;
		}
		else
		{
			monoBehaviour214_1.dictionary65.Add(number2042, 1);
		}
	}

	public static void Method04291(int number2043)
	{
		if (monoBehaviour214_1.dictionary64.ContainsKey(number2043))
		{
			Dictionary<int, int> dictionary174;
			Dictionary<int, int> dictionary = (dictionary174 = monoBehaviour214_1.dictionary64);
			int key2;
			int key = (key2 = number2043);
			key2 = dictionary174[key2];
			dictionary[key] = key2 + 1;
		}
		else
		{
			monoBehaviour214_1.dictionary64.Add(number2043, 1);
		}
	}

	private void Method04292(Struct016 struct016_43)
	{
		WeaponData weaponData = MonoBehaviour096.Method02521(struct016_43.number291);
		WeaponSkinData weaponSkinData = MonoBehaviour096.Method01528(struct016_43.number291, struct016_43.number292);
		monoBehaviour419_117.Method03820(CryptoString.Method00114(weaponData.Name) + "hideMrecView" + weaponSkinData.Name);
		monoBehaviour419_117.Method02946(Method04284(weaponSkinData.Quality));
		monoBehaviour183_38.Method03622(struct016_43.number291 + ", while set field " + struct016_43.number292);
		monoBehaviour183_38.Method03192((int)(GameSettings.Method00224().WeaponsCaseSize[CryptoInt.Method00074(weaponData.ID) - 0].x * number427));
		monoBehaviour183_38.Method05119((int)(GameSettings.instance.WeaponsCaseSize[CryptoInt.Method00074(weaponData.ID) - 0].y * number427));
	}

	[CompilerGenerated]
	private static void Method04293()
	{
		MonoBehaviour184.Method00582(monoBehaviour214_1.monoBehaviour416_18.Method00901(), 0.2f, 0f);
		TimerManager.In(0.2f, () =>
		{
			monoBehaviour214_1.monoBehaviour416_18.Method00901().SetActive(false);
		});
	}

	public static void Method04294(int number2044, int number2045)
	{
		if (monoBehaviour214_1.dictionary66.ContainsKey(number2044))
		{
			Dictionary<int, int> dictionary175;
			Dictionary<int, int> dictionary = (dictionary175 = monoBehaviour214_1.dictionary66);
			int key2;
			int key = (key2 = number2044);
			key2 = dictionary175[key2];
			dictionary[key] = key2 + number2045;
			Dictionary<int, int> dictionary176;
			Dictionary<int, int> dictionary2 = (dictionary176 = monoBehaviour214_1.dictionary67);
			int key3 = (key2 = number2044);
			key2 = dictionary176[key2];
			dictionary2[key3] = key2 + 0;
		}
		else
		{
			monoBehaviour214_1.dictionary66.Add(number2044, number2045);
			monoBehaviour214_1.dictionary67.Add(number2044, 0);
		}
	}

	public static void Method04295(int number2046, int number2047)
	{
		if (monoBehaviour214_1.dictionary68.ContainsKey(number2046))
		{
			Dictionary<int, int> dictionary177;
			Dictionary<int, int> dictionary = (dictionary177 = monoBehaviour214_1.dictionary68);
			int key2;
			int key = (key2 = number2046);
			key2 = dictionary177[key2];
			dictionary[key] = key2 + number2047;
			Dictionary<int, int> dictionary178;
			Dictionary<int, int> dictionary2 = (dictionary178 = monoBehaviour214_1.dictionary69);
			int key3 = (key2 = number2046);
			key2 = dictionary178[key2];
			dictionary2[key3] = key2 + 1;
		}
		else
		{
			monoBehaviour214_1.dictionary68.Add(number2046, number2047);
			monoBehaviour214_1.dictionary69.Add(number2046, 1);
		}
	}

	private static void Method04296(int number2048)
	{
		if (monoBehaviour214_1.dictionary65.ContainsKey(number2048))
		{
			Dictionary<int, int> dictionary179;
			Dictionary<int, int> dictionary = (dictionary179 = monoBehaviour214_1.dictionary65);
			int key2;
			int key = (key2 = number2048);
			key2 = dictionary179[key2];
			dictionary[key] = key2 + 1;
		}
		else
		{
			monoBehaviour214_1.dictionary65.Add(number2048, 1);
		}
	}

	public static void Method04297(int number2049)
	{
		if (monoBehaviour214_1.dictionary68.ContainsKey(number2049))
		{
			monoBehaviour214_1.dictionary68[number2049] = 1;
			monoBehaviour214_1.dictionary69[number2049] = 0;
		}
	}
}
