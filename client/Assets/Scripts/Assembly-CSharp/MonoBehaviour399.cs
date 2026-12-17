using System;
using UnityEngine;

[AddComponentMenu("NGUI/Internal/Event Listener")]
public class MonoBehaviour399 : MonoBehaviour
{
	public delegate void Delegate086(GameObject gameObject365);

	public delegate void Delegate087(GameObject gameObject366, bool flag1348);

	public delegate void Delegate088(GameObject gameObject367, float number2880);

	public delegate void Delegate089(GameObject gameObject368, Vector2 vector2_188);

	public delegate void Delegate090(GameObject gameObject369, GameObject gameObject370);

	public delegate void Delegate091(GameObject gameObject371, KeyCode keyCode44);

	private GameObject gameObject156;

	public object value55;

	public Delegate086 delegate086_1;

	public Delegate086 delegate086_2;

	public Delegate086 delegate086_3;

	public Delegate087 delegate087_1;

	public Delegate087 delegate087_2;

	public Delegate087 delegate087_3;

	public Delegate088 delegate088_1;

	public Delegate086 delegate086_4;

	public Delegate089 delegate089_1;

	public Delegate086 delegate086_5;

	public Delegate086 delegate086_6;

	public Delegate086 delegate086_7;

	public Delegate090 delegate090_1;

	public Delegate091 delegate091_1;

	public Delegate087 delegate087_4;

	public bool flag565 = true;

	private bool FlagProp168
	{
		get
		{
			return Method00721();
		}
	}

	private void Method06752(GameObject gameObject372, bool flag1349)
	{
		if (!(gameObject156 != gameObject372) && Method00721() && delegate087_3 != null)
		{
			delegate087_3(gameObject156, flag1349);
		}
	}

	private void Method00728(GameObject gameObject373)
	{
		if (!(gameObject156 != gameObject373) && Method00721() && delegate086_2 != null)
		{
			delegate086_2(gameObject156);
		}
	}

	private void Method02640(GameObject gameObject374, GameObject gameObject375)
	{
		if (!(gameObject156 != gameObject374) && Method00721() && delegate086_5 != null)
		{
			delegate086_5(gameObject156);
		}
	}

	private void Method02641(GameObject gameObject376)
	{
		if (!(gameObject156 != gameObject376) && Method00721() && delegate086_3 != null)
		{
			delegate086_3(gameObject156);
		}
	}

	private void OnDisable()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
		MonoBehaviour319.delegate071_2 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_2, new MonoBehaviour319.Delegate071(Method02641));
		MonoBehaviour319.delegate072_1 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_1, new MonoBehaviour319.Delegate072(Method02362));
		MonoBehaviour319.delegate072_2 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_2, new MonoBehaviour319.Delegate072(Method00675));
		MonoBehaviour319.delegate072_3 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_3, new MonoBehaviour319.Delegate072(Method02360));
		MonoBehaviour319.delegate073_1 = (MonoBehaviour319.Delegate073)Delegate.Remove(MonoBehaviour319.delegate073_1, new MonoBehaviour319.Delegate073(Method00668));
		MonoBehaviour319.delegate071_3 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_3, new MonoBehaviour319.Delegate071(Method02644));
		MonoBehaviour319.delegate074_1 = (MonoBehaviour319.Delegate074)Delegate.Remove(MonoBehaviour319.delegate074_1, new MonoBehaviour319.Delegate074(Method00674));
		MonoBehaviour319.delegate075_1 = (MonoBehaviour319.Delegate075)Delegate.Remove(MonoBehaviour319.delegate075_1, new MonoBehaviour319.Delegate075(Method02640));
		MonoBehaviour319.delegate075_2 = (MonoBehaviour319.Delegate075)Delegate.Remove(MonoBehaviour319.delegate075_2, new MonoBehaviour319.Delegate075(Method02639));
		MonoBehaviour319.delegate071_4 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_4, new MonoBehaviour319.Delegate071(Method02642));
		MonoBehaviour319.delegate075_3 = (MonoBehaviour319.Delegate075)Delegate.Remove(MonoBehaviour319.delegate075_3, new MonoBehaviour319.Delegate075(Method03788));
		MonoBehaviour319.delegate076_1 = (MonoBehaviour319.Delegate076)Delegate.Remove(MonoBehaviour319.delegate076_1, new MonoBehaviour319.Delegate076(Method03264));
		MonoBehaviour319.delegate072_4 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_4, new MonoBehaviour319.Delegate072(Method04970));
	}

	private void Method00397()
	{
		gameObject156 = base.gameObject;
	}

	private void Method04970(GameObject gameObject377, bool flag1350)
	{
		if (!(gameObject156 != gameObject377) && Method00721() && delegate087_4 != null)
		{
			delegate087_4(gameObject156, flag1350);
		}
	}

	private void Method00675(GameObject gameObject378, bool flag1351)
	{
		if (!(gameObject156 != gameObject378) && Method00721() && delegate087_2 != null)
		{
			delegate087_2(gameObject156, flag1351);
		}
	}

	private bool Method00721()
	{
		if (!flag565)
		{
			return true;
		}
		Collider component = GetComponent<Collider>();
		if (component != null)
		{
			return component.enabled;
		}
		Collider2D component2 = GetComponent<Collider2D>();
		return component2 != null && component2.enabled;
	}

	private void Method03264(GameObject gameObject379, KeyCode keyCode45)
	{
		if (!(gameObject156 != gameObject379) && Method00721() && delegate091_1 != null)
		{
			delegate091_1(gameObject156, keyCode45);
		}
	}

	private void Method00718()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
		MonoBehaviour319.delegate071_2 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_2, new MonoBehaviour319.Delegate071(Method05906));
		MonoBehaviour319.delegate072_1 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_1, new MonoBehaviour319.Delegate072(Method02362));
		MonoBehaviour319.delegate072_2 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_2, new MonoBehaviour319.Delegate072(Method00675));
		MonoBehaviour319.delegate072_3 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_3, new MonoBehaviour319.Delegate072(Method06752));
		MonoBehaviour319.delegate073_1 = (MonoBehaviour319.Delegate073)Delegate.Remove(MonoBehaviour319.delegate073_1, new MonoBehaviour319.Delegate073(Method00668));
		MonoBehaviour319.delegate071_3 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_3, new MonoBehaviour319.Delegate071(Method02644));
		MonoBehaviour319.delegate074_1 = (MonoBehaviour319.Delegate074)Delegate.Remove(MonoBehaviour319.delegate074_1, new MonoBehaviour319.Delegate074(Method00674));
		MonoBehaviour319.delegate075_1 = (MonoBehaviour319.Delegate075)Delegate.Remove(MonoBehaviour319.delegate075_1, new MonoBehaviour319.Delegate075(Method02640));
		MonoBehaviour319.delegate075_2 = (MonoBehaviour319.Delegate075)Delegate.Remove(MonoBehaviour319.delegate075_2, new MonoBehaviour319.Delegate075(Method02639));
		MonoBehaviour319.delegate071_4 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_4, new MonoBehaviour319.Delegate071(Method02642));
		MonoBehaviour319.delegate075_3 = (MonoBehaviour319.Delegate075)Delegate.Remove(MonoBehaviour319.delegate075_3, new MonoBehaviour319.Delegate075(Method03788));
		MonoBehaviour319.delegate076_1 = (MonoBehaviour319.Delegate076)Delegate.Remove(MonoBehaviour319.delegate076_1, new MonoBehaviour319.Delegate076(Method03264));
		MonoBehaviour319.delegate072_4 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_4, new MonoBehaviour319.Delegate072(Method04970));
	}

	private void Method00716()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
		MonoBehaviour319.delegate071_2 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_2, new MonoBehaviour319.Delegate071(Method05906));
		MonoBehaviour319.delegate072_1 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_1, new MonoBehaviour319.Delegate072(Method02362));
		MonoBehaviour319.delegate072_2 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_2, new MonoBehaviour319.Delegate072(Method00675));
		MonoBehaviour319.delegate072_3 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_3, new MonoBehaviour319.Delegate072(Method06752));
		MonoBehaviour319.delegate073_1 = (MonoBehaviour319.Delegate073)Delegate.Remove(MonoBehaviour319.delegate073_1, new MonoBehaviour319.Delegate073(Method00668));
		MonoBehaviour319.delegate071_3 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_3, new MonoBehaviour319.Delegate071(Method02644));
		MonoBehaviour319.delegate074_1 = (MonoBehaviour319.Delegate074)Delegate.Remove(MonoBehaviour319.delegate074_1, new MonoBehaviour319.Delegate074(Method00674));
		MonoBehaviour319.delegate075_1 = (MonoBehaviour319.Delegate075)Delegate.Remove(MonoBehaviour319.delegate075_1, new MonoBehaviour319.Delegate075(Method02640));
		MonoBehaviour319.delegate075_2 = (MonoBehaviour319.Delegate075)Delegate.Remove(MonoBehaviour319.delegate075_2, new MonoBehaviour319.Delegate075(Method02639));
		MonoBehaviour319.delegate071_4 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_4, new MonoBehaviour319.Delegate071(Method02642));
		MonoBehaviour319.delegate075_3 = (MonoBehaviour319.Delegate075)Delegate.Remove(MonoBehaviour319.delegate075_3, new MonoBehaviour319.Delegate075(Method03788));
		MonoBehaviour319.delegate076_1 = (MonoBehaviour319.Delegate076)Delegate.Remove(MonoBehaviour319.delegate076_1, new MonoBehaviour319.Delegate076(Method03264));
		MonoBehaviour319.delegate072_4 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_4, new MonoBehaviour319.Delegate072(Method04970));
	}

	private void Method05906(GameObject gameObject380)
	{
		if (!(gameObject156 != gameObject380) && Method00721() && delegate086_3 != null)
		{
			delegate086_3(gameObject156);
		}
	}

	private void Method02639(GameObject gameObject381, GameObject gameObject382)
	{
		if (!(gameObject156 != gameObject381) && Method00721() && delegate086_6 != null)
		{
			delegate086_6(gameObject156);
		}
	}

	private void Method00668(GameObject gameObject383, float number2881)
	{
		if (!(gameObject156 != gameObject383) && Method00721() && delegate088_1 != null)
		{
			delegate088_1(gameObject156, number2881);
		}
	}

	private void Method02644(GameObject gameObject384)
	{
		if (!(gameObject156 != gameObject384) && delegate086_4 != null)
		{
			delegate086_4(gameObject156);
		}
	}

	private void Start()
	{
		gameObject156 = base.gameObject;
	}

	private void OnSubmit()
	{
		if (Method00721() && delegate086_1 != null)
		{
			delegate086_1(gameObject156);
		}
	}

	private void Method00674(GameObject gameObject385, Vector2 vector2_189)
	{
		if (!(gameObject156 != gameObject385) && delegate089_1 != null)
		{
			delegate089_1(gameObject156, vector2_189);
		}
	}

	private void OnEnable()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
		MonoBehaviour319.delegate071_2 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_2, new MonoBehaviour319.Delegate071(Method02641));
		MonoBehaviour319.delegate072_1 = (MonoBehaviour319.Delegate072)Delegate.Combine(MonoBehaviour319.delegate072_1, new MonoBehaviour319.Delegate072(Method02362));
		MonoBehaviour319.delegate072_2 = (MonoBehaviour319.Delegate072)Delegate.Combine(MonoBehaviour319.delegate072_2, new MonoBehaviour319.Delegate072(Method00675));
		MonoBehaviour319.delegate072_3 = (MonoBehaviour319.Delegate072)Delegate.Combine(MonoBehaviour319.delegate072_3, new MonoBehaviour319.Delegate072(Method02360));
		MonoBehaviour319.delegate073_1 = (MonoBehaviour319.Delegate073)Delegate.Combine(MonoBehaviour319.delegate073_1, new MonoBehaviour319.Delegate073(Method00668));
		MonoBehaviour319.delegate071_3 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_3, new MonoBehaviour319.Delegate071(Method02644));
		MonoBehaviour319.delegate074_1 = (MonoBehaviour319.Delegate074)Delegate.Combine(MonoBehaviour319.delegate074_1, new MonoBehaviour319.Delegate074(Method00674));
		MonoBehaviour319.delegate075_1 = (MonoBehaviour319.Delegate075)Delegate.Combine(MonoBehaviour319.delegate075_1, new MonoBehaviour319.Delegate075(Method02640));
		MonoBehaviour319.delegate075_2 = (MonoBehaviour319.Delegate075)Delegate.Combine(MonoBehaviour319.delegate075_2, new MonoBehaviour319.Delegate075(Method02639));
		MonoBehaviour319.delegate071_4 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_4, new MonoBehaviour319.Delegate071(Method02642));
		MonoBehaviour319.delegate075_3 = (MonoBehaviour319.Delegate075)Delegate.Combine(MonoBehaviour319.delegate075_3, new MonoBehaviour319.Delegate075(Method03788));
		MonoBehaviour319.delegate076_1 = (MonoBehaviour319.Delegate076)Delegate.Combine(MonoBehaviour319.delegate076_1, new MonoBehaviour319.Delegate076(Method03264));
		MonoBehaviour319.delegate072_4 = (MonoBehaviour319.Delegate072)Delegate.Combine(MonoBehaviour319.delegate072_4, new MonoBehaviour319.Delegate072(Method04970));
	}

	public void Method00040()
	{
		delegate086_1 = null;
		delegate086_2 = null;
		delegate086_3 = null;
		delegate087_1 = null;
		delegate087_2 = null;
		delegate087_3 = null;
		delegate088_1 = null;
		delegate086_4 = null;
		delegate089_1 = null;
		delegate086_5 = null;
		delegate086_6 = null;
		delegate086_7 = null;
		delegate090_1 = null;
		delegate091_1 = null;
		delegate087_4 = null;
	}

	private void Method02642(GameObject gameObject386)
	{
		if (!(gameObject156 != gameObject386) && delegate086_7 != null)
		{
			delegate086_7(gameObject156);
		}
	}

	private void Method00343()
	{
		gameObject156 = base.gameObject;
	}

	private void Method02360(GameObject gameObject387, bool flag1352)
	{
		if (!(gameObject156 != gameObject387) && Method00721() && delegate087_3 != null)
		{
			delegate087_3(gameObject156, flag1352);
		}
	}

	private void Method02362(GameObject gameObject388, bool flag1353)
	{
		if (!(gameObject156 != gameObject388) && Method00721() && delegate087_1 != null)
		{
			delegate087_1(gameObject156, flag1353);
		}
	}

	private void Method03788(GameObject gameObject389, GameObject gameObject390)
	{
		if (!(gameObject156 != gameObject389) && Method00721() && delegate090_1 != null)
		{
			delegate090_1(gameObject156, gameObject390);
		}
	}

	public static MonoBehaviour399 Method00607(GameObject gameObject391)
	{
		MonoBehaviour399 monoBehaviour399_6 = gameObject391.GetComponent<MonoBehaviour399>();
		if (monoBehaviour399_6 == null)
		{
			monoBehaviour399_6 = gameObject391.AddComponent<MonoBehaviour399>();
		}
		return monoBehaviour399_6;
	}

	private void Method02171()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
		MonoBehaviour319.delegate071_2 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_2, new MonoBehaviour319.Delegate071(Method05906));
		MonoBehaviour319.delegate072_1 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_1, new MonoBehaviour319.Delegate072(Method02362));
		MonoBehaviour319.delegate072_2 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_2, new MonoBehaviour319.Delegate072(Method00675));
		MonoBehaviour319.delegate072_3 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_3, new MonoBehaviour319.Delegate072(Method06752));
		MonoBehaviour319.delegate073_1 = (MonoBehaviour319.Delegate073)Delegate.Remove(MonoBehaviour319.delegate073_1, new MonoBehaviour319.Delegate073(Method00668));
		MonoBehaviour319.delegate071_3 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_3, new MonoBehaviour319.Delegate071(Method02644));
		MonoBehaviour319.delegate074_1 = (MonoBehaviour319.Delegate074)Delegate.Remove(MonoBehaviour319.delegate074_1, new MonoBehaviour319.Delegate074(Method00674));
		MonoBehaviour319.delegate075_1 = (MonoBehaviour319.Delegate075)Delegate.Remove(MonoBehaviour319.delegate075_1, new MonoBehaviour319.Delegate075(Method02640));
		MonoBehaviour319.delegate075_2 = (MonoBehaviour319.Delegate075)Delegate.Remove(MonoBehaviour319.delegate075_2, new MonoBehaviour319.Delegate075(Method02639));
		MonoBehaviour319.delegate071_4 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_4, new MonoBehaviour319.Delegate071(Method02642));
		MonoBehaviour319.delegate075_3 = (MonoBehaviour319.Delegate075)Delegate.Remove(MonoBehaviour319.delegate075_3, new MonoBehaviour319.Delegate075(Method03788));
		MonoBehaviour319.delegate076_1 = (MonoBehaviour319.Delegate076)Delegate.Remove(MonoBehaviour319.delegate076_1, new MonoBehaviour319.Delegate076(Method03264));
		MonoBehaviour319.delegate072_4 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_4, new MonoBehaviour319.Delegate072(Method04970));
	}
}
