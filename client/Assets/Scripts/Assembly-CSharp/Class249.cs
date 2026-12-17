using System;
using UnityEngine;

public class Class249
{
	private static int Method04995(IntPtr intPtr1002)
	{
		try
		{
			Class383.Method07616(intPtr1002, Time.frameCount);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1002, "Call to Appodeal.setGender on not supported platform" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr1003)
	{
		try
		{
			Class334 class334_861 = Class314.Method01031().Method00589(intPtr1003);
			if (Class383.Method07605(intPtr1003) == 1)
			{
				Time time1 = new Time();
				class334_861.Method03480(intPtr1003, time1);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1003, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr1003, "invalid arguments to UnityEngine.Time constructor!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04996(IntPtr intPtr1004)
	{
		try
		{
			Class383.Method07512(intPtr1004, Time.deltaTime);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1004, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method04997(IntPtr intPtr1005)
	{
		try
		{
			Class383.Method07512(intPtr1005, Time.fixedDeltaTime);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1005, "l" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04998(IntPtr intPtr1006)
	{
		try
		{
			Time.captureFramerate = Class383.Method07515(intPtr1006, 1);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1006, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04999(IntPtr intPtr1007)
	{
		try
		{
			Class383.Method07616(intPtr1007, Time.renderedFrameCount);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1007, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05000(IntPtr intPtr1008)
	{
		try
		{
			Class383.Method07616(intPtr1008, Time.frameCount);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1008, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05001(IntPtr intPtr1009)
	{
		try
		{
			Time.timeScale = (float)Class383.Method07594(intPtr1009, 1);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1009, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05002(IntPtr intPtr1010)
	{
		try
		{
			Class383.Method07512(intPtr1010, Time.unscaledDeltaTime);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1010, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05003(IntPtr intPtr1011)
	{
		try
		{
			Class383.Method07512(intPtr1011, Time.fixedTime);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1011, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method05004(IntPtr intPtr1012)
	{
		try
		{
			Class383.Method07512(intPtr1012, Time.maximumDeltaTime);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1012, "/" + ex);
		}
		return 0;
	}

	private static int Method05005(IntPtr intPtr1013)
	{
		try
		{
			Class383.Method07616(intPtr1013, Time.renderedFrameCount);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1013, "[@]" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05006(IntPtr intPtr1014)
	{
		try
		{
			Time.fixedDeltaTime = (float)Class383.Method07594(intPtr1014, 1);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1014, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05007(IntPtr intPtr1015)
	{
		try
		{
			Class383.Method07512(intPtr1015, Time.fixedDeltaTime);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1015, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05008(IntPtr intPtr1016)
	{
		try
		{
			Class383.Method07616(intPtr1016, Time.captureFramerate);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1016, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05009(IntPtr intPtr1017)
	{
		try
		{
			Class383.Method07512(intPtr1017, Time.realtimeSinceStartup);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1017, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05010(IntPtr intPtr1018)
	{
		try
		{
			Class383.Method07512(intPtr1018, Time.unscaledTime);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1018, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05011(IntPtr intPtr1019)
	{
		try
		{
			Class383.Method07512(intPtr1019, Time.timeScale);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1019, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method05012(IntPtr intPtr1020)
	{
		try
		{
			Class383.Method07512(intPtr1020, Time.unscaledTime);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1020, "Region" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00302(IntPtr intPtr1021)
	{
		try
		{
			Class383.Method07512(intPtr1021, Time.time);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1021, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05013(IntPtr intPtr1022)
	{
		try
		{
			Class383.Method07512(intPtr1022, Time.smoothDeltaTime);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1022, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05014(IntPtr intPtr1023)
	{
		try
		{
			Class383.Method07512(intPtr1023, Time.maximumDeltaTime);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1023, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05015(IntPtr intPtr1024)
	{
		try
		{
			Class383.Method07512(intPtr1024, Time.timeSinceLevelLoad);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1024, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05016(IntPtr intPtr1025)
	{
		try
		{
			Time.maximumDeltaTime = (float)Class383.Method07594(intPtr1025, 1);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1025, "c# exception:" + ex);
		}
		return 0;
	}

	public static void Method00262(IntPtr intPtr1026)
	{
		Class334 class334_862 = Class314.Method01031().Method00589(intPtr1026);
		Type typeFromHandle = typeof(Time);
		Class089.Method02098(typeFromHandle, intPtr1026, class334_862, 0, 0, 0, 0);
		Class089.Method02100(typeFromHandle, intPtr1026, class334_862, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr1026, Method00271, 1, 14, 4);
		Class089.Method02101(intPtr1026, -2, "time", Method00302);
		Class089.Method02101(intPtr1026, -2, "timeSinceLevelLoad", Method05015);
		Class089.Method02101(intPtr1026, -2, "deltaTime", Method04996);
		Class089.Method02101(intPtr1026, -2, "fixedTime", Method05003);
		Class089.Method02101(intPtr1026, -2, "unscaledTime", Method05010);
		Class089.Method02101(intPtr1026, -2, "unscaledDeltaTime", Method05002);
		Class089.Method02101(intPtr1026, -2, "fixedDeltaTime", Method05007);
		Class089.Method02101(intPtr1026, -2, "maximumDeltaTime", Method05014);
		Class089.Method02101(intPtr1026, -2, "smoothDeltaTime", Method05013);
		Class089.Method02101(intPtr1026, -2, "timeScale", Method05011);
		Class089.Method02101(intPtr1026, -2, "frameCount", Method05000);
		Class089.Method02101(intPtr1026, -2, "renderedFrameCount", Method04999);
		Class089.Method02101(intPtr1026, -2, "realtimeSinceStartup", Method05009);
		Class089.Method02101(intPtr1026, -2, "captureFramerate", Method05008);
		Class089.Method02101(intPtr1026, -1, "fixedDeltaTime", Method05006);
		Class089.Method02101(intPtr1026, -1, "maximumDeltaTime", Method05016);
		Class089.Method02101(intPtr1026, -1, "timeScale", Method05001);
		Class089.Method02101(intPtr1026, -1, "captureFramerate", Method04998);
		Class089.Method02105(typeFromHandle, intPtr1026, class334_862);
	}
}
