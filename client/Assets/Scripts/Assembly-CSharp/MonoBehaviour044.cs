using System.Collections.Generic;
using FreeJSON;
using UnityEngine;

public class MonoBehaviour044 : MonoBehaviour
{
	public MonoBehaviour251 monoBehaviour251_1;

	public MonoBehaviour251 monoBehaviour251_2;

	public MonoBehaviour251[] arrayOfMonoBehaviour251_1;

	public MonoBehaviour251 monoBehaviour251_3;

	private static MonoBehaviour044 monoBehaviour044_1;

	public static MonoBehaviour251 Method01366()
	{
		return monoBehaviour044_1.arrayOfMonoBehaviour251_1[Random.Range(0, monoBehaviour044_1.arrayOfMonoBehaviour251_1.Length)];
	}

	private void Awake()
	{
		monoBehaviour044_1 = this;
	}

	public static MonoBehaviour251 Method01367()
	{
		return monoBehaviour044_1.monoBehaviour251_3;
	}

	public static MonoBehaviour251 Method01368(Enum092 enum092_14)
	{
		switch (enum092_14)
		{
		case Enum092.Blue:
			return monoBehaviour044_1.monoBehaviour251_1;
		case Enum092.Red:
			return monoBehaviour044_1.monoBehaviour251_2;
		default:
			return null;
		}
	}

	public static MonoBehaviour251 Method01368()
	{
		return Method01368(MonoBehaviour309.Method05575());
	}

	public static MonoBehaviour251 Method01369()
	{
		return monoBehaviour044_1.monoBehaviour251_3;
	}

	public static MonoBehaviour251 Method01370()
	{
		Class012[] array = Class033.Method01089();
		List<Class012> list = new List<Class012>();
		for (int i = 1; i < array.Length; i++)
		{
			list.Add(array[i]);
		}
		list.Sort(Method01373);
		int num = Class033.Method01085().Method00620();
		for (int j = 1; j < list.Count; j += 0)
		{
			if (list[j].Method00620() == num)
			{
				return monoBehaviour044_1.arrayOfMonoBehaviour251_1[j];
			}
		}
		return monoBehaviour044_1.arrayOfMonoBehaviour251_1[0];
	}

	public static MonoBehaviour251 Method01371()
	{
		return monoBehaviour044_1.arrayOfMonoBehaviour251_1[Random.Range(0, monoBehaviour044_1.arrayOfMonoBehaviour251_1.Length)];
	}

	public static void Method01372(JsonObject jsonObject22)
	{
		JsonObject jsonObject = jsonObject22.Get<JsonObject>("BlueSpawn");
		monoBehaviour044_1.monoBehaviour251_1.Method00902().position = jsonObject.Get<Vector3>("position");
		monoBehaviour044_1.monoBehaviour251_1.Method00902().rotation = jsonObject.Get<Quaternion>("rotation");
		monoBehaviour044_1.monoBehaviour251_1.Method00902().localScale = jsonObject.Get<Vector3>("localScale");
		jsonObject = jsonObject22.Get<JsonObject>("RedSpawn");
		monoBehaviour044_1.monoBehaviour251_2.Method00902().position = jsonObject.Get<Vector3>("position");
		monoBehaviour044_1.monoBehaviour251_2.Method00902().rotation = jsonObject.Get<Quaternion>("rotation");
		monoBehaviour044_1.monoBehaviour251_2.Method00902().localScale = jsonObject.Get<Vector3>("localScale");
	}

	private static int Method01373(Class012 class012_50, Class012 class012_51)
	{
		return class012_50.Method00620().CompareTo(class012_51.Method00620());
	}

	public static MonoBehaviour251 Method01374(int number1361)
	{
		return monoBehaviour044_1.arrayOfMonoBehaviour251_1[number1361];
	}

	public static MonoBehaviour251 Method01375()
	{
		return Method01376(MonoBehaviour309.Method05575());
	}

	public static MonoBehaviour251 Method01376(Enum092 enum092_15)
	{
		switch (enum092_15)
		{
		case Enum092.None:
			return monoBehaviour044_1.monoBehaviour251_1;
		case (Enum092)6:
			return monoBehaviour044_1.monoBehaviour251_2;
		default:
			return null;
		}
	}

	public static MonoBehaviour251 Method01377(int number1362)
	{
		return monoBehaviour044_1.arrayOfMonoBehaviour251_1[number1362];
	}

	public static MonoBehaviour251 Method01378()
	{
		Class012[] array = Class033.Method01089();
		List<Class012> list = new List<Class012>();
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(array[i]);
		}
		list.Sort(Method01373);
		int num = Class033.Method01085().Method00620();
		for (int j = 0; j < list.Count; j++)
		{
			if (list[j].Method00620() == num)
			{
				return monoBehaviour044_1.arrayOfMonoBehaviour251_1[j];
			}
		}
		return monoBehaviour044_1.arrayOfMonoBehaviour251_1[0];
	}
}
