using UnityEngine;

public class Class070
{
	public enum Enum015
	{
		Position = 0,
		PositionAdditive = 1,
		Rotation = 2,
		RotationAdditive = 3,
		Scale = 4,
		ScaleAdditive = 5
	}

	protected delegate void Delegate025();

	protected Enum015 enum015_1;

	protected bool flag127 = true;

	protected Delegate025 delegate025_1;

	public Vector3 vector3_18 = Vector3.zero;

	protected Vector3 vector3_19 = Vector3.zero;

	public Vector3 vector3_20 = Vector3.zero;

	public Vector3 vector3_21 = new Vector3(MonoBehaviour403.float05, MonoBehaviour403.float05, MonoBehaviour403.float05);

	public Vector3 vector3_22 = new Vector3(0.75f, 0.75f, 0.75f);

	protected float number152 = MonoBehaviour403.float1;

	protected float number153 = MonoBehaviour403.float0;

	protected float number154 = MonoBehaviour403.float0;

	protected Vector3[] arrayOfVector3_3 = new Vector3[120];

	public float number155 = MonoBehaviour403.int10000;

	public float number156 = 1E-07f;

	public Vector3 vector3_23 = new Vector3(MonoBehaviour403.int10000, MonoBehaviour403.int10000, MonoBehaviour403.int10000);

	public Vector3 vector3_24 = new Vector3(-MonoBehaviour403.int10000, -MonoBehaviour403.int10000, -MonoBehaviour403.int10000);

	protected Transform transform24;

	public Transform TransformProp3
	{
		set
		{
			Method01717(value);
		}
	}

	private void Method01713()
	{
		transform24.localPosition += vector3_18;
	}

	public void Method01200()
	{
		vector3_19 = Vector3.zero;
		vector3_18 = vector3_20;
	}

	public void Method01262(Vector3 vector3_240)
	{
		if (Time.timeScale < MonoBehaviour403.float1)
		{
			Method01728(vector3_240, MonoBehaviour403.float1);
		}
		else
		{
			Method01733(vector3_240);
		}
	}

	public void Method01658(bool flag778 = false)
	{
		vector3_19 = Vector3.zero;
		if (flag778)
		{
			Method01724();
		}
	}

	public Class070(Transform transform163, Enum015 enum015_2, bool flag779 = true)
	{
		enum015_1 = enum015_2;
		Method01717(transform163);
		flag127 = flag779;
	}

	public void Method01714()
	{
		vector3_19 = Vector3.zero;
		vector3_18 = vector3_20;
	}

	private void Method01715()
	{
		transform24.localEulerAngles = vector3_18;
	}

	private void Method01716()
	{
	}

	public void Method01717(Transform transform164)
	{
		transform24 = transform164;
		Method01732();
	}

	private void Method01718()
	{
		transform24.localPosition = vector3_18;
	}

	private void Method01719()
	{
		transform24.localScale = vector3_18;
	}

	public void Method01720(float number1454)
	{
		number154 = number1454;
		number153 = Time.time + number1454;
		number152 = MonoBehaviour403.float0;
	}

	public void Method01721(Vector3 vector3_241, float number1455)
	{
		vector3_241 /= Time.timeScale;
		number1455 = Mathf.Clamp(number1455, MonoBehaviour403.float1, 1369f);
		Method01733(vector3_241 / number1455);
		for (int i = MonoBehaviour403.int0; i < Mathf.RoundToInt(number1455) - MonoBehaviour403.int1; i++)
		{
			arrayOfVector3_3[i] += vector3_241 / number1455;
		}
	}

	private void Method01722()
	{
		transform24.localEulerAngles += vector3_18;
	}

	private void Method01723()
	{
		transform24.localScale = vector3_18;
	}

	public void Method01724()
	{
		for (int i = MonoBehaviour403.int0; i < MonoBehaviour403.int120; i++)
		{
			arrayOfVector3_3[i] = Vector3.zero;
		}
	}

	protected void Method01725()
	{
		vector3_18 += vector3_19 * Time.timeScale;
		vector3_18.x = Mathf.Clamp(vector3_18.x, vector3_24.x, vector3_23.x);
		vector3_18.y = Mathf.Clamp(vector3_18.y, vector3_24.y, vector3_23.y);
		vector3_18.z = Mathf.Clamp(vector3_18.z, vector3_24.z, vector3_23.z);
	}

	protected void Method01726()
	{
		if (!(vector3_18 == vector3_20))
		{
			vector3_19 += Vector3.Scale(vector3_20 - vector3_18, vector3_21);
			vector3_19 = Vector3.Scale(vector3_19, vector3_22);
			vector3_19 = Vector3.ClampMagnitude(vector3_19, number155);
			if (vector3_19.sqrMagnitude > number156 * number156)
			{
				Method01729();
			}
			else
			{
				Method01714();
			}
		}
	}

	public void Method01727()
	{
		if (number153 > Time.time)
		{
			number152 = Mathf.Clamp01(MonoBehaviour403.float1 - (number153 - Time.time) / number154);
		}
		else
		{
			number152 = MonoBehaviour403.float1;
		}
		if (arrayOfVector3_3[MonoBehaviour403.int0] != Vector3.zero)
		{
			Method01733(arrayOfVector3_3[MonoBehaviour403.int0]);
			for (int i = MonoBehaviour403.int0; i < MonoBehaviour403.int120; i++)
			{
				arrayOfVector3_3[i] = ((i >= 119) ? Vector3.zero : arrayOfVector3_3[i + MonoBehaviour403.int1]);
				if (arrayOfVector3_3[i] == Vector3.zero)
				{
					break;
				}
			}
		}
		Method01726();
		delegate025_1();
	}

	public void Method01279(bool flag780 = false)
	{
		vector3_19 = Vector3.zero;
		if (flag780)
		{
			Method01724();
		}
	}

	public void Method01728(Vector3 vector3_242, float number1456)
	{
		vector3_242 /= Time.timeScale;
		number1456 = Mathf.Clamp(number1456, MonoBehaviour403.float1, 120f);
		Method01733(vector3_242 / number1456);
		for (int i = MonoBehaviour403.int0; i < Mathf.RoundToInt(number1456) - MonoBehaviour403.int1; i++)
		{
			arrayOfVector3_3[i] += vector3_242 / number1456;
		}
	}

	protected void Method01729()
	{
		vector3_18 += vector3_19 * Time.timeScale;
		vector3_18.x = Mathf.Clamp(vector3_18.x, vector3_24.x, vector3_23.x);
		vector3_18.y = Mathf.Clamp(vector3_18.y, vector3_24.y, vector3_23.y);
		vector3_18.z = Mathf.Clamp(vector3_18.z, vector3_24.z, vector3_23.z);
	}

	private void Method01730()
	{
		transform24.localScale += vector3_18;
	}

	private void Method01731()
	{
		transform24.localScale += vector3_18;
	}

	protected void Method01732()
	{
		delegate025_1 = Method01716;
		switch (enum015_1)
		{
		case Enum015.Position:
			vector3_18 = transform24.localPosition;
			if (flag127)
			{
				delegate025_1 = Method01718;
			}
			break;
		case Enum015.Rotation:
			vector3_18 = transform24.localEulerAngles;
			if (flag127)
			{
				delegate025_1 = Method01715;
			}
			break;
		case Enum015.Scale:
			vector3_18 = transform24.localScale;
			if (flag127)
			{
				delegate025_1 = Method01723;
			}
			break;
		case Enum015.PositionAdditive:
			vector3_18 = transform24.localPosition;
			if (flag127)
			{
				delegate025_1 = Method01713;
			}
			break;
		case Enum015.RotationAdditive:
			vector3_18 = transform24.localEulerAngles;
			if (flag127)
			{
				delegate025_1 = Method01722;
			}
			break;
		case Enum015.ScaleAdditive:
			vector3_18 = transform24.localScale;
			if (flag127)
			{
				delegate025_1 = Method01731;
			}
			break;
		}
		vector3_20 = vector3_18;
	}

	private void Method01733(Vector3 vector3_243)
	{
		vector3_243 *= number152;
		vector3_19 += vector3_243;
		vector3_19 = Vector3.ClampMagnitude(vector3_19, number155);
		Method01729();
	}

	private void Method01734()
	{
		transform24.localEulerAngles = vector3_18;
	}
}
