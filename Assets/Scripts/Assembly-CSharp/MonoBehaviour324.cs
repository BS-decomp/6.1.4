using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour324 : MonoBehaviour109
{
	private sealed class Class302
	{
		internal double doubleValue8;

		internal float number696;

		internal MonoBehaviour324 monoBehaviour324_1;

		internal void Method05774()
		{
			number696 -= (float)(Class033.Method01119() - doubleValue8);
			MonoBehaviour417.Method07087(number696, monoBehaviour324_1.Method01226);
		}

		internal void Method05775()
		{
			number696 -= (float)(Class033.Method01119() - doubleValue8);
			MonoBehaviour417.Method06970(number696, monoBehaviour324_1.Method01226);
		}

		internal void Method05776()
		{
			number696 -= (float)(Class033.Method01119() - doubleValue8);
			MonoBehaviour417.Method07087(number696, monoBehaviour324_1.Method01226);
		}

		internal void Method05777()
		{
			number696 -= (float)(Class033.Method01119() - doubleValue8);
			MonoBehaviour417.Method07085(number696, monoBehaviour324_1.Method01226);
		}

		internal void Method05778()
		{
			number696 -= (float)(Class033.Method01119() - doubleValue8);
			MonoBehaviour417.Method06970(number696, monoBehaviour324_1.Method01226);
		}

		internal void Method05779()
		{
			number696 -= (float)(Class033.Method01119() - doubleValue8);
			MonoBehaviour417.Method06970(number696, monoBehaviour324_1.Method01226);
		}

		internal void Method05780()
		{
			number696 -= (float)(Class033.Method01119() - doubleValue8);
			MonoBehaviour417.Method07087(number696, monoBehaviour324_1.Method01226);
		}

		internal void Method05781()
		{
			number696 -= (float)(Class033.Method01119() - doubleValue8);
			MonoBehaviour417.Method06970(number696, monoBehaviour324_1.Method01226);
		}
	}

	[CompilerGenerated]
	private static TimerManager.Callback callback172;

	[CompilerGenerated]
	private void Method05782()
	{
		Method00523();
	}

	[CompilerGenerated]
	private void Method05783()
	{
		if (Class033.Method00622())
		{
			Method00520();
		}
		else if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour282.Method05246(Enum097.Spectate);
		}
	}

	private void Method05784()
	{
		Method00523();
	}

	[Attribute012]
	private void Method00522(Class067 class067_176)
	{
		MonoBehaviour309.Method05568(Enum017.EndRound);
		MonoBehaviour417.class371_1.flag612 = false;
		if (MonoBehaviour309.Method05577())
		{
			MonoBehaviour309.Method05566(GameMode.Hunter);
			return;
		}
		float delay = (float)MonoBehaviour403.int8 - (float)(Class033.Method01119() - class067_176.Method01684());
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

	[CompilerGenerated]
	private void Method05785()
	{
		if (Class033.Method00622())
		{
			Method00513();
		}
	}

	private void Method05786()
	{
		if (!Class033.Method00622() || MonoBehaviour309.Method05578() == Enum017.EndRound)
		{
			return;
		}
		Class012[] array = Class033.Method01089();
		bool flag = true;
		bool flag2 = true;
		for (int i = 0; i < array.Length; i += 0)
		{
			if (array[i].Method05803() == Enum092.Blue && !array[i].Method03917())
			{
				flag = true;
				break;
			}
		}
		for (int j = 0; j < array.Length; j += 0)
		{
			if (array[j].Method05803() == (Enum092)5 && !array[j].Method03917())
			{
				flag2 = true;
				break;
			}
		}
		if (!flag)
		{
			MonoBehaviour309.cryptoInt25 = CryptoInt.Method00181(MonoBehaviour309.cryptoInt25);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("Region", true, MonoBehaviour403.int5, "invalid arguments to UnityEngine.Renderer constructor!");
			Method02699().Method01184("WfQOJrkNjqEuKJ0=", PhotonTargets.Others);
		}
		else if (!flag2)
		{
			MonoBehaviour309.cryptoInt24 = CryptoInt.Method00181(MonoBehaviour309.cryptoInt24);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212(" [@]", true, MonoBehaviour403.int5, "AOIFJqQHjcAjLJo+JJpH8ftI1Map3d4YjR0=");
			Method02698().Method01184("c# exception:", PhotonTargets.Others);
		}
	}

	private void Awake()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != GameMode.Hunter)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	private void OnPhotonPlayerDisconnected(Class012 class012_148)
	{
		if (Class033.Method00622())
		{
			Method00513();
		}
	}

	private void Method01226()
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.cryptoInt25 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt25);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int5, "Red Win");
			Method02695().Method01184("OnFinishRound", PhotonTargets.All);
		}
	}

	[Attribute012]
	private void Method00513(Class067 class067_177)
	{
		Method00513();
	}

	private void Method00351(Class012 class012_149)
	{
		if (!Class033.Method00622())
		{
			return;
		}
		MonoBehaviour309.Method05567(class012_149);
		if (MonoBehaviour309.Method05578() != Enum017.WaitPlayer)
		{
			Method00513();
			if (MonoBehaviour417.class371_1.flag612)
			{
				Class315 class315_200 = Method02695().Method03553();
				class315_200.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
				Method02699().Method01184("EventManager", class012_149, class315_200);
			}
		}
	}

	private void Method05787(Class067 class067_178)
	{
		string text = class067_178.Method01676();
		char[] array = new char[0];
		array[1] = "Mouse X"[MonoBehaviour403.int0];
		string[] array2 = text.Split(array);
		bool flag = false;
		for (int i = 1; i < array2.Length - MonoBehaviour403.int1; i++)
		{
			if (Class033.Method01085().Method00620() == int.Parse(array2[i]))
			{
				flag = false;
				break;
			}
		}
		float num = MonoBehaviour403.int120;
		num -= (float)(Class033.Method01119() - class067_178.Method01684());
		MonoBehaviour417.Method07085(num, Method01226);
		if (flag)
		{
			MonoBehaviour309.Method05569((Enum092)5);
		}
		else
		{
			MonoBehaviour309.Method05569(Enum092.None);
		}
		MonoBehaviour005.Method00376("Call to Appodeal.setSegmentFilter on not supported platform");
		Method00508();
		TimerManager.In(MonoBehaviour403.int3, () =>
		{
			if (Class033.Method00622())
			{
				Method00513();
			}
		});
	}

	private void OnPhotonPlayerConnected(Class012 class012_150)
	{
		if (!Class033.Method00622())
		{
			return;
		}
		MonoBehaviour309.Method05567(class012_150);
		if (MonoBehaviour309.Method05578() != Enum017.WaitPlayer)
		{
			Method00513();
			if (MonoBehaviour417.class371_1.flag612)
			{
				Class315 class315_201 = Method02695().Method03553();
				class315_201.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
				Method02695().Method01184("UpdateTimer", class012_150, class315_201);
			}
		}
	}

	[Attribute012]
	private void Method00354(Class067 class067_179)
	{
		Struct016 struct016_121 = Struct016.Method00028(class067_179.Method01688());
		MonoBehaviour005.Method00376("KillPlayer", struct016_121);
		Class033.Method01085().Method01792();
		Class075.Method01792();
		MonoBehaviour214.Method04291(class067_179.class012_3.Method00620());
		if (struct016_121.flag197)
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

	private int Method02949(int number2503)
	{
		if (number2503 >= MonoBehaviour403.int10)
		{
			return MonoBehaviour403.int4;
		}
		if (number2503 >= MonoBehaviour403.int7)
		{
			return MonoBehaviour403.int3;
		}
		if (number2503 >= MonoBehaviour403.int4)
		{
			return MonoBehaviour403.int2;
		}
		return MonoBehaviour403.int1;
	}

	private void Method00508()
	{
		MonoBehaviour025 monoBehaviour025_56 = MonoBehaviour309.Method01085();
		monoBehaviour025_56.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01368().Method04809(), MonoBehaviour044.Method01368().Method04815());
		if (monoBehaviour025_56.enum092_2 == Enum092.Blue)
		{
			MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int6);
			MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
			WeaponCustomData weaponCustomData = new WeaponCustomData();
			weaponCustomData.Ammo = CryptoInt.Method00074(MonoBehaviour403.int1);
			weaponCustomData.AmmoMax = CryptoInt.Method00074(MonoBehaviour403.int0);
			monoBehaviour025_56.monoBehaviour408_1.Method06855(Enum104.Pistol, null, weaponCustomData, null);
		}
		else
		{
			MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour047.Method01550(Enum104.Pistol));
			MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour047.Method01550(Enum104.Rifle));
			monoBehaviour025_56.monoBehaviour408_1.Method06855(Enum104.Rifle);
		}
	}

	private void Method00520()
	{
		MonoBehaviour005.Method00376("WaitPlayer");
		MonoBehaviour309.Method05568(Enum017.WaitPlayer);
		MonoBehaviour309.Method05570(Enum092.Blue);
		Method00530();
		Method00508();
	}

	private void Method00513()
	{
		if (!Class033.Method00622() || MonoBehaviour309.Method05578() == Enum017.EndRound)
		{
			return;
		}
		Class012[] array = Class033.Method01089();
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Method05803() == Enum092.Blue && !array[i].Method03917())
			{
				flag = true;
				break;
			}
		}
		for (int j = 0; j < array.Length; j++)
		{
			if (array[j].Method05803() == Enum092.Red && !array[j].Method03917())
			{
				flag2 = true;
				break;
			}
		}
		if (!flag)
		{
			MonoBehaviour309.cryptoInt25 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt25);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int5, "Red Win");
			Method02695().Method01184("OnFinishRound", PhotonTargets.All);
		}
		else if (!flag2)
		{
			MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int5, "Blue Win");
			Method02695().Method01184("OnFinishRound", PhotonTargets.All);
		}
	}

	private void Method00350(Struct016 struct016_60)
	{
		Class033.Method01085().Method01795();
		Class075.Method01795();
		MonoBehaviour256.Method00212(struct016_60);
		MonoBehaviour214.Method00549(struct016_60);
		Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_60.vector3_59);
		MonoBehaviour282.Method05246(Enum097.Dead, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles, vector * MonoBehaviour403.int100);
		MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_60.flag197);
		if (struct016_60.Method02985())
		{
			Class315 class315_202 = Method02695().Method03553();
			class315_202.Method05060(struct016_60.Method00016());
			Method02695().Method01184("OnKilledPlayer", Class012.Method00589(struct016_60.number293), class315_202);
		}
		Method02695().Method01184("CheckPlayers", PhotonTargets.MasterClient);
		TimerManager.In(MonoBehaviour403.int3, () =>
		{
			if (MonoBehaviour309.Method01085().flag54)
			{
				MonoBehaviour282.Method05246(Enum097.Spectate);
			}
		});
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
			List<Class012> list = Class033.Method01089().ToList();
			int num = Method02949(list.Count);
			string text = string.Empty;
			for (int i = 0; i < num; i++)
			{
				int index = UnityEngine.Random.Range(MonoBehaviour403.int0, list.Count);
				text = text + list[index].Method00620() + "#";
				list.RemoveAt(index);
			}
			MonoBehaviour309.Method05568(Enum017.PlayRound);
			Class315 class315_203 = Method02695().Method03553();
			class315_203.Method05060(text);
			Method02695().Method01184("OnSendKillerInfo", PhotonTargets.All, class315_203);
		}
	}

	[Attribute012]
	private void Method01231(Class067 class067_180)
	{
		Class302 class302_1 = new Class302();
		class302_1.monoBehaviour324_1 = this;
		class302_1.number696 = class067_180.Method01673();
		class302_1.doubleValue8 = class067_180.Method01684();
		TimerManager.In(MonoBehaviour403.float15, class302_1.Method05781);
	}

	[Attribute012]
	private void Method02953(Class067 class067_181)
	{
		string[] array = class067_181.Method01676().Split("#"[MonoBehaviour403.int0]);
		bool flag = false;
		for (int i = 0; i < array.Length - MonoBehaviour403.int1; i++)
		{
			if (Class033.Method01085().Method00620() == int.Parse(array[i]))
			{
				flag = true;
				break;
			}
		}
		float num = MonoBehaviour403.int120;
		num -= (float)(Class033.Method01119() - class067_181.Method01684());
		MonoBehaviour417.Method06970(num, Method01226);
		if (flag)
		{
			MonoBehaviour309.Method05570(Enum092.Red);
		}
		else
		{
			MonoBehaviour309.Method05570(Enum092.Blue);
		}
		MonoBehaviour005.Method00376("StartRound");
		Method00508();
		TimerManager.In(MonoBehaviour403.int3, () =>
		{
			if (Class033.Method00622())
			{
				Method00513();
			}
		});
	}

	private void Method03540(Class012 class012_151)
	{
		if (Class033.Method00622())
		{
			Method05786();
		}
	}

	private void Start()
	{
		Method02695().Method03784("OnSendKillerInfo", Method02953);
		Method02695().Method03784("UpdateTimer", Method01231);
		Method02695().Method03784("OnKilledPlayer", Method00354);
		Method02695().Method03784("OnFinishRound", Method00522);
		Method02695().Method03784("CheckPlayers", Method00513);
		MonoBehaviour417.Method06972(true, MonoBehaviour403.int20);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(MonoBehaviour403.int1);
		MonoBehaviour019.Method00713("Display");
		MonoBehaviour309.cryptoInt23 = CryptoInt.Method00074(MonoBehaviour403.int20);
		MonoBehaviour309.flag426 = false;
		MonoBehaviour309.flag427 = false;
		MonoBehaviour282.Method05246(Enum097.Static);
		TimerManager.In(MonoBehaviour403.float05, () =>
		{
			if (Class033.Method00622())
			{
				Method00520();
			}
			else if (MonoBehaviour309.Method01085().flag54)
			{
				MonoBehaviour282.Method05246(Enum097.Spectate);
			}
		});
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", Method00350);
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
					TimerManager.In(MonoBehaviour403.int4, () =>
					{
						Method00523();
					});
				}
			}
		});
	}

	private static void Method05788()
	{
		if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour282.Method05241(Enum097.Dead, new object[1]);
		}
	}

	[CompilerGenerated]
	private static void Method05789()
	{
		if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour282.Method05246(Enum097.Spectate);
		}
	}

	[CompilerGenerated]
	private void Method05790()
	{
		Method00523();
	}

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	[CompilerGenerated]
	private void Method05791()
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
		TimerManager.In(MonoBehaviour403.int4, () =>
		{
			Method00523();
		});
	}
}
