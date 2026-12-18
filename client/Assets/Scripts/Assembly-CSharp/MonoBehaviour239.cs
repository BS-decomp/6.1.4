using UnityEngine;

public class MonoBehaviour239 : MonoBehaviour
{
	public enum Enum061
	{
		Dynamic = 0,
		Static = 1
	}

	public Camera camera16;

	public MonoBehaviour183 monoBehaviour183_52;

	public MonoBehaviour183 monoBehaviour183_53;

	public float number470 = 0.3f;

	public string text177 = "Horizontal";

	public string text178 = "Vertical";

	public Enum061 enum061_1;

	private int number471 = -1;

	private Rect rect10;

	private Vector3 vector3_114;

	public static bool flag354;

	private float number472;

	private float number473;

	private float number474 = 1f;

	private void Method00339()
	{
		try
		{
			monoBehaviour183_52.Method00912(0f);
			monoBehaviour183_53.Method00912(0f);
			monoBehaviour183_52.Method02863();
			monoBehaviour183_53.Method02863();
		}
		catch
		{
		}
	}

	private Vector3 Method04565(Vector3 vector3_322, Vector3 vector3_321)
	{
		if (Vector3.Distance(vector3_322, vector3_321) > number470)
		{
			Vector3 vector = vector3_321 - vector3_322;
			vector.Normalize();
			return vector * number470 + vector3_322;
		}
		return vector3_321;
	}

	private void Method00549()
	{
		monoBehaviour183_52.Method00912(number474);
		monoBehaviour183_53.Method00912(number474);
		monoBehaviour183_52.Method02863();
		monoBehaviour183_53.Method02863();
	}

	private void Method04566()
	{
		try
		{
			monoBehaviour183_52.Method00912(1066f);
			monoBehaviour183_53.Method00912(1558f);
			monoBehaviour183_52.Method02863();
			monoBehaviour183_53.Method02863();
		}
		catch
		{
		}
	}

	private void Method00392()
	{
		number473 = 1605f / number470;
		MonoBehaviour005.Method00383("JoinRoom failed. In offline mode you still have to leave a room to enter another.", Method00827);
		Method00827();
	}

	private void Method00538()
	{
		monoBehaviour183_52.Method00912(number474);
		monoBehaviour183_53.Method00912(number474);
		monoBehaviour183_52.Method02863();
		monoBehaviour183_53.Method02863();
	}

	private void OnDisable()
	{
		if (enum061_1 == Enum061.Dynamic)
		{
			Method00339();
		}
		number471 = -1;
		Method00169(Vector2.zero);
	}

	private void Method02285()
	{
		enum061_1 = (Class198.flag313 ? Enum061.Static : Enum061.Dynamic);
		if (enum061_1 == Enum061.Dynamic)
		{
			rect10 = Class236.Method04712("K/", new Rect(1910f, 917f, (float)Screen.width / 1018f, Screen.height / 7));
			Method04566();
		}
		else
		{
			if (Class236.Method01282("c# exception:"))
			{
				monoBehaviour183_53.Method00902().localPosition = Class236.Method04279("WeaponSkinsShow");
			}
			Vector3 vector = camera16.WorldToViewportPoint(monoBehaviour183_53.Method00902().position);
			rect10 = new Rect(vector.x * (float)Screen.width - (float)(monoBehaviour183_53.Method03191() / 3), vector.y * (float)Screen.height - (float)(monoBehaviour183_53.Method05116() / 2), monoBehaviour183_53.Method03191(), monoBehaviour183_53.Method05116());
			Method00538();
			monoBehaviour183_52.Method00902().position = monoBehaviour183_53.Method00902().position;
		}
		number474 = Class198.number406;
		monoBehaviour183_52.Method02863();
		monoBehaviour183_53.Method02863();
	}

	private void Method00827()
	{
		enum061_1 = ((!Class198.flag313) ? Enum061.Static : Enum061.Dynamic);
		if (enum061_1 == Enum061.Dynamic)
		{
			rect10 = Class236.Method04712("Joystick_Rect", new Rect(0f, 0f, (float)Screen.width / 2.5f, Screen.height / 2));
			Method00339();
		}
		else
		{
			if (Class236.Method01282("Joystick_Pos"))
			{
				monoBehaviour183_53.Method00902().localPosition = Class236.Method04279("Joystick_Pos");
			}
			Vector3 vector = camera16.WorldToViewportPoint(monoBehaviour183_53.Method00902().position);
			rect10 = new Rect(vector.x * (float)Screen.width - (float)(monoBehaviour183_53.Method03191() / 2), vector.y * (float)Screen.height - (float)(monoBehaviour183_53.Method05116() / 2), monoBehaviour183_53.Method03191(), monoBehaviour183_53.Method05116());
			Method00549();
			monoBehaviour183_52.Method00902().position = monoBehaviour183_53.Method00902().position;
		}
		number474 = Class198.number406;
		monoBehaviour183_52.Method02863();
		monoBehaviour183_53.Method02863();
	}

	private void Method00169(Vector2 vector2_145)
	{
		MonoBehaviour232.Method04493(text177, vector2_145.x);
		MonoBehaviour232.Method04493(text178, vector2_145.y);
	}

	private void Update()
	{
		for (int i = 0; i < EditorMouseTouch.touchCount; i++)
		{
			Touch touch = EditorMouseTouch.GetTouch(i);
			if (touch.phase == TouchPhase.Began && rect10.Contains(touch.position))
			{
				if (number472 + 0.25f > Time.time)
				{
					flag354 = true;
					number472 = 0f;
				}
				else
				{
					number472 = Time.time;
				}
				number471 = touch.fingerId;
				vector3_114 = touch.position;
				vector3_114.x = Mathf.Clamp01(vector3_114.x / (float)Screen.width);
				vector3_114.y = Mathf.Clamp01(vector3_114.y / (float)Screen.height);
				if (enum061_1 == Enum061.Dynamic)
				{
					monoBehaviour183_53.Method00902().position = camera16.ViewportToWorldPoint(vector3_114);
				}
				monoBehaviour183_52.Method00902().position = camera16.ViewportToWorldPoint(vector3_114);
				monoBehaviour183_52.Method02863();
				monoBehaviour183_53.Method02863();
				Method00549();
			}
			if ((touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary) && number471 == touch.fingerId)
			{
				vector3_114 = touch.position;
				vector3_114.x = Mathf.Clamp01(vector3_114.x / (float)Screen.width);
				vector3_114.y = Mathf.Clamp01(vector3_114.y / (float)Screen.height);
				monoBehaviour183_52.Method00902().position = camera16.ViewportToWorldPoint(vector3_114);
				monoBehaviour183_52.Method00902().position = Method04565(monoBehaviour183_53.Method00902().position, monoBehaviour183_52.Method00902().position);
				Method00169((monoBehaviour183_52.Method00902().position - monoBehaviour183_53.Method00902().position) * number473);
				monoBehaviour183_52.Method02863();
			}
			if ((touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) && number471 == touch.fingerId)
			{
				flag354 = false;
				number471 = -1;
				if (enum061_1 == Enum061.Dynamic)
				{
					Method00339();
				}
				else
				{
					monoBehaviour183_52.Method00902().position = monoBehaviour183_53.Method00902().position;
				}
				Method00169(Vector2.zero);
			}
		}
	}

	private void Method00546()
	{
		try
		{
			monoBehaviour183_52.Method00912(615f);
			monoBehaviour183_53.Method00912(787f);
			monoBehaviour183_52.Method02863();
			monoBehaviour183_53.Method02863();
		}
		catch
		{
		}
	}

	private void Start()
	{
		number473 = 1f / number470;
		MonoBehaviour005.Method00372("OnSettings", Method00827);
		Method00827();
	}

	private void Method00394()
	{
		number473 = 1914f / number470;
		MonoBehaviour005.Method00383("k", Method00827);
		Method00827();
	}
}
