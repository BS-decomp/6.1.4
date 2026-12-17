using UnityEngine;

public class MonoBehaviour276 : MonoBehaviour
{
	public Transform transform101;

	public Vector3 vector3_123;

	public MonoBehaviour251 monoBehaviour251_4;

	private BoxCollider collider14;

	private Bounds bounds12;

	private void Method00738(Collider collider109)
	{
		MonoBehaviour025 component = collider109.GetComponent<MonoBehaviour025>();
		if (!(component == null) && bounds12.Intersects(component.Method00866().bounds))
		{
			if (vector3_123 != Vector3.zero)
			{
				component.monoBehaviour383_2.Method00427(vector3_123);
			}
			else if (transform101 != null)
			{
				component.monoBehaviour383_2.Method00427(transform101.position);
				component.monoBehaviour041_1.Method00412(transform101.eulerAngles, true, false);
			}
			else
			{
				component.monoBehaviour383_2.Method00427(monoBehaviour251_4.Method04812());
			}
		}
	}

	private void Method00394()
	{
		base.gameObject.layer = 8;
		collider14 = GetComponent<BoxCollider>();
		if (!(collider14 == null))
		{
			bounds12 = collider14.bounds;
			if (Class280.flag418)
			{
				transform101 = base.transform.Find("a94oIrUHjtt5");
			}
		}
	}

	private void Start()
	{
		base.gameObject.layer = 2;
		collider14 = GetComponent<BoxCollider>();
		if (!(collider14 == null))
		{
			bounds12 = collider14.bounds;
			if (Class280.flag418)
			{
				transform101 = base.transform.Find("Finish");
			}
		}
	}

	private void Method00397()
	{
		base.gameObject.layer = 4;
		collider14 = GetComponent<BoxCollider>();
		if (!(collider14 == null))
		{
			bounds12 = collider14.bounds;
			if (Class280.flag418)
			{
				transform101 = base.transform.Find("hideFlags");
			}
		}
	}

	private void OnTriggerEnter(Collider collider110)
	{
		MonoBehaviour025 component = collider110.GetComponent<MonoBehaviour025>();
		if (!(component == null) && bounds12.Intersects(component.Method00866().bounds))
		{
			if (vector3_123 != Vector3.zero)
			{
				component.monoBehaviour383_2.Method00427(vector3_123);
			}
			else if (transform101 != null)
			{
				component.monoBehaviour383_2.Method00427(transform101.position);
				component.monoBehaviour041_1.Method00412(transform101.eulerAngles);
			}
			else
			{
				component.monoBehaviour383_2.Method00427(monoBehaviour251_4.Method04809());
			}
		}
	}

	private void Method00739(Collider collider111)
	{
		MonoBehaviour025 component = collider111.GetComponent<MonoBehaviour025>();
		if (!(component == null) && bounds12.Intersects(component.Method00866().bounds))
		{
			if (vector3_123 != Vector3.zero)
			{
				component.monoBehaviour383_2.Method00427(vector3_123);
			}
			else if (transform101 != null)
			{
				component.monoBehaviour383_2.Method00427(transform101.position);
				component.monoBehaviour041_1.Method00412(transform101.eulerAngles, true, false);
			}
			else
			{
				component.monoBehaviour383_2.Method00427(monoBehaviour251_4.Method04809());
			}
		}
	}

	private void Method00935(Collider collider112)
	{
		MonoBehaviour025 component = collider112.GetComponent<MonoBehaviour025>();
		if (!(component == null) && bounds12.Intersects(component.Method00866().bounds))
		{
			if (vector3_123 != Vector3.zero)
			{
				component.monoBehaviour383_2.Method00427(vector3_123);
			}
			else if (transform101 != null)
			{
				component.monoBehaviour383_2.Method00427(transform101.position);
				component.monoBehaviour041_1.Method00412(transform101.eulerAngles, true, false);
			}
			else
			{
				component.monoBehaviour383_2.Method00427(monoBehaviour251_4.Method04812());
			}
		}
	}

	private void Method00399()
	{
		base.gameObject.layer = 0;
		collider14 = GetComponent<BoxCollider>();
		if (!(collider14 == null))
		{
			bounds12 = collider14.bounds;
			if (Class280.flag418)
			{
				transform101 = base.transform.Find("c# exception:");
			}
		}
	}
}
