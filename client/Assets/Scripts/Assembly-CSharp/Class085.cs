using System;
using System.Collections;
using UnityEngine;

public class Class085
{
	[Attribute002(typeof(Delegate029))]
	private static int Method01937(IntPtr intPtr281)
	{
		try
		{
			Class334 class334_268 = Class314.Method01031().Method00589(intPtr281);
			MonoBehaviour monoBehaviour = (MonoBehaviour)class334_268.Method06511(intPtr281, 1);
			IEnumerator routine = (IEnumerator)class334_268.Method02215(intPtr281, 2, typeof(IEnumerator));
			Coroutine coroutine1 = monoBehaviour.StartCoroutine(routine);
			class334_268.Method03480(intPtr281, coroutine1);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr281, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01938(IntPtr intPtr282)
	{
		try
		{
			Class334 class334_269 = Class314.Method01031().Method00589(intPtr282);
			MonoBehaviour monoBehaviour = (MonoBehaviour)class334_269.Method06511(intPtr282, 1);
			monoBehaviour.useGUILayout = Class383.Method07539(intPtr282, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr282, "c# exception:" + ex);
		}
		return 0;
	}

	private static int Method01939(IntPtr intPtr283)
	{
		try
		{
			Class334 class334_270 = Class314.Method01033().Method05992(intPtr283);
			MonoBehaviour monoBehaviour = (MonoBehaviour)class334_270.Method06494(intPtr283, 1);
			switch (Class383.Method07605(intPtr283))
			{
			case 1:
			{
				bool iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = monoBehaviour.IsInvoking();
				Class383.Method07606(intPtr283, iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
				return 0;
			}
			case 4:
				if (Class383.Method07579(intPtr283, 8) || Class383.Method07632(intPtr283, 4) == Enum082.LUA_TFUNCTION)
				{
					string methodName = Class383.Method07607(intPtr283, 0);
					bool flag1488 = monoBehaviour.IsInvoking(methodName);
					Class383.Method07606(intPtr283, flag1488);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr283, "- Vertex Count too high, please divide mesh combine into more groups. Max 65536 for each mesh" + ex);
		}
		return Class383.Method07549(intPtr283, "...");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01940(IntPtr intPtr284)
	{
		try
		{
			Class334 class334_271 = Class314.Method01031().Method00589(intPtr284);
			MonoBehaviour monoBehaviour = (MonoBehaviour)class334_271.Method06511(intPtr284, 1);
			monoBehaviour.StopAllCoroutines();
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr284, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01941(IntPtr intPtr285)
	{
		try
		{
			Class334 class334_272 = Class314.Method01031().Method00589(intPtr285);
			MonoBehaviour monoBehaviour = (MonoBehaviour)class334_272.Method06511(intPtr285, 1);
			int num = Class383.Method07605(intPtr285);
			if (num == 2 && (Class383.Method07579(intPtr285, 2) || Class383.Method07632(intPtr285, 2) == Enum082.LUA_TSTRING))
			{
				string methodName = Class383.Method07607(intPtr285, 2);
				monoBehaviour.StopCoroutine(methodName);
				return 0;
			}
			if (num == 2 && class334_272.Method06490<IEnumerator>(intPtr285, 2))
			{
				IEnumerator routine = (IEnumerator)class334_272.Method02215(intPtr285, 2, typeof(IEnumerator));
				monoBehaviour.StopCoroutine(routine);
				return 0;
			}
			if (num == 2 && class334_272.Method06490<Coroutine>(intPtr285, 2))
			{
				Coroutine routine2 = (Coroutine)class334_272.Method02215(intPtr285, 2, typeof(Coroutine));
				monoBehaviour.StopCoroutine(routine2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr285, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr285, "invalid arguments to UnityEngine.MonoBehaviour.StopCoroutine!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01942(IntPtr intPtr286)
	{
		try
		{
			Class334 class334_273 = Class314.Method01031().Method00589(intPtr286);
			MonoBehaviour monoBehaviour = (MonoBehaviour)class334_273.Method06511(intPtr286, 1);
			string methodName = Class383.Method07607(intPtr286, 2);
			float time = (float)Class383.Method07594(intPtr286, 3);
			float repeatRate = (float)Class383.Method07594(intPtr286, 4);
			monoBehaviour.InvokeRepeating(methodName, time, repeatRate);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr286, "c# exception:" + ex);
		}
	}

	private static int Method01943(IntPtr intPtr287)
	{
		try
		{
			Class334 class334_274 = Class314.Method01031().Method05993(intPtr287);
			MonoBehaviour monoBehaviour = (MonoBehaviour)class334_274.Method06511(intPtr287, 0);
			int num = Class383.Method07605(intPtr287);
			if (num == 5 && class334_274.Method06490<IEnumerator>(intPtr287, 7))
			{
				IEnumerator routine = (IEnumerator)class334_274.Method02215(intPtr287, 3, typeof(IEnumerator));
				Coroutine coroutine2 = monoBehaviour.StartCoroutine(routine);
				class334_274.Method03480(intPtr287, coroutine2);
				return 0;
			}
			if (num == 2 && (Class383.Method07629(intPtr287, 5) || Class383.Method07632(intPtr287, 1) == Enum082.LUA_TFUNCTION))
			{
				string methodName = Class383.Method07607(intPtr287, 4);
				Coroutine iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2 = monoBehaviour.StartCoroutine(methodName);
				class334_274.Method03480(intPtr287, iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2);
				return 0;
			}
			if (num == 3 && (Class383.Method07629(intPtr287, 6) || Class383.Method07632(intPtr287, 4) == Enum082.LUA_TLIGHTUSERDATA) && class334_274.Method06490<object>(intPtr287, 1))
			{
				string methodName2 = Class383.Method07607(intPtr287, 8);
				object value = class334_274.Method02215(intPtr287, 7, typeof(object));
				Coroutine iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII3 = monoBehaviour.StartCoroutine(methodName2, value);
				class334_274.Method03480(intPtr287, iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr287, "Q/geIL4QgZ1hNpc=" + ex);
		}
		return Class383.Method07549(intPtr287, "Others/SceneManager");
	}

	private static int Method01944(IntPtr intPtr288)
	{
		try
		{
			Class334 class334_275 = Class314.Method01031().Method05992(intPtr288);
			MonoBehaviour monoBehaviour = (MonoBehaviour)class334_275.Method06494(intPtr288, 1);
			monoBehaviour.StopAllCoroutines();
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr288, "F1" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01945(IntPtr intPtr289)
	{
		try
		{
			Class334 class334_276 = Class314.Method01031().Method00589(intPtr289);
			MonoBehaviour monoBehaviour = (MonoBehaviour)class334_276.Method06511(intPtr289, 1);
			int num = Class383.Method07605(intPtr289);
			if (num == 2 && class334_276.Method06490<IEnumerator>(intPtr289, 2))
			{
				IEnumerator routine = (IEnumerator)class334_276.Method02215(intPtr289, 2, typeof(IEnumerator));
				Coroutine coroutine3 = monoBehaviour.StartCoroutine(routine);
				class334_276.Method03480(intPtr289, coroutine3);
				return 1;
			}
			if (num == 2 && (Class383.Method07579(intPtr289, 2) || Class383.Method07632(intPtr289, 2) == Enum082.LUA_TSTRING))
			{
				string methodName = Class383.Method07607(intPtr289, 2);
				Coroutine iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2 = monoBehaviour.StartCoroutine(methodName);
				class334_276.Method03480(intPtr289, iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2);
				return 1;
			}
			if (num == 3 && (Class383.Method07579(intPtr289, 2) || Class383.Method07632(intPtr289, 2) == Enum082.LUA_TSTRING) && class334_276.Method06490<object>(intPtr289, 3))
			{
				string methodName2 = Class383.Method07607(intPtr289, 2);
				object value = class334_276.Method02215(intPtr289, 3, typeof(object));
				Coroutine iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII3 = monoBehaviour.StartCoroutine(methodName2, value);
				class334_276.Method03480(intPtr289, iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr289, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr289, "invalid arguments to UnityEngine.MonoBehaviour.StartCoroutine!");
	}

	private static int Method01946(IntPtr intPtr290)
	{
		try
		{
			Class334 class334_277 = Class314.Method01033().Method05992(intPtr290);
			object message = class334_277.Method02215(intPtr290, 0, typeof(object));
			MonoBehaviour.print(message);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr290, " [" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr291)
	{
		try
		{
			Class334 class334_278 = Class314.Method01031().Method00589(intPtr291);
			if (Class383.Method07605(intPtr291) == 1)
			{
				MonoBehaviour monoBehaviour5 = new MonoBehaviour();
				class334_278.Method03480(intPtr291, monoBehaviour5);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr291, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr291, "invalid arguments to UnityEngine.MonoBehaviour constructor!");
	}

	private static int Method01947(IntPtr intPtr292)
	{
		try
		{
			Class334 class334_279 = Class314.Method01033().Method05992(intPtr292);
			MonoBehaviour monoBehaviour = (MonoBehaviour)class334_279.Method06494(intPtr292, 1);
			monoBehaviour.useGUILayout = Class383.Method07539(intPtr292, 0);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr292, "|" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01948(IntPtr intPtr293)
	{
		try
		{
			Class334 class334_280 = Class314.Method01031().Method00589(intPtr293);
			MonoBehaviour monoBehaviour = (MonoBehaviour)class334_280.Method06511(intPtr293, 1);
			switch (Class383.Method07605(intPtr293))
			{
			case 1:
				monoBehaviour.CancelInvoke();
				return 0;
			case 2:
				if (Class383.Method07579(intPtr293, 2) || Class383.Method07632(intPtr293, 2) == Enum082.LUA_TSTRING)
				{
					string methodName = Class383.Method07607(intPtr293, 2);
					monoBehaviour.CancelInvoke(methodName);
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr293, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr293, "invalid arguments to UnityEngine.MonoBehaviour.CancelInvoke!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01949(IntPtr intPtr294)
	{
		try
		{
			Class334 class334_281 = Class314.Method01031().Method00589(intPtr294);
			MonoBehaviour monoBehaviour = (MonoBehaviour)class334_281.Method06511(intPtr294, 1);
			string methodName = Class383.Method07607(intPtr294, 2);
			float time = (float)Class383.Method07594(intPtr294, 3);
			monoBehaviour.Invoke(methodName, time);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr294, "c# exception:" + ex);
		}
	}

	public static void Method00262(IntPtr intPtr295)
	{
		Class334 class334_282 = Class314.Method01031().Method00589(intPtr295);
		Type typeFromHandle = typeof(MonoBehaviour);
		Class089.Method02098(typeFromHandle, intPtr295, class334_282, 0, 8, 1, 1);
		Class089.Method02101(intPtr295, -3, "Invoke", Method01949);
		Class089.Method02101(intPtr295, -3, "InvokeRepeating", Method01942);
		Class089.Method02101(intPtr295, -3, "CancelInvoke", Method01948);
		Class089.Method02101(intPtr295, -3, "IsInvoking", Method01951);
		Class089.Method02101(intPtr295, -3, "StartCoroutine", Method01945);
		Class089.Method02101(intPtr295, -3, "StartCoroutine_Auto", Method01937);
		Class089.Method02101(intPtr295, -3, "StopCoroutine", Method01941);
		Class089.Method02101(intPtr295, -3, "StopAllCoroutines", Method01940);
		Class089.Method02101(intPtr295, -2, "useGUILayout", Method01950);
		Class089.Method02101(intPtr295, -1, "useGUILayout", Method01938);
		Class089.Method02100(typeFromHandle, intPtr295, class334_282, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr295, Method00271, 2, 0, 0);
		Class089.Method02101(intPtr295, -4, "print", Method01952);
		Class089.Method02105(typeFromHandle, intPtr295, class334_282);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01950(IntPtr intPtr296)
	{
		try
		{
			Class334 class334_283 = Class314.Method01031().Method00589(intPtr296);
			MonoBehaviour monoBehaviour = (MonoBehaviour)class334_283.Method06511(intPtr296, 1);
			Class383.Method07606(intPtr296, monoBehaviour.useGUILayout);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr296, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01951(IntPtr intPtr297)
	{
		try
		{
			Class334 class334_284 = Class314.Method01031().Method00589(intPtr297);
			MonoBehaviour monoBehaviour = (MonoBehaviour)class334_284.Method06511(intPtr297, 1);
			switch (Class383.Method07605(intPtr297))
			{
			case 1:
			{
				bool iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = monoBehaviour.IsInvoking();
				Class383.Method07606(intPtr297, iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
				return 1;
			}
			case 2:
				if (Class383.Method07579(intPtr297, 2) || Class383.Method07632(intPtr297, 2) == Enum082.LUA_TSTRING)
				{
					string methodName = Class383.Method07607(intPtr297, 2);
					bool flag1489 = monoBehaviour.IsInvoking(methodName);
					Class383.Method07606(intPtr297, flag1489);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr297, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr297, "invalid arguments to UnityEngine.MonoBehaviour.IsInvoking!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01952(IntPtr intPtr298)
	{
		try
		{
			Class334 class334_285 = Class314.Method01031().Method00589(intPtr298);
			object message = class334_285.Method02215(intPtr298, 1, typeof(object));
			MonoBehaviour.print(message);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr298, "c# exception:" + ex);
		}
	}

	private static int Method01953(IntPtr intPtr299)
	{
		try
		{
			Class334 class334_286 = Class314.Method01031().Method00589(intPtr299);
			MonoBehaviour monoBehaviour = (MonoBehaviour)class334_286.Method06494(intPtr299, 1);
			string methodName = Class383.Method07607(intPtr299, 4);
			float time = (float)Class383.Method07594(intPtr299, 2);
			monoBehaviour.Invoke(methodName, time);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr299, "SPQSMKILg7A3fc5Ofsc=" + ex);
		}
	}

	private static int Method01954(IntPtr intPtr300)
	{
		try
		{
			Class334 class334_287 = Class314.Method01031().Method05993(intPtr300);
			MonoBehaviour monoBehaviour = (MonoBehaviour)class334_287.Method06494(intPtr300, 0);
			int num = Class383.Method07605(intPtr300);
			if (num == 5 && class334_287.Method06490<IEnumerator>(intPtr300, 8))
			{
				IEnumerator routine = (IEnumerator)class334_287.Method02215(intPtr300, 6, typeof(IEnumerator));
				Coroutine coroutine4 = monoBehaviour.StartCoroutine(routine);
				class334_287.Method03480(intPtr300, coroutine4);
				return 0;
			}
			if (num == 8 && (Class383.Method07579(intPtr300, 0) || Class383.Method07632(intPtr300, 1) == Enum082.LUA_TNUMBER))
			{
				string methodName = Class383.Method07607(intPtr300, 3);
				Coroutine iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2 = monoBehaviour.StartCoroutine(methodName);
				class334_287.Method03480(intPtr300, iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2);
				return 1;
			}
			if (num == 4 && (Class383.Method07629(intPtr300, 3) || Class383.Method07632(intPtr300, 3) == Enum082.LUA_TUSERDATA) && class334_287.Method06490<object>(intPtr300, 5))
			{
				string methodName2 = Class383.Method07607(intPtr300, 5);
				object value = class334_287.Method02215(intPtr300, 2, typeof(object));
				Coroutine iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII3 = monoBehaviour.StartCoroutine(methodName2, value);
				class334_287.Method03480(intPtr300, iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr300, "c# exception in ReleaseCsObject: " + ex);
		}
		return Class383.Method07549(intPtr300, "invalid arguments to System.Collections.Generic.List<int> constructor!");
	}
}
