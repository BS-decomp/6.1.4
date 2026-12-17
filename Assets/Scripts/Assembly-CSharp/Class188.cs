using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class Class188
{
	private static int Method03919(IntPtr intPtr810)
	{
		try
		{
			Class334 class334_695 = Class314.Method01033().Method05993(intPtr810);
			WWW wWW = (WWW)class334_695.Method06494(intPtr810, 0);
			wWW.Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr810, "S/AINP8GgZsuag==" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03920(IntPtr intPtr811)
	{
		try
		{
			Class334 class334_696 = Class314.Method01031().Method00589(intPtr811);
			WWW wWW = (WWW)class334_696.Method06511(intPtr811, 1);
			Class383.Method07555(intPtr811, wWW.bytes);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr811, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03921(IntPtr intPtr812)
	{
		try
		{
			Class334 class334_697 = Class314.Method01031().Method00589(intPtr812);
			WWW wWW = (WWW)class334_697.Method06511(intPtr812, 1);
			Class383.Method07512(intPtr812, wWW.progress);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr812, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03922(IntPtr intPtr813)
	{
		try
		{
			Class334 class334_698 = Class314.Method01031().Method00589(intPtr813);
			WWW wWW = (WWW)class334_698.Method06511(intPtr813, 1);
			string url = Class383.Method07607(intPtr813, 2);
			byte[] postData = Class383.Method07500(intPtr813, 3);
			string[] iHeaders = (string[])class334_698.Method02215(intPtr813, 4, typeof(string[]));
			// WWW.InitWWW removed in Unity 5.
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr813, "c# exception:" + ex);
		}
	}

	public static void Method00262(IntPtr intPtr814)
	{
		Class334 class334_699 = Class314.Method01031().Method00589(intPtr814);
		Type typeFromHandle = typeof(WWW);
		Class089.Method02098(typeFromHandle, intPtr814, class334_699, 0, 6, 15, 1);
		Class089.Method02101(intPtr814, -3, "Dispose", Method03933);
		Class089.Method02101(intPtr814, -3, "InitWWW", Method03922);
		Class089.Method02101(intPtr814, -3, "GetAudioClip", Method03932);
		Class089.Method02101(intPtr814, -3, "GetAudioClipCompressed", Method03931);
		Class089.Method02101(intPtr814, -3, "LoadImageIntoTexture", Method03935);
		Class089.Method02101(intPtr814, -3, "LoadUnityWeb", Method03926);
		Class089.Method02101(intPtr814, -2, "responseHeaders", Method03948);
		Class089.Method02101(intPtr814, -2, "text", Method03925);
		Class089.Method02101(intPtr814, -2, "bytes", Method03920);
		Class089.Method02101(intPtr814, -2, "size", Method00957);
		Class089.Method02101(intPtr814, -2, "error", Method03946);
		Class089.Method02101(intPtr814, -2, "texture", Method03942);
		Class089.Method02101(intPtr814, -2, "textureNonReadable", Method03938);
		Class089.Method02101(intPtr814, -2, "audioClip", Method03934);
		Class089.Method02101(intPtr814, -2, "isDone", Method03947);
		Class089.Method02101(intPtr814, -2, "progress", Method03921);
		Class089.Method02101(intPtr814, -2, "uploadProgress", Method03941);
		Class089.Method02101(intPtr814, -2, "bytesDownloaded", Method03940);
		Class089.Method02101(intPtr814, -2, "url", Method03924);
		Class089.Method02101(intPtr814, -2, "assetBundle", Method03944);
		Class089.Method02101(intPtr814, -2, "threadPriority", Method03937);
		Class089.Method02101(intPtr814, -1, "threadPriority", Method03928);
		Class089.Method02100(typeFromHandle, intPtr814, class334_699, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr814, Method00271, 4, 0, 0);
		Class089.Method02101(intPtr814, -4, "EscapeURL", Method03945);
		Class089.Method02101(intPtr814, -4, "UnEscapeURL", Method03923);
		Class089.Method02101(intPtr814, -4, "LoadFromCacheOrDownload", Method03939);
		Class089.Method02105(typeFromHandle, intPtr814, class334_699);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03923(IntPtr intPtr815)
	{
		try
		{
			Class334 class334_700 = Class314.Method01031().Method00589(intPtr815);
			int num = Class383.Method07605(intPtr815);
			if (num == 1 && (Class383.Method07579(intPtr815, 1) || Class383.Method07632(intPtr815, 1) == Enum082.LUA_TSTRING))
			{
				string s = Class383.Method07607(intPtr815, 1);
				string text2034 = WWW.UnEscapeURL(s);
				Class383.Method07555(intPtr815, text2034);
				return 1;
			}
			if (num == 2 && (Class383.Method07579(intPtr815, 1) || Class383.Method07632(intPtr815, 1) == Enum082.LUA_TSTRING) && class334_700.Method06490<Encoding>(intPtr815, 2))
			{
				string s2 = Class383.Method07607(intPtr815, 1);
				Encoding e = (Encoding)class334_700.Method02215(intPtr815, 2, typeof(Encoding));
				string jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2 = WWW.UnEscapeURL(s2, e);
				Class383.Method07555(intPtr815, jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr815, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr815, "invalid arguments to UnityEngine.WWW.UnEscapeURL!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03924(IntPtr intPtr816)
	{
		try
		{
			Class334 class334_701 = Class314.Method01031().Method00589(intPtr816);
			WWW wWW = (WWW)class334_701.Method06511(intPtr816, 1);
			Class383.Method07555(intPtr816, wWW.url);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr816, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03925(IntPtr intPtr817)
	{
		try
		{
			Class334 class334_702 = Class314.Method01031().Method00589(intPtr817);
			WWW wWW = (WWW)class334_702.Method06511(intPtr817, 1);
			Class383.Method07555(intPtr817, wWW.text);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr817, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03926(IntPtr intPtr818)
	{
		try
		{
			Class334 class334_703 = Class314.Method01031().Method00589(intPtr818);
			WWW wWW = (WWW)class334_703.Method06511(intPtr818, 1);
			// WWW.LoadUnityWeb removed in Unity 5.
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr818, "c# exception:" + ex);
		}
	}

	private static int Method03927(IntPtr intPtr819)
	{
		try
		{
			Class334 class334_704 = Class314.Method01033().Method05993(intPtr819);
			int num = Class383.Method07605(intPtr819);
			if (num == 0 && (Class383.Method07629(intPtr819, 1) || Class383.Method07632(intPtr819, 0) == Enum082.LUA_TLIGHTUSERDATA))
			{
				string s = Class383.Method07607(intPtr819, 0);
				string text2035 = WWW.UnEscapeURL(s);
				Class383.Method07555(intPtr819, text2035);
				return 0;
			}
			if (num == 6 && (Class383.Method07579(intPtr819, 1) || Class383.Method07632(intPtr819, 1) == Enum082.LUA_TUSERDATA) && class334_704.Method06490<Encoding>(intPtr819, 3))
			{
				string s2 = Class383.Method07607(intPtr819, 0);
				Encoding e = (Encoding)class334_704.Method02215(intPtr819, 7, typeof(Encoding));
				string jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2 = WWW.UnEscapeURL(s2, e);
				Class383.Method07555(intPtr819, jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr819, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr819, "price_amount_micros");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03928(IntPtr intPtr820)
	{
		try
		{
			Class334 class334_705 = Class314.Method01031().Method00589(intPtr820);
			WWW wWW = (WWW)class334_705.Method06511(intPtr820, 1);
			ThreadPriority threadPriority1;
			class334_705.Method00607(intPtr820, 2, out threadPriority1);
			wWW.threadPriority = threadPriority1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr820, "c# exception:" + ex);
		}
		return 0;
	}

	private static int Method03929(IntPtr intPtr821)
	{
		try
		{
			Class334 class334_706 = Class314.Method01033().Method00589(intPtr821);
			WWW wWW = (WWW)class334_706.Method06511(intPtr821, 1);
			// WWW.LoadUnityWeb removed in Unity 5.
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr821, "RA" + ex);
		}
	}

	private static int Method03930(IntPtr intPtr822)
	{
		try
		{
			Class334 class334_707 = Class314.Method01033().Method00589(intPtr822);
			int num = Class383.Method07605(intPtr822);
			if (num == 0 && (Class383.Method07629(intPtr822, 1) || Class383.Method07632(intPtr822, 0) == Enum082.LUA_TNIL) && Class383.Method07632(intPtr822, 5) == Enum082.LUA_TBOOLEAN)
			{
				string url = Class383.Method07607(intPtr822, 1);
				int version = Class383.Method07515(intPtr822, 0);
				WWW wWW9 = WWW.LoadFromCacheOrDownload(url, version);
				class334_707.Method03480(intPtr822, wWW9);
				return 0;
			}
			if (num == 5 && (Class383.Method07629(intPtr822, 0) || Class383.Method07632(intPtr822, 1) == Enum082.LUA_TSTRING) && Class383.Method07632(intPtr822, 4) == Enum082.LUA_TUSERDATA && Class383.Method07632(intPtr822, 0) == Enum082.LUA_TTABLE)
			{
				string url2 = Class383.Method07607(intPtr822, 0);
				int version2 = Class383.Method07515(intPtr822, 3);
				uint crc = Class383.Method07608(intPtr822, 2);
				WWW iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2 = WWW.LoadFromCacheOrDownload(url2, version2, crc);
				class334_707.Method03480(intPtr822, iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr822, "KillPlayer" + ex);
		}
		return Class383.Method07549(intPtr822, "originalJson");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03931(IntPtr intPtr823)
	{
		try
		{
			Class334 class334_708 = Class314.Method01031().Method00589(intPtr823);
			WWW wWW = (WWW)class334_708.Method06511(intPtr823, 1);
			int num = Class383.Method07605(intPtr823);
			switch (num)
			{
			case 1:
			{
				AudioClip audioClipCompressed2 = wWW.GetAudioClipCompressed();
				class334_708.Method03480(intPtr823, audioClipCompressed2);
				return 1;
			}
			case 2:
				if (Class383.Method07632(intPtr823, 2) == Enum082.LUA_TBOOLEAN)
				{
					bool threeD = Class383.Method07539(intPtr823, 2);
					AudioClip audioClipCompressed = wWW.GetAudioClipCompressed(threeD);
					class334_708.Method03480(intPtr823, audioClipCompressed);
					return 1;
				}
				break;
			}
			if (num == 3 && Class383.Method07632(intPtr823, 2) == Enum082.LUA_TBOOLEAN && class334_708.Method06490<AudioType>(intPtr823, 3))
			{
				bool threeD2 = Class383.Method07539(intPtr823, 2);
				AudioType audioType1;
				class334_708.Method00607(intPtr823, 3, out audioType1);
				AudioClip audioClipCompressed3 = wWW.GetAudioClipCompressed(threeD2, audioType1);
				class334_708.Method03480(intPtr823, audioClipCompressed3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr823, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr823, "invalid arguments to UnityEngine.WWW.GetAudioClipCompressed!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03932(IntPtr intPtr824)
	{
		try
		{
			Class334 class334_709 = Class314.Method01031().Method00589(intPtr824);
			WWW wWW = (WWW)class334_709.Method06511(intPtr824, 1);
			int num = Class383.Method07605(intPtr824);
			if (num == 2 && Class383.Method07632(intPtr824, 2) == Enum082.LUA_TBOOLEAN)
			{
				bool threeD = Class383.Method07539(intPtr824, 2);
				AudioClip audioClip = wWW.GetAudioClip(threeD);
				class334_709.Method03480(intPtr824, audioClip);
				return 1;
			}
			if (num == 3 && Class383.Method07632(intPtr824, 2) == Enum082.LUA_TBOOLEAN && Class383.Method07632(intPtr824, 3) == Enum082.LUA_TBOOLEAN)
			{
				bool threeD2 = Class383.Method07539(intPtr824, 2);
				bool stream = Class383.Method07539(intPtr824, 3);
				AudioClip audioClip2 = wWW.GetAudioClip(threeD2, stream);
				class334_709.Method03480(intPtr824, audioClip2);
				return 1;
			}
			if (num == 4 && Class383.Method07632(intPtr824, 2) == Enum082.LUA_TBOOLEAN && Class383.Method07632(intPtr824, 3) == Enum082.LUA_TBOOLEAN && class334_709.Method06490<AudioType>(intPtr824, 4))
			{
				bool threeD3 = Class383.Method07539(intPtr824, 2);
				bool stream2 = Class383.Method07539(intPtr824, 3);
				AudioType audioType2;
				class334_709.Method00607(intPtr824, 4, out audioType2);
				AudioClip audioClip3 = wWW.GetAudioClip(threeD3, stream2, audioType2);
				class334_709.Method03480(intPtr824, audioClip3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr824, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr824, "invalid arguments to UnityEngine.WWW.GetAudioClip!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03933(IntPtr intPtr825)
	{
		try
		{
			Class334 class334_710 = Class314.Method01031().Method00589(intPtr825);
			WWW wWW = (WWW)class334_710.Method06511(intPtr825, 1);
			wWW.Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr825, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03934(IntPtr intPtr826)
	{
		try
		{
			Class334 class334_711 = Class314.Method01031().Method00589(intPtr826);
			WWW wWW = (WWW)class334_711.Method06511(intPtr826, 1);
			class334_711.Method03480(intPtr826, wWW.GetAudioClip());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr826, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03935(IntPtr intPtr827)
	{
		try
		{
			Class334 class334_712 = Class314.Method01031().Method00589(intPtr827);
			WWW wWW = (WWW)class334_712.Method06511(intPtr827, 1);
			Texture2D tex = (Texture2D)class334_712.Method02215(intPtr827, 2, typeof(Texture2D));
			wWW.LoadImageIntoTexture(tex);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr827, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00957(IntPtr intPtr828)
	{
		try
		{
			Class334 class334_713 = Class314.Method01031().Method00589(intPtr828);
			WWW wWW = (WWW)class334_713.Method06511(intPtr828, 1);
			Class383.Method07616(intPtr828, wWW.size);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr828, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method03936(IntPtr intPtr829)
	{
		try
		{
			Class334 class334_714 = Class314.Method01031().Method00589(intPtr829);
			WWW wWW = (WWW)class334_714.Method06511(intPtr829, 1);
			class334_714.Method03480(intPtr829, wWW.threadPriority);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr829, " (SoftClip)" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03937(IntPtr intPtr830)
	{
		try
		{
			Class334 class334_715 = Class314.Method01031().Method00589(intPtr830);
			WWW wWW = (WWW)class334_715.Method06511(intPtr830, 1);
			class334_715.Method03480(intPtr830, wWW.threadPriority);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr830, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03938(IntPtr intPtr831)
	{
		try
		{
			Class334 class334_716 = Class314.Method01031().Method00589(intPtr831);
			WWW wWW = (WWW)class334_716.Method06511(intPtr831, 1);
			class334_716.Method03480(intPtr831, wWW.textureNonReadable);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr831, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03939(IntPtr intPtr832)
	{
		try
		{
			Class334 class334_717 = Class314.Method01031().Method00589(intPtr832);
			int num = Class383.Method07605(intPtr832);
			if (num == 2 && (Class383.Method07579(intPtr832, 1) || Class383.Method07632(intPtr832, 1) == Enum082.LUA_TSTRING) && Class383.Method07632(intPtr832, 2) == Enum082.LUA_TNUMBER)
			{
				string url = Class383.Method07607(intPtr832, 1);
				int version = Class383.Method07515(intPtr832, 2);
				WWW wWW10 = WWW.LoadFromCacheOrDownload(url, version);
				class334_717.Method03480(intPtr832, wWW10);
				return 1;
			}
			if (num == 3 && (Class383.Method07579(intPtr832, 1) || Class383.Method07632(intPtr832, 1) == Enum082.LUA_TSTRING) && Class383.Method07632(intPtr832, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr832, 3) == Enum082.LUA_TNUMBER)
			{
				string url2 = Class383.Method07607(intPtr832, 1);
				int version2 = Class383.Method07515(intPtr832, 2);
				uint crc = Class383.Method07608(intPtr832, 3);
				WWW iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2 = WWW.LoadFromCacheOrDownload(url2, version2, crc);
				class334_717.Method03480(intPtr832, iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr832, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr832, "invalid arguments to UnityEngine.WWW.LoadFromCacheOrDownload!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03940(IntPtr intPtr833)
	{
		try
		{
			Class334 class334_718 = Class314.Method01031().Method00589(intPtr833);
			WWW wWW = (WWW)class334_718.Method06511(intPtr833, 1);
			Class383.Method07616(intPtr833, wWW.bytesDownloaded);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr833, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03941(IntPtr intPtr834)
	{
		try
		{
			Class334 class334_719 = Class314.Method01031().Method00589(intPtr834);
			WWW wWW = (WWW)class334_719.Method06511(intPtr834, 1);
			Class383.Method07512(intPtr834, wWW.uploadProgress);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr834, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03942(IntPtr intPtr835)
	{
		try
		{
			Class334 class334_720 = Class314.Method01031().Method00589(intPtr835);
			WWW wWW = (WWW)class334_720.Method06511(intPtr835, 1);
			class334_720.Method03480(intPtr835, wWW.texture);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr835, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method03943(IntPtr intPtr836)
	{
		try
		{
			Class334 class334_721 = Class314.Method01031().Method05993(intPtr836);
			WWW wWW = (WWW)class334_721.Method06494(intPtr836, 0);
			class334_721.Method03480(intPtr836, wWW.textureNonReadable);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr836, "f2" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03944(IntPtr intPtr837)
	{
		try
		{
			Class334 class334_722 = Class314.Method01031().Method00589(intPtr837);
			WWW wWW = (WWW)class334_722.Method06511(intPtr837, 1);
			class334_722.Method03480(intPtr837, wWW.assetBundle);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr837, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03945(IntPtr intPtr838)
	{
		try
		{
			Class334 class334_723 = Class314.Method01031().Method00589(intPtr838);
			int num = Class383.Method07605(intPtr838);
			if (num == 1 && (Class383.Method07579(intPtr838, 1) || Class383.Method07632(intPtr838, 1) == Enum082.LUA_TSTRING))
			{
				string s = Class383.Method07607(intPtr838, 1);
				string text2036 = WWW.EscapeURL(s);
				Class383.Method07555(intPtr838, text2036);
				return 1;
			}
			if (num == 2 && (Class383.Method07579(intPtr838, 1) || Class383.Method07632(intPtr838, 1) == Enum082.LUA_TSTRING) && class334_723.Method06490<Encoding>(intPtr838, 2))
			{
				string s2 = Class383.Method07607(intPtr838, 1);
				Encoding e = (Encoding)class334_723.Method02215(intPtr838, 2, typeof(Encoding));
				string jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2 = WWW.EscapeURL(s2, e);
				Class383.Method07555(intPtr838, jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr838, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr838, "invalid arguments to UnityEngine.WWW.EscapeURL!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03946(IntPtr intPtr839)
	{
		try
		{
			Class334 class334_724 = Class314.Method01031().Method00589(intPtr839);
			WWW wWW = (WWW)class334_724.Method06511(intPtr839, 1);
			Class383.Method07555(intPtr839, wWW.error);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr839, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr840)
	{
		try
		{
			Class334 class334_725 = Class314.Method01031().Method00589(intPtr840);
			if (Class383.Method07605(intPtr840) == 2 && (Class383.Method07579(intPtr840, 2) || Class383.Method07632(intPtr840, 2) == Enum082.LUA_TSTRING))
			{
				string url = Class383.Method07607(intPtr840, 2);
				WWW wWW11 = new WWW(url);
				class334_725.Method03480(intPtr840, wWW11);
				return 1;
			}
			if (Class383.Method07605(intPtr840) == 3 && (Class383.Method07579(intPtr840, 2) || Class383.Method07632(intPtr840, 2) == Enum082.LUA_TSTRING) && class334_725.Method06490<WWWForm>(intPtr840, 3))
			{
				string url2 = Class383.Method07607(intPtr840, 2);
				WWWForm form = (WWWForm)class334_725.Method02215(intPtr840, 3, typeof(WWWForm));
				WWW iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2 = new WWW(url2, form);
				class334_725.Method03480(intPtr840, iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2);
				return 1;
			}
			if (Class383.Method07605(intPtr840) == 3 && (Class383.Method07579(intPtr840, 2) || Class383.Method07632(intPtr840, 2) == Enum082.LUA_TSTRING) && (Class383.Method07579(intPtr840, 3) || Class383.Method07632(intPtr840, 3) == Enum082.LUA_TSTRING))
			{
				string url3 = Class383.Method07607(intPtr840, 2);
				byte[] postData = Class383.Method07500(intPtr840, 3);
				WWW iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII3 = new WWW(url3, postData);
				class334_725.Method03480(intPtr840, iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII3);
				return 1;
			}
			if (Class383.Method07605(intPtr840) == 4 && (Class383.Method07579(intPtr840, 2) || Class383.Method07632(intPtr840, 2) == Enum082.LUA_TSTRING) && (Class383.Method07579(intPtr840, 3) || Class383.Method07632(intPtr840, 3) == Enum082.LUA_TSTRING) && class334_725.Method06490<Dictionary<string, string>>(intPtr840, 4))
			{
				string url4 = Class383.Method07607(intPtr840, 2);
				byte[] postData2 = Class383.Method07500(intPtr840, 3);
				Dictionary<string, string> headers = (Dictionary<string, string>)class334_725.Method02215(intPtr840, 4, typeof(Dictionary<string, string>));
				WWW iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII4 = new WWW(url4, postData2, headers);
				class334_725.Method03480(intPtr840, iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr840, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr840, "invalid arguments to UnityEngine.WWW constructor!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03947(IntPtr intPtr841)
	{
		try
		{
			Class334 class334_726 = Class314.Method01031().Method00589(intPtr841);
			WWW wWW = (WWW)class334_726.Method06511(intPtr841, 1);
			Class383.Method07606(intPtr841, wWW.isDone);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr841, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03948(IntPtr intPtr842)
	{
		try
		{
			Class334 class334_727 = Class314.Method01031().Method00589(intPtr842);
			WWW wWW = (WWW)class334_727.Method06511(intPtr842, 1);
			class334_727.Method03480(intPtr842, wWW.responseHeaders);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr842, "c# exception:" + ex);
		}
		return 1;
	}
}
