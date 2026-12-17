using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Button Scale")]
public class MonoBehaviour111 : MonoBehaviour
{
	public Transform transform47;

	public Vector3 vector3_49 = new Vector3(1.1f, 1.1f, 1.1f);

	public Vector3 vector3_50 = new Vector3(1.05f, 1.05f, 1.05f);

	public float number262 = 0.2f;

	private Vector3 vector3_51;

	private bool flag183;

	private void Method00718()
	{
		if (flag183 && transform47 != null)
		{
			MonoBehaviour108 component = transform47.GetComponent<MonoBehaviour108>();
			if (component != null)
			{
				component.Method00577(vector3_51);
				component.enabled = true;
			}
		}
	}

	private void Method00675(bool flag837)
	{
		if (base.enabled)
		{
			if (!flag183)
			{
				Start();
			}
			MonoBehaviour108.Method00582(transform47.gameObject, number262, flag837 ? Vector3.Scale(vector3_51, vector3_50) : ((!MonoBehaviour319.Method05700(base.gameObject)) ? vector3_51 : Vector3.Scale(vector3_51, vector3_49))).enum093_1 = MonoBehaviour397.Enum093.EaseInOut;
		}
	}

	private void Method00888()
	{
		if (!flag183)
		{
			flag183 = false;
			if (transform47 == null)
			{
				transform47 = base.transform;
			}
			vector3_51 = transform47.localScale;
		}
	}

	private void Method02360(bool flag838)
	{
		if (base.enabled && (!flag838 || MonoBehaviour319.Method05733() == MonoBehaviour319.Enum078.Controller))
		{
			Method02362(flag838);
		}
	}

	private void Method02703(bool flag839)
	{
		if (base.enabled && (!flag839 || MonoBehaviour319.Method05733() == (MonoBehaviour319.Enum078)3))
		{
			Method02362(flag839);
		}
	}

	private void OnEnable()
	{
		if (flag183)
		{
			Method02362(MonoBehaviour319.Method05700(base.gameObject));
		}
	}

	private void Method02704(bool flag840)
	{
		if (base.enabled && (!flag840 || MonoBehaviour319.Method05733() == (MonoBehaviour319.Enum078)8))
		{
			Method02362(flag840);
		}
	}

	private void Method00345()
	{
		if (!flag183)
		{
			flag183 = true;
			if (transform47 == null)
			{
				transform47 = base.transform;
			}
			vector3_51 = transform47.localScale;
		}
	}

	private void Method02018(bool flag841)
	{
		if (base.enabled)
		{
			if (!flag183)
			{
				Method00345();
			}
			MonoBehaviour108.Method02691(transform47.gameObject, number262, flag841 ? Vector3.Scale(vector3_51, vector3_50) : ((!MonoBehaviour319.Method05700(base.gameObject)) ? vector3_51 : Vector3.Scale(vector3_51, vector3_49))).enum093_1 = (MonoBehaviour397.Enum093)7;
		}
	}

	private void Start()
	{
		if (!flag183)
		{
			flag183 = true;
			if (transform47 == null)
			{
				transform47 = base.transform;
			}
			vector3_51 = transform47.localScale;
		}
	}

	private void OnDisable()
	{
		if (flag183 && transform47 != null)
		{
			MonoBehaviour108 component = transform47.GetComponent<MonoBehaviour108>();
			if (component != null)
			{
				component.Method00577(vector3_51);
				component.enabled = false;
			}
		}
	}

	private void Method02362(bool flag842)
	{
		if (base.enabled)
		{
			if (!flag183)
			{
				Start();
			}
			MonoBehaviour108.Method00582(transform47.gameObject, number262, (!flag842) ? vector3_51 : Vector3.Scale(vector3_51, vector3_49)).enum093_1 = MonoBehaviour397.Enum093.EaseInOut;
		}
	}

	private void Method00932()
	{
		if (flag183)
		{
			Method02362(MonoBehaviour319.Method05700(base.gameObject));
		}
	}
}
