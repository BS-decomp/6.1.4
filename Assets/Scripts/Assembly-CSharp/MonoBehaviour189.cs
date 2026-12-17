using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour189 : MonoBehaviour109
{
	private sealed class Class192
	{
		internal Class012 class012_15;

		internal void Method03984()
		{
			MonoBehaviour309.Method05567(class012_15);
		}

		internal void Method03985()
		{
			MonoBehaviour309.Method05567(class012_15);
		}

		internal void Method03986()
		{
			MonoBehaviour309.Method05567(class012_15);
		}

		internal void Method03987()
		{
			MonoBehaviour309.Method05567(class012_15);
		}

		internal void Method03988()
		{
			MonoBehaviour309.Method05567(class012_15);
		}

		internal void Method03989()
		{
			MonoBehaviour309.Method05567(class012_15);
		}

		internal void Method03990()
		{
			MonoBehaviour309.Method05567(class012_15);
		}

		internal void Method03991()
		{
			MonoBehaviour309.Method05567(class012_15);
		}
	}

	public CryptoInt cryptoInt17 = CryptoInt.Method00074(100);

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Method00399()
	{
		Method02699().Method03784("ws://", Method00353);
		Method02699().Method03784("System.IO.DirectoryInfo", Method00354);
		Method02695().Method03784("Error", Method00347);
		MonoBehaviour309.Method05568(Enum017.PlayRound);
		MonoBehaviour282.Method05241(Enum097.None, new object[1]);
		MonoBehaviour417.Method06972(false, CryptoInt.Method00074(cryptoInt17));
		MonoBehaviour059.Method01754();
		MonoBehaviour059.Method00752(Method03993);
		MonoBehaviour309.cryptoInt23 = cryptoInt17;
		MonoBehaviour309.Method05564();
		MonoBehaviour005.Method00372<Struct016>("Zombie", Method00350);
		MonoBehaviour005.Method00372<Enum092>("Pick up", Method00344);
	}

	private void Start()
	{
		Method02695().Method03784("PhotonOnScore", Method00353);
		Method02695().Method03784("OnKilledPlayer", Method00354);
		Method02695().Method03784("PhotonNextLevel", Method00347);
		MonoBehaviour309.Method05568(Enum017.PlayRound);
		MonoBehaviour282.Method05246(Enum097.Static);
		MonoBehaviour417.Method06972(true, CryptoInt.Method00074(cryptoInt17));
		MonoBehaviour059.Method01758();
		MonoBehaviour059.Method00752(Method00357);
		MonoBehaviour309.cryptoInt23 = cryptoInt17;
		MonoBehaviour309.Method05564();
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", Method00350);
		MonoBehaviour005.Method00372<Enum092>("AutoBalance", Method00344);
	}

	public void Method00355(Enum092 enum092_37)
	{
		Class315 class315_72 = Method02695().Method03553();
		class315_72.Method05060((byte)enum092_37);
		Method02695().Method01184("PhotonOnScore", PhotonTargets.MasterClient, class315_72);
	}

	private void Method00392()
	{
		Method02696().Method03784("c# exception:", Method00353);
		Method02700().Method03784("Loom", Method00354);
		Method02700().Method03784(".", Method00347);
		MonoBehaviour309.Method05568((Enum017)7);
		MonoBehaviour282.Method05241(Enum097.Spectate, new object[0]);
		MonoBehaviour417.Method06972(true, CryptoInt.Method00074(cryptoInt17));
		MonoBehaviour059.Method01758();
		MonoBehaviour059.Method00752(Method03993);
		MonoBehaviour309.cryptoInt23 = cryptoInt17;
		MonoBehaviour309.Method05571();
		MonoBehaviour005.Method00372<Struct016>("origin", Method00350);
		MonoBehaviour005.Method00372<Enum092>("Fatal: must provide a type of type_id", Method00344);
	}

	private void Method03992()
	{
		Method00349();
	}

	private void Method00350(Struct016 struct016_38)
	{
		Class033.Method01085().Method01795();
		Class075.Method01795();
		MonoBehaviour214.Method00549(struct016_38);
		MonoBehaviour256.Method00212(struct016_38);
		Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_38.vector3_59);
		MonoBehaviour282.Method05246(Enum097.Dead, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles, vector * MonoBehaviour403.int100);
		MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_38.flag197);
		if (struct016_38.Method02985())
		{
			Class315 class315_73 = Method02695().Method03553();
			class315_73.Method05060(struct016_38.Method00016());
			Method02695().Method01184("OnKilledPlayer", Class012.Method00589(struct016_38.number293), class315_73);
			Method00355(struct016_38.enum092_3);
		}
		TimerManager.In(MonoBehaviour403.int3, () =>
		{
			Method00349();
		});
	}

	private void Method01209()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void OnPhotonPlayerConnected(Class012 class012_116)
	{
		Class192 class192_1 = new Class192();
		class192_1.class012_15 = class012_116;
		if (Class033.Method00622())
		{
			TimerManager.In(0.5f, class192_1.Method03988);
		}
	}

	[Attribute012]
	private void Method00353(Class067 class067_80)
	{
		switch ((Enum092)class067_80.Method01686())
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

	private void Method00344(Enum092 enum092_38)
	{
		MonoBehaviour309.Method05570(enum092_38);
		Method00349();
	}

	private void Method00349()
	{
		MonoBehaviour025 monoBehaviour025_39 = MonoBehaviour309.Method01085();
		monoBehaviour025_39.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01368().Method04809(), MonoBehaviour044.Method01368().Method04815());
		monoBehaviour025_39.monoBehaviour408_1.Method06855(Enum104.Rifle);
	}

	private void Awake()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != GameMode.TeamDeathmatch)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	private void Method00648()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != GameMode.TeamDeathmatch)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	private void Method03993(Enum092 enum092_39)
	{
		MonoBehaviour019.Method00712("=");
		if (enum092_39 == Enum092.None)
		{
			MonoBehaviour282.Method05241(Enum097.Static, new object[0]);
			MonoBehaviour282.flag402 = false;
			MonoBehaviour217.Method04328().Method00901().SetActive(false);
			MonoBehaviour217.Method04321().Method00901().SetActive(false);
			MonoBehaviour034.Method01023(true);
		}
		else
		{
			Method00349();
		}
	}

	[CompilerGenerated]
	private void Method03994()
	{
		Method00349();
	}

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	[Attribute012]
	private void Method00347(Class067 class067_81)
	{
		MonoBehaviour309.Method05566(GameMode.TeamDeathmatch);
	}

	private void Method00357(Enum092 enum092_40)
	{
		MonoBehaviour019.Method00713("Display");
		if (enum092_40 == Enum092.None)
		{
			MonoBehaviour282.Method05246(Enum097.Spectate);
			MonoBehaviour282.flag402 = true;
			MonoBehaviour217.Method04328().Method00901().SetActive(false);
			MonoBehaviour217.Method04311().Method00901().SetActive(false);
			MonoBehaviour034.Method01023(true);
		}
		else
		{
			Method00349();
		}
	}

	private void Method00888()
	{
		Method02698().Method03784("c# exception:", Method00353);
		Method02695().Method03784("FindChild", Method00354);
		Method02700().Method03784("Any", Method00347);
		MonoBehaviour309.Method05568((Enum017)8);
		MonoBehaviour282.Method05241(Enum097.Dead, new object[1]);
		MonoBehaviour417.Method07088(true, CryptoInt.Method00074(cryptoInt17));
		MonoBehaviour059.Method01754();
		MonoBehaviour059.Method00752(Method00357);
		MonoBehaviour309.cryptoInt23 = cryptoInt17;
		MonoBehaviour309.Method05571();
		MonoBehaviour005.Method00372<Struct016>(" quality", Method00350);
		MonoBehaviour005.Method00372<Enum092>("WaitPlayer", Method00344);
	}

	[Attribute012]
	private void Method00354(Class067 class067_82)
	{
		Struct016 struct016_101 = Struct016.Method00028(class067_82.Method01688());
		MonoBehaviour005.Method00376("KillPlayer", struct016_101);
		Class033.Method01085().Method01792();
		Class075.Method01792();
		MonoBehaviour214.Method04291(class067_82.class012_3.Method00620());
		if (struct016_101.flag197)
		{
			Class075.Method01784(MonoBehaviour403.int10);
			Class075.Method01796(MonoBehaviour403.int8);
			Class075.Method01794();
		}
		else
		{
			Class075.Method01784(MonoBehaviour403.int5);
			Class075.Method01796(MonoBehaviour403.int4);
		}
	}
}
