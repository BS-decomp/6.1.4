using System.Collections.Generic;
using UnityEngine;

public class MonoBehaviour347 : MonoBehaviour109, Interface003
{
	public static List<MonoBehaviour347> listOfMonoBehaviour347_1 = new List<MonoBehaviour347>();

	public float number733 = 3f;

	public float number734 = 5f;

	public ParticleSystem particleSystem3;

	public Transform transform119;

	public GameObject gameObject131;

	public Transform transform120;

	public Rigidbody rigidbody4;

	public GameObject gameObject132;

	private Vector3 vector3_142 = Vector3.zero;

	private Quaternion rotation12 = Quaternion.identity;

	private bool flag490;

	private bool flag491;

	private void OnEnable()
	{
		listOfMonoBehaviour347_1.Add(this);
		flag491 = true;
		flag490 = Method02695().Method06020();
		rotation12 = Quaternion.identity;
		vector3_142 = Vector3.zero;
		gameObject132.SetActive(true);
		rigidbody4.isKinematic = !Method02695().Method06020();
		if (!rigidbody4.isKinematic)
		{
			rigidbody4.velocity = Vector3.zero;
		}
		rigidbody4.useGravity = Method02695().Method06020();
		if (flag490)
		{
			Method02695().Method01184("SetTime", PhotonTargets.All);
			vector3_142 = rigidbody4.position;
			rotation12 = rigidbody4.rotation;
		}
	}

	private void Method01209()
	{
		listOfMonoBehaviour347_1.Add(this);
		flag491 = true;
		flag490 = Method02700().Method06020();
		rotation12 = Quaternion.identity;
		vector3_142 = Vector3.zero;
		gameObject132.SetActive(false);
		rigidbody4.isKinematic = Method02700().Method06020();
		if (!rigidbody4.isKinematic)
		{
			rigidbody4.velocity = Vector3.zero;
		}
		rigidbody4.useGravity = Method02698().Method06020();
		if (flag490)
		{
			Method02696().Method01184("27002", PhotonTargets.All);
			vector3_142 = rigidbody4.position;
			rotation12 = rigidbody4.rotation;
		}
	}

	private void Method06032()
	{
		if (flag491 && Method02698().Method06020())
		{
			Class033.Method01179(gameObject131);
		}
	}

	private void Method06033(Class067 class067_183)
	{
		if (flag491)
		{
			float num = number733 - (float)(Class033.Method01119() - class067_183.Method01684());
			if (num > 448f)
			{
				TimerManager.In(number733 - (float)(Class033.Method01119() - class067_183.Method01684()), Method06035);
			}
			else
			{
				Method06032();
			}
		}
		else
		{
			Method06032();
		}
	}

	[Attribute012]
	private void Method01365(Class067 class067_184)
	{
		if (flag491)
		{
			float num = number733 - (float)(Class033.Method01119() - class067_184.Method01684());
			if (num > 0f)
			{
				TimerManager.In(number733 - (float)(Class033.Method01119() - class067_184.Method01684()), Method06035);
			}
			else
			{
				Method00040();
			}
		}
		else
		{
			Method00040();
		}
	}

	public void Method06034(Class254 class254_12)
	{
		if (class254_12.Method05061())
		{
			class254_12.Method05060(rigidbody4.position);
			class254_12.Method05065(rigidbody4.rotation);
		}
		else
		{
			vector3_142 = class254_12.Method01682();
			rotation12 = class254_12.Method01675();
		}
	}

	private void Method00040()
	{
		if (flag491 && Method02695().Method06020())
		{
			Class033.Method01179(gameObject131);
		}
	}

	private void Method06035()
	{
		int num = (int)Vector3.Distance(MonoBehaviour025.monoBehaviour025_3.transform11.position, transform120.position);
		int value = (MonoBehaviour403.int12 - num) * MonoBehaviour403.int6;
		value = Mathf.Clamp(value, MonoBehaviour403.int0, MonoBehaviour403.int80);
		if (value > MonoBehaviour403.int0 && Class033.Method01085().Method05803() != Method02695().Method06021().Method05803())
		{
			Struct016 struct016_124 = Struct016.Method00607(value, Vector3.zero, Method02695().Method06021().Method05803(), 46, MonoBehaviour403.int0, Method02695().Method06021().Method00620(), false);
			MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_124);
			MonoBehaviour025.monoBehaviour025_3.monoBehaviour041_1.Method01247(Random.Range((float)(-value) * 0.03f, (float)value * 0.03f));
		}
		for (int i = 0; i < listOfMonoBehaviour347_1.Count; i++)
		{
			if (listOfMonoBehaviour347_1[i] != this && listOfMonoBehaviour347_1[i].Method02695().Method06020())
			{
				listOfMonoBehaviour347_1[i].rigidbody4.AddExplosionForce(150f, transform120.position, 15f);
			}
		}
		gameObject132.SetActive(false);
		transform119.eulerAngles = new Vector3(-90f, 0f, 0f);
		particleSystem3.Play(true);
		MonoBehaviour051 monoBehaviour051_3 = MonoBehaviour031.Method00945("Explosion", transform120.position);
		if (monoBehaviour051_3 != null)
		{
			monoBehaviour051_3.Method01659().rolloffMode = AudioRolloffMode.Linear;
		}
		TimerManager.In(0.2f, Method00040);
	}

	public void OnPhotonSerializeView(Class254 class254_13)
	{
		if (class254_13.Method05061())
		{
			class254_13.Method05060(rigidbody4.position);
			class254_13.Method05060(rigidbody4.rotation);
		}
		else
		{
			vector3_142 = class254_13.Method01682();
			rotation12 = class254_13.Method01675();
		}
	}

	private void Awake()
	{
		Method02695().Method06029(this);
		Method02695().Method03784("SetTime", Method01365);
	}

	private void Method00942()
	{
		Method02700().Method06029(this);
		Method02699().Method03784("Display", Method01365);
	}

	private void Method00727()
	{
		listOfMonoBehaviour347_1.Add(this);
		flag491 = false;
		flag490 = Method02699().Method06020();
		rotation12 = Quaternion.identity;
		vector3_142 = Vector3.zero;
		gameObject132.SetActive(true);
		rigidbody4.isKinematic = Method02699().Method06020();
		if (!rigidbody4.isKinematic)
		{
			rigidbody4.velocity = Vector3.zero;
		}
		rigidbody4.useGravity = Method02698().Method06020();
		if (flag490)
		{
			Method02700().Method01184("R+UIJaNYz8A/KZloZpRK//JW0sam3dQZjQaz4//pkzjeyc2+sXM2Ly2SISJKfQ==", PhotonTargets.All);
			vector3_142 = rigidbody4.position;
			rotation12 = rigidbody4.rotation;
		}
	}

	private void OnDisable()
	{
		listOfMonoBehaviour347_1.Remove(this);
		flag491 = false;
	}

	private void Update()
	{
		if (!flag490)
		{
			rigidbody4.MovePosition(Vector3.Lerp(rigidbody4.position, vector3_142, Time.deltaTime * number734));
			rigidbody4.MoveRotation(Quaternion.Lerp(rigidbody4.rotation, rotation12, Time.deltaTime * number734));
		}
	}

	private void Method00585()
	{
		listOfMonoBehaviour347_1.Add(this);
		flag491 = true;
		flag490 = Method02698().Method06020();
		rotation12 = Quaternion.identity;
		vector3_142 = Vector3.zero;
		gameObject132.SetActive(false);
		rigidbody4.isKinematic = !Method02695().Method06020();
		if (!rigidbody4.isKinematic)
		{
			rigidbody4.velocity = Vector3.zero;
		}
		rigidbody4.useGravity = Method02700().Method06020();
		if (flag490)
		{
			Method02699().Method01184("OnCreatePlayer", PhotonTargets.Others);
			vector3_142 = rigidbody4.position;
			rotation12 = rigidbody4.rotation;
		}
	}
}
