using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour407 : MonoBehaviour109
{
	[Serializable]
	public struct LevelData
	{
		public GameObject Map;

		public Transform Spawn;
	}

	public CryptoInt cryptoInt33 = CryptoInt.Method00074(1);

	public List<LevelData> listOfLevelData3;

	private float number876;

	private byte byteValue177;

	private MonoBehaviour346 monoBehaviour346_6;

	private void Method02441()
	{
		byteValue177++;
		if (byteValue177 >= 5)
		{
			byteValue177 = 0;
		}
		switch (byteValue177)
		{
		case 0:
			monoBehaviour346_6.byteValue165 = 0;
			break;
		case 1:
			monoBehaviour346_6.byteValue165 = (byte)CryptoInt.Method00074(cryptoInt33);
			break;
		}
	}

	public void Method05971()
	{
		if (number876 + 2f > Time.time)
		{
			Class033.Method01162();
		}
		number876 = Time.time;
		cryptoInt33 = CryptoInt.Method00097(cryptoInt33);
		if (listOfLevelData3.Count + MonoBehaviour403.int1 <= CryptoInt.Method00074(cryptoInt33))
		{
			cryptoInt33 = CryptoInt.Method00074(MonoBehaviour403.int1);
			MonoBehaviour365.Method00212(Class033.Method01085().Method00596() + " [@]", false, MonoBehaviour403.int5, "Finished map");
		}
		Method02439();
		listOfLevelData3[CryptoInt.Method00074(cryptoInt33) - MonoBehaviour403.int1].Map.SetActive(true);
		Method01225();
		Class033.Method01085().Method03916(CryptoInt.Method00074(cryptoInt33));
		MonoBehaviour309.cryptoInt24 = cryptoInt33;
		Class075.Method01784(MonoBehaviour403.int3);
		Class075.Method01796(MonoBehaviour403.int5);
		MonoBehaviour417.Method01596(listOfLevelData3.Count, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
		if (CryptoInt.Method00074(cryptoInt33) == MonoBehaviour403.int1)
		{
			listOfLevelData3[listOfLevelData3.Count - MonoBehaviour403.int1].Map.SetActive(false);
		}
		else
		{
			listOfLevelData3[CryptoInt.Method00074(cryptoInt33) - MonoBehaviour403.int2].Map.SetActive(false);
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
			monoBehaviour346_6 = MonoBehaviour309.monoBehaviour383_6.Method02695();
			Method02439();
			InvokeRepeating("Method02441", MonoBehaviour403.int0, MonoBehaviour403.float1 / (float)Class033.Method01113());
		});
		TimerManager.In(MonoBehaviour403.float05, () =>
		{
			MonoBehaviour309.Method05570(Enum092.Blue);
			MonoBehaviour309.Method01085().monoBehaviour226_1.cryptoBool5 = CryptoBool.Method00074(true);
			Method00349();
			MonoBehaviour417.Method01596(listOfLevelData3.Count, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
		});
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", Method00350);
	}

	private void Method02439()
	{
		if (monoBehaviour346_6 != null)
		{
			monoBehaviour346_6.byteValue165 = (byte)CryptoInt.Method00074(cryptoInt33);
		}
		if (CryptoInt.Method00074(cryptoInt33) == MonoBehaviour403.int1)
		{
			Class033.Method01188(new byte[1] { (byte)listOfLevelData3.Count }, new byte[1] { (byte)CryptoInt.Method00074(cryptoInt33) });
		}
		else
		{
			Class033.Method01188(new byte[1] { (byte)(CryptoInt.Method00074(cryptoInt33) - MonoBehaviour403.int1) }, new byte[1] { (byte)CryptoInt.Method00074(cryptoInt33) });
		}
	}

	private void Method06812()
	{
		MonoBehaviour309.monoBehaviour383_6.Method06579(listOfLevelData3[CryptoInt.Method00074(cryptoInt33) - MonoBehaviour403.int1].Spawn.position, listOfLevelData3[CryptoInt.Method00074(cryptoInt33) - MonoBehaviour403.int1].Spawn.eulerAngles);
	}

	private void Method05975()
	{
		MonoBehaviour309.monoBehaviour383_6.Method06579(listOfLevelData3[CryptoInt.Method00074(cryptoInt33) - MonoBehaviour403.int1].Spawn.position, listOfLevelData3[CryptoInt.Method00074(cryptoInt33) - MonoBehaviour403.int1].Spawn.eulerAngles);
	}

	[CompilerGenerated]
	private void Method06813()
	{
		MonoBehaviour309.Method05570(Enum092.Blue);
		MonoBehaviour309.Method01085().monoBehaviour226_1.cryptoBool5 = CryptoBool.Method00074(true);
		Method00349();
		MonoBehaviour417.Method01596(listOfLevelData3.Count, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
	}

	private void Method00349()
	{
		MonoBehaviour096.Method02528(Enum104.Knife, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int2);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
		MonoBehaviour025 monoBehaviour025_64 = MonoBehaviour309.Method01085();
		monoBehaviour025_64.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour309.monoBehaviour383_6.Method06596(listOfLevelData3[CryptoInt.Method00074(cryptoInt33) - MonoBehaviour403.int1].Spawn.position, listOfLevelData3[CryptoInt.Method00074(cryptoInt33) - MonoBehaviour403.int1].Spawn.eulerAngles);
		monoBehaviour025_64.monoBehaviour408_1.Method06855(Enum104.Pistol);
		if (monoBehaviour025_64.enum092_2 != Enum092.Blue)
		{
			MonoBehaviour309.Method05570(Enum092.Blue);
		}
	}

	[CompilerGenerated]
	private void Method06814()
	{
		byte[] array = new byte[MonoBehaviour403.int100];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (byte)(i + 1);
		}
		Class033.Method01189(null, array);
		monoBehaviour346_6 = MonoBehaviour309.monoBehaviour383_6.Method02695();
		Method02439();
		InvokeRepeating("Method02441", MonoBehaviour403.int0, MonoBehaviour403.float1 / (float)Class033.Method01113());
	}

	private void Method06815()
	{
		MonoBehaviour309.monoBehaviour383_6.Method06579(listOfLevelData3[CryptoInt.Method00074(cryptoInt33) - MonoBehaviour403.int1].Spawn.position, listOfLevelData3[CryptoInt.Method00074(cryptoInt33) - MonoBehaviour403.int1].Spawn.eulerAngles);
	}

	private void Method00350(Struct016 struct016_84)
	{
		Class033.Method01085().Method01795();
		MonoBehaviour309.cryptoInt25 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt25);
		MonoBehaviour417.Method01596(listOfLevelData3.Count, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
		Method01225();
	}

	public void Method02447()
	{
		if (number876 + 1540f > Time.time)
		{
			Class033.Method01162();
		}
		number876 = Time.time;
		cryptoInt33 = CryptoInt.Method00182(cryptoInt33);
		if (listOfLevelData3.Count + MonoBehaviour403.int1 <= CryptoInt.Method00074(cryptoInt33))
		{
			cryptoInt33 = CryptoInt.Method00074(MonoBehaviour403.int1);
			MonoBehaviour365.Method00212(Class033.Method01085().Method00596() + "__b", false, MonoBehaviour403.int5, "Q/geMrc9lIYiIKciet1W/w==");
		}
		Method02439();
		listOfLevelData3[CryptoInt.Method00074(cryptoInt33) - MonoBehaviour403.int1].Map.SetActive(true);
		Method06812();
		Class033.Method01085().Method03916(CryptoInt.Method00074(cryptoInt33));
		MonoBehaviour309.cryptoInt24 = cryptoInt33;
		Class075.Method01784(MonoBehaviour403.int3);
		Class075.Method01796(MonoBehaviour403.int5);
		MonoBehaviour417.Method01596(listOfLevelData3.Count, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
		if (CryptoInt.Method00074(cryptoInt33) == MonoBehaviour403.int1)
		{
			listOfLevelData3[listOfLevelData3.Count - MonoBehaviour403.int1].Map.SetActive(true);
		}
		else
		{
			listOfLevelData3[CryptoInt.Method00074(cryptoInt33) - MonoBehaviour403.int2].Map.SetActive(true);
		}
	}

	private void Method02302()
	{
		MonoBehaviour096.Method02528(Enum104.Knife, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528((Enum104)4, MonoBehaviour403.int2);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
		MonoBehaviour025 monoBehaviour025_65 = MonoBehaviour309.Method01085();
		monoBehaviour025_65.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05241(Enum097.Dead, new object[1]);
		MonoBehaviour309.monoBehaviour383_6.Method06596(listOfLevelData3[CryptoInt.Method00074(cryptoInt33) - MonoBehaviour403.int1].Spawn.position, listOfLevelData3[CryptoInt.Method00074(cryptoInt33) - MonoBehaviour403.int1].Spawn.eulerAngles);
		monoBehaviour025_65.monoBehaviour408_1.Method06855((Enum104)5);
		if (monoBehaviour025_65.enum092_2 != Enum092.None)
		{
			MonoBehaviour309.Method05570(Enum092.None);
		}
	}

	private void Method01225()
	{
		MonoBehaviour309.monoBehaviour383_6.Method06579(listOfLevelData3[CryptoInt.Method00074(cryptoInt33) - MonoBehaviour403.int1].Spawn.position, listOfLevelData3[CryptoInt.Method00074(cryptoInt33) - MonoBehaviour403.int1].Spawn.eulerAngles);
	}
}
