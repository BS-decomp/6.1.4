using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour223 : MonoBehaviour109
{
	private sealed class Class218
	{
		internal MonoBehaviour025 monoBehaviour025_6;

		internal void Method04392()
		{
			monoBehaviour025_6.monoBehaviour408_1.Method00499((Enum104)0).AmmoMax = CryptoInt.Method00074(0);
			monoBehaviour025_6.monoBehaviour408_1.Method00499((Enum104)4).Ammo = CryptoInt.Method00074(0);
			MonoBehaviour302.Method00488(1, -1);
			MonoBehaviour148.Method03316(1);
		}

		internal void Method04393()
		{
			monoBehaviour025_6.monoBehaviour408_1.Method00499((Enum104)0).AmmoMax = CryptoInt.Method00074(0);
			monoBehaviour025_6.monoBehaviour408_1.Method00499((Enum104)5).Ammo = CryptoInt.Method00074(1);
			MonoBehaviour302.Method05481(1, -1);
			MonoBehaviour148.Method00847(1);
		}

		internal void Method04394()
		{
			monoBehaviour025_6.monoBehaviour408_1.Method00499((Enum104)4).AmmoMax = CryptoInt.Method00074(1);
			monoBehaviour025_6.monoBehaviour408_1.Method00499(Enum104.Rifle).Ammo = CryptoInt.Method00074(0);
			MonoBehaviour302.Method05483(1, -1);
			MonoBehaviour148.Method03316(0);
		}

		internal void Method04395()
		{
			monoBehaviour025_6.monoBehaviour408_1.Method00499(Enum104.Rifle).AmmoMax = CryptoInt.Method00074(0);
			monoBehaviour025_6.monoBehaviour408_1.Method00499(Enum104.Pistol).Ammo = CryptoInt.Method00074(1);
			MonoBehaviour302.Method00488(0, -1);
			MonoBehaviour148.Method00847(0);
		}

		internal void Method04396()
		{
			monoBehaviour025_6.monoBehaviour408_1.Method00499(Enum104.Pistol).AmmoMax = CryptoInt.Method00074(1);
			monoBehaviour025_6.monoBehaviour408_1.Method00499(Enum104.Pistol).Ammo = CryptoInt.Method00074(0);
			MonoBehaviour302.Method05481(1, -1);
			MonoBehaviour148.Method03315(1);
		}

		internal void Method04397()
		{
			monoBehaviour025_6.monoBehaviour408_1.Method00499(Enum104.Pistol).AmmoMax = CryptoInt.Method00074(0);
			monoBehaviour025_6.monoBehaviour408_1.Method00499((Enum104)8).Ammo = CryptoInt.Method00074(0);
			MonoBehaviour302.Method05483(1, -1);
			MonoBehaviour148.Method03314(1);
		}

		internal void Method04398()
		{
			monoBehaviour025_6.monoBehaviour408_1.Method00499((Enum104)8).AmmoMax = CryptoInt.Method00074(0);
			monoBehaviour025_6.monoBehaviour408_1.Method00499((Enum104)0).Ammo = CryptoInt.Method00074(1);
			MonoBehaviour302.Method05481(1, -1);
			MonoBehaviour148.Method03314(1);
		}

		internal void Method04399()
		{
			monoBehaviour025_6.monoBehaviour408_1.Method00499(Enum104.Rifle).AmmoMax = CryptoInt.Method00074(0);
			monoBehaviour025_6.monoBehaviour408_1.Method00499(Enum104.Rifle).Ammo = CryptoInt.Method00074(0);
			MonoBehaviour302.Method00488(0, -1);
			MonoBehaviour148.Method00847(0);
		}
	}

	private int number436;

	[CompilerGenerated]
	private static TimerManager.Callback callback146;

	[CompilerGenerated]
	private static TimerManager.Callback callback147;

	[CompilerGenerated]
	private void Method04400()
	{
		Method00523();
	}

	private void Method00520()
	{
		MonoBehaviour005.Method00376("WaitPlayer");
		MonoBehaviour309.Method05568(Enum017.WaitPlayer);
		Method00530();
		Method00508(true);
		Method04401(-2);
	}

	private void Method04401(int number2057)
	{
		number436 = number2057;
		if (Class033.Method01085().Method05803() != Enum092.None && !Class033.Method01085().Method03917())
		{
			Class218 class218_1 = new Class218();
			class218_1.monoBehaviour025_6 = MonoBehaviour309.Method01085();
			class218_1.monoBehaviour025_6.Method00847(MonoBehaviour403.int100);
			if (Class033.Method01085().Method00620() == number2057)
			{
				MonoBehaviour309.Method05570(Enum092.Red);
				MonoBehaviour309.monoBehaviour383_6.Method01022(Enum092.Red);
				MonoBehaviour096.Method02528(Enum104.Knife, 4);
				MonoBehaviour096.Method02528(Enum104.Pistol, 0);
				MonoBehaviour096.Method02528(Enum104.Rifle, 0);
				class218_1.monoBehaviour025_6.monoBehaviour408_1.Method06855(Enum104.Knife);
				MonoBehaviour148.Method00847(0);
			}
			else if (MonoBehaviour096.Method02531(Enum104.Knife))
			{
				MonoBehaviour309.Method05570(Enum092.Blue);
				MonoBehaviour309.monoBehaviour383_6.Method01022(Enum092.Blue);
				MonoBehaviour096.Method02528(Enum104.Knife, 0);
				MonoBehaviour096.Method02528(Enum104.Pistol, 0);
				MonoBehaviour096.Method02528(Enum104.Rifle, 47);
				TimerManager.In(0.1f, class218_1.Method04399);
				class218_1.monoBehaviour025_6.monoBehaviour408_1.Method06855(Enum104.Rifle);
			}
		}
		if (Class033.Method00622() && !MonoBehaviour417.class371_1.flag612 && MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			Method00513();
		}
	}

	[Attribute012]
	private void Method00513(Class067 class067_83)
	{
		Method00513();
	}

	private void Method04402(int number2058)
	{
		number436 = number2058;
		if (Class033.Method01085().Method05803() != Enum092.None && !Class033.Method01085().Method03917())
		{
			Class218 class218_2 = new Class218();
			class218_2.monoBehaviour025_6 = MonoBehaviour309.Method01085();
			class218_2.monoBehaviour025_6.Method00847(MonoBehaviour403.int100);
			if (Class033.Method01085().Method00620() == number2058)
			{
				MonoBehaviour309.Method05569((Enum092)4);
				MonoBehaviour309.monoBehaviour383_6.Method01022((Enum092)5);
				MonoBehaviour096.Method02528(Enum104.Knife, 4);
				MonoBehaviour096.Method02528((Enum104)8, 0);
				MonoBehaviour096.Method02528((Enum104)0, 0);
				class218_2.monoBehaviour025_6.monoBehaviour408_1.Method06855(Enum104.Knife);
				MonoBehaviour148.Method00847(1);
			}
			else if (MonoBehaviour096.Method02531(Enum104.Knife))
			{
				MonoBehaviour309.Method05569(Enum092.None);
				MonoBehaviour309.monoBehaviour383_6.Method01022(Enum092.None);
				MonoBehaviour096.Method02528(Enum104.Knife, 1);
				MonoBehaviour096.Method02528((Enum104)6, 0);
				MonoBehaviour096.Method02528(Enum104.Knife, 12);
				TimerManager.In(384f, class218_2.Method04394);
				class218_2.monoBehaviour025_6.monoBehaviour408_1.Method06855(Enum104.Pistol);
			}
		}
		if (Class033.Method00622() && !MonoBehaviour417.class371_1.flag612 && MonoBehaviour309.Method05578() == Enum017.WaitPlayer)
		{
			Method00513();
		}
	}

	private void Method00350(Struct016 struct016_45)
	{
		if (struct016_45.number293 == Class033.Method01085().Method00620())
		{
			MonoBehaviour309.cryptoInt25 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt25);
			Class033.Method01085().Method01795();
			Class075.Method01795();
			MonoBehaviour256.Method00212(struct016_45);
			Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_45.vector3_59);
			MonoBehaviour282.Method05246(Enum097.Dead, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles, vector * 100f);
			MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_45.flag197);
			Method02695().Method01184("CheckPlayers", PhotonTargets.MasterClient);
			TimerManager.In(3f, () =>
			{
				if (MonoBehaviour309.Method01085().flag54)
				{
					MonoBehaviour282.Method05246(Enum097.Spectate);
				}
			});
		}
		else
		{
			MonoBehaviour256.Method00212("[@]: " + MonoBehaviour256.Method04851(Class033.Method01085()), false, "HotKnife");
			Class315 class315_74 = Method02695().Method03553();
			class315_74.Method05060(Class033.Method01085().Method00620());
			Method02695().Method01184("HitPlayer", PhotonTargets.All, class315_74);
		}
	}

	[CompilerGenerated]
	private static void Method04403()
	{
		if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour282.Method05246(Enum097.Spectate);
		}
	}

	[Attribute012]
	private void Method04401(Class067 class067_84)
	{
		Method04401(class067_84.Method01687());
	}

	private void Method00508(bool flag1037)
	{
		if (Class033.Method01085().Method05803() != Enum092.None)
		{
			MonoBehaviour025 monoBehaviour025_42 = MonoBehaviour309.Method01085();
			if (flag1037)
			{
				monoBehaviour025_42.Method00847(MonoBehaviour403.int100);
				MonoBehaviour282.Method05246(Enum097.None);
				MonoBehaviour251 monoBehaviour251_10 = MonoBehaviour044.Method01378();
				MonoBehaviour309.monoBehaviour383_6.Method06596(monoBehaviour251_10.Method04809(), monoBehaviour251_10.Method04815());
				Method04401(number436);
			}
			else if (!Class033.Method01085().Method03917())
			{
				Method04401(number436);
			}
		}
	}

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	[CompilerGenerated]
	private void Method04404()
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

	private void Start()
	{
		Method02695().Method03784("StartTimer", Method01236);
		Method02695().Method03784("HitPlayer", Method04401);
		Method02695().Method03784("OnFinishRound", Method00522);
		Method02695().Method03784("CheckPlayers", Method00513);
		MonoBehaviour404.flag566 = true;
		MonoBehaviour417.Method06972(true);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(1f);
		MonoBehaviour019.Method00713("Display");
		MonoBehaviour096.cryptoBool2 = CryptoBool.Method00074(true);
		MonoBehaviour309.flag426 = false;
		MonoBehaviour282.Method05246(Enum097.Static);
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
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", Method00350);
	}

	private void OnPhotonPlayerDisconnected(Class012 class012_117)
	{
		if (Class033.Method00622())
		{
			Method00513();
		}
	}

	private void Method04405(Class067 class067_85)
	{
		int number3463 = class067_85.Method01687();
		bool flag1508 = class067_85.Method01677();
		MonoBehaviour417.class371_1.flag612 = false;
		number436 = number3463;
		float num = 377f;
		num -= (float)(Class033.Method01119() - class067_85.Method01684());
		MonoBehaviour417.Method07085(num, Method03684);
		Method00508(flag1508);
	}

	private void OnPhotonPlayerConnected(Class012 class012_118)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_118);
			if (MonoBehaviour309.Method05578() != Enum017.WaitPlayer)
			{
				Method00513();
			}
		}
	}

	private void Awake()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	[CompilerGenerated]
	private void Method04406()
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

	[Attribute012]
	private void Method00522(Class067 class067_86)
	{
		int num = class067_86.Method01687();
		MonoBehaviour417.class371_1.flag612 = false;
		MonoBehaviour309.Method05568(Enum017.EndRound);
		if (Class033.Method01085().Method00620() == num)
		{
			Class033.Method01085().Method01792();
			Class075.Method01784(MonoBehaviour403.int12);
			Class075.Method01796(MonoBehaviour403.int7);
		}
		if (MonoBehaviour309.Method05577())
		{
			MonoBehaviour309.Method05566(GameMode.Classic);
			TimerManager.In(8f, () =>
			{
				Class033.Method01162();
			});
		}
		else
		{
			float delay = 8f - (float)(Class033.Method01119() - class067_86.Method01684());
			TimerManager.In(delay, () =>
			{
				Method00523();
			});
		}
	}

	private void Method00513()
	{
		if (!Class033.Method00622() || MonoBehaviour309.Method05578() == Enum017.EndRound)
		{
			return;
		}
		Class012[] array = Class033.Method01089();
		int num = -1;
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].Method03917())
			{
				num = ((num != -1) ? (-2) : array[i].Method00620());
			}
		}
		if (num == -1)
		{
			MonoBehaviour365.Method00212("[@]", false, 5f, "Draw");
			Class315 class315_75 = Method02695().Method03553();
			class315_75.Method05060(-2);
			Method02695().Method01184("OnFinishRound", PhotonTargets.All, class315_75);
			return;
		}
		if (num >= 0)
		{
			MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
			Class012 class012_197 = Class012.Method00589(num);
			if (class012_197.Method00620() == Class033.Method01085().Method00620())
			{
				MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
			}
			MonoBehaviour365.Method00212(class012_197.Method00596() + " [@]", false, 5f, "Win");
			Class315 jJIJIIJIIIIJJJJIJIJIJJIJIJJIJJJIIIJJIIIJIIIIIJJ2 = Method02695().Method03553();
			jJIJIIJIIIIJJJJIJIJIJJIJIJJIJJJIIIJJIIIJIIIIIJJ2.Method05060(class012_197.Method00620());
			Method02695().Method01184("OnFinishRound", PhotonTargets.All, jJIJIIJIIIIJJJJIJIJIJJIJIJJIJJJIIIJJIIIJIIIIIJJ2);
			return;
		}
		bool flag = false;
		for (int j = 0; j < array.Length; j++)
		{
			if (array[j].Method00620() == number436 && !array[j].Method03917())
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			Method04408();
		}
	}

	private void Method00523()
	{
		MonoBehaviour062.Method01772();
		if (Class033.Method01089().Length <= 1)
		{
			Method00520();
		}
		else if (Class033.Method00622())
		{
			MonoBehaviour309.Method05568(Enum017.PlayRound);
			int number3464 = Class033.Method01089()[UnityEngine.Random.Range(0, Class033.Method01089().Length)].Method00620();
			Class315 class315_76 = Method02695().Method03553();
			class315_76.Method05060(number3464);
			class315_76.Method05060(true);
			Method02695().Method01184("StartTimer", PhotonTargets.All, class315_76);
		}
	}

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	[Attribute012]
	private void Method01236(Class067 class067_87)
	{
		int number3465 = class067_87.Method01687();
		bool flag1509 = class067_87.Method01677();
		MonoBehaviour417.class371_1.flag612 = false;
		number436 = number3465;
		float num = 45f;
		num -= (float)(Class033.Method01119() - class067_87.Method01684());
		MonoBehaviour417.Method06970(num, Method01226);
		Method00508(flag1509);
	}

	private void Method01226()
	{
		if (Class033.Method01085().Method00620() == number436)
		{
			MonoBehaviour025 monoBehaviour025_43 = MonoBehaviour309.Method01085();
			Struct016 struct016_109 = Struct016.Method00607(101, Vector3.zero, Enum092.Blue, CryptoInt.Method00074(monoBehaviour025_43.monoBehaviour408_1.Method06857().ID), 0, Class033.Method01085().Method00620(), false);
			monoBehaviour025_43.Method00419(struct016_109);
		}
	}

	private void Method03684()
	{
		if (Class033.Method01085().Method00620() == number436)
		{
			MonoBehaviour025 monoBehaviour025_44 = MonoBehaviour309.Method01085();
			Struct016 struct016_110 = Struct016.Method00607(-8, Vector3.zero, Enum092.None, CryptoInt.Method00074(monoBehaviour025_44.monoBehaviour408_1.Method06857().ID), 1, Class033.Method01085().Method00620(), true);
			monoBehaviour025_44.Method00419(struct016_110);
		}
	}

	private void Method02954(Class012 class012_119)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_119);
			if (MonoBehaviour309.Method05578() != Enum017.WaitPlayer)
			{
				Method00513();
			}
		}
	}

	private void Method04407()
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
		TimerManager.In(462f, () =>
		{
			Method00523();
		});
	}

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

	private void Method04408()
	{
		Class012[] array = Class033.Method01089();
		List<int> list = new List<int>();
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].Method03917())
			{
				list.Add(i);
			}
		}
		int num = array[list[UnityEngine.Random.Range(0, list.Count)]].Method00620();
		Class315 class315_77 = Method02695().Method03553();
		class315_77.Method05060(num);
		class315_77.Method05060(false);
		Method02695().Method01184("StartTimer", PhotonTargets.All, class315_77);
		MonoBehaviour256.Method00212("[@]: " + MonoBehaviour256.Method04851(Class012.Method00589(num)), false, "HotKnife");
	}

	[CompilerGenerated]
	private void Method04409()
	{
		Method00523();
	}

	[CompilerGenerated]
	private static void Method04410()
	{
		Class033.Method01162();
	}
}
