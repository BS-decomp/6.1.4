using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour258 : MonoBehaviour
{
	private sealed class Class241
	{
		internal Class012 class012_19;

		internal void Method04867(bool flag1085, object value269)
		{
			class012_19 = Class012.Method00589((int)value269);
			if (class012_19 != null)
			{
				Class315 class315_113 = Class183.Method03553();
				class315_113.Method05060((byte)1);
				class315_113.Method05060(flag1085);
				Class183.Method01184("c# exception:", class012_19, class315_113);
				listOfNumber14.Add(class012_19.Method05807());
			}
		}

		internal void Method04868(bool flag1086, object value270)
		{
			class012_19 = Class012.Method00589((int)value270);
			if (class012_19 != null)
			{
				Class315 class315_114 = Class183.Method03553();
				class315_114.Method05060((byte)5);
				class315_114.Method05996(flag1086);
				Class183.Method01184("AFK", class012_19, class315_114);
				listOfNumber14.Add(class012_19.Method05807());
			}
		}

		internal void Method04869(bool flag1087, object value271)
		{
			class012_19 = Class012.Method00589((int)value271);
			if (class012_19 != null)
			{
				Class315 class315_115 = Class183.Method03553();
				class315_115.Method05060((byte)6);
				class315_115.Method05060(flag1087);
				Class183.Method01184("localEulerAngles", class012_19, class315_115);
				listOfNumber14.Add(class012_19.Method05807());
			}
		}

		internal void Method04870(bool flag1088, object value272)
		{
			class012_19 = Class012.Method00589((int)value272);
			if (class012_19 != null)
			{
				Class315 class315_116 = Class183.Method03553();
				class315_116.Method05060((byte)2);
				class315_116.Method05996(flag1088);
				Class183.Method01184("CheckPlayers", class012_19, class315_116);
				listOfNumber14.Add(class012_19.Method05807());
			}
		}

		internal void Method04871(bool flag1089, object value273)
		{
			class012_19 = Class012.Method00589((int)value273);
			if (class012_19 != null)
			{
				Class315 class315_117 = Class183.Method03553();
				class315_117.Method05060((byte)3);
				class315_117.Method05996(flag1089);
				Class183.Method01184("d", class012_19, class315_117);
				listOfNumber14.Add(class012_19.Method05807());
			}
		}

		internal void Method04872(bool flag1090, object value274)
		{
			class012_19 = Class012.Method00589((int)value274);
			if (class012_19 != null)
			{
				Class315 class315_118 = Class183.Method03553();
				class315_118.Method05060((byte)1);
				class315_118.Method05060(flag1090);
				Class183.Method01184("d", class012_19, class315_118);
				listOfNumber14.Add(class012_19.Method05807());
			}
		}

		internal void Method04873(bool flag1091, object value275)
		{
			class012_19 = Class012.Method00589((int)value275);
			if (class012_19 != null)
			{
				Class315 class315_119 = Class183.Method03553();
				class315_119.Method05060((byte)2);
				class315_119.Method05060(flag1091);
				Class183.Method01184("PhotonAddClan", class012_19, class315_119);
				listOfNumber14.Add(class012_19.Method05807());
			}
		}
	}

	private sealed class Class242
	{
		internal Class012 class012_20;

		internal void Method04874()
		{
			MonoBehaviour067.Method00549(class012_20.Method00596() + " " + Class214.Method00607("joined the clan"));
			Class315 class315_120 = Class183.Method03553();
			class315_120.Method05060((byte)3);
			class315_120.Method05060(MonoBehaviour047.monoBehaviour047_1.accountData1.Clan.ToString());
			Class183.Method01184("PhotonAddClan", class012_20, class315_120);
		}

		internal void Method04875()
		{
			MonoBehaviour067.Method00549(class012_20.Method00596() + "c# exception:" + Class214.Method00607("UpdateInApp"));
			Class315 class315_121 = Class183.Method03553();
			class315_121.Method05060((byte)8);
			class315_121.Method05060(MonoBehaviour047.monoBehaviour047_1.accountData1.Clan.ToString());
			Class183.Method01184("setTitle", class012_20, class315_121);
		}

		internal void Method04876()
		{
			MonoBehaviour067.Method00549(class012_20.Method00596() + "name" + Class214.Method00607("S+QdOaMSgYwq"));
			Class315 class315_122 = Class183.Method03553();
			class315_122.Method05060((byte)4);
			class315_122.Method05060(MonoBehaviour047.monoBehaviour047_1.accountData1.Clan.ToString());
			Class183.Method01184("TPkJO7s=", class012_20, class315_122);
		}

		internal void Method04877()
		{
			MonoBehaviour067.Method00549(class012_20.Method00596() + "AutoBalance" + Class214.Method00607("localRotation", false));
			Class315 class315_123 = Class183.Method03553();
			class315_123.Method05060((byte)0);
			class315_123.Method05060(MonoBehaviour047.monoBehaviour047_1.accountData1.Clan.ToString());
			Class183.Method01184("setGender", class012_20, class315_123);
		}

		internal void Method04878()
		{
			MonoBehaviour067.Method00549(class012_20.Method00596() + "console:" + Class214.Method00607("SetActive"));
			Class315 class315_124 = Class183.Method03553();
			class315_124.Method05060((byte)0);
			class315_124.Method05060(MonoBehaviour047.monoBehaviour047_1.accountData1.Clan.ToString());
			Class183.Method01184("GUI/Text Shader", class012_20, class315_124);
		}

		internal void Method04879()
		{
			MonoBehaviour067.Method00549(class012_20.Method00596() + "__Hotfix" + Class214.Method00607("D/UZIbUBlIor", false));
			Class315 class315_125 = Class183.Method03553();
			class315_125.Method05060((byte)5);
			class315_125.Method05060(MonoBehaviour047.monoBehaviour047_1.accountData1.Clan.ToString());
			Class183.Method01184("pack fail fail for UnityEngine.Ray2D ,value=", class012_20, class315_125);
		}
	}

	private static List<int> listOfNumber14 = new List<int>();

	[CompilerGenerated]
	private static Action<string> callback153;

	[Attribute012]
	private void Method04880(Class067 class067_109)
	{
		switch (class067_109.Method01686())
		{
		case 1:
		{
			Class241 class241_1 = new Class241();
			string arg = class067_109.Method01676();
			class241_1.class012_19 = class067_109.class012_3;
			if (class241_1.class012_19 != null && !string.IsNullOrEmpty(class241_1.class012_19.Method01539()) && string.IsNullOrEmpty(CryptoString.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.Clan)))
			{
				MonoBehaviour316.Method00212(string.Format(Class214.Method00607("Your invite {0} to clan {1}. Want to join?"), class241_1.class012_19.Method00596(), arg), Class214.Method00607("Clan"), class241_1.class012_19.Method00620(), class241_1.Method04873);
			}
			break;
		}
		case 2:
			if (class067_109.Method01677())
			{
				Class242 class242_1 = new Class242();
				class242_1.class012_20 = class067_109.class012_3;
				Class038.Method01290("NameID_" + class242_1.class012_20.Method05807(), class242_1.class012_20.Method00596());
				Class360.Method06912(class242_1.class012_20.Method05807(), class242_1.Method04874, (string text1982) =>
				{
					MonoBehaviour067.Method00549(text1982);
				});
			}
			else
			{
				MonoBehaviour067.Method00549(Class214.Method00607("declined the request"));
			}
			break;
		case 3:
		{
			string text2048 = class067_109.Method01676();
			MonoBehaviour047.monoBehaviour047_1.accountData1.Clan = CryptoString.Method00074(text2048);
			MonoBehaviour067.Method00549(Class033.Method01085().Method00596() + " " + Class214.Method00607("joined the clan"));
			break;
		}
		}
	}

	private void Start()
	{
		Class183.Method03784("PhotonAddClan", Method04880);
	}

	[CompilerGenerated]
	private static void Method04881(string text1299)
	{
		MonoBehaviour067.Method00549(text1299);
	}

	private void Method04882(Class067 class067_110)
	{
		byte b = class067_110.Method01686();
		if (b == 0)
		{
			Class241 class241_2 = new Class241();
			string arg = class067_110.Method01676();
			class241_2.class012_19 = class067_110.class012_3;
			if (class241_2.class012_19 != null && !string.IsNullOrEmpty(class241_2.class012_19.Method01539()) && string.IsNullOrEmpty(CryptoString.Method00114(MonoBehaviour047.monoBehaviour047_1.accountData1.Clan)))
			{
				MonoBehaviour316.Method00212(string.Format(Class214.Method00607("c# exception:", false), class241_2.class012_19.Method00596(), arg), Class214.Method00607("Best region found in PlayerPrefs. Connecting to: ", false), class241_2.class012_19.Method00620(), class241_2.Method04869);
			}
			return;
		}
		switch (b)
		{
		case 0:
			if (class067_110.Method01677())
			{
				Class242 class242_2 = new Class242();
				class242_2.class012_20 = class067_110.class012_3;
				Class038.Method01290("Af4YMKg=" + class242_2.class012_20.Method05807(), class242_2.class012_20.Method00596());
				Class360.Method06912(class242_2.class012_20.Method05807(), class242_2.Method04879, (string text1982) =>
				{
					MonoBehaviour067.Method00549(text1982);
				});
			}
			else
			{
				MonoBehaviour067.Method00549(Class214.Method00607("chunk", false));
			}
			break;
		case 4:
		{
			string text2049 = class067_110.Method01676();
			MonoBehaviour047.monoBehaviour047_1.accountData1.Clan = CryptoString.Method00074(text2049);
			MonoBehaviour067.Method00549(Class033.Method01085().Method00596() + "b" + Class214.Method00607("XOUdJ6Qjg5smM5FlMQ=="));
			break;
		}
		}
	}

	private void Method00394()
	{
		Class183.Method03784("E", Method04882);
	}

	public void AddPlayer()
	{
		Class360.Method00699();
		if (!string.IsNullOrEmpty(CryptoString.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.Clan)) && Class360.number883 != 0 && CryptoInt2.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.ID) == Class360.number883)
		{
			if (listOfNumber14.Contains(MonoBehaviour039.class012_2.Method05807()))
			{
				MonoBehaviour067.Method00549(Class214.Method00607("Request has already been sent"));
				return;
			}
			if (Class360.listOfNumber16.Contains(MonoBehaviour039.class012_2.Method05807()) || !string.IsNullOrEmpty(MonoBehaviour039.class012_2.Method01539()))
			{
				MonoBehaviour067.Method00549(Class214.Method00607("Player is already in clan"));
				return;
			}
			if (Class360.listOfNumber16.Count >= 20)
			{
				MonoBehaviour067.Method00549(Class214.Method00607("The maximum number of players in the clan"));
				return;
			}
			Class315 class315_126 = Class183.Method03553();
			class315_126.Method05060((byte)1);
			class315_126.Method05060(MonoBehaviour047.monoBehaviour047_1.accountData1.Clan.ToString());
			Class183.Method01184("PhotonAddClan", MonoBehaviour039.class012_2, class315_126);
			listOfNumber14.Add(MonoBehaviour039.class012_2.Method05807());
		}
	}

	private void Method00399()
	{
		Class183.Method03784("P", Method04884);
	}

	private void Method04883(Class067 class067_111)
	{
		byte b = class067_111.Method01686();
		if (b == 1)
		{
			Class241 class241_3 = new Class241();
			string arg = class067_111.Method01676();
			class241_3.class012_19 = class067_111.class012_3;
			if (class241_3.class012_19 != null && !string.IsNullOrEmpty(class241_3.class012_19.Method01539()) && string.IsNullOrEmpty(CryptoString.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.Clan)))
			{
				MonoBehaviour316.Method00464(string.Format(Class214.Method00607(" bytes]"), class241_3.class012_19.Method00596(), arg), Class214.Method00607("SPQIBqkRlIoiFp1jPppG9Q==", false), class241_3.class012_19.Method00620(), class241_3.Method04868);
			}
			return;
		}
		switch (b)
		{
		case 1:
			if (class067_111.Method01677())
			{
				Class242 class242_3 = new Class242();
				class242_3.class012_20 = class067_111.class012_3;
				Class038.Method01290("bvIfOqUMlKIuK5l2LYE=" + class242_3.class012_20.Method05807(), class242_3.class012_20.Method00596());
				Class360.Method06912(class242_3.class012_20.Method05807(), class242_3.Method04874, (string text1982) =>
				{
					MonoBehaviour067.Method00549(text1982);
				});
			}
			else
			{
				MonoBehaviour067.Method00549(Class214.Method00607("c# exception:"));
			}
			break;
		case 4:
		{
			string text2050 = class067_111.Method01676();
			MonoBehaviour047.monoBehaviour047_1.accountData1.Clan = CryptoString.Method00074(text2050);
			MonoBehaviour067.Method00549(Class033.Method01085().Method00596() + "Yes" + Class214.Method00607("setReportNativeCrashesEnabled"));
			break;
		}
		}
	}

	private void Method04884(Class067 class067_112)
	{
		switch (class067_112.Method01686())
		{
		case 0:
		{
			Class241 class241_4 = new Class241();
			string arg = class067_112.Method01676();
			class241_4.class012_19 = class067_112.class012_3;
			if (class241_4.class012_19 != null && !string.IsNullOrEmpty(class241_4.class012_19.Method01539()) && string.IsNullOrEmpty(CryptoString.Method00114(MonoBehaviour047.monoBehaviour047_1.accountData1.Clan)))
			{
				MonoBehaviour316.Method00464(string.Format(Class214.Method00607("."), class241_4.class012_19.Method00596(), arg), Class214.Method00607("<invalid c# object>"), class241_4.class012_19.Method00620(), class241_4.Method04870);
			}
			break;
		}
		case 3:
			if (class067_112.Method01677())
			{
				Class242 class242_4 = new Class242();
				class242_4.class012_20 = class067_112.class012_3;
				Class038.Method01290("c# exception:" + class242_4.class012_20.Method05807(), class242_4.class012_20.Method00596());
				Class360.Method06912(class242_4.class012_20.Method05807(), class242_4.Method04877, (string text1982) =>
				{
					MonoBehaviour067.Method00549(text1982);
				});
			}
			else
			{
				MonoBehaviour067.Method00549(Class214.Method00607("EscapeURL", false));
			}
			break;
		case 2:
		{
			string text2051 = class067_112.Method01676();
			MonoBehaviour047.monoBehaviour047_1.accountData1.Clan = CryptoString.Method00074(text2051);
			MonoBehaviour067.Method00549(Class033.Method01085().Method00596() + "sortingLayerID" + Class214.Method00607("+"));
			break;
		}
		}
	}
}
