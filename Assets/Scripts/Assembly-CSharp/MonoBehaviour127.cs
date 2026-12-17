using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour127 : MonoBehaviour109
{
	private sealed class Class138
	{
		internal byte byteValue94;

		internal MonoBehaviour127 monoBehaviour127_1;

		internal void Method02897()
		{
			if (MonoBehaviour309.Method05578() == Enum017.PlayRound)
			{
				monoBehaviour127_1.arrayOfGameObject1[byteValue94].SetActive(true);
			}
		}

		internal void Method02898()
		{
			if (MonoBehaviour309.Method05578() == (Enum017)8)
			{
				monoBehaviour127_1.arrayOfGameObject1[byteValue94].SetActive(false);
			}
		}

		internal void Method02899()
		{
			if (MonoBehaviour309.Method05578() == (Enum017)6)
			{
				monoBehaviour127_1.arrayOfGameObject1[byteValue94].SetActive(false);
			}
		}

		internal void Method02900()
		{
			if (MonoBehaviour309.Method05578() == Enum017.PlayRound)
			{
				monoBehaviour127_1.arrayOfGameObject1[byteValue94].SetActive(false);
			}
		}

		internal void Method02901()
		{
			if (MonoBehaviour309.Method05578() == (Enum017)8)
			{
				monoBehaviour127_1.arrayOfGameObject1[byteValue94].SetActive(false);
			}
		}

		internal void Method02902()
		{
			if (MonoBehaviour309.Method05578() == (Enum017)5)
			{
				monoBehaviour127_1.arrayOfGameObject1[byteValue94].SetActive(false);
			}
		}
	}

	public GameObject[] arrayOfGameObject1;

	private List<byte> listOfbyteValue1 = new List<byte>();

	private List<byte> listOfbyteValue2 = new List<byte>();

	public Material material4;

	public Material material5;

	private int number280;

	private int number281;

	[CompilerGenerated]
	private static TimerManager.Callback callback86;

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
			Method02695().Method01184("PhotonStartRound", PhotonTargets.All);
		}
	}

	[CompilerGenerated]
	private void Method02903()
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

	private void OnPhotonPlayerConnected(Class012 class012_78)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_78);
			Method02695().Method01184("PhotonHideBlock", class012_78, listOfbyteValue2.ToArray());
		}
	}

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	private void Method00511()
	{
		for (int i = MonoBehaviour403.int0; i < arrayOfGameObject1.Length; i++)
		{
			arrayOfGameObject1[i].SetActive(true);
			arrayOfGameObject1[i].GetComponent<Renderer>().material = material4;
		}
	}

	private void Method02904()
	{
		for (int i = MonoBehaviour403.int0; i < arrayOfGameObject1.Length; i++)
		{
			arrayOfGameObject1[i].SetActive(true);
			arrayOfGameObject1[i].GetComponent<Renderer>().material = material4;
		}
	}

	[Attribute012]
	private void Method00516()
	{
		Class033.Method01085().Method01792();
		Class075.Method01784(MonoBehaviour403.int12);
		Class075.Method01796(MonoBehaviour403.int10);
	}

	[CompilerGenerated]
	private static void Method02905()
	{
		if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour282.Method05246(Enum097.Spectate);
		}
	}

	private void Method02906()
	{
		if (!Class033.Method00622() || MonoBehaviour309.Method05578() == Enum017.WaitPlayer)
		{
			return;
		}
		Class012[] array = Class033.Method01089();
		Class012 class012_192 = null;
		for (int i = MonoBehaviour403.int0; i < array.Length; i++)
		{
			if (!array[i].Method03917())
			{
				if (class012_192 != null)
				{
					return;
				}
				class012_192 = array[i];
			}
		}
		if (class012_192 != null)
		{
			MonoBehaviour365.Method00212(class012_192.Method00596() + "K+", false, MonoBehaviour403.int5, "orderId");
			Method02700().Method01184("PING: ", PhotonTargets.Others);
			Method02696().Method01184("ConnectToMaster() disabled the offline mode. No longer offline.", class012_192);
		}
	}

	private void Method02907(Struct018 struct018_3)
	{
		TimerManager.Cancel(number280);
		TimerManager.Cancel(number281);
		MonoBehaviour309.Method05568((Enum017)4);
		float delay = (float)MonoBehaviour403.int8 - (float)(Class033.Method01119() - struct018_3.Method03754());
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

	[Attribute012]
	private void Method02908(byte[] arrayOfbyteValue52)
	{
		if (arrayOfbyteValue52.Length > MonoBehaviour403.int5)
		{
			if (MonoBehaviour309.Method05578() == Enum017.PlayRound)
			{
				for (int i = MonoBehaviour403.int0; i < arrayOfbyteValue52.Length; i++)
				{
					arrayOfGameObject1[arrayOfbyteValue52[i]].SetActive(false);
				}
			}
			return;
		}
		for (int j = MonoBehaviour403.int0; j < arrayOfbyteValue52.Length; j++)
		{
			Class138 class138_1 = new Class138();
			class138_1.monoBehaviour127_1 = this;
			class138_1.byteValue94 = arrayOfbyteValue52[j];
			arrayOfGameObject1[class138_1.byteValue94].GetComponent<Renderer>().material = material5;
			listOfbyteValue1.Remove(class138_1.byteValue94);
			listOfbyteValue2.Add(class138_1.byteValue94);
			number281 = TimerManager.In(MonoBehaviour403.float15, class138_1.Method02900);
		}
	}

	public void Method01236()
	{
		listOfbyteValue1.Clear();
		listOfbyteValue2.Clear();
		for (byte b = 0; b < arrayOfGameObject1.Length; b++)
		{
			listOfbyteValue1.Add(b);
		}
		number280 = TimerManager.In(MonoBehaviour403.int3, -MonoBehaviour403.int1, MonoBehaviour403.int3, () =>
		{
			if (Class033.Method00622() && listOfbyteValue1.Count != MonoBehaviour403.int1)
			{
				byte[] array = ((listOfbyteValue1.Count > MonoBehaviour403.int200) ? new byte[MonoBehaviour403.int5] : ((listOfbyteValue1.Count > MonoBehaviour403.int150) ? new byte[MonoBehaviour403.int4] : ((listOfbyteValue1.Count <= MonoBehaviour403.int100) ? new byte[MonoBehaviour403.int2] : new byte[MonoBehaviour403.int3])));
				if (listOfbyteValue1.Count <= MonoBehaviour403.int2)
				{
					array = new byte[MonoBehaviour403.int1];
				}
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = listOfbyteValue1[UnityEngine.Random.Range(MonoBehaviour403.int0, listOfbyteValue1.Count)];
					listOfbyteValue1.Remove(array[i]);
				}
				Method02695().Method01184("PhotonHideBlock", PhotonTargets.All, array);
			}
		});
	}

	[CompilerGenerated]
	private void Method02909()
	{
		if (Class033.Method00622() && listOfbyteValue1.Count != MonoBehaviour403.int1)
		{
			byte[] array = ((listOfbyteValue1.Count > MonoBehaviour403.int200) ? new byte[MonoBehaviour403.int5] : ((listOfbyteValue1.Count > MonoBehaviour403.int150) ? new byte[MonoBehaviour403.int4] : ((listOfbyteValue1.Count <= MonoBehaviour403.int100) ? new byte[MonoBehaviour403.int2] : new byte[MonoBehaviour403.int3])));
			if (listOfbyteValue1.Count <= MonoBehaviour403.int2)
			{
				array = new byte[MonoBehaviour403.int1];
			}
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = listOfbyteValue1[UnityEngine.Random.Range(MonoBehaviour403.int0, listOfbyteValue1.Count)];
				listOfbyteValue1.Remove(array[i]);
			}
			Method02695().Method01184("PhotonHideBlock", PhotonTargets.All, array);
		}
	}

	private void Start()
	{
		MonoBehaviour417.Method06972(false);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(MonoBehaviour403.float02);
		MonoBehaviour309.flag428 = true;
		MonoBehaviour019.Method00713("Display");
		MonoBehaviour282.Method05246(Enum097.Static);
		MonoBehaviour309.flag426 = false;
		MonoBehaviour096.Method02528(Enum104.Knife, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int2);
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

	[Attribute012]
	private void Method00522(Struct018 struct018_4)
	{
		TimerManager.Cancel(number280);
		TimerManager.Cancel(number281);
		MonoBehaviour309.Method05568(Enum017.EndRound);
		float delay = (float)MonoBehaviour403.int8 - (float)(Class033.Method01119() - struct018_4.Method01684());
		TimerManager.In(delay, () =>
		{
			Method00523();
		});
	}

	[Attribute012]
	private void Method00513()
	{
		if (!Class033.Method00622() || MonoBehaviour309.Method05578() == Enum017.EndRound)
		{
			return;
		}
		Class012[] array = Class033.Method01089();
		Class012 class012_193 = null;
		for (int i = MonoBehaviour403.int0; i < array.Length; i++)
		{
			if (!array[i].Method03917())
			{
				if (class012_193 != null)
				{
					return;
				}
				class012_193 = array[i];
			}
		}
		if (class012_193 != null)
		{
			MonoBehaviour365.Method00212(class012_193.Method00596() + " [@]", false, MonoBehaviour403.int5, "Win");
			Method02695().Method01184("OnFinishRound", PhotonTargets.All);
			Method02695().Method01184("OnWinPlayer", class012_193);
		}
	}

	[CompilerGenerated]
	private void Method02910()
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

	[Attribute012]
	private void Method00526()
	{
		Method01236();
		Method00508();
	}

	private void Method00520()
	{
		MonoBehaviour005.Method00376("WaitPlayer");
		MonoBehaviour309.Method05568(Enum017.WaitPlayer);
		Method00530();
		Method00508();
	}

	private void Method00350(Struct016 struct016_23)
	{
		if (MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			if (struct016_23.number293 != -MonoBehaviour403.int1)
			{
				return;
			}
			Class033.Method01085().Method01795();
			Class075.Method01795();
			MonoBehaviour256.Method00212(struct016_23);
			Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_23.vector3_59);
			MonoBehaviour282.Method05246(Enum097.Dead, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles, vector * MonoBehaviour403.int100);
			MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_23.flag197);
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

	[CompilerGenerated]
	private void Method02911()
	{
		Method00523();
	}

	private void OnPhotonPlayerDisconnected(Class012 class012_79)
	{
		if (Class033.Method00622())
		{
			Method00513();
		}
	}

	[CompilerGenerated]
	private void Method02912()
	{
		Method00523();
	}

	[Attribute012]
	private void Method00508()
	{
		if (Class033.Method01085().Method05803() != Enum092.None)
		{
			MonoBehaviour025 monoBehaviour025_30 = MonoBehaviour309.Method01085();
			monoBehaviour025_30.Method00847(MonoBehaviour403.int100);
			MonoBehaviour282.Method05246(Enum097.None);
			MonoBehaviour251 monoBehaviour251_8 = MonoBehaviour044.Method01368(Enum092.Blue);
			MonoBehaviour309.monoBehaviour383_6.Method06596(monoBehaviour251_8.Method04809(), new Vector3(MonoBehaviour403.int0, UnityEngine.Random.Range(MonoBehaviour403.int0, MonoBehaviour403.int360), MonoBehaviour403.int0));
			monoBehaviour025_30.monoBehaviour408_1.flag578 = true;
			WeaponCustomData weaponCustomData = new WeaponCustomData();
			weaponCustomData.BodyDamage = CryptoInt.Method00074(MonoBehaviour403.int0);
			weaponCustomData.FaceDamage = CryptoInt.Method00074(MonoBehaviour403.int0);
			weaponCustomData.HandDamage = CryptoInt.Method00074(MonoBehaviour403.int0);
			weaponCustomData.LegDamage = CryptoInt.Method00074(MonoBehaviour403.int0);
			monoBehaviour025_30.monoBehaviour408_1.Method06855(Enum104.Pistol, null, weaponCustomData, null);
			monoBehaviour025_30.cryptoInt1 = CryptoInt.Method00074(MonoBehaviour403.int40);
			monoBehaviour025_30.monoBehaviour226_1.cryptoBool5 = CryptoBool.Method00074(true);
		}
	}

	private void Method02913()
	{
		if (Class033.Method00622() && listOfbyteValue1.Count != MonoBehaviour403.int1)
		{
			byte[] array = ((listOfbyteValue1.Count > MonoBehaviour403.int200) ? new byte[MonoBehaviour403.int5] : ((listOfbyteValue1.Count > MonoBehaviour403.int150) ? new byte[MonoBehaviour403.int4] : ((listOfbyteValue1.Count <= MonoBehaviour403.int100) ? new byte[MonoBehaviour403.int2] : new byte[MonoBehaviour403.int3])));
			if (listOfbyteValue1.Count <= MonoBehaviour403.int2)
			{
				array = new byte[MonoBehaviour403.int1];
			}
			for (int i = 1; i < array.Length; i++)
			{
				array[i] = listOfbyteValue1[UnityEngine.Random.Range(MonoBehaviour403.int0, listOfbyteValue1.Count)];
				listOfbyteValue1.Remove(array[i]);
			}
			Method02696().Method01184("price_amount_micros", PhotonTargets.Others, array);
		}
	}

	private void Method02914()
	{
		for (int i = MonoBehaviour403.int0; i < arrayOfGameObject1.Length; i++)
		{
			arrayOfGameObject1[i].SetActive(true);
			arrayOfGameObject1[i].GetComponent<Renderer>().material = material4;
		}
	}
}
