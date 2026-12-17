using System;
using System.Linq;
using System.Text;
using UnityEngine;

public static class Class038
{
	private static byte[] arrayOfbyteValue2;

	private static byte[] arrayOfbyteValue3;

	private static int number116;

	private static int number117;

	static Class038()
	{
		arrayOfbyteValue2 = new byte[9] { 97, 50, 51, 106, 54, 103, 57, 52, 104 };
		number116 = 0;
		number117 = 0;
		string text = SystemInfo.deviceUniqueIdentifier;
		if (string.IsNullOrEmpty(text))
		{
			text = "3h56gk58n3g5f0d2";
		}
		else
		{
			if (text.Length < 16)
			{
				text += "3h56gk58n3g5f0d2";
			}
			text = text.Remove(16);
		}
		arrayOfbyteValue2 = Encoding.UTF8.GetBytes(text);
		Method01291();
	}

	public static bool Method01282(string text586)
	{
		return PlayerPrefs.HasKey(Convert.ToBase64String(Method01292(Encoding.UTF8.GetBytes(text586))));
	}

	public static void Method01283(string text587)
	{
		PlayerPrefs.DeleteKey(Convert.ToBase64String(Method01292(Encoding.UTF8.GetBytes(text587))));
	}

	public static void Method01284(string text588, int number1304)
	{
		text588 = Convert.ToBase64String(Method01292(Encoding.UTF8.GetBytes(text588)));
		string value = Convert.ToBase64String(Method01292(Encoding.UTF8.GetBytes(text588 + "|" + number1304)));
		PlayerPrefs.SetString(text588, value);
	}

	public static int Method01285(string text589)
	{
		return Method01285(text589, 0);
	}

	public static int Method01285(string text590, int number1305)
	{
		try
		{
			text590 = Convert.ToBase64String(Method01292(Encoding.UTF8.GetBytes(text590)));
			string text = PlayerPrefs.GetString(text590, number1305.ToString());
			if (text == number1305.ToString())
			{
				return number1305;
			}
			text = Encoding.UTF8.GetString(Method01292(Convert.FromBase64String(text)));
			return int.Parse(text.Split("|"[0])[1]);
		}
		catch
		{
			return number1305;
		}
	}

	public static void Method01286(string text591, float number1306)
	{
		text591 = Convert.ToBase64String(Method01292(Encoding.UTF8.GetBytes(text591)));
		string value = Convert.ToBase64String(Method01292(Encoding.UTF8.GetBytes(text591 + "|" + number1306)));
		PlayerPrefs.SetString(text591, value);
	}

	public static float Method01287(string text592)
	{
		return Method01287(text592, 0f);
	}

	public static float Method01287(string text593, float number1307)
	{
		try
		{
			text593 = Convert.ToBase64String(Method01292(Encoding.UTF8.GetBytes(text593)));
			string text = PlayerPrefs.GetString(text593, number1307.ToString());
			if (text == number1307.ToString())
			{
				return number1307;
			}
			text = Encoding.UTF8.GetString(Method01292(Convert.FromBase64String(text)));
			return float.Parse(text.Split("|"[0])[1]);
		}
		catch
		{
			return number1307;
		}
	}

	public static void Method01288(string text594, bool flag756)
	{
		int num = UnityEngine.Random.Range(0, 1000);
		if (flag756 && num % 2 == 0)
		{
			num++;
		}
		else if (!flag756 && num % 2 == 1)
		{
			num++;
		}
		Method01284(text594, num);
	}

	public static bool Method01289(string text595)
	{
		return Method01289(text595, false);
	}

	public static bool Method01289(string text596, bool flag757)
	{
		int num = Method01285(text596, flag757 ? 1 : 0);
		return num % 2 == 1;
	}

	public static void Method01290(string text597, string text598)
	{
		text597 = Convert.ToBase64String(Method01292(Encoding.UTF8.GetBytes(text597)));
		string value = Convert.ToBase64String(Method01292(Encoding.UTF8.GetBytes(text597 + "|" + text598)));
		PlayerPrefs.SetString(text597, value);
	}

	public static string Method00133(string text599)
	{
		return Method00133(text599, string.Empty);
	}

	public static string Method00133(string text600, string text601)
	{
		try
		{
			text600 = Convert.ToBase64String(Method01292(Encoding.UTF8.GetBytes(text600)));
			string text = PlayerPrefs.GetString(text600, text601.ToString());
			if (text == text601.ToString())
			{
				return text601;
			}
			text = Encoding.UTF8.GetString(Method01292(Convert.FromBase64String(text)));
			return text.Split("|"[0])[1];
		}
		catch
		{
			return text601;
		}
	}

	private static void Method01291()
	{
		arrayOfbyteValue3 = new byte[256];
		for (int i = 0; i < 256; i++)
		{
			arrayOfbyteValue3[i] = (byte)i;
		}
		int num = 0;
		for (int j = 0; j < 256; j++)
		{
			num = (num + arrayOfbyteValue3[j] + arrayOfbyteValue2[j % arrayOfbyteValue2.Length]) % 256;
			Method01293(arrayOfbyteValue3, j, num);
		}
	}

	public static byte[] Method01292(byte[] arrayOfbyteValue44)
	{
		number116 = 0;
		number117 = 0;
		Method01291();
		arrayOfbyteValue44 = arrayOfbyteValue44.Take(arrayOfbyteValue44.Length).ToArray();
		byte[] array = new byte[arrayOfbyteValue44.Length];
		for (int i = 0; i < arrayOfbyteValue44.Length; i++)
		{
			array[i] = (byte)(arrayOfbyteValue44[i] ^ Method01294());
		}
		return array;
	}

	private static void Method01293(byte[] arrayOfbyteValue45, int number1309, int number1308)
	{
		byte b = arrayOfbyteValue45[number1309];
		arrayOfbyteValue45[number1309] = arrayOfbyteValue45[number1308];
		arrayOfbyteValue45[number1308] = b;
	}

	private static byte Method01294()
	{
		number116 = (number116 + 1) % 256;
		number117 = (number117 + arrayOfbyteValue3[number116]) % 256;
		Method01293(arrayOfbyteValue3, number116, number117);
		return arrayOfbyteValue3[(arrayOfbyteValue3[number116] + arrayOfbyteValue3[number117]) % 256];
	}
}
