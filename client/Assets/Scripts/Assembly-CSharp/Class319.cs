using UnityEngine;

public class Class319
{
	public static void Method06073(int number2664)
	{
		Application.LoadLevel(number2664);
	}

	public static AsyncOperation Method06074(string text1617, Enum084 enum084_1 = Enum084.Single)
	{
		if (enum084_1 == Enum084.Single)
		{
			return Application.LoadLevelAsync(text1617);
		}
		return Application.LoadLevelAdditiveAsync(text1617);
	}

	public static void Method06075(int number2665)
	{
		Application.LoadLevel(number2665);
	}

	public static void Method06076(string text1618)
	{
		Application.LoadLevel(text1618);
	}

	public static void Method06077(string text1619)
	{
		Application.LoadLevel(text1619);
	}

	public static AsyncOperation Method06078(string text1620, Enum084 enum084_2 = Enum084.Single)
	{
		if (enum084_2 == Enum084.Single)
		{
			return Application.LoadLevelAsync(text1620);
		}
		return Application.LoadLevelAdditiveAsync(text1620);
	}

	public static void Method06079(string text1621)
	{
		Application.LoadLevel(text1621);
	}

	public static void Method06080(int number2666)
	{
		Application.LoadLevel(number2666);
	}

	public static void Method06073(string text1622)
	{
		Application.LoadLevel(text1622);
	}

	public static AsyncOperation Method06078(int number2667, Enum084 enum084_3 = Enum084.Single)
	{
		if (enum084_3 == Enum084.Single)
		{
			return Application.LoadLevelAsync(number2667);
		}
		return Application.LoadLevelAdditiveAsync(number2667);
	}
}
