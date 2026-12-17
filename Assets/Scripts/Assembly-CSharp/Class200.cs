using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

[DefaultMember("Item")]
[Attribute003(Enum019.Stateful)]
public class Class200
{
	private Action<int, double> callback143;

	private int number416;

	public int NumberProp66
	{
		get
		{
			return Method04149();
		}
		set
		{
			Method04144(value);
		}
	}

	// C# has no syntax for parameterized property 'IJJIIIJJIIIJIIJJJIJJJIIJJJJJIIIIJJIIIJIIIIIIIIJ'.
	public int Method02224(string text1028)
	{
		return Method02237(text1028);
	}

	public void Method02225(string text1029, int number1993)
	{
		Method02232(text1029, number1993);
	}

	public event Action<int, double> Event008
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			Method04153(value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			Method04148(value);
		}
	}

	public Class200()
	{
	}

	public void Start()
	{
	}

	public void Method04144(int number1994)
	{
		number416 = number1994;
	}

	[SpecialName]
	public void Method04145(string text1030, int number1995)
	{
	}

	public void Method04146<T>(T t46)
	{
	}

	public void Method02232(string text1031, int number1996)
	{
	}

	~Class200()
	{
		Debug.Log("~StatefullTest");
	}

	public static void Method04147(int number1997, int number1998)
	{
	}

	public Class200(int number1999, int number2000)
	{
		if (number1999 <= 0)
		{
			Debug.Log("a=" + number1999);
			if (number2000 <= 0 && number1999 + number2000 <= 0)
			{
				Debug.Log("b=" + number2000);
			}
		}
	}

	public static void Method04147(string text1032, int number2002, int number2001)
	{
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public void Method04148(Action<int, double> callback413)
	{
		this.callback143 = (Action<int, double>)Delegate.Remove(this.callback143, callback413);
	}

	public int Method04149()
	{
		return number416;
	}

	public int Method02237(string text1033)
	{
		return 1;
	}

	protected virtual void Method04150()
	{
		try
		{
			Debug.Log(" / ");
		}
		finally
		{
			
		}
	}

	private void Method04151()
	{
	}

	[SpecialName]
	public void Method04152(Action<int, double> callback414)
	{
		this.callback143 = (Action<int, double>)Delegate.Combine(this.callback143, callback414);
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public void Method04153(Action<int, double> callback415)
	{
		this.callback143 = (Action<int, double>)Delegate.Combine(this.callback143, callback415);
	}

	public static void Method04154(string text1034, int number2004, int number2003)
	{
	}

	[SpecialName]
	public void Method04155(Action<int, double> callback416)
	{
		this.callback143 = (Action<int, double>)Delegate.Combine(this.callback143, callback416);
	}
}
