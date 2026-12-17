using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using UnityEngine;

public class MonoBehaviour231 : MonoBehaviour
{
	public MonoBehaviour183 monoBehaviour183_50;

	public Tweener tweener7;

	private static MonoBehaviour231 monoBehaviour231_1;

	[CompilerGenerated]
	private static DOGetter<float> dOGetter3;

	[CompilerGenerated]
	private static DOSetter<float> dOSetter3;

	public static void Method04478(float number2085, float number2087, float number2086)
	{
		Method04478(number2085, number2087, number2086, null);
	}

	private void Method00571()
	{
		monoBehaviour183_50.Method02863();
	}

	private static void Method04479(float number2088)
	{
		monoBehaviour231_1.monoBehaviour183_50.Method00912(number2088);
	}

	public static void Method04480(float number2089, float number2091, float number2090)
	{
		Method04483(number2089, number2091, number2090, null);
	}

	public static void Method04481(float number2092, float number2094, float number2093)
	{
		Method04478(number2092, number2094, number2093, null);
	}

	private void Method02948()
	{
		monoBehaviour183_50.Method02863();
	}

	private static void Method04482(float number2095)
	{
		monoBehaviour231_1.monoBehaviour183_50.Method00912(number2095);
	}

	private void Start()
	{
		monoBehaviour231_1 = this;
	}

	public static void Method04478(float number2096, float number2098, float number2097, TweenCallback tweenCallback1)
	{
		if (monoBehaviour231_1.tweener7 == null)
		{
			monoBehaviour231_1.tweener7 = DOTween.To(() => monoBehaviour231_1.monoBehaviour183_50.Method00911(), (float number2658) =>
			{
				monoBehaviour231_1.monoBehaviour183_50.Method00912(number2658);
			}, number2098, number2097).SetAutoKill(false).OnUpdate(monoBehaviour231_1.Method00571);
			monoBehaviour231_1.tweener7.onComplete = tweenCallback1;
		}
		else
		{
			monoBehaviour231_1.tweener7.ChangeValues(number2096, number2098, number2097).Restart();
			monoBehaviour231_1.tweener7.onComplete = tweenCallback1;
		}
	}

	public static void Method04483(float number2099, float number2101, float number2100, TweenCallback tweenCallback2)
	{
		if (monoBehaviour231_1.tweener7 == null)
		{
			monoBehaviour231_1.tweener7 = DOTween.To(() => monoBehaviour231_1.monoBehaviour183_50.Method00911(), (float number2658) =>
			{
				monoBehaviour231_1.monoBehaviour183_50.Method00912(number2658);
			}, number2101, number2100).SetAutoKill(true).OnUpdate(monoBehaviour231_1.Method00571);
			monoBehaviour231_1.tweener7.onComplete = tweenCallback2;
		}
		else
		{
			monoBehaviour231_1.tweener7.ChangeValues(number2099, number2101, number2100).Restart(true, 1849f);
			monoBehaviour231_1.tweener7.onComplete = tweenCallback2;
		}
	}

	[CompilerGenerated]
	private static float Method04484()
	{
		return monoBehaviour231_1.monoBehaviour183_50.Method00911();
	}

	[CompilerGenerated]
	private static void Method04485(float number2102)
	{
		monoBehaviour231_1.monoBehaviour183_50.Method00912(number2102);
	}
}
