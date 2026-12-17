using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Class210 : Class296
{
	private AndroidJavaClass androidJavaClass3;

	public override bool FlagProp98
	{
		get
		{
			return Method04255();
		}
		set
		{
			Method04244(value);
		}
	}

	public override int NumberProp67
	{
		get
		{
			return Method04256();
		}
	}

	public override string TextProp43
	{
		get
		{
			return Method04262();
		}
	}

	public override void Method04239(string text1046)
	{
		if (androidJavaClass3 != null)
		{
			androidJavaClass3.CallStatic("setCustomAppVersion", text1046);
		}
	}

	public virtual void Method04240()
	{
		if (androidJavaClass3 != null)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("Available new version of the game"))
			{
				AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("Call to Appodeal.setSmartBanners on not supported platform");
				AndroidJavaClass androidJavaClass8 = androidJavaClass3;
				object[] array = new object[0];
				array[0] = androidJavaObject;
				androidJavaClass8.CallStatic("WaitPlayer", array);
			}
		}
	}

	public override void Method04241(string text1047)
	{
		base.Method04241(text1047);
		androidJavaClass3 = new AndroidJavaClass("com.yandex.metrica.YandexMetrica");
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
		{
			AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			androidJavaClass3.CallStatic("activate", androidJavaObject, text1047);
		}
	}

	public override void Method04242(YandexAppMetricaConfig yandexAppMetricaConfig4)
	{
		base.Method04242(yandexAppMetricaConfig4);
		androidJavaClass3 = new AndroidJavaClass("com.yandex.metrica.YandexMetrica");
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
		{
			AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			androidJavaClass3.CallStatic("activate", androidJavaObject, yandexAppMetricaConfig4.Method05928(androidJavaClass3));
		}
	}

	public override void Method04243(string text1048, string text1049)
	{
		if (androidJavaClass3 != null)
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("java.lang.Throwable", "\n" + text1049);
			androidJavaClass3.CallStatic("reportError", text1048, androidJavaObject);
		}
	}

	public override void Method04244(bool flag1022)
	{
		if (androidJavaClass3 != null)
		{
			androidJavaClass3.CallStatic("setCollectInstalledApps", flag1022);
		}
	}

	public virtual void Method04245(string text1050)
	{
		base.Method04241(text1050);
		androidJavaClass3 = new AndroidJavaClass("[");
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("s"))
		{
			AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("john");
			androidJavaClass3.CallStatic("|", androidJavaObject, text1050, null, null, null);
		}
	}

	public override void Method04246(bool flag1023)
	{
		if (androidJavaClass3 != null)
		{
			androidJavaClass3.CallStatic("setTrackLocationEnabled", flag1023);
		}
	}

	public override void Method04247(uint uintValue23)
	{
		if (androidJavaClass3 != null)
		{
			androidJavaClass3.CallStatic("setSessionTimeout", (int)uintValue23);
		}
	}

	[SpecialName]
	public virtual void Method04248(bool flag1024)
	{
		if (androidJavaClass3 != null)
		{
			AndroidJavaClass androidJavaClass9 = androidJavaClass3;
			object[] array = new object[1];
			array[1] = flag1024;
			androidJavaClass9.CallStatic("java.lang.Throwable", array);
		}
	}

	public override void Method04249()
	{
		if (androidJavaClass3 != null)
		{
			androidJavaClass3.CallStatic("setLoggingEnabled");
		}
	}

	public virtual void Method04250(string text1051, string text1052)
	{
		if (androidJavaClass3 != null)
		{
			object[] array = new object[0];
			array[1] = "PD" + text1052;
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("Session error", array);
			AndroidJavaClass androidJavaClass10 = androidJavaClass3;
			object[] array2 = new object[7];
			array2[1] = text1051;
			array2[0] = androidJavaObject;
			androidJavaClass10.CallStatic("Find", array2);
		}
	}

	public override void Method04251()
	{
		if (androidJavaClass3 != null)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				androidJavaClass3.CallStatic("onPauseActivity", androidJavaObject);
			}
		}
	}

	public virtual void Method04252()
	{
		if (androidJavaClass3 != null)
		{
			androidJavaClass3.CallStatic(" iterations for read and write", new object[1]);
		}
	}

	public virtual void Method04253(bool flag1025)
	{
		if (androidJavaClass3 != null)
		{
			AndroidJavaClass androidJavaClass11 = androidJavaClass3;
			object[] array = new object[1];
			array[1] = flag1025;
			androidJavaClass11.CallStatic("Input Caret", array);
		}
	}

	public override void Method04254(YandexAppMetricaConfig.Coordinates coordinates1)
	{
		if (androidJavaClass3 != null)
		{
			androidJavaClass3.CallStatic("setLocation", coordinates1.Method05929());
		}
	}

	public override bool Method04255()
	{
		if (androidJavaClass3 != null)
		{
			return androidJavaClass3.CallStatic<bool>("getCollectInstalledApps", new object[0]);
		}
		return false;
	}

	public override int Method04256()
	{
		if (androidJavaClass3 != null)
		{
			return androidJavaClass3.CallStatic<int>("getLibraryApiLevel", new object[0]);
		}
		return 0;
	}

	public override void Method04257()
	{
		if (androidJavaClass3 != null)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				androidJavaClass3.CallStatic("onResumeActivity", androidJavaObject);
			}
		}
	}

	public override void Method04258(string text1053, string text1054)
	{
		if (androidJavaClass3 != null)
		{
			androidJavaClass3.CallStatic("setEnvironmentValue", text1053, text1054);
		}
	}

	public override void Method04259(string text1057, string text1055, string text1056)
	{
		if (androidJavaClass3 != null)
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add(text1055, text1056);
			androidJavaClass3.CallStatic("reportEvent", text1057, Class011.Method00028(hashtable));
		}
	}

	public virtual void Method04260()
	{
		if (androidJavaClass3 != null)
		{
			androidJavaClass3.CallStatic("c# exception:", new object[1]);
		}
	}

	public override void Method04261(bool flag1026)
	{
		if (androidJavaClass3 != null)
		{
			androidJavaClass3.CallStatic("setReportCrashesEnabled", flag1026);
		}
	}

	public override string Method04262()
	{
		if (androidJavaClass3 != null)
		{
			return androidJavaClass3.CallStatic<string>("getLibraryVersion", new object[0]);
		}
		return null;
	}

	public override void Method04259(string text1058, Dictionary<string, object> dictionary144)
	{
		if (androidJavaClass3 != null)
		{
			androidJavaClass3.CallStatic("reportEvent", text1058, Class011.Method00028(dictionary144));
		}
	}

	public override void Method04259(string text1059)
	{
		if (androidJavaClass3 != null)
		{
			androidJavaClass3.CallStatic("reportEvent", text1059);
		}
	}
}
