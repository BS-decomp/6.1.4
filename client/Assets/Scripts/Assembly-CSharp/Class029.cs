using System;
using UnityEngine;

public class Class029
{
	private static int Method00950(IntPtr intPtr65)
	{
		try
		{
			Class334 class334_106 = Class314.Method01033().Method05993(intPtr65);
			Bounds bounds25;
			class334_106.Method00607(intPtr65, 0, out bounds25);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_106.Method00607(intPtr65, 6, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			bounds25.max = IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_106.Method06539(intPtr65, 0, bounds25);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr65, "Tv8YJ78LhMEsKpZlLZ1RvtxUw42rxg==" + ex);
		}
		return 0;
	}

	private static int Method00951(IntPtr intPtr66)
	{
		try
		{
			Class334 class334_107 = Class314.Method01033().Method05992(intPtr66);
			if (class334_107.Method06490<Bounds>(intPtr66, 0) && class334_107.Method06490<Bounds>(intPtr66, 0))
			{
				Bounds bounds26;
				class334_107.Method00607(intPtr66, 0, out bounds26);
				Bounds IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_107.Method00607(intPtr66, 6, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				Class383.Method07606(intPtr66, bounds26 == IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr66, "." + ex);
		}
		return Class383.Method07549(intPtr66, "[-]");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00952(IntPtr intPtr67)
	{
		try
		{
			Class334 class334_108 = Class314.Method01031().Method00589(intPtr67);
			Bounds bounds27;
			class334_108.Method00607(intPtr67, 1, out bounds27);
			object other = class334_108.Method02215(intPtr67, 2, typeof(object));
			bool flag1479 = bounds27.Equals(other);
			Class383.Method07606(intPtr67, flag1479);
			class334_108.Method06539(intPtr67, 1, bounds27);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr67, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00953(IntPtr intPtr68)
	{
		try
		{
			Class334 class334_109 = Class314.Method01031().Method00589(intPtr68);
			Bounds bounds28;
			class334_109.Method00607(intPtr68, 1, out bounds28);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_109.Method00607(intPtr68, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			bounds28.extents = IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_109.Method06539(intPtr68, 1, bounds28);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr68, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00954(IntPtr intPtr69)
	{
		try
		{
			Class334 class334_110 = Class314.Method01031().Method00589(intPtr69);
			Bounds bounds29;
			class334_110.Method00607(intPtr69, 1, out bounds29);
			class334_110.Method06549(intPtr69, bounds29.center);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr69, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00955(IntPtr intPtr70)
	{
		try
		{
			Class334 class334_111 = Class314.Method01031().Method00589(intPtr70);
			Bounds bounds30;
			class334_111.Method00607(intPtr70, 1, out bounds30);
			int num = Class383.Method07605(intPtr70);
			if (num == 2 && Class383.Method07632(intPtr70, 2) == Enum082.LUA_TNUMBER)
			{
				float amount = (float)Class383.Method07594(intPtr70, 2);
				bounds30.Expand(amount);
				class334_111.Method06539(intPtr70, 1, bounds30);
				return 0;
			}
			if (num == 2 && class334_111.Method06490<Vector3>(intPtr70, 2))
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_111.Method00607(intPtr70, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				bounds30.Expand(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_111.Method06539(intPtr70, 1, bounds30);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr70, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr70, "invalid arguments to UnityEngine.Bounds.Expand!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00956(IntPtr intPtr71)
	{
		try
		{
			Class334 class334_112 = Class314.Method01031().Method00589(intPtr71);
			Bounds bounds31;
			class334_112.Method00607(intPtr71, 1, out bounds31);
			class334_112.Method06549(intPtr71, bounds31.max);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr71, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00957(IntPtr intPtr72)
	{
		try
		{
			Class334 class334_113 = Class314.Method01031().Method00589(intPtr72);
			Bounds bounds32;
			class334_113.Method00607(intPtr72, 1, out bounds32);
			class334_113.Method06549(intPtr72, bounds32.size);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr72, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00958(IntPtr intPtr73)
	{
		try
		{
			Class334 class334_114 = Class314.Method01031().Method00589(intPtr73);
			Bounds bounds33;
			class334_114.Method00607(intPtr73, 1, out bounds33);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_114.Method00607(intPtr73, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			bounds33.size = IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_114.Method06539(intPtr73, 1, bounds33);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr73, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00959(IntPtr intPtr74)
	{
		try
		{
			Class334 class334_115 = Class314.Method01031().Method00589(intPtr74);
			Bounds bounds34;
			class334_115.Method00607(intPtr74, 1, out bounds34);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_115.Method00607(intPtr74, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			bounds34.min = IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_115.Method06539(intPtr74, 1, bounds34);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr74, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00960(IntPtr intPtr75)
	{
		try
		{
			Class334 class334_116 = Class314.Method01031().Method00589(intPtr75);
			Bounds bounds35;
			class334_116.Method00607(intPtr75, 1, out bounds35);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_116.Method00607(intPtr75, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3;
			class334_116.Method00607(intPtr75, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
			bounds35.SetMinMax(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
			class334_116.Method06539(intPtr75, 1, bounds35);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr75, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00961(IntPtr intPtr76)
	{
		try
		{
			Class334 class334_117 = Class314.Method01031().Method00589(intPtr76);
			Bounds bounds36;
			class334_117.Method00607(intPtr76, 1, out bounds36);
			int num = Class383.Method07605(intPtr76);
			if (num == 2 && class334_117.Method06490<Vector3>(intPtr76, 2))
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_117.Method00607(intPtr76, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				bounds36.Encapsulate(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_117.Method06539(intPtr76, 1, bounds36);
				return 0;
			}
			if (num == 2 && class334_117.Method06490<Bounds>(intPtr76, 2))
			{
				Bounds IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3;
				class334_117.Method00607(intPtr76, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				bounds36.Encapsulate(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				class334_117.Method06539(intPtr76, 1, bounds36);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr76, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr76, "invalid arguments to UnityEngine.Bounds.Encapsulate!");
	}

	private static int Method00962(IntPtr intPtr77)
	{
		try
		{
			Class334 class334_118 = Class314.Method01031().Method05993(intPtr77);
			Bounds bounds37;
			class334_118.Method00607(intPtr77, 0, out bounds37);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_118.Method00607(intPtr77, 4, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			bool flag1480 = bounds37.Contains(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Class383.Method07606(intPtr77, flag1480);
			class334_118.Method06539(intPtr77, 1, bounds37);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr77, "UpdateRoundInfo" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00963(IntPtr intPtr78)
	{
		try
		{
			Class334 class334_119 = Class314.Method01031().Method00589(intPtr78);
			Bounds bounds38;
			class334_119.Method00607(intPtr78, 1, out bounds38);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_119.Method00607(intPtr78, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float num = bounds38.SqrDistance(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Class383.Method07512(intPtr78, num);
			class334_119.Method06539(intPtr78, 1, bounds38);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr78, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00964(IntPtr intPtr79)
	{
		try
		{
			Class334 class334_120 = Class314.Method01031().Method00589(intPtr79);
			Bounds bounds39;
			class334_120.Method00607(intPtr79, 1, out bounds39);
			class334_120.Method06549(intPtr79, bounds39.extents);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr79, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00965(IntPtr intPtr80)
	{
		try
		{
			Class334 class334_121 = Class314.Method01031().Method00589(intPtr80);
			Bounds bounds40;
			class334_121.Method00607(intPtr80, 1, out bounds40);
			class334_121.Method06549(intPtr80, bounds40.min);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr80, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00966(IntPtr intPtr81)
	{
		try
		{
			Class334 class334_122 = Class314.Method01031().Method00589(intPtr81);
			if (class334_122.Method06490<Bounds>(intPtr81, 1) && class334_122.Method06490<Bounds>(intPtr81, 2))
			{
				Bounds bounds41;
				class334_122.Method00607(intPtr81, 1, out bounds41);
				Bounds IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_122.Method00607(intPtr81, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				Class383.Method07606(intPtr81, bounds41 == IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr81, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr81, "invalid arguments to right hand of == operator, need UnityEngine.Bounds!");
	}

	private static int Method00967(IntPtr intPtr82)
	{
		try
		{
			Class334 class334_123 = Class314.Method01031().Method05993(intPtr82);
			Bounds bounds42;
			class334_123.Method00607(intPtr82, 1, out bounds42);
			int hashCode = bounds42.GetHashCode();
			Class383.Method07616(intPtr82, hashCode);
			class334_123.Method06539(intPtr82, 0, bounds42);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr82, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00968(IntPtr intPtr83)
	{
		try
		{
			Class334 class334_124 = Class314.Method01031().Method00589(intPtr83);
			Bounds bounds43;
			class334_124.Method00607(intPtr83, 1, out bounds43);
			Bounds IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_124.Method00607(intPtr83, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			bool flag1481 = bounds43.Intersects(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Class383.Method07606(intPtr83, flag1481);
			class334_124.Method06539(intPtr83, 1, bounds43);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr83, "c# exception:" + ex);
		}
	}

	private static int Method00969(IntPtr intPtr84)
	{
		try
		{
			Class334 class334_125 = Class314.Method01033().Method05993(intPtr84);
			Bounds bounds44;
			class334_125.Method00607(intPtr84, 1, out bounds44);
			int num = Class383.Method07605(intPtr84);
			if (num == 8 && Class383.Method07632(intPtr84, 8) == Enum082.LUA_TUSERDATA)
			{
				float amount = (float)Class383.Method07594(intPtr84, 7);
				bounds44.Expand(amount);
				class334_125.Method06539(intPtr84, 0, bounds44);
				return 0;
			}
			if (num == 3 && class334_125.Method06490<Vector3>(intPtr84, 5))
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_125.Method00607(intPtr84, 5, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				bounds44.Expand(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_125.Method06539(intPtr84, 0, bounds44);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr84, "updateWhenOffscreen" + ex);
		}
		return Class383.Method07549(intPtr84, "orderBy");
	}

	public static void Method00262(IntPtr intPtr85)
	{
		Class334 class334_126 = Class314.Method01031().Method00589(intPtr85);
		Type typeFromHandle = typeof(Bounds);
		Class089.Method02098(typeFromHandle, intPtr85, class334_126, 1, 10, 5, 5);
		Class089.Method02101(intPtr85, -4, "__eq", Method00966);
		Class089.Method02101(intPtr85, -3, "GetHashCode", Method00976);
		Class089.Method02101(intPtr85, -3, "Equals", Method00952);
		Class089.Method02101(intPtr85, -3, "SetMinMax", Method00960);
		Class089.Method02101(intPtr85, -3, "Encapsulate", Method00961);
		Class089.Method02101(intPtr85, -3, "Expand", Method00955);
		Class089.Method02101(intPtr85, -3, "Intersects", Method00968);
		Class089.Method02101(intPtr85, -3, "Contains", Method00273);
		Class089.Method02101(intPtr85, -3, "SqrDistance", Method00963);
		Class089.Method02101(intPtr85, -3, "IntersectRay", Method00972);
		Class089.Method02101(intPtr85, -3, "ToString", Method00971);
		Class089.Method02101(intPtr85, -2, "center", Method00954);
		Class089.Method02101(intPtr85, -2, "size", Method00957);
		Class089.Method02101(intPtr85, -2, "extents", Method00964);
		Class089.Method02101(intPtr85, -2, "min", Method00965);
		Class089.Method02101(intPtr85, -2, "max", Method00956);
		Class089.Method02101(intPtr85, -1, "center", Method00970);
		Class089.Method02101(intPtr85, -1, "size", Method00958);
		Class089.Method02101(intPtr85, -1, "extents", Method00953);
		Class089.Method02101(intPtr85, -1, "min", Method00959);
		Class089.Method02101(intPtr85, -1, "max", Method00974);
		Class089.Method02100(typeFromHandle, intPtr85, class334_126, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr85, Method00271, 1, 0, 0);
		Class089.Method02105(typeFromHandle, intPtr85, class334_126);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00970(IntPtr intPtr86)
	{
		try
		{
			Class334 class334_127 = Class314.Method01031().Method00589(intPtr86);
			Bounds bounds45;
			class334_127.Method00607(intPtr86, 1, out bounds45);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_127.Method00607(intPtr86, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			bounds45.center = IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_127.Method06539(intPtr86, 1, bounds45);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr86, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00971(IntPtr intPtr87)
	{
		try
		{
			Class334 class334_128 = Class314.Method01031().Method00589(intPtr87);
			Bounds bounds46;
			class334_128.Method00607(intPtr87, 1, out bounds46);
			switch (Class383.Method07605(intPtr87))
			{
			case 1:
			{
				string jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2 = bounds46.ToString();
				Class383.Method07555(intPtr87, jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2);
				class334_128.Method06539(intPtr87, 1, bounds46);
				return 1;
			}
			case 2:
				if (Class383.Method07579(intPtr87, 2) || Class383.Method07632(intPtr87, 2) == Enum082.LUA_TSTRING)
				{
					string text = Class383.Method07607(intPtr87, 2);
					string text1991 = bounds46.ToString(text);
					Class383.Method07555(intPtr87, text1991);
					class334_128.Method06539(intPtr87, 1, bounds46);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr87, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr87, "invalid arguments to UnityEngine.Bounds.ToString!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00273(IntPtr intPtr88)
	{
		try
		{
			Class334 class334_129 = Class314.Method01031().Method00589(intPtr88);
			Bounds bounds47;
			class334_129.Method00607(intPtr88, 1, out bounds47);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_129.Method00607(intPtr88, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			bool flag1482 = bounds47.Contains(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Class383.Method07606(intPtr88, flag1482);
			class334_129.Method06539(intPtr88, 1, bounds47);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr88, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr89)
	{
		try
		{
			Class334 class334_130 = Class314.Method01031().Method00589(intPtr89);
			if (Class383.Method07605(intPtr89) == 3 && class334_130.Method06490<Vector3>(intPtr89, 2) && class334_130.Method06490<Vector3>(intPtr89, 3))
			{
				Vector3 vector3_469;
				class334_130.Method00607(intPtr89, 2, out vector3_469);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_130.Method00607(intPtr89, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				Bounds bounds48 = new Bounds(vector3_469, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_130.Method06518(intPtr89, bounds48);
				return 1;
			}
			if (Class383.Method07605(intPtr89) == 1)
			{
				class334_130.Method06518(intPtr89, default(Bounds));
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr89, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr89, "invalid arguments to UnityEngine.Bounds constructor!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00972(IntPtr intPtr90)
	{
		try
		{
			Class334 class334_131 = Class314.Method01031().Method00589(intPtr90);
			Bounds bounds49;
			class334_131.Method00607(intPtr90, 1, out bounds49);
			int num = Class383.Method07605(intPtr90);
			if (num == 2 && class334_131.Method06490<Ray>(intPtr90, 2))
			{
				Ray IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_131.Method00607(intPtr90, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				bool flag1483 = bounds49.IntersectRay(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				Class383.Method07606(intPtr90, flag1483);
				class334_131.Method06539(intPtr90, 1, bounds49);
				return 1;
			}
			if (num == 2 && class334_131.Method06490<Ray>(intPtr90, 2))
			{
				Ray IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3;
				class334_131.Method00607(intPtr90, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				float distance;
				bool iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = bounds49.IntersectRay(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3, out distance);
				Class383.Method07606(intPtr90, iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
				Class383.Method07512(intPtr90, distance);
				class334_131.Method06539(intPtr90, 1, bounds49);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr90, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr90, "invalid arguments to UnityEngine.Bounds.IntersectRay!");
	}

	private static int Method00973(IntPtr intPtr91)
	{
		try
		{
			Class334 class334_132 = Class314.Method01031().Method00589(intPtr91);
			Bounds bounds50;
			class334_132.Method00607(intPtr91, 0, out bounds50);
			int hashCode = bounds50.GetHashCode();
			Class383.Method07616(intPtr91, hashCode);
			class334_132.Method06539(intPtr91, 0, bounds50);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr91, "Original lives count: " + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00974(IntPtr intPtr92)
	{
		try
		{
			Class334 class334_133 = Class314.Method01031().Method00589(intPtr92);
			Bounds bounds51;
			class334_133.Method00607(intPtr92, 1, out bounds51);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_133.Method00607(intPtr92, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			bounds51.max = IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_133.Method06539(intPtr92, 1, bounds51);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr92, "c# exception:" + ex);
		}
		return 0;
	}

	private static int Method00975(IntPtr intPtr93)
	{
		try
		{
			Class334 class334_134 = Class314.Method01033().Method05993(intPtr93);
			Bounds bounds52;
			class334_134.Method00607(intPtr93, 1, out bounds52);
			int num = Class383.Method07605(intPtr93);
			if (num == 1 && Class383.Method07632(intPtr93, 0) == Enum082.LUA_TSTRING)
			{
				float amount = (float)Class383.Method07594(intPtr93, 2);
				bounds52.Expand(amount);
				class334_134.Method06539(intPtr93, 1, bounds52);
				return 0;
			}
			if (num == 4 && class334_134.Method06490<Vector3>(intPtr93, 1))
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_134.Method00607(intPtr93, 5, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				bounds52.Expand(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_134.Method06539(intPtr93, 1, bounds52);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr93, "Q/geerEQjYouJ5E8PsREv/lT1Y+i7c1fnBfy4vU=" + ex);
		}
		return Class383.Method07549(intPtr93, "3h56gk58n3g5f0d2");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00976(IntPtr intPtr94)
	{
		try
		{
			Class334 class334_135 = Class314.Method01031().Method00589(intPtr94);
			Bounds bounds53;
			class334_135.Method00607(intPtr94, 1, out bounds53);
			int hashCode = bounds53.GetHashCode();
			Class383.Method07616(intPtr94, hashCode);
			class334_135.Method06539(intPtr94, 1, bounds53);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr94, "c# exception:" + ex);
		}
	}
}
