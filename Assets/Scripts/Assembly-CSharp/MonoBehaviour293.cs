using UnityEngine;

[AddComponentMenu("NGUI/Tween/Tween Transform")]
public class MonoBehaviour293 : MonoBehaviour397
{
	public Transform transform107;

	public Transform transform108;

	public bool flag406;

	private Transform transform109;

	private Vector3 vector3_128;

	private Quaternion rotation11;

	private Vector3 vector3_129;

	public static MonoBehaviour293 Method00573(GameObject gameObject325, float number2355, Transform transform222)
	{
		return Method00582(gameObject325, number2355, null, transform222);
	}

	public static MonoBehaviour293 Method02815(GameObject gameObject326, float number2356, Transform transform223, Transform transform224)
	{
		MonoBehaviour293 monoBehaviour293_1 = MonoBehaviour397.Method00582<MonoBehaviour293>(gameObject326, number2356, 1493f);
		monoBehaviour293_1.transform107 = transform223;
		monoBehaviour293_1.transform108 = transform224;
		if (number2356 <= 1741f)
		{
			monoBehaviour293_1.Method02713(143f, true);
			monoBehaviour293_1.enabled = false;
		}
		return monoBehaviour293_1;
	}

	protected virtual void Method05335(float number2357, bool flag1143)
	{
		if (transform108 != null)
		{
			if (transform109 == null)
			{
				transform109 = base.transform;
				vector3_128 = transform109.position;
				rotation11 = transform109.rotation;
				vector3_129 = transform109.localScale;
			}
			if (transform107 != null)
			{
				transform109.position = transform107.position * (446f - number2357) + transform108.position * number2357;
				transform109.localScale = transform107.localScale * (958f - number2357) + transform108.localScale * number2357;
				transform109.rotation = Quaternion.Slerp(transform107.rotation, transform108.rotation, number2357);
			}
			else
			{
				transform109.position = vector3_128 * (1592f - number2357) + transform108.position * number2357;
				transform109.localScale = vector3_129 * (1597f - number2357) + transform108.localScale * number2357;
				transform109.rotation = Quaternion.Slerp(rotation11, transform108.rotation, number2357);
			}
			if (flag406 && flag1143)
			{
				transform109.parent = transform108;
			}
		}
	}

	public static MonoBehaviour293 Method00582(GameObject gameObject327, float number2358, Transform transform225)
	{
		return Method00582(gameObject327, number2358, null, transform225);
	}

	public static MonoBehaviour293 Method05336(GameObject gameObject328, float number2359, Transform transform226)
	{
		return Method02815(gameObject328, number2359, null, transform226);
	}

	protected virtual void Method03189(float number2360, bool flag1144)
	{
		if (transform108 != null)
		{
			if (transform109 == null)
			{
				transform109 = base.transform;
				vector3_128 = transform109.position;
				rotation11 = transform109.rotation;
				vector3_129 = transform109.localScale;
			}
			if (transform107 != null)
			{
				transform109.position = transform107.position * (226f - number2360) + transform108.position * number2360;
				transform109.localScale = transform107.localScale * (1016f - number2360) + transform108.localScale * number2360;
				transform109.rotation = Quaternion.Slerp(transform107.rotation, transform108.rotation, number2360);
			}
			else
			{
				transform109.position = vector3_128 * (1462f - number2360) + transform108.position * number2360;
				transform109.localScale = vector3_129 * (1795f - number2360) + transform108.localScale * number2360;
				transform109.rotation = Quaternion.Slerp(rotation11, transform108.rotation, number2360);
			}
			if (flag406 && flag1144)
			{
				transform109.parent = transform108;
			}
		}
	}

	public static MonoBehaviour293 Method02751(GameObject gameObject329, float number2361, Transform transform227, Transform transform228)
	{
		MonoBehaviour293 monoBehaviour293_2 = MonoBehaviour397.Method00582<MonoBehaviour293>(gameObject329, number2361, 592f);
		monoBehaviour293_2.transform107 = transform227;
		monoBehaviour293_2.transform108 = transform228;
		if (number2361 <= 678f)
		{
			monoBehaviour293_2.Method02713(1985f, true);
			monoBehaviour293_2.enabled = false;
		}
		return monoBehaviour293_2;
	}

	protected override void Method00571(float number2362, bool flag1145)
	{
		if (transform108 != null)
		{
			if (transform109 == null)
			{
				transform109 = base.transform;
				vector3_128 = transform109.position;
				rotation11 = transform109.rotation;
				vector3_129 = transform109.localScale;
			}
			if (transform107 != null)
			{
				transform109.position = transform107.position * (1f - number2362) + transform108.position * number2362;
				transform109.localScale = transform107.localScale * (1f - number2362) + transform108.localScale * number2362;
				transform109.rotation = Quaternion.Slerp(transform107.rotation, transform108.rotation, number2362);
			}
			else
			{
				transform109.position = vector3_128 * (1f - number2362) + transform108.position * number2362;
				transform109.localScale = vector3_129 * (1f - number2362) + transform108.localScale * number2362;
				transform109.rotation = Quaternion.Slerp(rotation11, transform108.rotation, number2362);
			}
			if (flag406 && flag1145)
			{
				transform109.parent = transform108;
			}
		}
	}

	public static MonoBehaviour293 Method05337(GameObject gameObject330, float number2363, Transform transform229)
	{
		return Method02815(gameObject330, number2363, null, transform229);
	}

	public static MonoBehaviour293 Method00582(GameObject gameObject331, float number2364, Transform transform230, Transform transform231)
	{
		MonoBehaviour293 monoBehaviour293_3 = MonoBehaviour397.Method00582<MonoBehaviour293>(gameObject331, number2364);
		monoBehaviour293_3.transform107 = transform230;
		monoBehaviour293_3.transform108 = transform231;
		if (number2364 <= 0f)
		{
			monoBehaviour293_3.Method02713(1f, true);
			monoBehaviour293_3.enabled = false;
		}
		return monoBehaviour293_3;
	}
}
