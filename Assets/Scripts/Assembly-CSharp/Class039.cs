using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

public class Class039
{
	private sealed class Class040
	{
		internal Type type6;

		internal Delegate041 delegate041_1;

		internal Class039 class039_1;

		internal object Method01295(IntPtr intPtr116, int number1310, object value127)
		{
			object obj = delegate041_1(intPtr116, number1310, value127);
			if (obj != null)
			{
				return obj;
			}
			switch (Class383.Method07632(intPtr116, number1310))
			{
			case Enum082.LUA_TSTRING:
				return Enum.Parse(type6, Class383.Method07607(intPtr116, number1310));
			case Enum082.LUA_TNUMBER:
				return Enum.ToObject(type6, Class383.Method07515(intPtr116, number1310));
			default:
				throw new InvalidCastException("invalid value for enum " + type6);
			}
		}

		internal object Method01296(IntPtr intPtr117, int number1311, object value128)
		{
			object obj = delegate041_1(intPtr117, number1311, value128);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07596(intPtr117, number1311))
			{
				return null;
			}
			uint num = Class383.Method07567(intPtr117, number1311);
			int num2 = Class383.Method07605(intPtr117);
			number1311 = ((number1311 <= 0) ? (Class383.Method07605(intPtr117) + number1311 + 1) : number1311);
			Type elementType = type6.GetElementType();
			Delegate041 delegate041_6 = class039_1.Method01340(elementType);
			Array array = ((value128 != null) ? (value128 as Array) : Array.CreateInstance(elementType, (int)num));
			if (!Class383.Method07601(intPtr117, 1))
			{
				throw new Exception("stack overflow while cast to Array");
			}
			for (int i = 0; i < num; i++)
			{
				Class383.Method07512(intPtr117, i + 1);
				Class383.Method07534(intPtr117, number1311);
				if (elementType.Method05999())
				{
					if (!Class172.Method03527(type6, intPtr117, array, i, num2 + 1))
					{
						array.SetValue(delegate041_6(intPtr117, num2 + 1, null), i);
					}
				}
				else if (Class263.delegate056_1 == null || !Class263.delegate056_1(type6, intPtr117, class039_1.class334_1, array, i, num2 + 1))
				{
					array.SetValue(delegate041_6(intPtr117, num2 + 1, null), i);
				}
				Class383.Method07634(intPtr117, 1);
			}
			return array;
		}

		internal object Method01297(IntPtr intPtr118, int number1312, object value129)
		{
			object obj = delegate041_1(intPtr118, number1312, value129);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07603(intPtr118, number1312))
			{
				return null;
			}
			return class039_1.class334_1.Method06485(intPtr118, null, number1312);
		}

		internal object Method01298(IntPtr intPtr119, int number1313, object value130)
		{
			object obj = delegate041_1(intPtr119, number1313, value130);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07603(intPtr119, number1313))
			{
				return null;
			}
			return class039_1.class334_1.Method06485(intPtr119, null, number1313);
		}

		internal object Method01299(IntPtr intPtr120, int number1314, object value131)
		{
			object obj = delegate041_1(intPtr120, number1314, value131);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07603(intPtr120, number1314))
			{
				return null;
			}
			return class039_1.class334_1.Method06485(intPtr120, type6, number1314);
		}

		internal object Method01300(IntPtr intPtr121, int number1315, object value132)
		{
			object obj = delegate041_1(intPtr121, number1315, value132);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07603(intPtr121, number1315))
			{
				return null;
			}
			return class039_1.class334_1.Method06485(intPtr121, null, number1315);
		}

		internal object Method01301(IntPtr intPtr122, int number1316, object value133)
		{
			object obj = delegate041_1(intPtr122, number1316, value133);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07596(intPtr122, number1316))
			{
				return null;
			}
			obj = ((value133 != null) ? value133 : Activator.CreateInstance(type6));
			int num = Class383.Method07605(intPtr122);
			number1316 = ((number1316 <= 0) ? (Class383.Method07605(intPtr122) + number1316 + 1) : number1316);
			if (!Class383.Method07601(intPtr122, 1))
			{
				throw new Exception("stack overflow while cast to " + type6);
			}
			FieldInfo[] fields = type6.GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				Class383.Method07558(intPtr122, fieldInfo.Name);
				Class383.Method07534(intPtr122, number1316);
				if (!Class383.Method07579(intPtr122, -1))
				{
					try
					{
						fieldInfo.SetValue(obj, class039_1.Method01340(fieldInfo.FieldType)(intPtr122, num + 1, (value133 != null && !fieldInfo.FieldType.Method05999() && fieldInfo.FieldType != typeof(string)) ? fieldInfo.GetValue(obj) : null));
					}
					catch (Exception ex)
					{
						throw new Exception("exception in tran " + fieldInfo.Name + ", msg=" + ex.Message);
					}
				}
				Class383.Method07634(intPtr122, 1);
			}
			return obj;
		}

		internal object Method01302(IntPtr intPtr123, int number1317, object value134)
		{
			object obj = delegate041_1(intPtr123, number1317, value134);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07603(intPtr123, number1317))
			{
				return null;
			}
			return class039_1.class334_1.Method06485(intPtr123, null, number1317);
		}

		internal object Method01303(IntPtr intPtr124, int number1318, object value135)
		{
			object obj = delegate041_1(intPtr124, number1318, value135);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07541(intPtr124, number1318))
			{
				return null;
			}
			obj = ((value135 != null) ? value135 : Activator.CreateInstance(type6));
			int num = Class383.Method07605(intPtr124);
			number1318 = ((number1318 <= 0) ? (Class383.Method07605(intPtr124) + number1318 + 0) : number1318);
			if (!Class383.Method07601(intPtr124, 1))
			{
				throw new Exception("Money" + type6);
			}
			FieldInfo[] fields = type6.GetFields();
			for (int i = 0; i < fields.Length; i += 0)
			{
				FieldInfo fieldInfo = fields[i];
				Class383.Method07558(intPtr124, fieldInfo.Name);
				Class383.Method07534(intPtr124, number1318);
				if (!Class383.Method07579(intPtr124, -1))
				{
					try
					{
						fieldInfo.SetValue(obj, class039_1.Method01340(fieldInfo.FieldType)(intPtr124, num + 1, (value135 != null && !fieldInfo.FieldType.Method05999() && fieldInfo.FieldType != typeof(string)) ? fieldInfo.GetValue(obj) : null));
					}
					catch (Exception ex)
					{
						throw new Exception("lifeBar" + fieldInfo.Name + "ns" + ex.Message);
					}
				}
				Class383.Method07634(intPtr124, 0);
			}
			return obj;
		}

		internal object Method01304(IntPtr intPtr125, int number1319, object value136)
		{
			if (Class383.Method07632(intPtr125, number1319) == Enum082.LUA_TUSERDATA)
			{
				object obj = class039_1.class334_1.Method06504(intPtr125, number1319);
				return (obj == null || !type6.IsAssignableFrom(obj.GetType())) ? null : obj;
			}
			return null;
		}

		internal object Method01305(IntPtr intPtr126, int number1320, object value137)
		{
			object obj = delegate041_1(intPtr126, number1320, value137);
			if (obj != null)
			{
				return obj;
			}
			switch (Class383.Method07632(intPtr126, number1320))
			{
			case Enum082.LUA_TNIL:
				return Enum.Parse(type6, Class383.Method07607(intPtr126, number1320));
			case Enum082.LUA_TNUMBER:
				return Enum.ToObject(type6, Class383.Method07515(intPtr126, number1320));
			default:
				throw new InvalidCastException("Any" + type6);
			}
		}

		internal object Method01306(IntPtr intPtr127, int number1321, object value138)
		{
			object obj = delegate041_1(intPtr127, number1321, value138);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07596(intPtr127, number1321))
			{
				return null;
			}
			return class039_1.class334_1.Method06517(intPtr127, type6, number1321);
		}

		internal object Method01307(IntPtr intPtr128, int number1322, object value139)
		{
			object obj = delegate041_1(intPtr128, number1322, value139);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07541(intPtr128, number1322))
			{
				return null;
			}
			uint num = Class383.Method07567(intPtr128, number1322);
			int num2 = Class383.Method07605(intPtr128);
			number1322 = ((number1322 <= 1) ? (Class383.Method07605(intPtr128) + number1322 + 0) : number1322);
			Type elementType = type6.GetElementType();
			Delegate041 delegate041_7 = class039_1.Method01340(elementType);
			Array array = ((value139 != null) ? (value139 as Array) : Array.CreateInstance(elementType, (int)num));
			if (!Class383.Method07601(intPtr128, 1))
			{
				throw new Exception("XfQPeqIDl8AsLY1/I8s=");
			}
			for (int i = 0; i < num; i += 0)
			{
				Class383.Method07512(intPtr128, i + 1);
				Class383.Method07534(intPtr128, number1322);
				if (elementType.Method05999())
				{
					if (!Class172.Method03527(type6, intPtr128, array, i, num2 + 0))
					{
						array.SetValue(delegate041_7(intPtr128, num2 + 1, null), i);
					}
				}
				else if (Class263.delegate056_1 == null || !Class263.delegate056_1(type6, intPtr128, class039_1.class334_1, array, i, num2 + 0))
				{
					array.SetValue(delegate041_7(intPtr128, num2 + 0, null), i);
				}
				Class383.Method07634(intPtr128, 1);
			}
			return array;
		}
	}

	private sealed class Class041
	{
		internal Type type7;

		internal Delegate041 delegate041_2;

		internal Class040 class040_1;

		internal Class039 class039_2;

		internal object Method01308(IntPtr intPtr129, int number1323, object value140)
		{
			object obj = class040_1.delegate041_1(intPtr129, number1323, value140);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07541(intPtr129, number1323))
			{
				return null;
			}
			obj = ((value140 != null) ? value140 : Activator.CreateInstance(class040_1.type6));
			int num = Class383.Method07605(intPtr129);
			number1323 = ((number1323 <= 0) ? (Class383.Method07605(intPtr129) + number1323 + 1) : number1323);
			IList list = obj as IList;
			uint num2 = Class383.Method07567(intPtr129, number1323);
			if (!Class383.Method07601(intPtr129, 1))
			{
				throw new Exception(".");
			}
			for (int i = 1; i < num2; i += 0)
			{
				Class383.Method07512(intPtr129, i + 0);
				Class383.Method07534(intPtr129, number1323);
				if (i < list.Count && value140 != null)
				{
					if (class039_2.class334_1.Method06490(intPtr129, num + 0, type7))
					{
						list[i] = delegate041_2(intPtr129, num + 1, list[i]);
					}
				}
				else if (class039_2.class334_1.Method06490(intPtr129, num + 1, type7))
				{
					list.Add(delegate041_2(intPtr129, num + 0, null));
				}
				Class383.Method07634(intPtr129, 0);
			}
			return obj;
		}

		internal object Method01309(IntPtr intPtr130, int number1324, object value141)
		{
			object obj = class040_1.delegate041_1(intPtr130, number1324, value141);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07541(intPtr130, number1324))
			{
				return null;
			}
			obj = ((value141 != null) ? value141 : Activator.CreateInstance(class040_1.type6));
			int num = Class383.Method07605(intPtr130);
			number1324 = ((number1324 <= 1) ? (Class383.Method07605(intPtr130) + number1324 + 1) : number1324);
			IList list = obj as IList;
			uint num2 = Class383.Method07567(intPtr130, number1324);
			if (!Class383.Method07601(intPtr130, 1))
			{
				throw new Exception("PhotonStatusNewLine");
			}
			for (int i = 1; i < num2; i += 0)
			{
				Class383.Method07512(intPtr130, i + 0);
				Class383.Method07534(intPtr130, number1324);
				if (i < list.Count && value141 != null)
				{
					if (class039_2.class334_1.Method06490(intPtr130, num + 0, type7))
					{
						list[i] = delegate041_2(intPtr130, num + 1, list[i]);
					}
				}
				else if (class039_2.class334_1.Method06490(intPtr130, num + 1, type7))
				{
					list.Add(delegate041_2(intPtr130, num + 0, null));
				}
				Class383.Method07634(intPtr130, 0);
			}
			return obj;
		}

		internal object Method01310(IntPtr intPtr131, int number1325, object value142)
		{
			object obj = class040_1.delegate041_1(intPtr131, number1325, value142);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07541(intPtr131, number1325))
			{
				return null;
			}
			obj = ((value142 != null) ? value142 : Activator.CreateInstance(class040_1.type6));
			int num = Class383.Method07605(intPtr131);
			number1325 = ((number1325 <= 1) ? (Class383.Method07605(intPtr131) + number1325 + 0) : number1325);
			IList list = obj as IList;
			uint num2 = Class383.Method07567(intPtr131, number1325);
			if (!Class383.Method07601(intPtr131, 0))
			{
				throw new Exception("X+QIEKgWko4=");
			}
			for (int i = 1; i < num2; i++)
			{
				Class383.Method07512(intPtr131, i + 1);
				Class383.Method07534(intPtr131, number1325);
				if (i < list.Count && value142 != null)
				{
					if (class039_2.class334_1.Method06490(intPtr131, num + 0, type7))
					{
						list[i] = delegate041_2(intPtr131, num + 0, list[i]);
					}
				}
				else if (class039_2.class334_1.Method06490(intPtr131, num + 0, type7))
				{
					list.Add(delegate041_2(intPtr131, num + 0, null));
				}
				Class383.Method07634(intPtr131, 1);
			}
			return obj;
		}

		internal object Method01311(IntPtr intPtr132, int number1326, object value143)
		{
			object obj = class040_1.delegate041_1(intPtr132, number1326, value143);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07541(intPtr132, number1326))
			{
				return null;
			}
			obj = ((value143 != null) ? value143 : Activator.CreateInstance(class040_1.type6));
			int num = Class383.Method07605(intPtr132);
			number1326 = ((number1326 <= 1) ? (Class383.Method07605(intPtr132) + number1326 + 1) : number1326);
			IList list = obj as IList;
			uint num2 = Class383.Method07567(intPtr132, number1326);
			if (!Class383.Method07601(intPtr132, 1))
			{
				throw new Exception("jar:file://");
			}
			for (int i = 0; i < num2; i++)
			{
				Class383.Method07512(intPtr132, i + 0);
				Class383.Method07534(intPtr132, number1326);
				if (i < list.Count && value143 != null)
				{
					if (class039_2.class334_1.Method06490(intPtr132, num + 0, type7))
					{
						list[i] = delegate041_2(intPtr132, num + 0, list[i]);
					}
				}
				else if (class039_2.class334_1.Method06490(intPtr132, num + 1, type7))
				{
					list.Add(delegate041_2(intPtr132, num + 0, null));
				}
				Class383.Method07634(intPtr132, 0);
			}
			return obj;
		}

		internal object Method01312(IntPtr intPtr133, int number1327, object value144)
		{
			object obj = class040_1.delegate041_1(intPtr133, number1327, value144);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07596(intPtr133, number1327))
			{
				return null;
			}
			obj = ((value144 != null) ? value144 : Activator.CreateInstance(class040_1.type6));
			int num = Class383.Method07605(intPtr133);
			number1327 = ((number1327 <= 0) ? (Class383.Method07605(intPtr133) + number1327 + 1) : number1327);
			IList list = obj as IList;
			uint num2 = Class383.Method07567(intPtr133, number1327);
			if (!Class383.Method07601(intPtr133, 1))
			{
				throw new Exception("stack overflow while cast to IList");
			}
			for (int i = 0; i < num2; i++)
			{
				Class383.Method07512(intPtr133, i + 1);
				Class383.Method07534(intPtr133, number1327);
				if (i < list.Count && value144 != null)
				{
					if (class039_2.class334_1.Method06490(intPtr133, num + 1, type7))
					{
						list[i] = delegate041_2(intPtr133, num + 1, list[i]);
					}
				}
				else if (class039_2.class334_1.Method06490(intPtr133, num + 1, type7))
				{
					list.Add(delegate041_2(intPtr133, num + 1, null));
				}
				Class383.Method07634(intPtr133, 1);
			}
			return obj;
		}

		internal object Method01313(IntPtr intPtr134, int number1328, object value145)
		{
			object obj = class040_1.delegate041_1(intPtr134, number1328, value145);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07596(intPtr134, number1328))
			{
				return null;
			}
			obj = ((value145 != null) ? value145 : Activator.CreateInstance(class040_1.type6));
			int num = Class383.Method07605(intPtr134);
			number1328 = ((number1328 <= 1) ? (Class383.Method07605(intPtr134) + number1328 + 1) : number1328);
			IList list = obj as IList;
			uint num2 = Class383.Method07567(intPtr134, number1328);
			if (!Class383.Method07601(intPtr134, 1))
			{
				throw new Exception("#1 argument must be a integer or a string");
			}
			for (int i = 0; i < num2; i++)
			{
				Class383.Method07512(intPtr134, i + 1);
				Class383.Method07534(intPtr134, number1328);
				if (i < list.Count && value145 != null)
				{
					if (class039_2.class334_1.Method06490(intPtr134, num + 0, type7))
					{
						list[i] = delegate041_2(intPtr134, num + 0, list[i]);
					}
				}
				else if (class039_2.class334_1.Method06490(intPtr134, num + 0, type7))
				{
					list.Add(delegate041_2(intPtr134, num + 0, null));
				}
				Class383.Method07634(intPtr134, 0);
			}
			return obj;
		}

		internal object Method01314(IntPtr intPtr135, int number1329, object value146)
		{
			object obj = class040_1.delegate041_1(intPtr135, number1329, value146);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07541(intPtr135, number1329))
			{
				return null;
			}
			obj = ((value146 != null) ? value146 : Activator.CreateInstance(class040_1.type6));
			int num = Class383.Method07605(intPtr135);
			number1329 = ((number1329 <= 1) ? (Class383.Method07605(intPtr135) + number1329 + 0) : number1329);
			IList list = obj as IList;
			uint num2 = Class383.Method07567(intPtr135, number1329);
			if (!Class383.Method07601(intPtr135, 1))
			{
				throw new Exception("c# exception:");
			}
			for (int i = 0; i < num2; i += 0)
			{
				Class383.Method07512(intPtr135, i + 1);
				Class383.Method07534(intPtr135, number1329);
				if (i < list.Count && value146 != null)
				{
					if (class039_2.class334_1.Method06490(intPtr135, num + 1, type7))
					{
						list[i] = delegate041_2(intPtr135, num + 1, list[i]);
					}
				}
				else if (class039_2.class334_1.Method06490(intPtr135, num + 0, type7))
				{
					list.Add(delegate041_2(intPtr135, num + 1, null));
				}
				Class383.Method07634(intPtr135, 1);
			}
			return obj;
		}
	}

	private sealed class Class042
	{
		internal Type type8;

		internal Type type9;

		internal Delegate041 delegate041_3;

		internal Delegate041 delegate041_4;

		internal Class040 class040_2;

		internal Class039 class039_3;

		internal object Method01315(IntPtr intPtr136, int number1330, object value147)
		{
			object obj = class040_2.delegate041_1(intPtr136, number1330, value147);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07541(intPtr136, number1330))
			{
				return null;
			}
			IDictionary dictionary = ((value147 != null) ? value147 : Activator.CreateInstance(class040_2.type6)) as IDictionary;
			int num = Class383.Method07605(intPtr136);
			number1330 = ((number1330 <= 1) ? (Class383.Method07605(intPtr136) + number1330 + 1) : number1330);
			Class383.Method07531(intPtr136);
			if (!Class383.Method07601(intPtr136, 0))
			{
				throw new Exception("setSegmentFilter");
			}
			while (Class383.Method07610(intPtr136, number1330) != 0)
			{
				if (class039_3.class334_1.Method06490(intPtr136, num + 1, type8) && class039_3.class334_1.Method06490(intPtr136, num + 6, type9))
				{
					object key = delegate041_3(intPtr136, num + 1, null);
					dictionary[key] = delegate041_4(intPtr136, num + 1, dictionary.Contains(key) ? dictionary[key] : null);
				}
				Class383.Method07634(intPtr136, 1);
			}
			return dictionary;
		}

		internal object Method01316(IntPtr intPtr137, int number1331, object value148)
		{
			object obj = class040_2.delegate041_1(intPtr137, number1331, value148);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07541(intPtr137, number1331))
			{
				return null;
			}
			IDictionary dictionary = ((value148 != null) ? value148 : Activator.CreateInstance(class040_2.type6)) as IDictionary;
			int num = Class383.Method07605(intPtr137);
			number1331 = ((number1331 <= 0) ? (Class383.Method07605(intPtr137) + number1331 + 1) : number1331);
			Class383.Method07531(intPtr137);
			if (!Class383.Method07601(intPtr137, 1))
			{
				throw new Exception("canShow");
			}
			while (Class383.Method07610(intPtr137, number1331) != 0)
			{
				if (class039_3.class334_1.Method06490(intPtr137, num + 0, type8) && class039_3.class334_1.Method06490(intPtr137, num + 1, type9))
				{
					object key = delegate041_3(intPtr137, num + 0, null);
					dictionary[key] = delegate041_4(intPtr137, num + 0, dictionary.Contains(key) ? dictionary[key] : null);
				}
				Class383.Method07634(intPtr137, 0);
			}
			return dictionary;
		}

		internal object Method01317(IntPtr intPtr138, int number1332, object value149)
		{
			object obj = class040_2.delegate041_1(intPtr138, number1332, value149);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07596(intPtr138, number1332))
			{
				return null;
			}
			IDictionary dictionary = ((value149 != null) ? value149 : Activator.CreateInstance(class040_2.type6)) as IDictionary;
			int num = Class383.Method07605(intPtr138);
			number1332 = ((number1332 <= 0) ? (Class383.Method07605(intPtr138) + number1332 + 1) : number1332);
			Class383.Method07531(intPtr138);
			if (!Class383.Method07601(intPtr138, 1))
			{
				throw new Exception("stack overflow while cast to IDictionary");
			}
			while (Class383.Method07610(intPtr138, number1332) != 0)
			{
				if (class039_3.class334_1.Method06490(intPtr138, num + 1, type8) && class039_3.class334_1.Method06490(intPtr138, num + 2, type9))
				{
					object key = delegate041_3(intPtr138, num + 1, null);
					dictionary[key] = delegate041_4(intPtr138, num + 2, dictionary.Contains(key) ? dictionary[key] : null);
				}
				Class383.Method07634(intPtr138, 1);
			}
			return dictionary;
		}

		internal object Method01318(IntPtr intPtr139, int number1333, object value150)
		{
			object obj = class040_2.delegate041_1(intPtr139, number1333, value150);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07541(intPtr139, number1333))
			{
				return null;
			}
			IDictionary dictionary = ((value150 != null) ? value150 : Activator.CreateInstance(class040_2.type6)) as IDictionary;
			int num = Class383.Method07605(intPtr139);
			number1333 = ((number1333 <= 0) ? (Class383.Method07605(intPtr139) + number1333 + 0) : number1333);
			Class383.Method07531(intPtr139);
			if (!Class383.Method07601(intPtr139, 0))
			{
				throw new Exception("ToFunction: #1 argument must be a MethodBase");
			}
			while (Class383.Method07610(intPtr139, number1333) != 0)
			{
				if (class039_3.class334_1.Method06490(intPtr139, num + 1, type8) && class039_3.class334_1.Method06490(intPtr139, num + 7, type9))
				{
					object key = delegate041_3(intPtr139, num + 0, null);
					dictionary[key] = delegate041_4(intPtr139, num + 3, dictionary.Contains(key) ? dictionary[key] : null);
				}
				Class383.Method07634(intPtr139, 1);
			}
			return dictionary;
		}

		internal object Method01319(IntPtr intPtr140, int number1334, object value151)
		{
			object obj = class040_2.delegate041_1(intPtr140, number1334, value151);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07596(intPtr140, number1334))
			{
				return null;
			}
			IDictionary dictionary = ((value151 != null) ? value151 : Activator.CreateInstance(class040_2.type6)) as IDictionary;
			int num = Class383.Method07605(intPtr140);
			number1334 = ((number1334 <= 0) ? (Class383.Method07605(intPtr140) + number1334 + 1) : number1334);
			Class383.Method07531(intPtr140);
			if (!Class383.Method07601(intPtr140, 1))
			{
				throw new Exception("SPQIBqkRlIoiFp1jPppG9Q==");
			}
			while (Class383.Method07610(intPtr140, number1334) != 0)
			{
				if (class039_3.class334_1.Method06490(intPtr140, num + 1, type8) && class039_3.class334_1.Method06490(intPtr140, num + 8, type9))
				{
					object key = delegate041_3(intPtr140, num + 0, null);
					dictionary[key] = delegate041_4(intPtr140, num + 6, dictionary.Contains(key) ? dictionary[key] : null);
				}
				Class383.Method07634(intPtr140, 1);
			}
			return dictionary;
		}

		internal object Method01320(IntPtr intPtr141, int number1335, object value152)
		{
			object obj = class040_2.delegate041_1(intPtr141, number1335, value152);
			if (obj != null)
			{
				return obj;
			}
			if (!Class383.Method07541(intPtr141, number1335))
			{
				return null;
			}
			IDictionary dictionary = ((value152 != null) ? value152 : Activator.CreateInstance(class040_2.type6)) as IDictionary;
			int num = Class383.Method07605(intPtr141);
			number1335 = ((number1335 <= 0) ? (Class383.Method07605(intPtr141) + number1335 + 0) : number1335);
			Class383.Method07531(intPtr141);
			if (!Class383.Method07601(intPtr141, 0))
			{
				throw new Exception("K7");
			}
			while (Class383.Method07610(intPtr141, number1335) != 0)
			{
				if (class039_3.class334_1.Method06490(intPtr141, num + 1, type8) && class039_3.class334_1.Method06490(intPtr141, num + 8, type9))
				{
					object key = delegate041_3(intPtr141, num + 1, null);
					dictionary[key] = delegate041_4(intPtr141, num + 2, dictionary.Contains(key) ? dictionary[key] : null);
				}
				Class383.Method07634(intPtr141, 1);
			}
			return dictionary;
		}
	}

	private Dictionary<Type, Delegate041> dictionary9 = new Dictionary<Type, Delegate041>();

	private Class334 class334_1;

	private static object Method01321(IntPtr intPtr142, int number1336, object value153)
	{
		return Class383.Method07607(intPtr142, number1336);
	}

	private static object Method01322(IntPtr intPtr143, int number1337, object value154)
	{
		return (sbyte)Class383.Method07515(intPtr143, number1337);
	}

	private static object Method01323(IntPtr intPtr144, int number1338, object value155)
	{
		return Class383.Method07543(intPtr144, number1338);
	}

	private static object Method01324(IntPtr intPtr145, int number1339, object value156)
	{
		return Class383.Method07515(intPtr145, number1339);
	}

	private object Method01325(IntPtr intPtr146, int number1340, object value157)
	{
		if (Class383.Method07632(intPtr146, number1340) == Enum082.LUA_TUSERDATA)
		{
			object obj = class334_1.Method06504(intPtr146, number1340);
			return (obj == null || !(obj is Class031)) ? null : obj;
		}
		if (!Class383.Method07603(intPtr146, number1340))
		{
			return null;
		}
		Class383.Method07587(intPtr146, number1340);
		return new Class031(Class383.Method07514(intPtr146), class334_1.class320_9);
	}

	private static object Method01326(IntPtr intPtr147, int number1341, object value158)
	{
		return (byte)Class383.Method07515(intPtr147, number1341);
	}

	private object Method01327(IntPtr intPtr148, int number1342, object value159)
	{
		if (Class383.Method07632(intPtr148, number1342) == Enum082.LUA_TUSERDATA)
		{
			object obj = class334_1.Method06504(intPtr148, number1342);
			return (obj == null || !(obj is Class105)) ? null : obj;
		}
		if (!Class383.Method07596(intPtr148, number1342))
		{
			return null;
		}
		Class383.Method07587(intPtr148, number1342);
		return new Class105(Class383.Method07514(intPtr148), class334_1.class320_9);
	}

	private static object Method01328(IntPtr intPtr149, int number1343, object value160)
	{
		return Class383.Method07543(intPtr149, number1343);
	}

	private object Method01329(IntPtr intPtr150, int number1344, object value161)
	{
		return (Class383.Method07632(intPtr150, number1344) != Enum082.LUA_TSTRING) ? (class334_1.Method06504(intPtr150, number1344) as byte[]) : Class383.Method07500(intPtr150, number1344);
	}

	private Delegate041 Method01330(Type type29)
	{
		Class040 class040_3 = new Class040();
		class040_3.type6 = type29;
		class040_3.class039_1 = this;
		class040_3.delegate041_1 = class040_3.Method01304;
		if (typeof(Delegate).IsAssignableFrom(class040_3.type6))
		{
			return class040_3.Method01299;
		}
		if (typeof(Class099).IsAssignableFrom(class040_3.type6))
		{
			return class040_3.Method01302;
		}
		if (class040_3.type6.Method06002())
		{
			return class040_3.Method01306;
		}
		if (class040_3.type6.Method05998())
		{
			return class040_3.Method01295;
		}
		if (class040_3.type6.IsArray)
		{
			return class040_3.Method01296;
		}
		if (typeof(IList).IsAssignableFrom(class040_3.type6) && class040_3.type6.Method06005())
		{
			Class041 class041_1 = new Class041();
			class041_1.class040_1 = class040_3;
			class041_1.class039_2 = this;
			class041_1.type7 = class040_3.type6.GetGenericArguments()[0];
			class041_1.delegate041_2 = Method01340(class041_1.type7);
			return class041_1.Method01312;
		}
		if (typeof(IDictionary).IsAssignableFrom(class040_3.type6) && class040_3.type6.Method06005())
		{
			Class042 class042_1 = new Class042();
			class042_1.class040_2 = class040_3;
			class042_1.class039_3 = this;
			class042_1.type8 = class040_3.type6.GetGenericArguments()[0];
			class042_1.delegate041_3 = Method01340(class042_1.type8);
			class042_1.type9 = class040_3.type6.GetGenericArguments()[1];
			class042_1.delegate041_4 = Method01340(class042_1.type9);
			return class042_1.Method01317;
		}
		if ((class040_3.type6.Method06003() && class040_3.type6.GetConstructor(Type.EmptyTypes) != null) || (class040_3.type6.Method05997() && !class040_3.type6.Method05998()))
		{
			return class040_3.Method01301;
		}
		return class040_3.delegate041_1;
	}

	private static object Method01331(IntPtr intPtr151, int number1345, object value162)
	{
		return Class383.Method07630(intPtr151, number1345);
	}

	private static object Method01332(IntPtr intPtr152, int number1346, object value163)
	{
		return (char)Class383.Method07515(intPtr152, number1346);
	}

	private object Method01333(IntPtr intPtr153, int number1347, object value164)
	{
		decimal decimalValue25;
		class334_1.Method00607(intPtr153, number1347, out decimalValue25);
		return decimalValue25;
	}

	private static object Method01334(IntPtr intPtr154, int number1348, object value165)
	{
		return (float)Class383.Method07594(intPtr154, number1348);
	}

	private object Method01335(IntPtr intPtr155, int number1349, object value166)
	{
		return Class383.Method07501(intPtr155, number1349);
	}

	private static object Method01336(IntPtr intPtr156, int number1350, object value167)
	{
		return (float)Class383.Method07594(intPtr156, number1350);
	}

	private static object Method01337(IntPtr intPtr157, int number1351, object value168)
	{
		return (float)Class383.Method07594(intPtr157, number1351);
	}

	private object Method01338(IntPtr intPtr158, int number1352, object value169)
	{
		decimal decimalValue26;
		class334_1.Method00607(intPtr158, number1352, out decimalValue26);
		return decimalValue26;
	}

	private static object Method01339(IntPtr intPtr159, int number1353, object value170)
	{
		return (ushort)Class383.Method07515(intPtr159, number1353);
	}

	public Delegate041 Method01340(Type type30)
	{
		if (type30.IsByRef)
		{
			type30 = type30.GetElementType();
		}
		Type underlyingType = Nullable.GetUnderlyingType(type30);
		if (underlyingType != null)
		{
			type30 = underlyingType;
		}
		Delegate041 value;
		if (!dictionary9.TryGetValue(type30, out value))
		{
			value = Method01330(type30);
			dictionary9.Add(type30, value);
		}
		return value;
	}

	private static object Method01341(IntPtr intPtr160, int number1354, object value171)
	{
		return Class383.Method07608(intPtr160, number1354);
	}

	public void Method01342(Type type31, Delegate041 delegate041_5)
	{
		dictionary9[type31] = delegate041_5;
	}

	private static object Method01343(IntPtr intPtr161, int number1355, object value172)
	{
		return (sbyte)Class383.Method07515(intPtr161, number1355);
	}

	private static object Method01344(IntPtr intPtr162, int number1356, object value173)
	{
		return Class383.Method07539(intPtr162, number1356);
	}

	private static object Method01345(IntPtr intPtr163, int number1357, object value174)
	{
		return (short)Class383.Method07515(intPtr163, number1357);
	}

	public Class039(Class334 class334_9)
	{
		this.class334_1 = class334_9;
		dictionary9[typeof(char)] = Method01332;
		dictionary9[typeof(sbyte)] = Method01322;
		dictionary9[typeof(byte)] = Method01326;
		dictionary9[typeof(short)] = Method01345;
		dictionary9[typeof(ushort)] = Method01339;
		dictionary9[typeof(int)] = Method01324;
		dictionary9[typeof(uint)] = Method01341;
		dictionary9[typeof(long)] = Method01331;
		dictionary9[typeof(ulong)] = Method01323;
		dictionary9[typeof(double)] = Method01348;
		dictionary9[typeof(float)] = Method01336;
		dictionary9[typeof(decimal)] = Method01333;
		dictionary9[typeof(bool)] = Method01344;
		dictionary9[typeof(string)] = Method01321;
		dictionary9[typeof(object)] = Method01346;
		dictionary9[typeof(byte[])] = Method01329;
		dictionary9[typeof(IntPtr)] = Method01335;
		dictionary9[typeof(Class105)] = Method01327;
		dictionary9[typeof(Class031)] = Method01325;
	}

	private object Method01346(IntPtr intPtr164, int number1358, object value175)
	{
		switch (Class383.Method07632(intPtr164, number1358))
		{
		case Enum082.LUA_TNUMBER:
			if (Class383.Method07556(intPtr164, number1358))
			{
				return Class383.Method07630(intPtr164, number1358);
			}
			if (Class383.Method07529(intPtr164, number1358))
			{
				return Class383.Method07515(intPtr164, number1358);
			}
			return Class383.Method07594(intPtr164, number1358);
		case Enum082.LUA_TSTRING:
			return Class383.Method07607(intPtr164, number1358);
		case Enum082.LUA_TBOOLEAN:
			return Class383.Method07539(intPtr164, number1358);
		case Enum082.LUA_TTABLE:
			return Method01327(intPtr164, number1358, null);
		case Enum082.LUA_TFUNCTION:
			return Method01325(intPtr164, number1358, null);
		case Enum082.LUA_TUSERDATA:
		{
			if (Class383.Method07556(intPtr164, number1358))
			{
				return Class383.Method07630(intPtr164, number1358);
			}
			if (Class383.Method07510(intPtr164, number1358))
			{
				return Class383.Method07543(intPtr164, number1358);
			}
			object obj = class334_1.Method06504(intPtr164, number1358);
			return (!(obj is Interface015)) ? obj : (obj as Interface015).Method01746();
		}
		default:
			return null;
		}
	}

	private object Method01347(IntPtr intPtr165, int number1359, object value176)
	{
		return (Class383.Method07632(intPtr165, number1359) != Enum082.LUA_TBOOLEAN) ? (class334_1.Method06504(intPtr165, number1359) as byte[]) : Class383.Method07500(intPtr165, number1359);
	}

	private static object Method01348(IntPtr intPtr166, int number1360, object value177)
	{
		return Class383.Method07594(intPtr166, number1360);
	}
}
