using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("NGUI/Tween/Tween Rotation")]
public class MonoBehaviour121 : MonoBehaviour397
{
	public Vector3 vector3_52;

	public Vector3 vector3_53;

	public bool flag185;

	private Transform transform51;

	public Transform TransformProp9
	{
		get
		{
			return Method00902();
		}
	}

	[Obsolete("Use 'value' instead")]
	public Quaternion RotationProp3
	{
		get
		{
			return Method02823();
		}
		set
		{
			Method02821(value);
		}
	}

	public Quaternion RotationProp4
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

	private void Method02820()
	{
		Method00577(Quaternion.Euler(vector3_52));
	}

	public void Method02821(Quaternion rotation31)
	{
		Method00577(rotation31);
	}

	[SpecialName]
	public Quaternion Method02822()
	{
		return Method00902().localRotation;
	}

	[SpecialName]
	public void Method00205(Quaternion rotation32)
	{
		Method00902().localRotation = rotation32;
	}

	[ContextMenu("Set 'From' to current value")]
	public override void Method00574()
	{
		vector3_52 = Method00578().eulerAngles;
	}

	[ContextMenu("Assume value of 'From'")]
	private void Method02689()
	{
		Method00577(Quaternion.Euler(vector3_52));
	}

	public Quaternion Method02823()
	{
		return Method00578();
	}

	protected override void Method00571(float number1641, bool flag852)
	{
		Method00577((!flag185) ? Quaternion.Euler(new Vector3(Mathf.Lerp(vector3_52.x, vector3_53.x, number1641), Mathf.Lerp(vector3_52.y, vector3_53.y, number1641), Mathf.Lerp(vector3_52.z, vector3_53.z, number1641))) : Quaternion.Slerp(Quaternion.Euler(vector3_52), Quaternion.Euler(vector3_53), number1641));
	}

	public Transform Method00902()
	{
		if (transform51 == null)
		{
			transform51 = base.transform;
		}
		return transform51;
	}

	[SpecialName]
	public Quaternion Method02824()
	{
		return Method02822();
	}

	[SpecialName]
	public void Method00204(Quaternion rotation33)
	{
		Method00902().localRotation = rotation33;
	}

	[ContextMenu("Set 'To' to current value")]
	public override void Method00580()
	{
		vector3_53 = Method00578().eulerAngles;
	}

	public void Method00577(Quaternion rotation34)
	{
		Method00902().localRotation = rotation34;
	}

	public Quaternion Method00578()
	{
		return Method00902().localRotation;
	}

	public static MonoBehaviour121 Method00582(GameObject gameObject207, float number1642, Quaternion rotation35)
	{
		MonoBehaviour121 monoBehaviour121_1 = MonoBehaviour397.Method00582<MonoBehaviour121>(gameObject207, number1642);
		monoBehaviour121_1.vector3_52 = monoBehaviour121_1.Method00578().eulerAngles;
		monoBehaviour121_1.vector3_53 = rotation35.eulerAngles;
		if (number1642 <= 0f)
		{
			monoBehaviour121_1.Method02713(1f, true);
			monoBehaviour121_1.enabled = false;
		}
		return monoBehaviour121_1;
	}

	[ContextMenu("Assume value of 'To'")]
	private void Method02692()
	{
		Method00577(Quaternion.Euler(vector3_53));
	}
}
