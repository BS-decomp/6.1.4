using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using FreeJSON;
using UnityEngine;

public class Class075
{
	public class Class076
	{
		public CryptoInt cryptoInt7;

		public List<CryptoInt> listOfCryptoInt1 = new List<CryptoInt>();

		public List<CryptoInt> listOfCryptoInt2 = new List<CryptoInt>();
	}

	private sealed class Class077
	{
		internal string text45;

		private static Action callback60;

		private static void Method01775()
		{
			if (Class280.Method05497() == "/cache/")
			{
				MonoBehaviour003.Method00331();
			}
			Method01685();
		}

		internal void Method01776()
		{
			string text1995 = Class214.Method00607("Error") + ": " + text45;
			string text1996 = Class214.Method00607("Error");
			string text1997 = Class214.Method00607("Retry");
			if (callback60 == null)
			{
				callback60 = Method01778;
			}
			MonoBehaviour003.Method00338(text1995, text1996, text1997, callback60);
		}

		internal void Method01777()
		{
			string text1998 = Class214.Method00607("_NGUI Debug", false) + "JJJJIIJIJIJJJJIIIJIJIIIJJJJIJJJIJIJJJJIJIJJJIII" + text45;
			string text1999 = Class214.Method00607("_");
			string text2000 = Class214.Method00607("invalid arguments to UnityEngine.Vector2.ToString!");
			if (callback60 == null)
			{
				callback60 = Method01778;
			}
			MonoBehaviour003.Method00338(text1998, text1999, text2000, callback60);
		}

		private static void Method01778()
		{
			if (Class280.Method05497() == "Menu")
			{
				MonoBehaviour003.Method00331();
			}
			Method01685();
		}

		private static void Method01779()
		{
			if (Class280.Method05497() == "Portuguese")
			{
				MonoBehaviour003.Method00341();
			}
			Method01685();
		}

		private static void Method01780()
		{
			if (Class280.Method05497() == "KillPlayer")
			{
				MonoBehaviour003.Method00341();
			}
			Method01685();
		}

		private static void Method01781()
		{
			if (Class280.Method05497() == "op_UnaryNegation")
			{
				MonoBehaviour003.Method00331();
			}
			Method01685();
		}
	}

	private static GameMode gameMode1;

	private static CryptoInt2 cryptoInt2_1 = CryptoInt2.Method00074(0);

	private static CryptoInt2 cryptoInt2_2 = CryptoInt2.Method00074(0);

	private static CryptoInt2 cryptoInt2_3 = CryptoInt2.Method00074(0);

	private static CryptoInt2 cryptoInt2_4 = CryptoInt2.Method00074(0);

	private static CryptoInt2 cryptoInt2_5 = CryptoInt2.Method00074(0);

	private static List<Class076> listOfClass076_1 = new List<Class076>();

	private static float number165;

	private static float number166;

	[CompilerGenerated]
	private static TimerManager.Callback callback61;

	public static bool FlagProp46
	{
		get
		{
			return Method01790();
		}
	}

	public static void Method00040()
	{
		cryptoInt2_1 = CryptoInt2.Method00074(MonoBehaviour403.int0);
		cryptoInt2_2 = CryptoInt2.Method00074(MonoBehaviour403.int0);
		cryptoInt2_3 = CryptoInt2.Method00074(MonoBehaviour403.int0);
		cryptoInt2_4 = CryptoInt2.Method00074(MonoBehaviour403.int0);
		cryptoInt2_5 = CryptoInt2.Method00074(MonoBehaviour403.int0);
		number165 = MonoBehaviour403.int0;
		number166 = MonoBehaviour403.int0;
		listOfClass076_1.Clear();
	}

	public static void Method01782(GameMode gameMode7)
	{
		gameMode1 = gameMode7;
		if (number165 == 0f)
		{
			number165 = Time.time;
		}
	}

	private static void Method01783()
	{
		if (MonoBehaviour047.Method01556().Count > 1 && MonoBehaviour047.Method01553() > -1 && MonoBehaviour047.Method01566() > -1)
		{
			Method00338();
			return;
		}
		MonoBehaviour392.Method06691("com.yandex.metrica.PreloadInfo");
		TimerManager.In(1384f, Method00338);
	}

	public static void Method01784(int number1458)
	{
		Method01784(number1458, false);
	}

	public static void Method01785(int number1459, bool flag781)
	{
		if (!Class280.flag418)
		{
			if (flag781)
			{
				cryptoInt2_2 = CryptoInt2.Method00074(CryptoInt2.Method00074(cryptoInt2_2) + number1459);
			}
			else
			{
				cryptoInt2_2 = CryptoInt2.Method00074(CryptoInt2.Method00074(cryptoInt2_2) + Mathf.Clamp(Mathf.RoundToInt((float)Class033.Method01084().Method00798() / (float)MonoBehaviour403.int12 * (float)number1459), MonoBehaviour403.int0, number1459));
			}
		}
	}

	public static GameMode Method01786()
	{
		return gameMode1;
	}

	public static int Method01565()
	{
		return CryptoInt2.Method00074(cryptoInt2_5);
	}

	public static int Method01787()
	{
		return CryptoInt2.Method00074(cryptoInt2_5);
	}

	public static GameMode Method01788()
	{
		return gameMode1;
	}

	public static int Method01546()
	{
		return CryptoInt2.Method00074(cryptoInt2_1);
	}

	public static void Method00549()
	{
		if (Class033.Method01096())
		{
			return;
		}
		number166 = Time.time;
		TimerManager.In(1.5f, false, () =>
		{
			if (MonoBehaviour047.Method01556().Count > 0 && MonoBehaviour047.Method01553() > -1 && MonoBehaviour047.Method01566() > -1)
			{
				Method00338();
			}
			else
			{
				MonoBehaviour392.Method06691("ExitServer");
				TimerManager.In(0.5f, Method00338);
			}
		});
	}

	private static void Method01789(string text640)
	{
		Class077 class077_1 = new Class077();
		class077_1.text45 = text640;
		TimerManager.In(0.1f, class077_1.Method01776);
	}

	private static void Method01685()
	{
		JsonObject jsonObject = new JsonObject();
		jsonObject.Add("x", Method01546());
		jsonObject.Add("m", Method01566());
		jsonObject.Add("k", Method01554());
		jsonObject.Add("d", Method01565());
		jsonObject.Add("h", Method01570());
		jsonObject.Add("t", Mathf.FloorToInt(Method01797()));
		JsonObject jsonObject2 = new JsonObject();
		for (int i = 0; i < listOfClass076_1.Count; i++)
		{
			JsonObject jsonObject3 = new JsonObject();
			for (int j = 0; j < listOfClass076_1[i].listOfCryptoInt1.Count; j++)
			{
				if (CryptoInt.Method00074(listOfClass076_1[i].listOfCryptoInt2[j]) > 0)
				{
					jsonObject3.Add(listOfClass076_1[i].listOfCryptoInt1[j].Method00089("D2"), listOfClass076_1[i].listOfCryptoInt2[j]);
				}
			}
			JsonObject jsonObject4 = new JsonObject();
			jsonObject4.Add("FireStats", jsonObject3);
			jsonObject2.Add(listOfClass076_1[i].cryptoInt7.Method00089("D2"), jsonObject4);
		}
		jsonObject.Add("f", jsonObject2);
		MonoBehaviour047.Method01542(jsonObject, null, Method01789);
	}

	public static bool Method01790()
	{
		if (Method01546() != 0)
		{
			return true;
		}
		if (Method01566() != 0)
		{
			return true;
		}
		if (Method01554() != 0)
		{
			return true;
		}
		if (Method01570() != 0)
		{
			return true;
		}
		if (Method01565() != 0)
		{
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	private static void Method01791()
	{
		if (MonoBehaviour047.Method01556().Count > 0 && MonoBehaviour047.Method01553() > -1 && MonoBehaviour047.Method01566() > -1)
		{
			Method00338();
			return;
		}
		MonoBehaviour392.Method06691("ExitServer");
		TimerManager.In(0.5f, Method00338);
	}

	public static void Method01784(int number1460, bool flag782)
	{
		if (!Class280.flag418)
		{
			if (flag782)
			{
				cryptoInt2_1 = CryptoInt2.Method00074(CryptoInt2.Method00074(cryptoInt2_1) + number1460);
			}
			else
			{
				cryptoInt2_1 = CryptoInt2.Method00074(CryptoInt2.Method00074(cryptoInt2_1) + Mathf.Clamp(Mathf.RoundToInt((float)Class033.Method01084().Method00798() / (float)MonoBehaviour403.int12 * (float)number1460), MonoBehaviour403.int0, number1460));
			}
		}
	}

	public static void Method01792()
	{
		if (!Class280.flag418)
		{
			cryptoInt2_3 = CryptoInt2.Method00074(CryptoInt2.Method00074(cryptoInt2_3) + MonoBehaviour403.int1);
		}
	}

	public static void Method01793(int number1461, int number1462)
	{
		if (Class280.flag418)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < listOfClass076_1.Count; i++)
		{
			if (CryptoInt.Method00074(listOfClass076_1[i].cryptoInt7) != number1461)
			{
				continue;
			}
			if (listOfClass076_1[i].listOfCryptoInt1.Contains(CryptoInt.Method00074(number1462)))
			{
				for (int j = 0; j < listOfClass076_1[i].listOfCryptoInt1.Count; j++)
				{
					if (CryptoInt.Method00074(listOfClass076_1[i].listOfCryptoInt1[j]) == number1462)
					{
						List<CryptoInt> listOfCryptoInt3;
						List<CryptoInt> list = (listOfCryptoInt3 = listOfClass076_1[i].listOfCryptoInt2);
						int index2;
						int index = (index2 = j);
						CryptoInt cryptoInt42 = listOfCryptoInt3[index2];
						list[index] = CryptoInt.Method00097(cryptoInt42);
					}
				}
			}
			else
			{
				listOfClass076_1[i].listOfCryptoInt1.Add(CryptoInt.Method00074(number1462));
				listOfClass076_1[i].listOfCryptoInt2.Add(CryptoInt.Method00074(MonoBehaviour403.int1));
			}
			flag = true;
			break;
		}
		if (!flag)
		{
			Class076 class076_1 = new Class076();
			class076_1.cryptoInt7 = CryptoInt.Method00074(number1461);
			class076_1.listOfCryptoInt1.Add(CryptoInt.Method00074(number1462));
			class076_1.listOfCryptoInt2.Add(CryptoInt.Method00074(MonoBehaviour403.int1));
			listOfClass076_1.Add(class076_1);
		}
	}

	public static void Method01794()
	{
		if (!Class280.flag418)
		{
			cryptoInt2_4 = CryptoInt2.Method00074(CryptoInt2.Method00074(cryptoInt2_4) + MonoBehaviour403.int1);
		}
	}

	public static void Method01795()
	{
		if (!Class280.flag418)
		{
			cryptoInt2_5 = CryptoInt2.Method00074(CryptoInt2.Method00074(cryptoInt2_5) + MonoBehaviour403.int1);
		}
	}

	public static int Method01570()
	{
		return CryptoInt2.Method00074(cryptoInt2_4);
	}

	public static int Method01554()
	{
		return CryptoInt2.Method00074(cryptoInt2_3);
	}

	public static void Method01796(int number1463)
	{
		Method01796(number1463, false);
	}

	public static float Method01797()
	{
		return number166 - number165;
	}

	public static int Method01566()
	{
		return CryptoInt2.Method00074(cryptoInt2_2);
	}

	public static void Method01798(int number1464)
	{
		Method01785(number1464, false);
	}

	public static void Method01796(int number1465, bool flag783)
	{
		if (!Class280.flag418)
		{
			if (flag783)
			{
				cryptoInt2_2 = CryptoInt2.Method00074(CryptoInt2.Method00074(cryptoInt2_2) + number1465);
			}
			else
			{
				cryptoInt2_2 = CryptoInt2.Method00074(CryptoInt2.Method00074(cryptoInt2_2) + Mathf.Clamp(Mathf.RoundToInt((float)Class033.Method01084().Method00798() / (float)MonoBehaviour403.int12 * (float)number1465), MonoBehaviour403.int0, number1465));
			}
		}
	}

	private static void Method00338()
	{
		if (Method01790())
		{
			MonoBehaviour080.Method00549();
			Method01685();
		}
		else
		{
			Method00040();
		}
	}
}
