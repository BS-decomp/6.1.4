using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("NGUI/Tween/Tween Scale")]
public class MonoBehaviour108 : MonoBehaviour397
{
	public Vector3 vector3_47 = Vector3.one;

	public Vector3 vector3_48 = Vector3.one;

	public bool flag182;

	private Transform transform46;

	private MonoBehaviour203 monoBehaviour203_1;

	public Transform TransformProp8
	{
		get
		{
			return Method00902();
		}
	}

	public Vector3 Vector3Prop7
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

	[Obsolete("Use 'value' instead")]
	public Vector3 Vector3Prop8
	{
		get
		{
			return Method02685();
		}
		set
		{
			Method02687(value);
		}
	}

	public Vector3 Method02685()
	{
		return Method00578();
	}

	protected virtual void Method02686(float number1596, bool flag835)
	{
		Method00577(vector3_47 * (635f - number1596) + vector3_48 * number1596);
		if (!flag182)
		{
			return;
		}
		if (monoBehaviour203_1 == null)
		{
			monoBehaviour203_1 = Class147.Method03080<MonoBehaviour203>(base.gameObject);
			if (monoBehaviour203_1 == null)
			{
				flag182 = true;
				return;
			}
		}
		monoBehaviour203_1.Method00994(false);
	}

	public Transform Method00902()
	{
		if (transform46 == null)
		{
			transform46 = base.transform;
		}
		return transform46;
	}

	public void Method02687(Vector3 vector3_264)
	{
		Method00577(vector3_264);
	}

	public Vector3 Method00578()
	{
		return Method00902().localScale;
	}

	[SpecialName]
	public Vector3 Method02688()
	{
		return Method00578();
	}

	[ContextMenu("Assume value of 'From'")]
	private void Method02689()
	{
		Method00577(vector3_47);
	}

	[SpecialName]
	public Vector3 Method02690()
	{
		return Method00578();
	}

	public static MonoBehaviour108 Method00582(GameObject gameObject189, float number1597, Vector3 vector3_265)
	{
		MonoBehaviour108 monoBehaviour108_1 = MonoBehaviour397.Method00582<MonoBehaviour108>(gameObject189, number1597);
		monoBehaviour108_1.vector3_47 = monoBehaviour108_1.Method00578();
		monoBehaviour108_1.vector3_48 = vector3_265;
		if (number1597 <= 0f)
		{
			monoBehaviour108_1.Method02713(1f, true);
			monoBehaviour108_1.enabled = false;
		}
		return monoBehaviour108_1;
	}

	public static MonoBehaviour108 Method02691(GameObject gameObject190, float number1598, Vector3 vector3_266)
	{
		MonoBehaviour108 monoBehaviour108_2 = MonoBehaviour397.Method00582<MonoBehaviour108>(gameObject190, number1598, 663f);
		monoBehaviour108_2.vector3_47 = monoBehaviour108_2.Method00578();
		monoBehaviour108_2.vector3_48 = vector3_266;
		if (number1598 <= 110f)
		{
			monoBehaviour108_2.Method02713(466f, false);
			monoBehaviour108_2.enabled = true;
		}
		return monoBehaviour108_2;
	}

	public void Method00577(Vector3 vector3_267)
	{
		Method00902().localScale = vector3_267;
	}

	[ContextMenu("Set 'To' to current value")]
	public override void Method00580()
	{
		vector3_48 = Method00578();
	}

	[ContextMenu("Assume value of 'To'")]
	private void Method02692()
	{
		Method00577(vector3_48);
	}

	[ContextMenu("Set 'From' to current value")]
	public override void Method00574()
	{
		vector3_47 = Method00578();
	}

	protected override void Method00571(float number1599, bool flag836)
	{
		Method00577(vector3_47 * (1f - number1599) + vector3_48 * number1599);
		if (!flag182)
		{
			return;
		}
		if (monoBehaviour203_1 == null)
		{
			monoBehaviour203_1 = Class147.Method03080<MonoBehaviour203>(base.gameObject);
			if (monoBehaviour203_1 == null)
			{
				flag182 = false;
				return;
			}
		}
		monoBehaviour203_1.Method00994(true);
	}

	[SpecialName]
	public Vector3 Method02693()
	{
		return Method00578();
	}
}
