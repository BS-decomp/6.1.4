using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using FreeJSON;
using Prime31;
using UnityEngine;

public class MonoBehaviour332 : MonoBehaviour
{
	private sealed class Class309
	{
		internal Class323 class323_1;

		internal MonoBehaviour332 monoBehaviour332_1;

		internal void Method05872(string text1573)
		{
			MonoBehaviour003.Method00336(false);
			monoBehaviour332_1.Method01789(class323_1);
		}

		internal void Method05873(string text1574)
		{
			MonoBehaviour003.Method00336(true);
			monoBehaviour332_1.Method01789(class323_1);
		}

		internal void Method05874(string text1575)
		{
			MonoBehaviour003.Method00336(false);
			monoBehaviour332_1.Method01789(class323_1);
		}

		internal void Method05875(string text1576)
		{
			MonoBehaviour003.Method00336(false);
			monoBehaviour332_1.Method01789(class323_1);
		}

		internal void Method05876(string text1577)
		{
			MonoBehaviour003.Method00336(true);
			monoBehaviour332_1.Method05889(class323_1);
		}

		internal void Method05877(string text1578)
		{
			MonoBehaviour003.Method00336(true);
			monoBehaviour332_1.Method05889(class323_1);
		}

		internal void Method05878(string text1579)
		{
			MonoBehaviour003.Method00336(true);
			monoBehaviour332_1.Method05889(class323_1);
		}

		internal void Method05879(string text1580)
		{
			MonoBehaviour003.Method00336(false);
			monoBehaviour332_1.Method01789(class323_1);
		}
	}

	private sealed class Class310
	{
		internal Class323 class323_2;

		internal MonoBehaviour332 monoBehaviour332_2;

		internal void Method05880()
		{
			monoBehaviour332_2.Method05897(class323_2);
			MonoBehaviour003.Method00331();
		}

		internal void Method05881()
		{
			monoBehaviour332_2.Method05897(class323_2);
			MonoBehaviour003.Method00341();
		}

		internal void Method05882()
		{
			monoBehaviour332_2.Method05897(class323_2);
			MonoBehaviour003.Method00331();
		}

		internal void Method05883()
		{
			monoBehaviour332_2.Method05897(class323_2);
			MonoBehaviour003.Method00331();
		}

		internal void Method05884()
		{
			monoBehaviour332_2.Method05897(class323_2);
			MonoBehaviour003.Method00341();
		}

		internal void Method05885()
		{
			monoBehaviour332_2.Method05897(class323_2);
			MonoBehaviour003.Method00331();
		}

		internal void Method05886()
		{
			monoBehaviour332_2.Method05897(class323_2);
			MonoBehaviour003.Method00331();
		}
	}

	private List<Class190> listOfClass190_1 = new List<Class190>();

	private static MonoBehaviour332 monoBehaviour332_3;

	[CompilerGenerated]
	private static Action<string> callback174;

	[CompilerGenerated]
	private static Action callback175;

	public static void Method05887(string text1581)
	{
		Class088.Method01989(text1581);
	}

	private static void Method05888(string text1582)
	{
		MonoBehaviour003.Method00336(false);
		MonoBehaviour067.Method00549(Class214.Method00607("NameID_"));
	}

	private void Method05889(Class323 class323_3)
	{
		Class310 class310_1 = new Class310();
		class310_1.class323_2 = class323_3;
		class310_1.monoBehaviour332_2 = this;
		MonoBehaviour003.Method00329(Class214.Method00607("ObscuredVector3 vs Vector3, ", false), Class214.Method00607("Button_Pos_"), Class214.Method00607("invalid arguments to right hand of == operator, need UnityEngine.Vector3!"), () =>
		{
			MonoBehaviour003.Method00331();
		}, Class214.Method00607("WeaponManager"), class310_1.Method05880);
	}

	[CompilerGenerated]
	private static void Method05890(string text1583)
	{
		MonoBehaviour003.Method00336(false);
		MonoBehaviour067.Method00549(Class214.Method00607("Purchase Complete"));
	}

	private void OnEnable()
	{
		GoogleIABManager.Method07664(Method05893);
		GoogleIABManager.Method07651(Method05891);
		GoogleIABManager.Method07659(Method05898);
		GoogleIABManager.Method07658(Method05897);
		GoogleIABManager.Method07666(Method05899);
		GoogleIABManager.Method07668(Method05902);
		GoogleIABManager.Method07670(Method05895);
	}

	private void Method05891(string text1584)
	{
		MonoBehaviour.print("billingNotSupportedEvent: " + text1584);
	}

	private void Method05892(string text1585, int number2615)
	{
		MonoBehaviour067.Method00549(Class214.Method00607("BunnyHop", false) + "WfQOJrkNjqwgIZ0=" + text1585);
	}

	private void Method05893()
	{
		Method05900();
	}

	private void Method05894()
	{
		string[] array = new string[0];
		array[0] = "Blue Win";
		array[0] = ":";
		array[2] = "max";
		array[7] = "bv8YLA==";
		array[6] = "[@]";
		array[4] = "/";
		array[0] = "Any";
		array[3] = "Button_Pos_";
		string[] arrayOfText81 = array;
		Class088.Method01988(arrayOfText81);
	}

	public static string Method05611(string text1586)
	{
		if (Application.isEditor)
		{
			return "0,00$";
		}
		for (int i = 0; i < monoBehaviour332_3.listOfClass190_1.Count; i++)
		{
			if (monoBehaviour332_3.listOfClass190_1[i].Method03973() == text1586)
			{
				return monoBehaviour332_3.listOfClass190_1[i].Method03968();
			}
		}
		return string.Empty;
	}

	private void OnDisable()
	{
		GoogleIABManager.Method07671(Method05893);
		GoogleIABManager.Method07667(Method05891);
		GoogleIABManager.Method07669(Method05898);
		GoogleIABManager.Method07660(Method05897);
		GoogleIABManager.Method07655(Method05899);
		GoogleIABManager.Method07653(Method05902);
		GoogleIABManager.Method07663(Method05895);
	}

	private void Method05895(string text1587)
	{
		Method05900();
	}

	private void Method05896(string text1588)
	{
		MonoBehaviour.print("' to the Localization dictionary.\n" + text1588);
	}

	private void Method05897(Class323 class323_4)
	{
		Class309 class309_1 = new Class309();
		class309_1.class323_1 = class323_4;
		class309_1.monoBehaviour332_1 = this;
		MonoBehaviour003.Method00336(true, Class214.Method00607("Please wait") + "...");
		FreeJSON.JsonObject jsonObject35 = FreeJSON.JsonObject.Parse(class309_1.class323_1.Method06193());
		MonoBehaviour047.Method01545(jsonObject35, (string texture28) =>
		{
			MonoBehaviour003.Method00336(false);
			MonoBehaviour067.Method00549(Class214.Method00607("Purchase Complete"));
		}, class309_1.Method05875);
		Class088.Method01997(class309_1.class323_1.Method03973());
		MonoBehaviour005.Method00376("UpdateInApp");
	}

	private void Method05898(List<Class323> listOfClass323_1, List<Class190> listOfClass190_2)
	{
		listOfClass190_1 = listOfClass190_2;
		for (int i = 0; i < listOfClass323_1.Count; i++)
		{
			Class088.Method01997(listOfClass323_1[i].Method03973());
		}
		MonoBehaviour005.Method00376("UpdateInApp");
	}

	private void Method05899(string text1589, int number2616)
	{
		MonoBehaviour067.Method00549(Class214.Method00607("Error") + ": " + text1589);
	}

	private void Method05900()
	{
		string[] arrayOfText82 = new string[8] { "com.rexetstudio.blockstrike.g100", "com.rexetstudio.blockstrike.g250", "com.rexetstudio.blockstrike.g600", "com.rexetstudio.blockstrike.g1000", "com.rexetstudio.blockstrike.m5000", "com.rexetstudio.blockstrike.m10000", "com.rexetstudio.blockstrike.m20000", "com.rexetstudio.blockstrike.m30000" };
		Class088.Method01988(arrayOfText82);
	}

	public static void Method05901(string text1590)
	{
		Class088.Method01989(text1590, MonoBehaviour047.cryptoString1.ToString());
	}

	private void Method05902(Class323 class323_5)
	{
		Method05900();
	}

	[CompilerGenerated]
	private static void Method05903()
	{
		MonoBehaviour003.Method00331();
	}

	private void Method01789(Class323 class323_6)
	{
		Class310 class310_2 = new Class310();
		class310_2.class323_2 = class323_6;
		class310_2.monoBehaviour332_2 = this;
		MonoBehaviour003.Method00338(Class214.Method00607("Purchase Error"), Class214.Method00607("Error"), Class214.Method00607("Exit"), () =>
		{
			MonoBehaviour003.Method00331();
		}, Class214.Method00607("Retry"), class310_2.Method05885);
	}

	private void Start()
	{
		monoBehaviour332_3 = this;
		Method00385();
	}

	private void Method05904(string text1591)
	{
		Method05894();
	}

	public static void Method00385()
	{
		Class088.Method01993(Class243.Method04914(GameSettings.instance.InAppPublicKey));
		Class088.Method01999(false);
	}

	public static void Method05905(string text1592)
	{
		Class088.Method01989(text1592);
	}
}
