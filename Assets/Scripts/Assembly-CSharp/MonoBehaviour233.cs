using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour233 : MonoBehaviour109
{
	private sealed class Class224
	{
		internal Class012 class012_17;

		internal MonoBehaviour233 monoBehaviour233_1;

		internal void Method04494()
		{
			Class315 class315_86 = Class183.Method03553();
			class315_86.Method05060(flag347);
			if (flag347)
			{
				float number3468 = MonoBehaviour410.class368_1.number891 - Time.time;
				class315_86.Method05060(monoBehaviour233_1.vector3_107);
				class315_86.Method05060(number3468);
				Class183.Method01184("D2", class012_17, class315_86);
			}
			else
			{
				Class183.Method01184("WaitPlayer", class012_17, class315_86);
			}
		}

		internal void Method04495()
		{
			Class315 class315_87 = Class183.Method03553();
			class315_87.Method05996(flag347);
			if (flag347)
			{
				float number3469 = MonoBehaviour410.class368_1.number891 - Time.time;
				class315_87.Method05060(monoBehaviour233_1.vector3_107);
				class315_87.Method05060(number3469);
				Class183.Method01184("string", class012_17, class315_87);
			}
			else
			{
				Class183.Method01184("M", class012_17, class315_87);
			}
		}

		internal void Method04496()
		{
			Class315 class315_88 = Class183.Method03553();
			class315_88.Method05060(flag347);
			if (flag347)
			{
				float number3470 = MonoBehaviour410.class368_1.number891 - Time.time;
				class315_88.Method05060(monoBehaviour233_1.vector3_107);
				class315_88.Method05060(number3470);
				Class183.Method01184("FireKnife2", class012_17, class315_88);
			}
			else
			{
				Class183.Method01184("Call to Appodeal.setSmartBanners on not supported platform", class012_17, class315_88);
			}
		}

		internal void Method04497()
		{
			Class315 class315_89 = Class183.Method03553();
			class315_89.Method05060(flag347);
			if (flag347)
			{
				float number3471 = MonoBehaviour410.class368_1.number891 - Time.time;
				class315_89.Method05060(monoBehaviour233_1.vector3_107);
				class315_89.Method05060(number3471);
				Class183.Method01184("t", class012_17, class315_89);
			}
			else
			{
				Class183.Method01184("OnFinishRound", class012_17, class315_89);
			}
		}

		internal void Method04498()
		{
			Class315 class315_90 = Class183.Method03553();
			class315_90.Method05060(flag347);
			if (flag347)
			{
				float number3472 = MonoBehaviour410.class368_1.number891 - Time.time;
				class315_90.Method05060(monoBehaviour233_1.vector3_107);
				class315_90.Method05060(number3472);
				Class183.Method01184("aPARMPAllY49IZFwJtNB9eFf1Jyg1g==", class012_17, class315_90);
			}
			else
			{
				Class183.Method01184("auMOOqJCoZ8/", class012_17, class315_90);
			}
		}

		internal void Method04499()
		{
			Class315 class315_91 = Class183.Method03553();
			class315_91.Method05996(flag347);
			if (flag347)
			{
				float number3473 = MonoBehaviour410.class368_1.number891 - Time.time;
				class315_91.Method05060(monoBehaviour233_1.vector3_107);
				class315_91.Method05060(number3473);
				Class183.Method01184("1", class012_17, class315_91);
			}
			else
			{
				Class183.Method01184("GoalPlayer", class012_17, class315_91);
			}
		}

		internal void Method04500()
		{
			Class315 class315_92 = Class183.Method03553();
			class315_92.Method05060(flag347);
			if (flag347)
			{
				float number3474 = MonoBehaviour410.class368_1.number891 - Time.time;
				class315_92.Method05060(monoBehaviour233_1.vector3_107);
				class315_92.Method05060(number3474);
				Class183.Method01184("__a", class012_17, class315_92);
			}
			else
			{
				Class183.Method01184("Settings.json", class012_17, class315_92);
			}
		}

		internal void Method04501()
		{
			Class315 class315_93 = Class183.Method03553();
			class315_93.Method05060(flag347);
			if (flag347)
			{
				float number3475 = MonoBehaviour410.class368_1.number891 - Time.time;
				class315_93.Method05060(monoBehaviour233_1.vector3_107);
				class315_93.Method05060(number3475);
				Class183.Method01184("PhotonOnPhotonPlayerConnected", class012_17, class315_93);
			}
			else
			{
				Class183.Method01184("PhotonOnPhotonPlayerConnected", class012_17, class315_93);
			}
		}
	}

	public GameObject gameObject99;

	public Transform transform84;

	public Transform transform85;

	private int number457 = -1;

	private int number458 = -1;

	private int number459 = -1;

	public static bool flag347;

	public static bool flag348;

	private bool flag349;

	public MonoBehaviour209 monoBehaviour209_1;

	public ParticleSystem particleSystem1;

	public MonoBehaviour383 monoBehaviour383_4;

	public Transform transform86;

	public GameObject gameObject100;

	public GameObject gameObject101;

	private Vector3 vector3_107;

	private bool flag350;

	private MonoBehaviour183 monoBehaviour183_51;

	private float number460 = -1f;

	private float number461 = -1f;

	private static MonoBehaviour233 monoBehaviour233_2;

	[CompilerGenerated]
	private static TimerManager.Callback callback149;

	public MonoBehaviour183 MonoBehaviour183Prop12
	{
		get
		{
			return Method04507();
		}
	}

	public static void Method03691()
	{
		if (Class033.Method01085().Method00620() == monoBehaviour233_2.number457)
		{
			RaycastHit hitInfo;
			if (Physics.Raycast(MonoBehaviour025.monoBehaviour025_3.transform11.position, Vector3.down, out hitInfo, MonoBehaviour403.int50))
			{
				Class315 class315_94 = Class183.Method03553();
				class315_94.Method05060(hitInfo.point);
				class315_94.Method05060(hitInfo.normal);
				class315_94.Method05060(true);
				Class183.Method01184("PhotonSetPosition", PhotonTargets.All, class315_94);
			}
			else
			{
				monoBehaviour233_2.Method04512();
			}
		}
		monoBehaviour233_2.Method04507().Method00901().SetActive(false);
		if (Class033.Method01085().Method00620() == monoBehaviour233_2.number458)
		{
			Class183.Method01184("PhotonDeactiveBombExit", PhotonTargets.All);
		}
		monoBehaviour233_2.flag349 = false;
		MonoBehaviour217.Method04310().Method00901().SetActive(false);
		MonoBehaviour217.Method04323().Method00901().SetActive(false);
		MonoBehaviour217.Method04314().Method00901().SetActive(false);
		MonoBehaviour350.Method06068();
		MonoBehaviour025.monoBehaviour025_3.Method00415(true);
		MonoBehaviour025.monoBehaviour025_3.Method00825(true);
	}

	[CompilerGenerated]
	private static void Method04502()
	{
		if (MonoBehaviour309.Method05578() == Enum017.WaitPlayer || !Class033.Method00622())
		{
			return;
		}
		List<Class012> list = new List<Class012>();
		for (int i = 0; i < Class033.Method01089().Length; i++)
		{
			if (Class033.Method01089()[i].Method05803() == Enum092.Red)
			{
				list.Add(Class033.Method01089()[i]);
			}
		}
		if (list.Count > MonoBehaviour403.int0)
		{
			Class012 class012_198;
			do
			{
				class012_198 = list[UnityEngine.Random.Range(MonoBehaviour403.int0, list.Count)];
			}
			while (class012_198.Method03917());
			Class315 class315_95 = Class183.Method03553();
			class315_95.Method05060(class012_198.Method00620());
			Class183.Method01184("SetStartRoundBomb", PhotonTargets.All, class315_95);
		}
	}

	[Attribute012]
	private void Method04503(Class067 class067_94)
	{
		number458 = class067_94.Method01687();
		if (number458 == Class033.Method01085().Method00620())
		{
			MonoBehaviour217.Method04310().Method00901().SetActive(true);
		}
	}

	public void OnTriggerEnterZone(int zone)
	{
		number459 = zone;
		if (Class033.Method01085().Method05803() == Enum092.Red && number457 == Class033.Method01085().Method00620() && MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			MonoBehaviour217.Method04310().Method00901().SetActive(true);
		}
	}

	[Attribute012]
	private void Method04504(Class067 class067_95)
	{
		number457 = class067_95.Method01687();
		if (number457 == Class033.Method01085().Method00620())
		{
			MonoBehaviour331.Method00549(Class214.Method00607("You have a bomb"));
			Method04507().Method00901().SetActive(true);
			Method04507().Method03622("BombIcon");
			if (transform86 == null)
			{
				transform86 = ((GameObject)UnityEngine.Object.Instantiate(gameObject100)).transform;
			}
			transform86.parent = null;
			transform86.position = Vector3.up * 1000f;
			return;
		}
		if (Class033.Method01085().Method05803() == Enum092.Blue && MonoBehaviour336.Method05933())
		{
			Method04507().Method00901().SetActive(true);
			Method04507().Method03622("Pilers");
		}
		else
		{
			Method04507().Method00901().SetActive(false);
		}
		if (transform86 == null)
		{
			transform86 = ((GameObject)UnityEngine.Object.Instantiate(gameObject100)).transform;
		}
		transform86.parent = null;
		transform86.position = Vector3.up * 1000f;
		if (Class033.Method01085().Method05803() == Enum092.Red)
		{
			MonoBehaviour331.Method00549(Class012.Method00589(number457).Method00596() + " " + Class214.Method00607("picked up a bomb"));
		}
		monoBehaviour383_4 = MonoBehaviour383.Method06585(number457);
		if (monoBehaviour383_4 != null)
		{
			transform86.SetParent(monoBehaviour383_4.monoBehaviour008_5.arrayOfTransform2[2]);
			transform86.localPosition = new Vector3(0.1f, 0f, 0.1f);
			transform86.localEulerAngles = new Vector3(-90f, 0f, 0f);
		}
	}

	public static int Method04505()
	{
		return monoBehaviour233_2.number457;
	}

	private void OnEnable()
	{
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
		MonoBehaviour232.delegate047_3 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_3, new MonoBehaviour232.Delegate047(Method00840));
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	[SpecialName]
	public MonoBehaviour183 Method04506()
	{
		if (monoBehaviour183_51 == null)
		{
			monoBehaviour183_51 = MonoBehaviour193.Method00607<MonoBehaviour183>("PhotonPickupBomb");
		}
		return monoBehaviour183_51;
	}

	private void Awake()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != GameMode.Bomb && Class033.Method01084().Method05811() != GameMode.Bomb2)
		{
			Resources.UnloadAsset(monoBehaviour209_1.audioClip5);
			Resources.UnloadAsset(particleSystem1.GetComponent<AudioSource>().clip);
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			monoBehaviour233_2 = this;
			transform84.gameObject.SetActive(true);
			transform85.gameObject.SetActive(true);
			MonoBehaviour309.flag429 = false;
		}
	}

	public MonoBehaviour183 Method04507()
	{
		if (monoBehaviour183_51 == null)
		{
			monoBehaviour183_51 = MonoBehaviour193.Method00607<MonoBehaviour183>("BombIcon");
		}
		return monoBehaviour183_51;
	}

	[Attribute012]
	private void Method04508(Class067 class067_96)
	{
		flag347 = class067_96.Method01677();
		if (flag347)
		{
			vector3_107 = class067_96.Method01682();
			float number3476 = class067_96.Method01673() - (float)(Class033.Method01119() - class067_96.Method01684());
			MonoBehaviour410.Method06970(number3476, Method02199);
			monoBehaviour209_1.Method01657(number3476);
			Method00427(vector3_107);
		}
	}

	private void Method00840(string text1098)
	{
		if (text1098 == "Bomb")
		{
			MonoBehaviour350.Method06068();
			MonoBehaviour025.monoBehaviour025_3.Method00415(true);
			MonoBehaviour025.monoBehaviour025_3.Method00825(true);
			flag349 = false;
		}
		if (text1098 == "Reload")
		{
			number461 = -1f;
		}
	}

	private void Update()
	{
		if (number461 >= 0f)
		{
			if (number461 >= 0.5f)
			{
				Method04517();
				number461 = -1f;
			}
			number461 += Time.deltaTime;
		}
	}

	private void OnPhotonPlayerConnected(Class012 class012_122)
	{
		Class224 class224_1 = new Class224();
		class224_1.class012_17 = class012_122;
		class224_1.monoBehaviour233_1 = this;
		if (Class033.Method00622())
		{
			TimerManager.In(MonoBehaviour403.float05, class224_1.Method04501);
		}
	}

	private void Method00709()
	{
		if (Class033.Method01096())
		{
			UnityEngine.Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != (GameMode)(-91) && Class033.Method01084().Method05811() != (GameMode)(-24))
		{
			Resources.UnloadAsset(monoBehaviour209_1.audioClip5);
			Resources.UnloadAsset(particleSystem1.GetComponent<AudioSource>().clip);
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			monoBehaviour233_2 = this;
			transform84.gameObject.SetActive(false);
			transform85.gameObject.SetActive(false);
			MonoBehaviour309.flag429 = false;
		}
	}

	[SpecialName]
	public MonoBehaviour183 Method04509()
	{
		if (monoBehaviour183_51 == null)
		{
			monoBehaviour183_51 = MonoBehaviour193.Method00607<MonoBehaviour183>("x");
		}
		return monoBehaviour183_51;
	}

	private void Method04510()
	{
		MonoBehaviour217.Method04310().Method00901().SetActive(false);
		MonoBehaviour350.Method06072();
		MonoBehaviour025.monoBehaviour025_3.Method00415(true);
		MonoBehaviour025.monoBehaviour025_3.Method00825(true);
		Class183.Method01184("c# exception:", PhotonTargets.Others);
	}

	[Attribute012]
	private void Method04511(Class067 class067_97)
	{
		Class012 class012_199 = class067_97.class012_3;
		Class315 class315_96 = Class183.Method03553();
		class315_96.Method05060(class067_97.class012_3.Method00620());
		if (flag347)
		{
			if (class012_199.Method05803() == Enum092.Blue && number458 == -MonoBehaviour403.int1)
			{
				Class183.Method01184("PhotonDeactiveBomb", PhotonTargets.All, class315_96);
			}
		}
		else if (class012_199.Method05803() == Enum092.Red && number457 == -MonoBehaviour403.int1)
		{
			Class183.Method01184("PhotonPickupBomb", PhotonTargets.All, class315_96);
		}
	}

	public static void Method00427(Vector3 vector3_315)
	{
		monoBehaviour233_2.gameObject99.transform.position = vector3_315;
		monoBehaviour233_2.gameObject99.transform.rotation = Quaternion.Euler(-MonoBehaviour403.int90, UnityEngine.Random.Range(MonoBehaviour403.int0, MonoBehaviour403.int360), MonoBehaviour403.int0);
		monoBehaviour233_2.gameObject99.SetActive(true);
	}

	private void Method04512()
	{
		List<Class012> list = new List<Class012>();
		for (int i = 0; i < Class033.Method01089().Length; i++)
		{
			if (Class033.Method01089()[i].Method05803() == Enum092.Red && !Class033.Method01089()[i].Method03917())
			{
				list.Add(Class033.Method01089()[i]);
			}
		}
		if (list.Count > MonoBehaviour403.int0)
		{
			Class012 class012_200 = list[UnityEngine.Random.Range(MonoBehaviour403.int0, list.Count)];
			Class315 class315_97 = Class183.Method03553();
			class315_97.Method05060(class012_200.Method00620());
			Class183.Method01184("SetStartRoundBomb", PhotonTargets.All, class315_97);
		}
	}

	[Attribute012]
	private void Method04513(Class067 class067_98)
	{
		monoBehaviour209_1.Method01279();
		gameObject99.SetActive(false);
		gameObject99.SetActive(false);
		flag349 = false;
		flag347 = false;
		number457 = -MonoBehaviour403.int1;
		number458 = -MonoBehaviour403.int1;
		MonoBehaviour410.class368_1.flag590 = false;
		if (Class033.Method01084().Method05811() == GameMode.Bomb)
		{
			MonoBehaviour081.monoBehaviour081_3.Method02196();
		}
		else
		{
			MonoBehaviour314.monoBehaviour314_3.Method02196();
		}
	}

	public void OnTriggerEnterBomb()
	{
		if (MonoBehaviour309.Method05578() == Enum017.PlayRound && !(number460 > Time.time))
		{
			Class183.Method01184("PhotonMasterPickupBomb", PhotonTargets.MasterClient);
		}
	}

	private void Method00462(string text1099)
	{
		if (text1099 == "Store" && flag350)
		{
			MonoBehaviour217.Method04314().Method00901().SetActive(true);
		}
		if (text1099 == "Bomb")
		{
			if (Class033.Method01085().Method05803() == Enum092.Red && number459 != -MonoBehaviour403.int1 && number457 == Class033.Method01085().Method00620() && !flag347)
			{
				if (MonoBehaviour025.monoBehaviour025_3.monoBehaviour408_1.flag574)
				{
					return;
				}
				MonoBehaviour350.Method06058(MonoBehaviour403.int5, true, Method04514);
				MonoBehaviour025.monoBehaviour025_3.Method00415(false);
				MonoBehaviour025.monoBehaviour025_3.Method00825(false);
				flag349 = true;
			}
			else if (Class033.Method01085().Method05803() == Enum092.Blue && number459 != -MonoBehaviour403.int1 && number458 == Class033.Method01085().Method00620() && flag347)
			{
				if (Class033.Method01084().Method05811() == GameMode.Bomb)
				{
					MonoBehaviour350.Method06058(MonoBehaviour403.int5, true, Method02196);
				}
				else
				{
					MonoBehaviour350.Method06058((!MonoBehaviour336.Method05933()) ? MonoBehaviour403.int8 : MonoBehaviour403.int4, true, Method02196);
				}
				MonoBehaviour025.monoBehaviour025_3.Method00415(false);
				MonoBehaviour025.monoBehaviour025_3.Method00825(false);
				flag349 = true;
			}
		}
		else if (flag349)
		{
			MonoBehaviour350.Method06068();
			if (MonoBehaviour025.monoBehaviour025_3 != null)
			{
				MonoBehaviour025.monoBehaviour025_3.Method00415(true);
				MonoBehaviour025.monoBehaviour025_3.Method00825(true);
			}
			flag349 = false;
		}
		if (text1099 == "Reload")
		{
			number461 = 0f;
		}
	}

	private void Method04514()
	{
		MonoBehaviour217.Method04310().Method00901().SetActive(false);
		MonoBehaviour350.Method06068();
		MonoBehaviour025.monoBehaviour025_3.Method00415(true);
		MonoBehaviour025.monoBehaviour025_3.Method00825(true);
		if (MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			Class315 class315_98 = Class183.Method03553();
			class315_98.Method05060(MonoBehaviour025.monoBehaviour025_3.transform11.position - new Vector3(MonoBehaviour403.int0, MonoBehaviour403.float008, MonoBehaviour403.int0));
			Class183.Method01184("PhotonSetBomb", PhotonTargets.All, class315_98);
		}
	}

	public static void Method00427(Vector3 vector3_317, Vector3 vector3_316)
	{
		monoBehaviour233_2.gameObject99.transform.position = vector3_317 + vector3_316 * MonoBehaviour403.float001;
		monoBehaviour233_2.gameObject99.transform.rotation = Quaternion.LookRotation(vector3_316);
		monoBehaviour233_2.gameObject99.SetActive(true);
	}

	[Attribute012]
	private void Method04515(Class067 class067_99)
	{
		number458 = -MonoBehaviour403.int1;
	}

	public void OnTriggerExitZone()
	{
		number459 = -MonoBehaviour403.int1;
		MonoBehaviour217.Method04310().Method00901().SetActive(false);
		MonoBehaviour350.Method06068();
		MonoBehaviour025.monoBehaviour025_3.Method00415(true);
		MonoBehaviour025.monoBehaviour025_3.Method00825(true);
		flag349 = false;
	}

	[Attribute012]
	private void Method04516(Class067 class067_100)
	{
		Vector3 vector3_575 = class067_100.Method01682();
		Vector3 vector3_576 = class067_100.Method01682();
		if (class067_100.Method01677() && number457 != -MonoBehaviour403.int1 && Class033.Method01085().Method05803() == Enum092.Red)
		{
			MonoBehaviour331.Method00549(Class012.Method00589(number457).Method00596() + " " + Class214.Method00607("lost the bomb"));
		}
		number457 = -MonoBehaviour403.int1;
		Method00427(vector3_575, vector3_576);
		if (transform86 == null)
		{
			transform86 = ((GameObject)UnityEngine.Object.Instantiate(gameObject100)).transform;
		}
		transform86.parent = null;
		transform86.position = Vector3.up * 1000f;
	}

	private void Start()
	{
		Class183.Method03784("SetStartRoundBomb", Method04504);
		Class183.Method03784("PhotonMasterPickupBomb", Method04511);
		Class183.Method03784("PhotonPickupBomb", Method04518);
		Class183.Method03784("PhotonSetBomb", Method04519);
		Class183.Method03784("PhotonDeactiveBomb", Method04503);
		Class183.Method03784("PhotonDeactiveBoom", Method04513);
		Class183.Method03784("PhotonDeactiveBombExit", Method04515);
		Class183.Method03784("PhotonSetPosition", Method04516);
		Class183.Method03784("PhotonOnPhotonPlayerConnected", Method04508);
		MonoBehaviour005.Method00372("StartRound", Method01802);
		MonoBehaviour005.Method00372("WaitPlayer", Method01802);
	}

	public static void Method04517()
	{
		RaycastHit hitInfo;
		if (MonoBehaviour309.Method05578() == Enum017.PlayRound && Class033.Method01085().Method00620() == monoBehaviour233_2.number457 && Physics.Raycast(MonoBehaviour025.monoBehaviour025_3.transform11.position, Vector3.down, out hitInfo, MonoBehaviour403.int50))
		{
			Class315 class315_99 = Class183.Method03553();
			class315_99.Method05060(hitInfo.point);
			class315_99.Method05060(hitInfo.normal);
			class315_99.Method05060(false);
			Class183.Method01184("PhotonSetPosition", PhotonTargets.All, class315_99);
			monoBehaviour233_2.number460 = Time.time + 2f;
			monoBehaviour233_2.Method04507().Method00901().SetActive(false);
		}
	}

	[Attribute012]
	private void Method04518(Class067 class067_101)
	{
		gameObject99.SetActive(false);
		number457 = class067_101.Method01687();
		if (number457 == Class033.Method01085().Method00620())
		{
			MonoBehaviour331.Method00549(Class214.Method00607("You have a bomb"));
			Method04507().Method00901().SetActive(true);
			Method04507().Method03622("BombIcon");
			return;
		}
		if (transform86 == null)
		{
			transform86 = ((GameObject)UnityEngine.Object.Instantiate(gameObject100)).transform;
		}
		transform86.parent = null;
		transform86.position = Vector3.up * 1000f;
		if (Class033.Method01085().Method05803() == Enum092.Red)
		{
			MonoBehaviour331.Method00549(Class012.Method00589(number457).Method00596() + " " + Class214.Method00607("picked up a bomb"));
		}
		monoBehaviour383_4 = MonoBehaviour383.Method06585(number457);
		if (monoBehaviour383_4 != null)
		{
			transform86.SetParent(monoBehaviour383_4.monoBehaviour008_5.arrayOfTransform2[2]);
			transform86.localPosition = new Vector3(0.1f, 0f, 0.1f);
			transform86.localEulerAngles = new Vector3(-90f, 0f, 0f);
		}
	}

	public void OnTriggerExitBomb()
	{
		if (flag347)
		{
			MonoBehaviour217.Method04310().Method00901().SetActive(false);
			if (Class033.Method01085().Method00620() == number458)
			{
				Class183.Method01184("PhotonDeactiveBombExit", PhotonTargets.All);
			}
		}
	}

	private void OnPhotonPlayerDisconnected(Class012 class012_123)
	{
		if (Class033.Method00622() && class012_123.Method00620() == number457)
		{
			Method04512();
		}
	}

	public void OnTriggerEnterZoneBuy(int team)
	{
		if (Class033.Method01084().Method05811() == GameMode.Bomb2 && Class033.Method01085().Method05803() == (Enum092)team && MonoBehaviour309.Method05578() == Enum017.PlayRound && (flag348 || MonoBehaviour410.class368_1.number891 - Time.time > 90f))
		{
			MonoBehaviour217.Method04323().Method00901().SetActive(true);
			flag350 = true;
		}
	}

	public void OnTriggerExitZoneBuy()
	{
		if (Class033.Method01084().Method05811() == GameMode.Bomb2)
		{
			MonoBehaviour217.Method04323().Method00901().SetActive(false);
			MonoBehaviour217.Method04314().Method00901().SetActive(false);
			flag350 = false;
		}
	}

	private void Method02199()
	{
		monoBehaviour209_1.Method02199();
		particleSystem1.Play();
		particleSystem1.GetComponent<AudioSource>().Play();
		particleSystem1.transform.position = gameObject99.transform.position;
		monoBehaviour209_1.Method01279();
		gameObject99.SetActive(false);
		flag349 = false;
		flag347 = false;
		number457 = -MonoBehaviour403.int1;
		number458 = -MonoBehaviour403.int1;
		MonoBehaviour410.class368_1.flag590 = false;
		if (Class033.Method01084().Method05811() == GameMode.Bomb)
		{
			MonoBehaviour081.monoBehaviour081_3.Method02199();
		}
		else
		{
			MonoBehaviour314.monoBehaviour314_3.Method02199();
		}
		MonoBehaviour350.Method06068();
		if (MonoBehaviour309.Method01085() != null && !MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour309.Method01085().Method00415(true);
			int value = (MonoBehaviour403.int50 - (int)Vector3.Distance(MonoBehaviour025.monoBehaviour025_3.transform11.position, gameObject99.transform.position)) * MonoBehaviour403.int5;
			value = Mathf.Clamp(value, MonoBehaviour403.int0, MonoBehaviour403.int100);
			if (value > MonoBehaviour403.int0)
			{
				Struct016 struct016_111 = Struct016.Method00607(value, Vector3.zero, Enum092.None, MonoBehaviour403.int0, MonoBehaviour403.int0, -MonoBehaviour403.int1, false);
				MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_111);
			}
			MonoBehaviour025.monoBehaviour025_3.monoBehaviour041_1.Method01247(UnityEngine.Random.Range((float)(-MonoBehaviour403.int3), (float)MonoBehaviour403.int3));
		}
	}

	private void OnDisable()
	{
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
		MonoBehaviour232.delegate047_3 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_3, new MonoBehaviour232.Delegate047(Method00840));
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	private void Method00392()
	{
		Class183.Method03784("c# exception:", Method04504);
		Class183.Method03784("\r\n            xlua.hotfix(CS['GenericClass`1[System.Double]'], {\r\n                ['.ctor'] = function(obj, a)\r\n                    print('GenericClass<double>', obj, a)\r\n                end;\r\n                Func1 = function(obj)\r\n                    print('GenericClass<double>.Func1', obj)\r\n                end;\r\n                Func2 = function(obj)\r\n                    print('GenericClass<double>.Func2', obj)\r\n                    return 1314\r\n                end\r\n            })\r\n        ", Method04511);
		Class183.Method03784("Yv4SOv4xhYw6N5FlMQ==", Method04518);
		Class183.Method03784("LuaClassNewIndexs", Method04519);
		Class183.Method03784("op_", Method04503);
		Class183.Method03784(" | ", Method04513);
		Class183.Method03784("setPreloadInfo", Method04515);
		Class183.Method03784("-0", Method04516);
		Class183.Method03784(" has register!", Method04508);
		MonoBehaviour005.Method00383(" ms", Method01802);
		MonoBehaviour005.Method00383("/cache", Method01802);
	}

	private void Method01802()
	{
		flag347 = false;
		flag349 = false;
		gameObject99.SetActive(false);
		number457 = -MonoBehaviour403.int1;
		number458 = -MonoBehaviour403.int1;
		number459 = -MonoBehaviour403.int1;
		vector3_107 = Vector3.zero;
		monoBehaviour209_1.Method01279();
		particleSystem1.Stop();
		particleSystem1.GetComponent<AudioSource>().Stop();
		if (MonoBehaviour309.Method05578() == Enum017.WaitPlayer)
		{
			return;
		}
		TimerManager.In(MonoBehaviour403.int1, () =>
		{
			if (MonoBehaviour309.Method05578() != Enum017.WaitPlayer && Class033.Method00622())
			{
				List<Class012> list = new List<Class012>();
				for (int i = 0; i < Class033.Method01089().Length; i++)
				{
					if (Class033.Method01089()[i].Method05803() == Enum092.Red)
					{
						list.Add(Class033.Method01089()[i]);
					}
				}
				if (list.Count > MonoBehaviour403.int0)
				{
					Class012 class012_201;
					do
					{
						class012_201 = list[UnityEngine.Random.Range(MonoBehaviour403.int0, list.Count)];
					}
					while (class012_201.Method03917());
					Class315 class315_159 = Class183.Method03553();
					class315_159.Method05060(class012_201.Method00620());
					Class183.Method01184("SetStartRoundBomb", PhotonTargets.All, class315_159);
				}
			}
		});
	}

	[Attribute012]
	private void Method04519(Class067 class067_102)
	{
		if (MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			MonoBehaviour331.Method00549(Class214.Method00607("The bomb has been planted"));
			flag349 = false;
			flag347 = true;
			if (transform86 == null)
			{
				transform86 = ((GameObject)UnityEngine.Object.Instantiate(gameObject100)).transform;
			}
			transform86.parent = null;
			transform86.position = Vector3.up * 1000f;
			monoBehaviour383_4 = null;
			number457 = -MonoBehaviour403.int1;
			float number3477 = 35f - (float)(Class033.Method01119() - class067_102.Method01684());
			MonoBehaviour410.Method06970(number3477, Method02199);
			Method00427(class067_102.Method01682());
			monoBehaviour209_1.Method01657(number3477);
			Method04507().Method00901().SetActive(false);
		}
	}

	private void Method02196()
	{
		MonoBehaviour217.Method04310().Method00901().SetActive(false);
		MonoBehaviour350.Method06068();
		MonoBehaviour025.monoBehaviour025_3.Method00415(true);
		MonoBehaviour025.monoBehaviour025_3.Method00825(true);
		Class183.Method01184("PhotonDeactiveBoom", PhotonTargets.All);
	}
}
