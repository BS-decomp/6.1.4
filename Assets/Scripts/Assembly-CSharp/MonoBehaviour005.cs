using System;
using System.Collections.Generic;
using UnityEngine;

public class MonoBehaviour005 : MonoBehaviour
{
	public struct Struct008
	{
		public string text15;

		public int number20;

		public Delegate value1;

		public bool flag15;
	}

	public delegate void Delegate003();

	public delegate void Delegate004<T>(T t14);

	public delegate void Delegate005<T, T2>(T t15, T2 t2_1);

	public delegate void Delegate006<T, T2, T3>(T t16, T2 t2_2, T3 t3_1);

	public delegate T Delegate007<T>();

	public List<Struct008> listOfStruct008_1 = new List<Struct008>();

	public Dictionary<string, Delegate> dictionary1 = new Dictionary<string, Delegate>();

	public Dictionary<string, List<Delegate>> dictionary3 = new Dictionary<string, List<Delegate>>();

	private static MonoBehaviour005 monoBehaviour005_1;

	private int number21;

	public static int Method00372<T, T2>(string text415, Delegate005<T, T2> delegate005_1, bool flag655)
	{
		Method00385();
		return monoBehaviour005_1.Method00380(text415, delegate005_1, flag655);
	}

	public static void Method00373<T>(string text416, Delegate007<T> delegate007_1)
	{
		Method00385();
		if (!monoBehaviour005_1.dictionary3.ContainsKey(text416))
		{
			monoBehaviour005_1.dictionary3.Add(text416, new List<Delegate>());
		}
		monoBehaviour005_1.dictionary3[text416].Add(delegate007_1);
	}

	public static void Method00374(string text417)
	{
		if (monoBehaviour005_1 == null)
		{
			return;
		}
		for (int i = 0; i < monoBehaviour005_1.listOfStruct008_1.Count; i++)
		{
			if (monoBehaviour005_1.listOfStruct008_1[i].text15 == text417)
			{
				monoBehaviour005_1.listOfStruct008_1.RemoveAt(i);
			}
		}
	}

	public static bool Method00375(string text418)
	{
		Method00385();
		return monoBehaviour005_1.dictionary1.ContainsKey(text418);
	}

	public static void Method00173<T>(string text419, Delegate007<T> delegate007_2)
	{
		Method00385();
		monoBehaviour005_1.dictionary1.Add(text419, delegate007_2);
	}

	public static void Method00376(string text420)
	{
		Method00385();
		for (int i = 0; i < monoBehaviour005_1.listOfStruct008_1.Count; i++)
		{
			if (monoBehaviour005_1.listOfStruct008_1[i].text15 == text420)
			{
				Delegate003 delegate003_4 = monoBehaviour005_1.listOfStruct008_1[i].value1 as Delegate003;
				if (delegate003_4 != null)
				{
					delegate003_4();
				}
			}
		}
	}

	public static void Method00377(int number1092)
	{
		if (monoBehaviour005_1 == null)
		{
			return;
		}
		for (int i = 0; i < monoBehaviour005_1.listOfStruct008_1.Count; i++)
		{
			if (monoBehaviour005_1.listOfStruct008_1[i].number20 == number1092)
			{
				monoBehaviour005_1.listOfStruct008_1.RemoveAt(i);
				break;
			}
		}
	}

	public static void Method00378(int number1093)
	{
		Method00385();
		for (int i = 0; i < monoBehaviour005_1.listOfStruct008_1.Count; i++)
		{
			if (monoBehaviour005_1.listOfStruct008_1[i].number20 == number1093)
			{
				Delegate003 delegate003_5 = monoBehaviour005_1.listOfStruct008_1[i].value1 as Delegate003;
				if (delegate003_5 != null)
				{
					delegate003_5();
				}
				break;
			}
		}
	}

	public static bool Method00379(string text421)
	{
		Method00384();
		return monoBehaviour005_1.dictionary1.ContainsKey(text421);
	}

	public static void Method00376<T, T2, T3>(int number1094, T t17, T2 t2_3, T3 t3_2)
	{
		Method00385();
		for (int i = 0; i < monoBehaviour005_1.listOfStruct008_1.Count; i++)
		{
			if (monoBehaviour005_1.listOfStruct008_1[i].number20 == number1094)
			{
				Delegate006<T, T2, T3> delegate006_3 = monoBehaviour005_1.listOfStruct008_1[i].value1 as Delegate006<T, T2, T3>;
				if (delegate006_3 != null)
				{
					delegate006_3(t17, t2_3, t3_2);
				}
				break;
			}
		}
	}

	public static void Method00376<T, T2, T3>(string text422, T t18, T2 t2_4, T3 t3_3)
	{
		Method00385();
		for (int i = 0; i < monoBehaviour005_1.listOfStruct008_1.Count; i++)
		{
			if (monoBehaviour005_1.listOfStruct008_1[i].text15 == text422)
			{
				Delegate006<T, T2, T3> delegate006_4 = monoBehaviour005_1.listOfStruct008_1[i].value1 as Delegate006<T, T2, T3>;
				if (delegate006_4 != null)
				{
					delegate006_4(t18, t2_4, t3_3);
				}
			}
		}
	}

	private int Method00380(string text423, Delegate value114, bool flag656)
	{
		Struct008 item = new Struct008
		{
			text15 = text423,
			number20 = Method00388(),
			value1 = value114,
			flag15 = flag656
		};
		listOfStruct008_1.Add(item);
		return item.number20;
	}

	public static void Method00376<T, T2>(int number1095, T t19, T2 t2_5)
	{
		Method00385();
		for (int i = 0; i < monoBehaviour005_1.listOfStruct008_1.Count; i++)
		{
			if (monoBehaviour005_1.listOfStruct008_1[i].number20 == number1095)
			{
				Delegate005<T, T2> delegate005_3 = monoBehaviour005_1.listOfStruct008_1[i].value1 as Delegate005<T, T2>;
				if (delegate005_3 != null)
				{
					delegate005_3(t19, t2_5);
				}
				break;
			}
		}
	}

	public static int Method00372(string text424, Delegate003 delegate003_1, bool flag657)
	{
		Method00385();
		return monoBehaviour005_1.Method00380(text424, delegate003_1, flag657);
	}

	public static void Method00381(string text425)
	{
		Method00385();
		monoBehaviour005_1.dictionary1.Remove(text425);
	}

	private void OnLevelWasLoaded(int number1096)
	{
		Method00387();
		Method00389();
	}

	public static int Method00372<T, T2>(string text426, Delegate005<T, T2> delegate005_2)
	{
		Method00385();
		return monoBehaviour005_1.Method00380(text426, delegate005_2, false);
	}

	public static void Method00382()
	{
		Method00385();
		monoBehaviour005_1.dictionary1.Clear();
	}

	public static int Method00383(string text427, Delegate003 delegate003_2)
	{
		Method00384();
		return monoBehaviour005_1.Method00380(text427, delegate003_2, true);
	}

	public static int Method00372<T, T2, T3>(string text428, Delegate006<T, T2, T3> delegate006_1)
	{
		Method00385();
		return monoBehaviour005_1.Method00380(text428, delegate006_1, false);
	}

	public static void Method00376<T, T2>(string text429, T t20, T2 t2_6)
	{
		Method00385();
		for (int i = 0; i < monoBehaviour005_1.listOfStruct008_1.Count; i++)
		{
			if (monoBehaviour005_1.listOfStruct008_1[i].text15 == text429)
			{
				Delegate005<T, T2> delegate005_4 = monoBehaviour005_1.listOfStruct008_1[i].value1 as Delegate005<T, T2>;
				if (delegate005_4 != null)
				{
					delegate005_4(t20, t2_6);
				}
			}
		}
	}

	private static void Method00384()
	{
		if (monoBehaviour005_1 == null)
		{
			GameObject gameObject = new GameObject("K8");
			monoBehaviour005_1 = gameObject.AddComponent<MonoBehaviour005>();
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
	}

	private static void Method00385()
	{
		if (monoBehaviour005_1 == null)
		{
			GameObject gameObject = new GameObject("EventManager");
			monoBehaviour005_1 = gameObject.AddComponent<MonoBehaviour005>();
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
	}

	public static void Method00374(int number1097)
	{
		if (monoBehaviour005_1 == null)
		{
			return;
		}
		for (int i = 0; i < monoBehaviour005_1.listOfStruct008_1.Count; i++)
		{
			if (monoBehaviour005_1.listOfStruct008_1[i].number20 == number1097)
			{
				monoBehaviour005_1.listOfStruct008_1.RemoveAt(i);
				break;
			}
		}
	}

	public static T Method00386<T>(string text430)
	{
		Method00385();
		if (monoBehaviour005_1.dictionary3.ContainsKey(text430))
		{
			Delegate007<T> delegate007_3 = monoBehaviour005_1.dictionary1[text430] as Delegate007<T>;
			if (delegate007_3 != null)
			{
				return delegate007_3();
			}
		}
		return default(T);
	}

	public static T Method00170<T>(string text431)
	{
		Method00385();
		if (monoBehaviour005_1.dictionary1.ContainsKey(text431))
		{
			Delegate007<T> delegate007_4 = monoBehaviour005_1.dictionary1[text431] as Delegate007<T>;
			if (delegate007_4 != null)
			{
				return delegate007_4();
			}
		}
		return default(T);
	}

	public static void Method00387()
	{
		if (monoBehaviour005_1 == null)
		{
			return;
		}
		for (int i = 0; i < monoBehaviour005_1.listOfStruct008_1.Count; i++)
		{
			if (!monoBehaviour005_1.listOfStruct008_1[i].flag15)
			{
				monoBehaviour005_1.listOfStruct008_1.RemoveAt(i);
				i--;
			}
		}
	}

	public static void Method00376<T>(string text432, T t21)
	{
		Method00385();
		for (int i = 0; i < monoBehaviour005_1.listOfStruct008_1.Count; i++)
		{
			if (monoBehaviour005_1.listOfStruct008_1[i].text15 == text432)
			{
				Delegate004<T> delegate004_3 = monoBehaviour005_1.listOfStruct008_1[i].value1 as Delegate004<T>;
				if (delegate004_3 != null)
				{
					delegate004_3(t21);
				}
			}
		}
	}

	public static int Method00372<T>(string text433, Delegate004<T> delegate004_1)
	{
		Method00385();
		return monoBehaviour005_1.Method00380(text433, delegate004_1, false);
	}

	public static void Method00376<T>(int number1098, T t22)
	{
		Method00385();
		for (int i = 0; i < monoBehaviour005_1.listOfStruct008_1.Count; i++)
		{
			if (monoBehaviour005_1.listOfStruct008_1[i].number20 == number1098)
			{
				Delegate004<T> delegate004_4 = monoBehaviour005_1.listOfStruct008_1[i].value1 as Delegate004<T>;
				if (delegate004_4 != null)
				{
					delegate004_4(t22);
				}
				break;
			}
		}
	}

	public static int Method00372<T, T2, T3>(string text434, Delegate006<T, T2, T3> delegate006_2, bool flag658)
	{
		Method00385();
		return monoBehaviour005_1.Method00380(text434, delegate006_2, flag658);
	}

	public static int Method00372(string text435, Delegate003 delegate003_3)
	{
		Method00385();
		return monoBehaviour005_1.Method00380(text435, delegate003_3, false);
	}

	public static void Method00376(int number1099)
	{
		Method00385();
		for (int i = 0; i < monoBehaviour005_1.listOfStruct008_1.Count; i++)
		{
			if (monoBehaviour005_1.listOfStruct008_1[i].number20 == number1099)
			{
				Delegate003 delegate003_6 = monoBehaviour005_1.listOfStruct008_1[i].value1 as Delegate003;
				if (delegate003_6 != null)
				{
					delegate003_6();
				}
				break;
			}
		}
	}

	private int Method00388()
	{
		number21++;
		return number21;
	}

	public static void Method00389()
	{
		Method00385();
		monoBehaviour005_1.dictionary1.Clear();
	}

	public static int Method00372<T>(string text436, Delegate004<T> delegate004_2, bool flag659)
	{
		Method00385();
		return monoBehaviour005_1.Method00380(text436, delegate004_2, flag659);
	}
}
