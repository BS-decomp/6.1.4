using UnityEngine;
using UnityEngine.Events;

public class MonoBehaviour110 : MonoBehaviour
{
	public UnityEvent value21;

	public UnityEvent value22;

	private void OnTriggerEnter(Collider collider43)
	{
		if (value21 != null)
		{
			value21.Invoke();
		}
	}

	public static void Method00900(GameObject gameObject191, UnityAction callback344, UnityAction callback343)
	{
		if (!(gameObject191 == null))
		{
			MonoBehaviour110 monoBehaviour110_1 = gameObject191.AddComponent<MonoBehaviour110>();
			monoBehaviour110_1.value21.AddListener(callback344);
			monoBehaviour110_1.value22.AddListener(callback343);
		}
	}

	public static void Method00217(GameObject gameObject192, UnityAction callback346, UnityAction callback345)
	{
		if (!(gameObject192 == null))
		{
			MonoBehaviour110 monoBehaviour110_2 = gameObject192.AddComponent<MonoBehaviour110>();
			monoBehaviour110_2.value21.AddListener(callback346);
			monoBehaviour110_2.value22.AddListener(callback345);
		}
	}

	private void Method00738(Collider collider44)
	{
		if (value21 != null)
		{
			value21.Invoke();
		}
	}

	public static void Method00210(GameObject gameObject193, UnityAction callback348, UnityAction callback347)
	{
		if (!(gameObject193 == null))
		{
			MonoBehaviour110 monoBehaviour110_3 = gameObject193.AddComponent<MonoBehaviour110>();
			monoBehaviour110_3.value21.AddListener(callback348);
			monoBehaviour110_3.value22.AddListener(callback347);
		}
	}

	public static void Method00894(GameObject gameObject194, UnityAction callback350, UnityAction callback349)
	{
		if (!(gameObject194 == null))
		{
			MonoBehaviour110 monoBehaviour110_4 = gameObject194.AddComponent<MonoBehaviour110>();
			monoBehaviour110_4.value21.AddListener(callback350);
			monoBehaviour110_4.value22.AddListener(callback349);
		}
	}

	private void OnTriggerExit(Collider collider45)
	{
		if (value22 != null)
		{
			value22.Invoke();
		}
	}

	private void Method02701(Collider collider46)
	{
		if (value22 != null)
		{
			value22.Invoke();
		}
	}

	private void Method02702(Collider collider47)
	{
		if (value22 != null)
		{
			value22.Invoke();
		}
	}

	private void Method00393(Collider collider48)
	{
		if (value21 != null)
		{
			value21.Invoke();
		}
	}
}
