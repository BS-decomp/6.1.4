using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

public class MonoBehaviour091 : MonoBehaviour109, Interface003
{
	public static List<MonoBehaviour091> listOfMonoBehaviour091_1 = new List<MonoBehaviour091>();

	public Transform transform38;

	public int number230 = 1000;

	public bool flag155;

	public bool flag156;

	public int number231 = 20;

	public float number232 = 5f;

	public float number233 = 1.5f;

	public float number234 = 3f;

	public float number235 = 0.5f;

	public Vector3 vector3_40;

	public float number236 = 1.5f;

	public NavMeshAgent navMeshAgent1;

	public MonoBehaviour364 monoBehaviour364_2;

	public GameObject gameObject42;

	public float number237 = 11f;

	private Vector3 vector3_41;

	private Quaternion rotation7;

	public Transform transform39;

	public float number238 = 5f;

	public nTimer nTimer4;

	private Vector3 vector3_42;

	private bool flag157;

	private Transform transform40;

	private bool flag158;

	private static Action<MonoBehaviour091> callback69;

	private static Action<MonoBehaviour091> callback70;

	public static event Action<MonoBehaviour091> Event005
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			Method02372(value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			Method02371(value);
		}
	}

	public static event Action<MonoBehaviour091> Event006
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			Method02366(value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			Method02374(value);
		}
	}

	private void Method01042()
	{
		if (Method02695().Method06020() || flag155)
		{
			if (transform38 != null)
			{
				if (!navMeshAgent1.updateRotation)
				{
					vector3_42 = transform38.position - transform40.position;
					vector3_42.y = 986f;
					transform40.rotation = Quaternion.LookRotation(vector3_42);
				}
				vector3_42 = transform38.position - transform40.position;
				monoBehaviour364_2.Method06309(vector3_42.y / vector3_42.sqrMagnitude * number238);
				if (navMeshAgent1.isOnOffMeshLink && !flag158)
				{
					monoBehaviour364_2.Method06312(false);
					flag158 = true;
				}
				else if (!navMeshAgent1.isOnOffMeshLink && flag158)
				{
					monoBehaviour364_2.Method06312(false);
					flag158 = false;
				}
			}
		}
		else
		{
			transform40.position = Vector3.Lerp(transform40.position, vector3_41, Time.deltaTime * number237);
			transform40.rotation = Quaternion.Lerp(transform40.rotation, rotation7, Time.deltaTime * number237);
		}
	}

	public void OnPhotonSerializeView(Class254 class254_7)
	{
		if (class254_7.Method05061())
		{
			vector3_41 = transform40.position;
			rotation7 = transform40.rotation;
			class254_7.Method05060(transform40.position);
			class254_7.Method05060(transform40.rotation);
			class254_7.Method05060(navMeshAgent1.velocity.sqrMagnitude);
			class254_7.Method05060(number230);
		}
		else
		{
			vector3_41 = class254_7.Method01682();
			rotation7 = class254_7.Method01675();
			monoBehaviour364_2.Method06303(class254_7.Method01673());
			number230 = class254_7.Method01687();
		}
	}

	private void OnDisable()
	{
		listOfMonoBehaviour091_1.Remove(this);
		Class033.delegate016_1 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_1, new Class033.Delegate016(OnMasterClientSwitched));
		Class033.delegate017_6 = (Class033.Delegate017)Delegate.Remove(Class033.delegate017_6, new Class033.Delegate017(Method01391));
	}

	public void Method02365(Struct016 struct016_15)
	{
		if (!flag156)
		{
			MonoBehaviour182.Method03849();
		}
	}

	private void Update()
	{
		if (Method02695().Method06020() || flag155)
		{
			if (transform38 != null)
			{
				if (!navMeshAgent1.updateRotation)
				{
					vector3_42 = transform38.position - transform40.position;
					vector3_42.y = 0f;
					transform40.rotation = Quaternion.LookRotation(vector3_42);
				}
				vector3_42 = transform38.position - transform40.position;
				monoBehaviour364_2.Method06309(vector3_42.y / vector3_42.sqrMagnitude * number238);
				if (navMeshAgent1.isOnOffMeshLink && !flag158)
				{
					monoBehaviour364_2.Method06312(false);
					flag158 = true;
				}
				else if (!navMeshAgent1.isOnOffMeshLink && flag158)
				{
					monoBehaviour364_2.Method06312(true);
					flag158 = false;
				}
			}
		}
		else
		{
			transform40.position = Vector3.Lerp(transform40.position, vector3_41, Time.deltaTime * number237);
			transform40.rotation = Quaternion.Lerp(transform40.rotation, rotation7, Time.deltaTime * number237);
		}
	}

	private void Method01711()
	{
		if (!Method02695().Method06020() || transform38 == null)
		{
			return;
		}
		if (navMeshAgent1.velocity.sqrMagnitude <= 0.1f)
		{
			if (Vector3.Distance(transform38.position, transform40.position) <= number234)
			{
				Method02695().Method01184("PhotonFire", PhotonTargets.All);
			}
		}
		else if (Vector3.Distance(transform38.position, transform40.position) <= number233)
		{
			Method02695().Method01184("PhotonFire", PhotonTargets.All);
		}
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method02366(Action<MonoBehaviour091> callback337)
	{
		MonoBehaviour091.callback70 = (Action<MonoBehaviour091>)Delegate.Combine(MonoBehaviour091.callback70, callback337);
	}

	private void Method02367()
	{
		if (!Method02695().Method06020() && !flag155)
		{
			return;
		}
		if (transform38 == null)
		{
			if (MonoBehaviour025.monoBehaviour025_3 != null)
			{
				transform38 = MonoBehaviour025.monoBehaviour025_3.transform11;
			}
			return;
		}
		if (navMeshAgent1.isOnOffMeshLink)
		{
			navMeshAgent1.SetDestination(transform38.position);
		}
		monoBehaviour364_2.Method06303(Mathf.Clamp01(navMeshAgent1.velocity.sqrMagnitude));
		navMeshAgent1.updateRotation = (transform38.position - transform40.position).sqrMagnitude >= 10f;
	}

	private void Method02368(Class012 class012_71)
	{
		navMeshAgent1.enabled = class012_71.Method00620() == Class033.Method01085().Method00620();
	}

	[CompilerGenerated]
	private void Method02369()
	{
		gameObject42.SetActive(false);
	}

	private void OnMasterClientSwitched(Class012 class012_72)
	{
		navMeshAgent1.enabled = class012_72.Method00620() == Class033.Method01085().Method00620();
	}

	private void Method00513()
	{
		if (flag155 || !Method02695().Method06020())
		{
			return;
		}
		MonoBehaviour383 monoBehaviour383_9 = null;
		float num = Vector3.Distance(transform38.position, transform40.position) + 1f;
		float num2 = num;
		for (int i = 0; i < MonoBehaviour383.listOfMonoBehaviour383_1.Count; i++)
		{
			if (MonoBehaviour383.listOfMonoBehaviour383_1[i] != null && MonoBehaviour383.listOfMonoBehaviour383_1[i].monoBehaviour008_5 != null && !MonoBehaviour383.listOfMonoBehaviour383_1[i].monoBehaviour008_5.flag20)
			{
				num2 = Vector3.Distance(MonoBehaviour383.listOfMonoBehaviour383_1[i].monoBehaviour008_5.transform7.position, transform40.position);
				if (num2 + 4f < num)
				{
					num = num2;
					monoBehaviour383_9 = MonoBehaviour383.listOfMonoBehaviour383_1[i];
				}
			}
		}
		if (!(monoBehaviour383_9 == null))
		{
			Method02695().Method06008(monoBehaviour383_9.Method02695().Method06021());
		}
	}

	public void Method02370(Struct016 struct016_16)
	{
		if (!flag156)
		{
			MonoBehaviour182.Method03849();
		}
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method02371(Action<MonoBehaviour091> callback338)
	{
		MonoBehaviour091.callback69 = (Action<MonoBehaviour091>)Delegate.Remove(MonoBehaviour091.callback69, callback338);
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method02372(Action<MonoBehaviour091> callback339)
	{
		MonoBehaviour091.callback69 = (Action<MonoBehaviour091>)Delegate.Combine(MonoBehaviour091.callback69, callback339);
	}

	[Attribute012]
	private void Method02373()
	{
		gameObject42.SetActive(true);
		TimerManager.In(0.05f, () =>
		{
			gameObject42.SetActive(false);
		});
		RaycastHit hitInfo;
		if ((Method02695().Method06020() || flag155) && Physics.Raycast(transform39.position + vector3_40, transform39.forward, out hitInfo, number232) && hitInfo.transform == MonoBehaviour025.monoBehaviour025_3.transform11)
		{
			Struct016 struct016_93 = Struct016.Method00607(number231 + UnityEngine.Random.Range(-5, 5), transform40.position, Enum092.None, 0, 0, -1, false);
			MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_93);
		}
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method02374(Action<MonoBehaviour091> callback340)
	{
		MonoBehaviour091.callback70 = (Action<MonoBehaviour091>)Delegate.Remove(MonoBehaviour091.callback70, callback340);
	}

	public void Method00419(Struct016 struct016_17)
	{
		if (!flag156)
		{
			MonoBehaviour182.Method03849();
		}
	}

	[Attribute012]
	private void Method02375(Struct016 struct016_18)
	{
		if (Method02695().Method06020() || flag155)
		{
			number230 -= struct016_18.number290;
			if (number230 <= 0)
			{
				flag156 = true;
			}
		}
	}

	private void OnEnable()
	{
		listOfMonoBehaviour091_1.Add(this);
		if (MonoBehaviour091.callback69 != null)
		{
			MonoBehaviour091.callback69(this);
		}
		Class033.delegate016_1 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_1, new Class033.Delegate016(OnMasterClientSwitched));
		Class033.delegate017_6 = (Class033.Delegate017)Delegate.Combine(Class033.delegate017_6, new Class033.Delegate017(Method01391));
	}

	[Attribute012]
	private void Method02376()
	{
		number230 = 0;
		flag156 = true;
		MonoBehaviour426.Method07267("Zombie", base.gameObject);
		if (MonoBehaviour091.callback70 != null)
		{
			MonoBehaviour091.callback70(this);
		}
	}

	private void Method02377(Class012 class012_73)
	{
		navMeshAgent1.enabled = class012_73.Method00620() == Class033.Method01085().Method00620();
	}

	private void Method01391(object[] arrayOfObject29)
	{
		navMeshAgent1.enabled = ((Class012)arrayOfObject29[1]).Method00620() == Class033.Method01085().Method00620();
	}

	private void Start()
	{
		transform40 = base.transform;
		monoBehaviour364_2.Method06312(true);
		monoBehaviour364_2.Method00434(Enum104.Knife);
		navMeshAgent1.enabled = Method02695().Method06020() || flag155;
		nTimer4.In(number235 + UnityEngine.Random.Range(-0.25f, 0.25f), true, Method01711);
		nTimer4.In(0.1f, true, Method02367);
		nTimer4.In(number236, true, Method00513);
	}
}
