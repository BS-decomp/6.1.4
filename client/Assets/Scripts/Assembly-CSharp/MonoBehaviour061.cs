using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour061 : MonoBehaviour109
{
	public CryptoInt cryptoInt6 = CryptoInt.Method00074(100);

	private WeaponData weaponData2;

	private void OnPhotonPlayerConnected(Class012 class012_56)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_56);
		}
	}

	private void Start()
	{
		Method02695().Method03784("PhotonOnScore", Method00353);
		Method02695().Method03784("OnKilledPlayer", Method00354);
		Method02695().Method03784("PhotonNextLevel", Method00347);
		MonoBehaviour309.Method05568(Enum017.PlayRound);
		MonoBehaviour282.Method05246(Enum097.Static);
		MonoBehaviour417.Method06972(true, CryptoInt.Method00074(cryptoInt6));
		MonoBehaviour096.Method02528(Enum104.Knife, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
		int number3364 = Class033.Method01084().Method05813();
		WeaponData weaponData = MonoBehaviour096.Method00499(number3364);
		if (CryptoBool.Method00074(weaponData.Secret) || CryptoBool.Method00074(weaponData.Lock))
		{
			number3364 = MonoBehaviour403.int4;
			Class033.Method01162();
		}
		weaponData2 = MonoBehaviour096.Method00499(number3364);
		MonoBehaviour096.Method02528(CryptoInt.Method00074(weaponData2.ID));
		MonoBehaviour059.Method00752(Method00357);
		MonoBehaviour309.cryptoInt23 = cryptoInt6;
		MonoBehaviour309.flag426 = false;
		MonoBehaviour309.Method05564();
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", Method00350);
		MonoBehaviour005.Method00372<Enum092>("AutoBalance", Method00344);
	}

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	[CompilerGenerated]
	private void Method01761()
	{
		Method00349();
	}

	private void Method00716()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Method01762(Class067 class067_22)
	{
		Struct016 struct016_90 = Struct016.Method00028(class067_22.Method01688());
		MonoBehaviour005.Method00376("[vector3]", struct016_90);
		Class033.Method01085().Method01792();
		Class075.Method01792();
		MonoBehaviour214.Method04291(class067_22.class012_3.Method00620());
		if (struct016_90.flag197)
		{
			Class075.Method01784(MonoBehaviour403.int12);
			Class075.Method01798(MonoBehaviour403.int10);
			Class075.Method01794();
		}
		else
		{
			Class075.Method01784(MonoBehaviour403.int6);
			Class075.Method01796(MonoBehaviour403.int5);
		}
	}

	private void Method01763(Class067 class067_23)
	{
		MonoBehaviour309.Method05566((GameMode)(-124));
	}

	private void Method00344(Enum092 enum092_17)
	{
		MonoBehaviour309.Method05570(enum092_17);
		Method00349();
	}

	private void Method00357(Enum092 enum092_18)
	{
		MonoBehaviour019.Method00713("Display");
		Method00349();
	}

	public void Method00355(Enum092 enum092_19)
	{
		Class315 class315_18 = Method02695().Method03553();
		class315_18.Method05060((byte)enum092_19);
		Method02695().Method01184("PhotonOnScore", PhotonTargets.MasterClient, class315_18);
	}

	private void Method00350(Struct016 struct016_9)
	{
		Class033.Method01085().Method01795();
		Class075.Method01795();
		MonoBehaviour256.Method00212(struct016_9);
		MonoBehaviour214.Method00549(struct016_9);
		if (struct016_9.Method02985())
		{
			Method00355(struct016_9.enum092_3);
			Class315 class315_19 = Method02695().Method03553();
			class315_19.Method05060(struct016_9.Method00016());
			Method02695().Method01184("OnKilledPlayer", Class012.Method00589(struct016_9.number293), class315_19);
		}
		Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_9.vector3_59);
		MonoBehaviour282.Method05246(Enum097.Dead, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles, vector * MonoBehaviour403.int100);
		MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_9.flag197);
		TimerManager.In(MonoBehaviour403.int3, () =>
		{
			Method00349();
		});
	}

	[Attribute012]
	private void Method00353(Class067 class067_24)
	{
		switch ((Enum092)class067_24.Method01686())
		{
		case Enum092.Blue:
			MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
			break;
		case Enum092.Red:
			MonoBehaviour309.cryptoInt25 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt25);
			break;
		}
		MonoBehaviour309.Method05567();
		if (MonoBehaviour309.Method05577())
		{
			MonoBehaviour309.Method05568(Enum017.EndRound);
			if (MonoBehaviour309.Method05573() == Enum092.Blue)
			{
				MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int5, "Blue Win");
			}
			else if (MonoBehaviour309.Method05573() == Enum092.Red)
			{
				MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int5, "Red Win");
			}
			Method02695().Method01184("PhotonNextLevel", PhotonTargets.All);
		}
	}

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Method00930()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Method00709()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != (GameMode)115)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	private void Method00349()
	{
		MonoBehaviour025 monoBehaviour025_19 = MonoBehaviour309.Method01085();
		monoBehaviour025_19.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01368().Method04809(), MonoBehaviour044.Method01368().Method04815());
		monoBehaviour025_19.monoBehaviour408_1.Method06855(weaponData2.Type);
	}

	private void Awake()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != GameMode.Only)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	[Attribute012]
	private void Method00347(Class067 class067_25)
	{
		MonoBehaviour309.Method05566(GameMode.Only);
	}

	[Attribute012]
	private void Method00354(Class067 class067_26)
	{
		Struct016 struct016_91 = Struct016.Method00028(class067_26.Method01688());
		MonoBehaviour005.Method00376("KillPlayer", struct016_91);
		Class033.Method01085().Method01792();
		Class075.Method01792();
		MonoBehaviour214.Method04291(class067_26.class012_3.Method00620());
		if (struct016_91.flag197)
		{
			Class075.Method01784(MonoBehaviour403.int12);
			Class075.Method01796(MonoBehaviour403.int10);
			Class075.Method01794();
		}
		else
		{
			Class075.Method01784(MonoBehaviour403.int6);
			Class075.Method01796(MonoBehaviour403.int5);
		}
	}
}
