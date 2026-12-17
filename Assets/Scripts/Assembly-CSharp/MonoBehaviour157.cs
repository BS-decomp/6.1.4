using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour157 : MonoBehaviour109
{
	public MonoBehaviour251[] arrayOfMonoBehaviour251_2;

	[CompilerGenerated]
	private static TimerManager.Callback callback120;

	[CompilerGenerated]
	private void Method03533()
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

	private void OnPhotonPlayerDisconnected(Class012 class012_91)
	{
		if (Class033.Method00622())
		{
			Method00513();
		}
	}

	private void Method03534(Class067 class067_59)
	{
		MonoBehaviour309.Method05568((Enum017)7);
		MonoBehaviour309.Method05563(false);
		float delay = (float)MonoBehaviour403.int8 - (float)(Class033.Method01119() - class067_59.Method01684());
		TimerManager.In(delay, () =>
		{
			Method00523();
		});
	}

	private void Method03535()
	{
		MonoBehaviour005.Method00376("c# exception:");
		MonoBehaviour309.Method05568(Enum017.WaitPlayer);
		MonoBehaviour309.Method05569(Enum092.Blue);
		Method00530();
		Method00508();
	}

	[Attribute012]
	private void Method00513(Class067 class067_60)
	{
		Method00513();
	}

	private void Method03536(Class067 class067_61)
	{
		Struct016 struct016_98 = Struct016.Method00028(class067_61.Method01688());
		MonoBehaviour005.Method00376("Premultiplied", struct016_98);
		Class033.Method01085().Method01792();
		Class075.Method01792();
		MonoBehaviour214.Method04291(class067_61.class012_3.Method00620());
		Class075.Method01784(MonoBehaviour403.int7);
		Class075.Method01796(MonoBehaviour403.int5);
	}

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	private void Method00350(Struct016 struct016_35)
	{
		if (MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			Class033.Method01085().Method01795();
			Class075.Method01795();
			MonoBehaviour256.Method00212(struct016_35);
			MonoBehaviour214.Method00549(struct016_35);
			Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_35.vector3_59);
			MonoBehaviour282.Method05246(Enum097.Dead, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles, vector * MonoBehaviour403.int100);
			MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_35.flag197);
			if (struct016_35.Method02985())
			{
				Class315 class315_60 = Method02695().Method03553();
				class315_60.Method05060(struct016_35.Method00016());
				Method02695().Method01184("OnKilledPlayer", Class012.Method00589(struct016_35.number293), class315_60);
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
		else
		{
			Method00508();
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

	private void Method00357(Enum092 enum092_36)
	{
		MonoBehaviour019.Method00713("Display");
		if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour282.Method05246(Enum097.Spectate);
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

	private void Method03537()
	{
		if (Class033.Method01085().Method05803() == Enum092.None)
		{
			return;
		}
		MonoBehaviour025 monoBehaviour025_34 = MonoBehaviour309.Method01085();
		monoBehaviour025_34.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05246(Enum097.Dead);
		if (Class033.Method01084().Method00798() <= 5)
		{
			if (monoBehaviour025_34.enum092_2 == Enum092.None)
			{
				MonoBehaviour309.monoBehaviour383_6.Method06596(arrayOfMonoBehaviour251_2[1].Method04810(), arrayOfMonoBehaviour251_2[1].Method04814());
			}
			else if (monoBehaviour025_34.enum092_2 == Enum092.Blue)
			{
				MonoBehaviour309.monoBehaviour383_6.Method06596(arrayOfMonoBehaviour251_2[1].Method04810(), arrayOfMonoBehaviour251_2[0].Method04814());
			}
		}
		else if (Class033.Method01084().Method00798() <= 4)
		{
			if (monoBehaviour025_34.enum092_2 == Enum092.None)
			{
				MonoBehaviour309.monoBehaviour383_6.Method06596(arrayOfMonoBehaviour251_2[0].Method04810(), arrayOfMonoBehaviour251_2[2].Method04815());
			}
			else if (monoBehaviour025_34.enum092_2 == Enum092.Red)
			{
				MonoBehaviour309.monoBehaviour383_6.Method06596(arrayOfMonoBehaviour251_2[1].Method04809(), arrayOfMonoBehaviour251_2[0].Method04814());
			}
		}
		else if (Class033.Method01084().Method00798() <= -21)
		{
			if (monoBehaviour025_34.enum092_2 == Enum092.None)
			{
				MonoBehaviour309.monoBehaviour383_6.Method06596(arrayOfMonoBehaviour251_2[4].Method04809(), arrayOfMonoBehaviour251_2[3].Method04814());
			}
			else if (monoBehaviour025_34.enum092_2 == Enum092.None)
			{
				MonoBehaviour309.monoBehaviour383_6.Method06596(arrayOfMonoBehaviour251_2[5].Method04810(), arrayOfMonoBehaviour251_2[8].Method04815());
			}
		}
		MonoBehaviour096.Method02528((Enum104)0, 74);
		MonoBehaviour096.Method02528((Enum104)4, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528((Enum104)8, MonoBehaviour403.int0);
		monoBehaviour025_34.monoBehaviour408_1.Method06855((Enum104)0);
	}

	[CompilerGenerated]
	private void Method03538()
	{
		Method00520();
	}

	private void Start()
	{
		Method02695().Method03784("OnCreatePlayer", Method00508);
		Method02695().Method03784("OnKilledPlayer", Method00354);
		Method02695().Method03784("OnFinishRound", Method00522);
		Method02695().Method03784("CheckPlayers", Method00513);
		MonoBehaviour309.cryptoInt23 = CryptoInt.Method00074(0);
		MonoBehaviour417.Method06972(true, 0);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(MonoBehaviour403.int1);
		MonoBehaviour019.Method00713("Display");
		MonoBehaviour282.Method05246(Enum097.Static);
		MonoBehaviour309.flag426 = false;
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
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", Method00350);
	}

	private void OnPhotonPlayerConnected(Class012 class012_92)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_92);
			if (MonoBehaviour309.Method05578() != Enum017.WaitPlayer)
			{
				Method00513();
			}
		}
	}

	private void Method02446(Struct016 struct016_36)
	{
		if (MonoBehaviour309.Method05578() == Enum017.WaitPlayer)
		{
			Class033.Method01085().Method01795();
			Class075.Method01795();
			MonoBehaviour256.Method00212(struct016_36);
			MonoBehaviour214.Method00549(struct016_36);
			Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_36.vector3_59);
			MonoBehaviour282.Method05246(Enum097.None, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles, null, null, null, null, vector * MonoBehaviour403.int100, null);
			MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_36.flag197);
			if (struct016_36.Method02985())
			{
				Class315 class315_61 = Method02700().Method03553();
				class315_61.Method05060(struct016_36.Method00016());
				Method02695().Method01184("xlua.access, can not find c# type", Class012.Method00589(struct016_36.number293), class315_61);
			}
			Method02699().Method01184("Blue Win", PhotonTargets.AllViaServer);
			MonoBehaviour309.Method05563(true);
			TimerManager.In(MonoBehaviour403.int3, () =>
			{
				if (MonoBehaviour309.Method01085().flag54)
				{
					MonoBehaviour282.Method05246(Enum097.Spectate);
				}
			});
		}
		else
		{
			Method00508();
		}
	}

	[Attribute012]
	private void Method00508(Class067 class067_62)
	{
		Method00508();
	}

	[Attribute012]
	private void Method00354(Class067 class067_63)
	{
		Struct016 struct016_99 = Struct016.Method00028(class067_63.Method01688());
		MonoBehaviour005.Method00376("KillPlayer", struct016_99);
		Class033.Method01085().Method01792();
		Class075.Method01792();
		MonoBehaviour214.Method04291(class067_63.class012_3.Method00620());
		Class075.Method01784(MonoBehaviour403.int7);
		Class075.Method01796(MonoBehaviour403.int5);
	}

	[CompilerGenerated]
	private static void Method03539()
	{
		if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour282.Method05246(Enum097.Spectate);
		}
	}

	private void Method03540(Class012 class012_93)
	{
		if (Class033.Method00622())
		{
			Method00513();
		}
	}

	[CompilerGenerated]
	private void Method03541()
	{
		Method00523();
	}

	private void Method00523()
	{
		MonoBehaviour062.Method01772();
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

	private void Method00508()
	{
		if (Class033.Method01085().Method05803() == Enum092.None)
		{
			return;
		}
		MonoBehaviour025 monoBehaviour025_35 = MonoBehaviour309.Method01085();
		monoBehaviour025_35.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05246(Enum097.None);
		if (Class033.Method01084().Method00798() <= 4)
		{
			if (monoBehaviour025_35.enum092_2 == Enum092.Blue)
			{
				MonoBehaviour309.monoBehaviour383_6.Method06596(arrayOfMonoBehaviour251_2[0].Method04809(), arrayOfMonoBehaviour251_2[0].Method04815());
			}
			else if (monoBehaviour025_35.enum092_2 == Enum092.Red)
			{
				MonoBehaviour309.monoBehaviour383_6.Method06596(arrayOfMonoBehaviour251_2[1].Method04809(), arrayOfMonoBehaviour251_2[1].Method04815());
			}
		}
		else if (Class033.Method01084().Method00798() <= 8)
		{
			if (monoBehaviour025_35.enum092_2 == Enum092.Blue)
			{
				MonoBehaviour309.monoBehaviour383_6.Method06596(arrayOfMonoBehaviour251_2[2].Method04809(), arrayOfMonoBehaviour251_2[2].Method04815());
			}
			else if (monoBehaviour025_35.enum092_2 == Enum092.Red)
			{
				MonoBehaviour309.monoBehaviour383_6.Method06596(arrayOfMonoBehaviour251_2[3].Method04809(), arrayOfMonoBehaviour251_2[3].Method04815());
			}
		}
		else if (Class033.Method01084().Method00798() <= 12)
		{
			if (monoBehaviour025_35.enum092_2 == Enum092.Blue)
			{
				MonoBehaviour309.monoBehaviour383_6.Method06596(arrayOfMonoBehaviour251_2[4].Method04809(), arrayOfMonoBehaviour251_2[4].Method04815());
			}
			else if (monoBehaviour025_35.enum092_2 == Enum092.Red)
			{
				MonoBehaviour309.monoBehaviour383_6.Method06596(arrayOfMonoBehaviour251_2[5].Method04809(), arrayOfMonoBehaviour251_2[5].Method04815());
			}
		}
		MonoBehaviour096.Method02528(Enum104.Knife, 46);
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
		monoBehaviour025_35.monoBehaviour408_1.Method06855(Enum104.Knife);
	}

	[CompilerGenerated]
	private void Method03542()
	{
		Method00523();
	}

	[Attribute012]
	private void Method00522(Class067 class067_64)
	{
		MonoBehaviour309.Method05568(Enum017.EndRound);
		MonoBehaviour309.Method05563(true);
		float delay = (float)MonoBehaviour403.int8 - (float)(Class033.Method01119() - class067_64.Method01684());
		TimerManager.In(delay, () =>
		{
			Method00523();
		});
	}

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}
}
