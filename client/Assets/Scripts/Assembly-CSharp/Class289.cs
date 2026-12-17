using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

public class Class289 : AndroidJavaProxy
{
	private object value48;

	private string text205;

	public string TextProp51
	{
		get
		{
			return Method05588();
		}
		private set
		{
			Method05584(value);
		}
	}

	[SpecialName]
	private void Method05583(string text1479)
	{
		text205 = text1479;
	}

	private void Method05584(string text1480)
	{
		text205 = text1480;
	}

	public void Method01605(string text1481)
	{
		Method05584(text1481);
		lock (value48)
		{
			Monitor.Pulse(value48);
		}
	}

	[SpecialName]
	private void Method05585(string text1482)
	{
		text205 = text1482;
	}

	public Class289(object value309)
		: base("com.yasirkula.unity.RuntimePermissionsReceiver")
	{
		Method05584(null);
		this.value48 = value309;
	}

	public void Method05586(string text1483)
	{
		Method05583(text1483);
		lock (value48)
		{
			Monitor.Pulse(value48);
		}
	}

	public void Method01606(string text1484)
	{
		Method05583(text1484);
		lock (value48)
		{
			Monitor.Pulse(value48);
		}
	}

	public void Method01604(string text1485)
	{
		Method05584(text1485);
		lock (value48)
		{
			Monitor.Pulse(value48);
		}
	}

	[SpecialName]
	private void Method05587(string text1486)
	{
		text205 = text1486;
	}

	public string Method05588()
	{
		return text205;
	}
}
