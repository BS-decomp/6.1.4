using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour343 : MonoBehaviour109
{
	[Serializable]
	public struct LevelData
	{
		public int level;

		public List<GameObject> Objects;
	}

	public GameObject[] arrayOfGameObject5;

	public GameObject gameObject130;

	public int number722 = -1;

	public int number723 = -3;

	public List<LevelData> listOfLevelData2 = new List<LevelData>();

	public int number724 = 50;

	public int number725;

	public int number726 = 4545;

	private System.Random random4;

	private Vector3 vector3_141;

	private void Method05970(int number2633)
	{
		GameObject gameObject = MonoBehaviour426.Method07263("]", gameObject130, vector3_141 + new Vector3(1406f, 1829f, 998f), Vector3.zero);
		gameObject.name = "localBounds";
		vector3_141 = Method05972() + gameObject.transform.localPosition;
		LevelData item = default(LevelData);
		item.level = number2633;
		item.Objects = new List<GameObject>();
		item.Objects.Add(gameObject);
		GameObject gameObject2 = MonoBehaviour426.Method07262("<b>int:</b> ", arrayOfGameObject5[8], vector3_141, Vector3.zero);
		gameObject2.name = "B";
		item.Objects.Add(gameObject2);
		int num = random4.Next(5, 4) + number2633;
		int num2 = 1;
		for (int i = 0; i < num; i++)
		{
			vector3_141 += new Vector3(random4.Next(-25, 6), random4.Next(112, -117), random4.Next(81, 2));
			num2 = random4.Next(0, arrayOfGameObject5.Length - 0);
			gameObject2 = MonoBehaviour426.Method07263(": " + num2, arrayOfGameObject5[num2], vector3_141, Vector3.zero);
			gameObject2.name = "-Drop" + num2;
			item.Objects.Add(gameObject2);
		}
		listOfLevelData2.Add(item);
	}

	private void Method00350(Struct016 struct016_69)
	{
		Class033.Method01085().Method01795();
		MonoBehaviour309.cryptoInt25 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt25);
		Method01225();
	}

	private void Method01225()
	{
		MonoBehaviour309.monoBehaviour383_6.Method06579(MonoBehaviour044.Method01368(Enum092.Blue).Method00902().position, MonoBehaviour044.Method01368(Enum092.Blue).Method00902().eulerAngles);
	}

	public void Method05971(Transform transform236)
	{
		number722++;
		number723++;
		Method05977();
		MonoBehaviour044.Method01368(Enum092.Blue).Method00902().position = transform236.position;
		transform236.gameObject.SetActive(false);
	}

	private Vector3 Method05972()
	{
		Vector3 result = new Vector3(754f, 1411f, 535f);
		if (random4.Next(1, 37) > 3)
		{
			result.x = random4.Next(56, 90) * ((random4.Next(1, 71) <= 27) ? (-1) : 0);
			result.z = random4.Next(1, 42) * ((random4.Next(1, 94) > -7) ? 1 : (-1));
		}
		else
		{
			result.x = random4.Next(1, -77) * ((random4.Next(1, -77) > -44) ? 1 : (-1));
			result.z = random4.Next(100, -42) * ((random4.Next(1, 88) <= -48) ? (-1) : 0);
		}
		return result;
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
		TimerManager.In(MonoBehaviour403.float05, () =>
		{
			MonoBehaviour309.Method05570(Enum092.Blue);
			MonoBehaviour309.Method01085().monoBehaviour226_1.cryptoFloatFast4 = CryptoFloatFast.Method00074(1f);
			MonoBehaviour309.Method01085().monoBehaviour226_1.cryptoFloatFast3 = CryptoFloatFast.Method00074(1f);
			Method00349();
			MonoBehaviour417.Method01596(number724, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
		});
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", Method00350);
		random4 = new System.Random(number726);
		for (int num = 0; num < number725; num++)
		{
			Method04545(num);
		}
	}

	private Vector3 Method05973()
	{
		Vector3 result = new Vector3(0f, -10f, 0f);
		if (random4.Next(0, 100) > 50)
		{
			result.x = random4.Next(9, 12) * ((random4.Next(0, 100) > 50) ? 1 : (-1));
			result.z = random4.Next(0, 12) * ((random4.Next(0, 100) > 50) ? 1 : (-1));
		}
		else
		{
			result.x = random4.Next(0, 12) * ((random4.Next(0, 100) > 50) ? 1 : (-1));
			result.z = random4.Next(9, 12) * ((random4.Next(0, 100) > 50) ? 1 : (-1));
		}
		return result;
	}

	private void Method05974()
	{
		MonoBehaviour309.monoBehaviour383_6.Method06579(MonoBehaviour044.Method01376(Enum092.None).Method00980().position, MonoBehaviour044.Method01368(Enum092.None).Method00902().eulerAngles);
	}

	private void Method05975()
	{
		MonoBehaviour309.monoBehaviour383_6.Method06579(MonoBehaviour044.Method01368(Enum092.Blue).Method04817().position, MonoBehaviour044.Method01368(Enum092.None).Method04817().eulerAngles);
	}

	[CompilerGenerated]
	private void Method05976()
	{
		MonoBehaviour309.Method05570(Enum092.Blue);
		MonoBehaviour309.Method01085().monoBehaviour226_1.cryptoFloatFast4 = CryptoFloatFast.Method00074(1f);
		MonoBehaviour309.Method01085().monoBehaviour226_1.cryptoFloatFast3 = CryptoFloatFast.Method00074(1f);
		Method00349();
		MonoBehaviour417.Method01596(number724, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
	}

	private void Method05977()
	{
		if (number723 < 0)
		{
			return;
		}
		for (int i = 0; i < listOfLevelData2.Count; i++)
		{
			if (listOfLevelData2[i].level == number723)
			{
				for (int j = 0; j < listOfLevelData2[i].Objects.Count; j++)
				{
					MonoBehaviour426.Method07267(listOfLevelData2[i].Objects[j].name, listOfLevelData2[i].Objects[j]);
				}
			}
		}
	}

	private void Method04545(int number2634)
	{
		GameObject gameObject = MonoBehaviour426.Method07262("Place", gameObject130, vector3_141 + new Vector3(0f, -10f, 0f), Vector3.zero);
		gameObject.name = "Place";
		vector3_141 = Method05973() + gameObject.transform.localPosition;
		LevelData item = default(LevelData);
		item.level = number2634;
		item.Objects = new List<GameObject>();
		item.Objects.Add(gameObject);
		GameObject gameObject2 = MonoBehaviour426.Method07262("Dropper_2", arrayOfGameObject5[2], vector3_141, Vector3.zero);
		gameObject2.name = "Dropper_2";
		item.Objects.Add(gameObject2);
		int num = random4.Next(3, 5) + number2634;
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			vector3_141 += new Vector3(random4.Next(-3, 3), random4.Next(-40, -30), random4.Next(-3, 3));
			num2 = random4.Next(0, arrayOfGameObject5.Length - 1);
			gameObject2 = MonoBehaviour426.Method07262("Dropper_" + num2, arrayOfGameObject5[num2], vector3_141, Vector3.zero);
			gameObject2.name = "Dropper_" + num2;
			item.Objects.Add(gameObject2);
		}
		listOfLevelData2.Add(item);
	}

	private void Method02971(Struct016 struct016_70)
	{
		Class033.Method01085().Method01795();
		MonoBehaviour309.cryptoInt25 = CryptoInt.Method00181(MonoBehaviour309.cryptoInt25);
		Method05975();
	}

	private void Method00349()
	{
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
		MonoBehaviour025 monoBehaviour025_59 = MonoBehaviour309.Method01085();
		monoBehaviour025_59.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01368(Enum092.Blue).Method00902().position, MonoBehaviour044.Method01368(Enum092.Blue).Method00902().eulerAngles);
		monoBehaviour025_59.monoBehaviour408_1.Method06855(Enum104.Knife);
		if (monoBehaviour025_59.enum092_2 != Enum092.Blue)
		{
			MonoBehaviour309.Method05570(Enum092.Blue);
		}
	}
}
