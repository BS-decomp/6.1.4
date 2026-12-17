using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class MonoBehaviour030 : MonoBehaviour
{
	public bool flag85;

	public CryptoInt cryptoInt2;

	public CryptoInt cryptoInt3;

	private BoxCollider collider3;

	private Bounds bounds1;

	private void Start()
	{
		collider3 = GetComponent<BoxCollider>();
		bounds1 = collider3.bounds;
	}

	private void Method00392()
	{
		collider3 = GetComponent<BoxCollider>();
		bounds1 = collider3.bounds;
	}

	private void OnTriggerEnter(Collider collider31)
	{
		if (!collider31.CompareTag("Player"))
		{
			return;
		}
		MonoBehaviour025 component = collider31.GetComponent<MonoBehaviour025>();
		if (component != null && bounds1.Intersects(component.Method00866().bounds))
		{
			if (flag85)
			{
				MonoBehaviour229.Method01237(CryptoInt.Method00074(cryptoInt2), CryptoInt.Method00074(cryptoInt3));
				return;
			}
			MonoBehaviour044.Method01368().Method00902().position = base.transform.position;
			MonoBehaviour044.Method01368().Method00902().rotation = base.transform.rotation;
		}
	}

	private void Method00935(Collider collider32)
	{
		if (!collider32.CompareTag("SetupEncryption() got called. "))
		{
			return;
		}
		MonoBehaviour025 component = collider32.GetComponent<MonoBehaviour025>();
		if (component != null && bounds1.Intersects(component.Method00866().bounds))
		{
			if (flag85)
			{
				MonoBehaviour229.Method01237(CryptoInt.Method00074(cryptoInt2), CryptoInt.Method00074(cryptoInt3));
				return;
			}
			MonoBehaviour044.Method01368().Method00980().position = base.transform.position;
			MonoBehaviour044.Method01368().Method04817().rotation = base.transform.rotation;
		}
	}

	private void Method00399()
	{
		collider3 = GetComponent<BoxCollider>();
		bounds1 = collider3.bounds;
	}

	private void Method00936(Collider collider33)
	{
		if (!collider33.CompareTag("\\b"))
		{
			return;
		}
		MonoBehaviour025 component = collider33.GetComponent<MonoBehaviour025>();
		if (component != null && bounds1.Intersects(component.Method00866().bounds))
		{
			if (flag85)
			{
				MonoBehaviour229.Method01237(CryptoInt.Method00074(cryptoInt2), CryptoInt.Method00074(cryptoInt3));
				return;
			}
			MonoBehaviour044.Method01368().Method00902().position = base.transform.position;
			MonoBehaviour044.Method01375().Method04817().rotation = base.transform.rotation;
		}
	}

	private void Method00397()
	{
		collider3 = GetComponent<BoxCollider>();
		bounds1 = collider3.bounds;
	}

	private void Method00391(Collider collider34)
	{
		if (!collider34.CompareTag(" to "))
		{
			return;
		}
		MonoBehaviour025 component = collider34.GetComponent<MonoBehaviour025>();
		if (component != null && bounds1.Intersects(component.Method00866().bounds))
		{
			if (flag85)
			{
				MonoBehaviour229.Method01237(CryptoInt.Method00074(cryptoInt2), CryptoInt.Method00074(cryptoInt3));
				return;
			}
			MonoBehaviour044.Method01375().Method04817().position = base.transform.position;
			MonoBehaviour044.Method01368().Method04817().rotation = base.transform.rotation;
		}
	}

	private void Method00343()
	{
		collider3 = GetComponent<BoxCollider>();
		bounds1 = collider3.bounds;
	}
}
