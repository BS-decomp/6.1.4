using UnityEngine;

public class MonoBehaviour097 : MonoBehaviour
{
	public MonoBehaviour419 monoBehaviour419_75;

	public MonoBehaviour419 monoBehaviour419_76;

	public MonoBehaviour186 monoBehaviour186_3;

	public MonoBehaviour419 monoBehaviour419_77;

	public MonoBehaviour419 monoBehaviour419_78;

	public MonoBehaviour250 monoBehaviour250_7;

	private void Method00394()
	{
		MonoBehaviour005.Method00372("Rewarded Video closed", Method02548);
		MonoBehaviour005.Method00383("DynamicJoystick", Method02545);
		Method02548();
		Method02545();
	}

	private void Method02544()
	{
		if (string.IsNullOrEmpty(MonoBehaviour047.monoBehaviour047_1.accountData1.Clan.ToString()))
		{
			monoBehaviour419_75.Method03820(CryptoString.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.AccountName));
		}
		else
		{
			monoBehaviour419_75.Method03820(CryptoString.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.AccountName) + " - " + CryptoString.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.Clan));
		}
		monoBehaviour419_76.Method03820(Class214.Method00607("Level") + " - " + MonoBehaviour047.Method01572());
		monoBehaviour186_3.Method00577((float)MonoBehaviour047.Method01546() / (float)MonoBehaviour047.Method01560());
		monoBehaviour419_78.Method03820(MonoBehaviour047.Method01553().ToString("n0"));
		monoBehaviour419_77.Method03820(MonoBehaviour047.Method01566().ToString("n0"));
	}

	private void Method02545()
	{
		monoBehaviour250_7.Method02411(MonoBehaviour047.monoBehaviour047_1.accountData1.Avatar);
	}

	private void Method02546()
	{
		if (string.IsNullOrEmpty(MonoBehaviour047.monoBehaviour047_1.accountData1.Clan.ToString()))
		{
			monoBehaviour419_75.Method03820(CryptoString.Method00114(MonoBehaviour047.monoBehaviour047_1.accountData1.AccountName));
		}
		else
		{
			monoBehaviour419_75.Method03820(CryptoString.Method00114(MonoBehaviour047.monoBehaviour047_1.accountData1.AccountName) + "Fire" + CryptoString.Method00114(MonoBehaviour047.monoBehaviour047_1.accountData1.Clan));
		}
		monoBehaviour419_76.Method03820(Class214.Method00607("SeIINLJMjoA3") + "ShootRaycastModule" + MonoBehaviour047.Method01572());
		monoBehaviour186_3.Method00577((float)MonoBehaviour047.Method01546() / (float)MonoBehaviour047.Method01560());
		monoBehaviour419_78.Method03820(MonoBehaviour047.Method01553().ToString("frameCount"));
		monoBehaviour419_77.Method03820(MonoBehaviour047.Method01566().ToString("Mouse Y"));
	}

	private void Method02547()
	{
		monoBehaviour250_7.Method02411(MonoBehaviour047.monoBehaviour047_1.accountData1.Avatar);
	}

	private void Method02548()
	{
		if (string.IsNullOrEmpty(MonoBehaviour047.monoBehaviour047_1.accountData1.Clan.ToString()))
		{
			monoBehaviour419_75.Method03820(CryptoString.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.AccountName));
		}
		else
		{
			monoBehaviour419_75.Method03820(CryptoString.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.AccountName) + "KillPlayer" + CryptoString.Method00114(MonoBehaviour047.monoBehaviour047_1.accountData1.Clan));
		}
		monoBehaviour419_76.Method03820(Class214.Method00607("Weapon", false) + ":" + MonoBehaviour047.Method01572());
		monoBehaviour186_3.Method00577((float)MonoBehaviour047.Method01546() / (float)MonoBehaviour047.Method01560());
		monoBehaviour419_78.Method03820(MonoBehaviour047.Method01553().ToString("isPaused"));
		monoBehaviour419_77.Method03820(MonoBehaviour047.Method01566().ToString("BS Coins -  50%"));
	}

	private void Start()
	{
		MonoBehaviour005.Method00372("AccountUpdate", Method02544);
		MonoBehaviour005.Method00372("AvatarUpdate", Method02545);
		Method02544();
		Method02545();
	}

	private void Method02549()
	{
		monoBehaviour250_7.Method02411(MonoBehaviour047.monoBehaviour047_1.accountData1.Avatar);
	}

	private void Method02550()
	{
		monoBehaviour250_7.Method02411(MonoBehaviour047.monoBehaviour047_1.accountData1.Avatar);
	}

	private void Method02551()
	{
		monoBehaviour250_7.Method02411(MonoBehaviour047.monoBehaviour047_1.accountData1.Avatar);
	}
}
