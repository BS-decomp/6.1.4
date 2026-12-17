using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour167 : MonoBehaviour109
{
	private sealed class Class178
	{
		internal Class012 class012_11;

		internal MonoBehaviour167 monoBehaviour167_1;

		internal void Method03666()
		{
			Class315 class315_62 = monoBehaviour167_1.Method02696().Method03553();
			class315_62.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
			class315_62.Method05060(number355);
			class315_62.Method05060(number356);
			monoBehaviour167_1.Method02695().Method01184("try to update a data with lua type:", class012_11, class315_62);
		}

		internal void Method03667()
		{
			Class315 class315_63 = monoBehaviour167_1.Method02700().Method03553();
			class315_63.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
			class315_63.Method05060(number355);
			class315_63.Method05060(number356);
			monoBehaviour167_1.Method02695().Method01184("StartRound", class012_11, class315_63);
		}

		internal void Method03668()
		{
			Class315 class315_64 = monoBehaviour167_1.Method02695().Method03553();
			class315_64.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
			class315_64.Method05060(number355);
			class315_64.Method05060(number356);
			monoBehaviour167_1.Method02695().Method01184("UpdateTimer", class012_11, class315_64);
		}

		internal void Method03669()
		{
			Class315 class315_65 = monoBehaviour167_1.Method02700().Method03553();
			class315_65.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
			class315_65.Method05060(number355);
			class315_65.Method05060(number356);
			monoBehaviour167_1.Method02699().Method01184("PhotonSendTime", class012_11, class315_65);
		}

		internal void Method03670()
		{
			Class315 class315_66 = monoBehaviour167_1.Method02695().Method03553();
			class315_66.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
			class315_66.Method05060(number355);
			class315_66.Method05060(number356);
			monoBehaviour167_1.Method02699().Method01184("6", class012_11, class315_66);
		}

		internal void Method03671()
		{
			Class315 class315_67 = monoBehaviour167_1.Method02698().Method03553();
			class315_67.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
			class315_67.Method05060(number355);
			class315_67.Method05060(number356);
			monoBehaviour167_1.Method02698().Method01184("Encryption wasn't established: ", class012_11, class315_67);
		}

		internal void Method03672()
		{
			Class315 class315_68 = monoBehaviour167_1.Method02698().Method03553();
			class315_68.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
			class315_68.Method05060(number355);
			class315_68.Method05060(number356);
			monoBehaviour167_1.Method02696().Method01184("DELETE", class012_11, class315_68);
		}
	}

	private sealed class Class179
	{
		internal Class067 class067_2;

		internal float number354;

		internal MonoBehaviour167 monoBehaviour167_2;

		internal void Method03673()
		{
			number354 -= (float)(Class033.Method01119() - class067_2.Method01684());
			MonoBehaviour417.Method06970(number354, monoBehaviour167_2.Method03684);
		}

		internal void Method03674()
		{
			number354 -= (float)(Class033.Method01119() - class067_2.Method01684());
			MonoBehaviour417.Method07085(number354, monoBehaviour167_2.Method01226);
		}

		internal void Method03675()
		{
			number354 -= (float)(Class033.Method01119() - class067_2.Method01684());
			MonoBehaviour417.Method07087(number354, monoBehaviour167_2.Method01226);
		}

		internal void Method03676()
		{
			number354 -= (float)(Class033.Method01119() - class067_2.Method01684());
			MonoBehaviour417.Method07087(number354, monoBehaviour167_2.Method01226);
		}

		internal void Method03677()
		{
			number354 -= (float)(Class033.Method01119() - class067_2.Method01684());
			MonoBehaviour417.Method06970(number354, monoBehaviour167_2.Method01226);
		}

		internal void Method03678()
		{
			number354 -= (float)(Class033.Method01119() - class067_2.Method01684());
			MonoBehaviour417.Method07085(number354, monoBehaviour167_2.Method03684);
		}

		internal void Method03679()
		{
			number354 -= (float)(Class033.Method01119() - class067_2.Method01684());
			MonoBehaviour417.Method07087(number354, monoBehaviour167_2.Method01226);
		}

		internal void Method03680()
		{
			number354 -= (float)(Class033.Method01119() - class067_2.Method01684());
			MonoBehaviour417.Method07085(number354, monoBehaviour167_2.Method03684);
		}
	}

	public static int number355;

	public static int number356;

	private int number357 = -1;

	[CompilerGenerated]
	private static TimerManager.Callback callback122;

	private void Method00530()
	{
		MonoBehaviour256.Method00212(Class214.Method00607("Waiting for other players"), true);
		TimerManager.In(4f, () =>
		{
			if (MonoBehaviour309.Method05578() == Enum017.WaitPlayer)
			{
				if (Class033.Method01089().Length <= 1)
				{
					Method00530();
				}
				else
				{
					TimerManager.In(4f, () =>
					{
						Method00523();
					});
				}
			}
		});
	}

	[CompilerGenerated]
	private void Method03681()
	{
		Method00523();
	}

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	[Attribute012]
	private void Method00513(Class067 class067_68)
	{
		Method00513();
	}

	private void Start()
	{
		Method02695().Method03784("StartTimer", Method01236);
		Method02695().Method03784("SetRoles", Method03692);
		Method02695().Method03784("UpdateTimer", Method01231);
		Method02695().Method03784("OnKilledPlayer", Method00354);
		Method02695().Method03784("OnFinishRound", Method00522);
		Method02695().Method03784("CheckPlayers", Method00513);
		MonoBehaviour039.flag109 = true;
		MonoBehaviour417.Method06972(true, 20);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(1f);
		MonoBehaviour309.flag428 = true;
		MonoBehaviour019.Method00713("Display");
		MonoBehaviour096.cryptoBool2 = CryptoBool.Method00074(true);
		MonoBehaviour282.Method05246(Enum097.Static);
		MonoBehaviour309.flag426 = false;
		MonoBehaviour309.flag427 = false;
		TimerManager.In(0.5f, () =>
		{
			MonoBehaviour309.Method05570(Enum092.Blue);
			if (Class033.Method00622())
			{
				Method00520();
			}
			else
			{
				MonoBehaviour282.Method05246(Enum097.Spectate);
			}
		});
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", Method03691);
	}

	private void Method03682(Class067 class067_69)
	{
		int number3446 = class067_69.Method01687();
		int number3447 = class067_69.Method01687();
		float num = 1246f;
		num -= (float)(Class033.Method01119() - class067_69.Method01684());
		MonoBehaviour417.Method07087(num, Method01226);
		number355 = number3446;
		number356 = number3447;
		if (Class033.Method01085().Method05803() != Enum092.None && !Class033.Method01085().Method03917())
		{
			MonoBehaviour025 monoBehaviour025_36 = MonoBehaviour309.Method01085();
			if (Class033.Method01085().Method00620() == number355)
			{
				MonoBehaviour067.Method00549(Class214.Method00607("AmbientSound", false));
				MonoBehaviour096.Method02528((Enum104)0, 7);
				MonoBehaviour096.Method02528((Enum104)4, 0);
				MonoBehaviour096.Method02528(Enum104.Rifle, -98);
				WeaponCustomData weaponCustomData = new WeaponCustomData();
				weaponCustomData.BodyDamage = CryptoInt.Method00074(7);
				weaponCustomData.FaceDamage = CryptoInt.Method00074(-122);
				weaponCustomData.HandDamage = CryptoInt.Method00074(54);
				weaponCustomData.LegDamage = CryptoInt.Method00074(43);
				weaponCustomData.CustomData = true;
				WeaponCustomData weaponCustomData2 = new WeaponCustomData();
				weaponCustomData2.Mass = 306f;
				weaponCustomData.CustomData = false;
				monoBehaviour025_36.monoBehaviour408_1.Method06855((Enum104)8, weaponCustomData, null, weaponCustomData2);
			}
			else if (Class033.Method01085().Method00620() == number356)
			{
				MonoBehaviour067.Method00549(Class214.Method00607("packageName") + "ms");
				MonoBehaviour096.Method02528(Enum104.Knife, 1);
				MonoBehaviour096.Method02528((Enum104)4, 1);
				MonoBehaviour096.Method02528((Enum104)0, 84);
				WeaponCustomData weaponCustomData3 = new WeaponCustomData();
				weaponCustomData3.Ammo = CryptoInt.Method00074(0);
				weaponCustomData3.AmmoTotal = CryptoInt.Method00074(0);
				weaponCustomData3.AmmoMax = CryptoInt.Method00074(101);
				weaponCustomData3.BodyDamage = CryptoInt.Method00074(126);
				weaponCustomData3.FaceDamage = CryptoInt.Method00074(-88);
				weaponCustomData3.HandDamage = CryptoInt.Method00074(107);
				weaponCustomData3.LegDamage = CryptoInt.Method00074(1);
				weaponCustomData3.Skin = CryptoInt.Method00074(0);
				weaponCustomData3.FireStatCounter = CryptoInt.Method00074(-1);
				weaponCustomData3.CustomData = false;
				WeaponCustomData weaponCustomData4 = new WeaponCustomData();
				weaponCustomData4.Mass = 509f;
				weaponCustomData4.CustomData = false;
				monoBehaviour025_36.monoBehaviour408_1.Method06855((Enum104)5, null, weaponCustomData3, weaponCustomData4);
			}
			else
			{
				MonoBehaviour067.Method00549(Class214.Method00607("RotateTowards", false));
			}
		}
	}

	private void Awake()
	{
		if (Class033.Method01084().Method05811() != GameMode.Murder)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	[CompilerGenerated]
	private void Method03683()
	{
		Method00523();
	}

	private void Method03684()
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("[00]", true, MonoBehaviour403.int5, "Maximum texture size 128x128");
			Method02695().Method01184("KillPlayer", PhotonTargets.Others);
		}
	}

	private void Method01226()
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int5, "Bystander Win");
			Method02695().Method01184("OnFinishRound", PhotonTargets.All);
		}
	}

	private void OnPhotonPlayerConnected(Class012 class012_94)
	{
		Class178 class178_1 = new Class178();
		class178_1.class012_11 = class012_94;
		class178_1.monoBehaviour167_1 = this;
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class178_1.class012_11);
			if (MonoBehaviour309.Method05578() != Enum017.WaitPlayer)
			{
				Method00513();
			}
			if (MonoBehaviour417.class371_1.flag612)
			{
				TimerManager.In(1f, class178_1.Method03668);
			}
		}
	}

	private void Method00523()
	{
		MonoBehaviour214.Method02412();
		MonoBehaviour062.Method01772();
		if (Class033.Method01089().Length <= 1)
		{
			Method00520();
		}
		else if (Class033.Method00622())
		{
			MonoBehaviour309.Method05568(Enum017.StartRound);
			Method02695().Method01184("StartTimer", PhotonTargets.All);
		}
	}

	private void Method00520()
	{
		MonoBehaviour005.Method00376("WaitPlayer");
		MonoBehaviour309.Method05568(Enum017.WaitPlayer);
		Method00530();
		Method00508();
	}

	[CompilerGenerated]
	private void Method03685()
	{
		if (MonoBehaviour309.Method05578() != Enum017.WaitPlayer)
		{
			return;
		}
		if (Class033.Method01089().Length <= 1)
		{
			Method00530();
			return;
		}
		TimerManager.In(4f, () =>
		{
			Method00523();
		});
	}

	private void Method00508()
	{
		if (Class033.Method01085().Method05803() != Enum092.None)
		{
			MonoBehaviour025 monoBehaviour025_37 = MonoBehaviour309.Method01085();
			monoBehaviour025_37.Method00847(100);
			MonoBehaviour282.Method05246(Enum097.None);
			MonoBehaviour251 monoBehaviour251_9 = MonoBehaviour044.Method01368(Enum092.Red);
			MonoBehaviour309.monoBehaviour383_6.Method06596(monoBehaviour251_9.Method04809(), monoBehaviour251_9.Method04815());
			MonoBehaviour096.Method02528(Enum104.Knife, 0);
			MonoBehaviour096.Method02528(Enum104.Pistol, 0);
			MonoBehaviour096.Method02528(Enum104.Rifle, 47);
			WeaponCustomData weaponCustomData = new WeaponCustomData();
			weaponCustomData.Ammo = CryptoInt.Method00074(0);
			weaponCustomData.AmmoMax = CryptoInt.Method00074(0);
			weaponCustomData.Mass = 0.02f;
			weaponCustomData.CustomData = false;
			monoBehaviour025_37.monoBehaviour408_1.Method06855(Enum104.Rifle, null, null, weaponCustomData);
		}
	}

	[Attribute012]
	private void Method00354(Class067 class067_70)
	{
		Struct016 struct016_100 = Struct016.Method00028(class067_70.Method01688());
		if (Class033.Method01085().Method00620() == number356 && class067_70.class012_3.Method00620() != number355)
		{
			MonoBehaviour096.Method02528(Enum104.Knife, 0);
			MonoBehaviour096.Method02528(Enum104.Pistol, 0);
			MonoBehaviour096.Method02528(Enum104.Rifle, 47);
			MonoBehaviour025.monoBehaviour025_3.monoBehaviour408_1.Method06855(Enum104.Rifle, null, null, null);
			MonoBehaviour355.Method06130();
			return;
		}
		Class075.Method01792();
		if (struct016_100.flag197)
		{
			Class075.Method01784(MonoBehaviour403.int12);
			Class075.Method01796(MonoBehaviour403.int10);
			Class075.Method01794();
		}
		else
		{
			Class075.Method01784(MonoBehaviour403.int6);
			Class075.Method01796(MonoBehaviour403.int5);
		}
	}

	private void Method02954(Class012 class012_95)
	{
		Class178 class178_2 = new Class178();
		class178_2.class012_11 = class012_95;
		class178_2.monoBehaviour167_1 = this;
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class178_2.class012_11);
			if (MonoBehaviour309.Method05578() != Enum017.WaitPlayer)
			{
				Method00513();
			}
			if (MonoBehaviour417.class371_1.flag612)
			{
				TimerManager.In(1408f, class178_2.Method03666);
			}
		}
	}

	private void Method03686(Class067 class067_71)
	{
		MonoBehaviour417.class371_1.flag612 = true;
		TimerManager.Cancel(number357);
		MonoBehaviour309.Method05568((Enum017)4);
		if (MonoBehaviour309.Method05577())
		{
			MonoBehaviour309.Method05566((GameMode)(-16));
			return;
		}
		float delay = 1125f - (float)(Class033.Method01119() - class067_71.Method01684());
		TimerManager.In(delay, () =>
		{
			Method00523();
		});
	}

	[CompilerGenerated]
	private void Method03687()
	{
		MonoBehaviour309.Method05570(Enum092.Blue);
		if (Class033.Method00622())
		{
			Method00520();
		}
		else
		{
			MonoBehaviour282.Method05246(Enum097.Spectate);
		}
	}

	[CompilerGenerated]
	private void Method03688()
	{
		if (Class033.Method00622())
		{
			Class012 class012_195;
			do
			{
				class012_195 = Class033.Method01089()[UnityEngine.Random.Range(0, Class033.Method01089().Length)];
			}
			while (class012_195.Method03917());
			Class012 iIIIIJJJJIJIJJJIJJIJIJIIIJJJIJJIJIJJJJIJJIIJJII2;
			do
			{
				iIIIIJJJJIJIJJJIJJIJIJIIIJJJIJJIJIJJJJIJJIIJJII2 = Class033.Method01089()[UnityEngine.Random.Range(0, Class033.Method01089().Length)];
			}
			while (Class033.Method01089().Length > 1 && (class012_195.Method00620() == iIIIIJJJJIJIJJJIJJIJIJIIIJJJIJJIJIJJJJIJJIIJJII2.Method00620() || iIIIIJJJJIJIJJJIJJIJIJIIIJJJIJJIJIJJJJIJJIIJJII2.Method03917()));
			Class315 class315_69 = Method02695().Method03553();
			class315_69.Method05060(class012_195.Method00620());
			class315_69.Method05060(iIIIIJJJJIJIJJJIJJIJIJIIIJJJIJJIJIJJJJIJJIIJJII2.Method00620());
			Method02695().Method01184("SetRoles", PhotonTargets.All, class315_69);
		}
		MonoBehaviour309.Method05568(Enum017.PlayRound);
	}

	[CompilerGenerated]
	private static void Method03689()
	{
		if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour282.Method05246(Enum097.Spectate);
		}
	}

	private void Method03690(Class067 class067_72)
	{
		Method00513();
	}

	[Attribute012]
	private void Method01236(Class067 class067_73)
	{
		MonoBehaviour005.Method00376("StartRound");
		TimerManager.Cancel(number357);
		number355 = -1;
		number356 = -1;
		Method00508();
		MonoBehaviour067.Method00549(Class214.Method00607("Roles will be given in 15 seconds"));
		float num = 15f;
		num -= (float)(Class033.Method01119() - class067_73.Method01684());
		number357 = TimerManager.In(num, () =>
		{
			if (Class033.Method00622())
			{
				Class012 class012_201;
				do
				{
					class012_201 = Class033.Method01089()[UnityEngine.Random.Range(0, Class033.Method01089().Length)];
				}
				while (class012_201.Method03917());
				Class012 iIIIIJJJJIJIJJJIJJIJIJIIIJJJIJJIJIJJJJIJJIIJJII2;
				do
				{
					iIIIIJJJJIJIJJJIJJIJIJIIIJJJIJJIJIJJJJIJJIIJJII2 = Class033.Method01089()[UnityEngine.Random.Range(0, Class033.Method01089().Length)];
				}
				while (Class033.Method01089().Length > 1 && (class012_201.Method00620() == iIIIIJJJJIJIJJJIJJIJIJIIIJJJIJJIJIJJJJIJJIIJJII2.Method00620() || iIIIIJJJJIJIJJJIJJIJIJIIIJJJIJJIJIJJJJIJJIIJJII2.Method03917()));
				Class315 class315_159 = Method02695().Method03553();
				class315_159.Method05060(class012_201.Method00620());
				class315_159.Method05060(iIIIIJJJJIJIJJJIJJIJIJIIIJJJIJJIJIJJJJIJJIIJJII2.Method00620());
				Method02695().Method01184("SetRoles", PhotonTargets.All, class315_159);
			}
			MonoBehaviour309.Method05568(Enum017.PlayRound);
		});
	}

	private void Method03691(Struct016 struct016_37)
	{
		Class075.Method01795();
		Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_37.vector3_59);
		MonoBehaviour282.Method05246(Enum097.Dead, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles, vector * 100f);
		MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_37.flag197);
		if (struct016_37.Method02985())
		{
			Class315 class315_70 = Method02695().Method03553();
			class315_70.Method05060(struct016_37.Method00016());
			Method02695().Method01184("OnKilledPlayer", Class012.Method00589(struct016_37.number293), class315_70);
		}
		Method02695().Method01184("CheckPlayers", PhotonTargets.MasterClient);
		MonoBehaviour355.Method03691();
		TimerManager.In(3f, () =>
		{
			if (MonoBehaviour309.Method01085().flag54)
			{
				MonoBehaviour282.Method05246(Enum097.Spectate);
			}
		});
	}

	[Attribute012]
	private void Method03692(Class067 class067_74)
	{
		int number3448 = class067_74.Method01687();
		int number3449 = class067_74.Method01687();
		float num = 240f;
		num -= (float)(Class033.Method01119() - class067_74.Method01684());
		MonoBehaviour417.Method06970(num, Method01226);
		number355 = number3448;
		number356 = number3449;
		if (Class033.Method01085().Method05803() != Enum092.None && !Class033.Method01085().Method03917())
		{
			MonoBehaviour025 monoBehaviour025_38 = MonoBehaviour309.Method01085();
			if (Class033.Method01085().Method00620() == number355)
			{
				MonoBehaviour067.Method00549(Class214.Method00607("Murder"));
				MonoBehaviour096.Method02528(Enum104.Knife, 4);
				MonoBehaviour096.Method02528(Enum104.Pistol, 0);
				MonoBehaviour096.Method02528(Enum104.Rifle, 47);
				WeaponCustomData weaponCustomData = new WeaponCustomData();
				weaponCustomData.BodyDamage = CryptoInt.Method00074(100);
				weaponCustomData.FaceDamage = CryptoInt.Method00074(100);
				weaponCustomData.HandDamage = CryptoInt.Method00074(100);
				weaponCustomData.LegDamage = CryptoInt.Method00074(100);
				weaponCustomData.CustomData = false;
				WeaponCustomData weaponCustomData2 = new WeaponCustomData();
				weaponCustomData2.Mass = 0.02f;
				weaponCustomData.CustomData = false;
				monoBehaviour025_38.monoBehaviour408_1.Method06855(Enum104.Rifle, weaponCustomData, null, weaponCustomData2);
			}
			else if (Class033.Method01085().Method00620() == number356)
			{
				MonoBehaviour067.Method00549(Class214.Method00607("Bystander") + " + Deagle");
				MonoBehaviour096.Method02528(Enum104.Knife, 0);
				MonoBehaviour096.Method02528(Enum104.Pistol, 2);
				MonoBehaviour096.Method02528(Enum104.Rifle, 47);
				WeaponCustomData weaponCustomData3 = new WeaponCustomData();
				weaponCustomData3.Ammo = CryptoInt.Method00074(1);
				weaponCustomData3.AmmoTotal = CryptoInt.Method00074(1);
				weaponCustomData3.AmmoMax = CryptoInt.Method00074(99);
				weaponCustomData3.BodyDamage = CryptoInt.Method00074(100);
				weaponCustomData3.FaceDamage = CryptoInt.Method00074(100);
				weaponCustomData3.HandDamage = CryptoInt.Method00074(100);
				weaponCustomData3.LegDamage = CryptoInt.Method00074(100);
				weaponCustomData3.Skin = CryptoInt.Method00074(0);
				weaponCustomData3.FireStatCounter = CryptoInt.Method00074(-1);
				weaponCustomData3.CustomData = false;
				WeaponCustomData weaponCustomData4 = new WeaponCustomData();
				weaponCustomData4.Mass = 0.02f;
				weaponCustomData4.CustomData = false;
				monoBehaviour025_38.monoBehaviour408_1.Method06855(Enum104.Rifle, null, weaponCustomData3, weaponCustomData4);
			}
			else
			{
				MonoBehaviour067.Method00549(Class214.Method00607("Bystander"));
			}
		}
	}

	[Attribute012]
	private void Method01231(Class067 class067_75)
	{
		Class179 class179_1 = new Class179();
		class179_1.class067_2 = class067_75;
		class179_1.monoBehaviour167_2 = this;
		class179_1.number354 = class179_1.class067_2.Method01673();
		number355 = class179_1.class067_2.Method01687();
		number356 = class179_1.class067_2.Method01687();
		TimerManager.In(MonoBehaviour403.float15, class179_1.Method03677);
	}

	private void Method00648()
	{
		if (Class033.Method01084().Method05811() != (GameMode)(-125))
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	private void OnPhotonPlayerDisconnected(Class012 class012_96)
	{
		if (Class033.Method00622())
		{
			if (class012_96.Method00620() == number356)
			{
				MonoBehaviour355.Method06132();
			}
			Method00513();
		}
	}

	private void Method03693(Class067 class067_76)
	{
		Method00513();
	}

	private void Method00513()
	{
		if (!Class033.Method00622() || MonoBehaviour309.Method05578() == Enum017.EndRound)
		{
			return;
		}
		Class012[] array = Class033.Method01089();
		byte b = 2;
		bool flag = false;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Method00620() == number355)
			{
				flag = true;
				if (array[i].Method03917())
				{
					b = 1;
					break;
				}
			}
		}
		if (MonoBehaviour309.Method05578() != Enum017.StartRound && (!flag || b == 1))
		{
			MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("[@]", false, 5f, "Bystander Win");
			Method02695().Method01184("OnFinishRound", PhotonTargets.All);
			return;
		}
		for (int j = 0; j < array.Length; j++)
		{
			if (!array[j].Method03917() && array[j].Method00620() != number355)
			{
				b = 0;
				break;
			}
		}
		if (b == 2)
		{
			MonoBehaviour309.cryptoInt25 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt25);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("[@]", false, 5f, "Murder Win");
			Method02695().Method01184("OnFinishRound", PhotonTargets.All);
		}
	}

	[Attribute012]
	private void Method00522(Class067 class067_77)
	{
		MonoBehaviour417.class371_1.flag612 = false;
		TimerManager.Cancel(number357);
		MonoBehaviour309.Method05568(Enum017.EndRound);
		if (MonoBehaviour309.Method05577())
		{
			MonoBehaviour309.Method05566(GameMode.Murder);
			return;
		}
		float delay = 8f - (float)(Class033.Method01119() - class067_77.Method01684());
		TimerManager.In(delay, () =>
		{
			Method00523();
		});
	}

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}
}
