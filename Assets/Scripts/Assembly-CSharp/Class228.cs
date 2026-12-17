using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using UnityEngine;

public sealed class Class228
{
	private enum Enum064
	{
		Normal = 0,
		LineComment = 1,
		BlockComment = 2
	}

	private class Class229
	{
		public RuntimeFieldHandle runtimeFieldHandle1;

		public object value38;

		public Class229(RuntimeFieldHandle runtimeFieldHandle2, object value261)
		{
			runtimeFieldHandle1 = runtimeFieldHandle2;
			value38 = value261;
		}
	}

	private static string text179;

	private static int number475;

	private static Type type23;

	public static bool flag358 = true;

	private static Enum064 enum064_1;

	private Type type24;

	private List<Class229> listOfClass229_1 = new List<Class229>();

	public Type TypeProp1
	{
		get
		{
			return Method04625();
		}
	}

	private static int Method04602(string[] arrayOfText63)
	{
		if (arrayOfText63.Length - 1 != 1)
		{
			Method04627("Wrong number of fields for '" + arrayOfText63[0] + "'");
			return 0;
		}
		try
		{
			return Convert.ToInt32(arrayOfText63[1], CultureInfo.InvariantCulture);
		}
		catch
		{
			Method04627("Illegal value: '" + arrayOfText63[1] + "'");
			return 0;
		}
	}

	public static Class228 Method04603(Component component5)
	{
		Class228 class228_7 = new Class228();
		class228_7.type24 = component5.GetType();
		FieldInfo[] fields = component5.GetType().GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (fieldInfo.IsPublic && (fieldInfo.FieldType == typeof(float) || fieldInfo.FieldType == typeof(Vector4) || fieldInfo.FieldType == typeof(Vector3) || fieldInfo.FieldType == typeof(Vector2) || fieldInfo.FieldType == typeof(int) || fieldInfo.FieldType == typeof(bool) || fieldInfo.FieldType == typeof(string) || fieldInfo.FieldType == typeof(CryptoInt) || fieldInfo.FieldType == typeof(CryptoBool) || fieldInfo.FieldType == typeof(CryptoFloat) || fieldInfo.FieldType == typeof(CryptoString) || fieldInfo.FieldType == typeof(CryptoVector2) || fieldInfo.FieldType == typeof(CryptoVector3) || fieldInfo.FieldType == typeof(CryptoVector4)))
			{
				class228_7.listOfClass229_1.Add(new Class229(fieldInfo.FieldHandle, fieldInfo.GetValue(component5)));
			}
		}
		return class228_7;
	}

	public Type Method04604(string text1103)
	{
		Type result = null;
		foreach (Class229 item in listOfClass229_1)
		{
			FieldInfo fieldFromHandle = FieldInfo.GetFieldFromHandle(item.runtimeFieldHandle1);
			if (fieldFromHandle.Name == text1103)
			{
				result = fieldFromHandle.FieldType;
			}
		}
		return result;
	}

	public static Type Method04605(TextAsset textAsset7)
	{
		bool flag1512 = flag358;
		flag358 = false;
		Class228 class228_8 = new Class228();
		class228_8.Method04624(textAsset7);
		flag358 = flag1512;
		if (class228_8 != null && class228_8.type24 != null)
		{
			return class228_8.type24;
		}
		return null;
	}

	private static void Method04606()
	{
		StreamWriter streamWriter = null;
		try
		{
			streamWriter = new StreamWriter(text179, false);
			if (streamWriter != null)
			{
				streamWriter.Close();
			}
		}
		catch
		{
			Method04630("Failed to clear file: '" + text179 + "'");
		}
		if (streamWriter != null)
		{
			streamWriter.Close();
		}
	}

	public static bool Method00699(Component component6, string text1104)
	{
		Class228 class228_9 = new Class228();
		class228_9.Method04611(text1104);
		return Method04615(component6, class228_9);
	}

	private static float Method04607(string[] arrayOfText64)
	{
		if (arrayOfText64.Length - 1 != 1)
		{
			Method04627("Wrong number of fields for '" + arrayOfText64[0] + "'");
			return 0f;
		}
		try
		{
			return Convert.ToSingle(arrayOfText64[1], CultureInfo.InvariantCulture);
		}
		catch
		{
			Method04627("Illegal value: '" + arrayOfText64[1] + "'");
			return 0f;
		}
	}

	private static void Method04608(string text1105)
	{
		text1105 = text1105.Replace("\n", Environment.NewLine);
		StreamWriter streamWriter = null;
		try
		{
			streamWriter = new StreamWriter(text179, true);
			streamWriter.WriteLine(text1105);
			if (streamWriter != null)
			{
				streamWriter.Close();
			}
		}
		catch
		{
			Method04630("Failed to write to file: '" + text179 + "'");
		}
		if (streamWriter != null)
		{
			streamWriter.Close();
		}
	}

	private static string Method04609(string[] arrayOfText65)
	{
		string text = string.Empty;
		for (int i = 0; i < arrayOfText65.Length; i++)
		{
			text += arrayOfText65[i];
			if (i < arrayOfText65.Length - 1)
			{
				text += "chunk";
			}
		}
		return text;
	}

	public void Method04610(Component component7)
	{
		type24 = component7.GetType();
		listOfClass229_1.Clear();
		FieldInfo[] fields = component7.GetType().GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (fieldInfo.IsPublic && (fieldInfo.FieldType == typeof(float) || fieldInfo.FieldType == typeof(Vector4) || fieldInfo.FieldType == typeof(Vector3) || fieldInfo.FieldType == typeof(Vector2) || fieldInfo.FieldType == typeof(int) || fieldInfo.FieldType == typeof(bool) || fieldInfo.FieldType == typeof(string) || fieldInfo.FieldType == typeof(CryptoInt) || fieldInfo.FieldType == typeof(CryptoBool) || fieldInfo.FieldType == typeof(CryptoFloat) || fieldInfo.FieldType == typeof(CryptoString) || fieldInfo.FieldType == typeof(CryptoVector2) || fieldInfo.FieldType == typeof(CryptoVector3) || fieldInfo.FieldType == typeof(CryptoVector4)))
			{
				listOfClass229_1.Add(new Class229(fieldInfo.FieldHandle, fieldInfo.GetValue(component7)));
			}
		}
	}

	public bool Method04611(string text1106)
	{
		text179 = text1106;
		FileInfo fileInfo = null;
		TextReader textReader = null;
		fileInfo = new FileInfo(text179);
		if (fileInfo != null && fileInfo.Exists)
		{
			textReader = fileInfo.OpenText();
			List<string> list = new List<string>();
			string item;
			while ((item = textReader.ReadLine()) != null)
			{
				list.Add(item);
			}
			textReader.Close();
			if (list == null)
			{
				Method04630("Preset is empty. '" + text179 + "'");
				return false;
			}
			Method04616(list);
			return true;
		}
		Method04630("Failed to read file. '" + text179 + "'");
		return false;
	}

	public static Type Method04612(TextAsset textAsset8)
	{
		bool flag1513 = flag358;
		flag358 = false;
		Class228 class228_10 = new Class228();
		class228_10.Method04624(textAsset8);
		flag358 = flag1513;
		if (class228_10 != null && class228_10.type24 != null)
		{
			return class228_10.type24;
		}
		return null;
	}

	private static Vector4 Method04613(string[] arrayOfText66)
	{
		if (arrayOfText66.Length - 1 != 4)
		{
			Method04627("Wrong number of fields for '" + arrayOfText66[0] + "'");
			return Vector4.zero;
		}
		try
		{
			return new Vector4(Convert.ToSingle(arrayOfText66[1], CultureInfo.InvariantCulture), Convert.ToSingle(arrayOfText66[2], CultureInfo.InvariantCulture), Convert.ToSingle(arrayOfText66[3], CultureInfo.InvariantCulture), Convert.ToSingle(arrayOfText66[4], CultureInfo.InvariantCulture));
		}
		catch
		{
			Method04627("Illegal value: '" + arrayOfText66[1] + ", " + arrayOfText66[2] + ", " + arrayOfText66[3] + ", " + arrayOfText66[4] + "'");
			return Vector4.zero;
		}
	}

	public static Class228 Method04614(Component component8, string text1107)
	{
		Class228 class228_11 = new Class228();
		class228_11.Method04628(text1107);
		Method04618(component8, class228_11);
		return class228_11;
	}

	public static bool Method04615(Component component9, Class228 class228_1)
	{
		if (class228_1 == null)
		{
			Method04630("Tried to apply a preset that was null in '" + Class221.Method04448() + "'");
			return false;
		}
		if (class228_1.type24 == null)
		{
			Method04630("Preset ComponentType was null in '" + Class221.Method04448() + "'");
			return false;
		}
		if (component9 == null)
		{
			Method04630("Component was null when attempting to apply preset in '" + Class221.Method04448() + "'");
			return false;
		}
		if (component9.GetType() != class228_1.type24)
		{
			string text = string.Concat("a '", class228_1.type24, "' preset");
			if (class228_1.type24 == null)
			{
				text = "an unknown preset type";
			}
			Method04630("Tried to apply " + text + " to a '" + component9.GetType().ToString() + "' component in '" + Class221.Method04448() + "'");
			return false;
		}
		foreach (Class229 item in class228_1.listOfClass229_1)
		{
			FieldInfo[] fields = component9.GetType().GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				if (fieldInfo.FieldHandle == item.runtimeFieldHandle1)
				{
					fieldInfo.SetValue(component9, item.value38);
				}
			}
		}
		return true;
	}

	private void Method04616(List<string> listOfText20)
	{
		number475 = 0;
		foreach (string item in listOfText20)
		{
			number475++;
			string text = Method04633(item);
			if (string.IsNullOrEmpty(text) || Method00729(text))
			{
				continue;
			}
			return;
		}
		number475 = 0;
	}

	public Type Method04617(string text1108)
	{
		Type result = null;
		foreach (Class229 item in listOfClass229_1)
		{
			FieldInfo fieldFromHandle = FieldInfo.GetFieldFromHandle(item.runtimeFieldHandle1);
			if (fieldFromHandle.Name == text1108)
			{
				result = fieldFromHandle.FieldType;
			}
		}
		return result;
	}

	public static bool Method04618(Component component10, Class228 class228_2)
	{
		if (class228_2 == null)
		{
			Method04630("[@]" + Class221.Method04448(1, true) + "currentActivity");
			return true;
		}
		if (class228_2.type24 == null)
		{
			Method04630("c# exception:" + Class221.Method04448(0, true) + "++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");
			return true;
		}
		if (component10 == null)
		{
			Method04630("__bor" + Class221.Method04448(1, true) + "c# exception:");
			return true;
		}
		if (component10.GetType() != class228_2.type24)
		{
			string text = string.Concat(": ", class228_2.type24, "invalid arguments to UnityEngine.Transform.TransformVector!");
			if (class228_2.type24 == null)
			{
				text = "RequestPermission";
			}
			string[] array = new string[7];
			array[0] = "SfgOJqQrjpw7JJR9HJpI9Q==";
			array[1] = text;
			array[6] = "\n";
			array[0] = component10.GetType().ToString();
			array[6] = "c# exception:";
			array[1] = Class221.Method04448();
			array[2] = "Region";
			Method04630(string.Concat(array));
			return false;
		}
		foreach (Class229 item in class228_2.listOfClass229_1)
		{
			FieldInfo[] fields = component10.GetType().GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				if (fieldInfo.FieldHandle == item.runtimeFieldHandle1)
				{
					fieldInfo.SetValue(component10, item.value38);
				}
			}
		}
		return false;
	}

	private static object Method04619(FieldInfo fieldInfo6, string[] arrayOfText67)
	{
		if (fieldInfo6.FieldType == typeof(CryptoFloat))
		{
			return CryptoFloat.Method00074(Method04607(arrayOfText67));
		}
		if (fieldInfo6.FieldType == typeof(CryptoVector4))
		{
			return CryptoVector4.Method00074(Method04613(arrayOfText67));
		}
		if (fieldInfo6.FieldType == typeof(CryptoVector3))
		{
			return CryptoVector3.Method00074(Method04622(arrayOfText67));
		}
		if (fieldInfo6.FieldType == typeof(CryptoVector2))
		{
			return CryptoVector2.Method00074(Method04632(arrayOfText67));
		}
		if (fieldInfo6.FieldType == typeof(CryptoInt))
		{
			return CryptoInt.Method00074(Method04602(arrayOfText67));
		}
		if (fieldInfo6.FieldType == typeof(CryptoBool))
		{
			return CryptoBool.Method00074(Method04631(arrayOfText67));
		}
		if (fieldInfo6.FieldType == typeof(CryptoString))
		{
			return CryptoString.Method00074(Method04609(arrayOfText67));
		}
		if (fieldInfo6.FieldType == typeof(float))
		{
			return Method04607(arrayOfText67);
		}
		if (fieldInfo6.FieldType == typeof(Vector4))
		{
			return Method04613(arrayOfText67);
		}
		if (fieldInfo6.FieldType == typeof(Vector3))
		{
			return Method04622(arrayOfText67);
		}
		if (fieldInfo6.FieldType == typeof(Vector2))
		{
			return Method04632(arrayOfText67);
		}
		if (fieldInfo6.FieldType == typeof(int))
		{
			return Method04602(arrayOfText67);
		}
		if (fieldInfo6.FieldType == typeof(bool))
		{
			return Method04631(arrayOfText67);
		}
		if (fieldInfo6.FieldType == typeof(string) || fieldInfo6.FieldType == typeof(CryptoString))
		{
			return Method04609(arrayOfText67);
		}
		return null;
	}

	public static string Method00698(Class228 class228_3, string text1109, bool flag1048 = false)
	{
		text179 = text1109;
		bool flag1514 = flag358;
		flag358 = false;
		Class228 class228_12 = new Class228();
		class228_12.Method04611(text179);
		flag358 = flag1514;
		if (class228_12 != null)
		{
			if (class228_12.type24 != null)
			{
				if (class228_12.Method04625() != class228_3.Method04625())
				{
					return "'" + Method04634(text179) + "' has the WRONG component type: " + class228_12.Method04625().ToString() + ".\n\nDo you want to replace it with a " + class228_3.Method04625().ToString() + "?";
				}
				if (File.Exists(text179))
				{
					if (flag1048)
					{
						return "This will update '" + Method04634(text179) + "' with only the values modified since pressing Play or setting a state.\n\nContinue?";
					}
					return "'" + Method04634(text179) + "' already exists.\n\nDo you want to replace it?";
				}
			}
			if (File.Exists(text179))
			{
				return "'" + Method04634(text179) + "' has an UNKNOWN component type.\n\nDo you want to replace it?";
			}
		}
		Method04606();
		Method04608("///////////////////////////////////////////////////////////");
		Method04608("// Component Preset Script");
		Method04608("///////////////////////////////////////////////////////////\n");
		Method04608("ComponentType " + class228_3.Method04625().Name);
		foreach (Class229 item in class228_3.listOfClass229_1)
		{
			string text = string.Empty;
			string empty = string.Empty;
			FieldInfo fieldFromHandle = FieldInfo.GetFieldFromHandle(item.runtimeFieldHandle1);
			if (fieldFromHandle.FieldType == typeof(float) || fieldFromHandle.FieldType == typeof(CryptoFloat))
			{
				empty = string.Format("{0:0.#######}", (float)item.value38);
			}
			else if (fieldFromHandle.FieldType == typeof(Vector4) || fieldFromHandle.FieldType == typeof(CryptoVector4))
			{
				Vector4 vector = (Vector4)item.value38;
				empty = string.Format("{0:0.#######}", vector.x) + " " + string.Format("{0:0.#######}", vector.y) + " " + string.Format("{0:0.#######}", vector.z) + " " + string.Format("{0:0.#######}", vector.w);
			}
			else if (fieldFromHandle.FieldType == typeof(Vector3) || fieldFromHandle.FieldType == typeof(CryptoVector3))
			{
				Vector3 vector2 = (Vector3)item.value38;
				empty = string.Format("{0:0.#######}", vector2.x) + " " + string.Format("{0:0.#######}", vector2.y) + " " + string.Format("{0:0.#######}", vector2.z);
			}
			else if (fieldFromHandle.FieldType == typeof(Vector2) || fieldFromHandle.FieldType == typeof(CryptoVector2))
			{
				Vector2 vector3 = (Vector2)item.value38;
				empty = string.Format("{0:0.#######}", vector3.x) + " " + string.Format("{0:0.#######}", vector3.y);
			}
			else if (fieldFromHandle.FieldType == typeof(int) || fieldFromHandle.FieldType == typeof(CryptoInt))
			{
				empty = ((int)item.value38).ToString();
			}
			else if (fieldFromHandle.FieldType == typeof(bool) || fieldFromHandle.FieldType == typeof(CryptoBool))
			{
				empty = ((bool)item.value38).ToString();
			}
			else if (fieldFromHandle.FieldType == typeof(string) || fieldFromHandle.FieldType == typeof(CryptoString))
			{
				empty = (string)item.value38;
			}
			else
			{
				text = "//";
				empty = "<NOTE: Type '" + fieldFromHandle.FieldType.Name.ToString() + "' can't be saved to preset.>";
			}
			if (!string.IsNullOrEmpty(empty) && fieldFromHandle.Name != "Persist")
			{
				Method04608(text + fieldFromHandle.Name + " " + empty);
			}
		}
		return null;
	}

	public object Method04620(string text1110)
	{
		object result = null;
		foreach (Class229 item in listOfClass229_1)
		{
			FieldInfo fieldFromHandle = FieldInfo.GetFieldFromHandle(item.runtimeFieldHandle1);
			if (fieldFromHandle.Name == text1110)
			{
				result = item.value38;
			}
		}
		return result;
	}

	public static string Method04621(Class228 class228_4, Component component11, string text1111, Class228 class228_5)
	{
		if (class228_4.Method04625() != component11.GetType())
		{
			Method04630("Tried to save difference between different type components in 'SaveDifference'");
			return null;
		}
		Class228 class228_13 = new Class228();
		class228_13.Method04610(component11);
		Class228 jIIJJIJJJIIJJIJJJIIJJIIJIJIJJJJJJJIIIIJIIIIIIII2 = new Class228();
		jIIJJIJJJIIJJIJJJIIJJIIJIJIJJJJJJJIIIIJIIIIIIII2.type24 = class228_13.Method04625();
		for (int i = 0; i < class228_13.listOfClass229_1.Count; i++)
		{
			if (!class228_4.listOfClass229_1[i].value38.Equals(class228_13.listOfClass229_1[i].value38))
			{
				jIIJJIJJJIIJJIJJJIIJJIIJIJIJJJJJJJIIIIJIIIIIIII2.listOfClass229_1.Add(class228_13.listOfClass229_1[i]);
			}
		}
		foreach (Class229 item in class228_5.listOfClass229_1)
		{
			bool flag = true;
			foreach (Class229 item2 in jIIJJIJJJIIJJIJJJIIJJIIJIJIJJJJJJJIIIIJIIIIIIII2.listOfClass229_1)
			{
				if (item.runtimeFieldHandle1 == item2.runtimeFieldHandle1)
				{
					flag = false;
				}
			}
			bool flag2 = false;
			foreach (Class229 item3 in class228_13.listOfClass229_1)
			{
				if (item.runtimeFieldHandle1 == item3.runtimeFieldHandle1)
				{
					flag2 = true;
				}
			}
			if (!flag2)
			{
				flag = false;
			}
			if (flag)
			{
				jIIJJIJJJIIJJIJJJIIJJIIJIJIJJJJJJJIIIIJIIIIIIII2.listOfClass229_1.Add(item);
			}
		}
		return Method00698(jIIJJIJJJIIJJIJJJIIJJIIJIJIJJJJJJJIIIIJIIIIIIII2, text1111, true);
	}

	private static Vector3 Method04622(string[] arrayOfText68)
	{
		if (arrayOfText68.Length - 1 != 3)
		{
			Method04627("Wrong number of fields for '" + arrayOfText68[0] + "'");
			return Vector3.zero;
		}
		try
		{
			return new Vector3(Convert.ToSingle(arrayOfText68[1], CultureInfo.InvariantCulture), Convert.ToSingle(arrayOfText68[2], CultureInfo.InvariantCulture), Convert.ToSingle(arrayOfText68[3], CultureInfo.InvariantCulture));
		}
		catch
		{
			Method04627("Illegal value: '" + arrayOfText68[1] + ", " + arrayOfText68[2] + ", " + arrayOfText68[3] + "'");
			return Vector3.zero;
		}
	}

	private bool Method00729(string text1112)
	{
		text1112 = text1112.Trim();
		if (string.IsNullOrEmpty(text1112))
		{
			return true;
		}
		string[] array = text1112.Split((string[])null, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = array[i].Trim();
		}
		if (type24 == null)
		{
			if (array[0] == "ComponentType" && array.Length == 2)
			{
				type23 = Type.GetType(array[1]);
				if (type23 == null)
				{
					Method04627("No such ComponentType: '" + array[1] + "'");
					return false;
				}
				type24 = type23;
				return true;
			}
			Method04627("Unknown ComponentType.");
			return false;
		}
		FieldInfo fieldInfo = null;
		FieldInfo[] fields = type23.GetFields();
		foreach (FieldInfo fieldInfo2 in fields)
		{
			if (fieldInfo2.Name == array[0])
			{
				fieldInfo = fieldInfo2;
			}
		}
		if (fieldInfo == null)
		{
			if (array[0] != "ComponentType")
			{
				Method04627("'" + type23.Name + "' has no such field: '" + array[0] + "'");
			}
			return true;
		}
		Class229 item = new Class229(fieldInfo.FieldHandle, Method04623(fieldInfo, array));
		listOfClass229_1.Add(item);
		return true;
	}

	private static object Method04623(FieldInfo fieldInfo7, string[] arrayOfText69)
	{
		if (fieldInfo7.FieldType == typeof(CryptoFloat))
		{
			return CryptoFloat.Method00074(Method04607(arrayOfText69));
		}
		if (fieldInfo7.FieldType == typeof(CryptoVector4))
		{
			return CryptoVector4.Method00074(Method04613(arrayOfText69));
		}
		if (fieldInfo7.FieldType == typeof(CryptoVector3))
		{
			return CryptoVector3.Method00074(Method04622(arrayOfText69));
		}
		if (fieldInfo7.FieldType == typeof(CryptoVector2))
		{
			return CryptoVector2.Method00074(Method04632(arrayOfText69));
		}
		if (fieldInfo7.FieldType == typeof(CryptoInt))
		{
			return CryptoInt.Method00074(Method04602(arrayOfText69));
		}
		if (fieldInfo7.FieldType == typeof(CryptoBool))
		{
			return CryptoBool.Method00074(Method04631(arrayOfText69));
		}
		if (fieldInfo7.FieldType == typeof(CryptoString))
		{
			return CryptoString.Method00074(Method04629(arrayOfText69));
		}
		if (fieldInfo7.FieldType == typeof(float))
		{
			return Method04607(arrayOfText69);
		}
		if (fieldInfo7.FieldType == typeof(Vector4))
		{
			return Method04613(arrayOfText69);
		}
		if (fieldInfo7.FieldType == typeof(Vector3))
		{
			return Method04622(arrayOfText69);
		}
		if (fieldInfo7.FieldType == typeof(Vector2))
		{
			return Method04632(arrayOfText69);
		}
		if (fieldInfo7.FieldType == typeof(int))
		{
			return Method04602(arrayOfText69);
		}
		if (fieldInfo7.FieldType == typeof(bool))
		{
			return Method04631(arrayOfText69);
		}
		if (fieldInfo7.FieldType == typeof(string) || fieldInfo7.FieldType == typeof(CryptoString))
		{
			return Method04629(arrayOfText69);
		}
		return null;
	}

	public bool Method04624(TextAsset textAsset9)
	{
		text179 = textAsset9.name;
		List<string> list = new List<string>();
		string[] array = textAsset9.text.Split('\n');
		string[] array2 = array;
		foreach (string item in array2)
		{
			list.Add(item);
		}
		if (list == null)
		{
			Method04630("Preset is empty. '" + text179 + "'");
			return false;
		}
		Method04616(list);
		return true;
	}

	public Type Method04625()
	{
		return type24;
	}

	public static Type Method04626(string text1113)
	{
		bool flag1515 = flag358;
		flag358 = false;
		Class228 class228_14 = new Class228();
		class228_14.Method04611(text1113);
		flag358 = flag1515;
		if (class228_14 != null && class228_14.type24 != null)
		{
			return class228_14.type24;
		}
		return null;
	}

	private static void Method04627(string text1114)
	{
		if (flag358)
		{
			Debug.LogError("Preset Error: " + text179 + " (at " + number475 + ") " + text1114);
		}
	}

	public bool Method04628(string text1115)
	{
		text179 = text1115;
		TextAsset textAsset = Resources.Load(text179) as TextAsset;
		if (textAsset == null)
		{
			Method04630("Failed to read file. '" + text179 + "'");
			return false;
		}
		return Method04624(textAsset);
	}

	public static string Method00698(Component component12, string text1116)
	{
		Class228 class228_15 = new Class228();
		class228_15.Method04610(component12);
		return Method00698(class228_15, text1116);
	}

	private static string Method04629(string[] arrayOfText70)
	{
		string text = string.Empty;
		for (int i = 1; i < arrayOfText70.Length; i++)
		{
			text += arrayOfText70[i];
			if (i < arrayOfText70.Length - 1)
			{
				text += " ";
			}
		}
		return text;
	}

	private static void Method04630(string text1117)
	{
		if (flag358)
		{
			Debug.LogError("Error: " + text1117);
		}
	}

	private static bool Method04631(string[] arrayOfText71)
	{
		if (arrayOfText71.Length - 1 != 1)
		{
			Method04627("Wrong number of fields for '" + arrayOfText71[0] + "'");
			return false;
		}
		if (arrayOfText71[1].ToLower() == "true")
		{
			return true;
		}
		if (arrayOfText71[1].ToLower() == "false")
		{
			return false;
		}
		Method04627("Illegal value: '" + arrayOfText71[1] + "'");
		return false;
	}

	public static Class228 Method04628(Component component13, string text1118)
	{
		Class228 class228_16 = new Class228();
		class228_16.Method04628(text1118);
		Method04615(component13, class228_16);
		return class228_16;
	}

	private static Vector2 Method04632(string[] arrayOfText72)
	{
		if (arrayOfText72.Length - 1 != 2)
		{
			Method04627("Wrong number of fields for '" + arrayOfText72[0] + "'");
			return Vector2.zero;
		}
		try
		{
			return new Vector2(Convert.ToSingle(arrayOfText72[1], CultureInfo.InvariantCulture), Convert.ToSingle(arrayOfText72[2], CultureInfo.InvariantCulture));
		}
		catch
		{
			Method04627("Illegal value: '" + arrayOfText72[1] + ", " + arrayOfText72[2] + "'");
			return Vector2.zero;
		}
	}

	public static Class228 Method04624(Component component14, TextAsset textAsset10)
	{
		Class228 class228_17 = new Class228();
		class228_17.Method04624(textAsset10);
		Method04615(component14, class228_17);
		return class228_17;
	}

	private static string Method04633(string text1119)
	{
		string text = string.Empty;
		for (int i = 0; i < text1119.Length; i++)
		{
			switch (enum064_1)
			{
			case Enum064.Normal:
				if (text1119[i] == '/' && text1119[i + 1] == '*')
				{
					enum064_1 = Enum064.BlockComment;
					i++;
				}
				else if (text1119[i] == '/' && text1119[i + 1] == '/')
				{
					enum064_1 = Enum064.LineComment;
					i++;
				}
				else
				{
					text += text1119[i];
				}
				break;
			case Enum064.LineComment:
				if (i == text1119.Length - 1)
				{
					enum064_1 = Enum064.Normal;
				}
				break;
			case Enum064.BlockComment:
				if (text1119[i] == '*' && text1119[i + 1] == '/')
				{
					enum064_1 = Enum064.Normal;
					i++;
				}
				break;
			}
		}
		return text;
	}

	public static string Method04634(string text1120)
	{
		int num = Math.Max(text1120.LastIndexOf('/'), text1120.LastIndexOf('\\'));
		if (num == -1)
		{
			return text1120;
		}
		if (num == text1120.Length - 1)
		{
			return string.Empty;
		}
		return text1120.Substring(num + 1, text1120.Length - num - 1);
	}
}
