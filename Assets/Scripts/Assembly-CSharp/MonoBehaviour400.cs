using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/NGUI Slider")]
[ExecuteInEditMode]
public class MonoBehaviour400 : MonoBehaviour186
{
	private enum Enum095
	{
		Horizontal = 0,
		Vertical = 1,
		Upgraded = 2
	}

	[HideInInspector]
	[SerializeField]
	private Transform foreground;

	[HideInInspector]
	[SerializeField]
	private float rawValue = 1f;

	[SerializeField]
	[HideInInspector]
	private Enum095 direction = Enum095.Upgraded;

	[SerializeField]
	[HideInInspector]
	protected bool mInverted;

	public bool FlagProp169
	{
		get
		{
			return Method00721();
		}
	}

	[Obsolete("Use 'value' instead")]
	public float NumberProp131
	{
		get
		{
			return Method06756();
		}
		set
		{
			Method06755(value);
		}
	}

	[Obsolete("Use 'fillDirection' instead")]
	public bool FlagProp170
	{
		get
		{
			return Method06760();
		}
		set
		{
			Method06753(value);
		}
	}

	protected override void Method00752()
	{
		GameObject gameObject425 = ((!(mBG != null) || (!(mBG.GetComponent<Collider>() != null) && !(mBG.GetComponent<Collider2D>() != null))) ? base.gameObject : mBG.gameObject);
		MonoBehaviour399 monoBehaviour399_7 = MonoBehaviour399.Method00607(gameObject425);
		monoBehaviour399_7.delegate087_2 = (MonoBehaviour399.Delegate087)Delegate.Combine(monoBehaviour399_7.delegate087_2, new MonoBehaviour399.Delegate087(Method06761));
		monoBehaviour399_7.delegate089_1 = (MonoBehaviour399.Delegate089)Delegate.Combine(monoBehaviour399_7.delegate089_1, new MonoBehaviour399.Delegate089(Method06762));
		if (transform69 != null && (transform69.GetComponent<Collider>() != null || transform69.GetComponent<Collider2D>() != null) && (mFG == null || transform69 != mFG.Method00902()))
		{
			MonoBehaviour399 jJJIJJIJJIIIJIJJIIIJJJIJIJJJJJJJJIJIJJJIJJJJJII2 = MonoBehaviour399.Method00607(transform69.gameObject);
			jJJIJJIJJIIIJIJJIIIJJJIJIJJJJJJJJIJIJJJIJJJJJII2.delegate087_2 = (MonoBehaviour399.Delegate087)Delegate.Combine(jJJIJJIJJIIIJIJJIIIJJJIJIJJJJJJJJIJIJJJIJJJJJII2.delegate087_2, new MonoBehaviour399.Delegate087(Method06764));
			jJJIJJIJJIIIJIJJIIIJJJIJIJJJJJJJJIJIJJJIJJJJJII2.delegate089_1 = (MonoBehaviour399.Delegate089)Delegate.Combine(jJJIJJIJJIIIJIJJIIIJJJIJIJJJJJJJJIJIJJJIJJJJJII2.delegate089_1, new MonoBehaviour399.Delegate089(Method06757));
		}
	}

	public void Method06753(bool flag1354)
	{
	}

	[SpecialName]
	public bool Method06754()
	{
		return Method03899();
	}

	public void Method06755(float number2882)
	{
		Method00577(number2882);
	}

	public float Method06756()
	{
		return Method00578();
	}

	protected void Method06757(GameObject gameObject392, Vector2 vector2_190)
	{
		if (MonoBehaviour319.Method05733() != MonoBehaviour319.Enum078.Controller)
		{
			camera13 = MonoBehaviour319.camera23;
			Method00577(number381 + Method03892(MonoBehaviour319.Method05717()));
		}
	}

	protected void Method06758(GameObject gameObject393, Vector2 vector2_191)
	{
		if (MonoBehaviour319.Method05733() != (MonoBehaviour319.Enum078)4)
		{
			camera13 = MonoBehaviour319.camera23;
			Method00577(number381 + Method03892(MonoBehaviour319.Method05717()));
		}
	}

	protected override void Method03129()
	{
		if (direction != Enum095.Upgraded)
		{
			mValue = rawValue;
			if (foreground != null)
			{
				mFG = foreground.GetComponent<MonoBehaviour301>();
			}
			if (direction == Enum095.Horizontal)
			{
				mFill = (mInverted ? Enum048.RightToLeft : Enum048.LeftToRight);
			}
			else
			{
				mFill = ((!mInverted) ? Enum048.BottomToTop : Enum048.TopToBottom);
			}
			direction = Enum095.Upgraded;
		}
	}

	protected virtual void Method06759()
	{
		GameObject gameObject426 = ((!(mBG != null) || (!(mBG.GetComponent<Collider>() != null) && !(mBG.GetComponent<Collider2D>() != null))) ? base.gameObject : mBG.gameObject);
		MonoBehaviour399 monoBehaviour399_8 = MonoBehaviour399.Method00607(gameObject426);
		monoBehaviour399_8.delegate087_2 = (MonoBehaviour399.Delegate087)Delegate.Combine(monoBehaviour399_8.delegate087_2, new MonoBehaviour399.Delegate087(Method06761));
		monoBehaviour399_8.delegate089_1 = (MonoBehaviour399.Delegate089)Delegate.Combine(monoBehaviour399_8.delegate089_1, new MonoBehaviour399.Delegate089(Method06762));
		if (transform69 != null && (transform69.GetComponent<Collider>() != null || transform69.GetComponent<Collider2D>() != null) && (mFG == null || transform69 != mFG.Method00902()))
		{
			MonoBehaviour399 jJJIJJIJJIIIJIJJIIIJJJIJIJJJJJJJJIJIJJJIJJJJJII2 = MonoBehaviour399.Method00607(transform69.gameObject);
			jJJIJJIJJIIIJIJJIIIJJJIJIJJJJJJJJIJIJJJIJJJJJII2.delegate087_2 = (MonoBehaviour399.Delegate087)Delegate.Combine(jJJIJJIJJIIIJIJJIIIJJJIJIJJJJJJJJIJIJJJIJJJJJII2.delegate087_2, new MonoBehaviour399.Delegate087(Method06764));
			jJJIJJIJJIIIJIJJIIIJJJIJIJJJJJJJJIJIJJJIJJJJJII2.delegate089_1 = (MonoBehaviour399.Delegate089)Delegate.Combine(jJJIJJIJJIIIJIJJIIIJJJIJIJJJJJJJJIJIJJJIJJJJJII2.delegate089_1, new MonoBehaviour399.Delegate089(Method06757));
		}
	}

	public bool Method06760()
	{
		return Method03899();
	}

	protected void Method06761(GameObject gameObject394, bool flag1355)
	{
		if (MonoBehaviour319.Method05733() != MonoBehaviour319.Enum078.Controller)
		{
			camera13 = MonoBehaviour319.camera23;
			Method00577(Method03892(MonoBehaviour319.Method05717()));
			if (!flag1355 && delegate040_1 != null)
			{
				delegate040_1();
			}
		}
	}

	public override void Method02452(Vector2 vector2_192)
	{
		if (base.enabled && Method00721())
		{
			base.Method02452(vector2_192);
		}
	}

	public bool Method00721()
	{
		Collider component = GetComponent<Collider>();
		if (component != null)
		{
			return component.enabled;
		}
		Collider2D component2 = GetComponent<Collider2D>();
		return component2 != null && component2.enabled;
	}

	protected virtual void Method03132()
	{
		if (direction != Enum095.Vertical)
		{
			mValue = rawValue;
			if (foreground != null)
			{
				mFG = foreground.GetComponent<MonoBehaviour301>();
			}
			if (direction == Enum095.Horizontal)
			{
				mFill = ((!mInverted) ? Enum048.RightToLeft : Enum048.RightToLeft);
			}
			else
			{
				mFill = (mInverted ? ((Enum048)4) : Enum048.LeftToRight);
			}
			direction = (Enum095)3;
		}
	}

	protected void Method06762(GameObject gameObject395, Vector2 vector2_193)
	{
		if (MonoBehaviour319.Method05733() != MonoBehaviour319.Enum078.Controller)
		{
			camera13 = MonoBehaviour319.camera23;
			Method00577(Method03892(MonoBehaviour319.Method05717()));
		}
	}

	[SpecialName]
	public void Method06763(float number2883)
	{
		Method00577(number2883);
	}

	protected void Method06764(GameObject gameObject396, bool flag1356)
	{
		if (MonoBehaviour319.Method05733() != MonoBehaviour319.Enum078.Controller)
		{
			camera13 = MonoBehaviour319.camera23;
			if (flag1356)
			{
				number381 = ((!(mFG == null)) ? (Method00578() - Method03892(MonoBehaviour319.Method05717())) : 0f);
			}
			else if (delegate040_1 != null)
			{
				delegate040_1();
			}
		}
	}

	protected void Method06765(GameObject gameObject397, Vector2 vector2_194)
	{
		if (MonoBehaviour319.Method05733() != (MonoBehaviour319.Enum078)7)
		{
			camera13 = MonoBehaviour319.camera23;
			Method00577(number381 + Method03892(MonoBehaviour319.Method05717()));
		}
	}
}
