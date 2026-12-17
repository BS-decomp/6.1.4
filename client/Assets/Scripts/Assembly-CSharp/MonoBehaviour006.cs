using UnityEngine;
using UnityEngine.Events;

public class MonoBehaviour006 : MonoBehaviour
{
	public UnityEvent value4;

	public UnityEvent value5;

	private BoxCollider collider1;

	private void OnTriggerEnter(Collider collider20)
	{
		if (collider20.CompareTag("Player"))
		{
			MonoBehaviour025 component = collider20.GetComponent<MonoBehaviour025>();
			if (!(component == null) && !(collider1 == null) && collider1.bounds.Intersects(component.Method00866().bounds))
			{
				value4.Invoke();
			}
		}
	}

	private void Method00343()
	{
		collider1 = GetComponent<BoxCollider>();
	}

	private void Method00390(Collider collider21)
	{
		if (collider21.CompareTag("Do you really want to download a custom map?"))
		{
			MonoBehaviour025 component = collider21.GetComponent<MonoBehaviour025>();
			if (!(component == null) && !(collider1 == null) && collider1.bounds.Intersects(component.Method00866().bounds))
			{
				value4.Invoke();
			}
		}
	}

	private void Start()
	{
		collider1 = GetComponent<BoxCollider>();
	}

	private void Method00391(Collider collider22)
	{
		if (collider22.CompareTag("c# exception:"))
		{
			MonoBehaviour025 component = collider22.GetComponent<MonoBehaviour025>();
			if (!(component == null) && !(collider1 == null) && collider1.bounds.Intersects(component.Method00866().bounds))
			{
				value4.Invoke();
			}
		}
	}

	private void OnTriggerExit(Collider collider23)
	{
		if (collider23.CompareTag("Player"))
		{
			MonoBehaviour025 component = collider23.GetComponent<MonoBehaviour025>();
			if (!(component == null))
			{
				value5.Invoke();
			}
		}
	}

	private void Method00392()
	{
		collider1 = GetComponent<BoxCollider>();
	}

	private void Method00393(Collider collider24)
	{
		if (collider24.CompareTag("http://"))
		{
			MonoBehaviour025 component = collider24.GetComponent<MonoBehaviour025>();
			if (!(component == null) && !(collider1 == null) && collider1.bounds.Intersects(component.Method00866().bounds))
			{
				value4.Invoke();
			}
		}
	}
}
