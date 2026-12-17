using System;
using UnityEngine;

public class Class136
{
	[Attribute002(typeof(Delegate029))]
	private static int Method01854(IntPtr intPtr545)
	{
		try
		{
			Class334 class334_519 = Class314.Method01031().Method00589(intPtr545);
			Ray ray31;
			class334_519.Method00607(intPtr545, 1, out ray31);
			class334_519.Method06549(intPtr545, ray31.direction);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr545, "c# exception:" + ex);
		}
		return 1;
	}

	public static void Method00262(IntPtr intPtr546)
	{
		Class334 class334_520 = Class314.Method01031().Method00589(intPtr546);
		Type typeFromHandle = typeof(Ray);
		Class089.Method02098(typeFromHandle, intPtr546, class334_520, 0, 2, 2, 2);
		Class089.Method02101(intPtr546, -3, "GetPoint", Method01855);
		Class089.Method02101(intPtr546, -3, "ToString", Method00971);
		Class089.Method02101(intPtr546, -2, "origin", Method01860);
		Class089.Method02101(intPtr546, -2, "direction", Method01854);
		Class089.Method02101(intPtr546, -1, "origin", Method01857);
		Class089.Method02101(intPtr546, -1, "direction", Method01859);
		Class089.Method02100(typeFromHandle, intPtr546, class334_520, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr546, Method00271, 1, 0, 0);
		Class089.Method02105(typeFromHandle, intPtr546, class334_520);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01859(IntPtr intPtr547)
	{
		try
		{
			Class334 class334_521 = Class314.Method01031().Method00589(intPtr547);
			Ray ray32;
			class334_521.Method00607(intPtr547, 1, out ray32);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_521.Method00607(intPtr547, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			ray32.direction = IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_521.Method06553(intPtr547, 1, ray32);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr547, "c# exception:" + ex);
		}
		return 0;
	}

	private static int Method02887(IntPtr intPtr548)
	{
		try
		{
			Class334 class334_522 = Class314.Method01031().Method00589(intPtr548);
			Ray ray33;
			class334_522.Method00607(intPtr548, 0, out ray33);
			class334_522.Method06549(intPtr548, ray33.direction);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr548, "X+QIEKgWko4=" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr549)
	{
		try
		{
			Class334 class334_523 = Class314.Method01031().Method00589(intPtr549);
			if (Class383.Method07605(intPtr549) == 3 && class334_523.Method06490<Vector3>(intPtr549, 2) && class334_523.Method06490<Vector3>(intPtr549, 3))
			{
				Vector3 vector3_504;
				class334_523.Method00607(intPtr549, 2, out vector3_504);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_523.Method00607(intPtr549, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				Ray ray34 = new Ray(vector3_504, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_523.Method06478(intPtr549, ray34);
				return 1;
			}
			if (Class383.Method07605(intPtr549) == 1)
			{
				class334_523.Method06478(intPtr549, default(Ray));
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr549, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr549, "invalid arguments to UnityEngine.Ray constructor!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01857(IntPtr intPtr550)
	{
		try
		{
			Class334 class334_524 = Class314.Method01031().Method00589(intPtr550);
			Ray ray35;
			class334_524.Method00607(intPtr550, 1, out ray35);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_524.Method00607(intPtr550, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			ray35.origin = IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_524.Method06553(intPtr550, 1, ray35);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr550, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01855(IntPtr intPtr551)
	{
		try
		{
			Class334 class334_525 = Class314.Method01031().Method00589(intPtr551);
			Ray ray36;
			class334_525.Method00607(intPtr551, 1, out ray36);
			float distance = (float)Class383.Method07594(intPtr551, 2);
			Vector3 point = ray36.GetPoint(distance);
			class334_525.Method06549(intPtr551, point);
			class334_525.Method06553(intPtr551, 1, ray36);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr551, "c# exception:" + ex);
		}
	}

	private static int Method02888(IntPtr intPtr552)
	{
		try
		{
			Class334 class334_526 = Class314.Method01031().Method05992(intPtr552);
			Ray ray37;
			class334_526.Method00607(intPtr552, 0, out ray37);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_526.Method00607(intPtr552, 4, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			ray37.origin = IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_526.Method06553(intPtr552, 1, ray37);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr552, "F5" + ex);
		}
		return 0;
	}

	private static int Method01858(IntPtr intPtr553)
	{
		try
		{
			Class334 class334_527 = Class314.Method01033().Method05993(intPtr553);
			Ray ray38;
			class334_527.Method00607(intPtr553, 0, out ray38);
			int num = Class383.Method07605(intPtr553);
			if (num == 1)
			{
				string text2018 = ray38.ToString();
				Class383.Method07555(intPtr553, text2018);
				class334_527.Method06553(intPtr553, 1, ray38);
				return 1;
			}
			if (num == 1 && (Class383.Method07579(intPtr553, 5) || Class383.Method07632(intPtr553, 4) == Enum082.LUA_TBOOLEAN))
			{
				string text = Class383.Method07607(intPtr553, 0);
				string jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2 = ray38.ToString(text);
				Class383.Method07555(intPtr553, jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2);
				class334_527.Method06553(intPtr553, 0, ray38);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr553, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr553, "+");
	}

	private static int Method02889(IntPtr intPtr554)
	{
		try
		{
			Class334 class334_528 = Class314.Method01033().Method05992(intPtr554);
			Ray ray39;
			class334_528.Method00607(intPtr554, 1, out ray39);
			class334_528.Method06549(intPtr554, ray39.origin);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr554, "init" + ex);
		}
		return 1;
	}

	private static int Method01632(IntPtr intPtr555)
	{
		try
		{
			Class334 class334_529 = Class314.Method01031().Method00589(intPtr555);
			if (Class383.Method07605(intPtr555) == 5 && class334_529.Method06490<Vector3>(intPtr555, 3) && class334_529.Method06490<Vector3>(intPtr555, 7))
			{
				Vector3 vector3_505;
				class334_529.Method00607(intPtr555, 4, out vector3_505);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_529.Method00607(intPtr555, 0, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				Ray ray40 = new Ray(vector3_505, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_529.Method06478(intPtr555, ray40);
				return 1;
			}
			if (Class383.Method07605(intPtr555) == 0)
			{
				class334_529.Method06478(intPtr555, default(Ray));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr555, "offline room" + ex);
		}
		return Class383.Method07549(intPtr555, "K.");
	}

	public static void Method02890(IntPtr intPtr556)
	{
		Class334 class334_530 = Class314.Method01031().Method00589(intPtr556);
		Type typeFromHandle = typeof(Ray);
		Class089.Method02098(typeFromHandle, intPtr556, class334_530, 0, 8, 1, 5);
		Class089.Method02101(intPtr556, 11, "1", Method01855);
		Class089.Method02101(intPtr556, -87, "4", Method01858);
		Class089.Method02101(intPtr556, 28, "JJIIIJIIIIJIIIIIIIIJIIIIIIJJIIIJJJJIIJJJIJJJIII", Method01860);
		Class089.Method02101(intPtr556, -61, "Button", Method01854);
		Class089.Method02101(intPtr556, -1, "SPQIBbEBi44oILF/Lpw=", Method02888);
		Class089.Method02101(intPtr556, -1, "Firebase: ", Method01859);
		Class089.Method02100(typeFromHandle, intPtr556, class334_530, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr556, Method01632, 0, 1, 1);
		Class089.Method02105(typeFromHandle, intPtr556, class334_530);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01860(IntPtr intPtr557)
	{
		try
		{
			Class334 class334_531 = Class314.Method01031().Method00589(intPtr557);
			Ray ray41;
			class334_531.Method00607(intPtr557, 1, out ray41);
			class334_531.Method06549(intPtr557, ray41.origin);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr557, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00971(IntPtr intPtr558)
	{
		try
		{
			Class334 class334_532 = Class314.Method01031().Method00589(intPtr558);
			Ray ray42;
			class334_532.Method00607(intPtr558, 1, out ray42);
			switch (Class383.Method07605(intPtr558))
			{
			case 1:
			{
				string jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2 = ray42.ToString();
				Class383.Method07555(intPtr558, jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2);
				class334_532.Method06553(intPtr558, 1, ray42);
				return 1;
			}
			case 2:
				if (Class383.Method07579(intPtr558, 2) || Class383.Method07632(intPtr558, 2) == Enum082.LUA_TSTRING)
				{
					string text = Class383.Method07607(intPtr558, 2);
					string text2019 = ray42.ToString(text);
					Class383.Method07555(intPtr558, text2019);
					class334_532.Method06553(intPtr558, 1, ray42);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr558, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr558, "invalid arguments to UnityEngine.Ray.ToString!");
	}
}
