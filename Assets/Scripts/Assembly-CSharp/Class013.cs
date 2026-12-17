using System;
using System.Text;
using System.Threading;
using UnityEngine;

public static class Class013
{
	public enum Enum004
	{
		Denied = 0,
		Granted = 1,
		ShouldAsk = 2
	}

	public delegate void Delegate008(string text462, Enum004 enum004_1);

	public delegate void Delegate009(string[] arrayOfText25, Enum004[] arrayOfEnum004_1);

	private sealed class Class014
	{
		internal Delegate008 delegate008_1;

		internal void Method00623(string[] arrayOfText26, Enum004[] arrayOfEnum004_2)
		{
			if (delegate008_1 != null)
			{
				delegate008_1(arrayOfText26[1], arrayOfEnum004_2[1]);
			}
		}

		internal void Method00624(string[] arrayOfText27, Enum004[] arrayOfEnum004_3)
		{
			if (delegate008_1 != null)
			{
				delegate008_1(arrayOfText27[0], arrayOfEnum004_3[1]);
			}
		}

		internal void Method00625(string[] arrayOfText28, Enum004[] arrayOfEnum004_4)
		{
			if (delegate008_1 != null)
			{
				delegate008_1(arrayOfText28[0], arrayOfEnum004_4[0]);
			}
		}

		internal void Method00626(string[] arrayOfText29, Enum004[] arrayOfEnum004_5)
		{
			if (delegate008_1 != null)
			{
				delegate008_1(arrayOfText29[0], arrayOfEnum004_5[0]);
			}
		}

		internal void Method00627(string[] arrayOfText30, Enum004[] arrayOfEnum004_6)
		{
			if (delegate008_1 != null)
			{
				delegate008_1(arrayOfText30[1], arrayOfEnum004_6[0]);
			}
		}

		internal void Method00628(string[] arrayOfText31, Enum004[] arrayOfEnum004_7)
		{
			if (delegate008_1 != null)
			{
				delegate008_1(arrayOfText31[0], arrayOfEnum004_7[1]);
			}
		}
	}

	private static AndroidJavaClass androidJavaClass1;

	private static AndroidJavaObject androidJavaObject1;

	private static AndroidJavaClass AndroidJavaClassProp1
	{
		get
		{
			return Method00629();
		}
	}

	private static AndroidJavaObject AndroidJavaObjectProp1
	{
		get
		{
			return Method00630();
		}
	}

	private static AndroidJavaClass Method00629()
	{
		if (androidJavaClass1 == null)
		{
			androidJavaClass1 = new AndroidJavaClass("com.yasirkula.unity.RuntimePermissions");
		}
		return androidJavaClass1;
	}

	private static AndroidJavaObject Method00630()
	{
		if (androidJavaObject1 == null)
		{
			using (AndroidJavaObject androidJavaObject = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				androidJavaObject1 = androidJavaObject.GetStatic<AndroidJavaObject>("currentActivity");
			}
		}
		return androidJavaObject1;
	}

	public static void Method00631()
	{
		Method00629().CallStatic("OpenSettings", Method00630());
	}

	public static Enum004 Method00632(string text463)
	{
		return Method00633(text463)[0];
	}

	public static Enum004[] Method00633(params string[] arrayOfText32)
	{
		Method00642(arrayOfText32);
		string text = Method00629().CallStatic<string>("CheckPermission", new object[2]
		{
			arrayOfText32,
			Method00630()
		});
		if (text.Length != arrayOfText32.Length)
		{
			Debug.LogError("CheckPermissions: something went wrong");
			return null;
		}
		Enum004[] array = new Enum004[arrayOfText32.Length];
		for (int i = 0; i < array.Length; i++)
		{
			Enum004 enum004_4 = text[i].Method00644();
			if (enum004_4 == Enum004.Denied && Method00639(arrayOfText32[i], Enum004.ShouldAsk) != Enum004.Denied)
			{
				enum004_4 = Enum004.ShouldAsk;
			}
			array[i] = enum004_4;
		}
		return array;
	}

	public static Enum004 Method00634(string text464)
	{
		return Method00635(text464)[0];
	}

	public static Enum004[] Method00635(params string[] arrayOfText33)
	{
		Method00642(arrayOfText33);
		object obj = new object();
		Class289 class289_1;
		lock (obj)
		{
			class289_1 = new Class289(obj);
			Method00629().CallStatic("RequestPermission", arrayOfText33, Method00630(), class289_1, Method00640(arrayOfText33));
			if (class289_1.Method05588() == null)
			{
				Monitor.Wait(obj);
			}
		}
		return Method00638(arrayOfText33, class289_1.Method05588());
	}

	private static void Method00636(string text465, Delegate008 delegate008_2)
	{
		Class014 class014_1 = new Class014();
		class014_1.delegate008_1 = delegate008_2;
		Method00637(new string[1] { text465 }, class014_1.Method00625);
	}

	private static void Method00637(string[] arrayOfText34, Delegate009 delegate009_2)
	{
		Method00642(arrayOfText34);
		Class064 class064_1 = new Class064(arrayOfText34, delegate009_2);
		Method00629().CallStatic("RequestPermission", arrayOfText34, Method00630(), class064_1, Method00640(arrayOfText34));
	}

	public static Enum004[] Method00638(string[] arrayOfText35, string text466)
	{
		if (text466.Length != arrayOfText35.Length)
		{
			Debug.LogError("RequestPermissions: something went wrong");
			return null;
		}
		bool flag = false;
		Enum004[] array = new Enum004[arrayOfText35.Length];
		for (int i = 0; i < array.Length; i++)
		{
			if (Method00641(enum004_3: array[i] = text466[i].Method00644(), text468: arrayOfText35[i]))
			{
				flag = true;
			}
		}
		if (flag)
		{
			PlayerPrefs.Save();
		}
		return array;
	}

	private static Enum004 Method00639(string text467, Enum004 enum004_2)
	{
		return (Enum004)PlayerPrefs.GetInt("ARTP_" + text467, (int)enum004_2);
	}

	private static string Method00640(string[] arrayOfText36)
	{
		StringBuilder stringBuilder = new StringBuilder(arrayOfText36.Length);
		for (int i = 0; i < arrayOfText36.Length; i++)
		{
			stringBuilder.Append((int)Method00639(arrayOfText36[i], Enum004.ShouldAsk));
		}
		return stringBuilder.ToString();
	}

	private static bool Method00641(string text468, Enum004 enum004_3)
	{
		if (PlayerPrefs.GetInt("ARTP_" + text468, -1) != (int)enum004_3)
		{
			PlayerPrefs.SetInt("ARTP_" + text468, (int)enum004_3);
			return true;
		}
		return false;
	}

	private static void Method00642(string[] arrayOfText37)
	{
		if (arrayOfText37 == null || arrayOfText37.Length == 0)
		{
			throw new ArgumentException("Parameter 'permissions' is null or empty!");
		}
		for (int i = 0; i < arrayOfText37.Length; i++)
		{
			if (string.IsNullOrEmpty(arrayOfText37[i]))
			{
				throw new ArgumentException("A permission is null or empty!");
			}
		}
	}

	private static Enum004[] Method00643(string[] arrayOfText38)
	{
		Enum004[] array = new Enum004[arrayOfText38.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Enum004.Granted;
		}
		return array;
	}

	private static Enum004 Method00644(this char value119)
	{
		return (Enum004)(value119 - 48);
	}
}
