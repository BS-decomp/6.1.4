using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteInEditMode]
public class MonoBehaviour159 : MonoBehaviour
{
	public Vector3 vector3_65 = Vector3.zero;

	public Vector3 vector3_66 = Vector3.one;

	public MonoBehaviour071 monoBehaviour071_1;

	[HideInInspector]
	public float number340 = 1000f;

	private Transform transform62;

	private Vector3[] arrayOfVector3_10 = new Vector3[8]
	{
		new Vector3(0.5f, -0.5f, 0.5f),
		new Vector3(-0.5f, -0.5f, 0.5f),
		new Vector3(0.5f, 0.5f, 0.5f),
		new Vector3(-0.5f, 0.5f, 0.5f),
		new Vector3(0.5f, 0.5f, -0.5f),
		new Vector3(-0.5f, 0.5f, -0.5f),
		new Vector3(0.5f, -0.5f, -0.5f),
		new Vector3(-0.5f, -0.5f, -0.5f)
	};

	private Vector3[] arrayOfVector3_11 = new Vector3[8];

	public Transform TransformProp11
	{
		get
		{
			return Method00902();
		}
	}

	public bool Method03557(Ray ray11, float number1915)
	{
		Method03561();
		number340 = Class226.Method04558(arrayOfVector3_11[1], arrayOfVector3_11[2], arrayOfVector3_11[0], ray11);
		if (number340 < number1915)
		{
			return false;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[1], arrayOfVector3_11[5], arrayOfVector3_11[4], ray11);
		if (number340 < number1915)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[2], arrayOfVector3_11[1], arrayOfVector3_11[0], ray11);
		if (number340 < number1915)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[2], arrayOfVector3_11[3], arrayOfVector3_11[8], ray11);
		if (number340 < number1915)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[7], arrayOfVector3_11[4], arrayOfVector3_11[2], ray11);
		if (number340 < number1915)
		{
			return false;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[7], arrayOfVector3_11[7], arrayOfVector3_11[4], ray11);
		if (number340 < number1915)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[1], arrayOfVector3_11[0], arrayOfVector3_11[4], ray11);
		if (number340 < number1915)
		{
			return false;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[5], arrayOfVector3_11[0], arrayOfVector3_11[0], ray11);
		if (number340 < number1915)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[1], arrayOfVector3_11[4], arrayOfVector3_11[1], ray11);
		if (number340 < number1915)
		{
			return false;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[0], arrayOfVector3_11[4], arrayOfVector3_11[5], ray11);
		if (number340 < number1915)
		{
			return false;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[8], arrayOfVector3_11[0], arrayOfVector3_11[0], ray11);
		if (number340 < number1915)
		{
			return false;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[4], arrayOfVector3_11[5], arrayOfVector3_11[1], ray11);
		if (number340 < number1915)
		{
			return true;
		}
		return false;
	}

	[SpecialName]
	public Transform Method03558()
	{
		if (transform62 == null)
		{
			transform62 = base.transform;
		}
		return transform62;
	}

	public bool Method03559(Ray ray12, float number1916)
	{
		Method03561();
		number340 = Class226.Method04558(arrayOfVector3_11[1], arrayOfVector3_11[4], arrayOfVector3_11[0], ray12);
		if (number340 < number1916)
		{
			return false;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[1], arrayOfVector3_11[5], arrayOfVector3_11[8], ray12);
		if (number340 < number1916)
		{
			return false;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[4], arrayOfVector3_11[3], arrayOfVector3_11[8], ray12);
		if (number340 < number1916)
		{
			return false;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[2], arrayOfVector3_11[2], arrayOfVector3_11[8], ray12);
		if (number340 < number1916)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[0], arrayOfVector3_11[8], arrayOfVector3_11[3], ray12);
		if (number340 < number1916)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[8], arrayOfVector3_11[8], arrayOfVector3_11[0], ray12);
		if (number340 < number1916)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[8], arrayOfVector3_11[0], arrayOfVector3_11[0], ray12);
		if (number340 < number1916)
		{
			return false;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[3], arrayOfVector3_11[1], arrayOfVector3_11[1], ray12);
		if (number340 < number1916)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[0], arrayOfVector3_11[5], arrayOfVector3_11[0], ray12);
		if (number340 < number1916)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[0], arrayOfVector3_11[2], arrayOfVector3_11[1], ray12);
		if (number340 < number1916)
		{
			return false;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[1], arrayOfVector3_11[5], arrayOfVector3_11[0], ray12);
		if (number340 < number1916)
		{
			return false;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[8], arrayOfVector3_11[0], arrayOfVector3_11[8], ray12);
		if (number340 < number1916)
		{
			return false;
		}
		return true;
	}

	public bool Method03560(Ray ray13, float number1917)
	{
		Method03561();
		number340 = Class226.Method04558(arrayOfVector3_11[0], arrayOfVector3_11[3], arrayOfVector3_11[1], ray13);
		if (number340 < number1917)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[0], arrayOfVector3_11[2], arrayOfVector3_11[3], ray13);
		if (number340 < number1917)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[2], arrayOfVector3_11[5], arrayOfVector3_11[3], ray13);
		if (number340 < number1917)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[2], arrayOfVector3_11[4], arrayOfVector3_11[5], ray13);
		if (number340 < number1917)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[4], arrayOfVector3_11[7], arrayOfVector3_11[5], ray13);
		if (number340 < number1917)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[4], arrayOfVector3_11[6], arrayOfVector3_11[7], ray13);
		if (number340 < number1917)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[6], arrayOfVector3_11[1], arrayOfVector3_11[7], ray13);
		if (number340 < number1917)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[6], arrayOfVector3_11[0], arrayOfVector3_11[1], ray13);
		if (number340 < number1917)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[1], arrayOfVector3_11[5], arrayOfVector3_11[7], ray13);
		if (number340 < number1917)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[1], arrayOfVector3_11[3], arrayOfVector3_11[5], ray13);
		if (number340 < number1917)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[6], arrayOfVector3_11[2], arrayOfVector3_11[0], ray13);
		if (number340 < number1917)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[6], arrayOfVector3_11[4], arrayOfVector3_11[2], ray13);
		if (number340 < number1917)
		{
			return true;
		}
		return false;
	}

	[SpecialName]
	public Transform Method02004()
	{
		if (transform62 == null)
		{
			transform62 = base.transform;
		}
		return transform62;
	}

	public void Method03561()
	{
		for (int i = 0; i < 8; i++)
		{
			arrayOfVector3_11[i].x = (arrayOfVector3_10[i].x + vector3_65.x) * vector3_66.x;
			arrayOfVector3_11[i].y = (arrayOfVector3_10[i].y + vector3_65.y) * vector3_66.y;
			arrayOfVector3_11[i].z = (arrayOfVector3_10[i].z + vector3_65.z) * vector3_66.z;
			arrayOfVector3_11[i] = Method00902().TransformPoint(arrayOfVector3_11[i]);
		}
	}

	[SpecialName]
	public Transform Method00980()
	{
		if (transform62 == null)
		{
			transform62 = base.transform;
		}
		return transform62;
	}

	public Transform Method00902()
	{
		if (transform62 == null)
		{
			transform62 = base.transform;
		}
		return transform62;
	}

	public bool Method03562(Ray ray14, float number1918)
	{
		Method03561();
		number340 = Class226.Method04558(arrayOfVector3_11[0], arrayOfVector3_11[5], arrayOfVector3_11[0], ray14);
		if (number340 < number1918)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[0], arrayOfVector3_11[7], arrayOfVector3_11[3], ray14);
		if (number340 < number1918)
		{
			return false;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[3], arrayOfVector3_11[6], arrayOfVector3_11[0], ray14);
		if (number340 < number1918)
		{
			return false;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[2], arrayOfVector3_11[3], arrayOfVector3_11[1], ray14);
		if (number340 < number1918)
		{
			return false;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[3], arrayOfVector3_11[8], arrayOfVector3_11[0], ray14);
		if (number340 < number1918)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[2], arrayOfVector3_11[1], arrayOfVector3_11[7], ray14);
		if (number340 < number1918)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[8], arrayOfVector3_11[0], arrayOfVector3_11[8], ray14);
		if (number340 < number1918)
		{
			return false;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[8], arrayOfVector3_11[0], arrayOfVector3_11[0], ray14);
		if (number340 < number1918)
		{
			return false;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[0], arrayOfVector3_11[7], arrayOfVector3_11[7], ray14);
		if (number340 < number1918)
		{
			return true;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[0], arrayOfVector3_11[5], arrayOfVector3_11[4], ray14);
		if (number340 < number1918)
		{
			return false;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[8], arrayOfVector3_11[1], arrayOfVector3_11[0], ray14);
		if (number340 < number1918)
		{
			return false;
		}
		number340 = Class226.Method04558(arrayOfVector3_11[2], arrayOfVector3_11[8], arrayOfVector3_11[3], ray14);
		if (number340 < number1918)
		{
			return false;
		}
		return false;
	}
}
