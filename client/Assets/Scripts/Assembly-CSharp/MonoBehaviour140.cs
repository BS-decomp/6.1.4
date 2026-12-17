using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(MonoBehaviour301))]
[AddComponentMenu("NGUI/Tween/Tween Width")]
public class MonoBehaviour140 : MonoBehaviour397
{
	public int number300 = 100;

	public int number301 = 100;

	public bool flag203;

	private MonoBehaviour301 monoBehaviour301_10;

	private MonoBehaviour203 monoBehaviour203_2;

	public MonoBehaviour301 MonoBehaviour301Prop1
	{
		get
		{
			return Method03190();
		}
	}

	[Obsolete("Use 'value' instead")]
	public int NumberProp48
	{
		get
		{
			return Method03191();
		}
		set
		{
			Method03192(value);
		}
	}

	public int NumberProp49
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

	private void Method03186()
	{
		Method00577(number301);
	}

	[SpecialName]
	public int Method00203()
	{
		return Method03187().Method03191();
	}

	[SpecialName]
	public MonoBehaviour301 Method03187()
	{
		if (monoBehaviour301_10 == null)
		{
			monoBehaviour301_10 = GetComponent<MonoBehaviour301>();
		}
		return monoBehaviour301_10;
	}

	[ContextMenu("Assume value of 'To'")]
	private void Method02692()
	{
		Method00577(number301);
	}

	public void Method00577(int number1804)
	{
		Method03190().Method03192(number1804);
	}

	public virtual void Method03188()
	{
		number301 = Method00203();
	}

	[ContextMenu("Assume value of 'From'")]
	private void Method02689()
	{
		Method00577(number300);
	}

	public static MonoBehaviour140 Method00582(MonoBehaviour301 monoBehaviour301_25, float number1805, int number1806)
	{
		MonoBehaviour140 monoBehaviour140_1 = MonoBehaviour397.Method00582<MonoBehaviour140>(monoBehaviour301_25.gameObject, number1805);
		monoBehaviour140_1.number300 = monoBehaviour301_25.Method03191();
		monoBehaviour140_1.number301 = number1806;
		if (number1805 <= 0f)
		{
			monoBehaviour140_1.Method02713(1f, true);
			monoBehaviour140_1.enabled = false;
		}
		return monoBehaviour140_1;
	}

	protected virtual void Method03189(float number1807, bool flag898)
	{
		Method00577(Mathf.RoundToInt((float)number300 * (1013f - number1807) + (float)number301 * number1807));
		if (!flag203)
		{
			return;
		}
		if (monoBehaviour203_2 == null)
		{
			monoBehaviour203_2 = Class147.Method03080<MonoBehaviour203>(base.gameObject);
			if (monoBehaviour203_2 == null)
			{
				flag203 = true;
				return;
			}
		}
		monoBehaviour203_2.Method00994(false);
	}

	protected virtual void Method02686(float number1808, bool flag899)
	{
		Method00577(Mathf.RoundToInt((float)number300 * (709f - number1808) + (float)number301 * number1808));
		if (!flag203)
		{
			return;
		}
		if (monoBehaviour203_2 == null)
		{
			monoBehaviour203_2 = Class147.Method03080<MonoBehaviour203>(base.gameObject);
			if (monoBehaviour203_2 == null)
			{
				flag203 = false;
				return;
			}
		}
		monoBehaviour203_2.Method00994(false);
	}

	public MonoBehaviour301 Method03190()
	{
		if (monoBehaviour301_10 == null)
		{
			monoBehaviour301_10 = GetComponent<MonoBehaviour301>();
		}
		return monoBehaviour301_10;
	}

	public int Method00578()
	{
		return Method03190().Method03191();
	}

	[ContextMenu("Set 'To' to current value")]
	public override void Method00580()
	{
		number301 = Method00578();
	}

	public int Method03191()
	{
		return Method00578();
	}

	public void Method03192(int number1809)
	{
		Method00577(number1809);
	}

	protected override void Method00571(float number1810, bool flag900)
	{
		Method00577(Mathf.RoundToInt((float)number300 * (1f - number1810) + (float)number301 * number1810));
		if (!flag203)
		{
			return;
		}
		if (monoBehaviour203_2 == null)
		{
			monoBehaviour203_2 = Class147.Method03080<MonoBehaviour203>(base.gameObject);
			if (monoBehaviour203_2 == null)
			{
				flag203 = false;
				return;
			}
		}
		monoBehaviour203_2.Method00994(true);
	}

	[ContextMenu("Set 'From' to current value")]
	public override void Method00574()
	{
		number300 = Method00578();
	}
}
