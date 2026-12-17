using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Button Rotation")]
public class MonoBehaviour414 : MonoBehaviour
{
	public Transform transform133;

	public Vector3 vector3_164 = Vector3.zero;

	public Vector3 vector3_165 = Vector3.zero;

	public float number896 = 0.2f;

	private Quaternion rotation13;

	private bool flag596;

	private void Method02360(bool flag1384)
	{
		if (base.enabled && (!flag1384 || MonoBehaviour319.Method05733() == MonoBehaviour319.Enum078.Controller))
		{
			Method02362(flag1384);
		}
	}

	private void Method02362(bool flag1385)
	{
		if (base.enabled)
		{
			if (!flag596)
			{
				Start();
			}
			MonoBehaviour121.Method00582(transform133.gameObject, number896, (!flag1385) ? rotation13 : (rotation13 * Quaternion.Euler(vector3_164))).enum093_1 = MonoBehaviour397.Enum093.EaseInOut;
		}
	}

	private void Method00675(bool flag1386)
	{
		if (base.enabled)
		{
			if (!flag596)
			{
				Start();
			}
			MonoBehaviour121.Method00582(transform133.gameObject, number896, flag1386 ? (rotation13 * Quaternion.Euler(vector3_165)) : ((!MonoBehaviour319.Method05700(base.gameObject)) ? rotation13 : (rotation13 * Quaternion.Euler(vector3_164)))).enum093_1 = MonoBehaviour397.Enum093.EaseInOut;
		}
	}

	private void Method00394()
	{
		if (!flag596)
		{
			flag596 = true;
			if (transform133 == null)
			{
				transform133 = base.transform;
			}
			rotation13 = transform133.localRotation;
		}
	}

	private void Method00397()
	{
		if (!flag596)
		{
			flag596 = true;
			if (transform133 == null)
			{
				transform133 = base.transform;
			}
			rotation13 = transform133.localRotation;
		}
	}

	private void Method07023(bool flag1387)
	{
		if (base.enabled && (!flag1387 || MonoBehaviour319.Method05733() == (MonoBehaviour319.Enum078)4))
		{
			Method02362(flag1387);
		}
	}

	private void Start()
	{
		if (!flag596)
		{
			flag596 = true;
			if (transform133 == null)
			{
				transform133 = base.transform;
			}
			rotation13 = transform133.localRotation;
		}
	}

	private void Method00724()
	{
		if (flag596 && transform133 != null)
		{
			MonoBehaviour121 component = transform133.GetComponent<MonoBehaviour121>();
			if (component != null)
			{
				component.Method00204(rotation13);
				component.enabled = false;
			}
		}
	}

	private void Method00930()
	{
		if (flag596)
		{
			Method02362(MonoBehaviour319.Method05700(base.gameObject));
		}
	}

	private void OnDisable()
	{
		if (flag596 && transform133 != null)
		{
			MonoBehaviour121 component = transform133.GetComponent<MonoBehaviour121>();
			if (component != null)
			{
				component.Method00577(rotation13);
				component.enabled = false;
			}
		}
	}

	private void OnEnable()
	{
		if (flag596)
		{
			Method02362(MonoBehaviour319.Method05700(base.gameObject));
		}
	}
}
