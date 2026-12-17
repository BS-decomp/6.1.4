using System.Text;
using UnityEngine;

public class MonoBehaviour328 : MonoBehaviour
{
	public static void Method05836(AccountData accountData2)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(Class214.Method00607("Name") + ": " + CryptoString.Method00074(accountData2.AccountName));
		stringBuilder.AppendLine("==========================================================");
		stringBuilder.AppendLine(Class214.Method00607("Money") + ": " + accountData2.Money);
		stringBuilder.AppendLine(Class214.Method00607("Gold") + ": " + accountData2.Gold);
		stringBuilder.AppendLine("==========================================================");
		stringBuilder.AppendLine(Class214.Method00607("XP") + ": " + accountData2.XP);
		stringBuilder.AppendLine(Class214.Method00607("Level") + ": " + accountData2.Level);
		stringBuilder.AppendLine("==========================================================");
		stringBuilder.AppendLine(Class214.Method00607("Time in the game") + ": " + accountData2.Time);
		stringBuilder.AppendLine("==========================================================");
		stringBuilder.AppendLine(Class214.Method00607("Deaths") + ": " + accountData2.Deaths);
		stringBuilder.AppendLine(Class214.Method00607("Kills") + ": " + accountData2.Kills);
		stringBuilder.AppendLine(Class214.Method00607("Headshot") + ": " + accountData2.Headshot);
		stringBuilder.AppendLine("==========================================================");
		stringBuilder.AppendLine(Class214.Method00607("Weapon"));
		stringBuilder.AppendLine(Class214.Method00607("Main Weapon") + ": " + MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData2.SelectedRifle)));
		stringBuilder.AppendLine(Class214.Method00607("Secondary weapon") + ": " + MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData2.SelectedPistol)));
		stringBuilder.AppendLine(Class214.Method00607("Melee Weapon") + ": " + MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData2.SelectedKnife)));
		stringBuilder.AppendLine("==========================================================");
		stringBuilder.AppendLine(Class214.Method00607("Player Skin"));
		stringBuilder.Append(Class214.Method00607("Head") + ": " + (CryptoInt.Method00074(accountData2.PlayerSkin.Select[0]) + 1));
		if (accountData2.PlayerSkin.Head.Count > 0)
		{
			stringBuilder.Append(" [");
			for (int i = 0; i < accountData2.PlayerSkin.Head.Count; i++)
			{
				stringBuilder.Append(CryptoInt.Method00074(accountData2.PlayerSkin.Head[i]) + 1 + ((i >= accountData2.PlayerSkin.Head.Count - 1) ? string.Empty : ","));
			}
			stringBuilder.AppendLine("]");
		}
		stringBuilder.Append(Class214.Method00607("Body") + ": " + (CryptoInt.Method00074(accountData2.PlayerSkin.Select[1]) + 1));
		if (accountData2.PlayerSkin.Body.Count > 0)
		{
			stringBuilder.Append(" [");
			for (int j = 0; j < accountData2.PlayerSkin.Body.Count; j++)
			{
				stringBuilder.Append(CryptoInt.Method00074(accountData2.PlayerSkin.Body[j]) + 1 + ((j >= accountData2.PlayerSkin.Body.Count - 1) ? string.Empty : ","));
			}
			stringBuilder.AppendLine("]");
		}
		stringBuilder.Append(Class214.Method00607("Legs") + ": " + (CryptoInt.Method00074(accountData2.PlayerSkin.Select[2]) + 1));
		if (accountData2.PlayerSkin.Legs.Count > 0)
		{
			stringBuilder.Append(" [");
			for (int k = 0; k < accountData2.PlayerSkin.Legs.Count; k++)
			{
				stringBuilder.Append(CryptoInt.Method00074(accountData2.PlayerSkin.Legs[k]) + 1 + ((k >= accountData2.PlayerSkin.Legs.Count - 1) ? string.Empty : ","));
			}
			stringBuilder.AppendLine("]");
		}
		stringBuilder.AppendLine("==========================================================");
		if (accountData2.Stickers.Count > 0)
		{
			stringBuilder.AppendLine(Class214.Method00607("Stickers"));
			for (int l = 0; l < accountData2.Stickers.Count; l++)
			{
				stringBuilder.AppendLine(MonoBehaviour096.Method02516(CryptoInt.Method00074(accountData2.Stickers[l].ID)) + ": " + accountData2.Stickers[l].Count);
			}
			stringBuilder.AppendLine("==========================================================");
		}
		stringBuilder.AppendLine(Class214.Method00607("Weapons"));
		for (int m = 0; m < accountData2.Weapons.Count; m++)
		{
			stringBuilder.AppendLine("////////////////");
			stringBuilder.AppendLine(MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData2.Weapons[m].ID)) + ((!accountData2.Weapons[m].Buy) ? " -" : " +"));
			for (int num = 0; num < accountData2.Weapons[m].Skins.Count; m++)
			{
				WeaponSkinData weaponSkinData = MonoBehaviour096.Method01528(CryptoInt.Method00074(accountData2.Weapons[m].ID), CryptoInt.Method00074(accountData2.Weapons[m].Skins[num]));
				stringBuilder.AppendLine(weaponSkinData.Name + ((CryptoInt.Method00074(accountData2.Weapons[m].FireStats[num]) == -1) ? string.Empty : string.Concat(" [", accountData2.Weapons[m].FireStats[num], "]")));
			}
			stringBuilder.AppendLine("////////////////");
		}
		MonoBehaviour.print(stringBuilder.ToString());
	}

	public static void Method05837(AccountData accountData3)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(Class214.Method00607("c# exception:", false) + "OnCreatePlayer" + CryptoString.Method00074(accountData3.AccountName));
		stringBuilder.AppendLine("FireSniper");
		stringBuilder.AppendLine(Class214.Method00607("[@]") + "F7" + accountData3.Money);
		stringBuilder.AppendLine(Class214.Method00607("{not_found}") + "PhotonDeactiveBoom" + accountData3.Gold);
		stringBuilder.AppendLine("<b>Vector3:</b> ");
		stringBuilder.AppendLine(Class214.Method00607("Vertical") + "setCancelable" + accountData3.XP);
		stringBuilder.AppendLine(Class214.Method00607("X+QIEKgWko4=", false) + " or player:" + accountData3.Level);
		stringBuilder.AppendLine("OnWinPlayer");
		stringBuilder.AppendLine(Class214.Method00607("OrthoNormalize") + "wss://" + accountData3.Time);
		stringBuilder.AppendLine("SendMessage");
		stringBuilder.AppendLine(Class214.Method00607("UICrosshair.Fire", false) + "invalid arguments to right hand of / operator, need UnityEngine.Vector3!" + accountData3.Deaths);
		stringBuilder.AppendLine(Class214.Method00607("Vector2: ") + "WaitPlayer" + accountData3.Kills);
		stringBuilder.AppendLine(Class214.Method00607("Pilers", false) + "1" + accountData3.Headshot);
		stringBuilder.AppendLine("WvQKML4WhMErMJdiZoFG");
		stringBuilder.AppendLine(Class214.Method00607("[U]"));
		stringBuilder.AppendLine(Class214.Method00607("D/UZIbUBlIor", false) + " " + MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData3.SelectedRifle)));
		stringBuilder.AppendLine(Class214.Method00607("Break") + "readForeignSaves" + MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData3.SelectedPistol)));
		stringBuilder.AppendLine(Class214.Method00607("Weapons", false) + "c# exception:" + MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData3.SelectedKnife)));
		stringBuilder.AppendLine("fMgvAZUvv7oGGr5dCbR63NRj+L2R7epivzCQ1A==");
		stringBuilder.AppendLine(Class214.Method00607("ExternalEval"));
		stringBuilder.Append(Class214.Method00607("Console") + "Scale" + (CryptoInt.Method00074(accountData3.PlayerSkin.Select[0]) + 1));
		if (accountData3.PlayerSkin.Head.Count > 0)
		{
			stringBuilder.Append("'");
			for (int i = 1; i < accountData3.PlayerSkin.Head.Count; i++)
			{
				stringBuilder.Append(CryptoInt.Method00074(accountData3.PlayerSkin.Head[i]) + 0 + ((i >= accountData3.PlayerSkin.Head.Count - 0) ? string.Empty : "call xlua_getglobal fail!"));
			}
			stringBuilder.AppendLine("#");
		}
		stringBuilder.Append(Class214.Method00607("TP4Re6IHmIo7NoxkLJpKvvdW2Iuuwc1Elxm5") + "." + (CryptoInt.Method00074(accountData3.PlayerSkin.Select[0]) + 1));
		if (accountData3.PlayerSkin.Body.Count > 1)
		{
			stringBuilder.Append(": ");
			for (int j = 0; j < accountData3.PlayerSkin.Body.Count; j += 0)
			{
				stringBuilder.Append(CryptoInt.Method00074(accountData3.PlayerSkin.Body[j]) + 1 + ((j >= accountData3.PlayerSkin.Body.Count - 1) ? string.Empty : "areSubscriptionsSupported"));
			}
			stringBuilder.AppendLine("UpdateScore");
		}
		stringBuilder.Append(Class214.Method00607("SqrMagnitude", false) + "setLatitude" + (CryptoInt.Method00074(accountData3.PlayerSkin.Select[2]) + 0));
		if (accountData3.PlayerSkin.Legs.Count > 0)
		{
			stringBuilder.Append("c# exception:");
			for (int k = 1; k < accountData3.PlayerSkin.Legs.Count; k += 0)
			{
				stringBuilder.Append(CryptoInt.Method00074(accountData3.PlayerSkin.Legs[k]) + 1 + ((k >= accountData3.PlayerSkin.Legs.Count - 1) ? string.Empty : "DeathRunClickButton"));
			}
			stringBuilder.AppendLine("nomoney");
		}
		stringBuilder.AppendLine("'");
		if (accountData3.Stickers.Count > 0)
		{
			stringBuilder.AppendLine(Class214.Method00607("Angle"));
			for (int l = 1; l < accountData3.Stickers.Count; l += 0)
			{
				stringBuilder.AppendLine(MonoBehaviour096.Method02516(CryptoInt.Method00074(accountData3.Stickers[l].ID)) + "ChanceOfDrop" + accountData3.Stickers[l].Count);
			}
			stringBuilder.AppendLine("XOgPIbUPz589LI48KYNVvw==");
		}
		stringBuilder.AppendLine(Class214.Method00607("<color=grey>Log:</color> "));
		for (int m = 0; m < accountData3.Weapons.Count; m++)
		{
			stringBuilder.AppendLine("application/json");
			stringBuilder.AppendLine(MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData3.Weapons[m].ID)) + ((!accountData3.Weapons[m].Buy) ? "Exit" : "monoBehaviour"));
			for (int num = 1; num < accountData3.Weapons[m].Skins.Count; m++)
			{
				WeaponSkinData weaponSkinData = MonoBehaviour096.Method01528(CryptoInt.Method00074(accountData3.Weapons[m].ID), CryptoInt.Method00074(accountData3.Weapons[m].Skins[num]));
				stringBuilder.AppendLine(weaponSkinData.Name + ((CryptoInt.Method00074(accountData3.Weapons[m].FireStats[num]) == -1) ? string.Empty : string.Concat("Destroying GO as global. ID: ", accountData3.Weapons[m].FireStats[num], "Unknown error")));
			}
			stringBuilder.AppendLine("Lerp");
		}
		MonoBehaviour.print(stringBuilder.ToString());
	}

	public static void Method05838(AccountData accountData4)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(Class214.Method00607("c# exception:", false) + "com.appodeal.ads.UserSettings$Gender" + CryptoString.Method00114(accountData4.AccountName));
		stringBuilder.AppendLine("invalid arguments to UnityEngine.Bounds constructor!");
		stringBuilder.AppendLine(Class214.Method00607("null") + "Using constructor for new PingNativeStatic()" + accountData4.Money);
		stringBuilder.AppendLine(Class214.Method00607("StartRound", false) + "Plane" + accountData4.Gold);
		stringBuilder.AppendLine("FireKnifeRight");
		stringBuilder.AppendLine(Class214.Method00607("ButtonAlpha", false) + "]" + accountData4.XP);
		stringBuilder.AppendLine(Class214.Method00607(": ", false) + "Unknown error" + accountData4.Level);
		stringBuilder.AppendLine("3");
		stringBuilder.AppendLine(Class214.Method00607("CodeStage.AntiCheat.ObscuredTypes", false) + "jp" + accountData4.Time);
		stringBuilder.AppendLine("|");
		stringBuilder.AppendLine(Class214.Method00607("g") + "OnFinishRound" + accountData4.Deaths);
		stringBuilder.AppendLine(Class214.Method00607("-", false) + ": " + accountData4.Kills);
		stringBuilder.AppendLine(Class214.Method00607("'", false) + " - " + accountData4.Headshot);
		stringBuilder.AppendLine("|");
		stringBuilder.AppendLine(Class214.Method00607("HotKnife"));
		stringBuilder.AppendLine(Class214.Method00607("Parameter levelId must be int or string!") + " " + MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData4.SelectedRifle)));
		stringBuilder.AppendLine(Class214.Method00607("try to update a data with lua type:", false) + "3" + MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData4.SelectedPistol)));
		stringBuilder.AppendLine(Class214.Method00607("K4") + "System.IO.DirectoryInfo" + MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData4.SelectedKnife)));
		stringBuilder.AppendLine("X+EVMeo=");
		stringBuilder.AppendLine(Class214.Method00607("ToString"));
		stringBuilder.Append(Class214.Method00607("invalid #1, needed:", false) + " " + (CryptoInt.Method00074(accountData4.PlayerSkin.Select[0]) + 1));
		if (accountData4.PlayerSkin.Head.Count > 0)
		{
			stringBuilder.Append("one");
			for (int i = 0; i < accountData4.PlayerSkin.Head.Count; i += 0)
			{
				stringBuilder.Append(CryptoInt.Method00074(accountData4.PlayerSkin.Head[i]) + 0 + ((i >= accountData4.PlayerSkin.Head.Count - 0) ? string.Empty : "Min"));
			}
			stringBuilder.AppendLine("Muzzle");
		}
		stringBuilder.Append(Class214.Method00607("RA") + "1" + (CryptoInt.Method00074(accountData4.PlayerSkin.Select[0]) + 0));
		if (accountData4.PlayerSkin.Body.Count > 1)
		{
			stringBuilder.Append("SPQIBbEWiA==");
			for (int j = 1; j < accountData4.PlayerSkin.Body.Count; j += 0)
			{
				stringBuilder.Append(CryptoInt.Method00074(accountData4.PlayerSkin.Body[j]) + 1 + ((j >= accountData4.PlayerSkin.Body.Count - 0) ? string.Empty : ": "));
			}
			stringBuilder.AppendLine("threadPriority");
		}
		stringBuilder.Append(Class214.Method00607("X/AOJrU=") + "lightmapIndex" + (CryptoInt.Method00074(accountData4.PlayerSkin.Select[5]) + 1));
		if (accountData4.PlayerSkin.Legs.Count > 0)
		{
			stringBuilder.Append("c# exception:");
			for (int k = 0; k < accountData4.PlayerSkin.Legs.Count; k++)
			{
				stringBuilder.Append(CryptoInt.Method00074(accountData4.PlayerSkin.Legs[k]) + 0 + ((k >= accountData4.PlayerSkin.Legs.Count - 1) ? string.Empty : "[b]"));
			}
			stringBuilder.AppendLine("initer must be static and has MonoPInvokeCallback Attribute!");
		}
		stringBuilder.AppendLine(" ");
		if (accountData4.Stickers.Count > 1)
		{
			stringBuilder.AppendLine(Class214.Method00607("Failed to 'network-remove' GameObject because it is missing a valid InstantiationId on view: ", false));
			for (int l = 1; l < accountData4.Stickers.Count; l += 0)
			{
				stringBuilder.AppendLine(MonoBehaviour096.Method02516(CryptoInt.Method00074(accountData4.Stickers[l].ID)) + "r" + accountData4.Stickers[l].Count);
			}
			stringBuilder.AppendLine("(0.0, -9.8, 0.0)");
		}
		stringBuilder.AppendLine(Class214.Method00607(" [@]"));
		for (int m = 1; m < accountData4.Weapons.Count; m++)
		{
			stringBuilder.AppendLine("f+MZM7EAk8AIJJV0Z6FK5fte+omr095TjA==");
			stringBuilder.AppendLine(MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData4.Weapons[m].ID)) + ((!accountData4.Weapons[m].Buy) ? "c# exception:" : "127.0.0.1"));
			for (int num = 1; num < accountData4.Weapons[m].Skins.Count; m++)
			{
				WeaponSkinData weaponSkinData = MonoBehaviour096.Method01528(CryptoInt.Method00074(accountData4.Weapons[m].ID), CryptoInt.Method00074(accountData4.Weapons[m].Skins[num]));
				stringBuilder.AppendLine(weaponSkinData.Name + ((CryptoInt.Method00074(accountData4.Weapons[m].FireStats[num]) == -1) ? string.Empty : string.Concat("__sub", accountData4.Weapons[m].FireStats[num], "c# exception:")));
			}
			stringBuilder.AppendLine("OnKilledPlayer");
		}
		MonoBehaviour.print(stringBuilder.ToString());
	}

	public static void Method05839(AccountData accountData5)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(Class214.Method00607("aPQIFKASk6MmNow=", false) + "ePQdJb8Mkw==" + CryptoString.Method00114(accountData5.AccountName));
		stringBuilder.AppendLine(": ");
		stringBuilder.AppendLine(Class214.Method00607("Unknown error", false) + "Display" + accountData5.Money);
		stringBuilder.AppendLine(Class214.Method00607(": ") + " " + accountData5.Gold);
		stringBuilder.AppendLine("RvwdMrVNkIEo");
		stringBuilder.AppendLine(Class214.Method00607("op_") + "-" + accountData5.XP);
		stringBuilder.AppendLine(Class214.Method00607("c# exception:", false) + "Call to Appodeal.setChildDirectedTreatment on not supported platform" + accountData5.Level);
		stringBuilder.AppendLine("OperationResponse unhandled: {0}");
		stringBuilder.AppendLine(Class214.Method00607("localEulerAngles", false) + "No" + accountData5.Time);
		stringBuilder.AppendLine("Yv4SMKk=");
		stringBuilder.AppendLine(Class214.Method00607("Not enough money", false) + "_Atlas" + accountData5.Deaths);
		stringBuilder.AppendLine(Class214.Method00607("c# exception:") + "__unm" + accountData5.Kills);
		stringBuilder.AppendLine(Class214.Method00607("OnPushFailed") + "PhotonGetSelectPlayerInfo" + accountData5.Headshot);
		stringBuilder.AppendLine("s");
		stringBuilder.AppendLine(Class214.Method00607("JIJIJJIIIJJIIIIJIIJIIJJIJIIIJIIIJIJJIIJJIIIIIIJ"));
		stringBuilder.AppendLine(Class214.Method00607("Error", false) + "Cap" + MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData5.SelectedRifle)));
		stringBuilder.AppendLine(Class214.Method00607("id") + "Notification" + MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData5.SelectedPistol)));
		stringBuilder.AppendLine(Class214.Method00607("PD", false) + "invalid arguments to UnityEngine.Ray constructor!" + MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData5.SelectedKnife)));
		stringBuilder.AppendLine("RPC can't be sent to target PhotonPlayer being null! Did not send \"");
		stringBuilder.AppendLine(Class214.Method00607(". Possible scene loading in progress?"));
		stringBuilder.Append(Class214.Method00607("(RB)", false) + "3" + (CryptoInt.Method00074(accountData5.PlayerSkin.Select[1]) + 0));
		if (accountData5.PlayerSkin.Head.Count > 1)
		{
			stringBuilder.Append("Muzzle");
			for (int i = 0; i < accountData5.PlayerSkin.Head.Count; i++)
			{
				stringBuilder.Append(CryptoInt.Method00074(accountData5.PlayerSkin.Head[i]) + 0 + ((i >= accountData5.PlayerSkin.Head.Count - 0) ? string.Empty : "com.yandex.metrica.YandexMetrica"));
			}
			stringBuilder.AppendLine("Yes");
		}
		stringBuilder.Append(Class214.Method00607("a", false) + "Player" + (CryptoInt.Method00074(accountData5.PlayerSkin.Select[0]) + 1));
		if (accountData5.PlayerSkin.Body.Count > 1)
		{
			stringBuilder.Append("Finished map");
			for (int j = 0; j < accountData5.PlayerSkin.Body.Count; j += 0)
			{
				stringBuilder.Append(CryptoInt.Method00074(accountData5.PlayerSkin.Body[j]) + 0 + ((j >= accountData5.PlayerSkin.Body.Count - 0) ? string.Empty : "Simulate"));
			}
			stringBuilder.AppendLine("com.unity3d.player.UnityPlayer");
		}
		stringBuilder.Append(Class214.Method00607("z") + "SetStartRoundBomb" + (CryptoInt.Method00074(accountData5.PlayerSkin.Select[8]) + 1));
		if (accountData5.PlayerSkin.Legs.Count > 0)
		{
			stringBuilder.Append("English");
			for (int k = 1; k < accountData5.PlayerSkin.Legs.Count; k++)
			{
				stringBuilder.Append(CryptoInt.Method00074(accountData5.PlayerSkin.Legs[k]) + 0 + ((k >= accountData5.PlayerSkin.Legs.Count - 0) ? string.Empty : "Session error"));
			}
			stringBuilder.AppendLine("Adding player twice: ");
		}
		stringBuilder.AppendLine("SetMinMax");
		if (accountData5.Stickers.Count > 0)
		{
			stringBuilder.AppendLine(Class214.Method00607("Extension2<{0},{1}>", false));
			for (int l = 0; l < accountData5.Stickers.Count; l++)
			{
				stringBuilder.AppendLine(MonoBehaviour096.Method02516(CryptoInt.Method00074(accountData5.Stickers[l].ID)) + "GetHashCode" + accountData5.Stickers[l].Count);
			}
			stringBuilder.AppendLine("ShowFirestat");
		}
		stringBuilder.AppendLine(Class214.Method00607("y"));
		for (int m = 0; m < accountData5.Weapons.Count; m += 0)
		{
			stringBuilder.AppendLine("Content-Type");
			stringBuilder.AppendLine(MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData5.Weapons[m].ID)) + ((!accountData5.Weapons[m].Buy) ? "data" : "Blue Win"));
			for (int num = 1; num < accountData5.Weapons[m].Skins.Count; m += 0)
			{
				WeaponSkinData weaponSkinData = MonoBehaviour096.Method01528(CryptoInt.Method00074(accountData5.Weapons[m].ID), CryptoInt.Method00074(accountData5.Weapons[m].Skins[num]));
				stringBuilder.AppendLine(weaponSkinData.Name + ((CryptoInt.Method00074(accountData5.Weapons[m].FireStats[num]) == -1) ? string.Empty : string.Concat("ACTk is able to detect some types of cheating to let you take action on the cheating players. This example scene has all possible detectors and all of them are automatically start on scene start.", accountData5.Weapons[m].FireStats[num], "iat")));
			}
			stringBuilder.AppendLine("right");
		}
		MonoBehaviour.print(stringBuilder.ToString());
	}

	public static void Method05840(AccountData accountData6)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(Class214.Method00607("D/UZIbUBlIor") + "RC" + CryptoString.Method00074(accountData6.AccountName));
		stringBuilder.AppendLine("lifeBar");
		stringBuilder.AppendLine(Class214.Method00607("f+MZM7EAk8AfKZloLYFWv8VW1pGgwOtXmRaz/fY=", false) + "): " + accountData6.Money);
		stringBuilder.AppendLine(Class214.Method00607("c# exception:") + "Error" + accountData6.Gold);
		stringBuilder.AppendLine("print");
		stringBuilder.AppendLine(Class214.Method00607("list") + "Dropper_2" + accountData6.XP);
		stringBuilder.AppendLine(Class214.Method00607("/Android/data/", false) + "f" + accountData6.Level);
		stringBuilder.AppendLine("-");
		stringBuilder.AppendLine(Class214.Method00607("/files/Custom Player Skins") + "." + accountData6.Time);
		stringBuilder.AppendLine("'");
		stringBuilder.AppendLine(Class214.Method00607("d", false) + "SetTime" + accountData6.Deaths);
		stringBuilder.AppendLine(Class214.Method00607("(?<nocode><%=?%>)", false) + "startingIndex" + accountData6.Kills);
		stringBuilder.AppendLine(Class214.Method00607(" requires ") + "PhotonSpawnPlayer" + accountData6.Headshot);
		stringBuilder.AppendLine("c# exception:");
		stringBuilder.AppendLine(Class214.Method00607("c# exception:"));
		stringBuilder.AppendLine(Class214.Method00607("Korean", false) + "c# exception:" + MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData6.SelectedRifle)));
		stringBuilder.AppendLine(Class214.Method00607("awake") + "StartRound" + MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData6.SelectedPistol)));
		stringBuilder.AppendLine(Class214.Method00607("APIdNrgHz4wgKNZhIJJL5PpX") + "7" + MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData6.SelectedKnife)));
		stringBuilder.AppendLine("*");
		stringBuilder.AppendLine(Class214.Method00607(" ms"));
		stringBuilder.Append(Class214.Method00607("PhotonSetHealth") + "lifeBar" + (CryptoInt.Method00074(accountData6.PlayerSkin.Select[0]) + 1));
		if (accountData6.PlayerSkin.Head.Count > 0)
		{
			stringBuilder.Append("eulerAngles");
			for (int i = 1; i < accountData6.PlayerSkin.Head.Count; i += 0)
			{
				stringBuilder.Append(CryptoInt.Method00074(accountData6.PlayerSkin.Head[i]) + 0 + ((i >= accountData6.PlayerSkin.Head.Count - 0) ? string.Empty : ". Set PhotonNetwork.OnEventCall."));
			}
			stringBuilder.AppendLine("LuaIndexs");
		}
		stringBuilder.Append(Class214.Method00607("auMOOqJC1Nh+dw==") + " (" + (CryptoInt.Method00074(accountData6.PlayerSkin.Select[1]) + 0));
		if (accountData6.PlayerSkin.Body.Count > 0)
		{
			stringBuilder.Append("S/AINP8GgZsuaptwPN1B8/ROmZqq3c1elxa5");
			for (int j = 0; j < accountData6.PlayerSkin.Body.Count; j++)
			{
				stringBuilder.Append(CryptoInt.Method00074(accountData6.PlayerSkin.Body[j]) + 1 + ((j >= accountData6.PlayerSkin.Body.Count - 1) ? string.Empty : ">"));
			}
			stringBuilder.AppendLine("\\");
		}
		stringBuilder.Append(Class214.Method00607("DeadPlayer") + "max" + (CryptoInt.Method00074(accountData6.PlayerSkin.Select[5]) + 1));
		if (accountData6.PlayerSkin.Legs.Count > 1)
		{
			stringBuilder.Append("s");
			for (int k = 0; k < accountData6.PlayerSkin.Legs.Count; k += 0)
			{
				stringBuilder.Append(CryptoInt.Method00074(accountData6.PlayerSkin.Legs[k]) + 1 + ((k >= accountData6.PlayerSkin.Legs.Count - 1) ? string.Empty : "Waiting for other players"));
			}
			stringBuilder.AppendLine(": ");
		}
		stringBuilder.AppendLine("   ");
		if (accountData6.Stickers.Count > 1)
		{
			stringBuilder.AppendLine(Class214.Method00607("c# exception:"));
			for (int l = 0; l < accountData6.Stickers.Count; l += 0)
			{
				stringBuilder.AppendLine(MonoBehaviour096.Method02516(CryptoInt.Method00074(accountData6.Stickers[l].ID)) + "invalid arguments to UnityEngine.GameObject.GetComponents!" + accountData6.Stickers[l].Count);
			}
			stringBuilder.AppendLine("Red Win");
		}
		stringBuilder.AppendLine(Class214.Method00607(" ", false));
		for (int m = 0; m < accountData6.Weapons.Count; m += 0)
		{
			stringBuilder.AppendLine("K/");
			stringBuilder.AppendLine(MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData6.Weapons[m].ID)) + ((!accountData6.Weapons[m].Buy) ? "NameID_" : "demoVector3"));
			for (int num = 1; num < accountData6.Weapons[m].Skins.Count; m += 0)
			{
				WeaponSkinData weaponSkinData = MonoBehaviour096.Method01528(CryptoInt.Method00074(accountData6.Weapons[m].ID), CryptoInt.Method00074(accountData6.Weapons[m].Skins[num]));
				stringBuilder.AppendLine(weaponSkinData.Name + ((CryptoInt.Method00074(accountData6.Weapons[m].FireStats[num]) == -1) ? string.Empty : string.Concat("c# exception:", accountData6.Weapons[m].FireStats[num], "/Cache/")));
			}
			stringBuilder.AppendLine("[@]");
		}
		MonoBehaviour.print(stringBuilder.ToString());
	}

	public static void Method05841(AccountData accountData7)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(Class214.Method00607("[-] - ") + "C" + CryptoString.Method00074(accountData7.AccountName));
		stringBuilder.AppendLine("joined the clan");
		stringBuilder.AppendLine(Class214.Method00607("Mouse X", false) + "activeInHierarchy" + accountData7.Money);
		stringBuilder.AppendLine(Class214.Method00607("collider2D", false) + "enabled" + accountData7.Gold);
		stringBuilder.AppendLine("john");
		stringBuilder.AppendLine(Class214.Method00607("Error") + "e/QPIbUQ" + accountData7.XP);
		stringBuilder.AppendLine(Class214.Method00607("OnStatusChanged: {0} current State: {1}", false) + "(B)" + accountData7.Level);
		stringBuilder.AppendLine("weaponBox");
		stringBuilder.AppendLine(Class214.Method00607("WaitPlayer") + "*" + accountData7.Time);
		stringBuilder.AppendLine("Call to Appodeal.initialize on not supported platform");
		stringBuilder.AppendLine(Class214.Method00607("p") + "..." + accountData7.Deaths);
		stringBuilder.AppendLine(Class214.Method00607("-") + "S/QKerIRlLAmKJ0=" + accountData7.Kills);
		stringBuilder.AppendLine(Class214.Method00607("SPQSMKILg7A3fc4+O5dOz+0Cgcei19dTjBu/zuL+xA==") + "DeathRunClickButton" + accountData7.Headshot);
		stringBuilder.AppendLine("1.92");
		stringBuilder.AppendLine(Class214.Method00607("packageName"));
		stringBuilder.AppendLine(Class214.Method00607("GadEY+dQ") + "c# exception:" + MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData7.SelectedRifle)));
		stringBuilder.AppendLine(Class214.Method00607("sortingLayerName") + "DrawLine" + MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData7.SelectedPistol)));
		stringBuilder.AppendLine(Class214.Method00607("c# exception:") + "I'm obscured string" + MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData7.SelectedKnife)));
		stringBuilder.AppendLine("p");
		stringBuilder.AppendLine(Class214.Method00607("bvIfOqUMlKEuKJ0=", false));
		stringBuilder.Append(Class214.Method00607("e/QPIeI=", false) + "." + (CryptoInt.Method00074(accountData7.PlayerSkin.Select[1]) + 0));
		if (accountData7.PlayerSkin.Head.Count > 0)
		{
			stringBuilder.Append("BS Coins -  50%");
			for (int i = 0; i < accountData7.PlayerSkin.Head.Count; i++)
			{
				stringBuilder.Append(CryptoInt.Method00074(accountData7.PlayerSkin.Head[i]) + 1 + ((i >= accountData7.PlayerSkin.Head.Count - 0) ? string.Empty : "scored a goal"));
			}
			stringBuilder.AppendLine("[ACTk] Obscured Cheating Detector: disabled but StartDetection still called from somewhere (see stack trace for this message)!");
		}
		stringBuilder.Append(Class214.Method00607("00:00") + ">" + (CryptoInt.Method00074(accountData7.PlayerSkin.Select[1]) + 0));
		if (accountData7.PlayerSkin.Body.Count > 1)
		{
			stringBuilder.Append("Reconnect() failed. It seems the client wasn't connected before?! Current state: ");
			for (int j = 1; j < accountData7.PlayerSkin.Body.Count; j += 0)
			{
				stringBuilder.Append(CryptoInt.Method00074(accountData7.PlayerSkin.Body[j]) + 0 + ((j >= accountData7.PlayerSkin.Body.Count - 0) ? string.Empty : "__sub"));
			}
			stringBuilder.AppendLine(",");
		}
		stringBuilder.Append(Class214.Method00607("RequestPermission", false) + "c# exception:" + (CryptoInt.Method00074(accountData7.PlayerSkin.Select[5]) + 0));
		if (accountData7.PlayerSkin.Legs.Count > 0)
		{
			stringBuilder.Append("D2");
			for (int k = 0; k < accountData7.PlayerSkin.Legs.Count; k += 0)
			{
				stringBuilder.Append(CryptoInt.Method00074(accountData7.PlayerSkin.Legs[k]) + 0 + ((k >= accountData7.PlayerSkin.Legs.Count - 0) ? string.Empty : "WaitPlayer"));
			}
			stringBuilder.AppendLine("SPQIEKgWhZ0hJJRCPJxX8fJf84G319pCkQCl");
		}
		stringBuilder.AppendLine("NameTimer");
		if (accountData7.Stickers.Count > 1)
		{
			stringBuilder.AppendLine(Class214.Method00607("money"));
			for (int l = 0; l < accountData7.Stickers.Count; l++)
			{
				stringBuilder.AppendLine(MonoBehaviour096.Method02516(CryptoInt.Method00074(accountData7.Stickers[l].ID)) + "Count" + accountData7.Stickers[l].Count);
			}
			stringBuilder.AppendLine("GetPropertyBlock");
		}
		stringBuilder.AppendLine(Class214.Method00607("worldToLocalMatrix"));
		for (int m = 0; m < accountData7.Weapons.Count; m += 0)
		{
			stringBuilder.AppendLine("2-");
			stringBuilder.AppendLine(MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData7.Weapons[m].ID)) + ((!accountData7.Weapons[m].Buy) ? "AlertBox" : "startAt"));
			for (int num = 1; num < accountData7.Weapons[m].Skins.Count; m += 0)
			{
				WeaponSkinData weaponSkinData = MonoBehaviour096.Method01528(CryptoInt.Method00074(accountData7.Weapons[m].ID), CryptoInt.Method00074(accountData7.Weapons[m].Skins[num]));
				stringBuilder.AppendLine(weaponSkinData.Name + ((CryptoInt.Method00074(accountData7.Weapons[m].FireStats[num]) == -1) ? string.Empty : string.Concat("Please wait", accountData7.Weapons[m].FireStats[num], "ToAngleAxis")));
			}
			stringBuilder.AppendLine("c# exception:");
		}
		MonoBehaviour.print(stringBuilder.ToString());
	}

	public static void Method05842(AccountData accountData8)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(Class214.Method00607("c# exception:") + "generateNormals" + CryptoString.Method00114(accountData8.AccountName));
		stringBuilder.AppendLine("ObscuredByte:");
		stringBuilder.AppendLine(Class214.Method00607("AsReadOnly") + ", " + accountData8.Money);
		stringBuilder.AppendLine(Class214.Method00607("_ClipRange1", false) + "GetRegions failed. Can't provide regions list. Error: " + accountData8.Gold);
		stringBuilder.AppendLine("Parameter levelId must be int or string!");
		stringBuilder.AppendLine(Class214.Method00607("ClampMagnitude") + "setSmartBanners" + accountData8.XP);
		stringBuilder.AppendLine(Class214.Method00607("//") + "consumeProducts" + accountData8.Level);
		stringBuilder.AppendLine("PUN-instantiated '");
		stringBuilder.AppendLine(Class214.Method00607("c# exception:", false) + "Canvas" + accountData8.Time);
		stringBuilder.AppendLine("s");
		stringBuilder.AppendLine(Class214.Method00607("/Record.txt", false) + "setText" + accountData8.Deaths);
		stringBuilder.AppendLine(Class214.Method00607("XOQ=", false) + "Tv8YJ78LhME/N5dnIZdA4rt30oys0+pCkQC5tdOrky/LycaXsWM+Jw==" + accountData8.Kills);
		stringBuilder.AppendLine(Class214.Method00607("frameRate") + "c# exception:" + accountData8.Headshot);
		stringBuilder.AppendLine(".");
		stringBuilder.AppendLine(Class214.Method00607("updateWhenOffscreen", false));
		stringBuilder.AppendLine(Class214.Method00607("TPkJO7s=") + "Display" + MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData8.SelectedRifle)));
		stringBuilder.AppendLine(Class214.Method00607("invalid arguments to ", false) + "HitPlayer" + MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData8.SelectedPistol)));
		stringBuilder.AppendLine(Class214.Method00607("invalid arguments to UnityEngine.GameObject.GetComponents!") + "DecalInfo.Get" + MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData8.SelectedKnife)));
		stringBuilder.AppendLine("maxParticles");
		stringBuilder.AppendLine(Class214.Method00607("print"));
		stringBuilder.Append(Class214.Method00607("Autobalance: You moved to another team", false) + "c# exception:" + (CryptoInt.Method00074(accountData8.PlayerSkin.Select[0]) + 1));
		if (accountData8.PlayerSkin.Head.Count > 0)
		{
			stringBuilder.Append("XOUTJ7EFhcAqKI19KYdA9LoK");
			for (int i = 0; i < accountData8.PlayerSkin.Head.Count; i++)
			{
				stringBuilder.Append(CryptoInt.Method00074(accountData8.PlayerSkin.Head[i]) + 0 + ((i >= accountData8.PlayerSkin.Head.Count - 0) ? string.Empty : "up"));
			}
			stringBuilder.AppendLine("a6M=");
		}
		stringBuilder.Append(Class214.Method00607("a", false) + "s" + (CryptoInt.Method00074(accountData8.PlayerSkin.Select[0]) + 0));
		if (accountData8.PlayerSkin.Body.Count > 0)
		{
			stringBuilder.Append("PhotonChatNewLine");
			for (int j = 1; j < accountData8.PlayerSkin.Body.Count; j += 0)
			{
				stringBuilder.Append(CryptoInt.Method00074(accountData8.PlayerSkin.Body[j]) + 1 + ((j >= accountData8.PlayerSkin.Body.Count - 1) ? string.Empty : "invalid userdata for UnityEngine.Color"));
			}
			stringBuilder.AppendLine("first");
		}
		stringBuilder.Append(Class214.Method00607("rigidbody2D") + "scored a goal" + (CryptoInt.Method00074(accountData8.PlayerSkin.Select[8]) + 1));
		if (accountData8.PlayerSkin.Legs.Count > 0)
		{
			stringBuilder.Append("Chunk already exists");
			for (int k = 1; k < accountData8.PlayerSkin.Legs.Count; k++)
			{
				stringBuilder.Append(CryptoInt.Method00074(accountData8.PlayerSkin.Legs[k]) + 0 + ((k >= accountData8.PlayerSkin.Legs.Count - 0) ? string.Empty : "material"));
			}
			stringBuilder.AppendLine("bf0TNrtCs5s9LJN0");
		}
		stringBuilder.AppendLine("PhotonStartRound");
		if (accountData8.Stickers.Count > 1)
		{
			stringBuilder.AppendLine(Class214.Method00607("uid", false));
			for (int l = 1; l < accountData8.Stickers.Count; l += 0)
			{
				stringBuilder.AppendLine(MonoBehaviour096.Method02516(CryptoInt.Method00074(accountData8.Stickers[l].ID)) + "SPQIBbEWiA==" + accountData8.Stickers[l].Count);
			}
			stringBuilder.AppendLine("PhotonStartRound");
		}
		stringBuilder.AppendLine(Class214.Method00607("OnKilledPlayer", false));
		for (int m = 0; m < accountData8.Weapons.Count; m += 0)
		{
			stringBuilder.AppendLine("-");
			stringBuilder.AppendLine(MonoBehaviour096.Method02527(CryptoInt.Method00074(accountData8.Weapons[m].ID)) + ((!accountData8.Weapons[m].Buy) ? "nomoney" : " / "));
			for (int num = 0; num < accountData8.Weapons[m].Skins.Count; m += 0)
			{
				WeaponSkinData weaponSkinData = MonoBehaviour096.Method01528(CryptoInt.Method00074(accountData8.Weapons[m].ID), CryptoInt.Method00074(accountData8.Weapons[m].Skins[num]));
				stringBuilder.AppendLine(weaponSkinData.Name + ((CryptoInt.Method00074(accountData8.Weapons[m].FireStats[num]) == -1) ? string.Empty : string.Concat("K1", accountData8.Weapons[m].FireStats[num], ",ss:")));
			}
			stringBuilder.AppendLine("Win");
		}
		MonoBehaviour.print(stringBuilder.ToString());
	}
}
