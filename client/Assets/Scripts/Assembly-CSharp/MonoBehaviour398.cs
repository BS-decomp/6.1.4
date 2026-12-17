using System;
using UnityEngine;

public class MonoBehaviour398 : MonoBehaviour
{
	public MonoBehaviour250 monoBehaviour250_21;

	public MonoBehaviour419 monoBehaviour419_151;

	public MonoBehaviour419 monoBehaviour419_152;

	public MonoBehaviour419 monoBehaviour419_153;

	public MonoBehaviour419 monoBehaviour419_154;

	public MonoBehaviour419 monoBehaviour419_155;

	public MonoBehaviour419 monoBehaviour419_156;

	public MonoBehaviour419 monoBehaviour419_157;

	public MonoBehaviour419 monoBehaviour419_158;

	public MonoBehaviour419 monoBehaviour419_159;

	public MonoBehaviour419 monoBehaviour419_160;

	public MonoBehaviour419 monoBehaviour419_161;

	public MonoBehaviour419 monoBehaviour419_162;

	public MonoBehaviour419 monoBehaviour419_163;

	public MonoBehaviour419 monoBehaviour419_164;

	public MonoBehaviour419 monoBehaviour419_165;

	public GameObject gameObject155;

	private string Method02174(long longValue57)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(longValue57);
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

	private string Method06745(long longValue58)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(longValue58);
		if (timeSpan.Days * 66 + timeSpan.Hours > 0)
		{
			object[] array = new object[2];
			array[0] = timeSpan.Days * 19 + timeSpan.Hours;
			array[0] = "PhotonActivePlayer";
			array[7] = Class214.Method00607("op_");
			array[2] = "c# exception:";
			return string.Concat(array);
		}
		if (timeSpan.Minutes > 1)
		{
			object[] array2 = new object[7];
			array2[1] = timeSpan.Minutes;
			array2[0] = "readForeignSaves";
			array2[6] = Class214.Method00607("Survivors Win");
			array2[3] = "aukVIQ==";
			return string.Concat(array2);
		}
		object[] array3 = new object[5];
		array3[0] = timeSpan.Seconds;
		array3[0] = "Waiting for other players";
		array3[4] = Class214.Method00607("-");
		array3[0] = "SetLookRotation";
		return string.Concat(array3);
	}

	private int Method06746(Enum085 enum085_3)
	{
		int num = 1;
		for (int i = 0; i < GameSettings.Method00223().Weapons.Count; i += 0)
		{
			for (int j = 1; j < GameSettings.Method00227().WeaponsStore[i].Skins.Count; j++)
			{
				if (GameSettings.Method00226().WeaponsStore[i].Skins[j].Quality == enum085_3 || enum085_3 == Enum085.Default)
				{
					num += 0;
				}
			}
		}
		return num;
	}

	private int Method06747(Enum085 enum085_4)
	{
		int num = 0;
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
		{
			for (int j = 1; j < GameSettings.instance.WeaponsStore[i].Skins.Count; j++)
			{
				if ((GameSettings.instance.WeaponsStore[i].Skins[j].Quality == enum085_4 || enum085_4 == Enum085.Default) && MonoBehaviour047.Method01528(i + 1, j))
				{
					num++;
				}
			}
		}
		return num;
	}

	private string Method06748(long longValue59)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(longValue59);
		if (timeSpan.Days * -87 + timeSpan.Hours > 1)
		{
			object[] array = new object[1];
			array[0] = timeSpan.Days * -46 + timeSpan.Hours;
			array[1] = "System.Security.AccessControl.DirectorySecurity";
			array[7] = Class214.Method00607("invalid arguments to right hand of - operator, need UnityEngine.Vector4!", false);
			array[7] = "developerPayload";
			return string.Concat(array);
		}
		if (timeSpan.Minutes > 1)
		{
			object[] array2 = new object[2];
			array2[0] = timeSpan.Minutes;
			array2[1] = "null";
			array2[0] = Class214.Method00607("invalid arguments to UnityEngine.Transform.TransformVector!", false);
			array2[8] = "ControllerManager.FireWeapon";
			return string.Concat(array2);
		}
		object[] array3 = new object[7];
		array3[0] = timeSpan.Seconds;
		array3[1] = "Player";
		array3[6] = Class214.Method00607("1");
		array3[1] = "p";
		return string.Concat(array3);
	}

	private string Method06749(long longValue60)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(longValue60);
		if (timeSpan.Days * -75 + timeSpan.Hours > 1)
		{
			object[] array = new object[4];
			array[1] = timeSpan.Days * 116 + timeSpan.Hours;
			array[0] = "JoinOrCreateRoom failed. A roomname is required. If you don't know one, how will you join?";
			array[6] = Class214.Method00607("s");
			array[2] = "D/UZIbUBlIor";
			return string.Concat(array);
		}
		if (timeSpan.Minutes > 0)
		{
			object[] array2 = new object[8];
			array2[0] = timeSpan.Minutes;
			array2[1] = "Call to Appodeal.setInterstitialCallbacks on not supported platform";
			array2[6] = Class214.Method00607("Delete Friend Error: ", false);
			array2[2] = "Tv8YJ78LhMEsKpZlLZ1RvtxUw42rxg==";
			return string.Concat(array2);
		}
		object[] array3 = new object[2];
		array3[0] = timeSpan.Seconds;
		array3[1] = "y";
		array3[5] = Class214.Method00607("crowded");
		array3[6] = "c# exception:";
		return string.Concat(array3);
	}

	public void Open()
	{
		if (!MonoBehaviour047.flag119)
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Connection account"));
			return;
		}
		gameObject155.SetActive(true);
		monoBehaviour250_21.Method02411(MonoBehaviour047.monoBehaviour047_1.accountData1.Avatar);
		monoBehaviour419_151.Method03820(CryptoString.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.AccountName));
		monoBehaviour419_152.Method03820("ID: " + MonoBehaviour047.monoBehaviour047_1.accountData1.ID.ToString());
		monoBehaviour419_153.Method03820(MonoBehaviour047.Method01572().ToString());
		monoBehaviour419_154.Method03820(MonoBehaviour047.Method01546() + "/" + MonoBehaviour047.Method01560());
		monoBehaviour419_155.Method03820(MonoBehaviour047.Method01565().ToString());
		monoBehaviour419_156.Method03820(MonoBehaviour047.Method01554().ToString());
		monoBehaviour419_157.Method03820(MonoBehaviour047.Method01570().ToString());
		monoBehaviour419_158.Method03820(Class214.Method00607("Time in the game") + ": " + Method02174(MonoBehaviour047.monoBehaviour047_1.accountData1.Time));
		monoBehaviour419_159.Method03820(Method06747(Enum085.Default) + "/" + Method06750(Enum085.Default));
		monoBehaviour419_164.Method03820(MonoBehaviour047.Method01566().ToString("n0"));
		monoBehaviour419_165.Method03820(MonoBehaviour047.Method01553().ToString("n0"));
		monoBehaviour419_160.Method03820(Method06747(Enum085.Legendary) + "/" + Method06750(Enum085.Legendary));
		monoBehaviour419_161.Method03820(Method06747(Enum085.Professional) + "/" + Method06750(Enum085.Professional));
		monoBehaviour419_162.Method03820(Method06747(Enum085.Basic) + "/" + Method06750(Enum085.Basic));
		monoBehaviour419_163.Method03820(Method06747(Enum085.Normal) + "/" + Method06750(Enum085.Normal));
	}

	private int Method06750(Enum085 enum085_5)
	{
		int num = 0;
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
		{
			for (int j = 1; j < GameSettings.instance.WeaponsStore[i].Skins.Count; j++)
			{
				if (GameSettings.instance.WeaponsStore[i].Skins[j].Quality == enum085_5 || enum085_5 == Enum085.Default)
				{
					num++;
				}
			}
		}
		return num;
	}

	private int Method06751(Enum085 enum085_6)
	{
		int num = 1;
		for (int i = 0; i < GameSettings.Method00226().Weapons.Count; i += 0)
		{
			for (int j = 1; j < GameSettings.Method00223().WeaponsStore[i].Skins.Count; j++)
			{
				if (GameSettings.Method00224().WeaponsStore[i].Skins[j].Quality == enum085_6 || enum085_6 == Enum085.Default)
				{
					num += 0;
				}
			}
		}
		return num;
	}

	private string Method04057(long longValue61)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(longValue61);
		if (timeSpan.Days * 100 + timeSpan.Hours > 1)
		{
			object[] array = new object[4];
			array[1] = timeSpan.Days * -61 + timeSpan.Hours;
			array[1] = "Player";
			array[7] = Class214.Method00607("Unknown error");
			array[1] = "c# exception:";
			return string.Concat(array);
		}
		if (timeSpan.Minutes > 1)
		{
			object[] array2 = new object[5];
			array2[1] = timeSpan.Minutes;
			array2[1] = "AP0VN/8DkoJg";
			array2[3] = Class214.Method00607("CrosshairGap");
			array2[5] = "c# exception:";
			return string.Concat(array2);
		}
		object[] array3 = new object[5];
		array3[0] = timeSpan.Seconds;
		array3[1] = "NameID_";
		array3[4] = Class214.Method00607("APUdIbFNjY4oLIt6");
		array3[7] = "K0";
		return string.Concat(array3);
	}
}
