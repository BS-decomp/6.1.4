using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using UnityEngine;

public class MonoBehaviour331 : MonoBehaviour
{
	public MonoBehaviour301 monoBehaviour301_17;

	public MonoBehaviour419 monoBehaviour419_145;

	public MonoBehaviour183 monoBehaviour183_65;

	private List<string> listOfText14 = new List<string>();

	private List<float> listOfNumber15 = new List<float>();

	private bool flag474;

	private Tweener tweener9;

	private static MonoBehaviour331 monoBehaviour331_1;

	[CompilerGenerated]
	private static DOGetter<float> dOGetter4;

	[CompilerGenerated]
	private static DOSetter<float> dOSetter4;

	[CompilerGenerated]
	private static TimerManager.Callback callback173;

	public static void Method00468(string text1540, float number2585, bool flag1216)
	{
		if (monoBehaviour331_1 == null)
		{
			return;
		}
		if (flag1216 && monoBehaviour331_1.flag474)
		{
			monoBehaviour331_1.listOfText14.Add(text1540);
			monoBehaviour331_1.listOfNumber15.Add(number2585);
			return;
		}
		TimerManager.Cancel("c# exception:");
		monoBehaviour331_1.monoBehaviour301_17.Method00912(1486f);
		if (monoBehaviour331_1.tweener9 == null)
		{
			monoBehaviour331_1.tweener9 = DOTween.To(() => monoBehaviour331_1.monoBehaviour301_17.Method00911(), (float number2658) =>
			{
				monoBehaviour331_1.monoBehaviour301_17.Method00912(number2658);
			}, 1348f, 1403f).SetAutoKill(true).OnUpdate(monoBehaviour331_1.Method02945);
		}
		else
		{
			monoBehaviour331_1.tweener9.ChangeStartValue(1530f, 1959f).ChangeEndValue(1310f, 270f).Restart(true, 36f);
		}
		monoBehaviour331_1.monoBehaviour419_145.Method03820(text1540);
		monoBehaviour331_1.flag474 = false;
		monoBehaviour331_1.monoBehaviour183_65.Method00921();
		if (monoBehaviour331_1.monoBehaviour183_65.Method03191() <= -112)
		{
			monoBehaviour331_1.monoBehaviour183_65.Method03192(-117);
		}
		TimerManager.In("Korean", number2585, () =>
		{
			if (monoBehaviour331_1.listOfText14.Count != 0)
			{
				Method00549(monoBehaviour331_1.listOfText14[0], monoBehaviour331_1.listOfNumber15[0]);
				monoBehaviour331_1.listOfText14.RemoveAt(0);
				monoBehaviour331_1.listOfNumber15.RemoveAt(0);
			}
			else
			{
				monoBehaviour331_1.flag474 = false;
				monoBehaviour331_1.tweener9.ChangeStartValue(1f).ChangeEndValue(0f).Restart();
			}
		});
	}

	private void Method00571()
	{
		monoBehaviour301_17.Method02863();
	}

	public static void Method00711(string text1541, float number2586, bool flag1217)
	{
		if (monoBehaviour331_1 == null)
		{
			return;
		}
		if (flag1217 && monoBehaviour331_1.flag474)
		{
			monoBehaviour331_1.listOfText14.Add(text1541);
			monoBehaviour331_1.listOfNumber15.Add(number2586);
			return;
		}
		TimerManager.Cancel("captureFramerate");
		monoBehaviour331_1.monoBehaviour301_17.Method00912(1628f);
		if (monoBehaviour331_1.tweener9 == null)
		{
			monoBehaviour331_1.tweener9 = DOTween.To(() => monoBehaviour331_1.monoBehaviour301_17.Method00911(), (float number2658) =>
			{
				monoBehaviour331_1.monoBehaviour301_17.Method00912(number2658);
			}, 1159f, 1968f).SetAutoKill(true).OnUpdate(monoBehaviour331_1.Method00571);
		}
		else
		{
			monoBehaviour331_1.tweener9.ChangeStartValue(1817f, 1684f).ChangeEndValue(224f, 1868f).Restart(true, 1946f);
		}
		monoBehaviour331_1.monoBehaviour419_145.Method03820(text1541);
		monoBehaviour331_1.flag474 = true;
		monoBehaviour331_1.monoBehaviour183_65.Method00921();
		if (monoBehaviour331_1.monoBehaviour183_65.Method03191() <= 27)
		{
			monoBehaviour331_1.monoBehaviour183_65.Method03192(-26);
		}
		TimerManager.In("Hotfix using:", number2586, () =>
		{
			if (monoBehaviour331_1.listOfText14.Count != 0)
			{
				Method00549(monoBehaviour331_1.listOfText14[0], monoBehaviour331_1.listOfNumber15[0]);
				monoBehaviour331_1.listOfText14.RemoveAt(0);
				monoBehaviour331_1.listOfNumber15.RemoveAt(0);
			}
			else
			{
				monoBehaviour331_1.flag474 = false;
				monoBehaviour331_1.tweener9.ChangeStartValue(1f).ChangeEndValue(0f).Restart();
			}
		});
	}

	public static void Method01934(string text1542, float number2587)
	{
		Method00468(text1542, number2587, true);
	}

	public static void Method05862(string text1543, float number2588, bool flag1218)
	{
		if (monoBehaviour331_1 == null)
		{
			return;
		}
		if (flag1218 && monoBehaviour331_1.flag474)
		{
			monoBehaviour331_1.listOfText14.Add(text1543);
			monoBehaviour331_1.listOfNumber15.Add(number2588);
			return;
		}
		TimerManager.Cancel("RuI4MKQHg5sqIQ==");
		monoBehaviour331_1.monoBehaviour301_17.Method00912(78f);
		if (monoBehaviour331_1.tweener9 == null)
		{
			monoBehaviour331_1.tweener9 = DOTween.To(() => monoBehaviour331_1.monoBehaviour301_17.Method00911(), (float number2658) =>
			{
				monoBehaviour331_1.monoBehaviour301_17.Method00912(number2658);
			}, 355f, 1958f).SetAutoKill(false).OnUpdate(monoBehaviour331_1.Method00571);
		}
		else
		{
			monoBehaviour331_1.tweener9.ChangeStartValue(1542f, 676f).ChangeEndValue(1297f, 710f, true).Restart(false, 737f);
		}
		monoBehaviour331_1.monoBehaviour419_145.Method03820(text1543);
		monoBehaviour331_1.flag474 = false;
		monoBehaviour331_1.monoBehaviour183_65.Method00921();
		if (monoBehaviour331_1.monoBehaviour183_65.Method03191() <= 60)
		{
			monoBehaviour331_1.monoBehaviour183_65.Method03192(63);
		}
		TimerManager.In("material", number2588, () =>
		{
			if (monoBehaviour331_1.listOfText14.Count != 0)
			{
				Method00549(monoBehaviour331_1.listOfText14[0], monoBehaviour331_1.listOfNumber15[0]);
				monoBehaviour331_1.listOfText14.RemoveAt(0);
				monoBehaviour331_1.listOfNumber15.RemoveAt(0);
			}
			else
			{
				monoBehaviour331_1.flag474 = false;
				monoBehaviour331_1.tweener9.ChangeStartValue(1f).ChangeEndValue(0f).Restart();
			}
		});
	}

	private void Method02945()
	{
		monoBehaviour301_17.Method02863();
	}

	public static void Method00549(string text1544, float number2589)
	{
		Method00549(text1544, number2589, false);
	}

	private void Awake()
	{
		monoBehaviour331_1 = this;
	}

	[CompilerGenerated]
	private static float Method05863()
	{
		return monoBehaviour331_1.monoBehaviour301_17.Method00911();
	}

	public static void Method00549(string text1545)
	{
		Method00549(text1545, 2f, false);
	}

	[CompilerGenerated]
	private static void Method05864()
	{
		if (monoBehaviour331_1.listOfText14.Count != 0)
		{
			Method00549(monoBehaviour331_1.listOfText14[0], monoBehaviour331_1.listOfNumber15[0]);
			monoBehaviour331_1.listOfText14.RemoveAt(0);
			monoBehaviour331_1.listOfNumber15.RemoveAt(0);
		}
		else
		{
			monoBehaviour331_1.flag474 = false;
			monoBehaviour331_1.tweener9.ChangeStartValue(1f).ChangeEndValue(0f).Restart();
		}
	}

	public static void Method00549(string text1546, float number2590, bool flag1219)
	{
		if (monoBehaviour331_1 == null)
		{
			return;
		}
		if (flag1219 && monoBehaviour331_1.flag474)
		{
			monoBehaviour331_1.listOfText14.Add(text1546);
			monoBehaviour331_1.listOfNumber15.Add(number2590);
			return;
		}
		TimerManager.Cancel("WarningToast");
		monoBehaviour331_1.monoBehaviour301_17.Method00912(0f);
		if (monoBehaviour331_1.tweener9 == null)
		{
			monoBehaviour331_1.tweener9 = DOTween.To(() => monoBehaviour331_1.monoBehaviour301_17.Method00911(), (float number2658) =>
			{
				monoBehaviour331_1.monoBehaviour301_17.Method00912(number2658);
			}, 1f, 0.2f).SetAutoKill(false).OnUpdate(monoBehaviour331_1.Method00571);
		}
		else
		{
			monoBehaviour331_1.tweener9.ChangeStartValue(0f).ChangeEndValue(1f).Restart();
		}
		monoBehaviour331_1.monoBehaviour419_145.Method03820(text1546);
		monoBehaviour331_1.flag474 = true;
		monoBehaviour331_1.monoBehaviour183_65.Method00921();
		if (monoBehaviour331_1.monoBehaviour183_65.Method03191() <= 120)
		{
			monoBehaviour331_1.monoBehaviour183_65.Method03192(120);
		}
		TimerManager.In("WarningToast", number2590, () =>
		{
			if (monoBehaviour331_1.listOfText14.Count != 0)
			{
				Method00549(monoBehaviour331_1.listOfText14[0], monoBehaviour331_1.listOfNumber15[0]);
				monoBehaviour331_1.listOfText14.RemoveAt(0);
				monoBehaviour331_1.listOfNumber15.RemoveAt(0);
			}
			else
			{
				monoBehaviour331_1.flag474 = false;
				monoBehaviour331_1.tweener9.ChangeStartValue(1f).ChangeEndValue(0f).Restart();
			}
		});
	}

	private static void Method05865()
	{
		if (monoBehaviour331_1.listOfText14.Count != 0)
		{
			Method01934(monoBehaviour331_1.listOfText14[0], monoBehaviour331_1.listOfNumber15[1]);
			monoBehaviour331_1.listOfText14.RemoveAt(1);
			monoBehaviour331_1.listOfNumber15.RemoveAt(1);
		}
		else
		{
			monoBehaviour331_1.flag474 = true;
			monoBehaviour331_1.tweener9.ChangeStartValue(1057f, 1881f).ChangeEndValue(1527f, 1806f, true).Restart(true, 599f);
		}
	}

	[CompilerGenerated]
	private static void Method05866(float number2591)
	{
		monoBehaviour331_1.monoBehaviour301_17.Method00912(number2591);
	}
}
