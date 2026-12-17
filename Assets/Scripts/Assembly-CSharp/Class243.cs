using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public static class Class243
{
	public static string text187 = string.Empty;

	public static GameObject Method00992(GameObject gameObject316, GameObject gameObject317, [Optional] Vector3 vector3_345, [Optional] Quaternion rotation47)
	{
		return Method00992(gameObject316, gameObject317.transform, vector3_345, rotation47);
	}

	public static GameObject Method00992(GameObject gameObject318, Transform transform219, [Optional] Vector3 vector3_346, [Optional] Quaternion rotation48)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(gameObject318, Vector3.zero, Quaternion.identity) as GameObject;
		gameObject.transform.SetParent(transform219);
		gameObject.transform.localPosition = vector3_346;
		gameObject.transform.localRotation = rotation48;
		gameObject.transform.localScale = Vector3.one;
		gameObject.name = gameObject.name.Replace("(Clone)", string.Empty);
		return gameObject;
	}

	public static Vector3 Method04907(Vector3 vector3_347, Vector3 vector3_348)
	{
		Vector3 result = vector3_347 - vector3_348;
		result.x = Mathf.Clamp(result.x, -1f, 1f);
		result.y = Mathf.Clamp(result.y, -1f, 1f);
		result.z = Mathf.Clamp(result.z, -1f, 1f);
		return result;
	}

	public static Color Method03604(int number2206)
	{
		switch (number2206)
		{
		case 0:
			return Color.white;
		case 1:
			return Color.red;
		case 2:
			return Color.yellow;
		case 3:
			return Color.green;
		case 4:
			return Color.cyan;
		case 5:
			return Color.blue;
		case 6:
			return Color.magenta;
		case 7:
			return Color.gray;
		case 8:
			return Color.black;
		case 9:
			return Color.clear;
		default:
			return Color.white;
		}
	}

	public static string Method04908(Color32 color86)
	{
		return "[" + color86.r.ToString("X2") + color86.g.ToString("X2") + color86.b.ToString("X2") + "]";
	}

	public static string Method04908(Color32 color87, string text1301)
	{
		return "[" + color87.r.ToString("X2") + color87.g.ToString("X2") + color87.b.ToString("X2") + "]" + text1301 + "[-]";
	}

	public static List<Vector3> Method04909(int number2207)
	{
		List<Vector3> list = new List<Vector3>();
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < number2207; i++)
		{
			int num = UnityEngine.Random.Range(1, 5);
			int num2 = UnityEngine.Random.Range(1, 5);
			int num3 = UnityEngine.Random.Range(1, 20);
			if (num >= 4)
			{
				zero.x++;
			}
			if (num <= 3)
			{
				zero.x--;
			}
			if (num2 >= 4)
			{
				zero.z++;
			}
			if (num2 <= 3)
			{
				zero.z--;
			}
			if (num3 == 1)
			{
				zero.y++;
			}
			if (num3 == 19)
			{
				zero.y--;
			}
			if (num3 >= 6)
			{
				list.Add(zero);
			}
		}
		return list;
	}

	public static string Method04910(int number2208)
	{
		string empty = string.Empty;
		string[] array = new string[6] { "a", "e", "i", "o", "u", "y" };
		string[] array2 = new string[20]
		{
			"b", "c", "d", "f", "g", "h", "j", "k", "l", "m",
			"n", "p", "q", "r", "s", "t", "v", "w", "x", "z"
		};
		bool flag = false;
		if (UnityEngine.Random.value > 0.5f)
		{
			empty = array2[UnityEngine.Random.Range(0, array2.Length)];
		}
		else
		{
			empty = array[UnityEngine.Random.Range(0, array.Length)];
			flag = true;
		}
		empty = empty.ToUpper();
		for (int i = 0; i < number2208 - 1; i++)
		{
			if (flag)
			{
				if (UnityEngine.Random.value < 0.2f)
				{
					empty += array[UnityEngine.Random.Range(0, array.Length)];
					continue;
				}
				empty += array2[UnityEngine.Random.Range(0, array2.Length)];
				flag = false;
			}
			else if (UnityEngine.Random.value < 0.2f)
			{
				empty += array2[UnityEngine.Random.Range(0, array2.Length)];
			}
			else
			{
				empty += array[UnityEngine.Random.Range(0, array.Length)];
				flag = true;
			}
		}
		return empty;
	}

	public static string Method04911(string text1302)
	{
		return Method00370(new UTF8Encoding().GetBytes(text1302));
	}

	public static string Method00370(byte[] arrayOfbyteValue73)
	{
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		byte[] array = mD5CryptoServiceProvider.ComputeHash(arrayOfbyteValue73);
		string text = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			text += Convert.ToString(array[i], 16).PadLeft(2, '0');
		}
		return text.PadLeft(32, '0');
	}

	public static string Method04912(string text1303)
	{
		using (MD5 mD = MD5.Create())
		{
			using (FileStream inputStream = File.OpenRead(text1303))
			{
				byte[] array = mD.ComputeHash(inputStream);
				string text = string.Empty;
				for (int i = 0; i < array.Length; i++)
				{
					text += Convert.ToString(array[i], 16).PadLeft(2, '0');
				}
				return text.PadLeft(32, '0');
			}
		}
	}

	public static bool Method04913(string text1304)
	{
		if (text1304 == null)
		{
			return true;
		}
		if (text1304.Length == 0)
		{
			return true;
		}
		for (int i = 0; i < text1304.Length; i++)
		{
			if (text1304[i].ToString() == " ")
			{
				return true;
			}
		}
		return false;
	}

	public static string Method04914(string text1305)
	{
		return Method04915(text1305, CryptoString.Method00074(GameSettings.instance.Keys[0]), false);
	}

	public static string Method04915(string text1306, bool flag1093)
	{
		return Method04915(text1306, CryptoString.Method00074(GameSettings.instance.Keys[0]), flag1093);
	}

	public static string Method04915(string text1308, string text1307, bool flag1094)
	{
		if (flag1094)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(text1308);
			byte[] bytes2 = Encoding.UTF8.GetBytes(text1307);
			return Convert.ToBase64String(Method00090(bytes, bytes2));
		}
		byte[] arrayOfbyteValue175 = Convert.FromBase64String(text1308);
		byte[] bytes3 = Encoding.UTF8.GetBytes(text1307);
		return Encoding.UTF8.GetString(Method00090(arrayOfbyteValue175, bytes3));
	}

	public static byte[] Method04915(byte[] arrayOfbyteValue74)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(CryptoString.Method00074(GameSettings.instance.Keys[0]));
		return Method00090(arrayOfbyteValue74, bytes);
	}

	public static byte[] Method04915(byte[] arrayOfbyteValue76, byte[] arrayOfbyteValue75)
	{
		return Method00090(arrayOfbyteValue76, arrayOfbyteValue75);
	}

	private static byte[] Method00090(byte[] arrayOfbyteValue78, byte[] arrayOfbyteValue77)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		byte b = 0;
		byte[] array = new byte[256];
		for (int i = 0; i < 256; i++)
		{
			array[i] = (byte)i;
		}
		for (int j = 0; j < 256; j++)
		{
			num3 = (num3 + array[j] + arrayOfbyteValue77[j % arrayOfbyteValue77.Length]) % 256;
			b = array[j];
			array[j] = array[num3];
			array[num3] = b;
		}
		byte[] array2 = new byte[arrayOfbyteValue78.Length];
		for (int k = 0; k < arrayOfbyteValue78.Length; k++)
		{
			num = (num + 1) % 256;
			num2 = (num2 + array[num]) % 256;
			b = array[num];
			array[num] = array[num2];
			array[num2] = b;
			array2[k] = (byte)(arrayOfbyteValue78[k] ^ array[(array[num] + array[num2]) % 256]);
		}
		return array2;
	}

	public static bool Method04916(string text1309, string text1310)
	{
		string[] array = text1309.Split("."[0]);
		string[] array2 = text1310.Split("."[0]);
		for (int i = 0; i < array.Length; i++)
		{
			if (Method04917(array[i]) != Method04917(array2[i]))
			{
				return (Method04917(array[i]) < Method04917(array2[i])) ? true : false;
			}
		}
		return false;
	}

	public static int Method04917(string text1311)
	{
		string text = string.Empty;
		for (int i = 0; i < text1311.Length; i++)
		{
			if (char.IsDigit(text1311[i]))
			{
				text += text1311[i];
			}
		}
		return int.Parse(text);
	}

	public static string Method04918(string text1312)
	{
		int num = text1312.IndexOf("<");
		if (num == -1)
		{
			return text1312;
		}
		int num2 = text1312.IndexOf(">");
		if (num2 == -1)
		{
			return text1312;
		}
		return Method04918(text1312.Remove(num, num2 - num + 1));
	}
}
