using System;
using System.Collections.Generic;
using UnityEngine;

public class Class352
{
	[Attribute002(typeof(Delegate029))]
	private static int Method01626(IntPtr intPtr1165)
	{
		try
		{
			Class334 class334_886 = Class314.Method01031().Method00589(intPtr1165);
			GameObject gameObject = (GameObject)class334_886.Method06511(intPtr1165, 1);
			Type type = (Type)class334_886.Method02215(intPtr1165, 2, typeof(Type));
			Component componentInParent = gameObject.GetComponentInParent(type);
			class334_886.Method03480(intPtr1165, componentInParent);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1165, "c# exception:" + ex);
		}
	}

	private static int Method06778(IntPtr intPtr1166)
	{
		try
		{
			Class334 class334_887 = Class314.Method01031().Method05993(intPtr1166);
			GameObject gameObject = (GameObject)class334_887.Method06511(intPtr1166, 0);
			Class383.Method07606(intPtr1166, gameObject.activeSelf);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1166, "CrosshairAlpha" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01631(IntPtr intPtr1167)
	{
		try
		{
			Class334 class334_888 = Class314.Method01031().Method00589(intPtr1167);
			GameObject gameObject = (GameObject)class334_888.Method06511(intPtr1167, 1);
			class334_888.Method03480(intPtr1167, gameObject.GetComponent<Collider2D>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1167, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01621(IntPtr intPtr1168)
	{
		try
		{
			Class334 class334_889 = Class314.Method01031().Method00589(intPtr1168);
			GameObject gameObject = (GameObject)class334_889.Method06511(intPtr1168, 1);
			class334_889.Method03480(intPtr1168, gameObject.GetComponent<Animation>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1168, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method06779(IntPtr intPtr1169)
	{
		try
		{
			Class334 class334_890 = Class314.Method01031().Method00589(intPtr1169);
			GameObject gameObject = (GameObject)class334_890.Method06511(intPtr1169, 1);
			gameObject.layer = Class383.Method07515(intPtr1169, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1169, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01636(IntPtr intPtr1170)
	{
		try
		{
			Class334 class334_891 = Class314.Method01031().Method00589(intPtr1170);
			GameObject gameObject = (GameObject)class334_891.Method06511(intPtr1170, 1);
			gameObject.tag = Class383.Method07607(intPtr1170, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1170, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01615(IntPtr intPtr1171)
	{
		try
		{
			Class334 class334_892 = Class314.Method01031().Method00589(intPtr1171);
			GameObject gameObject = (GameObject)class334_892.Method06511(intPtr1171, 1);
			Class383.Method07555(intPtr1171, gameObject.tag);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1171, "c# exception:" + ex);
		}
		return 1;
	}

	private static Component AddComponentByClassName(GameObject target, string className)
	{
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		Type type = Type.GetType(className);
		if (type == null)
		{
			foreach (System.Reflection.Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
			{
				try
				{
					type = assembly.GetType(className);
				}
				catch
				{
					type = null;
				}
				if (type != null)
				{
					break;
				}
			}
		}
		if (type == null)
		{
			foreach (System.Reflection.Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
			{
				Type[] types;
				try
				{
					types = assembly.GetTypes();
				}
				catch
				{
					continue;
				}
				for (int i = 0; i < types.Length; i++)
				{
					if (types[i].FullName == className || types[i].Name == className)
					{
						type = types[i];
						break;
					}
				}
				if (type != null)
				{
					break;
				}
			}
		}
		if (type == null || !typeof(Component).IsAssignableFrom(type))
		{
			throw new ArgumentException("Component type not found: " + className);
		}
		return target.AddComponent(type);
	}

	private static int Method06780(IntPtr intPtr1172)
	{
		try
		{
			Class334 class334_893 = Class314.Method01031().Method00589(intPtr1172);
			GameObject gameObject = (GameObject)class334_893.Method06494(intPtr1172, 0);
			int num = Class383.Method07605(intPtr1172);
			if (num == 1 && (Class383.Method07629(intPtr1172, 8) || Class383.Method07632(intPtr1172, 6) == Enum082.LUA_TSTRING))
			{
				string className = Class383.Method07607(intPtr1172, 8);
				Component component21 = AddComponentByClassName(gameObject, className);
				class334_893.Method03480(intPtr1172, component21);
				return 1;
			}
			if (num == 2 && class334_893.Method06490<Type>(intPtr1172, 7))
			{
				Type componentType = (Type)class334_893.Method02215(intPtr1172, 7, typeof(Type));
				Component iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2 = gameObject.AddComponent(componentType);
				class334_893.Method03480(intPtr1172, iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1172, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr1172, "Unknown error");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method06781(IntPtr intPtr1173)
	{
		try
		{
			Class334 class334_894 = Class314.Method01031().Method00589(intPtr1173);
			GameObject gameObject = (GameObject)class334_894.Method06511(intPtr1173, 1);
			int num = Class383.Method07605(intPtr1173);
			if (num == 2 && (Class383.Method07579(intPtr1173, 2) || Class383.Method07632(intPtr1173, 2) == Enum082.LUA_TSTRING))
			{
				string className = Class383.Method07607(intPtr1173, 2);
				Component component22 = AddComponentByClassName(gameObject, className);
				class334_894.Method03480(intPtr1173, component22);
				return 1;
			}
			if (num == 2 && class334_894.Method06490<Type>(intPtr1173, 2))
			{
				Type componentType = (Type)class334_894.Method02215(intPtr1173, 2, typeof(Type));
				Component iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2 = gameObject.AddComponent(componentType);
				class334_894.Method03480(intPtr1173, iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1173, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr1173, "invalid arguments to UnityEngine.GameObject.AddComponent!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01617(IntPtr intPtr1174)
	{
		try
		{
			Class334 class334_895 = Class314.Method01031().Method00589(intPtr1174);
			GameObject gameObject = (GameObject)class334_895.Method06511(intPtr1174, 1);
			class334_895.Method03480(intPtr1174, (object)null);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1174, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01629(IntPtr intPtr1175)
	{
		try
		{
			Class334 class334_896 = Class314.Method01031().Method00589(intPtr1175);
			GameObject gameObject = (GameObject)class334_896.Method06511(intPtr1175, 1);
			class334_896.Method03480(intPtr1175, gameObject.GetComponent<ConstantForce>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1175, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method06782(IntPtr intPtr1176)
	{
		try
		{
			Class334 class334_897 = Class314.Method01031().Method00589(intPtr1176);
			GameObject gameObject = (GameObject)class334_897.Method06511(intPtr1176, 1);
			Class383.Method07616(intPtr1176, gameObject.layer);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1176, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01620(IntPtr intPtr1177)
	{
		try
		{
			Class334 class334_898 = Class314.Method01031().Method00589(intPtr1177);
			GameObject gameObject = (GameObject)class334_898.Method06511(intPtr1177, 1);
			int num = Class383.Method07605(intPtr1177);
			if (num == 2 && class334_898.Method06490<Type>(intPtr1177, 2))
			{
				Type type = (Type)class334_898.Method02215(intPtr1177, 2, typeof(Type));
				Component[] components = gameObject.GetComponents(type);
				class334_898.Method03480(intPtr1177, components);
				return 1;
			}
			if (num == 3 && class334_898.Method06490<Type>(intPtr1177, 2) && class334_898.Method06490<List<Component>>(intPtr1177, 3))
			{
				Type type2 = (Type)class334_898.Method02215(intPtr1177, 2, typeof(Type));
				List<Component> results = (List<Component>)class334_898.Method02215(intPtr1177, 3, typeof(List<Component>));
				gameObject.GetComponents(type2, results);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1177, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr1177, "invalid arguments to UnityEngine.GameObject.GetComponents!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method06783(IntPtr intPtr1178)
	{
		try
		{
			Class334 class334_899 = Class314.Method01031().Method00589(intPtr1178);
			string tag = Class383.Method07607(intPtr1178, 1);
			GameObject gameObject427 = GameObject.FindGameObjectWithTag(tag);
			class334_899.Method03480(intPtr1178, gameObject427);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1178, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01646(IntPtr intPtr1179)
	{
		try
		{
			Class334 class334_900 = Class314.Method01031().Method00589(intPtr1179);
			GameObject gameObject = (GameObject)class334_900.Method06511(intPtr1179, 1);
			Type type = (Type)class334_900.Method02215(intPtr1179, 2, typeof(Type));
			Component componentInChildren = gameObject.GetComponentInChildren(type);
			class334_900.Method03480(intPtr1179, componentInChildren);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1179, "c# exception:" + ex);
		}
	}

	private static int Method06784(IntPtr intPtr1180)
	{
		try
		{
			Class334 class334_901 = Class314.Method01031().Method00589(intPtr1180);
			GameObject gameObject = (GameObject)class334_901.Method06511(intPtr1180, 0);
			class334_901.Method03480(intPtr1180, gameObject.GetComponent<Collider2D>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1180, "3" + ex);
		}
		return 1;
	}

	private static int Method06785(IntPtr intPtr1181)
	{
		try
		{
			Class334 class334_902 = Class314.Method01033().Method05993(intPtr1181);
			GameObject gameObject = (GameObject)class334_902.Method06494(intPtr1181, 0);
			class334_902.Method03480(intPtr1181, gameObject.GetComponent<Collider>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1181, "equalTo" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01613(IntPtr intPtr1182)
	{
		try
		{
			Class334 class334_903 = Class314.Method01031().Method00589(intPtr1182);
			GameObject gameObject = (GameObject)class334_903.Method06511(intPtr1182, 1);
			class334_903.Method03480(intPtr1182, gameObject.GetComponent<HingeJoint>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1182, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01622(IntPtr intPtr1183)
	{
		try
		{
			Class334 class334_904 = Class314.Method01031().Method00589(intPtr1183);
			GameObject gameObject = (GameObject)class334_904.Method06511(intPtr1183, 1);
			class334_904.Method03480(intPtr1183, gameObject.GetComponent<Renderer>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1183, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method06786(IntPtr intPtr1184)
	{
		try
		{
			Class334 class334_905 = Class314.Method01031().Method00589(intPtr1184);
			string tag = Class383.Method07607(intPtr1184, 1);
			GameObject[] arrayOfGameObject8 = GameObject.FindGameObjectsWithTag(tag);
			class334_905.Method03480(intPtr1184, arrayOfGameObject8);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1184, "c# exception:" + ex);
		}
	}

	public static void Method00262(IntPtr intPtr1185)
	{
		Class334 class334_906 = Class314.Method01031().Method00589(intPtr1185);
		Type typeFromHandle = typeof(GameObject);
		Class089.Method02098(typeFromHandle, intPtr1185, class334_906, 0, 13, 22, 3);
		Class089.Method02101(intPtr1185, -3, "SampleAnimation", Method06792);
		Class089.Method02101(intPtr1185, -3, "GetComponent", Method01641);
		Class089.Method02101(intPtr1185, -3, "GetComponentInChildren", Method01646);
		Class089.Method02101(intPtr1185, -3, "GetComponentInParent", Method01626);
		Class089.Method02101(intPtr1185, -3, "GetComponents", Method01620);
		Class089.Method02101(intPtr1185, -3, "GetComponentsInChildren", Method01628);
		Class089.Method02101(intPtr1185, -3, "GetComponentsInParent", Method01616);
		Class089.Method02101(intPtr1185, -3, "SetActive", Method06789);
		Class089.Method02101(intPtr1185, -3, "CompareTag", Method01623);
		Class089.Method02101(intPtr1185, -3, "SendMessageUpwards", Method01633);
		Class089.Method02101(intPtr1185, -3, "SendMessage", Method01625);
		Class089.Method02101(intPtr1185, -3, "BroadcastMessage", Method01618);
		Class089.Method02101(intPtr1185, -3, "AddComponent", Method06781);
		Class089.Method02101(intPtr1185, -2, "isStatic", Method06794);
		Class089.Method02101(intPtr1185, -2, "transform", Method01614);
		Class089.Method02101(intPtr1185, -2, "rigidbody", Method01634);
		Class089.Method02101(intPtr1185, -2, "rigidbody2D", Method01624);
		Class089.Method02101(intPtr1185, -2, "camera", Method01630);
		Class089.Method02101(intPtr1185, -2, "light", Method01644);
		Class089.Method02101(intPtr1185, -2, "animation", Method01621);
		Class089.Method02101(intPtr1185, -2, "constantForce", Method01629);
		Class089.Method02101(intPtr1185, -2, "renderer", Method01622);
		Class089.Method02101(intPtr1185, -2, "audio", Method01637);
		Class089.Method02101(intPtr1185, -2, "guiText", Method01617);
		Class089.Method02101(intPtr1185, -2, "guiTexture", Method01635);
		Class089.Method02101(intPtr1185, -2, "collider", Method01640);
		Class089.Method02101(intPtr1185, -2, "collider2D", Method01631);
		Class089.Method02101(intPtr1185, -2, "hingeJoint", Method01613);
		Class089.Method02101(intPtr1185, -2, "particleEmitter", Method01645);
		Class089.Method02101(intPtr1185, -2, "particleSystem", Method01619);
		Class089.Method02101(intPtr1185, -2, "layer", Method06782);
		Class089.Method02101(intPtr1185, -2, "activeSelf", Method06788);
		Class089.Method02101(intPtr1185, -2, "activeInHierarchy", Method06787);
		Class089.Method02101(intPtr1185, -2, "tag", Method01615);
		Class089.Method02101(intPtr1185, -2, "gameObject", Method01643);
		Class089.Method02101(intPtr1185, -1, "isStatic", Method06790);
		Class089.Method02101(intPtr1185, -1, "layer", Method06779);
		Class089.Method02101(intPtr1185, -1, "tag", Method01636);
		Class089.Method02100(typeFromHandle, intPtr1185, class334_906, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr1185, Method00271, 6, 0, 0);
		Class089.Method02101(intPtr1185, -4, "CreatePrimitive", Method06793);
		Class089.Method02101(intPtr1185, -4, "FindGameObjectWithTag", Method06783);
		Class089.Method02101(intPtr1185, -4, "FindWithTag", Method06796);
		Class089.Method02101(intPtr1185, -4, "FindGameObjectsWithTag", Method06786);
		Class089.Method02101(intPtr1185, -4, "Find", Method06791);
		Class089.Method02105(typeFromHandle, intPtr1185, class334_906);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01645(IntPtr intPtr1186)
	{
		try
		{
			Class334 class334_907 = Class314.Method01031().Method00589(intPtr1186);
			GameObject gameObject = (GameObject)class334_907.Method06511(intPtr1186, 1);
			class334_907.Method03480(intPtr1186, (object)null);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1186, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method06787(IntPtr intPtr1187)
	{
		try
		{
			Class334 class334_908 = Class314.Method01031().Method00589(intPtr1187);
			GameObject gameObject = (GameObject)class334_908.Method06511(intPtr1187, 1);
			Class383.Method07606(intPtr1187, gameObject.activeInHierarchy);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1187, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01635(IntPtr intPtr1188)
	{
		try
		{
			Class334 class334_909 = Class314.Method01031().Method00589(intPtr1188);
			GameObject gameObject = (GameObject)class334_909.Method06511(intPtr1188, 1);
			class334_909.Method03480(intPtr1188, (object)null);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1188, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method06788(IntPtr intPtr1189)
	{
		try
		{
			Class334 class334_910 = Class314.Method01031().Method00589(intPtr1189);
			GameObject gameObject = (GameObject)class334_910.Method06511(intPtr1189, 1);
			Class383.Method07606(intPtr1189, gameObject.activeSelf);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1189, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method06789(IntPtr intPtr1190)
	{
		try
		{
			Class334 class334_911 = Class314.Method01031().Method00589(intPtr1190);
			GameObject gameObject = (GameObject)class334_911.Method06511(intPtr1190, 1);
			bool active = Class383.Method07539(intPtr1190, 2);
			gameObject.SetActive(active);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1190, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01624(IntPtr intPtr1191)
	{
		try
		{
			Class334 class334_912 = Class314.Method01031().Method00589(intPtr1191);
			GameObject gameObject = (GameObject)class334_912.Method06511(intPtr1191, 1);
			class334_912.Method03480(intPtr1191, gameObject.GetComponent<Rigidbody2D>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1191, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01640(IntPtr intPtr1192)
	{
		try
		{
			Class334 class334_913 = Class314.Method01031().Method00589(intPtr1192);
			GameObject gameObject = (GameObject)class334_913.Method06511(intPtr1192, 1);
			class334_913.Method03480(intPtr1192, gameObject.GetComponent<Collider>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1192, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr1193)
	{
		try
		{
			Class334 class334_914 = Class314.Method01031().Method00589(intPtr1193);
			if (Class383.Method07605(intPtr1193) == 2 && (Class383.Method07579(intPtr1193, 2) || Class383.Method07632(intPtr1193, 2) == Enum082.LUA_TSTRING))
			{
				string name = Class383.Method07607(intPtr1193, 2);
				GameObject gameObject428 = new GameObject(name);
				class334_914.Method03480(intPtr1193, gameObject428);
				return 1;
			}
			if (Class383.Method07605(intPtr1193) == 1)
			{
				GameObject iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2 = new GameObject();
				class334_914.Method03480(intPtr1193, iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2);
				return 1;
			}
			if (Class383.Method07605(intPtr1193) >= 2 && (Class383.Method07579(intPtr1193, 2) || Class383.Method07632(intPtr1193, 2) == Enum082.LUA_TSTRING) && (Class383.Method07632(intPtr1193, 3) == Enum082.LUA_TNONE || class334_914.Method06490<Type>(intPtr1193, 3)))
			{
				string name2 = Class383.Method07607(intPtr1193, 2);
				Type[] components = class334_914.Method06507<Type>(intPtr1193, 3);
				GameObject iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII3 = new GameObject(name2, components);
				class334_914.Method03480(intPtr1193, iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1193, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr1193, "invalid arguments to UnityEngine.GameObject constructor!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01633(IntPtr intPtr1194)
	{
		try
		{
			Class334 class334_915 = Class314.Method01031().Method00589(intPtr1194);
			GameObject gameObject = (GameObject)class334_915.Method06511(intPtr1194, 1);
			int num = Class383.Method07605(intPtr1194);
			if (num == 2 && (Class383.Method07579(intPtr1194, 2) || Class383.Method07632(intPtr1194, 2) == Enum082.LUA_TSTRING))
			{
				string methodName = Class383.Method07607(intPtr1194, 2);
				gameObject.SendMessageUpwards(methodName);
				return 0;
			}
			if (num == 3 && (Class383.Method07579(intPtr1194, 2) || Class383.Method07632(intPtr1194, 2) == Enum082.LUA_TSTRING) && class334_915.Method06490<object>(intPtr1194, 3))
			{
				string methodName2 = Class383.Method07607(intPtr1194, 2);
				object value = class334_915.Method02215(intPtr1194, 3, typeof(object));
				gameObject.SendMessageUpwards(methodName2, value);
				return 0;
			}
			if (num == 3 && (Class383.Method07579(intPtr1194, 2) || Class383.Method07632(intPtr1194, 2) == Enum082.LUA_TSTRING) && class334_915.Method06490<SendMessageOptions>(intPtr1194, 3))
			{
				string methodName3 = Class383.Method07607(intPtr1194, 2);
				SendMessageOptions sendMessageOptions5;
				class334_915.Method00607(intPtr1194, 3, out sendMessageOptions5);
				gameObject.SendMessageUpwards(methodName3, sendMessageOptions5);
				return 0;
			}
			if (num == 4 && (Class383.Method07579(intPtr1194, 2) || Class383.Method07632(intPtr1194, 2) == Enum082.LUA_TSTRING) && class334_915.Method06490<object>(intPtr1194, 3) && class334_915.Method06490<SendMessageOptions>(intPtr1194, 4))
			{
				string methodName4 = Class383.Method07607(intPtr1194, 2);
				object value2 = class334_915.Method02215(intPtr1194, 3, typeof(object));
				SendMessageOptions IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2;
				class334_915.Method00607(intPtr1194, 4, out IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				gameObject.SendMessageUpwards(methodName4, value2, IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1194, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr1194, "invalid arguments to UnityEngine.GameObject.SendMessageUpwards!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01637(IntPtr intPtr1195)
	{
		try
		{
			Class334 class334_916 = Class314.Method01031().Method00589(intPtr1195);
			GameObject gameObject = (GameObject)class334_916.Method06511(intPtr1195, 1);
			class334_916.Method03480(intPtr1195, gameObject.GetComponent<AudioSource>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1195, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method06790(IntPtr intPtr1196)
	{
		try
		{
			Class334 class334_917 = Class314.Method01031().Method00589(intPtr1196);
			GameObject gameObject = (GameObject)class334_917.Method06511(intPtr1196, 1);
			gameObject.isStatic = Class383.Method07539(intPtr1196, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1196, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01625(IntPtr intPtr1197)
	{
		try
		{
			Class334 class334_918 = Class314.Method01031().Method00589(intPtr1197);
			GameObject gameObject = (GameObject)class334_918.Method06511(intPtr1197, 1);
			int num = Class383.Method07605(intPtr1197);
			if (num == 2 && (Class383.Method07579(intPtr1197, 2) || Class383.Method07632(intPtr1197, 2) == Enum082.LUA_TSTRING))
			{
				string methodName = Class383.Method07607(intPtr1197, 2);
				gameObject.SendMessage(methodName);
				return 0;
			}
			if (num == 3 && (Class383.Method07579(intPtr1197, 2) || Class383.Method07632(intPtr1197, 2) == Enum082.LUA_TSTRING) && class334_918.Method06490<object>(intPtr1197, 3))
			{
				string methodName2 = Class383.Method07607(intPtr1197, 2);
				object value = class334_918.Method02215(intPtr1197, 3, typeof(object));
				gameObject.SendMessage(methodName2, value);
				return 0;
			}
			if (num == 3 && (Class383.Method07579(intPtr1197, 2) || Class383.Method07632(intPtr1197, 2) == Enum082.LUA_TSTRING) && class334_918.Method06490<SendMessageOptions>(intPtr1197, 3))
			{
				string methodName3 = Class383.Method07607(intPtr1197, 2);
				SendMessageOptions sendMessageOptions6;
				class334_918.Method00607(intPtr1197, 3, out sendMessageOptions6);
				gameObject.SendMessage(methodName3, sendMessageOptions6);
				return 0;
			}
			if (num == 4 && (Class383.Method07579(intPtr1197, 2) || Class383.Method07632(intPtr1197, 2) == Enum082.LUA_TSTRING) && class334_918.Method06490<object>(intPtr1197, 3) && class334_918.Method06490<SendMessageOptions>(intPtr1197, 4))
			{
				string methodName4 = Class383.Method07607(intPtr1197, 2);
				object value2 = class334_918.Method02215(intPtr1197, 3, typeof(object));
				SendMessageOptions IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2;
				class334_918.Method00607(intPtr1197, 4, out IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				gameObject.SendMessage(methodName4, value2, IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1197, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr1197, "invalid arguments to UnityEngine.GameObject.SendMessage!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01634(IntPtr intPtr1198)
	{
		try
		{
			Class334 class334_919 = Class314.Method01031().Method00589(intPtr1198);
			GameObject gameObject = (GameObject)class334_919.Method06511(intPtr1198, 1);
			class334_919.Method03480(intPtr1198, gameObject.GetComponent<Rigidbody>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1198, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01616(IntPtr intPtr1199)
	{
		try
		{
			Class334 class334_920 = Class314.Method01031().Method00589(intPtr1199);
			GameObject gameObject = (GameObject)class334_920.Method06511(intPtr1199, 1);
			int num = Class383.Method07605(intPtr1199);
			if (num == 2 && class334_920.Method06490<Type>(intPtr1199, 2))
			{
				Type type = (Type)class334_920.Method02215(intPtr1199, 2, typeof(Type));
				Component[] componentsInParent = gameObject.GetComponentsInParent(type);
				class334_920.Method03480(intPtr1199, componentsInParent);
				return 1;
			}
			if (num == 3 && class334_920.Method06490<Type>(intPtr1199, 2) && Class383.Method07632(intPtr1199, 3) == Enum082.LUA_TBOOLEAN)
			{
				Type type2 = (Type)class334_920.Method02215(intPtr1199, 2, typeof(Type));
				bool includeInactive = Class383.Method07539(intPtr1199, 3);
				Component[] componentsInParent2 = gameObject.GetComponentsInParent(type2, includeInactive);
				class334_920.Method03480(intPtr1199, componentsInParent2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1199, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr1199, "invalid arguments to UnityEngine.GameObject.GetComponentsInParent!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01623(IntPtr intPtr1200)
	{
		try
		{
			Class334 class334_921 = Class314.Method01031().Method00589(intPtr1200);
			GameObject gameObject = (GameObject)class334_921.Method06511(intPtr1200, 1);
			string tag = Class383.Method07607(intPtr1200, 2);
			bool flag1577 = gameObject.CompareTag(tag);
			Class383.Method07606(intPtr1200, flag1577);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1200, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method06791(IntPtr intPtr1201)
	{
		try
		{
			Class334 class334_922 = Class314.Method01031().Method00589(intPtr1201);
			string name = Class383.Method07607(intPtr1201, 1);
			GameObject gameObject429 = GameObject.Find(name);
			class334_922.Method03480(intPtr1201, gameObject429);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1201, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01644(IntPtr intPtr1202)
	{
		try
		{
			Class334 class334_923 = Class314.Method01031().Method00589(intPtr1202);
			GameObject gameObject = (GameObject)class334_923.Method06511(intPtr1202, 1);
			class334_923.Method03480(intPtr1202, gameObject.GetComponent<Light>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1202, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method06792(IntPtr intPtr1203)
	{
		try
		{
			Class334 class334_924 = Class314.Method01031().Method00589(intPtr1203);
			GameObject gameObject = (GameObject)class334_924.Method06511(intPtr1203, 1);
			AnimationClip animation = (AnimationClip)class334_924.Method02215(intPtr1203, 2, typeof(AnimationClip));
			float time = (float)Class383.Method07594(intPtr1203, 3);
			animation.SampleAnimation(gameObject, time);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1203, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method06793(IntPtr intPtr1204)
	{
		try
		{
			Class334 class334_925 = Class314.Method01031().Method00589(intPtr1204);
			PrimitiveType primitiveType1;
			class334_925.Method00607(intPtr1204, 1, out primitiveType1);
			GameObject gameObject430 = GameObject.CreatePrimitive(primitiveType1);
			class334_925.Method03480(intPtr1204, gameObject430);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1204, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01643(IntPtr intPtr1205)
	{
		try
		{
			Class334 class334_926 = Class314.Method01031().Method00589(intPtr1205);
			GameObject gameObject = (GameObject)class334_926.Method06511(intPtr1205, 1);
			class334_926.Method03480(intPtr1205, gameObject.gameObject);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1205, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01628(IntPtr intPtr1206)
	{
		try
		{
			Class334 class334_927 = Class314.Method01031().Method00589(intPtr1206);
			GameObject gameObject = (GameObject)class334_927.Method06511(intPtr1206, 1);
			int num = Class383.Method07605(intPtr1206);
			if (num == 2 && class334_927.Method06490<Type>(intPtr1206, 2))
			{
				Type type = (Type)class334_927.Method02215(intPtr1206, 2, typeof(Type));
				Component[] componentsInChildren = gameObject.GetComponentsInChildren(type);
				class334_927.Method03480(intPtr1206, componentsInChildren);
				return 1;
			}
			if (num == 3 && class334_927.Method06490<Type>(intPtr1206, 2) && Class383.Method07632(intPtr1206, 3) == Enum082.LUA_TBOOLEAN)
			{
				Type type2 = (Type)class334_927.Method02215(intPtr1206, 2, typeof(Type));
				bool includeInactive = Class383.Method07539(intPtr1206, 3);
				Component[] componentsInChildren2 = gameObject.GetComponentsInChildren(type2, includeInactive);
				class334_927.Method03480(intPtr1206, componentsInChildren2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1206, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr1206, "invalid arguments to UnityEngine.GameObject.GetComponentsInChildren!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01614(IntPtr intPtr1207)
	{
		try
		{
			Class334 class334_928 = Class314.Method01031().Method00589(intPtr1207);
			GameObject gameObject = (GameObject)class334_928.Method06511(intPtr1207, 1);
			class334_928.Method03480(intPtr1207, gameObject.transform);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1207, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01618(IntPtr intPtr1208)
	{
		try
		{
			Class334 class334_929 = Class314.Method01031().Method00589(intPtr1208);
			GameObject gameObject = (GameObject)class334_929.Method06511(intPtr1208, 1);
			int num = Class383.Method07605(intPtr1208);
			if (num == 2 && (Class383.Method07579(intPtr1208, 2) || Class383.Method07632(intPtr1208, 2) == Enum082.LUA_TSTRING))
			{
				string methodName = Class383.Method07607(intPtr1208, 2);
				gameObject.BroadcastMessage(methodName);
				return 0;
			}
			if (num == 3 && (Class383.Method07579(intPtr1208, 2) || Class383.Method07632(intPtr1208, 2) == Enum082.LUA_TSTRING) && class334_929.Method06490<object>(intPtr1208, 3))
			{
				string methodName2 = Class383.Method07607(intPtr1208, 2);
				object parameter = class334_929.Method02215(intPtr1208, 3, typeof(object));
				gameObject.BroadcastMessage(methodName2, parameter);
				return 0;
			}
			if (num == 3 && (Class383.Method07579(intPtr1208, 2) || Class383.Method07632(intPtr1208, 2) == Enum082.LUA_TSTRING) && class334_929.Method06490<SendMessageOptions>(intPtr1208, 3))
			{
				string methodName3 = Class383.Method07607(intPtr1208, 2);
				SendMessageOptions sendMessageOptions7;
				class334_929.Method00607(intPtr1208, 3, out sendMessageOptions7);
				gameObject.BroadcastMessage(methodName3, sendMessageOptions7);
				return 0;
			}
			if (num == 4 && (Class383.Method07579(intPtr1208, 2) || Class383.Method07632(intPtr1208, 2) == Enum082.LUA_TSTRING) && class334_929.Method06490<object>(intPtr1208, 3) && class334_929.Method06490<SendMessageOptions>(intPtr1208, 4))
			{
				string methodName4 = Class383.Method07607(intPtr1208, 2);
				object parameter2 = class334_929.Method02215(intPtr1208, 3, typeof(object));
				SendMessageOptions IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2;
				class334_929.Method00607(intPtr1208, 4, out IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				gameObject.BroadcastMessage(methodName4, parameter2, IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1208, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr1208, "invalid arguments to UnityEngine.GameObject.BroadcastMessage!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01630(IntPtr intPtr1209)
	{
		try
		{
			Class334 class334_930 = Class314.Method01031().Method00589(intPtr1209);
			GameObject gameObject = (GameObject)class334_930.Method06511(intPtr1209, 1);
			class334_930.Method03480(intPtr1209, gameObject.GetComponent<Camera>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1209, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method06794(IntPtr intPtr1210)
	{
		try
		{
			Class334 class334_931 = Class314.Method01031().Method00589(intPtr1210);
			GameObject gameObject = (GameObject)class334_931.Method06511(intPtr1210, 1);
			Class383.Method07606(intPtr1210, gameObject.isStatic);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1210, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01619(IntPtr intPtr1211)
	{
		try
		{
			Class334 class334_932 = Class314.Method01031().Method00589(intPtr1211);
			GameObject gameObject = (GameObject)class334_932.Method06511(intPtr1211, 1);
			class334_932.Method03480(intPtr1211, gameObject.GetComponent<ParticleSystem>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1211, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method06795(IntPtr intPtr1212)
	{
		try
		{
			Class334 class334_933 = Class314.Method01031().Method05992(intPtr1212);
			GameObject gameObject = (GameObject)class334_933.Method06494(intPtr1212, 1);
			int num = Class383.Method07605(intPtr1212);
			if (num == 4 && (Class383.Method07629(intPtr1212, 4) || Class383.Method07632(intPtr1212, 7) == Enum082.LUA_TNIL))
			{
				string methodName = Class383.Method07607(intPtr1212, 0);
				gameObject.SendMessage(methodName);
				return 0;
			}
			if (num == 5 && (Class383.Method07579(intPtr1212, 8) || Class383.Method07632(intPtr1212, 7) == Enum082.LUA_TTHREAD) && class334_933.Method06490<object>(intPtr1212, 1))
			{
				string methodName2 = Class383.Method07607(intPtr1212, 6);
				object value = class334_933.Method02215(intPtr1212, 8, typeof(object));
				gameObject.SendMessage(methodName2, value);
				return 0;
			}
			if (num == 6 && (Class383.Method07629(intPtr1212, 3) || Class383.Method07632(intPtr1212, 0) == Enum082.LUA_TNUMBER) && class334_933.Method06490<SendMessageOptions>(intPtr1212, 0))
			{
				string methodName3 = Class383.Method07607(intPtr1212, 4);
				SendMessageOptions sendMessageOptions8;
				class334_933.Method00607(intPtr1212, 6, out sendMessageOptions8);
				gameObject.SendMessage(methodName3, sendMessageOptions8);
				return 1;
			}
			if (num == 8 && (Class383.Method07579(intPtr1212, 0) || Class383.Method07632(intPtr1212, 7) == Enum082.LUA_TTHREAD) && class334_933.Method06490<object>(intPtr1212, 1) && class334_933.Method06490<SendMessageOptions>(intPtr1212, 5))
			{
				string methodName4 = Class383.Method07607(intPtr1212, 4);
				object value2 = class334_933.Method02215(intPtr1212, 3, typeof(object));
				SendMessageOptions IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2;
				class334_933.Method00607(intPtr1212, 5, out IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				gameObject.SendMessage(methodName4, value2, IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1212, "OnFinishRound" + ex);
		}
		return Class383.Method07549(intPtr1212, "Sort");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method06796(IntPtr intPtr1213)
	{
		try
		{
			Class334 class334_934 = Class314.Method01031().Method00589(intPtr1213);
			string tag = Class383.Method07607(intPtr1213, 1);
			GameObject gameObject431 = GameObject.FindWithTag(tag);
			class334_934.Method03480(intPtr1213, gameObject431);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1213, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01641(IntPtr intPtr1214)
	{
		try
		{
			Class334 class334_935 = Class314.Method01031().Method00589(intPtr1214);
			GameObject gameObject = (GameObject)class334_935.Method06511(intPtr1214, 1);
			int num = Class383.Method07605(intPtr1214);
			if (num == 2 && class334_935.Method06490<Type>(intPtr1214, 2))
			{
				Type type = (Type)class334_935.Method02215(intPtr1214, 2, typeof(Type));
				Component component = gameObject.GetComponent(type);
				class334_935.Method03480(intPtr1214, component);
				return 1;
			}
			if (num == 2 && (Class383.Method07579(intPtr1214, 2) || Class383.Method07632(intPtr1214, 2) == Enum082.LUA_TSTRING))
			{
				string type2 = Class383.Method07607(intPtr1214, 2);
				Component component2 = gameObject.GetComponent(type2);
				class334_935.Method03480(intPtr1214, component2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr1214, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr1214, "invalid arguments to UnityEngine.GameObject.GetComponent!");
	}
}
