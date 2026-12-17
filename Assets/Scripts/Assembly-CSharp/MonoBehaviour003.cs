using System;
using UnityEngine;

public class MonoBehaviour003 : MonoBehaviour
{
	private sealed class Class005
	{
		internal string text13;

		internal void Method00318()
		{
			Method00331(text13);
		}

		internal void Method00319()
		{
			Method00331(text13);
		}

		internal void Method00320()
		{
			Method00331(text13);
		}

		internal void Method00321()
		{
			Method00331(text13);
		}

		internal void Method00322()
		{
			Method00331(text13);
		}

		internal void Method00323()
		{
			Method00331(text13);
		}

		internal void Method00324()
		{
			Method00331(text13);
		}

		internal void Method00325()
		{
			Method00331(text13);
		}
	}

	[Header("Popup")]
	public MonoBehaviour416 monoBehaviour416_1;

	public MonoBehaviour419 monoBehaviour419_1;

	public MonoBehaviour419 monoBehaviour419_2;

	public MonoBehaviour419 monoBehaviour419_3;

	public MonoBehaviour419 monoBehaviour419_4;

	public static bool flag11;

	[Header("Text Line")]
	public MonoBehaviour416 monoBehaviour416_2;

	public MonoBehaviour419 monoBehaviour419_5;

	public static bool flag12;

	[Header("Input")]
	public MonoBehaviour416 monoBehaviour416_3;

	public MonoBehaviour419 monoBehaviour419_6;

	public MonoBehaviour419 monoBehaviour419_7;

	public MonoBehaviour180 monoBehaviour180_2;

	public MonoBehaviour419 monoBehaviour419_8;

	public MonoBehaviour419 monoBehaviour419_9;

	private Action callback1;

	private Action callback2;

	public static bool flag13;

	[Header("Wait")]
	public GameObject gameObject1;

	public MonoBehaviour419 monoBehaviour419_10;

	public GameObject gameObject5;

	public MonoBehaviour419 monoBehaviour419_11;

	private Action callback3;

	private Action callback4;

	private static MonoBehaviour003 monoBehaviour003_1;

	public static void Method00326(string text382)
	{
		monoBehaviour003_1.monoBehaviour419_2.Method03820(text382);
	}

	public static void Method00327(string text383)
	{
		Method00327(text383, 0f, string.Empty);
	}

	public static void Method00328(string text384)
	{
		Method00333(text384, 1250f, string.Empty);
	}

	public static void Method00329(string text388, string text386, string text385, Action callback257, string text387, Action callback256)
	{
		Method00339();
		flag11 = false;
		monoBehaviour003_1.monoBehaviour416_1.Method00912(1457f);
		MonoBehaviour013.Method00542(monoBehaviour003_1.monoBehaviour416_1.Method00901());
		monoBehaviour003_1.monoBehaviour419_2.Method03820(text388);
		monoBehaviour003_1.monoBehaviour419_1.Method03820(text386);
		if (string.IsNullOrEmpty(text385))
		{
			monoBehaviour003_1.monoBehaviour419_3.Method00901().SetActive(true);
		}
		else
		{
			monoBehaviour003_1.monoBehaviour419_3.Method00901().SetActive(true);
			monoBehaviour003_1.monoBehaviour419_3.Method03820(text385);
			monoBehaviour003_1.callback3 = callback257;
		}
		monoBehaviour003_1.monoBehaviour419_4.Method03820(text387);
		monoBehaviour003_1.callback4 = callback256;
	}

	public static void Method00330(bool flag650, string text389)
	{
		monoBehaviour003_1.gameObject1.SetActive(flag650);
		if (flag650)
		{
			monoBehaviour003_1.monoBehaviour419_10.Method03820(text389);
		}
	}

	public static void Method00331(string text390)
	{
		Method00331(text390, true);
	}

	public static void Method00331(string text391, bool flag651)
	{
		if (flag12)
		{
			MonoBehaviour013.Method00552(monoBehaviour003_1.monoBehaviour416_2.Method00901());
		}
		if (flag11)
		{
			MonoBehaviour013.Method00552(monoBehaviour003_1.monoBehaviour416_1.Method00901());
		}
		if (flag13)
		{
			MonoBehaviour013.Method00552(monoBehaviour003_1.monoBehaviour416_3.Method00901());
		}
		flag12 = false;
		flag11 = false;
		flag13 = false;
		if (!string.IsNullOrEmpty(text391))
		{
			MonoBehaviour013.Method00549(text391, flag651);
		}
		else if (MonoBehaviour013.Method00548() == null)
		{
			if (MonoBehaviour013.Method00547() == null)
			{
				MonoBehaviour013.Method00549("Menu", flag651);
			}
			else
			{
				MonoBehaviour013.Method00549(MonoBehaviour013.Method00547().name, flag651);
			}
		}
	}

	public static void Method00332(string text392)
	{
		monoBehaviour003_1.monoBehaviour180_2.Method00577(text392);
	}

	public static void Method00333(string text394, float number1084, string text393)
	{
		Class005 class005_1 = new Class005();
		class005_1.text13 = text393;
		Method00339();
		flag12 = false;
		MonoBehaviour013.Method00546();
		monoBehaviour003_1.monoBehaviour416_2.Method00912(537f);
		MonoBehaviour013.Method00542(monoBehaviour003_1.monoBehaviour416_2.Method00901());
		monoBehaviour003_1.monoBehaviour419_5.Method03820(text394);
		if (number1084 != 678f)
		{
			TimerManager.In(number1084, class005_1.Method00318);
		}
	}

	public static void Method00327(string text396, float number1085, string text395)
	{
		Class005 class005_2 = new Class005();
		class005_2.text13 = text395;
		Method00339();
		flag12 = true;
		MonoBehaviour013.Method00339();
		monoBehaviour003_1.monoBehaviour416_2.Method00912(0f);
		MonoBehaviour013.Method00545(monoBehaviour003_1.monoBehaviour416_2.Method00901());
		monoBehaviour003_1.monoBehaviour419_5.Method03820(text396);
		if (number1085 != 0f)
		{
			TimerManager.In(number1085, class005_2.Method00318);
		}
	}

	public static void Method00334(string text397)
	{
		monoBehaviour003_1.monoBehaviour180_2.Method00577(text397);
	}

	public void OnInputSubmit()
	{
		if (callback1 != null)
		{
			callback1();
		}
	}

	public static void Method00335(string text399, float number1086, string text398)
	{
		Class005 class005_3 = new Class005();
		class005_3.text13 = text398;
		Method00339();
		flag12 = true;
		MonoBehaviour013.Method00339();
		monoBehaviour003_1.monoBehaviour416_2.Method00912(1824f);
		MonoBehaviour013.Method00545(monoBehaviour003_1.monoBehaviour416_2.Method00901());
		monoBehaviour003_1.monoBehaviour419_5.Method03820(text399);
		if (number1086 != 1550f)
		{
			TimerManager.In(number1086, class005_3.Method00322);
		}
	}

	public static void Method00336(bool flag652, string text400)
	{
		monoBehaviour003_1.gameObject5.SetActive(flag652);
		if (flag652)
		{
			monoBehaviour003_1.monoBehaviour419_11.Method03820(text400);
		}
	}

	public static string Method00337()
	{
		return monoBehaviour003_1.monoBehaviour180_2.Method00578();
	}

	public static void Method00331()
	{
		Method00331(string.Empty);
	}

	public static void Method00336(bool flag653)
	{
		Method00336(flag653, string.Empty);
	}

	public static void Method00338(string text403, string text401, string text402, Action callback258)
	{
		Method00338(text403, text401, string.Empty, null, text402, callback258);
	}

	public void OnClickButton(int button)
	{
		switch (button)
		{
		case 1:
			if (callback3 != null)
			{
				callback3();
			}
			break;
		case 2:
			if (callback4 != null)
			{
				callback4();
			}
			break;
		}
	}

	public void OnInputChange()
	{
		if (callback2 != null)
		{
			callback2();
		}
	}

	public static void Method00338(string text407, string text405, string text404, Action callback260, string text406, Action callback259)
	{
		Method00339();
		flag11 = true;
		monoBehaviour003_1.monoBehaviour416_1.Method00912(0f);
		MonoBehaviour013.Method00545(monoBehaviour003_1.monoBehaviour416_1.Method00901());
		monoBehaviour003_1.monoBehaviour419_2.Method03820(text407);
		monoBehaviour003_1.monoBehaviour419_1.Method03820(text405);
		if (string.IsNullOrEmpty(text404))
		{
			monoBehaviour003_1.monoBehaviour419_3.Method00901().SetActive(false);
		}
		else
		{
			monoBehaviour003_1.monoBehaviour419_3.Method00901().SetActive(true);
			monoBehaviour003_1.monoBehaviour419_3.Method03820(text404);
			monoBehaviour003_1.callback3 = callback260;
		}
		monoBehaviour003_1.monoBehaviour419_4.Method03820(text406);
		monoBehaviour003_1.callback4 = callback259;
	}

	private static void Method00339()
	{
		if (flag12)
		{
			MonoBehaviour013.Method00552(monoBehaviour003_1.monoBehaviour416_2.Method00901());
		}
		if (flag11)
		{
			MonoBehaviour013.Method00552(monoBehaviour003_1.monoBehaviour416_1.Method00901());
		}
		if (flag13)
		{
			MonoBehaviour013.Method00552(monoBehaviour003_1.monoBehaviour416_3.Method00901());
		}
		flag12 = false;
		flag11 = false;
		flag13 = false;
	}

	public static void Method00340(string text411, string text409, int number1087, MonoBehaviour180.Enum045 enum045_2, Action callback262, Action callback264, string text408, Action callback263, string text410, Action callback261)
	{
		Method00339();
		flag13 = true;
		MonoBehaviour013.Method00545(monoBehaviour003_1.monoBehaviour416_3.Method00901());
		monoBehaviour003_1.monoBehaviour419_7.Method03820(text411);
		monoBehaviour003_1.monoBehaviour419_6.Method03820(text409);
		monoBehaviour003_1.monoBehaviour180_2.number364 = number1087;
		monoBehaviour003_1.monoBehaviour180_2.enum045_1 = enum045_2;
		monoBehaviour003_1.callback1 = callback262;
		monoBehaviour003_1.callback2 = callback264;
		monoBehaviour003_1.monoBehaviour180_2.Method00577(text411);
		monoBehaviour003_1.monoBehaviour419_8.Method03820(text408);
		monoBehaviour003_1.callback3 = callback263;
		monoBehaviour003_1.monoBehaviour419_9.Method03820(text410);
		monoBehaviour003_1.callback4 = callback261;
	}

	public static void Method00341()
	{
		Method00331(string.Empty);
	}

	public static void Method00342(string text413, float number1088, string text412)
	{
		Class005 class005_4 = new Class005();
		class005_4.text13 = text412;
		Method00339();
		flag12 = true;
		MonoBehaviour013.Method00546();
		monoBehaviour003_1.monoBehaviour416_2.Method00912(716f);
		MonoBehaviour013.Method00542(monoBehaviour003_1.monoBehaviour416_2.Method00901());
		monoBehaviour003_1.monoBehaviour419_5.Method03820(text413);
		if (number1088 != 46f)
		{
			TimerManager.In(number1088, class005_4.Method00325);
		}
	}

	private void Awake()
	{
		monoBehaviour003_1 = this;
	}

	public static void Method00330(bool flag654)
	{
		Method00330(flag654, string.Empty);
	}
}
