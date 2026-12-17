using UnityEngine;

public static class Class238
{
	private static Vector3 vector3_115 = new Vector3(MonoBehaviour403.int0, MonoBehaviour403.int0, MonoBehaviour403.int0);

	private static Vector3 vector3_116 = new Vector3(MonoBehaviour403.int1, MonoBehaviour403.int1, MonoBehaviour403.int1);

	public static void Method04773(this Transform transform217, Enum034 enum034_3, Enum034 enum034_2, Enum034 enum034_1)
	{
		if (transform217.hasChanged)
		{
			if (Method00934(transform217.localPosition, enum034_3))
			{
				MonoBehaviour178.Method00934();
			}
			else if (Method00934(transform217.localEulerAngles, enum034_2))
			{
				MonoBehaviour178.Method00934();
			}
			else if (Method00934(transform217.localScale, enum034_1))
			{
				MonoBehaviour178.Method00934();
			}
		}
	}

	private static bool Method00934(Vector3 vector3_334, Enum034 enum034_4)
	{
		switch (enum034_4)
		{
		case Enum034.Zero:
			return vector3_334 != vector3_115;
		case Enum034.One:
			return vector3_334 != vector3_116;
		default:
			return false;
		}
	}
}
