using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour137 : MonoBehaviour109
{
	private sealed class Class143
	{
		internal Class012 class012_10;

		internal MonoBehaviour137 monoBehaviour137_1;

		internal void Method03003()
		{
			Class315 class315_46 = monoBehaviour137_1.Method02696().Method03553();
			class315_46.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
			monoBehaviour137_1.Method02699().Method01184("c# exception:", class012_10, class315_46);
		}

		internal void Method03004()
		{
			Class315 class315_47 = monoBehaviour137_1.Method02696().Method03553();
			class315_47.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
			monoBehaviour137_1.Method02696().Method01184("Player", class012_10, class315_47);
		}

		internal void Method03005()
		{
			Class315 class315_48 = monoBehaviour137_1.Method02700().Method03553();
			class315_48.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
			monoBehaviour137_1.Method02695().Method01184("'", class012_10, class315_48);
		}

		internal void Method03006()
		{
			Class315 class315_49 = monoBehaviour137_1.Method02700().Method03553();
			class315_49.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
			monoBehaviour137_1.Method02698().Method01184("action", class012_10, class315_49);
		}

		internal void Method03007()
		{
			Class315 class315_50 = monoBehaviour137_1.Method02695().Method03553();
			class315_50.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
			monoBehaviour137_1.Method02695().Method01184("UpdateTimer", class012_10, class315_50);
		}

		internal void Method03008()
		{
			Class315 class315_51 = monoBehaviour137_1.Method02695().Method03553();
			class315_51.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
			monoBehaviour137_1.Method02700().Method01184("Json: ", class012_10, class315_51);
		}

		internal void Method03009()
		{
			Class315 class315_52 = monoBehaviour137_1.Method02698().Method03553();
			class315_52.Method05060(MonoBehaviour417.class371_1.number906 - Time.time);
			monoBehaviour137_1.Method02695().Method01184("Qv8IeqAQhY06K5x9LZdE4OVJmIyqxddakRO44rWlnSWA2I6vsXQjJyKKbWVGLwN8KhduFg==", class012_10, class315_52);
		}
	}

	private sealed class Class144
	{
		internal double doubleValue3;

		internal float number297;

		internal MonoBehaviour137 monoBehaviour137_2;

		internal void Method03010()
		{
			number297 -= (float)(Class033.Method01119() - doubleValue3);
			MonoBehaviour417.Method06970(number297, monoBehaviour137_2.Method01226);
		}

		internal void Method03011()
		{
			number297 -= (float)(Class033.Method01119() - doubleValue3);
			MonoBehaviour417.Method07085(number297, monoBehaviour137_2.Method01226);
		}

		internal void Method03012()
		{
			number297 -= (float)(Class033.Method01119() - doubleValue3);
			MonoBehaviour417.Method06970(number297, monoBehaviour137_2.Method01226);
		}

		internal void Method03013()
		{
			number297 -= (float)(Class033.Method01119() - doubleValue3);
			MonoBehaviour417.Method07087(number297, monoBehaviour137_2.Method01226);
		}

		internal void Method03014()
		{
			number297 -= (float)(Class033.Method01119() - doubleValue3);
			MonoBehaviour417.Method07087(number297, monoBehaviour137_2.Method01226);
		}

		internal void Method03015()
		{
			number297 -= (float)(Class033.Method01119() - doubleValue3);
			MonoBehaviour417.Method07087(number297, monoBehaviour137_2.Method01226);
		}

		internal void Method03016()
		{
			number297 -= (float)(Class033.Method01119() - doubleValue3);
			MonoBehaviour417.Method07087(number297, monoBehaviour137_2.Method01226);
		}

		internal void Method03017()
		{
			number297 -= (float)(Class033.Method01119() - doubleValue3);
			MonoBehaviour417.Method06970(number297, monoBehaviour137_2.Method01226);
		}
	}

	public static bool flag201;

	[Attribute012]
	private void Method00347(Class067 class067_52)
	{
		MonoBehaviour309.Method05566(GameMode.Escort);
	}

	private void Start()
	{
		Method02695().Method03784("UpdateTimer", Method01231);
		Method02695().Method03784("OnKilledPlayer", Method00354);
		Method02695().Method03784("PhotonNextLevel", Method00347);
		MonoBehaviour309.Method05568(Enum017.PlayRound);
		MonoBehaviour417.Method06972(true, 0);
		MonoBehaviour282.Method05246(Enum097.Static);
		MonoBehaviour059.Method01758();
		MonoBehaviour059.Method00752(Method00357);
		MonoBehaviour309.Method05564();
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", Method00350);
		MonoBehaviour005.Method00372<Enum092>("AutoBalance", Method00344);
		MonoBehaviour056.callback58 = Method02007;
		if (Class033.Method00622())
		{
			Method01236();
		}
	}

	private void Method00718()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Method00727()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private Class012[] Method01712()
	{
		Class012[] array = Class033.Method01089();
		List<Class012> list = new List<Class012>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Method05803() != Enum092.None)
			{
				list.Add(array[i]);
			}
		}
		return list.ToArray();
	}

	private void OnPhotonPlayerConnected(Class012 class012_88)
	{
		Class143 class143_1 = new Class143();
		class143_1.class012_10 = class012_88;
		class143_1.monoBehaviour137_1 = this;
		if (Class033.Method00622() && MonoBehaviour417.class371_1.flag612)
		{
			TimerManager.In(MonoBehaviour403.float05, class143_1.Method03007);
		}
	}

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Method00942()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != (GameMode)(-65))
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	private void Method01226()
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05568(Enum017.EndRound);
			MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int5, "Blue Win");
			Method02695().Method01184("PhotonNextLevel", PhotonTargets.All);
		}
	}

	private void Method00724()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	[CompilerGenerated]
	private void Method03018()
	{
		Method00349();
	}

	private void Method00344(Enum092 enum092_29)
	{
		MonoBehaviour309.Method05570(enum092_29);
		Method00349();
	}

	private void Method00349()
	{
		MonoBehaviour025 monoBehaviour025_32 = MonoBehaviour309.Method01085();
		monoBehaviour025_32.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01368().Method04809(), MonoBehaviour044.Method01368().Method04815());
		monoBehaviour025_32.monoBehaviour408_1.Method06855(Enum104.Rifle);
		switch (MonoBehaviour309.Method05575())
		{
		case Enum092.Red:
			MonoBehaviour143.Method00314(MonoBehaviour056.Method01708(), monoBehaviour025_32.camera4, Class214.Method00607("Attack"), new Color(0.827f, 0.184f, 0.184f, 0.8f));
			break;
		case Enum092.Blue:
			MonoBehaviour143.Method00314(MonoBehaviour056.Method01708(), monoBehaviour025_32.camera4, Class214.Method00607("Protect"), new Color(0f, 0.471f, 0.843f, 0.8f));
			break;
		}
	}

	private void Method00350(Struct016 struct016_27)
	{
		Class033.Method01085().Method01795();
		Class075.Method01795();
		MonoBehaviour214.Method00549(struct016_27);
		MonoBehaviour256.Method00212(struct016_27);
		MonoBehaviour143.Method00983();
		Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_27.vector3_59);
		MonoBehaviour282.Method05246(Enum097.Dead, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles, vector * MonoBehaviour403.int100);
		MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_27.flag197);
		if (struct016_27.Method02985())
		{
			Class315 class315_53 = Method02695().Method03553();
			class315_53.Method05060(struct016_27.Method00016());
			Method02695().Method01184("OnKilledPlayer", Class012.Method00589(struct016_27.number293), class315_53);
			MonoBehaviour309.cryptoInt25 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt25);
			MonoBehaviour417.Method01596(MonoBehaviour403.int0, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
		}
		TimerManager.In(MonoBehaviour403.int3, () =>
		{
			Method00349();
		});
	}

	[Attribute012]
	private void Method00354(Class067 class067_53)
	{
		Struct016 struct016_96 = Struct016.Method00028(class067_53.Method01688());
		MonoBehaviour309.cryptoInt24 = CryptoInt.Method00097(MonoBehaviour309.cryptoInt24);
		MonoBehaviour417.Method01596(MonoBehaviour403.int0, CryptoInt.Method00074(MonoBehaviour309.cryptoInt24), CryptoInt.Method00074(MonoBehaviour309.cryptoInt25));
		MonoBehaviour005.Method00376("KillPlayer", struct016_96);
		Class033.Method01085().Method01792();
		Class075.Method01792();
		MonoBehaviour214.Method04291(class067_53.class012_3.Method00620());
		if (struct016_96.flag197)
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

	[Attribute012]
	private void Method01231(Class067 class067_54)
	{
		Class144 class144_1 = new Class144();
		class144_1.monoBehaviour137_2 = this;
		class144_1.number297 = class067_54.Method01673();
		class144_1.doubleValue3 = class067_54.Method01684();
		TimerManager.In(MonoBehaviour403.float15, class144_1.Method03017);
	}

	private void Method00357(Enum092 enum092_30)
	{
		MonoBehaviour019.Method00713("Display");
		if (enum092_30 == Enum092.None)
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

	private void Method01236()
	{
		MonoBehaviour417.Method06970(900f, Method01226);
		TimerManager.In(1f, () =>
		{
			Class315 class315_159 = Method02695().Method03553();
			class315_159.Method05060(900f);
			Method02695().Method01184("UpdateTimer", PhotonTargets.Others, class315_159);
		});
	}

	private void Method00394()
	{
		Method02698().Method03784("HqZKZOJa", Method01231);
		Method02696().Method03784("LuaIndexs", Method00354);
		Method02695().Method03784("OnSettings", Method00347);
		MonoBehaviour309.Method05568((Enum017)8);
		MonoBehaviour417.Method06972(false, 1);
		MonoBehaviour282.Method05246((Enum097)7, new object[1]);
		MonoBehaviour059.Method01755();
		MonoBehaviour059.Method00752(Method00357);
		MonoBehaviour309.Method05571();
		MonoBehaviour005.Method00372<Struct016>("Tv8YJ78LhMEgNtZTPZpJ9A==", Method00350);
		MonoBehaviour005.Method00372<Enum092>("makeText", Method00344);
		MonoBehaviour056.callback58 = Method02007;
		if (Class033.Method00622())
		{
			Method01236();
		}
	}

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Method00530()
	{
		if (Method01712().Length <= MonoBehaviour403.int1)
		{
			MonoBehaviour256.Method00212(Class214.Method00607("Waiting for other players"), true);
			flag201 = false;
		}
		else
		{
			flag201 = true;
		}
		TimerManager.In(MonoBehaviour403.int4, Method00530);
	}

	private void Awake()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != GameMode.Escort)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	public void Method02007()
	{
		if (Class033.Method00622() && MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			MonoBehaviour309.Method05568(Enum017.EndRound);
			MonoBehaviour365.Method00212("[@]", false, MonoBehaviour403.int5, "Red Win");
			Method02695().Method01184("PhotonNextLevel", PhotonTargets.All);
		}
	}

	[CompilerGenerated]
	private void Method03019()
	{
		Class315 class315_54 = Method02695().Method03553();
		class315_54.Method05060(900f);
		Method02695().Method01184("UpdateTimer", PhotonTargets.Others, class315_54);
	}
}
