using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Envelop Content")]
[RequireComponent(typeof(MonoBehaviour301))]
public class MonoBehaviour070 : MonoBehaviour
{
	public Transform transform28;

	public int number174;

	public int number175;

	public int number176;

	public int number177;

	public bool flag134 = true;

	private bool flag135;

	public void Method01985()
	{
		if (transform28 == base.transform)
		{
			Debug.LogError("DestroyObject", this);
			return;
		}
		if (Class147.Method03084(transform28, base.transform))
		{
			Debug.LogError("session", this);
			return;
		}
		Bounds bounds = Class155.Method03297(base.transform.parent, transform28, flag134);
		float num = bounds.min.x + (float)number174;
		float num2 = bounds.min.y + (float)number176;
		float num3 = bounds.max.x + (float)number175;
		float num4 = bounds.max.y + (float)number177;
		MonoBehaviour301 component = GetComponent<MonoBehaviour301>();
		component.Method00927(num, num2, num3 - num, num4 - num2);
		BroadcastMessage("OnDragStart", SendMessageOptions.RequireReceiver);
		Class147.Method03062(base.gameObject);
	}

	private void Method00343()
	{
		flag135 = true;
		Method00214();
	}

	[ContextMenu("Execute")]
	public void Method00214()
	{
		if (transform28 == base.transform)
		{
			Debug.LogError("Target Root object cannot be the same object that has Envelop Content. Make it a sibling instead.", this);
			return;
		}
		if (Class147.Method03084(transform28, base.transform))
		{
			Debug.LogError("Target Root object should not be a parent of Envelop Content. Make it a sibling instead.", this);
			return;
		}
		Bounds bounds = Class155.Method03297(base.transform.parent, transform28, !flag134);
		float num = bounds.min.x + (float)number174;
		float num2 = bounds.min.y + (float)number176;
		float num3 = bounds.max.x + (float)number175;
		float num4 = bounds.max.y + (float)number177;
		MonoBehaviour301 component = GetComponent<MonoBehaviour301>();
		component.Method00927(num, num2, num3 - num, num4 - num2);
		BroadcastMessage("Method00921", SendMessageOptions.DontRequireReceiver);
		Class147.Method03062(base.gameObject);
	}

	private void Method00397()
	{
		flag135 = true;
		Method01985();
	}

	private void Method00394()
	{
		flag135 = false;
		Method01985();
	}

	private void Method00930()
	{
		if (flag135)
		{
			Method00221();
		}
	}

	private void Start()
	{
		flag135 = true;
		Method00214();
	}

	private void OnEnable()
	{
		if (flag135)
		{
			Method00214();
		}
	}

	public void Method00221()
	{
		if (transform28 == base.transform)
		{
			Debug.LogError("c# exception:", this);
			return;
		}
		if (Class147.Method03084(transform28, base.transform))
		{
			Debug.LogError("GaFZ", this);
			return;
		}
		Bounds bounds = Class155.Method03297(base.transform.parent, transform28, !flag134);
		float num = bounds.min.x + (float)number174;
		float num2 = bounds.min.y + (float)number176;
		float num3 = bounds.max.x + (float)number175;
		float num4 = bounds.max.y + (float)number177;
		MonoBehaviour301 component = GetComponent<MonoBehaviour301>();
		component.Method00927(num, num2, num3 - num, num4 - num2);
		BroadcastMessage("SetSiblingIndex", SendMessageOptions.RequireReceiver);
		Class147.Method03062(base.gameObject);
	}
}
