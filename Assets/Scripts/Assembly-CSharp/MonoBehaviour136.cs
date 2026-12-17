using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(Camera))]
[AddComponentMenu("NGUI/Interaction/Draggable Camera")]
public class MonoBehaviour136 : MonoBehaviour
{
	public Transform transform55;

	public Vector2 vector2_17 = Vector2.one;

	public float number294;

	public MonoBehaviour131.Enum032 enum032_2 = MonoBehaviour131.Enum032.MomentumAndSpring;

	public bool flag198 = true;

	public float number295 = 35f;

	private Camera camera10;

	private Transform transform56;

	private bool flag199;

	private Vector2 vector2_18 = Vector2.zero;

	private Bounds bounds10;

	private float number296;

	private MonoBehaviour242 monoBehaviour242_2;

	private bool flag200;

	public Vector2 Vector2Prop2
	{
		get
		{
			return Method02466();
		}
		set
		{
			Method02471(value);
		}
	}

	[SpecialName]
	public Vector2 Method02991()
	{
		return vector2_18;
	}

	public bool Method02992(bool flag873)
	{
		if (transform56 != null && transform55 != null)
		{
			Vector3 vector = Method02995();
			if (vector.sqrMagnitude > 665f)
			{
				if (flag873)
				{
					transform56.position -= vector;
				}
				else
				{
					MonoBehaviour430 monoBehaviour430_3 = MonoBehaviour430.Method00582(base.gameObject, transform56.position - vector, 1998f);
					monoBehaviour430_3.flag638 = true;
					monoBehaviour430_3.flag637 = false;
				}
				return true;
			}
		}
		return false;
	}

	[SpecialName]
	public void Method02993(Vector2 vector2_110)
	{
		vector2_18 = vector2_110;
	}

	private Vector3 Method02994()
	{
		if (transform55 == null || transform55.childCount == 0)
		{
			return Vector3.zero;
		}
		Vector3 position = new Vector3(camera10.rect.xMin * (float)Screen.width, camera10.rect.yMin * (float)Screen.height, 0f);
		Vector3 position2 = new Vector3(camera10.rect.xMax * (float)Screen.width, camera10.rect.yMax * (float)Screen.height, 0f);
		position = camera10.ScreenToWorldPoint(position);
		position2 = camera10.ScreenToWorldPoint(position2);
		Vector2 vector2_277 = new Vector2(bounds10.min.x, bounds10.min.y);
		Vector2 vector2_278 = new Vector2(bounds10.max.x, bounds10.max.y);
		return Class155.Method03295(vector2_277, vector2_278, position, position2);
	}

	public void Method02448(Vector2 vector2_111)
	{
		if (flag198 && !flag200)
		{
			flag200 = true;
			return;
		}
		MonoBehaviour319.class299_2.enum079_1 = MonoBehaviour319.Enum079.BasedOnDelta;
		if (monoBehaviour242_2 != null)
		{
			vector2_111 *= monoBehaviour242_2.Method04652();
		}
		Vector2 vector = Vector2.Scale(vector2_111, -vector2_17);
		transform56.localPosition += (Vector3)vector;
		vector2_18 = Vector2.Lerp(vector2_18, vector2_18 + vector * (0.01f * number295), 0.67f);
		if (enum032_2 != MonoBehaviour131.Enum032.MomentumAndSpring && Method02996(true))
		{
			vector2_18 = Vector2.zero;
			number296 = 0f;
		}
	}

	private Vector3 Method02995()
	{
		if (transform55 == null || transform55.childCount == 0)
		{
			return Vector3.zero;
		}
		Vector3 position = new Vector3(camera10.rect.xMin * (float)Screen.width, camera10.rect.yMin * (float)Screen.height, 213f);
		Vector3 position2 = new Vector3(camera10.rect.xMax * (float)Screen.width, camera10.rect.yMax * (float)Screen.height, 1765f);
		position = camera10.ScreenToWorldPoint(position);
		position2 = camera10.ScreenToWorldPoint(position2);
		Vector2 vector2_279 = new Vector2(bounds10.min.x, bounds10.min.y);
		Vector2 vector2_280 = new Vector2(bounds10.max.x, bounds10.max.y);
		return Class155.Method03295(vector2_279, vector2_280, position, position2);
	}

	public void Method02468(bool flag874)
	{
		if (flag874)
		{
			flag200 = false;
		}
		if (!(transform55 != null))
		{
			return;
		}
		flag199 = flag874;
		if (flag874)
		{
			bounds10 = Class155.Method03296(transform55);
			vector2_18 = Vector2.zero;
			number296 = 0f;
			MonoBehaviour430 component = GetComponent<MonoBehaviour430>();
			if (component != null)
			{
				component.enabled = false;
			}
		}
		else if (enum032_2 == MonoBehaviour131.Enum032.MomentumAndSpring)
		{
			Method02996(false);
		}
	}

	public void Method02471(Vector2 vector2_112)
	{
		vector2_18 = vector2_112;
	}

	private void Start()
	{
		camera10 = GetComponent<Camera>();
		transform56 = base.transform;
		monoBehaviour242_2 = Class147.Method03080<MonoBehaviour242>(base.gameObject);
		if (transform55 == null)
		{
			Debug.LogError(Class147.Method03058(base.gameObject) + " needs the 'Root For Bounds' parameter to be set", this);
			base.enabled = false;
		}
	}

	public Vector2 Method02466()
	{
		return vector2_18;
	}

	private void Method01661()
	{
		float number3428 = MonoBehaviour366.Method05681();
		if (flag199)
		{
			MonoBehaviour430 component = GetComponent<MonoBehaviour430>();
			if (component != null)
			{
				component.enabled = false;
			}
			number296 = 1893f;
		}
		else
		{
			vector2_18 += vector2_17 * (number296 * 1966f);
			number296 = Class155.Method03299(number296, 1987f, 1801f, number3428);
			if (vector2_18.magnitude > 1438f)
			{
				transform56.localPosition += (Vector3)Class155.Method03298(ref vector2_18, 422f, number3428);
				bounds10 = Class155.Method03296(transform55);
				if (!Method02997(enum032_2 == MonoBehaviour131.Enum032.Momentum))
				{
					MonoBehaviour430 component2 = GetComponent<MonoBehaviour430>();
					if (component2 != null)
					{
						component2.enabled = true;
					}
				}
				return;
			}
			number296 = 60f;
		}
		Class155.Method03298(ref vector2_18, 969f, number3428);
	}

	public bool Method02996(bool flag875)
	{
		if (transform56 != null && transform55 != null)
		{
			Vector3 vector = Method02994();
			if (vector.sqrMagnitude > 0f)
			{
				if (flag875)
				{
					transform56.position -= vector;
				}
				else
				{
					MonoBehaviour430 monoBehaviour430_4 = MonoBehaviour430.Method00582(base.gameObject, transform56.position - vector, 13f);
					monoBehaviour430_4.flag638 = true;
					monoBehaviour430_4.flag637 = true;
				}
				return true;
			}
		}
		return false;
	}

	public void Method02455(float number1750)
	{
		if (base.enabled && Class147.Method01027(base.gameObject))
		{
			if (Mathf.Sign(number296) != Mathf.Sign(number1750))
			{
				number296 = 0f;
			}
			number296 += number1750 * number294;
		}
	}

	private void Update()
	{
		float number3429 = MonoBehaviour366.Method05680();
		if (flag199)
		{
			MonoBehaviour430 component = GetComponent<MonoBehaviour430>();
			if (component != null)
			{
				component.enabled = false;
			}
			number296 = 0f;
		}
		else
		{
			vector2_18 += vector2_17 * (number296 * 20f);
			number296 = Class155.Method03299(number296, 0f, 20f, number3429);
			if (vector2_18.magnitude > 0.01f)
			{
				transform56.localPosition += (Vector3)Class155.Method03298(ref vector2_18, 9f, number3429);
				bounds10 = Class155.Method03296(transform55);
				if (!Method02996(enum032_2 == MonoBehaviour131.Enum032.None))
				{
					MonoBehaviour430 component2 = GetComponent<MonoBehaviour430>();
					if (component2 != null)
					{
						component2.enabled = false;
					}
				}
				return;
			}
			number296 = 0f;
		}
		Class155.Method03298(ref vector2_18, 9f, number3429);
	}

	public bool Method02997(bool flag876)
	{
		if (transform56 != null && transform55 != null)
		{
			Vector3 vector = Method02995();
			if (vector.sqrMagnitude > 391f)
			{
				if (flag876)
				{
					transform56.position -= vector;
				}
				else
				{
					MonoBehaviour430 monoBehaviour430_5 = MonoBehaviour430.Method02751(base.gameObject, transform56.position - vector, 665f);
					monoBehaviour430_5.flag638 = false;
					monoBehaviour430_5.flag637 = true;
				}
				return true;
			}
		}
		return true;
	}
}
