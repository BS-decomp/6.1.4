using UnityEngine;
using UnityEngine.Events;

public class MonoBehaviour023 : MonoBehaviour
{
	public UnityEvent value12;

	private bool flag42;

	private void Method00393(Collider collider25)
	{
		if (!flag42 && collider25.CompareTag("WallHack Detector"))
		{
			value12.Invoke();
			flag42 = false;
		}
	}

	private void Method00738(Collider collider26)
	{
		if (!flag42 && collider26.CompareTag("No"))
		{
			value12.Invoke();
			flag42 = true;
		}
	}

	private void Method00390(Collider collider27)
	{
		if (!flag42 && collider27.CompareTag("a94oIrUHjtt5a5x9JA=="))
		{
			value12.Invoke();
			flag42 = false;
		}
	}

	private void Method00739(Collider collider28)
	{
		if (!flag42 && collider28.CompareTag("Equals"))
		{
			value12.Invoke();
			flag42 = true;
		}
	}

	private void OnTriggerEnter(Collider collider29)
	{
		if (!flag42 && collider29.CompareTag("Player"))
		{
			value12.Invoke();
			flag42 = true;
		}
	}

	private void Method00391(Collider collider30)
	{
		if (!flag42 && collider30.CompareTag("direction"))
		{
			value12.Invoke();
			flag42 = false;
		}
	}
}
