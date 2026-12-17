using System;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Button Offset")]
public class MonoBehaviour418 : MonoBehaviour
{
	public Transform transform134;

	public Vector3 vector3_166 = Vector3.zero;

	public Vector3 vector3_167 = new Vector3(2f, -2f);

	public float number907 = 0.2f;

	[NonSerialized]
	private Vector3 vector3_168;

	[NonSerialized]
	private bool flag614;

	[NonSerialized]
	private bool flag615;

	private void Method07091()
	{
		if (flag615)
		{
			MonoBehaviour348.Method00582(transform134.gameObject, number907, vector3_168).enum093_1 = MonoBehaviour397.Enum093.EaseInOut;
		}
	}

	private void Method02640()
	{
		if (flag615)
		{
			MonoBehaviour348.Method00582(transform134.gameObject, number907, vector3_168 + vector3_166).enum093_1 = MonoBehaviour397.Enum093.EaseInOut;
		}
	}

	private void OnDisable()
	{
		if (flag614 && transform134 != null)
		{
			MonoBehaviour348 component = transform134.GetComponent<MonoBehaviour348>();
			if (component != null)
			{
				component.Method00577(vector3_168);
				component.enabled = false;
			}
		}
	}

	private void Method02704(bool flag1403)
	{
		if (base.enabled && (!flag1403 || MonoBehaviour319.Method05733() == (MonoBehaviour319.Enum078)4))
		{
			Method02362(flag1403);
		}
	}

	private void Start()
	{
		if (!flag614)
		{
			flag614 = true;
			if (transform134 == null)
			{
				transform134 = base.transform;
			}
			vector3_168 = transform134.localPosition;
		}
	}

	private void Method02360(bool flag1404)
	{
		if (base.enabled && (!flag1404 || MonoBehaviour319.Method05733() == MonoBehaviour319.Enum078.Controller))
		{
			Method02362(flag1404);
		}
	}

	private void Method00675(bool flag1405)
	{
		flag615 = flag1405;
		if (base.enabled)
		{
			if (!flag614)
			{
				Start();
			}
			MonoBehaviour348.Method00582(transform134.gameObject, number907, flag1405 ? (vector3_168 + vector3_167) : ((!MonoBehaviour319.Method05700(base.gameObject)) ? vector3_168 : (vector3_168 + vector3_166))).enum093_1 = MonoBehaviour397.Enum093.EaseInOut;
		}
	}

	private void Method02362(bool flag1406)
	{
		if (base.enabled)
		{
			if (!flag614)
			{
				Start();
			}
			MonoBehaviour348.Method00582(transform134.gameObject, number907, (!flag1406) ? vector3_168 : (vector3_168 + vector3_166)).enum093_1 = MonoBehaviour397.Enum093.EaseInOut;
		}
	}

	private void Method02639()
	{
		if (flag615)
		{
			MonoBehaviour348.Method00582(transform134.gameObject, number907, vector3_168).enum093_1 = MonoBehaviour397.Enum093.EaseInOut;
		}
	}

	private void Method03751()
	{
		if (flag615)
		{
			MonoBehaviour348.Method00582(transform134.gameObject, number907, vector3_168).enum093_1 = MonoBehaviour397.Enum093.EaseIn;
		}
	}

	private void Method07092()
	{
		if (flag615)
		{
			MonoBehaviour348.Method00582(transform134.gameObject, number907, vector3_168 + vector3_166).enum093_1 = MonoBehaviour397.Enum093.EaseIn;
		}
	}

	private void Method07023(bool flag1407)
	{
		if (base.enabled && (!flag1407 || MonoBehaviour319.Method05733() == MonoBehaviour319.Enum078.Controller))
		{
			Method02362(flag1407);
		}
	}

	private void OnEnable()
	{
		if (flag614)
		{
			Method02362(MonoBehaviour319.Method05700(base.gameObject));
		}
	}
}
