using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour081 : MonoBehaviour109
{
	private sealed class Class101
	{
		internal Class012 class012_5;

		internal MonoBehaviour081 monoBehaviour081_1;

		internal void Method02183()
		{
			Class315 class315_22 = monoBehaviour081_1.Method02700().Method03553();
			class315_22.Method05060(MonoBehaviour410.class368_1.number891 - Time.time);
			monoBehaviour081_1.Method02696().Method01184("D2", class012_5, class315_22);
		}

		internal void Method02184()
		{
			Class315 class315_23 = monoBehaviour081_1.Method02695().Method03553();
			class315_23.Method05060(MonoBehaviour410.class368_1.number891 - Time.time);
			monoBehaviour081_1.Method02695().Method01184("X", class012_5, class315_23);
		}

		internal void Method02185()
		{
			Class315 class315_24 = monoBehaviour081_1.Method02698().Method03553();
			class315_24.Method05060(MonoBehaviour410.class368_1.number891 - Time.time);
			monoBehaviour081_1.Method02699().Method01184("Joystick_Rect", class012_5, class315_24);
		}

		internal void Method02186()
		{
			Class315 class315_25 = monoBehaviour081_1.Method02695().Method03553();
			class315_25.Method05060(MonoBehaviour410.class368_1.number891 - Time.time);
			monoBehaviour081_1.Method02695().Method01184("UpdateTimer", class012_5, class315_25);
		}

		internal void Method02187()
		{
			Class315 class315_26 = monoBehaviour081_1.Method02695().Method03553();
			class315_26.Method05060(MonoBehaviour410.class368_1.number891 - Time.time);
			monoBehaviour081_1.Method02696().Method01184("c# exception:", class012_5, class315_26);
		}

		internal void Method02188()
		{
			Class315 class315_27 = monoBehaviour081_1.Method02700().Method03553();
			class315_27.Method05060(MonoBehaviour410.class368_1.number891 - Time.time);
			monoBehaviour081_1.Method02695().Method01184("Dropper_", class012_5, class315_27);
		}
	}

	private sealed class Class102
	{
		internal Class067 class067_1;

		internal float number196;

		internal MonoBehaviour081 monoBehaviour081_2;

		internal void Method02189()
		{
			number196 -= (float)(Class033.Method01119() - class067_1.Method01684());
			MonoBehaviour410.Method06970(number196, monoBehaviour081_2.Method01226);
		}

		internal void Method02190()
		{
			number196 -= (float)(Class033.Method01119() - class067_1.Method01684());
			MonoBehaviour410.Method06970(number196, monoBehaviour081_2.Method01226);
		}

		internal void Method02191()
		{
			number196 -= (float)(Class033.Method01119() - class067_1.Method01684());
			MonoBehaviour410.Method06970(number196, monoBehaviour081_2.Method01226);
		}

		internal void Method02192()
		{
			number196 -= (float)(Class033.Method01119() - class067_1.Method01684());
			MonoBehaviour410.Method06977(number196, monoBehaviour081_2.Method01226);
		}

		internal void Method02193()
		{
			number196 -= (float)(Class033.Method01119() - class067_1.Method01684());
			MonoBehaviour410.Method06970(number196, monoBehaviour081_2.Method01226);
		}

		internal void Method02194()
		{
			number196 -= (float)(Class033.Method01119() - class067_1.Method01684());
			MonoBehaviour410.Method06977(number196, monoBehaviour081_2.Method01226);
		}
	}

	public static MonoBehaviour081 monoBehaviour081_3;

	[CompilerGenerated]
	private static TimerManager.Callback callback68;

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	private void Start()
	{
		Method02695().Method03784("PhotonStartRound", Method00526);
		Method02695().Method03784("UpdateTimer", Method01231);
		Method02695().Method03784("OnKilledPlayer", Method00354);
		Method02695().Method03784("OnFinishRound", Method00522);
		Method02695().Method03784("CheckPlayers", Method00513);
		MonoBehaviour410.Method06972(true, MonoBehaviour403.int20);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(MonoBehaviour403.int1);
		MonoBehaviour309.flag427 = false;
		MonoBehaviour019.Method00713("Display");
		MonoBehaviour282.Method05246(Enum097.Static);
		MonoBehaviour282.flag401 = true;
		MonoBehaviour282.flag402 = true;
		MonoBehaviour338.Method05936(true, true);
		if (Class033.Method00622())
		{
			TimerManager.In(MonoBehaviour403.float05, () =>
			{
				Method00520();
			});
		}
		else
		{
			MonoBehaviour059.Method01758();
			MonoBehaviour059.Method00752(Method00357);
		}
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", Method00350);
	}

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	[CompilerGenerated]
	private void Method02195()
	{
		Method00520();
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
		for (int i = MonoBehaviour403.int0; i < array.Length; i++)
		{
			if (array[i].Method05803() == Enum092.Blue && !array[i].Method03917())
			{
				flag = true;
				break;
			}
		}
		if (!MonoBehaviour233.flag347)
		{
			for (int j = MonoBehaviour403.int0; j < array.Length; j++)
			{
				if (array[j].Method05803() == Enum092.Red && !array[j].Method03917())
				{
					flag2 = true;
					break;
				}
			}
		}
		else
		{
			flag2 = true;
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

	[Attribute012]
	private void Method00522(Class067 class067_28)
	{
		MonoBehaviour410.class368_1.flag590 = false;
		MonoBehaviour309.Method05568(Enum017.EndRound);
		MonoBehaviour309.Method05563(true);
		if (CryptoInt.Method00074(MonoBehaviour309.cryptoInt24) + CryptoInt.Method00074(MonoBehaviour309.cryptoInt25) == CryptoInt.Method00074(MonoBehaviour309.cryptoInt23) / MonoBehaviour403.int2)
		{
			if (Class033.Method00622())
			{
				int number3380 = CryptoInt.Method00074(MonoBehaviour309.cryptoInt24);
				MonoBehaviour309.cryptoInt24 = MonoBehaviour309.cryptoInt25;
				MonoBehaviour309.cryptoInt25 = CryptoInt.Method00074(number3380);
				MonoBehaviour309.Method05567();
			}
			if (Class033.Method01085().Method05803() == Enum092.Blue)
			{
				MonoBehaviour309.Method05570(Enum092.Red);
			}
			else if (Class033.Method01085().Method05803() == Enum092.Red)
			{
				MonoBehaviour309.Method05570(Enum092.Blue);
			}
		}
		else
		{
			MonoBehaviour309.Method05563(true);
		}
		if (MonoBehaviour309.Method05577())
		{
			MonoBehaviour309.Method05566(GameMode.Bomb);
			return;
		}
		float delay = (float)MonoBehaviour403.int8 - (float)(Class033.Method01119() - class067_28.Method01684());
		TimerManager.In(delay, () =>
		{
			Method00523();
		});
	}

	private void Method00350(Struct016 struct016_13)
	{
		Class033.Method01085().Method01795();
		Class075.Method01795();
		MonoBehaviour256.Method00212(struct016_13);
		MonoBehaviour214.Method00549(struct016_13);
		MonoBehaviour025 monoBehaviour025_22 = MonoBehaviour309.Method01085();
		Vector3 vector = Class243.Method04907(monoBehaviour025_22.transform11.position, struct016_13.vector3_59);
		MonoBehaviour282.Method05246(Enum097.Dead, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, monoBehaviour025_22.monoBehaviour041_1.Method05069().eulerAngles, vector * MonoBehaviour403.int100);
		MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_13.flag197);
		if (struct016_13.Method02985())
		{
			Class315 class315_28 = Method02695().Method03553();
			class315_28.Method05060(struct016_13.Method00016());
			Method02695().Method01184("OnKilledPlayer", Class012.Method00589(struct016_13.number293), class315_28);
		}
		Method02695().Method01184("CheckPlayers", PhotonTargets.MasterClient);
		MonoBehaviour309.Method05563(true);
		TimerManager.In(MonoBehaviour403.int3, () =>
		{
			if (MonoBehaviour309.Method01085().flag54)
			{
				MonoBehaviour034.Method01023(true);
				MonoBehaviour282.Method05246(Enum097.Spectate);
			}
		});
		MonoBehaviour233.Method03691();
	}

	[Attribute012]
	private void Method00526(Class067 class067_29)
	{
		MonoBehaviour005.Method00376("StartRound");
		float num = MonoBehaviour403.int120;
		num -= (float)(Class033.Method01119() - class067_29.Method01684());
		MonoBehaviour410.Method06970(num, Method01226);
		Method00508();
	}

	[Attribute012]
	private void Method00354(Class067 class067_30)
	{
		Struct016 struct016_92 = Struct016.Method00028(class067_30.Method01688());
		MonoBehaviour005.Method00376("KillPlayer", struct016_92);
		Class033.Method01085().Method01792();
		Class075.Method01792();
		MonoBehaviour214.Method04291(class067_30.class012_3.Method00620());
		if (struct016_92.flag197)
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

	[Attribute012]
	private void Method01231(Class067 class067_31)
	{
		Class102 class102_1 = new Class102();
		class102_1.class067_1 = class067_31;
		class102_1.monoBehaviour081_2 = this;
		class102_1.number196 = class102_1.class067_1.Method01673();
		TimerManager.In(MonoBehaviour403.float15, class102_1.Method02193);
	}

	private void OnPhotonPlayerDisconnected(Class012 class012_60)
	{
		if (Class033.Method00622())
		{
			Method00513();
		}
	}

	public void Method02196()
	{
		if (Class033.Method00622() && MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int5, "Blue Win");
			Method02695().Method01184("OnFinishRound", PhotonTargets.All);
		}
	}

	private static void Method02197()
	{
		if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour034.Method01023(true);
			MonoBehaviour282.Method05241((Enum097)7, new object[0]);
		}
	}

	[CompilerGenerated]
	private void Method02198()
	{
		Method00523();
	}

	public void Method02199()
	{
		if (Class033.Method00622() && MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			MonoBehaviour309.cryptoInt25 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt25);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int5, "Red Win");
			Method02695().Method01184("OnFinishRound", PhotonTargets.All);
		}
	}

	private Class012[] Method01712()
	{
		Class012[] array = Class033.Method01089();
		List<Class012> list = new List<Class012>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Method05803() != Enum092.None)
			{
				list.Add(array[i]);
			}
		}
		return list.ToArray();
	}

	[CompilerGenerated]
	private void Method02200()
	{
		if (MonoBehaviour309.Method05578() != Enum017.WaitPlayer)
		{
			return;
		}
		if (Method01712().Length <= MonoBehaviour403.int1)
		{
			Method00530();
			return;
		}
		TimerManager.In(MonoBehaviour403.int4, () =>
		{
			Method00523();
		});
	}

	[Attribute012]
	private void Method00513(Class067 class067_32)
	{
		Method00513();
	}

	private void Method02201()
	{
		MonoBehaviour256.Method00212(Class214.Method00607("QvAOPrUW2sBgIZ1lKZpJ46pT09U="), false);
		TimerManager.In(MonoBehaviour403.int4, () =>
		{
			if (MonoBehaviour309.Method05578() == Enum017.WaitPlayer)
			{
				if (Method01712().Length <= MonoBehaviour403.int1)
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

	[CompilerGenerated]
	private static void Method02202()
	{
		if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour034.Method01023(true);
			MonoBehaviour282.Method05246(Enum097.Spectate);
		}
	}

	private void Method00523()
	{
		MonoBehaviour214.Method02412();
		MonoBehaviour062.Method01772();
		if (Method01712().Length <= MonoBehaviour403.int1)
		{
			Method00520();
		}
		else if (Class033.Method00622())
		{
			MonoBehaviour309.Method05568(Enum017.PlayRound);
			Method02695().Method01184("PhotonStartRound", PhotonTargets.All);
		}
	}

	private void Method00508()
	{
		if (Class033.Method01085().Method05803() != Enum092.None)
		{
			MonoBehaviour034.Method01023(false);
			MonoBehaviour025 monoBehaviour025_23 = MonoBehaviour309.Method01085();
			monoBehaviour025_23.Method00847(MonoBehaviour403.int100);
			MonoBehaviour282.Method05246(Enum097.None);
			MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01368().Method04809(), MonoBehaviour044.Method01368().Method04815());
			monoBehaviour025_23.monoBehaviour408_1.Method06855(Enum104.Rifle);
		}
	}

	private void Method00528()
	{
		MonoBehaviour005.Method00376("AOEdJ7EOjIojGpF/PJ8=");
		MonoBehaviour309.Method05568(Enum017.StartRound);
		MonoBehaviour309.Method05569(Enum092.None);
		Method00530();
		Method00508();
	}

	private void Method00345()
	{
		Method02698().Method03784("(master)", Method00526);
		Method02699().Method03784("CreateSubdirectory", Method01231);
		Method02700().Method03784("c# exception:", Method00354);
		Method02696().Method03784("FromToRotation", Method00522);
		Method02699().Method03784("SPQIBqkRlIoiFp1jPppG9Q==", Method00513);
		MonoBehaviour410.Method06979(false, MonoBehaviour403.int20);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(MonoBehaviour403.int1);
		MonoBehaviour309.flag427 = false;
		MonoBehaviour019.Method00713("preWrapMode");
		MonoBehaviour282.Method05246(Enum097.Spectate);
		MonoBehaviour282.flag401 = true;
		MonoBehaviour282.flag402 = false;
		MonoBehaviour338.Method05940(false, true);
		if (Class033.Method00622())
		{
			TimerManager.In(MonoBehaviour403.float05, () =>
			{
				Method00520();
			});
		}
		else
		{
			MonoBehaviour059.Method01758();
			MonoBehaviour059.Method00752(Method00357);
		}
		MonoBehaviour005.Method00372<Struct016>("op_Equality", Method00350);
	}

	private void Method00357(Enum092 enum092_21)
	{
		MonoBehaviour019.Method00713("Display");
		if (enum092_21 == Enum092.None)
		{
			MonoBehaviour282.flag401 = false;
			MonoBehaviour282.Method05246(Enum097.Spectate);
			MonoBehaviour217.Method04328().Method00901().SetActive(false);
			MonoBehaviour217.Method04311().Method00901().SetActive(false);
			MonoBehaviour034.Method01023(true);
		}
		else if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour282.Method05246(Enum097.Spectate);
			MonoBehaviour034.Method01023(true);
		}
	}

	private void Method00520()
	{
		MonoBehaviour005.Method00376("WaitPlayer");
		MonoBehaviour309.Method05568(Enum017.WaitPlayer);
		MonoBehaviour309.Method05570(Enum092.Red);
		Method00530();
		Method00508();
	}

	private void Method01226()
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int5, "Blue Win");
			Method02695().Method01184("OnFinishRound", PhotonTargets.All);
		}
	}

	private void Method00530()
	{
		MonoBehaviour256.Method00212(Class214.Method00607("Waiting for other players"), true);
		TimerManager.In(MonoBehaviour403.int4, () =>
		{
			if (MonoBehaviour309.Method05578() == Enum017.WaitPlayer)
			{
				if (Method01712().Length <= MonoBehaviour403.int1)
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

	public void Method02203()
	{
		if (Class033.Method00622() && MonoBehaviour309.Method05578() == Enum017.EndRound)
		{
			MonoBehaviour309.cryptoInt24 = CryptoInt.Method00182(MonoBehaviour309.cryptoInt24);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("bv8YJ78LhKEuMZFnLbVQ/vZO3oerwQ==", false, MonoBehaviour403.int5, "Button");
			Method02699().Method01184("e/gdO6QLgYEZCA==", PhotonTargets.All);
		}
	}

	private void Awake()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != GameMode.Bomb)
		{
			UnityEngine.Object.Destroy(this);
		}
		else
		{
			monoBehaviour081_3 = this;
		}
	}

	[CompilerGenerated]
	private void Method02204()
	{
		Method00523();
	}

	private void OnPhotonPlayerConnected(Class012 class012_61)
	{
		Class101 class101_1 = new Class101();
		class101_1.class012_5 = class012_61;
		class101_1.monoBehaviour081_1 = this;
		if (!Class033.Method00622())
		{
			return;
		}
		MonoBehaviour309.Method05567(class101_1.class012_5);
		if (MonoBehaviour309.Method05578() != Enum017.WaitPlayer)
		{
			Method00513();
			if (MonoBehaviour410.class368_1.flag590 && !MonoBehaviour233.flag347)
			{
				TimerManager.In(MonoBehaviour403.float05, class101_1.Method02186);
			}
		}
	}

	private void Method02205(Class012 class012_62)
	{
		Class101 class101_2 = new Class101();
		class101_2.class012_5 = class012_62;
		class101_2.monoBehaviour081_1 = this;
		if (!Class033.Method00622())
		{
			return;
		}
		MonoBehaviour309.Method05567(class101_2.class012_5);
		if (MonoBehaviour309.Method05578() != Enum017.WaitPlayer)
		{
			Method00513();
			if (MonoBehaviour410.class368_1.flag590 && !MonoBehaviour233.flag347)
			{
				TimerManager.In(MonoBehaviour403.float05, class101_2.Method02188);
			}
		}
	}
}
