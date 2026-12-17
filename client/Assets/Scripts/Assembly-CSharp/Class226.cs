using UnityEngine;

public static class Class226
{
	public static MonoBehaviour159 monoBehaviour159_1;

	public static float number464;

	public static Vector3 vector3_108;

	public static MonoBehaviour368 monoBehaviour368_1;

	private static RaycastHit raycastHit7;

	private static Vector3 vector3_109;

	private static Vector3 vector3_110;

	private static Vector3 vector3_111;

	private static Vector3 vector3_112;

	private static Vector3 vector3_113;

	private static float number465;

	private static float number466;

	private static float number467;

	private static float number468;

	private static float number469;

	public static bool Method04556(Ray ray15, float number2110)
	{
		Class078.Method01810("nRaycast.RaycastName");
		MonoBehaviour368.Method04556(ray15, number2110);
		if (MonoBehaviour368.monoBehaviour368_2 == null)
		{
			Class078.Method01811();
			return false;
		}
		if (Physics.Raycast(ray15, out raycastHit7, number2110) && raycastHit7.distance < MonoBehaviour368.monoBehaviour368_2.monoBehaviour279_2.number583)
		{
			Class078.Method01811();
			return false;
		}
		monoBehaviour368_1 = MonoBehaviour368.monoBehaviour368_2;
		Class078.Method01811();
		return true;
	}

	public static bool Method04557(Ray ray16, float number2111, int number2112)
	{
		Class078.Method01810("nRaycast.RaycastFire");
		MonoBehaviour368.Method04557(ray16, number2111);
		if (MonoBehaviour368.monoBehaviour368_2 == null || MonoBehaviour368.monoBehaviour159_2 == null)
		{
			Class078.Method01811();
			return false;
		}
		if (Physics.Raycast(ray16, out raycastHit7, number2111, number2112) && raycastHit7.distance < MonoBehaviour368.monoBehaviour159_2.number340)
		{
			Class078.Method01811();
			return false;
		}
		monoBehaviour368_1 = MonoBehaviour368.monoBehaviour368_2;
		number464 = MonoBehaviour368.monoBehaviour159_2.number340;
		vector3_108 = ray16.GetPoint(number464);
		monoBehaviour159_1 = MonoBehaviour368.monoBehaviour159_2;
		Class078.Method01811();
		return true;
	}

	public static float Method04558(Vector3 vector3_319, Vector3 vector3_320, Vector3 vector3_318, Ray ray17)
	{
		vector3_109 = vector3_320 - vector3_319;
		vector3_110 = vector3_318 - vector3_319;
		vector3_111 = Vector3.Cross(ray17.direction, vector3_110);
		number465 = Vector3.Dot(vector3_109, vector3_111);
		if (number465 > -float.Epsilon && number465 < float.Epsilon)
		{
			return float.MaxValue;
		}
		number466 = 1f / number465;
		vector3_113 = ray17.origin - vector3_319;
		number467 = Vector3.Dot(vector3_113, vector3_111) * number466;
		if (number467 < 0f || number467 > 1f)
		{
			return float.MaxValue;
		}
		vector3_112 = Vector3.Cross(vector3_113, vector3_109);
		number468 = Vector3.Dot(ray17.direction, vector3_112) * number466;
		if (number468 < 0f || number467 + number468 > 1f)
		{
			return float.MaxValue;
		}
		number469 = Vector3.Dot(vector3_110, vector3_112) * number466;
		if (number469 > float.Epsilon)
		{
			return number469;
		}
		return float.MaxValue;
	}
}
