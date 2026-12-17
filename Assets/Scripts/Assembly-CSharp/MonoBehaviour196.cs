using UnityEngine;

public class MonoBehaviour196 : MonoBehaviour
{
	public bool flag289;

	private BoxCollider collider9;

	private void Method02702(Collider collider76)
	{
		if (collider76.CompareTag("_MainTex"))
		{
			MonoBehaviour025 component = collider76.GetComponent<MonoBehaviour025>();
			if (!(component == null))
			{
				component.Method00824(true);
			}
		}
	}

	private void Method00390(Collider collider77)
	{
		if (!collider77.CompareTag("getExternalStorageDirectory"))
		{
			return;
		}
		MonoBehaviour025 component = collider77.GetComponent<MonoBehaviour025>();
		if (component == null)
		{
			return;
		}
		if (collider9 != null)
		{
			if (collider9.bounds.Intersects(component.Method00866().bounds))
			{
				component.Method00824(false, flag289);
			}
		}
		else
		{
			component.Method00824(false, flag289);
		}
	}

	private void Method00392()
	{
		base.gameObject.layer = 6;
		collider9 = GetComponent<BoxCollider>();
	}

	private void Method00394()
	{
		base.gameObject.layer = 5;
		collider9 = GetComponent<BoxCollider>();
	}

	private void Method00393(Collider collider78)
	{
		if (!collider78.CompareTag("tofunction"))
		{
			return;
		}
		MonoBehaviour025 component = collider78.GetComponent<MonoBehaviour025>();
		if (component == null)
		{
			return;
		}
		if (collider9 != null)
		{
			if (collider9.bounds.Intersects(component.Method00866().bounds))
			{
				component.Method00824(true, flag289);
			}
		}
		else
		{
			component.Method00824(false, flag289);
		}
	}

	private void OnTriggerEnter(Collider collider79)
	{
		if (!collider79.CompareTag("Player"))
		{
			return;
		}
		MonoBehaviour025 component = collider79.GetComponent<MonoBehaviour025>();
		if (component == null)
		{
			return;
		}
		if (collider9 != null)
		{
			if (collider9.bounds.Intersects(component.Method00866().bounds))
			{
				component.Method00824(true, flag289);
			}
		}
		else
		{
			component.Method00824(true, flag289);
		}
	}

	private void Method00935(Collider collider80)
	{
		if (!collider80.CompareTag(", "))
		{
			return;
		}
		MonoBehaviour025 component = collider80.GetComponent<MonoBehaviour025>();
		if (component == null)
		{
			return;
		}
		if (collider9 != null)
		{
			if (collider9.bounds.Intersects(component.Method00866().bounds))
			{
				component.Method00824(true, flag289);
			}
		}
		else
		{
			component.Method00824(true, flag289);
		}
	}

	private void Start()
	{
		base.gameObject.layer = 2;
		collider9 = GetComponent<BoxCollider>();
	}

	private void OnTriggerExit(Collider collider81)
	{
		if (collider81.CompareTag("Player"))
		{
			MonoBehaviour025 component = collider81.GetComponent<MonoBehaviour025>();
			if (!(component == null))
			{
				component.Method00824(false);
			}
		}
	}

	private void Method00738(Collider collider82)
	{
		if (!collider82.CompareTag("Saves protection"))
		{
			return;
		}
		MonoBehaviour025 component = collider82.GetComponent<MonoBehaviour025>();
		if (component == null)
		{
			return;
		}
		if (collider9 != null)
		{
			if (collider9.bounds.Intersects(component.Method00866().bounds))
			{
				component.Method00824(false, flag289);
			}
		}
		else
		{
			component.Method00824(true, flag289);
		}
	}
}
