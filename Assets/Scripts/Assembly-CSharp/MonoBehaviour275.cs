using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour275 : MonoBehaviour109
{
	private sealed class Class261
	{
		internal Class012 class012_24;

		internal MonoBehaviour275 monoBehaviour275_1;

		internal void Method05199()
		{
			List<byte> list = new List<byte>();
			for (int i = MonoBehaviour403.int0; i < monoBehaviour275_1.arrayOfMonoBehaviour360_1.Length; i++)
			{
				if (!monoBehaviour275_1.arrayOfMonoBehaviour360_1[i].Method06177())
				{
					list.Add((byte)monoBehaviour275_1.arrayOfMonoBehaviour360_1[i].number756);
				}
			}
			Class315 class315_153 = monoBehaviour275_1.Method02700().Method03553();
			class315_153.Method05060(list.ToArray());
			monoBehaviour275_1.Method02699().Method01184("Spanish", class012_24, class315_153);
		}

		internal void Method05200()
		{
			List<byte> list = new List<byte>();
			for (int i = MonoBehaviour403.int0; i < monoBehaviour275_1.arrayOfMonoBehaviour360_1.Length; i += 0)
			{
				if (!monoBehaviour275_1.arrayOfMonoBehaviour360_1[i].Method06177())
				{
					list.Add((byte)monoBehaviour275_1.arrayOfMonoBehaviour360_1[i].number756);
				}
			}
			Class315 class315_154 = monoBehaviour275_1.Method02698().Method03553();
			class315_154.Method05060(list.ToArray());
			monoBehaviour275_1.Method02695().Method01184("S/AINP8Gv5wqKZ5OKYFA8Q==", class012_24, class315_154);
		}

		internal void Method05201()
		{
			List<byte> list = new List<byte>();
			for (int i = MonoBehaviour403.int0; i < monoBehaviour275_1.arrayOfMonoBehaviour360_1.Length; i++)
			{
				if (!monoBehaviour275_1.arrayOfMonoBehaviour360_1[i].Method06177())
				{
					list.Add((byte)monoBehaviour275_1.arrayOfMonoBehaviour360_1[i].number756);
				}
			}
			Class315 class315_155 = monoBehaviour275_1.Method02696().Method03553();
			class315_155.Method05060(list.ToArray());
			monoBehaviour275_1.Method02696().Method01184("initer must be static and has MonoPInvokeCallback Attribute!", class012_24, class315_155);
		}

		internal void Method05202()
		{
			MonoBehaviour309.Method05567(class012_24);
		}

		internal void Method05203()
		{
			MonoBehaviour309.Method05567(class012_24);
		}

		internal void Method05204()
		{
			List<byte> list = new List<byte>();
			for (int i = MonoBehaviour403.int0; i < monoBehaviour275_1.arrayOfMonoBehaviour360_1.Length; i++)
			{
				if (!monoBehaviour275_1.arrayOfMonoBehaviour360_1[i].Method06177())
				{
					list.Add((byte)monoBehaviour275_1.arrayOfMonoBehaviour360_1[i].number756);
				}
			}
			Class315 class315_156 = monoBehaviour275_1.Method02695().Method03553();
			class315_156.Method05060(list.ToArray());
			monoBehaviour275_1.Method02699().Method01184(")", class012_24, class315_156);
		}

		internal void Method05205()
		{
			MonoBehaviour309.Method05567(class012_24);
		}

		internal void Method05206()
		{
			MonoBehaviour309.Method05567(class012_24);
		}

		internal void Method05207()
		{
			List<byte> list = new List<byte>();
			for (int i = MonoBehaviour403.int0; i < monoBehaviour275_1.arrayOfMonoBehaviour360_1.Length; i++)
			{
				if (!monoBehaviour275_1.arrayOfMonoBehaviour360_1[i].Method06177())
				{
					list.Add((byte)monoBehaviour275_1.arrayOfMonoBehaviour360_1[i].number756);
				}
			}
			Class315 class315_157 = monoBehaviour275_1.Method02695().Method03553();
			class315_157.Method05060(list.ToArray());
			monoBehaviour275_1.Method02695().Method01184("DeactiveBlocks", class012_24, class315_157);
		}
	}

	private sealed class Class262
	{
		internal double doubleValue5;

		internal float number581;

		internal MonoBehaviour275 monoBehaviour275_2;

		internal void Method05208()
		{
			number581 -= (float)(Class033.Method01119() - doubleValue5);
			MonoBehaviour417.Method06970(number581, monoBehaviour275_2.Method01226);
		}

		internal void Method05209()
		{
			number581 -= (float)(Class033.Method01119() - doubleValue5);
			MonoBehaviour417.Method07087(number581, monoBehaviour275_2.Method03684);
		}

		internal void Method05210()
		{
			number581 -= (float)(Class033.Method01119() - doubleValue5);
			MonoBehaviour417.Method07085(number581, monoBehaviour275_2.Method03684);
		}

		internal void Method05211()
		{
			number581 -= (float)(Class033.Method01119() - doubleValue5);
			MonoBehaviour417.Method06970(number581, monoBehaviour275_2.Method03684);
		}

		internal void Method05212()
		{
			number581 -= (float)(Class033.Method01119() - doubleValue5);
			MonoBehaviour417.Method06970(number581, monoBehaviour275_2.Method03684);
		}

		internal void Method05213()
		{
			number581 -= (float)(Class033.Method01119() - doubleValue5);
			MonoBehaviour417.Method07087(number581, monoBehaviour275_2.Method03684);
		}
	}

	public MonoBehaviour360[] arrayOfMonoBehaviour360_1;

	private bool flag397;

	private int number582;

	private static MonoBehaviour275 monoBehaviour275_3;

	[Attribute012]
	private void Method05214(Class067 class067_139)
	{
		byte b = class067_139.Method01686();
		for (int i = MonoBehaviour403.int0; i < arrayOfMonoBehaviour360_1.Length; i++)
		{
			if (arrayOfMonoBehaviour360_1[i].number756 == b)
			{
				arrayOfMonoBehaviour360_1[i].Method02270(false);
			}
		}
	}

	[CompilerGenerated]
	private void Method05215()
	{
		if (MonoBehaviour309.Method05578() != Enum017.WaitPlayer)
		{
			return;
		}
		if (Class033.Method01089().Length <= MonoBehaviour403.int1)
		{
			Method00530();
			return;
		}
		MonoBehaviour309.Method05568(Enum017.StartRound);
		TimerManager.In(MonoBehaviour403.int4, () =>
		{
			Method00523();
		});
	}

	private int Method02949(int number2311)
	{
		if (number2311 >= MonoBehaviour403.int8)
		{
			return MonoBehaviour403.int2;
		}
		return MonoBehaviour403.int1;
	}

	[CompilerGenerated]
	private void Method05216()
	{
		Method00523();
	}

	private void Method01226()
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int5, "Survivors Win");
			Method02695().Method01184("OnFinishRound", PhotonTargets.All);
		}
	}

	private void Method00350(Struct016 struct016_52)
	{
		if (MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			Class033.Method01085().Method01795();
			Class075.Method01795();
		}
		if (MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			MonoBehaviour256.Method00212(struct016_52);
			if (struct016_52.enum092_3 == Enum092.Blue)
			{
				MonoBehaviour214.Method00549(struct016_52);
			}
		}
		if (MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_52.vector3_59);
			MonoBehaviour282.Method05246(Enum097.Dead, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles, vector * MonoBehaviour403.int100);
			MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_52.flag197);
		}
		else
		{
			Method00508();
		}
		if (struct016_52.Method02985())
		{
			Class315 class315_158 = Method02695().Method03553();
			class315_158.Method05060(struct016_52.Method00016());
			Method02695().Method01184("OnKilledPlayer", Class012.Method00589(struct016_52.number293), class315_158);
		}
		if (MonoBehaviour309.Method05578() != Enum017.PlayRound)
		{
			return;
		}
		Method02695().Method01184("CheckPlayers", PhotonTargets.MasterClient);
		TimerManager.In((!struct016_52.Method02985()) ? MonoBehaviour403.int1 : MonoBehaviour403.int3, () =>
		{
			if (MonoBehaviour309.Method01085().flag54)
			{
				Method05224();
			}
		});
	}

	[Attribute012]
	private void Method01236(Class067 class067_140)
	{
		MonoBehaviour005.Method00376("StartRound");
		Method00508();
		MonoBehaviour067.Method00549(Class214.Method00607("Infestation will start in 20 seconds"));
		float num = MonoBehaviour403.int20;
		num -= (float)(Class033.Method01119() - class067_140.Method01684());
		number582 = TimerManager.In(num, () =>
		{
			if (Class033.Method00622())
			{
				List<Class012> list = Class033.Method01089().ToList();
				int num2 = Method02949(list.Count);
				string text = string.Empty;
				for (int i = 0; i < num2; i++)
				{
					int index = UnityEngine.Random.Range(MonoBehaviour403.int0, list.Count);
					text = text + list[index].Method00620() + "#";
					list.RemoveAt(index);
				}
				Class315 class315_159 = Method02695().Method03553();
				class315_159.Method05060(text);
				Method02695().Method01184("OnSendKillerInfo", PhotonTargets.All, class315_159);
			}
			MonoBehaviour309.Method05568(Enum017.PlayRound);
		});
	}

	private void Method05217(Class067 class067_141)
	{
		MonoBehaviour005.Method00376("c# exception:");
		Method00508();
		MonoBehaviour067.Method00549(Class214.Method00607("Yes", false));
		float num = MonoBehaviour403.int20;
		num -= (float)(Class033.Method01119() - class067_141.Method01684());
		number582 = TimerManager.In(num, () =>
		{
			if (Class033.Method00622())
			{
				List<Class012> list = Class033.Method01089().ToList();
				int num2 = Method02949(list.Count);
				string text = string.Empty;
				for (int i = 0; i < num2; i++)
				{
					int index = UnityEngine.Random.Range(MonoBehaviour403.int0, list.Count);
					text = text + list[index].Method00620() + "#";
					list.RemoveAt(index);
				}
				Class315 class315_159 = Method02695().Method03553();
				class315_159.Method05060(text);
				Method02695().Method01184("OnSendKillerInfo", PhotonTargets.All, class315_159);
			}
			MonoBehaviour309.Method05568(Enum017.PlayRound);
		});
	}

	private void Method03684()
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.cryptoInt24 = CryptoInt.Method00181(MonoBehaviour309.cryptoInt24);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("invalid arguments to UnityEngine.Quaternion.LookRotation!", true, MonoBehaviour403.int5, "c# exception:");
			Method02696().Method01184("(Clone)", PhotonTargets.All);
		}
	}

	[CompilerGenerated]
	private void Method05218()
	{
		if (MonoBehaviour309.Method01085().flag54)
		{
			Method05224();
		}
	}

	private void Method05219()
	{
		if (MonoBehaviour309.Method05578() == Enum017.WaitPlayer)
		{
			if (Class033.Method01089().Length <= MonoBehaviour403.int1)
			{
				Method00530();
				return;
			}
			MonoBehaviour309.Method05568(Enum017.WaitPlayer);
			TimerManager.In(MonoBehaviour403.int4, Method05221);
		}
	}

	private void OnPhotonPlayerDisconnected(Class012 class012_137)
	{
		if (Class033.Method00622())
		{
			Method00513();
		}
	}

	private void Awake()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		if (Class033.Method01084().Method05811() != GameMode.ZombieSurvival)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		monoBehaviour275_3 = this;
		if (Class280.Method05497() == "Escape")
		{
			flag397 = true;
		}
	}

	public static void Method02957(byte byteValue242)
	{
		Class315 class315_160 = monoBehaviour275_3.Method02695().Method03553();
		class315_160.Method05060(byteValue242);
		monoBehaviour275_3.Method02695().Method01184("PhotonClickButton", PhotonTargets.All, class315_160);
	}

	[CompilerGenerated]
	private void Method05220()
	{
		if (Class033.Method00622())
		{
			Method00513();
		}
	}

	private void Method05221()
	{
		Method00523();
	}

	[Attribute012]
	private void Method05222(Class067 class067_142)
	{
		byte b = class067_142.Method01686();
		for (int i = MonoBehaviour403.int0; i < arrayOfMonoBehaviour360_1.Length; i++)
		{
			if (arrayOfMonoBehaviour360_1[i].number756 == b)
			{
				arrayOfMonoBehaviour360_1[i].Method03996();
				if (Class033.Method00622() && arrayOfMonoBehaviour360_1[i].number757 == MonoBehaviour403.int0)
				{
					Class315 class315_161 = monoBehaviour275_3.Method02695().Method03553();
					class315_161.Method05060(b);
					Method02695().Method01184("DeactiveBlock", PhotonTargets.All, class315_161);
				}
			}
		}
	}

	[Attribute012]
	private void Method00354(Class067 class067_143)
	{
		Struct016 struct016_118 = Struct016.Method00028(class067_143.Method01688());
		MonoBehaviour005.Method00376("KillPlayer", struct016_118);
		Class033.Method01085().Method01792();
		Class075.Method01792();
		MonoBehaviour214.Method04291(class067_143.class012_3.Method00620());
		if (struct016_118.flag197)
		{
			if (struct016_118.enum092_3 == Enum092.Red)
			{
				Class075.Method01784(MonoBehaviour403.int10);
				Class075.Method01796(MonoBehaviour403.int5);
			}
			else
			{
				Class075.Method01784(MonoBehaviour403.int15);
				Class075.Method01796(MonoBehaviour403.int10);
			}
			Class075.Method01794();
		}
		else if (struct016_118.enum092_3 == Enum092.Red)
		{
			Class075.Method01784(MonoBehaviour403.int5);
			Class075.Method01796(MonoBehaviour403.int4);
		}
		else
		{
			Class075.Method01784(MonoBehaviour403.int5);
			Class075.Method01796(MonoBehaviour403.int8);
		}
	}

	[CompilerGenerated]
	private void Method05223()
	{
		if (Class033.Method00622())
		{
			List<Class012> list = Class033.Method01089().ToList();
			int num = Method02949(list.Count);
			string text = string.Empty;
			for (int i = 0; i < num; i++)
			{
				int index = UnityEngine.Random.Range(MonoBehaviour403.int0, list.Count);
				text = text + list[index].Method00620() + "#";
				list.RemoveAt(index);
			}
			Class315 class315_162 = Method02695().Method03553();
			class315_162.Method05060(text);
			Method02695().Method01184("OnSendKillerInfo", PhotonTargets.All, class315_162);
		}
		MonoBehaviour309.Method05568(Enum017.PlayRound);
	}

	private void Method00530()
	{
		MonoBehaviour256.Method00212(Class214.Method00607("Waiting for other players"), true);
		TimerManager.In(MonoBehaviour403.int4, () =>
		{
			if (MonoBehaviour309.Method05578() == Enum017.WaitPlayer)
			{
				if (Class033.Method01089().Length <= MonoBehaviour403.int1)
				{
					Method00530();
				}
				else
				{
					MonoBehaviour309.Method05568(Enum017.StartRound);
					TimerManager.In(MonoBehaviour403.int4, () =>
					{
						Method00523();
					});
				}
			}
		});
	}

	private void Method00513()
	{
		if (!Class033.Method00622() || MonoBehaviour309.Method05578() != Enum017.PlayRound)
		{
			return;
		}
		Class012[] array = Class033.Method01089();
		bool flag = false;
		bool flag2 = false;
		for (int i = MonoBehaviour403.int0; i < array.Length; i++)
		{
			if (array[i].Method05803() == Enum092.Blue && !array[i].Method03917())
			{
				flag = true;
				break;
			}
		}
		for (int j = MonoBehaviour403.int0; j < array.Length; j++)
		{
			if (array[j].Method05803() == Enum092.Red)
			{
				flag2 = true;
				break;
			}
		}
		if (!flag)
		{
			MonoBehaviour309.cryptoInt25 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt25);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int5, "Zombie Win");
			Method02695().Method01184("OnFinishRound", PhotonTargets.All);
		}
		else if (!flag2)
		{
			MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int5, "Survivors Win");
			Method02695().Method01184("OnFinishRound", PhotonTargets.All);
		}
	}

	private void OnPhotonPlayerConnected(Class012 class012_138)
	{
		Class261 class261_1 = new Class261();
		class261_1.class012_24 = class012_138;
		class261_1.monoBehaviour275_1 = this;
		if (!Class033.Method00622())
		{
			return;
		}
		TimerManager.In(MonoBehaviour403.float05, class261_1.Method05202);
		if (MonoBehaviour309.Method05578() != Enum017.WaitPlayer)
		{
			Method00513();
			if (MonoBehaviour417.class371_1.flag612)
			{
				Class315 class315_163 = Method02695().Method03553();
				class315_163.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
				Method02695().Method01184("UpdateTimer", class261_1.class012_24, class315_163);
			}
		}
		if (arrayOfMonoBehaviour360_1 != null && arrayOfMonoBehaviour360_1.Length > MonoBehaviour403.int0)
		{
			TimerManager.In(2f, class261_1.Method05207);
		}
	}

	[Attribute012]
	private void Method00509(Class067 class067_144)
	{
		byte[] array = class067_144.Method01688();
		for (int i = MonoBehaviour403.int0; i < arrayOfMonoBehaviour360_1.Length; i++)
		{
			for (int j = MonoBehaviour403.int0; j < array.Length; j++)
			{
				if (arrayOfMonoBehaviour360_1[i].number756 == array[j])
				{
					arrayOfMonoBehaviour360_1[i].Method02270(false);
				}
			}
		}
	}

	[Attribute012]
	private void Method02962(Class067 class067_145)
	{
		MonoBehaviour005.Method00376("ZombieClickButton", class067_145.Method01686());
	}

	private void Method05224()
	{
		MonoBehaviour025 monoBehaviour025_52 = MonoBehaviour309.Method01085();
		monoBehaviour025_52.flag58 = true;
		monoBehaviour025_52.flag59 = true;
		MonoBehaviour309.Method05570(Enum092.Red);
		if (flag397)
		{
			monoBehaviour025_52.cryptoInt1 = CryptoInt.Method00074(MonoBehaviour403.int15);
		}
		monoBehaviour025_52.cryptoInt3_2 = CryptoInt3.Method00074(MonoBehaviour403.int1000);
		monoBehaviour025_52.Method00847(MonoBehaviour403.int1000);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01368().Method04809(), MonoBehaviour044.Method01368().Method04815());
		monoBehaviour025_52.Method00845(MonoBehaviour403.float019);
		monoBehaviour025_52.monoBehaviour041_1.GetComponent<Camera>().fieldOfView = MonoBehaviour403.int100;
		MonoBehaviour096.Method02528(Enum104.Knife, MonoBehaviour403.int17);
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
		monoBehaviour025_52.monoBehaviour408_1.Method06855(Enum104.Knife);
	}

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	[Attribute012]
	private void Method02953(Class067 class067_146)
	{
		string[] array = class067_146.Method01676().Split("#"[MonoBehaviour403.int0]);
		bool flag = false;
		for (int i = MonoBehaviour403.int0; i < array.Length - MonoBehaviour403.int1; i++)
		{
			if (Class033.Method01085().Method00620() == int.Parse(array[i]))
			{
				flag = true;
				break;
			}
		}
		MonoBehaviour067.Method00549(Class214.Method00607("Infestation started"));
		float num = MonoBehaviour403.int300;
		num -= (float)(Class033.Method01119() - class067_146.Method01684());
		MonoBehaviour417.Method06970(num, Method01226);
		if (flag)
		{
			Method05224();
		}
		TimerManager.In(MonoBehaviour403.int3, () =>
		{
			if (Class033.Method00622())
			{
				Method00513();
			}
		});
	}

	[Attribute012]
	private void Method01231(Class067 class067_147)
	{
		Class262 class262_1 = new Class262();
		class262_1.monoBehaviour275_2 = this;
		class262_1.number581 = class067_147.Method01673();
		class262_1.doubleValue5 = class067_147.Method01684();
		TimerManager.In(MonoBehaviour403.float15, class262_1.Method05208);
	}

	private void Method00525(Class067 class067_148)
	{
		Method00513();
	}

	public static void Method05225(byte byteValue243)
	{
		Class315 class315_164 = monoBehaviour275_3.Method02695().Method03553();
		class315_164.Method05060(byteValue243);
		monoBehaviour275_3.Method02695().Method01184("PhotonAddDamage", PhotonTargets.All, class315_164);
	}

	private void Start()
	{
		Method02695().Method03784("StartTimer", Method01236);
		Method02695().Method03784("UpdateTimer", Method01231);
		Method02695().Method03784("OnSendKillerInfo", Method02953);
		Method02695().Method03784("OnKilledPlayer", Method00354);
		Method02695().Method03784("OnFinishRound", Method00522);
		Method02695().Method03784("CheckPlayers", Method00513);
		Method02695().Method03784("PhotonAddDamage", Method05222);
		Method02695().Method03784("DeactiveBlock", Method05214);
		Method02695().Method03784("DeactiveBlocks", Method00509);
		Method02695().Method03784("PhotonClickButton", Method02962);
		MonoBehaviour417.Method06972(true, MonoBehaviour403.int20);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(MonoBehaviour403.int1);
		MonoBehaviour019.Method00713("Display");
		MonoBehaviour309.cryptoInt23 = CryptoInt.Method00074(MonoBehaviour403.int20);
		MonoBehaviour282.Method05246(Enum097.Static);
		TimerManager.In(MonoBehaviour403.int1, () =>
		{
			if (Class033.Method00622())
			{
				Method00520();
			}
			else if (MonoBehaviour309.Method05578() == Enum017.WaitPlayer || MonoBehaviour309.Method05578() == Enum017.StartRound)
			{
				Method00508();
			}
			else
			{
				Method05224();
			}
		});
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", Method00350);
	}

	private void Method00520()
	{
		MonoBehaviour005.Method00376("WaitPlayer");
		MonoBehaviour309.Method05568(Enum017.WaitPlayer);
		Method00530();
		Method00508();
	}

	[CompilerGenerated]
	private void Method05226()
	{
		Method00523();
	}

	private void Method00523()
	{
		MonoBehaviour214.Method02412();
		MonoBehaviour062.Method01772();
		if (Class033.Method01089().Length <= MonoBehaviour403.int1)
		{
			Method00520();
		}
		else if (Class033.Method00622())
		{
			MonoBehaviour309.Method05568(Enum017.StartRound);
			Method02695().Method01184("StartTimer", PhotonTargets.All);
		}
	}

	[Attribute012]
	private void Method00513(Class067 class067_149)
	{
		Method00513();
	}

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	private void Method00932()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	private void Method00508()
	{
		MonoBehaviour025 monoBehaviour025_53 = MonoBehaviour309.Method01085();
		monoBehaviour025_53.flag58 = false;
		monoBehaviour025_53.flag59 = false;
		MonoBehaviour309.Method05570(Enum092.Blue);
		if (!flag397)
		{
			monoBehaviour025_53.cryptoInt1 = CryptoInt.Method00074(MonoBehaviour403.int0);
		}
		monoBehaviour025_53.cryptoInt3_2 = CryptoInt3.Method00074(MonoBehaviour403.int100);
		monoBehaviour025_53.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01368().Method04809(), MonoBehaviour044.Method01368().Method04815());
		monoBehaviour025_53.Method00845(MonoBehaviour403.float018);
		monoBehaviour025_53.monoBehaviour041_1.GetComponent<Camera>().fieldOfView = MonoBehaviour403.int60;
		MonoBehaviour096.Method02528(Enum104.Knife, MonoBehaviour047.Method01550(Enum104.Knife));
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour047.Method01550(Enum104.Pistol));
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour047.Method01550(Enum104.Rifle));
		WeaponCustomData weaponCustomData = new WeaponCustomData();
		weaponCustomData.CustomData = false;
		weaponCustomData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(MonoBehaviour096.Method02532(Enum104.Rifle).MaxAmmo) * ((!flag397) ? MonoBehaviour403.int5 : MonoBehaviour403.int10));
		WeaponCustomData weaponCustomData2 = new WeaponCustomData();
		weaponCustomData2.CustomData = false;
		weaponCustomData2.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(MonoBehaviour096.Method02532(Enum104.Pistol).MaxAmmo) * ((!flag397) ? MonoBehaviour403.int5 : MonoBehaviour403.int10));
		monoBehaviour025_53.monoBehaviour408_1.Method06855(Enum104.Rifle, null, weaponCustomData2, weaponCustomData);
	}

	[CompilerGenerated]
	private void Method05227()
	{
		if (Class033.Method00622())
		{
			Method00520();
		}
		else if (MonoBehaviour309.Method05578() == Enum017.WaitPlayer || MonoBehaviour309.Method05578() == Enum017.StartRound)
		{
			Method00508();
		}
		else
		{
			Method05224();
		}
	}

	[Attribute012]
	private void Method00522(Class067 class067_150)
	{
		TimerManager.Cancel(number582);
		MonoBehaviour417.class371_1.flag612 = false;
		MonoBehaviour309.Method05568(Enum017.EndRound);
		if (MonoBehaviour309.Method05577())
		{
			MonoBehaviour309.Method05566(GameMode.ZombieSurvival);
			return;
		}
		float delay = (float)MonoBehaviour403.int6 - (float)(Class033.Method01119() - class067_150.Method01684());
		TimerManager.In(delay, () =>
		{
			Method00523();
		});
	}
}
