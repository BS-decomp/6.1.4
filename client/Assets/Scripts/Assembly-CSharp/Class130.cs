using System;
using UnityEngine;

public class Class130
{
	[Attribute002(typeof(Delegate029))]
	private static int Method00976(IntPtr intPtr497)
	{
		try
		{
			Class334 class334_471 = Class314.Method01031().Method00589(intPtr497);
			Vector4 vector4_48;
			class334_471.Method00607(intPtr497, 1, out vector4_48);
			int hashCode = vector4_48.GetHashCode();
			Class383.Method07616(intPtr497, hashCode);
			class334_471.Method06556(intPtr497, 1, vector4_48);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr497, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02354(IntPtr intPtr498)
	{
		try
		{
			Class334 class334_472 = Class314.Method01031().Method00589(intPtr498);
			Vector4 vector4_49;
			class334_472.Method00607(intPtr498, 1, out vector4_49);
			float num = Vector4.SqrMagnitude(vector4_49);
			Class383.Method07512(intPtr498, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr498, "c# exception:" + ex);
		}
	}

	private static int Method02754(IntPtr intPtr499)
	{
		try
		{
			Class334 class334_473 = Class314.Method01031().Method05993(intPtr499);
			Vector4 vector4_50;
			class334_473.Method03113(intPtr499, 0, out vector4_50);
			Vector4 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_473.Method00607(intPtr499, 8, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float maxDistanceDelta = (float)Class383.Method07594(intPtr499, 6);
			Vector4 vector4_51 = Vector4.MoveTowards(vector4_50, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, maxDistanceDelta);
			class334_473.Method06554(intPtr499, vector4_51);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr499, "Reset" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02352(IntPtr intPtr500)
	{
		try
		{
			Class334 class334_474 = Class314.Method01031().Method00589(intPtr500);
			Vector4 vector4_52;
			class334_474.Method00607(intPtr500, 1, out vector4_52);
			Class383.Method07512(intPtr500, vector4_52.x);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr500, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02336(IntPtr intPtr501)
	{
		try
		{
			Class334 class334_475 = Class314.Method01031().Method00589(intPtr501);
			Vector4 vector4_53;
			class334_475.Method00607(intPtr501, 1, out vector4_53);
			Vector4 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_475.Method00607(intPtr501, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float num = Vector4.Distance(vector4_53, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Class383.Method07512(intPtr501, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr501, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02346(IntPtr intPtr502)
	{
		try
		{
			Class334 class334_476 = Class314.Method01031().Method00589(intPtr502);
			Vector4 vector4_54;
			class334_476.Method00607(intPtr502, 1, out vector4_54);
			Vector4 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_476.Method00607(intPtr502, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Vector4 vector4_55 = Vector4.Min(vector4_54, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			class334_476.Method06554(intPtr502, vector4_55);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr502, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02323(IntPtr intPtr503)
	{
		try
		{
			Class334 class334_477 = Class314.Method01031().Method00589(intPtr503);
			if (class334_477.Method06490<Vector4>(intPtr503, 1) && class334_477.Method06490<Vector4>(intPtr503, 2))
			{
				Vector4 vector4_56;
				class334_477.Method00607(intPtr503, 1, out vector4_56);
				Vector4 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_477.Method00607(intPtr503, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_477.Method06554(intPtr503, vector4_56 - IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr503, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr503, "invalid arguments to right hand of - operator, need UnityEngine.Vector4!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00971(IntPtr intPtr504)
	{
		try
		{
			Class334 class334_478 = Class314.Method01031().Method00589(intPtr504);
			Vector4 vector4_57;
			class334_478.Method00607(intPtr504, 1, out vector4_57);
			switch (Class383.Method07605(intPtr504))
			{
			case 1:
			{
				string jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2 = vector4_57.ToString();
				Class383.Method07555(intPtr504, jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2);
				class334_478.Method06556(intPtr504, 1, vector4_57);
				return 1;
			}
			case 2:
				if (Class383.Method07579(intPtr504, 2) || Class383.Method07632(intPtr504, 2) == Enum082.LUA_TSTRING)
				{
					string text = Class383.Method07607(intPtr504, 2);
					string text2016 = vector4_57.ToString(text);
					Class383.Method07555(intPtr504, text2016);
					class334_478.Method06556(intPtr504, 1, vector4_57);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr504, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr504, "invalid arguments to UnityEngine.Vector4.ToString!");
	}

	private static int Method01858(IntPtr intPtr505)
	{
		try
		{
			Class334 class334_479 = Class314.Method01033().Method05993(intPtr505);
			Vector4 vector4_58;
			class334_479.Method00607(intPtr505, 0, out vector4_58);
			switch (Class383.Method07605(intPtr505))
			{
			case 1:
			{
				string jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2 = vector4_58.ToString();
				Class383.Method07555(intPtr505, jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2);
				class334_479.Method06556(intPtr505, 1, vector4_58);
				return 0;
			}
			case 5:
				if (Class383.Method07629(intPtr505, 2) || Class383.Method07632(intPtr505, 4) == Enum082.LUA_TTHREAD)
				{
					string text = Class383.Method07607(intPtr505, 0);
					string text2017 = vector4_58.ToString(text);
					Class383.Method07555(intPtr505, text2017);
					class334_479.Method06556(intPtr505, 1, vector4_58);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr505, "..." + ex);
		}
		return Class383.Method07549(intPtr505, "NDI2NDIwODAwLCJodHRwOi8vdG9wdGFsLmNvbS9qd3RfY2xhaW1zL2lzX2Fk");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02333(IntPtr intPtr506)
	{
		try
		{
			Class334 class334_480 = Class314.Method01031().Method00589(intPtr506);
			Vector4 vector4_59;
			class334_480.Method00607(intPtr506, 1, out vector4_59);
			vector4_59.y = (float)Class383.Method07594(intPtr506, 2);
			class334_480.Method06556(intPtr506, 1, vector4_59);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr506, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	public static int Method00275(IntPtr intPtr507)
	{
		try
		{
			Class334 class334_481 = Class314.Method01031().Method00589(intPtr507);
			if (class334_481.Method06490<Vector4>(intPtr507, 1) && Class383.Method07632(intPtr507, 2) == Enum082.LUA_TNUMBER)
			{
				Vector4 vector4_60;
				class334_481.Method00607(intPtr507, 1, out vector4_60);
				int index = Class383.Method07515(intPtr507, 2);
				Class383.Method07606(intPtr507, true);
				Class383.Method07512(intPtr507, vector4_60[index]);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr507, "c# exception:" + ex);
		}
		Class383.Method07606(intPtr507, false);
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02326(IntPtr intPtr508)
	{
		Class334 class334_482 = Class314.Method01031().Method00589(intPtr508);
		try
		{
			Vector4 vector4_61;
			class334_482.Method00607(intPtr508, 1, out vector4_61);
			class334_482.Method06554(intPtr508, -vector4_61);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr508, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02400(IntPtr intPtr509)
	{
		try
		{
			Class334 class334_483 = Class314.Method01031().Method00589(intPtr509);
			Vector4 vector4_62;
			class334_483.Method00607(intPtr509, 1, out vector4_62);
			vector4_62.z = (float)Class383.Method07594(intPtr509, 2);
			class334_483.Method06556(intPtr509, 1, vector4_62);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr509, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	public static int Method00266(IntPtr intPtr510)
	{
		Class334 class334_484 = Class314.Method01031().Method00589(intPtr510);
		try
		{
			if (class334_484.Method06490<Vector4>(intPtr510, 1) && Class383.Method07632(intPtr510, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr510, 3) == Enum082.LUA_TNUMBER)
			{
				Vector4 vector4_63;
				class334_484.Method00607(intPtr510, 1, out vector4_63);
				int index = Class383.Method07515(intPtr510, 2);
				vector4_63[index] = (float)Class383.Method07594(intPtr510, 3);
				Class383.Method07606(intPtr510, true);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr510, "c# exception:" + ex);
		}
		Class383.Method07606(intPtr510, false);
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00952(IntPtr intPtr511)
	{
		try
		{
			Class334 class334_485 = Class314.Method01031().Method00589(intPtr511);
			Vector4 vector4_64;
			class334_485.Method00607(intPtr511, 1, out vector4_64);
			object other = class334_485.Method02215(intPtr511, 2, typeof(object));
			bool flag1492 = vector4_64.Equals(other);
			Class383.Method07606(intPtr511, flag1492);
			class334_485.Method06556(intPtr511, 1, vector4_64);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr511, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02332(IntPtr intPtr512)
	{
		try
		{
			Class334 class334_486 = Class314.Method01031().Method00589(intPtr512);
			Vector4 vector4_65;
			class334_486.Method00607(intPtr512, 1, out vector4_65);
			Vector4 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_486.Method00607(intPtr512, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float t = (float)Class383.Method07594(intPtr512, 3);
			Vector4 vector4_66 = Vector4.Lerp(vector4_65, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, t);
			class334_486.Method06554(intPtr512, vector4_66);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr512, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02386(IntPtr intPtr513)
	{
		try
		{
			Class334 class334_487 = Class314.Method01031().Method00589(intPtr513);
			Vector4 vector4_67;
			class334_487.Method00607(intPtr513, 1, out vector4_67);
			Class383.Method07512(intPtr513, vector4_67.w);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr513, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02395(IntPtr intPtr514)
	{
		try
		{
			Class334 class334_488 = Class314.Method01031().Method00589(intPtr514);
			Vector4 vector4_68;
			class334_488.Method00607(intPtr514, 1, out vector4_68);
			vector4_68.w = (float)Class383.Method07594(intPtr514, 2);
			class334_488.Method06556(intPtr514, 1, vector4_68);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr514, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02334(IntPtr intPtr515)
	{
		try
		{
			Class334 class334_489 = Class314.Method01031().Method00589(intPtr515);
			Vector4 vector4_69;
			class334_489.Method00607(intPtr515, 1, out vector4_69);
			Vector4 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_489.Method00607(intPtr515, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			vector4_69.Scale(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			class334_489.Method06556(intPtr515, 1, vector4_69);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr515, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02357(IntPtr intPtr516)
	{
		try
		{
			Class334 class334_490 = Class314.Method01031().Method00589(intPtr516);
			class334_490.Method06554(intPtr516, Vector4.zero);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr516, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method01016(IntPtr intPtr517)
	{
		try
		{
			Class334 class334_491 = Class314.Method01031().Method00589(intPtr517);
			if (Class383.Method07605(intPtr517) == 0 && Class383.Method07632(intPtr517, 1) == Enum082.LUA_TUSERDATA && Class383.Method07632(intPtr517, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr517, 4) == Enum082.LUA_TLIGHTUSERDATA && Class383.Method07632(intPtr517, 6) == Enum082.LUA_TUSERDATA)
			{
				float x = (float)Class383.Method07594(intPtr517, 4);
				float y = (float)Class383.Method07594(intPtr517, 1);
				float z = (float)Class383.Method07594(intPtr517, 4);
				float w = (float)Class383.Method07594(intPtr517, 6);
				Vector4 vector4_70 = new Vector4(x, y, z, w);
				class334_491.Method06554(intPtr517, vector4_70);
				return 0;
			}
			if (Class383.Method07605(intPtr517) == 7 && Class383.Method07632(intPtr517, 8) == Enum082.LUA_TLIGHTUSERDATA && Class383.Method07632(intPtr517, 6) == Enum082.LUA_TFUNCTION && Class383.Method07632(intPtr517, 2) == Enum082.LUA_TBOOLEAN)
			{
				float x2 = (float)Class383.Method07594(intPtr517, 1);
				float y2 = (float)Class383.Method07594(intPtr517, 3);
				float z2 = (float)Class383.Method07594(intPtr517, 5);
				Vector4 iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2 = new Vector4(x2, y2, z2);
				class334_491.Method06554(intPtr517, iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 0;
			}
			if (Class383.Method07605(intPtr517) == 4 && Class383.Method07632(intPtr517, 4) == Enum082.LUA_TBOOLEAN && Class383.Method07632(intPtr517, 5) == Enum082.LUA_TTABLE)
			{
				float x3 = (float)Class383.Method07594(intPtr517, 2);
				float y3 = (float)Class383.Method07594(intPtr517, 8);
				Vector4 iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3 = new Vector4(x3, y3);
				class334_491.Method06554(intPtr517, iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				return 1;
			}
			if (Class383.Method07605(intPtr517) == 1)
			{
				class334_491.Method06554(intPtr517, default(Vector4));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr517, "a '" + ex);
		}
		return Class383.Method07549(intPtr517, "FindAll");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02356(IntPtr intPtr518)
	{
		try
		{
			Class334 class334_492 = Class314.Method01031().Method00589(intPtr518);
			class334_492.Method06554(intPtr518, Vector4.one);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr518, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02330(IntPtr intPtr519)
	{
		try
		{
			Class334 class334_493 = Class314.Method01031().Method00589(intPtr519);
			Vector4 vector4_71;
			class334_493.Method00607(intPtr519, 1, out vector4_71);
			Vector4 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_493.Method00607(intPtr519, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Vector4 vector4_72 = Vector4.Max(vector4_71, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			class334_493.Method06554(intPtr519, vector4_72);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr519, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02341(IntPtr intPtr520)
	{
		try
		{
			Class334 class334_494 = Class314.Method01031().Method00589(intPtr520);
			if (class334_494.Method06490<Vector4>(intPtr520, 1) && class334_494.Method06490<Vector4>(intPtr520, 2))
			{
				Vector4 vector4_73;
				class334_494.Method00607(intPtr520, 1, out vector4_73);
				Vector4 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_494.Method00607(intPtr520, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_494.Method06554(intPtr520, vector4_73 + IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr520, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr520, "invalid arguments to right hand of + operator, need UnityEngine.Vector4!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02755(IntPtr intPtr521)
	{
		try
		{
			Class334 class334_495 = Class314.Method01031().Method00589(intPtr521);
			Vector4 vector4_74;
			class334_495.Method00607(intPtr521, 1, out vector4_74);
			Vector4 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_495.Method00607(intPtr521, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Vector4 vector4_75 = Vector4.Project(vector4_74, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			class334_495.Method06554(intPtr521, vector4_75);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr521, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02335(IntPtr intPtr522)
	{
		try
		{
			Class334 class334_496 = Class314.Method01031().Method00589(intPtr522);
			Vector4 vector4_76;
			class334_496.Method00607(intPtr522, 1, out vector4_76);
			vector4_76.Normalize();
			class334_496.Method06556(intPtr522, 1, vector4_76);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr522, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02756(IntPtr intPtr523)
	{
		try
		{
			Class334 class334_497 = Class314.Method01031().Method00589(intPtr523);
			Vector4 vector4_77;
			class334_497.Method00607(intPtr523, 1, out vector4_77);
			Vector4 vector4_78 = Vector4.Normalize(vector4_77);
			class334_497.Method06554(intPtr523, vector4_78);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr523, "c# exception:" + ex);
		}
	}

	private static int Method02757(IntPtr intPtr524)
	{
		try
		{
			Class334 class334_498 = Class314.Method01033().Method00589(intPtr524);
			class334_498.Method06554(intPtr524, Vector4.zero);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr524, "Hidden/" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02350(IntPtr intPtr525)
	{
		try
		{
			Class334 class334_499 = Class314.Method01031().Method00589(intPtr525);
			if (class334_499.Method06490<Vector4>(intPtr525, 1) && Class383.Method07632(intPtr525, 2) == Enum082.LUA_TNUMBER)
			{
				Vector4 vector4_79;
				class334_499.Method00607(intPtr525, 1, out vector4_79);
				float num = (float)Class383.Method07594(intPtr525, 2);
				class334_499.Method06554(intPtr525, vector4_79 / num);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr525, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr525, "invalid arguments to right hand of / operator, need UnityEngine.Vector4!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02353(IntPtr intPtr526)
	{
		try
		{
			Class334 class334_500 = Class314.Method01031().Method00589(intPtr526);
			Vector4 vector4_80;
			class334_500.Method00607(intPtr526, 1, out vector4_80);
			Class383.Method07512(intPtr526, vector4_80.sqrMagnitude);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr526, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02345(IntPtr intPtr527)
	{
		try
		{
			Class334 class334_501 = Class314.Method01031().Method00589(intPtr527);
			Vector4 vector4_81;
			class334_501.Method00607(intPtr527, 1, out vector4_81);
			Class383.Method07512(intPtr527, vector4_81.y);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr527, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02340(IntPtr intPtr528)
	{
		try
		{
			Class334 class334_502 = Class314.Method01031().Method00589(intPtr528);
			Vector4 vector4_82;
			class334_502.Method00607(intPtr528, 1, out vector4_82);
			Vector4 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_502.Method00607(intPtr528, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float num = Vector4.Dot(vector4_82, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Class383.Method07512(intPtr528, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr528, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02327(IntPtr intPtr529)
	{
		try
		{
			Class334 class334_503 = Class314.Method01031().Method00589(intPtr529);
			Vector4 vector4_83;
			class334_503.Method00607(intPtr529, 1, out vector4_83);
			vector4_83.x = (float)Class383.Method07594(intPtr529, 2);
			class334_503.Method06556(intPtr529, 1, vector4_83);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr529, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr530)
	{
		try
		{
			Class334 class334_504 = Class314.Method01031().Method00589(intPtr530);
			if (Class383.Method07605(intPtr530) == 5 && Class383.Method07632(intPtr530, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr530, 3) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr530, 4) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr530, 5) == Enum082.LUA_TNUMBER)
			{
				float x = (float)Class383.Method07594(intPtr530, 2);
				float y = (float)Class383.Method07594(intPtr530, 3);
				float z = (float)Class383.Method07594(intPtr530, 4);
				float w = (float)Class383.Method07594(intPtr530, 5);
				Vector4 vector4_84 = new Vector4(x, y, z, w);
				class334_504.Method06554(intPtr530, vector4_84);
				return 1;
			}
			if (Class383.Method07605(intPtr530) == 4 && Class383.Method07632(intPtr530, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr530, 3) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr530, 4) == Enum082.LUA_TNUMBER)
			{
				float x2 = (float)Class383.Method07594(intPtr530, 2);
				float y2 = (float)Class383.Method07594(intPtr530, 3);
				float z2 = (float)Class383.Method07594(intPtr530, 4);
				Vector4 iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2 = new Vector4(x2, y2, z2);
				class334_504.Method06554(intPtr530, iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
			if (Class383.Method07605(intPtr530) == 3 && Class383.Method07632(intPtr530, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr530, 3) == Enum082.LUA_TNUMBER)
			{
				float x3 = (float)Class383.Method07594(intPtr530, 2);
				float y3 = (float)Class383.Method07594(intPtr530, 3);
				Vector4 iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3 = new Vector4(x3, y3);
				class334_504.Method06554(intPtr530, iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				return 1;
			}
			if (Class383.Method07605(intPtr530) == 1)
			{
				class334_504.Method06554(intPtr530, default(Vector4));
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr530, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr530, "invalid arguments to UnityEngine.Vector4 constructor!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02342(IntPtr intPtr531)
	{
		try
		{
			Class334 class334_505 = Class314.Method01031().Method00589(intPtr531);
			Vector4 vector4_85;
			class334_505.Method00607(intPtr531, 1, out vector4_85);
			Vector4 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_505.Method00607(intPtr531, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Vector4 vector4_86 = Vector4.Scale(vector4_85, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			class334_505.Method06554(intPtr531, vector4_86);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr531, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02324(IntPtr intPtr532)
	{
		try
		{
			Class334 class334_506 = Class314.Method01031().Method00589(intPtr532);
			Vector4 vector4_87;
			class334_506.Method00607(intPtr532, 1, out vector4_87);
			Class383.Method07512(intPtr532, vector4_87.magnitude);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr532, "c# exception:" + ex);
		}
		return 1;
	}

	public static void Method00262(IntPtr intPtr533)
	{
		Class334 class334_507 = Class314.Method01031().Method00589(intPtr533);
		Type typeFromHandle = typeof(Vector4);
		Class089.Method02098(typeFromHandle, intPtr533, class334_507, 6, 7, 7, 4);
		Class089.Method02101(intPtr533, -4, "__add", Method02341);
		Class089.Method02101(intPtr533, -4, "__sub", Method02323);
		Class089.Method02101(intPtr533, -4, "__unm", Method02326);
		Class089.Method02101(intPtr533, -4, "__mul", Method02351);
		Class089.Method02101(intPtr533, -4, "__div", Method02350);
		Class089.Method02101(intPtr533, -4, "__eq", Method00966);
		Class089.Method02101(intPtr533, -3, "Set", Method02338);
		Class089.Method02101(intPtr533, -3, "Scale", Method02334);
		Class089.Method02101(intPtr533, -3, "GetHashCode", Method00976);
		Class089.Method02101(intPtr533, -3, "Equals", Method00952);
		Class089.Method02101(intPtr533, -3, "Normalize", Method02335);
		Class089.Method02101(intPtr533, -3, "ToString", Method00971);
		Class089.Method02101(intPtr533, -3, "SqrMagnitude", Method02355);
		Class089.Method02101(intPtr533, -2, "normalized", Method02325);
		Class089.Method02101(intPtr533, -2, "magnitude", Method02324);
		Class089.Method02101(intPtr533, -2, "sqrMagnitude", Method02353);
		Class089.Method02101(intPtr533, -2, "x", Method02352);
		Class089.Method02101(intPtr533, -2, "y", Method02345);
		Class089.Method02101(intPtr533, -2, "z", Method02402);
		Class089.Method02101(intPtr533, -2, "w", Method02386);
		Class089.Method02101(intPtr533, -1, "x", Method02327);
		Class089.Method02101(intPtr533, -1, "y", Method02333);
		Class089.Method02101(intPtr533, -1, "z", Method02400);
		Class089.Method02101(intPtr533, -1, "w", Method02395);
		Class089.Method02100(typeFromHandle, intPtr533, class334_507, Method00275, Method00266, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr533, Method00271, 13, 2, 0);
		Class089.Method02101(intPtr533, -4, "Lerp", Method02332);
		Class089.Method02101(intPtr533, -4, "MoveTowards", Method02339);
		Class089.Method02101(intPtr533, -4, "Scale", Method02342);
		Class089.Method02101(intPtr533, -4, "Normalize", Method02756);
		Class089.Method02101(intPtr533, -4, "Dot", Method02340);
		Class089.Method02101(intPtr533, -4, "Project", Method02755);
		Class089.Method02101(intPtr533, -4, "Distance", Method02336);
		Class089.Method02101(intPtr533, -4, "Magnitude", Method02758);
		Class089.Method02101(intPtr533, -4, "SqrMagnitude", Method02354);
		Class089.Method02101(intPtr533, -4, "Min", Method02346);
		Class089.Method02101(intPtr533, -4, "Max", Method02330);
		Class089.Method02103(intPtr533, class334_507, -4, "kEpsilon", 1E-05f);
		Class089.Method02101(intPtr533, -2, "zero", Method02357);
		Class089.Method02101(intPtr533, -2, "one", Method02356);
		Class089.Method02105(typeFromHandle, intPtr533, class334_507);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02339(IntPtr intPtr534)
	{
		try
		{
			Class334 class334_508 = Class314.Method01031().Method00589(intPtr534);
			Vector4 vector4_88;
			class334_508.Method00607(intPtr534, 1, out vector4_88);
			Vector4 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_508.Method00607(intPtr534, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float maxDistanceDelta = (float)Class383.Method07594(intPtr534, 3);
			Vector4 vector4_89 = Vector4.MoveTowards(vector4_88, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, maxDistanceDelta);
			class334_508.Method06554(intPtr534, vector4_89);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr534, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02758(IntPtr intPtr535)
	{
		try
		{
			Class334 class334_509 = Class314.Method01031().Method00589(intPtr535);
			Vector4 vector4_90;
			class334_509.Method00607(intPtr535, 1, out vector4_90);
			float num = Vector4.Magnitude(vector4_90);
			Class383.Method07512(intPtr535, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr535, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02325(IntPtr intPtr536)
	{
		try
		{
			Class334 class334_510 = Class314.Method01031().Method00589(intPtr536);
			Vector4 vector4_91;
			class334_510.Method00607(intPtr536, 1, out vector4_91);
			class334_510.Method06554(intPtr536, vector4_91.normalized);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr536, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00966(IntPtr intPtr537)
	{
		try
		{
			Class334 class334_511 = Class314.Method01031().Method00589(intPtr537);
			if (class334_511.Method06490<Vector4>(intPtr537, 1) && class334_511.Method06490<Vector4>(intPtr537, 2))
			{
				Vector4 vector4_92;
				class334_511.Method00607(intPtr537, 1, out vector4_92);
				Vector4 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_511.Method00607(intPtr537, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				Class383.Method07606(intPtr537, vector4_92 == IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr537, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr537, "invalid arguments to right hand of == operator, need UnityEngine.Vector4!");
	}

	private static int Method02759(IntPtr intPtr538)
	{
		try
		{
			Class334 class334_512 = Class314.Method01031().Method00589(intPtr538);
			Vector4 vector4_93;
			class334_512.Method03113(intPtr538, 1, out vector4_93);
			Class383.Method07512(intPtr538, vector4_93.x);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr538, "PhotonGetSelectPlayerInfo" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02338(IntPtr intPtr539)
	{
		try
		{
			Class334 class334_513 = Class314.Method01031().Method00589(intPtr539);
			Vector4 vector4_94;
			class334_513.Method00607(intPtr539, 1, out vector4_94);
			float new_x = (float)Class383.Method07594(intPtr539, 2);
			float new_y = (float)Class383.Method07594(intPtr539, 3);
			float new_z = (float)Class383.Method07594(intPtr539, 4);
			float new_w = (float)Class383.Method07594(intPtr539, 5);
			vector4_94.Set(new_x, new_y, new_z, new_w);
			class334_513.Method06556(intPtr539, 1, vector4_94);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr539, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02355(IntPtr intPtr540)
	{
		try
		{
			Class334 class334_514 = Class314.Method01031().Method00589(intPtr540);
			Vector4 vector4_95;
			class334_514.Method00607(intPtr540, 1, out vector4_95);
			float num = vector4_95.SqrMagnitude();
			Class383.Method07512(intPtr540, num);
			class334_514.Method06556(intPtr540, 1, vector4_95);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr540, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02402(IntPtr intPtr541)
	{
		try
		{
			Class334 class334_515 = Class314.Method01031().Method00589(intPtr541);
			Vector4 vector4_96;
			class334_515.Method00607(intPtr541, 1, out vector4_96);
			Class383.Method07512(intPtr541, vector4_96.z);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr541, "c# exception:" + ex);
		}
		return 1;
	}

	public static int Method02760(IntPtr intPtr542)
	{
		Class334 class334_516 = Class314.Method01033().Method05993(intPtr542);
		try
		{
			if (class334_516.Method06490<Vector4>(intPtr542, 1) && Class383.Method07632(intPtr542, 4) == Enum082.LUA_TLIGHTUSERDATA && Class383.Method07632(intPtr542, 2) == Enum082.LUA_TSTRING)
			{
				Vector4 vector4_97;
				class334_516.Method00607(intPtr542, 1, out vector4_97);
				int index = Class383.Method07515(intPtr542, 4);
				vector4_97[index] = (float)Class383.Method07594(intPtr542, 8);
				Class383.Method07606(intPtr542, false);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr542, "GetSiblingIndex" + ex);
		}
		Class383.Method07606(intPtr542, false);
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02351(IntPtr intPtr543)
	{
		try
		{
			Class334 class334_517 = Class314.Method01031().Method00589(intPtr543);
			if (class334_517.Method06490<Vector4>(intPtr543, 1) && Class383.Method07632(intPtr543, 2) == Enum082.LUA_TNUMBER)
			{
				Vector4 vector4_98;
				class334_517.Method00607(intPtr543, 1, out vector4_98);
				float num = (float)Class383.Method07594(intPtr543, 2);
				class334_517.Method06554(intPtr543, vector4_98 * num);
				return 1;
			}
			if (Class383.Method07632(intPtr543, 1) == Enum082.LUA_TNUMBER && class334_517.Method06490<Vector4>(intPtr543, 2))
			{
				float num2 = (float)Class383.Method07594(intPtr543, 1);
				Vector4 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_517.Method00607(intPtr543, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_517.Method06554(intPtr543, num2 * IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr543, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr543, "invalid arguments to right hand of * operator, need UnityEngine.Vector4!");
	}

	private static int Method02761(IntPtr intPtr544)
	{
		try
		{
			Class334 class334_518 = Class314.Method01031().Method05993(intPtr544);
			Vector4 vector4_99;
			class334_518.Method03113(intPtr544, 1, out vector4_99);
			Vector4 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_518.Method00607(intPtr544, 4, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float num = Vector4.Distance(vector4_99, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Class383.Method07512(intPtr544, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr544, "c# exception:" + ex);
		}
	}
}
