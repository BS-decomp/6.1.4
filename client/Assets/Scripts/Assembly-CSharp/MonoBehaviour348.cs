using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("NGUI/Tween/Tween Position")]
public class MonoBehaviour348 : MonoBehaviour397
{
	public Vector3 vector3_143;

	public Vector3 vector3_144;

	[HideInInspector]
	public bool flag492;

	private Transform transform121;

	private MonoBehaviour028 monoBehaviour028_4;

	public Transform TransformProp25
	{
		get
		{
			return Method00902();
		}
	}

	[Obsolete("Use 'value' instead")]
	public Vector3 Vector3Prop21
	{
		get
		{
			return Method06037();
		}
		set
		{
			Method06036(value);
		}
	}

	public Vector3 Vector3Prop22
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

	public static MonoBehaviour348 Method00582(GameObject gameObject361, float number2648, Vector3 vector3_378, bool flag1259)
	{
		MonoBehaviour348 monoBehaviour348_2 = MonoBehaviour397.Method00582<MonoBehaviour348>(gameObject361, number2648);
		monoBehaviour348_2.flag492 = flag1259;
		monoBehaviour348_2.vector3_143 = monoBehaviour348_2.Method00578();
		monoBehaviour348_2.vector3_144 = vector3_378;
		if (number2648 <= 0f)
		{
			monoBehaviour348_2.Method02713(1f, true);
			monoBehaviour348_2.enabled = false;
		}
		return monoBehaviour348_2;
	}

	public static MonoBehaviour348 Method00582(GameObject gameObject362, float number2649, Vector3 vector3_379)
	{
		MonoBehaviour348 monoBehaviour348_3 = MonoBehaviour397.Method00582<MonoBehaviour348>(gameObject362, number2649);
		monoBehaviour348_3.vector3_143 = monoBehaviour348_3.Method00578();
		monoBehaviour348_3.vector3_144 = vector3_379;
		if (number2649 <= 0f)
		{
			monoBehaviour348_3.Method02713(1f, true);
			monoBehaviour348_3.enabled = false;
		}
		return monoBehaviour348_3;
	}

	public void Method06036(Vector3 vector3_380)
	{
		Method00577(vector3_380);
	}

	public Transform Method00902()
	{
		if (transform121 == null)
		{
			transform121 = base.transform;
		}
		return transform121;
	}

	[ContextMenu("Set 'To' to current value")]
	public override void Method00580()
	{
		vector3_144 = Method00578();
	}

	public virtual void Method02752()
	{
		vector3_143 = Method00578();
	}

	protected override void Method00571(float number2650, bool flag1260)
	{
		Method00577(vector3_143 * (1f - number2650) + vector3_144 * number2650);
	}

	public void Method00577(Vector3 vector3_381)
	{
		if (monoBehaviour028_4 == null || !monoBehaviour028_4.Method00910() || flag492)
		{
			if (flag492)
			{
				Method00902().position = vector3_381;
			}
			else
			{
				Method00902().localPosition = vector3_381;
			}
		}
		else
		{
			vector3_381 -= Method00902().localPosition;
			Class155.Method03306(monoBehaviour028_4, vector3_381.x, vector3_381.y);
		}
	}

	[ContextMenu("Assume value of 'To'")]
	private void Method02692()
	{
		Method00577(vector3_144);
	}

	public Vector3 Method06037()
	{
		return Method00578();
	}

	[ContextMenu("Assume value of 'From'")]
	private void Method02689()
	{
		Method00577(vector3_143);
	}

	public static MonoBehaviour348 Method02691(GameObject gameObject363, float number2651, Vector3 vector3_382, bool flag1261)
	{
		MonoBehaviour348 monoBehaviour348_4 = MonoBehaviour397.Method00582<MonoBehaviour348>(gameObject363, number2651, 1917f);
		monoBehaviour348_4.flag492 = flag1261;
		monoBehaviour348_4.vector3_143 = monoBehaviour348_4.Method00578();
		monoBehaviour348_4.vector3_144 = vector3_382;
		if (number2651 <= 1044f)
		{
			monoBehaviour348_4.Method02713(1099f, false);
			monoBehaviour348_4.enabled = false;
		}
		return monoBehaviour348_4;
	}

	[ContextMenu("Set 'From' to current value")]
	public override void Method00574()
	{
		vector3_143 = Method00578();
	}

	[SpecialName]
	public void Method06038(Vector3 vector3_383)
	{
		Method00577(vector3_383);
	}

	private void Method06039()
	{
		Method00577(vector3_143);
	}

	private void Method02820()
	{
		Method00577(vector3_143);
	}

	private void Awake()
	{
		monoBehaviour028_4 = GetComponent<MonoBehaviour028>();
	}

	public Vector3 Method00578()
	{
		return (!flag492) ? Method00902().localPosition : Method00902().position;
	}

	[SpecialName]
	public void Method06040(Vector3 vector3_384)
	{
		Method00577(vector3_384);
	}
}
