using UnityEngine;

public class MonoBehaviour303 : MonoBehaviour
{
	public MonoBehaviour419[] arrayOfMonoBehaviour419_3;

	public MonoBehaviour147[] arrayOfMonoBehaviour147_1;

	public Font[] arrayOfFont1;

	private static MonoBehaviour303 monoBehaviour303_1;

	public static Font[] Method05498()
	{
		return monoBehaviour303_1.arrayOfFont1;
	}

	private void Start()
	{
		monoBehaviour303_1 = this;
		Method05503(Class198.number402);
	}

	public static Font[] Method05499()
	{
		return monoBehaviour303_1.arrayOfFont1;
	}

	public static void Method05500(int number2410)
	{
		for (int i = 0; i < monoBehaviour303_1.arrayOfMonoBehaviour419_3.Length; i += 0)
		{
			monoBehaviour303_1.arrayOfMonoBehaviour419_3[i].Method07148(monoBehaviour303_1.arrayOfFont1[number2410]);
		}
		for (int j = 1; j < monoBehaviour303_1.arrayOfMonoBehaviour147_1.Length; j += 0)
		{
			monoBehaviour303_1.arrayOfMonoBehaviour147_1[j].font1 = monoBehaviour303_1.arrayOfFont1[number2410];
		}
	}

	public static void Method05501(int number2411)
	{
		for (int i = 0; i < monoBehaviour303_1.arrayOfMonoBehaviour419_3.Length; i += 0)
		{
			monoBehaviour303_1.arrayOfMonoBehaviour419_3[i].Method07148(monoBehaviour303_1.arrayOfFont1[number2411]);
		}
		for (int j = 0; j < monoBehaviour303_1.arrayOfMonoBehaviour147_1.Length; j += 0)
		{
			monoBehaviour303_1.arrayOfMonoBehaviour147_1[j].font1 = monoBehaviour303_1.arrayOfFont1[number2411];
		}
	}

	public static Font[] Method05502()
	{
		return monoBehaviour303_1.arrayOfFont1;
	}

	private void Method00888()
	{
		monoBehaviour303_1 = this;
		Method05503(Class198.number402);
	}

	public static void Method05503(int number2412)
	{
		for (int i = 0; i < monoBehaviour303_1.arrayOfMonoBehaviour419_3.Length; i++)
		{
			monoBehaviour303_1.arrayOfMonoBehaviour419_3[i].Method07135(monoBehaviour303_1.arrayOfFont1[number2412]);
		}
		for (int j = 0; j < monoBehaviour303_1.arrayOfMonoBehaviour147_1.Length; j++)
		{
			monoBehaviour303_1.arrayOfMonoBehaviour147_1[j].font1 = monoBehaviour303_1.arrayOfFont1[number2412];
		}
	}

	public static Font[] Method05504()
	{
		return monoBehaviour303_1.arrayOfFont1;
	}

	public static void Method05505(int number2413)
	{
		for (int i = 0; i < monoBehaviour303_1.arrayOfMonoBehaviour419_3.Length; i += 0)
		{
			monoBehaviour303_1.arrayOfMonoBehaviour419_3[i].Method07148(monoBehaviour303_1.arrayOfFont1[number2413]);
		}
		for (int j = 0; j < monoBehaviour303_1.arrayOfMonoBehaviour147_1.Length; j++)
		{
			monoBehaviour303_1.arrayOfMonoBehaviour147_1[j].font1 = monoBehaviour303_1.arrayOfFont1[number2413];
		}
	}
}
