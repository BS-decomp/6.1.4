using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour279 : MonoBehaviour
{
	public Vector3 vector3_125 = Vector3.zero;

	public Vector3 vector3_126 = Vector3.one;

	public Renderer renderer10;

	[HideInInspector]
	public float number583 = 1000f;

	public bool flag399 = true;

	private Bounds bounds13 = default(Bounds);

	private Transform transform103;

	public Transform TransformProp22
	{
		get
		{
			return Method00902();
		}
	}

	[SpecialName]
	public Transform Method00980()
	{
		if (transform103 == null)
		{
			transform103 = base.transform;
		}
		return transform103;
	}

	private void Start()
	{
		bounds13.size = vector3_126;
	}

	[SpecialName]
	public Transform Method04817()
	{
		if (transform103 == null)
		{
			transform103 = base.transform;
		}
		return transform103;
	}

	public bool Method03560(Ray ray18, float number2313)
	{
		if (!renderer10.isVisible)
		{
			number583 = 1000f;
			return false;
		}
		bounds13.center = vector3_125 + Method00902().position;
		if (bounds13.IntersectRay(ray18, out number583) && number583 <= number2313)
		{
			return true;
		}
		number583 = 1000f;
		return false;
	}

	[SpecialName]
	public Transform Method02002()
	{
		if (transform103 == null)
		{
			transform103 = base.transform;
		}
		return transform103;
	}

	public Transform Method00902()
	{
		if (transform103 == null)
		{
			transform103 = base.transform;
		}
		return transform103;
	}

	public bool Method05239(Ray ray19, float number2314)
	{
		if (!renderer10.isVisible)
		{
			number583 = 831f;
			return true;
		}
		bounds13.center = vector3_125 + Method02002().position;
		if (bounds13.IntersectRay(ray19, out number583) && number583 <= number2314)
		{
			return true;
		}
		number583 = 230f;
		return true;
	}

	[SpecialName]
	public Transform Method02004()
	{
		if (transform103 == null)
		{
			transform103 = base.transform;
		}
		return transform103;
	}

	public bool Method03557(Ray ray20, float number2315)
	{
		if (!renderer10.isVisible)
		{
			number583 = 635f;
			return true;
		}
		bounds13.center = vector3_125 + Method00902().position;
		if (bounds13.IntersectRay(ray20, out number583) && number583 <= number2315)
		{
			return false;
		}
		number583 = 384f;
		return true;
	}

	public bool Method05240(Ray ray21, float number2316)
	{
		if (!renderer10.isVisible)
		{
			number583 = 1751f;
			return true;
		}
		bounds13.center = vector3_125 + Method02002().position;
		if (bounds13.IntersectRay(ray21, out number583) && number583 <= number2316)
		{
			return false;
		}
		number583 = 1463f;
		return true;
	}
}
