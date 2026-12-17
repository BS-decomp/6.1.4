using System;
using System.Text;
using UnityEngine;

public static class OfflineTestMode
{
	public const bool Enabled = true;

	public const string NickKey = "OfflineTest.Nickname";
	public const string IdKey = "OfflineTest.AccountId";

	private static string nickname;
	private static string accountId;

	public static string Nickname
	{
		get
		{
			EnsureProfile();
			return nickname;
		}
	}

	public static string AccountId
	{
		get
		{
			EnsureProfile();
			return accountId;
		}
	}

	public static void Log(string message)
	{
		Debug.Log("[OFFLINE] " + message);
	}

	public static bool EnsureProfile()
	{
		if (!Enabled)
		{
			return false;
		}
		if (nickname != null && accountId != null)
		{
			return true;
		}
		string nick = PlayerPrefs.GetString(NickKey, "");
		string id = PlayerPrefs.GetString(IdKey, "");
		bool dirty = false;
		if (string.IsNullOrEmpty(nick))
		{
			nick = "byvlal-" + GenerateDigits(4);
			PlayerPrefs.SetString(NickKey, nick);
			dirty = true;
		}
		if (string.IsNullOrEmpty(id))
		{
			id = "local" + GenerateHex(16);
			PlayerPrefs.SetString(IdKey, id);
			dirty = true;
		}
		if (dirty)
		{
			PlayerPrefs.Save();
		}
		nickname = nick;
		accountId = id;
		return true;
	}

	private static string GenerateDigits(int count)
	{
		StringBuilder sb = new StringBuilder(count);
		for (int i = 0; i < count; i++)
		{
			sb.Append((char)('0' + UnityEngine.Random.Range(0, 10)));
		}
		return sb.ToString();
	}

	private static string GenerateHex(int count)
	{
		string g = Guid.NewGuid().ToString("N");
		while (g.Length < count)
		{
			g += Guid.NewGuid().ToString("N");
		}
		return g.Substring(0, count);
	}

	public static void ApplyOfflineProfile(AccountManager manager)
	{
		if (!Enabled || manager == null)
		{
			return;
		}
		EnsureProfile();
		AccountManager.IJJJIJJIJIIIJIJJIJJIIJIIIJIJJJJJJIIIJIJJJIIIJJJ = true;
		AccountManager.IJJJJJJIJJIJIJJIIJIIJJIIIIJIJJIJJJJJJIIJIJJIJJJ = CryptoString.IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ(accountId);
		AccountData data = manager.IJIIJJIJJJJIIIIIIIJJJIJJIJIJJIIIIJJIJJIIIJIJJII;
		if (data != null)
		{
			data.AccountName = CryptoString.IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ(nickname);
			data.Clan = CryptoString.IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ("");
		}
		Log("profile nick=" + nickname + " id=" + accountId + " isConnect=" + AccountManager.IJJJIJJIJIIIJIJJIJJIIJIIIJIJJJJJJIIIJIJJJIIIJJJ + " accountName=" + (data != null ? data.AccountName.ToString() : "null"));
	}
}
