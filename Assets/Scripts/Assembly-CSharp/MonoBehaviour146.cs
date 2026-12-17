using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour146 : MonoBehaviour109
{
	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Method00357(Enum092 enum092_31)
	{
		MonoBehaviour019.Method00713("Display");
		Method00349();
	}

	public void Method00355(Enum092 enum092_32)
	{
		Class315 class315_55 = Method02695().Method03553();
		class315_55.Method05060((byte)enum092_32);
		Method02695().Method01184("PhotonOnScore", PhotonTargets.MasterClient, class315_55);
	}

	private void Method03236(Struct016 struct016_28)
	{
		Class033.Method01085().Method01795();
		Class075.Method01795();
		MonoBehaviour256.Method00212(struct016_28);
		MonoBehaviour214.Method00549(struct016_28);
		if (struct016_28.Method02984())
		{
			Method03239(struct016_28.enum092_3);
			Class315 class315_56 = Method02700().Method03553();
			class315_56.Method05060(struct016_28.Method00016());
			Method02695().Method01184("lightProbeAnchor", Class012.Method00589(struct016_28.number293), class315_56);
		}
		Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_28.vector3_59);
		object[] array = new object[6];
		array[0] = MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position;
		array[0] = MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles;
		array[5] = vector * MonoBehaviour403.int100;
		MonoBehaviour282.Method05246(Enum097.None, array);
		MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_28.flag197);
		TimerManager.In(MonoBehaviour403.int3, () =>
		{
			Method00349();
		});
	}

	private void Start()
	{
		Method02695().Method03784("OnKilledPlayer", Method00354);
		Method02695().Method03784("PhotonOnScore", Method00353);
		Method02695().Method03784("PhotonNextLevel", Method00347);
		MonoBehaviour309.Method05568(Enum017.PlayRound);
		MonoBehaviour282.Method05246(Enum097.Static);
		MonoBehaviour417.Method06972(true, MonoBehaviour403.int80);
		MonoBehaviour096.Method02528(Enum104.Knife, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int8);
		MonoBehaviour309.flag426 = false;
		MonoBehaviour309.cryptoInt23 = CryptoInt.Method00074(MonoBehaviour403.int80);
		MonoBehaviour309.Method05564();
		MonoBehaviour059.Method00752(Method00357);
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", Method00350);
		MonoBehaviour005.Method00372<Enum092>("AutoBalance", Method00344);
	}

	private void Method00349()
	{
		MonoBehaviour096.Method02528(Enum104.Knife, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int8);
		MonoBehaviour025 monoBehaviour025_33 = MonoBehaviour309.Method01085();
		monoBehaviour025_33.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01368().Method04809(), MonoBehaviour044.Method01368().Method04815());
		monoBehaviour025_33.monoBehaviour408_1.Method06855(Enum104.Rifle);
	}

	[Attribute012]
	private void Method00347(Class067 class067_55)
	{
		MonoBehaviour309.Method05566(GameMode.AWPMode);
	}

	private void Method00350(Struct016 struct016_29)
	{
		Class033.Method01085().Method01795();
		Class075.Method01795();
		MonoBehaviour256.Method00212(struct016_29);
		MonoBehaviour214.Method00549(struct016_29);
		if (struct016_29.Method02985())
		{
			Method00355(struct016_29.enum092_3);
			Class315 class315_57 = Method02695().Method03553();
			class315_57.Method05060(struct016_29.Method00016());
			Method02695().Method01184("OnKilledPlayer", Class012.Method00589(struct016_29.number293), class315_57);
		}
		Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_29.vector3_59);
		MonoBehaviour282.Method05246(Enum097.Dead, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles, vector * MonoBehaviour403.int100);
		MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_29.flag197);
		TimerManager.In(MonoBehaviour403.int3, () =>
		{
			Method00349();
		});
	}

	private void Method03237(Class012 class012_89)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_89);
		}
	}

	private void Method03238(Class067 class067_56)
	{
		switch ((Enum092)class067_56.Method01686())
		{
		case Enum092.Blue:
			MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
			break;
		case (Enum092)6:
			MonoBehaviour309.cryptoInt25 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt25);
			break;
		}
		MonoBehaviour309.Method05567();
		if (MonoBehaviour309.Method05577())
		{
			MonoBehaviour309.Method05568(Enum017.StartRound);
			if (MonoBehaviour309.Method05573() == Enum092.Blue)
			{
				MonoBehaviour365.Method00212("Button_Size_", true, MonoBehaviour403.int5, "getInstance");
			}
			else if (MonoBehaviour309.Method05573() == (Enum092)5)
			{
				MonoBehaviour365.Method00212("[WH Detector Service]", false, MonoBehaviour403.int5, ". The group number should be at least 1.");
			}
			Method02696().Method01184("threadPriority", PhotonTargets.Others);
		}
	}

	public void Method03239(Enum092 enum092_33)
	{
		Class315 class315_58 = Method02695().Method03553();
		class315_58.Method05060((byte)enum092_33);
		Method02700().Method01184("invalid arguments to UnityEngine.Vector3 constructor!", PhotonTargets.AllViaServer, class315_58);
	}

	private void Method00344(Enum092 enum092_34)
	{
		MonoBehaviour309.Method05570(enum092_34);
		Method00349();
	}

	[Attribute012]
	private void Method00353(Class067 class067_57)
	{
		switch ((Enum092)class067_57.Method01686())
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

	private void Awake()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != GameMode.AWPMode)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	private void Method00356(Struct016 struct016_30)
	{
		Class033.Method01085().Method01795();
		Class075.Method01795();
		MonoBehaviour256.Method00212(struct016_30);
		MonoBehaviour214.Method00549(struct016_30);
		if (struct016_30.Method02985())
		{
			Method03239(struct016_30.enum092_3);
			Class315 class315_59 = Method02699().Method03553();
			class315_59.Method05060(struct016_30.Method00018());
			Method02696().Method01184(".", Class012.Method00589(struct016_30.number293), class315_59);
		}
		Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_30.vector3_59);
		object[] array = new object[2];
		array[1] = MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position;
		array[0] = MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles;
		array[1] = vector * MonoBehaviour403.int100;
		MonoBehaviour282.Method05246(Enum097.Dead, array);
		MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_30.flag197);
		TimerManager.In(MonoBehaviour403.int3, () =>
		{
			Method00349();
		});
	}

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	[CompilerGenerated]
	private void Method03240()
	{
		Method00349();
	}

	private void OnPhotonPlayerConnected(Class012 class012_90)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_90);
		}
	}

	private void Method03241(Enum092 enum092_35)
	{
		MonoBehaviour309.Method05570(enum092_35);
		Method00349();
	}

	[Attribute012]
	private void Method00354(Class067 class067_58)
	{
		Struct016 struct016_97 = Struct016.Method00028(class067_58.Method01688());
		MonoBehaviour005.Method00376("KillPlayer", struct016_97);
		Class033.Method01085().Method01792();
		Class075.Method01792();
		MonoBehaviour214.Method04291(class067_58.class012_3.Method00620());
		if (struct016_97.flag197)
		{
			Class075.Method01784(MonoBehaviour403.int10);
			Class075.Method01796(MonoBehaviour403.int9);
			Class075.Method01794();
		}
		else
		{
			Class075.Method01784(MonoBehaviour403.int5);
			Class075.Method01796(MonoBehaviour403.int3);
		}
	}
}
