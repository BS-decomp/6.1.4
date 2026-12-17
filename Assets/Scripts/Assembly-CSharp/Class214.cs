using System;
using System.Collections.Generic;
using UnityEngine;

public static class Class214
{
	public delegate byte[] Delegate045(string text1060);

	public delegate void Delegate046();

	public static Delegate045 delegate045_1;

	public static Delegate046 delegate046_1;

	public static bool flag340 = false;

	private static string[] arrayOfText15 = null;

	private static Dictionary<string, string> dictionary70 = new Dictionary<string, string>();

	private static Dictionary<string, string[]> dictionary71 = new Dictionary<string, string[]>();

	private static Dictionary<string, string> dictionary72 = new Dictionary<string, string>();

	private static int number430 = -1;

	private static string text172;

	private static bool flag341 = false;

	public static Dictionary<string, string[]> DictionaryProp2
	{
		get
		{
			return Method04331();
		}
		set
		{
			Method04332(value);
		}
	}

	public static string[] ArrayOfTextProp5
	{
		get
		{
			return Method04333();
		}
	}

	public static string TextProp44
	{
		get
		{
			return Method04334();
		}
		set
		{
			Method04335(value);
		}
	}

	[Obsolete("Localization is now always active. You no longer need to check this property.")]
	public static bool FlagProp100
	{
		get
		{
			return Method04345();
		}
	}

	public static Dictionary<string, string[]> Method04331()
	{
		if (!flag340)
		{
			Method04336(PlayerPrefs.GetString("Language", "English"));
		}
		return dictionary71;
	}

	public static void Method04332(Dictionary<string, string[]> dictionary145)
	{
		flag340 = dictionary145 != null;
		dictionary71 = dictionary145;
	}

	public static string[] Method04333()
	{
		if (!flag340)
		{
			Method04336(PlayerPrefs.GetString("Language", "English"));
		}
		return arrayOfText15;
	}

	public static string Method04334()
	{
		if (string.IsNullOrEmpty(text172))
		{
			text172 = PlayerPrefs.GetString("Language", "English");
			Method04337(text172);
		}
		return text172;
	}

	public static void Method04335(string text1061)
	{
		if (text172 != text1061)
		{
			text172 = text1061;
			Method04337(text1061);
		}
	}

	public static bool Method00432()
	{
		flag340 = false;
		if (!Method04336(text172, true))
		{
			return false;
		}
		if (delegate046_1 != null)
		{
			delegate046_1();
		}
		return true;
	}

	private static bool Method04336(string text1062, bool flag1029 = false)
	{
		byte[] array = null;
		if (!flag340)
		{
			if (delegate045_1 == null)
			{
				TextAsset textAsset = Resources.Load<TextAsset>("Localization");
				if (textAsset != null)
				{
					array = textAsset.bytes;
				}
			}
			else
			{
				array = delegate045_1("Localization");
			}
			flag340 = true;
		}
		if (Method04340(array, flag1029))
		{
			return true;
		}
		if (string.IsNullOrEmpty(text1062))
		{
			text1062 = text172;
		}
		if (string.IsNullOrEmpty(text1062))
		{
			return false;
		}
		if (delegate045_1 == null)
		{
			TextAsset textAsset2 = Resources.Load<TextAsset>(text1062);
			if (textAsset2 != null)
			{
				array = textAsset2.bytes;
			}
		}
		else
		{
			array = delegate045_1(text1062);
		}
		if (array != null)
		{
			Method00210(text1062, array);
			return true;
		}
		return false;
	}

	private static bool Method04337(string text1063)
	{
		if (!string.IsNullOrEmpty(text1063))
		{
			if (dictionary71.Count == 0 && !Method04336(text1063))
			{
				return false;
			}
			if (Method01649(text1063))
			{
				return true;
			}
		}
		if (dictionary70.Count > 0)
		{
			return true;
		}
		dictionary70.Clear();
		dictionary71.Clear();
		if (string.IsNullOrEmpty(text1063))
		{
			PlayerPrefs.DeleteKey("Language");
		}
		return false;
	}

	public static void Method00699(TextAsset textAsset4)
	{
		Class177 class177_1 = new Class177(textAsset4);
		Method00210(textAsset4.name, class177_1.Method03642());
	}

	public static void Method00210(string text1064, byte[] arrayOfbyteValue66)
	{
		Class177 class177_2 = new Class177(arrayOfbyteValue66);
		Method00210(text1064, class177_2.Method03642());
	}

	public static void Method04338(string text1065, string text1066)
	{
		if (!string.IsNullOrEmpty(text1066))
		{
			dictionary72[text1065] = text1066;
		}
		else
		{
			dictionary72.Remove(text1065);
		}
	}

	public static void Method04339()
	{
		dictionary72.Clear();
	}

	public static bool Method04340(TextAsset textAsset5, bool flag1030 = false)
	{
		return Method04340(textAsset5.bytes, textAsset5, flag1030);
	}

	public static bool Method04340(byte[] arrayOfbyteValue67, bool flag1031 = false)
	{
		return Method04340(arrayOfbyteValue67, null, flag1031);
	}

	private static bool Method04341(string text1067)
	{
		int i = 0;
		for (int num = arrayOfText15.Length; i < num; i++)
		{
			if (arrayOfText15[i] == text1067)
			{
				return true;
			}
		}
		return false;
	}

	private static bool Method04340(byte[] arrayOfbyteValue68, TextAsset textAsset6, bool flag1032 = false)
	{
		if (arrayOfbyteValue68 == null)
		{
			return false;
		}
		Class177 class177_3 = new Class177(arrayOfbyteValue68);
		global::Class103<string> class103_39 = class177_3.Method03648();
		if (class103_39.number207 < 2)
		{
			return false;
		}
		class103_39.Method02238(0);
		string[] array = null;
		if (string.IsNullOrEmpty(text172))
		{
			flag340 = false;
		}
		if (!flag340 || (!flag1032 && !flag341) || arrayOfText15 == null || arrayOfText15.Length == 0)
		{
			dictionary71.Clear();
			arrayOfText15 = new string[class103_39.number207];
			if (!flag340)
			{
				text172 = PlayerPrefs.GetString("Language", class103_39.Method02237(0));
				flag340 = true;
			}
			for (int i = 0; i < class103_39.number207; i++)
			{
				arrayOfText15[i] = class103_39.Method02237(i);
				if (arrayOfText15[i] == text172)
				{
					number430 = i;
				}
			}
		}
		else
		{
			array = new string[class103_39.number207];
			for (int j = 0; j < class103_39.number207; j++)
			{
				array[j] = class103_39.Method02237(j);
			}
			for (int k = 0; k < class103_39.number207; k++)
			{
				if (Method04341(class103_39.Method02237(k)))
				{
					continue;
				}
				int num = arrayOfText15.Length + 1;
				Array.Resize(ref arrayOfText15, num);
				arrayOfText15[num - 1] = class103_39.Method02237(k);
				Dictionary<string, string[]> dictionary = new Dictionary<string, string[]>();
				foreach (KeyValuePair<string, string[]> item in dictionary71)
				{
					string[] array2 = item.Value;
					Array.Resize(ref array2, num);
					array2[num - 1] = array2[0];
					dictionary.Add(item.Key, array2);
				}
				dictionary71 = dictionary;
			}
		}
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
		for (int l = 0; l < arrayOfText15.Length; l++)
		{
			dictionary2.Add(arrayOfText15[l], l);
		}
		while (true)
		{
			global::Class103<string> iIJJIIJJJJIJJIIJJJJJJJIIJJIJJJIIIJIJIIJIJJIJJII2 = class177_3.Method03648();
			if (iIJJIIJJJJIJJIIJJJJJJJIIJJIJJJIIIJIJIIJIJJIJJII2 == null || iIJJIIJJJJIJJIIJJJJJJJIIJJIJJJIIIJIJIIJIJJIJJII2.number207 == 0)
			{
				break;
			}
			if (!string.IsNullOrEmpty(iIJJIIJJJJIJJIIJJJJJJJIIJJIJJJIIIJIJIIJIJJIJJII2.Method02237(0)))
			{
				Method04342(iIJJIIJJJJIJJIIJJJJJJJIIJJIJJJIIIJIJIIJIJJIJJII2, array, dictionary2);
			}
		}
		if (!flag341 && delegate046_1 != null)
		{
			flag341 = true;
			Delegate046 delegate046_2 = delegate046_1;
			delegate046_1 = null;
			delegate046_2();
			delegate046_1 = delegate046_2;
			flag341 = false;
		}
		if (flag1032 && delegate046_1 != null)
		{
			delegate046_1();
		}
		return true;
	}

	private static void Method04342(global::Class103<string> class103_33, string[] arrayOfText61, Dictionary<string, int> dictionary146)
	{
		if (class103_33.number207 < 2)
		{
			return;
		}
		string text = class103_33.Method02237(0);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] value = Method04343(class103_33, arrayOfText61, dictionary146);
		if (dictionary71.ContainsKey(text))
		{
			dictionary71[text] = value;
			if (arrayOfText61 == null)
			{
				Debug.LogWarning("Localization key '" + text + "' is already present");
			}
			return;
		}
		try
		{
			dictionary71.Add(text, value);
		}
		catch (Exception ex)
		{
			Debug.LogError("Unable to add '" + text + "' to the Localization dictionary.\n" + ex.Message);
		}
	}

	private static string[] Method04343(global::Class103<string> class103_34, string[] arrayOfText62, Dictionary<string, int> dictionary147)
	{
		if (arrayOfText62 == null)
		{
			string[] array = new string[arrayOfText15.Length];
			int i = 1;
			for (int num = Mathf.Min(class103_34.number207, array.Length + 1); i < num; i++)
			{
				array[i - 1] = class103_34.Method02237(i);
			}
			return array;
		}
		string key = class103_34.Method02237(0);
		string[] value;
		if (!dictionary71.TryGetValue(key, out value))
		{
			value = new string[arrayOfText15.Length];
		}
		int j = 0;
		for (int num2 = arrayOfText62.Length; j < num2; j++)
		{
			string key2 = arrayOfText62[j];
			int num3 = dictionary147[key2];
			value[num3] = class103_34.Method02237(j + 1);
		}
		return value;
	}

	private static bool Method01649(string text1068)
	{
		number430 = -1;
		if (dictionary71.Count == 0)
		{
			return false;
		}
		int i = 0;
		for (int num = arrayOfText15.Length; i < num; i++)
		{
			if (arrayOfText15[i] == text1068)
			{
				dictionary70.Clear();
				number430 = i;
				text172 = text1068;
				PlayerPrefs.SetString("Language", text172);
				if (delegate046_1 != null)
				{
					delegate046_1();
				}
				return true;
			}
		}
		return false;
	}

	public static void Method00210(string text1069, Dictionary<string, string> dictionary148)
	{
		text172 = text1069;
		PlayerPrefs.SetString("Language", text172);
		dictionary70 = dictionary148;
		flag340 = true;
		number430 = -1;
		arrayOfText15 = new string[1] { text1069 };
		if (delegate046_1 != null)
		{
			delegate046_1();
		}
	}

	public static void Method00210(string text1070, string text1071)
	{
		if (dictionary70.ContainsKey(text1070))
		{
			dictionary70[text1070] = text1071;
		}
		else
		{
			dictionary70.Add(text1070, text1071);
		}
	}

	public static bool Method04344(string text1072)
	{
		if (string.IsNullOrEmpty(text1072))
		{
			return false;
		}
		if (!flag340)
		{
			Method04336(PlayerPrefs.GetString("Language", "English"));
		}
		if (arrayOfText15 == null)
		{
			return false;
		}
		string text = Method04334();
		if (number430 == -1)
		{
			for (int i = 0; i < arrayOfText15.Length; i++)
			{
				if (arrayOfText15[i] == text)
				{
					number430 = i;
					break;
				}
			}
		}
		if (number430 == -1)
		{
			number430 = 0;
			text172 = arrayOfText15[0];
		}
		switch (MonoBehaviour319.Method05733())
		{
		case MonoBehaviour319.Enum078.Touch:
		{
			string key2 = text1072 + " Mobile";
			if (dictionary72.ContainsKey(key2))
			{
				return true;
			}
			if (number430 != -1 && dictionary71.ContainsKey(key2))
			{
				return true;
			}
			if (dictionary70.ContainsKey(key2))
			{
				return true;
			}
			break;
		}
		case MonoBehaviour319.Enum078.Controller:
		{
			string key = text1072 + " Controller";
			if (dictionary72.ContainsKey(key))
			{
				return true;
			}
			if (number430 != -1 && dictionary71.ContainsKey(key))
			{
				return true;
			}
			if (dictionary70.ContainsKey(key))
			{
				return true;
			}
			break;
		}
		}
		if (dictionary72.ContainsKey(text1072))
		{
			return true;
		}
		if (number430 != -1 && dictionary71.ContainsKey(text1072))
		{
			return true;
		}
		if (dictionary70.ContainsKey(text1072))
		{
			return true;
		}
		return false;
	}

	public static string Method00607(string text1073, bool flag1033 = true)
	{
		if (string.IsNullOrEmpty(text1073))
		{
			return null;
		}
		if (!flag340)
		{
			Method04336(PlayerPrefs.GetString("Language", "English"));
		}
		if (arrayOfText15 == null)
		{
			Debug.LogError("No localization data present");
			return null;
		}
		string text = Method04334();
		if (number430 == -1)
		{
			for (int i = 0; i < arrayOfText15.Length; i++)
			{
				if (arrayOfText15[i] == text)
				{
					number430 = i;
					break;
				}
			}
		}
		if (number430 == -1)
		{
			number430 = 0;
			text172 = arrayOfText15[0];
			Debug.LogWarning("Language not found: " + text);
		}
		string value;
		string[] value2;
		switch (MonoBehaviour319.Method05733())
		{
		case MonoBehaviour319.Enum078.Touch:
		{
			string key2 = text1073 + " Mobile";
			if (dictionary72.TryGetValue(key2, out value))
			{
				return value;
			}
			if (number430 != -1 && dictionary71.TryGetValue(key2, out value2) && number430 < value2.Length)
			{
				return value2[number430];
			}
			if (dictionary70.TryGetValue(key2, out value))
			{
				return value;
			}
			break;
		}
		case MonoBehaviour319.Enum078.Controller:
		{
			string key = text1073 + " Controller";
			if (dictionary72.TryGetValue(key, out value))
			{
				return value;
			}
			if (number430 != -1 && dictionary71.TryGetValue(key, out value2) && number430 < value2.Length)
			{
				return value2[number430];
			}
			if (dictionary70.TryGetValue(key, out value))
			{
				return value;
			}
			break;
		}
		}
		if (dictionary72.TryGetValue(text1073, out value))
		{
			return value;
		}
		if (number430 != -1 && dictionary71.TryGetValue(text1073, out value2))
		{
			if (number430 < value2.Length)
			{
				string text2 = value2[number430];
				if (string.IsNullOrEmpty(text2))
				{
					text2 = value2[0];
				}
				return text2;
			}
			return value2[0];
		}
		if (dictionary70.TryGetValue(text1073, out value))
		{
			return value;
		}
		return text1073;
	}

	public static string Method02273(string text1074, object value255)
	{
		try
		{
			return string.Format(Method00607(text1074), value255);
		}
		catch (Exception)
		{
			Debug.LogError("string.Format(1): " + text1074);
			return text1074;
		}
	}

	public static string Method02273(string text1075, object value256, object value257)
	{
		try
		{
			return string.Format(Method00607(text1075), value256, value257);
		}
		catch (Exception)
		{
			Debug.LogError("string.Format(2): " + text1075);
			return text1075;
		}
	}

	public static string Method02273(string text1076, object value258, object value260, object value259)
	{
		try
		{
			return string.Format(Method00607(text1076), value258, value260, value259);
		}
		catch (Exception)
		{
			Debug.LogError("string.Format(3): " + text1076);
			return text1076;
		}
	}

	public static string Method02273(string text1077, params object[] arrayOfObject37)
	{
		try
		{
			return string.Format(Method00607(text1077), arrayOfObject37);
		}
		catch (Exception)
		{
			Debug.LogError("string.Format(" + arrayOfObject37.Length + "): " + text1077);
			return text1077;
		}
	}

	public static bool Method04345()
	{
		return true;
	}

	[Obsolete("Use Localization.Get instead")]
	public static string Method04346(string text1078)
	{
		return Method00607(text1078);
	}

	public static bool Method00706(string text1079)
	{
		if (!flag340)
		{
			Method04335(PlayerPrefs.GetString("Language", "English"));
		}
		string key = text1079 + " Mobile";
		if (dictionary71.ContainsKey(key))
		{
			return true;
		}
		if (dictionary70.ContainsKey(key))
		{
			return true;
		}
		return dictionary71.ContainsKey(text1079) || dictionary70.ContainsKey(text1079);
	}

	public static void Method00210(string text1081, string text1080, string text1082)
	{
		string[] array = Method04333();
		if (array == null)
		{
			arrayOfText15 = new string[1] { text1081 };
			array = arrayOfText15;
		}
		int i = 0;
		for (int num = array.Length; i < num; i++)
		{
			if (array[i] == text1081)
			{
				string[] value;
				if (!dictionary71.TryGetValue(text1080, out value))
				{
					value = new string[array.Length];
					dictionary71[text1080] = value;
					value[0] = text1082;
				}
				value[i] = text1082;
				return;
			}
		}
		int num2 = arrayOfText15.Length + 1;
		Array.Resize(ref arrayOfText15, num2);
		arrayOfText15[num2 - 1] = text1081;
		Dictionary<string, string[]> dictionary = new Dictionary<string, string[]>();
		foreach (KeyValuePair<string, string[]> item in dictionary71)
		{
			string[] array2 = item.Value;
			Array.Resize(ref array2, num2);
			array2[num2 - 1] = array2[0];
			dictionary.Add(item.Key, array2);
		}
		dictionary71 = dictionary;
		string[] value2;
		if (!dictionary71.TryGetValue(text1080, out value2))
		{
			value2 = new string[array.Length];
			dictionary71[text1080] = value2;
			value2[0] = text1082;
		}
		value2[num2 - 1] = text1082;
	}
}
