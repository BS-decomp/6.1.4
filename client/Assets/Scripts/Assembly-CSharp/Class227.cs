using System;
using UnityEngine;

public class Class227
{
	[Attribute002(typeof(Delegate029))]
	private static int Method04573(IntPtr intPtr973)
	{
		try
		{
			Class334 class334_837 = Class314.Method01031().Method00589(intPtr973);
			AnimationCurve animationCurve = (AnimationCurve)class334_837.Method06511(intPtr973, 1);
			animationCurve.keys = (Keyframe[])class334_837.Method02215(intPtr973, 2, typeof(Keyframe[]));
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr973, "c# exception:" + ex);
		}
		return 0;
	}

	private static int Method04574(IntPtr intPtr974)
	{
		try
		{
			Class334 class334_838 = Class314.Method01033().Method05993(intPtr974);
			AnimationCurve animationCurve = (AnimationCurve)class334_838.Method06511(intPtr974, 0);
			class334_838.Method03480(intPtr974, animationCurve.preWrapMode);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr974, "#{0:00}{1}{2}" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04575(IntPtr intPtr975)
	{
		try
		{
			Class334 class334_839 = Class314.Method01031().Method00589(intPtr975);
			AnimationCurve animationCurve = (AnimationCurve)class334_839.Method06511(intPtr975, 1);
			WrapMode wrapMode1;
			class334_839.Method00607(intPtr975, 2, out wrapMode1);
			animationCurve.preWrapMode = wrapMode1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr975, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04576(IntPtr intPtr976)
	{
		try
		{
			Class334 class334_840 = Class314.Method01031().Method00589(intPtr976);
			AnimationCurve animationCurve = (AnimationCurve)class334_840.Method06511(intPtr976, 1);
			int index = Class383.Method07515(intPtr976, 2);
			animationCurve.RemoveKey(index);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr976, "c# exception:" + ex);
		}
	}

	private static int Method04577(IntPtr intPtr977)
	{
		try
		{
			Class334 class334_841 = Class314.Method01031().Method05992(intPtr977);
			float timeStart = (float)Class383.Method07594(intPtr977, 1);
			float valueStart = (float)Class383.Method07594(intPtr977, 4);
			float timeEnd = (float)Class383.Method07594(intPtr977, 6);
			float valueEnd = (float)Class383.Method07594(intPtr977, 1);
			AnimationCurve animationCurve6 = AnimationCurve.EaseInOut(timeStart, valueStart, timeEnd, valueEnd);
			class334_841.Method03480(intPtr977, animationCurve6);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr977, "session" + ex);
		}
	}

	private static int Method04578(IntPtr intPtr978)
	{
		try
		{
			Class334 class334_842 = Class314.Method01031().Method00589(intPtr978);
			AnimationCurve animationCurve = (AnimationCurve)class334_842.Method06511(intPtr978, 0);
			animationCurve.keys = (Keyframe[])class334_842.Method02215(intPtr978, 1, typeof(Keyframe[]));
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr978, "D2" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	public static int Method00275(IntPtr intPtr979)
	{
		try
		{
			Class334 class334_843 = Class314.Method01031().Method00589(intPtr979);
			if (class334_843.Method06490<AnimationCurve>(intPtr979, 1) && Class383.Method07632(intPtr979, 2) == Enum082.LUA_TNUMBER)
			{
				AnimationCurve animationCurve = (AnimationCurve)class334_843.Method06511(intPtr979, 1);
				int index = Class383.Method07515(intPtr979, 2);
				Class383.Method07606(intPtr979, true);
				class334_843.Method03480(intPtr979, animationCurve[index]);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr979, "c# exception:" + ex);
		}
		Class383.Method07606(intPtr979, false);
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04579(IntPtr intPtr980)
	{
		try
		{
			Class334 class334_844 = Class314.Method01031().Method00589(intPtr980);
			AnimationCurve animationCurve = (AnimationCurve)class334_844.Method06511(intPtr980, 1);
			class334_844.Method03480(intPtr980, animationCurve.postWrapMode);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr980, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04580(IntPtr intPtr981)
	{
		try
		{
			Class334 class334_845 = Class314.Method01031().Method00589(intPtr981);
			AnimationCurve animationCurve = (AnimationCurve)class334_845.Method06511(intPtr981, 1);
			int index = Class383.Method07515(intPtr981, 2);
			Keyframe keyframe18;
			class334_845.Method00607(intPtr981, 3, out keyframe18);
			int number3478 = animationCurve.MoveKey(index, keyframe18);
			Class383.Method07616(intPtr981, number3478);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr981, "c# exception:" + ex);
		}
	}

	private static int Method04581(IntPtr intPtr982)
	{
		try
		{
			Class334 class334_846 = Class314.Method01033().Method05993(intPtr982);
			AnimationCurve animationCurve = (AnimationCurve)class334_846.Method06494(intPtr982, 1);
			int num = Class383.Method07605(intPtr982);
			if (num == 0 && Class383.Method07632(intPtr982, 8) == Enum082.LUA_TUSERDATA && Class383.Method07632(intPtr982, 7) == Enum082.LUA_TTHREAD)
			{
				float time = (float)Class383.Method07594(intPtr982, 7);
				float value = (float)Class383.Method07594(intPtr982, 1);
				int number3479 = animationCurve.AddKey(time, value);
				Class383.Method07616(intPtr982, number3479);
				return 1;
			}
			if (num == 3 && class334_846.Method06490<Keyframe>(intPtr982, 0))
			{
				Keyframe keyframe19;
				class334_846.Method00607(intPtr982, 5, out keyframe19);
				int iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = animationCurve.AddKey(keyframe19);
				Class383.Method07616(intPtr982, iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr982, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr982, "bP4SO7UBlIYgK9hwK5BK5ftO");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04582(IntPtr intPtr983)
	{
		try
		{
			Class334 class334_847 = Class314.Method01031().Method00589(intPtr983);
			AnimationCurve animationCurve = (AnimationCurve)class334_847.Method06511(intPtr983, 1);
			class334_847.Method03480(intPtr983, animationCurve.preWrapMode);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr983, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04583(IntPtr intPtr984)
	{
		try
		{
			Class334 class334_848 = Class314.Method01031().Method00589(intPtr984);
			float timeStart = (float)Class383.Method07594(intPtr984, 1);
			float valueStart = (float)Class383.Method07594(intPtr984, 2);
			float timeEnd = (float)Class383.Method07594(intPtr984, 3);
			float valueEnd = (float)Class383.Method07594(intPtr984, 4);
			AnimationCurve animationCurve7 = AnimationCurve.EaseInOut(timeStart, valueStart, timeEnd, valueEnd);
			class334_848.Method03480(intPtr984, animationCurve7);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr984, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04584(IntPtr intPtr985)
	{
		try
		{
			Class334 class334_849 = Class314.Method01031().Method00589(intPtr985);
			float timeStart = (float)Class383.Method07594(intPtr985, 1);
			float valueStart = (float)Class383.Method07594(intPtr985, 2);
			float timeEnd = (float)Class383.Method07594(intPtr985, 3);
			float valueEnd = (float)Class383.Method07594(intPtr985, 4);
			AnimationCurve animationCurve8 = AnimationCurve.Linear(timeStart, valueStart, timeEnd, valueEnd);
			class334_849.Method03480(intPtr985, animationCurve8);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr985, "c# exception:" + ex);
		}
	}

	private static int Method04585(IntPtr intPtr986)
	{
		try
		{
			Class334 class334_850 = Class314.Method01031().Method05992(intPtr986);
			float timeStart = (float)Class383.Method07594(intPtr986, 1);
			float valueStart = (float)Class383.Method07594(intPtr986, 6);
			float timeEnd = (float)Class383.Method07594(intPtr986, 2);
			float valueEnd = (float)Class383.Method07594(intPtr986, 6);
			AnimationCurve animationCurve9 = AnimationCurve.Linear(timeStart, valueStart, timeEnd, valueEnd);
			class334_850.Method03480(intPtr986, animationCurve9);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr986, "invalid arguments to UnityEngine.Component.GetComponents!" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04586(IntPtr intPtr987)
	{
		try
		{
			Class334 class334_851 = Class314.Method01031().Method00589(intPtr987);
			AnimationCurve animationCurve = (AnimationCurve)class334_851.Method06511(intPtr987, 1);
			float time = (float)Class383.Method07594(intPtr987, 2);
			float num = animationCurve.Evaluate(time);
			Class383.Method07512(intPtr987, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr987, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04587(IntPtr intPtr988)
	{
		try
		{
			Class334 class334_852 = Class314.Method01031().Method00589(intPtr988);
			AnimationCurve animationCurve = (AnimationCurve)class334_852.Method06511(intPtr988, 1);
			int num = Class383.Method07605(intPtr988);
			if (num == 3 && Class383.Method07632(intPtr988, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr988, 3) == Enum082.LUA_TNUMBER)
			{
				float time = (float)Class383.Method07594(intPtr988, 2);
				float value = (float)Class383.Method07594(intPtr988, 3);
				int number3480 = animationCurve.AddKey(time, value);
				Class383.Method07616(intPtr988, number3480);
				return 1;
			}
			if (num == 2 && class334_852.Method06490<Keyframe>(intPtr988, 2))
			{
				Keyframe keyframe20;
				class334_852.Method00607(intPtr988, 2, out keyframe20);
				int iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = animationCurve.AddKey(keyframe20);
				Class383.Method07616(intPtr988, iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr988, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr988, "invalid arguments to UnityEngine.AnimationCurve.AddKey!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr989)
	{
		try
		{
			Class334 class334_853 = Class314.Method01031().Method00589(intPtr989);
			if (Class383.Method07605(intPtr989) >= 1 && (Class383.Method07632(intPtr989, 2) == Enum082.LUA_TNONE || class334_853.Method06490<Keyframe>(intPtr989, 2)))
			{
				Keyframe[] keys = class334_853.Method06507<Keyframe>(intPtr989, 2);
				AnimationCurve animationCurve10 = new AnimationCurve(keys);
				class334_853.Method03480(intPtr989, animationCurve10);
				return 1;
			}
			if (Class383.Method07605(intPtr989) == 1)
			{
				AnimationCurve iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2 = new AnimationCurve();
				class334_853.Method03480(intPtr989, iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr989, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr989, "invalid arguments to UnityEngine.AnimationCurve constructor!");
	}

	public static void Method00262(IntPtr intPtr990)
	{
		Class334 class334_854 = Class314.Method01031().Method00589(intPtr990);
		Type typeFromHandle = typeof(AnimationCurve);
		Class089.Method02098(typeFromHandle, intPtr990, class334_854, 0, 5, 4, 3);
		Class089.Method02101(intPtr990, -3, "Evaluate", Method04586);
		Class089.Method02101(intPtr990, -3, "AddKey", Method04587);
		Class089.Method02101(intPtr990, -3, "MoveKey", Method04580);
		Class089.Method02101(intPtr990, -3, "RemoveKey", Method04576);
		Class089.Method02101(intPtr990, -3, "SmoothTangents", Method04591);
		Class089.Method02101(intPtr990, -2, "keys", Method04588);
		Class089.Method02101(intPtr990, -2, "length", Method04589);
		Class089.Method02101(intPtr990, -2, "preWrapMode", Method04582);
		Class089.Method02101(intPtr990, -2, "postWrapMode", Method04579);
		Class089.Method02101(intPtr990, -1, "keys", Method04573);
		Class089.Method02101(intPtr990, -1, "preWrapMode", Method04575);
		Class089.Method02101(intPtr990, -1, "postWrapMode", Method04590);
		Class089.Method02100(typeFromHandle, intPtr990, class334_854, Method00275, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr990, Method00271, 3, 0, 0);
		Class089.Method02101(intPtr990, -4, "Linear", Method04584);
		Class089.Method02101(intPtr990, -4, "EaseInOut", Method04583);
		Class089.Method02105(typeFromHandle, intPtr990, class334_854);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04588(IntPtr intPtr991)
	{
		try
		{
			Class334 class334_855 = Class314.Method01031().Method00589(intPtr991);
			AnimationCurve animationCurve = (AnimationCurve)class334_855.Method06511(intPtr991, 1);
			class334_855.Method03480(intPtr991, animationCurve.keys);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr991, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04589(IntPtr intPtr992)
	{
		try
		{
			Class334 class334_856 = Class314.Method01031().Method00589(intPtr992);
			AnimationCurve animationCurve = (AnimationCurve)class334_856.Method06511(intPtr992, 1);
			Class383.Method07616(intPtr992, animationCurve.length);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr992, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04590(IntPtr intPtr993)
	{
		try
		{
			Class334 class334_857 = Class314.Method01031().Method00589(intPtr993);
			AnimationCurve animationCurve = (AnimationCurve)class334_857.Method06511(intPtr993, 1);
			WrapMode wrapMode2;
			class334_857.Method00607(intPtr993, 2, out wrapMode2);
			animationCurve.postWrapMode = wrapMode2;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr993, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04591(IntPtr intPtr994)
	{
		try
		{
			Class334 class334_858 = Class314.Method01031().Method00589(intPtr994);
			AnimationCurve animationCurve = (AnimationCurve)class334_858.Method06511(intPtr994, 1);
			int index = Class383.Method07515(intPtr994, 2);
			float weight = (float)Class383.Method07594(intPtr994, 3);
			animationCurve.SmoothTangents(index, weight);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr994, "c# exception:" + ex);
		}
	}
}
