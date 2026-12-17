using System;
using UnityEngine;

public class Class291
{
	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr1029)
	{
		try
		{
			Class334 class334_863 = Class314.Method01031().Method00589(intPtr1029);
			if (Class383.Method07605(intPtr1029) == 1)
			{
				AnimationClip animationClip1 = new AnimationClip();
				class334_863.Method03480(intPtr1029, animationClip1);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1029, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr1029, "invalid arguments to UnityEngine.AnimationClip constructor!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05594(IntPtr intPtr1030)
	{
		try
		{
			Class334 class334_864 = Class314.Method01031().Method00589(intPtr1030);
			AnimationClip animationClip = (AnimationClip)class334_864.Method06511(intPtr1030, 1);
			Class383.Method07512(intPtr1030, animationClip.frameRate);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1030, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method05595(IntPtr intPtr1031)
	{
		try
		{
			Class334 class334_865 = Class314.Method01031().Method05993(intPtr1031);
			AnimationClip animationClip = (AnimationClip)class334_865.Method06494(intPtr1031, 0);
			animationClip.EnsureQuaternionContinuity();
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1031, "Jump" + ex);
		}
	}

	private static int Method05596(IntPtr intPtr1032)
	{
		try
		{
			Class334 class334_866 = Class314.Method01033().Method00589(intPtr1032);
			AnimationClip animationClip = (AnimationClip)class334_866.Method06494(intPtr1032, 0);
			animationClip.EnsureQuaternionContinuity();
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1032, "__mul" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05597(IntPtr intPtr1033)
	{
		try
		{
			Class334 class334_867 = Class314.Method01031().Method00589(intPtr1033);
			AnimationClip animationClip = (AnimationClip)class334_867.Method06511(intPtr1033, 1);
			class334_867.Method03480(intPtr1033, animationClip.wrapMode);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1033, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05598(IntPtr intPtr1034)
	{
		try
		{
			Class334 class334_868 = Class314.Method01031().Method00589(intPtr1034);
			AnimationClip animationClip = (AnimationClip)class334_868.Method06511(intPtr1034, 1);
			string relativePath = Class383.Method07607(intPtr1034, 2);
			Type type = (Type)class334_868.Method02215(intPtr1034, 3, typeof(Type));
			string propertyName = Class383.Method07607(intPtr1034, 4);
			AnimationCurve curve = (AnimationCurve)class334_868.Method02215(intPtr1034, 5, typeof(AnimationCurve));
			animationClip.SetCurve(relativePath, type, propertyName, curve);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1034, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04589(IntPtr intPtr1035)
	{
		try
		{
			Class334 class334_869 = Class314.Method01031().Method00589(intPtr1035);
			AnimationClip animationClip = (AnimationClip)class334_869.Method06511(intPtr1035, 1);
			Class383.Method07512(intPtr1035, animationClip.length);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1035, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04361(IntPtr intPtr1036)
	{
		try
		{
			Class334 class334_870 = Class314.Method01031().Method00589(intPtr1036);
			AnimationClip animationClip = (AnimationClip)class334_870.Method06511(intPtr1036, 1);
			class334_870.Method06518(intPtr1036, animationClip.localBounds);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1036, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method05599(IntPtr intPtr1037)
	{
		try
		{
			Class334 class334_871 = Class314.Method01033().Method05993(intPtr1037);
			AnimationClip animationClip = (AnimationClip)class334_871.Method06494(intPtr1037, 1);
			string relativePath = Class383.Method07607(intPtr1037, 3);
			Type type = (Type)class334_871.Method02215(intPtr1037, 3, typeof(Type));
			string propertyName = Class383.Method07607(intPtr1037, 8);
			AnimationCurve curve = (AnimationCurve)class334_871.Method02215(intPtr1037, 8, typeof(AnimationCurve));
			animationClip.SetCurve(relativePath, type, propertyName, curve);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1037, "invalid arguments to UnityEngine.Object.DestroyObject!" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05600(IntPtr intPtr1038)
	{
		try
		{
			Class334 class334_872 = Class314.Method01031().Method00589(intPtr1038);
			AnimationClip animationClip = (AnimationClip)class334_872.Method06511(intPtr1038, 1);
			animationClip.frameRate = (float)Class383.Method07594(intPtr1038, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1038, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05601(IntPtr intPtr1039)
	{
		try
		{
			Class334 class334_873 = Class314.Method01031().Method00589(intPtr1039);
			AnimationClip animationClip = (AnimationClip)class334_873.Method06511(intPtr1039, 1);
			WrapMode wrapMode3;
			class334_873.Method00607(intPtr1039, 2, out wrapMode3);
			animationClip.wrapMode = wrapMode3;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1039, "c# exception:" + ex);
		}
		return 0;
	}

	public static void Method00262(IntPtr intPtr1040)
	{
		Class334 class334_874 = Class314.Method01031().Method00589(intPtr1040);
		Type typeFromHandle = typeof(AnimationClip);
		Class089.Method02098(typeFromHandle, intPtr1040, class334_874, 0, 4, 4, 3);
		Class089.Method02101(intPtr1040, -3, "SetCurve", Method05598);
		Class089.Method02101(intPtr1040, -3, "EnsureQuaternionContinuity", Method05604);
		Class089.Method02101(intPtr1040, -3, "ClearCurves", Method05605);
		Class089.Method02101(intPtr1040, -3, "AddEvent", Method05602);
		Class089.Method02101(intPtr1040, -2, "length", Method04589);
		Class089.Method02101(intPtr1040, -2, "frameRate", Method05594);
		Class089.Method02101(intPtr1040, -2, "wrapMode", Method05597);
		Class089.Method02101(intPtr1040, -2, "localBounds", Method04361);
		Class089.Method02101(intPtr1040, -1, "frameRate", Method05600);
		Class089.Method02101(intPtr1040, -1, "wrapMode", Method05601);
		Class089.Method02101(intPtr1040, -1, "localBounds", Method04351);
		Class089.Method02100(typeFromHandle, intPtr1040, class334_874, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr1040, Method00271, 1, 0, 0);
		Class089.Method02105(typeFromHandle, intPtr1040, class334_874);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05602(IntPtr intPtr1041)
	{
		try
		{
			Class334 class334_875 = Class314.Method01031().Method00589(intPtr1041);
			AnimationClip animationClip = (AnimationClip)class334_875.Method06511(intPtr1041, 1);
			AnimationEvent evt = (AnimationEvent)class334_875.Method02215(intPtr1041, 2, typeof(AnimationEvent));
			animationClip.AddEvent(evt);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1041, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04351(IntPtr intPtr1042)
	{
		try
		{
			Class334 class334_876 = Class314.Method01031().Method00589(intPtr1042);
			AnimationClip animationClip = (AnimationClip)class334_876.Method06511(intPtr1042, 1);
			Bounds bounds56;
			class334_876.Method00607(intPtr1042, 2, out bounds56);
			animationClip.localBounds = bounds56;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1042, "c# exception:" + ex);
		}
		return 0;
	}

	private static int Method05603(IntPtr intPtr1043)
	{
		try
		{
			Class334 class334_877 = Class314.Method01031().Method05993(intPtr1043);
			AnimationClip animationClip = (AnimationClip)class334_877.Method06494(intPtr1043, 1);
			Bounds bounds57;
			class334_877.Method00607(intPtr1043, 4, out bounds57);
			animationClip.localBounds = bounds57;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1043, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05604(IntPtr intPtr1044)
	{
		try
		{
			Class334 class334_878 = Class314.Method01031().Method00589(intPtr1044);
			AnimationClip animationClip = (AnimationClip)class334_878.Method06511(intPtr1044, 1);
			animationClip.EnsureQuaternionContinuity();
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1044, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method05605(IntPtr intPtr1045)
	{
		try
		{
			Class334 class334_879 = Class314.Method01031().Method00589(intPtr1045);
			AnimationClip animationClip = (AnimationClip)class334_879.Method06511(intPtr1045, 1);
			animationClip.ClearCurves();
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1045, "c# exception:" + ex);
		}
	}

	private static int Method05606(IntPtr intPtr1046)
	{
		try
		{
			Class334 class334_880 = Class314.Method01031().Method05992(intPtr1046);
			AnimationClip animationClip = (AnimationClip)class334_880.Method06511(intPtr1046, 1);
			class334_880.Method06518(intPtr1046, animationClip.localBounds);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1046, "jp" + ex);
		}
		return 0;
	}
}
