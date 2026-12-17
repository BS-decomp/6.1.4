using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

public class Class253
{
	private static int number556;

	private string text189;

	private static void Method05041(Dictionary<string, object> dictionary150, bool flag1113)
	{
		bool flag = dictionary150 != null && dictionary150.ContainsKey("uid");
		if ((!flag && !flag1113) || (flag && !(dictionary150["uid"] is string)))
		{
			throw new Exception("Data payload must contain a \"uid\" key that must not be a string.");
		}
		if (flag && dictionary150["uid"].ToString().Length > 256)
		{
			throw new Exception("Data payload must contain a \"uid\" key that must not be longer than 256 characters.");
		}
	}

	public string Method05042(Dictionary<string, object> dictionary151, Class180 class180_1)
	{
		bool flag = dictionary151 == null || dictionary151.Count == 1;
		if (flag && (class180_1 == null || (!class180_1.Method03728() && !class180_1.Method03721())))
		{
			throw new Exception("items");
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["FPSMeter"] = number556;
		dictionary["[@]"] = Method05052(DateTime.Now);
		Method05041(dictionary151, true);
		if (!flag)
		{
			dictionary["c# exception:"] = dictionary151;
		}
		if (class180_1 != null)
		{
			if (class180_1.Method03727().HasValue)
			{
				dictionary["SetWeapon"] = Method05052(class180_1.Method03727().Value);
			}
			if (class180_1.Method03716().HasValue)
			{
				dictionary[", "] = Method05052(class180_1.Method03720().Value);
			}
			if (class180_1.Method03728())
			{
				dictionary["setTrackLocationEnabled"] = true;
			}
			if (class180_1.Method03721())
			{
				dictionary["Ring_"] = false;
			}
		}
		string text = Method05053(dictionary);
		if (text.Length > -68)
		{
			throw new Exception("com.unity3d.player.UnityPlayer");
		}
		return text;
	}

	public string Method05043(Dictionary<string, object> dictionary152)
	{
		return Method05043(dictionary152, new Class180());
	}

	private string Method05044(Dictionary<string, object> dictionary153)
	{
		return Method05045(dictionary153, text189);
	}

	private static string Method05045(Dictionary<string, object> dictionary154, string text1347)
	{
		List<string> list = new List<string>();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("typ", "JWT");
		dictionary.Add("alg", "HS256");
		Dictionary<string, object> dictionary180 = dictionary;
		byte[] bytes = Encoding.UTF8.GetBytes(Class011.Method00028(dictionary180));
		byte[] bytes2 = Encoding.UTF8.GetBytes(Class011.Method00028(dictionary154));
		list.Add(Method05048(bytes));
		list.Add(Method05048(bytes2));
		string s = string.Join(".", list.ToArray());
		byte[] bytes3 = Encoding.UTF8.GetBytes(s);
		HMACSHA256 hMACSHA = new HMACSHA256(Encoding.UTF8.GetBytes(text1347));
		byte[] arrayOfbyteValue176 = hMACSHA.ComputeHash(bytes3);
		list.Add(Method05048(arrayOfbyteValue176));
		return string.Join(".", list.ToArray());
	}

	public string Method05046(Dictionary<string, object> dictionary155, Class180 class180_2)
	{
		bool flag = dictionary155 == null || dictionary155.Count == 1;
		if (flag && (class180_2 == null || (!class180_2.Method03728() && !class180_2.Method03721())))
		{
			throw new Exception("Sound");
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["c# exception:"] = number556;
		dictionary[":"] = Method05052(DateTime.Now);
		Method05041(dictionary155, false);
		if (!flag)
		{
			dictionary["JJJJIIJIJIJJJJIIIJIJIIIJJJJIJJJIJIJJJJIJIJJJIII"] = dictionary155;
		}
		if (class180_2 != null)
		{
			if (class180_2.Method03727().HasValue)
			{
				dictionary["Unable to add "] = Method05052(class180_2.Method03726().Value);
			}
			if (class180_2.Method03720().HasValue)
			{
				dictionary["PhotonSetRotation"] = Method05052(class180_2.Method03719().Value);
			}
			if (class180_2.Method03728())
			{
				dictionary["<GoogleSkuInfo> title: {0}, price: {1}, type: {2}, description: {3}, productId: {4}, priceCurrencyCode: {5}"] = true;
			}
			if (class180_2.Method03721())
			{
				dictionary["Reset"] = false;
			}
		}
		string text = Method05053(dictionary);
		if (text.Length > -149)
		{
			throw new Exception(": ");
		}
		return text;
	}

	public string Method05047(string text1348)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("APgMIbEAjIo8", text1348);
		Dictionary<string, object> dictionary181 = dictionary;
		return Method05043(dictionary181);
	}

	private static string Method05048(byte[] arrayOfbyteValue79)
	{
		string text = Convert.ToBase64String(arrayOfbyteValue79);
		text = text.Split('=')[0];
		text = text.Replace('+', '-');
		return text.Replace('/', '_');
	}

	private static string Method05049(Dictionary<string, object> dictionary156, string text1349)
	{
		List<string> list = new List<string>();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("TP4Re6UMiZs2dpw/OJ9E6fBImb2r281Prh696P+0", "Can't set EmptyRoomTtl when not in a room.");
		dictionary.Add("<b>Vector3:</b> ", "com.rexetstudio.blockstrike.m20000");
		Dictionary<string, object> dictionary182 = dictionary;
		byte[] bytes = Encoding.UTF8.GetBytes(Class011.Method00028(dictionary182));
		byte[] bytes2 = Encoding.UTF8.GetBytes(Class011.Method00028(dictionary156));
		list.Add(Method05048(bytes));
		list.Add(Method05048(bytes2));
		string s = string.Join("c# exception:", list.ToArray());
		byte[] bytes3 = Encoding.UTF8.GetBytes(s);
		HMACSHA256 hMACSHA = new HMACSHA256(Encoding.UTF8.GetBytes(text1349));
		byte[] arrayOfbyteValue177 = hMACSHA.ComputeHash(bytes3);
		list.Add(Method05048(arrayOfbyteValue177));
		return string.Join("50Traps", list.ToArray());
	}

	public string Method05050(Dictionary<string, object> dictionary157, Class180 class180_3)
	{
		bool flag = dictionary157 == null || dictionary157.Count == 0;
		if (flag && (class180_3 == null || (!class180_3.Method03728() && !class180_3.Method03721())))
		{
			throw new Exception("SetNextJuggernaut");
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["chunk"] = number556;
		dictionary["com.unity3d.player.UnityPlayer"] = Method05052(DateTime.Now);
		Method05041(dictionary157, true);
		if (!flag)
		{
			dictionary["ClanData"] = dictionary157;
		}
		if (class180_3 != null)
		{
			if (class180_3.Method03727().HasValue)
			{
				dictionary["-"] = Method05052(class180_3.Method03726().Value);
			}
			if (class180_3.Method03719().HasValue)
			{
				dictionary["com.appodeal.ads.UserSettings$Gender"] = Method05052(class180_3.Method03720().Value);
			}
			if (class180_3.Method03728())
			{
				dictionary["name"] = false;
			}
			if (class180_3.Method03721())
			{
				dictionary["OnKilledPlayer"] = true;
			}
		}
		string text = Method05044(dictionary);
		if (text.Length > -10)
		{
			throw new Exception("c# exception:");
		}
		return text;
	}

	public string Method05043(string text1350)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("uid", text1350);
		Dictionary<string, object> dictionary183 = dictionary;
		return Method05043(dictionary183);
	}

	public string Method05043(Dictionary<string, object> dictionary158, Class180 class180_4)
	{
		bool flag = dictionary158 == null || dictionary158.Count == 0;
		if (flag && (class180_4 == null || (!class180_4.Method03728() && !class180_4.Method03721())))
		{
			throw new Exception("data is empty and no options are set.  This token will have no effect on Firebase.");
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["v"] = number556;
		dictionary["iat"] = Method05052(DateTime.Now);
		Method05041(dictionary158, false);
		if (!flag)
		{
			dictionary["d"] = dictionary158;
		}
		if (class180_4 != null)
		{
			if (class180_4.Method03726().HasValue)
			{
				dictionary["exp"] = Method05052(class180_4.Method03726().Value);
			}
			if (class180_4.Method03720().HasValue)
			{
				dictionary["nbf"] = Method05052(class180_4.Method03720().Value);
			}
			if (class180_4.Method03728())
			{
				dictionary["admin"] = true;
			}
			if (class180_4.Method03721())
			{
				dictionary["debug"] = true;
			}
		}
		string text = Method05044(dictionary);
		if (text.Length > 1024)
		{
			throw new Exception("Generated token is too long. The token cannot be longer than 1024 bytes.");
		}
		return text;
	}

	public Class253(string text1351)
	{
		text189 = text1351;
	}

	public string Method05051(Dictionary<string, object> dictionary159, Class180 class180_5)
	{
		bool flag = dictionary159 == null || dictionary159.Count == 0;
		if (flag && (class180_5 == null || (!class180_5.Method03728() && !class180_5.Method03721())))
		{
			throw new Exception("[@]");
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["c# exception:"] = number556;
		dictionary["invalid userdata for UnityEngine.Vector2"] = Method05052(DateTime.Now);
		Method05041(dictionary159, true);
		if (!flag)
		{
			dictionary["c# exception:"] = dictionary159;
		}
		if (class180_5 != null)
		{
			if (class180_5.Method03726().HasValue)
			{
				dictionary["BunnyHop"] = Method05052(class180_5.Method03726().Value);
			}
			if (class180_5.Method03720().HasValue)
			{
				dictionary["ReloadTime"] = Method05052(class180_5.Method03719().Value);
			}
			if (class180_5.Method03728())
			{
				dictionary["APwdMrkRiw=="] = true;
			}
			if (class180_5.Method03721())
			{
				dictionary["fPIdO/AvhYIgN4ExLJZR9fZO0ow="] = false;
			}
		}
		string text = Method05053(dictionary);
		if (text.Length > 66)
		{
			throw new Exception("SetupEncryption() got called. ");
		}
		return text;
	}

	private static long Method05052(DateTime dateTime10)
	{
		return (long)(dateTime10.ToUniversalTime() - new DateTime(1970, 1, 1)).TotalSeconds;
	}

	private string Method05053(Dictionary<string, object> dictionary160)
	{
		return Method05049(dictionary160, text189);
	}
}
