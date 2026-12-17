using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Event Trigger")]
public class MonoBehaviour101 : MonoBehaviour
{
	public static MonoBehaviour101 monoBehaviour101_1;

	public List<EventDelegate> listOfEventDelegate3 = new List<EventDelegate>();

	public List<EventDelegate> listOfEventDelegate4 = new List<EventDelegate>();

	public List<EventDelegate> listOfEventDelegate5 = new List<EventDelegate>();

	public List<EventDelegate> listOfEventDelegate6 = new List<EventDelegate>();

	public List<EventDelegate> listOfEventDelegate7 = new List<EventDelegate>();

	public List<EventDelegate> listOfEventDelegate8 = new List<EventDelegate>();

	public List<EventDelegate> listOfEventDelegate9 = new List<EventDelegate>();

	public List<EventDelegate> listOfEventDelegate10 = new List<EventDelegate>();

	public List<EventDelegate> listOfEventDelegate11 = new List<EventDelegate>();

	public List<EventDelegate> listOfEventDelegate12 = new List<EventDelegate>();

	public List<EventDelegate> listOfEventDelegate13 = new List<EventDelegate>();

	public List<EventDelegate> listOfEventDelegate14 = new List<EventDelegate>();

	public List<EventDelegate> listOfEventDelegate15 = new List<EventDelegate>();

	public bool FlagProp61
	{
		get
		{
			return Method00721();
		}
	}

	private void Method02638()
	{
		if (!(monoBehaviour101_1 != null) && Method02643())
		{
			monoBehaviour101_1 = this;
			EventDelegate.Method00214(listOfEventDelegate9);
			monoBehaviour101_1 = null;
		}
	}

	private void Method02639(GameObject gameObject186)
	{
		if (!(monoBehaviour101_1 != null) && Method00721())
		{
			monoBehaviour101_1 = this;
			EventDelegate.Method00214(listOfEventDelegate14);
			monoBehaviour101_1 = null;
		}
	}

	private void Method02640(GameObject gameObject187)
	{
		if (!(monoBehaviour101_1 != null) && Method00721())
		{
			monoBehaviour101_1 = this;
			EventDelegate.Method00214(listOfEventDelegate13);
			monoBehaviour101_1 = null;
		}
	}

	private void Method00675(bool flag825)
	{
		if (!(monoBehaviour101_1 != null) && Method00721())
		{
			monoBehaviour101_1 = this;
			if (flag825)
			{
				EventDelegate.Method00214(listOfEventDelegate5);
			}
			else
			{
				EventDelegate.Method00214(listOfEventDelegate6);
			}
			monoBehaviour101_1 = null;
		}
	}

	private void Method02641()
	{
		if (!(monoBehaviour101_1 != null) && Method00721())
		{
			monoBehaviour101_1 = this;
			EventDelegate.Method00214(listOfEventDelegate10);
			monoBehaviour101_1 = null;
		}
	}

	private void Method02642()
	{
		if (!(monoBehaviour101_1 != null))
		{
			monoBehaviour101_1 = this;
			EventDelegate.Method00214(listOfEventDelegate12);
			monoBehaviour101_1 = null;
		}
	}

	[SpecialName]
	public bool Method02643()
	{
		Collider component = GetComponent<Collider>();
		if (component != null)
		{
			return component.enabled;
		}
		Collider2D component2 = GetComponent<Collider2D>();
		return component2 != null && component2.enabled;
	}

	private void Method02644()
	{
		if (!(monoBehaviour101_1 != null))
		{
			monoBehaviour101_1 = this;
			EventDelegate.Method00214(listOfEventDelegate11);
			monoBehaviour101_1 = null;
		}
	}

	private void Method02645()
	{
		if (!(monoBehaviour101_1 != null) && Method00721())
		{
			monoBehaviour101_1 = this;
			EventDelegate.Method00221(listOfEventDelegate10);
			monoBehaviour101_1 = null;
		}
	}

	private void Method02646(GameObject gameObject188)
	{
		if (!(monoBehaviour101_1 != null) && Method02643())
		{
			monoBehaviour101_1 = this;
			EventDelegate.Method00221(listOfEventDelegate14);
			monoBehaviour101_1 = null;
		}
	}

	private void Method02362(bool flag826)
	{
		if (!(monoBehaviour101_1 != null) && Method00721())
		{
			monoBehaviour101_1 = this;
			if (flag826)
			{
				EventDelegate.Method00214(listOfEventDelegate3);
			}
			else
			{
				EventDelegate.Method00214(listOfEventDelegate4);
			}
			monoBehaviour101_1 = null;
		}
	}

	private void Method02647(bool flag827)
	{
		if (!(monoBehaviour101_1 != null) && Method00721())
		{
			monoBehaviour101_1 = this;
			if (flag827)
			{
				EventDelegate.Method00214(listOfEventDelegate3);
			}
			else
			{
				EventDelegate.Method00214(listOfEventDelegate4);
			}
			monoBehaviour101_1 = null;
		}
	}

	private void Method02018(bool flag828)
	{
		if (!(monoBehaviour101_1 != null) && Method02643())
		{
			monoBehaviour101_1 = this;
			if (flag828)
			{
				EventDelegate.Method00214(listOfEventDelegate5);
			}
			else
			{
				EventDelegate.Method00221(listOfEventDelegate6);
			}
			monoBehaviour101_1 = null;
		}
	}

	private void Method00728()
	{
		if (!(monoBehaviour101_1 != null) && Method00721())
		{
			monoBehaviour101_1 = this;
			EventDelegate.Method00214(listOfEventDelegate9);
			monoBehaviour101_1 = null;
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

	private void Method00674(Vector2 vector2_101)
	{
		if (!(monoBehaviour101_1 != null))
		{
			monoBehaviour101_1 = this;
			EventDelegate.Method00214(listOfEventDelegate15);
			monoBehaviour101_1 = null;
		}
	}

	private void Method02360(bool flag829)
	{
		if (!(monoBehaviour101_1 != null) && Method00721())
		{
			monoBehaviour101_1 = this;
			if (flag829)
			{
				EventDelegate.Method00214(listOfEventDelegate7);
			}
			else
			{
				EventDelegate.Method00214(listOfEventDelegate8);
			}
			monoBehaviour101_1 = null;
		}
	}
}
