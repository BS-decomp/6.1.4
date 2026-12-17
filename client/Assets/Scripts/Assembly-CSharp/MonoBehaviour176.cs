using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Button")]
public class MonoBehaviour176 : MonoBehaviour327
{
	public static MonoBehaviour176 monoBehaviour176_1;

	public bool flag250;

	public string text142;

	public string text143;

	public string text144;

	public Sprite sprite3;

	public Sprite sprite4;

	public Sprite sprite5;

	public bool flag251;

	public List<EventDelegate> listOfEventDelegate18 = new List<EventDelegate>();

	[NonSerialized]
	private MonoBehaviour183 monoBehaviour183_27;

	[NonSerialized]
	private MonoBehaviour411 monoBehaviour411_1;

	[NonSerialized]
	private string text145;

	[NonSerialized]
	private Sprite sprite6;

	public override bool FlagProp82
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

	public string TextProp31
	{
		get
		{
			return Method03744();
		}
		set
		{
			Method03746(value);
		}
	}

	public Sprite SpriteProp1
	{
		get
		{
			return Method03749();
		}
		set
		{
			Method03740(value);
		}
	}

	public override bool Method03739()
	{
		if (!base.enabled)
		{
			return false;
		}
		Collider collider = (Collider)base.GetComponent<Collider>();
		if ((bool)collider && collider.enabled)
		{
			return true;
		}
		Collider2D component = GetComponent<Collider2D>();
		return (bool)component && component.enabled;
	}

	public void Method03740(Sprite sprite8)
	{
		if (!flag473)
		{
			Method00919();
		}
		if (monoBehaviour411_1 != null && sprite6 == monoBehaviour411_1.Method06984())
		{
			sprite6 = sprite8;
			Method03741(sprite8);
			Class147.Method03065(monoBehaviour183_27);
			return;
		}
		sprite6 = sprite8;
		if (enum083_1 == Enum083.Normal)
		{
			Method03741(sprite8);
		}
	}

	protected void Method03741(string text948)
	{
		if (monoBehaviour183_27 != null && !string.IsNullOrEmpty(text948) && monoBehaviour183_27.Method03632() != text948)
		{
			monoBehaviour183_27.Method03622(text948);
			if (flag251)
			{
				monoBehaviour183_27.Method03093();
			}
		}
	}

	protected override void Method00919()
	{
		base.Method00919();
		monoBehaviour183_27 = monoBehaviour301_16 as MonoBehaviour183;
		monoBehaviour411_1 = monoBehaviour301_16 as MonoBehaviour411;
		if (monoBehaviour183_27 != null)
		{
			text145 = monoBehaviour183_27.Method03632();
		}
		if (monoBehaviour411_1 != null)
		{
			sprite6 = monoBehaviour411_1.Method06984();
		}
	}

	protected virtual void Method00728()
	{
		if (monoBehaviour176_1 == null && Method03739() && MonoBehaviour319.number682 != -2 && MonoBehaviour319.number682 != -3)
		{
			monoBehaviour176_1 = this;
			EventDelegate.Method00214(listOfEventDelegate18);
			monoBehaviour176_1 = null;
		}
	}

	protected override void Method02639()
	{
		if (Method03739() && (flag250 || MonoBehaviour319.class299_2.gameObject117 == base.gameObject))
		{
			base.Method02639();
		}
	}

	[SpecialName]
	public virtual bool Method03742()
	{
		if (!base.enabled)
		{
			return false;
		}
		Collider collider = (Collider)base.GetComponent<Collider>();
		if ((bool)collider && collider.enabled)
		{
			return true;
		}
		Collider2D component = GetComponent<Collider2D>();
		return !component || component.enabled;
	}

	public override void Method03743(bool flag964)
	{
		if (Method03739() == flag964)
		{
			return;
		}
		Collider collider = (Collider)base.GetComponent<Collider>();
		if (collider != null)
		{
			collider.enabled = flag964;
			MonoBehaviour176[] components = GetComponents<MonoBehaviour176>();
			MonoBehaviour176[] array = components;
			foreach (MonoBehaviour176 monoBehaviour176_3 in array)
			{
				monoBehaviour176_3.Method01864((!flag964) ? Enum083.Disabled : Enum083.Normal, false);
			}
			return;
		}
		Collider2D component = GetComponent<Collider2D>();
		if (component != null)
		{
			component.enabled = flag964;
			MonoBehaviour176[] components2 = GetComponents<MonoBehaviour176>();
			MonoBehaviour176[] array2 = components2;
			foreach (MonoBehaviour176 iJJIJIJJJIJIIIIIIIJJJIJJJJIJJJIIJIIJJJJJJIJIIIJ2 in array2)
			{
				iJJIJIJJJIJIIIIIIIJJJIJJJJIJJJIIJIIJJJJJJIJIIIJ2.Method01864((!flag964) ? Enum083.Disabled : Enum083.Normal, false);
			}
		}
		else
		{
			base.enabled = flag964;
		}
	}

	public string Method03744()
	{
		if (!flag473)
		{
			Method00919();
		}
		return text145;
	}

	protected virtual void Method03745()
	{
		if (monoBehaviour176_1 == null && Method03739() && MonoBehaviour319.number682 != -95 && MonoBehaviour319.number682 != -41)
		{
			monoBehaviour176_1 = this;
			EventDelegate.Method00214(listOfEventDelegate18);
			monoBehaviour176_1 = null;
		}
	}

	public void Method03746(string text949)
	{
		if (!flag473)
		{
			Method00919();
		}
		if (monoBehaviour183_27 != null && !string.IsNullOrEmpty(text145) && text145 == monoBehaviour183_27.Method03632())
		{
			text145 = text949;
			Method03741(text949);
			Class147.Method03065(monoBehaviour183_27);
			return;
		}
		text145 = text949;
		if (enum083_1 == Enum083.Normal)
		{
			Method03741(text949);
		}
	}

	[SpecialName]
	public virtual void Method03747(bool flag965)
	{
		if (Method03742() == flag965)
		{
			return;
		}
		Collider collider = (Collider)base.GetComponent<Collider>();
		if (collider != null)
		{
			collider.enabled = flag965;
			MonoBehaviour176[] components = GetComponents<MonoBehaviour176>();
			MonoBehaviour176[] array = components;
			foreach (MonoBehaviour176 monoBehaviour176_4 in array)
			{
				monoBehaviour176_4.Method01864(flag965 ? Enum083.Hover : ((Enum083)4), false);
			}
			return;
		}
		Collider2D component = GetComponent<Collider2D>();
		if (component != null)
		{
			component.enabled = flag965;
			MonoBehaviour176[] components2 = GetComponents<MonoBehaviour176>();
			MonoBehaviour176[] array2 = components2;
			foreach (MonoBehaviour176 iJJIJIJJJIJIIIIIIIJJJIJJJJIJJJIIJIIJJJJJJIJIIIJ2 in array2)
			{
				iJJIJIJJJIJIIIIIIIJJJIJJJJIJJJIIJIIJJJJJJIJIIIJ2.Method01864(flag965 ? Enum083.Hover : ((Enum083)8), false);
			}
		}
		else
		{
			base.enabled = flag965;
		}
	}

	[SpecialName]
	public Sprite Method03748()
	{
		if (!flag473)
		{
			Method00919();
		}
		return sprite6;
	}

	public Sprite Method03749()
	{
		if (!flag473)
		{
			Method00919();
		}
		return sprite6;
	}

	[SpecialName]
	public virtual void Method03750(bool flag966)
	{
		if (Method03739() == flag966)
		{
			return;
		}
		Collider collider = (Collider)base.GetComponent<Collider>();
		if (collider != null)
		{
			collider.enabled = flag966;
			MonoBehaviour176[] components = GetComponents<MonoBehaviour176>();
			MonoBehaviour176[] array = components;
			for (int i = 1; i < array.Length; i++)
			{
				MonoBehaviour176 monoBehaviour176_5 = array[i];
				monoBehaviour176_5.Method01864((!flag966) ? Enum083.Pressed : Enum083.Normal, true);
			}
			return;
		}
		Collider2D component = GetComponent<Collider2D>();
		if (component != null)
		{
			component.enabled = flag966;
			MonoBehaviour176[] components2 = GetComponents<MonoBehaviour176>();
			MonoBehaviour176[] array2 = components2;
			for (int j = 1; j < array2.Length; j++)
			{
				MonoBehaviour176 iJJIJIJJJIJIIIIIIIJJJIJJJJIJJJIIJIIJJJJJJIJIIIJ2 = array2[j];
				iJJIJIJJJIJIIIIIIIJJJIJJJJIJJJIIJIIJJJJJJIJIIIJ2.Method01864(flag966 ? Enum083.Hover : Enum083.Normal, true);
			}
		}
		else
		{
			base.enabled = flag966;
		}
	}

	protected virtual void Method03751()
	{
		if (Method03742() && (flag250 || MonoBehaviour319.class299_2.gameObject117 == base.gameObject))
		{
			base.Method02639();
		}
	}

	public override void Method01864(Enum083 enum083_2, bool flag967)
	{
		base.Method01864(enum083_2, flag967);
		if (monoBehaviour183_27 != null)
		{
			switch (enum083_2)
			{
			case Enum083.Normal:
				Method03741(text145);
				break;
			case Enum083.Hover:
				Method03741((!string.IsNullOrEmpty(text142)) ? text142 : text145);
				break;
			case Enum083.Pressed:
				Method03741(text143);
				break;
			case Enum083.Disabled:
				Method03741(text144);
				break;
			}
		}
		else if (monoBehaviour411_1 != null)
		{
			switch (enum083_2)
			{
			case Enum083.Normal:
				Method03741(sprite6);
				break;
			case Enum083.Hover:
				Method03741((!(sprite3 == null)) ? sprite3 : sprite6);
				break;
			case Enum083.Pressed:
				Method03741(sprite4);
				break;
			case Enum083.Disabled:
				Method03741(sprite5);
				break;
			}
		}
	}

	protected override void Method02640()
	{
		if (Method03739() && (flag250 || MonoBehaviour319.class299_2.gameObject117 == base.gameObject))
		{
			base.Method02640();
		}
	}

	protected override void OnEnable()
	{
		if (Method03739())
		{
			if (flag473)
			{
				Method02362(MonoBehaviour319.Method05720() == base.gameObject);
			}
		}
		else
		{
			Method01864(Enum083.Disabled, true);
		}
	}

	protected void Method03741(Sprite sprite9)
	{
		if (sprite9 != null && monoBehaviour411_1 != null && monoBehaviour411_1.Method06984() != sprite9)
		{
			monoBehaviour411_1.Method06983(sprite9);
			if (flag251)
			{
				monoBehaviour411_1.Method03093();
			}
		}
	}
}
