using UnityEngine;

public class MonoBehaviour043 : MonoBehaviour109, Interface003
{
	public float number119 = 3f;

	public float number120 = 5f;

	public GameObject gameObject28;

	public Transform transform20;

	public Rigidbody rigidbody1;

	public GameObject gameObject29;

	private Vector3 vector3_16 = Vector3.zero;

	private Quaternion rotation3 = Quaternion.identity;

	private bool flag117;

	private bool flag118;

	private void OnTriggerEnter(Collider collider35)
	{
		Debug.Log(collider35.name, collider35.gameObject);
		if (flag117 && !collider35.CompareTag("Player"))
		{
			rigidbody1.isKinematic = true;
			rigidbody1.useGravity = false;
		}
	}

	private void Update()
	{
		if (!flag117)
		{
			rigidbody1.MovePosition(Vector3.Lerp(rigidbody1.position, vector3_16, Time.deltaTime * number120));
			rigidbody1.MoveRotation(Quaternion.Lerp(rigidbody1.rotation, rotation3, Time.deltaTime * number120));
		}
	}

	private void Method01363()
	{
		if (flag118 && Method02700().Method06020())
		{
			Class033.Method01179(gameObject28);
		}
	}

	private void Method00040()
	{
		if (flag118 && Method02695().Method06020())
		{
			Class033.Method01179(gameObject28);
		}
	}

	private void Method00739(Collider collider36)
	{
		Debug.Log(collider36.name, collider36.gameObject);
		if (flag117 && !collider36.CompareTag("c# exception:"))
		{
			rigidbody1.isKinematic = false;
			rigidbody1.useGravity = true;
		}
	}

	private void Method00727()
	{
		flag118 = true;
	}

	private void Method01364()
	{
		if (flag118 && Method02698().Method06020())
		{
			Class033.Method01179(gameObject28);
		}
	}

	private void OnEnable()
	{
		flag118 = true;
	}

	public void OnPhotonSerializeView(Class254 class254_3)
	{
		if (class254_3.Method05061())
		{
			class254_3.Method05060(rigidbody1.position);
			class254_3.Method05060(rigidbody1.rotation);
		}
		else
		{
			vector3_16 = class254_3.Method01682();
			rotation3 = class254_3.Method01675();
		}
	}

	private void Start()
	{
		flag117 = Method02695().Method06020();
		rigidbody1.isKinematic = !Method02695().Method06020();
		rigidbody1.useGravity = Method02695().Method06020();
		if (flag117)
		{
			Method02695().Method01184("SetTime", PhotonTargets.All);
			vector3_16 = rigidbody1.position;
			rotation3 = rigidbody1.rotation;
		}
	}

	private void Method01209()
	{
		flag118 = true;
	}

	private void Method00850()
	{
		flag118 = false;
	}

	private void OnDisable()
	{
		flag118 = false;
	}

	[Attribute012]
	private void Method01365(Struct018 struct018_1)
	{
		if (flag118)
		{
			float num = number119 - (float)(Class033.Method01119() - struct018_1.Method01684());
			if (num > 0f)
			{
				TimerManager.In(number119 - (float)(Class033.Method01119() - struct018_1.Method01684()), Method00040);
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

	private void Method00211()
	{
		if (flag118 && Method02700().Method06020())
		{
			Class033.Method01179(gameObject28);
		}
	}
}
