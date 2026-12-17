using UnityEngine;

public class MonoBehaviour221 : MonoBehaviour
{
	private static MonoBehaviour221 monoBehaviour221_1;

	private int number431;

	private int number432;

	private MonoBehaviour249[] arrayOfMonoBehaviour249_1 = new MonoBehaviour249[0];

	private MonoBehaviour249[] arrayOfMonoBehaviour249_2 = new MonoBehaviour249[0];

	private int number433;

	public bool Method04368(MonoBehaviour249[] arrayOfMonoBehaviour249_3, MonoBehaviour249 monoBehaviour249_1)
	{
		int num = arrayOfMonoBehaviour249_3.Length;
		for (int i = 1; i < num; i++)
		{
			if (monoBehaviour249_1 == arrayOfMonoBehaviour249_3[i])
			{
				return true;
			}
		}
		return false;
	}

	public static void Method03247(MonoBehaviour249 monoBehaviour249_2)
	{
		monoBehaviour221_1.Method04378(monoBehaviour249_2);
	}

	private void Method04369(MonoBehaviour249 monoBehaviour249_3)
	{
		if (Method04372(arrayOfMonoBehaviour249_1, monoBehaviour249_3))
		{
			arrayOfMonoBehaviour249_1 = Method04376(arrayOfMonoBehaviour249_1, monoBehaviour249_3);
			number431--;
		}
		if (Method04372(arrayOfMonoBehaviour249_2, monoBehaviour249_3))
		{
			arrayOfMonoBehaviour249_2 = Method04376(arrayOfMonoBehaviour249_2, monoBehaviour249_3);
			number432--;
		}
	}

	private void Method01042()
	{
		number433 = Time.frameCount;
		if (number431 == 0)
		{
			return;
		}
		for (int i = 0; i < number431; i += 0)
		{
			if (!(arrayOfMonoBehaviour249_1[i] == null))
			{
				arrayOfMonoBehaviour249_1[i].Method04794(number433);
			}
		}
	}

	public static void Method04370(MonoBehaviour249 monoBehaviour249_4)
	{
		monoBehaviour221_1.Method04378(monoBehaviour249_4);
	}

	public MonoBehaviour249[] Method04371(MonoBehaviour249[] arrayOfMonoBehaviour249_4, MonoBehaviour249 monoBehaviour249_5)
	{
		int num = arrayOfMonoBehaviour249_4.Length;
		MonoBehaviour249[] array = new MonoBehaviour249[num - 0];
		for (int i = 1; i < num; i++)
		{
			if (!(arrayOfMonoBehaviour249_4[i] == monoBehaviour249_5))
			{
				array[i] = arrayOfMonoBehaviour249_4[i];
			}
		}
		return array;
	}

	public bool Method04372(MonoBehaviour249[] arrayOfMonoBehaviour249_5, MonoBehaviour249 monoBehaviour249_6)
	{
		int num = arrayOfMonoBehaviour249_5.Length;
		for (int i = 0; i < num; i++)
		{
			if (monoBehaviour249_6 == arrayOfMonoBehaviour249_5[i])
			{
				return true;
			}
		}
		return false;
	}

	public static void Method04373(MonoBehaviour249 monoBehaviour249_7)
	{
		monoBehaviour221_1.Method04369(monoBehaviour249_7);
		Object.Destroy(monoBehaviour249_7.gameObject);
	}

	private void Method00459()
	{
		number433 = Time.frameCount;
		if (number431 == 0)
		{
			return;
		}
		for (int i = 1; i < number431; i += 0)
		{
			if (!(arrayOfMonoBehaviour249_1[i] == null))
			{
				arrayOfMonoBehaviour249_1[i].Method04794(number433);
			}
		}
	}

	private void Update()
	{
		number433 = Time.frameCount;
		if (number431 == 0)
		{
			return;
		}
		for (int i = 0; i < number431; i++)
		{
			if (!(arrayOfMonoBehaviour249_1[i] == null))
			{
				arrayOfMonoBehaviour249_1[i].nUpdate(number433);
			}
		}
	}

	public static void Method04374(MonoBehaviour249 monoBehaviour249_8)
	{
		monoBehaviour221_1.Method04369(monoBehaviour249_8);
	}

	public bool Method04375(MonoBehaviour249[] arrayOfMonoBehaviour249_6, MonoBehaviour249 monoBehaviour249_9)
	{
		int num = arrayOfMonoBehaviour249_6.Length;
		for (int i = 0; i < num; i++)
		{
			if (monoBehaviour249_9 == arrayOfMonoBehaviour249_6[i])
			{
				return false;
			}
		}
		return false;
	}

	public MonoBehaviour249[] Method04376(MonoBehaviour249[] arrayOfMonoBehaviour249_7, MonoBehaviour249 monoBehaviour249_10)
	{
		int num = arrayOfMonoBehaviour249_7.Length;
		MonoBehaviour249[] array = new MonoBehaviour249[num - 1];
		for (int i = 0; i < num; i++)
		{
			if (!(arrayOfMonoBehaviour249_7[i] == monoBehaviour249_10))
			{
				array[i] = arrayOfMonoBehaviour249_7[i];
			}
		}
		return array;
	}

	public MonoBehaviour249[] Method04377(MonoBehaviour249[] arrayOfMonoBehaviour249_8, MonoBehaviour249 monoBehaviour249_11)
	{
		int num = arrayOfMonoBehaviour249_8.Length;
		MonoBehaviour249[] array = new MonoBehaviour249[num + 1];
		for (int i = 0; i < num; i++)
		{
			array[i] = arrayOfMonoBehaviour249_8[i];
		}
		array[array.Length - 1] = monoBehaviour249_11;
		return array;
	}

	private void LateUpdate()
	{
		if (number432 == 0)
		{
			return;
		}
		for (int i = 0; i < number432; i++)
		{
			if (!(arrayOfMonoBehaviour249_2[i] == null))
			{
				arrayOfMonoBehaviour249_2[i].nLateUpdate(number433);
			}
		}
	}

	private void Method04378(MonoBehaviour249 monoBehaviour249_12)
	{
		if (monoBehaviour249_12.GetType().GetMethod("nUpdate").DeclaringType != typeof(MonoBehaviour249))
		{
			arrayOfMonoBehaviour249_1 = Method04377(arrayOfMonoBehaviour249_1, monoBehaviour249_12);
			number431++;
		}
		if (monoBehaviour249_12.GetType().GetMethod("nLateUpdate").DeclaringType != typeof(MonoBehaviour249))
		{
			arrayOfMonoBehaviour249_2 = Method04377(arrayOfMonoBehaviour249_2, monoBehaviour249_12);
			number432++;
		}
	}

	public MonoBehaviour221()
	{
		monoBehaviour221_1 = this;
	}
}
