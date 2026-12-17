using System.Collections.Generic;
using UnityEngine;

public static class Class183
{
	public delegate void Delegate038(Class067 class067_78);

	public static readonly byte byteValue102 = 42;

	private static Class338 class338_1 = new Class338();

	private static Class338 class338_2 = new Class338();

	private static byte[] arrayOfbyteValue12;

	private static Class112 class112_2 = new Class112();

	private static Dictionary<string, Delegate038> dictionary58 = new Dictionary<string, Delegate038>();

	private static Class315 class315_2 = new Class315();

	private static Class067 class067_3 = new Class067();

	public static void Method03784(string text953, Delegate038 delegate038_1)
	{
		dictionary58.Add(text953, delegate038_1);
	}

	public static bool Method00186(string text954)
	{
		return dictionary58.ContainsKey(text954);
	}

	public static Class315 Method03553()
	{
		class315_2.Method00040();
		return class315_2;
	}

	public static void Method00040()
	{
		dictionary58.Clear();
	}

	public static void Method03785(byte byteValue228, byte[] arrayOfbyteValue60, int number1936)
	{
		if (byteValue102 == byteValue228)
		{
			Method03787(arrayOfbyteValue60, number1936);
		}
	}

	private static void Method03786(string text955, byte[] arrayOfbyteValue61, int number1937, int number1938)
	{
		Class078.Method01810("PhotonRPC.InvokeMessage");
		Class078.Method01810("1");
		if (!dictionary58.ContainsKey(text955))
		{
			Debug.Log("No Find Method: " + text955);
			return;
		}
		Class078.Method01811();
		Class078.Method01810("2");
		class067_3.Method01685(arrayOfbyteValue61, number1937, number1938);
		Class078.Method01811();
		Class078.Method01810("3");
		dictionary58[text955](class067_3);
		Class078.Method01811();
		Class078.Method01811();
	}

	private static void Method03787(byte[] arrayOfbyteValue62, int number1939 = 0)
	{
		Class078.Method01810("PhotonRPC.ExecuteRpc");
		if (arrayOfbyteValue62.Length == 0)
		{
			Debug.LogError("Malformed RPC; this should never occur.");
			return;
		}
		class338_2.Method00040();
		class338_2.Method01685(arrayOfbyteValue62);
		string empty = string.Empty;
		if (class338_2.Method02251(5))
		{
			byte b = class338_2.Method04635(5);
			if (b > Class033.serverSettings1.RpcList.Count - 1)
			{
				Debug.LogError("Could not find RPC with index: " + b + ". Going to ignore! Check PhotonServerSettings.RpcList");
				return;
			}
			empty = Class033.serverSettings1.RpcList[b];
		}
		else
		{
			empty = class338_2.Method00133(3);
		}
		Class078.Method01810("4");
		byte[] array = null;
		array = ((!class338_2.Method02251(4)) ? new byte[0] : class338_2.Method00139(4));
		Class078.Method01811();
		if (string.IsNullOrEmpty(empty))
		{
			Debug.LogError("Malformed RPC; this should never occur.");
			return;
		}
		if (Class033.photonLogLevel1 >= PhotonLogLevel.Full)
		{
			Debug.Log("Received RPC: " + empty);
		}
		Class078.Method01810("6");
		int number3450 = class338_2.Method01285(2);
		Class078.Method01811();
		Method03786(empty, array, number1939, number3450);
		Class078.Method01811();
	}

	public static void Method01184(string text956, PhotonTargets photonTargets2)
	{
		Method01184(text956, photonTargets2, null, null);
	}

	public static void Method01184(string text957, PhotonTargets photonTargets3, byte[] arrayOfbyteValue63)
	{
		Method01184(text957, photonTargets3, null, arrayOfbyteValue63);
	}

	public static void Method01184(string text958, PhotonTargets photonTargets4, int number1940)
	{
		Class315 class315_71 = Method03553();
		class315_71.Method05060(number1940);
		Method01184(text958, photonTargets4, null, class315_71.Method00034());
	}

	public static void Method01184(string text959, PhotonTargets photonTargets5, Class315 class315_7)
	{
		Method01184(text959, photonTargets5, null, class315_7.Method00034());
	}

	public static void Method01184(string text960, Class012 class012_98, byte[] arrayOfbyteValue64)
	{
		Method01184(text960, PhotonTargets.Others, class012_98, arrayOfbyteValue64);
	}

	public static void Method01184(string text961, Class012 class012_99, Class315 class315_8)
	{
		Method01184(text961, PhotonTargets.Others, class012_99, class315_8.Method00034());
	}

	public static void Method01184(string text962, Class012 class012_100)
	{
		Method01184(text962, PhotonTargets.Others, class012_100, null);
	}

	private static void Method01184(string text963, PhotonTargets photonTargets6, Class012 class012_101, byte[] arrayOfbyteValue65)
	{
		Class078.Method01810("PhotonPRC.RPC");
		if (Class033.photonLogLevel1 >= PhotonLogLevel.Full)
		{
			Debug.Log(string.Concat("Sending RPC \"", text963, "\" to target: ", photonTargets6, " or player:", class012_101, "."));
		}
		class338_1.Method00040();
		class338_1.Method00212(2, Class033.Method01120());
		bool flag = false;
		for (int i = 0; i < Class033.class378_1.class103_31.number207; i++)
		{
			if (Class033.class378_1.class103_31.Method02237(i) == text963)
			{
				class338_1.Method00212(5, (byte)i);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			class338_1.Method00212(3, text963);
		}
		if (arrayOfbyteValue65 != null && arrayOfbyteValue65.Length > 0)
		{
			class338_1.Method00212(4, arrayOfbyteValue65);
		}
		if (class012_101 != null)
		{
			if (Class033.class378_1.Method07365().Method00620() == class012_101.Method00620())
			{
				Method03787(class338_1.Method00034(), class012_101.Method00620());
				return;
			}
			class112_2.Method01714();
			class112_2.arrayOfNumber7 = new int[1] { class012_101.Method00620() };
			Class033.class378_1.Method03577(byteValue102, class338_1.Method00034(), true, class112_2);
			return;
		}
		Class078.Method01810("6");
		switch (photonTargets6)
		{
		case PhotonTargets.All:
			class112_2.Method01714();
			arrayOfbyteValue12 = class338_1.Method00034();
			Class033.class378_1.Method03577(byteValue102, arrayOfbyteValue12, true, class112_2);
			Method03787(arrayOfbyteValue12, Class033.class378_1.Method07365().Method00620());
			break;
		case PhotonTargets.Others:
			class112_2.Method01714();
			Class033.class378_1.Method03577(byteValue102, class338_1.Method00034(), true, class112_2);
			break;
		case PhotonTargets.AllBuffered:
			class112_2.Method01714();
			class112_2.eventCaching1 = EventCaching.AddToRoomCache;
			arrayOfbyteValue12 = class338_1.Method00034();
			Class033.class378_1.Method03577(byteValue102, arrayOfbyteValue12, true, class112_2);
			Method03787(arrayOfbyteValue12, Class033.class378_1.Method07365().Method00620());
			break;
		case PhotonTargets.OthersBuffered:
			class112_2.Method01714();
			class112_2.eventCaching1 = EventCaching.AddToRoomCache;
			Class033.class378_1.Method03577(byteValue102, class338_1.Method00034(), true, class112_2);
			break;
		case PhotonTargets.MasterClient:
			if (Class033.class378_1.Method07350() == Class033.class378_1.Method07365().Method00620())
			{
				Method03787(class338_1.Method00034(), Class033.class378_1.Method07365().Method00620());
				break;
			}
			class112_2.Method01714();
			class112_2.receiverGroup1 = ReceiverGroup.MasterClient;
			Class033.class378_1.Method03577(byteValue102, class338_1.Method00034(), true, class112_2);
			break;
		case PhotonTargets.AllViaServer:
			class112_2.Method01714();
			class112_2.receiverGroup1 = ReceiverGroup.All;
			Class033.class378_1.Method03577(byteValue102, class338_1.Method00034(), true, class112_2);
			if (Class033.Method01096())
			{
				Method03787(class338_1.Method00034(), Class033.class378_1.Method07365().Method00620());
			}
			break;
		case PhotonTargets.AllBufferedViaServer:
			class112_2.Method01714();
			class112_2.receiverGroup1 = ReceiverGroup.All;
			class112_2.eventCaching1 = EventCaching.AddToRoomCache;
			Class033.class378_1.Method03577(byteValue102, class338_1.Method00034(), true, class112_2);
			if (Class033.Method01096())
			{
				Method03787(class338_1.Method00034(), Class033.class378_1.Method07365().Method00620());
			}
			break;
		default:
			Debug.LogError("Unsupported target enum: " + photonTargets6);
			break;
		}
		Class078.Method01811();
		Class078.Method01811();
	}
}
