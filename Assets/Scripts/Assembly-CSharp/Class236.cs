using System.IO;
using FreeJSON;
using UnityEngine;

public static class Class236
{
	private static JsonObject jsonObject10;

	private static bool flag368 = false;

	private static string text180 = MonoBehaviour154.Method03410() + "/Block Strike/Settings.json";

	private static bool flag369 = false;

	private static JsonObject JsonObjectProp1
	{
		get
		{
			return Method03263();
		}
	}

	private static JsonObject Method03263()
	{
		Method00385();
		return jsonObject10;
	}

	private static void Method00385()
	{
		if (flag369)
		{
			return;
		}
		try
		{
			string path = MonoBehaviour154.Method03410() + "/Block Strike";
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			if (File.Exists(text180))
			{
				jsonObject10 = JsonObject.Parse(File.ReadAllText(text180));
				flag369 = true;
			}
			else
			{
				jsonObject10 = new JsonObject();
				flag369 = true;
			}
			flag368 = false;
		}
		catch
		{
			flag368 = true;
			jsonObject10 = JsonObject.Parse(PlayerPrefs.GetString("Settings.json", "{}"));
			flag369 = true;
		}
	}

	public static void Method00698()
	{
		try
		{
			if (flag368)
			{
				PlayerPrefs.SetString("Settings.json", Method03263().ToString());
			}
			else
			{
				File.WriteAllText(text180, Method03263().ToString());
			}
		}
		catch
		{
		}
	}

	public static bool Method01282(string text1159)
	{
		return Method03263().ContainsKey(text1159);
	}

	public static void Method01283(string text1160)
	{
		Method03263().Remove(text1160);
	}

	public static int Method01285(string text1161)
	{
		return Method03263().Get<int>(text1161);
	}

	public static int Method01285(string text1162, int number2169)
	{
		return Method03263().Get(text1162, number2169);
	}

	public static void Method01284(string text1163, int number2170)
	{
		Method03263().Add(text1163, number2170);
	}

	public static float Method01287(string text1164)
	{
		return Method03263().Get<float>(text1164);
	}

	public static float Method01287(string text1165, float number2171)
	{
		return Method03263().Get(text1165, number2171);
	}

	public static void Method01286(string text1166, float number2172)
	{
		Method03263().Add(text1166, number2172);
	}

	public static bool Method01289(string text1167)
	{
		return Method03263().Get<bool>(text1167);
	}

	public static bool Method01289(string text1168, bool flag1062)
	{
		return Method03263().Get(text1168, flag1062);
	}

	public static void Method01288(string text1169, bool flag1063)
	{
		Method03263().Add(text1169, flag1063);
	}

	public static string Method00133(string text1170)
	{
		return Method03263().Get<string>(text1170);
	}

	public static string Method00133(string text1171, string text1172)
	{
		return Method03263().Get(text1171, text1172);
	}

	public static void Method01290(string text1173, string text1174)
	{
		Method03263().Add(text1173, text1174);
	}

	public static Vector3 Method04279(string text1175)
	{
		return Method03263().Get<Vector3>(text1175);
	}

	public static Vector3 Method04279(string text1176, Vector3 vector3_328)
	{
		return Method03263().Get(text1176, vector3_328);
	}

	public static void Method04709(string text1177, Vector3 vector3_329)
	{
		Method03263().Add(text1177, vector3_329);
	}

	public static Vector2 Method04710(string text1178)
	{
		return Method03263().Get<Vector2>(text1178);
	}

	public static Vector2 Method04710(string text1179, Vector2 vector2_148)
	{
		return Method03263().Get(text1179, vector2_148);
	}

	public static void Method04711(string text1180, Vector2 vector2_149)
	{
		Method03263().Add(text1180, vector2_149);
	}

	public static Rect Method04712(string text1181)
	{
		return Method03263().Get<Rect>(text1181);
	}

	public static Rect Method04712(string text1182, Rect rect26)
	{
		return Method03263().Get(text1182, rect26);
	}

	public static void Method00927(string text1183, Rect rect27)
	{
		Method03263().Add(text1183, rect27);
	}
}
