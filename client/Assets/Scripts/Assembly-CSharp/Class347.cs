using System;
using System.Collections.Generic;
using System.Text;

public class Class347
{
	private static Delegate029 delegate029_13 = Method06699;

	private static Delegate029 delegate029_14 = Method00214;

	public static string Method06697(Class031 class031_1)
	{
		object[] array = class031_1.Method01047(new object[1]);
		return array[0].ToString();
	}

	public static string Method00214(Class031 class031_2, Class105 class105_15)
	{
		class031_2.Method01056(class105_15);
		object[] array = class031_2.Method01047();
		return array[0].ToString();
	}

	public static string Method01985(Class031 class031_3)
	{
		object[] array = class031_3.Method01045(new object[0]);
		return array[0].ToString();
	}

	public static void Method06497(IntPtr intPtr1160)
	{
		Class383.Method07552(intPtr1160);
		Class383.Method07558(intPtr1160, "compile");
		Class383.Method07566(intPtr1160, delegate029_13);
		Class383.Method07599(intPtr1160, -3);
		Class383.Method07558(intPtr1160, "execute");
		Class383.Method07566(intPtr1160, delegate029_14);
		Class383.Method07599(intPtr1160, -3);
		if (Class383.Method07564(intPtr1160, "template") != 0)
		{
			throw new Exception("call xlua_setglobal fail!");
		}
	}

	public static string Method06698(List<Class191> listOfClass191_1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("local __text_gen = {}\r\n");
		foreach (Class191 item in listOfClass191_1)
		{
			switch (item.Method03980())
			{
			case Enum047.Text:
				stringBuilder.Append("table.insert(__text_gen, \"" + item.Method03982() + "\")\r\n");
				break;
			case Enum047.Eval:
				stringBuilder.Append("table.insert(__text_gen, tostring(" + item.Method03982() + "))\r\n");
				break;
			case Enum047.Code:
				stringBuilder.Append(item.Method03982() + "\r\n");
				break;
			}
		}
		stringBuilder.Append("return table.concat(__text_gen)\r\n");
		return stringBuilder.ToString();
	}

	[Attribute002(typeof(Delegate029))]
	public static int Method00214(IntPtr intPtr1161)
	{
		if (!Class383.Method07603(intPtr1161, 1))
		{
			return Class383.Method07549(intPtr1161, "invalid compiled template, function needed!\r\n");
		}
		if (Class383.Method07596(intPtr1161, 2))
		{
			Class383.Method07627(intPtr1161, 1);
		}
		Class383.Method07613(intPtr1161, 0, 1, 0);
		return 1;
	}

	public static Class031 Method06699(Class320 class320_37, string text1731)
	{
		return class320_37.Method06089(Method06698(Class118.Method00729(text1731)), "luatemplate");
	}

	public static Class031 Method06700(Class320 class320_38, string text1732)
	{
		return class320_38.Method06089(Method06698(Class118.Method00737(text1732)), "none");
	}

	public static void Method06701(IntPtr intPtr1162)
	{
		Class383.Method07552(intPtr1162);
		Class383.Method07558(intPtr1162, " - ");
		Class383.Method07604(intPtr1162, delegate029_13);
		Class383.Method07599(intPtr1162, -90);
		Class383.Method07558(intPtr1162, "setLoggingEnabled");
		Class383.Method07604(intPtr1162, delegate029_14);
		Class383.Method07599(intPtr1162, -41);
		if (Class383.Method07564(intPtr1162, "RuI4MKQHg5sqIQ==") != 0)
		{
			throw new Exception("isPaused");
		}
	}

	public static string Method00214(Class031 class031_4)
	{
		object[] array = class031_4.Method01047();
		return array[0].ToString();
	}

	public static Class031 Method06702(Class320 class320_39, string text1733)
	{
		return class320_39.Method06089(Method06698(Class118.Method00729(text1733)), "OnSettings");
	}

	[Attribute002(typeof(Delegate029))]
	public static int Method06699(IntPtr intPtr1163)
	{
		string text2057 = Class383.Method07607(intPtr1163, 1);
		string text2058;
		try
		{
			text2058 = Method06698(Class118.Method00729(text2057));
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1163, string.Format("template compile error:{0}\r\n", ex.Message));
		}
		if (Class383.Method07540(intPtr1163, text2058, "luatemplate") != 0)
		{
			return Class383.Method07559(intPtr1163);
		}
		return 1;
	}

	public static int Method06609(IntPtr intPtr1164)
	{
		if (!Class383.Method07603(intPtr1164, 0))
		{
			return Class383.Method07549(intPtr1164, "fOgSNrgQj4EmP50xLJJR8Q==");
		}
		if (Class383.Method07596(intPtr1164, 6))
		{
			Class383.Method07627(intPtr1164, 0);
		}
		Class383.Method07613(intPtr1164, 0, 1, 0);
		return 1;
	}
}
