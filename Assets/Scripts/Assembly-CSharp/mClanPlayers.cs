using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BestHTTP;
using FreeJSON;
using UnityEngine;

[Serializable]
public class mClanPlayers
{
	private sealed class Class384
	{
		internal MonoBehaviour116 monoBehaviour116_1;

		internal mClanPlayers mClanPlayers2;

		internal void Method07733(string text1969)
		{
			cachePlayerInfo[monoBehaviour116_1.Method02747()] = text1969;
			mClanPlayers2.Method07742(text1969);
		}

		internal void Method07734(string text1970)
		{
			cachePlayerInfo[monoBehaviour116_1.Method02747()] = text1970;
			mClanPlayers2.Method07742(text1970);
		}

		internal void Method07735(string text1971)
		{
			cachePlayerInfo[monoBehaviour116_1.Method02747()] = text1971;
			mClanPlayers2.Method07742(text1971);
		}

		internal void Method07736(string text1972)
		{
			cachePlayerInfo[monoBehaviour116_1.Method02747()] = text1972;
			mClanPlayers2.Method07742(text1972);
		}

		internal void Method07737(string text1973)
		{
			cachePlayerInfo[monoBehaviour116_1.Method02747()] = text1973;
			mClanPlayers2.Method07742(text1973);
		}

		internal void Method07738(string text1974)
		{
			cachePlayerInfo[monoBehaviour116_1.Method00620()] = text1974;
			mClanPlayers2.Method07742(text1974);
		}
	}

	private static Dictionary<int, string> cachePlayerInfo = new Dictionary<int, string>();

	public GameObject panel;

	public MonoBehaviour033 grid;

	public GameObject leavePlayerButton;

	public GameObject deleteClanButton;

	public MonoBehaviour416 statsPanel;

	public MonoBehaviour419 playerStatsNameLabel;

	public MonoBehaviour419 playerStatsIDLabel;

	public MonoBehaviour419 playerStatsLevelLabel;

	public MonoBehaviour419 playerStatsXPLabel;

	public MonoBehaviour419 playerStatsDeathsLabel;

	public MonoBehaviour419 playerStatsKillsLabel;

	public MonoBehaviour419 playerStatsHeadshotLabel;

	public MonoBehaviour419 playerStatsTimeLabel;

	public MonoBehaviour419 playerStatsLastLoginLabel;

	public MonoBehaviour116 container;

	private MonoBehaviour116 selectPlayer;

	private List<MonoBehaviour116> activeContainers = new List<MonoBehaviour116>();

	private List<MonoBehaviour116> deactiveContainers = new List<MonoBehaviour116>();

	private MonoBehaviour116 Method04041()
	{
		if (deactiveContainers.Count != 0)
		{
			MonoBehaviour116 monoBehaviour116_4 = deactiveContainers[0];
			deactiveContainers.RemoveAt(0);
			monoBehaviour116_4.monoBehaviour301_7.Method00901().SetActive(true);
			activeContainers.Add(monoBehaviour116_4);
			return monoBehaviour116_4;
		}
		GameObject gameObject = grid.gameObject.Method00992(container.monoBehaviour301_7.Method00901());
		gameObject.SetActive(true);
		MonoBehaviour116 component = gameObject.GetComponent<MonoBehaviour116>();
		activeContainers.Add(component);
		return component;
	}

	[CompilerGenerated]
	private static void Method07739(string text1975)
	{
		MonoBehaviour067.Method00549(Class214.Method00607("Error") + ": " + text1975);
	}

	public void Method02155()
	{
		Method01024();
	}

	public void Method07740()
	{
		MonoBehaviour003.Method00329(Class214.Method00607("ChangeName", false), Class214.Method00607("UnityGameObjectName"), Class214.Method00607("eu"), Method07750, Class214.Method00607("c# exception:"), () =>
		{
			MonoBehaviour003.Method00331();
		});
	}

	public void Method06913()
	{
		MonoBehaviour003.Method00338(Class214.Method00607("Do you want to remove") + ": " + selectPlayer.monoBehaviour419_82.Method03808(), Class214.Method00607("Delete"), Class214.Method00607("Yes"), () =>
		{
			MonoBehaviour003.Method00331();
			Class360.Method06913(selectPlayer.Method00620(), () =>
			{
			}, (string text1982) =>
			{
				MonoBehaviour067.Method00549(Class214.Method00607("Error") + ": " + text1982);
			});
			statsPanel.Method00901().SetActive(false);
			Method01024();
		}, Class214.Method00607("No"), () =>
		{
			MonoBehaviour003.Method00331();
		});
	}

	private void Method04046()
	{
		for (int i = 0; i < activeContainers.Count; i++)
		{
			activeContainers[i].monoBehaviour301_7.Method00901().SetActive(false);
			deactiveContainers.Add(activeContainers[i]);
		}
		activeContainers.Clear();
	}

	private static void Method07741(string text1976)
	{
		MonoBehaviour067.Method00549(Class214.Method00607(":") + "Region" + text1976);
	}

	private void Method07742(string text1977)
	{
		JsonObject jsonObject = JsonObject.Parse(text1977);
		playerStatsNameLabel.Method03820(jsonObject.Get<string>("0"));
		playerStatsIDLabel.Method03820(jsonObject.Get<string>("1"));
		playerStatsLevelLabel.Method03820(jsonObject.Get("2", "1"));
		playerStatsXPLabel.Method03820(jsonObject.Get("3", "0"));
		playerStatsDeathsLabel.Method03820(jsonObject.Get("4", "0"));
		playerStatsKillsLabel.Method03820(jsonObject.Get("5", "0"));
		playerStatsHeadshotLabel.Method03820(jsonObject.Get("6", "0"));
		playerStatsTimeLabel.Method03820(Method02174(jsonObject.Get("7", 0L)));
		playerStatsLastLoginLabel.Method03820(Method04044(jsonObject.Get<long>("8")));
		Class038.Method01290("NameID_" + playerStatsIDLabel.Method03808(), playerStatsNameLabel.Method03808());
	}

	[CompilerGenerated]
	private void Method07743()
	{
		Method01024();
	}

	public void Method04050(MonoBehaviour116 monoBehaviour116_3)
	{
		Class384 class384_1 = new Class384();
		class384_1.monoBehaviour116_1 = monoBehaviour116_3;
		class384_1.mClanPlayers2 = this;
		if (class384_1.monoBehaviour116_1 == null)
		{
			return;
		}
		selectPlayer = class384_1.monoBehaviour116_1;
		MonoBehaviour013.Method00545(statsPanel.Method00901());
		playerStatsNameLabel.Method03820(class384_1.monoBehaviour116_1.monoBehaviour419_82.Method03808());
		playerStatsIDLabel.Method03820(class384_1.monoBehaviour116_1.Method00620().ToString());
		playerStatsLevelLabel.Method03820(string.Empty);
		playerStatsXPLabel.Method03820(string.Empty);
		playerStatsDeathsLabel.Method03820(string.Empty);
		playerStatsKillsLabel.Method03820(string.Empty);
		playerStatsHeadshotLabel.Method03820(string.Empty);
		playerStatsTimeLabel.Method03820(string.Empty);
		playerStatsLastLoginLabel.Method03820(string.Empty);
		if (cachePlayerInfo.ContainsKey(class384_1.monoBehaviour116_1.Method00620()))
		{
			Method07742(cachePlayerInfo[class384_1.monoBehaviour116_1.Method00620()]);
			return;
		}
		MonoBehaviour047.Method01527(class384_1.monoBehaviour116_1.Method00620(), class384_1.Method07738, (string text1982) =>
		{
			MonoBehaviour067.Method00549("Get Friend Info Error: " + text1982);
		});
	}

	[CompilerGenerated]
	private static void Method07744()
	{
		MonoBehaviour003.Method00327(Class214.Method00607("Please wait") + "...");
		Class360.Method06913(CryptoInt2.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.ID), () =>
		{
			HTTPManager.AbortAll(true);
			MonoBehaviour003.Method00331("Menu");
			MonoBehaviour005.Method00376("AccountUpdate");
		}, (string text1982) =>
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Error") + ": " + text1982);
		});
		Class360.Method00040();
		MonoBehaviour047.monoBehaviour047_1.accountData1.Clan = CryptoString.Method00074(string.Empty);
	}

	[CompilerGenerated]
	private static void Method07745(string text1978)
	{
		MonoBehaviour067.Method00549("Get Friends Name Error: " + text1978);
	}

	[CompilerGenerated]
	private static void Method07746()
	{
		MonoBehaviour003.Method00331();
	}

	public void Method07747()
	{
		MonoBehaviour003.Method00338(Class214.Method00607("Do you really want to leave the clan?"), Class214.Method00607("Delete"), Class214.Method00607("Yes"), () =>
		{
			MonoBehaviour003.Method00327(Class214.Method00607("Please wait") + "...");
			Class360.Method06913(CryptoInt2.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.ID), () =>
			{
				HTTPManager.AbortAll(true);
				MonoBehaviour003.Method00331("Menu");
				MonoBehaviour005.Method00376("AccountUpdate");
			}, (string text1982) =>
			{
				MonoBehaviour067.Method00549(Class214.Method00607("Error") + ": " + text1982);
			});
			Class360.Method00040();
			MonoBehaviour047.monoBehaviour047_1.accountData1.Clan = CryptoString.Method00074(string.Empty);
		}, Class214.Method00607("No"), () =>
		{
			MonoBehaviour003.Method00331();
		});
	}

	[CompilerGenerated]
	private static void Method07748(string text1979)
	{
		MonoBehaviour067.Method00549("Get Friend Info Error: " + text1979);
	}

	public void Method01024()
	{
		Method04046();
		if (Class360.number883 == CryptoInt2.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.ID))
		{
			leavePlayerButton.SetActive(false);
			deleteClanButton.SetActive(true);
		}
		else
		{
			leavePlayerButton.SetActive(true);
			deleteClanButton.SetActive(false);
		}
		for (int i = 0; i < Class360.listOfNumber16.Count; i++)
		{
			Method04041().Method01685(Class360.listOfNumber16[i]);
		}
		grid.Method00994(true);
		Method07757();
	}

	private static void Method07749()
	{
		MonoBehaviour003.Method00341();
	}

	private static void Method07750()
	{
		MonoBehaviour003.Method00328(Class214.Method00607("No peer to communicate with. ") + "/files/Custom Player Skins");
		Class360.Method06914(() =>
		{
			HTTPManager.AbortAll(true);
			MonoBehaviour003.Method00331("Menu");
			MonoBehaviour005.Method00376("AccountUpdate");
		}, (string text1982) =>
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Error") + ": " + text1982);
		});
		Class360.Method00040();
		MonoBehaviour047.monoBehaviour047_1.accountData1.Clan = CryptoString.Method00074(string.Empty);
	}

	private string Method02174(long longValue73)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(longValue73);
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

	[CompilerGenerated]
	private static void Method07751(string text1980)
	{
		MonoBehaviour067.Method00549(Class214.Method00607("Error") + ": " + text1980);
	}

	public void Method06914()
	{
		MonoBehaviour003.Method00338(Class214.Method00607("Do you really want to delete the clan?"), Class214.Method00607("Delete"), Class214.Method00607("Yes"), () =>
		{
			MonoBehaviour003.Method00327(Class214.Method00607("Please wait") + "...");
			Class360.Method06914(() =>
			{
				HTTPManager.AbortAll(true);
				MonoBehaviour003.Method00331("Menu");
				MonoBehaviour005.Method00376("AccountUpdate");
			}, (string text1982) =>
			{
				MonoBehaviour067.Method00549(Class214.Method00607("Error") + ": " + text1982);
			});
			Class360.Method00040();
			MonoBehaviour047.monoBehaviour047_1.accountData1.Clan = CryptoString.Method00074(string.Empty);
		}, Class214.Method00607("No"), () =>
		{
			MonoBehaviour003.Method00331();
		});
	}

	[CompilerGenerated]
	private static void Method07752()
	{
		HTTPManager.AbortAll(true);
		MonoBehaviour003.Method00331("Menu");
		MonoBehaviour005.Method00376("AccountUpdate");
	}

	[CompilerGenerated]
	private static void Method07753()
	{
		HTTPManager.AbortAll(true);
		MonoBehaviour003.Method00331("Menu");
		MonoBehaviour005.Method00376("AccountUpdate");
	}

	private static void Method07754()
	{
		HTTPManager.AbortAll(true);
		MonoBehaviour003.Method00331("-");
		MonoBehaviour005.Method00376("[-]");
	}

	[CompilerGenerated]
	private static void Method07755()
	{
	}

	[CompilerGenerated]
	private static void Method07756()
	{
		MonoBehaviour003.Method00331();
	}

	private void Method07757()
	{
		List<int> list = new List<int>();
		string text = string.Empty;
		for (int i = 0; i < Class360.listOfNumber16.Count; i++)
		{
			if (Class360.listOfNumber16[i] == CryptoInt2.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.ID))
			{
				Class038.Method01290("NameID_" + Class360.listOfNumber16[i], CryptoString.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.AccountName));
			}
			else
			{
				text = Class038.Method00133("NameID_" + Class360.listOfNumber16[i], "null");
			}
			if (text == "null")
			{
				list.Add(Class360.listOfNumber16[i]);
			}
		}
		if (list.Count != 0)
		{
			Method07763(list.ToArray());
		}
	}

	[CompilerGenerated]
	private static void Method07758()
	{
		MonoBehaviour003.Method00327(Class214.Method00607("Please wait") + "...");
		Class360.Method06914(() =>
		{
			HTTPManager.AbortAll(true);
			MonoBehaviour003.Method00331("Menu");
			MonoBehaviour005.Method00376("AccountUpdate");
		}, (string text1982) =>
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Error") + ": " + text1982);
		});
		Class360.Method00040();
		MonoBehaviour047.monoBehaviour047_1.accountData1.Clan = CryptoString.Method00074(string.Empty);
	}

	private string Method04044(long longValue74)
	{
		longValue74 += MonoBehaviour393.Method06711(DateTime.Now) - MonoBehaviour393.Method06711(DateTime.UtcNow);
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(longValue74).ToLocalTime();
		return dateTime.Day.ToString("D2") + "/" + dateTime.Month.ToString("D2") + "/" + dateTime.Year + " " + dateTime.Hour.ToString("D2") + ":" + dateTime.Minute.ToString("D2") + ":" + dateTime.Second.ToString("D2");
	}

	[CompilerGenerated]
	private static void Method07759()
	{
		MonoBehaviour003.Method00331();
	}

	[CompilerGenerated]
	private void Method07760()
	{
		MonoBehaviour003.Method00331();
		Class360.Method06913(selectPlayer.Method00620(), () =>
		{
		}, (string text1982) =>
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Error") + ": " + text1982);
		});
		statsPanel.Method00901().SetActive(false);
		Method01024();
	}

	private static void Method07761()
	{
	}

	[CompilerGenerated]
	private static void Method07762(string text1981)
	{
		MonoBehaviour067.Method00549(Class214.Method00607("Error") + ": " + text1981);
	}

	public void Method07763(int[] arrayOfNumber57)
	{
		MonoBehaviour047.Method01540(arrayOfNumber57, () =>
		{
			Method01024();
		}, (string text1982) =>
		{
			MonoBehaviour067.Method00549("Get Friends Name Error: " + text1982);
		});
	}
}
