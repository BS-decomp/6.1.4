using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

public static class Class011
{
	private enum Enum003
	{
		NONE = 0,
		CURLY_OPEN = 1,
		CURLY_CLOSE = 2,
		SQUARED_OPEN = 3,
		SQUARED_CLOSE = 4,
		COLON = 5,
		COMMA = 6,
		STRING = 7,
		NUMBER = 8,
		TRUE = 9,
		FALSE = 10,
		NULL = 11
	}

	private const int number40 = 2000;

	private static int number41 = -1;

	private static string text20;

	public static object Method00016(string text450)
	{
		text20 = text450;
		if (text450 != null)
		{
			char[] arrayOfChar12 = text450.ToCharArray();
			int number3345 = 0;
			bool flag1474 = true;
			object result = Method00558(arrayOfChar12, ref number3345, ref flag1474);
			if (flag1474)
			{
				number41 = -1;
			}
			else
			{
				number41 = number3345;
			}
			return result;
		}
		return null;
	}

	public static string Method00028(object value115)
	{
		StringBuilder stringBuilder = new StringBuilder(2000);
		return (!Method00567(value115, stringBuilder)) ? null : stringBuilder.ToString();
	}

	public static bool Method00553()
	{
		return number41 == -1;
	}

	public static int Method00554()
	{
		return number41;
	}

	public static string Method00555()
	{
		if (number41 == -1)
		{
			return string.Empty;
		}
		int num = number41 - 5;
		int num2 = number41 + 15;
		if (num < 0)
		{
			num = 0;
		}
		if (num2 >= text20.Length)
		{
			num2 = text20.Length - 1;
		}
		return text20.Substring(num, num2 - num + 1);
	}

	private static Dictionary<string, object> Method00556(char[] arrayOfChar3, ref int number1115)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		Method00564(arrayOfChar3, ref number1115);
		while (true)
		{
			switch (Method00563(arrayOfChar3, number1115))
			{
			case Enum003.NONE:
				return null;
			case Enum003.COMMA:
				Method00564(arrayOfChar3, ref number1115);
				continue;
			case Enum003.CURLY_CLOSE:
				Method00564(arrayOfChar3, ref number1115);
				return dictionary;
			}
			string text = Method00559(arrayOfChar3, ref number1115);
			if (text == null)
			{
				return null;
			}
			Enum003 enum003_1 = Method00564(arrayOfChar3, ref number1115);
			if (enum003_1 != Enum003.COLON)
			{
				return null;
			}
			bool flag1475 = true;
			object value = Method00558(arrayOfChar3, ref number1115, ref flag1475);
			if (!flag1475)
			{
				return null;
			}
			dictionary[text] = value;
		}
	}

	private static List<object> Method00557(char[] arrayOfChar4, ref int number1116)
	{
		List<object> list = new List<object>();
		Method00564(arrayOfChar4, ref number1116);
		while (true)
		{
			switch (Method00563(arrayOfChar4, number1116))
			{
			case Enum003.NONE:
				return null;
			case Enum003.COMMA:
				Method00564(arrayOfChar4, ref number1116);
				continue;
			case Enum003.SQUARED_CLOSE:
				Method00564(arrayOfChar4, ref number1116);
				return list;
			}
			bool flag1476 = true;
			object item = Method00558(arrayOfChar4, ref number1116, ref flag1476);
			if (!flag1476)
			{
				return null;
			}
			list.Add(item);
		}
	}

	private static object Method00558(char[] arrayOfChar5, ref int number1117, ref bool flag669)
	{
		switch (Method00563(arrayOfChar5, number1117))
		{
		case Enum003.STRING:
			return Method00559(arrayOfChar5, ref number1117);
		case Enum003.NUMBER:
			return Method00560(arrayOfChar5, ref number1117);
		case Enum003.CURLY_OPEN:
			return Method00556(arrayOfChar5, ref number1117);
		case Enum003.SQUARED_OPEN:
			return Method00557(arrayOfChar5, ref number1117);
		case Enum003.TRUE:
			Method00564(arrayOfChar5, ref number1117);
			return true;
		case Enum003.FALSE:
			Method00564(arrayOfChar5, ref number1117);
			return false;
		case Enum003.NULL:
			Method00564(arrayOfChar5, ref number1117);
			return null;
		default:
			flag669 = false;
			return null;
		}
	}

	private static string Method00559(char[] arrayOfChar6, ref int number1118)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Method00562(arrayOfChar6, ref number1118);
		char c = arrayOfChar6[number1118++];
		bool flag = false;
		while (!flag && number1118 != arrayOfChar6.Length)
		{
			c = arrayOfChar6[number1118++];
			switch (c)
			{
			case '"':
				flag = true;
				break;
			case '\\':
				if (number1118 != arrayOfChar6.Length)
				{
					switch (arrayOfChar6[number1118++])
					{
					case '"':
						stringBuilder.Append('"');
						continue;
					case '\\':
						stringBuilder.Append('\\');
						continue;
					case '/':
						stringBuilder.Append('/');
						continue;
					case 'b':
						stringBuilder.Append('\b');
						continue;
					case 'f':
						stringBuilder.Append('\f');
						continue;
					case 'n':
						stringBuilder.Append('\n');
						continue;
					case 'r':
						stringBuilder.Append('\r');
						continue;
					case 't':
						stringBuilder.Append('\t');
						continue;
					case 'u':
						break;
					default:
						continue;
					}
					int num = arrayOfChar6.Length - number1118;
					if (num >= 4)
					{
						char[] array = new char[4];
						Array.Copy(arrayOfChar6, number1118, array, 0, 4);
						stringBuilder.AppendFormat(string.Format("&#x{0};", array));
						number1118 += 4;
						continue;
					}
				}
				break;
			default:
				stringBuilder.Append(c);
				continue;
			}
			break;
		}
		if (!flag)
		{
			return null;
		}
		return stringBuilder.ToString();
	}

	private static object Method00560(char[] arrayOfChar7, ref int number1119)
	{
		Method00562(arrayOfChar7, ref number1119);
		int num = Method00561(arrayOfChar7, number1119);
		int num2 = num - number1119 + 1;
		char[] array = new char[num2];
		Array.Copy(arrayOfChar7, number1119, array, 0, num2);
		number1119 = num + 1;
		string text = new string(array);
		if (text.IndexOf('.') == -1)
		{
			return long.Parse(text);
		}
		return double.Parse(text);
	}

	private static int Method00561(char[] arrayOfChar8, int number1120)
	{
		int i;
		for (i = number1120; i < arrayOfChar8.Length && "0123456789+-.eE".IndexOf(arrayOfChar8[i]) != -1; i++)
		{
		}
		return i - 1;
	}

	private static void Method00562(char[] arrayOfChar9, ref int number1121)
	{
		while (number1121 < arrayOfChar9.Length && " \t\n\r".IndexOf(arrayOfChar9[number1121]) != -1)
		{
			number1121++;
		}
	}

	private static Enum003 Method00563(char[] arrayOfChar10, int number1122)
	{
		int JJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ2 = number1122;
		return Method00564(arrayOfChar10, ref JJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ2);
	}

	private static Enum003 Method00564(char[] arrayOfChar11, ref int number1123)
	{
		Method00562(arrayOfChar11, ref number1123);
		if (number1123 == arrayOfChar11.Length)
		{
			return Enum003.NONE;
		}
		char c = arrayOfChar11[number1123];
		number1123++;
		switch (c)
		{
		case '{':
			return Enum003.CURLY_OPEN;
		case '}':
			return Enum003.CURLY_CLOSE;
		case '[':
			return Enum003.SQUARED_OPEN;
		case ']':
			return Enum003.SQUARED_CLOSE;
		case ',':
			return Enum003.COMMA;
		case '"':
			return Enum003.STRING;
		case '-':
		case '0':
		case '1':
		case '2':
		case '3':
		case '4':
		case '5':
		case '6':
		case '7':
		case '8':
		case '9':
			return Enum003.NUMBER;
		case ':':
			return Enum003.COLON;
		default:
		{
			number1123--;
			int num = arrayOfChar11.Length - number1123;
			if (num >= 5 && arrayOfChar11[number1123] == 'f' && arrayOfChar11[number1123 + 1] == 'a' && arrayOfChar11[number1123 + 2] == 'l' && arrayOfChar11[number1123 + 3] == 's' && arrayOfChar11[number1123 + 4] == 'e')
			{
				number1123 += 5;
				return Enum003.FALSE;
			}
			if (num >= 4)
			{
				if (arrayOfChar11[number1123] == 't' && arrayOfChar11[number1123 + 1] == 'r' && arrayOfChar11[number1123 + 2] == 'u' && arrayOfChar11[number1123 + 3] == 'e')
				{
					number1123 += 4;
					return Enum003.TRUE;
				}
				if (arrayOfChar11[number1123] == 'n' && arrayOfChar11[number1123 + 1] == 'u' && arrayOfChar11[number1123 + 2] == 'l' && arrayOfChar11[number1123 + 3] == 'l')
				{
					number1123 += 4;
					return Enum003.NULL;
				}
			}
			return Enum003.NONE;
		}
		}
	}

	private static bool Method00565(IDictionary iDictionary5, StringBuilder stringBuilder9)
	{
		bool flag = true;
		stringBuilder9.Append('{');
		foreach (object key in iDictionary5.Keys)
		{
			if (!flag)
			{
				stringBuilder9.Append(',');
			}
			Method00568(key.ToString(), stringBuilder9);
			stringBuilder9.Append(':');
			if (!Method00567(iDictionary5[key], stringBuilder9))
			{
				return false;
			}
			flag = false;
		}
		stringBuilder9.Append('}');
		return true;
	}

	private static bool Method00566(IList iList7, StringBuilder stringBuilder10)
	{
		stringBuilder10.Append('[');
		bool flag = true;
		foreach (object item in iList7)
		{
			if (!flag)
			{
				stringBuilder10.Append(',');
			}
			if (!Method00567(item, stringBuilder10))
			{
				return false;
			}
			flag = false;
		}
		stringBuilder10.Append(']');
		return true;
	}

	private static bool Method00567(object value116, StringBuilder stringBuilder11)
	{
		if (value116 == null)
		{
			stringBuilder11.Append("null");
		}
		else if (value116.GetType().IsArray)
		{
			Method00566((IList)value116, stringBuilder11);
		}
		else if (value116 is string)
		{
			Method00568((string)value116, stringBuilder11);
		}
		else if (value116 is char)
		{
			Method00568(Convert.ToString((char)value116), stringBuilder11);
		}
		else if (value116 is IDictionary)
		{
			Method00565((IDictionary)value116, stringBuilder11);
		}
		else if (value116 is IList)
		{
			Method00566((IList)value116, stringBuilder11);
		}
		else if (value116 is bool)
		{
			stringBuilder11.Append((!(bool)value116) ? "false" : "true");
		}
		else
		{
			if (!value116.GetType().IsPrimitive)
			{
				return false;
			}
			Method00569(Convert.ToDouble(value116), stringBuilder11);
		}
		return true;
	}

	private static void Method00568(string text451, StringBuilder stringBuilder12)
	{
		stringBuilder12.Append('"');
		char[] array = text451.ToCharArray();
		char[] array2 = array;
		foreach (char c in array2)
		{
			switch (c)
			{
			case '"':
				stringBuilder12.Append("\\\"");
				continue;
			case '\\':
				stringBuilder12.Append("\\\\");
				continue;
			case '\b':
				stringBuilder12.Append("\\b");
				continue;
			case '\f':
				stringBuilder12.Append("\\f");
				continue;
			case '\n':
				stringBuilder12.Append("\\n");
				continue;
			case '\r':
				stringBuilder12.Append("\\r");
				continue;
			case '\t':
				stringBuilder12.Append("\\t");
				continue;
			}
			int num = Convert.ToInt32(c);
			if (num >= 32 && num <= 126)
			{
				stringBuilder12.Append(c);
			}
			else
			{
				stringBuilder12.Append("\\u" + Convert.ToString(num, 16).PadLeft(4, '0'));
			}
		}
		stringBuilder12.Append('"');
	}

	private static void Method00569(double doubleValue15, StringBuilder stringBuilder13)
	{
		stringBuilder13.Append(doubleValue15.ToString());
	}
}
