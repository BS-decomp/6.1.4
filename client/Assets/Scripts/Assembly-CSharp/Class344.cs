using UnityEngine;

public class Class344
{
	protected bool flag560 = true;

	public Vector3 vector3_157 = Vector3.zero;

	protected Vector3 vector3_158 = Vector3.zero;

	public Vector3 vector3_159 = Vector3.zero;

	public Vector3 vector3_160 = new Vector3(MonoBehaviour403.float05, MonoBehaviour403.float05, MonoBehaviour403.float05);

	public Vector3 vector3_161 = new Vector3(0.75f, 0.75f, 0.75f);

	protected float number849 = MonoBehaviour403.float1;

	protected float number850 = MonoBehaviour403.float0;

	protected float number851 = MonoBehaviour403.float0;

	protected Vector3[] arrayOfVector3_15 = new Vector3[120];

	public float number852 = MonoBehaviour403.int10000;

	public float number853 = 1E-07f;

	public Vector3 vector3_162 = new Vector3(MonoBehaviour403.int10000, MonoBehaviour403.int10000, MonoBehaviour403.int10000);

	public Vector3 vector3_163 = new Vector3(-MonoBehaviour403.int10000, -MonoBehaviour403.int10000, -MonoBehaviour403.int10000);

	public float number854;

	public void Method01714()
	{
		vector3_158 = Vector3.zero;
		vector3_157 = vector3_159;
	}

	protected void Method01729()
	{
		vector3_157 += vector3_158;
		vector3_157.x = Mathf.Clamp(vector3_157.x, vector3_163.x, vector3_162.x);
		vector3_157.y = Mathf.Clamp(vector3_157.y, vector3_163.y, vector3_162.y);
		vector3_157.z = Mathf.Clamp(vector3_157.z, vector3_163.z, vector3_162.z);
	}

	public void Method01728(Vector3 vector3_434, float number2870)
	{
		number2870 = Mathf.Clamp(number2870, MonoBehaviour403.float1, 120f);
		Method01733(vector3_434 / number2870);
		for (int i = MonoBehaviour403.int0; i < Mathf.RoundToInt(number2870) - MonoBehaviour403.int1; i++)
		{
			arrayOfVector3_15[i] += vector3_434 / number2870;
		}
	}

	protected void Method06694()
	{
		vector3_157 += vector3_158;
		vector3_157.x = Mathf.Clamp(vector3_157.x, vector3_163.x, vector3_162.x);
		vector3_157.y = Mathf.Clamp(vector3_157.y, vector3_163.y, vector3_162.y);
		vector3_157.z = Mathf.Clamp(vector3_157.z, vector3_163.z, vector3_162.z);
	}

	public void Method06695()
	{
		for (int i = MonoBehaviour403.int0; i < MonoBehaviour403.int120; i++)
		{
			arrayOfVector3_15[i] = Vector3.zero;
		}
	}

	public void Method01720(float number2871)
	{
		number851 = number2871;
		number850 = number854 + number2871;
		number849 = MonoBehaviour403.float0;
	}

	public void Method01279(bool flag1344 = false)
	{
		vector3_158 = Vector3.zero;
		if (flag1344)
		{
			Method01724();
		}
	}

	public void Method01262(Vector3 vector3_435)
	{
		Method01733(vector3_435);
	}

	public void Method06696(float number2872)
	{
		number851 = number2872;
		number850 = number854 + number2872;
		number849 = MonoBehaviour403.float0;
	}

	protected void Method01726()
	{
		if (!(vector3_157 == vector3_159))
		{
			vector3_158 += Vector3.Scale(vector3_159 - vector3_157, vector3_160);
			vector3_158 = Vector3.Scale(vector3_158, vector3_161);
			vector3_158 = Vector3.ClampMagnitude(vector3_158, number852);
			if (vector3_158.sqrMagnitude > number853 * number853)
			{
				Method01729();
			}
			else
			{
				Method01714();
			}
		}
	}

	public void Method02287()
	{
		vector3_158 = Vector3.zero;
		vector3_157 = vector3_159;
	}

	private void Method01733(Vector3 vector3_436)
	{
		vector3_436 *= number849;
		vector3_158 += vector3_436;
		vector3_158 = Vector3.ClampMagnitude(vector3_158, number852);
		Method01729();
	}

	public void Method01727()
	{
		number854 += 0.02f;
		if (number850 > number854)
		{
			number849 = Mathf.Clamp01(MonoBehaviour403.float1 - (number850 - number854) / number851);
		}
		else
		{
			number849 = MonoBehaviour403.float1;
		}
		if (arrayOfVector3_15[MonoBehaviour403.int0] != Vector3.zero)
		{
			Method01733(arrayOfVector3_15[MonoBehaviour403.int0]);
			for (int i = MonoBehaviour403.int0; i < MonoBehaviour403.int120; i++)
			{
				arrayOfVector3_15[i] = ((i >= 119) ? Vector3.zero : arrayOfVector3_15[i + MonoBehaviour403.int1]);
				if (arrayOfVector3_15[i] == Vector3.zero)
				{
					break;
				}
			}
		}
		Method01726();
	}

	public void Method01196()
	{
		vector3_158 = Vector3.zero;
		vector3_157 = vector3_159;
	}

	public void Method01724()
	{
		for (int i = MonoBehaviour403.int0; i < MonoBehaviour403.int120; i++)
		{
			arrayOfVector3_15[i] = Vector3.zero;
		}
	}
}
