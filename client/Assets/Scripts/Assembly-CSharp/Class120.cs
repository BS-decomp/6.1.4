using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class Class120
{
	private CustomAuthenticationType customAuthenticationType1 = CustomAuthenticationType.None;

	private string text69;

	private object value20;

	private string text70;

	private string text71;

	public CustomAuthenticationType CustomAuthenticationTypeProp1
	{
		get
		{
			return Method02512();
		}
		set
		{
			Method02501(value);
		}
	}

	public string TextProp23
	{
		get
		{
			return Method02511();
		}
		set
		{
			Method02507(value);
		}
	}

	public object ObjectProp2
	{
		get
		{
			return Method02505();
		}
		private set
		{
			Method02509(value);
		}
	}

	public string TextProp24
	{
		get
		{
			return Method02508();
		}
		set
		{
			Method02504(value);
		}
	}

	public string TextProp25
	{
		get
		{
			return Method00596();
		}
		set
		{
			Method00605(value);
		}
	}

	public override string ToString()
	{
		return string.Format("AuthenticationValues UserId: {0}, GetParameters: {1} Token available: {2}", Method00596(), Method02511(), Method02508() != null);
	}

	public virtual void Method02500(string text729, string text730)
	{
		string text = ((!string.IsNullOrEmpty(Method02511())) ? "&" : string.Empty);
		Method02507(string.Format("{0}{1}{2}={3}", Method02511(), text, Uri.EscapeDataString(text729), Uri.EscapeDataString(text730)));
	}

	public void Method02501(CustomAuthenticationType customAuthenticationType2)
	{
		customAuthenticationType1 = customAuthenticationType2;
	}

	public Class120(string text731)
	{
		Method00605(text731);
	}

	public virtual void Method02502(byte[] arrayOfbyteValue47)
	{
		Method02509(arrayOfbyteValue47);
	}

	public void Method00605(string text732)
	{
		text71 = text732;
	}

	[SpecialName]
	public void Method02503(CustomAuthenticationType customAuthenticationType3)
	{
		customAuthenticationType1 = customAuthenticationType3;
	}

	public void Method02504(string text733)
	{
		text70 = text733;
	}

	public virtual void Method02502(Dictionary<string, object> dictionary139)
	{
		Method02509(dictionary139);
	}

	public string Method00596()
	{
		return text71;
	}

	public object Method02505()
	{
		return value20;
	}

	[SpecialName]
	public string Method02506()
	{
		return text70;
	}

	public void Method02507(string text734)
	{
		text69 = text734;
	}

	public string Method02508()
	{
		return text70;
	}

	private void Method02509(object value222)
	{
		value20 = value222;
	}

	public virtual string Method00102()
	{
		return string.Format("com.rexetstudio.blockstrike.m5000", Method00596(), Method02511(), Method02508() != null);
	}

	public virtual void Method02502(string text735)
	{
		Method02509((!string.IsNullOrEmpty(text735)) ? text735 : null);
	}

	public virtual void Method02510(byte[] arrayOfbyteValue48)
	{
		Method02509(arrayOfbyteValue48);
	}

	public string Method02511()
	{
		return text69;
	}

	public CustomAuthenticationType Method02512()
	{
		return customAuthenticationType1;
	}

	public Class120()
	{
	}

	[SpecialName]
	public string Method02513()
	{
		return text69;
	}
}
