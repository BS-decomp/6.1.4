using System;
using UnityEngine;

public class Class209
{
	[Attribute002(typeof(Delegate029))]
	private static int Method04208(IntPtr intPtr916)
	{
		try
		{
			Class334 class334_780 = Class314.Method01031().Method00589(intPtr916);
			int num = Class383.Method07605(intPtr916);
			if (num == 1 && class334_780.Method06490<UnityEngine.Object>(intPtr916, 1))
			{
				UnityEngine.Object obj = (UnityEngine.Object)class334_780.Method02215(intPtr916, 1, typeof(UnityEngine.Object));
				UnityEngine.Object.DestroyObject(obj);
				return 0;
			}
			if (num == 2 && class334_780.Method06490<UnityEngine.Object>(intPtr916, 1) && Class383.Method07632(intPtr916, 2) == Enum082.LUA_TNUMBER)
			{
				UnityEngine.Object obj2 = (UnityEngine.Object)class334_780.Method02215(intPtr916, 1, typeof(UnityEngine.Object));
				float t = (float)Class383.Method07594(intPtr916, 2);
				UnityEngine.Object.DestroyObject(obj2, t);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr916, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr916, "invalid arguments to UnityEngine.Object.DestroyObject!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00976(IntPtr intPtr917)
	{
		try
		{
			Class334 class334_781 = Class314.Method01031().Method00589(intPtr917);
			UnityEngine.Object obj = (UnityEngine.Object)class334_781.Method06511(intPtr917, 1);
			int hashCode = obj.GetHashCode();
			Class383.Method07616(intPtr917, hashCode);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr917, "c# exception:" + ex);
		}
	}

	public static void Method00262(IntPtr intPtr918)
	{
		Class334 class334_782 = Class314.Method01031().Method00589(intPtr918);
		Type typeFromHandle = typeof(UnityEngine.Object);
		Class089.Method02098(typeFromHandle, intPtr918, class334_782, 1, 4, 2, 2);
		Class089.Method02101(intPtr918, -4, "__eq", Method00966);
		Class089.Method02101(intPtr918, -3, "Equals", Method00952);
		Class089.Method02101(intPtr918, -3, "GetHashCode", Method00976);
		Class089.Method02101(intPtr918, -3, "GetInstanceID", Method04210);
		Class089.Method02101(intPtr918, -3, "ToString", Method00971);
		Class089.Method02101(intPtr918, -2, "name", Method04217);
		Class089.Method02101(intPtr918, -2, "hideFlags", Method04211);
		Class089.Method02101(intPtr918, -1, "name", Method04214);
		Class089.Method02101(intPtr918, -1, "hideFlags", Method04216);
		Class089.Method02100(typeFromHandle, intPtr918, class334_782, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr918, Method00271, 8, 0, 0);
		Class089.Method02101(intPtr918, -4, "Instantiate", Method04220);
		Class089.Method02101(intPtr918, -4, "Destroy", Method04223);
		Class089.Method02101(intPtr918, -4, "DestroyImmediate", Method04213);
		Class089.Method02101(intPtr918, -4, "FindObjectsOfType", Method04222);
		Class089.Method02101(intPtr918, -4, "FindObjectOfType", Method04215);
		Class089.Method02101(intPtr918, -4, "DontDestroyOnLoad", Method04218);
		Class089.Method02101(intPtr918, -4, "DestroyObject", Method04208);
		Class089.Method02105(typeFromHandle, intPtr918, class334_782);
	}

	private static int Method04209(IntPtr intPtr919)
	{
		try
		{
			Class334 class334_783 = Class314.Method01031().Method05993(intPtr919);
			UnityEngine.Object obj = (UnityEngine.Object)class334_783.Method06511(intPtr919, 0);
			obj.name = Class383.Method07607(intPtr919, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr919, "__index" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04210(IntPtr intPtr920)
	{
		try
		{
			Class334 class334_784 = Class314.Method01031().Method00589(intPtr920);
			UnityEngine.Object obj = (UnityEngine.Object)class334_784.Method06511(intPtr920, 1);
			int instanceID = obj.GetInstanceID();
			Class383.Method07616(intPtr920, instanceID);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr920, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04211(IntPtr intPtr921)
	{
		try
		{
			Class334 class334_785 = Class314.Method01031().Method00589(intPtr921);
			UnityEngine.Object obj = (UnityEngine.Object)class334_785.Method06511(intPtr921, 1);
			class334_785.Method03480(intPtr921, obj.hideFlags);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr921, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr922)
	{
		try
		{
			Class334 class334_786 = Class314.Method01031().Method00589(intPtr922);
			if (Class383.Method07605(intPtr922) == 1)
			{
				UnityEngine.Object value406 = new UnityEngine.Object();
				class334_786.Method03480(intPtr922, value406);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr922, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr922, "invalid arguments to UnityEngine.Object constructor!");
	}

	private static int Method04212(IntPtr intPtr923)
	{
		try
		{
			Class334 class334_787 = Class314.Method01033().Method05993(intPtr923);
			int num = Class383.Method07605(intPtr923);
			if (num == 0 && class334_787.Method06490<UnityEngine.Object>(intPtr923, 1))
			{
				UnityEngine.Object original = (UnityEngine.Object)class334_787.Method02215(intPtr923, 0, typeof(UnityEngine.Object));
				UnityEngine.Object value407 = UnityEngine.Object.Instantiate(original);
				class334_787.Method03480(intPtr923, value407);
				return 0;
			}
			if (num == 2 && class334_787.Method06490<UnityEngine.Object>(intPtr923, 1) && class334_787.Method06490<Vector3>(intPtr923, 0) && class334_787.Method06490<Quaternion>(intPtr923, 1))
			{
				UnityEngine.Object original2 = (UnityEngine.Object)class334_787.Method02215(intPtr923, 0, typeof(UnityEngine.Object));
				Vector3 vector3_573;
				class334_787.Method00607(intPtr923, 5, out vector3_573);
				Quaternion IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_787.Method00607(intPtr923, 7, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				UnityEngine.Object iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2 = UnityEngine.Object.Instantiate(original2, vector3_573, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_787.Method03480(intPtr923, iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr923, "-Drop" + ex);
		}
		return Class383.Method07549(intPtr923, "CaseWheel");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04213(IntPtr intPtr924)
	{
		try
		{
			Class334 class334_788 = Class314.Method01031().Method00589(intPtr924);
			int num = Class383.Method07605(intPtr924);
			if (num == 1 && class334_788.Method06490<UnityEngine.Object>(intPtr924, 1))
			{
				UnityEngine.Object obj = (UnityEngine.Object)class334_788.Method02215(intPtr924, 1, typeof(UnityEngine.Object));
				UnityEngine.Object.DestroyImmediate(obj);
				return 0;
			}
			if (num == 2 && class334_788.Method06490<UnityEngine.Object>(intPtr924, 1) && Class383.Method07632(intPtr924, 2) == Enum082.LUA_TBOOLEAN)
			{
				UnityEngine.Object obj2 = (UnityEngine.Object)class334_788.Method02215(intPtr924, 1, typeof(UnityEngine.Object));
				bool allowDestroyingAssets = Class383.Method07539(intPtr924, 2);
				UnityEngine.Object.DestroyImmediate(obj2, allowDestroyingAssets);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr924, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr924, "invalid arguments to UnityEngine.Object.DestroyImmediate!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04214(IntPtr intPtr925)
	{
		try
		{
			Class334 class334_789 = Class314.Method01031().Method00589(intPtr925);
			UnityEngine.Object obj = (UnityEngine.Object)class334_789.Method06511(intPtr925, 1);
			obj.name = Class383.Method07607(intPtr925, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr925, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04215(IntPtr intPtr926)
	{
		try
		{
			Class334 class334_790 = Class314.Method01031().Method00589(intPtr926);
			Type type = (Type)class334_790.Method02215(intPtr926, 1, typeof(Type));
			UnityEngine.Object value408 = UnityEngine.Object.FindObjectOfType(type);
			class334_790.Method03480(intPtr926, value408);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr926, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04216(IntPtr intPtr927)
	{
		try
		{
			Class334 class334_791 = Class314.Method01031().Method00589(intPtr927);
			UnityEngine.Object obj = (UnityEngine.Object)class334_791.Method06511(intPtr927, 1);
			HideFlags hideFlags1;
			class334_791.Method00607(intPtr927, 2, out hideFlags1);
			obj.hideFlags = hideFlags1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr927, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04217(IntPtr intPtr928)
	{
		try
		{
			Class334 class334_792 = Class314.Method01031().Method00589(intPtr928);
			UnityEngine.Object obj = (UnityEngine.Object)class334_792.Method06511(intPtr928, 1);
			Class383.Method07555(intPtr928, obj.name);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr928, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00966(IntPtr intPtr929)
	{
		try
		{
			Class334 class334_793 = Class314.Method01031().Method00589(intPtr929);
			if (class334_793.Method06490<UnityEngine.Object>(intPtr929, 1) && class334_793.Method06490<UnityEngine.Object>(intPtr929, 2))
			{
				UnityEngine.Object obj = (UnityEngine.Object)class334_793.Method02215(intPtr929, 1, typeof(UnityEngine.Object));
				UnityEngine.Object obj2 = (UnityEngine.Object)class334_793.Method02215(intPtr929, 2, typeof(UnityEngine.Object));
				Class383.Method07606(intPtr929, obj == obj2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr929, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr929, "invalid arguments to right hand of == operator, need UnityEngine.Object!");
	}

	private static int Method01632(IntPtr intPtr930)
	{
		try
		{
			Class334 class334_794 = Class314.Method01031().Method00589(intPtr930);
			if (Class383.Method07605(intPtr930) == 0)
			{
				UnityEngine.Object value409 = new UnityEngine.Object();
				class334_794.Method03480(intPtr930, value409);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr930, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr930, "GqEoJ7ESkw==");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04218(IntPtr intPtr931)
	{
		try
		{
			Class334 class334_795 = Class314.Method01031().Method00589(intPtr931);
			UnityEngine.Object target = (UnityEngine.Object)class334_795.Method02215(intPtr931, 1, typeof(UnityEngine.Object));
			UnityEngine.Object.DontDestroyOnLoad(target);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr931, "c# exception:" + ex);
		}
	}

	private static int Method04219(IntPtr intPtr932)
	{
		try
		{
			Class334 class334_796 = Class314.Method01033().Method00589(intPtr932);
			Type type = (Type)class334_796.Method02215(intPtr932, 0, typeof(Type));
			UnityEngine.Object[] arrayOfObject61 = UnityEngine.Object.FindObjectsOfType(type);
			class334_796.Method03480(intPtr932, arrayOfObject61);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr932, ".ctor" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04220(IntPtr intPtr933)
	{
		try
		{
			Class334 class334_797 = Class314.Method01031().Method00589(intPtr933);
			int num = Class383.Method07605(intPtr933);
			if (num == 1 && class334_797.Method06490<UnityEngine.Object>(intPtr933, 1))
			{
				UnityEngine.Object original = (UnityEngine.Object)class334_797.Method02215(intPtr933, 1, typeof(UnityEngine.Object));
				UnityEngine.Object value410 = UnityEngine.Object.Instantiate(original);
				class334_797.Method03480(intPtr933, value410);
				return 1;
			}
			if (num == 3 && class334_797.Method06490<UnityEngine.Object>(intPtr933, 1) && class334_797.Method06490<Vector3>(intPtr933, 2) && class334_797.Method06490<Quaternion>(intPtr933, 3))
			{
				UnityEngine.Object original2 = (UnityEngine.Object)class334_797.Method02215(intPtr933, 1, typeof(UnityEngine.Object));
				Vector3 vector3_574;
				class334_797.Method00607(intPtr933, 2, out vector3_574);
				Quaternion IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_797.Method00607(intPtr933, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				UnityEngine.Object iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2 = UnityEngine.Object.Instantiate(original2, vector3_574, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_797.Method03480(intPtr933, iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr933, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr933, "invalid arguments to UnityEngine.Object.Instantiate!");
	}

	private static int Method04221(IntPtr intPtr934)
	{
		try
		{
			Class334 class334_798 = Class314.Method01031().Method05992(intPtr934);
			int num = Class383.Method07605(intPtr934);
			if (num == 1 && class334_798.Method06490<UnityEngine.Object>(intPtr934, 1))
			{
				UnityEngine.Object obj = (UnityEngine.Object)class334_798.Method02215(intPtr934, 1, typeof(UnityEngine.Object));
				UnityEngine.Object.DestroyObject(obj);
				return 0;
			}
			if (num == 7 && class334_798.Method06490<UnityEngine.Object>(intPtr934, 0) && Class383.Method07632(intPtr934, 0) == Enum082.LUA_TBOOLEAN)
			{
				UnityEngine.Object obj2 = (UnityEngine.Object)class334_798.Method02215(intPtr934, 1, typeof(UnityEngine.Object));
				float t = (float)Class383.Method07594(intPtr934, 3);
				UnityEngine.Object.DestroyObject(obj2, t);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr934, "Bystander Win" + ex);
		}
		return Class383.Method07549(intPtr934, "PhotonSetWeapon");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04222(IntPtr intPtr935)
	{
		try
		{
			Class334 class334_799 = Class314.Method01031().Method00589(intPtr935);
			Type type = (Type)class334_799.Method02215(intPtr935, 1, typeof(Type));
			UnityEngine.Object[] arrayOfObject62 = UnityEngine.Object.FindObjectsOfType(type);
			class334_799.Method03480(intPtr935, arrayOfObject62);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr935, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04223(IntPtr intPtr936)
	{
		try
		{
			Class334 class334_800 = Class314.Method01031().Method00589(intPtr936);
			int num = Class383.Method07605(intPtr936);
			if (num == 1 && class334_800.Method06490<UnityEngine.Object>(intPtr936, 1))
			{
				UnityEngine.Object obj = (UnityEngine.Object)class334_800.Method02215(intPtr936, 1, typeof(UnityEngine.Object));
				UnityEngine.Object.Destroy(obj);
				return 0;
			}
			if (num == 2 && class334_800.Method06490<UnityEngine.Object>(intPtr936, 1) && Class383.Method07632(intPtr936, 2) == Enum082.LUA_TNUMBER)
			{
				UnityEngine.Object obj2 = (UnityEngine.Object)class334_800.Method02215(intPtr936, 1, typeof(UnityEngine.Object));
				float t = (float)Class383.Method07594(intPtr936, 2);
				UnityEngine.Object.Destroy(obj2, t);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr936, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr936, "invalid arguments to UnityEngine.Object.Destroy!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00971(IntPtr intPtr937)
	{
		try
		{
			Class334 class334_801 = Class314.Method01031().Method00589(intPtr937);
			UnityEngine.Object obj = (UnityEngine.Object)class334_801.Method06511(intPtr937, 1);
			string text2043 = obj.ToString();
			Class383.Method07555(intPtr937, text2043);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr937, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00952(IntPtr intPtr938)
	{
		try
		{
			Class334 class334_802 = Class314.Method01031().Method00589(intPtr938);
			UnityEngine.Object obj = (UnityEngine.Object)class334_802.Method06511(intPtr938, 1);
			object o = class334_802.Method02215(intPtr938, 2, typeof(object));
			bool flag1507 = obj.Equals(o);
			Class383.Method07606(intPtr938, flag1507);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr938, "c# exception:" + ex);
		}
	}
}
