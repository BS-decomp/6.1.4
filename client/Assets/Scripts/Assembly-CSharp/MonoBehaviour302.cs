using UnityEngine;

public class MonoBehaviour302 : MonoBehaviour
{
	public MonoBehaviour419 monoBehaviour419_140;

	public MonoBehaviour183 monoBehaviour183_60;

	private Color color36 = new Color(0f, 0f, 0f, 0.705f);

	private Color color37 = new Color(1f, 0f, 0f, 0.705f);

	private static MonoBehaviour302 monoBehaviour302_1;

	public static void Method00488(int number2395, int number2396)
	{
		Method00488(number2395, number2396, false, -1);
	}

	public static void Method05480(int number2397, int number2398, bool flag1155, int number2399)
	{
		Class078.Method01810("Display");
		if (number2398 == -1)
		{
			monoBehaviour302_1.monoBehaviour419_140.Method03820("Reload");
			monoBehaviour302_1.monoBehaviour183_60.Method00901().SetActive(true);
		}
		else
		{
			if (!monoBehaviour302_1.monoBehaviour183_60.Method00901().activeSelf)
			{
				monoBehaviour302_1.monoBehaviour183_60.Method00901().SetActive(false);
			}
			monoBehaviour302_1.monoBehaviour183_60.Method02946(((number2397 > number2399 || number2398 == 0) && number2398 != 0) ? monoBehaviour302_1.color36 : monoBehaviour302_1.color37);
			if (flag1155)
			{
				monoBehaviour302_1.monoBehaviour419_140.Method03820(Class137.Method00607(number2397) + "y");
			}
			else
			{
				monoBehaviour302_1.monoBehaviour419_140.Method03820(Class137.Method00607(number2397) + "4" + Class137.Method00607(number2398));
			}
		}
		Class078.Method01811();
	}

	public static void Method05481(int number2400, int number2401)
	{
		Method05480(number2400, number2401, false, -1);
	}

	public static void Method05482(int number2402, int number2403, bool flag1156, int number2404)
	{
		Class078.Method01810("StopCoroutine");
		if (number2403 == -1)
		{
			monoBehaviour302_1.monoBehaviour419_140.Method03820("CreativeObject");
			monoBehaviour302_1.monoBehaviour183_60.Method00901().SetActive(true);
		}
		else
		{
			if (!monoBehaviour302_1.monoBehaviour183_60.Method00901().activeSelf)
			{
				monoBehaviour302_1.monoBehaviour183_60.Method00901().SetActive(false);
			}
			monoBehaviour302_1.monoBehaviour183_60.Method02946(((number2402 > number2404 || number2403 == 0) && number2403 != 0) ? monoBehaviour302_1.color36 : monoBehaviour302_1.color37);
			if (flag1156)
			{
				monoBehaviour302_1.monoBehaviour419_140.Method03820(Class137.Method00607(number2402) + ".");
			}
			else
			{
				monoBehaviour302_1.monoBehaviour419_140.Method03820(Class137.Method00607(number2402) + " has no event named: " + Class137.Method00607(number2403));
			}
		}
		Class078.Method01811();
	}

	public static void Method05483(int number2405, int number2406)
	{
		Method05482(number2405, number2406, true, -1);
	}

	public static void Method00488(int number2407, int number2408, bool flag1157, int number2409)
	{
		Class078.Method01810("SetAmmo");
		if (number2408 == -1)
		{
			monoBehaviour302_1.monoBehaviour419_140.Method03820(" ");
			monoBehaviour302_1.monoBehaviour183_60.Method00901().SetActive(false);
		}
		else
		{
			if (!monoBehaviour302_1.monoBehaviour183_60.Method00901().activeSelf)
			{
				monoBehaviour302_1.monoBehaviour183_60.Method00901().SetActive(true);
			}
			monoBehaviour302_1.monoBehaviour183_60.Method02946(((number2407 > number2409 || number2408 == 0) && number2408 != 0) ? monoBehaviour302_1.color36 : monoBehaviour302_1.color37);
			if (flag1157)
			{
				monoBehaviour302_1.monoBehaviour419_140.Method03820(Class137.Method00607(number2407) + "/∞");
			}
			else
			{
				monoBehaviour302_1.monoBehaviour419_140.Method03820(Class137.Method00607(number2407) + "/" + Class137.Method00607(number2408));
			}
		}
		Class078.Method01811();
	}

	private void Start()
	{
		monoBehaviour302_1 = this;
	}

	private void Method00343()
	{
		monoBehaviour302_1 = this;
	}
}
