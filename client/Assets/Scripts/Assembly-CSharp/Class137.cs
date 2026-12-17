public static class Class137
{
	private static string[] arrayOfText5;

	private static string[] arrayOfText6;

	private static Class273 class273_1 = new Class273(200);

	public static string Method01655(params string[] arrayOfText54)
	{
		class273_1.Method00040();
		for (int i = 0; i < arrayOfText54.Length; i++)
		{
			class273_1.Method04608(arrayOfText54[i]);
		}
		return class273_1.ToString();
	}

	public static string Method00607(uint uintValue19)
	{
		return Method00607((int)uintValue19);
	}

	public static string Method00607(int number1665)
	{
		if (number1665 < 0)
		{
			return number1665.ToString();
		}
		if (arrayOfText5 == null)
		{
			arrayOfText5 = new string[1010];
			for (int i = 0; i < 1010; i++)
			{
				arrayOfText5[i] = i.ToString();
			}
		}
		if (arrayOfText5.Length - 1 >= number1665)
		{
			return arrayOfText5[number1665];
		}
		return number1665.ToString();
	}

	public static string Method01797(float number1666)
	{
		return Method01797((int)number1666);
	}

	public static string Method01797(int number1667)
	{
		if (number1667 < 0)
		{
			number1667 *= -1;
		}
		if (arrayOfText6 == null)
		{
			arrayOfText6 = new string[1000];
			int num = 0;
			int num2 = 0;
			arrayOfText6[0] = "0:00";
			for (int i = 1; i < 1000; i++)
			{
				num = i / 60;
				num2 = i - num * 60;
				arrayOfText6[i] = string.Format("{0:0}:{1:00}", num, num2);
			}
		}
		if (arrayOfText6 != null && arrayOfText6.Length - 1 >= number1667)
		{
			return arrayOfText6[number1667];
		}
		int num3 = number1667 / 60;
		int num4 = number1667 - num3 * 60;
		return string.Format("{0:0}:{1:00}", num3, num4);
	}
}
