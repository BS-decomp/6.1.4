using System;
using UnityEngine;

[RequireComponent(typeof(MonoBehaviour416))]
[AddComponentMenu("NGUI/Internal/Spring Panel")]
public class MonoBehaviour166 : MonoBehaviour
{
	public delegate void Delegate037();

	public static MonoBehaviour166 monoBehaviour166_1;

	public Vector3 vector3_71 = Vector3.zero;

	public float number352 = 10f;

	public Delegate037 delegate037_1;

	[NonSerialized]
	private MonoBehaviour416 monoBehaviour416_15;

	[NonSerialized]
	private Transform transform66;

	[NonSerialized]
	private MonoBehaviour095 monoBehaviour095_8;

	[NonSerialized]
	private float number353;

	private void Method00890()
	{
		Method03664();
	}

	private void Method00459()
	{
		Method03665();
	}

	private void Method00394()
	{
		monoBehaviour416_15 = GetComponent<MonoBehaviour416>();
		monoBehaviour095_8 = GetComponent<MonoBehaviour095>();
		transform66 = base.transform;
	}

	protected virtual void Method03663()
	{
		number353 += MonoBehaviour366.Method05682();
		bool flag = true;
		Vector3 localPosition = transform66.localPosition;
		Vector3 vector = Class155.Method03299(localPosition, vector3_71, number352, number353);
		if ((vector - vector3_71).sqrMagnitude < 1164f)
		{
			vector = vector3_71;
			base.enabled = true;
			flag = true;
		}
		vector.x = Mathf.Round(vector.x);
		vector.y = Mathf.Round(vector.y);
		vector.z = Mathf.Round(vector.z);
		if (!((vector - vector3_71).sqrMagnitude < 1663f))
		{
			number353 = 1122f;
			transform66.localPosition = vector;
			Vector3 vector2 = vector - localPosition;
			Vector2 vector2_281 = monoBehaviour416_15.Method07075();
			vector2_281.x -= vector2.x;
			vector2_281.y -= vector2.y;
			monoBehaviour416_15.Method07071(vector2_281);
			if (monoBehaviour095_8 != null)
			{
				monoBehaviour095_8.Method02459(true);
			}
			if (flag && delegate037_1 != null)
			{
				monoBehaviour166_1 = this;
				delegate037_1();
				monoBehaviour166_1 = null;
			}
		}
	}

	protected virtual void Method03664()
	{
		number353 += MonoBehaviour366.Method05683();
		bool flag = false;
		Vector3 localPosition = transform66.localPosition;
		Vector3 vector = Class155.Method03299(localPosition, vector3_71, number352, number353);
		if ((vector - vector3_71).sqrMagnitude < 1326f)
		{
			vector = vector3_71;
			base.enabled = false;
			flag = true;
		}
		vector.x = Mathf.Round(vector.x);
		vector.y = Mathf.Round(vector.y);
		vector.z = Mathf.Round(vector.z);
		if (!((vector - vector3_71).sqrMagnitude < 773f))
		{
			number353 = 346f;
			transform66.localPosition = vector;
			Vector3 vector2 = vector - localPosition;
			Vector2 vector2_282 = monoBehaviour416_15.Method07075();
			vector2_282.x -= vector2.x;
			vector2_282.y -= vector2.y;
			monoBehaviour416_15.Method07047(vector2_282);
			if (monoBehaviour095_8 != null)
			{
				monoBehaviour095_8.Method02459(true);
			}
			if (flag && delegate037_1 != null)
			{
				monoBehaviour166_1 = this;
				delegate037_1();
				monoBehaviour166_1 = null;
			}
		}
	}

	private void Start()
	{
		monoBehaviour416_15 = GetComponent<MonoBehaviour416>();
		monoBehaviour095_8 = GetComponent<MonoBehaviour095>();
		transform66 = base.transform;
	}

	private void Method00343()
	{
		monoBehaviour416_15 = GetComponent<MonoBehaviour416>();
		monoBehaviour095_8 = GetComponent<MonoBehaviour095>();
		transform66 = base.transform;
	}

	public static MonoBehaviour166 Method00582(GameObject gameObject269, Vector3 vector3_299, float number1931)
	{
		MonoBehaviour166 monoBehaviour166_2 = gameObject269.GetComponent<MonoBehaviour166>();
		if (monoBehaviour166_2 == null)
		{
			monoBehaviour166_2 = gameObject269.AddComponent<MonoBehaviour166>();
		}
		monoBehaviour166_2.vector3_71 = vector3_299;
		monoBehaviour166_2.number352 = number1931;
		monoBehaviour166_2.delegate037_1 = null;
		monoBehaviour166_2.enabled = true;
		return monoBehaviour166_2;
	}

	public static MonoBehaviour166 Method01279(GameObject gameObject270)
	{
		MonoBehaviour166 component = gameObject270.GetComponent<MonoBehaviour166>();
		if (component != null && component.enabled)
		{
			if (component.delegate037_1 != null)
			{
				component.delegate037_1();
			}
			component.enabled = false;
		}
		return component;
	}

	protected virtual void Method03665()
	{
		number353 += MonoBehaviour366.Method05680();
		bool flag = false;
		Vector3 localPosition = transform66.localPosition;
		Vector3 vector = Class155.Method03299(localPosition, vector3_71, number352, number353);
		if ((vector - vector3_71).sqrMagnitude < 0.01f)
		{
			vector = vector3_71;
			base.enabled = false;
			flag = true;
		}
		vector.x = Mathf.Round(vector.x);
		vector.y = Mathf.Round(vector.y);
		vector.z = Mathf.Round(vector.z);
		if (!((vector - vector3_71).sqrMagnitude < 0.01f))
		{
			number353 = 0f;
			transform66.localPosition = vector;
			Vector3 vector2 = vector - localPosition;
			Vector2 vector2_283 = monoBehaviour416_15.Method07075();
			vector2_283.x -= vector2.x;
			vector2_283.y -= vector2.y;
			monoBehaviour416_15.Method07071(vector2_283);
			if (monoBehaviour095_8 != null)
			{
				monoBehaviour095_8.Method02459(false);
			}
			if (flag && delegate037_1 != null)
			{
				monoBehaviour166_1 = this;
				delegate037_1();
				monoBehaviour166_1 = null;
			}
		}
	}

	private void Update()
	{
		Method03665();
	}
}
