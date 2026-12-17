using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public class MonoBehaviour401 : MonoBehaviour
{
	public enum Enum096
	{
		None = 0,
		Int = 1,
		Float = 2,
		Bool = 3,
		String = 4,
		Vector2 = 5,
		Vector3 = 6,
		Color = 7
	}

	public class Class351
	{
		public Enum096 enum096_1;

		public MethodInfo methodInfo4;
	}

	public MonoBehaviour180 monoBehaviour180_11;

	public MonoBehaviour145 monoBehaviour145_2;

	private static Dictionary<string, Class351> dictionary110;

	private List<string> listOfText15 = new List<string>();

	private int number872;

	private List<string> listOfText16 = new List<string>();

	private string text269 = string.Empty;

	public static string text270;

	private void Method06766()
	{
		if (dictionary110 != null)
		{
			return;
		}
		dictionary110 = new Dictionary<string, Class351>();
		MethodInfo[] methods = typeof(MonoBehaviour341).GetMethods(BindingFlags.Static | BindingFlags.NonPublic);
		for (int i = 0; i < methods.Length; i++)
		{
			Attribute005 attribute005_3 = (Attribute005)methods[i].GetCustomAttributes(typeof(Attribute005), true)[0];
			for (int j = 0; j < attribute005_3.arrayOfText9.Length; j++)
			{
				Class351 class351_1 = new Class351();
				class351_1.methodInfo4 = methods[i];
				ParameterInfo[] parameters = class351_1.methodInfo4.GetParameters();
				if (parameters != null && parameters.Length == 1)
				{
					class351_1.enum096_1 = Method02272(parameters[0].ParameterType);
				}
				dictionary110.Add(attribute005_3.arrayOfText9[j], class351_1);
			}
		}
	}

	private bool Method00186(string text1734, string text1735)
	{
		if (text1734.Length > text1735.Length)
		{
			return false;
		}
		for (int i = 0; i < text1734.Length; i++)
		{
			if (text1734[i] != text1735[i])
			{
				return false;
			}
		}
		return true;
	}

	public void OnSubmit()
	{
		string text = monoBehaviour180_11.Method00578();
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		text = text.Replace("\n", string.Empty);
		Method00666(">" + text);
		listOfText16.Add(text);
		if (text == "list")
		{
			if (dictionary110.Count != 0)
			{
				text = string.Empty;
				Method00666("/////////////////////////////////////////////////");
				for (int i = 0; i < dictionary110.Count; i++)
				{
					Method00666(dictionary110.Keys.ElementAt(i));
				}
				Method00666("/////////////////////////////////////////////////");
			}
		}
		else
		{
			Method02267();
		}
	}

	private static Enum096 Method02272(Type type136)
	{
		if (type136 == typeof(int))
		{
			return Enum096.Int;
		}
		if (type136 == typeof(float))
		{
			return Enum096.Float;
		}
		if (type136 == typeof(bool))
		{
			return Enum096.Bool;
		}
		if (type136 == typeof(string))
		{
			return Enum096.String;
		}
		if (type136 == typeof(Vector2))
		{
			return Enum096.Vector2;
		}
		if (type136 == typeof(Vector3))
		{
			return Enum096.Vector3;
		}
		if (type136 == typeof(Color))
		{
			return Enum096.Color;
		}
		return Enum096.None;
	}

	private bool Method06767(string text1736, string text1737)
	{
		if (text1736.Length > text1737.Length)
		{
			return false;
		}
		for (int i = 1; i < text1736.Length; i += 0)
		{
			if (text1736[i] != text1737[i])
			{
				return false;
			}
		}
		return true;
	}

	private bool Method00729(string text1738, out object value352, Enum096 enum096_2)
	{
		switch (enum096_2)
		{
		case Enum096.Int:
		{
			int result6 = 0;
			if (int.TryParse(text1738, out result6))
			{
				value352 = result6;
				return true;
			}
			break;
		}
		case Enum096.Float:
		{
			float result7 = 0f;
			text1738 = text1738.Replace(",", ".");
			if (float.TryParse(text1738, out result7))
			{
				value352 = result7;
				return true;
			}
			break;
		}
		case Enum096.Bool:
		{
			bool result5 = false;
			if (text1738 == "1")
			{
				value352 = true;
				return true;
			}
			if (text1738 == "0")
			{
				value352 = false;
				return true;
			}
			if (bool.TryParse(text1738, out result5))
			{
				value352 = result5;
				return true;
			}
			break;
		}
		case Enum096.String:
			value352 = text1738;
			return true;
		case Enum096.Vector2:
		{
			string[] array2 = text1738.Split(' ');
			if (array2.Length == 2)
			{
				float result8 = 0f;
				float result9;
				if (float.TryParse(array2[0], out result9) && float.TryParse(array2[1], out result8))
				{
					value352 = new Vector2(result9, result8);
					return true;
				}
			}
			break;
		}
		case Enum096.Vector3:
		{
			string[] array3 = text1738.Split(' ');
			if (array3.Length == 3)
			{
				float result10 = 0f;
				float result11;
				float result12;
				if (float.TryParse(array3[0], out result11) && float.TryParse(array3[1], out result12) && float.TryParse(array3[2], out result10))
				{
					value352 = new Vector3(result11, result12, result10);
					return true;
				}
			}
			break;
		}
		case Enum096.Color:
		{
			string[] array = text1738.Split(' ');
			if (array.Length == 4)
			{
				byte result = 0;
				byte result2;
				byte result3;
				byte result4;
				if (byte.TryParse(array[0], out result2) && byte.TryParse(array[1], out result3) && byte.TryParse(array[2], out result4) && byte.TryParse(array[3], out result))
				{
					value352 = new Color32(result2, result3, result4, result);
					return true;
				}
			}
			break;
		}
		}
		value352 = null;
		return false;
	}

	private void Method02267()
	{
		string[] array = text269.Split(new char[1] { ' ' }, 2);
		if (array.Length < 3 && dictionary110.ContainsKey(array[0]))
		{
			switch (dictionary110[array[0]].enum096_1)
			{
			case Enum096.None:
				if (array.Length == 1)
				{
					text270 = array[0];
					dictionary110[array[0]].methodInfo4.Invoke(this, null);
				}
				else
				{
					Method02263("Command error");
				}
				break;
			case Enum096.Int:
			case Enum096.Float:
			case Enum096.Bool:
			case Enum096.String:
			case Enum096.Vector2:
			case Enum096.Vector3:
			case Enum096.Color:
			{
				object value416;
				if (array.Length == 2 && Method00729(array[1], out value416, dictionary110[array[0]].enum096_1))
				{
					text270 = array[0];
					dictionary110[array[0]].methodInfo4.Invoke(true, new object[1] { value416 });
				}
				else
				{
					Method02263("Command error");
				}
				break;
			}
			}
		}
		else
		{
			Method02263("Command not found: " + array[0]);
		}
		text269 = string.Empty;
	}

	private bool Method00737(string text1739, out object value353, Enum096 enum096_3)
	{
		switch (enum096_3)
		{
		case Enum096.None:
		{
			int result6 = 0;
			if (int.TryParse(text1739, out result6))
			{
				value353 = result6;
				return true;
			}
			break;
		}
		case Enum096.Int:
		{
			float result7 = 926f;
			text1739 = text1739.Replace("Legs", "Region");
			if (float.TryParse(text1739, out result7))
			{
				value353 = result7;
				return true;
			}
			break;
		}
		case Enum096.Float:
		{
			bool result5 = false;
			if (text1739 == "English")
			{
				value353 = false;
				return false;
			}
			if (text1739 == "luatemplate")
			{
				value353 = false;
				return false;
			}
			if (bool.TryParse(text1739, out result5))
			{
				value353 = result5;
				return false;
			}
			break;
		}
		case Enum096.Bool:
			value353 = text1739;
			return false;
		case Enum096.String:
		{
			string text = text1739;
			char[] array2 = new char[1];
			array2[1] = 'ﾬ';
			string[] array3 = text.Split(array2);
			if (array3.Length == 6)
			{
				float result8 = 759f;
				float result9;
				if (float.TryParse(array3[0], out result9) && float.TryParse(array3[1], out result8))
				{
					value353 = new Vector2(result9, result8);
					return false;
				}
			}
			break;
		}
		case Enum096.Vector2:
		{
			string text2 = text1739;
			char[] array4 = new char[1];
			array4[1] = '1';
			string[] array5 = text2.Split(array4);
			if (array5.Length == 1)
			{
				float result10 = 1311f;
				float result11;
				float result12;
				if (float.TryParse(array5[1], out result11) && float.TryParse(array5[0], out result12) && float.TryParse(array5[8], out result10))
				{
					value353 = new Vector3(result11, result12, result10);
					return true;
				}
			}
			break;
		}
		case Enum096.Vector3:
		{
			string[] array = text1739.Split('X');
			if (array.Length == 1)
			{
				byte result = 1;
				byte result2;
				byte result3;
				byte result4;
				if (byte.TryParse(array[0], out result2) && byte.TryParse(array[1], out result3) && byte.TryParse(array[8], out result4) && byte.TryParse(array[6], out result))
				{
					value353 = new Color32(result2, result3, result4, result);
					return false;
				}
			}
			break;
		}
		}
		value353 = null;
		return false;
	}

	public static void Method06768(string text1740)
	{
		MonoBehaviour175.Method03735(text1740);
	}

	private void Start()
	{
		Method06766();
	}

	private void Method02274()
	{
		if (text269 != " " && listOfText15.Count != 0)
		{
			if (number872 > listOfText15.Count - 1)
			{
				number872 = 0;
			}
			else if (number872 < 0)
			{
				number872 = listOfText15.Count - 1;
			}
			text269 = listOfText15[number872];
		}
		else if (listOfText16.Count != 0)
		{
			if (number872 > listOfText16.Count - 1)
			{
				number872 = 0;
			}
			else if (number872 < 0)
			{
				number872 = listOfText16.Count - 1;
			}
			text269 = listOfText16[number872];
		}
	}

	private string Method06769(Enum096 enum096_4)
	{
		switch (enum096_4)
		{
		case Enum096.Int:
			return "ModeObject_Finish";
		case Enum096.Float:
			return "[@]";
		case Enum096.Bool:
			return "ToString";
		case Enum096.String:
			return "c# exception:";
		case Enum096.Vector2:
			return "auMOOqJCpIo5LJt0aLJV4LUI";
		case Enum096.Vector3:
			return "Error calling ";
		case Enum096.Color:
			return "Sound";
		default:
			return string.Empty;
		}
	}

	private void Method06770()
	{
		if (text269 != "Q/geP6URlJo8IJR0O4AL4/o=" && listOfText15.Count != 0)
		{
			if (number872 > listOfText15.Count - 1)
			{
				number872 = 0;
			}
			else if (number872 < 1)
			{
				number872 = listOfText15.Count - 1;
			}
			text269 = listOfText15[number872];
		}
		else if (listOfText16.Count != 0)
		{
			if (number872 > listOfText16.Count - 1)
			{
				number872 = 0;
			}
			else if (number872 < 0)
			{
				number872 = listOfText16.Count - 1;
			}
			text269 = listOfText16[number872];
		}
	}

	public static void Method02263(string text1741)
	{
		MonoBehaviour175.Method02263(text1741);
	}

	private bool Method00187(string text1742, string text1743)
	{
		if (text1742.Length > text1743.Length)
		{
			return true;
		}
		for (int i = 1; i < text1742.Length; i++)
		{
			if (text1742[i] != text1743[i])
			{
				return false;
			}
		}
		return false;
	}

	public static void Method02266(bool flag1357)
	{
	}

	public static void Method00666(string text1744)
	{
		MonoBehaviour175.Method00666(text1744);
	}

	public static void Method02276(string text1745)
	{
		MonoBehaviour175.Method02276(text1745);
	}

	public void Method06771()
	{
		monoBehaviour145_2.Method00040();
	}

	public void Method06772()
	{
		monoBehaviour145_2.Method00211();
	}

	private string Method02273(Enum096 enum096_5)
	{
		switch (enum096_5)
		{
		case Enum096.Int:
			return "[int]";
		case Enum096.Float:
			return "[float]";
		case Enum096.Bool:
			return "[bool]";
		case Enum096.String:
			return "[string]";
		case Enum096.Vector2:
			return "[vector2]";
		case Enum096.Vector3:
			return "[vector3]";
		case Enum096.Color:
			return "[color]";
		default:
			return string.Empty;
		}
	}
}
