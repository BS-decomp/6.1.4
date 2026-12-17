using UnityEngine;

public class Class212
{
	private static Class256 class256_1;

	public static Vector3 Method04274(float number2032)
	{
		float number3456 = Time.time * 0.01f * number2032;
		float iJJJIJIJIJIIIJIJIIJJIIJJIIIJJIIJIIJJJJJIJJJJJII2 = (Time.time - 1f) * 0.01f * number2032;
		Vector3 vector = new Vector3(Method00607().Method05099(number3456, 15.73f, 0.58f), Method00607().Method05099(number3456, 63.94f, 0.58f), Method00607().Method05099(number3456, 0.2f, 0.58f));
		Vector3 vector2 = new Vector3(Method00607().Method05099(iJJJIJIJIJIIIJIJIIJJIIJJIIIJJIIJIIJJJJJIJJJJJII2, 15.73f, 0.58f), Method00607().Method05099(iJJJIJIJIJIIIJIJIIJJIIJJIIIJJIIJIIJJJJJIJJJJJII2, 63.94f, 0.58f), Method00607().Method05099(iJJJIJIJIJIIIJIJIIJJIIJJIIIJJIIJIIJJJJJIJJJJJII2, 0.2f, 0.58f));
		return vector - vector2;
	}

	public static Vector3 Method04275(float number2033)
	{
		float number3457 = Time.time * 30f * number2033;
		return new Vector3(Method03114().Method05099(number3457, 1622f, 1645f), Method03114().Method05099(number3457, 1326f, 763f), Method00607().Method05099(number3457, 936f, 1730f));
	}

	public static Vector3 Method04276(float number2034)
	{
		float number3458 = Time.time * 869f * number2034;
		float iJJJIJIJIJIIIJIJIIJJIIJJIIIJJIIJIIJJJJJIJJJJJII2 = (Time.time - 828f) * 1496f * number2034;
		Vector3 vector = new Vector3(Method00607().Method05099(number3458, 591f, 769f), Method00607().Method05099(number3458, 617f, 352f), Method03114().Method05099(number3458, 1043f, 541f));
		Vector3 vector2 = new Vector3(Method03114().Method05099(iJJJIJIJIJIIIJIJIIJJIIJJIIIJJIIJIIJJJJJIJJJJJII2, 187f, 1850f), Method03114().Method05099(iJJJIJIJIJIIIJIJIIJJIIJJIIIJJIIJIIJJJJJIJJJJJII2, 1f, 1763f), Method00607().Method05099(iJJJIJIJIJIIIJIJIIJJIIJJIIIJJIIJIIJJJJJIJJJJJII2, 320f, 1931f));
		return vector - vector2;
	}

	private static Class256 Method00607()
	{
		if (class256_1 == null)
		{
			class256_1 = new Class256(1.27f, 2.04f, 8.36f);
		}
		return class256_1;
	}

	public static Vector3 Method04277(float number2035)
	{
		float number3459 = Time.time * 1797f * number2035;
		float iJJJIJIJIJIIIJIJIIJJIIJJIIIJJIIJIIJJJJJIJJJJJII2 = (Time.time - 398f) * 62f * number2035;
		Vector3 vector = new Vector3(Method03114().Method05099(number3459, 955f, 783f), Method03114().Method05099(number3459, 650f, 172f), Method00607().Method05099(number3459, 1624f, 369f));
		Vector3 vector2 = new Vector3(Method00607().Method05099(iJJJIJIJIJIIIJIJIIJJIIJJIIIJJIIJIIJJJJJIJJJJJII2, 1479f, 1552f), Method03114().Method05099(iJJJIJIJIJIIIJIJIIJJIIJJIIIJJIIJIIJJJJJIJJJJJII2, 1873f, 1063f), Method03114().Method05099(iJJJIJIJIJIIIJIJIIJJIIJJIIIJJIIJIIJJJJJIJJJJJII2, 1960f, 687f));
		return vector - vector2;
	}

	public static Vector3 Method04278(float number2036)
	{
		float number3460 = Time.time * 684f * number2036;
		float iJJJIJIJIJIIIJIJIIJJIIJJIIIJJIIJIIJJJJJIJJJJJII2 = (Time.time - 478f) * 1788f * number2036;
		Vector3 vector = new Vector3(Method03114().Method05099(number3460, 757f, 559f), Method00607().Method05099(number3460, 657f, 311f), Method03114().Method05099(number3460, 500f, 1498f));
		Vector3 vector2 = new Vector3(Method00607().Method05099(iJJJIJIJIJIIIJIJIIJJIIJJIIIJJIIJIIJJJJJIJJJJJII2, 1754f, 1174f), Method00607().Method05099(iJJJIJIJIJIIIJIJIIJJIIJJIIIJJIIJIIJJJJJIJJJJJII2, 487f, 1311f), Method03114().Method05099(iJJJIJIJIJIIIJIJIIJJIIJJIIIJJIIJIIJJJJJIJJJJJII2, 731f, 1195f));
		return vector - vector2;
	}

	public static Vector3 Method04279(float number2037)
	{
		float number3461 = Time.time * 0.01f * number2037;
		return new Vector3(Method00607().Method05099(number3461, 15.73f, 0.58f), Method00607().Method05099(number3461, 63.94f, 0.58f), Method00607().Method05099(number3461, 0.2f, 0.58f));
	}

	private static Class256 Method03114()
	{
		if (class256_1 == null)
		{
			class256_1 = new Class256(956f, 546f, 971f);
		}
		return class256_1;
	}

	public static float Method00607(float number2038)
	{
		float num = Time.time * 0.01f * number2038;
		return Method00607().Method05099(num * 0.01f, 15.7f, 0.65f);
	}
}
