using System;
using System.Collections;
using UnityEngine;

public class Class084
{
	[Attribute002(typeof(Delegate029))]
	private static int Method01879(IntPtr intPtr224)
	{
		try
		{
			Class334 class334_212 = Class314.Method01031().Method00589(intPtr224);
			Transform transform = (Transform)class334_212.Method06511(intPtr224, 1);
			Vector3 vector3_470;
			class334_212.Method00607(intPtr224, 2, out vector3_470);
			transform.eulerAngles = vector3_470;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr224, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00282(IntPtr intPtr225)
	{
		try
		{
			Class334 class334_213 = Class314.Method01031().Method00589(intPtr225);
			Transform transform = (Transform)class334_213.Method06511(intPtr225, 1);
			string name = Class383.Method07607(intPtr225, 2);
			Transform transform257 = transform.Find(name);
			class334_213.Method03480(intPtr225, transform257);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr225, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01880(IntPtr intPtr226)
	{
		try
		{
			Class334 class334_214 = Class314.Method01031().Method00589(intPtr226);
			Transform transform = (Transform)class334_214.Method06511(intPtr226, 1);
			class334_214.Method03480(intPtr226, transform.localToWorldMatrix);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr226, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01881(IntPtr intPtr227)
	{
		try
		{
			Class334 class334_215 = Class314.Method01031().Method00589(intPtr227);
			Transform transform = (Transform)class334_215.Method06511(intPtr227, 1);
			string name = Class383.Method07607(intPtr227, 2);
			Transform transform258 = transform.Find(name);
			class334_215.Method03480(intPtr227, transform258);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr227, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00283(IntPtr intPtr228)
	{
		try
		{
			Class334 class334_216 = Class314.Method01031().Method00589(intPtr228);
			Transform transform = (Transform)class334_216.Method06511(intPtr228, 1);
			IEnumerator enumerator = transform.GetEnumerator();
			class334_216.Method06501(intPtr228, enumerator);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr228, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01882(IntPtr intPtr229)
	{
		try
		{
			Class334 class334_217 = Class314.Method01031().Method00589(intPtr229);
			Transform transform = (Transform)class334_217.Method06511(intPtr229, 1);
			Vector3 vector3_471;
			class334_217.Method00607(intPtr229, 2, out vector3_471);
			transform.position = vector3_471;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr229, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01883(IntPtr intPtr230)
	{
		try
		{
			Class334 class334_218 = Class314.Method01031().Method00589(intPtr230);
			Transform transform = (Transform)class334_218.Method06511(intPtr230, 1);
			int num = Class383.Method07605(intPtr230);
			if (num == 4 && Class383.Method07632(intPtr230, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr230, 3) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr230, 4) == Enum082.LUA_TNUMBER)
			{
				float x = (float)Class383.Method07594(intPtr230, 2);
				float y = (float)Class383.Method07594(intPtr230, 3);
				float z = (float)Class383.Method07594(intPtr230, 4);
				Vector3 vector3_472 = transform.TransformPoint(x, y, z);
				class334_218.Method06549(intPtr230, vector3_472);
				return 1;
			}
			if (num == 2 && class334_218.Method06490<Vector3>(intPtr230, 2))
			{
				Vector3 vector3_473;
				class334_218.Method00607(intPtr230, 2, out vector3_473);
				Vector3 iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2 = transform.TransformPoint(vector3_473);
				class334_218.Method06549(intPtr230, iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr230, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr230, "invalid arguments to UnityEngine.Transform.TransformPoint!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01884(IntPtr intPtr231)
	{
		try
		{
			Class334 class334_219 = Class314.Method01031().Method00589(intPtr231);
			Transform transform = (Transform)class334_219.Method06511(intPtr231, 1);
			Class383.Method07606(intPtr231, transform.hasChanged);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr231, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01885(IntPtr intPtr232)
	{
		try
		{
			Class334 class334_220 = Class314.Method01031().Method00589(intPtr232);
			Transform transform = (Transform)class334_220.Method06511(intPtr232, 1);
			Vector3 vector3_474;
			class334_220.Method00607(intPtr232, 2, out vector3_474);
			transform.localPosition = vector3_474;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr232, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01886(IntPtr intPtr233)
	{
		try
		{
			Class334 class334_221 = Class314.Method01031().Method00589(intPtr233);
			Transform transform = (Transform)class334_221.Method06511(intPtr233, 1);
			class334_221.Method06546(intPtr233, transform.rotation);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr233, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01887(IntPtr intPtr234)
	{
		try
		{
			Class334 class334_222 = Class314.Method01031().Method00589(intPtr234);
			Transform transform = (Transform)class334_222.Method06511(intPtr234, 1);
			int num = Class383.Method07605(intPtr234);
			if (num == 4 && Class383.Method07632(intPtr234, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr234, 3) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr234, 4) == Enum082.LUA_TNUMBER)
			{
				float x = (float)Class383.Method07594(intPtr234, 2);
				float y = (float)Class383.Method07594(intPtr234, 3);
				float z = (float)Class383.Method07594(intPtr234, 4);
				Vector3 vector3_475 = transform.InverseTransformVector(x, y, z);
				class334_222.Method06549(intPtr234, vector3_475);
				return 1;
			}
			if (num == 2 && class334_222.Method06490<Vector3>(intPtr234, 2))
			{
				Vector3 vector3_476;
				class334_222.Method00607(intPtr234, 2, out vector3_476);
				Vector3 iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2 = transform.InverseTransformVector(vector3_476);
				class334_222.Method06549(intPtr234, iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr234, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr234, "invalid arguments to UnityEngine.Transform.InverseTransformVector!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01888(IntPtr intPtr235)
	{
		try
		{
			Class334 class334_223 = Class314.Method01031().Method00589(intPtr235);
			Transform transform = (Transform)class334_223.Method06511(intPtr235, 1);
			Vector3 vector3_477;
			class334_223.Method00607(intPtr235, 2, out vector3_477);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_223.Method00607(intPtr235, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float angle = (float)Class383.Method07594(intPtr235, 4);
			transform.RotateAround(vector3_477, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, angle);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr235, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01889(IntPtr intPtr236)
	{
		try
		{
			Class334 class334_224 = Class314.Method01031().Method00589(intPtr236);
			Transform transform = (Transform)class334_224.Method06511(intPtr236, 1);
			int num = Class383.Method07605(intPtr236);
			if (num == 2 && class334_224.Method06490<Transform>(intPtr236, 2))
			{
				Transform parent = (Transform)class334_224.Method02215(intPtr236, 2, typeof(Transform));
				transform.SetParent(parent);
				return 0;
			}
			if (num == 3 && class334_224.Method06490<Transform>(intPtr236, 2) && Class383.Method07632(intPtr236, 3) == Enum082.LUA_TBOOLEAN)
			{
				Transform parent2 = (Transform)class334_224.Method02215(intPtr236, 2, typeof(Transform));
				bool worldPositionStays = Class383.Method07539(intPtr236, 3);
				transform.SetParent(parent2, worldPositionStays);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr236, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr236, "invalid arguments to UnityEngine.Transform.SetParent!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01890(IntPtr intPtr237)
	{
		try
		{
			Class334 class334_225 = Class314.Method01031().Method00589(intPtr237);
			Transform transform = (Transform)class334_225.Method06511(intPtr237, 1);
			class334_225.Method03480(intPtr237, transform.parent);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr237, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01891(IntPtr intPtr238)
	{
		try
		{
			Class334 class334_226 = Class314.Method01031().Method00589(intPtr238);
			Transform transform = (Transform)class334_226.Method06511(intPtr238, 1);
			class334_226.Method06549(intPtr238, transform.localPosition);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr238, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01892(IntPtr intPtr239)
	{
		try
		{
			Class334 class334_227 = Class314.Method01031().Method00589(intPtr239);
			Transform transform = (Transform)class334_227.Method06511(intPtr239, 1);
			class334_227.Method06549(intPtr239, transform.localEulerAngles);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr239, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01893(IntPtr intPtr240)
	{
		try
		{
			Class334 class334_228 = Class314.Method01031().Method00589(intPtr240);
			Transform transform = (Transform)class334_228.Method06511(intPtr240, 1);
			int index = Class383.Method07515(intPtr240, 2);
			Transform child = transform.GetChild(index);
			class334_228.Method03480(intPtr240, child);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr240, "c# exception:" + ex);
		}
	}

	private static int Method01894(IntPtr intPtr241)
	{
		try
		{
			Class334 class334_229 = Class314.Method01033().Method00589(intPtr241);
			Transform transform = (Transform)class334_229.Method06494(intPtr241, 0);
			Transform parent = (Transform)class334_229.Method02215(intPtr241, 2, typeof(Transform));
			bool flag1486 = transform.IsChildOf(parent);
			Class383.Method07606(intPtr241, flag1486);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr241, "deviceban" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01895(IntPtr intPtr242)
	{
		try
		{
			Class334 class334_230 = Class314.Method01031().Method00589(intPtr242);
			Transform transform = (Transform)class334_230.Method06511(intPtr242, 1);
			class334_230.Method06549(intPtr242, transform.lossyScale);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr242, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01896(IntPtr intPtr243)
	{
		try
		{
			Class334 class334_231 = Class314.Method01031().Method00589(intPtr243);
			Transform transform = (Transform)class334_231.Method06511(intPtr243, 1);
			class334_231.Method06549(intPtr243, transform.forward);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr243, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01897(IntPtr intPtr244)
	{
		try
		{
			Class334 class334_232 = Class314.Method01031().Method00589(intPtr244);
			Transform transform = (Transform)class334_232.Method06511(intPtr244, 1);
			class334_232.Method03480(intPtr244, transform.worldToLocalMatrix);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr244, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01898(IntPtr intPtr245)
	{
		try
		{
			Class334 class334_233 = Class314.Method01031().Method00589(intPtr245);
			Transform transform = (Transform)class334_233.Method06511(intPtr245, 1);
			int num = Class383.Method07605(intPtr245);
			if (num == 4 && Class383.Method07632(intPtr245, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr245, 3) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr245, 4) == Enum082.LUA_TNUMBER)
			{
				float x = (float)Class383.Method07594(intPtr245, 2);
				float y = (float)Class383.Method07594(intPtr245, 3);
				float z = (float)Class383.Method07594(intPtr245, 4);
				Vector3 vector3_478 = transform.TransformDirection(x, y, z);
				class334_233.Method06549(intPtr245, vector3_478);
				return 1;
			}
			if (num == 2 && class334_233.Method06490<Vector3>(intPtr245, 2))
			{
				Vector3 vector3_479;
				class334_233.Method00607(intPtr245, 2, out vector3_479);
				Vector3 iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2 = transform.TransformDirection(vector3_479);
				class334_233.Method06549(intPtr245, iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr245, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr245, "invalid arguments to UnityEngine.Transform.TransformDirection!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01899(IntPtr intPtr246)
	{
		try
		{
			Class334 class334_234 = Class314.Method01031().Method00589(intPtr246);
			Transform transform = (Transform)class334_234.Method06511(intPtr246, 1);
			Vector3 vector3_480;
			class334_234.Method00607(intPtr246, 2, out vector3_480);
			transform.up = vector3_480;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr246, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01900(IntPtr intPtr247)
	{
		try
		{
			Class334 class334_235 = Class314.Method01031().Method00589(intPtr247);
			Transform transform = (Transform)class334_235.Method06511(intPtr247, 1);
			int num = Class383.Method07605(intPtr247);
			if (num == 4 && Class383.Method07632(intPtr247, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr247, 3) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr247, 4) == Enum082.LUA_TNUMBER)
			{
				float xAngle = (float)Class383.Method07594(intPtr247, 2);
				float yAngle = (float)Class383.Method07594(intPtr247, 3);
				float zAngle = (float)Class383.Method07594(intPtr247, 4);
				transform.Rotate(xAngle, yAngle, zAngle);
				return 0;
			}
			if (num == 2 && class334_235.Method06490<Vector3>(intPtr247, 2))
			{
				Vector3 vector3_481;
				class334_235.Method00607(intPtr247, 2, out vector3_481);
				transform.Rotate(vector3_481);
				return 0;
			}
			if (num == 3 && class334_235.Method06490<Vector3>(intPtr247, 2) && Class383.Method07632(intPtr247, 3) == Enum082.LUA_TNUMBER)
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_235.Method00607(intPtr247, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				float angle = (float)Class383.Method07594(intPtr247, 3);
				transform.Rotate(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, angle);
				return 0;
			}
			if (num == 5 && Class383.Method07632(intPtr247, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr247, 3) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr247, 4) == Enum082.LUA_TNUMBER && class334_235.Method06490<Space>(intPtr247, 5))
			{
				float xAngle2 = (float)Class383.Method07594(intPtr247, 2);
				float yAngle2 = (float)Class383.Method07594(intPtr247, 3);
				float zAngle2 = (float)Class383.Method07594(intPtr247, 4);
				Space space1;
				class334_235.Method00607(intPtr247, 5, out space1);
				transform.Rotate(xAngle2, yAngle2, zAngle2, space1);
				return 0;
			}
			if (num == 3 && class334_235.Method06490<Vector3>(intPtr247, 2) && class334_235.Method06490<Space>(intPtr247, 3))
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3;
				class334_235.Method00607(intPtr247, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				Space IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2;
				class334_235.Method00607(intPtr247, 3, out IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				transform.Rotate(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3, IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				return 0;
			}
			if (num == 4 && class334_235.Method06490<Vector3>(intPtr247, 2) && Class383.Method07632(intPtr247, 3) == Enum082.LUA_TNUMBER && class334_235.Method06490<Space>(intPtr247, 4))
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4;
				class334_235.Method00607(intPtr247, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4);
				float angle2 = (float)Class383.Method07594(intPtr247, 3);
				Space IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII3;
				class334_235.Method00607(intPtr247, 4, out IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII3);
				transform.Rotate(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4, angle2, IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr247, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr247, "invalid arguments to UnityEngine.Transform.Rotate!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01901(IntPtr intPtr248)
	{
		try
		{
			Class334 class334_236 = Class314.Method01031().Method00589(intPtr248);
			Transform transform = (Transform)class334_236.Method06511(intPtr248, 1);
			Vector3 vector3_482;
			class334_236.Method00607(intPtr248, 2, out vector3_482);
			transform.localEulerAngles = vector3_482;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr248, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01902(IntPtr intPtr249)
	{
		try
		{
			Class334 class334_237 = Class314.Method01031().Method00589(intPtr249);
			Transform transform = (Transform)class334_237.Method06511(intPtr249, 1);
			int siblingIndex = transform.GetSiblingIndex();
			Class383.Method07616(intPtr249, siblingIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr249, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01903(IntPtr intPtr250)
	{
		try
		{
			Class334 class334_238 = Class314.Method01031().Method00589(intPtr250);
			Transform transform = (Transform)class334_238.Method06511(intPtr250, 1);
			transform.SetAsFirstSibling();
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr250, "c# exception:" + ex);
		}
	}

	private static int Method01904(IntPtr intPtr251)
	{
		try
		{
			Class334 class334_239 = Class314.Method01031().Method05992(intPtr251);
			Transform transform = (Transform)class334_239.Method06494(intPtr251, 1);
			IEnumerator enumerator = transform.GetEnumerator();
			class334_239.Method06552(intPtr251, enumerator);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr251, "Mouse ScrollWheel" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01905(IntPtr intPtr252)
	{
		try
		{
			Class334 class334_240 = Class314.Method01031().Method00589(intPtr252);
			Transform transform = (Transform)class334_240.Method06511(intPtr252, 1);
			Transform parent = (Transform)class334_240.Method02215(intPtr252, 2, typeof(Transform));
			bool flag1487 = transform.IsChildOf(parent);
			Class383.Method07606(intPtr252, flag1487);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr252, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01906(IntPtr intPtr253)
	{
		try
		{
			Class334 class334_241 = Class314.Method01031().Method00589(intPtr253);
			Transform transform = (Transform)class334_241.Method06511(intPtr253, 1);
			transform.parent = (Transform)class334_241.Method02215(intPtr253, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr253, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01907(IntPtr intPtr254)
	{
		try
		{
			Class334 class334_242 = Class314.Method01031().Method00589(intPtr254);
			Transform transform = (Transform)class334_242.Method06511(intPtr254, 1);
			int num = Class383.Method07605(intPtr254);
			if (num == 4 && Class383.Method07632(intPtr254, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr254, 3) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr254, 4) == Enum082.LUA_TNUMBER)
			{
				float x = (float)Class383.Method07594(intPtr254, 2);
				float y = (float)Class383.Method07594(intPtr254, 3);
				float z = (float)Class383.Method07594(intPtr254, 4);
				Vector3 vector3_483 = transform.InverseTransformDirection(x, y, z);
				class334_242.Method06549(intPtr254, vector3_483);
				return 1;
			}
			if (num == 2 && class334_242.Method06490<Vector3>(intPtr254, 2))
			{
				Vector3 vector3_484;
				class334_242.Method00607(intPtr254, 2, out vector3_484);
				Vector3 iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2 = transform.InverseTransformDirection(vector3_484);
				class334_242.Method06549(intPtr254, iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr254, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr254, "invalid arguments to UnityEngine.Transform.InverseTransformDirection!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01908(IntPtr intPtr255)
	{
		try
		{
			Class334 class334_243 = Class314.Method01031().Method00589(intPtr255);
			Transform transform = (Transform)class334_243.Method06511(intPtr255, 1);
			int num = Class383.Method07605(intPtr255);
			if (num == 4 && Class383.Method07632(intPtr255, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr255, 3) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr255, 4) == Enum082.LUA_TNUMBER)
			{
				float x = (float)Class383.Method07594(intPtr255, 2);
				float y = (float)Class383.Method07594(intPtr255, 3);
				float z = (float)Class383.Method07594(intPtr255, 4);
				Vector3 vector3_485 = transform.InverseTransformPoint(x, y, z);
				class334_243.Method06549(intPtr255, vector3_485);
				return 1;
			}
			if (num == 2 && class334_243.Method06490<Vector3>(intPtr255, 2))
			{
				Vector3 vector3_486;
				class334_243.Method00607(intPtr255, 2, out vector3_486);
				Vector3 iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2 = transform.InverseTransformPoint(vector3_486);
				class334_243.Method06549(intPtr255, iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr255, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr255, "invalid arguments to UnityEngine.Transform.InverseTransformPoint!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01909(IntPtr intPtr256)
	{
		try
		{
			Class334 class334_244 = Class314.Method01031().Method00589(intPtr256);
			Transform transform = (Transform)class334_244.Method06511(intPtr256, 1);
			class334_244.Method06549(intPtr256, transform.eulerAngles);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr256, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01910(IntPtr intPtr257)
	{
		try
		{
			Class334 class334_245 = Class314.Method01031().Method00589(intPtr257);
			Transform transform = (Transform)class334_245.Method06511(intPtr257, 1);
			transform.hasChanged = Class383.Method07539(intPtr257, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr257, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01911(IntPtr intPtr258)
	{
		try
		{
			Class334 class334_246 = Class314.Method01031().Method00589(intPtr258);
			Transform transform = (Transform)class334_246.Method06511(intPtr258, 1);
			class334_246.Method06546(intPtr258, transform.localRotation);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr258, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method01912(IntPtr intPtr259)
	{
		try
		{
			Class334 class334_247 = Class314.Method01033().Method00589(intPtr259);
			Transform transform = (Transform)class334_247.Method06511(intPtr259, 0);
			Vector3 vector3_487;
			class334_247.Method00607(intPtr259, 3, out vector3_487);
			transform.position = vector3_487;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr259, "OnKilledPlayer" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01913(IntPtr intPtr260)
	{
		try
		{
			Class334 class334_248 = Class314.Method01031().Method00589(intPtr260);
			Transform transform = (Transform)class334_248.Method06511(intPtr260, 1);
			int num = Class383.Method07605(intPtr260);
			if (num == 4 && Class383.Method07632(intPtr260, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr260, 3) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr260, 4) == Enum082.LUA_TNUMBER)
			{
				float x = (float)Class383.Method07594(intPtr260, 2);
				float y = (float)Class383.Method07594(intPtr260, 3);
				float z = (float)Class383.Method07594(intPtr260, 4);
				Vector3 vector3_488 = transform.TransformVector(x, y, z);
				class334_248.Method06549(intPtr260, vector3_488);
				return 1;
			}
			if (num == 2 && class334_248.Method06490<Vector3>(intPtr260, 2))
			{
				Vector3 vector3_489;
				class334_248.Method00607(intPtr260, 2, out vector3_489);
				Vector3 iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2 = transform.TransformVector(vector3_489);
				class334_248.Method06549(intPtr260, iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr260, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr260, "invalid arguments to UnityEngine.Transform.TransformVector!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01914(IntPtr intPtr261)
	{
		try
		{
			Class334 class334_249 = Class314.Method01031().Method00589(intPtr261);
			Transform transform = (Transform)class334_249.Method06511(intPtr261, 1);
			Quaternion rotation67;
			class334_249.Method00607(intPtr261, 2, out rotation67);
			transform.rotation = rotation67;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr261, "c# exception:" + ex);
		}
		return 0;
	}

	private static int Method01915(IntPtr intPtr262)
	{
		try
		{
			Class334 class334_250 = Class314.Method01033().Method05992(intPtr262);
			Transform transform = (Transform)class334_250.Method06511(intPtr262, 1);
			Class383.Method07616(intPtr262, transform.childCount);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr262, "Error: (" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01916(IntPtr intPtr263)
	{
		try
		{
			Class334 class334_251 = Class314.Method01031().Method00589(intPtr263);
			Transform transform = (Transform)class334_251.Method06511(intPtr263, 1);
			transform.DetachChildren();
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr263, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01917(IntPtr intPtr264)
	{
		try
		{
			Class334 class334_252 = Class314.Method01031().Method00589(intPtr264);
			Transform transform = (Transform)class334_252.Method06511(intPtr264, 1);
			Vector3 vector3_490;
			class334_252.Method00607(intPtr264, 2, out vector3_490);
			transform.right = vector3_490;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr264, "c# exception:" + ex);
		}
		return 0;
	}

	public static void Method00262(IntPtr intPtr265)
	{
		Class334 class334_253 = Class314.Method01031().Method00589(intPtr265);
		Type typeFromHandle = typeof(Transform);
		Class089.Method02098(typeFromHandle, intPtr265, class334_253, 0, 21, 17, 12);
		Class089.Method02101(intPtr265, -3, "SetParent", Method01889);
		Class089.Method02101(intPtr265, -3, "Translate", Method01924);
		Class089.Method02101(intPtr265, -3, "Rotate", Method01900);
		Class089.Method02101(intPtr265, -3, "RotateAround", Method01888);
		Class089.Method02101(intPtr265, -3, "LookAt", Method01931);
		Class089.Method02101(intPtr265, -3, "TransformDirection", Method01898);
		Class089.Method02101(intPtr265, -3, "InverseTransformDirection", Method01907);
		Class089.Method02101(intPtr265, -3, "TransformVector", Method01913);
		Class089.Method02101(intPtr265, -3, "InverseTransformVector", Method01887);
		Class089.Method02101(intPtr265, -3, "TransformPoint", Method01883);
		Class089.Method02101(intPtr265, -3, "InverseTransformPoint", Method01908);
		Class089.Method02101(intPtr265, -3, "DetachChildren", Method01916);
		Class089.Method02101(intPtr265, -3, "SetAsFirstSibling", Method01903);
		Class089.Method02101(intPtr265, -3, "SetAsLastSibling", Method01927);
		Class089.Method02101(intPtr265, -3, "SetSiblingIndex", Method01925);
		Class089.Method02101(intPtr265, -3, "GetSiblingIndex", Method01902);
		Class089.Method02101(intPtr265, -3, "Find", Method00282);
		Class089.Method02101(intPtr265, -3, "IsChildOf", Method01905);
		Class089.Method02101(intPtr265, -3, "FindChild", Method01881);
		Class089.Method02101(intPtr265, -3, "GetEnumerator", Method00283);
		Class089.Method02101(intPtr265, -3, "GetChild", Method01893);
		Class089.Method02101(intPtr265, -2, "position", Method01928);
		Class089.Method02101(intPtr265, -2, "localPosition", Method01891);
		Class089.Method02101(intPtr265, -2, "eulerAngles", Method01909);
		Class089.Method02101(intPtr265, -2, "localEulerAngles", Method01892);
		Class089.Method02101(intPtr265, -2, "right", Method01918);
		Class089.Method02101(intPtr265, -2, "up", Method01919);
		Class089.Method02101(intPtr265, -2, "forward", Method01896);
		Class089.Method02101(intPtr265, -2, "rotation", Method01886);
		Class089.Method02101(intPtr265, -2, "localRotation", Method01911);
		Class089.Method02101(intPtr265, -2, "localScale", Method01922);
		Class089.Method02101(intPtr265, -2, "parent", Method01890);
		Class089.Method02101(intPtr265, -2, "worldToLocalMatrix", Method01897);
		Class089.Method02101(intPtr265, -2, "localToWorldMatrix", Method01880);
		Class089.Method02101(intPtr265, -2, "root", Method01929);
		Class089.Method02101(intPtr265, -2, "childCount", Method01920);
		Class089.Method02101(intPtr265, -2, "lossyScale", Method01895);
		Class089.Method02101(intPtr265, -2, "hasChanged", Method01884);
		Class089.Method02101(intPtr265, -1, "position", Method01882);
		Class089.Method02101(intPtr265, -1, "localPosition", Method01885);
		Class089.Method02101(intPtr265, -1, "eulerAngles", Method01879);
		Class089.Method02101(intPtr265, -1, "localEulerAngles", Method01901);
		Class089.Method02101(intPtr265, -1, "right", Method01917);
		Class089.Method02101(intPtr265, -1, "up", Method01899);
		Class089.Method02101(intPtr265, -1, "forward", Method01930);
		Class089.Method02101(intPtr265, -1, "rotation", Method01914);
		Class089.Method02101(intPtr265, -1, "localRotation", Method01921);
		Class089.Method02101(intPtr265, -1, "localScale", Method01926);
		Class089.Method02101(intPtr265, -1, "parent", Method01906);
		Class089.Method02101(intPtr265, -1, "hasChanged", Method01910);
		Class089.Method02100(typeFromHandle, intPtr265, class334_253, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr265, Method00271, 1, 0, 0);
		Class089.Method02105(typeFromHandle, intPtr265, class334_253);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr266)
	{
		return Class383.Method07549(intPtr266, "UnityEngine.Transform does not have a constructor!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01918(IntPtr intPtr267)
	{
		try
		{
			Class334 class334_254 = Class314.Method01031().Method00589(intPtr267);
			Transform transform = (Transform)class334_254.Method06511(intPtr267, 1);
			class334_254.Method06549(intPtr267, transform.right);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr267, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01919(IntPtr intPtr268)
	{
		try
		{
			Class334 class334_255 = Class314.Method01031().Method00589(intPtr268);
			Transform transform = (Transform)class334_255.Method06511(intPtr268, 1);
			class334_255.Method06549(intPtr268, transform.up);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr268, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01920(IntPtr intPtr269)
	{
		try
		{
			Class334 class334_256 = Class314.Method01031().Method00589(intPtr269);
			Transform transform = (Transform)class334_256.Method06511(intPtr269, 1);
			Class383.Method07616(intPtr269, transform.childCount);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr269, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01921(IntPtr intPtr270)
	{
		try
		{
			Class334 class334_257 = Class314.Method01031().Method00589(intPtr270);
			Transform transform = (Transform)class334_257.Method06511(intPtr270, 1);
			Quaternion rotation68;
			class334_257.Method00607(intPtr270, 2, out rotation68);
			transform.localRotation = rotation68;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr270, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01922(IntPtr intPtr271)
	{
		try
		{
			Class334 class334_258 = Class314.Method01031().Method00589(intPtr271);
			Transform transform = (Transform)class334_258.Method06511(intPtr271, 1);
			class334_258.Method06549(intPtr271, transform.localScale);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr271, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method01923(IntPtr intPtr272)
	{
		try
		{
			Class334 class334_259 = Class314.Method01031().Method05992(intPtr272);
			Transform transform = (Transform)class334_259.Method06511(intPtr272, 1);
			int siblingIndex = transform.GetSiblingIndex();
			Class383.Method07616(intPtr272, siblingIndex);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr272, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01924(IntPtr intPtr273)
	{
		try
		{
			Class334 class334_260 = Class314.Method01031().Method00589(intPtr273);
			Transform transform = (Transform)class334_260.Method06511(intPtr273, 1);
			int num = Class383.Method07605(intPtr273);
			if (num == 4 && Class383.Method07632(intPtr273, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr273, 3) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr273, 4) == Enum082.LUA_TNUMBER)
			{
				float x = (float)Class383.Method07594(intPtr273, 2);
				float y = (float)Class383.Method07594(intPtr273, 3);
				float z = (float)Class383.Method07594(intPtr273, 4);
				transform.Translate(x, y, z);
				return 0;
			}
			if (num == 2 && class334_260.Method06490<Vector3>(intPtr273, 2))
			{
				Vector3 vector3_491;
				class334_260.Method00607(intPtr273, 2, out vector3_491);
				transform.Translate(vector3_491);
				return 0;
			}
			if (num == 5 && Class383.Method07632(intPtr273, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr273, 3) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr273, 4) == Enum082.LUA_TNUMBER && class334_260.Method06490<Space>(intPtr273, 5))
			{
				float x2 = (float)Class383.Method07594(intPtr273, 2);
				float y2 = (float)Class383.Method07594(intPtr273, 3);
				float z2 = (float)Class383.Method07594(intPtr273, 4);
				Space space2;
				class334_260.Method00607(intPtr273, 5, out space2);
				transform.Translate(x2, y2, z2, space2);
				return 0;
			}
			if (num == 5 && Class383.Method07632(intPtr273, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr273, 3) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr273, 4) == Enum082.LUA_TNUMBER && class334_260.Method06490<Transform>(intPtr273, 5))
			{
				float x3 = (float)Class383.Method07594(intPtr273, 2);
				float y3 = (float)Class383.Method07594(intPtr273, 3);
				float z3 = (float)Class383.Method07594(intPtr273, 4);
				Transform relativeTo = (Transform)class334_260.Method02215(intPtr273, 5, typeof(Transform));
				transform.Translate(x3, y3, z3, relativeTo);
				return 0;
			}
			if (num == 3 && class334_260.Method06490<Vector3>(intPtr273, 2) && class334_260.Method06490<Space>(intPtr273, 3))
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_260.Method00607(intPtr273, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				Space IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2;
				class334_260.Method00607(intPtr273, 3, out IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				transform.Translate(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				return 0;
			}
			if (num == 3 && class334_260.Method06490<Vector3>(intPtr273, 2) && class334_260.Method06490<Transform>(intPtr273, 3))
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3;
				class334_260.Method00607(intPtr273, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				Transform relativeTo2 = (Transform)class334_260.Method02215(intPtr273, 3, typeof(Transform));
				transform.Translate(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3, relativeTo2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr273, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr273, "invalid arguments to UnityEngine.Transform.Translate!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01925(IntPtr intPtr274)
	{
		try
		{
			Class334 class334_261 = Class314.Method01031().Method00589(intPtr274);
			Transform transform = (Transform)class334_261.Method06511(intPtr274, 1);
			int siblingIndex = Class383.Method07515(intPtr274, 2);
			transform.SetSiblingIndex(siblingIndex);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr274, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01926(IntPtr intPtr275)
	{
		try
		{
			Class334 class334_262 = Class314.Method01031().Method00589(intPtr275);
			Transform transform = (Transform)class334_262.Method06511(intPtr275, 1);
			Vector3 vector3_492;
			class334_262.Method00607(intPtr275, 2, out vector3_492);
			transform.localScale = vector3_492;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr275, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01927(IntPtr intPtr276)
	{
		try
		{
			Class334 class334_263 = Class314.Method01031().Method00589(intPtr276);
			Transform transform = (Transform)class334_263.Method06511(intPtr276, 1);
			transform.SetAsLastSibling();
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr276, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01928(IntPtr intPtr277)
	{
		try
		{
			Class334 class334_264 = Class314.Method01031().Method00589(intPtr277);
			Transform transform = (Transform)class334_264.Method06511(intPtr277, 1);
			class334_264.Method06549(intPtr277, transform.position);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr277, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01929(IntPtr intPtr278)
	{
		try
		{
			Class334 class334_265 = Class314.Method01031().Method00589(intPtr278);
			Transform transform = (Transform)class334_265.Method06511(intPtr278, 1);
			class334_265.Method03480(intPtr278, transform.root);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr278, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01930(IntPtr intPtr279)
	{
		try
		{
			Class334 class334_266 = Class314.Method01031().Method00589(intPtr279);
			Transform transform = (Transform)class334_266.Method06511(intPtr279, 1);
			Vector3 vector3_493;
			class334_266.Method00607(intPtr279, 2, out vector3_493);
			transform.forward = vector3_493;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr279, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01931(IntPtr intPtr280)
	{
		try
		{
			Class334 class334_267 = Class314.Method01031().Method00589(intPtr280);
			Transform transform = (Transform)class334_267.Method06511(intPtr280, 1);
			int num = Class383.Method07605(intPtr280);
			if (num == 2 && class334_267.Method06490<Transform>(intPtr280, 2))
			{
				Transform target = (Transform)class334_267.Method02215(intPtr280, 2, typeof(Transform));
				transform.LookAt(target);
				return 0;
			}
			if (num == 2 && class334_267.Method06490<Vector3>(intPtr280, 2))
			{
				Vector3 vector3_494;
				class334_267.Method00607(intPtr280, 2, out vector3_494);
				transform.LookAt(vector3_494);
				return 0;
			}
			if (num == 3 && class334_267.Method06490<Transform>(intPtr280, 2) && class334_267.Method06490<Vector3>(intPtr280, 3))
			{
				Transform target2 = (Transform)class334_267.Method02215(intPtr280, 2, typeof(Transform));
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_267.Method00607(intPtr280, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				transform.LookAt(target2, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 0;
			}
			if (num == 3 && class334_267.Method06490<Vector3>(intPtr280, 2) && class334_267.Method06490<Vector3>(intPtr280, 3))
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3;
				class334_267.Method00607(intPtr280, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4;
				class334_267.Method00607(intPtr280, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4);
				transform.LookAt(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr280, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr280, "invalid arguments to UnityEngine.Transform.LookAt!");
	}
}
