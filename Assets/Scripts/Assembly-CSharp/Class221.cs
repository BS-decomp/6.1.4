using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;

public static class Class221
{
	private static readonly Dictionary<Type, string> dictionary75 = new Dictionary<Type, string>
	{
		{
			typeof(void),
			"void"
		},
		{
			typeof(byte),
			"byte"
		},
		{
			typeof(sbyte),
			"sbyte"
		},
		{
			typeof(short),
			"short"
		},
		{
			typeof(ushort),
			"ushort"
		},
		{
			typeof(int),
			"int"
		},
		{
			typeof(uint),
			"uint"
		},
		{
			typeof(long),
			"long"
		},
		{
			typeof(ulong),
			"ulong"
		},
		{
			typeof(float),
			"float"
		},
		{
			typeof(double),
			"double"
		},
		{
			typeof(decimal),
			"decimal"
		},
		{
			typeof(object),
			"object"
		},
		{
			typeof(bool),
			"bool"
		},
		{
			typeof(char),
			"char"
		},
		{
			typeof(string),
			"string"
		},
		{
			typeof(Vector2),
			"Vector2"
		},
		{
			typeof(Vector3),
			"Vector3"
		},
		{
			typeof(Vector4),
			"Vector4"
		}
	};

	private static Dictionary<int, int> dictionary76 = new Dictionary<int, int>();

	public static int NumberProp69
	{
		get
		{
			return Method04454();
		}
	}

	[Obsolete("Please use 'vp_MathUtility.NaNSafeFloat' instead.")]
	public static float Method00651(float number2073, float number2072 = 0f)
	{
		return Class015.Method00651(number2073, number2072);
	}

	[Obsolete("Please use 'vp_MathUtility.NaNSafeVector2' instead.")]
	public static Vector2 Method00652(Vector2 vector2_143, [Optional] Vector2 vector2_142)
	{
		return Class015.Method00652(vector2_143, vector2_142);
	}

	[Obsolete("Please use 'vp_MathUtility.NaNSafeVector3' instead.")]
	public static Vector3 Method00653(Vector3 vector3_312, [Optional] Vector3 vector3_311)
	{
		return Class015.Method00653(vector3_312, vector3_311);
	}

	[Obsolete("Please use 'vp_MathUtility.NaNSafeQuaternion' instead.")]
	public static Quaternion Method00654(Quaternion rotation41, [Optional] Quaternion rotation42)
	{
		return Class015.Method00654(rotation41, rotation42);
	}

	[Obsolete("Please use 'vp_MathUtility.SnapToZero' instead.")]
	public static Vector3 Method00655(Vector3 vector3_313, float number2074 = 0.0001f)
	{
		return Class015.Method00655(vector3_313, number2074);
	}

	[Obsolete("Please use 'vp_MathUtility.SnapToZero' instead.")]
	public static float Method00655(float number2075, float number2076 = 0.0001f)
	{
		return Class015.Method00655(number2075, number2076);
	}

	[Obsolete("Please use 'vp_MathUtility.ReduceDecimals' instead.")]
	public static float Method00656(float number2078, float number2077 = 1000f)
	{
		return Class015.Method00656(number2078, number2077);
	}

	[Obsolete("Please use 'vp_3DUtility.HorizontalVector' instead.")]
	public static Vector3 Method01239(Vector3 vector3_314)
	{
		return Class037.Method01239(vector3_314);
	}

	public static string Method04448(int number2079 = 1, bool flag1038 = false)
	{
		StackTrace stackTrace = new StackTrace();
		string text = string.Empty;
		string text2 = string.Empty;
		for (int num = stackTrace.FrameCount - 1; num > number2079; num--)
		{
			if (num < stackTrace.FrameCount - 1)
			{
				text += " --> ";
			}
			StackFrame frame = stackTrace.GetFrame(num);
			if (frame.GetMethod().DeclaringType.ToString() == text2)
			{
				text = string.Empty;
			}
			text2 = frame.GetMethod().DeclaringType.ToString();
			text = text + text2 + ":" + frame.GetMethod().Name;
		}
		if (flag1038)
		{
			try
			{
				text = text.Substring(text.LastIndexOf(" --> "));
				text = text.Replace(" --> ", string.Empty);
			}
			catch
			{
			}
		}
		return text;
	}

	public static string Method04449(Type type95)
	{
		string value = string.Empty;
		if (!dictionary75.TryGetValue(type95, out value))
		{
			return type95.ToString();
		}
		return value;
	}

	public static void Method03085(GameObject gameObject295, bool flag1039 = true)
	{
		gameObject295.SetActive(flag1039);
	}

	public static bool Method03089(GameObject gameObject296)
	{
		return gameObject296.activeSelf;
	}

	public static void Method04450<T>(this List<T> listOfT1)
	{
		int count = listOfT1.Count;
		for (int i = 0; i < count; i++)
		{
			int index = UnityEngine.Random.Range(i, count);
			T value = listOfT1[i];
			listOfT1[i] = listOfT1[index];
			listOfT1[index] = value;
		}
	}

	public static T Method04451<T>(this List<T> listOfT2)
	{
		List<T> list = new List<T>();
		list.AddRange(listOfT2);
		list.Method04450();
		return list.FirstOrDefault();
	}

	public static List<T> Method04452<T>(this Transform transform208) where T : Component
	{
		return transform208.GetComponentsInChildren<T>().ToList();
	}

	public static Component Method04453(Component component1)
	{
		if (component1 == null)
		{
			return null;
		}
		if (component1 != component1.transform)
		{
			return component1.transform;
		}
		return component1.transform.parent;
	}

	public static int Method04454()
	{
		int num;
		while (true)
		{
			num = UnityEngine.Random.Range(0, 1000000000);
			if (!dictionary76.ContainsKey(num))
			{
				break;
			}
			if (dictionary76.Count >= 1000000000)
			{
				Method04455();
				UnityEngine.Debug.LogWarning("Warning (vp_Utility.UniqueID) More than 1 billion unique IDs have been generated. This seems like an awful lot for a game client. Clearing dictionary and starting over!");
			}
		}
		dictionary76.Add(num, 0);
		return num;
	}

	public static void Method04455()
	{
		dictionary76.Clear();
	}

	[Obsolete("Please use 'vp_AudioUtility.PlayRandomSound' instead.")]
	public static void Method00317(AudioSource audioSource14, List<AudioClip> listOfAudioClip3, Vector2 vector2_144)
	{
		Class004.Method00317(audioSource14, listOfAudioClip3, vector2_144);
	}

	[Obsolete("Please use 'vp_AudioUtility.PlayRandomSound' instead.")]
	public static void Method00317(AudioSource audioSource15, List<AudioClip> listOfAudioClip4)
	{
		Class004.Method00317(audioSource15, listOfAudioClip4);
	}
}
