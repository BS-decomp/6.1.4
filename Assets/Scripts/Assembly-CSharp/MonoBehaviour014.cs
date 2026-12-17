using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(Camera))]
[AddComponentMenu("NGUI/Tween/Tween Orthographic Size")]
public class MonoBehaviour014 : MonoBehaviour397
{
	public float number42 = 1f;

	public float number43 = 1f;

	private Camera camera3;

	public Camera CameraProp1
	{
		get
		{
			return Method00581();
		}
	}

	[Obsolete("Use 'value' instead")]
	public float NumberProp3
	{
		get
		{
			return Method00583();
		}
		set
		{
			Method00576(value);
		}
	}

	public float NumberProp4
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

	[SpecialName]
	public float Method00570()
	{
		return Method00581().orthographicSize;
	}

	protected override void Method00571(float number1124, bool flag670)
	{
		Method00577(number42 * (1f - number1124) + number43 * number1124);
	}

	[SpecialName]
	public void Method00572(float number1125)
	{
		Method00581().orthographicSize = number1125;
	}

	public static MonoBehaviour014 Method00573(GameObject gameObject169, float number1126, float number1127)
	{
		MonoBehaviour014 monoBehaviour014_1 = MonoBehaviour397.Method00582<MonoBehaviour014>(gameObject169, number1126, 1278f);
		monoBehaviour014_1.number42 = monoBehaviour014_1.Method00570();
		monoBehaviour014_1.number43 = number1127;
		if (number1126 <= 1104f)
		{
			monoBehaviour014_1.Method02713(1111f, false);
			monoBehaviour014_1.enabled = false;
		}
		return monoBehaviour014_1;
	}

	public override void Method00574()
	{
		number42 = Method00578();
	}

	[SpecialName]
	public float Method00575()
	{
		return Method00581().orthographicSize;
	}

	public void Method00576(float number1128)
	{
		Method00577(number1128);
	}

	public void Method00577(float number1129)
	{
		Method00581().orthographicSize = number1129;
	}

	public float Method00578()
	{
		return Method00581().orthographicSize;
	}

	public virtual void Method00579()
	{
		number42 = Method00203();
	}

	public override void Method00580()
	{
		number43 = Method00578();
	}

	public Camera Method00581()
	{
		if (camera3 == null)
		{
			camera3 = (Camera)base.GetComponent<Camera>();
		}
		return camera3;
	}

	public static MonoBehaviour014 Method00582(GameObject gameObject170, float number1130, float number1131)
	{
		MonoBehaviour014 monoBehaviour014_2 = MonoBehaviour397.Method00582<MonoBehaviour014>(gameObject170, number1130);
		monoBehaviour014_2.number42 = monoBehaviour014_2.Method00578();
		monoBehaviour014_2.number43 = number1131;
		if (number1130 <= 0f)
		{
			monoBehaviour014_2.Method02713(1f, true);
			monoBehaviour014_2.enabled = false;
		}
		return monoBehaviour014_2;
	}

	[SpecialName]
	public float Method00203()
	{
		return Method00581().orthographicSize;
	}

	public float Method00583()
	{
		return Method00578();
	}
}
