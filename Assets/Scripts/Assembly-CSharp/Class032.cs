using System;
using System.Runtime.CompilerServices;

public class Class032
{
	private string text34;

	private bool flag98;

	private string text35;

	[Obsolete("Use UserId.")]
	public string TextProp11
	{
		get
		{
			return Method00771();
		}
	}

	public string TextProp12
	{
		get
		{
			return Method00596();
		}
		protected internal set
		{
			Method00605(value);
		}
	}

	public bool FlagProp26
	{
		get
		{
			return Method01067();
		}
		protected internal set
		{
			Method01063(value);
		}
	}

	public string TextProp13
	{
		get
		{
			return Method01062();
		}
		protected internal set
		{
			Method01065(value);
		}
	}

	public bool FlagProp27
	{
		get
		{
			return Method01061();
		}
	}

	protected internal void Method00605(string text549)
	{
		text34 = text549;
	}

	public bool Method01061()
	{
		return Method01067() && !string.IsNullOrEmpty(Method01062());
	}

	public string Method00771()
	{
		return Method00596();
	}

	public string Method01062()
	{
		return text35;
	}

	protected internal void Method01063(bool flag734)
	{
		flag98 = flag734;
	}

	[SpecialName]
	public string Method01064()
	{
		return Method00596();
	}

	protected internal void Method01065(string text550)
	{
		text35 = text550;
	}

	public string Method00596()
	{
		return text34;
	}

	public override string ToString()
	{
		return string.Format("{0}\t is: {1}", Method00596(), (!Method01067()) ? "offline" : ((!Method01061()) ? "on master" : "playing"));
	}

	[SpecialName]
	public bool Method01066()
	{
		return !Method01067() || !string.IsNullOrEmpty(Method01062());
	}

	public bool Method01067()
	{
		return flag98;
	}

	[SpecialName]
	public string Method01068()
	{
		return text34;
	}

	[SpecialName]
	public bool Method01069()
	{
		return flag98;
	}

	public virtual string Method00117()
	{
		return string.Format("Clear", Method00596(), (!Method01067()) ? "not available at the moment" : ((!Method01061()) ? "{0:0.#######}" : " scene: "));
	}
}
