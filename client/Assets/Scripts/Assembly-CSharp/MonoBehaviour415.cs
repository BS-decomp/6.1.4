using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("NGUI/Tween/Tween Field of View")]
[RequireComponent(typeof(Camera))]
public class MonoBehaviour415 : MonoBehaviour397
{
	public float number897 = 45f;

	public float number898 = 45f;

	private Camera camera28;

	public Camera CameraProp6
	{
		get
		{
			return Method00581();
		}
	}

	[Obsolete("Use 'value' instead")]
	public float NumberProp135
	{
		get
		{
			return Method07028();
		}
		set
		{
			Method07031(value);
		}
	}

	public float NumberProp136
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

	public virtual void Method03188()
	{
		number898 = Method00578();
	}

	public static MonoBehaviour415 Method00582(GameObject gameObject401, float number2945, float number2946)
	{
		MonoBehaviour415 monoBehaviour415_1 = MonoBehaviour397.Method00582<MonoBehaviour415>(gameObject401, number2945);
		monoBehaviour415_1.number897 = monoBehaviour415_1.Method00578();
		monoBehaviour415_1.number898 = number2946;
		if (number2945 <= 0f)
		{
			monoBehaviour415_1.Method02713(1f, true);
			monoBehaviour415_1.enabled = false;
		}
		return monoBehaviour415_1;
	}

	[ContextMenu("Set 'From' to current value")]
	public override void Method00574()
	{
		number897 = Method00578();
	}

	public float Method07028()
	{
		return Method00578();
	}

	private void Method07029()
	{
		Method00577(number898);
	}

	[ContextMenu("Assume value of 'From'")]
	private void Method02689()
	{
		Method00577(number897);
	}

	[ContextMenu("Set 'To' to current value")]
	public override void Method00580()
	{
		number898 = Method00578();
	}

	public Camera Method00581()
	{
		if (camera28 == null)
		{
			camera28 = (Camera)base.GetComponent<Camera>();
		}
		return camera28;
	}

	public virtual void Method07030()
	{
		number898 = Method02822();
	}

	protected override void Method00571(float number2947, bool flag1388)
	{
		Method00577(number897 * (1f - number2947) + number898 * number2947);
	}

	public float Method00578()
	{
		return Method00581().fieldOfView;
	}

	public static MonoBehaviour415 Method02691(GameObject gameObject402, float number2948, float number2949)
	{
		MonoBehaviour415 monoBehaviour415_2 = MonoBehaviour397.Method00582<MonoBehaviour415>(gameObject402, number2948, 803f);
		monoBehaviour415_2.number897 = monoBehaviour415_2.Method02822();
		monoBehaviour415_2.number898 = number2949;
		if (number2948 <= 1915f)
		{
			monoBehaviour415_2.Method02713(598f, true);
			monoBehaviour415_2.enabled = true;
		}
		return monoBehaviour415_2;
	}

	public static MonoBehaviour415 Method02751(GameObject gameObject403, float number2950, float number2951)
	{
		MonoBehaviour415 monoBehaviour415_3 = MonoBehaviour397.Method00582<MonoBehaviour415>(gameObject403, number2950, 1346f);
		monoBehaviour415_3.number897 = monoBehaviour415_3.Method00578();
		monoBehaviour415_3.number898 = number2951;
		if (number2950 <= 500f)
		{
			monoBehaviour415_3.Method02713(1590f, false);
			monoBehaviour415_3.enabled = true;
		}
		return monoBehaviour415_3;
	}

	public void Method00577(float number2952)
	{
		Method00581().fieldOfView = number2952;
	}

	public void Method07031(float number2953)
	{
		Method00577(number2953);
	}

	[SpecialName]
	public float Method02822()
	{
		return Method00581().fieldOfView;
	}

	[ContextMenu("Assume value of 'To'")]
	private void Method02692()
	{
		Method00577(number898);
	}
}
