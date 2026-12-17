using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour290 : MonoBehaviour109
{
	public MonoBehaviour292[] arrayOfMonoBehaviour292_1;

	private List<short> listOfshortValue1 = new List<short>();

	private List<short> listOfshortValue2 = new List<short>();

	public static MonoBehaviour290 monoBehaviour290_1;

	[CompilerGenerated]
	private static TimerManager.Callback callback160;

	[CompilerGenerated]
	private void Method05302()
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

	private void OnPhotonPlayerConnected(Class012 class012_139)
	{
		if (Class033.Method00622())
		{
			Class315 class315_165 = Method02695().Method03553();
			class315_165.Method05060(listOfshortValue2.ToArray());
			Method02695().Method01184("PhotonHideBlock", class012_139, class315_165);
		}
	}

	private void Method02446(Struct016 struct016_53)
	{
		if (MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			Class033.Method01085().Method01795();
			Class075.Method01795();
			MonoBehaviour256.Method00212(struct016_53);
			Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_53.vector3_59);
			object[] array = new object[3];
			array[0] = MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position;
			array[1] = MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles;
			array[4] = vector * MonoBehaviour403.int100;
			MonoBehaviour282.Method05246(Enum097.Dead, array);
			MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_53.flag197);
			Method02698().Method01184("TP0TO7U=", (PhotonTargets)7);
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

	private void Method00350(Struct016 struct016_54)
	{
		if (MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			Class033.Method01085().Method01795();
			Class075.Method01795();
			MonoBehaviour256.Method00212(struct016_54);
			Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_54.vector3_59);
			MonoBehaviour282.Method05246(Enum097.Dead, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles, vector * MonoBehaviour403.int100);
			MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_54.flag197);
			Method02695().Method01184("CheckPlayers", PhotonTargets.MasterClient);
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

	private void Method02201()
	{
		MonoBehaviour256.Method00212(Class214.Method00607("data", false), true);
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

	private void Method00511()
	{
		for (int i = MonoBehaviour403.int0; i < arrayOfMonoBehaviour292_1.Length; i++)
		{
			arrayOfMonoBehaviour292_1[i].gameObject110.SetActive(true);
		}
	}

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	private void OnPhotonPlayerDisconnected(Class012 class012_140)
	{
		if (Class033.Method00622())
		{
			Method00513();
		}
	}

	private void Method02906(Class067 class067_151)
	{
		Method00513();
	}

	private void Method00523()
	{
		Method00511();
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

	[Attribute012]
	private void Method00522(Class067 class067_152)
	{
		MonoBehaviour309.Method05568(Enum017.EndRound);
		float delay = (float)MonoBehaviour403.int8 - (float)(Class033.Method01119() - class067_152.Method01684());
		TimerManager.In(delay, () =>
		{
			Method00523();
		});
	}

	private void Method00356(Struct016 struct016_55)
	{
		if (MonoBehaviour309.Method05578() == (Enum017)8)
		{
			Class033.Method01085().Method01795();
			Class075.Method01795();
			MonoBehaviour256.Method00212(struct016_55);
			Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_55.vector3_59);
			MonoBehaviour282.Method05246(Enum097.None, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles, vector * MonoBehaviour403.int100, null, null, null);
			MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_55.flag197);
			Method02696().Method01184("p", PhotonTargets.Others);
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

	[CompilerGenerated]
	private void Method05303()
	{
		MonoBehaviour309.Method05570(Enum092.Blue);
		if (Class033.Method00622())
		{
			Method00520();
		}
		else if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour282.Method05246(Enum097.Spectate);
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

	[Attribute012]
	private void Method00508(Class067 class067_153)
	{
		Method00508();
	}

	[CompilerGenerated]
	private void Method05304()
	{
		Method00523();
	}

	[CompilerGenerated]
	private static void Method05305()
	{
		if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour282.Method05246(Enum097.Spectate);
		}
	}

	private void Method00520()
	{
		MonoBehaviour005.Method00376("WaitPlayer");
		MonoBehaviour309.Method05568(Enum017.WaitPlayer);
		Method00530();
		Method00508();
	}

	public void Method00419(int number2339)
	{
		if (MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			Class315 class315_166 = Method02695().Method03553();
			class315_166.Method05060((short)number2339);
			Method02695().Method01184("PhotonDamage", PhotonTargets.All, class315_166);
		}
	}

	[Attribute012]
	private void Method02908(Class067 class067_154)
	{
		short[] array = class067_154.Method01674();
		for (int i = MonoBehaviour403.int0; i < array.Length; i++)
		{
			listOfshortValue1.Remove(array[i]);
			listOfshortValue2.Add(array[i]);
			MonoBehaviour292 monoBehaviour292_1 = arrayOfMonoBehaviour292_1[array[i]];
			monoBehaviour292_1.gameObject110.SetActive(false);
		}
	}

	private void Method05306()
	{
		MonoBehaviour309.Method05570(Enum092.Blue);
		if (Class033.Method00622())
		{
			Method00520();
		}
		else if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour282.Method05241((Enum097)5, new object[1]);
		}
	}

	[Attribute012]
	private void Method02375(Class067 class067_155)
	{
		short num = class067_155.Method01681();
		listOfshortValue1.Remove(num);
		listOfshortValue2.Add(num);
		MonoBehaviour292 monoBehaviour292_2 = arrayOfMonoBehaviour292_1[num];
		monoBehaviour292_2.gameObject110.SetActive(false);
	}

	[Attribute012]
	private void Method00513(Class067 class067_156)
	{
		Method00513();
	}

	[Attribute012]
	private void Method00516(Class067 class067_157)
	{
		Class033.Method01085().Method01792();
		Class075.Method01784(MonoBehaviour403.int12);
		Class075.Method01796(MonoBehaviour403.int10);
	}

	private void Start()
	{
		MonoBehaviour417.Method06972(false);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(MonoBehaviour403.float02);
		MonoBehaviour019.Method00713("Display");
		MonoBehaviour282.Method05246(Enum097.Static);
		MonoBehaviour309.flag426 = false;
		MonoBehaviour096.Method02528(Enum104.Knife, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int3);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
		TimerManager.In(MonoBehaviour403.float05, () =>
		{
			MonoBehaviour309.Method05570(Enum092.Blue);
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

	private void Method00508()
	{
		if (Class033.Method01085().Method05803() != Enum092.None)
		{
			MonoBehaviour025 monoBehaviour025_54 = MonoBehaviour309.Method01085();
			monoBehaviour025_54.Method00847(MonoBehaviour403.int100);
			MonoBehaviour282.Method05246(Enum097.None);
			MonoBehaviour251 monoBehaviour251_12 = MonoBehaviour044.Method01368(Enum092.Blue);
			MonoBehaviour309.monoBehaviour383_6.Method06596(monoBehaviour251_12.Method04809(), new Vector3(MonoBehaviour403.int0, UnityEngine.Random.Range(MonoBehaviour403.int0, MonoBehaviour403.int360), MonoBehaviour403.int0));
			monoBehaviour025_54.monoBehaviour408_1.flag578 = true;
			monoBehaviour025_54.monoBehaviour408_1.Method06855(Enum104.Pistol);
		}
		listOfshortValue1.Clear();
		listOfshortValue2.Clear();
		for (short num = 0; num < arrayOfMonoBehaviour292_1.Length; num++)
		{
			listOfshortValue1.Add(num);
		}
	}

	private void Method00513()
	{
		if (!Class033.Method00622() || MonoBehaviour309.Method05578() == Enum017.EndRound)
		{
			return;
		}
		Class012[] array = Class033.Method01089();
		Class012 class012_209 = null;
		for (int i = MonoBehaviour403.int0; i < array.Length; i++)
		{
			if (!array[i].Method03917())
			{
				if (class012_209 != null)
				{
					return;
				}
				class012_209 = array[i];
			}
		}
		if (class012_209 != null)
		{
			MonoBehaviour365.Method00212(class012_209.Method00596() + " [@]", false, MonoBehaviour403.int5, "Win");
			Method02695().Method01184("OnFinishRound", PhotonTargets.All);
			Method02695().Method01184("OnWinPlayer", class012_209);
		}
	}

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	[CompilerGenerated]
	private void Method05307()
	{
		Method00523();
	}

	private void Method00345()
	{
		MonoBehaviour417.Method06972(false);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(MonoBehaviour403.float02);
		MonoBehaviour019.Method00712("Waiting for other players");
		MonoBehaviour282.Method05246(Enum097.Dead);
		MonoBehaviour309.flag426 = false;
		MonoBehaviour096.Method02528(Enum104.Knife, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Knife, MonoBehaviour403.int3);
		MonoBehaviour096.Method02528((Enum104)8, MonoBehaviour403.int0);
		TimerManager.In(MonoBehaviour403.float05, Method05306);
		MonoBehaviour005.Method00372<Struct016>("PhotonPickupPistol", Method02446);
	}

	private void Awake()
	{
		monoBehaviour290_1 = this;
	}

	private void Method03690(Class067 class067_158)
	{
		Method00513();
	}
}
