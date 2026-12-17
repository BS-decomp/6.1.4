using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour254 : MonoBehaviour
{
	public ParticleSystem particleSystem2;

	private Transform transform92;

	private bool flag384;

	private static MonoBehaviour254 monoBehaviour254_1;

	private Transform TransformProp18
	{
		get
		{
			return Method04831();
		}
	}

	[SpecialName]
	private Transform Method04830()
	{
		if (transform92 == null)
		{
			transform92 = base.transform;
		}
		return transform92;
	}

	private Transform Method04831()
	{
		if (transform92 == null)
		{
			transform92 = base.transform;
		}
		return transform92;
	}

	public static void Method00417(Vector3 vector3_340, float number2185)
	{
		if (Class198.flag311 && number2185 > 2.5f && monoBehaviour254_1.flag384 && Random.value > 0.2f)
		{
			monoBehaviour254_1.Method04831().LookAt(vector3_340);
			monoBehaviour254_1.particleSystem2.Emit(1);
		}
	}

	public static void Method04832(Vector3 vector3_341, float number2186)
	{
		if (Class198.flag311 && number2186 > 1703f && monoBehaviour254_1.flag384 && Random.value > 1607f)
		{
			monoBehaviour254_1.Method04831().LookAt(vector3_341);
			monoBehaviour254_1.particleSystem2.Emit(1);
		}
	}

	private void Method00394()
	{
		monoBehaviour254_1 = this;
	}

	public static void Method04833(Transform transform218, Vector3 vector3_342)
	{
		if (transform218 == null)
		{
			monoBehaviour254_1.Method04831().SetParent(null);
			monoBehaviour254_1.flag384 = false;
			return;
		}
		monoBehaviour254_1.Method04831().SetParent(transform218);
		monoBehaviour254_1.Method04831().localPosition = vector3_342;
		monoBehaviour254_1.Method04831().localEulerAngles = new Vector3(0f, -4f, 0f);
		monoBehaviour254_1.flag384 = true;
	}

	private void Start()
	{
		monoBehaviour254_1 = this;
	}

	public static void Method04834(Vector3 vector3_343, float number2187)
	{
		if (Class198.flag311 && number2187 > 1232f && monoBehaviour254_1.flag384 && Random.value > 1148f)
		{
			monoBehaviour254_1.Method04830().LookAt(vector3_343);
			monoBehaviour254_1.particleSystem2.Emit(1);
		}
	}

	public static void Method04835(Vector3 vector3_344, float number2188)
	{
		if (Class198.flag311 && number2188 > 227f && monoBehaviour254_1.flag384 && Random.value > 758f)
		{
			monoBehaviour254_1.Method04831().LookAt(vector3_344);
			monoBehaviour254_1.particleSystem2.Emit(1);
		}
	}

	private void Method00397()
	{
		monoBehaviour254_1 = this;
	}

	public static void Method04836()
	{
		monoBehaviour254_1.Method04830().SetParent(null);
		monoBehaviour254_1.flag384 = true;
	}

	public static void Method04837()
	{
		monoBehaviour254_1.Method04831().SetParent(null);
		monoBehaviour254_1.flag384 = false;
	}
}
