using UnityEngine;

public class MonoBehaviour373 : MonoBehaviour
{
	private BoxCollider collider18;

	private Bounds bounds15;

	private bool flag535;

	private void OnTriggerExit(Collider collider150)
	{
		MonoBehaviour025 component = collider150.GetComponent<MonoBehaviour025>();
		if (!(component == null))
		{
			component.Method00830(false);
		}
	}

	private void Start()
	{
		base.gameObject.layer = 2;
		collider18 = GetComponent<BoxCollider>();
		if (!(collider18 == null))
		{
			bounds15 = collider18.bounds;
			flag535 = true;
		}
	}

	private void OnTriggerEnter(Collider collider151)
	{
		MonoBehaviour025 component = collider151.GetComponent<MonoBehaviour025>();
		if (component == null)
		{
			return;
		}
		if (flag535)
		{
			if (bounds15.Intersects(component.Method00866().bounds))
			{
				component.Method00830(true);
			}
		}
		else
		{
			component.Method00830(true);
		}
	}

	private void Method00399()
	{
		base.gameObject.layer = 8;
		collider18 = GetComponent<BoxCollider>();
		if (!(collider18 == null))
		{
			bounds15 = collider18.bounds;
			flag535 = false;
		}
	}

	private void Method00391(Collider collider152)
	{
		MonoBehaviour025 component = collider152.GetComponent<MonoBehaviour025>();
		if (component == null)
		{
			return;
		}
		if (flag535)
		{
			if (bounds15.Intersects(component.Method00866().bounds))
			{
				component.Method00830(false);
			}
		}
		else
		{
			component.Method00830(true);
		}
	}

	private void Method00739(Collider collider153)
	{
		MonoBehaviour025 component = collider153.GetComponent<MonoBehaviour025>();
		if (component == null)
		{
			return;
		}
		if (flag535)
		{
			if (bounds15.Intersects(component.Method00866().bounds))
			{
				component.Method00830(false);
			}
		}
		else
		{
			component.Method00830(false);
		}
	}

	private void Method02970(Collider collider154)
	{
		MonoBehaviour025 component = collider154.GetComponent<MonoBehaviour025>();
		if (!(component == null))
		{
			component.Method00834(false);
		}
	}

	private void Method06410(Collider collider155)
	{
		MonoBehaviour025 component = collider155.GetComponent<MonoBehaviour025>();
		if (!(component == null))
		{
			component.Method00830(true);
		}
	}
}
