using UnityEngine;

[AddComponentMenu("NGUI/Tween/Spring Position")]
public class MonoBehaviour430 : MonoBehaviour
{
	public delegate void Delegate097();

	public static MonoBehaviour430 monoBehaviour430_1;

	public Vector3 vector3_171 = Vector3.zero;

	public float number951 = 10f;

	public bool flag637;

	public bool flag638;

	public bool flag639;

	public Delegate097 delegate097_1;

	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver;

	[SerializeField]
	[HideInInspector]
	public string callWhenFinished;

	private Transform transform136;

	private float number952;

	private MonoBehaviour095 monoBehaviour095_12;

	private void Method07486()
	{
		monoBehaviour430_1 = this;
		if (delegate097_1 != null)
		{
			delegate097_1();
		}
		if (eventReceiver != null && !string.IsNullOrEmpty(callWhenFinished))
		{
			eventReceiver.SendMessage(callWhenFinished, this, SendMessageOptions.DontRequireReceiver);
		}
		monoBehaviour430_1 = null;
	}

	private void Method00345()
	{
		transform136 = base.transform;
		if (flag639)
		{
			monoBehaviour095_12 = Class147.Method03080<MonoBehaviour095>(base.gameObject);
		}
	}

	private void Method07487()
	{
		monoBehaviour430_1 = this;
		if (delegate097_1 != null)
		{
			delegate097_1();
		}
		if (eventReceiver != null && !string.IsNullOrEmpty(callWhenFinished))
		{
			eventReceiver.SendMessage(callWhenFinished, this, SendMessageOptions.RequireReceiver);
		}
		monoBehaviour430_1 = null;
	}

	private void Update()
	{
		float number3622 = ((!flag638) ? Time.deltaTime : MonoBehaviour366.Method05680());
		if (flag637)
		{
			if (number952 == 0f)
			{
				number952 = (vector3_171 - transform136.position).sqrMagnitude * 0.001f;
			}
			transform136.position = Class155.Method03299(transform136.position, vector3_171, number951, number3622);
			if (number952 >= (vector3_171 - transform136.position).sqrMagnitude)
			{
				transform136.position = vector3_171;
				Method07488();
				base.enabled = false;
			}
		}
		else
		{
			if (number952 == 0f)
			{
				number952 = (vector3_171 - transform136.localPosition).sqrMagnitude * 1E-05f;
			}
			transform136.localPosition = Class155.Method03299(transform136.localPosition, vector3_171, number951, number3622);
			if (number952 >= (vector3_171 - transform136.localPosition).sqrMagnitude)
			{
				transform136.localPosition = vector3_171;
				Method07488();
				base.enabled = false;
			}
		}
		if (monoBehaviour095_12 != null)
		{
			monoBehaviour095_12.Method02459(true);
		}
	}

	public static MonoBehaviour430 Method02751(GameObject gameObject419, Vector3 vector3_463, float number3133)
	{
		MonoBehaviour430 monoBehaviour430_7 = gameObject419.GetComponent<MonoBehaviour430>();
		if (monoBehaviour430_7 == null)
		{
			monoBehaviour430_7 = gameObject419.AddComponent<MonoBehaviour430>();
		}
		monoBehaviour430_7.vector3_171 = vector3_463;
		monoBehaviour430_7.number951 = number3133;
		monoBehaviour430_7.delegate097_1 = null;
		if (!monoBehaviour430_7.enabled)
		{
			monoBehaviour430_7.enabled = true;
		}
		return monoBehaviour430_7;
	}

	private void Method07488()
	{
		monoBehaviour430_1 = this;
		if (delegate097_1 != null)
		{
			delegate097_1();
		}
		if (eventReceiver != null && !string.IsNullOrEmpty(callWhenFinished))
		{
			eventReceiver.SendMessage(callWhenFinished, this, SendMessageOptions.DontRequireReceiver);
		}
		monoBehaviour430_1 = null;
	}

	public static MonoBehaviour430 Method02753(GameObject gameObject420, Vector3 vector3_464, float number3134)
	{
		MonoBehaviour430 monoBehaviour430_8 = gameObject420.GetComponent<MonoBehaviour430>();
		if (monoBehaviour430_8 == null)
		{
			monoBehaviour430_8 = gameObject420.AddComponent<MonoBehaviour430>();
		}
		monoBehaviour430_8.vector3_171 = vector3_464;
		monoBehaviour430_8.number951 = number3134;
		monoBehaviour430_8.delegate097_1 = null;
		if (!monoBehaviour430_8.enabled)
		{
			monoBehaviour430_8.enabled = true;
		}
		return monoBehaviour430_8;
	}

	private void Method00394()
	{
		transform136 = base.transform;
		if (flag639)
		{
			monoBehaviour095_12 = Class147.Method03080<MonoBehaviour095>(base.gameObject);
		}
	}

	public static MonoBehaviour430 Method00582(GameObject gameObject421, Vector3 vector3_465, float number3135)
	{
		MonoBehaviour430 monoBehaviour430_9 = gameObject421.GetComponent<MonoBehaviour430>();
		if (monoBehaviour430_9 == null)
		{
			monoBehaviour430_9 = gameObject421.AddComponent<MonoBehaviour430>();
		}
		monoBehaviour430_9.vector3_171 = vector3_465;
		monoBehaviour430_9.number951 = number3135;
		monoBehaviour430_9.delegate097_1 = null;
		if (!monoBehaviour430_9.enabled)
		{
			monoBehaviour430_9.enabled = true;
		}
		return monoBehaviour430_9;
	}

	private void Start()
	{
		transform136 = base.transform;
		if (flag639)
		{
			monoBehaviour095_12 = Class147.Method03080<MonoBehaviour095>(base.gameObject);
		}
	}
}
