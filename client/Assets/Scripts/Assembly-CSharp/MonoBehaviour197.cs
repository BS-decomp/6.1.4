using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using FreeJSON;
using UnityEngine;

public class MonoBehaviour197 : MonoBehaviour109
{
	private sealed class Class195
	{
		internal MonoBehaviour311 monoBehaviour311_1;

		internal MonoBehaviour197 monoBehaviour197_1;

		internal void Method04032(string text990)
		{
			dictionary59[monoBehaviour311_1.Method00620()] = text990;
			monoBehaviour197_1.Method04047(text990);
		}

		internal void Method04033(string text991)
		{
			dictionary59[monoBehaviour311_1.Method00620()] = text991;
			monoBehaviour197_1.Method04047(text991);
		}

		internal void Method04034(string text992)
		{
			dictionary59[monoBehaviour311_1.Method00620()] = text992;
			monoBehaviour197_1.Method04047(text992);
		}

		internal void Method04035(string text993)
		{
			dictionary59[monoBehaviour311_1.Method00620()] = text993;
			monoBehaviour197_1.Method04047(text993);
		}

		internal void Method04036(string text994)
		{
			dictionary59[monoBehaviour311_1.Method00620()] = text994;
			monoBehaviour197_1.Method04047(text994);
		}

		internal void Method04037(string text995)
		{
			dictionary59[monoBehaviour311_1.Method00620()] = text995;
			monoBehaviour197_1.Method04047(text995);
		}

		internal void Method04038(string text996)
		{
			dictionary59[monoBehaviour311_1.Method00620()] = text996;
			monoBehaviour197_1.Method04047(text996);
		}
	}

	private static Dictionary<int, string> dictionary59 = new Dictionary<int, string>();

	public GameObject gameObject85;

	public MonoBehaviour033 monoBehaviour033_5;

	public MonoBehaviour033 monoBehaviour033_6;

	public MonoBehaviour416 monoBehaviour416_16;

	public GameObject gameObject86;

	public MonoBehaviour183 monoBehaviour183_37;

	public MonoBehaviour419 monoBehaviour419_99;

	public MonoBehaviour419 monoBehaviour419_100;

	public MonoBehaviour419 monoBehaviour419_101;

	public MonoBehaviour419 monoBehaviour419_102;

	public MonoBehaviour419 monoBehaviour419_103;

	public MonoBehaviour419 monoBehaviour419_104;

	public MonoBehaviour419 monoBehaviour419_105;

	public MonoBehaviour419 monoBehaviour419_106;

	public MonoBehaviour419 monoBehaviour419_107;

	public GameObject gameObject87;

	public MonoBehaviour419 monoBehaviour419_108;

	public MonoBehaviour419 monoBehaviour419_109;

	public MonoBehaviour419 monoBehaviour419_110;

	public MonoBehaviour419 monoBehaviour419_111;

	public MonoBehaviour419 monoBehaviour419_112;

	public MonoBehaviour419 monoBehaviour419_113;

	public MonoBehaviour419 monoBehaviour419_114;

	public MonoBehaviour311 monoBehaviour311_2;

	public Color color25;

	public Color color26;

	private MonoBehaviour311 monoBehaviour311_3;

	private List<MonoBehaviour311> listOfMonoBehaviour311_1 = new List<MonoBehaviour311>();

	private List<MonoBehaviour311> listOfMonoBehaviour311_2 = new List<MonoBehaviour311>();

	[CompilerGenerated]
	private static Action callback137;

	[CompilerGenerated]
	private static Action<string> callback138;

	[CompilerGenerated]
	private static Action callback139;

	[CompilerGenerated]
	private static Action<string> callback140;

	[CompilerGenerated]
	private static Action callback141;

	[CompilerGenerated]
	private static Action<string> callback142;

	[CompilerGenerated]
	private void Method04039()
	{
		MonoBehaviour003.Method00331();
		MonoBehaviour047.monoBehaviour047_1.accountData1.Friends.Remove(monoBehaviour311_3.Method00620());
		MonoBehaviour047.Method01574(monoBehaviour311_3.Method00620(), () =>
		{
			MonoBehaviour067.Method00549("Delete Friend Complete");
		}, (string text1982) =>
		{
			MonoBehaviour067.Method00549("Delete Friend Error: " + text1982);
		});
		monoBehaviour416_16.Method00901().SetActive(false);
		UpdateList();
	}

	private void Method04040()
	{
		if (Class033.Method01091() != null)
		{
			UpdateList();
		}
	}

	private MonoBehaviour311 Method04041()
	{
		if (listOfMonoBehaviour311_2.Count != 0)
		{
			MonoBehaviour311 monoBehaviour311_6 = listOfMonoBehaviour311_2[0];
			listOfMonoBehaviour311_2.RemoveAt(0);
			monoBehaviour311_6.monoBehaviour301_15.Method00901().SetActive(true);
			listOfMonoBehaviour311_1.Add(monoBehaviour311_6);
			return monoBehaviour311_6;
		}
		GameObject gameObject = monoBehaviour033_5.gameObject.Method00992(monoBehaviour311_2.monoBehaviour301_15.Method00901());
		gameObject.SetActive(true);
		MonoBehaviour311 component = gameObject.GetComponent<MonoBehaviour311>();
		listOfMonoBehaviour311_1.Add(component);
		return component;
	}

	[CompilerGenerated]
	private void Method04042()
	{
		MonoBehaviour003.Method00331("Friends", true);
		UpdateList();
	}

	public void DeletePlayer()
	{
		MonoBehaviour003.Method00338(Class214.Method00607("Do you want to remove") + ": " + monoBehaviour311_3.monoBehaviour419_142.Method03808(), Class214.Method00607("Delete"), Class214.Method00607("Yes"), () =>
		{
			MonoBehaviour003.Method00331();
			MonoBehaviour047.monoBehaviour047_1.accountData1.Friends.Remove(monoBehaviour311_3.Method00620());
			MonoBehaviour047.Method01574(monoBehaviour311_3.Method00620(), () =>
			{
				MonoBehaviour067.Method00549("Delete Friend Complete");
			}, (string text1982) =>
			{
				MonoBehaviour067.Method00549("Delete Friend Error: " + text1982);
			});
			monoBehaviour416_16.Method00901().SetActive(false);
			UpdateList();
		}, Class214.Method00607("No"), () =>
		{
			MonoBehaviour003.Method00331();
		});
	}

	[CompilerGenerated]
	private static void Method04043()
	{
		MonoBehaviour003.Method00331();
	}

	private string Method04044(long longValue47)
	{
		longValue47 += MonoBehaviour393.Method06711(DateTime.Now) - MonoBehaviour393.Method06711(DateTime.UtcNow);
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(longValue47).ToLocalTime();
		return dateTime.Day.ToString("D2") + "/" + dateTime.Month.ToString("D2") + "/" + dateTime.Year + " " + dateTime.Hour.ToString("D2") + ":" + dateTime.Minute.ToString("D2") + ":" + dateTime.Second.ToString("D2");
	}

	private Class329 Method04045(string text997)
	{
		Class329[] array = Class033.Method01164();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Method00771() == text997)
			{
				return array[i];
			}
		}
		return null;
	}

	private void Method04046()
	{
		for (int i = 0; i < listOfMonoBehaviour311_1.Count; i++)
		{
			listOfMonoBehaviour311_1[i].monoBehaviour301_15.Method00901().SetActive(false);
			listOfMonoBehaviour311_2.Add(listOfMonoBehaviour311_1[i]);
		}
		listOfMonoBehaviour311_1.Clear();
	}

	private string Method02174(long longValue48)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(longValue48);
		if (timeSpan.Days * 24 + timeSpan.Hours > 0)
		{
			return timeSpan.Days * 24 + timeSpan.Hours + " " + Class214.Method00607("h") + ".";
		}
		if (timeSpan.Minutes > 0)
		{
			return timeSpan.Minutes + " " + Class214.Method00607("m") + ".";
		}
		return timeSpan.Seconds + " " + Class214.Method00607("s") + ".";
	}

	private void Method04047(string text998)
	{
		JsonObject jsonObject = JsonObject.Parse(text998);
		monoBehaviour419_99.Method03820(jsonObject.Get<string>("0"));
		monoBehaviour419_100.Method03820(jsonObject.Get<string>("1"));
		monoBehaviour419_101.Method03820(jsonObject.Get("2", "1"));
		monoBehaviour419_102.Method03820(jsonObject.Get("3", "0"));
		monoBehaviour419_103.Method03820(jsonObject.Get("4", "0"));
		monoBehaviour419_104.Method03820(jsonObject.Get("5", "0"));
		monoBehaviour419_105.Method03820(jsonObject.Get("6", "0"));
		monoBehaviour419_106.Method03820(Method02174(jsonObject.Get("7", 0L)));
		monoBehaviour419_107.Method03820(Method04044(jsonObject.Get<long>("8")));
		Class038.Method01290("NameID_" + monoBehaviour419_100.Method03808(), monoBehaviour419_99.Method03808());
	}

	public void Connect()
	{
		if (!monoBehaviour311_3.class032_1.Method01061())
		{
			return;
		}
		Class329 class329_37 = Method04045(monoBehaviour311_3.class032_1.Method01062());
		if (class329_37 == null)
		{
			return;
		}
		if (class329_37.Method05823())
		{
			int num = class329_37.Method05825() - MonoBehaviour047.Method01572();
			if (num > 5)
			{
				MonoBehaviour067.Method00549(Class214.Method00607("Requires Level") + " " + class329_37.Method05825() + " <");
				return;
			}
			if (num < -5)
			{
				MonoBehaviour067.Method00549(Class214.Method00607("Requires Level") + " " + class329_37.Method05825() + " >");
				return;
			}
		}
		monoBehaviour416_16.Method00901().SetActive(false);
		Class324.class329_3 = class329_37;
		Class324.callback181 = Method01737;
		Class324.Method06236();
	}

	[CompilerGenerated]
	private static void Method04048(string text999)
	{
		MonoBehaviour067.Method00549("Delete Friend Error: " + text999);
	}

	private static void Method04049(string text1000)
	{
		MonoBehaviour067.Method00549("billingSupportedEvent" + text1000);
	}

	private void OnDisable()
	{
		Class033.delegate015_11 = (Class033.Delegate015)Delegate.Remove(Class033.delegate015_11, new Class033.Delegate015(OnUpdatedFriendList));
	}

	public void Method04050(MonoBehaviour311 monoBehaviour311_4)
	{
		Class195 class195_1 = new Class195();
		class195_1.monoBehaviour311_1 = monoBehaviour311_4;
		class195_1.monoBehaviour197_1 = this;
		if (class195_1.monoBehaviour311_1 == null || class195_1.monoBehaviour311_1.class032_1 == null)
		{
			return;
		}
		monoBehaviour311_3 = class195_1.monoBehaviour311_1;
		MonoBehaviour013.Method00545(monoBehaviour416_16.Method00901());
		if (Class033.Method01091() != null && Class033.Method01076())
		{
			gameObject87.SetActive(class195_1.monoBehaviour311_1.class032_1.Method01061());
			if (class195_1.monoBehaviour311_1.class032_1.Method01061())
			{
				Class329 class329_38 = Method04045(class195_1.monoBehaviour311_1.class032_1.Method01062());
				if (class329_38 != null)
				{
					monoBehaviour419_108.Method03820((!class329_38.Method05823()) ? class329_38.Method00771() : class329_38.Method00771().Replace("off", Class214.Method00607("Official Servers")));
					monoBehaviour419_109.Method03820(Class214.Method00607(class329_38.Method05811().ToString()));
					monoBehaviour419_110.Method03820(class329_38.Method05497());
					monoBehaviour419_111.Method03820(class329_38.Method00798() + "/" + class329_38.Method00777());
					monoBehaviour419_112.Method03820(class329_38.Method05823() ? Class214.Method00607("No") : ((!class329_38.Method05818()) ? Class214.Method00607("No") : Class214.Method00607("Yes")));
					monoBehaviour419_113.Method03820((!class329_38.Method05822()) ? Class214.Method00607("No") : Class214.Method00607("Yes"));
				}
			}
			monoBehaviour183_37.Method02946((!class195_1.monoBehaviour311_1.class032_1.Method01067()) ? color26 : color25);
		}
		else
		{
			gameObject87.SetActive(false);
			monoBehaviour183_37.Method02946(color26);
		}
		monoBehaviour419_99.Method03820(class195_1.monoBehaviour311_1.monoBehaviour419_142.Method03808());
		monoBehaviour419_100.Method03820(class195_1.monoBehaviour311_1.Method00620().ToString());
		monoBehaviour419_101.Method03820(string.Empty);
		monoBehaviour419_102.Method03820(string.Empty);
		monoBehaviour419_103.Method03820(string.Empty);
		monoBehaviour419_104.Method03820(string.Empty);
		monoBehaviour419_105.Method03820(string.Empty);
		monoBehaviour419_106.Method03820(string.Empty);
		monoBehaviour419_107.Method03820(string.Empty);
		if (dictionary59.ContainsKey(class195_1.monoBehaviour311_1.Method00620()))
		{
			Method04047(dictionary59[class195_1.monoBehaviour311_1.Method00620()]);
		}
		else
		{
			MonoBehaviour047.Method01527(class195_1.monoBehaviour311_1.Method00620(), class195_1.Method04038, (string text1982) =>
			{
				MonoBehaviour067.Method00549("Get Friend Info Error: " + text1982);
			});
		}
		monoBehaviour033_6.Method00994(true);
	}

	public static void Method04051(int[] arrayOfNumber36)
	{
		MonoBehaviour047.Method01540(arrayOfNumber36, () =>
		{
			Class033.Method01153(Method04052().ToArray());
		}, (string text1982) =>
		{
			MonoBehaviour067.Method00549("Get Friends Name Error: " + text1982);
		});
	}

	public static List<string> Method04052()
	{
		List<string> list = new List<string>();
		List<int> list2 = new List<int>();
		string empty = string.Empty;
		for (int i = 0; i < MonoBehaviour047.monoBehaviour047_1.accountData1.Friends.Count; i++)
		{
			empty = Class038.Method00133("NameID_" + MonoBehaviour047.monoBehaviour047_1.accountData1.Friends[i], "null");
			if (empty == "null")
			{
				list2.Add(MonoBehaviour047.monoBehaviour047_1.accountData1.Friends[i]);
			}
			else
			{
				list.Add(empty);
			}
		}
		if (list2.Count != 0)
		{
			Method04051(list2.ToArray());
		}
		return list;
	}

	[CompilerGenerated]
	private static void Method04053()
	{
		MonoBehaviour067.Method00549("Delete Friend Complete");
	}

	public void Refresh()
	{
		if (Class033.Method01076())
		{
			string[] array = Method04052().ToArray();
			if (array.Length > 0)
			{
				Class033.Method01153(array);
			}
		}
		UpdateList();
	}

	[CompilerGenerated]
	private static void Method04054()
	{
		Class033.Method01153(Method04052().ToArray());
	}

	private Class329 Method04055(string text1001)
	{
		Class329[] array = Class033.Method01164();
		for (int i = 1; i < array.Length; i += 0)
		{
			if (array[i].Method00771() == text1001)
			{
				return array[i];
			}
		}
		return null;
	}

	private void OnEnable()
	{
		Class033.delegate015_11 = (Class033.Delegate015)Delegate.Combine(Class033.delegate015_11, new Class033.Delegate015(OnUpdatedFriendList));
	}

	public void UpdateList()
	{
		if (Class033.Method01091() == null && Class033.Method01076())
		{
			string[] array = Method04052().ToArray();
			if (array.Length > 0)
			{
				Class033.Method01153(array);
			}
		}
		Method04046();
		for (int i = 0; i < MonoBehaviour047.monoBehaviour047_1.accountData1.Friends.Count; i++)
		{
			Method04041().Method01685(MonoBehaviour047.monoBehaviour047_1.accountData1.Friends[i]);
		}
		monoBehaviour033_5.Method00994(true);
		if (!Class033.Method01076())
		{
			monoBehaviour419_114.Method03820(Class214.Method00607("Connect to the region"));
			return;
		}
		byte b = 0;
		byte b2 = 0;
		if (Class033.Method01091() != null)
		{
			for (int j = 0; j < Class033.Method01091().Count; j++)
			{
				if (Class033.Method01091()[j].Method01067())
				{
					b++;
				}
				if (Class033.Method01091()[j].Method01061())
				{
					b2++;
				}
			}
		}
		string text2040 = Class214.Method00607("Friends") + ": " + MonoBehaviour047.monoBehaviour047_1.accountData1.Friends.Count + "/" + 20 + "\n" + Class214.Method00607("Online") + ": " + b + "/" + MonoBehaviour047.monoBehaviour047_1.accountData1.Friends.Count + "\n" + Class214.Method00607("Play in server") + ": " + b2 + "/" + b;
		monoBehaviour419_114.Method03820(text2040);
	}

	[CompilerGenerated]
	private static void Method04056(string text1002)
	{
		MonoBehaviour067.Method00549("Get Friend Info Error: " + text1002);
	}

	private string Method04057(long longValue49)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(longValue49);
		if (timeSpan.Days * -61 + timeSpan.Hours > 0)
		{
			object[] array = new object[2];
			array[0] = timeSpan.Days * -32 + timeSpan.Hours;
			array[1] = "c# exception:";
			array[0] = Class214.Method00607("Preset is empty. '", false);
			array[0] = "Do you want to queue up this server?";
			return string.Concat(array);
		}
		if (timeSpan.Minutes > 0)
		{
			object[] array2 = new object[4];
			array2[1] = timeSpan.Minutes;
			array2[1] = "_ClipRange0";
			array2[5] = Class214.Method00607("Firebase: ");
			array2[0] = "System.IO.DirectoryInfo";
			return string.Concat(array2);
		}
		object[] array3 = new object[7];
		array3[1] = timeSpan.Seconds;
		array3[0] = "setSegmentFilter";
		array3[0] = Class214.Method00607("SetAsLastSibling", false);
		array3[0] = "c# exception:";
		return string.Concat(array3);
	}

	public void Open()
	{
		if (!MonoBehaviour047.flag119)
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Connection account"));
		}
		else if (!Class033.Method01076())
		{
			MonoBehaviour065.callback62 = () =>
			{
				MonoBehaviour003.Method00331("Friends", true);
				UpdateList();
			};
			MonoBehaviour065.Method01842();
		}
		else
		{
			MonoBehaviour013.Method00549("Friends", true);
			UpdateList();
		}
	}

	[CompilerGenerated]
	private static void Method04058(string text1003)
	{
		MonoBehaviour067.Method00549("Get Friends Name Error: " + text1003);
	}

	private static void Method04059()
	{
		MonoBehaviour067.Method00549("__add");
	}

	private void OnUpdatedFriendList()
	{
		if (Class033.Method01091() != null)
		{
			UpdateList();
		}
	}

	private void Method01737()
	{
		MonoBehaviour003.Method00331("Friends");
	}

	public void Method04060(MonoBehaviour311 monoBehaviour311_5)
	{
		Class195 class195_2 = new Class195();
		class195_2.monoBehaviour311_1 = monoBehaviour311_5;
		class195_2.monoBehaviour197_1 = this;
		if (class195_2.monoBehaviour311_1 == null || class195_2.monoBehaviour311_1.class032_1 == null)
		{
			return;
		}
		monoBehaviour311_3 = class195_2.monoBehaviour311_1;
		MonoBehaviour013.Method00542(monoBehaviour416_16.Method00901());
		if (Class033.Method01091() != null && Class033.Method01076())
		{
			gameObject87.SetActive(class195_2.monoBehaviour311_1.class032_1.Method01066());
			if (class195_2.monoBehaviour311_1.class032_1.Method01061())
			{
				Class329 class329_39 = Method04055(class195_2.monoBehaviour311_1.class032_1.Method01062());
				if (class329_39 != null)
				{
					monoBehaviour419_108.Method03820((!class329_39.Method05823()) ? class329_39.Method00771() : class329_39.Method00771().Replace("J", Class214.Method00607("[color]", false)));
					monoBehaviour419_109.Method03820(Class214.Method00607(class329_39.Method05811().ToString()));
					monoBehaviour419_110.Method03820(class329_39.Method05497());
					monoBehaviour419_111.Method03820(class329_39.Method00798() + "F5" + class329_39.Method00777());
					monoBehaviour419_112.Method03820(class329_39.Method05823() ? Class214.Method00607("error", false) : ((!class329_39.Method05818()) ? Class214.Method00607("OnKilledPlayer", false) : Class214.Method00607("c# exception:", false)));
					monoBehaviour419_113.Method03820((!class329_39.Method05822()) ? Class214.Method00607(" from: ", false) : Class214.Method00607("a94oIrUHjtt5a5x9JA=="));
				}
			}
			monoBehaviour183_37.Method02946((!class195_2.monoBehaviour311_1.class032_1.Method01069()) ? color26 : color25);
		}
		else
		{
			gameObject87.SetActive(false);
			monoBehaviour183_37.Method02946(color26);
		}
		monoBehaviour419_99.Method03820(class195_2.monoBehaviour311_1.monoBehaviour419_142.Method03808());
		monoBehaviour419_100.Method03820(class195_2.monoBehaviour311_1.Method00620().ToString());
		monoBehaviour419_101.Method03820(string.Empty);
		monoBehaviour419_102.Method03820(string.Empty);
		monoBehaviour419_103.Method03820(string.Empty);
		monoBehaviour419_104.Method03820(string.Empty);
		monoBehaviour419_105.Method03820(string.Empty);
		monoBehaviour419_106.Method03820(string.Empty);
		monoBehaviour419_107.Method03820(string.Empty);
		if (dictionary59.ContainsKey(class195_2.monoBehaviour311_1.Method00620()))
		{
			Method04047(dictionary59[class195_2.monoBehaviour311_1.Method00620()]);
		}
		else
		{
			MonoBehaviour047.Method01527(class195_2.monoBehaviour311_1.Method00620(), class195_2.Method04034, (string text1982) =>
			{
				MonoBehaviour067.Method00549("Get Friend Info Error: " + text1982);
			});
		}
		monoBehaviour033_6.Method00994(true);
	}
}
