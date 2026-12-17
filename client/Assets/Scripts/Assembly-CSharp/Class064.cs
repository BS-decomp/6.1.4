using UnityEngine;

public class Class064 : AndroidJavaProxy
{
	private string text40;

	private string[] arrayOfText2;

	private Class013.Delegate009 delegate009_1;

	public void Method01604(string text620)
	{
		this.text40 = text620;
		MonoBehaviour396.Method06734(Method01610);
	}

	public void Method01605(string text621)
	{
		this.text40 = text621;
		MonoBehaviour396.Method06733(Method01610);
	}

	public void Method01606(string text622)
	{
		this.text40 = text622;
		MonoBehaviour396.Method06732(Method01609);
	}

	public void Method01607(string text623)
	{
		this.text40 = text623;
		MonoBehaviour396.Method06734(Method01611);
	}

	private void Method01608()
	{
		if (delegate009_1 != null)
		{
			delegate009_1(arrayOfText2, Class013.Method00638(arrayOfText2, text40));
			delegate009_1 = null;
		}
	}

	private void Method01609()
	{
		if (delegate009_1 != null)
		{
			delegate009_1(arrayOfText2, Class013.Method00638(arrayOfText2, text40));
			delegate009_1 = null;
		}
	}

	private void Method01610()
	{
		if (delegate009_1 != null)
		{
			delegate009_1(arrayOfText2, Class013.Method00638(arrayOfText2, text40));
			delegate009_1 = null;
		}
	}

	private void Method01611()
	{
		if (delegate009_1 != null)
		{
			delegate009_1(arrayOfText2, Class013.Method00638(arrayOfText2, text40));
			delegate009_1 = null;
		}
	}

	public Class064(string[] arrayOfText49, Class013.Delegate009 delegate009_3)
		: base("com.yasirkula.unity.RuntimePermissionsReceiver")
	{
		text40 = null;
		this.arrayOfText2 = arrayOfText49;
		this.delegate009_1 = delegate009_3;
	}

	public void Method01612(string text624)
	{
		this.text40 = text624;
		MonoBehaviour396.Method06733(Method01608);
	}
}
