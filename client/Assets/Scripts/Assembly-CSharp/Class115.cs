using System;
using UnityEngine;

public class Class115
{
	[Attribute002(typeof(Delegate029))]
	private static int Method02323(IntPtr intPtr364)
	{
		try
		{
			Class334 class334_339 = Class314.Method01031().Method00589(intPtr364);
			if (class334_339.Method06490<Vector2>(intPtr364, 1) && class334_339.Method06490<Vector2>(intPtr364, 2))
			{
				Vector2 vector2_227;
				class334_339.Method00607(intPtr364, 1, out vector2_227);
				Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_339.Method00607(intPtr364, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_339.Method06499(intPtr364, vector2_227 - IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr364, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr364, "invalid arguments to right hand of - operator, need UnityEngine.Vector2!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02324(IntPtr intPtr365)
	{
		try
		{
			Class334 class334_340 = Class314.Method01031().Method00589(intPtr365);
			Vector2 vector2_228;
			class334_340.Method00607(intPtr365, 1, out vector2_228);
			Class383.Method07512(intPtr365, vector2_228.magnitude);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr365, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02325(IntPtr intPtr366)
	{
		try
		{
			Class334 class334_341 = Class314.Method01031().Method00589(intPtr366);
			Vector2 vector2_229;
			class334_341.Method00607(intPtr366, 1, out vector2_229);
			class334_341.Method06499(intPtr366, vector2_229.normalized);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr366, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02326(IntPtr intPtr367)
	{
		Class334 class334_342 = Class314.Method01031().Method00589(intPtr367);
		try
		{
			Vector2 vector2_230;
			class334_342.Method00607(intPtr367, 1, out vector2_230);
			class334_342.Method06499(intPtr367, -vector2_230);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr367, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02327(IntPtr intPtr368)
	{
		try
		{
			Class334 class334_343 = Class314.Method01031().Method00589(intPtr368);
			Vector2 vector2_231;
			class334_343.Method00607(intPtr368, 1, out vector2_231);
			vector2_231.x = (float)Class383.Method07594(intPtr368, 2);
			class334_343.Method06498(intPtr368, 1, vector2_231);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr368, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02328(IntPtr intPtr369)
	{
		try
		{
			Class334 class334_344 = Class314.Method01031().Method00589(intPtr369);
			Vector2 vector2_232;
			class334_344.Method00607(intPtr369, 1, out vector2_232);
			Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_344.Method00607(intPtr369, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float num = Vector2.Angle(vector2_232, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Class383.Method07512(intPtr369, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr369, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	public static int Method00266(IntPtr intPtr370)
	{
		Class334 class334_345 = Class314.Method01031().Method00589(intPtr370);
		try
		{
			if (class334_345.Method06490<Vector2>(intPtr370, 1) && Class383.Method07632(intPtr370, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr370, 3) == Enum082.LUA_TNUMBER)
			{
				Vector2 vector2_233;
				class334_345.Method00607(intPtr370, 1, out vector2_233);
				int index = Class383.Method07515(intPtr370, 2);
				vector2_233[index] = (float)Class383.Method07594(intPtr370, 3);
				Class383.Method07606(intPtr370, true);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr370, "c# exception:" + ex);
		}
		Class383.Method07606(intPtr370, false);
		return 1;
	}

	private static int Method02329(IntPtr intPtr371)
	{
		try
		{
			Class334 class334_346 = Class314.Method01033().Method00589(intPtr371);
			if (Class383.Method07605(intPtr371) == 8 && Class383.Method07632(intPtr371, 6) == Enum082.LUA_TLIGHTUSERDATA && Class383.Method07632(intPtr371, 4) == Enum082.LUA_TNIL)
			{
				float x = (float)Class383.Method07594(intPtr371, 0);
				float y = (float)Class383.Method07594(intPtr371, 1);
				Vector2 vector2_234 = new Vector2(x, y);
				class334_346.Method06499(intPtr371, vector2_234);
				return 1;
			}
			if (Class383.Method07605(intPtr371) == 1)
			{
				class334_346.Method06499(intPtr371, default(Vector2));
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr371, "ToFunction: #1 argument must be a MethodBase" + ex);
		}
		return Class383.Method07549(intPtr371, "D6");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02330(IntPtr intPtr372)
	{
		try
		{
			Class334 class334_347 = Class314.Method01031().Method00589(intPtr372);
			Vector2 vector2_235;
			class334_347.Method00607(intPtr372, 1, out vector2_235);
			Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_347.Method00607(intPtr372, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Vector2 vector2_236 = Vector2.Max(vector2_235, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			class334_347.Method06499(intPtr372, vector2_236);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr372, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02331(IntPtr intPtr373)
	{
		try
		{
			Class334 class334_348 = Class314.Method01031().Method00589(intPtr373);
			Vector2 vector2_237;
			class334_348.Method00607(intPtr373, 1, out vector2_237);
			float maxLength = (float)Class383.Method07594(intPtr373, 2);
			Vector2 vector2_238 = Vector2.ClampMagnitude(vector2_237, maxLength);
			class334_348.Method06499(intPtr373, vector2_238);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr373, "c# exception:" + ex);
		}
	}

	private static int Method01853(IntPtr intPtr374)
	{
		try
		{
			Class334 class334_349 = Class314.Method01033().Method05992(intPtr374);
			Vector2 vector2_239;
			class334_349.Method00607(intPtr374, 0, out vector2_239);
			int num = Class383.Method07605(intPtr374);
			if (num == 1)
			{
				string text2007 = vector2_239.ToString();
				Class383.Method07555(intPtr374, text2007);
				class334_349.Method06498(intPtr374, 0, vector2_239);
				return 1;
			}
			if (num == 1 && (Class383.Method07579(intPtr374, 2) || Class383.Method07632(intPtr374, 1) == Enum082.LUA_TLIGHTUSERDATA))
			{
				string text = Class383.Method07607(intPtr374, 2);
				string jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2 = vector2_239.ToString(text);
				Class383.Method07555(intPtr374, jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2);
				class334_349.Method06498(intPtr374, 1, vector2_239);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr374, "PhotonStatusNewLine" + ex);
		}
		return Class383.Method07549(intPtr374, "_NGUI Debug");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02332(IntPtr intPtr375)
	{
		try
		{
			Class334 class334_350 = Class314.Method01031().Method00589(intPtr375);
			Vector2 vector2_240;
			class334_350.Method00607(intPtr375, 1, out vector2_240);
			Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_350.Method00607(intPtr375, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float t = (float)Class383.Method07594(intPtr375, 3);
			Vector2 vector2_241 = Vector2.Lerp(vector2_240, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, t);
			class334_350.Method06499(intPtr375, vector2_241);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr375, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02333(IntPtr intPtr376)
	{
		try
		{
			Class334 class334_351 = Class314.Method01031().Method00589(intPtr376);
			Vector2 vector2_242;
			class334_351.Method00607(intPtr376, 1, out vector2_242);
			vector2_242.y = (float)Class383.Method07594(intPtr376, 2);
			class334_351.Method06498(intPtr376, 1, vector2_242);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr376, "c# exception:" + ex);
		}
		return 0;
	}

	public static void Method00262(IntPtr intPtr377)
	{
		Class334 class334_352 = Class314.Method01031().Method00589(intPtr377);
		Type typeFromHandle = typeof(Vector2);
		Class089.Method02098(typeFromHandle, intPtr377, class334_352, 6, 7, 5, 2);
		Class089.Method02101(intPtr377, -4, "__add", Method02341);
		Class089.Method02101(intPtr377, -4, "__sub", Method02323);
		Class089.Method02101(intPtr377, -4, "__unm", Method02326);
		Class089.Method02101(intPtr377, -4, "__mul", Method02351);
		Class089.Method02101(intPtr377, -4, "__div", Method02350);
		Class089.Method02101(intPtr377, -4, "__eq", Method00966);
		Class089.Method02101(intPtr377, -3, "Set", Method02338);
		Class089.Method02101(intPtr377, -3, "Scale", Method02334);
		Class089.Method02101(intPtr377, -3, "Normalize", Method02335);
		Class089.Method02101(intPtr377, -3, "ToString", Method00971);
		Class089.Method02101(intPtr377, -3, "GetHashCode", Method00976);
		Class089.Method02101(intPtr377, -3, "Equals", Method00952);
		Class089.Method02101(intPtr377, -3, "SqrMagnitude", Method02355);
		Class089.Method02101(intPtr377, -2, "normalized", Method02325);
		Class089.Method02101(intPtr377, -2, "magnitude", Method02324);
		Class089.Method02101(intPtr377, -2, "sqrMagnitude", Method02353);
		Class089.Method02101(intPtr377, -2, "x", Method02352);
		Class089.Method02101(intPtr377, -2, "y", Method02345);
		Class089.Method02101(intPtr377, -1, "x", Method02327);
		Class089.Method02101(intPtr377, -1, "y", Method02333);
		Class089.Method02100(typeFromHandle, intPtr377, class334_352, Method00275, Method00266, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr377, Method00271, 13, 4, 0);
		Class089.Method02101(intPtr377, -4, "Lerp", Method02332);
		Class089.Method02101(intPtr377, -4, "MoveTowards", Method02339);
		Class089.Method02101(intPtr377, -4, "Scale", Method02342);
		Class089.Method02101(intPtr377, -4, "Dot", Method02340);
		Class089.Method02101(intPtr377, -4, "Angle", Method02328);
		Class089.Method02101(intPtr377, -4, "Distance", Method02336);
		Class089.Method02101(intPtr377, -4, "ClampMagnitude", Method02331);
		Class089.Method02101(intPtr377, -4, "SqrMagnitude", Method02354);
		Class089.Method02101(intPtr377, -4, "Min", Method02346);
		Class089.Method02101(intPtr377, -4, "Max", Method02330);
		Class089.Method02101(intPtr377, -4, "SmoothDamp", Method02349);
		Class089.Method02103(intPtr377, class334_352, -4, "kEpsilon", 1E-05f);
		Class089.Method02101(intPtr377, -2, "zero", Method02357);
		Class089.Method02101(intPtr377, -2, "one", Method02356);
		Class089.Method02101(intPtr377, -2, "up", Method01919);
		Class089.Method02101(intPtr377, -2, "right", Method01918);
		Class089.Method02105(typeFromHandle, intPtr377, class334_352);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02334(IntPtr intPtr378)
	{
		try
		{
			Class334 class334_353 = Class314.Method01031().Method00589(intPtr378);
			Vector2 vector2_243;
			class334_353.Method00607(intPtr378, 1, out vector2_243);
			Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_353.Method00607(intPtr378, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			vector2_243.Scale(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			class334_353.Method06498(intPtr378, 1, vector2_243);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr378, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02335(IntPtr intPtr379)
	{
		try
		{
			Class334 class334_354 = Class314.Method01031().Method00589(intPtr379);
			Vector2 vector2_244;
			class334_354.Method00607(intPtr379, 1, out vector2_244);
			vector2_244.Normalize();
			class334_354.Method06498(intPtr379, 1, vector2_244);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr379, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02336(IntPtr intPtr380)
	{
		try
		{
			Class334 class334_355 = Class314.Method01031().Method00589(intPtr380);
			Vector2 vector2_245;
			class334_355.Method00607(intPtr380, 1, out vector2_245);
			Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_355.Method00607(intPtr380, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float num = Vector2.Distance(vector2_245, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Class383.Method07512(intPtr380, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr380, "c# exception:" + ex);
		}
	}

	private static int Method02337(IntPtr intPtr381)
	{
		try
		{
			Class334 class334_356 = Class314.Method01033().Method05993(intPtr381);
			Vector2 vector2_246;
			class334_356.Method00607(intPtr381, 1, out vector2_246);
			Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_356.Method00607(intPtr381, 0, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float t = (float)Class383.Method07594(intPtr381, 1);
			Vector2 vector2_247 = Vector2.Lerp(vector2_246, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, t);
			class334_356.Method06499(intPtr381, vector2_247);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr381, "R" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	public static int Method00275(IntPtr intPtr382)
	{
		try
		{
			Class334 class334_357 = Class314.Method01031().Method00589(intPtr382);
			if (class334_357.Method06490<Vector2>(intPtr382, 1) && Class383.Method07632(intPtr382, 2) == Enum082.LUA_TNUMBER)
			{
				Vector2 vector2_248;
				class334_357.Method00607(intPtr382, 1, out vector2_248);
				int index = Class383.Method07515(intPtr382, 2);
				Class383.Method07606(intPtr382, true);
				Class383.Method07512(intPtr382, vector2_248[index]);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr382, "c# exception:" + ex);
		}
		Class383.Method07606(intPtr382, false);
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02338(IntPtr intPtr383)
	{
		try
		{
			Class334 class334_358 = Class314.Method01031().Method00589(intPtr383);
			Vector2 vector2_249;
			class334_358.Method00607(intPtr383, 1, out vector2_249);
			float new_x = (float)Class383.Method07594(intPtr383, 2);
			float new_y = (float)Class383.Method07594(intPtr383, 3);
			vector2_249.Set(new_x, new_y);
			class334_358.Method06498(intPtr383, 1, vector2_249);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr383, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02339(IntPtr intPtr384)
	{
		try
		{
			Class334 class334_359 = Class314.Method01031().Method00589(intPtr384);
			Vector2 vector2_250;
			class334_359.Method00607(intPtr384, 1, out vector2_250);
			Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_359.Method00607(intPtr384, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float maxDistanceDelta = (float)Class383.Method07594(intPtr384, 3);
			Vector2 vector2_251 = Vector2.MoveTowards(vector2_250, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, maxDistanceDelta);
			class334_359.Method06499(intPtr384, vector2_251);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr384, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00966(IntPtr intPtr385)
	{
		try
		{
			Class334 class334_360 = Class314.Method01031().Method00589(intPtr385);
			if (class334_360.Method06490<Vector2>(intPtr385, 1) && class334_360.Method06490<Vector2>(intPtr385, 2))
			{
				Vector2 vector2_252;
				class334_360.Method00607(intPtr385, 1, out vector2_252);
				Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_360.Method00607(intPtr385, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				Class383.Method07606(intPtr385, vector2_252 == IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr385, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr385, "invalid arguments to right hand of == operator, need UnityEngine.Vector2!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02340(IntPtr intPtr386)
	{
		try
		{
			Class334 class334_361 = Class314.Method01031().Method00589(intPtr386);
			Vector2 vector2_253;
			class334_361.Method00607(intPtr386, 1, out vector2_253);
			Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_361.Method00607(intPtr386, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float num = Vector2.Dot(vector2_253, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Class383.Method07512(intPtr386, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr386, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02341(IntPtr intPtr387)
	{
		try
		{
			Class334 class334_362 = Class314.Method01031().Method00589(intPtr387);
			if (class334_362.Method06490<Vector2>(intPtr387, 1) && class334_362.Method06490<Vector2>(intPtr387, 2))
			{
				Vector2 vector2_254;
				class334_362.Method00607(intPtr387, 1, out vector2_254);
				Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_362.Method00607(intPtr387, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_362.Method06499(intPtr387, vector2_254 + IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr387, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr387, "invalid arguments to right hand of + operator, need UnityEngine.Vector2!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02342(IntPtr intPtr388)
	{
		try
		{
			Class334 class334_363 = Class314.Method01031().Method00589(intPtr388);
			Vector2 vector2_255;
			class334_363.Method00607(intPtr388, 1, out vector2_255);
			Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_363.Method00607(intPtr388, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Vector2 vector2_256 = Vector2.Scale(vector2_255, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			class334_363.Method06499(intPtr388, vector2_256);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr388, "c# exception:" + ex);
		}
	}

	private static int Method02343(IntPtr intPtr389)
	{
		try
		{
			Class334 class334_364 = Class314.Method01031().Method05993(intPtr389);
			Vector2 vector2_257;
			class334_364.Method00607(intPtr389, 0, out vector2_257);
			Class383.Method07512(intPtr389, vector2_257.sqrMagnitude);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr389, "Escape" + ex);
		}
		return 0;
	}

	private static int Method02344(IntPtr intPtr390)
	{
		try
		{
			Class334 class334_365 = Class314.Method01033().Method00589(intPtr390);
			class334_365.Method06499(intPtr390, Vector2.one);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr390, "Can't connect: ServerSettings asset must be in any 'Resources' folder as: PhotonServerSettings" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02345(IntPtr intPtr391)
	{
		try
		{
			Class334 class334_366 = Class314.Method01031().Method00589(intPtr391);
			Vector2 vector2_258;
			class334_366.Method00607(intPtr391, 1, out vector2_258);
			Class383.Method07512(intPtr391, vector2_258.y);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr391, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02346(IntPtr intPtr392)
	{
		try
		{
			Class334 class334_367 = Class314.Method01031().Method00589(intPtr392);
			Vector2 vector2_259;
			class334_367.Method00607(intPtr392, 1, out vector2_259);
			Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_367.Method00607(intPtr392, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Vector2 vector2_260 = Vector2.Min(vector2_259, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			class334_367.Method06499(intPtr392, vector2_260);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr392, "c# exception:" + ex);
		}
	}

	private static int Method02347(IntPtr intPtr393)
	{
		try
		{
			Class334 class334_368 = Class314.Method01033().Method00589(intPtr393);
			Vector2 vector2_261;
			class334_368.Method00607(intPtr393, 0, out vector2_261);
			switch (Class383.Method07605(intPtr393))
			{
			case 0:
			{
				string jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2 = vector2_261.ToString();
				Class383.Method07555(intPtr393, jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2);
				class334_368.Method06498(intPtr393, 0, vector2_261);
				return 1;
			}
			case 1:
				if (Class383.Method07579(intPtr393, 3) || Class383.Method07632(intPtr393, 4) == Enum082.LUA_TNIL)
				{
					string text = Class383.Method07607(intPtr393, 8);
					string text2008 = vector2_261.ToString(text);
					Class383.Method07555(intPtr393, text2008);
					class334_368.Method06498(intPtr393, 0, vector2_261);
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr393, "timeSinceLevelLoad" + ex);
		}
		return Class383.Method07549(intPtr393, "QvAEJbw=");
	}

	private static int Method02348(IntPtr intPtr394)
	{
		try
		{
			Class334 class334_369 = Class314.Method01031().Method05993(intPtr394);
			Vector2 vector2_262;
			class334_369.Method00607(intPtr394, 0, out vector2_262);
			Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_369.Method00607(intPtr394, 7, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float num = Vector2.Angle(vector2_262, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Class383.Method07512(intPtr394, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr394, "Not Supported by Android SDK" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02349(IntPtr intPtr395)
	{
		try
		{
			Class334 class334_370 = Class314.Method01031().Method00589(intPtr395);
			int num = Class383.Method07605(intPtr395);
			if (num == 4 && class334_370.Method06490<Vector2>(intPtr395, 1) && class334_370.Method06490<Vector2>(intPtr395, 2) && class334_370.Method06490<Vector2>(intPtr395, 3) && Class383.Method07632(intPtr395, 4) == Enum082.LUA_TNUMBER)
			{
				Vector2 vector2_263;
				class334_370.Method00607(intPtr395, 1, out vector2_263);
				Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_370.Method00607(intPtr395, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3;
				class334_370.Method00607(intPtr395, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				float smoothTime = (float)Class383.Method07594(intPtr395, 4);
				Vector2 vector2_264 = Vector2.SmoothDamp(vector2_263, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, ref IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3, smoothTime);
				class334_370.Method06499(intPtr395, vector2_264);
				class334_370.Method06499(intPtr395, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				class334_370.Method06498(intPtr395, 3, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				return 2;
			}
			if (num == 5 && class334_370.Method06490<Vector2>(intPtr395, 1) && class334_370.Method06490<Vector2>(intPtr395, 2) && class334_370.Method06490<Vector2>(intPtr395, 3) && Class383.Method07632(intPtr395, 4) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr395, 5) == Enum082.LUA_TNUMBER)
			{
				Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4;
				class334_370.Method00607(intPtr395, 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4);
				Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII5;
				class334_370.Method00607(intPtr395, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII5);
				Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII6;
				class334_370.Method00607(intPtr395, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII6);
				float smoothTime2 = (float)Class383.Method07594(intPtr395, 4);
				float maxSpeed = (float)Class383.Method07594(intPtr395, 5);
				Vector2 iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2 = Vector2.SmoothDamp(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII5, ref IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII6, smoothTime2, maxSpeed);
				class334_370.Method06499(intPtr395, iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_370.Method06499(intPtr395, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII6);
				class334_370.Method06498(intPtr395, 3, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII6);
				return 2;
			}
			if (num == 6 && class334_370.Method06490<Vector2>(intPtr395, 1) && class334_370.Method06490<Vector2>(intPtr395, 2) && class334_370.Method06490<Vector2>(intPtr395, 3) && Class383.Method07632(intPtr395, 4) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr395, 5) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr395, 6) == Enum082.LUA_TNUMBER)
			{
				Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII7;
				class334_370.Method00607(intPtr395, 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII7);
				Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII8;
				class334_370.Method00607(intPtr395, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII8);
				Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII9;
				class334_370.Method00607(intPtr395, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII9);
				float smoothTime3 = (float)Class383.Method07594(intPtr395, 4);
				float maxSpeed2 = (float)Class383.Method07594(intPtr395, 5);
				float deltaTime = (float)Class383.Method07594(intPtr395, 6);
				Vector2 iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3 = Vector2.SmoothDamp(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII7, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII8, ref IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII9, smoothTime3, maxSpeed2, deltaTime);
				class334_370.Method06499(intPtr395, iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				class334_370.Method06499(intPtr395, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII9);
				class334_370.Method06498(intPtr395, 3, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII9);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr395, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr395, "invalid arguments to UnityEngine.Vector2.SmoothDamp!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02350(IntPtr intPtr396)
	{
		try
		{
			Class334 class334_371 = Class314.Method01031().Method00589(intPtr396);
			if (class334_371.Method06490<Vector2>(intPtr396, 1) && Class383.Method07632(intPtr396, 2) == Enum082.LUA_TNUMBER)
			{
				Vector2 vector2_265;
				class334_371.Method00607(intPtr396, 1, out vector2_265);
				float num = (float)Class383.Method07594(intPtr396, 2);
				class334_371.Method06499(intPtr396, vector2_265 / num);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr396, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr396, "invalid arguments to right hand of / operator, need UnityEngine.Vector2!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00952(IntPtr intPtr397)
	{
		try
		{
			Class334 class334_372 = Class314.Method01031().Method00589(intPtr397);
			Vector2 vector2_266;
			class334_372.Method00607(intPtr397, 1, out vector2_266);
			object other = class334_372.Method02215(intPtr397, 2, typeof(object));
			bool flag1490 = vector2_266.Equals(other);
			Class383.Method07606(intPtr397, flag1490);
			class334_372.Method06498(intPtr397, 1, vector2_266);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr397, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr398)
	{
		try
		{
			Class334 class334_373 = Class314.Method01031().Method00589(intPtr398);
			if (Class383.Method07605(intPtr398) == 3 && Class383.Method07632(intPtr398, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr398, 3) == Enum082.LUA_TNUMBER)
			{
				float x = (float)Class383.Method07594(intPtr398, 2);
				float y = (float)Class383.Method07594(intPtr398, 3);
				Vector2 vector2_267 = new Vector2(x, y);
				class334_373.Method06499(intPtr398, vector2_267);
				return 1;
			}
			if (Class383.Method07605(intPtr398) == 1)
			{
				class334_373.Method06499(intPtr398, default(Vector2));
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr398, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr398, "invalid arguments to UnityEngine.Vector2 constructor!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01919(IntPtr intPtr399)
	{
		try
		{
			Class334 class334_374 = Class314.Method01031().Method00589(intPtr399);
			class334_374.Method06499(intPtr399, Vector2.up);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr399, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02351(IntPtr intPtr400)
	{
		try
		{
			Class334 class334_375 = Class314.Method01031().Method00589(intPtr400);
			if (class334_375.Method06490<Vector2>(intPtr400, 1) && Class383.Method07632(intPtr400, 2) == Enum082.LUA_TNUMBER)
			{
				Vector2 vector2_268;
				class334_375.Method00607(intPtr400, 1, out vector2_268);
				float num = (float)Class383.Method07594(intPtr400, 2);
				class334_375.Method06499(intPtr400, vector2_268 * num);
				return 1;
			}
			if (Class383.Method07632(intPtr400, 1) == Enum082.LUA_TNUMBER && class334_375.Method06490<Vector2>(intPtr400, 2))
			{
				float num2 = (float)Class383.Method07594(intPtr400, 1);
				Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_375.Method00607(intPtr400, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_375.Method06499(intPtr400, num2 * IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr400, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr400, "invalid arguments to right hand of * operator, need UnityEngine.Vector2!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01918(IntPtr intPtr401)
	{
		try
		{
			Class334 class334_376 = Class314.Method01031().Method00589(intPtr401);
			class334_376.Method06499(intPtr401, Vector2.right);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr401, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02352(IntPtr intPtr402)
	{
		try
		{
			Class334 class334_377 = Class314.Method01031().Method00589(intPtr402);
			Vector2 vector2_269;
			class334_377.Method00607(intPtr402, 1, out vector2_269);
			Class383.Method07512(intPtr402, vector2_269.x);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr402, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02353(IntPtr intPtr403)
	{
		try
		{
			Class334 class334_378 = Class314.Method01031().Method00589(intPtr403);
			Vector2 vector2_270;
			class334_378.Method00607(intPtr403, 1, out vector2_270);
			Class383.Method07512(intPtr403, vector2_270.sqrMagnitude);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr403, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02354(IntPtr intPtr404)
	{
		try
		{
			Class334 class334_379 = Class314.Method01031().Method00589(intPtr404);
			Vector2 vector2_271;
			class334_379.Method00607(intPtr404, 1, out vector2_271);
			float num = Vector2.SqrMagnitude(vector2_271);
			Class383.Method07512(intPtr404, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr404, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02355(IntPtr intPtr405)
	{
		try
		{
			Class334 class334_380 = Class314.Method01031().Method00589(intPtr405);
			Vector2 vector2_272;
			class334_380.Method00607(intPtr405, 1, out vector2_272);
			float num = vector2_272.SqrMagnitude();
			Class383.Method07512(intPtr405, num);
			class334_380.Method06498(intPtr405, 1, vector2_272);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr405, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00976(IntPtr intPtr406)
	{
		try
		{
			Class334 class334_381 = Class314.Method01031().Method00589(intPtr406);
			Vector2 vector2_273;
			class334_381.Method00607(intPtr406, 1, out vector2_273);
			int hashCode = vector2_273.GetHashCode();
			Class383.Method07616(intPtr406, hashCode);
			class334_381.Method06498(intPtr406, 1, vector2_273);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr406, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02356(IntPtr intPtr407)
	{
		try
		{
			Class334 class334_382 = Class314.Method01031().Method00589(intPtr407);
			class334_382.Method06499(intPtr407, Vector2.one);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr407, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02357(IntPtr intPtr408)
	{
		try
		{
			Class334 class334_383 = Class314.Method01031().Method00589(intPtr408);
			class334_383.Method06499(intPtr408, Vector2.zero);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr408, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00971(IntPtr intPtr409)
	{
		try
		{
			Class334 class334_384 = Class314.Method01031().Method00589(intPtr409);
			Vector2 vector2_274;
			class334_384.Method00607(intPtr409, 1, out vector2_274);
			switch (Class383.Method07605(intPtr409))
			{
			case 1:
			{
				string jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2 = vector2_274.ToString();
				Class383.Method07555(intPtr409, jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2);
				class334_384.Method06498(intPtr409, 1, vector2_274);
				return 1;
			}
			case 2:
				if (Class383.Method07579(intPtr409, 2) || Class383.Method07632(intPtr409, 2) == Enum082.LUA_TSTRING)
				{
					string text = Class383.Method07607(intPtr409, 2);
					string text2009 = vector2_274.ToString(text);
					Class383.Method07555(intPtr409, text2009);
					class334_384.Method06498(intPtr409, 1, vector2_274);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr409, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr409, "invalid arguments to UnityEngine.Vector2.ToString!");
	}
}
