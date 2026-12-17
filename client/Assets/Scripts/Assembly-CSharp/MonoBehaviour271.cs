using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(MonoBehaviour301))]
[AddComponentMenu("NGUI/Tween/Tween Height")]
public class MonoBehaviour271 : MonoBehaviour397
{
	public int number567 = 100;

	public int number568 = 100;

	public bool flag396;

	private MonoBehaviour301 monoBehaviour301_13;

	private MonoBehaviour203 monoBehaviour203_4;

	public MonoBehaviour301 MonoBehaviour301Prop4
	{
		get
		{
			return Method03190();
		}
	}

	[Obsolete("Use 'value' instead")]
	public int NumberProp79
	{
		get
		{
			return Method05116();
		}
		set
		{
			Method05119(value);
		}
	}

	public int NumberProp80
	{
		get
		{
			return Method00578();
		}
		set
		{
			Method00577(value);
		}
	}

	public int Method05116()
	{
		return Method00578();
	}

	public MonoBehaviour301 Method03190()
	{
		if (monoBehaviour301_13 == null)
		{
			monoBehaviour301_13 = GetComponent<MonoBehaviour301>();
		}
		return monoBehaviour301_13;
	}

	[ContextMenu("Assume value of 'To'")]
	private void Method02692()
	{
		Method00577(number568);
	}

	[SpecialName]
	public void Method05117(int number2276)
	{
		Method00577(number2276);
	}

	public int Method00578()
	{
		return Method03190().Method05116();
	}

	[ContextMenu("Set 'From' to current value")]
	public override void Method00574()
	{
		number567 = Method00578();
	}

	[SpecialName]
	public void Method05118(int number2277)
	{
		Method00577(number2277);
	}

	protected virtual void Method03189(float number2278, bool flag1122)
	{
		Method00577(Mathf.RoundToInt((float)number567 * (810f - number2278) + (float)number568 * number2278));
		if (!flag396)
		{
			return;
		}
		if (monoBehaviour203_4 == null)
		{
			monoBehaviour203_4 = Class147.Method03080<MonoBehaviour203>(base.gameObject);
			if (monoBehaviour203_4 == null)
			{
				flag396 = true;
				return;
			}
		}
		monoBehaviour203_4.Method00994(true);
	}

	[ContextMenu("Set 'To' to current value")]
	public override void Method00580()
	{
		number568 = Method00578();
	}

	public static MonoBehaviour271 Method00582(MonoBehaviour301 monoBehaviour301_41, float number2279, int number2280)
	{
		MonoBehaviour271 monoBehaviour271_1 = MonoBehaviour397.Method00582<MonoBehaviour271>(monoBehaviour301_41.gameObject, number2279);
		monoBehaviour271_1.number567 = monoBehaviour301_41.Method05116();
		monoBehaviour271_1.number568 = number2280;
		if (number2279 <= 0f)
		{
			monoBehaviour271_1.Method02713(1f, true);
			monoBehaviour271_1.enabled = false;
		}
		return monoBehaviour271_1;
	}

	[ContextMenu("Assume value of 'From'")]
	private void Method02689()
	{
		Method00577(number567);
	}

	public void Method00577(int number2281)
	{
		Method03190().Method05119(number2281);
	}

	protected override void Method00571(float number2282, bool flag1123)
	{
		Method00577(Mathf.RoundToInt((float)number567 * (1f - number2282) + (float)number568 * number2282));
		if (!flag396)
		{
			return;
		}
		if (monoBehaviour203_4 == null)
		{
			monoBehaviour203_4 = Class147.Method03080<MonoBehaviour203>(base.gameObject);
			if (monoBehaviour203_4 == null)
			{
				flag396 = false;
				return;
			}
		}
		monoBehaviour203_4.Method00994(true);
	}

	public void Method05119(int number2283)
	{
		Method00577(number2283);
	}

	[SpecialName]
	public int Method00570()
	{
		return Method03190().Method05116();
	}

	public virtual void Method00579()
	{
		number567 = Method00570();
	}
}
