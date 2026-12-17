using UnityEngine;

public class MonoBehaviour098 : MonoBehaviour
{
	public CryptoInt cryptoInt12;

	public CryptoInt cryptoInt13;

	private BoxCollider collider6;

	private Bounds bounds8;

	private void OnTriggerEnter(Collider collider39)
	{
		if (collider39.CompareTag("Player"))
		{
			MonoBehaviour025 component = collider39.GetComponent<MonoBehaviour025>();
			if (component != null && bounds8.Intersects(component.Method00866().bounds))
			{
				MonoBehaviour040.Method01237(CryptoInt.Method00074(cryptoInt12), CryptoInt.Method00074(cryptoInt13));
			}
		}
	}

	private void Method00345()
	{
		collider6 = GetComponent<BoxCollider>();
		bounds8 = collider6.bounds;
	}

	private void Start()
	{
		collider6 = GetComponent<BoxCollider>();
		bounds8 = collider6.bounds;
	}

	private void Method00739(Collider collider40)
	{
		if (collider40.CompareTag("go="))
		{
			MonoBehaviour025 component = collider40.GetComponent<MonoBehaviour025>();
			if (component != null && bounds8.Intersects(component.Method00866().bounds))
			{
				MonoBehaviour040.Method01235(CryptoInt.Method00074(cryptoInt12), CryptoInt.Method00074(cryptoInt13));
			}
		}
	}

	private void Method00399()
	{
		collider6 = GetComponent<BoxCollider>();
		bounds8 = collider6.bounds;
	}

	private void Method00738(Collider collider41)
	{
		if (collider41.CompareTag(" ms"))
		{
			MonoBehaviour025 component = collider41.GetComponent<MonoBehaviour025>();
			if (component != null && bounds8.Intersects(component.Method00866().bounds))
			{
				MonoBehaviour040.Method01237(CryptoInt.Method00074(cryptoInt12), CryptoInt.Method00074(cryptoInt13));
			}
		}
	}

	private void Method00394()
	{
		collider6 = GetComponent<BoxCollider>();
		bounds8 = collider6.bounds;
	}

	private void Method00393(Collider collider42)
	{
		if (collider42.CompareTag("c# exception:"))
		{
			MonoBehaviour025 component = collider42.GetComponent<MonoBehaviour025>();
			if (component != null && bounds8.Intersects(component.Method00866().bounds))
			{
				MonoBehaviour040.Method01237(CryptoInt.Method00074(cryptoInt12), CryptoInt.Method00074(cryptoInt13));
			}
		}
	}
}
