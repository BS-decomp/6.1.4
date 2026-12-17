using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour314 : MonoBehaviour109
{
	private sealed class Class292
	{
		internal Class012 class012_26;

		internal MonoBehaviour314 monoBehaviour314_1;

		internal void Method05613()
		{
			Class315 class315_188 = monoBehaviour314_1.Method02698().Method03553();
			class315_188.Method05060(MonoBehaviour410.class368_1.number891 - Time.time);
			monoBehaviour314_1.Method02696().Method01184("CrosshairGap", class012_26, class315_188);
		}

		internal void Method05614()
		{
			Class315 class315_189 = monoBehaviour314_1.Method02698().Method03553();
			class315_189.Method05060(MonoBehaviour410.class368_1.number891 - Time.time);
			monoBehaviour314_1.Method02696().Method01184("X", class012_26, class315_189);
		}

		internal void Method05615()
		{
			Class315 class315_190 = monoBehaviour314_1.Method02695().Method03553();
			class315_190.Method05060(MonoBehaviour410.class368_1.number891 - Time.time);
			monoBehaviour314_1.Method02695().Method01184("UpdateTimer", class012_26, class315_190);
		}

		internal void Method05616()
		{
			Class315 class315_191 = monoBehaviour314_1.Method02696().Method03553();
			class315_191.Method05060(MonoBehaviour410.class368_1.number891 - Time.time);
			monoBehaviour314_1.Method02699().Method01184("luatemplate", class012_26, class315_191);
		}

		internal void Method05617()
		{
			Class315 class315_192 = monoBehaviour314_1.Method02696().Method03553();
			class315_192.Method05060(MonoBehaviour410.class368_1.number891 - Time.time);
			monoBehaviour314_1.Method02698().Method01184("Dispose", class012_26, class315_192);
		}

		internal void Method05618()
		{
			Class315 class315_193 = monoBehaviour314_1.Method02696().Method03553();
			class315_193.Method05060(MonoBehaviour410.class368_1.number891 - Time.time);
			monoBehaviour314_1.Method02699().Method01184("setRewardedVideoCallbacks", class012_26, class315_193);
		}

		internal void Method05619()
		{
			Class315 class315_194 = monoBehaviour314_1.Method02695().Method03553();
			class315_194.Method05060(MonoBehaviour410.class368_1.number891 - Time.time);
			monoBehaviour314_1.Method02700().Method01184("open", class012_26, class315_194);
		}
	}

	private sealed class Class293
	{
		internal double doubleValue7;

		internal float number666;

		internal MonoBehaviour314 monoBehaviour314_2;

		internal void Method05620()
		{
			number666 -= (float)(Class033.Method01119() - doubleValue7);
			MonoBehaviour410.Method06977(number666, monoBehaviour314_2.Method01226);
		}

		internal void Method05621()
		{
			number666 -= (float)(Class033.Method01119() - doubleValue7);
			MonoBehaviour410.Method06970(number666, monoBehaviour314_2.Method01226);
		}

		internal void Method05622()
		{
			number666 -= (float)(Class033.Method01119() - doubleValue7);
			MonoBehaviour410.Method06970(number666, monoBehaviour314_2.Method01226);
		}

		internal void Method05623()
		{
			number666 -= (float)(Class033.Method01119() - doubleValue7);
			MonoBehaviour410.Method06970(number666, monoBehaviour314_2.Method01226);
		}

		internal void Method05624()
		{
			number666 -= (float)(Class033.Method01119() - doubleValue7);
			MonoBehaviour410.Method06970(number666, monoBehaviour314_2.Method01226);
		}

		internal void Method05625()
		{
			number666 -= (float)(Class033.Method01119() - doubleValue7);
			MonoBehaviour410.Method06977(number666, monoBehaviour314_2.Method01226);
		}

		internal void Method05626()
		{
			number666 -= (float)(Class033.Method01119() - doubleValue7);
			MonoBehaviour410.Method06970(number666, monoBehaviour314_2.Method01226);
		}
	}

	private sealed class Class294
	{
		internal bool flag439;
	}

	private sealed class Class295
	{
		internal MonoBehaviour025 monoBehaviour025_11;

		internal Class294 class294_1;

		internal void Method05627()
		{
			monoBehaviour025_11.Method00415(class294_1.flag439);
		}

		internal void Method05628()
		{
			monoBehaviour025_11.Method00415(class294_1.flag439);
		}

		internal void Method05629()
		{
			monoBehaviour025_11.Method00415(class294_1.flag439);
		}

		internal void Method05630()
		{
			monoBehaviour025_11.Method00415(class294_1.flag439);
		}

		internal void Method05631()
		{
			monoBehaviour025_11.Method00415(class294_1.flag439);
		}

		internal void Method05632()
		{
			monoBehaviour025_11.Method00415(class294_1.flag439);
		}

		internal void Method05633()
		{
			monoBehaviour025_11.Method00415(class294_1.flag439);
		}
	}

	public static MonoBehaviour314 monoBehaviour314_3;

	private bool flag440;

	[CompilerGenerated]
	private static TimerManager.Callback callback169;

	private void Awake()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != GameMode.Bomb2)
		{
			UnityEngine.Object.Destroy(this);
		}
		else
		{
			monoBehaviour314_3 = this;
		}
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
		MonoBehaviour096.Method02528(Enum104.Knife, MonoBehaviour047.Method01550(Enum104.Knife));
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int3);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
		MonoBehaviour019.Method00713("Display");
		MonoBehaviour282.Method05246(Enum097.Static);
		MonoBehaviour282.flag401 = true;
		MonoBehaviour282.flag402 = true;
		MonoBehaviour309.flag426 = false;
		MonoBehaviour122.Method02828(true);
		MonoBehaviour265.Method01023(true);
		MonoBehaviour265.Method04975(MonoBehaviour403.int500);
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

	[CompilerGenerated]
	private void Method05634()
	{
		Method00523();
	}

	private void Method01236()
	{
		if (MonoBehaviour309.Method05578() != Enum017.EndRound)
		{
			float number3521 = MonoBehaviour403.int120;
			MonoBehaviour410.Method06970(number3521, Method01226);
			MonoBehaviour025.monoBehaviour025_3.Method00415(true);
		}
		MonoBehaviour233.flag348 = false;
	}

	private void Method05635()
	{
		Method03535();
	}

	private void Method01227(Class067 class067_168)
	{
		byte b = class067_168.Method01686();
		bool flag = class067_168.Method01677();
		MonoBehaviour410.class368_1.flag590 = true;
		MonoBehaviour309.Method05568((Enum017)6);
		MonoBehaviour309.Method05563(true);
		if ((Enum092)b == Class033.Method01085().Method05803())
		{
			MonoBehaviour265.Method04974(MonoBehaviour265.Method04981() + ((!flag) ? 18 : (-37)));
		}
		else
		{
			MonoBehaviour265.Method04974(MonoBehaviour265.Method04976() + ((!flag) ? (-106) : 57));
		}
		if (CryptoInt.Method00074(MonoBehaviour309.cryptoInt24) + CryptoInt.Method00074(MonoBehaviour309.cryptoInt25) == CryptoInt.Method00074(MonoBehaviour309.cryptoInt23) / MonoBehaviour403.int2)
		{
			MonoBehaviour214.Method02412();
			if (Class033.Method00622())
			{
				int number3522 = CryptoInt.Method00074(MonoBehaviour309.cryptoInt24);
				MonoBehaviour309.cryptoInt24 = MonoBehaviour309.cryptoInt25;
				MonoBehaviour309.cryptoInt25 = CryptoInt.Method00074(number3522);
				MonoBehaviour309.Method05567();
			}
			if (Class033.Method01085().Method05803() == Enum092.Blue)
			{
				MonoBehaviour309.Method05569((Enum092)3);
			}
			else if (Class033.Method01085().Method05803() == (Enum092)4)
			{
				MonoBehaviour309.Method05570(Enum092.None);
			}
			MonoBehaviour265.Method04974(MonoBehaviour403.int500);
			flag440 = false;
			MonoBehaviour096.Method02528((Enum104)0, MonoBehaviour047.Method01550(Enum104.Knife));
			MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int3);
			MonoBehaviour096.Method02528((Enum104)5, MonoBehaviour403.int0);
			MonoBehaviour025.monoBehaviour025_3.monoBehaviour408_1.Method06855(Enum104.Pistol);
		}
		else
		{
			MonoBehaviour309.Method05563(true);
		}
		if (MonoBehaviour309.Method05577())
		{
			MonoBehaviour309.Method05566((GameMode)112);
			return;
		}
		float delay = (float)MonoBehaviour403.int8 - (float)(Class033.Method01119() - class067_168.Method01684());
		TimerManager.In(delay, () =>
		{
			Method00523();
		});
	}

	private void OnPhotonPlayerDisconnected(Class012 class012_146)
	{
		if (Class033.Method00622())
		{
			Method00513();
		}
	}

	[Attribute012]
	private void Method00526(Class067 class067_169)
	{
		MonoBehaviour122.Method02832();
		MonoBehaviour005.Method00376("StartRound");
		float num = MonoBehaviour403.int7;
		num -= (float)(Class033.Method01119() - class067_169.Method01684());
		MonoBehaviour410.Method06970(num, Method01236);
		Method00508(false);
		MonoBehaviour233.flag348 = true;
	}

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	private void Method00357(Enum092 enum092_51)
	{
		MonoBehaviour019.Method00713("Display");
		if (enum092_51 == Enum092.None)
		{
			MonoBehaviour265.Method01023(false);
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

	private void Method01226()
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int5, "Blue Win");
			Class315 class315_195 = Method02695().Method03553();
			class315_195.Method05060((byte)1);
			class315_195.Method05060(false);
			Method02695().Method01184("OnFinishRound", PhotonTargets.All, class315_195);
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

	private void Method05636(Class067 class067_170)
	{
		Class293 class293_1 = new Class293();
		class293_1.monoBehaviour314_2 = this;
		class293_1.number666 = class067_170.Method01673();
		class293_1.doubleValue7 = class067_170.Method01684();
		TimerManager.In(MonoBehaviour403.float15, class293_1.Method05620);
	}

	[CompilerGenerated]
	private void Method05637()
	{
		Method00520();
	}

	[CompilerGenerated]
	private static void Method05638()
	{
		if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour034.Method01023(true);
			MonoBehaviour282.Method05246(Enum097.Spectate);
		}
	}

	private void Method00508(bool flag1186)
	{
		Class294 class294_2 = new Class294();
		class294_2.flag439 = flag1186;
		if (Class033.Method01085().Method05803() != Enum092.None)
		{
			Class295 class295_1 = new Class295();
			class295_1.class294_1 = class294_2;
			bool flag1564 = MonoBehaviour309.Method01085().flag54;
			MonoBehaviour034.Method01023(false);
			class295_1.monoBehaviour025_11 = MonoBehaviour309.Method01085();
			class295_1.monoBehaviour025_11.Method00847(MonoBehaviour403.int100);
			MonoBehaviour282.Method05246(Enum097.None);
			MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01368().Method04809(), MonoBehaviour044.Method01368().Method04815());
			if (flag1564 || flag440)
			{
				class295_1.monoBehaviour025_11.monoBehaviour408_1.Method06855(Enum104.Pistol);
			}
			else
			{
				class295_1.monoBehaviour025_11.monoBehaviour408_1.Method06858();
			}
			flag440 = false;
			TimerManager.In(0.1f, class295_1.Method05629);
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

	[Attribute012]
	private void Method00354(Class067 class067_171)
	{
		Struct016 struct016_120 = Struct016.Method00028(class067_171.Method01688());
		MonoBehaviour005.Method00376("KillPlayer", struct016_120);
		Class033.Method01085().Method01792();
		Class075.Method01792();
		MonoBehaviour214.Method04291(class067_171.class012_3.Method00620());
		MonoBehaviour265.Method04975(MonoBehaviour265.Method04977() + MonoBehaviour403.int150);
		if (struct016_120.flag197)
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

	private void Method00520()
	{
		MonoBehaviour005.Method00376("WaitPlayer");
		MonoBehaviour309.Method05568(Enum017.WaitPlayer);
		MonoBehaviour309.Method05570(Enum092.Red);
		Method00530();
		Method00508();
		MonoBehaviour025.monoBehaviour025_3.Method00415(true);
	}

	private void Method05639(Class067 class067_172)
	{
		Class293 class293_2 = new Class293();
		class293_2.monoBehaviour314_2 = this;
		class293_2.number666 = class067_172.Method01673();
		class293_2.doubleValue7 = class067_172.Method01684();
		TimerManager.In(MonoBehaviour403.float15, class293_2.Method05624);
	}

	[Attribute012]
	private void Method01231(Class067 class067_173)
	{
		Class293 class293_3 = new Class293();
		class293_3.monoBehaviour314_2 = this;
		class293_3.number666 = class067_173.Method01673();
		class293_3.doubleValue7 = class067_173.Method01684();
		TimerManager.In(MonoBehaviour403.float15, class293_3.Method05622);
	}

	[CompilerGenerated]
	private void Method05640()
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
	private void Method00522(Class067 class067_174)
	{
		byte b = class067_174.Method01686();
		bool flag = class067_174.Method01677();
		MonoBehaviour410.class368_1.flag590 = false;
		MonoBehaviour309.Method05568(Enum017.EndRound);
		MonoBehaviour309.Method05563(true);
		if ((Enum092)b == Class033.Method01085().Method05803())
		{
			MonoBehaviour265.Method04975(MonoBehaviour265.Method04977() + ((!flag) ? 2500 : 2750));
		}
		else
		{
			MonoBehaviour265.Method04975(MonoBehaviour265.Method04977() + ((!flag) ? 1750 : 2000));
		}
		if (CryptoInt.Method00074(MonoBehaviour309.cryptoInt24) + CryptoInt.Method00074(MonoBehaviour309.cryptoInt25) == CryptoInt.Method00074(MonoBehaviour309.cryptoInt23) / MonoBehaviour403.int2)
		{
			MonoBehaviour214.Method02412();
			if (Class033.Method00622())
			{
				int number3523 = CryptoInt.Method00074(MonoBehaviour309.cryptoInt24);
				MonoBehaviour309.cryptoInt24 = MonoBehaviour309.cryptoInt25;
				MonoBehaviour309.cryptoInt25 = CryptoInt.Method00074(number3523);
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
			MonoBehaviour265.Method04975(MonoBehaviour403.int500);
			flag440 = true;
			MonoBehaviour096.Method02528(Enum104.Knife, MonoBehaviour047.Method01550(Enum104.Knife));
			MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int3);
			MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
			MonoBehaviour025.monoBehaviour025_3.monoBehaviour408_1.Method06855(Enum104.Pistol);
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
		float delay = (float)MonoBehaviour403.int8 - (float)(Class033.Method01119() - class067_174.Method01684());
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

	public void Method02196()
	{
		if (Class033.Method00622() && MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int5, "Blue Win");
			Class315 class315_196 = Method02695().Method03553();
			class315_196.Method05060((byte)1);
			class315_196.Method05060(true);
			Method02695().Method01184("OnFinishRound", PhotonTargets.All, class315_196);
		}
	}

	[CompilerGenerated]
	private void Method05641()
	{
		Method00523();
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
			Class315 class315_197 = Method02695().Method03553();
			class315_197.Method05060((byte)2);
			class315_197.Method05060(false);
			Method02695().Method01184("OnFinishRound", PhotonTargets.All, class315_197);
		}
		else if (!flag2)
		{
			MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int5, "Blue Win");
			Class315 jJIJIIJIIIIJJJJIJIJIJJIJIJJIJJJIIIJJIIIJIIIIIJJ2 = Method02695().Method03553();
			jJIJIIJIIIIJJJJIJIJIJJIJIJJIJJJIIIJJIIIJIIIIIJJ2.Method05060((byte)1);
			jJIJIIJIIIIJJJJIJIJIJJIJIJJIJJJIIIJJIIIJIIIIIJJ2.Method05060(false);
			Method02695().Method01184("OnFinishRound", PhotonTargets.All, jJIJIIJIIIIJJJJIJIJIJJIJIJJIJJJIIIJJIIIJIIIIIJJ2);
		}
	}

	public void Method02199()
	{
		if (Class033.Method00622() && MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			MonoBehaviour309.cryptoInt25 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt25);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int5, "Red Win");
			Class315 class315_198 = Method02695().Method03553();
			class315_198.Method05060((byte)2);
			class315_198.Method05060(true);
			Method02695().Method01184("OnFinishRound", PhotonTargets.All, class315_198);
		}
	}

	private void Method00508()
	{
		Method00508(true);
	}

	private void OnPhotonPlayerConnected(Class012 class012_147)
	{
		Class292 class292_1 = new Class292();
		class292_1.class012_26 = class012_147;
		class292_1.monoBehaviour314_1 = this;
		if (!Class033.Method00622())
		{
			return;
		}
		MonoBehaviour309.Method05567(class292_1.class012_26);
		if (MonoBehaviour309.Method05578() != Enum017.WaitPlayer)
		{
			Method00513();
			if (MonoBehaviour410.class368_1.flag590 && !MonoBehaviour233.flag347)
			{
				TimerManager.In(MonoBehaviour403.float05, class292_1.Method05615);
			}
		}
	}

	[Attribute012]
	private void Method00513(Class067 class067_175)
	{
		Method00513();
	}

	private void Method03535()
	{
		MonoBehaviour005.Method00376("Button");
		MonoBehaviour309.Method05568(Enum017.WaitPlayer);
		MonoBehaviour309.Method05570((Enum092)4);
		Method00530();
		Method00508();
		MonoBehaviour025.monoBehaviour025_3.Method00415(false);
	}

	private void Method00350(Struct016 struct016_59)
	{
		Class033.Method01085().Method01795();
		Class075.Method01795();
		MonoBehaviour256.Method00212(struct016_59);
		MonoBehaviour214.Method00549(struct016_59);
		MonoBehaviour025 monoBehaviour025_55 = MonoBehaviour309.Method01085();
		Vector3 vector = Class243.Method04907(monoBehaviour025_55.transform11.position, struct016_59.vector3_59);
		MonoBehaviour282.Method05246(Enum097.Dead, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, monoBehaviour025_55.monoBehaviour041_1.Method05069().eulerAngles, vector * MonoBehaviour403.int100);
		MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_59.flag197);
		monoBehaviour025_55.monoBehaviour408_1.Method05055();
		MonoBehaviour336.Method05931(false);
		if (struct016_59.Method02985())
		{
			Class315 class315_199 = Method02695().Method03553();
			class315_199.Method05060(struct016_59.Method00016());
			Method02695().Method01184("OnKilledPlayer", Class012.Method00589(struct016_59.number293), class315_199);
		}
		Method02695().Method01184("CheckPlayers", PhotonTargets.MasterClient);
		MonoBehaviour309.Method05563(true);
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int3);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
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
}
