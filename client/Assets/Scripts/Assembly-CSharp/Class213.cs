using System;
using UnityEngine;

public class Class213
{
	private static int Method04280(IntPtr intPtr939)
	{
		try
		{
			Class334 class334_803 = Class314.Method01031().Method05992(intPtr939);
			Behaviour behaviour = (Behaviour)class334_803.Method06511(intPtr939, 1);
			behaviour.enabled = Class383.Method07539(intPtr939, 7);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr939, "): " + ex);
		}
		return 1;
	}

	private static int Method04281(IntPtr intPtr940)
	{
		try
		{
			Class334 class334_804 = Class314.Method01033().Method05993(intPtr940);
			Behaviour behaviour = (Behaviour)class334_804.Method06494(intPtr940, 0);
			Class383.Method07606(intPtr940, behaviour.isActiveAndEnabled);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr940, "FireKnife" + ex);
		}
		return 0;
	}

	public static void Method02890(IntPtr intPtr941)
	{
		Class334 class334_805 = Class314.Method01031().Method00589(intPtr941);
		Type typeFromHandle = typeof(Behaviour);
		Class089.Method02098(typeFromHandle, intPtr941, class334_805, 0, 0, 4, 1);
		Class089.Method02101(intPtr941, -50, "Weapon", Method02611);
		Class089.Method02101(intPtr941, -38, "r", Method04281);
		Class089.Method02101(intPtr941, -1, "Wrong number of fields for '", Method04280);
		Class089.Method02100(typeFromHandle, intPtr941, class334_805, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr941, Method01004, 1, 0, 1);
		Class089.Method02105(typeFromHandle, intPtr941, class334_805);
	}

	public static void Method00262(IntPtr intPtr942)
	{
		Class334 class334_806 = Class314.Method01031().Method00589(intPtr942);
		Type typeFromHandle = typeof(Behaviour);
		Class089.Method02098(typeFromHandle, intPtr942, class334_806, 0, 0, 2, 1);
		Class089.Method02101(intPtr942, -2, "enabled", Method02611);
		Class089.Method02101(intPtr942, -2, "isActiveAndEnabled", Method04282);
		Class089.Method02101(intPtr942, -1, "enabled", Method02613);
		Class089.Method02100(typeFromHandle, intPtr942, class334_806, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr942, Method00271, 1, 0, 0);
		Class089.Method02105(typeFromHandle, intPtr942, class334_806);
	}

	public static void Method04031(IntPtr intPtr943)
	{
		Class334 class334_807 = Class314.Method01031().Method05993(intPtr943);
		Type typeFromHandle = typeof(Behaviour);
		Class089.Method02098(typeFromHandle, intPtr943, class334_807, 1, 0, 1, 0);
		Class089.Method02101(intPtr943, -113, "Call to Appodeal.setExtraData(string key, int value) on not supported platform", Method02611);
		Class089.Method02101(intPtr943, 24, "invalid arguments to UnityEngine.Vector3.ToString!", Method04281);
		Class089.Method02101(intPtr943, -1, "\r\n            xlua.hotfix(CS.StructTest, 'GetGo', function(self, a, b)\r\n                    print('GetGo', self, a, b)\r\n                    return nil\r\n                end)\r\n        ", Method04280);
		Class089.Method02100(typeFromHandle, intPtr943, class334_807, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr943, Method01004, 0, 0, 1);
		Class089.Method02105(typeFromHandle, intPtr943, class334_807);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02611(IntPtr intPtr944)
	{
		try
		{
			Class334 class334_808 = Class314.Method01031().Method00589(intPtr944);
			Behaviour behaviour = (Behaviour)class334_808.Method06511(intPtr944, 1);
			Class383.Method07606(intPtr944, behaviour.enabled);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr944, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method01004(IntPtr intPtr945)
	{
		try
		{
			Class334 class334_809 = Class314.Method01031().Method05992(intPtr945);
			if (Class383.Method07605(intPtr945) == 1)
			{
				Behaviour behaviour3 = new Behaviour();
				class334_809.Method03480(intPtr945, behaviour3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr945, "com.rexetstudio.blockstrike.g250" + ex);
		}
		return Class383.Method07549(intPtr945, "Hey, there!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04282(IntPtr intPtr946)
	{
		try
		{
			Class334 class334_810 = Class314.Method01031().Method00589(intPtr946);
			Behaviour behaviour = (Behaviour)class334_810.Method06511(intPtr946, 1);
			Class383.Method07606(intPtr946, behaviour.isActiveAndEnabled);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr946, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr947)
	{
		try
		{
			Class334 class334_811 = Class314.Method01031().Method00589(intPtr947);
			if (Class383.Method07605(intPtr947) == 1)
			{
				Behaviour behaviour4 = new Behaviour();
				class334_811.Method03480(intPtr947, behaviour4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr947, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr947, "invalid arguments to UnityEngine.Behaviour constructor!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02613(IntPtr intPtr948)
	{
		try
		{
			Class334 class334_812 = Class314.Method01031().Method00589(intPtr948);
			Behaviour behaviour = (Behaviour)class334_812.Method06511(intPtr948, 1);
			behaviour.enabled = Class383.Method07539(intPtr948, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr948, "c# exception:" + ex);
		}
		return 0;
	}
}
