using System;
using UnityEngine;

public class MonoBehaviour029 : MonoBehaviour
{
	public enum Enum007
	{
		Off = 0,
		Zero = 1,
		One = 2
	}

	[Serializable]
	public class TransformData
	{
		public Transform target;

		public Enum007 Position;

		public Enum007 Rotation;

		public Enum007 Scale = Enum007.One;
	}

	public TransformData[] arrayOfTransformData1 = new TransformData[0];

	private static Vector3 vector3_2 = new Vector3(MonoBehaviour403.int0, MonoBehaviour403.int0, MonoBehaviour403.int0);

	private static Vector3 vector3_3 = new Vector3(MonoBehaviour403.int1, MonoBehaviour403.int1, MonoBehaviour403.int1);

	private void Method00930()
	{
		Method00933();
	}

	private void Method00931()
	{
		Method00933();
	}

	private void Method00932()
	{
		Method00933();
	}

	private void Method00585()
	{
		Method00933();
	}

	private void OnEnable()
	{
		Method00933();
	}

	private void Method00727()
	{
		Method00933();
	}

	public void Method00933()
	{
		for (int i = 0; i < arrayOfTransformData1.Length; i++)
		{
			if (!(arrayOfTransformData1[i].target == null) && arrayOfTransformData1[i].target.hasChanged)
			{
				if (Method00934(arrayOfTransformData1[i].target.localPosition, arrayOfTransformData1[i].Position))
				{
					MonoBehaviour178.Method00934();
				}
				else if (Method00934(arrayOfTransformData1[i].target.localEulerAngles, arrayOfTransformData1[i].Rotation))
				{
					MonoBehaviour178.Method00934();
				}
				else if (Method00934(arrayOfTransformData1[i].target.localScale, arrayOfTransformData1[i].Scale))
				{
					MonoBehaviour178.Method00934();
				}
			}
		}
	}

	private bool Method00934(Vector3 vector3_209, Enum007 enum007_1)
	{
		switch (enum007_1)
		{
		case Enum007.Zero:
			return vector3_209 != vector3_2;
		case Enum007.One:
			return vector3_209 != vector3_3;
		default:
			return false;
		}
	}
}
