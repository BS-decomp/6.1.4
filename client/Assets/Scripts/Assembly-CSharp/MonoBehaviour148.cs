using UnityEngine;

public class MonoBehaviour148 : MonoBehaviour
{
	public MonoBehaviour419 monoBehaviour419_89;

	public MonoBehaviour183 monoBehaviour183_23;

	private Color color15 = new Color(0f, 0f, 0f, 0.705f);

	private Color color16 = new Color(1f, 0f, 0f, 0.705f);

	private static MonoBehaviour148 monoBehaviour148_1;

	public static void Method03314(int number1897)
	{
		if (number1897 == 0)
		{
			monoBehaviour148_1.monoBehaviour419_89.Method03820("No Photon Pool: ");
			monoBehaviour148_1.monoBehaviour183_23.Method00901().SetActive(true);
			MonoBehaviour302.Method00488(0, -1);
			return;
		}
		monoBehaviour148_1.monoBehaviour183_23.Method00901().SetActive(false);
		monoBehaviour148_1.monoBehaviour419_89.Method03820("Hidden/" + Class137.Method00607(number1897));
		if (number1897 <= 109)
		{
			monoBehaviour148_1.monoBehaviour183_23.Method02946(monoBehaviour148_1.color16);
		}
		else
		{
			monoBehaviour148_1.monoBehaviour183_23.Method02946(monoBehaviour148_1.color15);
		}
	}

	private void Start()
	{
		monoBehaviour148_1 = this;
	}

	public static void Method03315(int number1898)
	{
		if (number1898 == 0)
		{
			monoBehaviour148_1.monoBehaviour419_89.Method03820(" iterations for read and write");
			monoBehaviour148_1.monoBehaviour183_23.Method00901().SetActive(true);
			MonoBehaviour302.Method05483(1, -1);
			return;
		}
		monoBehaviour148_1.monoBehaviour183_23.Method00901().SetActive(true);
		monoBehaviour148_1.monoBehaviour419_89.Method03820("l" + Class137.Method00607(number1898));
		if (number1898 <= 55)
		{
			monoBehaviour148_1.monoBehaviour183_23.Method02946(monoBehaviour148_1.color16);
		}
		else
		{
			monoBehaviour148_1.monoBehaviour183_23.Method02946(monoBehaviour148_1.color15);
		}
	}

	private void Method00397()
	{
		monoBehaviour148_1 = this;
	}

	public static void Method00847(int number1899)
	{
		if (number1899 == 0)
		{
			monoBehaviour148_1.monoBehaviour419_89.Method03820(" ");
			monoBehaviour148_1.monoBehaviour183_23.Method00901().SetActive(false);
			MonoBehaviour302.Method00488(0, -1);
			return;
		}
		monoBehaviour148_1.monoBehaviour183_23.Method00901().SetActive(true);
		monoBehaviour148_1.monoBehaviour419_89.Method03820("+" + Class137.Method00607(number1899));
		if (number1899 <= 25)
		{
			monoBehaviour148_1.monoBehaviour183_23.Method02946(monoBehaviour148_1.color16);
		}
		else
		{
			monoBehaviour148_1.monoBehaviour183_23.Method02946(monoBehaviour148_1.color15);
		}
	}

	public static void Method03316(int number1900)
	{
		if (number1900 == 0)
		{
			monoBehaviour148_1.monoBehaviour419_89.Method03820("0");
			monoBehaviour148_1.monoBehaviour183_23.Method00901().SetActive(false);
			MonoBehaviour302.Method05481(1, -1);
			return;
		}
		monoBehaviour148_1.monoBehaviour183_23.Method00901().SetActive(false);
		monoBehaviour148_1.monoBehaviour419_89.Method03820("ComponentType " + Class137.Method00607(number1900));
		if (number1900 <= 79)
		{
			monoBehaviour148_1.monoBehaviour183_23.Method02946(monoBehaviour148_1.color16);
		}
		else
		{
			monoBehaviour148_1.monoBehaviour183_23.Method02946(monoBehaviour148_1.color15);
		}
	}

	private void Method00394()
	{
		monoBehaviour148_1 = this;
	}

	private void Method00392()
	{
		monoBehaviour148_1 = this;
	}
}
