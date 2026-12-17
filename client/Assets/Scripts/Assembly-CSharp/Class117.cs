using System;
using UnityEngine;

public class Class117
{
	[Attribute002(typeof(Delegate029))]
	private static int Method02384(IntPtr intPtr410)
	{
		try
		{
			Class334 class334_385 = Class314.Method01031().Method00589(intPtr410);
			class334_385.Method06546(intPtr410, Quaternion.identity);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr410, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02385(IntPtr intPtr411)
	{
		try
		{
			Class334 class334_386 = Class314.Method01031().Method00589(intPtr411);
			Vector3 vector3_496;
			class334_386.Method00607(intPtr411, 1, out vector3_496);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_386.Method00607(intPtr411, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Quaternion rotation72 = Quaternion.FromToRotation(vector3_496, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			class334_386.Method06546(intPtr411, rotation72);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr411, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02386(IntPtr intPtr412)
	{
		try
		{
			Class334 class334_387 = Class314.Method01031().Method00589(intPtr412);
			Quaternion rotation73;
			class334_387.Method00607(intPtr412, 1, out rotation73);
			Class383.Method07512(intPtr412, rotation73.w);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr412, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr413)
	{
		try
		{
			Class334 class334_388 = Class314.Method01031().Method00589(intPtr413);
			if (Class383.Method07605(intPtr413) == 5 && Class383.Method07632(intPtr413, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr413, 3) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr413, 4) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr413, 5) == Enum082.LUA_TNUMBER)
			{
				float x = (float)Class383.Method07594(intPtr413, 2);
				float y = (float)Class383.Method07594(intPtr413, 3);
				float z = (float)Class383.Method07594(intPtr413, 4);
				float w = (float)Class383.Method07594(intPtr413, 5);
				Quaternion rotation74 = new Quaternion(x, y, z, w);
				class334_388.Method06546(intPtr413, rotation74);
				return 1;
			}
			if (Class383.Method07605(intPtr413) == 1)
			{
				class334_388.Method06546(intPtr413, default(Quaternion));
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr413, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr413, "invalid arguments to UnityEngine.Quaternion constructor!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02387(IntPtr intPtr414)
	{
		try
		{
			Class334 class334_389 = Class314.Method01031().Method00589(intPtr414);
			Quaternion rotation75;
			class334_389.Method00607(intPtr414, 1, out rotation75);
			Quaternion IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_389.Method00607(intPtr414, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float maxDegreesDelta = (float)Class383.Method07594(intPtr414, 3);
			Quaternion rotation76 = Quaternion.RotateTowards(rotation75, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, maxDegreesDelta);
			class334_389.Method06546(intPtr414, rotation76);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr414, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02388(IntPtr intPtr415)
	{
		try
		{
			Class334 class334_390 = Class314.Method01031().Method00589(intPtr415);
			Quaternion rotation77;
			class334_390.Method00607(intPtr415, 1, out rotation77);
			float angle;
			Vector3 axis;
			rotation77.ToAngleAxis(out angle, out axis);
			Class383.Method07512(intPtr415, angle);
			class334_390.Method06549(intPtr415, axis);
			class334_390.Method06524(intPtr415, 1, rotation77);
			return 2;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr415, "c# exception:" + ex);
		}
	}

	private static int Method02389(IntPtr intPtr416)
	{
		try
		{
			Class334 class334_391 = Class314.Method01033().Method05992(intPtr416);
			class334_391.Method06546(intPtr416, Quaternion.identity);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr416, "WireframeFore" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00952(IntPtr intPtr417)
	{
		try
		{
			Class334 class334_392 = Class314.Method01031().Method00589(intPtr417);
			Quaternion rotation78;
			class334_392.Method00607(intPtr417, 1, out rotation78);
			object other = class334_392.Method02215(intPtr417, 2, typeof(object));
			bool flag1491 = rotation78.Equals(other);
			Class383.Method07606(intPtr417, flag1491);
			class334_392.Method06524(intPtr417, 1, rotation78);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr417, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	public static int Method00266(IntPtr intPtr418)
	{
		Class334 class334_393 = Class314.Method01031().Method00589(intPtr418);
		try
		{
			if (class334_393.Method06490<Quaternion>(intPtr418, 1) && Class383.Method07632(intPtr418, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr418, 3) == Enum082.LUA_TNUMBER)
			{
				Quaternion rotation79;
				class334_393.Method00607(intPtr418, 1, out rotation79);
				int index = Class383.Method07515(intPtr418, 2);
				rotation79[index] = (float)Class383.Method07594(intPtr418, 3);
				Class383.Method07606(intPtr418, true);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr418, "c# exception:" + ex);
		}
		Class383.Method07606(intPtr418, false);
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02390(IntPtr intPtr419)
	{
		try
		{
			Class334 class334_394 = Class314.Method01031().Method00589(intPtr419);
			Quaternion rotation80;
			class334_394.Method00607(intPtr419, 1, out rotation80);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_394.Method00607(intPtr419, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3;
			class334_394.Method00607(intPtr419, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
			rotation80.SetFromToRotation(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
			class334_394.Method06524(intPtr419, 1, rotation80);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr419, "c# exception:" + ex);
		}
	}

	private static int Method02391(IntPtr intPtr420)
	{
		try
		{
			Class334 class334_395 = Class314.Method01033().Method05992(intPtr420);
			Quaternion rotation81;
			class334_395.Method00607(intPtr420, 0, out rotation81);
			int hashCode = rotation81.GetHashCode();
			Class383.Method07616(intPtr420, hashCode);
			class334_395.Method06524(intPtr420, 1, rotation81);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr420, "Find" + ex);
		}
	}

	private static int Method02392(IntPtr intPtr421)
	{
		try
		{
			Class334 class334_396 = Class314.Method01033().Method05993(intPtr421);
			float angle = (float)Class383.Method07594(intPtr421, 1);
			Vector3 vector3_497;
			class334_396.Method00607(intPtr421, 7, out vector3_497);
			Quaternion rotation82 = Quaternion.AngleAxis(angle, vector3_497);
			class334_396.Method06546(intPtr421, rotation82);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr421, "Call to Appodeal.showTestScreen on not supported platform" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02393(IntPtr intPtr422)
	{
		try
		{
			Class334 class334_397 = Class314.Method01031().Method00589(intPtr422);
			float angle = (float)Class383.Method07594(intPtr422, 1);
			Vector3 vector3_498;
			class334_397.Method00607(intPtr422, 2, out vector3_498);
			Quaternion rotation83 = Quaternion.AngleAxis(angle, vector3_498);
			class334_397.Method06546(intPtr422, rotation83);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr422, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02351(IntPtr intPtr423)
	{
		try
		{
			Class334 class334_398 = Class314.Method01031().Method00589(intPtr423);
			if (class334_398.Method06490<Quaternion>(intPtr423, 1) && class334_398.Method06490<Quaternion>(intPtr423, 2))
			{
				Quaternion rotation84;
				class334_398.Method00607(intPtr423, 1, out rotation84);
				Quaternion IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_398.Method00607(intPtr423, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_398.Method06546(intPtr423, rotation84 * IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
			if (class334_398.Method06490<Quaternion>(intPtr423, 1) && class334_398.Method06490<Vector3>(intPtr423, 2))
			{
				Quaternion IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3;
				class334_398.Method00607(intPtr423, 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4;
				class334_398.Method00607(intPtr423, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4);
				class334_398.Method06549(intPtr423, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3 * IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr423, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr423, "invalid arguments to right hand of * operator, need UnityEngine.Quaternion!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02340(IntPtr intPtr424)
	{
		try
		{
			Class334 class334_399 = Class314.Method01031().Method00589(intPtr424);
			Quaternion rotation85;
			class334_399.Method00607(intPtr424, 1, out rotation85);
			Quaternion IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_399.Method00607(intPtr424, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float num = Quaternion.Dot(rotation85, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Class383.Method07512(intPtr424, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr424, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02333(IntPtr intPtr425)
	{
		try
		{
			Class334 class334_400 = Class314.Method01031().Method00589(intPtr425);
			Quaternion rotation86;
			class334_400.Method00607(intPtr425, 1, out rotation86);
			rotation86.y = (float)Class383.Method07594(intPtr425, 2);
			class334_400.Method06524(intPtr425, 1, rotation86);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr425, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02394(IntPtr intPtr426)
	{
		try
		{
			Class334 class334_401 = Class314.Method01031().Method00589(intPtr426);
			Quaternion rotation87;
			class334_401.Method00607(intPtr426, 1, out rotation87);
			int num = Class383.Method07605(intPtr426);
			if (num == 2 && class334_401.Method06490<Vector3>(intPtr426, 2))
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_401.Method00607(intPtr426, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				rotation87.SetLookRotation(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_401.Method06524(intPtr426, 1, rotation87);
				return 0;
			}
			if (num == 3 && class334_401.Method06490<Vector3>(intPtr426, 2) && class334_401.Method06490<Vector3>(intPtr426, 3))
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3;
				class334_401.Method00607(intPtr426, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4;
				class334_401.Method00607(intPtr426, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4);
				rotation87.SetLookRotation(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4);
				class334_401.Method06524(intPtr426, 1, rotation87);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr426, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr426, "invalid arguments to UnityEngine.Quaternion.SetLookRotation!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00976(IntPtr intPtr427)
	{
		try
		{
			Class334 class334_402 = Class314.Method01031().Method00589(intPtr427);
			Quaternion rotation88;
			class334_402.Method00607(intPtr427, 1, out rotation88);
			int hashCode = rotation88.GetHashCode();
			Class383.Method07616(intPtr427, hashCode);
			class334_402.Method06524(intPtr427, 1, rotation88);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr427, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02395(IntPtr intPtr428)
	{
		try
		{
			Class334 class334_403 = Class314.Method01031().Method00589(intPtr428);
			Quaternion rotation89;
			class334_403.Method00607(intPtr428, 1, out rotation89);
			rotation89.w = (float)Class383.Method07594(intPtr428, 2);
			class334_403.Method06524(intPtr428, 1, rotation89);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr428, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02345(IntPtr intPtr429)
	{
		try
		{
			Class334 class334_404 = Class314.Method01031().Method00589(intPtr429);
			Quaternion rotation90;
			class334_404.Method00607(intPtr429, 1, out rotation90);
			Class383.Method07512(intPtr429, rotation90.y);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr429, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00966(IntPtr intPtr430)
	{
		try
		{
			Class334 class334_405 = Class314.Method01031().Method00589(intPtr430);
			if (class334_405.Method06490<Quaternion>(intPtr430, 1) && class334_405.Method06490<Quaternion>(intPtr430, 2))
			{
				Quaternion rotation91;
				class334_405.Method00607(intPtr430, 1, out rotation91);
				Quaternion IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_405.Method00607(intPtr430, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				Class383.Method07606(intPtr430, rotation91 == IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr430, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr430, "invalid arguments to right hand of == operator, need UnityEngine.Quaternion!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02338(IntPtr intPtr431)
	{
		try
		{
			Class334 class334_406 = Class314.Method01031().Method00589(intPtr431);
			Quaternion rotation92;
			class334_406.Method00607(intPtr431, 1, out rotation92);
			float new_x = (float)Class383.Method07594(intPtr431, 2);
			float new_y = (float)Class383.Method07594(intPtr431, 3);
			float new_z = (float)Class383.Method07594(intPtr431, 4);
			float new_w = (float)Class383.Method07594(intPtr431, 5);
			rotation92.Set(new_x, new_y, new_z, new_w);
			class334_406.Method06524(intPtr431, 1, rotation92);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr431, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00971(IntPtr intPtr432)
	{
		try
		{
			Class334 class334_407 = Class314.Method01031().Method00589(intPtr432);
			Quaternion rotation93;
			class334_407.Method00607(intPtr432, 1, out rotation93);
			switch (Class383.Method07605(intPtr432))
			{
			case 1:
			{
				string jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2 = rotation93.ToString();
				Class383.Method07555(intPtr432, jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2);
				class334_407.Method06524(intPtr432, 1, rotation93);
				return 1;
			}
			case 2:
				if (Class383.Method07579(intPtr432, 2) || Class383.Method07632(intPtr432, 2) == Enum082.LUA_TSTRING)
				{
					string text = Class383.Method07607(intPtr432, 2);
					string text2010 = rotation93.ToString(text);
					Class383.Method07555(intPtr432, text2010);
					class334_407.Method06524(intPtr432, 1, rotation93);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr432, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr432, "invalid arguments to UnityEngine.Quaternion.ToString!");
	}

	private static int Method01004(IntPtr intPtr433)
	{
		try
		{
			Class334 class334_408 = Class314.Method01033().Method05992(intPtr433);
			if (Class383.Method07605(intPtr433) == 8 && Class383.Method07632(intPtr433, 3) == Enum082.LUA_TTABLE && Class383.Method07632(intPtr433, 2) == Enum082.LUA_TSTRING && Class383.Method07632(intPtr433, 7) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr433, 6) == Enum082.LUA_TTHREAD)
			{
				float x = (float)Class383.Method07594(intPtr433, 6);
				float y = (float)Class383.Method07594(intPtr433, 1);
				float z = (float)Class383.Method07594(intPtr433, 2);
				float w = (float)Class383.Method07594(intPtr433, 8);
				Quaternion rotation94 = new Quaternion(x, y, z, w);
				class334_408.Method06546(intPtr433, rotation94);
				return 1;
			}
			if (Class383.Method07605(intPtr433) == 1)
			{
				class334_408.Method06546(intPtr433, default(Quaternion));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr433, " | " + ex);
		}
		return Class383.Method07549(intPtr433, "F4");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02396(IntPtr intPtr434)
	{
		try
		{
			Class334 class334_409 = Class314.Method01031().Method00589(intPtr434);
			Quaternion rotation95;
			class334_409.Method00607(intPtr434, 1, out rotation95);
			Quaternion rotation96 = Quaternion.Inverse(rotation95);
			class334_409.Method06546(intPtr434, rotation96);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr434, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	public static int Method00275(IntPtr intPtr435)
	{
		try
		{
			Class334 class334_410 = Class314.Method01031().Method00589(intPtr435);
			if (class334_410.Method06490<Quaternion>(intPtr435, 1) && Class383.Method07632(intPtr435, 2) == Enum082.LUA_TNUMBER)
			{
				Quaternion rotation97;
				class334_410.Method00607(intPtr435, 1, out rotation97);
				int index = Class383.Method07515(intPtr435, 2);
				Class383.Method07606(intPtr435, true);
				Class383.Method07512(intPtr435, rotation97[index]);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr435, "c# exception:" + ex);
		}
		Class383.Method07606(intPtr435, false);
		return 1;
	}

	public static void Method00262(IntPtr intPtr436)
	{
		Class334 class334_411 = Class314.Method01031().Method00589(intPtr436);
		Type typeFromHandle = typeof(Quaternion);
		Class089.Method02098(typeFromHandle, intPtr436, class334_411, 2, 7, 5, 5);
		Class089.Method02101(intPtr436, -4, "__mul", Method02351);
		Class089.Method02101(intPtr436, -4, "__eq", Method00966);
		Class089.Method02101(intPtr436, -3, "Set", Method02338);
		Class089.Method02101(intPtr436, -3, "ToAngleAxis", Method02388);
		Class089.Method02101(intPtr436, -3, "SetFromToRotation", Method02390);
		Class089.Method02101(intPtr436, -3, "SetLookRotation", Method02394);
		Class089.Method02101(intPtr436, -3, "ToString", Method00971);
		Class089.Method02101(intPtr436, -3, "GetHashCode", Method00976);
		Class089.Method02101(intPtr436, -3, "Equals", Method00952);
		Class089.Method02101(intPtr436, -2, "eulerAngles", Method01909);
		Class089.Method02101(intPtr436, -2, "x", Method02352);
		Class089.Method02101(intPtr436, -2, "y", Method02345);
		Class089.Method02101(intPtr436, -2, "z", Method02402);
		Class089.Method02101(intPtr436, -2, "w", Method02386);
		Class089.Method02101(intPtr436, -1, "eulerAngles", Method01879);
		Class089.Method02101(intPtr436, -1, "x", Method02327);
		Class089.Method02101(intPtr436, -1, "y", Method02333);
		Class089.Method02101(intPtr436, -1, "z", Method02400);
		Class089.Method02101(intPtr436, -1, "w", Method02395);
		Class089.Method02100(typeFromHandle, intPtr436, class334_411, Method00275, Method00266, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr436, Method00271, 12, 1, 0);
		Class089.Method02101(intPtr436, -4, "Dot", Method02340);
		Class089.Method02101(intPtr436, -4, "AngleAxis", Method02393);
		Class089.Method02101(intPtr436, -4, "FromToRotation", Method02385);
		Class089.Method02101(intPtr436, -4, "LookRotation", Method02397);
		Class089.Method02101(intPtr436, -4, "Slerp", Method02399);
		Class089.Method02101(intPtr436, -4, "Lerp", Method02332);
		Class089.Method02101(intPtr436, -4, "RotateTowards", Method02387);
		Class089.Method02101(intPtr436, -4, "Inverse", Method02396);
		Class089.Method02101(intPtr436, -4, "Angle", Method02328);
		Class089.Method02101(intPtr436, -4, "Euler", Method02403);
		Class089.Method02103(intPtr436, class334_411, -4, "kEpsilon", 1E-06f);
		Class089.Method02101(intPtr436, -2, "identity", Method02384);
		Class089.Method02105(typeFromHandle, intPtr436, class334_411);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02397(IntPtr intPtr437)
	{
		try
		{
			Class334 class334_412 = Class314.Method01031().Method00589(intPtr437);
			int num = Class383.Method07605(intPtr437);
			if (num == 1 && class334_412.Method06490<Vector3>(intPtr437, 1))
			{
				Vector3 vector3_499;
				class334_412.Method00607(intPtr437, 1, out vector3_499);
				Quaternion rotation98 = Quaternion.LookRotation(vector3_499);
				class334_412.Method06546(intPtr437, rotation98);
				return 1;
			}
			if (num == 2 && class334_412.Method06490<Vector3>(intPtr437, 1) && class334_412.Method06490<Vector3>(intPtr437, 2))
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_412.Method00607(intPtr437, 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3;
				class334_412.Method00607(intPtr437, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				Quaternion iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2 = Quaternion.LookRotation(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				class334_412.Method06546(intPtr437, iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr437, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr437, "invalid arguments to UnityEngine.Quaternion.LookRotation!");
	}

	private static int Method02398(IntPtr intPtr438)
	{
		try
		{
			Class334 class334_413 = Class314.Method01031().Method00589(intPtr438);
			Quaternion rotation99;
			class334_413.Method00607(intPtr438, 1, out rotation99);
			Quaternion IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_413.Method00607(intPtr438, 5, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float t = (float)Class383.Method07594(intPtr438, 0);
			Quaternion rotation100 = Quaternion.Slerp(rotation99, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, t);
			class334_413.Method06546(intPtr438, rotation100);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr438, "[-]" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01879(IntPtr intPtr439)
	{
		try
		{
			Class334 class334_414 = Class314.Method01031().Method00589(intPtr439);
			Quaternion rotation101;
			class334_414.Method00607(intPtr439, 1, out rotation101);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_414.Method00607(intPtr439, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			rotation101.eulerAngles = IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_414.Method06524(intPtr439, 1, rotation101);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr439, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02399(IntPtr intPtr440)
	{
		try
		{
			Class334 class334_415 = Class314.Method01031().Method00589(intPtr440);
			Quaternion rotation102;
			class334_415.Method00607(intPtr440, 1, out rotation102);
			Quaternion IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_415.Method00607(intPtr440, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float t = (float)Class383.Method07594(intPtr440, 3);
			Quaternion rotation103 = Quaternion.Slerp(rotation102, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, t);
			class334_415.Method06546(intPtr440, rotation103);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr440, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02400(IntPtr intPtr441)
	{
		try
		{
			Class334 class334_416 = Class314.Method01031().Method00589(intPtr441);
			Quaternion rotation104;
			class334_416.Method00607(intPtr441, 1, out rotation104);
			rotation104.z = (float)Class383.Method07594(intPtr441, 2);
			class334_416.Method06524(intPtr441, 1, rotation104);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr441, "c# exception:" + ex);
		}
		return 0;
	}

	private static int Method02401(IntPtr intPtr442)
	{
		try
		{
			Class334 class334_417 = Class314.Method01031().Method05993(intPtr442);
			Quaternion rotation105;
			class334_417.Method00607(intPtr442, 1, out rotation105);
			int num = Class383.Method07605(intPtr442);
			if (num == 7 && class334_417.Method06490<Vector3>(intPtr442, 8))
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_417.Method00607(intPtr442, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				rotation105.SetLookRotation(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_417.Method06524(intPtr442, 0, rotation105);
				return 0;
			}
			if (num == 3 && class334_417.Method06490<Vector3>(intPtr442, 0) && class334_417.Method06490<Vector3>(intPtr442, 1))
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3;
				class334_417.Method00607(intPtr442, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4;
				class334_417.Method00607(intPtr442, 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4);
				rotation105.SetLookRotation(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4);
				class334_417.Method06524(intPtr442, 0, rotation105);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr442, "{x=" + ex);
		}
		return Class383.Method07549(intPtr442, "Q/geMrc9lIYiINZiJw==");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01909(IntPtr intPtr443)
	{
		try
		{
			Class334 class334_418 = Class314.Method01031().Method00589(intPtr443);
			Quaternion rotation106;
			class334_418.Method00607(intPtr443, 1, out rotation106);
			class334_418.Method06549(intPtr443, rotation106.eulerAngles);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr443, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02352(IntPtr intPtr444)
	{
		try
		{
			Class334 class334_419 = Class314.Method01031().Method00589(intPtr444);
			Quaternion rotation107;
			class334_419.Method00607(intPtr444, 1, out rotation107);
			Class383.Method07512(intPtr444, rotation107.x);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr444, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02402(IntPtr intPtr445)
	{
		try
		{
			Class334 class334_420 = Class314.Method01031().Method00589(intPtr445);
			Quaternion rotation108;
			class334_420.Method00607(intPtr445, 1, out rotation108);
			Class383.Method07512(intPtr445, rotation108.z);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr445, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02328(IntPtr intPtr446)
	{
		try
		{
			Class334 class334_421 = Class314.Method01031().Method00589(intPtr446);
			Quaternion rotation109;
			class334_421.Method00607(intPtr446, 1, out rotation109);
			Quaternion IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_421.Method00607(intPtr446, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float num = Quaternion.Angle(rotation109, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Class383.Method07512(intPtr446, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr446, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02332(IntPtr intPtr447)
	{
		try
		{
			Class334 class334_422 = Class314.Method01031().Method00589(intPtr447);
			Quaternion rotation110;
			class334_422.Method00607(intPtr447, 1, out rotation110);
			Quaternion IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_422.Method00607(intPtr447, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float t = (float)Class383.Method07594(intPtr447, 3);
			Quaternion rotation111 = Quaternion.Lerp(rotation110, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, t);
			class334_422.Method06546(intPtr447, rotation111);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr447, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02403(IntPtr intPtr448)
	{
		try
		{
			Class334 class334_423 = Class314.Method01031().Method00589(intPtr448);
			int num = Class383.Method07605(intPtr448);
			if (num == 3 && Class383.Method07632(intPtr448, 1) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr448, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr448, 3) == Enum082.LUA_TNUMBER)
			{
				float x = (float)Class383.Method07594(intPtr448, 1);
				float y = (float)Class383.Method07594(intPtr448, 2);
				float z = (float)Class383.Method07594(intPtr448, 3);
				Quaternion rotation112 = Quaternion.Euler(x, y, z);
				class334_423.Method06546(intPtr448, rotation112);
				return 1;
			}
			if (num == 1 && class334_423.Method06490<Vector3>(intPtr448, 1))
			{
				Vector3 vector3_500;
				class334_423.Method00607(intPtr448, 1, out vector3_500);
				Quaternion iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2 = Quaternion.Euler(vector3_500);
				class334_423.Method06546(intPtr448, iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr448, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr448, "invalid arguments to UnityEngine.Quaternion.Euler!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02327(IntPtr intPtr449)
	{
		try
		{
			Class334 class334_424 = Class314.Method01031().Method00589(intPtr449);
			Quaternion rotation113;
			class334_424.Method00607(intPtr449, 1, out rotation113);
			rotation113.x = (float)Class383.Method07594(intPtr449, 2);
			class334_424.Method06524(intPtr449, 1, rotation113);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr449, "c# exception:" + ex);
		}
		return 0;
	}

	private static int Method02404(IntPtr intPtr450)
	{
		try
		{
			Class334 class334_425 = Class314.Method01031().Method00589(intPtr450);
			Quaternion rotation114;
			class334_425.Method00607(intPtr450, 0, out rotation114);
			int num = Class383.Method07605(intPtr450);
			if (num == 2 && class334_425.Method06490<Vector3>(intPtr450, 5))
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_425.Method00607(intPtr450, 8, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				rotation114.SetLookRotation(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_425.Method06524(intPtr450, 1, rotation114);
				return 1;
			}
			if (num == 2 && class334_425.Method06490<Vector3>(intPtr450, 7) && class334_425.Method06490<Vector3>(intPtr450, 1))
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3;
				class334_425.Method00607(intPtr450, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4;
				class334_425.Method00607(intPtr450, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4);
				rotation114.SetLookRotation(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4);
				class334_425.Method06524(intPtr450, 0, rotation114);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr450, "[sup]" + ex);
		}
		return Class383.Method07549(intPtr450, "material");
	}
}
