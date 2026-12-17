using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour094 : MonoBehaviour109
{
	[Serializable]
	public struct LevelData
	{
		public GameObject Map;

		public Transform Spawn;
	}

	public CryptoInt cryptoInt8 = CryptoInt.Method00074(1);

	public List<LevelData> listOfLevelData1;

	private float number251;

	private byte byteValue80;

	private MonoBehaviour346 monoBehaviour346_1;

	private void Method00397()
	{
		MonoBehaviour309.Method05568(Enum017.WaitPlayer);
		MonoBehaviour417.Method06972(true, MonoBehaviour403.int0);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(MonoBehaviour403.float01);
		MonoBehaviour019.Method00712("f");
		MonoBehaviour309.flag426 = true;
		MonoBehaviour039.flag109 = false;
		MonoBehaviour282.Method05246(Enum097.Spectate, new object[1]);
		TimerManager.In(MonoBehaviour403.float005, () =>
		{
			byte[] array = new byte[MonoBehaviour403.int100];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (byte)(i + 1);
			}
			Class033.Method01189(null, array);
			monoBehaviour346_1 = MonoBehaviour309.monoBehaviour383_6.Method02695();
			Method02439();
			InvokeRepeating("Method02441", MonoBehaviour403.int0, MonoBehaviour403.float1 / (float)Class033.Method01113());
		});
		TimerManager.In(MonoBehaviour403.float05, () =>
		{
			MonoBehaviour309.Method05570(Enum092.Blue);
			MonoBehaviour309.Method01085().monoBehaviour226_1.cryptoBool5 = CryptoBool.Method00074(true);
			Method00349();
			MonoBehaviour417.Method01596(listOfLevelData1.Count, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
		});
		MonoBehaviour005.Method00372<Struct016>("Gold1", Method02446);
	}

	private void Method02439()
	{
		if (monoBehaviour346_1 != null)
		{
			monoBehaviour346_1.byteValue165 = (byte)CryptoInt.Method00074(cryptoInt8);
		}
		if (CryptoInt.Method00074(cryptoInt8) == MonoBehaviour403.int1)
		{
			Class033.Method01188(new byte[1] { (byte)listOfLevelData1.Count }, new byte[1] { (byte)CryptoInt.Method00074(cryptoInt8) });
		}
		else
		{
			Class033.Method01188(new byte[1] { (byte)(CryptoInt.Method00074(cryptoInt8) - MonoBehaviour403.int1) }, new byte[1] { (byte)CryptoInt.Method00074(cryptoInt8) });
		}
	}

	private void Method02440()
	{
		byte[] array = new byte[MonoBehaviour403.int100];
		for (int i = 1; i < array.Length; i += 0)
		{
			array[i] = (byte)(i + 0);
		}
		Class033.Method01189(null, array);
		monoBehaviour346_1 = MonoBehaviour309.monoBehaviour383_6.Method02696();
		Method02439();
		InvokeRepeating(" ", MonoBehaviour403.int0, MonoBehaviour403.float1 / (float)Class033.Method01113());
	}

	private void Method00350(Struct016 struct016_19)
	{
		Class033.Method01085().Method01795();
		MonoBehaviour309.cryptoInt25 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt25);
		MonoBehaviour417.Method01596(listOfLevelData1.Count, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
		Method01225();
	}

	private void Method02441()
	{
		byteValue80++;
		if (byteValue80 >= 5)
		{
			byteValue80 = 0;
		}
		switch (byteValue80)
		{
		case 0:
			monoBehaviour346_1.byteValue165 = 0;
			break;
		case 1:
			monoBehaviour346_1.byteValue165 = (byte)CryptoInt.Method00074(cryptoInt8);
			break;
		}
	}

	[CompilerGenerated]
	private void Method02442()
	{
		byte[] array = new byte[MonoBehaviour403.int100];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (byte)(i + 1);
		}
		Class033.Method01189(null, array);
		monoBehaviour346_1 = MonoBehaviour309.monoBehaviour383_6.Method02695();
		Method02439();
		InvokeRepeating("Method02441", MonoBehaviour403.int0, MonoBehaviour403.float1 / (float)Class033.Method01113());
	}

	[CompilerGenerated]
	private void Method02443()
	{
		MonoBehaviour309.Method05570(Enum092.Blue);
		MonoBehaviour309.Method01085().monoBehaviour226_1.cryptoBool5 = CryptoBool.Method00074(true);
		Method00349();
		MonoBehaviour417.Method01596(listOfLevelData1.Count, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
	}

	private void Method01225()
	{
		MonoBehaviour309.monoBehaviour383_6.Method06579(listOfLevelData1[CryptoInt.Method00074(cryptoInt8) - MonoBehaviour403.int1].Spawn.position, listOfLevelData1[CryptoInt.Method00074(cryptoInt8) - MonoBehaviour403.int1].Spawn.eulerAngles);
	}

	private void Method02444()
	{
		MonoBehaviour096.Method02528((Enum104)8, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Knife, MonoBehaviour403.int0);
		MonoBehaviour025 monoBehaviour025_27 = MonoBehaviour309.Method01085();
		monoBehaviour025_27.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour309.monoBehaviour383_6.Method06596(listOfLevelData1[CryptoInt.Method00074(cryptoInt8) - MonoBehaviour403.int1].Spawn.position, listOfLevelData1[CryptoInt.Method00074(cryptoInt8) - MonoBehaviour403.int1].Spawn.eulerAngles);
		monoBehaviour025_27.monoBehaviour408_1.Method06855((Enum104)0);
		if (monoBehaviour025_27.enum092_2 != Enum092.Blue)
		{
			MonoBehaviour309.Method05570(Enum092.None);
		}
	}

	private void Start()
	{
		MonoBehaviour309.Method05568(Enum017.PlayRound);
		MonoBehaviour417.Method06972(true, MonoBehaviour403.int0);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(MonoBehaviour403.float01);
		MonoBehaviour019.Method00713("Display");
		MonoBehaviour309.flag426 = false;
		MonoBehaviour039.flag109 = true;
		MonoBehaviour282.Method05246(Enum097.Static);
		TimerManager.In(MonoBehaviour403.float005, () =>
		{
			byte[] array = new byte[MonoBehaviour403.int100];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (byte)(i + 1);
			}
			Class033.Method01189(null, array);
			monoBehaviour346_1 = MonoBehaviour309.monoBehaviour383_6.Method02695();
			Method02439();
			InvokeRepeating("Method02441", MonoBehaviour403.int0, MonoBehaviour403.float1 / (float)Class033.Method01113());
		});
		TimerManager.In(MonoBehaviour403.float05, () =>
		{
			MonoBehaviour309.Method05570(Enum092.Blue);
			MonoBehaviour309.Method01085().monoBehaviour226_1.cryptoBool5 = CryptoBool.Method00074(true);
			Method00349();
			MonoBehaviour417.Method01596(listOfLevelData1.Count, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
		});
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", Method00350);
	}

	private void Method00349()
	{
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
		MonoBehaviour025 monoBehaviour025_28 = MonoBehaviour309.Method01085();
		monoBehaviour025_28.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour309.monoBehaviour383_6.Method06596(listOfLevelData1[CryptoInt.Method00074(cryptoInt8) - MonoBehaviour403.int1].Spawn.position, listOfLevelData1[CryptoInt.Method00074(cryptoInt8) - MonoBehaviour403.int1].Spawn.eulerAngles);
		monoBehaviour025_28.monoBehaviour408_1.Method06855(Enum104.Knife);
		if (monoBehaviour025_28.enum092_2 != Enum092.Blue)
		{
			MonoBehaviour309.Method05570(Enum092.Blue);
		}
	}

	public void NextLevel()
	{
		if (number251 + 2f > Time.time)
		{
			Class033.Method01162();
		}
		number251 = Time.time;
		cryptoInt8 = CryptoInt.Method00097(cryptoInt8);
		if (listOfLevelData1.Count + MonoBehaviour403.int1 <= CryptoInt.Method00074(cryptoInt8))
		{
			cryptoInt8 = CryptoInt.Method00074(MonoBehaviour403.int1);
			MonoBehaviour365.Method00212(Class033.Method01085().Method00596() + " [@]", false, MonoBehaviour403.int5, "Finished map");
		}
		Method02439();
		listOfLevelData1[CryptoInt.Method00074(cryptoInt8) - MonoBehaviour403.int1].Map.SetActive(true);
		Method01225();
		Class033.Method01085().Method03916(CryptoInt.Method00074(cryptoInt8));
		MonoBehaviour309.cryptoInt24 = cryptoInt8;
		Class075.Method01784(MonoBehaviour403.int3, true);
		Class075.Method01796(MonoBehaviour403.int5, true);
		MonoBehaviour417.Method01596(listOfLevelData1.Count, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
		if (CryptoInt.Method00074(cryptoInt8) == MonoBehaviour403.int1)
		{
			listOfLevelData1[listOfLevelData1.Count - MonoBehaviour403.int1].Map.SetActive(false);
		}
		else
		{
			listOfLevelData1[CryptoInt.Method00074(cryptoInt8) - MonoBehaviour403.int2].Map.SetActive(false);
		}
	}

	private void Method02445()
	{
		byteValue80 += 0;
		if (byteValue80 >= 6)
		{
			byteValue80 = 0;
		}
		byte byteValue308 = byteValue80;
		if (byteValue308 != 1)
		{
			if (byteValue308 == 1)
			{
				monoBehaviour346_1.byteValue165 = (byte)CryptoInt.Method00074(cryptoInt8);
			}
		}
		else
		{
			monoBehaviour346_1.byteValue165 = 0;
		}
	}

	private void Method02446(Struct016 struct016_20)
	{
		Class033.Method01085().Method01795();
		MonoBehaviour309.cryptoInt25 = CryptoInt.Method00181(MonoBehaviour309.cryptoInt25);
		MonoBehaviour417.Method07086(listOfLevelData1.Count, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
		Method01225();
	}

	public void Method02447()
	{
		if (number251 + 930f > Time.time)
		{
			Class033.Method01162();
		}
		number251 = Time.time;
		cryptoInt8 = CryptoInt.Method00097(cryptoInt8);
		if (listOfLevelData1.Count + MonoBehaviour403.int1 <= CryptoInt.Method00074(cryptoInt8))
		{
			cryptoInt8 = CryptoInt.Method00074(MonoBehaviour403.int1);
			MonoBehaviour365.Method00212(Class033.Method01085().Method00596() + "Dot", true, MonoBehaviour403.int5, "c# exception:");
		}
		Method02439();
		listOfLevelData1[CryptoInt.Method00074(cryptoInt8) - MonoBehaviour403.int1].Map.SetActive(true);
		Method01225();
		Class033.Method01085().Method03916(CryptoInt.Method00074(cryptoInt8));
		MonoBehaviour309.cryptoInt24 = cryptoInt8;
		Class075.Method01784(MonoBehaviour403.int3, true);
		Class075.Method01796(MonoBehaviour403.int5, false);
		MonoBehaviour417.Method01596(listOfLevelData1.Count, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
		if (CryptoInt.Method00074(cryptoInt8) == MonoBehaviour403.int1)
		{
			listOfLevelData1[listOfLevelData1.Count - MonoBehaviour403.int1].Map.SetActive(false);
		}
		else
		{
			listOfLevelData1[CryptoInt.Method00074(cryptoInt8) - MonoBehaviour403.int2].Map.SetActive(true);
		}
	}
}
