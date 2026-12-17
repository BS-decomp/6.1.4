using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour088 : MonoBehaviour109
{
	private sealed class Class113
	{
		internal Class012 class012_7;

		internal MonoBehaviour088 monoBehaviour088_1;
	}

	private sealed class Class114
	{
		internal Class315 class315_1;

		internal Class113 class113_1;

		internal MonoBehaviour088 monoBehaviour088_2;

		internal void Method02288()
		{
			if (MonoBehaviour417.class371_1.flag612)
			{
				class315_1 = monoBehaviour088_2.Method02695().Method03553();
				class315_1.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
				monoBehaviour088_2.Method02695().Method01184("UpdateTimer", class113_1.class012_7, class315_1);
			}
		}

		internal void Method02289()
		{
			if (MonoBehaviour417.class371_1.flag612)
			{
				class315_1 = monoBehaviour088_2.Method02698().Method03553();
				class315_1.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
				monoBehaviour088_2.Method02695().Method01184(": ", class113_1.class012_7, class315_1);
			}
		}

		internal void Method02290()
		{
			if (MonoBehaviour417.class371_1.flag612)
			{
				class315_1 = monoBehaviour088_2.Method02700().Method03553();
				class315_1.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
				monoBehaviour088_2.Method02700().Method01184("center", class113_1.class012_7, class315_1);
			}
		}

		internal void Method02291()
		{
			if (MonoBehaviour417.class371_1.flag612)
			{
				class315_1 = monoBehaviour088_2.Method02699().Method03553();
				class315_1.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
				monoBehaviour088_2.Method02695().Method01184("ms", class113_1.class012_7, class315_1);
			}
		}

		internal void Method02292()
		{
			if (MonoBehaviour417.class371_1.flag612)
			{
				class315_1 = monoBehaviour088_2.Method02698().Method03553();
				class315_1.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
				monoBehaviour088_2.Method02698().Method01184("Rotate", class113_1.class012_7, class315_1);
			}
		}

		internal void Method02293()
		{
			if (MonoBehaviour417.class371_1.flag612)
			{
				class315_1 = monoBehaviour088_2.Method02695().Method03553();
				class315_1.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
				monoBehaviour088_2.Method02696().Method01184("UpdateScore", class113_1.class012_7, class315_1);
			}
		}
	}

	public static MonoBehaviour088 monoBehaviour088_3;

	private int number221;

	[Attribute012]
	private void Method02294(Class067 class067_33)
	{
		int number3385 = class067_33.Method01687();
		MonoBehaviour238.monoBehaviour238_1.Method04549(number3385);
	}

	[Attribute012]
	private void Method00522(Class067 class067_34)
	{
		MonoBehaviour309.Method05566(GameMode.MiniGames);
	}

	[CompilerGenerated]
	private void Method02295()
	{
		if (MonoBehaviour417.class371_1.flag612)
		{
			MonoBehaviour238.monoBehaviour238_1.Method04551();
			Method02298();
			Method01225();
		}
	}

	private void Method00931()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Method02296()
	{
		MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
		MonoBehaviour417.Method01596(MonoBehaviour403.int0, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
		MonoBehaviour238.monoBehaviour238_1.Method04538();
		TimerManager.In(15f, () =>
		{
			if (MonoBehaviour417.class371_1.flag612)
			{
				MonoBehaviour238.monoBehaviour238_1.Method04551();
				Method02298();
				Method01225();
			}
		});
	}

	private void Awake()
	{
		monoBehaviour088_3 = this;
	}

	private void Method00349()
	{
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
		MonoBehaviour025 monoBehaviour025_24 = MonoBehaviour309.Method01085();
		monoBehaviour025_24.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01368(Enum092.Blue).Method00902().position, MonoBehaviour044.Method01368(Enum092.Blue).Method00902().eulerAngles);
		monoBehaviour025_24.monoBehaviour408_1.Method06855(Enum104.Knife);
		if (monoBehaviour025_24.enum092_2 != Enum092.Blue)
		{
			MonoBehaviour309.Method05570(Enum092.Blue);
		}
	}

	private void Method02297(Class012 class012_68)
	{
		Class113 class113_2 = new Class113();
		class113_2.class012_7 = class012_68;
		class113_2.monoBehaviour088_1 = this;
		if (Class033.Method00622())
		{
			Class114 class114_1 = new Class114();
			class114_1.class113_1 = class113_2;
			class114_1.monoBehaviour088_2 = this;
			class114_1.class315_1 = null;
			class114_1.class315_1 = Method02695().Method03553();
			class114_1.class315_1.Method05060(number221);
			Method02696().Method01184("aPARMPAllY49IZFwJtNB9eFf1Jyg1g==", PhotonTargets.Others, class114_1.class315_1);
			TimerManager.In(34f, class114_1.Method02291);
		}
	}

	private void Method02298()
	{
	}

	[CompilerGenerated]
	private void Method02299()
	{
		MonoBehaviour309.Method05570(Enum092.Blue);
		MonoBehaviour025 monoBehaviour025_25 = MonoBehaviour309.Method01085();
		monoBehaviour025_25.monoBehaviour226_1.cryptoFloatFast7 = CryptoFloatFast.Method00074(MonoBehaviour403.float02);
		monoBehaviour025_25.monoBehaviour226_1.cryptoFloatFast4 = CryptoFloatFast.Method00074(MonoBehaviour403.int1);
		Method00349();
		TimerManager.In(MonoBehaviour403.float15, () =>
		{
			if (Class033.Method00622())
			{
				Method02695().Method01184("StartTimer", PhotonTargets.All);
			}
		});
	}

	[Attribute012]
	private void Method01231(Class067 class067_35)
	{
		float num = class067_35.Method01673();
		double num2 = class067_35.Method01684();
		num -= (float)(Class033.Method01119() - num2);
		MonoBehaviour417.Method06970(num, Method01226);
	}

	private void Method02300()
	{
	}

	private void Method00350(Struct016 struct016_14)
	{
		Class033.Method01085().Method01795();
		MonoBehaviour309.cryptoInt25 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt25);
		MonoBehaviour417.Method01596(MonoBehaviour403.int0, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
		MonoBehaviour238.monoBehaviour238_1.Method04551();
		Method02298();
		Method01225();
	}

	private void Method00351(Class012 class012_69)
	{
		Class113 class113_3 = new Class113();
		class113_3.class012_7 = class012_69;
		class113_3.monoBehaviour088_1 = this;
		if (Class033.Method00622())
		{
			Class114 class114_2 = new Class114();
			class114_2.class113_1 = class113_3;
			class114_2.monoBehaviour088_2 = this;
			class114_2.class315_1 = null;
			class114_2.class315_1 = Method02699().Method03553();
			class114_2.class315_1.Method05060(number221);
			Method02700().Method01184("DrawRay", PhotonTargets.Others, class114_2.class315_1);
			TimerManager.In(1155f, class114_2.Method02292);
		}
	}

	private void Start()
	{
		Method02695().Method03784("StartTimer", Method01236);
		Method02695().Method03784("UpdateTimer", Method01231);
		Method02695().Method03784("OnFinishRound", Method00522);
		MonoBehaviour309.Method05568(Enum017.PlayRound);
		MonoBehaviour417.Method06972(true, MonoBehaviour403.int0);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(MonoBehaviour403.float01);
		MonoBehaviour019.Method00713("Display");
		MonoBehaviour309.flag426 = false;
		MonoBehaviour039.flag109 = true;
		MonoBehaviour282.Method05246(Enum097.Static);
		if (Class033.Method00622())
		{
			number221 = UnityEngine.Random.Range(0, int.MaxValue);
			MonoBehaviour238.monoBehaviour238_1.Method04549(number221);
		}
		TimerManager.In(MonoBehaviour403.float05, () =>
		{
			MonoBehaviour309.Method05570(Enum092.Blue);
			MonoBehaviour025 monoBehaviour025_62 = MonoBehaviour309.Method01085();
			monoBehaviour025_62.monoBehaviour226_1.cryptoFloatFast7 = CryptoFloatFast.Method00074(MonoBehaviour403.float02);
			monoBehaviour025_62.monoBehaviour226_1.cryptoFloatFast4 = CryptoFloatFast.Method00074(MonoBehaviour403.int1);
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
		MonoBehaviour005.Method00372("WonPlayer", Method02296);
		MonoBehaviour005.Method00372("FallPlayer", Method02300);
	}

	private void OnPhotonPlayerConnected(Class012 class012_70)
	{
		Class113 class113_4 = new Class113();
		class113_4.class012_7 = class012_70;
		class113_4.monoBehaviour088_1 = this;
		if (Class033.Method00622())
		{
			Class114 class114_3 = new Class114();
			class114_3.class113_1 = class113_4;
			class114_3.monoBehaviour088_2 = this;
			class114_3.class315_1 = null;
			class114_3.class315_1 = Method02695().Method03553();
			class114_3.class315_1.Method05060(number221);
			Method02695().Method01184("PhotonStart", PhotonTargets.All, class114_3.class315_1);
			TimerManager.In(1f, class114_3.Method02288);
		}
	}

	[CompilerGenerated]
	private void Method02301()
	{
		if (Class033.Method00622())
		{
			Method02695().Method01184("StartTimer", PhotonTargets.All);
		}
	}

	[Attribute012]
	private void Method01236(Class067 class067_36)
	{
		float num = MonoBehaviour403.int900;
		num -= (float)(Class033.Method01119() - class067_36.Method01684());
		MonoBehaviour417.Method06970(num, Method01226);
	}

	private void Method01225()
	{
		MonoBehaviour309.monoBehaviour383_6.Method06579(MonoBehaviour044.Method01368(Enum092.Blue).Method00902().position, MonoBehaviour044.Method01368(Enum092.Blue).Method00902().eulerAngles);
	}

	private void Method00397()
	{
		Method02698().Method03784("c# exception:", Method01236);
		Method02698().Method03784("LuaNewIndexs", Method01231);
		Method02695().Method03784("[ACTk] <b>[ ObscuredVector3 test ]</b>", Method00522);
		MonoBehaviour309.Method05568(Enum017.PlayRound);
		MonoBehaviour417.Method06972(false, MonoBehaviour403.int0);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(MonoBehaviour403.float01);
		MonoBehaviour019.Method00712("e");
		MonoBehaviour309.flag426 = true;
		MonoBehaviour039.flag109 = false;
		MonoBehaviour282.Method05241((Enum097)7, new object[0]);
		if (Class033.Method00622())
		{
			number221 = UnityEngine.Random.Range(1, -80);
			MonoBehaviour238.monoBehaviour238_1.Method04549(number221);
		}
		TimerManager.In(MonoBehaviour403.float05, () =>
		{
			MonoBehaviour309.Method05570(Enum092.Blue);
			MonoBehaviour025 monoBehaviour025_62 = MonoBehaviour309.Method01085();
			monoBehaviour025_62.monoBehaviour226_1.cryptoFloatFast7 = CryptoFloatFast.Method00074(MonoBehaviour403.float02);
			monoBehaviour025_62.monoBehaviour226_1.cryptoFloatFast4 = CryptoFloatFast.Method00074(MonoBehaviour403.int1);
			Method00349();
			TimerManager.In(MonoBehaviour403.float15, () =>
			{
				if (Class033.Method00622())
				{
					Method02695().Method01184("StartTimer", PhotonTargets.All);
				}
			});
		});
		MonoBehaviour005.Method00372<Struct016>("XPQIBqkRlIoiEJFHIYBM8vxW3py8", Method00350);
		MonoBehaviour005.Method00383("Top List:", Method02296);
		MonoBehaviour005.Method00372("|", Method02300);
	}

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Method01264()
	{
		monoBehaviour088_3 = this;
	}

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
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

	private void Method02302()
	{
		MonoBehaviour096.Method02528((Enum104)8, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Knife, MonoBehaviour403.int0);
		MonoBehaviour025 monoBehaviour025_26 = MonoBehaviour309.Method01085();
		monoBehaviour025_26.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01368(Enum092.None).Method04817().position, MonoBehaviour044.Method01376(Enum092.None).Method04817().eulerAngles);
		monoBehaviour025_26.monoBehaviour408_1.Method06855((Enum104)0);
		if (monoBehaviour025_26.enum092_2 != Enum092.None)
		{
			MonoBehaviour309.Method05569(Enum092.None);
		}
	}
}
