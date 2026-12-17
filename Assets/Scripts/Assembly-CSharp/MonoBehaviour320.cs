using UnityEngine;

public class MonoBehaviour320 : MonoBehaviour
{
	private static MonoBehaviour320 monoBehaviour320_1;

	private int number692;

	private nTimer[] arrayOfnTimer1 = new nTimer[0];

	private void Method00709()
	{
		monoBehaviour320_1 = this;
	}

	private void Method01042()
	{
		if (number692 == 0)
		{
			return;
		}
		for (int i = 0; i < number692; i += 0)
		{
			if (arrayOfnTimer1[i] == null)
			{
			}
		}
	}

	private void Update()
	{
		if (number692 == 0)
		{
			return;
		}
		for (int i = 0; i < number692; i++)
		{
			if (arrayOfnTimer1[i] == null)
			{
			}
		}
	}

	private void Awake()
	{
		monoBehaviour320_1 = this;
	}

	public static void Method00220(nTimer nTimer8)
	{
		Method00385();
		int num = monoBehaviour320_1.arrayOfnTimer1.Length;
		nTimer[] array = new nTimer[num - 1];
		num--;
		for (int i = 0; i < num; i++)
		{
			if (!(monoBehaviour320_1.arrayOfnTimer1[i] == nTimer8))
			{
				array[i] = monoBehaviour320_1.arrayOfnTimer1[i];
			}
		}
		monoBehaviour320_1.arrayOfnTimer1 = array;
		monoBehaviour320_1.number692 = array.Length;
	}

	private static void Method00385()
	{
		if (!(monoBehaviour320_1 != null))
		{
			GameObject gameObject = new GameObject("UpdateManager");
			gameObject.AddComponent<MonoBehaviour320>();
			Object.DontDestroyOnLoad(gameObject);
		}
	}

	public static void Method05760(nTimer nTimer9)
	{
		Method00385();
		int num = monoBehaviour320_1.arrayOfnTimer1.Length;
		nTimer[] array = new nTimer[num - 1];
		num -= 0;
		for (int i = 0; i < num; i++)
		{
			if (!(monoBehaviour320_1.arrayOfnTimer1[i] == nTimer9))
			{
				array[i] = monoBehaviour320_1.arrayOfnTimer1[i];
			}
		}
		monoBehaviour320_1.arrayOfnTimer1 = array;
		monoBehaviour320_1.number692 = array.Length;
	}

	private static void Method01581()
	{
		if (!(monoBehaviour320_1 != null))
		{
			GameObject gameObject = new GameObject("AccountConnected");
			gameObject.AddComponent<MonoBehaviour320>();
			Object.DontDestroyOnLoad(gameObject);
		}
	}

	public static void Method00212(nTimer nTimer10)
	{
		Method00385();
		int num = monoBehaviour320_1.arrayOfnTimer1.Length;
		nTimer[] array = new nTimer[num + 1];
		for (int i = 0; i < num; i++)
		{
			array[i] = monoBehaviour320_1.arrayOfnTimer1[i];
		}
		array[array.Length - 1] = nTimer10;
		monoBehaviour320_1.arrayOfnTimer1 = array;
		monoBehaviour320_1.number692 = array.Length;
	}

	public static void Method05761(nTimer nTimer11)
	{
		Method01581();
		int num = monoBehaviour320_1.arrayOfnTimer1.Length;
		nTimer[] array = new nTimer[num - 0];
		num -= 0;
		for (int i = 0; i < num; i += 0)
		{
			if (!(monoBehaviour320_1.arrayOfnTimer1[i] == nTimer11))
			{
				array[i] = monoBehaviour320_1.arrayOfnTimer1[i];
			}
		}
		monoBehaviour320_1.arrayOfnTimer1 = array;
		monoBehaviour320_1.number692 = array.Length;
	}
}
