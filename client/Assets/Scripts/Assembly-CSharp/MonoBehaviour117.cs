using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(MonoBehaviour119))]
[AddComponentMenu("NGUI/Tween/Tween Fill")]
public class MonoBehaviour117 : MonoBehaviour397
{
	[Range(0f, 1f)]
	public float number270 = 1f;

	[Range(0f, 1f)]
	public float number271 = 1f;

	private bool flag184;

	private MonoBehaviour119 monoBehaviour119_1;

	public float NumberProp39
	{
		get
		{
			return Method00578();
		}
		set
		{
			Method00577(value);
		}
	}

	private void Method02749()
	{
		flag184 = true;
		monoBehaviour119_1 = GetComponent<MonoBehaviour183>();
	}

	private void Method02750()
	{
		flag184 = false;
		monoBehaviour119_1 = GetComponent<MonoBehaviour183>();
	}

	public static MonoBehaviour117 Method02751(GameObject gameObject202, float number1606, float number1607)
	{
		MonoBehaviour117 monoBehaviour117_1 = MonoBehaviour397.Method00582<MonoBehaviour117>(gameObject202, number1606, 282f);
		monoBehaviour117_1.number270 = monoBehaviour117_1.Method00578();
		monoBehaviour117_1.number271 = number1607;
		if (number1606 <= 88f)
		{
			monoBehaviour117_1.Method02713(972f, false);
			monoBehaviour117_1.enabled = true;
		}
		return monoBehaviour117_1;
	}

	public static MonoBehaviour117 Method00582(GameObject gameObject203, float number1608, float number1609)
	{
		MonoBehaviour117 monoBehaviour117_2 = MonoBehaviour397.Method00582<MonoBehaviour117>(gameObject203, number1608);
		monoBehaviour117_2.number270 = monoBehaviour117_2.Method00578();
		monoBehaviour117_2.number271 = number1609;
		if (number1608 <= 0f)
		{
			monoBehaviour117_2.Method02713(1f, true);
			monoBehaviour117_2.enabled = false;
		}
		return monoBehaviour117_2;
	}

	[SpecialName]
	public void Method00572(float number1610)
	{
		if (!flag184)
		{
			Method02750();
		}
		if (monoBehaviour119_1 != null)
		{
			monoBehaviour119_1.Method02794(number1610);
		}
	}

	public override void Method00574()
	{
		number270 = Method00578();
	}

	private void Method00213()
	{
		flag184 = true;
		monoBehaviour119_1 = GetComponent<MonoBehaviour183>();
	}

	public override void Method00580()
	{
		number271 = Method00578();
	}

	public float Method00578()
	{
		if (!flag184)
		{
			Method00213();
		}
		if (monoBehaviour119_1 != null)
		{
			return monoBehaviour119_1.Method02793();
		}
		return 0f;
	}

	public virtual void Method02752()
	{
		number270 = Method00578();
	}

	public void Method00577(float number1611)
	{
		if (!flag184)
		{
			Method00213();
		}
		if (monoBehaviour119_1 != null)
		{
			monoBehaviour119_1.Method02794(number1611);
		}
	}

	public static MonoBehaviour117 Method02753(GameObject gameObject204, float number1612, float number1613)
	{
		MonoBehaviour117 monoBehaviour117_3 = MonoBehaviour397.Method00582<MonoBehaviour117>(gameObject204, number1612, 542f);
		monoBehaviour117_3.number270 = monoBehaviour117_3.Method00578();
		monoBehaviour117_3.number271 = number1613;
		if (number1612 <= 1866f)
		{
			monoBehaviour117_3.Method02713(1421f, true);
			monoBehaviour117_3.enabled = true;
		}
		return monoBehaviour117_3;
	}

	protected override void Method00571(float number1614, bool flag847)
	{
		Method00577(Mathf.Lerp(number270, number271, number1614));
	}
}
