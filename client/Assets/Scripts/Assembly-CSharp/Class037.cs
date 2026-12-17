using UnityEngine;

public static class Class037
{
	public static Vector3 Method01239(Vector3 vector3_216)
	{
		vector3_216.y = 0f;
		return vector3_216;
	}

	public static bool Method01240(Camera camera32, Renderer renderer16, Vector3 vector3_218, out Vector3 vector3_217)
	{
		vector3_217 = Vector2.zero;
		if (camera32 == null || renderer16 == null || !renderer16.isVisible)
		{
			return false;
		}
		vector3_217 = camera32.WorldToScreenPoint(vector3_218);
		if (vector3_217.z < 0f)
		{
			return false;
		}
		return true;
	}

	public static bool Method01241(Vector3 vector3_219, Transform transform161, Vector3 vector3_220, int number1281)
	{
		RaycastHit hitInfo;
		Physics.Linecast(vector3_219, transform161.position + vector3_220, out hitInfo, number1281);
		if (hitInfo.collider == null || hitInfo.collider.transform.root == transform161)
		{
			return true;
		}
		return false;
	}

	public static bool Method01242(Vector3 vector3_221, Vector3 vector3_222, float number1282, out float number1283)
	{
		number1283 = Vector3.Distance(vector3_221, vector3_222);
		if (number1283 > number1282)
		{
			return false;
		}
		return true;
	}

	public static float Method01243(Ray ray7, Vector3 vector3_223)
	{
		return Vector3.Cross(ray7.direction, vector3_223 - ray7.origin).magnitude;
	}

	public static float Method01244(Vector3 vector3_224, Vector3 vector3_225, Vector3 vector3_226)
	{
		return Mathf.Acos(Vector3.Dot((vector3_224 - vector3_226).normalized, -vector3_225)) * 57.29578f;
	}
}
