using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour004 : MonoBehaviour109
{
	private void Start()
	{
		Method02695().Method03784("PhotonOnScore", Method00353);
		Method02695().Method03784("OnKilledPlayer", Method00354);
		Method02695().Method03784("PhotonNextLevel", Method00347);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(MonoBehaviour403.int2);
		MonoBehaviour309.Method05568(Enum017.PlayRound);
		MonoBehaviour282.Method05246(Enum097.Static);
		MonoBehaviour417.Method06972(true, MonoBehaviour403.int80);
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
		MonoBehaviour059.Method00752(Method00357);
		MonoBehaviour309.cryptoInt23 = CryptoInt.Method00074(MonoBehaviour403.int80);
		MonoBehaviour309.flag426 = false;
		MonoBehaviour309.Method05564();
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", Method00350);
		MonoBehaviour005.Method00372<Enum092>("AutoBalance", Method00344);
	}

	private void Method00343()
	{
		Method02698().Method03784("tag", Method00353);
		Method02698().Method03784("'", Method00354);
		Method02700().Method03784("Call to Appodeal.getRewardAmount on not supported platform", Method00347);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(MonoBehaviour403.int2);
		MonoBehaviour309.Method05568((Enum017)5);
		MonoBehaviour282.Method05241((Enum097)6, new object[0]);
		MonoBehaviour417.Method07088(false, MonoBehaviour403.int80);
		MonoBehaviour096.Method02528((Enum104)4, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528((Enum104)5, MonoBehaviour403.int0);
		MonoBehaviour059.Method00752(Method00357);
		MonoBehaviour309.cryptoInt23 = CryptoInt.Method00074(MonoBehaviour403.int80);
		MonoBehaviour309.flag426 = false;
		MonoBehaviour309.Method05564();
		MonoBehaviour005.Method00372<Struct016>("c# exception:", Method00356);
		MonoBehaviour005.Method00372<Enum092>("OnKilledPlayer", Method00344);
	}

	private void Awake()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != GameMode.KnifeMode)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	private void Method00344(Enum092 enum092_9)
	{
		MonoBehaviour309.Method05570(enum092_9);
		Method00349();
	}

	private void Method00345()
	{
		Method02699().Method03784("test3", Method00353);
		Method02700().Method03784("++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++", Method00354);
		Method02698().Method03784("+", Method00347);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(MonoBehaviour403.int2);
		MonoBehaviour309.Method05568((Enum017)8);
		MonoBehaviour282.Method05241(Enum097.Static, new object[0]);
		MonoBehaviour417.Method06972(true, MonoBehaviour403.int80);
		MonoBehaviour096.Method02528((Enum104)4, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528((Enum104)7, MonoBehaviour403.int0);
		MonoBehaviour059.Method00752(Method00357);
		MonoBehaviour309.cryptoInt23 = CryptoInt.Method00074(MonoBehaviour403.int80);
		MonoBehaviour309.flag426 = true;
		MonoBehaviour309.Method05564();
		MonoBehaviour005.Method00372<Struct016>("e", Method00356);
		MonoBehaviour005.Method00372<Enum092>(": ", Method00344);
	}

	[CompilerGenerated]
	private void Method00346()
	{
		Method00349();
	}

	[Attribute012]
	private void Method00347(Class067 class067_5)
	{
		MonoBehaviour309.Method05566(GameMode.KnifeMode);
	}

	private void Method00348(Class012 class012_28)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_28);
		}
	}

	private void Method00349()
	{
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
		MonoBehaviour025 monoBehaviour025_13 = MonoBehaviour309.Method01085();
		monoBehaviour025_13.Method00847(MonoBehaviour403.int1);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01368().Method04809(), MonoBehaviour044.Method01368().Method04815());
		monoBehaviour025_13.monoBehaviour408_1.Method06855(Enum104.Knife);
	}

	private void Method00350(Struct016 struct016_3)
	{
		Class033.Method01085().Method01795();
		Class075.Method01795();
		MonoBehaviour256.Method00212(struct016_3);
		MonoBehaviour214.Method00549(struct016_3);
		if (struct016_3.Method02985())
		{
			Method00355(struct016_3.enum092_3);
			Class315 class315_12 = Method02695().Method03553();
			class315_12.Method05060(struct016_3.Method00016());
			Method02695().Method01184("OnKilledPlayer", Class012.Method00589(struct016_3.number293), class315_12);
		}
		Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_3.vector3_59);
		MonoBehaviour282.Method05246(Enum097.Dead, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles, vector * MonoBehaviour403.int100);
		MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_3.flag197);
		TimerManager.In(MonoBehaviour403.int3, () =>
		{
			Method00349();
		});
	}

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Method00351(Class012 class012_29)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_29);
		}
	}

	private void Method00352()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != GameMode.ZombieSurvival)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	[Attribute012]
	private void Method00353(Class067 class067_6)
	{
		switch ((Enum092)class067_6.Method01686())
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

	[Attribute012]
	private void Method00354(Class067 class067_7)
	{
		Struct016 struct016_87 = Struct016.Method00028(class067_7.Method01688());
		Class033.Method01085().Method01792();
		Class075.Method01792();
		MonoBehaviour214.Method04291(class067_7.class012_3.Method00620());
		if (struct016_87.flag197)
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

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	public void Method00355(Enum092 enum092_10)
	{
		Class315 class315_13 = Method02695().Method03553();
		class315_13.Method05060((byte)enum092_10);
		Method02695().Method01184("PhotonOnScore", PhotonTargets.MasterClient, class315_13);
	}

	private void Method00356(Struct016 struct016_4)
	{
		Class033.Method01085().Method01795();
		Class075.Method01795();
		MonoBehaviour256.Method00212(struct016_4);
		MonoBehaviour214.Method00549(struct016_4);
		if (struct016_4.Method02987())
		{
			Method00355(struct016_4.enum092_3);
			Class315 class315_14 = Method02700().Method03553();
			class315_14.Method05060(struct016_4.Method00016());
			Method02699().Method01184("disableLocationPermissionCheck", Class012.Method00589(struct016_4.number293), class315_14);
		}
		Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_4.vector3_59);
		object[] array = new object[0];
		array[0] = MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position;
		array[0] = MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles;
		array[4] = vector * MonoBehaviour403.int100;
		MonoBehaviour282.Method05241(Enum097.Dead, array);
		MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_4.flag197);
		TimerManager.In(MonoBehaviour403.int3, Method00358);
	}

	private void OnPhotonPlayerConnected(Class012 class012_30)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_30);
		}
	}

	private void Method00357(Enum092 enum092_11)
	{
		MonoBehaviour019.Method00713("Display");
		Method00349();
	}

	private void Method00358()
	{
		Method00349();
	}
}
