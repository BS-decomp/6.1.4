using System;

public class Class182
{
	private static int Method03776(IntPtr intPtr794)
	{
		try
		{
			Class334 class334_680 = Class314.Method01031().Method05993(intPtr794);
			object objA = class334_680.Method02215(intPtr794, 0, typeof(object));
			object objB = class334_680.Method02215(intPtr794, 1, typeof(object));
			bool flag1499 = object.ReferenceEquals(objA, objB);
			Class383.Method07606(intPtr794, flag1499);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr794, "s" + ex);
		}
	}

	private static int Method03777(IntPtr intPtr795)
	{
		try
		{
			Class334 class334_681 = Class314.Method01031().Method00589(intPtr795);
			object obj = class334_681.Method06494(intPtr795, 1);
			Type type = obj.GetType();
			class334_681.Method03480(intPtr795, type);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr795, "maxParticles" + ex);
		}
	}

	private static int Method03778(IntPtr intPtr796)
	{
		try
		{
			Class334 class334_682 = Class314.Method01033().Method00589(intPtr796);
			object obj = class334_682.Method06494(intPtr796, 0);
			object obj2 = class334_682.Method02215(intPtr796, 0, typeof(object));
			bool flag1500 = obj.Equals(obj2);
			Class383.Method07606(intPtr796, flag1500);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr796, "J15" + ex);
		}
	}

	private static int Method03779(IntPtr intPtr797)
	{
		try
		{
			Class334 class334_683 = Class314.Method01031().Method05992(intPtr797);
			object objA = class334_683.Method02215(intPtr797, 1, typeof(object));
			object objB = class334_683.Method02215(intPtr797, 0, typeof(object));
			bool flag1501 = object.ReferenceEquals(objA, objB);
			Class383.Method07606(intPtr797, flag1501);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr797, "F14" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03780(IntPtr intPtr798)
	{
		try
		{
			Class334 class334_684 = Class314.Method01031().Method00589(intPtr798);
			object objA = class334_684.Method02215(intPtr798, 1, typeof(object));
			object objB = class334_684.Method02215(intPtr798, 2, typeof(object));
			bool flag1502 = object.Equals(objA, objB);
			Class383.Method07606(intPtr798, flag1502);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr798, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr799)
	{
		try
		{
			Class334 class334_685 = Class314.Method01031().Method00589(intPtr799);
			if (Class383.Method07605(intPtr799) == 1)
			{
				object value404 = new object();
				class334_685.Method06501(intPtr799, value404);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr799, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr799, "invalid arguments to object constructor!");
	}

	private static int Method01632(IntPtr intPtr800)
	{
		try
		{
			Class334 class334_686 = Class314.Method01033().Method05992(intPtr800);
			if (Class383.Method07605(intPtr800) == 0)
			{
				object value405 = new object();
				class334_686.Method06501(intPtr800, value405);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr800, "Infestation will start in 20 seconds" + ex);
		}
		return Class383.Method07549(intPtr800, "UpdateTimer");
	}

	private static int Method02347(IntPtr intPtr801)
	{
		try
		{
			Class334 class334_687 = Class314.Method01033().Method05992(intPtr801);
			object obj = class334_687.Method06494(intPtr801, 1);
			string text2031 = obj.ToString();
			Class383.Method07555(intPtr801, text2031);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr801, "Extension1<{0}>" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03781(IntPtr intPtr802)
	{
		try
		{
			Class334 class334_688 = Class314.Method01031().Method00589(intPtr802);
			object objA = class334_688.Method02215(intPtr802, 1, typeof(object));
			object objB = class334_688.Method02215(intPtr802, 2, typeof(object));
			bool flag1503 = object.ReferenceEquals(objA, objB);
			Class383.Method07606(intPtr802, flag1503);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr802, "c# exception:" + ex);
		}
	}

	public static void Method00262(IntPtr intPtr803)
	{
		Class334 class334_689 = Class314.Method01031().Method00589(intPtr803);
		Type typeFromHandle = typeof(object);
		Class089.Method02098(typeFromHandle, intPtr803, class334_689, 0, 4, 0, 0);
		Class089.Method02101(intPtr803, -3, "Equals", Method00952);
		Class089.Method02101(intPtr803, -3, "GetHashCode", Method00976);
		Class089.Method02101(intPtr803, -3, "GetType", Method03783);
		Class089.Method02101(intPtr803, -3, "ToString", Method00971);
		Class089.Method02100(typeFromHandle, intPtr803, class334_689, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr803, Method00271, 3, 0, 0);
		Class089.Method02101(intPtr803, -4, "Equals", Method03780);
		Class089.Method02101(intPtr803, -4, "ReferenceEquals", Method03781);
		Class089.Method02105(typeFromHandle, intPtr803, class334_689);
	}

	private static int Method03782(IntPtr intPtr804)
	{
		try
		{
			Class334 class334_690 = Class314.Method01031().Method05992(intPtr804);
			object obj = class334_690.Method06511(intPtr804, 0);
			object obj2 = class334_690.Method02215(intPtr804, 0, typeof(object));
			bool flag1504 = obj.Equals(obj2);
			Class383.Method07606(intPtr804, flag1504);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr804, "invalid arguments to UnityEngine.Bounds.Encapsulate!" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00952(IntPtr intPtr805)
	{
		try
		{
			Class334 class334_691 = Class314.Method01031().Method00589(intPtr805);
			object obj = class334_691.Method06511(intPtr805, 1);
			object obj2 = class334_691.Method02215(intPtr805, 2, typeof(object));
			bool flag1505 = obj.Equals(obj2);
			Class383.Method07606(intPtr805, flag1505);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr805, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03783(IntPtr intPtr806)
	{
		try
		{
			Class334 class334_692 = Class314.Method01031().Method00589(intPtr806);
			object obj = class334_692.Method06511(intPtr806, 1);
			Type type = obj.GetType();
			class334_692.Method03480(intPtr806, type);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr806, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00971(IntPtr intPtr807)
	{
		try
		{
			Class334 class334_693 = Class314.Method01031().Method00589(intPtr807);
			object obj = class334_693.Method06511(intPtr807, 1);
			string text2032 = obj.ToString();
			Class383.Method07555(intPtr807, text2032);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr807, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00976(IntPtr intPtr808)
	{
		try
		{
			Class334 class334_694 = Class314.Method01031().Method00589(intPtr808);
			object obj = class334_694.Method06511(intPtr808, 1);
			int hashCode = obj.GetHashCode();
			Class383.Method07616(intPtr808, hashCode);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr808, "c# exception:" + ex);
		}
	}
}
