using System;
using UnityEngine;

[AddComponentMenu("NGUI/Tween/Tween Alpha")]
public class MonoBehaviour184 : MonoBehaviour397
{
	[Range(0f, 1f)]
	public float number377 = 1f;

	[Range(0f, 1f)]
	public float number378 = 1f;

	private bool flag275;

	private MonoBehaviour028 monoBehaviour028_3;

	private Material material10;

	private Light light2;

	private SpriteRenderer spriteRenderer2;

	private float number379 = 1f;

	[Obsolete("Use 'value' instead")]
	public float NumberProp62
	{
		get
		{
			return Method00911();
		}
		set
		{
			Method00912(value);
		}
	}

	public float NumberProp63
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

	public virtual void Method03878()
	{
		number378 = Method00578();
	}

	public float Method00578()
	{
		if (!flag275)
		{
			Method00213();
		}
		if (monoBehaviour028_3 != null)
		{
			return monoBehaviour028_3.Method00911();
		}
		if (spriteRenderer2 != null)
		{
			return spriteRenderer2.color.a;
		}
		return (!(material10 != null)) ? 1f : material10.color.a;
	}

	public static MonoBehaviour184 Method00582(GameObject gameObject277, float number1954, float number1955, float number1956 = 0f)
	{
		MonoBehaviour184 monoBehaviour184_1 = MonoBehaviour397.Method00582<MonoBehaviour184>(gameObject277, number1954, number1956);
		monoBehaviour184_1.number377 = monoBehaviour184_1.Method00578();
		monoBehaviour184_1.number378 = number1955;
		if (number1954 <= 0f)
		{
			monoBehaviour184_1.Method02713(1f, true);
			monoBehaviour184_1.enabled = false;
		}
		return monoBehaviour184_1;
	}

	protected override void Method00571(float number1957, bool flag996)
	{
		Method00577(Mathf.Lerp(number377, number378, number1957));
	}

	public void Method00577(float number1958)
	{
		if (!flag275)
		{
			Method00213();
		}
		if (monoBehaviour028_3 != null)
		{
			monoBehaviour028_3.Method00912(number1958);
		}
		else if (spriteRenderer2 != null)
		{
			Color color = spriteRenderer2.color;
			color.a = number1958;
			spriteRenderer2.color = color;
		}
		else if (material10 != null)
		{
			Color color2 = material10.color;
			color2.a = number1958;
			material10.color = color2;
		}
		else if (light2 != null)
		{
			light2.intensity = number379 * number1958;
		}
	}

	private void Method00213()
	{
		flag275 = true;
		monoBehaviour028_3 = GetComponent<MonoBehaviour028>();
		spriteRenderer2 = GetComponent<SpriteRenderer>();
		if (!(monoBehaviour028_3 == null) || !(spriteRenderer2 == null))
		{
			return;
		}
		light2 = GetComponent<Light>();
		if (light2 == null)
		{
			Renderer component = GetComponent<Renderer>();
			if (component != null)
			{
				material10 = component.material;
			}
			if (material10 == null)
			{
				monoBehaviour028_3 = GetComponentInChildren<MonoBehaviour028>();
			}
		}
		else
		{
			number379 = light2.intensity;
		}
	}

	private void Method03879()
	{
		flag275 = true;
		monoBehaviour028_3 = GetComponent<MonoBehaviour028>();
		spriteRenderer2 = GetComponent<SpriteRenderer>();
		if (!(monoBehaviour028_3 == null) || !(spriteRenderer2 == null))
		{
			return;
		}
		light2 = GetComponent<Light>();
		if (light2 == null)
		{
			Renderer component = GetComponent<Renderer>();
			if (component != null)
			{
				material10 = component.material;
			}
			if (material10 == null)
			{
				monoBehaviour028_3 = GetComponentInChildren<MonoBehaviour028>();
			}
		}
		else
		{
			number379 = light2.intensity;
		}
	}

	private void Method03880()
	{
		flag275 = false;
		monoBehaviour028_3 = GetComponent<MonoBehaviour028>();
		spriteRenderer2 = GetComponent<SpriteRenderer>();
		if (!(monoBehaviour028_3 == null) || !(spriteRenderer2 == null))
		{
			return;
		}
		light2 = GetComponent<Light>();
		if (light2 == null)
		{
			Renderer component = GetComponent<Renderer>();
			if (component != null)
			{
				material10 = component.material;
			}
			if (material10 == null)
			{
				monoBehaviour028_3 = GetComponentInChildren<MonoBehaviour028>();
			}
		}
		else
		{
			number379 = light2.intensity;
		}
	}

	public override void Method00580()
	{
		number378 = Method00578();
	}

	public float Method00911()
	{
		return Method00578();
	}

	public static MonoBehaviour184 Method02691(GameObject gameObject278, float number1959, float number1960, float number1961 = 0f)
	{
		MonoBehaviour184 monoBehaviour184_2 = MonoBehaviour397.Method00582<MonoBehaviour184>(gameObject278, number1959, number1961);
		monoBehaviour184_2.number377 = monoBehaviour184_2.Method00578();
		monoBehaviour184_2.number378 = number1960;
		if (number1959 <= 914f)
		{
			monoBehaviour184_2.Method02713(877f, true);
			monoBehaviour184_2.enabled = false;
		}
		return monoBehaviour184_2;
	}

	public void Method00912(float number1962)
	{
		Method00577(number1962);
	}

	protected virtual void Method02945(float number1963, bool flag997)
	{
		Method00577(Mathf.Lerp(number377, number378, number1963));
	}

	protected virtual void Method02686(float number1964, bool flag998)
	{
		Method00577(Mathf.Lerp(number377, number378, number1964));
	}

	public override void Method00574()
	{
		number377 = Method00578();
	}
}
