using UnityEngine;

public class Class287 : Interface014
{
	public const int number656 = 0;

	public const int number657 = 3;

	public const int number658 = 4;

	public const int number659 = 8;

	public const int number660 = 16;

	public const int number661 = 64;

	public const int number662 = 256;

	public const int number663 = 128;

	private bool flag425;

	private AndroidJavaClass androidJavaClass4;

	private AndroidJavaClass androidJavaClass5;

	private AndroidJavaClass androidJavaClass6;

	private AndroidJavaObject androidJavaObject10;

	private AndroidJavaObject androidJavaObject11;

	private AndroidJavaObject androidJavaObject12;

	private AndroidJavaObject androidJavaObject13;

	private AndroidJavaObject androidJavaObject14;

	private AndroidJavaObject androidJavaObject15;

	private AndroidJavaObject androidJavaObject16;

	private AndroidJavaObject androidJavaObject17;

	private AndroidJavaObject androidJavaObject18;

	private AndroidJavaObject androidJavaObject19;

	public void Method05133(bool flag1172)
	{
		Method05547().CallStatic("setSmartBanners", flag1172);
		Method05546().Call("setSmartBanners", flag1172);
	}

	public bool Method05146(int number2440, string text1452)
	{
		return Method05547().CallStatic<bool>("canShow", new object[2]
		{
			Method05549(number2440),
			text1452
		});
	}

	public void Method05136(bool flag1173)
	{
		Method05547().CallStatic("set728x90Banners", flag1173);
	}

	public string Method05149()
	{
		AndroidJavaObject androidJavaObject = Method05547().CallStatic<AndroidJavaObject>("getRewardParameters", new object[0]);
		return androidJavaObject.Get<string>("second");
	}

	public void Method05126(int number2441, bool flag1174)
	{
		Method05547().CallStatic("setAutoCache", Method05549(number2441), flag1174);
	}

	public void Method05143(bool flag1175)
	{
		Method05547().CallStatic("muteVideosIfCallsMuted", flag1175);
	}

	public void Method05128()
	{
		Method05547().CallStatic("onResume", Method05548(), 4);
	}

	public void Method05148(string text1453, string text1454)
	{
		Method05547().CallStatic("setExtraData", text1453, text1454);
	}

	public void Method05154(double doubleValue35, string text1455)
	{
		Method05547().CallStatic("trackInAppPurchase", Method05548(), doubleValue35, text1455);
	}

	public void Method05132()
	{
		Method05546().Call("hideMrecView", Method05548());
	}

	public bool Method05544(int number2442, string text1456)
	{
		AndroidJavaClass androidJavaClass = Method05547();
		object[] array = new object[0];
		array[0] = Method05549(number2442);
		array[0] = text1456;
		return androidJavaClass.CallStatic<bool>("Q/geMaUPjZY8NYp4PJYL4/o=", array);
	}

	public void Method05134(bool flag1176)
	{
		Method05547().CallStatic("setBannerAnimation", flag1176);
	}

	public double Method05150()
	{
		AndroidJavaObject androidJavaObject = Method05547().CallStatic<AndroidJavaObject>("getRewardParameters", new object[0]);
		AndroidJavaObject androidJavaObject2 = androidJavaObject.Get<AndroidJavaObject>("first");
		return androidJavaObject2.Call<double>("doubleValue", new object[0]);
	}

	public void Method02537(string text1457)
	{
		androidJavaObject11.Call<AndroidJavaObject>("setUserId", new object[1] { text1457 });
	}

	public void Method05120(string text1458, int number2443)
	{
		Method05120(text1458, number2443, true);
	}

	public void Method05158(Interface009 interface009_4)
	{
		Method05547().CallStatic("setBannerCallbacks", new Class318(interface009_4));
	}

	public string Method05149(string text1459)
	{
		AndroidJavaObject androidJavaObject = Method05547().CallStatic<AndroidJavaObject>("getRewardParameters", new object[1] { text1459 });
		return androidJavaObject.Get<string>("second");
	}

	public bool Method05129(int number2445, int number2444, string text1460)
	{
		return Method05546().Call<bool>("showBannerView", new object[4]
		{
			Method05548(),
			number2444,
			number2445,
			text1460
		});
	}

	public void Method05139(bool flag1177)
	{
		Method05547().CallStatic("setChildDirectedTreatment", flag1177);
	}

	public bool Method05130(int number2447, int number2446, string text1461)
	{
		return Method05546().Call<bool>("showMrecView", new object[4]
		{
			Method05548(),
			number2446,
			number2447,
			text1461
		});
	}

	public void Method05153()
	{
		androidJavaObject11 = Method05547().CallStatic<AndroidJavaObject>("getUserSettings", new object[1] { Method05548() });
	}

	public void Method05125(int number2448)
	{
		Method05547().CallStatic("hide", Method05548(), Method05549(number2448));
	}

	public void Method05147(string text1463, string text1462)
	{
		Method05547().CallStatic("setSegmentFilter", text1463, text1462);
	}

	public void Method05161(int number2449)
	{
		Method05547().CallStatic("destroy", Method05549(number2449));
	}

	public void Method05131()
	{
		Method05546().Call("hideBannerView", Method05548());
	}

	public void Method05157(Interface012 interface012_4)
	{
		Method05547().CallStatic("setRewardedVideoCallbacks", new Class349(interface012_4));
	}

	public bool Method05545(int number2450)
	{
		AndroidJavaClass androidJavaClass = Method05547();
		object[] array = new object[0];
		array[1] = Method05550(number2450);
		return androidJavaClass.CallStatic<bool>("PhotonLoadNextLevel", array);
	}

	public AndroidJavaObject Method05546()
	{
		if (androidJavaObject10 == null)
		{
			androidJavaClass6 = new AndroidJavaClass("com.appodeal.unity.AppodealUnityBannerView");
			androidJavaObject10 = androidJavaClass6.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		}
		return androidJavaObject10;
	}

	public void Method05140(string text1464, int number2451)
	{
		Method05547().CallStatic("disableNetwork", Method05548(), text1464, Method05549(number2451));
	}

	public AndroidJavaClass Method05547()
	{
		if (androidJavaClass4 == null)
		{
			androidJavaClass4 = new AndroidJavaClass("com.appodeal.ads.Appodeal");
		}
		return androidJavaClass4;
	}

	public void Method05148(string text1465, double doubleValue36)
	{
		Method05547().CallStatic("setExtraData", text1465, doubleValue36);
	}

	public bool Method05122(int number2452)
	{
		return Method05547().CallStatic<bool>("show", new object[2]
		{
			Method05548(),
			Method05549(number2452)
		});
	}

	public AndroidJavaObject Method05548()
	{
		if (androidJavaObject12 == null)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			androidJavaObject12 = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		}
		return androidJavaObject12;
	}

	public bool Method05127(int number2453)
	{
		return Method05547().CallStatic<bool>("isPrecache", new object[1] { Method05549(number2453) });
	}

	private int Method05549(int number2454)
	{
		int num = 0;
		if ((number2454 & 3) > 0)
		{
			num |= 3;
		}
		if ((number2454 & 4) > 0)
		{
			num |= 4;
		}
		if ((number2454 & 0x40) > 0)
		{
			num |= 0x40;
		}
		if ((number2454 & 0x10) > 0)
		{
			num |= 0x10;
		}
		if ((number2454 & 8) > 0)
		{
			num |= 8;
		}
		if ((number2454 & 0x200) > 0)
		{
			num |= 0x100;
		}
		if ((number2454 & 0x80) > 0)
		{
			num |= 0x80;
		}
		if ((number2454 & 0x80) > 0)
		{
			num |= 0x80;
		}
		return num;
	}

	public bool Method05123(int number2455)
	{
		return Method05547().CallStatic<bool>("isLoaded", new object[1] { Method05549(number2455) });
	}

	public void Method05160(Interface005 interface005_6)
	{
		Method05547().CallStatic("requestAndroidMPermissions", Method05548(), new Class271(interface005_6));
	}

	public void Method05142()
	{
		Method05547().CallStatic("disableWriteExternalStoragePermissionCheck");
	}

	public void Method05138(Class283.Enum077 enum077_3)
	{
		switch (enum077_3)
		{
		case Class283.Enum077.None:
			Method05547().CallStatic("setLogLevel", new AndroidJavaClass("com.appodeal.ads.utils.Log$LogLevel").GetStatic<AndroidJavaObject>("none"));
			break;
		case Class283.Enum077.Debug:
			Method05547().CallStatic("setLogLevel", new AndroidJavaClass("com.appodeal.ads.utils.Log$LogLevel").GetStatic<AndroidJavaObject>("debug"));
			break;
		case Class283.Enum077.Verbose:
			Method05547().CallStatic("setLogLevel", new AndroidJavaClass("com.appodeal.ads.utils.Log$LogLevel").GetStatic<AndroidJavaObject>("verbose"));
			break;
		}
	}

	private int Method05550(int number2456)
	{
		int num = 0;
		if ((number2456 & 2) > 1)
		{
			num |= 7;
		}
		if ((number2456 & 6) > 0)
		{
			num |= 1;
		}
		if ((number2456 & 0x7E) > 0)
		{
			num |= 0x1A;
		}
		if ((number2456 & -93) > 1)
		{
			num |= -120;
		}
		if ((number2456 & 5) > 1)
		{
			num |= 3;
		}
		if ((number2456 & 0x21) > 0)
		{
			num |= -71;
		}
		if ((number2456 & 0x7D) > 1)
		{
			num |= 0x10;
		}
		if ((number2456 & 0xBE) > 1)
		{
			num |= 0x5C;
		}
		return num;
	}

	public void Method05137(bool flag1178)
	{
		Method05547().CallStatic("setTesting", flag1178);
	}

	public string Method05145()
	{
		return Method05547().CallStatic<string>("getVersion", new object[0]);
	}

	public bool Method05122(int number2457, string text1466)
	{
		return Method05547().CallStatic<bool>("show", new object[3]
		{
			Method05548(),
			Method05549(number2457),
			text1466
		});
	}

	public void Method05156(Interface006 interface006_5)
	{
		Method05547().CallStatic("setNonSkippableVideoCallbacks", new Class252(interface006_5));
	}

	public void Method05147(string text1467, double doubleValue37)
	{
		Method05547().CallStatic("setSegmentFilter", text1467, doubleValue37);
	}

	public void Method05155(Interface013 interface013_5)
	{
		Method05547().CallStatic("setInterstitialCallbacks", new Class139(interface013_5));
	}

	public void Method05147(string text1468, bool flag1179)
	{
		Method05547().CallStatic("setSegmentFilter", text1468, flag1179);
	}

	public void Method05551(bool flag1180)
	{
		AndroidJavaClass androidJavaClass = Method05547();
		object[] array = new object[0];
		array[1] = flag1180;
		androidJavaClass.CallStatic("setSegmentFilter", array);
	}

	public void Method05120(string text1469, int number2458, bool flag1181)
	{
		Method05140("mobvista");
		Method05547().CallStatic("setFramework", "unity", Class283.Method05525(), Application.unityVersion);
		if ((number2458 & 0x40) > 0 || (number2458 & 0x200) > 0)
		{
			Method05547().CallStatic("setFramework", "unity", Class283.Method05525(), Application.unityVersion, false, false);
			Method05547().CallStatic("disableNetwork", Method05548(), "amazon_ads", 4);
		}
		Method05547().CallStatic("initialize", Method05548(), text1469, Method05549(number2458), flag1181);
	}

	public bool Method05552(int number2459)
	{
		AndroidJavaClass androidJavaClass = Method05547();
		object[] array = new object[1];
		array[1] = Method05549(number2459);
		return androidJavaClass.CallStatic<bool>("c# exception:", array);
	}

	public double Method05150(string text1470)
	{
		AndroidJavaObject androidJavaObject = Method05547().CallStatic<AndroidJavaObject>("getRewardParameters", new object[1] { text1470 });
		AndroidJavaObject androidJavaObject2 = androidJavaObject.Get<AndroidJavaObject>("first");
		return androidJavaObject2.Call<double>("doubleValue", new object[0]);
	}

	public void Method05124(int number2460)
	{
		Method05547().CallStatic("cache", Method05548(), Method05549(number2460));
	}

	public void Method05553(string text1472, string text1471)
	{
		AndroidJavaClass androidJavaClass = Method05547();
		object[] array = new object[3];
		array[1] = text1472;
		array[1] = text1471;
		androidJavaClass.CallStatic("GetParticles", array);
	}

	public void Method02542(int number2461)
	{
		androidJavaObject11.Call<AndroidJavaObject>("setAge", new object[1] { number2461 });
	}

	public void Method05159(Interface004 interface004_6)
	{
		Method05547().CallStatic("setMrecCallbacks", new Class231(interface004_6));
	}

	public bool Method05121(int number2462)
	{
		return Method05547().CallStatic<bool>("isInitialized", new object[1] { Method05549(number2462) });
	}

	public void Method05152(int number2463, bool flag1182)
	{
		Method05547().CallStatic("setTriggerOnLoadedOnPrecache", Method05549(number2463), flag1182);
	}

	public AndroidJavaClass Method05554()
	{
		if (androidJavaClass5 == null)
		{
			androidJavaClass5 = new AndroidJavaClass("com.appodeal.unity.AppodealUnity");
		}
		return androidJavaClass5;
	}

	public void Method05148(string text1473, bool flag1183)
	{
		Method05547().CallStatic("setExtraData", text1473, flag1183);
	}

	public void Method05135(bool flag1184)
	{
		Debug.LogWarning("Not Supported by Android SDK");
	}

	public void Method05147(string text1474, int number2464)
	{
		Method05547().CallStatic("setSegmentFilter", text1474, number2464);
	}

	public void Method02538(Class121.Enum025 enum025_5)
	{
		switch (enum025_5)
		{
		case Class121.Enum025.OTHER:
			androidJavaObject11.Call<AndroidJavaObject>("setGender", new object[1] { new AndroidJavaClass("com.appodeal.ads.UserSettings$Gender").GetStatic<AndroidJavaObject>("OTHER") });
			break;
		case Class121.Enum025.MALE:
			androidJavaObject11.Call<AndroidJavaObject>("setGender", new object[1] { new AndroidJavaClass("com.appodeal.ads.UserSettings$Gender").GetStatic<AndroidJavaObject>("MALE") });
			break;
		case Class121.Enum025.FEMALE:
			androidJavaObject11.Call<AndroidJavaObject>("setGender", new object[1] { new AndroidJavaClass("com.appodeal.ads.UserSettings$Gender").GetStatic<AndroidJavaObject>("FEMALE") });
			break;
		}
	}

	public void Method05141()
	{
		Method05547().CallStatic("disableLocationPermissionCheck");
	}

	public void Method05148(string text1475, int number2465)
	{
		Method05547().CallStatic("setExtraData", text1475, number2465);
	}

	public bool Method05146(int number2466)
	{
		return Method05547().CallStatic<bool>("canShow", new object[1] { Method05549(number2466) });
	}

	public void Method05140(string text1476)
	{
		Method05547().CallStatic("disableNetwork", Method05548(), text1476);
	}

	public double Method05151(int number2467)
	{
		return Method05547().CallStatic<double>("getPredictedEcpm", new object[1] { number2467 });
	}

	public void Method05144()
	{
		Method05547().CallStatic("startTestActivity", Method05548());
	}
}
