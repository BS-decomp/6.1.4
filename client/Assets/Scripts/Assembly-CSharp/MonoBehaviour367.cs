using System;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Stretch")]
public class MonoBehaviour367 : MonoBehaviour
{
	[Attribute007]
	public enum Enum087
	{
		None = 0,
		Horizontal = 1,
		Vertical = 2,
		Both = 3,
		BasedOnHeight = 4,
		FillKeepingRatio = 5,
		FitInternalKeepingRatio = 6
	}

	public Camera camera25;

	public GameObject gameObject144;

	public Enum087 enum087_1;

	public bool flag524 = true;

	public Vector2 vector2_48 = Vector2.one;

	public Vector2 vector2_49 = Vector2.one;

	public Vector2 vector2_50 = Vector2.zero;

	[HideInInspector]
	[SerializeField]
	private MonoBehaviour301 widgetContainer;

	private Transform transform125;

	private MonoBehaviour301 monoBehaviour301_20;

	private MonoBehaviour183 monoBehaviour183_70;

	private MonoBehaviour416 monoBehaviour416_22;

	private MonoBehaviour242 monoBehaviour242_5;

	private Animation animation5;

	private Rect rect12;

	private bool flag525;

	private void Start()
	{
		if (gameObject144 == null && widgetContainer != null)
		{
			gameObject144 = widgetContainer.gameObject;
			widgetContainer = null;
		}
		if (camera25 == null)
		{
			camera25 = Class147.Method03060(base.gameObject.layer);
		}
		monoBehaviour242_5 = Class147.Method03080<MonoBehaviour242>(base.gameObject);
		Update();
		flag525 = true;
	}

	private void Method06332()
	{
		if (flag525 && flag524)
		{
			Update();
		}
	}

	private void Awake()
	{
		animation5 = (Animation)base.GetComponent<Animation>();
		rect12 = default(Rect);
		transform125 = base.transform;
		monoBehaviour301_20 = GetComponent<MonoBehaviour301>();
		monoBehaviour183_70 = GetComponent<MonoBehaviour183>();
		monoBehaviour416_22 = GetComponent<MonoBehaviour416>();
		MonoBehaviour319.delegate067_1 = (MonoBehaviour319.Delegate067)Delegate.Combine(MonoBehaviour319.delegate067_1, new MonoBehaviour319.Delegate067(Method05506));
	}

	private void OnDestroy()
	{
		MonoBehaviour319.delegate067_1 = (MonoBehaviour319.Delegate067)Delegate.Remove(MonoBehaviour319.delegate067_1, new MonoBehaviour319.Delegate067(Method05506));
	}

	private void Method00647()
	{
		animation5 = (Animation)base.GetComponent<Animation>();
		rect12 = default(Rect);
		transform125 = base.transform;
		monoBehaviour301_20 = GetComponent<MonoBehaviour301>();
		monoBehaviour183_70 = GetComponent<MonoBehaviour183>();
		monoBehaviour416_22 = GetComponent<MonoBehaviour416>();
		MonoBehaviour319.delegate067_1 = (MonoBehaviour319.Delegate067)Delegate.Combine(MonoBehaviour319.delegate067_1, new MonoBehaviour319.Delegate067(Method06332));
	}

	private void Method00709()
	{
		animation5 = (Animation)base.GetComponent<Animation>();
		rect12 = default(Rect);
		transform125 = base.transform;
		monoBehaviour301_20 = GetComponent<MonoBehaviour301>();
		monoBehaviour183_70 = GetComponent<MonoBehaviour183>();
		monoBehaviour416_22 = GetComponent<MonoBehaviour416>();
		MonoBehaviour319.delegate067_1 = (MonoBehaviour319.Delegate067)Delegate.Combine(MonoBehaviour319.delegate067_1, new MonoBehaviour319.Delegate067(Method06332));
	}

	private void Update()
	{
		if ((animation5 != null && animation5.isPlaying) || enum087_1 == Enum087.None)
		{
			return;
		}
		MonoBehaviour301 monoBehaviour301_60 = ((!(gameObject144 == null)) ? gameObject144.GetComponent<MonoBehaviour301>() : null);
		MonoBehaviour416 monoBehaviour416_53 = ((!(gameObject144 == null) || !(monoBehaviour301_60 == null)) ? gameObject144.GetComponent<MonoBehaviour416>() : null);
		float num = 1f;
		if (monoBehaviour301_60 != null)
		{
			Bounds bounds = monoBehaviour301_60.Method05448(base.transform.parent);
			rect12.x = bounds.min.x;
			rect12.y = bounds.min.y;
			rect12.width = bounds.size.x;
			rect12.height = bounds.size.y;
		}
		else if (monoBehaviour416_53 != null)
		{
			if (monoBehaviour416_53.Method07042() == MonoBehaviour093.Enum021.None)
			{
				float num2 = ((!(monoBehaviour242_5 != null)) ? 0.5f : ((float)monoBehaviour242_5.Method04648() / (float)Screen.height * 0.5f));
				rect12.xMin = (float)(-Screen.width) * num2;
				rect12.yMin = (float)(-Screen.height) * num2;
				rect12.xMax = 0f - rect12.xMin;
				rect12.yMax = 0f - rect12.yMin;
			}
			else
			{
				Vector4 vector = monoBehaviour416_53.Method07069();
				rect12.x = vector.x - vector.z * 0.5f;
				rect12.y = vector.y - vector.w * 0.5f;
				rect12.width = vector.z;
				rect12.height = vector.w;
			}
		}
		else if (gameObject144 != null)
		{
			Transform parent = base.transform.parent;
			Bounds bounds2 = ((!(parent != null)) ? Class155.Method03297(gameObject144.transform) : Class155.Method03297(parent, gameObject144.transform));
			rect12.x = bounds2.min.x;
			rect12.y = bounds2.min.y;
			rect12.width = bounds2.size.x;
			rect12.height = bounds2.size.y;
		}
		else
		{
			if (!(camera25 != null))
			{
				return;
			}
			rect12 = camera25.pixelRect;
			if (monoBehaviour242_5 != null)
			{
				num = monoBehaviour242_5.Method04652();
			}
		}
		float num3 = rect12.width;
		float num4 = rect12.height;
		if (num != 1f && num4 > 1f)
		{
			float num5 = (float)monoBehaviour242_5.Method04648() / num4;
			num3 *= num5;
			num4 *= num5;
		}
		Vector3 vector2 = ((!(monoBehaviour301_20 != null)) ? transform125.localScale : new Vector3(monoBehaviour301_20.Method03191(), monoBehaviour301_20.Method05116()));
		if (enum087_1 == Enum087.BasedOnHeight)
		{
			vector2.x = vector2_48.x * num4;
			vector2.y = vector2_48.y * num4;
		}
		else if (enum087_1 == Enum087.FillKeepingRatio)
		{
			float num6 = num3 / num4;
			float num7 = vector2_49.x / vector2_49.y;
			if (num7 < num6)
			{
				float num8 = num3 / vector2_49.x;
				vector2.x = num3;
				vector2.y = vector2_49.y * num8;
			}
			else
			{
				float num9 = num4 / vector2_49.y;
				vector2.x = vector2_49.x * num9;
				vector2.y = num4;
			}
		}
		else if (enum087_1 == Enum087.FitInternalKeepingRatio)
		{
			float num10 = num3 / num4;
			float num11 = vector2_49.x / vector2_49.y;
			if (num11 > num10)
			{
				float num12 = num3 / vector2_49.x;
				vector2.x = num3;
				vector2.y = vector2_49.y * num12;
			}
			else
			{
				float num13 = num4 / vector2_49.y;
				vector2.x = vector2_49.x * num13;
				vector2.y = num4;
			}
		}
		else
		{
			if (enum087_1 != Enum087.Vertical)
			{
				vector2.x = vector2_48.x * num3;
			}
			if (enum087_1 != Enum087.Horizontal)
			{
				vector2.y = vector2_48.y * num4;
			}
		}
		if (monoBehaviour183_70 != null)
		{
			float num14 = ((monoBehaviour183_70.Method03618() == null) ? 1f : monoBehaviour183_70.Method02801());
			vector2.x -= vector2_50.x * num14;
			vector2.y -= vector2_50.y * num14;
			if (enum087_1 != Enum087.Vertical)
			{
				monoBehaviour183_70.Method03192(Mathf.RoundToInt(vector2.x));
			}
			if (enum087_1 != Enum087.Horizontal)
			{
				monoBehaviour183_70.Method05119(Mathf.RoundToInt(vector2.y));
			}
			vector2 = Vector3.one;
		}
		else if (monoBehaviour301_20 != null)
		{
			if (enum087_1 != Enum087.Vertical)
			{
				monoBehaviour301_20.Method03192(Mathf.RoundToInt(vector2.x - vector2_50.x));
			}
			if (enum087_1 != Enum087.Horizontal)
			{
				monoBehaviour301_20.Method05119(Mathf.RoundToInt(vector2.y - vector2_50.y));
			}
			vector2 = Vector3.one;
		}
		else if (monoBehaviour416_22 != null)
		{
			Vector4 vector4_104 = monoBehaviour416_22.Method07051();
			if (enum087_1 != Enum087.Vertical)
			{
				vector4_104.z = vector2.x - vector2_50.x;
			}
			if (enum087_1 != Enum087.Horizontal)
			{
				vector4_104.w = vector2.y - vector2_50.y;
			}
			monoBehaviour416_22.Method07060(vector4_104);
			vector2 = Vector3.one;
		}
		else
		{
			if (enum087_1 != Enum087.Vertical)
			{
				vector2.x -= vector2_50.x;
			}
			if (enum087_1 != Enum087.Horizontal)
			{
				vector2.y -= vector2_50.y;
			}
		}
		if (transform125.localScale != vector2)
		{
			transform125.localScale = vector2;
		}
		if (flag524 && Application.isPlaying)
		{
			base.enabled = false;
		}
	}

	private void Method00942()
	{
		animation5 = (Animation)base.GetComponent<Animation>();
		rect12 = default(Rect);
		transform125 = base.transform;
		monoBehaviour301_20 = GetComponent<MonoBehaviour301>();
		monoBehaviour183_70 = GetComponent<MonoBehaviour183>();
		monoBehaviour416_22 = GetComponent<MonoBehaviour416>();
		MonoBehaviour319.delegate067_1 = (MonoBehaviour319.Delegate067)Delegate.Combine(MonoBehaviour319.delegate067_1, new MonoBehaviour319.Delegate067(Method06332));
	}

	private void Method00646()
	{
		animation5 = (Animation)base.GetComponent<Animation>();
		rect12 = default(Rect);
		transform125 = base.transform;
		monoBehaviour301_20 = GetComponent<MonoBehaviour301>();
		monoBehaviour183_70 = GetComponent<MonoBehaviour183>();
		monoBehaviour416_22 = GetComponent<MonoBehaviour416>();
		MonoBehaviour319.delegate067_1 = (MonoBehaviour319.Delegate067)Delegate.Combine(MonoBehaviour319.delegate067_1, new MonoBehaviour319.Delegate067(Method06332));
	}

	private void Method05506()
	{
		if (flag525 && flag524)
		{
			Update();
		}
	}
}
