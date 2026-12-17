using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

public class MonoBehaviour391 : MonoBehaviour109
{
	[CompilerGenerated]
	private static TimerManager.Callback callback219;

	[CompilerGenerated]
	private static TimerManager.Callback callback220;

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

	private void Method00357(Enum092 enum092_54)
	{
		MonoBehaviour019.Method00713("Display");
		if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour282.Method05246(Enum097.Spectate);
		}
	}

	[Attribute012]
	private void Method00508(Class067 class067_210)
	{
		if (Class033.Method01085().Method05803() != Enum092.None)
		{
			MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int0);
			MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
			MonoBehaviour025 monoBehaviour025_61 = MonoBehaviour309.Method01085();
			monoBehaviour025_61.Method00847(MonoBehaviour403.int100);
			if (class067_210.Method01684() != (double)MonoBehaviour403.int0)
			{
				float number3591 = (float)(Class033.Method01119() - class067_210.Method01684() + (double)MonoBehaviour403.int3);
				monoBehaviour025_61.Method00415(false, number3591);
			}
			MonoBehaviour282.Method05246(Enum097.None);
			int num = MonoBehaviour039.Method01204(Class033.Method01085()) - MonoBehaviour403.int1;
			if (Class033.Method01085().Method05803() == Enum092.Red)
			{
				num += MonoBehaviour403.int6;
			}
			MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01374(num).Method04809(), MonoBehaviour044.Method01374(num).Method04815());
			monoBehaviour025_61.monoBehaviour408_1.Method06855(Enum104.Knife);
		}
	}

	public void Method06657(Class012 class012_173, Enum092 enum092_55)
	{
		bool flag = false;
		MonoBehaviour365.Method00212(class012_173.Method00596() + " [@]", false, MonoBehaviour403.int5, "scored a goal");
		if (class012_173.Method05803() == Enum092.Red)
		{
			if (enum092_55 == Enum092.Blue)
			{
				MonoBehaviour309.cryptoInt25 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt25);
				MonoBehaviour309.Method05567();
			}
			else
			{
				MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
				MonoBehaviour309.Method05567();
				flag = true;
			}
		}
		else if (enum092_55 == Enum092.Red)
		{
			MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
			MonoBehaviour309.Method05567();
		}
		else
		{
			MonoBehaviour309.cryptoInt25 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt25);
			MonoBehaviour309.Method05567();
			flag = true;
		}
		Method02695().Method01184("OnFinishRound", PhotonTargets.All);
		if (flag)
		{
			TimerManager.In(MonoBehaviour403.float15, () =>
			{
				MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int3, "Autogoal");
			});
			Method02695().Method01184("AutoGoal", class012_173);
		}
		else
		{
			Method02695().Method01184("GoalPlayer", class012_173);
		}
	}

	[Attribute012]
	private void Method06658(Class067 class067_211)
	{
		Class033.Method01085().Method01795();
	}

	private void Method05180()
	{
		MonoBehaviour062.Method01767();
		MonoBehaviour160.Method01802();
		if (Class033.Method01089().Length <= MonoBehaviour403.int1)
		{
			Method00520();
		}
		else if (Class033.Method00622())
		{
			MonoBehaviour309.Method05568(Enum017.WaitPlayer);
			Method02695().Method01184("Add random value", PhotonTargets.Others);
		}
	}

	[CompilerGenerated]
	private void Method06659()
	{
		Method00523();
	}

	[CompilerGenerated]
	private void Method06660()
	{
		Method00523();
	}

	private void Method00523()
	{
		MonoBehaviour062.Method01772();
		MonoBehaviour160.Method01802();
		if (Class033.Method01089().Length <= MonoBehaviour403.int1)
		{
			Method00520();
		}
		else if (Class033.Method00622())
		{
			MonoBehaviour309.Method05568(Enum017.PlayRound);
			Method02695().Method01184("OnCreatePlayer", PhotonTargets.All);
		}
	}

	[CompilerGenerated]
	private void Method06661()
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

	private void Method02954(Class012 class012_174)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_174);
		}
	}

	private void Start()
	{
		Method02695().Method03784("OnCreatePlayer", Method00508);
		Method02695().Method03784("AutoGoal", Method06658);
		Method02695().Method03784("GoalPlayer", Method06669);
		Method02695().Method03784("OnFinishRound", Method00522);
		MonoBehaviour309.cryptoInt23 = CryptoInt.Method00074(MonoBehaviour403.int0);
		MonoBehaviour417.Method06972(true, MonoBehaviour403.int0);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(-MonoBehaviour403.int1);
		MonoBehaviour019.Method00713("Display");
		MonoBehaviour282.Method05246(Enum097.Static);
		MonoBehaviour309.Method01085().monoBehaviour408_1.flag581 = true;
		if (Class033.Method00622())
		{
			TimerManager.In(MonoBehaviour403.float05, () =>
			{
				Method00520();
			});
		}
		else
		{
			MonoBehaviour059.Method00752(Method00357);
		}
		TimerManager.In(MonoBehaviour403.float05, () =>
		{
			MonoBehaviour025 monoBehaviour025_62 = MonoBehaviour309.Method01085();
			monoBehaviour025_62.flag68 = true;
			monoBehaviour025_62.cryptoFloat3 = CryptoFloat.Method00074(MonoBehaviour403.float025);
			monoBehaviour025_62.monoBehaviour226_1.cryptoFloatFast7 = CryptoFloatFast.Method00074(MonoBehaviour403.float02);
			monoBehaviour025_62.monoBehaviour226_1.cryptoFloatFast4 = CryptoFloatFast.Method00074(MonoBehaviour403.int1);
		});
	}

	private static void Method06662()
	{
		MonoBehaviour365.Method00212("UnityEngine.GameObject", false, MonoBehaviour403.int3, "GoalPlayer");
	}

	public static int Method06663(Class012 class012_175, Class012 class012_176)
	{
		return class012_175.Method01174().CompareTo(class012_176.Method01174());
	}

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	public void Method00508()
	{
		Method00508(new Class067());
	}

	private void Method03237(Class012 class012_177)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_177);
		}
	}

	private void Method06664()
	{
		if (Class033.Method00622() && MonoBehaviour309.Method05578() == Enum017.WaitPlayer)
		{
			List<Class012> list = Class033.Method01089().ToList();
			list.Sort(Method06663);
			if (list[MonoBehaviour403.int0].Method00620() != Class033.Method01085().Method00620())
			{
				Class033.Method01178(list[MonoBehaviour403.int0]);
			}
		}
	}

	[CompilerGenerated]
	private static void Method06665()
	{
		MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int3, "Autogoal");
	}

	[CompilerGenerated]
	private void Method06666()
	{
		Method00520();
	}

	[Attribute012]
	private void Method00522(Class067 class067_212)
	{
		MonoBehaviour309.Method05568(Enum017.EndRound);
		MonoBehaviour309.Method05563(true);
		float delay = (float)MonoBehaviour403.int5 - (float)(Class033.Method01119() - class067_212.Method01684());
		TimerManager.In(delay, () =>
		{
			Method00523();
		});
	}

	private void Method06667()
	{
		if (Class033.Method00622() && MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			List<Class012> list = Class033.Method01089().ToList();
			list.Sort(Method06663);
			if (list[MonoBehaviour403.int0].Method00620() != Class033.Method01085().Method00620())
			{
				Class033.Method01178(list[MonoBehaviour403.int0]);
			}
		}
	}

	[CompilerGenerated]
	private static void Method06668()
	{
		MonoBehaviour025 monoBehaviour025_63 = MonoBehaviour309.Method01085();
		monoBehaviour025_63.flag68 = true;
		monoBehaviour025_63.cryptoFloat3 = CryptoFloat.Method00074(MonoBehaviour403.float025);
		monoBehaviour025_63.monoBehaviour226_1.cryptoFloatFast7 = CryptoFloatFast.Method00074(MonoBehaviour403.float02);
		monoBehaviour025_63.monoBehaviour226_1.cryptoFloatFast4 = CryptoFloatFast.Method00074(MonoBehaviour403.int1);
	}

	private void OnPhotonPlayerDisconnected(Class012 class012_178)
	{
		if (Class033.Method00622())
		{
			Method00513();
		}
	}

	private void Method00512()
	{
		MonoBehaviour256.Method00212(Class214.Method00607("c# exception:", false), true);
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

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	private void OnPhotonPlayerConnected(Class012 class012_179)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_179);
		}
	}

	[Attribute012]
	private void Method06669(Class067 class067_213)
	{
		Class033.Method01085().Method01792();
		Class075.Method01784(MonoBehaviour403.int17);
		Class075.Method01796(MonoBehaviour403.int15);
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
		for (int j = MonoBehaviour403.int0; j < array.Length; j++)
		{
			if (array[j].Method05803() == Enum092.Red && !array[j].Method03917())
			{
				flag2 = true;
				break;
			}
		}
		if (!flag || !flag2)
		{
			Method02695().Method01184("OnFinishRound", PhotonTargets.All);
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
}
