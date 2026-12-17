using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour372 : MonoBehaviour109
{
	public CryptoInt cryptoInt30 = CryptoInt.Method00074(50);

	private CryptoInt cryptoInt31 = CryptoInt.Method00074(0);

	private CryptoInt cryptoInt32 = CryptoInt.Method00074(0);

	private void Method00942()
	{
		if (Class033.Method01096())
		{
			Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != (GameMode)(-6))
		{
			Object.Destroy(this);
		}
	}

	private void Start()
	{
		Method02695().Method03784("PhotonOnScore", Method00353);
		Method02695().Method03784("OnKilledPlayer", Method00354);
		Method02695().Method03784("PhotonNextLevel", Method00347);
		MonoBehaviour309.Method05568(Enum017.PlayRound);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(MonoBehaviour403.int1);
		MonoBehaviour309.flag428 = true;
		MonoBehaviour417.Method06972(true, CryptoInt.Method00074(cryptoInt30));
		MonoBehaviour309.cryptoInt23 = cryptoInt30;
		MonoBehaviour019.Method00713("Display");
		MonoBehaviour039.flag109 = true;
		MonoBehaviour282.Method05246(Enum097.Static);
		TimerManager.In(MonoBehaviour403.float05, () =>
		{
			MonoBehaviour309.Method05570(Enum092.Blue);
			Method00349();
		});
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", Method00350);
	}

	private void Method00350(Struct016 struct016_81)
	{
		Class033.Method01085().Method01795();
		Class075.Method01795();
		cryptoInt32 = CryptoInt.Method00097(cryptoInt32);
		MonoBehaviour417.Method01596(CryptoInt.Method00074(cryptoInt30), CryptoInt.Method00074(cryptoInt31), CryptoInt.Method00074(cryptoInt32));
		MonoBehaviour256.Method00212(struct016_81);
		MonoBehaviour214.Method00549(struct016_81);
		Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_81.vector3_59);
		MonoBehaviour282.Method05246(Enum097.Dead, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles, vector * MonoBehaviour403.int100);
		MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_81.flag197);
		if (struct016_81.Method02985())
		{
			Class315 class315_208 = Method02695().Method03553();
			class315_208.Method05060(struct016_81.Method00016());
			Method02695().Method01184("OnKilledPlayer", Class012.Method00589(struct016_81.number293), class315_208);
		}
		TimerManager.In(MonoBehaviour403.int3, () =>
		{
			Method00349();
		});
	}

	private void Method01264()
	{
		if (Class033.Method01096())
		{
			Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != (GameMode)41)
		{
			Object.Destroy(this);
		}
	}

	private void Method02971(Struct016 struct016_82)
	{
		Class033.Method01085().Method01795();
		Class075.Method01795();
		cryptoInt32 = CryptoInt.Method00181(cryptoInt32);
		MonoBehaviour417.Method01596(CryptoInt.Method00074(cryptoInt30), CryptoInt.Method00074(cryptoInt31), CryptoInt.Method00074(cryptoInt32));
		MonoBehaviour256.Method00212(struct016_82);
		MonoBehaviour214.Method00549(struct016_82);
		Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_82.vector3_59);
		object[] array = new object[2];
		array[0] = MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position;
		array[1] = MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles;
		array[6] = vector * MonoBehaviour403.int100;
		MonoBehaviour282.Method05246(Enum097.Dead, array);
		MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_82.flag197);
		if (struct016_82.Method02984())
		{
			Class315 class315_209 = Method02700().Method03553();
			class315_209.Method05060(struct016_82.Method00016());
			Method02695().Method01184("Button", Class012.Method00589(struct016_82.number293), class315_209);
		}
		TimerManager.In(MonoBehaviour403.int3, () =>
		{
			Method00349();
		});
	}

	public void Method00355(Class012 class012_171)
	{
		Class315 class315_210 = Method02695().Method03553();
		class315_210.Method05060(class012_171);
		Method02695().Method01184("PhotonOnScore", PhotonTargets.MasterClient, class315_210);
	}

	private void Method00352()
	{
		if (Class033.Method01096())
		{
			Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != (GameMode)77)
		{
			Object.Destroy(this);
		}
	}

	private void Method06407(Class067 class067_190)
	{
		if (MonoBehaviour309.Method05578() == (Enum017)6)
		{
			Class012 class012_211 = Class012.Method00589(class067_190.Method01687());
			MonoBehaviour309.Method05568((Enum017)5);
			MonoBehaviour365.Method00212(class012_211.Method00596() + "Before Fix: 2 + 1 = ", false, MonoBehaviour403.int5, "ret = ");
			Method02696().Method01184("fdQwEJExpQ==", PhotonTargets.All);
		}
	}

	[Attribute012]
	private void Method00353(Class067 class067_191)
	{
		if (MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			Class012 class012_212 = Class012.Method00589(class067_191.Method01687());
			MonoBehaviour309.Method05568(Enum017.EndRound);
			MonoBehaviour365.Method00212(class012_212.Method00596() + " [@]", false, MonoBehaviour403.int5, "Win");
			Method02695().Method01184("PhotonNextLevel", PhotonTargets.All);
		}
	}

	private void Method03238(Class067 class067_192)
	{
		if (MonoBehaviour309.Method05578() == (Enum017)4)
		{
			Class012 class012_213 = Class012.Method00589(class067_192.Method01687());
			MonoBehaviour309.Method05568(Enum017.EndRound);
			MonoBehaviour365.Method00212(class012_213.Method00596() + "[/B]", false, MonoBehaviour403.int5, "Dr4OMKNNko44apt5PZ1OqA==");
			Method02695().Method01184(" sec", PhotonTargets.Others);
		}
	}

	private void Method00349()
	{
		MonoBehaviour025 monoBehaviour025_60 = MonoBehaviour309.Method01085();
		monoBehaviour025_60.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour251 monoBehaviour251_13 = MonoBehaviour044.Method01371();
		MonoBehaviour309.monoBehaviour383_6.Method06596(monoBehaviour251_13.Method04809(), monoBehaviour251_13.Method04815());
		monoBehaviour025_60.monoBehaviour408_1.Method06855(Enum104.Rifle);
	}

	[Attribute012]
	private void Method00354(Class067 class067_193)
	{
		Struct016 struct016_131 = Struct016.Method00028(class067_193.Method01688());
		MonoBehaviour005.Method00376("KillPlayer", struct016_131);
		Class033.Method01085().Method01792();
		Class075.Method01792();
		MonoBehaviour214.Method04291(class067_193.class012_3.Method00620());
		cryptoInt31 = CryptoInt.Method00097(cryptoInt31);
		MonoBehaviour417.Method01596(CryptoInt.Method00074(cryptoInt30), CryptoInt.Method00074(cryptoInt31), CryptoInt.Method00074(cryptoInt32));
		if (CryptoInt.Method00074(cryptoInt31) >= CryptoInt.Method00074(cryptoInt30))
		{
			Method00355(Class033.Method01085());
		}
		if (struct016_131.flag197)
		{
			Class075.Method01784(MonoBehaviour403.int10);
			Class075.Method01796(MonoBehaviour403.int6);
			Class075.Method01794();
		}
		else
		{
			Class075.Method01784(MonoBehaviour403.int5);
			Class075.Method01796(MonoBehaviour403.int3);
		}
	}

	private void Method04991(Class067 class067_194)
	{
		MonoBehaviour309.Method05566((GameMode)43);
	}

	private void Awake()
	{
		if (Class033.Method01096())
		{
			Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != GameMode.Deathmatch)
		{
			Object.Destroy(this);
		}
	}

	[CompilerGenerated]
	private void Method06408()
	{
		MonoBehaviour309.Method05570(Enum092.Blue);
		Method00349();
	}

	[Attribute012]
	private void Method00347(Class067 class067_195)
	{
		MonoBehaviour309.Method05566(GameMode.Deathmatch);
	}

	[CompilerGenerated]
	private void Method06409()
	{
		Method00349();
	}
}
