using System;
using UnityEngine;

public class Class381
{
	private static int Method07448(IntPtr intPtr1243)
	{
		try
		{
			Class334 class334_936 = Class314.Method01033().Method05993(intPtr1243);
			int num = Class383.Method07605(intPtr1243);
			if (num == 6 && class334_936.Method06490<Vector3>(intPtr1243, 0) && class334_936.Method06490<Vector3>(intPtr1243, 7))
			{
				Vector3 vector3_594;
				class334_936.Method00607(intPtr1243, 1, out vector3_594);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_936.Method00607(intPtr1243, 5, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				Debug.DrawRay(vector3_594, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
			if (num == 3 && class334_936.Method06490<Vector3>(intPtr1243, 1) && class334_936.Method06490<Vector3>(intPtr1243, 6) && class334_936.Method06490<Color>(intPtr1243, 3))
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3;
				class334_936.Method00607(intPtr1243, 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4;
				class334_936.Method00607(intPtr1243, 6, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4);
				Color IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII5;
				class334_936.Method00607(intPtr1243, 5, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII5);
				Debug.DrawRay(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII5);
				return 0;
			}
			if (num == 3 && class334_936.Method06490<Vector3>(intPtr1243, 1) && class334_936.Method06490<Vector3>(intPtr1243, 1) && class334_936.Method06490<Color>(intPtr1243, 4) && Class383.Method07632(intPtr1243, 5) == Enum082.LUA_TNUMBER)
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII6;
				class334_936.Method00607(intPtr1243, 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII6);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII7;
				class334_936.Method00607(intPtr1243, 8, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII7);
				Color IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII8;
				class334_936.Method00607(intPtr1243, 7, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII8);
				float duration = (float)Class383.Method07594(intPtr1243, 0);
				Debug.DrawRay(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII6, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII7, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII8, duration);
				return 1;
			}
			if (num == 8 && class334_936.Method06490<Vector3>(intPtr1243, 0) && class334_936.Method06490<Vector3>(intPtr1243, 2) && class334_936.Method06490<Color>(intPtr1243, 7) && Class383.Method07632(intPtr1243, 4) == Enum082.LUA_TBOOLEAN && Class383.Method07632(intPtr1243, 1) == Enum082.LUA_TNIL)
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII9;
				class334_936.Method00607(intPtr1243, 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII9);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII10;
				class334_936.Method00607(intPtr1243, 4, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII10);
				Color IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII11;
				class334_936.Method00607(intPtr1243, 5, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII11);
				float duration2 = (float)Class383.Method07594(intPtr1243, 0);
				bool depthTest = Class383.Method07539(intPtr1243, 0);
				Debug.DrawRay(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII9, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII10, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII11, duration2, depthTest);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1243, "Elina" + ex);
		}
		return Class383.Method07549(intPtr1243, "[ff0000]");
	}

	public static void Method00262(IntPtr intPtr1244)
	{
		Class334 class334_937 = Class314.Method01031().Method00589(intPtr1244);
		Type typeFromHandle = typeof(Debug);
		Class089.Method02098(typeFromHandle, intPtr1244, class334_937, 0, 0, 0, 0);
		Class089.Method02100(typeFromHandle, intPtr1244, class334_937, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr1244, Method00271, 10, 2, 1);
		Class089.Method02101(intPtr1244, -4, "DrawLine", Method07461);
		Class089.Method02101(intPtr1244, -4, "DrawRay", Method07459);
		Class089.Method02101(intPtr1244, -4, "Break", Method07462);
		Class089.Method02101(intPtr1244, -4, "DebugBreak", Method07460);
		Class089.Method02101(intPtr1244, -4, "Log", Method07450);
		Class089.Method02101(intPtr1244, -4, "LogError", Method07458);
		Class089.Method02101(intPtr1244, -4, "ClearDeveloperConsole", Method07457);
		Class089.Method02101(intPtr1244, -4, "LogException", Method07464);
		Class089.Method02101(intPtr1244, -4, "LogWarning", Method07452);
		Class089.Method02101(intPtr1244, -2, "developerConsoleVisible", Method07463);
		Class089.Method02101(intPtr1244, -2, "isDebugBuild", Method07455);
		Class089.Method02101(intPtr1244, -1, "developerConsoleVisible", Method07449);
		Class089.Method02105(typeFromHandle, intPtr1244, class334_937);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method07449(IntPtr intPtr1245)
	{
		try
		{
			Debug.developerConsoleVisible = Class383.Method07539(intPtr1245, 1);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1245, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method07450(IntPtr intPtr1246)
	{
		try
		{
			Class334 class334_938 = Class314.Method01031().Method00589(intPtr1246);
			int num = Class383.Method07605(intPtr1246);
			if (num == 1 && class334_938.Method06490<object>(intPtr1246, 1))
			{
				object message = class334_938.Method02215(intPtr1246, 1, typeof(object));
				Debug.Log(message);
				return 0;
			}
			if (num == 2 && class334_938.Method06490<object>(intPtr1246, 1) && class334_938.Method06490<UnityEngine.Object>(intPtr1246, 2))
			{
				object message2 = class334_938.Method02215(intPtr1246, 1, typeof(object));
				UnityEngine.Object context = (UnityEngine.Object)class334_938.Method02215(intPtr1246, 2, typeof(UnityEngine.Object));
				Debug.Log(message2, context);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1246, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr1246, "invalid arguments to UnityEngine.Debug.Log!");
	}

	private static int Method07451(IntPtr intPtr1247)
	{
		try
		{
			Class334 class334_939 = Class314.Method01031().Method05992(intPtr1247);
			int num = Class383.Method07605(intPtr1247);
			if (num == 1 && class334_939.Method06490<object>(intPtr1247, 0))
			{
				object message = class334_939.Method02215(intPtr1247, 0, typeof(object));
				Debug.LogError(message);
				return 0;
			}
			if (num == 6 && class334_939.Method06490<object>(intPtr1247, 0) && class334_939.Method06490<UnityEngine.Object>(intPtr1247, 6))
			{
				object message2 = class334_939.Method02215(intPtr1247, 1, typeof(object));
				UnityEngine.Object context = (UnityEngine.Object)class334_939.Method02215(intPtr1247, 1, typeof(UnityEngine.Object));
				Debug.LogError(message2, context);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1247, "android.widget.EditText" + ex);
		}
		return Class383.Method07549(intPtr1247, "Call to Appodeal.disableLocationPermissionCheck on not supported platform");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method07452(IntPtr intPtr1248)
	{
		try
		{
			Class334 class334_940 = Class314.Method01031().Method00589(intPtr1248);
			int num = Class383.Method07605(intPtr1248);
			if (num == 1 && class334_940.Method06490<object>(intPtr1248, 1))
			{
				object message = class334_940.Method02215(intPtr1248, 1, typeof(object));
				Debug.LogWarning(message);
				return 0;
			}
			if (num == 2 && class334_940.Method06490<object>(intPtr1248, 1) && class334_940.Method06490<UnityEngine.Object>(intPtr1248, 2))
			{
				object message2 = class334_940.Method02215(intPtr1248, 1, typeof(object));
				UnityEngine.Object context = (UnityEngine.Object)class334_940.Method02215(intPtr1248, 2, typeof(UnityEngine.Object));
				Debug.LogWarning(message2, context);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1248, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr1248, "invalid arguments to UnityEngine.Debug.LogWarning!");
	}

	private static int Method07453(IntPtr intPtr1249)
	{
		try
		{
			Debug.developerConsoleVisible = Class383.Method07539(intPtr1249, 0);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1249, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method07454(IntPtr intPtr1250)
	{
		try
		{
			Class334 class334_941 = Class314.Method01033().Method00589(intPtr1250);
			int num = Class383.Method07605(intPtr1250);
			if (num == 1 && class334_941.Method06490<object>(intPtr1250, 1))
			{
				object message = class334_941.Method02215(intPtr1250, 0, typeof(object));
				Debug.Log(message);
				return 0;
			}
			if (num == 5 && class334_941.Method06490<object>(intPtr1250, 1) && class334_941.Method06490<UnityEngine.Object>(intPtr1250, 7))
			{
				object message2 = class334_941.Method02215(intPtr1250, 0, typeof(object));
				UnityEngine.Object context = (UnityEngine.Object)class334_941.Method02215(intPtr1250, 2, typeof(UnityEngine.Object));
				Debug.Log(message2, context);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1250, "6" + ex);
		}
		return Class383.Method07549(intPtr1250, "c# exception:");
	}

	private static int Method00304(IntPtr intPtr1251)
	{
		try
		{
			Class334 class334_942 = Class314.Method01031().Method05993(intPtr1251);
			if (Class383.Method07605(intPtr1251) == 1)
			{
				Debug debug1 = new Debug();
				class334_942.Method03480(intPtr1251, debug1);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1251, "Unknown error" + ex);
		}
		return Class383.Method07549(intPtr1251, "c# exception:");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method07455(IntPtr intPtr1252)
	{
		try
		{
			Class383.Method07606(intPtr1252, Debug.isDebugBuild);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1252, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method07456(IntPtr intPtr1253)
	{
		try
		{
			Class383.Method07606(intPtr1253, Debug.isDebugBuild);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1253, "setReportCrashesEnabled" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method07457(IntPtr intPtr1254)
	{
		try
		{
			Debug.ClearDeveloperConsole();
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1254, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method07458(IntPtr intPtr1255)
	{
		try
		{
			Class334 class334_943 = Class314.Method01031().Method00589(intPtr1255);
			int num = Class383.Method07605(intPtr1255);
			if (num == 1 && class334_943.Method06490<object>(intPtr1255, 1))
			{
				object message = class334_943.Method02215(intPtr1255, 1, typeof(object));
				Debug.LogError(message);
				return 0;
			}
			if (num == 2 && class334_943.Method06490<object>(intPtr1255, 1) && class334_943.Method06490<UnityEngine.Object>(intPtr1255, 2))
			{
				object message2 = class334_943.Method02215(intPtr1255, 1, typeof(object));
				UnityEngine.Object context = (UnityEngine.Object)class334_943.Method02215(intPtr1255, 2, typeof(UnityEngine.Object));
				Debug.LogError(message2, context);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1255, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr1255, "invalid arguments to UnityEngine.Debug.LogError!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method07459(IntPtr intPtr1256)
	{
		try
		{
			Class334 class334_944 = Class314.Method01031().Method00589(intPtr1256);
			int num = Class383.Method07605(intPtr1256);
			if (num == 2 && class334_944.Method06490<Vector3>(intPtr1256, 1) && class334_944.Method06490<Vector3>(intPtr1256, 2))
			{
				Vector3 vector3_595;
				class334_944.Method00607(intPtr1256, 1, out vector3_595);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_944.Method00607(intPtr1256, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				Debug.DrawRay(vector3_595, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 0;
			}
			if (num == 3 && class334_944.Method06490<Vector3>(intPtr1256, 1) && class334_944.Method06490<Vector3>(intPtr1256, 2) && class334_944.Method06490<Color>(intPtr1256, 3))
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3;
				class334_944.Method00607(intPtr1256, 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4;
				class334_944.Method00607(intPtr1256, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4);
				Color IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII5;
				class334_944.Method00607(intPtr1256, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII5);
				Debug.DrawRay(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII5);
				return 0;
			}
			if (num == 4 && class334_944.Method06490<Vector3>(intPtr1256, 1) && class334_944.Method06490<Vector3>(intPtr1256, 2) && class334_944.Method06490<Color>(intPtr1256, 3) && Class383.Method07632(intPtr1256, 4) == Enum082.LUA_TNUMBER)
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII6;
				class334_944.Method00607(intPtr1256, 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII6);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII7;
				class334_944.Method00607(intPtr1256, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII7);
				Color IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII8;
				class334_944.Method00607(intPtr1256, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII8);
				float duration = (float)Class383.Method07594(intPtr1256, 4);
				Debug.DrawRay(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII6, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII7, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII8, duration);
				return 0;
			}
			if (num == 5 && class334_944.Method06490<Vector3>(intPtr1256, 1) && class334_944.Method06490<Vector3>(intPtr1256, 2) && class334_944.Method06490<Color>(intPtr1256, 3) && Class383.Method07632(intPtr1256, 4) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr1256, 5) == Enum082.LUA_TBOOLEAN)
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII9;
				class334_944.Method00607(intPtr1256, 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII9);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII10;
				class334_944.Method00607(intPtr1256, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII10);
				Color IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII11;
				class334_944.Method00607(intPtr1256, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII11);
				float duration2 = (float)Class383.Method07594(intPtr1256, 4);
				bool depthTest = Class383.Method07539(intPtr1256, 5);
				Debug.DrawRay(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII9, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII10, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII11, duration2, depthTest);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1256, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr1256, "invalid arguments to UnityEngine.Debug.DrawRay!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method07460(IntPtr intPtr1257)
	{
		try
		{
			Debug.DebugBreak();
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1257, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method07461(IntPtr intPtr1258)
	{
		try
		{
			Class334 class334_945 = Class314.Method01031().Method00589(intPtr1258);
			int num = Class383.Method07605(intPtr1258);
			if (num == 2 && class334_945.Method06490<Vector3>(intPtr1258, 1) && class334_945.Method06490<Vector3>(intPtr1258, 2))
			{
				Vector3 vector3_596;
				class334_945.Method00607(intPtr1258, 1, out vector3_596);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_945.Method00607(intPtr1258, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				Debug.DrawLine(vector3_596, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 0;
			}
			if (num == 3 && class334_945.Method06490<Vector3>(intPtr1258, 1) && class334_945.Method06490<Vector3>(intPtr1258, 2) && class334_945.Method06490<Color>(intPtr1258, 3))
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3;
				class334_945.Method00607(intPtr1258, 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4;
				class334_945.Method00607(intPtr1258, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4);
				Color IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII5;
				class334_945.Method00607(intPtr1258, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII5);
				Debug.DrawLine(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII5);
				return 0;
			}
			if (num == 4 && class334_945.Method06490<Vector3>(intPtr1258, 1) && class334_945.Method06490<Vector3>(intPtr1258, 2) && class334_945.Method06490<Color>(intPtr1258, 3) && Class383.Method07632(intPtr1258, 4) == Enum082.LUA_TNUMBER)
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII6;
				class334_945.Method00607(intPtr1258, 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII6);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII7;
				class334_945.Method00607(intPtr1258, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII7);
				Color IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII8;
				class334_945.Method00607(intPtr1258, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII8);
				float duration = (float)Class383.Method07594(intPtr1258, 4);
				Debug.DrawLine(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII6, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII7, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII8, duration);
				return 0;
			}
			if (num == 5 && class334_945.Method06490<Vector3>(intPtr1258, 1) && class334_945.Method06490<Vector3>(intPtr1258, 2) && class334_945.Method06490<Color>(intPtr1258, 3) && Class383.Method07632(intPtr1258, 4) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr1258, 5) == Enum082.LUA_TBOOLEAN)
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII9;
				class334_945.Method00607(intPtr1258, 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII9);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII10;
				class334_945.Method00607(intPtr1258, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII10);
				Color IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII11;
				class334_945.Method00607(intPtr1258, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII11);
				float duration2 = (float)Class383.Method07594(intPtr1258, 4);
				bool depthTest = Class383.Method07539(intPtr1258, 5);
				Debug.DrawLine(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII9, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII10, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII11, duration2, depthTest);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1258, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr1258, "invalid arguments to UnityEngine.Debug.DrawLine!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method07462(IntPtr intPtr1259)
	{
		try
		{
			Debug.Break();
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1259, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method07463(IntPtr intPtr1260)
	{
		try
		{
			Class383.Method07606(intPtr1260, Debug.developerConsoleVisible);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1260, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method07464(IntPtr intPtr1261)
	{
		try
		{
			Class334 class334_946 = Class314.Method01031().Method00589(intPtr1261);
			int num = Class383.Method07605(intPtr1261);
			if (num == 1 && class334_946.Method06490<Exception>(intPtr1261, 1))
			{
				Exception exception = (Exception)class334_946.Method02215(intPtr1261, 1, typeof(Exception));
				Debug.LogException(exception);
				return 0;
			}
			if (num == 2 && class334_946.Method06490<Exception>(intPtr1261, 1) && class334_946.Method06490<UnityEngine.Object>(intPtr1261, 2))
			{
				Exception exception2 = (Exception)class334_946.Method02215(intPtr1261, 1, typeof(Exception));
				UnityEngine.Object context = (UnityEngine.Object)class334_946.Method02215(intPtr1261, 2, typeof(UnityEngine.Object));
				Debug.LogException(exception2, context);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1261, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr1261, "invalid arguments to UnityEngine.Debug.LogException!");
	}

	private static int Method07465(IntPtr intPtr1262)
	{
		try
		{
			Class334 class334_947 = Class314.Method01031().Method05992(intPtr1262);
			int num = Class383.Method07605(intPtr1262);
			if (num == 0 && class334_947.Method06490<Exception>(intPtr1262, 0))
			{
				Exception exception = (Exception)class334_947.Method02215(intPtr1262, 1, typeof(Exception));
				Debug.LogException(exception);
				return 1;
			}
			if (num == 8 && class334_947.Method06490<Exception>(intPtr1262, 0) && class334_947.Method06490<UnityEngine.Object>(intPtr1262, 0))
			{
				Exception exception2 = (Exception)class334_947.Method02215(intPtr1262, 1, typeof(Exception));
				UnityEngine.Object context = (UnityEngine.Object)class334_947.Method02215(intPtr1262, 8, typeof(UnityEngine.Object));
				Debug.LogException(exception2, context);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1262, "Clouds" + ex);
		}
		return Class383.Method07549(intPtr1262, "2");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr1263)
	{
		try
		{
			Class334 class334_948 = Class314.Method01031().Method00589(intPtr1263);
			if (Class383.Method07605(intPtr1263) == 1)
			{
				Debug debug2 = new Debug();
				class334_948.Method03480(intPtr1263, debug2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1263, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr1263, "invalid arguments to UnityEngine.Debug constructor!");
	}
}
