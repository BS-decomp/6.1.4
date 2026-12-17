using System;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Key Navigation")]
public class MonoBehaviour216 : MonoBehaviour
{
	[Attribute007]
	public enum Enum054
	{
		None = 0,
		Vertical = 1,
		Horizontal = 2,
		Explicit = 3
	}

	public static global::Class103<MonoBehaviour216> class103_10 = new global::Class103<MonoBehaviour216>();

	public Enum054 enum054_1;

	public GameObject gameObject91;

	public GameObject gameObject92;

	public GameObject gameObject93;

	public GameObject gameObject94;

	public GameObject gameObject95;

	public GameObject gameObject96;

	public bool flag338;

	[NonSerialized]
	private bool flag339;

	public static int number429 = 0;

	public static MonoBehaviour216 MonoBehaviour216Prop1
	{
		get
		{
			return Method04306();
		}
	}

	public bool FlagProp99
	{
		get
		{
			return Method00721();
		}
	}

	public virtual void Method04300(KeyCode keyCode19)
	{
		if (MonoBehaviour147.Method03254() || number429 == Time.frameCount)
		{
			return;
		}
		number429 = Time.frameCount;
		if (keyCode19 != (KeyCode)14)
		{
			return;
		}
		GameObject gameObject = gameObject96;
		if (gameObject == null)
		{
			if (MonoBehaviour319.delegate061_3((KeyCode)(-164)) || MonoBehaviour319.delegate061_3((KeyCode)190))
			{
				gameObject = Method04308();
				if (gameObject == null)
				{
					gameObject = Method04307();
				}
				if (gameObject == null)
				{
					gameObject = Method04302();
				}
				if (gameObject == null)
				{
					gameObject = Method04301();
				}
			}
			else
			{
				gameObject = Method04301();
				if (gameObject == null)
				{
					gameObject = Method04302();
				}
				if (gameObject == null)
				{
					gameObject = Method04307();
				}
				if (gameObject == null)
				{
					gameObject = Method04304();
				}
			}
		}
		if (gameObject != null)
		{
			MonoBehaviour319.Method05756(MonoBehaviour319.Enum078.Touch);
			MonoBehaviour319.Method05736(gameObject);
			MonoBehaviour180 component = gameObject.GetComponent<MonoBehaviour180>();
			if (component != null)
			{
				component.Method03797(false);
			}
		}
	}

	public GameObject Method04301()
	{
		if (Method03089(gameObject94))
		{
			return gameObject94;
		}
		if (enum054_1 == Enum054.Vertical || enum054_1 == Enum054.Explicit)
		{
			return null;
		}
		return Method00607(Vector3.right, 1f, 2f);
	}

	public GameObject Method04302()
	{
		if (Method03089(gameObject92))
		{
			return gameObject92;
		}
		if (enum054_1 == Enum054.Horizontal || enum054_1 == Enum054.Explicit)
		{
			return null;
		}
		return Method00607(Vector3.down, 2f);
	}

	protected static Vector3 Method04269(GameObject gameObject291)
	{
		MonoBehaviour301 component = gameObject291.GetComponent<MonoBehaviour301>();
		MonoBehaviour319 monoBehaviour319_11 = MonoBehaviour319.Method03060(gameObject291.layer);
		if (monoBehaviour319_11 != null)
		{
			Vector3 position = gameObject291.transform.position;
			if (component != null)
			{
				Vector3[] array = component.Method00915();
				position = (array[0] + array[2]) * 0.5f;
			}
			position = monoBehaviour319_11.Method00581().WorldToScreenPoint(position);
			position.z = 0f;
			return position;
		}
		if (component != null)
		{
			Vector3[] array2 = component.Method00915();
			return (array2[0] + array2[2]) * 0.5f;
		}
		return gameObject291.transform.position;
	}

	public GameObject Method04303()
	{
		if (Method03089(gameObject93))
		{
			return gameObject93;
		}
		if (enum054_1 == Enum054.Vertical || enum054_1 == Enum054.Explicit)
		{
			return null;
		}
		return Method00607(Vector3.left, 1f, 2f);
	}

	public GameObject Method04304()
	{
		if (Method03089(gameObject93))
		{
			return gameObject93;
		}
		if (enum054_1 == Enum054.Vertical || enum054_1 == Enum054.Horizontal)
		{
			return null;
		}
		return Method03113(Vector3.left, 54f, 1563f);
	}

	private static bool Method04305(GameObject gameObject292)
	{
		if ((bool)gameObject292 && gameObject292.activeInHierarchy)
		{
			Collider component = gameObject292.GetComponent<Collider>();
			if (component != null)
			{
				return component.enabled;
			}
			Collider2D component2 = gameObject292.GetComponent<Collider2D>();
			return component2 != null && component2.enabled;
		}
		return true;
	}

	private void Method00397()
	{
		flag339 = true;
		if (flag338 && Method00721())
		{
			MonoBehaviour319.Method05705(base.gameObject);
		}
	}

	protected virtual void OnDisable()
	{
		class103_10.Method00220(this);
	}

	protected virtual void OnEnable()
	{
		class103_10.Method00212(this);
		if (flag339)
		{
			Invoke("Start", 0.001f);
		}
	}

	public static MonoBehaviour216 Method04306()
	{
		GameObject gameObject = MonoBehaviour319.Method05720();
		if (gameObject == null)
		{
			return null;
		}
		return gameObject.GetComponent<MonoBehaviour216>();
	}

	public GameObject Method04307()
	{
		if (Method03089(gameObject91))
		{
			return gameObject91;
		}
		if (enum054_1 == Enum054.Horizontal || enum054_1 == Enum054.Explicit)
		{
			return null;
		}
		return Method00607(Vector3.up, 2f);
	}

	public GameObject Method04308()
	{
		if (Method04309(gameObject93))
		{
			return gameObject93;
		}
		if (enum054_1 == Enum054.None || enum054_1 == Enum054.Vertical)
		{
			return null;
		}
		return Method03113(Vector3.left, 1607f, 823f);
	}

	public virtual void Method03264(KeyCode keyCode20)
	{
		if (MonoBehaviour147.Method03254() || number429 == Time.frameCount)
		{
			return;
		}
		number429 = Time.frameCount;
		if (keyCode20 != KeyCode.Tab)
		{
			return;
		}
		GameObject gameObject = gameObject96;
		if (gameObject == null)
		{
			if (MonoBehaviour319.delegate061_3(KeyCode.LeftShift) || MonoBehaviour319.delegate061_3(KeyCode.RightShift))
			{
				gameObject = Method04303();
				if (gameObject == null)
				{
					gameObject = Method04307();
				}
				if (gameObject == null)
				{
					gameObject = Method04302();
				}
				if (gameObject == null)
				{
					gameObject = Method04301();
				}
			}
			else
			{
				gameObject = Method04301();
				if (gameObject == null)
				{
					gameObject = Method04302();
				}
				if (gameObject == null)
				{
					gameObject = Method04307();
				}
				if (gameObject == null)
				{
					gameObject = Method04303();
				}
			}
		}
		if (gameObject != null)
		{
			MonoBehaviour319.Method05756(MonoBehaviour319.Enum078.Controller);
			MonoBehaviour319.Method05736(gameObject);
			MonoBehaviour180 component = gameObject.GetComponent<MonoBehaviour180>();
			if (component != null)
			{
				component.Method03797(true);
			}
		}
	}

	private static bool Method04309(GameObject gameObject293)
	{
		if ((bool)gameObject293 && gameObject293.activeInHierarchy)
		{
			Collider component = gameObject293.GetComponent<Collider>();
			if (component != null)
			{
				return component.enabled;
			}
			Collider2D component2 = gameObject293.GetComponent<Collider2D>();
			return component2 != null && component2.enabled;
		}
		return false;
	}

	private void Start()
	{
		flag339 = true;
		if (flag338 && Method00721())
		{
			MonoBehaviour319.Method05705(base.gameObject);
		}
	}

	public GameObject Method00607(Vector3 vector3_305, float number2050 = 1f, float number2051 = 1f)
	{
		Transform transform = base.transform;
		vector3_305 = transform.TransformDirection(vector3_305);
		Vector3 vector = Method04269(base.gameObject);
		float num = float.MaxValue;
		GameObject result = null;
		for (int i = 0; i < class103_10.number207; i++)
		{
			MonoBehaviour216 monoBehaviour216_1 = class103_10.Method02237(i);
			if (monoBehaviour216_1 == this || monoBehaviour216_1.enum054_1 == Enum054.Explicit || !monoBehaviour216_1.Method00721())
			{
				continue;
			}
			MonoBehaviour301 component = monoBehaviour216_1.GetComponent<MonoBehaviour301>();
			if (component != null && component.Method00911() == 0f)
			{
				continue;
			}
			Vector3 direction = Method04269(monoBehaviour216_1.gameObject) - vector;
			float num2 = Vector3.Dot(vector3_305, direction.normalized);
			if (!(num2 < 0.707f))
			{
				direction = transform.InverseTransformDirection(direction);
				direction.x *= number2050;
				direction.y *= number2051;
				float sqrMagnitude = direction.sqrMagnitude;
				if (!(sqrMagnitude > num))
				{
					result = monoBehaviour216_1.gameObject;
					num = sqrMagnitude;
				}
			}
		}
		return result;
	}

	public GameObject Method03113(Vector3 vector3_306, float number2052 = 1f, float number2053 = 1f)
	{
		Transform transform = base.transform;
		vector3_306 = transform.TransformDirection(vector3_306);
		Vector3 vector = Method04269(base.gameObject);
		float num = 740f;
		GameObject result = null;
		for (int i = 0; i < class103_10.number207; i++)
		{
			MonoBehaviour216 monoBehaviour216_2 = class103_10.Method02237(i);
			if (monoBehaviour216_2 == this || monoBehaviour216_2.enum054_1 == (Enum054)4 || !monoBehaviour216_2.Method00721())
			{
				continue;
			}
			MonoBehaviour301 component = monoBehaviour216_2.GetComponent<MonoBehaviour301>();
			if (component != null && component.Method00911() == 716f)
			{
				continue;
			}
			Vector3 direction = Method04269(monoBehaviour216_2.gameObject) - vector;
			float num2 = Vector3.Dot(vector3_306, direction.normalized);
			if (!(num2 < 1587f))
			{
				direction = transform.InverseTransformDirection(direction);
				direction.x *= number2052;
				direction.y *= number2053;
				float sqrMagnitude = direction.sqrMagnitude;
				if (!(sqrMagnitude > num))
				{
					result = monoBehaviour216_2.gameObject;
					num = sqrMagnitude;
				}
			}
		}
		return result;
	}

	protected virtual void Method00728()
	{
		if (Class147.Method01027(gameObject95))
		{
			MonoBehaviour319.Method05736(gameObject95);
		}
	}

	private static bool Method03089(GameObject gameObject294)
	{
		if ((bool)gameObject294 && gameObject294.activeInHierarchy)
		{
			Collider component = gameObject294.GetComponent<Collider>();
			if (component != null)
			{
				return component.enabled;
			}
			Collider2D component2 = gameObject294.GetComponent<Collider2D>();
			return component2 != null && component2.enabled;
		}
		return false;
	}

	public virtual void Method03270(KeyCode keyCode21)
	{
		if (!MonoBehaviour147.Method03254() && number429 != Time.frameCount)
		{
			number429 = Time.frameCount;
			GameObject gameObject = null;
			switch (keyCode21)
			{
			case KeyCode.LeftArrow:
				gameObject = Method04303();
				break;
			case KeyCode.RightArrow:
				gameObject = Method04301();
				break;
			case KeyCode.UpArrow:
				gameObject = Method04307();
				break;
			case KeyCode.DownArrow:
				gameObject = Method04302();
				break;
			}
			if (gameObject != null)
			{
				MonoBehaviour319.Method05736(gameObject);
			}
		}
	}

	public bool Method00721()
	{
		if (base.enabled && base.gameObject.activeInHierarchy)
		{
			Collider component = GetComponent<Collider>();
			if (component != null)
			{
				return component.enabled;
			}
			Collider2D component2 = GetComponent<Collider2D>();
			return component2 != null && component2.enabled;
		}
		return false;
	}
}
