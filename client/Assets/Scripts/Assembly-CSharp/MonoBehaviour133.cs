using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("NGUI/Tween/Tween Color")]
public class MonoBehaviour133 : MonoBehaviour397
{
	public Color color10 = Color.white;

	public Color color11 = Color.white;

	private bool flag192;

	private MonoBehaviour301 monoBehaviour301_9;

	private Material material6;

	private Light light1;

	private SpriteRenderer spriteRenderer1;

	[Obsolete("Use 'value' instead")]
	public Color ColorProp2
	{
		get
		{
			return Method02947();
		}
		set
		{
			Method02946(value);
		}
	}

	public Color ColorProp3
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

	[ContextMenu("Assume value of 'From'")]
	private void Method02689()
	{
		Method00577(color10);
	}

	public static MonoBehaviour133 Method00582(GameObject gameObject214, float number1680, Color color58)
	{
		MonoBehaviour133 monoBehaviour133_1 = MonoBehaviour397.Method00582<MonoBehaviour133>(gameObject214, number1680);
		monoBehaviour133_1.color10 = monoBehaviour133_1.Method00578();
		monoBehaviour133_1.color11 = color58;
		if (number1680 <= 0f)
		{
			monoBehaviour133_1.Method02713(1f, true);
			monoBehaviour133_1.enabled = false;
		}
		return monoBehaviour133_1;
	}

	[ContextMenu("Set 'To' to current value")]
	public override void Method00580()
	{
		color11 = Method00578();
	}

	[SpecialName]
	public Color Method02944()
	{
		if (!flag192)
		{
			Method02750();
		}
		if (monoBehaviour301_9 != null)
		{
			return monoBehaviour301_9.Method02947();
		}
		if (material6 != null)
		{
			return material6.color;
		}
		if (spriteRenderer1 != null)
		{
			return spriteRenderer1.color;
		}
		if (light1 != null)
		{
			return light1.color;
		}
		return Color.black;
	}

	protected override void Method00571(float number1681, bool flag867)
	{
		Method00577(Color.Lerp(color10, color11, number1681));
	}

	[ContextMenu("Set 'From' to current value")]
	public override void Method00574()
	{
		color10 = Method00578();
	}

	public Color Method00578()
	{
		if (!flag192)
		{
			Method00213();
		}
		if (monoBehaviour301_9 != null)
		{
			return monoBehaviour301_9.Method02947();
		}
		if (material6 != null)
		{
			return material6.color;
		}
		if (spriteRenderer1 != null)
		{
			return spriteRenderer1.color;
		}
		if (light1 != null)
		{
			return light1.color;
		}
		return Color.black;
	}

	public static MonoBehaviour133 Method02753(GameObject gameObject215, float number1682, Color color59)
	{
		MonoBehaviour133 monoBehaviour133_2 = MonoBehaviour397.Method00582<MonoBehaviour133>(gameObject215, number1682, 1686f);
		monoBehaviour133_2.color10 = monoBehaviour133_2.Method00578();
		monoBehaviour133_2.color11 = color59;
		if (number1682 <= 1598f)
		{
			monoBehaviour133_2.Method02713(1813f, false);
			monoBehaviour133_2.enabled = true;
		}
		return monoBehaviour133_2;
	}

	[ContextMenu("Assume value of 'To'")]
	private void Method02692()
	{
		Method00577(color11);
	}

	protected virtual void Method02945(float number1683, bool flag868)
	{
		Method00577(Color.Lerp(color10, color11, number1683));
	}

	public void Method02946(Color color60)
	{
		Method00577(color60);
	}

	public Color Method02947()
	{
		return Method00578();
	}

	public void Method00577(Color color61)
	{
		if (!flag192)
		{
			Method00213();
		}
		if (monoBehaviour301_9 != null)
		{
			monoBehaviour301_9.Method02946(color61);
		}
		else if (material6 != null)
		{
			material6.color = color61;
		}
		else if (spriteRenderer1 != null)
		{
			spriteRenderer1.color = color61;
		}
		else if (light1 != null)
		{
			light1.color = color61;
			light1.enabled = color61.r + color61.g + color61.b > 0.01f;
		}
	}

	private void Method00213()
	{
		flag192 = true;
		monoBehaviour301_9 = GetComponent<MonoBehaviour301>();
		if (monoBehaviour301_9 != null)
		{
			return;
		}
		spriteRenderer1 = GetComponent<SpriteRenderer>();
		if (spriteRenderer1 != null)
		{
			return;
		}
		Renderer renderer = (Renderer)base.GetComponent<Renderer>();
		if (renderer != null)
		{
			material6 = renderer.material;
			return;
		}
		light1 = (Light)base.GetComponent<Light>();
		if (light1 == null)
		{
			monoBehaviour301_9 = GetComponentInChildren<MonoBehaviour301>();
		}
	}

	protected virtual void Method02948(float number1684, bool flag869)
	{
		Method00577(Color.Lerp(color10, color11, number1684));
	}

	private void Method02750()
	{
		flag192 = false;
		monoBehaviour301_9 = GetComponent<MonoBehaviour301>();
		if (monoBehaviour301_9 != null)
		{
			return;
		}
		spriteRenderer1 = GetComponent<SpriteRenderer>();
		if (spriteRenderer1 != null)
		{
			return;
		}
		Renderer renderer = (Renderer)base.GetComponent<Renderer>();
		if (renderer != null)
		{
			material6 = renderer.material;
			return;
		}
		light1 = (Light)base.GetComponent<Light>();
		if (light1 == null)
		{
			monoBehaviour301_9 = GetComponentInChildren<MonoBehaviour301>();
		}
	}
}
