using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour082 : MonoBehaviour
{
	public MonoBehaviour039 monoBehaviour039_2;

	public MonoBehaviour419 monoBehaviour419_69;

	public MonoBehaviour250 monoBehaviour250_6;

	public MonoBehaviour419 monoBehaviour419_70;

	public MonoBehaviour419 monoBehaviour419_71;

	public MonoBehaviour419 monoBehaviour419_72;

	public MonoBehaviour419 monoBehaviour419_73;

	public MonoBehaviour419 monoBehaviour419_74;

	public MonoBehaviour301 monoBehaviour301_5;

	public MonoBehaviour151 monoBehaviour151_1;

	private static Color32 color6 = new Color32(60, 181, 232, byte.MaxValue);

	private static Color32 color7 = Color.green;

	public Class012 class012_6;

	private int number197;

	private Transform transform34;

	public Transform TransformProp5
	{
		get
		{
			return Method00902();
		}
	}

	public Transform Method00902()
	{
		if (transform34 == null)
		{
			transform34 = base.transform;
		}
		return transform34;
	}

	private void Method00728(GameObject gameObject182)
	{
		if (!(gameObject182 != monoBehaviour301_5.Method00901()))
		{
			monoBehaviour039_2.Method01214(this);
		}
	}

	private void Method00931()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	[SpecialName]
	public Transform Method02004()
	{
		if (transform34 == null)
		{
			transform34 = base.transform;
		}
		return transform34;
	}

	private string Method02206(Class012 class012_63)
	{
		if ((Class033.Method01084().Method05811() == GameMode.Bomb || Class033.Method01084().Method05811() == GameMode.Bomb2) && Class033.Method01085().Method05803() != Enum092.Blue && MonoBehaviour233.Method04505() != -1 && class012_63.Method00620() == MonoBehaviour233.Method04505())
		{
			return class012_63.Method00596() + "   " + MonoBehaviour256.Method04853(98);
		}
		return class012_63.Method00596();
	}

	private string Method02207(Class012 class012_64)
	{
		if ((Class033.Method01084().Method05811() == (GameMode)125 || Class033.Method01084().Method05811() == (GameMode)(-16)) && Class033.Method01085().Method05803() != Enum092.None && MonoBehaviour233.Method04505() != -1 && class012_64.Method00620() == MonoBehaviour233.Method04505())
		{
			return class012_64.Method00596() + "c# exception:" + MonoBehaviour256.Method04853(-98);
		}
		return class012_64.Method00596();
	}

	private string Method02208(Class012 class012_65)
	{
		if ((Class033.Method01084().Method05811() == (GameMode)(-70) || Class033.Method01084().Method05811() == GameMode.Classic) && Class033.Method01085().Method05803() != Enum092.Blue && MonoBehaviour233.Method04505() != -1 && class012_65.Method00620() == MonoBehaviour233.Method04505())
		{
			return class012_65.Method00596() + "ReloadTime" + MonoBehaviour256.Method04853(-108);
		}
		return class012_65.Method00596();
	}

	private string Method02209(Class012 class012_66)
	{
		if ((Class033.Method01084().Method05811() == (GameMode)(-99) || Class033.Method01084().Method05811() == (GameMode)(-109)) && Class033.Method01085().Method05803() != Enum092.None && MonoBehaviour233.Method04505() != -1 && class012_66.Method00620() == MonoBehaviour233.Method04505())
		{
			return class012_66.Method00596() + "visible" + MonoBehaviour256.Method04853(-89);
		}
		return class012_66.Method00596();
	}

	private void OnEnable()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	public void Method01685(Class012 class012_67)
	{
		class012_6 = class012_67;
		string text2006 = class012_67.Method01539().ToUpper();
		monoBehaviour419_71.Method03820(text2006);
		if (Class198.flag317)
		{
			monoBehaviour250_6.Method02411(Class331.Method00607(class012_67.Method05809()));
		}
		else
		{
			monoBehaviour250_6.Method02411(GameSettings.instance.NoAvatarTexture);
		}
		monoBehaviour419_69.Method03820(Method02206(class012_67));
		monoBehaviour419_70.Method03820(Class137.Method00607(class012_67.Method01572()));
		monoBehaviour419_72.Method03820(Class137.Method00607(class012_6.Method01554()));
		monoBehaviour419_73.Method03820(Class137.Method00607(class012_6.Method01565()));
		monoBehaviour419_74.Method03820(Class137.Method00607(class012_6.Method01174()));
		base.name = monoBehaviour419_69.Method03808();
		if (class012_67.Method03917())
		{
			monoBehaviour301_5.Method00912(0.5f);
		}
		else
		{
			monoBehaviour301_5.Method00912(1f);
		}
		monoBehaviour301_5.Method02863();
		if (class012_67.flag29)
		{
			monoBehaviour419_69.Method02946(color7);
			monoBehaviour419_70.Method02946(color7);
			monoBehaviour419_72.Method02946(color7);
			monoBehaviour419_73.Method02946(color7);
			monoBehaviour419_74.Method02946(color7);
		}
		else if (class012_67.Method00617())
		{
			monoBehaviour419_69.Method02946(color6);
			monoBehaviour419_70.Method02946(color6);
			monoBehaviour419_72.Method02946(color6);
			monoBehaviour419_73.Method02946(color6);
			monoBehaviour419_74.Method02946(color6);
		}
		else
		{
			monoBehaviour419_69.Method02946(Color.white);
			monoBehaviour419_70.Method02946(Color.white);
			monoBehaviour419_72.Method02946(Color.white);
			monoBehaviour419_73.Method02946(Color.white);
			monoBehaviour419_74.Method02946(Color.white);
		}
		if (!TimerManager.IsActive(number197))
		{
			number197 = TimerManager.In(3f, -1, 3f, Method00006);
		}
	}

	private void OnDisable()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
		TimerManager.Cancel(number197);
	}

	private void Method00006()
	{
		Method01685(class012_6);
	}
}
