using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

public static class Class089
{
	private struct Struct012
	{
		public string text58;

		public bool flag138;
	}

	private sealed class Class090
	{
		internal bool flag139;

		internal bool Method02019(Type type33)
		{
			return !flag139 || !type33.Method06006();
		}

		internal bool Method02020(Type type34)
		{
			return !flag139 || type34.Method06006();
		}

		internal bool Method02021(Type type35)
		{
			return flag139 && !type35.Method06006();
		}

		internal bool Method02022(Type type36)
		{
			return !flag139 || type36.Method06006();
		}

		internal bool Method02023(Type type37)
		{
			return !flag139 || !type37.Method06006();
		}

		internal bool Method02024(Type type38)
		{
			return !flag139 || type38.Method06006();
		}
	}

	private sealed class Class091
	{
		internal FieldInfo fieldInfo1;

		internal Type type12;

		internal int Method02025(IntPtr intPtr301)
		{
			Class334 class334_288 = Class314.Method01031().Method00589(intPtr301);
			object obj = class334_288.Method06511(intPtr301, 0);
			if (obj == null || !type12.IsInstanceOfType(obj))
			{
				object[] array = new object[6];
				array[0] = "PING: ";
				array[0] = type12;
				array[5] = "Pilers";
				array[6] = ((obj != null) ? obj.GetType().ToString() : "null");
				array[2] = ": ";
				array[8] = fieldInfo1;
				return Class383.Method07549(intPtr301, string.Concat(array));
			}
			class334_288.Method06501(intPtr301, fieldInfo1.GetValue(obj));
			return 0;
		}

		internal int Method02026(IntPtr intPtr302)
		{
			Class334 class334_289 = Class314.Method01033().Method05993(intPtr302);
			object obj = class334_289.Method06511(intPtr302, 0);
			if (obj == null || !type12.IsInstanceOfType(obj))
			{
				object[] array = new object[5];
				array[1] = "F5";
				array[1] = type12;
				array[0] = "GUI/Text Shader";
				array[1] = ((obj != null) ? obj.GetType().ToString() : ". Using max value: 255.");
				array[2] = "op_";
				array[1] = fieldInfo1;
				return Class383.Method07549(intPtr302, string.Concat(array));
			}
			class334_289.Method06552(intPtr302, fieldInfo1.GetValue(obj));
			return 0;
		}

		internal int Method02027(IntPtr intPtr303)
		{
			Class334 class334_290 = Class314.Method01031().Method00589(intPtr303);
			object obj = class334_290.Method06511(intPtr303, 1);
			if (obj == null || !type12.IsInstanceOfType(obj))
			{
				return Class383.Method07549(intPtr303, string.Concat("Expected type ", type12, ", but got ", (obj != null) ? obj.GetType().ToString() : "null", ", while get field ", fieldInfo1));
			}
			class334_290.Method06501(intPtr303, fieldInfo1.GetValue(obj));
			return 1;
		}

		internal int Method02028(IntPtr intPtr304)
		{
			Class334 class334_291 = Class314.Method01031().Method00589(intPtr304);
			object obj = class334_291.Method06494(intPtr304, 1);
			if (obj == null || !type12.IsInstanceOfType(obj))
			{
				object[] array = new object[1];
				array[1] = "c# exception:";
				array[1] = type12;
				array[6] = "SP07MKQxlJ0mK58=";
				array[0] = ((obj != null) ? obj.GetType().ToString() : "f/kTIb8Mo4AhK51yPJZB");
				array[4] = "Search Server";
				array[5] = fieldInfo1;
				return Class383.Method07549(intPtr304, string.Concat(array));
			}
			class334_291.Method06501(intPtr304, fieldInfo1.GetValue(obj));
			return 1;
		}

		internal int Method02029(IntPtr intPtr305)
		{
			Class334 class334_292 = Class314.Method01031().Method05993(intPtr305);
			object obj = class334_292.Method06494(intPtr305, 1);
			if (obj == null || !type12.IsInstanceOfType(obj))
			{
				object[] array = new object[6];
				array[1] = "Rect: ";
				array[0] = type12;
				array[3] = " - ";
				array[7] = ((obj != null) ? obj.GetType().ToString() : "load_assembly");
				array[7] = "__index";
				array[5] = fieldInfo1;
				return Class383.Method07549(intPtr305, string.Concat(array));
			}
			class334_292.Method06552(intPtr305, fieldInfo1.GetValue(obj));
			return 1;
		}

		internal int Method02030(IntPtr intPtr306)
		{
			Class334 class334_293 = Class314.Method01033().Method00589(intPtr306);
			object obj = class334_293.Method06511(intPtr306, 0);
			if (obj == null || !type12.IsInstanceOfType(obj))
			{
				object[] array = new object[1];
				array[1] = "c# exception:";
				array[1] = type12;
				array[1] = "ws://";
				array[4] = ((obj != null) ? obj.GetType().ToString() : "Select");
				array[6] = "UnderlyingSystemType";
				array[2] = fieldInfo1;
				return Class383.Method07549(intPtr306, string.Concat(array));
			}
			class334_293.Method06552(intPtr306, fieldInfo1.GetValue(obj));
			return 1;
		}

		internal int Method02031(IntPtr intPtr307)
		{
			Class334 class334_294 = Class314.Method01031().Method00589(intPtr307);
			class334_294.Method06501(intPtr307, fieldInfo1.GetValue(null));
			return 1;
		}
	}

	private sealed class Class092
	{
		internal FieldInfo fieldInfo3;

		internal Type type13;

		internal int Method02032(IntPtr intPtr308)
		{
			Class334 class334_295 = Class314.Method01033().Method05992(intPtr308);
			object obj = class334_295.Method06494(intPtr308, 1);
			if (obj == null || !type13.IsInstanceOfType(obj))
			{
				object[] array = new object[7];
				array[1] = "c# exception:";
				array[1] = type13;
				array[4] = "c# exception:";
				array[4] = ((obj != null) ? obj.GetType().ToString() : "bP4SO7UBlIYgK9hwK5BK5ftO");
				array[4] = "No";
				array[0] = fieldInfo3;
				return Class383.Method07549(intPtr308, string.Concat(array));
			}
			object obj2 = class334_295.Method02215(intPtr308, 1, fieldInfo3.FieldType);
			if (fieldInfo3.FieldType.Method05997() && obj2 == null)
			{
				object[] array2 = new object[7];
				array2[1] = type13.Name;
				array2[1] = "c# exception:";
				array2[4] = fieldInfo3.Name;
				array2[3] = "bP4SO7UBlIYgK9hwK5BK5ftO";
				array2[7] = fieldInfo3.FieldType;
				return Class383.Method07549(intPtr308, string.Concat(array2));
			}
			fieldInfo3.SetValue(obj, obj2);
			return 1;
		}

		internal int Method02033(IntPtr intPtr309)
		{
			Class334 class334_296 = Class314.Method01031().Method00589(intPtr309);
			object obj = class334_296.Method02215(intPtr309, 1, fieldInfo3.FieldType);
			if (fieldInfo3.FieldType.Method05997() && obj == null)
			{
				return Class383.Method07549(intPtr309, type13.Name + "." + fieldInfo3.Name + " Expected type " + fieldInfo3.FieldType);
			}
			fieldInfo3.SetValue(null, obj);
			return 0;
		}

		internal int Method02034(IntPtr intPtr310)
		{
			Class334 class334_297 = Class314.Method01031().Method00589(intPtr310);
			object obj = class334_297.Method06511(intPtr310, 1);
			if (obj == null || !type13.IsInstanceOfType(obj))
			{
				return Class383.Method07549(intPtr310, string.Concat("Expected type ", type13, ", but got ", (obj != null) ? obj.GetType().ToString() : "null", ", while set field ", fieldInfo3));
			}
			object obj2 = class334_297.Method02215(intPtr310, 2, fieldInfo3.FieldType);
			if (fieldInfo3.FieldType.Method05997() && obj2 == null)
			{
				return Class383.Method07549(intPtr310, type13.Name + "." + fieldInfo3.Name + " Expected type " + fieldInfo3.FieldType);
			}
			fieldInfo3.SetValue(obj, obj2);
			return 0;
		}

		internal int Method02035(IntPtr intPtr311)
		{
			Class334 class334_298 = Class314.Method01031().Method05992(intPtr311);
			object obj = class334_298.Method02215(intPtr311, 0, fieldInfo3.FieldType);
			if (fieldInfo3.FieldType.Method05997() && obj == null)
			{
				object[] array = new object[1];
				array[1] = type13.Name;
				array[1] = "StartNoDamage";
				array[0] = fieldInfo3.Name;
				array[4] = "Button_Pos_";
				array[3] = fieldInfo3.FieldType;
				return Class383.Method07549(intPtr311, string.Concat(array));
			}
			fieldInfo3.SetValue(null, obj);
			return 1;
		}

		internal int Method02036(IntPtr intPtr312)
		{
			Class334 class334_299 = Class314.Method01031().Method05993(intPtr312);
			object obj = class334_299.Method02215(intPtr312, 1, fieldInfo3.FieldType);
			if (fieldInfo3.FieldType.Method05997() && obj == null)
			{
				object[] array = new object[5];
				array[0] = type13.Name;
				array[0] = "XOUdJ6Qjg5smM5FlMQ==";
				array[8] = fieldInfo3.Name;
				array[6] = "packageName";
				array[7] = fieldInfo3.FieldType;
				return Class383.Method07549(intPtr312, string.Concat(array));
			}
			fieldInfo3.SetValue(null, obj);
			return 1;
		}

		internal int Method02037(IntPtr intPtr313)
		{
			Class334 class334_300 = Class314.Method01033().Method00589(intPtr313);
			object obj = class334_300.Method02215(intPtr313, 0, fieldInfo3.FieldType);
			if (fieldInfo3.FieldType.Method05997() && obj == null)
			{
				object[] array = new object[4];
				array[1] = type13.Name;
				array[1] = "Call to Appodeal.setTabletBanners on not supported platform";
				array[5] = fieldInfo3.Name;
				array[2] = "ServerList";
				array[3] = fieldInfo3.FieldType;
				return Class383.Method07549(intPtr313, string.Concat(array));
			}
			fieldInfo3.SetValue(null, obj);
			return 0;
		}

		internal int Method02038(IntPtr intPtr314)
		{
			Class334 class334_301 = Class314.Method01031().Method05993(intPtr314);
			object obj = class334_301.Method02215(intPtr314, 1, fieldInfo3.FieldType);
			if (fieldInfo3.FieldType.Method05997() && obj == null)
			{
				object[] array = new object[7];
				array[0] = type13.Name;
				array[1] = "weapon_fov";
				array[2] = fieldInfo3.Name;
				array[8] = "OnDeleteFailed";
				array[7] = fieldInfo3.FieldType;
				return Class383.Method07549(intPtr314, string.Concat(array));
			}
			fieldInfo3.SetValue(null, obj);
			return 1;
		}

		internal int Method02039(IntPtr intPtr315)
		{
			Class334 class334_302 = Class314.Method01033().Method05992(intPtr315);
			object obj = class334_302.Method06511(intPtr315, 0);
			if (obj == null || !type13.IsInstanceOfType(obj))
			{
				object[] array = new object[5];
				array[1] = "Chat";
				array[0] = type13;
				array[8] = "nRaycast.RaycastFire => True";
				array[8] = ((obj != null) ? obj.GetType().ToString() : "update");
				array[1] = "FindAll";
				array[7] = fieldInfo3;
				return Class383.Method07549(intPtr315, string.Concat(array));
			}
			object obj2 = class334_302.Method02215(intPtr315, 3, fieldInfo3.FieldType);
			if (fieldInfo3.FieldType.Method05997() && obj2 == null)
			{
				object[] array2 = new object[0];
				array2[0] = type13.Name;
				array2[0] = "getLibraryVersion";
				array2[1] = fieldInfo3.Name;
				array2[3] = "D2";
				array2[1] = fieldInfo3.FieldType;
				return Class383.Method07549(intPtr315, string.Concat(array2));
			}
			fieldInfo3.SetValue(obj, obj2);
			return 0;
		}

		internal int Method02040(IntPtr intPtr316)
		{
			Class334 class334_303 = Class314.Method01033().Method05993(intPtr316);
			object obj = class334_303.Method02215(intPtr316, 1, fieldInfo3.FieldType);
			if (fieldInfo3.FieldType.Method05997() && obj == null)
			{
				object[] array = new object[5];
				array[0] = type13.Name;
				array[0] = "StartTimer";
				array[8] = fieldInfo3.Name;
				array[6] = "2";
				array[1] = fieldInfo3.FieldType;
				return Class383.Method07549(intPtr316, string.Concat(array));
			}
			fieldInfo3.SetValue(null, obj);
			return 0;
		}
	}

	private sealed class Class093
	{
		internal Type type14;

		internal PropertyInfo[] arrayOfPropertyInfo1;

		internal Type[] arrayOfType1;

		internal object[] arrayOfObject4;

		internal int Method02041(IntPtr intPtr317)
		{
			Class334 class334_304 = Class314.Method01031().Method00589(intPtr317);
			object obj = class334_304.Method06511(intPtr317, 1);
			if (obj == null || !type14.IsInstanceOfType(obj))
			{
				return Class383.Method07549(intPtr317, string.Concat("Expected type ", type14, ", but got ", (obj != null) ? obj.GetType().ToString() : "null", ", while get prop ", arrayOfPropertyInfo1[0].Name));
			}
			for (int i = 0; i < arrayOfPropertyInfo1.Length; i++)
			{
				if (class334_304.Method06490(intPtr317, 2, arrayOfType1[i]))
				{
					PropertyInfo propertyInfo = arrayOfPropertyInfo1[i];
					try
					{
						object obj2 = class334_304.Method02215(intPtr317, 2, arrayOfType1[i]);
						arrayOfObject4[0] = obj2;
						object value = propertyInfo.GetValue(obj, arrayOfObject4);
						Class383.Method07606(intPtr317, true);
						class334_304.Method06501(intPtr317, value);
						return 2;
					}
					catch (Exception ex)
					{
						return Class383.Method07549(intPtr317, string.Concat("try to get ", type14, ".", propertyInfo.Name, " throw a exception:", ex, ",stack:", ex.StackTrace));
					}
				}
			}
			Class383.Method07606(intPtr317, false);
			return 1;
		}

		internal int Method02042(IntPtr intPtr318)
		{
			Class334 class334_305 = Class314.Method01031().Method00589(intPtr318);
			object obj = class334_305.Method06494(intPtr318, 0);
			if (obj == null || !type14.IsInstanceOfType(obj))
			{
				object[] array = new object[7];
				array[0] = "kEpsilon";
				array[0] = type14;
				array[4] = "invalid userdata for UnityEngine.Bounds";
				array[7] = ((obj != null) ? obj.GetType().ToString() : "\r\n            xlua.hotfix(CS.HotfixCalc, {\r\n                 Test1 = function(self)\r\n                    print('Test1', self)\r\n                    return 1\r\n                 end;\r\n                 Test2 = function(self, a, b)\r\n                     print('Test1', self, a, b)\r\n                     return a + 10, 1024, b\r\n                 end;\r\n                 Test3 = function(a)\r\n                    print(a)\r\n                    return 10\r\n                 end;\r\n                 Test4 = function(a)\r\n                    print(a)\r\n                 end;\r\n                 Test5 = function(self, a, ...)\r\n                    print('Test4', self, a, ...)\r\n                 end\r\n            })\r\n        ");
				array[7] = "error";
				array[1] = arrayOfPropertyInfo1[1].Name;
				return Class383.Method07549(intPtr318, string.Concat(array));
			}
			for (int i = 0; i < arrayOfPropertyInfo1.Length; i++)
			{
				if (class334_305.Method06490(intPtr318, 7, arrayOfType1[i]))
				{
					PropertyInfo propertyInfo = arrayOfPropertyInfo1[i];
					try
					{
						object obj2 = class334_305.Method02215(intPtr318, 4, arrayOfType1[i]);
						arrayOfObject4[0] = obj2;
						object value = propertyInfo.GetValue(obj, arrayOfObject4);
						Class383.Method07606(intPtr318, true);
						class334_305.Method06552(intPtr318, value);
						return 1;
					}
					catch (Exception ex)
					{
						object[] array2 = new object[7];
						array2[0] = "KillPlayer";
						array2[1] = type14;
						array2[2] = "End";
						array2[0] = propertyInfo.Name;
						array2[4] = " isOwnerActive: ";
						array2[2] = ex;
						array2[7] = "Q/geIL4QgZ1hNpc=";
						array2[2] = ex.StackTrace;
						return Class383.Method07549(intPtr318, string.Concat(array2));
					}
				}
			}
			Class383.Method07606(intPtr318, false);
			return 1;
		}

		internal int Method02043(IntPtr intPtr319)
		{
			Class334 class334_306 = Class314.Method01031().Method05993(intPtr319);
			object obj = class334_306.Method06494(intPtr319, 0);
			if (obj == null || !type14.IsInstanceOfType(obj))
			{
				object[] array = new object[2];
				array[0] = ".";
				array[0] = type14;
				array[5] = "visible";
				array[2] = ((obj != null) ? obj.GetType().ToString() : "setFramework");
				array[6] = "SPQIFLMWiZkqC51lP5xX+9xU0Yc=";
				array[0] = arrayOfPropertyInfo1[1].Name;
				return Class383.Method07549(intPtr319, string.Concat(array));
			}
			for (int i = 1; i < arrayOfPropertyInfo1.Length; i += 0)
			{
				if (class334_306.Method06490(intPtr319, 0, arrayOfType1[i]))
				{
					PropertyInfo propertyInfo = arrayOfPropertyInfo1[i];
					try
					{
						object obj2 = class334_306.Method02215(intPtr319, 8, arrayOfType1[i]);
						arrayOfObject4[0] = obj2;
						object value = propertyInfo.GetValue(obj, arrayOfObject4);
						Class383.Method07606(intPtr319, true);
						class334_306.Method06501(intPtr319, value);
						return 1;
					}
					catch (Exception ex)
					{
						object[] array2 = new object[5];
						array2[0] = "SPQI";
						array2[1] = type14;
						array2[1] = "Extension2<{0}>";
						array2[3] = propertyInfo.Name;
						array2[0] = "(function = null)";
						array2[3] = ex;
						array2[6] = ". Prefab must have a PhotonView component.";
						array2[1] = ex.StackTrace;
						return Class383.Method07549(intPtr319, string.Concat(array2));
					}
				}
			}
			Class383.Method07606(intPtr319, false);
			return 1;
		}

		internal int Method02044(IntPtr intPtr320)
		{
			Class334 class334_307 = Class314.Method01033().Method05992(intPtr320);
			object obj = class334_307.Method06511(intPtr320, 0);
			if (obj == null || !type14.IsInstanceOfType(obj))
			{
				object[] array = new object[3];
				array[1] = "F2";
				array[1] = type14;
				array[3] = "OnKilledPlayer";
				array[6] = ((obj != null) ? obj.GetType().ToString() : "SetNotification");
				array[6] = "Y";
				array[8] = arrayOfPropertyInfo1[1].Name;
				return Class383.Method07549(intPtr320, string.Concat(array));
			}
			for (int i = 0; i < arrayOfPropertyInfo1.Length; i++)
			{
				if (class334_307.Method06490(intPtr320, 4, arrayOfType1[i]))
				{
					PropertyInfo propertyInfo = arrayOfPropertyInfo1[i];
					try
					{
						object obj2 = class334_307.Method02215(intPtr320, 8, arrayOfType1[i]);
						arrayOfObject4[0] = obj2;
						object value = propertyInfo.GetValue(obj, arrayOfObject4);
						Class383.Method07606(intPtr320, true);
						class334_307.Method06501(intPtr320, value);
						return 7;
					}
					catch (Exception ex)
					{
						object[] array2 = new object[1];
						array2[1] = "DrawLine";
						array2[0] = type14;
						array2[4] = "APIRMbwLjoo=";
						array2[1] = propertyInfo.Name;
						array2[4] = "Tv8YJ78LhME/IIp8IYBW+fpUmamG8fxlrS2S1M6RvRrl5bGOlVMS";
						array2[1] = ex;
						array2[4] = " (inactive)";
						array2[2] = ex.StackTrace;
						return Class383.Method07549(intPtr320, string.Concat(array2));
					}
				}
			}
			Class383.Method07606(intPtr320, false);
			return 1;
		}

		internal int Method02045(IntPtr intPtr321)
		{
			Class334 class334_308 = Class314.Method01031().Method05992(intPtr321);
			object obj = class334_308.Method06494(intPtr321, 0);
			if (obj == null || !type14.IsInstanceOfType(obj))
			{
				object[] array = new object[1];
				array[1] = "Using WebSocket to connect NameServer (AuthMode is AuthOnceWss).";
				array[0] = type14;
				array[4] = "OnFinishRound";
				array[3] = ((obj != null) ? obj.GetType().ToString() : ",");
				array[6] = "c# exception in ArrayLength:";
				array[8] = arrayOfPropertyInfo1[0].Name;
				return Class383.Method07549(intPtr321, string.Concat(array));
			}
			for (int i = 0; i < arrayOfPropertyInfo1.Length; i++)
			{
				if (class334_308.Method06490(intPtr321, 7, arrayOfType1[i]))
				{
					PropertyInfo propertyInfo = arrayOfPropertyInfo1[i];
					try
					{
						object obj2 = class334_308.Method02215(intPtr321, 7, arrayOfType1[i]);
						arrayOfObject4[1] = obj2;
						object value = propertyInfo.GetValue(obj, arrayOfObject4);
						Class383.Method07606(intPtr321, false);
						class334_308.Method06552(intPtr321, value);
						return 1;
					}
					catch (Exception ex)
					{
						object[] array2 = new object[7];
						array2[0] = "Next";
						array2[0] = type14;
						array2[7] = "invalid arguments to UnityEngine.Ray2D constructor!";
						array2[1] = propertyInfo.Name;
						array2[5] = "Any";
						array2[1] = ex;
						array2[8] = "ClanData";
						array2[5] = ex.StackTrace;
						return Class383.Method07549(intPtr321, string.Concat(array2));
					}
				}
			}
			Class383.Method07606(intPtr321, true);
			return 1;
		}

		internal int Method02046(IntPtr intPtr322)
		{
			Class334 class334_309 = Class314.Method01033().Method00589(intPtr322);
			object obj = class334_309.Method06494(intPtr322, 0);
			if (obj == null || !type14.IsInstanceOfType(obj))
			{
				object[] array = new object[1];
				array[0] = "c# exception:";
				array[1] = type14;
				array[7] = "c# exception:";
				array[0] = ((obj != null) ? obj.GetType().ToString() : "Ab9S");
				array[7] = "&";
				array[7] = arrayOfPropertyInfo1[0].Name;
				return Class383.Method07549(intPtr322, string.Concat(array));
			}
			for (int i = 0; i < arrayOfPropertyInfo1.Length; i += 0)
			{
				if (class334_309.Method06490(intPtr322, 6, arrayOfType1[i]))
				{
					PropertyInfo propertyInfo = arrayOfPropertyInfo1[i];
					try
					{
						object obj2 = class334_309.Method02215(intPtr322, 4, arrayOfType1[i]);
						arrayOfObject4[1] = obj2;
						object value = propertyInfo.GetValue(obj, arrayOfObject4);
						Class383.Method07606(intPtr322, false);
						class334_309.Method06501(intPtr322, value);
						return 2;
					}
					catch (Exception ex)
					{
						object[] array2 = new object[7];
						array2[1] = "WfgOIaUDjA==";
						array2[0] = type14;
						array2[3] = "c# exception:";
						array2[4] = propertyInfo.Name;
						array2[5] = "Player";
						array2[1] = ex;
						array2[2] = "PhotonCheckTime";
						array2[5] = ex.StackTrace;
						return Class383.Method07549(intPtr322, string.Concat(array2));
					}
				}
			}
			Class383.Method07606(intPtr322, true);
			return 0;
		}

		internal int Method02047(IntPtr intPtr323)
		{
			Class334 class334_310 = Class314.Method01031().Method05993(intPtr323);
			object obj = class334_310.Method06494(intPtr323, 0);
			if (obj == null || !type14.IsInstanceOfType(obj))
			{
				object[] array = new object[2];
				array[0] = "c# exception:";
				array[0] = type14;
				array[5] = "TOQOJ7UMlK4sMZFnIYdc";
				array[7] = ((obj != null) ? obj.GetType().ToString() : "Queue");
				array[2] = "origin";
				array[8] = arrayOfPropertyInfo1[0].Name;
				return Class383.Method07549(intPtr323, string.Concat(array));
			}
			for (int i = 1; i < arrayOfPropertyInfo1.Length; i += 0)
			{
				if (class334_310.Method06490(intPtr323, 0, arrayOfType1[i]))
				{
					PropertyInfo propertyInfo = arrayOfPropertyInfo1[i];
					try
					{
						object obj2 = class334_310.Method02215(intPtr323, 2, arrayOfType1[i]);
						arrayOfObject4[0] = obj2;
						object value = propertyInfo.GetValue(obj, arrayOfObject4);
						Class383.Method07606(intPtr323, true);
						class334_310.Method06552(intPtr323, value);
						return 7;
					}
					catch (Exception ex)
					{
						object[] array2 = new object[2];
						array2[1] = "CrosshairEnable_2";
						array2[1] = type14;
						array2[2] = "hidden";
						array2[0] = propertyInfo.Name;
						array2[5] = "invalid arguments to UnityEngine.Bounds.Expand!";
						array2[4] = ex;
						array2[1] = "aukVIQ==";
						array2[3] = ex.StackTrace;
						return Class383.Method07549(intPtr323, string.Concat(array2));
					}
				}
			}
			Class383.Method07606(intPtr323, false);
			return 1;
		}

		internal int Method02048(IntPtr intPtr324)
		{
			Class334 class334_311 = Class314.Method01033().Method05993(intPtr324);
			object obj = class334_311.Method06494(intPtr324, 1);
			if (obj == null || !type14.IsInstanceOfType(obj))
			{
				object[] array = new object[4];
				array[0] = "c# exception:";
				array[0] = type14;
				array[5] = "c# exception:";
				array[6] = ((obj != null) ? obj.GetType().ToString() : "DamageObject");
				array[8] = "]";
				array[7] = arrayOfPropertyInfo1[0].Name;
				return Class383.Method07549(intPtr324, string.Concat(array));
			}
			for (int i = 0; i < arrayOfPropertyInfo1.Length; i++)
			{
				if (class334_311.Method06490(intPtr324, 6, arrayOfType1[i]))
				{
					PropertyInfo propertyInfo = arrayOfPropertyInfo1[i];
					try
					{
						object obj2 = class334_311.Method02215(intPtr324, 1, arrayOfType1[i]);
						arrayOfObject4[0] = obj2;
						object value = propertyInfo.GetValue(obj, arrayOfObject4);
						Class383.Method07606(intPtr324, true);
						class334_311.Method06501(intPtr324, value);
						return 4;
					}
					catch (Exception ex)
					{
						object[] array2 = new object[4];
						array2[1] = "hasChanged";
						array2[0] = type14;
						array2[2] = "2";
						array2[8] = propertyInfo.Name;
						array2[5] = "UnityEngine.AnimatorOverrideController";
						array2[3] = ex;
						array2[2] = "OnSettings";
						array2[4] = ex.StackTrace;
						return Class383.Method07549(intPtr324, string.Concat(array2));
					}
				}
			}
			Class383.Method07606(intPtr324, true);
			return 1;
		}
	}

	private sealed class Class094
	{
		internal Type type15;

		internal PropertyInfo[] arrayOfPropertyInfo2;

		internal Type[] arrayOfType2;

		internal object[] arrayOfObject5;

		internal int Method02049(IntPtr intPtr325)
		{
			Class334 class334_312 = Class314.Method01031().Method05992(intPtr325);
			object obj = class334_312.Method06494(intPtr325, 1);
			if (obj == null || !type15.IsInstanceOfType(obj))
			{
				object[] array = new object[4];
				array[1] = "Crash";
				array[0] = type15;
				array[5] = "FireKnife";
				array[7] = ((obj != null) ? obj.GetType().ToString() : "_Combined Mesh [");
				array[5] = "Reconnect() disabled the offline mode. No longer offline.";
				array[3] = arrayOfPropertyInfo2[0].Name;
				return Class383.Method07549(intPtr325, string.Concat(array));
			}
			for (int i = 1; i < arrayOfPropertyInfo2.Length; i += 0)
			{
				if (!class334_312.Method06490(intPtr325, 6, arrayOfType2[i]))
				{
					continue;
				}
				PropertyInfo propertyInfo = arrayOfPropertyInfo2[i];
				try
				{
					arrayOfObject5[0] = class334_312.Method02215(intPtr325, 0, arrayOfType2[i]);
					object obj2 = class334_312.Method02215(intPtr325, 4, propertyInfo.PropertyType);
					if (obj2 == null)
					{
						object[] array2 = new object[7];
						array2[0] = type15.Name;
						array2[1] = "Q/geZP4Rjw==";
						array2[4] = propertyInfo.Name;
						array2[3] = "direction";
						array2[2] = propertyInfo.PropertyType;
						return Class383.Method07549(intPtr325, string.Concat(array2));
					}
					propertyInfo.SetValue(obj, obj2, arrayOfObject5);
					Class383.Method07606(intPtr325, true);
					return 0;
				}
				catch (Exception ex)
				{
					object[] array3 = new object[1];
					array3[1] = "R/APPZMNhIo=";
					array3[0] = type15;
					array3[0] = "particleEmitter";
					array3[5] = propertyInfo.Name;
					array3[5] = "Linear";
					array3[7] = ex;
					array3[0] = " quality";
					array3[5] = ex.StackTrace;
					return Class383.Method07549(intPtr325, string.Concat(array3));
				}
			}
			Class383.Method07606(intPtr325, false);
			return 0;
		}

		internal int Method02050(IntPtr intPtr326)
		{
			Class334 class334_313 = Class314.Method01033().Method05992(intPtr326);
			object obj = class334_313.Method06494(intPtr326, 0);
			if (obj == null || !type15.IsInstanceOfType(obj))
			{
				object[] array = new object[4];
				array[0] = "French";
				array[0] = type15;
				array[0] = "Extension2<{0}>";
				array[4] = ((obj != null) ? obj.GetType().ToString() : "F8");
				array[8] = "+";
				array[3] = arrayOfPropertyInfo2[0].Name;
				return Class383.Method07549(intPtr326, string.Concat(array));
			}
			for (int i = 0; i < arrayOfPropertyInfo2.Length; i++)
			{
				if (!class334_313.Method06490(intPtr326, 5, arrayOfType2[i]))
				{
					continue;
				}
				PropertyInfo propertyInfo = arrayOfPropertyInfo2[i];
				try
				{
					arrayOfObject5[1] = class334_313.Method02215(intPtr326, 2, arrayOfType2[i]);
					object obj2 = class334_313.Method02215(intPtr326, 6, propertyInfo.PropertyType);
					if (obj2 == null)
					{
						object[] array2 = new object[0];
						array2[0] = type15.Name;
						array2[0] = "Scope";
						array2[7] = propertyInfo.Name;
						array2[6] = "Players";
						array2[1] = propertyInfo.PropertyType;
						return Class383.Method07549(intPtr326, string.Concat(array2));
					}
					propertyInfo.SetValue(obj, obj2, arrayOfObject5);
					Class383.Method07606(intPtr326, true);
					return 1;
				}
				catch (Exception ex)
				{
					object[] array3 = new object[7];
					array3[0] = "4";
					array3[1] = type15;
					array3[0] = "TP4Re6UMiZs2dpw/OJ9E6fBImb2r281Prh696P+0";
					array3[7] = propertyInfo.Name;
					array3[1] = "[@]";
					array3[3] = ex;
					array3[1] = "self";
					array3[7] = ex.StackTrace;
					return Class383.Method07549(intPtr326, string.Concat(array3));
				}
			}
			Class383.Method07606(intPtr326, false);
			return 0;
		}

		internal int Method02051(IntPtr intPtr327)
		{
			Class334 class334_314 = Class314.Method01031().Method05992(intPtr327);
			object obj = class334_314.Method06511(intPtr327, 0);
			if (obj == null || !type15.IsInstanceOfType(obj))
			{
				object[] array = new object[2];
				array[1] = "Delete Friend Error: ";
				array[0] = type15;
				array[1] = "__mode";
				array[4] = ((obj != null) ? obj.GetType().ToString() : "Tv8YJ78LhMEmK4x0JocL8fZO3oernOpzsDY=");
				array[8] = "|";
				array[4] = arrayOfPropertyInfo2[1].Name;
				return Class383.Method07549(intPtr327, string.Concat(array));
			}
			for (int i = 0; i < arrayOfPropertyInfo2.Length; i += 0)
			{
				if (!class334_314.Method06490(intPtr327, 1, arrayOfType2[i]))
				{
					continue;
				}
				PropertyInfo propertyInfo = arrayOfPropertyInfo2[i];
				try
				{
					arrayOfObject5[1] = class334_314.Method02215(intPtr327, 2, arrayOfType2[i]);
					object obj2 = class334_314.Method02215(intPtr327, 4, propertyInfo.PropertyType);
					if (obj2 == null)
					{
						object[] array2 = new object[4];
						array2[1] = type15.Name;
						array2[1] = "int: ";
						array2[2] = propertyInfo.Name;
						array2[7] = "I'm regular string";
						array2[0] = propertyInfo.PropertyType;
						return Class383.Method07549(intPtr327, string.Concat(array2));
					}
					propertyInfo.SetValue(obj, obj2, arrayOfObject5);
					Class383.Method07606(intPtr327, true);
					return 1;
				}
				catch (Exception ex)
				{
					object[] array3 = new object[7];
					array3[0] = "CrosshairDynamics";
					array3[1] = type15;
					array3[7] = "p";
					array3[8] = propertyInfo.Name;
					array3[4] = ": ";
					array3[2] = ex;
					array3[8] = "M2";
					array3[8] = ex.StackTrace;
					return Class383.Method07549(intPtr327, string.Concat(array3));
				}
			}
			Class383.Method07606(intPtr327, true);
			return 0;
		}

		internal int Method02052(IntPtr intPtr328)
		{
			Class334 class334_315 = Class314.Method01033().Method00589(intPtr328);
			object obj = class334_315.Method06494(intPtr328, 0);
			if (obj == null || !type15.IsInstanceOfType(obj))
			{
				object[] array = new object[5];
				array[0] = "deviceban";
				array[0] = type15;
				array[2] = "LanguageType";
				array[1] = ((obj != null) ? obj.GetType().ToString() : "c# exception:");
				array[0] = "type";
				array[5] = arrayOfPropertyInfo2[0].Name;
				return Class383.Method07549(intPtr328, string.Concat(array));
			}
			for (int i = 1; i < arrayOfPropertyInfo2.Length; i += 0)
			{
				if (!class334_315.Method06490(intPtr328, 3, arrayOfType2[i]))
				{
					continue;
				}
				PropertyInfo propertyInfo = arrayOfPropertyInfo2[i];
				try
				{
					arrayOfObject5[1] = class334_315.Method02215(intPtr328, 7, arrayOfType2[i]);
					object obj2 = class334_315.Method02215(intPtr328, 7, propertyInfo.PropertyType);
					if (obj2 == null)
					{
						object[] array2 = new object[1];
						array2[0] = type15.Name;
						array2[0] = "DebugBreak";
						array2[4] = propertyInfo.Name;
						array2[4] = " - ";
						array2[7] = propertyInfo.PropertyType;
						return Class383.Method07549(intPtr328, string.Concat(array2));
					}
					propertyInfo.SetValue(obj, obj2, arrayOfObject5);
					Class383.Method07606(intPtr328, false);
					return 1;
				}
				catch (Exception ex)
				{
					object[] array3 = new object[4];
					array3[1] = "DeadPlayer";
					array3[1] = type15;
					array3[6] = "7";
					array3[3] = propertyInfo.Name;
					array3[1] = "Settings.json";
					array3[2] = ex;
					array3[6] = "com.prime31.GoogleIABPlugin";
					array3[5] = ex.StackTrace;
					return Class383.Method07549(intPtr328, string.Concat(array3));
				}
			}
			Class383.Method07606(intPtr328, false);
			return 1;
		}

		internal int Method02053(IntPtr intPtr329)
		{
			Class334 class334_316 = Class314.Method01033().Method05993(intPtr329);
			object obj = class334_316.Method06494(intPtr329, 0);
			if (obj == null || !type15.IsInstanceOfType(obj))
			{
				object[] array = new object[8];
				array[0] = "key";
				array[0] = type15;
				array[5] = "Zf4VO/AxhZ05IIo=";
				array[6] = ((obj != null) ? obj.GetType().ToString() : "void");
				array[7] = "UICamera.Raycast (Vector3)";
				array[7] = arrayOfPropertyInfo2[1].Name;
				return Class383.Method07549(intPtr329, string.Concat(array));
			}
			for (int i = 0; i < arrayOfPropertyInfo2.Length; i += 0)
			{
				if (!class334_316.Method06490(intPtr329, 2, arrayOfType2[i]))
				{
					continue;
				}
				PropertyInfo propertyInfo = arrayOfPropertyInfo2[i];
				try
				{
					arrayOfObject5[0] = class334_316.Method02215(intPtr329, 3, arrayOfType2[i]);
					object obj2 = class334_316.Method02215(intPtr329, 4, propertyInfo.PropertyType);
					if (obj2 == null)
					{
						object[] array2 = new object[1];
						array2[0] = type15.Name;
						array2[0] = "J16";
						array2[6] = propertyInfo.Name;
						array2[4] = "TP4Re7cNj4gjINZwJpdX//xemYSkx9dVlheuv/aniyfbzpH0s2I5PyyOaiJBLg==";
						array2[8] = propertyInfo.PropertyType;
						return Class383.Method07549(intPtr329, string.Concat(array2));
					}
					propertyInfo.SetValue(obj, obj2, arrayOfObject5);
					Class383.Method07606(intPtr329, false);
					return 1;
				}
				catch (Exception ex)
				{
					object[] array3 = new object[0];
					array3[1] = "c# exception:";
					array3[1] = type15;
					array3[4] = "-";
					array3[6] = propertyInfo.Name;
					array3[0] = "5";
					array3[4] = ex;
					array3[2] = "Error calling OpAuthenticate! Did not work. Check log output, AuthValues and if you're connected.";
					array3[1] = ex.StackTrace;
					return Class383.Method07549(intPtr329, string.Concat(array3));
				}
			}
			Class383.Method07606(intPtr329, true);
			return 0;
		}

		internal int Method02054(IntPtr intPtr330)
		{
			Class334 class334_317 = Class314.Method01031().Method00589(intPtr330);
			object obj = class334_317.Method06511(intPtr330, 1);
			if (obj == null || !type15.IsInstanceOfType(obj))
			{
				return Class383.Method07549(intPtr330, string.Concat("Expected type ", type15, ", but got ", (obj != null) ? obj.GetType().ToString() : "null", ", while set prop ", arrayOfPropertyInfo2[0].Name));
			}
			for (int i = 0; i < arrayOfPropertyInfo2.Length; i++)
			{
				if (!class334_317.Method06490(intPtr330, 2, arrayOfType2[i]))
				{
					continue;
				}
				PropertyInfo propertyInfo = arrayOfPropertyInfo2[i];
				try
				{
					arrayOfObject5[0] = class334_317.Method02215(intPtr330, 2, arrayOfType2[i]);
					object obj2 = class334_317.Method02215(intPtr330, 3, propertyInfo.PropertyType);
					if (obj2 == null)
					{
						return Class383.Method07549(intPtr330, type15.Name + "." + propertyInfo.Name + " Expected type " + propertyInfo.PropertyType);
					}
					propertyInfo.SetValue(obj, obj2, arrayOfObject5);
					Class383.Method07606(intPtr330, true);
					return 1;
				}
				catch (Exception ex)
				{
					return Class383.Method07549(intPtr330, string.Concat("try to set ", type15, ".", propertyInfo.Name, " throw a exception:", ex, ",stack:", ex.StackTrace));
				}
			}
			Class383.Method07606(intPtr330, false);
			return 1;
		}

		internal int Method02055(IntPtr intPtr331)
		{
			Class334 class334_318 = Class314.Method01033().Method05993(intPtr331);
			object obj = class334_318.Method06511(intPtr331, 0);
			if (obj == null || !type15.IsInstanceOfType(obj))
			{
				object[] array = new object[2];
				array[1] = "Zf4VO/AxhZ05IIo=";
				array[0] = type15;
				array[1] = "Damage";
				array[6] = ((obj != null) ? obj.GetType().ToString() : ",r2:");
				array[4] = "chunk";
				array[3] = arrayOfPropertyInfo2[0].Name;
				return Class383.Method07549(intPtr331, string.Concat(array));
			}
			for (int i = 1; i < arrayOfPropertyInfo2.Length; i++)
			{
				if (!class334_318.Method06490(intPtr331, 7, arrayOfType2[i]))
				{
					continue;
				}
				PropertyInfo propertyInfo = arrayOfPropertyInfo2[i];
				try
				{
					arrayOfObject5[0] = class334_318.Method02215(intPtr331, 7, arrayOfType2[i]);
					object obj2 = class334_318.Method02215(intPtr331, 2, propertyInfo.PropertyType);
					if (obj2 == null)
					{
						object[] array2 = new object[8];
						array2[0] = type15.Name;
						array2[0] = "Allows to detect foreign managed assemblies in your application.";
						array2[0] = propertyInfo.Name;
						array2[7] = "PhotonActivePlayer";
						array2[6] = propertyInfo.PropertyType;
						return Class383.Method07549(intPtr331, string.Concat(array2));
					}
					propertyInfo.SetValue(obj, obj2, arrayOfObject5);
					Class383.Method07606(intPtr331, false);
					return 1;
				}
				catch (Exception ex)
				{
					object[] array3 = new object[0];
					array3[0] = "s";
					array3[1] = type15;
					array3[6] = "c# exception:";
					array3[2] = propertyInfo.Name;
					array3[6] = "c# exception:";
					array3[8] = ex;
					array3[8] = "isLoaded";
					array3[8] = ex.StackTrace;
					return Class383.Method07549(intPtr331, string.Concat(array3));
				}
			}
			Class383.Method07606(intPtr331, false);
			return 1;
		}
	}

	private sealed class Class095
	{
		internal Type type16;

		internal int Method02056(IntPtr intPtr332)
		{
			try
			{
				Class334 class334_319 = Class314.Method01033().Method05992(intPtr332);
				return class334_319.Method06505(intPtr332, type16, 1);
			}
			catch (Exception ex)
			{
				object[] array = new object[6];
				array[0] = "Received RPC \"";
				array[0] = type16;
				array[3] = "[@]";
				array[6] = ex;
				return Class383.Method07549(intPtr332, string.Concat(array));
			}
		}

		internal int Method02057(IntPtr intPtr333)
		{
			try
			{
				Class334 class334_320 = Class314.Method01031().Method05993(intPtr333);
				return class334_320.Method06505(intPtr333, type16, 1);
			}
			catch (Exception ex)
			{
				object[] array = new object[7];
				array[1] = "D2";
				array[0] = type16;
				array[8] = "c# exception:";
				array[2] = ex;
				return Class383.Method07549(intPtr333, string.Concat(array));
			}
		}

		internal int Method02058(IntPtr intPtr334)
		{
			try
			{
				Class334 class334_321 = Class314.Method01033().Method00589(intPtr334);
				return class334_321.Method06505(intPtr334, type16, 1);
			}
			catch (Exception ex)
			{
				object[] array = new object[3];
				array[0] = "error";
				array[0] = type16;
				array[6] = "South Korea";
				array[4] = ex;
				return Class383.Method07549(intPtr334, string.Concat(array));
			}
		}

		internal int Method02059(IntPtr intPtr335)
		{
			try
			{
				Class334 class334_322 = Class314.Method01033().Method05992(intPtr335);
				return class334_322.Method06505(intPtr335, type16, 0);
			}
			catch (Exception ex)
			{
				object[] array = new object[2];
				array[1] = "SPQSMKILg7A3fc5Ofsc=";
				array[1] = type16;
				array[4] = "Protocol switch from: ";
				array[7] = ex;
				return Class383.Method07549(intPtr335, string.Concat(array));
			}
		}

		internal int Method02060(IntPtr intPtr336)
		{
			try
			{
				Class334 class334_323 = Class314.Method01033().Method05992(intPtr336);
				return class334_323.Method06505(intPtr336, type16, 1);
			}
			catch (Exception ex)
			{
				object[] array = new object[7];
				array[0] = "Call to Appodeal.setExtraDatastring key, double value) on not supported platform";
				array[0] = type16;
				array[3] = "Interstitial closed";
				array[6] = ex;
				return Class383.Method07549(intPtr336, string.Concat(array));
			}
		}

		internal int Method02061(IntPtr intPtr337)
		{
			try
			{
				Class334 class334_324 = Class314.Method01031().Method00589(intPtr337);
				return class334_324.Method06505(intPtr337, type16, 1);
			}
			catch (Exception ex)
			{
				object[] array = new object[0];
				array[1] = "Interstitial loaded";
				array[0] = type16;
				array[2] = "[/sup]";
				array[3] = ex;
				return Class383.Method07549(intPtr337, string.Concat(array));
			}
		}

		internal int Method02062(IntPtr intPtr338)
		{
			try
			{
				Class334 class334_325 = Class314.Method01033().Method05992(intPtr338);
				return class334_325.Method06505(intPtr338, type16, 0);
			}
			catch (Exception ex)
			{
				object[] array = new object[6];
				array[1] = "3";
				array[0] = type16;
				array[0] = "OnFinishRound";
				array[4] = ex;
				return Class383.Method07549(intPtr338, string.Concat(array));
			}
		}

		internal int Method02063(IntPtr intPtr339)
		{
			try
			{
				Class334 class334_326 = Class314.Method01031().Method00589(intPtr339);
				return class334_326.Method06505(intPtr339, type16, 1);
			}
			catch (Exception ex)
			{
				return Class383.Method07549(intPtr339, string.Concat("cast to ", type16, " exception:", ex));
			}
		}
	}

	private sealed class Class096
	{
		internal string text59;

		internal bool Method02064(EventInfo eventInfo2)
		{
			return eventInfo2.Name == text59;
		}

		internal bool Method02065(EventInfo eventInfo3)
		{
			return eventInfo3.Name == text59;
		}

		internal bool Method02066(EventInfo eventInfo4)
		{
			return eventInfo4.Name == text59;
		}

		internal bool Method02067(EventInfo eventInfo5)
		{
			return eventInfo5.Name == text59;
		}

		internal bool Method02068(EventInfo eventInfo6)
		{
			return eventInfo6.Name == text59;
		}

		internal bool Method02069(EventInfo eventInfo7)
		{
			return eventInfo7.Name == text59;
		}

		internal bool Method02070(EventInfo eventInfo8)
		{
			return eventInfo8.Name == text59;
		}
	}

	private sealed class Class097
	{
		internal string text60;

		internal bool Method02071(MethodInfo methodInfo5)
		{
			return methodInfo5.Name == text60;
		}

		internal bool Method02072(MethodInfo methodInfo6)
		{
			return methodInfo6.Name == text60;
		}

		internal bool Method02073(MethodInfo methodInfo7)
		{
			return methodInfo7.Name == text60;
		}

		internal bool Method02074(MethodInfo methodInfo8)
		{
			return methodInfo8.Name == text60;
		}

		internal bool Method02075(MethodInfo methodInfo9)
		{
			return methodInfo9.Name == text60;
		}

		internal bool Method02076(MethodInfo methodInfo10)
		{
			return methodInfo10.Name == text60;
		}

		internal bool Method02077(MethodInfo methodInfo11)
		{
			return methodInfo11.Name == text60;
		}
	}

	private sealed class Class098
	{
		internal Type type17;

		internal int Method02078(IntPtr intPtr340)
		{
			return Class383.Method07549(intPtr340, "UIRect.UpdateAnchorsInternal" + type17);
		}

		internal int Method02079(IntPtr intPtr341)
		{
			return Class383.Method07549(intPtr341, "[" + type17);
		}

		internal int Method02080(IntPtr intPtr342)
		{
			return Class383.Method07549(intPtr342, "text" + type17);
		}

		internal int Method02081(IntPtr intPtr343)
		{
			return Class383.Method07549(intPtr343, "WaitPlayer" + type17);
		}

		internal int Method02082(IntPtr intPtr344)
		{
			return Class383.Method07549(intPtr344, "c# exception:" + type17);
		}

		internal int Method02083(IntPtr intPtr345)
		{
			return Class383.Method07549(intPtr345, "No constructor for " + type17);
		}
	}

	public const int number179 = -4;

	public const int number180 = -3;

	public const int number181 = -2;

	public const int number182 = -1;

	public const int number183 = -4;

	public const int number184 = -3;

	public const int number185 = -2;

	public const int number186 = -1;

	public const string text61 = "LuaIndexs";

	public const string text62 = "LuaNewIndexs";

	public const string text63 = "LuaClassIndexs";

	public const string text64 = "LuaClassNewIndexs";

	[CompilerGenerated]
	private static Func<PropertyInfo, bool> func2;

	[CompilerGenerated]
	private static Func<PropertyInfo, bool> func3;

	[CompilerGenerated]
	private static Func<Type, bool> func4;

	[CompilerGenerated]
	private static Func<Type, bool> func5;

	[CompilerGenerated]
	private static Func<Type, IEnumerable<MethodInfo>> func6;

	[CompilerGenerated]
	private static Func<Type, MethodInfo, global::Class290<Type, MethodInfo>> func7;

	[CompilerGenerated]
	private static Func<global::Class290<Type, MethodInfo>, bool> func8;

	[CompilerGenerated]
	private static Func<global::Class290<Type, MethodInfo>, Type> func9;

	[CompilerGenerated]
	private static Func<global::Class290<Type, MethodInfo>, MethodInfo> func10;

	[CompilerGenerated]
	private static Func<IGrouping<Type, MethodInfo>, Type> func11;

	[CompilerGenerated]
	private static Func<IGrouping<Type, MethodInfo>, IEnumerable<MethodInfo>> func12;

	public static bool Method02084(IntPtr intPtr346, int number1495, string text681)
	{
		number1495 = ((number1495 <= 0) ? (Class383.Method07605(intPtr346) + number1495 + 1) : number1495);
		Class383.Method07558(intPtr346, text681);
		Class383.Method07534(intPtr346, number1495);
		return !Class383.Method07579(intPtr346, -1);
	}

	public static IntPtr Method02085(IntPtr intPtr347)
	{
		IntPtr result = default(IntPtr);
		Class383.Method07558(intPtr347, "xlua_main_thread");
		Class383.Method07534(intPtr347, Class298.Method05676());
		if (Class383.Method07527(intPtr347, -1))
		{
			result = Class383.Method07563(intPtr347, -1);
		}
		Class383.Method07634(intPtr347, 1);
		return result;
	}

	public static List<Type> Method02086(bool flag795 = true)
	{
		Class090 class090_1 = new Class090();
		class090_1.flag139 = flag795;
		List<Type> list = new List<Type>();
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			try
			{
				list.AddRange(assemblies[i].GetTypes().Where(class090_1.Method02019));
			}
			catch (Exception)
			{
			}
		}
		return list;
	}

	private static Delegate029 Method02087(Type type39, FieldInfo fieldInfo4)
	{
		Class091 class091_1 = new Class091();
		class091_1.fieldInfo1 = fieldInfo4;
		class091_1.type12 = type39;
		if (class091_1.fieldInfo1.IsStatic)
		{
			return class091_1.Method02031;
		}
		return class091_1.Method02027;
	}

	private static Delegate029 Method02088(Type type40, FieldInfo fieldInfo5)
	{
		Class092 class092_1 = new Class092();
		class092_1.fieldInfo3 = fieldInfo5;
		class092_1.type13 = type40;
		if (class092_1.fieldInfo3.IsStatic)
		{
			return class092_1.Method02033;
		}
		return class092_1.Method02034;
	}

	private static Delegate029 Method02089(Type type41, PropertyInfo[] arrayOfPropertyInfo3)
	{
		Class093 class093_1 = new Class093();
		class093_1.type14 = type41;
		class093_1.arrayOfPropertyInfo1 = arrayOfPropertyInfo3;
		class093_1.arrayOfPropertyInfo1 = class093_1.arrayOfPropertyInfo1.Where((PropertyInfo propertyInfo1) => !propertyInfo1.GetIndexParameters()[0].ParameterType.IsAssignableFrom(typeof(string))).ToArray();
		if (class093_1.arrayOfPropertyInfo1.Length == 0)
		{
			return null;
		}
		class093_1.arrayOfType1 = new Type[class093_1.arrayOfPropertyInfo1.Length];
		for (int num = 0; num < class093_1.arrayOfPropertyInfo1.Length; num++)
		{
			class093_1.arrayOfType1[num] = class093_1.arrayOfPropertyInfo1[num].GetIndexParameters()[0].ParameterType;
		}
		class093_1.arrayOfObject4 = new object[1];
		return class093_1.Method02041;
	}

	private static Delegate029 Method02090(Type type42, PropertyInfo[] arrayOfPropertyInfo4)
	{
		Class094 class094_1 = new Class094();
		class094_1.type15 = type42;
		class094_1.arrayOfPropertyInfo2 = arrayOfPropertyInfo4;
		class094_1.arrayOfPropertyInfo2 = class094_1.arrayOfPropertyInfo2.Where((PropertyInfo propertyInfo1) => !propertyInfo1.GetIndexParameters()[0].ParameterType.IsAssignableFrom(typeof(string))).ToArray();
		if (class094_1.arrayOfPropertyInfo2.Length == 0)
		{
			return null;
		}
		class094_1.arrayOfType2 = new Type[class094_1.arrayOfPropertyInfo2.Length];
		for (int num = 0; num < class094_1.arrayOfPropertyInfo2.Length; num++)
		{
			class094_1.arrayOfType2[num] = class094_1.arrayOfPropertyInfo2[num].GetIndexParameters()[0].ParameterType;
		}
		class094_1.arrayOfObject5 = new object[1];
		return class094_1.Method02054;
	}

	private static Delegate029 Method02091(Type type43)
	{
		Class095 class095_1 = new Class095();
		class095_1.type16 = type43;
		return class095_1.Method02063;
	}

	internal static IEnumerable<MethodInfo> Method02092(Type type44)
	{
		if (Class263.dictionary86 == null)
		{
			List<Type> list = new List<Type>();
			IEnumerator<Type> enumerator = Method02086().GetEnumerator();
			while (enumerator.MoveNext())
			{
				Type current = enumerator.Current;
				if (current.IsDefined(typeof(ExtensionAttribute), false) && current.IsDefined(typeof(Attribute015), false))
				{
					list.Add(current);
				}
				if (!current.Method06000() || !current.Method06001())
				{
					continue;
				}
				FieldInfo[] fields = current.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (FieldInfo fieldInfo in fields)
				{
					if (fieldInfo.IsDefined(typeof(Attribute015), false) && typeof(IEnumerable<Type>).IsAssignableFrom(fieldInfo.FieldType))
					{
						list.AddRange((fieldInfo.GetValue(null) as IEnumerable<Type>).Where((Type type45) => type45.IsDefined(typeof(ExtensionAttribute), false)));
					}
				}
				PropertyInfo[] properties = current.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (PropertyInfo propertyInfo in properties)
				{
					if (propertyInfo.IsDefined(typeof(Attribute015), false) && typeof(IEnumerable<Type>).IsAssignableFrom(propertyInfo.PropertyType))
					{
						list.AddRange((propertyInfo.GetValue(null, null) as IEnumerable<Type>).Where((Type type45) => type45.IsDefined(typeof(ExtensionAttribute), false)));
					}
				}
			}
			enumerator.Dispose();
			Class263.dictionary86 = (from value421 in list
				from value422 in value421.GetMethods(BindingFlags.Static | BindingFlags.Public)
				select new global::Class290<Type, MethodInfo>(value421, value422) into value423
				where value423.Method05593().IsDefined(typeof(ExtensionAttribute), false) && Method02110(value423.Method05593())
				group value423.Method05593() by Method02112(value423.Method05593())).ToDictionary((Func<IGrouping<Type, MethodInfo>, Type>)((IGrouping<Type, MethodInfo> iGrouping1) => iGrouping1.Key), (Func<IGrouping<Type, MethodInfo>, IEnumerable<MethodInfo>>)((IGrouping<Type, MethodInfo> iGrouping1) => iGrouping1));
		}
		IEnumerable<MethodInfo> value = null;
		Class263.dictionary86.TryGetValue(type44, out value);
		return value;
	}

	private static void Method02093(IntPtr intPtr348, Type type46, int number1496, int number1500, int number1497, int number1501, int number1502, int number1499, int number1498, out Delegate029 delegate029_15, out Delegate029 delegate029_16, bool flag796 = false)
	{
		Class334 class334_327 = Class314.Method01031().Method00589(intPtr348);
		BindingFlags bindingFlags = (BindingFlags)(0xE | ((!flag796) ? 16 : 32));
		FieldInfo[] fields = type46.GetFields(bindingFlags);
		EventInfo[] events = type46.GetEvents(bindingFlags | BindingFlags.Public | BindingFlags.NonPublic);
		for (int i = 0; i < fields.Length; i++)
		{
			Class096 class096_1 = new Class096();
			FieldInfo fieldInfo = fields[i];
			class096_1.text59 = fieldInfo.Name;
			if (flag796)
			{
				if (fieldInfo.IsStatic && (fieldInfo.Name.StartsWith("__Hotfix") || fieldInfo.Name.StartsWith("_c__Hotfix")) && typeof(Delegate).IsAssignableFrom(fieldInfo.FieldType))
				{
					continue;
				}
				if (events.Any(class096_1.Method02068))
				{
					class096_1.text59 = "&" + class096_1.text59;
				}
			}
			if (fieldInfo.IsStatic && (fieldInfo.IsInitOnly || fieldInfo.IsLiteral))
			{
				Class383.Method07558(intPtr348, class096_1.text59);
				class334_327.Method06501(intPtr348, fieldInfo.GetValue(null));
				Class383.Method07599(intPtr348, number1496);
				continue;
			}
			Class383.Method07558(intPtr348, class096_1.text59);
			class334_327.Method06506(intPtr348, Method02087(type46, fieldInfo));
			Class383.Method07599(intPtr348, (!fieldInfo.IsStatic) ? number1502 : number1500);
			Class383.Method07558(intPtr348, class096_1.text59);
			class334_327.Method06506(intPtr348, Method02088(type46, fieldInfo));
			Class383.Method07599(intPtr348, (!fieldInfo.IsStatic) ? number1499 : number1497);
		}
		EventInfo[] events2 = type46.GetEvents(bindingFlags);
		foreach (EventInfo eventInfo in events2)
		{
			Class383.Method07558(intPtr348, eventInfo.Name);
			class334_327.Method06506(intPtr348, class334_327.class204_5.Method04188(type46, eventInfo.Name));
			bool flag = ((eventInfo.GetAddMethod() == null) ? eventInfo.GetRemoveMethod().IsStatic : eventInfo.GetAddMethod().IsStatic);
			Class383.Method07599(intPtr348, (!flag) ? number1501 : number1496);
		}
		Dictionary<string, PropertyInfo> dictionary = new Dictionary<string, PropertyInfo>();
		List<PropertyInfo> list = new List<PropertyInfo>();
		PropertyInfo[] properties = type46.GetProperties(bindingFlags);
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.Name == "Item" && propertyInfo.GetIndexParameters().Length > 0)
			{
				list.Add(propertyInfo);
			}
			else
			{
				dictionary.Add(propertyInfo.Name, propertyInfo);
			}
		}
		PropertyInfo[] array = list.ToArray();
		delegate029_15 = ((array.Length <= 0) ? null : Method02089(type46, array));
		delegate029_16 = ((array.Length <= 0) ? null : Method02090(type46, array));
		MethodInfo[] methods = type46.GetMethods(bindingFlags);
		Dictionary<Struct012, List<MemberInfo>> dictionary2 = new Dictionary<Struct012, List<MemberInfo>>();
		foreach (MethodInfo methodInfo in methods)
		{
			string name = methodInfo.Name;
			Struct012 key = new Struct012
			{
				text58 = name,
				flag138 = methodInfo.IsStatic
			};
			List<MemberInfo> value;
			if (dictionary2.TryGetValue(key, out value))
			{
				value.Add(methodInfo);
				continue;
			}
			PropertyInfo value2 = null;
			if (name.StartsWith("add_") || name.StartsWith("remove_") || name == "get_Item" || name == "set_Item")
			{
				continue;
			}
			if (name.StartsWith("op_"))
			{
				if (Class263.dictionary85.ContainsKey(name))
				{
					if (value == null)
					{
						value = new List<MemberInfo>();
						dictionary2.Add(key, value);
					}
					value.Add(methodInfo);
				}
			}
			else if (name.StartsWith("get_") && methodInfo.IsSpecialName)
			{
				string text = methodInfo.Name.Substring(4);
				if (!dictionary.TryGetValue(text, out value2))
				{
					value2 = type46.GetProperty(text);
				}
				Class383.Method07558(intPtr348, value2.Name);
				class334_327.Method06506(intPtr348, class334_327.class204_5.Method04200(methodInfo.DeclaringType, value2.Name, new MethodBase[1] { methodInfo }).Method01047);
				Class383.Method07599(intPtr348, (!methodInfo.IsStatic) ? number1502 : number1500);
			}
			else if (name.StartsWith("set_") && methodInfo.IsSpecialName)
			{
				string text2 = methodInfo.Name.Substring(4);
				if (!dictionary.TryGetValue(text2, out value2))
				{
					value2 = type46.GetProperty(text2);
				}
				Class383.Method07558(intPtr348, value2.Name);
				class334_327.Method06506(intPtr348, class334_327.class204_5.Method04200(methodInfo.DeclaringType, value2.Name, new MethodBase[1] { methodInfo }).Method01047);
				Class383.Method07599(intPtr348, (!methodInfo.IsStatic) ? number1499 : number1497);
			}
			else if (!(name == ".ctor") || !methodInfo.IsConstructor)
			{
				if (value == null)
				{
					value = new List<MemberInfo>();
					dictionary2.Add(key, value);
				}
				value.Add(methodInfo);
			}
		}
		IEnumerable<MethodInfo> enumerable = Method02092(type46);
		if (enumerable != null)
		{
			foreach (MethodInfo item in enumerable)
			{
				Struct012 key2 = new Struct012
				{
					text58 = item.Name
				};
				List<MemberInfo> value3;
				if (dictionary2.TryGetValue(key2, out value3))
				{
					value3.Add(item);
					continue;
				}
				List<MemberInfo> list2 = new List<MemberInfo>();
				list2.Add(item);
				value3 = list2;
				dictionary2.Add(key2, value3);
			}
		}
		foreach (KeyValuePair<Struct012, List<MemberInfo>> item2 in dictionary2)
		{
			if (item2.Key.text58.StartsWith("op_"))
			{
				Class383.Method07558(intPtr348, Class263.dictionary85[item2.Key.text58]);
				class334_327.Method06506(intPtr348, class334_327.class204_5.Method04200(type46, item2.Key.text58, item2.Value.ToArray()).Method01047);
				Class383.Method07599(intPtr348, number1498);
			}
			else
			{
				Class383.Method07558(intPtr348, item2.Key.text58);
				class334_327.Method06506(intPtr348, class334_327.class204_5.Method04200(type46, item2.Key.text58, item2.Value.ToArray()).Method01047);
				Class383.Method07599(intPtr348, (!item2.Key.flag138) ? number1501 : number1496);
			}
		}
	}

	public static void Method02094(IntPtr intPtr349, Type type47, string text682, int number1503)
	{
		Class334 class334_328 = Class314.Method01031().Method00589(intPtr349);
		Class383.Method07558(intPtr349, text682);
		Class383.Method07534(intPtr349, Class298.Method05676());
		class334_328.Method03480(intPtr349, type47);
		Class383.Method07534(intPtr349, -2);
		for (int i = 1; i <= number1503; i++)
		{
			Class383.Method07570(intPtr349, -i, i);
			if (Class383.Method07579(intPtr349, -1))
			{
				Class383.Method07634(intPtr349, 1);
				Class383.Method07552(intPtr349);
				Class383.Method07587(intPtr349, -1);
				Class383.Method07557(intPtr349, -i - 2, i);
			}
		}
		for (int j = 0; j < number1503; j++)
		{
			Class383.Method07505(intPtr349, -number1503 - 1);
		}
	}

	public static void Method02095(IntPtr intPtr350, Type type48)
	{
		int number3365 = Class383.Method07605(intPtr350);
		Class383.Method07619(intPtr350, type48.FullName);
		if (Class383.Method07579(intPtr350, -1))
		{
			Class383.Method07625(intPtr350, number3365);
			throw new Exception("can not find the metatable for " + type48);
		}
		int number3366 = Class383.Method07605(intPtr350);
		Method02107(intPtr350, type48);
		if (Class383.Method07579(intPtr350, -1))
		{
			Class383.Method07625(intPtr350, number3365);
			throw new Exception("can not find the class for " + type48);
		}
		int number3367 = Class383.Method07605(intPtr350);
		Method02094(intPtr350, type48, "LuaIndexs", 2);
		int num = Class383.Method07605(intPtr350);
		int number3368 = num - 1;
		Method02094(intPtr350, type48, "LuaNewIndexs", 1);
		int number3369 = Class383.Method07605(intPtr350);
		Method02094(intPtr350, type48, "LuaClassIndexs", 1);
		int number3370 = Class383.Method07605(intPtr350);
		Method02094(intPtr350, type48, "LuaClassNewIndexs", 1);
		int number3371 = Class383.Method07605(intPtr350);
		Delegate029 delegate029_31;
		Delegate029 delegate029_32;
		Method02093(intPtr350, type48, number3367, number3370, number3371, number3368, num, number3369, number3366, out delegate029_31, out delegate029_32, true);
		Class383.Method07625(intPtr350, number3365);
		Type[] nestedTypes = type48.GetNestedTypes(BindingFlags.NonPublic);
		foreach (Type type in nestedTypes)
		{
			if ((type.Method06000() || !typeof(Delegate).IsAssignableFrom(type)) && !type.Method06006())
			{
				Class314.Method01031().Method00589(intPtr350).Method06516(intPtr350, type);
				Method02095(intPtr350, type);
			}
		}
	}

	[Attribute002(typeof(Delegate029))]
	internal static int Method02096(IntPtr intPtr351)
	{
		try
		{
			Class097 class097_1 = new Class097();
			Class334 class334_329 = Class314.Method01031().Method00589(intPtr351);
			Type type146;
			class334_329.Method00607(intPtr351, Class383.Method07507(1), out type146);
			Enum042 enum042_2 = (Enum042)Class383.Method07515(intPtr351, Class383.Method07507(2));
			class097_1.text60 = Class383.Method07607(intPtr351, Class383.Method07507(3));
			bool flag = Class383.Method07539(intPtr351, Class383.Method07507(4));
			Delegate029 delegate029_33 = null;
			switch (enum042_2)
			{
			case Enum042.Method:
			{
				MemberInfo[] member = type146.GetMember(class097_1.text60);
				if (member == null || member.Length == 0)
				{
					return Class383.Method07549(intPtr351, "can not find " + class097_1.text60 + " for " + type146);
				}
				IEnumerable<MemberInfo> enumerable = member;
				if (!flag)
				{
					IEnumerable<MethodInfo> enumerable2 = Method02092(type146);
					if (enumerable2 != null)
					{
						enumerable = enumerable.Concat(enumerable2.Where(class097_1.Method02072).Cast<MemberInfo>());
					}
				}
				delegate029_33 = class334_329.class204_5.Method04200(type146, class097_1.text60, enumerable.ToArray()).Method01047;
				if (flag)
				{
					Method02107(intPtr351, type146);
				}
				else
				{
					Method02094(intPtr351, type146, "LuaIndexs", 1);
				}
				if (Class383.Method07579(intPtr351, -1))
				{
					return Class383.Method07549(intPtr351, "can not find the meta info for " + type146);
				}
				break;
			}
			case Enum042.FieldGet:
			case Enum042.FieldSet:
			{
				FieldInfo field = type146.GetField(class097_1.text60);
				if (field == null)
				{
					return Class383.Method07549(intPtr351, "can not find " + class097_1.text60 + " for " + type146);
				}
				if (flag)
				{
					if (enum042_2 == Enum042.FieldGet)
					{
						Method02094(intPtr351, type146, "LuaClassIndexs", 1);
					}
					else
					{
						Method02094(intPtr351, type146, "LuaClassNewIndexs", 1);
					}
				}
				else if (enum042_2 == Enum042.FieldGet)
				{
					Method02094(intPtr351, type146, "LuaIndexs", 2);
					Class383.Method07505(intPtr351, -2);
				}
				else
				{
					Method02094(intPtr351, type146, "LuaNewIndexs", 1);
				}
				delegate029_33 = ((enum042_2 != Enum042.FieldGet) ? Method02088(type146, field) : Method02087(type146, field));
				break;
			}
			case Enum042.PropertyGet:
			case Enum042.PropertySet:
			{
				PropertyInfo property = type146.GetProperty(class097_1.text60);
				if (property == null)
				{
					return Class383.Method07549(intPtr351, "can not find " + class097_1.text60 + " for " + type146);
				}
				if (flag)
				{
					if (enum042_2 == Enum042.PropertyGet)
					{
						Method02094(intPtr351, type146, "LuaClassIndexs", 1);
					}
					else
					{
						Method02094(intPtr351, type146, "LuaClassNewIndexs", 1);
					}
				}
				else if (enum042_2 == Enum042.PropertyGet)
				{
					Method02094(intPtr351, type146, "LuaIndexs", 2);
					Class383.Method07505(intPtr351, -2);
				}
				else
				{
					Method02094(intPtr351, type146, "LuaNewIndexs", 1);
				}
				if (Class383.Method07579(intPtr351, -1))
				{
					return Class383.Method07549(intPtr351, "can not find the meta info for " + type146);
				}
				delegate029_33 = class334_329.class204_5.Method04200(property.DeclaringType, property.Name, new MethodBase[1] { (enum042_2 != Enum042.PropertyGet) ? property.GetSetMethod() : property.GetGetMethod() }).Method01047;
				break;
			}
			case Enum042.Event:
			{
				EventInfo eventInfo = type146.GetEvent(class097_1.text60);
				if (eventInfo == null)
				{
					return Class383.Method07549(intPtr351, "can not find " + class097_1.text60 + " for " + type146);
				}
				if (flag)
				{
					Method02107(intPtr351, type146);
				}
				else
				{
					Method02094(intPtr351, type146, "LuaIndexs", 1);
				}
				if (Class383.Method07579(intPtr351, -1))
				{
					return Class383.Method07549(intPtr351, "can not find the meta info for " + type146);
				}
				delegate029_33 = class334_329.class204_5.Method04188(type146, eventInfo.Name);
				break;
			}
			default:
				return Class383.Method07549(intPtr351, "unsupport member type" + enum042_2);
			}
			Class383.Method07558(intPtr351, class097_1.text60);
			class334_329.Method06506(intPtr351, delegate029_33);
			Class383.Method07599(intPtr351, -3);
			Class383.Method07634(intPtr351, 1);
			return delegate029_33(intPtr351);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr351, "c# exception in LazyReflectionCall:" + ex);
		}
	}

	public static void Method02097(IntPtr intPtr352, Type type49)
	{
		Class098 class098_1 = new Class098();
		class098_1.type17 = type49;
		int num = Class383.Method07605(intPtr352);
		Class334 class334_330 = Class314.Method01031().Method00589(intPtr352);
		Class383.Method07619(intPtr352, class098_1.type17.FullName);
		if (Class383.Method07579(intPtr352, -1))
		{
			Class383.Method07634(intPtr352, 1);
			Class383.Method07584(intPtr352, class098_1.type17.FullName);
		}
		Class383.Method07530(intPtr352, Class383.Method07511());
		Class383.Method07512(intPtr352, 1.0);
		Class383.Method07599(intPtr352, -3);
		int num2 = Class383.Method07605(intPtr352);
		Class383.Method07552(intPtr352);
		int number3372 = Class383.Method07605(intPtr352);
		Class383.Method07552(intPtr352);
		int num3 = Class383.Method07605(intPtr352);
		Class383.Method07552(intPtr352);
		int num4 = Class383.Method07605(intPtr352);
		Class383.Method07552(intPtr352);
		int num5 = Class383.Method07605(intPtr352);
		Class383.Method07552(intPtr352);
		int num6 = Class383.Method07605(intPtr352);
		Class383.Method07552(intPtr352);
		int num7 = Class383.Method07605(intPtr352);
		Class383.Method07552(intPtr352);
		int num8 = Class383.Method07605(intPtr352);
		Delegate029 delegate029_34;
		Delegate029 delegate029_35;
		Method02093(intPtr352, class098_1.type17, num6, num7, num8, num3, num4, num5, num2, out delegate029_34, out delegate029_35);
		Class383.Method07558(intPtr352, "__gc");
		Class383.Method07566(intPtr352, class334_330.class172_1.delegate029_1);
		Class383.Method07599(intPtr352, num2);
		Class383.Method07558(intPtr352, "__tostring");
		Class383.Method07566(intPtr352, class334_330.class172_1.delegate029_2);
		Class383.Method07599(intPtr352, num2);
		Class383.Method07558(intPtr352, "__index");
		Class383.Method07587(intPtr352, num3);
		Class383.Method07587(intPtr352, num4);
		class334_330.Method06506(intPtr352, delegate029_34);
		class334_330.Method06501(intPtr352, class098_1.type17.Method06004());
		Class383.Method07558(intPtr352, "LuaIndexs");
		Class383.Method07534(intPtr352, Class298.Method05676());
		Class383.Method07531(intPtr352);
		Class383.Method07589(intPtr352);
		Class383.Method07558(intPtr352, "LuaIndexs");
		Class383.Method07534(intPtr352, Class298.Method05676());
		class334_330.Method03480(intPtr352, class098_1.type17);
		Class383.Method07587(intPtr352, -3);
		Class383.Method07599(intPtr352, -3);
		Class383.Method07634(intPtr352, 1);
		Class383.Method07599(intPtr352, num2);
		Class383.Method07558(intPtr352, "__newindex");
		Class383.Method07587(intPtr352, num5);
		class334_330.Method06506(intPtr352, delegate029_35);
		class334_330.Method03480(intPtr352, class098_1.type17.Method06004());
		Class383.Method07558(intPtr352, "LuaNewIndexs");
		Class383.Method07534(intPtr352, Class298.Method05676());
		Class383.Method07531(intPtr352);
		Class383.Method07591(intPtr352);
		Class383.Method07558(intPtr352, "LuaNewIndexs");
		Class383.Method07534(intPtr352, Class298.Method05676());
		class334_330.Method03480(intPtr352, class098_1.type17);
		Class383.Method07587(intPtr352, -3);
		Class383.Method07599(intPtr352, -3);
		Class383.Method07634(intPtr352, 1);
		Class383.Method07599(intPtr352, num2);
		Class383.Method07558(intPtr352, "UnderlyingSystemType");
		class334_330.Method06501(intPtr352, class098_1.type17);
		Class383.Method07599(intPtr352, num6);
		if (class098_1.type17 != null && class098_1.type17.Method05998())
		{
			Class383.Method07558(intPtr352, "__CastFrom");
			class334_330.Method06506(intPtr352, Method02091(class098_1.type17));
			Class383.Method07599(intPtr352, num6);
		}
		Method02108(intPtr352, class098_1.type17, num6);
		Class383.Method07558(intPtr352, "__index");
		Class383.Method07587(intPtr352, num7);
		Class383.Method07587(intPtr352, num6);
		class334_330.Method03480(intPtr352, class098_1.type17.Method06004());
		Class383.Method07558(intPtr352, "LuaClassIndexs");
		Class383.Method07534(intPtr352, Class298.Method05676());
		Class383.Method07535(intPtr352);
		Class383.Method07558(intPtr352, "LuaClassIndexs");
		Class383.Method07534(intPtr352, Class298.Method05676());
		class334_330.Method03480(intPtr352, class098_1.type17);
		Class383.Method07587(intPtr352, -3);
		Class383.Method07599(intPtr352, -3);
		Class383.Method07634(intPtr352, 1);
		Class383.Method07599(intPtr352, number3372);
		Class383.Method07558(intPtr352, "__newindex");
		Class383.Method07587(intPtr352, num8);
		class334_330.Method03480(intPtr352, class098_1.type17.Method06004());
		Class383.Method07558(intPtr352, "LuaClassNewIndexs");
		Class383.Method07534(intPtr352, Class298.Method05676());
		Class383.Method07506(intPtr352);
		Class383.Method07558(intPtr352, "LuaClassNewIndexs");
		Class383.Method07534(intPtr352, Class298.Method05676());
		class334_330.Method03480(intPtr352, class098_1.type17);
		Class383.Method07587(intPtr352, -3);
		Class383.Method07599(intPtr352, -3);
		Class383.Method07634(intPtr352, 1);
		Class383.Method07599(intPtr352, number3372);
		Delegate029 delegate029_36 = ((!typeof(Delegate).IsAssignableFrom(class098_1.type17)) ? class334_330.class204_5.Method04193(class098_1.type17) : class334_330.class172_1.delegate029_7);
		if (delegate029_36 == null)
		{
			delegate029_36 = class098_1.Method02083;
		}
		Class383.Method07558(intPtr352, "__call");
		class334_330.Method06506(intPtr352, delegate029_36);
		Class383.Method07599(intPtr352, number3372);
		Class383.Method07587(intPtr352, number3372);
		Class383.Method07518(intPtr352, num6);
		Class383.Method07634(intPtr352, 8);
	}

	public static void Method02098(Type type50, IntPtr intPtr353, Class334 class334_11, int number1505, int number1504, int number1508, int number1506, int number1507 = -1)
	{
		if (type50 == null)
		{
			if (number1507 == -1)
			{
				throw new Exception("Fatal: must provide a type of type_id");
			}
			Class383.Method07590(intPtr353, Class298.Method05676(), number1507);
		}
		else
		{
			Class383.Method07619(intPtr353, type50.FullName);
			if (Class383.Method07579(intPtr353, -1))
			{
				Class383.Method07634(intPtr353, 1);
				Class383.Method07584(intPtr353, type50.FullName);
			}
		}
		Class383.Method07530(intPtr353, Class383.Method07511());
		Class383.Method07512(intPtr353, 1.0);
		Class383.Method07599(intPtr353, -3);
		if ((type50 == null || !class334_11.Method06530(type50)) && type50 != typeof(decimal))
		{
			Class383.Method07558(intPtr353, "__gc");
			Class383.Method07566(intPtr353, class334_11.class172_1.delegate029_1);
			Class383.Method07599(intPtr353, -3);
		}
		Class383.Method07558(intPtr353, "__tostring");
		Class383.Method07566(intPtr353, class334_11.class172_1.delegate029_2);
		Class383.Method07599(intPtr353, -3);
		if (number1504 == 0)
		{
			Class383.Method07531(intPtr353);
		}
		else
		{
			Class383.Method07576(intPtr353, 0, number1504);
		}
		if (number1508 == 0)
		{
			Class383.Method07531(intPtr353);
		}
		else
		{
			Class383.Method07576(intPtr353, 0, number1508);
		}
		if (number1506 == 0)
		{
			Class383.Method07531(intPtr353);
		}
		else
		{
			Class383.Method07576(intPtr353, 0, number1506);
		}
	}

	private static int Method02099(int number1510, int number1509)
	{
		return (number1509 <= 0) ? (number1510 + number1509 + 1) : number1509;
	}

	public static void Method02100(Type type52, IntPtr intPtr354, Class334 class334_12, Delegate029 delegate029_17, Delegate029 delegate029_20, Type type51, Delegate029 delegate029_18, Delegate029 delegate029_19)
	{
		int number3373 = Class383.Method07605(intPtr354);
		int number3374 = Method02099(number3373, -4);
		int jJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ2 = Method02099(number3373, -3);
		int jJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ3 = Method02099(number3373, -2);
		int jJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ4 = Method02099(number3373, -1);
		Class383.Method07558(intPtr354, "__index");
		Class383.Method07587(intPtr354, jJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ2);
		Class383.Method07587(intPtr354, jJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ3);
		if (delegate029_17 == null)
		{
			Class383.Method07531(intPtr354);
		}
		else
		{
			Class383.Method07566(intPtr354, delegate029_17);
		}
		class334_12.Method03480(intPtr354, (type52 != null) ? type52.Method06004() : type51);
		Class383.Method07558(intPtr354, "LuaIndexs");
		Class383.Method07534(intPtr354, Class298.Method05676());
		if (delegate029_18 == null)
		{
			Class383.Method07531(intPtr354);
		}
		else
		{
			Class383.Method07566(intPtr354, delegate029_18);
		}
		Class383.Method07589(intPtr354);
		if (type52 != null)
		{
			Class383.Method07558(intPtr354, "LuaIndexs");
			Class383.Method07534(intPtr354, Class298.Method05676());
			class334_12.Method03480(intPtr354, type52);
			Class383.Method07587(intPtr354, -3);
			Class383.Method07599(intPtr354, -3);
			Class383.Method07634(intPtr354, 1);
		}
		Class383.Method07599(intPtr354, number3374);
		Class383.Method07558(intPtr354, "__newindex");
		Class383.Method07587(intPtr354, jJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ4);
		if (delegate029_20 == null)
		{
			Class383.Method07531(intPtr354);
		}
		else
		{
			Class383.Method07566(intPtr354, delegate029_20);
		}
		class334_12.Method03480(intPtr354, (type52 != null) ? type52.Method06004() : type51);
		Class383.Method07558(intPtr354, "LuaNewIndexs");
		Class383.Method07534(intPtr354, Class298.Method05676());
		if (delegate029_19 == null)
		{
			Class383.Method07531(intPtr354);
		}
		else
		{
			Class383.Method07566(intPtr354, delegate029_19);
		}
		Class383.Method07591(intPtr354);
		if (type52 != null)
		{
			Class383.Method07558(intPtr354, "LuaNewIndexs");
			Class383.Method07534(intPtr354, Class298.Method05676());
			class334_12.Method03480(intPtr354, type52);
			Class383.Method07587(intPtr354, -3);
			Class383.Method07599(intPtr354, -3);
			Class383.Method07634(intPtr354, 1);
		}
		Class383.Method07599(intPtr354, number3374);
		Class383.Method07634(intPtr354, 4);
	}

	public static void Method02101(IntPtr intPtr355, int number1511, string text683, Delegate029 delegate029_21)
	{
		number1511 = Method02099(Class383.Method07605(intPtr355), number1511);
		Class383.Method07558(intPtr355, text683);
		Class383.Method07566(intPtr355, delegate029_21);
		Class383.Method07599(intPtr355, number1511);
	}

	public static void Method02102(IntPtr intPtr356, int number1512, string text684, Type type53, Enum042 enum042_1, bool flag797)
	{
		number1512 = Method02099(Class383.Method07605(intPtr356), number1512);
		Class383.Method07558(intPtr356, text684);
		Class334 class334_331 = Class314.Method01031().Method00589(intPtr356);
		class334_331.Method06501(intPtr356, type53);
		Class383.Method07616(intPtr356, (int)enum042_1);
		Class383.Method07555(intPtr356, text684);
		Class383.Method07606(intPtr356, flag797);
		Class383.Method07566(intPtr356, Class263.delegate029_9, 4);
		Class383.Method07599(intPtr356, number1512);
	}

	public static void Method02103(IntPtr intPtr357, Class334 class334_13, int number1513, string text685, object value192)
	{
		number1513 = Method02099(Class383.Method07605(intPtr357), number1513);
		Class383.Method07558(intPtr357, text685);
		class334_13.Method06501(intPtr357, value192);
		Class383.Method07599(intPtr357, number1513);
	}

	public static void Method02104(Type type54, IntPtr intPtr358, Delegate029 delegate029_22, int number1515, int number1514, int number1516)
	{
		Class334 class334_332 = Class314.Method01031().Method00589(intPtr358);
		Class383.Method07576(intPtr358, 0, number1515);
		Class383.Method07558(intPtr358, "UnderlyingSystemType");
		class334_332.Method06501(intPtr358, type54);
		Class383.Method07599(intPtr358, -3);
		int num = Class383.Method07605(intPtr358);
		Method02108(intPtr358, type54, num);
		Class383.Method07576(intPtr358, 0, 3);
		int number3375 = Class383.Method07605(intPtr358);
		if (delegate029_22 != null)
		{
			Class383.Method07558(intPtr358, "__call");
			Class383.Method07566(intPtr358, delegate029_22);
			Class383.Method07599(intPtr358, -3);
		}
		if (number1514 == 0)
		{
			Class383.Method07531(intPtr358);
		}
		else
		{
			Class383.Method07576(intPtr358, 0, number1514);
		}
		if (number1516 == 0)
		{
			Class383.Method07531(intPtr358);
		}
		else
		{
			Class383.Method07576(intPtr358, 0, number1516);
		}
		Class383.Method07587(intPtr358, number3375);
		Class383.Method07518(intPtr358, num);
	}

	public static void Method02105(Type type55, IntPtr intPtr359, Class334 class334_14)
	{
		int number3376 = Class383.Method07605(intPtr359);
		int number3377 = Method02099(number3376, -4);
		int jJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ2 = Method02099(number3376, -2);
		int jJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ3 = Method02099(number3376, -1);
		int jJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ4 = Method02099(number3376, -3);
		Class383.Method07558(intPtr359, "__index");
		Class383.Method07587(intPtr359, jJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ2);
		Class383.Method07587(intPtr359, number3377);
		class334_14.Method03480(intPtr359, type55.Method06004());
		Class383.Method07558(intPtr359, "LuaClassIndexs");
		Class383.Method07534(intPtr359, Class298.Method05676());
		Class383.Method07535(intPtr359);
		Class383.Method07558(intPtr359, "LuaClassIndexs");
		Class383.Method07534(intPtr359, Class298.Method05676());
		class334_14.Method03480(intPtr359, type55);
		Class383.Method07587(intPtr359, -3);
		Class383.Method07599(intPtr359, -3);
		Class383.Method07634(intPtr359, 1);
		Class383.Method07599(intPtr359, jJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ4);
		Class383.Method07558(intPtr359, "__newindex");
		Class383.Method07587(intPtr359, jJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ3);
		class334_14.Method03480(intPtr359, type55.Method06004());
		Class383.Method07558(intPtr359, "LuaClassNewIndexs");
		Class383.Method07534(intPtr359, Class298.Method05676());
		Class383.Method07506(intPtr359);
		Class383.Method07558(intPtr359, "LuaClassNewIndexs");
		Class383.Method07534(intPtr359, Class298.Method05676());
		class334_14.Method03480(intPtr359, type55);
		Class383.Method07587(intPtr359, -3);
		Class383.Method07599(intPtr359, -3);
		Class383.Method07634(intPtr359, 1);
		Class383.Method07599(intPtr359, jJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ4);
		Class383.Method07634(intPtr359, 4);
	}

	private static List<string> Method02106(Type type56)
	{
		List<string> list = new List<string>();
		if (type56.Namespace != null)
		{
			list.AddRange(type56.Namespace.Split('.'));
		}
		string text = type56.ToString().Substring((type56.Namespace != null) ? (type56.Namespace.Length + 1) : 0);
		if (type56.IsNested)
		{
			list.AddRange(text.Split('+'));
		}
		else
		{
			list.Add(text);
		}
		return list;
	}

	public static void Method02107(IntPtr intPtr360, Type type57)
	{
		int number3378 = Class383.Method07605(intPtr360);
		if (Class383.Method07580(intPtr360, "CS") != 0)
		{
			throw new Exception("call xlua_getglobal fail!");
		}
		List<string> list = Method02106(type57);
		for (int i = 0; i < list.Count; i++)
		{
			Class383.Method07558(intPtr360, list[i]);
			if (Class383.Method07611(intPtr360, -2) != 0)
			{
				Class383.Method07625(intPtr360, number3378);
				Class383.Method07531(intPtr360);
				break;
			}
			if (!Class383.Method07596(intPtr360, -1) && i < list.Count - 1)
			{
				Class383.Method07625(intPtr360, number3378);
				Class383.Method07531(intPtr360);
				break;
			}
			Class383.Method07505(intPtr360, -2);
		}
	}

	public static void Method02108(IntPtr intPtr361, Type type58, int number1517)
	{
		int num = Class383.Method07605(intPtr361);
		number1517 = Method02099(num, number1517);
		if (Class383.Method07580(intPtr361, "CS") != 0)
		{
			throw new Exception("call xlua_getglobal fail!");
		}
		List<string> list = Method02106(type58);
		for (int i = 0; i < list.Count - 1; i++)
		{
			Class383.Method07558(intPtr361, list[i]);
			if (Class383.Method07611(intPtr361, -2) != 0)
			{
				Class383.Method07625(intPtr361, num);
				throw new Exception(string.Concat("SetCSTable for [", type58, "] error: ", Class383.Method07607(intPtr361, -1)));
			}
			if (Class383.Method07579(intPtr361, -1))
			{
				Class383.Method07634(intPtr361, 1);
				Class383.Method07576(intPtr361, 0, 0);
				Class383.Method07558(intPtr361, list[i]);
				Class383.Method07587(intPtr361, -2);
				Class383.Method07599(intPtr361, -4);
			}
			else if (!Class383.Method07596(intPtr361, -1))
			{
				Class383.Method07625(intPtr361, num);
				throw new Exception(string.Concat("SetCSTable for [", type58, "] error: ancestors is not a table!"));
			}
			Class383.Method07505(intPtr361, -2);
		}
		Class383.Method07558(intPtr361, list[list.Count - 1]);
		Class383.Method07587(intPtr361, number1517);
		Class383.Method07599(intPtr361, -3);
		Class383.Method07634(intPtr361, 1);
	}

	public static bool Method02109(MethodInfo methodInfo13, MethodInfo methodInfo12)
	{
		if (methodInfo13 == null || methodInfo12 == null)
		{
			return false;
		}
		if (methodInfo13.ReturnType != methodInfo12.ReturnType)
		{
			return false;
		}
		ParameterInfo[] parameters = methodInfo13.GetParameters();
		ParameterInfo[] parameters2 = methodInfo12.GetParameters();
		if (parameters.Length != parameters2.Length)
		{
			return false;
		}
		for (int i = 0; i < parameters.Length; i++)
		{
			if (parameters[i].ParameterType != parameters2[i].ParameterType || parameters[i].IsOut != parameters2[i].IsOut)
			{
				return false;
			}
		}
		return true;
	}

	public static bool Method02110(MethodInfo methodInfo14)
	{
		if (!methodInfo14.ContainsGenericParameters)
		{
			return true;
		}
		ParameterInfo[] parameters = methodInfo14.GetParameters();
		Type returnType = methodInfo14.ReturnType;
		bool flag = false;
		bool flag2 = !returnType.IsGenericParameter;
		for (int i = 0; i < parameters.Length; i++)
		{
			Type parameterType = parameters[i].ParameterType;
			if (!parameterType.IsGenericParameter)
			{
				continue;
			}
			Type[] genericParameterConstraints = parameterType.GetGenericParameterConstraints();
			if (genericParameterConstraints.Length == 0)
			{
				return false;
			}
			Type[] array = genericParameterConstraints;
			foreach (Type type in array)
			{
				if (!type.Method06003() || type == typeof(ValueType))
				{
					return false;
				}
			}
			flag = true;
			if (!flag2 && parameterType == returnType)
			{
				flag2 = true;
			}
		}
		return flag && flag2;
	}

	public static MethodInfo Method02111(MethodInfo methodInfo15)
	{
		try
		{
			Type[] genericArguments = methodInfo15.GetGenericArguments();
			Type[] array = new Type[genericArguments.Length];
			for (int i = 0; i < genericArguments.Length; i++)
			{
				Type type = genericArguments[i];
				Type[] genericParameterConstraints = type.GetGenericParameterConstraints();
				array[i] = genericParameterConstraints[0];
			}
			return methodInfo15.MakeGenericMethod(array);
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static Type Method02112(MethodInfo methodInfo16)
	{
		Type parameterType = methodInfo16.GetParameters()[0].ParameterType;
		if (!parameterType.IsGenericParameter)
		{
			return parameterType;
		}
		Type[] genericParameterConstraints = parameterType.GetGenericParameterConstraints();
		if (genericParameterConstraints.Length == 0)
		{
			throw new InvalidOperationException();
		}
		Type type = genericParameterConstraints[0];
		if (!type.Method06003())
		{
			throw new InvalidOperationException();
		}
		return type;
	}

	public static bool Method02113(Delegate029 delegate029_23)
	{
		return delegate029_23.Method.IsStatic && Attribute.IsDefined(delegate029_23.Method, typeof(Attribute002));
	}

	public static bool Method02114(Type type59)
	{
		if (type59.IsNested)
		{
			if (!type59.Method06007())
			{
				return false;
			}
			return Method02114(type59.DeclaringType);
		}
		if (type59.Method06005())
		{
			Type[] genericArguments = type59.GetGenericArguments();
			for (int i = 0; i < genericArguments.Length; i++)
			{
				if (!Method02114(genericArguments[i]))
				{
					return false;
				}
			}
		}
		return type59.Method02114();
	}

	[CompilerGenerated]
	private static bool Method02115(PropertyInfo propertyInfo2)
	{
		return !propertyInfo2.GetIndexParameters()[0].ParameterType.IsAssignableFrom(typeof(string));
	}

	[CompilerGenerated]
	private static bool Method02116(PropertyInfo propertyInfo3)
	{
		return !propertyInfo3.GetIndexParameters()[0].ParameterType.IsAssignableFrom(typeof(string));
	}

	[CompilerGenerated]
	private static bool Method02117(Type type60)
	{
		return type60.IsDefined(typeof(ExtensionAttribute), false);
	}

	[CompilerGenerated]
	private static bool Method02118(Type type61)
	{
		return type61.IsDefined(typeof(ExtensionAttribute), false);
	}

	[CompilerGenerated]
	private static IEnumerable<MethodInfo> Method02119(Type type62)
	{
		return type62.GetMethods(BindingFlags.Static | BindingFlags.Public);
	}

	[CompilerGenerated]
	private static global::Class290<Type, MethodInfo> Method02120(Type type63, MethodInfo methodInfo17)
	{
		return new global::Class290<Type, MethodInfo>(type63, methodInfo17);
	}

	[CompilerGenerated]
	private static bool Method02121(global::Class290<Type, MethodInfo> class290_1)
	{
		return class290_1.Method05593().IsDefined(typeof(ExtensionAttribute), false) && Method02110(class290_1.Method05593());
	}

	[CompilerGenerated]
	private static Type Method02122(global::Class290<Type, MethodInfo> class290_2)
	{
		return Method02112(class290_2.Method05593());
	}

	[CompilerGenerated]
	private static MethodInfo Method02123(global::Class290<Type, MethodInfo> class290_3)
	{
		return class290_3.Method05593();
	}

	[CompilerGenerated]
	private static Type Method02124(IGrouping<Type, MethodInfo> iGrouping2)
	{
		return iGrouping2.Key;
	}

	[CompilerGenerated]
	private static IEnumerable<MethodInfo> Method02125(IGrouping<Type, MethodInfo> iGrouping3)
	{
		return iGrouping3;
	}
}
