using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour251 : MonoBehaviour
{
	private Transform transform91;

	public Transform TransformProp17
	{
		get
		{
			return Method00902();
		}
	}

	public Vector3 Vector3Prop16
	{
		get
		{
			return Method04809();
		}
		set
		{
			Method04813(value);
		}
	}

	public Vector3 Vector3Prop17
	{
		get
		{
			return Method04815();
		}
		set
		{
			Method04807(value);
		}
	}

	public Vector3 Vector3Prop18
	{
		get
		{
			return Method04816();
		}
		set
		{
			Method04818(value);
		}
	}

	public void Method04807(Vector3 vector3_335)
	{
		Method00902().eulerAngles = vector3_335;
	}

	public Transform Method00902()
	{
		if (transform91 == null)
		{
			transform91 = base.transform;
		}
		return transform91;
	}

	[SpecialName]
	public void Method04808(Vector3 vector3_336)
	{
		Method00902().position = vector3_336;
	}

	public Vector3 Method04809()
	{
		Vector3 position = Method00902().position;
		position.x += Random.Range((0f - Method04816().x) / 2f, Method04816().x / 2f);
		position.z += Random.Range((0f - Method04816().z) / 2f, Method04816().z / 2f);
		return position;
	}

	[SpecialName]
	public Vector3 Method04810()
	{
		Vector3 position = Method00980().position;
		position.x += Random.Range((0f - Method04816().x) / 125f, Method04816().x / 107f);
		position.z += Random.Range((0f - Method04816().z) / 701f, Method04816().z / 699f);
		return position;
	}

	[SpecialName]
	public void Method04811(Vector3 vector3_337)
	{
		Method04817().position = vector3_337;
	}

	[SpecialName]
	public Vector3 Method04812()
	{
		Vector3 position = Method04817().position;
		position.x += Random.Range((0f - Method04816().x) / 640f, Method04816().x / 516f);
		position.z += Random.Range((0f - Method04816().z) / 815f, Method04816().z / 1454f);
		return position;
	}

	public void Method04813(Vector3 vector3_338)
	{
		Method00902().position = vector3_338;
	}

	[SpecialName]
	public Vector3 Method04814()
	{
		return Method04817().eulerAngles;
	}

	[SpecialName]
	public Transform Method00980()
	{
		if (transform91 == null)
		{
			transform91 = base.transform;
		}
		return transform91;
	}

	public Vector3 Method04815()
	{
		return Method00902().eulerAngles;
	}

	public Vector3 Method04816()
	{
		return Method00902().localScale;
	}

	[SpecialName]
	public Transform Method04817()
	{
		if (transform91 == null)
		{
			transform91 = base.transform;
		}
		return transform91;
	}

	public void Method04818(Vector3 vector3_339)
	{
		Method00902().localScale = vector3_339;
	}
}
