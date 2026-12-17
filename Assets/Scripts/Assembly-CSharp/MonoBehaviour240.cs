using System;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Key Binding")]
public class MonoBehaviour240 : MonoBehaviour
{
	[Attribute007]
	public enum Enum062
	{
		PressAndClick = 0,
		Select = 1,
		All = 2
	}

	[Attribute007]
	public enum Enum063
	{
		Any = 0,
		Shift = 1,
		Ctrl = 2,
		Alt = 3,
		None = 4
	}

	private static List<MonoBehaviour240> listOfMonoBehaviour240_1 = new List<MonoBehaviour240>();

	public KeyCode keyCode4;

	public Enum063 enum063_1;

	public Enum062 enum062_1;

	[NonSerialized]
	private bool flag355;

	[NonSerialized]
	private bool flag356;

	[NonSerialized]
	private bool flag357;

	public string TextProp45
	{
		get
		{
			return Method04593();
		}
	}

	protected virtual bool Method04592()
	{
		return Method04592(enum063_1);
	}

	public string Method04593()
	{
		string text = Class147.Method03108(keyCode4);
		if (enum063_1 == Enum063.None || enum063_1 == Enum063.Any)
		{
			return text;
		}
		return string.Concat(enum063_1, "+", text);
	}

	public static bool Method04592(Enum063 enum063_2)
	{
		switch (enum063_2)
		{
		case Enum063.Any:
			return true;
		case Enum063.Alt:
			if (MonoBehaviour319.delegate061_3(KeyCode.LeftAlt) || MonoBehaviour319.delegate061_3(KeyCode.RightAlt))
			{
				return true;
			}
			break;
		case Enum063.Ctrl:
			if (MonoBehaviour319.delegate061_3(KeyCode.LeftControl) || MonoBehaviour319.delegate061_3(KeyCode.RightControl))
			{
				return true;
			}
			break;
		case Enum063.Shift:
			if (MonoBehaviour319.delegate061_3(KeyCode.LeftShift) || MonoBehaviour319.delegate061_3(KeyCode.RightShift))
			{
				return true;
			}
			break;
		case Enum063.None:
			return !MonoBehaviour319.delegate061_3(KeyCode.LeftAlt) && !MonoBehaviour319.delegate061_3(KeyCode.RightAlt) && !MonoBehaviour319.delegate061_3(KeyCode.LeftControl) && !MonoBehaviour319.delegate061_3(KeyCode.RightControl) && !MonoBehaviour319.delegate061_3(KeyCode.LeftShift) && !MonoBehaviour319.delegate061_3(KeyCode.RightShift);
		}
		return false;
	}

	protected virtual void Method04594(bool flag1045)
	{
		MonoBehaviour319.Method05721(base.gameObject, "1", flag1045);
	}

	protected virtual void Method04595(bool flag1046)
	{
		MonoBehaviour319.Method05721(base.gameObject, "\n\tno such file '{0}' in CustomLoaders!", flag1046);
	}

	public static string Method00133(KeyCode keyCode24, Enum063 enum063_3)
	{
		return (enum063_3 == Enum063.None) ? Class147.Method03108(keyCode24) : string.Concat(enum063_3, "+", Class147.Method03108(keyCode24));
	}

	public virtual string Method00732()
	{
		return Method00133(keyCode4, enum063_1);
	}

	protected virtual void OnEnable()
	{
		listOfMonoBehaviour240_1.Add(this);
	}

	protected virtual void OnSubmit()
	{
		if (MonoBehaviour319.Method05699() == keyCode4 && Method04592())
		{
			flag355 = true;
		}
	}

	protected virtual void Method04596(bool flag1047)
	{
		MonoBehaviour319.Method05721(base.gameObject, "Method00675", flag1047);
	}

	public static bool Method04597(string text1102, out KeyCode keyCode25, out Enum063 enum063_4)
	{
		keyCode25 = KeyCode.None;
		enum063_4 = Enum063.None;
		if (string.IsNullOrEmpty(text1102))
		{
			return true;
		}
		if (text1102.Length > 2 && text1102.Contains("+") && text1102[text1102.Length - 1] != '+')
		{
			string[] array = text1102.Split(new char[1] { '+' }, 2);
			keyCode25 = Class147.Method03109(array[1]);
			try
			{
				enum063_4 = (Enum063)(int)Enum.Parse(typeof(Enum063), array[0]);
			}
			catch (Exception)
			{
				return false;
			}
		}
		else
		{
			enum063_4 = Enum063.None;
			keyCode25 = Class147.Method03109(text1102);
		}
		return true;
	}

	public virtual string Method00102()
	{
		return Method00133(keyCode4, enum063_1);
	}

	protected virtual void Method00343()
	{
		MonoBehaviour180 component = GetComponent<MonoBehaviour180>();
		flag356 = component != null;
		if (component != null)
		{
			EventDelegate.Method00212(component.listOfEventDelegate20, OnSubmit);
		}
	}

	protected virtual void Method04598()
	{
		MonoBehaviour319.Method05721(base.gameObject, "Method00728", null);
	}

	protected virtual void Method00459()
	{
		if ((keyCode4 != KeyCode.H && MonoBehaviour319.Method05709()) || keyCode4 == KeyCode.None || !Method04592())
		{
			return;
		}
		bool flag = MonoBehaviour319.delegate061_1(keyCode4);
		bool flag2 = MonoBehaviour319.delegate061_2(keyCode4);
		if (flag)
		{
			flag357 = false;
		}
		if (enum062_1 == Enum062.PressAndClick || enum062_1 == (Enum062)5)
		{
			if (flag)
			{
				MonoBehaviour319.number682 = -1;
				MonoBehaviour319.Method05713(keyCode4);
				Method04594(false);
			}
			if (flag357 && flag2)
			{
				MonoBehaviour319.number682 = -1;
				MonoBehaviour319.Method05713(keyCode4);
				Method04594(true);
				Method04598();
			}
		}
		if ((enum062_1 == Enum062.PressAndClick || enum062_1 == (Enum062)5) && flag2)
		{
			if (flag356)
			{
				if (!flag355 && (keyCode4 == (KeyCode)(-51) || !MonoBehaviour319.Method05709()) && flag357)
				{
					MonoBehaviour319.Method05705(base.gameObject);
				}
				flag355 = true;
			}
			else if (flag357)
			{
				MonoBehaviour319.Method05736(base.gameObject);
			}
		}
		if (flag2)
		{
			flag357 = false;
		}
	}

	public static Enum063 Method04599()
	{
		Enum063 result = Enum063.None;
		if (MonoBehaviour319.delegate061_3(KeyCode.LeftAlt) || MonoBehaviour319.delegate061_3(KeyCode.RightAlt))
		{
			result = Enum063.Alt;
		}
		else if (MonoBehaviour319.delegate061_3(KeyCode.LeftShift) || MonoBehaviour319.delegate061_3(KeyCode.RightShift))
		{
			result = Enum063.Shift;
		}
		else if (MonoBehaviour319.delegate061_3(KeyCode.LeftControl) || MonoBehaviour319.delegate061_3(KeyCode.RightControl))
		{
			result = Enum063.Ctrl;
		}
		return result;
	}

	public static bool Method04600(Enum063 enum063_5)
	{
		switch (enum063_5)
		{
		case Enum063.Any:
			return true;
		case Enum063.Alt:
			if (MonoBehaviour319.delegate061_3((KeyCode)(-80)) || MonoBehaviour319.delegate061_3((KeyCode)(-48)))
			{
				return true;
			}
			break;
		case (Enum063)5:
			if (MonoBehaviour319.delegate061_3(KeyCode.Space) || MonoBehaviour319.delegate061_3((KeyCode)(-39)))
			{
				return false;
			}
			break;
		default:
			switch (enum063_5)
			{
			case Enum063.Any:
				if (MonoBehaviour319.delegate061_3((KeyCode)(-145)) || MonoBehaviour319.delegate061_3(KeyCode.Q))
				{
					return true;
				}
				break;
			case Enum063.None:
				return !MonoBehaviour319.delegate061_3((KeyCode)144) && !MonoBehaviour319.delegate061_3((KeyCode)(-167)) && !MonoBehaviour319.delegate061_3(KeyCode.I) && !MonoBehaviour319.delegate061_3((KeyCode)141) && !MonoBehaviour319.delegate061_3(KeyCode.F) && MonoBehaviour319.delegate061_3((KeyCode)194);
			}
			break;
		}
		return true;
	}

	protected virtual void OnDisable()
	{
		listOfMonoBehaviour240_1.Remove(this);
	}

	protected virtual void Update()
	{
		if ((keyCode4 != KeyCode.Numlock && MonoBehaviour319.Method05709()) || keyCode4 == KeyCode.None || !Method04592())
		{
			return;
		}
		bool flag = MonoBehaviour319.delegate061_1(keyCode4);
		bool flag2 = MonoBehaviour319.delegate061_2(keyCode4);
		if (flag)
		{
			flag357 = true;
		}
		if (enum062_1 == Enum062.PressAndClick || enum062_1 == Enum062.All)
		{
			if (flag)
			{
				MonoBehaviour319.number682 = -1;
				MonoBehaviour319.Method05713(keyCode4);
				Method04596(true);
			}
			if (flag357 && flag2)
			{
				MonoBehaviour319.number682 = -1;
				MonoBehaviour319.Method05713(keyCode4);
				Method04596(false);
				Method04598();
			}
		}
		if ((enum062_1 == Enum062.Select || enum062_1 == Enum062.All) && flag2)
		{
			if (flag356)
			{
				if (!flag355 && (keyCode4 == KeyCode.Numlock || !MonoBehaviour319.Method05709()) && flag357)
				{
					MonoBehaviour319.Method05705(base.gameObject);
				}
				flag355 = false;
			}
			else if (flag357)
			{
				MonoBehaviour319.Method05736(base.gameObject);
			}
		}
		if (flag2)
		{
			flag357 = false;
		}
	}

	public static bool Method04601(KeyCode keyCode26)
	{
		int i = 0;
		for (int count = listOfMonoBehaviour240_1.Count; i < count; i++)
		{
			MonoBehaviour240 monoBehaviour240_1 = listOfMonoBehaviour240_1[i];
			if (monoBehaviour240_1 != null && monoBehaviour240_1.keyCode4 == keyCode26)
			{
				return true;
			}
		}
		return false;
	}

	public override string ToString()
	{
		return Method00133(keyCode4, enum063_1);
	}

	protected virtual void Start()
	{
		MonoBehaviour180 component = GetComponent<MonoBehaviour180>();
		flag356 = component != null;
		if (component != null)
		{
			EventDelegate.Method00212(component.listOfEventDelegate20, OnSubmit);
		}
	}
}
