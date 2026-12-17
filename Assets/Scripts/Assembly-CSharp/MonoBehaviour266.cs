using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour266 : MonoBehaviour109
{
	private sealed class Class248
	{
		internal MonoBehaviour025 monoBehaviour025_8;

		internal Enum104 enum104_5;

		internal void Method04982()
		{
			MonoBehaviour408.PlayerWeaponData playerWeaponData = monoBehaviour025_8.monoBehaviour408_1.Method00499(enum104_5);
			playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) * MonoBehaviour403.int2);
			MonoBehaviour302.Method00488(CryptoInt.Method00074(monoBehaviour025_8.monoBehaviour408_1.Method06857().Ammo), CryptoInt.Method00074(monoBehaviour025_8.monoBehaviour408_1.Method06857().AmmoMax));
		}

		internal void Method04983()
		{
			MonoBehaviour408.PlayerWeaponData playerWeaponData = monoBehaviour025_8.monoBehaviour408_1.Method00499(enum104_5);
			playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) * MonoBehaviour403.int2);
			MonoBehaviour302.Method00488(CryptoInt.Method00074(monoBehaviour025_8.monoBehaviour408_1.Method06857().Ammo), CryptoInt.Method00074(monoBehaviour025_8.monoBehaviour408_1.Method06857().AmmoMax));
		}

		internal void Method04984()
		{
			MonoBehaviour408.PlayerWeaponData playerWeaponData = monoBehaviour025_8.monoBehaviour408_1.Method00499(enum104_5);
			playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) * MonoBehaviour403.int2);
			MonoBehaviour302.Method05481(CryptoInt.Method00074(monoBehaviour025_8.monoBehaviour408_1.Method06857().Ammo), CryptoInt.Method00074(monoBehaviour025_8.monoBehaviour408_1.Method06857().AmmoMax));
		}

		internal void Method04985()
		{
			MonoBehaviour408.PlayerWeaponData playerWeaponData = monoBehaviour025_8.monoBehaviour408_1.Method00499(enum104_5);
			playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) * MonoBehaviour403.int2);
			MonoBehaviour302.Method05483(CryptoInt.Method00074(monoBehaviour025_8.monoBehaviour408_1.Method06857().Ammo), CryptoInt.Method00074(monoBehaviour025_8.monoBehaviour408_1.Method06857().AmmoMax));
		}

		internal void Method04986()
		{
			MonoBehaviour408.PlayerWeaponData playerWeaponData = monoBehaviour025_8.monoBehaviour408_1.Method00499(enum104_5);
			playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) * MonoBehaviour403.int2);
			MonoBehaviour302.Method05481(CryptoInt.Method00074(monoBehaviour025_8.monoBehaviour408_1.Method06857().Ammo), CryptoInt.Method00074(monoBehaviour025_8.monoBehaviour408_1.Method06857().AmmoMax));
		}

		internal void Method04987()
		{
			MonoBehaviour408.PlayerWeaponData playerWeaponData = monoBehaviour025_8.monoBehaviour408_1.Method00499(enum104_5);
			playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) * MonoBehaviour403.int2);
			MonoBehaviour302.Method00488(CryptoInt.Method00074(monoBehaviour025_8.monoBehaviour408_1.Method06857().Ammo), CryptoInt.Method00074(monoBehaviour025_8.monoBehaviour408_1.Method06857().AmmoMax));
		}

		internal void Method04988()
		{
			MonoBehaviour408.PlayerWeaponData playerWeaponData = monoBehaviour025_8.monoBehaviour408_1.Method00499(enum104_5);
			playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) * MonoBehaviour403.int2);
			MonoBehaviour302.Method00488(CryptoInt.Method00074(monoBehaviour025_8.monoBehaviour408_1.Method06857().Ammo), CryptoInt.Method00074(monoBehaviour025_8.monoBehaviour408_1.Method06857().AmmoMax));
		}

		internal void Method04989()
		{
			MonoBehaviour408.PlayerWeaponData playerWeaponData = monoBehaviour025_8.monoBehaviour408_1.Method00499(enum104_5);
			playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) * MonoBehaviour403.int2);
			MonoBehaviour302.Method05481(CryptoInt.Method00074(monoBehaviour025_8.monoBehaviour408_1.Method06857().Ammo), CryptoInt.Method00074(monoBehaviour025_8.monoBehaviour408_1.Method06857().AmmoMax));
		}
	}

	public CryptoInt cryptoInt19 = CryptoInt.Method00074(100);

	private void Awake()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != GameMode.RandomMode)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	private void Method00344(Enum092 enum092_46)
	{
		MonoBehaviour309.Method05570(enum092_46);
		Method00349();
	}

	private void Method00586()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Method04990(Class067 class067_119)
	{
		switch ((Enum092)class067_119.Method01686())
		{
		case Enum092.Blue:
			MonoBehaviour309.cryptoInt24 = CryptoInt.Method00181(MonoBehaviour309.cryptoInt24);
			break;
		case (Enum092)8:
			MonoBehaviour309.cryptoInt25 = CryptoInt.Method00181(MonoBehaviour309.cryptoInt25);
			break;
		}
		MonoBehaviour309.Method05567();
		if (MonoBehaviour309.Method05577())
		{
			MonoBehaviour309.Method05568((Enum017)4);
			if (MonoBehaviour309.Method05573() == Enum092.None)
			{
				MonoBehaviour365.Method00212("equalTo", true, MonoBehaviour403.int5, "Num");
			}
			else if (MonoBehaviour309.Method05573() == (Enum092)4)
			{
				MonoBehaviour365.Method00212("{not_found}", true, MonoBehaviour403.int5, "XPUXCrcNj4gjIA==");
			}
			Method02698().Method01184("PUT", PhotonTargets.All);
		}
	}

	private void Method01224()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Method00349()
	{
		Class248 class248_1 = new Class248();
		class248_1.monoBehaviour025_8 = MonoBehaviour309.Method01085();
		class248_1.monoBehaviour025_8.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01368().Method04809(), MonoBehaviour044.Method01368().Method04815());
		class248_1.enum104_5 = Enum104.Rifle;
		int num = UnityEngine.Random.Range(MonoBehaviour403.int0, MonoBehaviour403.int100);
		if (num >= 45)
		{
			class248_1.enum104_5 = Enum104.Rifle;
		}
		else if (num >= MonoBehaviour403.int5)
		{
			class248_1.enum104_5 = Enum104.Pistol;
		}
		else
		{
			class248_1.enum104_5 = Enum104.Knife;
		}
		int number3512 = MonoBehaviour096.Method02515(class248_1.enum104_5);
		MonoBehaviour096.Method02528(Enum104.Knife, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(class248_1.enum104_5, number3512);
		class248_1.monoBehaviour025_8.monoBehaviour408_1.Method06855(class248_1.enum104_5);
		if (class248_1.enum104_5 != Enum104.Knife)
		{
			TimerManager.In(MonoBehaviour403.float01, class248_1.Method04982);
		}
	}

	private void Start()
	{
		Method02695().Method03784("PhotonOnScore", Method00353);
		Method02695().Method03784("OnKilledPlayer", Method00354);
		Method02695().Method03784("PhotonNextLevel", Method00347);
		MonoBehaviour309.Method05568(Enum017.PlayRound);
		MonoBehaviour282.Method05246(Enum097.Static);
		MonoBehaviour417.Method06972(true, CryptoInt.Method00074(cryptoInt19));
		MonoBehaviour059.Method00752(Method00357);
		MonoBehaviour309.cryptoInt23 = cryptoInt19;
		MonoBehaviour309.flag426 = false;
		MonoBehaviour309.Method05564();
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", Method00350);
		MonoBehaviour005.Method00372<Enum092>("AutoBalance", Method00344);
	}

	private void Method04991(Class067 class067_120)
	{
		MonoBehaviour309.Method05566(GameMode.AWPMode);
	}

	[Attribute012]
	private void Method00354(Class067 class067_121)
	{
		Struct016 struct016_114 = Struct016.Method00028(class067_121.Method01688());
		MonoBehaviour005.Method00376("KillPlayer", struct016_114);
		Class033.Method01085().Method01792();
		Class075.Method01792();
		MonoBehaviour214.Method04291(class067_121.class012_3.Method00620());
		if (struct016_114.flag197)
		{
			Class075.Method01784(MonoBehaviour403.int10);
			Class075.Method01796(MonoBehaviour403.int7);
			Class075.Method01794();
		}
		else
		{
			Class075.Method01784(MonoBehaviour403.int5);
			Class075.Method01796(MonoBehaviour403.int3);
		}
	}

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Method00357(Enum092 enum092_47)
	{
		MonoBehaviour019.Method00713("Display");
		Method00349();
	}

	private void Method04992(Class067 class067_122)
	{
		MonoBehaviour309.Method05566(GameMode.AWPMode);
	}

	[Attribute012]
	private void Method00347(Class067 class067_123)
	{
		MonoBehaviour309.Method05566(GameMode.RandomMode);
	}

	private void OnPhotonPlayerConnected(Class012 class012_133)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_133);
		}
	}

	private void Method04993(Class067 class067_124)
	{
		MonoBehaviour309.Method05566(GameMode.RandomMode);
	}

	[CompilerGenerated]
	private void Method04994()
	{
		Method00349();
	}

	public void Method00355(Enum092 enum092_48)
	{
		Class315 class315_128 = Method02695().Method03553();
		class315_128.Method05060((byte)enum092_48);
		Method02695().Method01184("PhotonOnScore", PhotonTargets.MasterClient, class315_128);
	}

	[Attribute012]
	private void Method00353(Class067 class067_125)
	{
		switch ((Enum092)class067_125.Method01686())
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

	private void Method00350(Struct016 struct016_50)
	{
		Class033.Method01085().Method01795();
		Class075.Method01795();
		MonoBehaviour256.Method00212(struct016_50);
		MonoBehaviour214.Method00549(struct016_50);
		if (struct016_50.Method02985())
		{
			Method00355(struct016_50.enum092_3);
			Class315 class315_129 = Method02695().Method03553();
			class315_129.Method05060(struct016_50.Method00016());
			Method02695().Method01184("OnKilledPlayer", Class012.Method00589(struct016_50.number293), class315_129);
		}
		Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_50.vector3_59);
		MonoBehaviour282.Method05246(Enum097.Dead, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles, vector * MonoBehaviour403.int100);
		MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_50.flag197);
		TimerManager.In(MonoBehaviour403.int3, () =>
		{
			Method00349();
		});
	}
}
