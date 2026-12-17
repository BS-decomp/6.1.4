using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using UnityEngine;

public class MonoBehaviour350 : MonoBehaviour
{
	public MonoBehaviour183 monoBehaviour183_68;

	public MonoBehaviour419 monoBehaviour419_146;

	private Tweener tweener11;

	private static MonoBehaviour350 monoBehaviour350_1;

	[CompilerGenerated]
	private static DOGetter<int> dOGetter5;

	[CompilerGenerated]
	private static DOSetter<int> dOSetter5;

	[CompilerGenerated]
	private static DOGetter<int> dOGetter6;

	[CompilerGenerated]
	private static DOSetter<int> dOSetter6;

	public static MonoBehaviour183 MonoBehaviour183Prop13
	{
		get
		{
			return Method06071();
		}
	}

	public static void Method06058(float number2654, bool flag1262, TweenCallback tweenCallback3)
	{
		Method06068();
		monoBehaviour350_1.monoBehaviour183_68.Method00901().SetActive(true);
		if (tweenCallback3 != null)
		{
			monoBehaviour350_1.tweener11 = DOTween.To(() => monoBehaviour350_1.monoBehaviour183_68.Method03191(), (int number2658) =>
			{
				monoBehaviour350_1.monoBehaviour183_68.Method03192(number2658);
			}, 155, number2654).SetEase(Ease.Linear).OnComplete(tweenCallback3);
			if (flag1262)
			{
				monoBehaviour350_1.tweener11.OnUpdate(monoBehaviour350_1.Method06061);
			}
		}
		else
		{
			monoBehaviour350_1.tweener11 = DOTween.To(() => monoBehaviour350_1.monoBehaviour183_68.Method03191(), (int number2658) =>
			{
				monoBehaviour350_1.monoBehaviour183_68.Method03192(number2658);
			}, 155, number2654).SetEase(Ease.Linear);
			if (flag1262)
			{
				monoBehaviour350_1.tweener11.OnUpdate(monoBehaviour350_1.Method06061);
			}
		}
	}

	private static void Method06059(int number2655)
	{
		monoBehaviour350_1.monoBehaviour183_68.Method03192(number2655);
	}

	[SpecialName]
	public static MonoBehaviour183 Method06060()
	{
		return monoBehaviour350_1.monoBehaviour183_68;
	}

	private void Method06061()
	{
		monoBehaviour419_146.Method03820((tweener11.Duration() - tweener11.fullPosition).ToString("00:00"));
	}

	[CompilerGenerated]
	private static int Method06062()
	{
		return monoBehaviour350_1.monoBehaviour183_68.Method03191();
	}

	private void Method06063()
	{
		monoBehaviour419_146.Method03820((tweener11.Duration(false) - tweener11.fullPosition).ToString("equalTo"));
	}

	[CompilerGenerated]
	private static void Method06064(int number2656)
	{
		monoBehaviour350_1.monoBehaviour183_68.Method03192(number2656);
	}

	public static void Method06065(float number2657, bool flag1263, TweenCallback tweenCallback4)
	{
		Method06068();
		monoBehaviour350_1.monoBehaviour183_68.Method00901().SetActive(false);
		if (tweenCallback4 != null)
		{
			monoBehaviour350_1.tweener11 = DOTween.To(() => monoBehaviour350_1.monoBehaviour183_68.Method03191(), (int number2658) =>
			{
				monoBehaviour350_1.monoBehaviour183_68.Method03192(number2658);
			}, 138, number2657).SetEase(Ease.Linear).OnComplete(tweenCallback4);
			if (flag1263)
			{
				monoBehaviour350_1.tweener11.OnUpdate(monoBehaviour350_1.Method06061);
			}
		}
		else
		{
			monoBehaviour350_1.tweener11 = DOTween.To(() => monoBehaviour350_1.monoBehaviour183_68.Method03191(), (int number2658) =>
			{
				monoBehaviour350_1.monoBehaviour183_68.Method03192(number2658);
			}, -183, number2657).SetEase(Ease.Linear);
			if (flag1263)
			{
				monoBehaviour350_1.tweener11.OnUpdate(monoBehaviour350_1.Method06061);
			}
		}
	}

	public static void Method06066(float number2659, bool flag1264)
	{
		Method06058(number2659, flag1264, null);
	}

	[CompilerGenerated]
	private static void Method06067(int number2660)
	{
		monoBehaviour350_1.monoBehaviour183_68.Method03192(number2660);
	}

	public static void Method06068()
	{
		if (monoBehaviour350_1.tweener11 != null && monoBehaviour350_1.tweener11.IsActive())
		{
			monoBehaviour350_1.tweener11.Kill();
		}
		monoBehaviour350_1.monoBehaviour183_68.Method00901().SetActive(false);
		monoBehaviour350_1.monoBehaviour183_68.Method03192(0);
		monoBehaviour350_1.monoBehaviour419_146.Method03820(string.Empty);
	}

	[CompilerGenerated]
	private static int Method06069()
	{
		return monoBehaviour350_1.monoBehaviour183_68.Method03191();
	}

	private void Start()
	{
		monoBehaviour350_1 = this;
	}

	public static void Method06058(float number2661)
	{
		Method06058(number2661, false, null);
	}

	private static void Method06070(int number2662)
	{
		monoBehaviour350_1.monoBehaviour183_68.Method03192(number2662);
	}

	public static MonoBehaviour183 Method06071()
	{
		return monoBehaviour350_1.monoBehaviour183_68;
	}

	public static void Method06058(float number2663, bool flag1265)
	{
		Method06058(number2663, flag1265, null);
	}

	public static void Method06072()
	{
		if (monoBehaviour350_1.tweener11 != null && monoBehaviour350_1.tweener11.IsActive())
		{
			monoBehaviour350_1.tweener11.Kill();
		}
		monoBehaviour350_1.monoBehaviour183_68.Method00901().SetActive(true);
		monoBehaviour350_1.monoBehaviour183_68.Method03192(1);
		monoBehaviour350_1.monoBehaviour419_146.Method03820(string.Empty);
	}
}
