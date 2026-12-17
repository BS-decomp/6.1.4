using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour113 : MonoBehaviour109
{
	private sealed class Class127
	{
		internal MonoBehaviour025 monoBehaviour025_4;

		internal MonoBehaviour113 monoBehaviour113_1;

		internal void Method02715()
		{
			MonoBehaviour408.PlayerWeaponData playerWeaponData = monoBehaviour025_4.monoBehaviour408_1.Method00499(monoBehaviour113_1.weaponData3.Type);
			playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) * MonoBehaviour403.int2);
			MonoBehaviour302.Method00488(CryptoInt.Method00074(monoBehaviour025_4.monoBehaviour408_1.Method06857().Ammo), CryptoInt.Method00074(monoBehaviour025_4.monoBehaviour408_1.Method06857().AmmoMax));
		}

		internal void Method02716()
		{
			MonoBehaviour408.PlayerWeaponData playerWeaponData = monoBehaviour025_4.monoBehaviour408_1.Method00499(monoBehaviour113_1.weaponData3.Type);
			playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) * MonoBehaviour403.int2);
			MonoBehaviour302.Method00488(CryptoInt.Method00074(monoBehaviour025_4.monoBehaviour408_1.Method06857().Ammo), CryptoInt.Method00074(monoBehaviour025_4.monoBehaviour408_1.Method06857().AmmoMax));
		}

		internal void Method02717()
		{
			MonoBehaviour408.PlayerWeaponData playerWeaponData = monoBehaviour025_4.monoBehaviour408_1.Method00499(monoBehaviour113_1.weaponData3.Type);
			playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) * MonoBehaviour403.int2);
			MonoBehaviour302.Method00488(CryptoInt.Method00074(monoBehaviour025_4.monoBehaviour408_1.Method06857().Ammo), CryptoInt.Method00074(monoBehaviour025_4.monoBehaviour408_1.Method06857().AmmoMax));
		}

		internal void Method02718()
		{
			MonoBehaviour408.PlayerWeaponData playerWeaponData = monoBehaviour025_4.monoBehaviour408_1.Method00499(monoBehaviour113_1.weaponData3.Type);
			playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) * MonoBehaviour403.int2);
			MonoBehaviour302.Method05483(CryptoInt.Method00074(monoBehaviour025_4.monoBehaviour408_1.Method06857().Ammo), CryptoInt.Method00074(monoBehaviour025_4.monoBehaviour408_1.Method06857().AmmoMax));
		}

		internal void Method02719()
		{
			MonoBehaviour408.PlayerWeaponData playerWeaponData = monoBehaviour025_4.monoBehaviour408_1.Method00499(monoBehaviour113_1.weaponData3.Type);
			playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) * MonoBehaviour403.int2);
			MonoBehaviour302.Method05483(CryptoInt.Method00074(monoBehaviour025_4.monoBehaviour408_1.Method06857().Ammo), CryptoInt.Method00074(monoBehaviour025_4.monoBehaviour408_1.Method06857().AmmoMax));
		}

		internal void Method02720()
		{
			MonoBehaviour408.PlayerWeaponData playerWeaponData = monoBehaviour025_4.monoBehaviour408_1.Method00499(monoBehaviour113_1.weaponData3.Type);
			playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) * MonoBehaviour403.int2);
			MonoBehaviour302.Method00488(CryptoInt.Method00074(monoBehaviour025_4.monoBehaviour408_1.Method06857().Ammo), CryptoInt.Method00074(monoBehaviour025_4.monoBehaviour408_1.Method06857().AmmoMax));
		}

		internal void Method02721()
		{
			MonoBehaviour408.PlayerWeaponData playerWeaponData = monoBehaviour025_4.monoBehaviour408_1.Method00499(monoBehaviour113_1.weaponData3.Type);
			playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) * MonoBehaviour403.int2);
			MonoBehaviour302.Method00488(CryptoInt.Method00074(monoBehaviour025_4.monoBehaviour408_1.Method06857().Ammo), CryptoInt.Method00074(monoBehaviour025_4.monoBehaviour408_1.Method06857().AmmoMax));
		}

		internal void Method02722()
		{
			MonoBehaviour408.PlayerWeaponData playerWeaponData = monoBehaviour025_4.monoBehaviour408_1.Method00499(monoBehaviour113_1.weaponData3.Type);
			playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) * MonoBehaviour403.int2);
			MonoBehaviour302.Method05483(CryptoInt.Method00074(monoBehaviour025_4.monoBehaviour408_1.Method06857().Ammo), CryptoInt.Method00074(monoBehaviour025_4.monoBehaviour408_1.Method06857().AmmoMax));
		}
	}

	private sealed class Class128
	{
		internal MonoBehaviour025 monoBehaviour025_5;

		internal MonoBehaviour113 monoBehaviour113_2;

		internal void Method02723()
		{
			if (!monoBehaviour025_5.flag54)
			{
				monoBehaviour025_5.monoBehaviour408_1.Method06855(monoBehaviour113_2.weaponData3.Type);
				TimerManager.In(MonoBehaviour403.float01, Method02727);
			}
			else
			{
				monoBehaviour025_5.monoBehaviour408_1.flag572 = false;
			}
		}

		internal void Method02724()
		{
			if (!monoBehaviour025_5.flag54)
			{
				monoBehaviour025_5.monoBehaviour408_1.Method06855(monoBehaviour113_2.weaponData3.Type);
				TimerManager.In(MonoBehaviour403.float01, Method02725);
			}
			else
			{
				monoBehaviour025_5.monoBehaviour408_1.flag572 = false;
			}
		}

		internal void Method02725()
		{
			monoBehaviour025_5.monoBehaviour408_1.flag572 = true;
			if (monoBehaviour113_2.weaponData3.Type != Enum104.Knife)
			{
				MonoBehaviour408.PlayerWeaponData playerWeaponData = monoBehaviour025_5.monoBehaviour408_1.Method00499(monoBehaviour113_2.weaponData3.Type);
				playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) * MonoBehaviour403.int2);
				MonoBehaviour302.Method00488(CryptoInt.Method00074(monoBehaviour025_5.monoBehaviour408_1.Method06857().Ammo), CryptoInt.Method00074(monoBehaviour025_5.monoBehaviour408_1.Method06857().AmmoMax));
			}
		}

		internal void Method02726()
		{
			if (!monoBehaviour025_5.flag54)
			{
				monoBehaviour025_5.monoBehaviour408_1.Method06855(monoBehaviour113_2.weaponData3.Type);
				TimerManager.In(MonoBehaviour403.float01, Method02727);
			}
			else
			{
				monoBehaviour025_5.monoBehaviour408_1.flag572 = true;
			}
		}

		internal void Method02727()
		{
			monoBehaviour025_5.monoBehaviour408_1.flag572 = true;
			if (monoBehaviour113_2.weaponData3.Type != Enum104.Knife)
			{
				MonoBehaviour408.PlayerWeaponData playerWeaponData = monoBehaviour025_5.monoBehaviour408_1.Method00499(monoBehaviour113_2.weaponData3.Type);
				playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) * MonoBehaviour403.int2);
				MonoBehaviour302.Method00488(CryptoInt.Method00074(monoBehaviour025_5.monoBehaviour408_1.Method06857().Ammo), CryptoInt.Method00074(monoBehaviour025_5.monoBehaviour408_1.Method06857().AmmoMax));
			}
		}

		internal void Method02728()
		{
			if (!monoBehaviour025_5.flag54)
			{
				monoBehaviour025_5.monoBehaviour408_1.Method06855(monoBehaviour113_2.weaponData3.Type);
				TimerManager.In(MonoBehaviour403.float01, Method02729);
			}
			else
			{
				monoBehaviour025_5.monoBehaviour408_1.flag572 = true;
			}
		}

		internal void Method02729()
		{
			monoBehaviour025_5.monoBehaviour408_1.flag572 = true;
			if (monoBehaviour113_2.weaponData3.Type != 0)
			{
				MonoBehaviour408.PlayerWeaponData playerWeaponData = monoBehaviour025_5.monoBehaviour408_1.Method00499(monoBehaviour113_2.weaponData3.Type);
				playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) * MonoBehaviour403.int2);
				MonoBehaviour302.Method05483(CryptoInt.Method00074(monoBehaviour025_5.monoBehaviour408_1.Method06857().Ammo), CryptoInt.Method00074(monoBehaviour025_5.monoBehaviour408_1.Method06857().AmmoMax));
			}
		}

		internal void Method02730()
		{
			if (!monoBehaviour025_5.flag54)
			{
				monoBehaviour025_5.monoBehaviour408_1.Method06855(monoBehaviour113_2.weaponData3.Type);
				TimerManager.In(MonoBehaviour403.float01, Method02725);
			}
			else
			{
				monoBehaviour025_5.monoBehaviour408_1.flag572 = true;
			}
		}
	}

	public CryptoInt cryptoInt14 = CryptoInt.Method00074(100);

	private int number265;

	private int[] arrayOfNumber11 = new int[35]
	{
		3, 27, 13, 49, 36, 6, 2, 42, 21, 37,
		9, 25, 26, 14, 24, 12, 7, 50, 18, 29,
		19, 28, 1, 5, 15, 8, 30, 41, 23, 38,
		11, 10, 16, 4, 22
	};

	private int number266;

	private WeaponData weaponData3;

	private void Method02731()
	{
		Class127 class127_1 = new Class127();
		class127_1.monoBehaviour113_1 = this;
		class127_1.monoBehaviour025_4 = MonoBehaviour309.Method01085();
		class127_1.monoBehaviour025_4.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05241(Enum097.None, new object[0]);
		MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01368().Method04810(), MonoBehaviour044.Method01368().Method04815());
		class127_1.monoBehaviour025_4.monoBehaviour408_1.Method06855(weaponData3.Type);
		if (weaponData3.Type != Enum104.Knife)
		{
			TimerManager.In(MonoBehaviour403.float01, class127_1.Method02715);
		}
	}

	[Attribute012]
	private void Method00354(Class067 class067_39)
	{
		Struct016 struct016_94 = Struct016.Method00028(class067_39.Method01688());
		MonoBehaviour005.Method00376("KillPlayer", struct016_94);
		Class033.Method01085().Method01792();
		Class075.Method01792();
		MonoBehaviour214.Method04291(class067_39.class012_3.Method00620());
		if (struct016_94.flag197)
		{
			Class075.Method01784(MonoBehaviour403.int10);
			Class075.Method01796(MonoBehaviour403.int6);
			Class075.Method01794();
		}
		else
		{
			Class075.Method01784(MonoBehaviour403.int5);
			Class075.Method01796(MonoBehaviour403.int3);
		}
		if (number265 >= MonoBehaviour403.int1 || (number265 >= MonoBehaviour403.int0 && weaponData3.Type == Enum104.Knife))
		{
			number265 = MonoBehaviour403.int0;
			Method02733();
		}
		else
		{
			number265++;
		}
	}

	private void Method02297(Class012 class012_74)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_74);
		}
	}

	private void Method02732(Struct016 struct016_21)
	{
		Class033.Method01085().Method01795();
		Class075.Method01795();
		MonoBehaviour256.Method00212(struct016_21);
		MonoBehaviour214.Method00549(struct016_21);
		if (struct016_21.Method02985())
		{
			Method00355(struct016_21.enum092_3);
			Class315 class315_35 = Method02699().Method03553();
			class315_35.Method05060(struct016_21.Method00018());
			Method02699().Method01184("$value", Class012.Method00589(struct016_21.number293), class315_35);
		}
		Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_21.vector3_59);
		object[] array = new object[7];
		array[1] = MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position;
		array[1] = MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles;
		array[7] = vector * MonoBehaviour403.int100;
		MonoBehaviour282.Method05241(Enum097.None, array);
		MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_21.flag197);
		TimerManager.In(MonoBehaviour403.int3, () =>
		{
			Method00349();
		});
	}

	private void Method00350(Struct016 struct016_22)
	{
		Class033.Method01085().Method01795();
		Class075.Method01795();
		MonoBehaviour256.Method00212(struct016_22);
		MonoBehaviour214.Method00549(struct016_22);
		if (struct016_22.Method02985())
		{
			Method00355(struct016_22.enum092_3);
			Class315 class315_36 = Method02695().Method03553();
			class315_36.Method05060(struct016_22.Method00016());
			Method02695().Method01184("OnKilledPlayer", Class012.Method00589(struct016_22.number293), class315_36);
		}
		Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_22.vector3_59);
		MonoBehaviour282.Method05246(Enum097.Dead, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles, vector * MonoBehaviour403.int100);
		MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_22.flag197);
		TimerManager.In(MonoBehaviour403.int3, () =>
		{
			Method00349();
		});
	}

	private void Method02733()
	{
		Class128 class128_1 = new Class128();
		class128_1.monoBehaviour113_2 = this;
		if (number266 >= arrayOfNumber11.Length - MonoBehaviour403.int1)
		{
			number266 = MonoBehaviour403.int0;
		}
		else
		{
			number266++;
		}
		MonoBehaviour096.Method02528(Enum104.Knife, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
		weaponData3 = MonoBehaviour096.Method00499(arrayOfNumber11[number266]);
		MonoBehaviour067.Method00549(CryptoString.Method00074(weaponData3.Name));
		MonoBehaviour031.Method00948("UpWeapon");
		switch (weaponData3.Type)
		{
		case Enum104.Knife:
			MonoBehaviour096.Method02528(Enum104.Knife, CryptoInt.Method00074(weaponData3.ID));
			break;
		case Enum104.Pistol:
			MonoBehaviour096.Method02528(Enum104.Pistol, CryptoInt.Method00074(weaponData3.ID));
			break;
		case Enum104.Rifle:
			MonoBehaviour096.Method02528(Enum104.Rifle, CryptoInt.Method00074(weaponData3.ID));
			break;
		}
		class128_1.monoBehaviour025_5 = MonoBehaviour309.Method01085();
		if (!class128_1.monoBehaviour025_5.flag54)
		{
			class128_1.monoBehaviour025_5.monoBehaviour408_1.flag572 = false;
			TimerManager.In(MonoBehaviour403.float02, class128_1.Method02726);
		}
	}

	private void OnPhotonPlayerConnected(Class012 class012_75)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_75);
		}
	}

	private void Method00357(Enum092 enum092_23)
	{
		MonoBehaviour019.Method00713("Display");
		Method00349();
	}

	private void Start()
	{
		Method02695().Method03784("PhotonOnScore", Method00353);
		Method02695().Method03784("OnKilledPlayer", Method00354);
		Method02695().Method03784("PhotonNextLevel", Method00347);
		MonoBehaviour309.Method05568(Enum017.PlayRound);
		MonoBehaviour282.Method05246(Enum097.Static);
		MonoBehaviour417.Method06972(true, CryptoInt.Method00074(cryptoInt14));
		MonoBehaviour096.Method02528(Enum104.Knife, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int3);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
		MonoBehaviour309.cryptoInt23 = cryptoInt14;
		MonoBehaviour309.flag426 = false;
		MonoBehaviour309.Method05564();
		weaponData3 = MonoBehaviour096.Method00499(MonoBehaviour403.int3);
		MonoBehaviour059.Method00752(Method00357);
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", Method00350);
		MonoBehaviour005.Method00372<Enum092>("AutoBalance", Method00344);
	}

	private void Method00399()
	{
		Method02699().Method03784("Polish", Method00353);
		Method02696().Method03784("f", Method00354);
		Method02700().Method03784("invalid userdata for UnityEngine.Quaternion", Method00347);
		MonoBehaviour309.Method05568((Enum017)6);
		MonoBehaviour282.Method05246((Enum097)6);
		MonoBehaviour417.Method07088(false, CryptoInt.Method00074(cryptoInt14));
		MonoBehaviour096.Method02528((Enum104)0, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528((Enum104)4, MonoBehaviour403.int3);
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int0);
		MonoBehaviour309.cryptoInt23 = cryptoInt14;
		MonoBehaviour309.flag426 = true;
		MonoBehaviour309.Method05571();
		weaponData3 = MonoBehaviour096.Method00499(MonoBehaviour403.int3);
		MonoBehaviour059.Method00752(Method00357);
		MonoBehaviour005.Method00372<Struct016>("lost the bomb", Method02732);
		MonoBehaviour005.Method00372<Enum092>("StartRound", Method00344);
	}

	private void Method02734(Class012 class012_76)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_76);
		}
	}

	private void Method00648()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != GameMode.AWPMode)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	[Attribute012]
	private void Method00347(Class067 class067_40)
	{
		MonoBehaviour309.Method05566(GameMode.GunGame);
	}

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Method00344(Enum092 enum092_24)
	{
		MonoBehaviour309.Method05570(enum092_24);
		Method00349();
	}

	public void Method00355(Enum092 enum092_25)
	{
		Class315 class315_37 = Method02695().Method03553();
		class315_37.Method05060((byte)enum092_25);
		Method02695().Method01184("PhotonOnScore", PhotonTargets.MasterClient, class315_37);
	}

	[CompilerGenerated]
	private void Method02735()
	{
		Method00349();
	}

	private void Awake()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != GameMode.GunGame)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	private void Method00349()
	{
		Class127 class127_2 = new Class127();
		class127_2.monoBehaviour113_1 = this;
		class127_2.monoBehaviour025_4 = MonoBehaviour309.Method01085();
		class127_2.monoBehaviour025_4.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01368().Method04809(), MonoBehaviour044.Method01368().Method04815());
		class127_2.monoBehaviour025_4.monoBehaviour408_1.Method06855(weaponData3.Type);
		if (weaponData3.Type != Enum104.Knife)
		{
			TimerManager.In(MonoBehaviour403.float01, class127_2.Method02720);
		}
	}

	private void Method01224()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(Method02297));
	}

	[Attribute012]
	private void Method00353(Class067 class067_41)
	{
		switch ((Enum092)class067_41.Method01686())
		{
		case Enum092.Blue:
			MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
			break;
		case Enum092.Red:
			MonoBehaviour309.cryptoInt25 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt25);
			break;
		}
		MonoBehaviour309.Method05567();
		if (MonoBehaviour309.Method05577())
		{
			MonoBehaviour309.Method05568(Enum017.EndRound);
			if (MonoBehaviour309.Method05573() == Enum092.Blue)
			{
				MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int5, "Blue Win");
			}
			else if (MonoBehaviour309.Method05573() == Enum092.Red)
			{
				MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int5, "Red Win");
			}
			Method02695().Method01184("PhotonNextLevel", PhotonTargets.All);
		}
	}

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}
}
