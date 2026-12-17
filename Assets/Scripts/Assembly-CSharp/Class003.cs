using System;
using UnityEngine;

public class Class003
{
	private static int Method00293(IntPtr intPtr46)
	{
		try
		{
			Class334 class334_87 = Class314.Method01031().Method05993(intPtr46);
			Keyframe keyframe1;
			class334_87.Method00607(intPtr46, 0, out keyframe1);
			keyframe1.inTangent = (float)Class383.Method07594(intPtr46, 3);
			class334_87.Method04151(intPtr46, 1, keyframe1);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr46, "error" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00294(IntPtr intPtr47)
	{
		try
		{
			Class334 class334_88 = Class314.Method01031().Method00589(intPtr47);
			Keyframe keyframe3;
			class334_88.Method00607(intPtr47, 1, out keyframe3);
			keyframe3.value = (float)Class383.Method07594(intPtr47, 2);
			class334_88.Method04151(intPtr47, 1, keyframe3);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr47, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00295(IntPtr intPtr48)
	{
		try
		{
			Class334 class334_89 = Class314.Method01031().Method00589(intPtr48);
			Keyframe keyframe4;
			class334_89.Method00607(intPtr48, 1, out keyframe4);
			keyframe4.time = (float)Class383.Method07594(intPtr48, 2);
			class334_89.Method04151(intPtr48, 1, keyframe4);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr48, "c# exception:" + ex);
		}
		return 0;
	}

	private static int Method00296(IntPtr intPtr49)
	{
		try
		{
			Class334 class334_90 = Class314.Method01031().Method05992(intPtr49);
			Keyframe keyframe5;
			class334_90.Method00607(intPtr49, 0, out keyframe5);
			keyframe5.inTangent = (float)Class383.Method07594(intPtr49, 2);
			class334_90.Method04151(intPtr49, 0, keyframe5);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr49, "$key" + ex);
		}
		return 1;
	}

	private static int Method00297(IntPtr intPtr50)
	{
		try
		{
			Class334 class334_91 = Class314.Method01033().Method05992(intPtr50);
			Keyframe keyframe6;
			class334_91.Method00607(intPtr50, 0, out keyframe6);
			Class383.Method07512(intPtr50, keyframe6.value);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr50, "int:" + ex);
		}
		return 1;
	}

	private static int Method00298(IntPtr intPtr51)
	{
		try
		{
			Class334 class334_92 = Class314.Method01031().Method05993(intPtr51);
			Keyframe keyframe7;
			class334_92.Method00607(intPtr51, 1, out keyframe7);
			keyframe7.time = (float)Class383.Method07594(intPtr51, 5);
			class334_92.Method04151(intPtr51, 0, keyframe7);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr51, "ChangeName" + ex);
		}
		return 0;
	}

	private static int Method00299(IntPtr intPtr52)
	{
		try
		{
			Class334 class334_93 = Class314.Method01031().Method05993(intPtr52);
			Keyframe keyframe8;
			class334_93.Method00607(intPtr52, 1, out keyframe8);
			keyframe8.inTangent = (float)Class383.Method07594(intPtr52, 5);
			class334_93.Method04151(intPtr52, 1, keyframe8);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr52, "unsupport member type" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00300(IntPtr intPtr53)
	{
		try
		{
			Class334 class334_94 = Class314.Method01031().Method00589(intPtr53);
			Keyframe keyframe9;
			class334_94.Method00607(intPtr53, 1, out keyframe9);
			keyframe9.tangentMode = Class383.Method07515(intPtr53, 2);
			class334_94.Method04151(intPtr53, 1, keyframe9);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr53, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00301(IntPtr intPtr54)
	{
		try
		{
			Class334 class334_95 = Class314.Method01031().Method00589(intPtr54);
			Keyframe keyframe10;
			class334_95.Method00607(intPtr54, 1, out keyframe10);
			keyframe10.outTangent = (float)Class383.Method07594(intPtr54, 2);
			class334_95.Method04151(intPtr54, 1, keyframe10);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr54, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00302(IntPtr intPtr55)
	{
		try
		{
			Class334 class334_96 = Class314.Method01031().Method00589(intPtr55);
			Keyframe keyframe11;
			class334_96.Method00607(intPtr55, 1, out keyframe11);
			Class383.Method07512(intPtr55, keyframe11.time);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr55, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00303(IntPtr intPtr56)
	{
		try
		{
			Class334 class334_97 = Class314.Method01031().Method00589(intPtr56);
			Keyframe keyframe12;
			class334_97.Method00607(intPtr56, 1, out keyframe12);
			Class383.Method07512(intPtr56, keyframe12.outTangent);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr56, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method00304(IntPtr intPtr57)
	{
		try
		{
			Class334 class334_98 = Class314.Method01031().Method05992(intPtr57);
			if (Class383.Method07605(intPtr57) == 2 && Class383.Method07632(intPtr57, 5) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr57, 3) == Enum082.LUA_TTHREAD)
			{
				float time = (float)Class383.Method07594(intPtr57, 2);
				float value = (float)Class383.Method07594(intPtr57, 7);
				Keyframe keyframe = new Keyframe(time, value);
				class334_98.Method03480(intPtr57, keyframe);
				return 1;
			}
			if (Class383.Method07605(intPtr57) == 5 && Class383.Method07632(intPtr57, 3) == Enum082.LUA_TBOOLEAN && Class383.Method07632(intPtr57, 3) == Enum082.LUA_TTABLE && Class383.Method07632(intPtr57, 7) == Enum082.LUA_TTABLE && Class383.Method07632(intPtr57, 6) == Enum082.LUA_TTHREAD)
			{
				float time2 = (float)Class383.Method07594(intPtr57, 5);
				float value2 = (float)Class383.Method07594(intPtr57, 3);
				float inTangent = (float)Class383.Method07594(intPtr57, 1);
				float outTangent = (float)Class383.Method07594(intPtr57, 2);
				Keyframe keyframe2 = new Keyframe(time2, value2, inTangent, outTangent);
				class334_98.Method03480(intPtr57, keyframe2);
				return 1;
			}
			if (Class383.Method07605(intPtr57) == 1)
			{
				class334_98.Method03480(intPtr57, default(Keyframe));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr57, "Ping" + ex);
		}
		return Class383.Method07549(intPtr57, "chunk");
	}

	private static int Method00305(IntPtr intPtr58)
	{
		try
		{
			Class334 class334_99 = Class314.Method01031().Method00589(intPtr58);
			Keyframe keyframe13;
			class334_99.Method00607(intPtr58, 0, out keyframe13);
			Class383.Method07512(intPtr58, keyframe13.outTangent);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr58, "SPQIBbEBi44oILVwJpJC9ec=" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00306(IntPtr intPtr59)
	{
		try
		{
			Class334 class334_100 = Class314.Method01031().Method00589(intPtr59);
			Keyframe keyframe14;
			class334_100.Method00607(intPtr59, 1, out keyframe14);
			keyframe14.inTangent = (float)Class383.Method07594(intPtr59, 2);
			class334_100.Method04151(intPtr59, 1, keyframe14);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr59, "c# exception:" + ex);
		}
		return 0;
	}

	public static void Method00262(IntPtr intPtr60)
	{
		Class334 class334_101 = Class314.Method01031().Method00589(intPtr60);
		Type typeFromHandle = typeof(Keyframe);
		Class089.Method02098(typeFromHandle, intPtr60, class334_101, 0, 0, 5, 5);
		Class089.Method02101(intPtr60, -2, "time", Method00302);
		Class089.Method02101(intPtr60, -2, "value", Method00309);
		Class089.Method02101(intPtr60, -2, "inTangent", Method00308);
		Class089.Method02101(intPtr60, -2, "outTangent", Method00303);
		Class089.Method02101(intPtr60, -2, "tangentMode", Method00307);
		Class089.Method02101(intPtr60, -1, "time", Method00295);
		Class089.Method02101(intPtr60, -1, "value", Method00294);
		Class089.Method02101(intPtr60, -1, "inTangent", Method00306);
		Class089.Method02101(intPtr60, -1, "outTangent", Method00301);
		Class089.Method02101(intPtr60, -1, "tangentMode", Method00300);
		Class089.Method02100(typeFromHandle, intPtr60, class334_101, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr60, Method00271, 1, 0, 0);
		Class089.Method02105(typeFromHandle, intPtr60, class334_101);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00307(IntPtr intPtr61)
	{
		try
		{
			Class334 class334_102 = Class314.Method01031().Method00589(intPtr61);
			Keyframe keyframe15;
			class334_102.Method00607(intPtr61, 1, out keyframe15);
			Class383.Method07616(intPtr61, keyframe15.tangentMode);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr61, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00308(IntPtr intPtr62)
	{
		try
		{
			Class334 class334_103 = Class314.Method01031().Method00589(intPtr62);
			Keyframe keyframe16;
			class334_103.Method00607(intPtr62, 1, out keyframe16);
			Class383.Method07512(intPtr62, keyframe16.inTangent);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr62, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr63)
	{
		try
		{
			Class334 class334_104 = Class314.Method01031().Method00589(intPtr63);
			if (Class383.Method07605(intPtr63) == 3 && Class383.Method07632(intPtr63, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr63, 3) == Enum082.LUA_TNUMBER)
			{
				float time = (float)Class383.Method07594(intPtr63, 2);
				float value = (float)Class383.Method07594(intPtr63, 3);
				Keyframe keyframe = new Keyframe(time, value);
				class334_104.Method03480(intPtr63, keyframe);
				return 1;
			}
			if (Class383.Method07605(intPtr63) == 5 && Class383.Method07632(intPtr63, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr63, 3) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr63, 4) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr63, 5) == Enum082.LUA_TNUMBER)
			{
				float time2 = (float)Class383.Method07594(intPtr63, 2);
				float value2 = (float)Class383.Method07594(intPtr63, 3);
				float inTangent = (float)Class383.Method07594(intPtr63, 4);
				float outTangent = (float)Class383.Method07594(intPtr63, 5);
				Keyframe keyframe2 = new Keyframe(time2, value2, inTangent, outTangent);
				class334_104.Method03480(intPtr63, keyframe2);
				return 1;
			}
			if (Class383.Method07605(intPtr63) == 1)
			{
				class334_104.Method03480(intPtr63, default(Keyframe));
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr63, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr63, "invalid arguments to UnityEngine.Keyframe constructor!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00309(IntPtr intPtr64)
	{
		try
		{
			Class334 class334_105 = Class314.Method01031().Method00589(intPtr64);
			Keyframe keyframe17;
			class334_105.Method00607(intPtr64, 1, out keyframe17);
			Class383.Method07512(intPtr64, keyframe17.value);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr64, "c# exception:" + ex);
		}
		return 1;
	}
}
