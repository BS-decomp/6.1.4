using System;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Anchor")]
public class MonoBehaviour304 : MonoBehaviour
{
	[Attribute007]
	public enum Enum076
	{
		BottomLeft = 0,
		Left = 1,
		TopLeft = 2,
		Top = 3,
		TopRight = 4,
		Right = 5,
		BottomRight = 6,
		Bottom = 7,
		Center = 8
	}

	public Camera camera19;

	public GameObject gameObject111;

	public Enum076 enum076_1 = Enum076.Center;

	public bool flag419 = true;

	public Vector2 vector2_35 = Vector2.zero;

	public Vector2 vector2_36 = Vector2.zero;

	[HideInInspector]
	[SerializeField]
	private MonoBehaviour301 widgetContainer;

	private Transform transform113;

	private Animation animation4;

	private Rect rect11 = default(Rect);

	private MonoBehaviour242 monoBehaviour242_4;

	private bool flag420;

	private void Method01209()
	{
		transform113 = base.transform;
		animation4 = (Animation)base.GetComponent<Animation>();
		MonoBehaviour319.delegate067_1 = (MonoBehaviour319.Delegate067)Delegate.Combine(MonoBehaviour319.delegate067_1, new MonoBehaviour319.Delegate067(Method05506));
	}

	private void Start()
	{
		if (gameObject111 == null && widgetContainer != null)
		{
			gameObject111 = widgetContainer.gameObject;
			widgetContainer = null;
		}
		monoBehaviour242_4 = Class147.Method03080<MonoBehaviour242>(base.gameObject);
		if (camera19 == null)
		{
			camera19 = Class147.Method03060(base.gameObject.layer);
		}
		Update();
		flag420 = true;
	}

	private void Method05506()
	{
		if (flag420 && flag419)
		{
			Update();
		}
	}

	private void Method00724()
	{
		MonoBehaviour319.delegate067_1 = (MonoBehaviour319.Delegate067)Delegate.Remove(MonoBehaviour319.delegate067_1, new MonoBehaviour319.Delegate067(Method05507));
	}

	private void OnEnable()
	{
		transform113 = base.transform;
		animation4 = (Animation)base.GetComponent<Animation>();
		MonoBehaviour319.delegate067_1 = (MonoBehaviour319.Delegate067)Delegate.Combine(MonoBehaviour319.delegate067_1, new MonoBehaviour319.Delegate067(Method05506));
	}

	private void Method00723()
	{
		MonoBehaviour319.delegate067_1 = (MonoBehaviour319.Delegate067)Delegate.Remove(MonoBehaviour319.delegate067_1, new MonoBehaviour319.Delegate067(Method05506));
	}

	private void Method00718()
	{
		MonoBehaviour319.delegate067_1 = (MonoBehaviour319.Delegate067)Delegate.Remove(MonoBehaviour319.delegate067_1, new MonoBehaviour319.Delegate067(Method05507));
	}

	private void Method02171()
	{
		MonoBehaviour319.delegate067_1 = (MonoBehaviour319.Delegate067)Delegate.Remove(MonoBehaviour319.delegate067_1, new MonoBehaviour319.Delegate067(Method05507));
	}

	private void Update()
	{
		if ((animation4 != null && animation4.enabled && animation4.isPlaying) || transform113 == null)
		{
			return;
		}
		bool flag = false;
		MonoBehaviour301 monoBehaviour301_58 = ((!(gameObject111 == null)) ? gameObject111.GetComponent<MonoBehaviour301>() : null);
		MonoBehaviour416 monoBehaviour416_42 = ((!(gameObject111 == null) || !(monoBehaviour301_58 == null)) ? gameObject111.GetComponent<MonoBehaviour416>() : null);
		if (monoBehaviour301_58 != null)
		{
			Bounds bounds = monoBehaviour301_58.Method05448(gameObject111.transform.parent);
			rect11.x = bounds.min.x;
			rect11.y = bounds.min.y;
			rect11.width = bounds.size.x;
			rect11.height = bounds.size.y;
		}
		else if (monoBehaviour416_42 != null)
		{
			if (monoBehaviour416_42.Method07042() == MonoBehaviour093.Enum021.None)
			{
				float num = ((!(monoBehaviour242_4 != null)) ? 0.5f : ((float)monoBehaviour242_4.Method04648() / (float)Screen.height * 0.5f));
				rect11.xMin = (float)(-Screen.width) * num;
				rect11.yMin = (float)(-Screen.height) * num;
				rect11.xMax = 0f - rect11.xMin;
				rect11.yMax = 0f - rect11.yMin;
			}
			else
			{
				Vector4 vector = monoBehaviour416_42.Method07069();
				rect11.x = vector.x - vector.z * 0.5f;
				rect11.y = vector.y - vector.w * 0.5f;
				rect11.width = vector.z;
				rect11.height = vector.w;
			}
		}
		else if (gameObject111 != null)
		{
			Transform parent = gameObject111.transform.parent;
			Bounds bounds2 = ((!(parent != null)) ? Class155.Method03297(gameObject111.transform) : Class155.Method03297(parent, gameObject111.transform));
			rect11.x = bounds2.min.x;
			rect11.y = bounds2.min.y;
			rect11.width = bounds2.size.x;
			rect11.height = bounds2.size.y;
		}
		else
		{
			if (!(camera19 != null))
			{
				return;
			}
			flag = true;
			rect11 = camera19.pixelRect;
		}
		float x = (rect11.xMin + rect11.xMax) * 0.5f;
		float y = (rect11.yMin + rect11.yMax) * 0.5f;
		Vector3 vector2 = new Vector3(x, y, 0f);
		if (enum076_1 != Enum076.Center)
		{
			if (enum076_1 == Enum076.Right || enum076_1 == Enum076.TopRight || enum076_1 == Enum076.BottomRight)
			{
				vector2.x = rect11.xMax;
			}
			else if (enum076_1 == Enum076.Top || enum076_1 == Enum076.Center || enum076_1 == Enum076.Bottom)
			{
				vector2.x = x;
			}
			else
			{
				vector2.x = rect11.xMin;
			}
			if (enum076_1 == Enum076.Top || enum076_1 == Enum076.TopRight || enum076_1 == Enum076.TopLeft)
			{
				vector2.y = rect11.yMax;
			}
			else if (enum076_1 == Enum076.Left || enum076_1 == Enum076.Center || enum076_1 == Enum076.Right)
			{
				vector2.y = y;
			}
			else
			{
				vector2.y = rect11.yMin;
			}
		}
		float width = rect11.width;
		float height = rect11.height;
		vector2.x += vector2_36.x + vector2_35.x * width;
		vector2.y += vector2_36.y + vector2_35.y * height;
		if (flag)
		{
			if (camera19.orthographic)
			{
				vector2.x = Mathf.Round(vector2.x);
				vector2.y = Mathf.Round(vector2.y);
			}
			vector2.z = camera19.WorldToScreenPoint(transform113.position).z;
			vector2 = camera19.ScreenToWorldPoint(vector2);
		}
		else
		{
			vector2.x = Mathf.Round(vector2.x);
			vector2.y = Mathf.Round(vector2.y);
			if (monoBehaviour416_42 != null)
			{
				vector2 = monoBehaviour416_42.Method00902().TransformPoint(vector2);
			}
			else if (gameObject111 != null)
			{
				Transform parent2 = gameObject111.transform.parent;
				if (parent2 != null)
				{
					vector2 = parent2.TransformPoint(vector2);
				}
			}
			vector2.z = transform113.position.z;
		}
		if (flag && camera19.orthographic && transform113.parent != null)
		{
			vector2 = transform113.parent.InverseTransformPoint(vector2);
			vector2.x = Mathf.RoundToInt(vector2.x);
			vector2.y = Mathf.RoundToInt(vector2.y);
			if (transform113.localPosition != vector2)
			{
				transform113.localPosition = vector2;
			}
		}
		else if (transform113.position != vector2)
		{
			transform113.position = vector2;
		}
		if (flag419 && Application.isPlaying)
		{
			base.enabled = false;
		}
	}

	private void OnDisable()
	{
		MonoBehaviour319.delegate067_1 = (MonoBehaviour319.Delegate067)Delegate.Remove(MonoBehaviour319.delegate067_1, new MonoBehaviour319.Delegate067(Method05506));
	}

	private void Method00931()
	{
		transform113 = base.transform;
		animation4 = (Animation)base.GetComponent<Animation>();
		MonoBehaviour319.delegate067_1 = (MonoBehaviour319.Delegate067)Delegate.Combine(MonoBehaviour319.delegate067_1, new MonoBehaviour319.Delegate067(Method05506));
	}

	private void Method05507()
	{
		if (flag420 && flag419)
		{
			Update();
		}
	}
}
