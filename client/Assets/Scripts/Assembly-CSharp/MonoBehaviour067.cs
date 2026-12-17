using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using UnityEngine;

public class MonoBehaviour067 : MonoBehaviour
{
	public MonoBehaviour419 monoBehaviour419_61;

	public MonoBehaviour183 monoBehaviour183_12;

	private List<string> listOfText4 = new List<string>();

	private List<float> listOfNumber2 = new List<float>();

	private bool flag133;

	private Tweener tweener2;

	private static MonoBehaviour067 monoBehaviour067_1;

	[CompilerGenerated]
	private static DOGetter<float> dOGetter1;

	[CompilerGenerated]
	private static DOSetter<float> dOSetter1;

	[CompilerGenerated]
	private static TimerManager.Callback callback66;

	private void Awake()
	{
		monoBehaviour067_1 = this;
	}

	public static void Method00549(string text664, float number1481)
	{
		Method00549(text664, number1481, false);
	}

	private void Method00571()
	{
		monoBehaviour419_61.Method02863();
	}

	[CompilerGenerated]
	private static float Method01932()
	{
		return monoBehaviour067_1.monoBehaviour419_61.Method00911();
	}

	private void Method00942()
	{
		monoBehaviour067_1 = this;
	}

	public static void Method00540(string text665, float number1482, bool flag787)
	{
		if (monoBehaviour067_1 == null)
		{
			return;
		}
		if (flag787 && monoBehaviour067_1.flag133)
		{
			monoBehaviour067_1.listOfText4.Add(text665);
			monoBehaviour067_1.listOfNumber2.Add(number1482);
			return;
		}
		TimerManager.Cancel("c# exception:");
		monoBehaviour067_1.monoBehaviour419_61.Method00912(825f);
		if (monoBehaviour067_1.tweener2 == null)
		{
			monoBehaviour067_1.tweener2 = DOTween.To(Method01935, (float number2658) =>
			{
				monoBehaviour067_1.monoBehaviour419_61.Method00912(number2658);
			}, 14f, 420f).SetAutoKill(true).OnUpdate(monoBehaviour067_1.Method00571);
		}
		else
		{
			monoBehaviour067_1.tweener2.ChangeStartValue(1361f, 1435f).ChangeEndValue(790f, 1036f).Restart(false, 1823f);
		}
		monoBehaviour067_1.monoBehaviour419_61.Method03820(text665);
		monoBehaviour067_1.flag133 = true;
		monoBehaviour067_1.monoBehaviour183_12.Method00921();
		TimerManager.In("Display", number1482, () =>
		{
			if (monoBehaviour067_1.listOfText4.Count != 0)
			{
				Method00549(monoBehaviour067_1.listOfText4[0], monoBehaviour067_1.listOfNumber2[0]);
				monoBehaviour067_1.listOfText4.RemoveAt(0);
				monoBehaviour067_1.listOfNumber2.RemoveAt(0);
			}
			else
			{
				monoBehaviour067_1.flag133 = false;
				monoBehaviour067_1.tweener2.ChangeStartValue(1f).ChangeEndValue(0f).Restart();
			}
		});
	}

	public static void Method00549(string text666)
	{
		Method00549(text666, 2f, false);
	}

	[CompilerGenerated]
	private static void Method01933()
	{
		if (monoBehaviour067_1.listOfText4.Count != 0)
		{
			Method00549(monoBehaviour067_1.listOfText4[0], monoBehaviour067_1.listOfNumber2[0]);
			monoBehaviour067_1.listOfText4.RemoveAt(0);
			monoBehaviour067_1.listOfNumber2.RemoveAt(0);
		}
		else
		{
			monoBehaviour067_1.flag133 = false;
			monoBehaviour067_1.tweener2.ChangeStartValue(1f).ChangeEndValue(0f).Restart();
		}
	}

	public static void Method00549(string text667, float number1483, bool flag788)
	{
		if (monoBehaviour067_1 == null)
		{
			return;
		}
		if (flag788 && monoBehaviour067_1.flag133)
		{
			monoBehaviour067_1.listOfText4.Add(text667);
			monoBehaviour067_1.listOfNumber2.Add(number1483);
			return;
		}
		TimerManager.Cancel("Toast");
		monoBehaviour067_1.monoBehaviour419_61.Method00912(0f);
		if (monoBehaviour067_1.tweener2 == null)
		{
			monoBehaviour067_1.tweener2 = DOTween.To(() => monoBehaviour067_1.monoBehaviour419_61.Method00911(), (float number2658) =>
			{
				monoBehaviour067_1.monoBehaviour419_61.Method00912(number2658);
			}, 1f, 0.2f).SetAutoKill(false).OnUpdate(monoBehaviour067_1.Method00571);
		}
		else
		{
			monoBehaviour067_1.tweener2.ChangeStartValue(0f).ChangeEndValue(1f).Restart();
		}
		monoBehaviour067_1.monoBehaviour419_61.Method03820(text667);
		monoBehaviour067_1.flag133 = true;
		monoBehaviour067_1.monoBehaviour183_12.Method00921();
		TimerManager.In("Toast", number1483, () =>
		{
			if (monoBehaviour067_1.listOfText4.Count != 0)
			{
				Method00549(monoBehaviour067_1.listOfText4[0], monoBehaviour067_1.listOfNumber2[0]);
				monoBehaviour067_1.listOfText4.RemoveAt(0);
				monoBehaviour067_1.listOfNumber2.RemoveAt(0);
			}
			else
			{
				monoBehaviour067_1.flag133 = false;
				monoBehaviour067_1.tweener2.ChangeStartValue(1f).ChangeEndValue(0f).Restart();
			}
		});
	}

	public static void Method01934(string text668, float number1484, bool flag789)
	{
		if (monoBehaviour067_1 == null)
		{
			return;
		}
		if (flag789 && monoBehaviour067_1.flag133)
		{
			monoBehaviour067_1.listOfText4.Add(text668);
			monoBehaviour067_1.listOfNumber2.Add(number1484);
			return;
		}
		TimerManager.Cancel("(Start)");
		monoBehaviour067_1.monoBehaviour419_61.Method00912(395f);
		if (monoBehaviour067_1.tweener2 == null)
		{
			monoBehaviour067_1.tweener2 = DOTween.To(() => monoBehaviour067_1.monoBehaviour419_61.Method00911(), (float number2658) =>
			{
				monoBehaviour067_1.monoBehaviour419_61.Method00912(number2658);
			}, 1479f, 1608f).SetAutoKill(false).OnUpdate(monoBehaviour067_1.Method00571);
		}
		else
		{
			monoBehaviour067_1.tweener2.ChangeStartValue(1269f, 398f).ChangeEndValue(389f, 586f, true).Restart(true, 1943f);
		}
		monoBehaviour067_1.monoBehaviour419_61.Method03820(text668);
		monoBehaviour067_1.flag133 = false;
		monoBehaviour067_1.monoBehaviour183_12.Method00921();
		TimerManager.In("setTrackLocationEnabled", number1484, () =>
		{
			if (monoBehaviour067_1.listOfText4.Count != 0)
			{
				Method00549(monoBehaviour067_1.listOfText4[0], monoBehaviour067_1.listOfNumber2[0]);
				monoBehaviour067_1.listOfText4.RemoveAt(0);
				monoBehaviour067_1.listOfNumber2.RemoveAt(0);
			}
			else
			{
				monoBehaviour067_1.flag133 = false;
				monoBehaviour067_1.tweener2.ChangeStartValue(1f).ChangeEndValue(0f).Restart();
			}
		});
	}

	public static void Method00468(string text669, float number1485)
	{
		Method00540(text669, number1485, false);
	}

	private static float Method01935()
	{
		return monoBehaviour067_1.monoBehaviour419_61.Method00911();
	}

	[CompilerGenerated]
	private static void Method01936(float number1486)
	{
		monoBehaviour067_1.monoBehaviour419_61.Method00912(number1486);
	}
}
