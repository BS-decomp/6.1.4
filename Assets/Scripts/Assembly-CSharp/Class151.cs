using UnityEngine;

public static class Class151
{
	private static float number309 = 0.1f;

	private static float number310 = 1f;

	private static bool flag207 = false;

	private static float number311 = 1f;

	public static float number312 = Time.fixedDeltaTime;

	public static float NumberProp50
	{
		get
		{
			return Method03211();
		}
		set
		{
			Method03212(value);
		}
	}

	public static float NumberProp51
	{
		get
		{
			return Method03213();
		}
	}

	public static bool FlagProp68
	{
		get
		{
			return Method03216();
		}
		set
		{
			Method03217(value);
		}
	}

	public static float Method03211()
	{
		return Time.timeScale;
	}

	public static void Method03212(float number1813)
	{
		number1813 = Method03215(number1813);
		Time.timeScale = number1813;
		Time.fixedDeltaTime = number312 * Time.timeScale;
	}

	public static float Method03213()
	{
		return MonoBehaviour403.float1 / (Time.timeScale * (MonoBehaviour403.float002 / Time.fixedDeltaTime));
	}

	public static void Method03214(float number1815, float number1814)
	{
		if (Method03211() != number1815)
		{
			number1815 = Method03215(number1815);
			Method03212(Mathf.Lerp(Method03211(), number1815, Time.deltaTime * 60f * number1814));
			if (Mathf.Abs(Method03211() - number1815) < 0.01f)
			{
				Method03212(number1815);
			}
		}
	}

	private static float Method03215(float number1816)
	{
		if (number1816 < number309 || number1816 > number310)
		{
			number1816 = Mathf.Clamp(number1816, number309, number310);
			Debug.LogWarning("Warning: (vp_TimeUtility) TimeScale was clamped to within the supported range (" + number309 + " - " + number310 + ").");
		}
		return number1816;
	}

	public static bool Method03216()
	{
		return flag207;
	}

	public static void Method03217(bool flag902)
	{
		if (flag902)
		{
			if (!flag207)
			{
				flag207 = true;
				number311 = Time.timeScale;
				Time.timeScale = 0f;
			}
		}
		else if (flag207)
		{
			flag207 = false;
			Time.timeScale = number311;
			number311 = 1f;
		}
	}
}
