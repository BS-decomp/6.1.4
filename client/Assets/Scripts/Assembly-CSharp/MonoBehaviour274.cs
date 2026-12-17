using UnityEngine;

public class MonoBehaviour274 : MonoBehaviour
{
	private CryptoVector3 cryptoVector3_7;

	private CryptoVector3 cryptoVector3_8;

	private BoxCollider collider13;

	private Bounds bounds11;

	private void OnTriggerEnter(Collider collider103)
	{
		MonoBehaviour025 component = collider103.GetComponent<MonoBehaviour025>();
		if (!(component == null) && bounds11.Intersects(component.Method00866().bounds))
		{
			component.Method00836(true);
		}
	}

	private void Method00390(Collider collider104)
	{
		MonoBehaviour025 component = collider104.GetComponent<MonoBehaviour025>();
		if (!(component == null) && bounds11.Intersects(component.Method00866().bounds))
		{
			component.Method00836(true);
		}
	}

	private void OnTriggerExit(Collider collider105)
	{
		MonoBehaviour025 component = collider105.GetComponent<MonoBehaviour025>();
		if (!(component == null))
		{
			component.Method00836(false);
		}
	}

	private void Method00397()
	{
		base.gameObject.layer = 6;
		collider13 = GetComponent<BoxCollider>();
		if (!(collider13 == null))
		{
			cryptoVector3_7 = CryptoVector3.Method00074(collider13.center);
			cryptoVector3_8 = CryptoVector3.Method00074(collider13.size);
			bounds11 = collider13.bounds;
		}
	}

	private void Method02970(Collider collider106)
	{
		MonoBehaviour025 component = collider106.GetComponent<MonoBehaviour025>();
		if (!(component == null))
		{
			component.Method00836(false);
		}
	}

	private void Start()
	{
		base.gameObject.layer = 2;
		collider13 = GetComponent<BoxCollider>();
		if (!(collider13 == null))
		{
			cryptoVector3_7 = CryptoVector3.Method00074(collider13.center);
			cryptoVector3_8 = CryptoVector3.Method00074(collider13.size);
			bounds11 = collider13.bounds;
		}
	}

	private void Method02701(Collider collider107)
	{
		MonoBehaviour025 component = collider107.GetComponent<MonoBehaviour025>();
		if (!(component == null))
		{
			component.Method00836(false);
		}
	}

	private void OnApplicationFocus(bool flag1136)
	{
		if (flag1136 && collider13 != null)
		{
			collider13.center = CryptoVector3.Method00074(cryptoVector3_7);
			collider13.size = CryptoVector3.Method00074(cryptoVector3_8);
		}
	}

	private void Method00391(Collider collider108)
	{
		MonoBehaviour025 component = collider108.GetComponent<MonoBehaviour025>();
		if (!(component == null) && bounds11.Intersects(component.Method00866().bounds))
		{
			component.Method00836(true);
		}
	}
}
