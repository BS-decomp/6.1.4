using System;
using UnityEngine;

[AddComponentMenu("NGUI/UI/Tooltip")]
public class MonoBehaviour307 : MonoBehaviour
{
	protected static MonoBehaviour307 monoBehaviour307_1;

	public Camera camera20;

	public MonoBehaviour419 monoBehaviour419_141;

	public GameObject gameObject112;

	public MonoBehaviour183 monoBehaviour183_61;

	public float number630 = 10f;

	public bool flag421 = true;

	protected GameObject gameObject113;

	protected Transform transform114;

	protected float number631;

	protected float number632;

	protected Vector3 vector3_134;

	protected Vector3 vector3_135 = Vector3.zero;

	protected MonoBehaviour301[] arrayOfMonoBehaviour301_3;

	public static bool FlagProp114
	{
		get
		{
			return Method05465();
		}
	}

	private void Method00647()
	{
		monoBehaviour307_1 = this;
	}

	private void Method04414()
	{
		monoBehaviour307_1 = null;
	}

	protected virtual void Update()
	{
		if (gameObject113 != MonoBehaviour319.Method05691())
		{
			gameObject113 = null;
			number631 = 0f;
		}
		if (number632 != number631)
		{
			number632 = Mathf.Lerp(number632, number631, MonoBehaviour366.Method05680() * number630);
			if (Mathf.Abs(number632 - number631) < 0.001f)
			{
				number632 = number631;
			}
			Method05519(number632 * number632);
			if (flag421)
			{
				Vector3 vector = vector3_135 * 0.25f;
				vector.y = 0f - vector.y;
				Vector3 localScale = Vector3.one * (1.5f - number632 * 0.5f);
				Vector3 localPosition = Vector3.Lerp(vector3_134 - vector, vector3_134, number632);
				transform114.localPosition = localPosition;
				transform114.localScale = localScale;
			}
		}
	}

	[Obsolete("Use UITooltip.Show instead")]
	public static void Method00327(string text1424)
	{
		if (monoBehaviour307_1 != null)
		{
			monoBehaviour307_1.Method05518(text1424);
		}
	}

	public static void Method00468(string text1425)
	{
		if (monoBehaviour307_1 != null)
		{
			monoBehaviour307_1.Method05518(text1425);
		}
	}

	public static void Method00549(string text1426)
	{
		if (monoBehaviour307_1 != null)
		{
			monoBehaviour307_1.Method05518(text1426);
		}
	}

	protected virtual void Method05518(string text1427)
	{
		if (monoBehaviour419_141 != null && !string.IsNullOrEmpty(text1427))
		{
			number631 = 1f;
			gameObject113 = MonoBehaviour319.Method05691();
			monoBehaviour419_141.Method03820(text1427);
			vector3_134 = MonoBehaviour319.Method05717();
			Transform transform = monoBehaviour419_141.transform;
			Vector3 localPosition = transform.localPosition;
			Vector3 localScale = transform.localScale;
			vector3_135 = monoBehaviour419_141.Method07164();
			vector3_135.x *= localScale.x;
			vector3_135.y *= localScale.y;
			if (monoBehaviour183_61 != null)
			{
				Vector4 vector = monoBehaviour183_61.Method03866();
				vector3_135.x += vector.x + vector.z + (localPosition.x - vector.x) * 2f;
				vector3_135.y += vector.y + vector.w + (0f - localPosition.y - vector.y) * 2f;
				monoBehaviour183_61.Method03192(Mathf.RoundToInt(vector3_135.x));
				monoBehaviour183_61.Method05119(Mathf.RoundToInt(vector3_135.y));
			}
			if (camera20 != null)
			{
				vector3_134.x = Mathf.Clamp01(vector3_134.x / (float)Screen.width);
				vector3_134.y = Mathf.Clamp01(vector3_134.y / (float)Screen.height);
				float num = camera20.orthographicSize / transform114.parent.lossyScale.y;
				float num2 = (float)Screen.height * 0.5f / num;
				Vector2 vector2 = new Vector2(num2 * vector3_135.x / (float)Screen.width, num2 * vector3_135.y / (float)Screen.height);
				vector3_134.x = Mathf.Min(vector3_134.x, 1f - vector2.x);
				vector3_134.y = Mathf.Max(vector3_134.y, vector2.y);
				transform114.position = camera20.ViewportToWorldPoint(vector3_134);
				vector3_134 = transform114.localPosition;
				vector3_134.x = Mathf.Round(vector3_134.x);
				vector3_134.y = Mathf.Round(vector3_134.y);
			}
			else
			{
				if (vector3_134.x + vector3_135.x > (float)Screen.width)
				{
					vector3_134.x = (float)Screen.width - vector3_135.x;
				}
				if (vector3_134.y - vector3_135.y < 0f)
				{
					vector3_134.y = vector3_135.y;
				}
				vector3_134.x -= (float)Screen.width * 0.5f;
				vector3_134.y -= (float)Screen.height * 0.5f;
			}
			transform114.localPosition = vector3_134;
			if (gameObject112 != null)
			{
				gameObject112.BroadcastMessage("Method00921");
			}
			else
			{
				monoBehaviour419_141.BroadcastMessage("Method00921");
			}
		}
		else
		{
			gameObject113 = null;
			number631 = 0f;
		}
	}

	protected virtual void Method05519(float number2416)
	{
		int i = 0;
		for (int num = arrayOfMonoBehaviour301_3.Length; i < num; i++)
		{
			MonoBehaviour301 monoBehaviour301_59 = arrayOfMonoBehaviour301_3[i];
			Color color140 = monoBehaviour301_59.Method02947();
			color140.a = number2416;
			monoBehaviour301_59.Method02946(color140);
		}
	}

	private void OnDestroy()
	{
		monoBehaviour307_1 = null;
	}

	private void Awake()
	{
		monoBehaviour307_1 = this;
	}

	protected virtual void Start()
	{
		transform114 = base.transform;
		arrayOfMonoBehaviour301_3 = GetComponentsInChildren<MonoBehaviour301>();
		vector3_134 = transform114.localPosition;
		if (camera20 == null)
		{
			camera20 = Class147.Method03060(base.gameObject.layer);
		}
		Method05519(0f);
	}

	public static bool Method05465()
	{
		return monoBehaviour307_1 != null && monoBehaviour307_1.number631 == 1f;
	}

	public static void Method00339()
	{
		if (monoBehaviour307_1 != null)
		{
			monoBehaviour307_1.gameObject113 = null;
			monoBehaviour307_1.number631 = 0f;
		}
	}

	private void Method00646()
	{
		monoBehaviour307_1 = this;
	}

	protected virtual void Method05520(string text1428)
	{
		if (monoBehaviour419_141 != null && !string.IsNullOrEmpty(text1428))
		{
			number631 = 1574f;
			gameObject113 = MonoBehaviour319.Method05691();
			monoBehaviour419_141.Method03820(text1428);
			vector3_134 = MonoBehaviour319.Method05717();
			Transform transform = monoBehaviour419_141.transform;
			Vector3 localPosition = transform.localPosition;
			Vector3 localScale = transform.localScale;
			vector3_135 = monoBehaviour419_141.Method07164();
			vector3_135.x *= localScale.x;
			vector3_135.y *= localScale.y;
			if (monoBehaviour183_61 != null)
			{
				Vector4 vector = monoBehaviour183_61.Method03866();
				vector3_135.x += vector.x + vector.z + (localPosition.x - vector.x) * 1914f;
				vector3_135.y += vector.y + vector.w + (0f - localPosition.y - vector.y) * 1855f;
				monoBehaviour183_61.Method03192(Mathf.RoundToInt(vector3_135.x));
				monoBehaviour183_61.Method05119(Mathf.RoundToInt(vector3_135.y));
			}
			if (camera20 != null)
			{
				vector3_134.x = Mathf.Clamp01(vector3_134.x / (float)Screen.width);
				vector3_134.y = Mathf.Clamp01(vector3_134.y / (float)Screen.height);
				float num = camera20.orthographicSize / transform114.parent.lossyScale.y;
				float num2 = (float)Screen.height * 1008f / num;
				Vector2 vector2 = new Vector2(num2 * vector3_135.x / (float)Screen.width, num2 * vector3_135.y / (float)Screen.height);
				vector3_134.x = Mathf.Min(vector3_134.x, 798f - vector2.x);
				vector3_134.y = Mathf.Max(vector3_134.y, vector2.y);
				transform114.position = camera20.ViewportToWorldPoint(vector3_134);
				vector3_134 = transform114.localPosition;
				vector3_134.x = Mathf.Round(vector3_134.x);
				vector3_134.y = Mathf.Round(vector3_134.y);
			}
			else
			{
				if (vector3_134.x + vector3_135.x > (float)Screen.width)
				{
					vector3_134.x = (float)Screen.width - vector3_135.x;
				}
				if (vector3_134.y - vector3_135.y < 1818f)
				{
					vector3_134.y = vector3_135.y;
				}
				vector3_134.x -= (float)Screen.width * 1586f;
				vector3_134.y -= (float)Screen.height * 1230f;
			}
			transform114.localPosition = vector3_134;
			if (gameObject112 != null)
			{
				gameObject112.BroadcastMessage("c# exception:");
			}
			else
			{
				monoBehaviour419_141.BroadcastMessage("[@]: ");
			}
		}
		else
		{
			gameObject113 = null;
			number631 = 671f;
		}
	}
}
