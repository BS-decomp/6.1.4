using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour040 : MonoBehaviour109
{
	private sealed class Class036
	{
		internal double doubleValue2;

		internal float number101;

		internal MonoBehaviour040 monoBehaviour040_1;

		internal void Method01216()
		{
			number101 -= (float)(Class033.Method01119() - doubleValue2);
			MonoBehaviour417.Method07087(number101, monoBehaviour040_1.Method01226);
		}

		internal void Method01217()
		{
			number101 -= (float)(Class033.Method01119() - doubleValue2);
			MonoBehaviour417.Method07085(number101, monoBehaviour040_1.Method01226);
		}

		internal void Method01218()
		{
			number101 -= (float)(Class033.Method01119() - doubleValue2);
			MonoBehaviour417.Method07085(number101, monoBehaviour040_1.Method01226);
		}

		internal void Method01219()
		{
			number101 -= (float)(Class033.Method01119() - doubleValue2);
			MonoBehaviour417.Method07087(number101, monoBehaviour040_1.Method01226);
		}

		internal void Method01220()
		{
			number101 -= (float)(Class033.Method01119() - doubleValue2);
			MonoBehaviour417.Method07087(number101, monoBehaviour040_1.Method01226);
		}

		internal void Method01221()
		{
			number101 -= (float)(Class033.Method01119() - doubleValue2);
			MonoBehaviour417.Method06970(number101, monoBehaviour040_1.Method01226);
		}

		internal void Method01222()
		{
			number101 -= (float)(Class033.Method01119() - doubleValue2);
			MonoBehaviour417.Method06970(number101, monoBehaviour040_1.Method01226);
		}

		internal void Method01223()
		{
			number101 -= (float)(Class033.Method01119() - doubleValue2);
			MonoBehaviour417.Method06970(number101, monoBehaviour040_1.Method01226);
		}
	}

	private Vector3 vector3_6;

	private Quaternion rotation2;

	private static MonoBehaviour040 monoBehaviour040_2;

	private void Method01224()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Start()
	{
		monoBehaviour040_2 = this;
		Method02695().Method03784("StartTimer", Method01236);
		Method02695().Method03784("UpdateTimer", Method01231);
		Method02695().Method03784("OnFinishRound", Method00522);
		MonoBehaviour309.Method05568(Enum017.PlayRound);
		MonoBehaviour417.Method06972(true, MonoBehaviour403.int0);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(MonoBehaviour403.int1);
		MonoBehaviour019.Method00713("Display");
		MonoBehaviour309.flag426 = false;
		MonoBehaviour039.flag109 = true;
		MonoBehaviour282.Method05246(Enum097.Static);
		TimerManager.In(MonoBehaviour403.float05, () =>
		{
			MonoBehaviour309.Method05570(Enum092.Blue);
			vector3_6 = MonoBehaviour044.Method01368(Enum092.Blue).Method00902().position;
			rotation2 = MonoBehaviour044.Method01368(Enum092.Blue).Method00902().rotation;
			MonoBehaviour025 monoBehaviour025_62 = MonoBehaviour309.Method01085();
			monoBehaviour025_62.flag71 = true;
			monoBehaviour025_62.monoBehaviour041_1.GetComponent<Camera>().farClipPlane = MonoBehaviour403.int300;
			monoBehaviour025_62.monoBehaviour226_1.cryptoFloatFast4 = CryptoFloatFast.Method00074(MonoBehaviour403.float013);
			monoBehaviour025_62.monoBehaviour226_1.cryptoFloatFast10 = CryptoFloatFast.Method00074(MonoBehaviour403.float015);
			monoBehaviour025_62.monoBehaviour226_1.cryptoFloatFast9 = CryptoFloatFast.Method00074(1.045f);
			monoBehaviour025_62.monoBehaviour226_1.cryptoFloatFast11 = CryptoFloatFast.Method00074(MonoBehaviour403.int90);
			Method00349();
			TimerManager.In(MonoBehaviour403.float15, () =>
			{
				if (Class033.Method00622())
				{
					Method02695().Method01184("StartTimer", PhotonTargets.All);
				}
			});
		});
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", Method00350);
	}

	private void Method01225()
	{
		MonoBehaviour309.monoBehaviour383_6.Method06579(MonoBehaviour044.Method01368().Method04809(), MonoBehaviour044.Method01368().Method04815());
		MonoBehaviour309.Method01085().Method00861();
	}

	private void Method01226()
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05568(Enum017.EndRound);
			MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int5, "Next Map");
			Method02695().Method01184("OnFinishRound", PhotonTargets.All);
		}
	}

	[Attribute012]
	private void Method00522(Class067 class067_17)
	{
		MonoBehaviour309.Method05566(GameMode.Surf);
	}

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Method01227(Class067 class067_18)
	{
		MonoBehaviour309.Method05566((GameMode)(-68));
	}

	[CompilerGenerated]
	private void Method01228()
	{
		MonoBehaviour309.Method05570(Enum092.Blue);
		vector3_6 = MonoBehaviour044.Method01368(Enum092.Blue).Method00902().position;
		rotation2 = MonoBehaviour044.Method01368(Enum092.Blue).Method00902().rotation;
		MonoBehaviour025 monoBehaviour025_16 = MonoBehaviour309.Method01085();
		monoBehaviour025_16.flag71 = true;
		monoBehaviour025_16.monoBehaviour041_1.GetComponent<Camera>().farClipPlane = MonoBehaviour403.int300;
		monoBehaviour025_16.monoBehaviour226_1.cryptoFloatFast4 = CryptoFloatFast.Method00074(MonoBehaviour403.float013);
		monoBehaviour025_16.monoBehaviour226_1.cryptoFloatFast10 = CryptoFloatFast.Method00074(MonoBehaviour403.float015);
		monoBehaviour025_16.monoBehaviour226_1.cryptoFloatFast9 = CryptoFloatFast.Method00074(1.045f);
		monoBehaviour025_16.monoBehaviour226_1.cryptoFloatFast11 = CryptoFloatFast.Method00074(MonoBehaviour403.int90);
		Method00349();
		TimerManager.In(MonoBehaviour403.float15, () =>
		{
			if (Class033.Method00622())
			{
				Method02695().Method01184("StartTimer", PhotonTargets.All);
			}
		});
	}

	private void Awake()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != GameMode.Surf)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	public static void Method01229()
	{
		monoBehaviour040_2.Method01225();
	}

	public static void Method01230()
	{
		monoBehaviour040_2.Method01225();
	}

	private void Method00350(Struct016 struct016_8)
	{
		Class033.Method01085().Method01795();
		MonoBehaviour309.cryptoInt25 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt25);
		MonoBehaviour417.Method01596(MonoBehaviour403.int0, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
		Method01225();
	}

	[Attribute012]
	private void Method01231(Class067 class067_19)
	{
		Class036 class036_1 = new Class036();
		class036_1.monoBehaviour040_1 = this;
		class036_1.number101 = class067_19.Method01673();
		class036_1.doubleValue2 = class067_19.Method01684();
		TimerManager.In(MonoBehaviour403.float15, class036_1.Method01223);
	}

	private void Method01232()
	{
		MonoBehaviour309.Method05570(Enum092.None);
		vector3_6 = MonoBehaviour044.Method01368(Enum092.None).Method04817().position;
		rotation2 = MonoBehaviour044.Method01376(Enum092.None).Method04817().rotation;
		MonoBehaviour025 monoBehaviour025_17 = MonoBehaviour309.Method01085();
		monoBehaviour025_17.flag71 = false;
		monoBehaviour025_17.monoBehaviour041_1.GetComponent<Camera>().farClipPlane = MonoBehaviour403.int300;
		monoBehaviour025_17.monoBehaviour226_1.cryptoFloatFast4 = CryptoFloatFast.Method00074(MonoBehaviour403.float013);
		monoBehaviour025_17.monoBehaviour226_1.cryptoFloatFast10 = CryptoFloatFast.Method00074(MonoBehaviour403.float015);
		monoBehaviour025_17.monoBehaviour226_1.cryptoFloatFast9 = CryptoFloatFast.Method00074(910f);
		monoBehaviour025_17.monoBehaviour226_1.cryptoFloatFast11 = CryptoFloatFast.Method00074(MonoBehaviour403.int90);
		Method00349();
		TimerManager.In(MonoBehaviour403.float15, () =>
		{
			if (Class033.Method00622())
			{
				Method02695().Method01184("StartTimer", PhotonTargets.All);
			}
		});
	}

	[CompilerGenerated]
	private void Method01233()
	{
		if (Class033.Method00622())
		{
			Method02695().Method01184("StartTimer", PhotonTargets.All);
		}
	}

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void OnPhotonPlayerConnected(Class012 class012_49)
	{
		if (Class033.Method00622() && MonoBehaviour417.class371_1.flag612)
		{
			Class315 class315_17 = Method02695().Method03553();
			class315_17.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
			Method02695().Method01184("UpdateTimer", class012_49, class315_17);
		}
	}

	private void Method01234(Class067 class067_20)
	{
		float num = MonoBehaviour403.int360 * MonoBehaviour403.int10;
		num -= (float)(Class033.Method01119() - class067_20.Method01684());
		MonoBehaviour417.Method07087(num, Method01226);
	}

	public static void Method01235(int number1275, int number1276)
	{
		Transform transform = MonoBehaviour044.Method01368().Method04817();
		transform.position = monoBehaviour040_2.vector3_6;
		transform.rotation = monoBehaviour040_2.rotation2;
		MonoBehaviour365.Method00212(Class033.Method01085().Method00596() + "Gold1", true, MonoBehaviour403.int5, "SPQIFLMBj5ohMYtTMadc4PA=");
		Class075.Method01784(number1275);
		Class075.Method01796(number1276);
		MonoBehaviour309.monoBehaviour383_6.Method06579(MonoBehaviour044.Method01368().Method04812(), Vector3.up * UnityEngine.Random.Range(MonoBehaviour403.int0, MonoBehaviour403.int360));
		MonoBehaviour309.Method01085().Method00861();
		Class033.Method01085().Method01792();
		MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
		MonoBehaviour417.Method01597(MonoBehaviour403.int0, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
	}

	[Attribute012]
	private void Method01236(Class067 class067_21)
	{
		float num = MonoBehaviour403.int360 * MonoBehaviour403.int10;
		num -= (float)(Class033.Method01119() - class067_21.Method01684());
		MonoBehaviour417.Method06970(num, Method01226);
	}

	public static void Method01237(int number1277, int number1278)
	{
		Transform transform = MonoBehaviour044.Method01368().Method00902();
		transform.position = monoBehaviour040_2.vector3_6;
		transform.rotation = monoBehaviour040_2.rotation2;
		MonoBehaviour365.Method00212(Class033.Method01085().Method00596() + " [@]", false, MonoBehaviour403.int5, "Finished map");
		Class075.Method01784(number1277);
		Class075.Method01796(number1278);
		MonoBehaviour309.monoBehaviour383_6.Method06579(MonoBehaviour044.Method01368().Method04809(), Vector3.up * UnityEngine.Random.Range(MonoBehaviour403.int0, MonoBehaviour403.int360));
		MonoBehaviour309.Method01085().Method00861();
		Class033.Method01085().Method01792();
		MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
		MonoBehaviour417.Method01596(MonoBehaviour403.int0, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
	}

	public static void Method01238(int number1279, int number1280)
	{
		Transform transform = MonoBehaviour044.Method01375().Method00902();
		transform.position = monoBehaviour040_2.vector3_6;
		transform.rotation = monoBehaviour040_2.rotation2;
		MonoBehaviour365.Method00212(Class033.Method01085().Method00596() + "c# exception:", true, MonoBehaviour403.int5, "c# exception:");
		Class075.Method01784(number1279);
		Class075.Method01798(number1280);
		MonoBehaviour309.monoBehaviour383_6.Method06579(MonoBehaviour044.Method01368().Method04810(), Vector3.up * UnityEngine.Random.Range(MonoBehaviour403.int0, MonoBehaviour403.int360));
		MonoBehaviour309.Method01085().Method00861();
		Class033.Method01085().Method01792();
		MonoBehaviour309.cryptoInt24 = CryptoInt.Method00182(MonoBehaviour309.cryptoInt24);
		MonoBehaviour417.Method01597(MonoBehaviour403.int0, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
	}

	private void Method00349()
	{
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
		MonoBehaviour025 monoBehaviour025_18 = MonoBehaviour309.Method01085();
		monoBehaviour025_18.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01368().Method04809(), MonoBehaviour044.Method01368().Method04815());
		monoBehaviour025_18.monoBehaviour408_1.Method06855(Enum104.Knife);
		monoBehaviour025_18.Method00861();
	}
}
