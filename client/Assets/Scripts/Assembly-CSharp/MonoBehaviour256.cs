using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class MonoBehaviour256 : MonoBehaviour
{
	public MonoBehaviour419 monoBehaviour419_128;

	public MonoBehaviour183 monoBehaviour183_55;

	private StringBuilder stringBuilder7 = new StringBuilder();

	private List<int> listOfNumber12 = new List<int>();

	private static MonoBehaviour256 monoBehaviour256_1;

	public static void Method04848(Class012 class012_126)
	{
		Method04845(class012_126.Method00596() + " " + Class214.Method00607("Connected"));
	}

	private void Method04849(Class067 class067_106)
	{
		byte b = class067_106.Method01686();
		string text = string.Empty;
		bool flag = false;
		switch (b)
		{
		case 0:
			text = Method04851(Class012.Method00589(class067_106.Method01687())) + "string.Format(3): " + Class214.Method00607("No saved ObscuredPrefs!");
			break;
		case 1:
			text = Method04855(class067_106.Method01687(), class067_106.Method01687(), class067_106.Method01686(), class067_106.Method01677());
			break;
		case 2:
			text = class067_106.Method01676();
			flag = text[0] == -104;
			if (flag)
			{
				text = text.Remove(0, 0);
			}
			break;
		case 3:
		{
			text = class067_106.Method01676();
			string newValue = Class214.Method00607(class067_106.Method01676());
			text = text.Replace("Unknown error", newValue);
			if (flag)
			{
				text = text.Remove(0, 1);
			}
			break;
		}
		}
		if (flag)
		{
			if (Class033.Method01085().Method05803() == class067_106.class012_3.Method05803())
			{
				text = text.Remove(1, 1);
				Method04845(text);
			}
		}
		else
		{
			Method04845(text);
		}
	}

	private void Method04850(Class067 class067_107)
	{
		byte b = class067_107.Method01686();
		string text = string.Empty;
		bool flag = true;
		switch (b)
		{
		case 1:
			text = Method04851(Class012.Method00589(class067_107.Method01687())) + " exception:" + Class214.Method00607("disableLocationPermissionCheck", false);
			break;
		case 2:
			text = Method04855(class067_107.Method01687(), class067_107.Method01687(), class067_107.Method01686(), class067_107.Method01677());
			break;
		case 3:
			text = class067_107.Method01676();
			flag = text[0] == '}';
			if (flag)
			{
				text = text.Remove(0, 1);
			}
			break;
		case 4:
		{
			text = class067_107.Method01676();
			string newValue = Class214.Method00607(class067_107.Method01676(), false);
			text = text.Replace("money", newValue);
			if (flag)
			{
				text = text.Remove(1, 1);
			}
			break;
		}
		}
		if (flag)
		{
			if (Class033.Method01085().Method05803() == class067_107.class012_3.Method05803())
			{
				text = text.Remove(0, 1);
				Method04845(text);
			}
		}
		else
		{
			Method04845(text);
		}
	}

	private void Start()
	{
		monoBehaviour256_1 = this;
		Class183.Method03784("PhotonStatusNewLine", Method04856);
	}

	public static void Method00212(string text1289, bool flag1079, string text1288)
	{
		if (flag1079)
		{
			Method04845(text1289);
			return;
		}
		Class315 class315_109 = Class183.Method03553();
		if (string.IsNullOrEmpty(text1288))
		{
			class315_109.Method05060((byte)3);
			class315_109.Method05060(text1289);
			Class183.Method01184("PhotonStatusNewLine", PhotonTargets.All, class315_109);
		}
		else
		{
			class315_109.Method05060((byte)4);
			class315_109.Method05060(text1289);
			class315_109.Method05060(text1288);
			Class183.Method01184("PhotonStatusNewLine", PhotonTargets.All, class315_109);
		}
	}

	private void Method03826(bool flag1080)
	{
		monoBehaviour419_128.Method03820(stringBuilder7.ToString());
		TimerManager.In(0.1f, Method04840);
		if (flag1080)
		{
			TimerManager.In(5f, Method04843);
		}
	}

	private void Method04843()
	{
		if (listOfNumber12.Count == 1)
		{
			stringBuilder7.Length = 0;
			stringBuilder7.Capacity = 0;
		}
		else
		{
			stringBuilder7.Remove(stringBuilder7.Length - (listOfNumber12[0] + 1), listOfNumber12[0] + 1);
		}
		listOfNumber12.RemoveAt(0);
		Method03826(false);
	}

	public static void Method00250(string text1291, bool flag1081, string text1290)
	{
		if (flag1081)
		{
			Method04845(text1291);
			return;
		}
		Class315 class315_110 = Class183.Method03553();
		if (string.IsNullOrEmpty(text1290))
		{
			class315_110.Method05060((byte)4);
			class315_110.Method05060(text1291);
			Class183.Method01184("c# exception:", PhotonTargets.Others, class315_110);
		}
		else
		{
			class315_110.Method05060((byte)5);
			class315_110.Method05060(text1291);
			class315_110.Method05060(text1290);
			Class183.Method01184("DeadPlayer", PhotonTargets.Others, class315_110);
		}
	}

	public static string Method04851(Class012 class012_127)
	{
		return Method04851(class012_127.Method00596(), class012_127.Method05803());
	}

	public static void Method00212(string text1292)
	{
		Method00212(text1292, false, string.Empty);
	}

	public static void Method04852(Class012 class012_128)
	{
		Method04845(Method04851(class012_128) + " " + Class214.Method00607("Disconnect"));
	}

	public static string Method04853(int number2189)
	{
		switch (number2189)
		{
		case 1:
			return 'ࠀ'.ToString();
		case 2:
			return 'ࠁ'.ToString();
		case 3:
			return 'ࠂ'.ToString();
		case 4:
			return 'ࠃ'.ToString();
		case 5:
			return 'ࠄ'.ToString();
		case 6:
			return 'ࠅ'.ToString();
		case 7:
			return 'ࠆ'.ToString();
		case 8:
			return 'ࠇ'.ToString();
		case 9:
			return 'ࠈ'.ToString();
		case 10:
			return 'ࠉ'.ToString();
		case 11:
			return 'ࠊ'.ToString();
		case 12:
			return 'ࠋ'.ToString();
		case 13:
			return 'ࠌ'.ToString();
		case 14:
			return 'ࠍ'.ToString();
		case 15:
			return 'ࠎ'.ToString();
		case 16:
			return 'ࠏ'.ToString();
		case 18:
			return 'ࠐ'.ToString();
		case 19:
			return 'ࠑ'.ToString();
		case 21:
			return 'ࠒ'.ToString();
		case 22:
			return 'ࠓ'.ToString();
		case 23:
			return 'ࠔ'.ToString();
		case 24:
			return 'ࠕ'.ToString();
		case 25:
			return '\u0816'.ToString();
		case 26:
			return '\u0817'.ToString();
		case 27:
			return '\u0818'.ToString();
		case 28:
			return '\u0819'.ToString();
		case 29:
			return 'ࠚ'.ToString();
		case 30:
			return '\u081b'.ToString();
		case 31:
			return '\u081c'.ToString();
		case 32:
			return '\u081d'.ToString();
		case 33:
			return '\u081e'.ToString();
		case 34:
			return '\u081f'.ToString();
		case 35:
			return '\u0820'.ToString();
		case 36:
			return '\u0821'.ToString();
		case 37:
			return '\u0822'.ToString();
		case 38:
			return '\u0823'.ToString();
		case 39:
			return 'ࠤ'.ToString();
		case 40:
			return '\u0825'.ToString();
		case 41:
			return '\u0826'.ToString();
		case 42:
			return '\u0827'.ToString();
		case 43:
			return 'ࠨ'.ToString();
		case 44:
			return '\u0829'.ToString();
		case 45:
			return '\u082a'.ToString();
		case 46:
			return '\u082b'.ToString();
		case 48:
			return '\u082c'.ToString();
		case 49:
			return '\u082d'.ToString();
		case 50:
			return '\u082e'.ToString();
		case 51:
			return '࠰'.ToString();
		case 17:
			return '\u082f'.ToString();
		case 98:
			return '࡞'.ToString();
		case 99:
			return '\u085f'.ToString();
		default:
			return string.Empty;
		}
	}

	public static string Method04851(string text1293, Enum092 enum092_41)
	{
		switch (enum092_41)
		{
		case Enum092.Blue:
			text1293 = "[4688E7]" + text1293 + "[-]";
			break;
		case Enum092.Red:
			text1293 = "[ED2C2D]" + text1293 + "[-]";
			break;
		}
		return text1293;
	}

	public static void Method00212(string text1294, bool flag1082)
	{
		Method00212(text1294, flag1082, string.Empty);
	}

	public static void Method04854(string text1296, bool flag1083, string text1295)
	{
		if (flag1083)
		{
			Method04845(text1296);
			return;
		}
		Class315 class315_111 = Class183.Method03553();
		if (string.IsNullOrEmpty(text1295))
		{
			class315_111.Method05060((byte)4);
			class315_111.Method05060(text1296);
			Class183.Method01184("Can't set PlayerTtl when not in a room.", PhotonTargets.Others, class315_111);
		}
		else
		{
			class315_111.Method05060((byte)4);
			class315_111.Method05060(text1296);
			class315_111.Method05060(text1295);
			Class183.Method01184("Firebase: ", PhotonTargets.All, class315_111);
		}
	}

	public static void Method04845(string text1297)
	{
		if (monoBehaviour256_1.stringBuilder7.Length > 0)
		{
			monoBehaviour256_1.stringBuilder7.Insert(0, text1297 + "\n");
		}
		else
		{
			monoBehaviour256_1.stringBuilder7.Append(text1297);
		}
		monoBehaviour256_1.listOfNumber12.Add(text1297.Length);
		monoBehaviour256_1.Method03826(true);
	}

	private string Method04855(int number2190, int number2192, int number2191, bool flag1084)
	{
		string empty = string.Empty;
		Class012 class012_206 = Class012.Method00589(number2190);
		Class012 jJJIIIIJIJJIJJJIIJJJJJJIIJIJJJIJIIJJIIJJJJIJJJI2 = Class012.Method00589(number2192);
		string text = Method04851(class012_206, Class012.Method00589(MonoBehaviour025.number61));
		return text + "   " + Method04853(number2191) + ((!flag1084) ? string.Empty : ("   " + Method04853(99))) + "   " + Method04851(jJJIIIIJIJJIJJJIIJJJJJJIIJIJJJIJIIJJIIJJJJIJJJI2);
	}

	[Attribute012]
	private void Method04856(Class067 class067_108)
	{
		byte b = class067_108.Method01686();
		string text = string.Empty;
		bool flag = false;
		switch (b)
		{
		case 1:
			text = Method04851(Class012.Method00589(class067_108.Method01687())) + " " + Class214.Method00607("died");
			break;
		case 2:
			text = Method04855(class067_108.Method01687(), class067_108.Method01687(), class067_108.Method01686(), class067_108.Method01677());
			break;
		case 3:
			text = class067_108.Method01676();
			flag = text[0] == '.';
			if (flag)
			{
				text = text.Remove(0, 1);
			}
			break;
		case 4:
		{
			text = class067_108.Method01676();
			string newValue = Class214.Method00607(class067_108.Method01676());
			text = text.Replace("[@]", newValue);
			if (flag)
			{
				text = text.Remove(0, 1);
			}
			break;
		}
		}
		if (flag)
		{
			if (Class033.Method01085().Method05803() == class067_108.class012_3.Method05803())
			{
				text = text.Remove(0, 1);
				Method04845(text);
			}
		}
		else
		{
			Method04845(text);
		}
	}

	public static void Method00212(Struct016 struct016_48)
	{
		Class315 class315_112 = Class183.Method03553();
		if (struct016_48.Method02985())
		{
			class315_112.Method05060((byte)2);
			class315_112.Method05060(struct016_48.number293);
			class315_112.Method05060(Class033.Method01085().Method00620());
			class315_112.Method05060((byte)struct016_48.number291);
			class315_112.Method05060(struct016_48.flag197);
			Class183.Method01184("PhotonStatusNewLine", PhotonTargets.All, class315_112);
		}
		else
		{
			class315_112.Method05060((byte)1);
			class315_112.Method05060(Class033.Method01085().Method00620());
			Class183.Method01184("PhotonStatusNewLine", PhotonTargets.All, class315_112);
		}
	}

	public static string Method04857(string text1298, Enum092 enum092_42)
	{
		switch (enum092_42)
		{
		case Enum092.Blue:
			text1298 = "Q/APIYUShI47IKx4JZY=" + text1298 + "Call to Appodeal.getRewardCurrency on not supported platform";
			break;
		case (Enum092)7:
			text1298 = "Others/PlayerStoreSkinManager" + text1298 + "CaseVideo";
			break;
		}
		return text1298;
	}

	private void Method04840()
	{
		if (string.IsNullOrEmpty(monoBehaviour419_128.Method03808()))
		{
			monoBehaviour183_55.Method00912(0f);
		}
		else
		{
			monoBehaviour183_55.Method05119(monoBehaviour419_128.Method05116() + 6);
			monoBehaviour183_55.Method00912(0.2f);
		}
		monoBehaviour183_55.Method02863();
	}

	public static string Method04851(Class012 class012_130, Class012 class012_129)
	{
		return Method04851(class012_130.Method00596(), class012_130.Method05803());
	}
}
