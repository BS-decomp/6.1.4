using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour336 : MonoBehaviour
{
	private static bool flag479;

	public MonoBehaviour301 monoBehaviour301_18;

	private static MonoBehaviour183 monoBehaviour183_67;

	public static bool FlagProp131
	{
		get
		{
			return Method05933();
		}
		set
		{
			Method05931(value);
		}
	}

	private void OnEnable()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
		monoBehaviour301_18.Method00901().SetActive(MonoBehaviour309.Method05575() == Enum092.Blue);
		monoBehaviour301_18.Method00912((!flag479) ? 1f : 0.5f);
	}

	private void Method03468()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
		flag479 = false;
	}

	private void Method00718()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
		flag479 = false;
	}

	private void Method00728(GameObject gameObject359)
	{
		if (!(gameObject359 == null) && !(gameObject359 != base.gameObject) && !Method05933())
		{
			if (MonoBehaviour265.Method04977() < 400)
			{
				MonoBehaviour067.Method00549(Class214.Method00607("Not enough money"));
				return;
			}
			MonoBehaviour265.Method04975(MonoBehaviour265.Method04977() - 400);
			Method05931(true);
			monoBehaviour301_18.Method00912(0.5f);
		}
	}

	private void OnDisable()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
		flag479 = false;
	}

	private void Method00716()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
		flag479 = true;
	}

	private void Method04414()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
		flag479 = true;
	}

	private void OnDestroy()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
		flag479 = false;
	}

	[SpecialName]
	public static void Method05930(bool flag1233)
	{
		flag479 = flag1233;
		if (monoBehaviour183_67 == null)
		{
			monoBehaviour183_67 = MonoBehaviour193.Method00607<MonoBehaviour183>("[-] - ");
		}
		monoBehaviour183_67.Method00901().SetActive(flag1233);
		if (flag1233)
		{
			monoBehaviour183_67.Method03622("equalTo");
		}
	}

	private void Method01224()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
		flag479 = true;
	}

	public static void Method05931(bool flag1234)
	{
		flag479 = flag1234;
		if (monoBehaviour183_67 == null)
		{
			monoBehaviour183_67 = MonoBehaviour193.Method00607<MonoBehaviour183>("BombIcon");
		}
		monoBehaviour183_67.Method00901().SetActive(flag1234);
		if (flag1234)
		{
			monoBehaviour183_67.Method03622("Pilers");
		}
	}

	[SpecialName]
	public static bool Method05932()
	{
		return flag479;
	}

	public static bool Method05933()
	{
		return flag479;
	}
}
