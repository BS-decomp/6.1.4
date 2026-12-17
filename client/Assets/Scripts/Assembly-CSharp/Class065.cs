using System;
using System.Collections.Generic;
using UnityEngine;

public class Class065
{
	[Attribute002(typeof(Delegate029))]
	private static int Method01613(IntPtr intPtr173)
	{
		try
		{
			Class334 class334_161 = Class314.Method01031().Method00589(intPtr173);
			Component component = (Component)class334_161.Method06511(intPtr173, 1);
			class334_161.Method03480(intPtr173, component.GetComponent<HingeJoint>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr173, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01614(IntPtr intPtr174)
	{
		try
		{
			Class334 class334_162 = Class314.Method01031().Method00589(intPtr174);
			Component component = (Component)class334_162.Method06511(intPtr174, 1);
			class334_162.Method03480(intPtr174, component.transform);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr174, "c# exception:" + ex);
		}
		return 1;
	}

	public static void Method00262(IntPtr intPtr175)
	{
		Class334 class334_163 = Class314.Method01031().Method00589(intPtr175);
		Type typeFromHandle = typeof(Component);
		Class089.Method02098(typeFromHandle, intPtr175, class334_163, 0, 10, 18, 1);
		Class089.Method02101(intPtr175, -3, "GetComponent", Method01641);
		Class089.Method02101(intPtr175, -3, "GetComponentInChildren", Method01646);
		Class089.Method02101(intPtr175, -3, "GetComponentsInChildren", Method01628);
		Class089.Method02101(intPtr175, -3, "GetComponentInParent", Method01626);
		Class089.Method02101(intPtr175, -3, "GetComponentsInParent", Method01616);
		Class089.Method02101(intPtr175, -3, "GetComponents", Method01620);
		Class089.Method02101(intPtr175, -3, "CompareTag", Method01623);
		Class089.Method02101(intPtr175, -3, "SendMessageUpwards", Method01633);
		Class089.Method02101(intPtr175, -3, "SendMessage", Method01625);
		Class089.Method02101(intPtr175, -3, "BroadcastMessage", Method01618);
		Class089.Method02101(intPtr175, -2, "transform", Method01614);
		Class089.Method02101(intPtr175, -2, "rigidbody", Method01634);
		Class089.Method02101(intPtr175, -2, "rigidbody2D", Method01624);
		Class089.Method02101(intPtr175, -2, "camera", Method01630);
		Class089.Method02101(intPtr175, -2, "light", Method01644);
		Class089.Method02101(intPtr175, -2, "animation", Method01621);
		Class089.Method02101(intPtr175, -2, "constantForce", Method01629);
		Class089.Method02101(intPtr175, -2, "renderer", Method01622);
		Class089.Method02101(intPtr175, -2, "audio", Method01637);
		Class089.Method02101(intPtr175, -2, "guiText", Method01617);
		Class089.Method02101(intPtr175, -2, "guiTexture", Method01635);
		Class089.Method02101(intPtr175, -2, "collider", Method01640);
		Class089.Method02101(intPtr175, -2, "collider2D", Method01631);
		Class089.Method02101(intPtr175, -2, "hingeJoint", Method01613);
		Class089.Method02101(intPtr175, -2, "particleEmitter", Method01645);
		Class089.Method02101(intPtr175, -2, "particleSystem", Method01619);
		Class089.Method02101(intPtr175, -2, "gameObject", Method01643);
		Class089.Method02101(intPtr175, -2, "tag", Method01615);
		Class089.Method02101(intPtr175, -1, "tag", Method01636);
		Class089.Method02100(typeFromHandle, intPtr175, class334_163, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr175, Method00271, 1, 0, 0);
		Class089.Method02105(typeFromHandle, intPtr175, class334_163);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01615(IntPtr intPtr176)
	{
		try
		{
			Class334 class334_164 = Class314.Method01031().Method00589(intPtr176);
			Component component = (Component)class334_164.Method06511(intPtr176, 1);
			Class383.Method07555(intPtr176, component.tag);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr176, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01616(IntPtr intPtr177)
	{
		try
		{
			Class334 class334_165 = Class314.Method01031().Method00589(intPtr177);
			Component component = (Component)class334_165.Method06511(intPtr177, 1);
			int num = Class383.Method07605(intPtr177);
			if (num == 2 && class334_165.Method06490<Type>(intPtr177, 2))
			{
				Type t = (Type)class334_165.Method02215(intPtr177, 2, typeof(Type));
				Component[] componentsInParent = component.GetComponentsInParent(t);
				class334_165.Method03480(intPtr177, componentsInParent);
				return 1;
			}
			if (num == 3 && class334_165.Method06490<Type>(intPtr177, 2) && Class383.Method07632(intPtr177, 3) == Enum082.LUA_TBOOLEAN)
			{
				Type t2 = (Type)class334_165.Method02215(intPtr177, 2, typeof(Type));
				bool includeInactive = Class383.Method07539(intPtr177, 3);
				Component[] componentsInParent2 = component.GetComponentsInParent(t2, includeInactive);
				class334_165.Method03480(intPtr177, componentsInParent2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr177, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr177, "invalid arguments to UnityEngine.Component.GetComponentsInParent!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01617(IntPtr intPtr178)
	{
		try
		{
			Class334 class334_166 = Class314.Method01031().Method00589(intPtr178);
			Component component = (Component)class334_166.Method06511(intPtr178, 1);
			class334_166.Method03480(intPtr178, (object)null);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr178, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01618(IntPtr intPtr179)
	{
		try
		{
			Class334 class334_167 = Class314.Method01031().Method00589(intPtr179);
			Component component = (Component)class334_167.Method06511(intPtr179, 1);
			int num = Class383.Method07605(intPtr179);
			if (num == 2 && (Class383.Method07579(intPtr179, 2) || Class383.Method07632(intPtr179, 2) == Enum082.LUA_TSTRING))
			{
				string methodName = Class383.Method07607(intPtr179, 2);
				component.BroadcastMessage(methodName);
				return 0;
			}
			if (num == 3 && (Class383.Method07579(intPtr179, 2) || Class383.Method07632(intPtr179, 2) == Enum082.LUA_TSTRING) && class334_167.Method06490<object>(intPtr179, 3))
			{
				string methodName2 = Class383.Method07607(intPtr179, 2);
				object parameter = class334_167.Method02215(intPtr179, 3, typeof(object));
				component.BroadcastMessage(methodName2, parameter);
				return 0;
			}
			if (num == 3 && (Class383.Method07579(intPtr179, 2) || Class383.Method07632(intPtr179, 2) == Enum082.LUA_TSTRING) && class334_167.Method06490<SendMessageOptions>(intPtr179, 3))
			{
				string methodName3 = Class383.Method07607(intPtr179, 2);
				SendMessageOptions sendMessageOptions1;
				class334_167.Method00607(intPtr179, 3, out sendMessageOptions1);
				component.BroadcastMessage(methodName3, sendMessageOptions1);
				return 0;
			}
			if (num == 4 && (Class383.Method07579(intPtr179, 2) || Class383.Method07632(intPtr179, 2) == Enum082.LUA_TSTRING) && class334_167.Method06490<object>(intPtr179, 3) && class334_167.Method06490<SendMessageOptions>(intPtr179, 4))
			{
				string methodName4 = Class383.Method07607(intPtr179, 2);
				object parameter2 = class334_167.Method02215(intPtr179, 3, typeof(object));
				SendMessageOptions IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2;
				class334_167.Method00607(intPtr179, 4, out IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				component.BroadcastMessage(methodName4, parameter2, IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr179, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr179, "invalid arguments to UnityEngine.Component.BroadcastMessage!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01619(IntPtr intPtr180)
	{
		try
		{
			Class334 class334_168 = Class314.Method01031().Method00589(intPtr180);
			Component component = (Component)class334_168.Method06511(intPtr180, 1);
			class334_168.Method03480(intPtr180, component.GetComponent<ParticleSystem>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr180, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01620(IntPtr intPtr181)
	{
		try
		{
			Class334 class334_169 = Class314.Method01031().Method00589(intPtr181);
			Component component = (Component)class334_169.Method06511(intPtr181, 1);
			int num = Class383.Method07605(intPtr181);
			if (num == 2 && class334_169.Method06490<Type>(intPtr181, 2))
			{
				Type type = (Type)class334_169.Method02215(intPtr181, 2, typeof(Type));
				Component[] components = component.GetComponents(type);
				class334_169.Method03480(intPtr181, components);
				return 1;
			}
			if (num == 3 && class334_169.Method06490<Type>(intPtr181, 2) && class334_169.Method06490<List<Component>>(intPtr181, 3))
			{
				Type type2 = (Type)class334_169.Method02215(intPtr181, 2, typeof(Type));
				List<Component> results = (List<Component>)class334_169.Method02215(intPtr181, 3, typeof(List<Component>));
				component.GetComponents(type2, results);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr181, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr181, "invalid arguments to UnityEngine.Component.GetComponents!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01621(IntPtr intPtr182)
	{
		try
		{
			Class334 class334_170 = Class314.Method01031().Method00589(intPtr182);
			Component component = (Component)class334_170.Method06511(intPtr182, 1);
			class334_170.Method03480(intPtr182, component.GetComponent<Animation>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr182, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01622(IntPtr intPtr183)
	{
		try
		{
			Class334 class334_171 = Class314.Method01031().Method00589(intPtr183);
			Component component = (Component)class334_171.Method06511(intPtr183, 1);
			class334_171.Method03480(intPtr183, component.GetComponent<Renderer>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr183, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01623(IntPtr intPtr184)
	{
		try
		{
			Class334 class334_172 = Class314.Method01031().Method00589(intPtr184);
			Component component = (Component)class334_172.Method06511(intPtr184, 1);
			string tag = Class383.Method07607(intPtr184, 2);
			bool flag1485 = component.CompareTag(tag);
			Class383.Method07606(intPtr184, flag1485);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr184, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01624(IntPtr intPtr185)
	{
		try
		{
			Class334 class334_173 = Class314.Method01031().Method00589(intPtr185);
			Component component = (Component)class334_173.Method06511(intPtr185, 1);
			class334_173.Method03480(intPtr185, component.GetComponent<Rigidbody2D>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr185, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01625(IntPtr intPtr186)
	{
		try
		{
			Class334 class334_174 = Class314.Method01031().Method00589(intPtr186);
			Component component = (Component)class334_174.Method06511(intPtr186, 1);
			int num = Class383.Method07605(intPtr186);
			if (num == 2 && (Class383.Method07579(intPtr186, 2) || Class383.Method07632(intPtr186, 2) == Enum082.LUA_TSTRING))
			{
				string methodName = Class383.Method07607(intPtr186, 2);
				component.SendMessage(methodName);
				return 0;
			}
			if (num == 3 && (Class383.Method07579(intPtr186, 2) || Class383.Method07632(intPtr186, 2) == Enum082.LUA_TSTRING) && class334_174.Method06490<object>(intPtr186, 3))
			{
				string methodName2 = Class383.Method07607(intPtr186, 2);
				object value = class334_174.Method02215(intPtr186, 3, typeof(object));
				component.SendMessage(methodName2, value);
				return 0;
			}
			if (num == 3 && (Class383.Method07579(intPtr186, 2) || Class383.Method07632(intPtr186, 2) == Enum082.LUA_TSTRING) && class334_174.Method06490<SendMessageOptions>(intPtr186, 3))
			{
				string methodName3 = Class383.Method07607(intPtr186, 2);
				SendMessageOptions sendMessageOptions2;
				class334_174.Method00607(intPtr186, 3, out sendMessageOptions2);
				component.SendMessage(methodName3, sendMessageOptions2);
				return 0;
			}
			if (num == 4 && (Class383.Method07579(intPtr186, 2) || Class383.Method07632(intPtr186, 2) == Enum082.LUA_TSTRING) && class334_174.Method06490<object>(intPtr186, 3) && class334_174.Method06490<SendMessageOptions>(intPtr186, 4))
			{
				string methodName4 = Class383.Method07607(intPtr186, 2);
				object value2 = class334_174.Method02215(intPtr186, 3, typeof(object));
				SendMessageOptions IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2;
				class334_174.Method00607(intPtr186, 4, out IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				component.SendMessage(methodName4, value2, IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr186, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr186, "invalid arguments to UnityEngine.Component.SendMessage!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01626(IntPtr intPtr187)
	{
		try
		{
			Class334 class334_175 = Class314.Method01031().Method00589(intPtr187);
			Component component = (Component)class334_175.Method06511(intPtr187, 1);
			Type t = (Type)class334_175.Method02215(intPtr187, 2, typeof(Type));
			Component componentInParent = component.GetComponentInParent(t);
			class334_175.Method03480(intPtr187, componentInParent);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr187, "c# exception:" + ex);
		}
	}

	private static int Method01627(IntPtr intPtr188)
	{
		try
		{
			Class334 class334_176 = Class314.Method01031().Method05993(intPtr188);
			Component component = (Component)class334_176.Method06494(intPtr188, 0);
			Type t = (Type)class334_176.Method02215(intPtr188, 5, typeof(Type));
			Component componentInParent = component.GetComponentInParent(t);
			class334_176.Method03480(intPtr188, componentInParent);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr188, "Wrong number of fields for '" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01628(IntPtr intPtr189)
	{
		try
		{
			Class334 class334_177 = Class314.Method01031().Method00589(intPtr189);
			Component component = (Component)class334_177.Method06511(intPtr189, 1);
			int num = Class383.Method07605(intPtr189);
			if (num == 2 && class334_177.Method06490<Type>(intPtr189, 2))
			{
				Type t = (Type)class334_177.Method02215(intPtr189, 2, typeof(Type));
				Component[] componentsInChildren = component.GetComponentsInChildren(t);
				class334_177.Method03480(intPtr189, componentsInChildren);
				return 1;
			}
			if (num == 3 && class334_177.Method06490<Type>(intPtr189, 2) && Class383.Method07632(intPtr189, 3) == Enum082.LUA_TBOOLEAN)
			{
				Type t2 = (Type)class334_177.Method02215(intPtr189, 2, typeof(Type));
				bool includeInactive = Class383.Method07539(intPtr189, 3);
				Component[] componentsInChildren2 = component.GetComponentsInChildren(t2, includeInactive);
				class334_177.Method03480(intPtr189, componentsInChildren2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr189, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr189, "invalid arguments to UnityEngine.Component.GetComponentsInChildren!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01629(IntPtr intPtr190)
	{
		try
		{
			Class334 class334_178 = Class314.Method01031().Method00589(intPtr190);
			Component component = (Component)class334_178.Method06511(intPtr190, 1);
			class334_178.Method03480(intPtr190, component.GetComponent<ConstantForce>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr190, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01630(IntPtr intPtr191)
	{
		try
		{
			Class334 class334_179 = Class314.Method01031().Method00589(intPtr191);
			Component component = (Component)class334_179.Method06511(intPtr191, 1);
			class334_179.Method03480(intPtr191, component.GetComponent<Camera>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr191, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01631(IntPtr intPtr192)
	{
		try
		{
			Class334 class334_180 = Class314.Method01031().Method00589(intPtr192);
			Component component = (Component)class334_180.Method06511(intPtr192, 1);
			class334_180.Method03480(intPtr192, component.GetComponent<Collider2D>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr192, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method01632(IntPtr intPtr193)
	{
		try
		{
			Class334 class334_181 = Class314.Method01033().Method05993(intPtr193);
			if (Class383.Method07605(intPtr193) == 0)
			{
				Component component19 = new Component();
				class334_181.Method03480(intPtr193, component19);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr193, "Error" + ex);
		}
		return Class383.Method07549(intPtr193, "RewardedMoney");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr194)
	{
		try
		{
			Class334 class334_182 = Class314.Method01031().Method00589(intPtr194);
			if (Class383.Method07605(intPtr194) == 1)
			{
				Component component20 = new Component();
				class334_182.Method03480(intPtr194, component20);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr194, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr194, "invalid arguments to UnityEngine.Component constructor!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01633(IntPtr intPtr195)
	{
		try
		{
			Class334 class334_183 = Class314.Method01031().Method00589(intPtr195);
			Component component = (Component)class334_183.Method06511(intPtr195, 1);
			int num = Class383.Method07605(intPtr195);
			if (num == 2 && (Class383.Method07579(intPtr195, 2) || Class383.Method07632(intPtr195, 2) == Enum082.LUA_TSTRING))
			{
				string methodName = Class383.Method07607(intPtr195, 2);
				component.SendMessageUpwards(methodName);
				return 0;
			}
			if (num == 3 && (Class383.Method07579(intPtr195, 2) || Class383.Method07632(intPtr195, 2) == Enum082.LUA_TSTRING) && class334_183.Method06490<object>(intPtr195, 3))
			{
				string methodName2 = Class383.Method07607(intPtr195, 2);
				object value = class334_183.Method02215(intPtr195, 3, typeof(object));
				component.SendMessageUpwards(methodName2, value);
				return 0;
			}
			if (num == 3 && (Class383.Method07579(intPtr195, 2) || Class383.Method07632(intPtr195, 2) == Enum082.LUA_TSTRING) && class334_183.Method06490<SendMessageOptions>(intPtr195, 3))
			{
				string methodName3 = Class383.Method07607(intPtr195, 2);
				SendMessageOptions sendMessageOptions3;
				class334_183.Method00607(intPtr195, 3, out sendMessageOptions3);
				component.SendMessageUpwards(methodName3, sendMessageOptions3);
				return 0;
			}
			if (num == 4 && (Class383.Method07579(intPtr195, 2) || Class383.Method07632(intPtr195, 2) == Enum082.LUA_TSTRING) && class334_183.Method06490<object>(intPtr195, 3) && class334_183.Method06490<SendMessageOptions>(intPtr195, 4))
			{
				string methodName4 = Class383.Method07607(intPtr195, 2);
				object value2 = class334_183.Method02215(intPtr195, 3, typeof(object));
				SendMessageOptions IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2;
				class334_183.Method00607(intPtr195, 4, out IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				component.SendMessageUpwards(methodName4, value2, IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr195, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr195, "invalid arguments to UnityEngine.Component.SendMessageUpwards!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01634(IntPtr intPtr196)
	{
		try
		{
			Class334 class334_184 = Class314.Method01031().Method00589(intPtr196);
			Component component = (Component)class334_184.Method06511(intPtr196, 1);
			class334_184.Method03480(intPtr196, component.GetComponent<Rigidbody>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr196, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01635(IntPtr intPtr197)
	{
		try
		{
			Class334 class334_185 = Class314.Method01031().Method00589(intPtr197);
			Component component = (Component)class334_185.Method06511(intPtr197, 1);
			class334_185.Method03480(intPtr197, (object)null);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr197, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01636(IntPtr intPtr198)
	{
		try
		{
			Class334 class334_186 = Class314.Method01031().Method00589(intPtr198);
			Component component = (Component)class334_186.Method06511(intPtr198, 1);
			component.tag = Class383.Method07607(intPtr198, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr198, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01637(IntPtr intPtr199)
	{
		try
		{
			Class334 class334_187 = Class314.Method01031().Method00589(intPtr199);
			Component component = (Component)class334_187.Method06511(intPtr199, 1);
			class334_187.Method03480(intPtr199, component.GetComponent<AudioSource>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr199, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method01638(IntPtr intPtr200)
	{
		try
		{
			Class334 class334_188 = Class314.Method01033().Method00589(intPtr200);
			Component component = (Component)class334_188.Method06494(intPtr200, 1);
			class334_188.Method03480(intPtr200, (object)null);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr200, "invalid userdata for UnityEngine.Vector4" + ex);
		}
		return 0;
	}

	private static int Method01639(IntPtr intPtr201)
	{
		try
		{
			Class334 class334_189 = Class314.Method01033().Method00589(intPtr201);
			Component component = (Component)class334_189.Method06511(intPtr201, 1);
			class334_189.Method03480(intPtr201, (object)null);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr201, "Blue Win" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01640(IntPtr intPtr202)
	{
		try
		{
			Class334 class334_190 = Class314.Method01031().Method00589(intPtr202);
			Component component = (Component)class334_190.Method06511(intPtr202, 1);
			class334_190.Method03480(intPtr202, component.GetComponent<Collider>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr202, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01641(IntPtr intPtr203)
	{
		try
		{
			Class334 class334_191 = Class314.Method01031().Method00589(intPtr203);
			Component component = (Component)class334_191.Method06511(intPtr203, 1);
			int num = Class383.Method07605(intPtr203);
			if (num == 2 && class334_191.Method06490<Type>(intPtr203, 2))
			{
				Type type = (Type)class334_191.Method02215(intPtr203, 2, typeof(Type));
				Component component2 = component.GetComponent(type);
				class334_191.Method03480(intPtr203, component2);
				return 1;
			}
			if (num == 2 && (Class383.Method07579(intPtr203, 2) || Class383.Method07632(intPtr203, 2) == Enum082.LUA_TSTRING))
			{
				string type2 = Class383.Method07607(intPtr203, 2);
				Component component3 = component.GetComponent(type2);
				class334_191.Method03480(intPtr203, component3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr203, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr203, "invalid arguments to UnityEngine.Component.GetComponent!");
	}

	private static int Method01642(IntPtr intPtr204)
	{
		try
		{
			Class334 class334_192 = Class314.Method01031().Method05992(intPtr204);
			Component component = (Component)class334_192.Method06494(intPtr204, 1);
			Class383.Method07555(intPtr204, component.tag);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr204, "bP4SO7UBlIYhIg==" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01643(IntPtr intPtr205)
	{
		try
		{
			Class334 class334_193 = Class314.Method01031().Method00589(intPtr205);
			Component component = (Component)class334_193.Method06511(intPtr205, 1);
			class334_193.Method03480(intPtr205, component.gameObject);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr205, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01644(IntPtr intPtr206)
	{
		try
		{
			Class334 class334_194 = Class314.Method01031().Method00589(intPtr206);
			Component component = (Component)class334_194.Method06511(intPtr206, 1);
			class334_194.Method03480(intPtr206, component.GetComponent<Light>());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr206, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01645(IntPtr intPtr207)
	{
		try
		{
			Class334 class334_195 = Class314.Method01031().Method00589(intPtr207);
			Component component = (Component)class334_195.Method06511(intPtr207, 1);
			class334_195.Method03480(intPtr207, (object)null);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr207, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01646(IntPtr intPtr208)
	{
		try
		{
			Class334 class334_196 = Class314.Method01031().Method00589(intPtr208);
			Component component = (Component)class334_196.Method06511(intPtr208, 1);
			Type t = (Type)class334_196.Method02215(intPtr208, 2, typeof(Type));
			Component componentInChildren = component.GetComponentInChildren(t);
			class334_196.Method03480(intPtr208, componentInChildren);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr208, "c# exception:" + ex);
		}
	}

	private static int Method01647(IntPtr intPtr209)
	{
		try
		{
			Class334 class334_197 = Class314.Method01031().Method05993(intPtr209);
			Component component = (Component)class334_197.Method06511(intPtr209, 0);
			int num = Class383.Method07605(intPtr209);
			if (num == 6 && (Class383.Method07629(intPtr209, 6) || Class383.Method07632(intPtr209, 3) == Enum082.LUA_TSTRING))
			{
				string methodName = Class383.Method07607(intPtr209, 0);
				component.SendMessageUpwards(methodName);
				return 1;
			}
			if (num == 3 && (Class383.Method07579(intPtr209, 4) || Class383.Method07632(intPtr209, 8) == Enum082.LUA_TBOOLEAN) && class334_197.Method06490<object>(intPtr209, 0))
			{
				string methodName2 = Class383.Method07607(intPtr209, 5);
				object value = class334_197.Method02215(intPtr209, 7, typeof(object));
				component.SendMessageUpwards(methodName2, value);
				return 0;
			}
			if (num == 2 && (Class383.Method07579(intPtr209, 7) || Class383.Method07632(intPtr209, 3) == Enum082.LUA_TTABLE) && class334_197.Method06490<SendMessageOptions>(intPtr209, 8))
			{
				string methodName3 = Class383.Method07607(intPtr209, 5);
				SendMessageOptions sendMessageOptions4;
				class334_197.Method00607(intPtr209, 3, out sendMessageOptions4);
				component.SendMessageUpwards(methodName3, sendMessageOptions4);
				return 0;
			}
			if (num == 0 && (Class383.Method07579(intPtr209, 3) || Class383.Method07632(intPtr209, 6) == Enum082.LUA_TBOOLEAN) && class334_197.Method06490<object>(intPtr209, 4) && class334_197.Method06490<SendMessageOptions>(intPtr209, 6))
			{
				string methodName4 = Class383.Method07607(intPtr209, 6);
				object value2 = class334_197.Method02215(intPtr209, 8, typeof(object));
				SendMessageOptions IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2;
				class334_197.Method00607(intPtr209, 0, out IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				component.SendMessageUpwards(methodName4, value2, IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr209, "Session error" + ex);
		}
		return Class383.Method07549(intPtr209, "Language");
	}
}
