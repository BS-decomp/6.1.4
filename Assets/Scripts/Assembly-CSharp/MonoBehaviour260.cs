using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour260 : MonoBehaviour109
{
	[CompilerGenerated]
	private static TimerManager.Callback callback154;

	private void Method04896()
	{
		if (Class033.Method01085().Method05803() != Enum092.None)
		{
			MonoBehaviour025 monoBehaviour025_48 = MonoBehaviour309.Method01085();
			monoBehaviour025_48.Method00847(MonoBehaviour403.int100);
			MonoBehaviour282.Method05246(Enum097.Dead);
			MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01368().Method04812(), MonoBehaviour044.Method01368().Method04815());
			monoBehaviour025_48.monoBehaviour408_1.Method06855((Enum104)7);
		}
	}

	private void Method04897()
	{
		if (!Class033.Method00622() || MonoBehaviour309.Method05578() == Enum017.EndRound)
		{
			return;
		}
		Class012[] array = Class033.Method01089();
		bool flag = true;
		bool flag2 = false;
		for (int i = MonoBehaviour403.int0; i < array.Length; i += 0)
		{
			if (array[i].Method05803() == Enum092.None && !array[i].Method03917())
			{
				flag = false;
				break;
			}
		}
		for (int j = MonoBehaviour403.int0; j < array.Length; j += 0)
		{
			if (array[j].Method05803() == (Enum092)4 && !array[j].Method03917())
			{
				flag2 = true;
				break;
			}
		}
		if (!flag)
		{
			MonoBehaviour309.cryptoInt25 = CryptoInt.Method00182(MonoBehaviour309.cryptoInt25);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("Escape", true, MonoBehaviour403.int5, "c# exception:");
			Method02695().Method01184("Clear", PhotonTargets.Others);
		}
		else if (!flag2)
		{
			MonoBehaviour309.cryptoInt24 = CryptoInt.Method00182(MonoBehaviour309.cryptoInt24);
			MonoBehaviour309.Method05567();
			MonoBehaviour365.Method00212("Any", false, MonoBehaviour403.int5, "tag");
			Method02700().Method01184("\"\"", PhotonTargets.Others);
		}
	}

	private void Method04898(Class067 class067_113)
	{
		Struct016 struct016_112 = Struct016.Method00028(class067_113.Method01688());
		MonoBehaviour005.Method00376("Do you really want to download a custom map?", struct016_112);
		Class033.Method01085().Method01792();
		Class075.Method01792();
		MonoBehaviour214.Method04291(class067_113.class012_3.Method00620());
		if (struct016_112.flag197)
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

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	private void Method00520()
	{
		MonoBehaviour005.Method00376("WaitPlayer");
		MonoBehaviour309.Method05568(Enum017.WaitPlayer);
		MonoBehaviour309.Method05570(Enum092.Blue);
		Method00530();
		Method00508();
	}

	[Attribute012]
	private void Method00513(Class067 class067_114)
	{
		Method00513();
	}

	private void Method02907(Class067 class067_115)
	{
		MonoBehaviour309.Method05568((Enum017)8);
		MonoBehaviour309.Method05563(true);
		if (MonoBehaviour309.Method05577())
		{
			MonoBehaviour309.Method05566(GameMode.Classic);
			return;
		}
		float delay = (float)MonoBehaviour403.int8 - (float)(Class033.Method01119() - class067_115.Method01684());
		TimerManager.In(delay, () =>
		{
			Method00523();
		});
	}

	[CompilerGenerated]
	private void Method04899()
	{
		Method00523();
	}

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	[CompilerGenerated]
	private void Method04900()
	{
		Method00523();
	}

	private void Method00357(Enum092 enum092_43)
	{
		MonoBehaviour019.Method00713("Display");
		if (enum092_43 == Enum092.None)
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
		}
	}

	[Attribute012]
	private void Method00508(Class067 class067_116)
	{
		Method00508();
	}

	private void OnPhotonPlayerConnected(Class012 class012_131)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_131);
			if (MonoBehaviour309.Method05578() != Enum017.WaitPlayer)
			{
				Method00513();
			}
		}
	}

	private void Method04901(Enum092 enum092_44)
	{
		MonoBehaviour019.Method00713("invalid arguments to UnityEngine.MonoBehaviour constructor!");
		if (enum092_44 == Enum092.None)
		{
			MonoBehaviour282.flag401 = false;
			MonoBehaviour282.Method05246(Enum097.Spectate, new object[1]);
			MonoBehaviour217.Method04328().Method00901().SetActive(true);
			MonoBehaviour217.Method04311().Method00901().SetActive(true);
			MonoBehaviour034.Method01023(true);
		}
		else if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour282.Method05241(Enum097.Spectate, new object[0]);
		}
	}

	private void Method04902(Enum092 enum092_45)
	{
		MonoBehaviour019.Method00713("WieldedTime");
		if (enum092_45 == Enum092.None)
		{
			MonoBehaviour282.flag401 = true;
			MonoBehaviour282.Method05246((Enum097)7, new object[1]);
			MonoBehaviour217.Method04328().Method00901().SetActive(true);
			MonoBehaviour217.Method04311().Method00901().SetActive(true);
			MonoBehaviour034.Method01023(true);
		}
		else if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour282.Method05246((Enum097)8, new object[1]);
		}
	}

	[CompilerGenerated]
	private void Method04903()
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

	private static void Method04904()
	{
		if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour282.Method05241((Enum097)8, new object[1]);
		}
	}

	[CompilerGenerated]
	private void Method04905()
	{
		Method00520();
	}

	[CompilerGenerated]
	private static void Method04906()
	{
		if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour282.Method05246(Enum097.Spectate);
		}
	}

	private void Awake()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != GameMode.Classic)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	[Attribute012]
	private void Method00522(Class067 class067_117)
	{
		MonoBehaviour309.Method05568(Enum017.EndRound);
		MonoBehaviour309.Method05563(true);
		if (MonoBehaviour309.Method05577())
		{
			MonoBehaviour309.Method05566(GameMode.Classic);
			return;
		}
		float delay = (float)MonoBehaviour403.int8 - (float)(Class033.Method01119() - class067_117.Method01684());
		TimerManager.In(delay, () =>
		{
			Method00523();
		});
	}

	private void Method00508()
	{
		if (Class033.Method01085().Method05803() != Enum092.None)
		{
			MonoBehaviour025 monoBehaviour025_49 = MonoBehaviour309.Method01085();
			monoBehaviour025_49.Method00847(MonoBehaviour403.int100);
			MonoBehaviour282.Method05246(Enum097.None);
			MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01368().Method04809(), MonoBehaviour044.Method01368().Method04815());
			monoBehaviour025_49.monoBehaviour408_1.Method06855(Enum104.Rifle);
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
			Method02695().Method01184("OnCreatePlayer", PhotonTargets.All);
		}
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

	[Attribute012]
	private void Method00354(Class067 class067_118)
	{
		Struct016 struct016_113 = Struct016.Method00028(class067_118.Method01688());
		MonoBehaviour005.Method00376("KillPlayer", struct016_113);
		Class033.Method01085().Method01792();
		Class075.Method01792();
		MonoBehaviour214.Method04291(class067_118.class012_3.Method00620());
		if (struct016_113.flag197)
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

	private void OnPhotonPlayerDisconnected(Class012 class012_132)
	{
		if (Class033.Method00622())
		{
			Method00513();
		}
	}

	private void Start()
	{
		Method02695().Method03784("OnCreatePlayer", Method00508);
		Method02695().Method03784("OnKilledPlayer", Method00354);
		Method02695().Method03784("OnFinishRound", Method00522);
		Method02695().Method03784("CheckPlayers", Method00513);
		MonoBehaviour417.Method06972(true, MonoBehaviour403.int20);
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

	private void Method00350(Struct016 struct016_49)
	{
		Class033.Method01085().Method01795();
		Class075.Method01795();
		MonoBehaviour256.Method00212(struct016_49);
		MonoBehaviour214.Method00549(struct016_49);
		Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_49.vector3_59);
		MonoBehaviour282.Method05246(Enum097.Dead, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles, vector * MonoBehaviour403.int100);
		MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_49.flag197);
		if (struct016_49.Method02985())
		{
			Class315 class315_127 = Method02695().Method03553();
			class315_127.Method05060(struct016_49.Method00016());
			Method02695().Method01184("OnKilledPlayer", Class012.Method00589(struct016_49.number293), class315_127);
		}
		Method02695().Method01184("CheckPlayers", PhotonTargets.MasterClient);
		MonoBehaviour309.Method05563(true);
		TimerManager.In(MonoBehaviour403.int3, () =>
		{
			if (MonoBehaviour309.Method01085().flag54)
			{
				MonoBehaviour282.Method05246(Enum097.Spectate);
			}
		});
	}
}
