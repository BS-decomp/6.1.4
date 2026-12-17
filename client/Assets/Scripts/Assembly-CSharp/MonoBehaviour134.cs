using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour134 : MonoBehaviour109
{
	private static MonoBehaviour134 monoBehaviour134_1;

	[CompilerGenerated]
	private static TimerManager.Callback callback87;

	private int Method02949(int number1685)
	{
		if (number1685 > MonoBehaviour403.int6)
		{
			return MonoBehaviour403.int2;
		}
		return MonoBehaviour403.int1;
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

	private void OnPhotonPlayerDisconnected(Class012 class012_84)
	{
		if (Class033.Method00622())
		{
			Method00513();
		}
	}

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	private void Start()
	{
		monoBehaviour134_1 = this;
		Method02695().Method03784("OnSendKillerInfo", Method02953);
		Method02695().Method03784("OnKilledPlayer", Method00354);
		Method02695().Method03784("OnFinishRound", Method00522);
		Method02695().Method03784("CheckPlayers", Method00513);
		Method02695().Method03784("PhotonClickButton", Method02962);
		MonoBehaviour417.Method06972(true, CryptoInt.Method00074(MonoBehaviour309.cryptoInt23));
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(MonoBehaviour403.float01);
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

	[Attribute012]
	private void Method00522(Class067 class067_46)
	{
		MonoBehaviour309.Method05568(Enum017.EndRound);
		if (MonoBehaviour309.Method05577())
		{
			MonoBehaviour309.Method05566(GameMode.DeathRun);
			return;
		}
		float num = (float)MonoBehaviour403.int8 - (float)(Class033.Method01119() - class067_46.Method01684());
		if (num <= (float)MonoBehaviour403.int0)
		{
			num = MonoBehaviour403.float01;
		}
		TimerManager.In(num, () =>
		{
			Method00523();
		});
	}

	[Attribute012]
	private void Method00354(Class067 class067_47)
	{
		Struct016 struct016_95 = Struct016.Method00028(class067_47.Method01688());
		Class033.Method01085().Method01792();
		Class075.Method01792();
		MonoBehaviour214.Method04291(class067_47.class012_3.Method00620());
		if (struct016_95.flag197)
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

	[CompilerGenerated]
	private void Method02950()
	{
		Method00523();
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

	private int Method02951(int number1686)
	{
		if (number1686 > MonoBehaviour403.int6)
		{
			return MonoBehaviour403.int2;
		}
		return MonoBehaviour403.int1;
	}

	private int Method02952(int number1687)
	{
		if (number1687 > MonoBehaviour403.int6)
		{
			return MonoBehaviour403.int2;
		}
		return MonoBehaviour403.int1;
	}

	[Attribute012]
	private void Method00513(Class067 class067_48)
	{
		Method00513();
	}

	private void Method00520()
	{
		MonoBehaviour005.Method00376("WaitPlayer");
		MonoBehaviour309.Method05568(Enum017.WaitPlayer);
		MonoBehaviour309.Method05570(Enum092.Blue);
		Method00530();
		Method00508();
	}

	private void OnPhotonPlayerConnected(Class012 class012_85)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_85);
			if (MonoBehaviour309.Method05578() != Enum017.WaitPlayer)
			{
				Method00513();
			}
		}
	}

	[Attribute012]
	private void Method02953(Class067 class067_49)
	{
		string text = class067_49.Method01676();
		string[] array = text.Split("#"[MonoBehaviour403.int0]);
		bool flag = false;
		for (int i = MonoBehaviour403.int0; i < array.Length - MonoBehaviour403.int1; i++)
		{
			if (Class033.Method01085().Method00620() == int.Parse(array[i]))
			{
				flag = true;
				break;
			}
		}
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

	private void Method02954(Class012 class012_86)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_86);
			if (MonoBehaviour309.Method05578() != Enum017.WaitPlayer)
			{
				Method00513();
			}
		}
	}

	[CompilerGenerated]
	private void Method02955()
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

	public static void Method02956(byte byteValue220)
	{
		Class315 class315_42 = monoBehaviour134_1.Method02695().Method03553();
		class315_42.Method05060(byteValue220);
		monoBehaviour134_1.Method02695().Method01184("sortingLayerID", PhotonTargets.All, class315_42);
	}

	public static void Method02957(byte byteValue221)
	{
		Class315 class315_43 = monoBehaviour134_1.Method02695().Method03553();
		class315_43.Method05060(byteValue221);
		monoBehaviour134_1.Method02695().Method01184("PhotonClickButton", PhotonTargets.All, class315_43);
	}

	private void Method00508()
	{
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
		MonoBehaviour025 monoBehaviour025_31 = MonoBehaviour309.Method01085();
		monoBehaviour025_31.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01368().Method04809(), MonoBehaviour044.Method01368().Method04815());
		monoBehaviour025_31.monoBehaviour408_1.Method06855(Enum104.Knife);
		if (Class033.Method01085().Method05803() == Enum092.Blue)
		{
			monoBehaviour025_31.Method00845(MonoBehaviour403.float02);
		}
		else
		{
			monoBehaviour025_31.Method00845(MonoBehaviour403.float04);
		}
	}

	[CompilerGenerated]
	private void Method02958()
	{
		if (Class033.Method00622())
		{
			Method00513();
		}
	}

	private void Method01227(Class067 class067_50)
	{
		MonoBehaviour309.Method05568(Enum017.PlayRound);
		if (MonoBehaviour309.Method05577())
		{
			MonoBehaviour309.Method05566(GameMode.Classic);
			return;
		}
		float num = (float)MonoBehaviour403.int8 - (float)(Class033.Method01119() - class067_50.Method01684());
		if (num <= (float)MonoBehaviour403.int0)
		{
			num = MonoBehaviour403.float01;
		}
		TimerManager.In(num, () =>
		{
			Method00523();
		});
	}

	[CompilerGenerated]
	private void Method02959()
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

	private void Method02960()
	{
		if (Class033.Method00622())
		{
			Method00513();
		}
	}

	[CompilerGenerated]
	private void Method02961()
	{
		Method00523();
	}

	[Attribute012]
	private void Method02962(Class067 class067_51)
	{
		MonoBehaviour005.Method00376("DeathRunClickButton", class067_51.Method01686());
	}

	private void Method00350(Struct016 struct016_24)
	{
		MonoBehaviour005.Method00376("KillPlayer", struct016_24);
		if (MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			Class033.Method01085().Method01795();
			Class075.Method01795();
		}
		if (MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			MonoBehaviour256.Method00212(struct016_24);
			MonoBehaviour214.Method00549(struct016_24);
		}
		if (MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_24.vector3_59);
			MonoBehaviour282.Method05246(Enum097.Dead, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles, vector * MonoBehaviour403.int100);
			MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_24.flag197);
		}
		else
		{
			Method00508();
		}
		if (struct016_24.Method02985())
		{
			Class315 class315_44 = Method02695().Method03553();
			class315_44.Method05060(struct016_24.Method00016());
			Method02695().Method01184("OnKilledPlayer", Class012.Method00589(struct016_24.number293), class315_44);
		}
		if (MonoBehaviour309.Method05578() != Enum017.PlayRound)
		{
			return;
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

	private void Method02205(Class012 class012_87)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_87);
			if (MonoBehaviour309.Method05578() != Enum017.WaitPlayer)
			{
				Method00513();
			}
		}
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
			Class315 class315_45 = Method02695().Method03553();
			class315_45.Method05060(text);
			Method02695().Method01184("OnSendKillerInfo", PhotonTargets.All, class315_45);
		}
	}

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	private void Awake()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != GameMode.DeathRun)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	[CompilerGenerated]
	private static void Method02963()
	{
		if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour282.Method05246(Enum097.Spectate);
		}
	}
}
