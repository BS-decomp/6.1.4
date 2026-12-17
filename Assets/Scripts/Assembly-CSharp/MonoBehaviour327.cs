using System;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Button Color")]
public class MonoBehaviour327 : MonoBehaviour198
{
	[Attribute007]
	public enum Enum083
	{
		Normal = 0,
		Hover = 1,
		Pressed = 2,
		Disabled = 3
	}

	public GameObject gameObject126;

	public Color color38 = new Color(225f / 255f, 200f / 255f, 150f / 255f, 1f);

	public Color color39 = new Color(183f / 255f, 163f / 255f, 123f / 255f, 1f);

	public Color color40 = Color.grey;

	public float number700 = 0.2f;

	[NonSerialized]
	protected Color color41;

	[NonSerialized]
	protected Color color42;

	[NonSerialized]
	protected bool flag473;

	[NonSerialized]
	protected MonoBehaviour301 monoBehaviour301_16;

	[NonSerialized]
	protected Enum083 enum083_1;

	public Enum083 Enum083Prop1
	{
		get
		{
			return Method05833();
		}
		set
		{
			Method05831(value);
		}
	}

	public Color ColorProp10
	{
		get
		{
			return Method03827();
		}
		set
		{
			Method03821(value);
		}
	}

	public virtual bool FlagProp82
	{
		get
		{
			return Method03739();
		}
		set
		{
			Method03743(value);
		}
	}

	protected virtual void OnDisable()
	{
		if (!flag473 || enum083_1 == Enum083.Normal)
		{
			return;
		}
		Method01864(Enum083.Normal, true);
		if (gameObject126 != null)
		{
			MonoBehaviour133 component = gameObject126.GetComponent<MonoBehaviour133>();
			if (component != null)
			{
				component.Method00577(color42);
				component.enabled = false;
			}
		}
	}

	protected virtual void Method00675(bool flag1204)
	{
		if (!Method03739())
		{
			return;
		}
		if (!flag473)
		{
			Method00919();
		}
		if (!(gameObject126 != null))
		{
			return;
		}
		if (flag1204)
		{
			Method01864(Enum083.Pressed, false);
		}
		else if (MonoBehaviour319.class299_2 != null && MonoBehaviour319.class299_2.gameObject116 == base.gameObject)
		{
			if (MonoBehaviour319.Method05733() == MonoBehaviour319.Enum078.Controller)
			{
				Method01864(Enum083.Hover, false);
			}
			else if (MonoBehaviour319.Method05733() == MonoBehaviour319.Enum078.Mouse && MonoBehaviour319.Method05720() == base.gameObject)
			{
				Method01864(Enum083.Hover, false);
			}
			else
			{
				Method01864(Enum083.Normal, false);
			}
		}
		else
		{
			Method01864(Enum083.Normal, false);
		}
	}

	public virtual bool Method03739()
	{
		return base.enabled;
	}

	protected virtual void Method02639()
	{
		if (Method03739())
		{
			if (!flag473)
			{
				Method00919();
			}
			if (gameObject126 != null)
			{
				Method01864(Enum083.Normal, false);
			}
		}
	}

	protected virtual void Method04078(bool flag1205)
	{
		if (!Method03739())
		{
			return;
		}
		if (!flag473)
		{
			Method00919();
		}
		if (!(gameObject126 != null))
		{
			return;
		}
		if (flag1205)
		{
			Method01864(Enum083.Normal, false);
		}
		else if (MonoBehaviour319.class299_2 != null && MonoBehaviour319.class299_2.gameObject116 == base.gameObject)
		{
			if (MonoBehaviour319.Method05733() == (MonoBehaviour319.Enum078)6)
			{
				Method01864(Enum083.Hover, true);
			}
			else if (MonoBehaviour319.Method05733() == MonoBehaviour319.Enum078.Mouse && MonoBehaviour319.Method05720() == base.gameObject)
			{
				Method01864(Enum083.Normal, false);
			}
			else
			{
				Method01864(Enum083.Hover, true);
			}
		}
		else
		{
			Method01864(Enum083.Normal, true);
		}
	}

	public void Method05830()
	{
		if (!flag473)
		{
			Method00919();
		}
	}

	protected virtual void Method02018(bool flag1206)
	{
		if (!Method03739())
		{
			return;
		}
		if (!flag473)
		{
			Method00919();
		}
		if (!(gameObject126 != null))
		{
			return;
		}
		if (flag1206)
		{
			Method01864(Enum083.Pressed, false);
		}
		else if (MonoBehaviour319.class299_2 != null && MonoBehaviour319.class299_2.gameObject116 == base.gameObject)
		{
			if (MonoBehaviour319.Method05733() == MonoBehaviour319.Enum078.Mouse)
			{
				Method01864(Enum083.Hover, false);
			}
			else if (MonoBehaviour319.Method05733() == MonoBehaviour319.Enum078.Mouse && MonoBehaviour319.Method05720() == base.gameObject)
			{
				Method01864(Enum083.Hover, false);
			}
			else
			{
				Method01864(Enum083.Normal, true);
			}
		}
		else
		{
			Method01864(Enum083.Normal, false);
		}
	}

	protected virtual void OnEnable()
	{
		if (flag473)
		{
			Method02362(MonoBehaviour319.Method05700(base.gameObject));
		}
		if (MonoBehaviour319.class299_2 != null)
		{
			if (MonoBehaviour319.class299_2.gameObject117 == base.gameObject)
			{
				Method00675(true);
			}
			else if (MonoBehaviour319.class299_2.gameObject116 == base.gameObject)
			{
				Method02362(true);
			}
		}
	}

	protected virtual void Method02714(bool flag1207)
	{
		if (!Method03739())
		{
			return;
		}
		if (!flag473)
		{
			Method00919();
		}
		if (!(gameObject126 != null))
		{
			return;
		}
		if (flag1207)
		{
			Method01864(Enum083.Hover, false);
		}
		else if (MonoBehaviour319.class299_2 != null && MonoBehaviour319.class299_2.gameObject116 == base.gameObject)
		{
			if (MonoBehaviour319.Method05733() == (MonoBehaviour319.Enum078)8)
			{
				Method01864(Enum083.Normal, false);
			}
			else if (MonoBehaviour319.Method05733() == MonoBehaviour319.Enum078.Mouse && MonoBehaviour319.Method05720() == base.gameObject)
			{
				Method01864(Enum083.Normal, true);
			}
			else
			{
				Method01864(Enum083.Normal, false);
			}
		}
		else
		{
			Method01864(Enum083.Hover, true);
		}
	}

	public void Method05831(Enum083 enum083_3)
	{
		Method01864(enum083_3, false);
	}

	protected virtual void Method02640()
	{
		if (Method03739())
		{
			if (!flag473)
			{
				Method00919();
			}
			if (gameObject126 != null)
			{
				Method01864(Enum083.Pressed, false);
			}
		}
	}

	public virtual void Method03743(bool flag1208)
	{
		base.enabled = flag1208;
	}

	public virtual void Method01864(Enum083 enum083_4, bool flag1209)
	{
		if (!flag473)
		{
			flag473 = true;
			Method00919();
		}
		if (enum083_1 != enum083_4)
		{
			enum083_1 = enum083_4;
			Method03624(flag1209);
		}
	}

	protected virtual void Method00919()
	{
		flag473 = true;
		if (gameObject126 == null && !Application.isPlaying)
		{
			gameObject126 = base.gameObject;
		}
		if (gameObject126 != null)
		{
			monoBehaviour301_16 = gameObject126.GetComponent<MonoBehaviour301>();
		}
		if (monoBehaviour301_16 != null)
		{
			color42 = monoBehaviour301_16.Method02947();
			color41 = color42;
		}
		else
		{
			if (!(gameObject126 != null))
			{
				return;
			}
			Renderer renderer = (Renderer)gameObject126.GetComponent<Renderer>();
			if (renderer != null)
			{
				color42 = ((!Application.isPlaying) ? renderer.sharedMaterial.color : renderer.material.color);
				color41 = color42;
				return;
			}
			Light light = (Light)gameObject126.GetComponent<Light>();
			if (light != null)
			{
				color42 = light.color;
				color41 = color42;
			}
			else
			{
				gameObject126 = null;
				flag473 = false;
			}
		}
	}

	public void Method05832()
	{
		Method03821(color41);
	}

	public Enum083 Method05833()
	{
		return enum083_1;
	}

	protected virtual void Method05834()
	{
		if (Method03739())
		{
			if (!flag473)
			{
				Method00919();
			}
			if (gameObject126 != null)
			{
				Method01864(Enum083.Disabled, false);
			}
		}
	}

	public void Method03821(Color color92)
	{
		if (!flag473)
		{
			Method00919();
		}
		color42 = color92;
		Enum083 enum083_5 = enum083_1;
		enum083_1 = Enum083.Disabled;
		Method01864(enum083_5, false);
	}

	protected virtual void Method02362(bool flag1210)
	{
		if (Method03739())
		{
			if (!flag473)
			{
				Method00919();
			}
			if (gameObject126 != null)
			{
				Method01864(flag1210 ? Enum083.Hover : Enum083.Normal, false);
			}
		}
	}

	public void Method05835(bool flag1211)
	{
		if (flag473 && gameObject126 != null)
		{
			MonoBehaviour133 monoBehaviour133_3;
			switch (enum083_1)
			{
			case Enum083.Hover:
				monoBehaviour133_3 = MonoBehaviour133.Method02753(gameObject126, number700, color38);
				break;
			case Enum083.Pressed:
				monoBehaviour133_3 = MonoBehaviour133.Method00582(gameObject126, number700, color39);
				break;
			case Enum083.Disabled:
				monoBehaviour133_3 = MonoBehaviour133.Method00582(gameObject126, number700, color40);
				break;
			default:
				monoBehaviour133_3 = MonoBehaviour133.Method02753(gameObject126, number700, color42);
				break;
			}
			if (flag1211 && monoBehaviour133_3 != null)
			{
				monoBehaviour133_3.Method00577(monoBehaviour133_3.color11);
				monoBehaviour133_3.enabled = true;
			}
		}
	}

	private void Start()
	{
		if (!flag473)
		{
			Method00919();
		}
		if (!Method03739())
		{
			Method01864(Enum083.Disabled, true);
		}
	}

	public Color Method03827()
	{
		if (!flag473)
		{
			Method00919();
		}
		return color42;
	}

	public void Method03624(bool flag1212)
	{
		if (flag473 && gameObject126 != null)
		{
			MonoBehaviour133 monoBehaviour133_4;
			switch (enum083_1)
			{
			case Enum083.Hover:
				monoBehaviour133_4 = MonoBehaviour133.Method00582(gameObject126, number700, color38);
				break;
			case Enum083.Pressed:
				monoBehaviour133_4 = MonoBehaviour133.Method00582(gameObject126, number700, color39);
				break;
			case Enum083.Disabled:
				monoBehaviour133_4 = MonoBehaviour133.Method00582(gameObject126, number700, color40);
				break;
			default:
				monoBehaviour133_4 = MonoBehaviour133.Method00582(gameObject126, number700, color42);
				break;
			}
			if (flag1212 && monoBehaviour133_4 != null)
			{
				monoBehaviour133_4.Method00577(monoBehaviour133_4.color11);
				monoBehaviour133_4.enabled = false;
			}
		}
	}
}
