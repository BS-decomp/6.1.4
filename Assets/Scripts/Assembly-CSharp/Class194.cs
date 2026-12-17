using System;
using UnityEngine;

public class Class194
{
	public static void Method04027(IntPtr intPtr843)
	{
		Class334 class334_728 = Class314.Method01033().Method05993(intPtr843);
		Type typeFromHandle = typeof(TextAsset);
		Class089.Method02098(typeFromHandle, intPtr843, class334_728, 0, 1, 5, 1);
		Class089.Method02101(intPtr843, 99, "c# exception:", Method00971);
		Class089.Method02101(intPtr843, 5, "invalid arguments to right hand of + operator, need UnityEngine.Vector2!", Method03925);
		Class089.Method02101(intPtr843, -101, "c# exception:", Method04028);
		Class089.Method02100(typeFromHandle, intPtr843, class334_728, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr843, Method00271, 0, 1, 1);
		Class089.Method02105(typeFromHandle, intPtr843, class334_728);
	}

	private static int Method04028(IntPtr intPtr844)
	{
		try
		{
			Class334 class334_729 = Class314.Method01033().Method05993(intPtr844);
			TextAsset textAsset = (TextAsset)class334_729.Method06511(intPtr844, 0);
			Class383.Method07555(intPtr844, textAsset.bytes);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr844, "{not_found}" + ex);
		}
		return 0;
	}

	private static int Method01858(IntPtr intPtr845)
	{
		try
		{
			Class334 class334_730 = Class314.Method01033().Method05993(intPtr845);
			TextAsset textAsset = (TextAsset)class334_730.Method06494(intPtr845, 1);
			string text2037 = textAsset.ToString();
			Class383.Method07555(intPtr845, text2037);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr845, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00971(IntPtr intPtr846)
	{
		try
		{
			Class334 class334_731 = Class314.Method01031().Method00589(intPtr846);
			TextAsset textAsset = (TextAsset)class334_731.Method06511(intPtr846, 1);
			string text2038 = textAsset.ToString();
			Class383.Method07555(intPtr846, text2038);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr846, "c# exception:" + ex);
		}
	}

	public static void Method00262(IntPtr intPtr847)
	{
		Class334 class334_732 = Class314.Method01031().Method00589(intPtr847);
		Type typeFromHandle = typeof(TextAsset);
		Class089.Method02098(typeFromHandle, intPtr847, class334_732, 0, 1, 2, 0);
		Class089.Method02101(intPtr847, -3, "ToString", Method00971);
		Class089.Method02101(intPtr847, -2, "text", Method03925);
		Class089.Method02101(intPtr847, -2, "bytes", Method03920);
		Class089.Method02100(typeFromHandle, intPtr847, class334_732, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr847, Method00271, 1, 0, 0);
		Class089.Method02105(typeFromHandle, intPtr847, class334_732);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr848)
	{
		try
		{
			Class334 class334_733 = Class314.Method01031().Method00589(intPtr848);
			if (Class383.Method07605(intPtr848) == 1)
			{
				TextAsset textAsset14 = new TextAsset();
				class334_733.Method03480(intPtr848, textAsset14);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr848, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr848, "invalid arguments to UnityEngine.TextAsset constructor!");
	}

	private static int Method01853(IntPtr intPtr849)
	{
		try
		{
			Class334 class334_734 = Class314.Method01033().Method05993(intPtr849);
			TextAsset textAsset = (TextAsset)class334_734.Method06494(intPtr849, 1);
			string text2039 = textAsset.ToString();
			Class383.Method07555(intPtr849, text2039);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr849, "PlayerSounds.Play" + ex);
		}
	}

	public static void Method04029(IntPtr intPtr850)
	{
		Class334 class334_735 = Class314.Method01033().Method05993(intPtr850);
		Type typeFromHandle = typeof(TextAsset);
		Class089.Method02098(typeFromHandle, intPtr850, class334_735, 0, 0, 8, 1);
		Class089.Method02101(intPtr850, 85, "<NOTE: Type '", Method01858);
		Class089.Method02101(intPtr850, -79, "emissionRate", Method03925);
		Class089.Method02101(intPtr850, -27, "LuaIndexs", Method04030);
		Class089.Method02100(typeFromHandle, intPtr850, class334_735, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr850, Method00271, 1, 0, 0);
		Class089.Method02105(typeFromHandle, intPtr850, class334_735);
	}

	private static int Method04030(IntPtr intPtr851)
	{
		try
		{
			Class334 class334_736 = Class314.Method01031().Method05993(intPtr851);
			TextAsset textAsset = (TextAsset)class334_736.Method06511(intPtr851, 0);
			Class383.Method07555(intPtr851, textAsset.bytes);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr851, "D2" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03925(IntPtr intPtr852)
	{
		try
		{
			Class334 class334_737 = Class314.Method01031().Method00589(intPtr852);
			TextAsset textAsset = (TextAsset)class334_737.Method06511(intPtr852, 1);
			Class383.Method07555(intPtr852, textAsset.text);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr852, "c# exception:" + ex);
		}
		return 1;
	}

	public static void Method04031(IntPtr intPtr853)
	{
		Class334 class334_738 = Class314.Method01031().Method05992(intPtr853);
		Type typeFromHandle = typeof(TextAsset);
		Class089.Method02098(typeFromHandle, intPtr853, class334_738, 1, 1, 5, 1);
		Class089.Method02101(intPtr853, -105, "function :", Method00971);
		Class089.Method02101(intPtr853, 15, "error loading module {0} from streamingAssetsPath, {1}", Method03925);
		Class089.Method02101(intPtr853, 59, "PlainExtension", Method03920);
		Class089.Method02100(typeFromHandle, intPtr853, class334_738, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr853, Method00271, 0, 1, 0);
		Class089.Method02105(typeFromHandle, intPtr853, class334_738);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03920(IntPtr intPtr854)
	{
		try
		{
			Class334 class334_739 = Class314.Method01031().Method00589(intPtr854);
			TextAsset textAsset = (TextAsset)class334_739.Method06511(intPtr854, 1);
			Class383.Method07555(intPtr854, textAsset.bytes);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr854, "c# exception:" + ex);
		}
		return 1;
	}
}
