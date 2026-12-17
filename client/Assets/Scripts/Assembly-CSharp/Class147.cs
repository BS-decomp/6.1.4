using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using UnityEngine;

public static class Class147
{
	public delegate void Delegate034<T>(T t45) where T : MonoBehaviour301;

	[NonSerialized]
	private static AudioListener audioListener1;

	[NonSerialized]
	public static AudioSource audioSource6;

	private static bool flag202 = false;

	private static float number298 = 1f;

	private static float number299 = 0f;

	private static AudioClip audioClip4;

	private static Dictionary<Type, string> dictionary50 = new Dictionary<Type, string>();

	private static Vector3[] arrayOfVector3_9 = new Vector3[4];

	public static KeyCode[] arrayOfKeyCode1 = new KeyCode[145]
	{
		KeyCode.Backspace,
		KeyCode.Tab,
		KeyCode.Clear,
		KeyCode.Return,
		KeyCode.Pause,
		KeyCode.Escape,
		KeyCode.Space,
		KeyCode.Exclaim,
		KeyCode.DoubleQuote,
		KeyCode.Hash,
		KeyCode.Dollar,
		KeyCode.Ampersand,
		KeyCode.Quote,
		KeyCode.LeftParen,
		KeyCode.RightParen,
		KeyCode.Asterisk,
		KeyCode.Plus,
		KeyCode.Comma,
		KeyCode.Minus,
		KeyCode.Period,
		KeyCode.Slash,
		KeyCode.Alpha0,
		KeyCode.Alpha1,
		KeyCode.Alpha2,
		KeyCode.Alpha3,
		KeyCode.Alpha4,
		KeyCode.Alpha5,
		KeyCode.Alpha6,
		KeyCode.Alpha7,
		KeyCode.Alpha8,
		KeyCode.Alpha9,
		KeyCode.Colon,
		KeyCode.Semicolon,
		KeyCode.Less,
		KeyCode.Equals,
		KeyCode.Greater,
		KeyCode.Question,
		KeyCode.At,
		KeyCode.LeftBracket,
		KeyCode.Backslash,
		KeyCode.RightBracket,
		KeyCode.Caret,
		KeyCode.Underscore,
		KeyCode.BackQuote,
		KeyCode.A,
		KeyCode.B,
		KeyCode.C,
		KeyCode.D,
		KeyCode.E,
		KeyCode.F,
		KeyCode.G,
		KeyCode.H,
		KeyCode.I,
		KeyCode.J,
		KeyCode.K,
		KeyCode.L,
		KeyCode.M,
		KeyCode.N,
		KeyCode.O,
		KeyCode.P,
		KeyCode.Q,
		KeyCode.R,
		KeyCode.S,
		KeyCode.T,
		KeyCode.U,
		KeyCode.V,
		KeyCode.W,
		KeyCode.X,
		KeyCode.Y,
		KeyCode.Z,
		KeyCode.Delete,
		KeyCode.Keypad0,
		KeyCode.Keypad1,
		KeyCode.Keypad2,
		KeyCode.Keypad3,
		KeyCode.Keypad4,
		KeyCode.Keypad5,
		KeyCode.Keypad6,
		KeyCode.Keypad7,
		KeyCode.Keypad8,
		KeyCode.Keypad9,
		KeyCode.KeypadPeriod,
		KeyCode.KeypadDivide,
		KeyCode.KeypadMultiply,
		KeyCode.KeypadMinus,
		KeyCode.KeypadPlus,
		KeyCode.KeypadEnter,
		KeyCode.KeypadEquals,
		KeyCode.UpArrow,
		KeyCode.DownArrow,
		KeyCode.RightArrow,
		KeyCode.LeftArrow,
		KeyCode.Insert,
		KeyCode.Home,
		KeyCode.End,
		KeyCode.PageUp,
		KeyCode.PageDown,
		KeyCode.F1,
		KeyCode.F2,
		KeyCode.F3,
		KeyCode.F4,
		KeyCode.F5,
		KeyCode.F6,
		KeyCode.F7,
		KeyCode.F8,
		KeyCode.F9,
		KeyCode.F10,
		KeyCode.F11,
		KeyCode.F12,
		KeyCode.F13,
		KeyCode.F14,
		KeyCode.F15,
		KeyCode.Numlock,
		KeyCode.CapsLock,
		KeyCode.ScrollLock,
		KeyCode.RightShift,
		KeyCode.LeftShift,
		KeyCode.RightControl,
		KeyCode.LeftControl,
		KeyCode.RightAlt,
		KeyCode.LeftAlt,
		KeyCode.Mouse3,
		KeyCode.Mouse4,
		KeyCode.Mouse5,
		KeyCode.Mouse6,
		KeyCode.JoystickButton0,
		KeyCode.JoystickButton1,
		KeyCode.JoystickButton2,
		KeyCode.JoystickButton3,
		KeyCode.JoystickButton4,
		KeyCode.JoystickButton5,
		KeyCode.JoystickButton6,
		KeyCode.JoystickButton7,
		KeyCode.JoystickButton8,
		KeyCode.JoystickButton9,
		KeyCode.JoystickButton10,
		KeyCode.JoystickButton11,
		KeyCode.JoystickButton12,
		KeyCode.JoystickButton13,
		KeyCode.JoystickButton14,
		KeyCode.JoystickButton15,
		KeyCode.JoystickButton16,
		KeyCode.JoystickButton17,
		KeyCode.JoystickButton18,
		KeyCode.JoystickButton19
	};

	private static Dictionary<string, MonoBehaviour301> dictionary51 = new Dictionary<string, MonoBehaviour301>();

	private static MonoBehaviour416 monoBehaviour416_14;

	private static GameObject gameObject55;

	private static ColorSpace colorSpace2 = ColorSpace.Uninitialized;

	public static float NumberProp47
	{
		get
		{
			return Method03053();
		}
		set
		{
			Method03054(value);
		}
	}

	public static bool FlagProp67
	{
		get
		{
			return Method03055();
		}
	}

	public static string TextProp26
	{
		get
		{
			return Method03097();
		}
		set
		{
			Method03098(value);
		}
	}

	public static Vector2 Vector2Prop3
	{
		get
		{
			return Method03107();
		}
	}

	public static float Method03053()
	{
		if (!flag202)
		{
			flag202 = true;
			number298 = PlayerPrefs.GetFloat("Sound", 1f);
		}
		return number298;
	}

	public static void Method03054(float number1781)
	{
		if (number298 != number1781)
		{
			flag202 = true;
			number298 = number1781;
			PlayerPrefs.SetFloat("Sound", number1781);
		}
	}

	public static bool Method03055()
	{
		return Application.platform != (RuntimePlatform)(-1) && Application.platform != (RuntimePlatform)(-1);
	}

	public static AudioSource Method03056(AudioClip audioClip22)
	{
		return Method03056(audioClip22, 1f, 1f);
	}

	public static AudioSource Method03056(AudioClip audioClip23, float number1782)
	{
		return Method03056(audioClip23, number1782, 1f);
	}

	public static AudioSource Method03056(AudioClip audioClip24, float number1784, float number1783)
	{
		float num = MonoBehaviour366.Method01119();
		if (audioClip4 == audioClip24 && number299 + 0.1f > num)
		{
			return null;
		}
		audioClip4 = audioClip24;
		number299 = num;
		number1784 *= Method03053();
		if (audioClip24 != null && number1784 > 0.01f)
		{
			if (audioListener1 == null || !Method01027(audioListener1))
			{
				AudioListener[] array = UnityEngine.Object.FindObjectsOfType(typeof(AudioListener)) as AudioListener[];
				if (array != null)
				{
					for (int i = 0; i < array.Length; i++)
					{
						if (Method01027(array[i]))
						{
							audioListener1 = array[i];
							break;
						}
					}
				}
				if (audioListener1 == null)
				{
					Camera camera = Camera.main;
					if (camera == null)
					{
						camera = UnityEngine.Object.FindObjectOfType(typeof(Camera)) as Camera;
					}
					if (camera != null)
					{
						audioListener1 = camera.gameObject.AddComponent<AudioListener>();
					}
				}
			}
			if (audioListener1 != null && audioListener1.enabled && Method01027(audioListener1.gameObject))
			{
				if (!audioSource6)
				{
					audioSource6 = (AudioSource)audioListener1.GetComponent<AudioSource>();
					if (audioSource6 == null)
					{
						audioSource6 = audioListener1.gameObject.AddComponent<AudioSource>();
					}
				}
				audioSource6.priority = 50;
				audioSource6.pitch = number1783;
				audioSource6.PlayOneShot(audioClip24, number1784);
				return audioSource6;
			}
		}
		return null;
	}

	public static int Method03057(int number1786, int number1785)
	{
		if (number1786 == number1785)
		{
			return number1786;
		}
		return UnityEngine.Random.Range(number1786, number1785 + 1);
	}

	public static string Method03058(GameObject gameObject216)
	{
		if (gameObject216 == null)
		{
			return string.Empty;
		}
		string text = gameObject216.name;
		while (gameObject216.transform.parent != null)
		{
			gameObject216 = gameObject216.transform.parent.gameObject;
			text = gameObject216.name + "\\" + text;
		}
		return text;
	}

	public static T[] Method03059<T>() where T : Component
	{
		return UnityEngine.Object.FindObjectsOfType(typeof(T)) as T[];
	}

	public static Camera Method03060(int number1787)
	{
		int num = 1 << number1787;
		Camera camera;
		for (int i = 0; i < MonoBehaviour319.class103_15.number207; i++)
		{
			camera = MonoBehaviour319.class103_15.arrayOfMonoBehaviour028_1[i].Method00581();
			if ((bool)camera && (camera.cullingMask & num) != 0)
			{
				return camera;
			}
		}
		camera = Camera.main;
		if ((bool)camera && (camera.cullingMask & num) != 0)
		{
			return camera;
		}
		Camera[] array = new Camera[Camera.allCamerasCount];
		int allCameras = Camera.GetAllCameras(array);
		for (int j = 0; j < allCameras; j++)
		{
			camera = array[j];
			if ((bool)camera && camera.enabled && (camera.cullingMask & num) != 0)
			{
				return camera;
			}
		}
		return null;
	}

	public static void Method03061(GameObject gameObject217)
	{
		Method03061(gameObject217, false);
	}

	public static void Method03061(GameObject gameObject218, bool flag877)
	{
		if (!(gameObject218 != null))
		{
			return;
		}
		Collider component = gameObject218.GetComponent<Collider>();
		BoxCollider boxCollider = component as BoxCollider;
		if (boxCollider != null)
		{
			Method03062(boxCollider, flag877);
		}
		else
		{
			if (component != null)
			{
				return;
			}
			BoxCollider2D component2 = gameObject218.GetComponent<BoxCollider2D>();
			if (component2 != null)
			{
				Method03062(component2, flag877);
				return;
			}
			MonoBehaviour319 monoBehaviour319_7 = MonoBehaviour319.Method03060(gameObject218.layer);
			if (monoBehaviour319_7 != null && (monoBehaviour319_7.enum080_1 == MonoBehaviour319.Enum080.World_2D || monoBehaviour319_7.enum080_1 == MonoBehaviour319.Enum080.UI_2D))
			{
				component2 = gameObject218.AddComponent<BoxCollider2D>();
				component2.isTrigger = true;
				MonoBehaviour301 component3 = gameObject218.GetComponent<MonoBehaviour301>();
				if (component3 != null)
				{
					component3.flag410 = true;
				}
				Method03062(component2, flag877);
			}
			else
			{
				boxCollider = gameObject218.AddComponent<BoxCollider>();
				boxCollider.isTrigger = true;
				MonoBehaviour301 component4 = gameObject218.GetComponent<MonoBehaviour301>();
				if (component4 != null)
				{
					component4.flag410 = true;
				}
				Method03062(boxCollider, flag877);
			}
		}
	}

	public static void Method03062(GameObject gameObject219)
	{
		Method03062(gameObject219, false);
	}

	public static void Method03062(GameObject gameObject220, bool flag878)
	{
		if (!(gameObject220 != null))
		{
			return;
		}
		BoxCollider component = gameObject220.GetComponent<BoxCollider>();
		if (component != null)
		{
			Method03062(component, flag878);
			return;
		}
		BoxCollider2D component2 = gameObject220.GetComponent<BoxCollider2D>();
		if (component2 != null)
		{
			Method03062(component2, flag878);
		}
	}

	public static void Method03062(BoxCollider collider71, bool flag879)
	{
		if (!(collider71 != null))
		{
			return;
		}
		GameObject gameObject = collider71.gameObject;
		MonoBehaviour301 component = gameObject.GetComponent<MonoBehaviour301>();
		if (component != null)
		{
			Vector4 vector = component.Method05476();
			if (vector.x != 0f || vector.y != 0f || vector.z != 1f || vector.w != 1f)
			{
				Vector4 vector2 = component.Method03874();
				collider71.center = new Vector3((vector2.x + vector2.z) * 0.5f, (vector2.y + vector2.w) * 0.5f);
				collider71.size = new Vector3(vector2.z - vector2.x, vector2.w - vector2.y);
			}
			else
			{
				Vector3[] array = component.Method00914();
				collider71.center = Vector3.Lerp(array[0], array[2], 0.5f);
				collider71.size = array[2] - array[0];
			}
		}
		else
		{
			Bounds bounds = Class155.Method03297(gameObject.transform, flag879);
			collider71.center = bounds.center;
			collider71.size = new Vector3(bounds.size.x, bounds.size.y, 0f);
		}
	}

	public static void Method03062(MonoBehaviour301 monoBehaviour301_22)
	{
		if (!(monoBehaviour301_22 == null))
		{
			BoxCollider component = monoBehaviour301_22.GetComponent<BoxCollider>();
			if (component != null)
			{
				Method03062(monoBehaviour301_22, component);
			}
			else
			{
				Method03062(monoBehaviour301_22, monoBehaviour301_22.GetComponent<BoxCollider2D>());
			}
		}
	}

	public static void Method03062(MonoBehaviour301 monoBehaviour301_23, BoxCollider collider72)
	{
		if (collider72 != null && monoBehaviour301_23 != null)
		{
			Vector4 vector = monoBehaviour301_23.Method05476();
			if (vector.x != 0f || vector.y != 0f || vector.z != 1f || vector.w != 1f)
			{
				Vector4 vector2 = monoBehaviour301_23.Method03874();
				collider72.center = new Vector3((vector2.x + vector2.z) * 0.5f, (vector2.y + vector2.w) * 0.5f);
				collider72.size = new Vector3(vector2.z - vector2.x, vector2.w - vector2.y);
			}
			else
			{
				Vector3[] array = monoBehaviour301_23.Method00914();
				collider72.center = Vector3.Lerp(array[0], array[2], 0.5f);
				collider72.size = array[2] - array[0];
			}
		}
	}

	public static void Method03062(MonoBehaviour301 monoBehaviour301_24, BoxCollider2D boxCollider2D1)
	{
		if (boxCollider2D1 != null && monoBehaviour301_24 != null)
		{
			Vector4 vector = monoBehaviour301_24.Method05476();
			if (vector.x != 0f || vector.y != 0f || vector.z != 1f || vector.w != 1f)
			{
				Vector4 vector2 = monoBehaviour301_24.Method03874();
				boxCollider2D1.offset = new Vector3((vector2.x + vector2.z) * 0.5f, (vector2.y + vector2.w) * 0.5f);
				boxCollider2D1.size = new Vector3(vector2.z - vector2.x, vector2.w - vector2.y);
			}
			else
			{
				Vector3[] array = monoBehaviour301_24.Method00914();
				boxCollider2D1.offset = Vector3.Lerp(array[0], array[2], 0.5f);
				boxCollider2D1.size = array[2] - array[0];
			}
		}
	}

	public static void Method03062(BoxCollider2D boxCollider2D2, bool flag880)
	{
		if (!(boxCollider2D2 != null))
		{
			return;
		}
		GameObject gameObject = boxCollider2D2.gameObject;
		MonoBehaviour301 component = gameObject.GetComponent<MonoBehaviour301>();
		if (component != null)
		{
			Vector4 vector = component.Method05476();
			if (vector.x != 0f || vector.y != 0f || vector.z != 1f || vector.w != 1f)
			{
				Vector4 vector2 = component.Method03874();
				boxCollider2D2.offset = new Vector3((vector2.x + vector2.z) * 0.5f, (vector2.y + vector2.w) * 0.5f);
				boxCollider2D2.size = new Vector3(vector2.z - vector2.x, vector2.w - vector2.y);
			}
			else
			{
				Vector3[] array = component.Method00914();
				boxCollider2D2.offset = Vector3.Lerp(array[0], array[2], 0.5f);
				boxCollider2D2.size = array[2] - array[0];
			}
		}
		else
		{
			Bounds bounds = Class155.Method03297(gameObject.transform, flag880);
			boxCollider2D2.offset = bounds.center;
			boxCollider2D2.size = new Vector2(bounds.size.x, bounds.size.y);
		}
	}

	public static string Method03063<T>()
	{
		string text = typeof(T).ToString();
		if (text.StartsWith("UI"))
		{
			text = text.Substring(2);
		}
		else if (text.StartsWith("UnityEngine."))
		{
			text = text.Substring(12);
		}
		return text;
	}

	public static string Method03063(UnityEngine.Object value232)
	{
		if (value232 == null)
		{
			return "Null";
		}
		string text = value232.GetType().ToString();
		if (text.StartsWith("UI"))
		{
			text = text.Substring(2);
		}
		else if (text.StartsWith("UnityEngine."))
		{
			text = text.Substring(12);
		}
		return text;
	}

	public static void Method03064(UnityEngine.Object value233, string text790)
	{
	}

	public static void Method03065(UnityEngine.Object value234, string text791 = "last change")
	{
	}

	public static void Method03066(GameObject gameObject221)
	{
	}

	public static GameObject Method00992(GameObject gameObject222)
	{
		return gameObject222.Method00992(true, -1);
	}

	public static GameObject Method00992(this GameObject gameObject223, int number1788)
	{
		return gameObject223.Method00992(true, number1788);
	}

	public static GameObject Method00992(this GameObject gameObject224, bool flag881)
	{
		return gameObject224.Method00992(flag881, -1);
	}

	public static GameObject Method00992(this GameObject gameObject225, bool flag882, int number1789)
	{
		GameObject gameObject = new GameObject();
		if (gameObject225 != null)
		{
			Transform transform = gameObject.transform;
			transform.parent = gameObject225.transform;
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			switch (number1789)
			{
			case -1:
				gameObject.layer = gameObject225.layer;
				break;
			case 0:
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
			case 30:
			case 31:
				gameObject.layer = number1789;
				break;
			}
		}
		return gameObject;
	}

	public static GameObject Method00992(this GameObject gameObject227, GameObject gameObject226)
	{
		return gameObject227.Method00992(gameObject226, -1);
	}

	public static GameObject Method00992(this GameObject gameObject229, GameObject gameObject228, int number1790)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(gameObject228) as GameObject;
		if (gameObject != null)
		{
			Transform transform = gameObject.transform;
			gameObject.name = gameObject228.name;
			if (gameObject229 != null)
			{
				transform.parent = gameObject229.transform;
				switch (number1790)
				{
				case -1:
					gameObject.layer = gameObject229.layer;
					break;
				case 0:
				case 1:
				case 2:
				case 3:
				case 4:
				case 5:
				case 6:
				case 7:
				case 8:
				case 9:
				case 10:
				case 11:
				case 12:
				case 13:
				case 14:
				case 15:
				case 16:
				case 17:
				case 18:
				case 19:
				case 20:
				case 21:
				case 22:
				case 23:
				case 24:
				case 25:
				case 26:
				case 27:
				case 28:
				case 29:
				case 30:
				case 31:
					gameObject.layer = number1790;
					break;
				}
			}
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			gameObject.SetActive(true);
		}
		return gameObject;
	}

	public static int Method03067(GameObject gameObject230)
	{
		MonoBehaviour301 component = gameObject230.GetComponent<MonoBehaviour301>();
		if (component != null)
		{
			return component.Method05447();
		}
		MonoBehaviour301[] componentsInChildren = gameObject230.GetComponentsInChildren<MonoBehaviour301>();
		if (componentsInChildren.Length == 0)
		{
			return 0;
		}
		int num = int.MaxValue;
		int i = 0;
		for (int num2 = componentsInChildren.Length; i < num2; i++)
		{
			if (componentsInChildren[i].enabled)
			{
				num = Mathf.Min(num, componentsInChildren[i].Method05447());
			}
		}
		return num;
	}

	public static int Method03068(GameObject gameObject231)
	{
		if ((bool)gameObject231)
		{
			int num = -1;
			MonoBehaviour301[] componentsInChildren = gameObject231.GetComponentsInChildren<MonoBehaviour301>();
			int i = 0;
			for (int num2 = componentsInChildren.Length; i < num2; i++)
			{
				num = Mathf.Max(num, componentsInChildren[i].Method05463());
			}
			return num + 1;
		}
		return 0;
	}

	public static int Method03068(GameObject gameObject232, bool flag883)
	{
		if ((bool)gameObject232 && flag883)
		{
			int num = -1;
			MonoBehaviour301[] componentsInChildren = gameObject232.GetComponentsInChildren<MonoBehaviour301>();
			int i = 0;
			for (int num2 = componentsInChildren.Length; i < num2; i++)
			{
				MonoBehaviour301 monoBehaviour301_53 = componentsInChildren[i];
				if (!(monoBehaviour301_53.Method00901() != gameObject232) || (!(monoBehaviour301_53.GetComponent<Collider>() != null) && !(monoBehaviour301_53.GetComponent<Collider2D>() != null)))
				{
					num = Mathf.Max(num, monoBehaviour301_53.Method05463());
				}
			}
			return num + 1;
		}
		return Method03068(gameObject232);
	}

	public static int Method03069(GameObject gameObject233, int number1791)
	{
		if (gameObject233 != null)
		{
			MonoBehaviour416 component = gameObject233.GetComponent<MonoBehaviour416>();
			if (component != null)
			{
				MonoBehaviour416[] componentsInChildren = gameObject233.GetComponentsInChildren<MonoBehaviour416>(true);
				foreach (MonoBehaviour416 monoBehaviour416_35 in componentsInChildren)
				{
					monoBehaviour416_35.Method05455(monoBehaviour416_35.Method05463() + number1791);
				}
				return 1;
			}
			component = Method03080<MonoBehaviour416>(gameObject233);
			if (component == null)
			{
				return 0;
			}
			MonoBehaviour301[] componentsInChildren2 = gameObject233.GetComponentsInChildren<MonoBehaviour301>(true);
			int j = 0;
			for (int num = componentsInChildren2.Length; j < num; j++)
			{
				MonoBehaviour301 monoBehaviour301_54 = componentsInChildren2[j];
				if (!(monoBehaviour301_54.monoBehaviour416_21 != component))
				{
					monoBehaviour301_54.Method05455(monoBehaviour301_54.Method05463() + number1791);
				}
			}
			return 2;
		}
		return 0;
	}

	public static void Method03070(GameObject gameObject234)
	{
		switch (Method03069(gameObject234, 1000))
		{
		case 1:
			Method03074();
			break;
		case 2:
			Method03073();
			break;
		}
	}

	public static void Method03071(GameObject gameObject235)
	{
		switch (Method03069(gameObject235, -1000))
		{
		case 1:
			Method03074();
			break;
		case 2:
			Method03073();
			break;
		}
	}

	public static void Method03072()
	{
		Method03073();
		Method03074();
	}

	public static void Method03073()
	{
		Method03073(Method03059<MonoBehaviour301>());
	}

	public static void Method03073(GameObject gameObject236)
	{
		Method03073(gameObject236.GetComponentsInChildren<MonoBehaviour301>());
	}

	public static void Method03073(MonoBehaviour301[] arrayOfMonoBehaviour301_4)
	{
		int num = arrayOfMonoBehaviour301_4.Length;
		if (num <= 0)
		{
			return;
		}
		Array.Sort(arrayOfMonoBehaviour301_4, MonoBehaviour301.Method05469);
		int num2 = 0;
		int num3 = arrayOfMonoBehaviour301_4[0].Method05463();
		for (int i = 0; i < num; i++)
		{
			MonoBehaviour301 monoBehaviour301_55 = arrayOfMonoBehaviour301_4[i];
			if (monoBehaviour301_55.Method05463() == num3)
			{
				monoBehaviour301_55.Method05455(num2);
				continue;
			}
			num3 = monoBehaviour301_55.Method05463();
			monoBehaviour301_55.Method05455(++num2);
		}
	}

	public static void Method03074()
	{
		MonoBehaviour416[] array = Method03059<MonoBehaviour416>();
		int num = array.Length;
		if (num <= 0)
		{
			return;
		}
		Array.Sort(array, MonoBehaviour416.Method05757);
		int num2 = 0;
		int num3 = array[0].Method05463();
		for (int i = 0; i < num; i++)
		{
			MonoBehaviour416 monoBehaviour416_36 = array[i];
			if (monoBehaviour416_36.Method05463() == num3)
			{
				monoBehaviour416_36.Method05455(num2);
				continue;
			}
			num3 = monoBehaviour416_36.Method05463();
			monoBehaviour416_36.Method05455(++num2);
		}
	}

	public static MonoBehaviour416 Method03075(bool flag884)
	{
		return Method03075(null, flag884, -1);
	}

	public static MonoBehaviour416 Method03075(bool flag885, int number1792)
	{
		return Method03075(null, flag885, number1792);
	}

	public static MonoBehaviour416 Method03075(Transform transform167, bool flag886, int number1793)
	{
		MonoBehaviour242 monoBehaviour242_6 = ((!(transform167 != null)) ? null : Method03080<MonoBehaviour242>(transform167.gameObject));
		if (monoBehaviour242_6 == null && MonoBehaviour242.listOfMonoBehaviour242_1.Count > 0)
		{
			foreach (MonoBehaviour242 item in MonoBehaviour242.listOfMonoBehaviour242_1)
			{
				if (item.gameObject.layer == number1793)
				{
					monoBehaviour242_6 = item;
					break;
				}
			}
		}
		if (monoBehaviour242_6 == null)
		{
			int i = 0;
			for (int count = MonoBehaviour416.listOfMonoBehaviour416_2.Count; i < count; i++)
			{
				MonoBehaviour416 monoBehaviour416_37 = MonoBehaviour416.listOfMonoBehaviour416_2[i];
				GameObject gameObject = monoBehaviour416_37.gameObject;
				if (gameObject.hideFlags == HideFlags.None && gameObject.layer == number1793)
				{
					transform167.parent = monoBehaviour416_37.transform;
					transform167.localScale = Vector3.one;
					return monoBehaviour416_37;
				}
			}
		}
		if (monoBehaviour242_6 != null)
		{
			MonoBehaviour319 componentInChildren = monoBehaviour242_6.GetComponentInChildren<MonoBehaviour319>();
			if (componentInChildren != null && ((Camera)componentInChildren.GetComponent<Camera>()).orthographic == flag886)
			{
				transform167 = null;
				monoBehaviour242_6 = null;
			}
		}
		if (monoBehaviour242_6 == null)
		{
			GameObject gameObject2 = ((GameObject)null).Method00992(false);
			monoBehaviour242_6 = gameObject2.AddComponent<MonoBehaviour242>();
			if (number1793 == -1)
			{
				number1793 = LayerMask.NameToLayer("UI");
			}
			if (number1793 == -1)
			{
				number1793 = LayerMask.NameToLayer("2D UI");
			}
			gameObject2.layer = number1793;
			if (flag886)
			{
				gameObject2.name = "UI Root (3D)";
				monoBehaviour242_6.enum065_1 = MonoBehaviour242.Enum065.Constrained;
			}
			else
			{
				gameObject2.name = "UI Root";
				monoBehaviour242_6.enum065_1 = MonoBehaviour242.Enum065.Flexible;
			}
			monoBehaviour242_6.Method04655();
		}
		MonoBehaviour416 jJJJIJIJJJJJJJIJIIJIJIIIIJIIIIJJIIJJIIIJJJIIIIJ2 = monoBehaviour242_6.GetComponentInChildren<MonoBehaviour416>();
		if (jJJJIJIJJJJJJJIJIIJIJIIIIJIIIIJJIIJJIIIJJJIIIIJ2 == null)
		{
			Camera[] array = Method03059<Camera>();
			float num = -1f;
			bool flag = false;
			int num2 = 1 << monoBehaviour242_6.gameObject.layer;
			foreach (Camera camera in array)
			{
				if (camera.clearFlags == CameraClearFlags.Color || camera.clearFlags == CameraClearFlags.Skybox)
				{
					flag = true;
				}
				num = Mathf.Max(num, camera.depth);
				camera.cullingMask &= ~num2;
			}
			Camera camera2 = monoBehaviour242_6.gameObject.Method00992<Camera>(false);
			camera2.gameObject.AddComponent<MonoBehaviour319>();
			camera2.clearFlags = ((!flag) ? CameraClearFlags.Color : CameraClearFlags.Depth);
			camera2.backgroundColor = Color.grey;
			camera2.cullingMask = num2;
			camera2.depth = num + 1f;
			if (flag886)
			{
				camera2.nearClipPlane = 0.1f;
				camera2.farClipPlane = 4f;
				camera2.transform.localPosition = new Vector3(0f, 0f, -700f);
			}
			else
			{
				camera2.orthographic = true;
				camera2.orthographicSize = 1f;
				camera2.nearClipPlane = -10f;
				camera2.farClipPlane = 10f;
			}
			AudioListener[] array2 = Method03059<AudioListener>();
			if (array2 == null || array2.Length == 0)
			{
				camera2.gameObject.AddComponent<AudioListener>();
			}
			jJJJIJIJJJJJJJIJIIJIJIIIIJIIIIJJIIJJIIIJJJIIIIJ2 = monoBehaviour242_6.gameObject.AddComponent<MonoBehaviour416>();
		}
		if (transform167 != null)
		{
			while (transform167.parent != null)
			{
				transform167 = transform167.parent;
			}
			if (Method03084(transform167, jJJJIJIJJJJJJJIJIIJIJIIIIJIIIIJJIIJJIIIJJJIIIIJ2.transform))
			{
				jJJJIJIJJJJJJJIJIIJIJIIIIJIIIIJJIIJJIIIJJJIIIIJ2 = transform167.gameObject.AddComponent<MonoBehaviour416>();
			}
			else
			{
				transform167.parent = jJJJIJIJJJJJJJIJIIJIJIIIIJIIIIJJIIJJIIIJJJIIIIJ2.transform;
				transform167.localScale = Vector3.one;
				transform167.localPosition = Vector3.zero;
				jJJJIJIJJJJJJJIJIIJIJIIIIJIIIIJJIIJJIIIJJJIIIIJ2.Method00902().Method03076(jJJJIJIJJJJJJJIJIIJIJIIIIJIIIIJJIIJJIIIJJJIIIIJ2.Method00901().layer);
			}
		}
		return jJJJIJIJJJJJJJIJIIJIJIIIIJIIIIJJIIJJIIIJJJIIIIJ2;
	}

	public static void Method03076(this Transform transform168, int number1794)
	{
		for (int i = 0; i < transform168.childCount; i++)
		{
			Transform child = transform168.GetChild(i);
			child.gameObject.layer = number1794;
			child.Method03076(number1794);
		}
	}

	public static T Method00992<T>(this GameObject gameObject237) where T : Component
	{
		GameObject gameObject = Method00992(gameObject237);
		string value;
		if (!dictionary50.TryGetValue(typeof(T), out value) || value == null)
		{
			value = Method03063<T>();
			dictionary50[typeof(T)] = value;
		}
		gameObject.name = value;
		return gameObject.AddComponent<T>();
	}

	public static T Method00992<T>(this GameObject gameObject238, bool flag887) where T : Component
	{
		GameObject gameObject = gameObject238.Method00992(flag887);
		string value;
		if (!dictionary50.TryGetValue(typeof(T), out value) || value == null)
		{
			value = Method03063<T>();
			dictionary50[typeof(T)] = value;
		}
		gameObject.name = value;
		return gameObject.AddComponent<T>();
	}

	public static T Method03077<T>(this GameObject gameObject239, int number1795 = int.MaxValue) where T : MonoBehaviour301
	{
		if (number1795 == int.MaxValue)
		{
			number1795 = Method03068(gameObject239);
		}
		T result = gameObject239.Method00992<T>();
		result.Method03192(100);
		result.Method05119(100);
		result.Method05455(number1795);
		return result;
	}

	public static MonoBehaviour183 Method03078(this GameObject gameObject240, Interface001 interface001_4, string text792, int number1796 = int.MaxValue)
	{
		UISpriteData uISpriteData = ((interface001_4 == null) ? null : interface001_4.Method00439(text792));
		MonoBehaviour183 monoBehaviour183_76 = gameObject240.Method03077<MonoBehaviour183>(number1796);
		monoBehaviour183_76.Method02788((uISpriteData != null && uISpriteData.hasBorder) ? MonoBehaviour119.Enum028.Sliced : MonoBehaviour119.Enum028.Simple);
		monoBehaviour183_76.Method03611(interface001_4);
		monoBehaviour183_76.Method03622(text792);
		return monoBehaviour183_76;
	}

	public static GameObject Method03079(GameObject gameObject241)
	{
		Transform transform = gameObject241.transform;
		while (true)
		{
			Transform parent = transform.parent;
			if (parent == null)
			{
				break;
			}
			transform = parent;
		}
		return transform.gameObject;
	}

	public static T Method03080<T>(GameObject gameObject242) where T : Component
	{
		if (gameObject242 == null)
		{
			return (T)null;
		}
		return gameObject242.GetComponentInParent<T>();
	}

	public static T Method03080<T>(Transform transform169) where T : Component
	{
		if (transform169 == null)
		{
			return (T)null;
		}
		return transform169.GetComponentInParent<T>();
	}

	public static void Method01179(UnityEngine.Object value235)
	{
		if (!value235)
		{
			return;
		}
		if (value235 is Transform)
		{
			Transform transform = value235 as Transform;
			GameObject gameObject = transform.gameObject;
			if (Application.isPlaying)
			{
				transform.parent = null;
				UnityEngine.Object.Destroy(gameObject);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(gameObject);
			}
		}
		else if (value235 is GameObject)
		{
			GameObject gameObject2 = value235 as GameObject;
			Transform transform2 = gameObject2.transform;
			if (Application.isPlaying)
			{
				transform2.parent = null;
				UnityEngine.Object.Destroy(gameObject2);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(gameObject2);
			}
		}
		else if (Application.isPlaying)
		{
			UnityEngine.Object.Destroy(value235);
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(value235);
		}
	}

	public static void Method03081(this Transform transform170)
	{
		bool isPlaying = Application.isPlaying;
		while (transform170.childCount != 0)
		{
			Transform child = transform170.GetChild(0);
			if (isPlaying)
			{
				child.parent = null;
				UnityEngine.Object.Destroy(child.gameObject);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(child.gameObject);
			}
		}
	}

	public static void Method03082(UnityEngine.Object value236)
	{
		if (value236 != null)
		{
			if (Application.isEditor)
			{
				UnityEngine.Object.DestroyImmediate(value236);
			}
			else
			{
				UnityEngine.Object.Destroy(value236);
			}
		}
	}

	public static void Method03083(string text793)
	{
		GameObject[] array = UnityEngine.Object.FindObjectsOfType(typeof(GameObject)) as GameObject[];
		int i = 0;
		for (int num = array.Length; i < num; i++)
		{
			array[i].SendMessage(text793, SendMessageOptions.DontRequireReceiver);
		}
	}

	public static void Method03083(string text794, object value237)
	{
		GameObject[] array = UnityEngine.Object.FindObjectsOfType(typeof(GameObject)) as GameObject[];
		int i = 0;
		for (int num = array.Length; i < num; i++)
		{
			array[i].SendMessage(text794, value237, SendMessageOptions.DontRequireReceiver);
		}
	}

	public static bool Method03084(Transform transform172, Transform transform171)
	{
		return transform171.IsChildOf(transform172);
	}

	private static void Method03085(Transform transform173)
	{
		Method03085(transform173, false);
	}

	private static void Method03085(Transform transform174, bool flag888)
	{
		Method03090(transform174.gameObject, true);
		if (!flag888)
		{
			return;
		}
		int i = 0;
		for (int childCount = transform174.childCount; i < childCount; i++)
		{
			Transform child = transform174.GetChild(i);
			if (child.gameObject.activeSelf)
			{
				return;
			}
		}
		int j = 0;
		for (int childCount2 = transform174.childCount; j < childCount2; j++)
		{
			Transform child2 = transform174.GetChild(j);
			Method03085(child2, true);
		}
	}

	private static void Method03086(Transform transform175)
	{
		Method03090(transform175.gameObject, false);
	}

	public static void Method01023(GameObject gameObject243, bool flag889)
	{
		Method01023(gameObject243, flag889, true);
	}

	public static void Method01023(GameObject gameObject244, bool flag891, bool flag890)
	{
		if ((bool)gameObject244)
		{
			if (flag891)
			{
				Method03085(gameObject244.transform, flag890);
				Method03087(gameObject244.transform);
			}
			else
			{
				Method03086(gameObject244.transform);
			}
		}
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	private static void Method03087(Transform transform176)
	{
		MonoBehaviour301 component = transform176.GetComponent<MonoBehaviour301>();
		if (component != null)
		{
			component.Method05479();
		}
		int i = 0;
		for (int childCount = transform176.childCount; i < childCount; i++)
		{
			Method03087(transform176.GetChild(i));
		}
	}

	public static void Method03088(GameObject gameObject245, bool flag892)
	{
		Transform transform = gameObject245.transform;
		if (flag892)
		{
			int i = 0;
			for (int childCount = transform.childCount; i < childCount; i++)
			{
				Transform child = transform.GetChild(i);
				Method03085(child);
			}
		}
		else
		{
			int j = 0;
			for (int childCount2 = transform.childCount; j < childCount2; j++)
			{
				Transform child2 = transform.GetChild(j);
				Method03086(child2);
			}
		}
	}

	[Obsolete("Use NGUITools.GetActive instead")]
	public static bool Method03089(Behaviour behaviour1)
	{
		return behaviour1 != null && behaviour1.enabled && behaviour1.gameObject.activeInHierarchy;
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static bool Method01027(Behaviour behaviour2)
	{
		return (bool)behaviour2 && behaviour2.enabled && behaviour2.gameObject.activeInHierarchy;
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public static bool Method01027(GameObject gameObject246)
	{
		return (bool)gameObject246 && gameObject246.activeInHierarchy;
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public static void Method03090(GameObject gameObject247, bool flag893)
	{
		gameObject247.SetActive(flag893);
	}

	public static void Method03091(GameObject gameObject248, int number1797)
	{
		gameObject248.layer = number1797;
		Transform transform = gameObject248.transform;
		int i = 0;
		for (int childCount = transform.childCount; i < childCount; i++)
		{
			Transform child = transform.GetChild(i);
			Method03091(child.gameObject, number1797);
		}
	}

	public static Vector3 Method03092(Vector3 vector3_283)
	{
		vector3_283.x = Mathf.Round(vector3_283.x);
		vector3_283.y = Mathf.Round(vector3_283.y);
		vector3_283.z = Mathf.Round(vector3_283.z);
		return vector3_283;
	}

	public static void Method03093(Transform transform177)
	{
		MonoBehaviour301 component = transform177.GetComponent<MonoBehaviour301>();
		if (component != null)
		{
			component.Method03093();
		}
		if (transform177.GetComponent<MonoBehaviour304>() == null && transform177.GetComponent<MonoBehaviour242>() == null)
		{
			transform177.localPosition = Method03092(transform177.localPosition);
			transform177.localScale = Method03092(transform177.localScale);
		}
		int i = 0;
		for (int childCount = transform177.childCount; i < childCount; i++)
		{
			Method03093(transform177.GetChild(i));
		}
	}

	public static void Method03094(this Camera camera33, Transform transform178, bool flag894 = false, bool flag895 = true)
	{
		Bounds bounds = Class155.Method03297(transform178, transform178, flag894, flag895);
		Vector3 vector = camera33.WorldToScreenPoint(transform178.position);
		Vector3 vector2 = vector + bounds.min;
		Vector3 vector3 = vector + bounds.max;
		int width = Screen.width;
		int height = Screen.height;
		Vector2 zero = Vector2.zero;
		if (vector2.x < 0f)
		{
			zero.x = 0f - vector2.x;
		}
		else if (vector3.x > (float)width)
		{
			zero.x = (float)width - vector3.x;
		}
		if (vector2.y < 0f)
		{
			zero.y = 0f - vector2.y;
		}
		else if (vector3.y > (float)height)
		{
			zero.y = (float)height - vector3.y;
		}
		if (zero.sqrMagnitude > 0f)
		{
			transform178.localPosition += new Vector3(zero.x, zero.y, 0f);
		}
	}

	public static void Method03094(this Camera camera34, Transform transform179, Vector3 vector3_284)
	{
		camera34.Method03094(transform179, transform179, vector3_284);
	}

	public static void Method03094(this Camera camera35, Transform transform181, Transform transform180, Vector3 vector3_285, bool flag896 = false)
	{
		Bounds bounds54;
		camera35.Method03094(transform181, transform180, vector3_285, out bounds54, flag896);
	}

	public static void Method03094(this Camera camera36, Transform transform183, Transform transform182, Vector3 vector3_286, out Bounds bounds20, bool flag897 = false)
	{
		bounds20 = Class155.Method03297(transform183, transform182, flag897);
		Vector3 min = bounds20.min;
		Vector3 max = bounds20.max;
		Vector3 size = bounds20.size;
		size.x += min.x;
		size.y -= max.y;
		if (camera36 != null)
		{
			vector3_286.x = Mathf.Clamp01(vector3_286.x / (float)Screen.width);
			vector3_286.y = Mathf.Clamp01(vector3_286.y / (float)Screen.height);
			float num = camera36.orthographicSize / transform183.parent.lossyScale.y;
			float num2 = (float)Screen.height * 0.5f / num;
			max = new Vector2(num2 * size.x / (float)Screen.width, num2 * size.y / (float)Screen.height);
			vector3_286.x = Mathf.Min(vector3_286.x, 1f - max.x);
			vector3_286.y = Mathf.Max(vector3_286.y, max.y);
			transform183.position = camera36.ViewportToWorldPoint(vector3_286);
			vector3_286 = transform183.localPosition;
			vector3_286.x = Mathf.Round(vector3_286.x);
			vector3_286.y = Mathf.Round(vector3_286.y);
		}
		else
		{
			if (vector3_286.x + size.x > (float)Screen.width)
			{
				vector3_286.x = (float)Screen.width - size.x;
			}
			if (vector3_286.y - size.y < 0f)
			{
				vector3_286.y = size.y;
			}
			vector3_286.x -= (float)Screen.width * 0.5f;
			vector3_286.y -= (float)Screen.height * 0.5f;
		}
		transform183.localPosition = vector3_286;
	}

	public static bool Method00698(string text795, byte[] arrayOfbyteValue54)
	{
		if (!Method03055())
		{
			return false;
		}
		string path = Application.persistentDataPath + "/" + text795;
		if (arrayOfbyteValue54 == null)
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			return true;
		}
		FileStream fileStream = null;
		try
		{
			fileStream = File.Create(path);
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError(ex.Message);
			return false;
		}
		fileStream.Write(arrayOfbyteValue54, 0, arrayOfbyteValue54.Length);
		fileStream.Close();
		return true;
	}

	public static byte[] Method00699(string text796)
	{
		if (!Method03055())
		{
			return null;
		}
		string path = Application.persistentDataPath + "/" + text796;
		if (File.Exists(path))
		{
			return File.ReadAllBytes(path);
		}
		return null;
	}

	public static Color Method03095(Color color65)
	{
		if (color65.a != 1f)
		{
			color65.r *= color65.a;
			color65.g *= color65.a;
			color65.b *= color65.a;
		}
		return color65;
	}

	public static void Method03096(GameObject gameObject249)
	{
		MonoBehaviour028[] componentsInChildren = gameObject249.GetComponentsInChildren<MonoBehaviour028>();
		int i = 0;
		for (int num = componentsInChildren.Length; i < num; i++)
		{
			componentsInChildren[i].Method00929();
		}
	}

	public static string Method03097()
	{
		TextEditor textEditor = new TextEditor();
		textEditor.Paste();
		return textEditor.content.text;
	}

	public static void Method03098(string text797)
	{
		TextEditor textEditor = new TextEditor();
		textEditor.content = new GUIContent(text797);
		textEditor.OnFocus();
		textEditor.Copy();
	}

	[Obsolete("Use NGUIText.EncodeColor instead")]
	public static string Method03099(Color color66)
	{
		return Class232.Method04680(color66);
	}

	[Obsolete("Use NGUIText.ParseColor instead")]
	public static Color Method03100(string text798, int number1798)
	{
		return Class232.Method04677(text798, number1798);
	}

	[Obsolete("Use NGUIText.StripSymbols instead")]
	public static string Method03101(string text799)
	{
		return Class232.Method03101(text799);
	}

	public static T Method03102<T>(this GameObject gameObject250) where T : Component
	{
		T val = gameObject250.GetComponent<T>();
		if (val == null)
		{
			val = gameObject250.AddComponent<T>();
		}
		return val;
	}

	public static Vector3[] Method00898(this Camera camera37)
	{
		return camera37.Method00898(Mathf.Lerp(camera37.nearClipPlane, camera37.farClipPlane, 0.5f), null);
	}

	public static Vector3[] Method00898(this Camera camera38, float number1799)
	{
		return camera38.Method00898(number1799, null);
	}

	public static Vector3[] Method00898(this Camera camera39, Transform transform184)
	{
		return camera39.Method00898(Mathf.Lerp(camera39.nearClipPlane, camera39.farClipPlane, 0.5f), transform184);
	}

	public static Vector3[] Method00898(this Camera camera40, float number1800, Transform transform185)
	{
		if (camera40.orthographic)
		{
			float orthographicSize = camera40.orthographicSize;
			float num = 0f - orthographicSize;
			float num2 = orthographicSize;
			float y = 0f - orthographicSize;
			float y2 = orthographicSize;
			Rect rect = camera40.rect;
			Vector2 vector = Method03107();
			float num3 = vector.x / vector.y;
			num3 *= rect.width / rect.height;
			num *= num3;
			num2 *= num3;
			Transform transform = camera40.transform;
			Quaternion rotation = transform.rotation;
			Vector3 position = transform.position;
			int num4 = Mathf.RoundToInt(vector.x);
			int num5 = Mathf.RoundToInt(vector.y);
			if ((num4 & 1) == 1)
			{
				position.x -= 1f / vector.x;
			}
			if ((num5 & 1) == 1)
			{
				position.y += 1f / vector.y;
			}
			arrayOfVector3_9[0] = rotation * new Vector3(num, 0f, number1800) + position;
			arrayOfVector3_9[1] = rotation * new Vector3(0f, y2, number1800) + position;
			arrayOfVector3_9[2] = rotation * new Vector3(num2, 0f, number1800) + position;
			arrayOfVector3_9[3] = rotation * new Vector3(0f, y, number1800) + position;
		}
		else
		{
			arrayOfVector3_9[0] = camera40.ViewportToWorldPoint(new Vector3(0f, 0.5f, number1800));
			arrayOfVector3_9[1] = camera40.ViewportToWorldPoint(new Vector3(0.5f, 1f, number1800));
			arrayOfVector3_9[2] = camera40.ViewportToWorldPoint(new Vector3(1f, 0.5f, number1800));
			arrayOfVector3_9[3] = camera40.ViewportToWorldPoint(new Vector3(0.5f, 0f, number1800));
		}
		if (transform185 != null)
		{
			for (int i = 0; i < 4; i++)
			{
				arrayOfVector3_9[i] = transform185.InverseTransformPoint(arrayOfVector3_9[i]);
			}
		}
		return arrayOfVector3_9;
	}

	public static Vector3[] Method03103(this Camera camera41)
	{
		float number3430 = Mathf.Lerp(camera41.nearClipPlane, camera41.farClipPlane, 0.5f);
		return camera41.Method03103(number3430, null);
	}

	public static Vector3[] Method03103(this Camera camera42, float number1801)
	{
		return camera42.Method03103(number1801, null);
	}

	public static Vector3[] Method03103(this Camera camera43, Transform transform186)
	{
		return camera43.Method03103(Mathf.Lerp(camera43.nearClipPlane, camera43.farClipPlane, 0.5f), transform186);
	}

	public static Vector3[] Method03103(this Camera camera44, float number1802, Transform transform187)
	{
		if (camera44.orthographic)
		{
			float orthographicSize = camera44.orthographicSize;
			float num = 0f - orthographicSize;
			float num2 = orthographicSize;
			float y = 0f - orthographicSize;
			float y2 = orthographicSize;
			Rect rect = camera44.rect;
			Vector2 vector = Method03107();
			float num3 = vector.x / vector.y;
			num3 *= rect.width / rect.height;
			num *= num3;
			num2 *= num3;
			Transform transform = camera44.transform;
			Quaternion rotation = transform.rotation;
			Vector3 position = transform.position;
			arrayOfVector3_9[0] = rotation * new Vector3(num, y, number1802) + position;
			arrayOfVector3_9[1] = rotation * new Vector3(num, y2, number1802) + position;
			arrayOfVector3_9[2] = rotation * new Vector3(num2, y2, number1802) + position;
			arrayOfVector3_9[3] = rotation * new Vector3(num2, y, number1802) + position;
		}
		else
		{
			arrayOfVector3_9[0] = camera44.ViewportToWorldPoint(new Vector3(0f, 0f, number1802));
			arrayOfVector3_9[1] = camera44.ViewportToWorldPoint(new Vector3(0f, 1f, number1802));
			arrayOfVector3_9[2] = camera44.ViewportToWorldPoint(new Vector3(1f, 1f, number1802));
			arrayOfVector3_9[3] = camera44.ViewportToWorldPoint(new Vector3(1f, 0f, number1802));
		}
		if (transform187 != null)
		{
			for (int i = 0; i < 4; i++)
			{
				arrayOfVector3_9[i] = transform187.InverseTransformPoint(arrayOfVector3_9[i]);
			}
		}
		return arrayOfVector3_9;
	}

	public static string Method03104(object value238, string text800)
	{
		if (value238 == null)
		{
			return "<null>";
		}
		string text = value238.GetType().ToString();
		int num = text.LastIndexOf('/');
		if (num > 0)
		{
			text = text.Substring(num + 1);
		}
		return (!string.IsNullOrEmpty(text800)) ? (text + "/" + text800) : text;
	}

	public static void Method00214<T>(GameObject gameObject251, string text801) where T : Component
	{
		T[] components = gameObject251.GetComponents<T>();
		T[] array = components;
		for (int i = 0; i < array.Length; i++)
		{
			T obj = array[i];
			MethodInfo method = obj.GetType().GetMethod(text801, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method != null)
			{
				method.Invoke(obj, null);
			}
		}
	}

	public static void Method03105<T>(GameObject gameObject252, string text802) where T : Component
	{
		Method00214<T>(gameObject252, text802);
		Transform transform = gameObject252.transform;
		int i = 0;
		for (int childCount = transform.childCount; i < childCount; i++)
		{
			Method03105<T>(transform.GetChild(i).gameObject, text802);
		}
	}

	public static void Method03106(GameObject gameObject253)
	{
		Method03105<MonoBehaviour301>(gameObject253, "Start");
		Method03105<MonoBehaviour416>(gameObject253, "Start");
		Method03105<MonoBehaviour301>(gameObject253, "Update");
		Method03105<MonoBehaviour416>(gameObject253, "Update");
		Method03105<MonoBehaviour416>(gameObject253, "LateUpdate");
	}

	public static Vector2 Method03107()
	{
		return new Vector2(Screen.width, Screen.height);
	}

	public static string Method03108(KeyCode keyCode15)
	{
		switch (keyCode15)
		{
		case KeyCode.None:
			return null;
		case KeyCode.Backspace:
			return "Backspace";
		case KeyCode.Tab:
			return "Tab";
		case KeyCode.Clear:
			return "Clear";
		case KeyCode.Return:
			return "Return";
		case KeyCode.Pause:
			return "PS";
		case KeyCode.Escape:
			return "Esc";
		case KeyCode.Space:
			return "Space";
		case KeyCode.Exclaim:
			return "!";
		case KeyCode.DoubleQuote:
			return "''";
		case KeyCode.Hash:
			return "#";
		case KeyCode.Dollar:
			return "$";
		case KeyCode.Ampersand:
			return "&";
		case KeyCode.Quote:
			return "'";
		case KeyCode.LeftParen:
			return "(";
		case KeyCode.RightParen:
			return ")";
		case KeyCode.Asterisk:
			return "*";
		case KeyCode.Plus:
			return "+";
		case KeyCode.Comma:
			return ",";
		case KeyCode.Minus:
			return "-";
		case KeyCode.Period:
			return ".";
		case KeyCode.Slash:
			return "/";
		case KeyCode.Alpha0:
			return "0";
		case KeyCode.Alpha1:
			return "1";
		case KeyCode.Alpha2:
			return "2";
		case KeyCode.Alpha3:
			return "3";
		case KeyCode.Alpha4:
			return "4";
		case KeyCode.Alpha5:
			return "5";
		case KeyCode.Alpha6:
			return "6";
		case KeyCode.Alpha7:
			return "7";
		case KeyCode.Alpha8:
			return "8";
		case KeyCode.Alpha9:
			return "9";
		case KeyCode.Colon:
			return ":";
		case KeyCode.Semicolon:
			return ";";
		case KeyCode.Less:
			return "<";
		case KeyCode.Equals:
			return "=";
		case KeyCode.Greater:
			return ">";
		case KeyCode.Question:
			return "?";
		case KeyCode.At:
			return "@";
		case KeyCode.LeftBracket:
			return "[";
		case KeyCode.Backslash:
			return "\\";
		case KeyCode.RightBracket:
			return "]";
		case KeyCode.Caret:
			return "^";
		case KeyCode.Underscore:
			return "_";
		case KeyCode.BackQuote:
			return "`";
		case KeyCode.A:
			return "A";
		case KeyCode.B:
			return "B";
		case KeyCode.C:
			return "C";
		case KeyCode.D:
			return "D";
		case KeyCode.E:
			return "E";
		case KeyCode.F:
			return "F";
		case KeyCode.G:
			return "G";
		case KeyCode.H:
			return "H";
		case KeyCode.I:
			return "I";
		case KeyCode.J:
			return "J";
		case KeyCode.K:
			return "K";
		case KeyCode.L:
			return "L";
		case KeyCode.M:
			return "M";
		case KeyCode.N:
			return "N";
		case KeyCode.O:
			return "O";
		case KeyCode.P:
			return "P";
		case KeyCode.Q:
			return "Q";
		case KeyCode.R:
			return "R";
		case KeyCode.S:
			return "S";
		case KeyCode.T:
			return "T";
		case KeyCode.U:
			return "U";
		case KeyCode.V:
			return "V";
		case KeyCode.W:
			return "W";
		case KeyCode.X:
			return "X";
		case KeyCode.Y:
			return "Y";
		case KeyCode.Z:
			return "Z";
		case KeyCode.Delete:
			return "Del";
		case KeyCode.Keypad0:
			return "K0";
		case KeyCode.Keypad1:
			return "K1";
		case KeyCode.Keypad2:
			return "K2";
		case KeyCode.Keypad3:
			return "K3";
		case KeyCode.Keypad4:
			return "K4";
		case KeyCode.Keypad5:
			return "K5";
		case KeyCode.Keypad6:
			return "K6";
		case KeyCode.Keypad7:
			return "K7";
		case KeyCode.Keypad8:
			return "K8";
		case KeyCode.Keypad9:
			return "K9";
		case KeyCode.KeypadPeriod:
			return "K.";
		case KeyCode.KeypadDivide:
			return "K/";
		case KeyCode.KeypadMultiply:
			return "K*";
		case KeyCode.KeypadMinus:
			return "K-";
		case KeyCode.KeypadPlus:
			return "K+";
		case KeyCode.KeypadEnter:
			return "KE";
		case KeyCode.KeypadEquals:
			return "KQ";
		case KeyCode.UpArrow:
			return "UP";
		case KeyCode.DownArrow:
			return "DN";
		case KeyCode.RightArrow:
			return "LT";
		case KeyCode.LeftArrow:
			return "RT";
		case KeyCode.Insert:
			return "Ins";
		case KeyCode.Home:
			return "Home";
		case KeyCode.End:
			return "End";
		case KeyCode.PageUp:
			return "PU";
		case KeyCode.PageDown:
			return "PD";
		case KeyCode.F1:
			return "F1";
		case KeyCode.F2:
			return "F2";
		case KeyCode.F3:
			return "F3";
		case KeyCode.F4:
			return "F4";
		case KeyCode.F5:
			return "F5";
		case KeyCode.F6:
			return "F6";
		case KeyCode.F7:
			return "F7";
		case KeyCode.F8:
			return "F8";
		case KeyCode.F9:
			return "F9";
		case KeyCode.F10:
			return "F10";
		case KeyCode.F11:
			return "F11";
		case KeyCode.F12:
			return "F12";
		case KeyCode.F13:
			return "F13";
		case KeyCode.F14:
			return "F14";
		case KeyCode.F15:
			return "F15";
		case KeyCode.Numlock:
			return "Num";
		case KeyCode.CapsLock:
			return "Cap";
		case KeyCode.ScrollLock:
			return "Scr";
		case KeyCode.RightShift:
			return "RS";
		case KeyCode.LeftShift:
			return "LS";
		case KeyCode.RightControl:
			return "RC";
		case KeyCode.LeftControl:
			return "LC";
		case KeyCode.RightAlt:
			return "RA";
		case KeyCode.LeftAlt:
			return "LA";
		case KeyCode.Mouse0:
			return "M0";
		case KeyCode.Mouse1:
			return "M1";
		case KeyCode.Mouse2:
			return "M2";
		case KeyCode.Mouse3:
			return "M3";
		case KeyCode.Mouse4:
			return "M4";
		case KeyCode.Mouse5:
			return "M5";
		case KeyCode.Mouse6:
			return "M6";
		case KeyCode.JoystickButton0:
			return "(A)";
		case KeyCode.JoystickButton1:
			return "(B)";
		case KeyCode.JoystickButton2:
			return "(X)";
		case KeyCode.JoystickButton3:
			return "(Y)";
		case KeyCode.JoystickButton4:
			return "(RB)";
		case KeyCode.JoystickButton5:
			return "(LB)";
		case KeyCode.JoystickButton6:
			return "(Back)";
		case KeyCode.JoystickButton7:
			return "(Start)";
		case KeyCode.JoystickButton8:
			return "(LS)";
		case KeyCode.JoystickButton9:
			return "(RS)";
		case KeyCode.JoystickButton10:
			return "J10";
		case KeyCode.JoystickButton11:
			return "J11";
		case KeyCode.JoystickButton12:
			return "J12";
		case KeyCode.JoystickButton13:
			return "J13";
		case KeyCode.JoystickButton14:
			return "J14";
		case KeyCode.JoystickButton15:
			return "J15";
		case KeyCode.JoystickButton16:
			return "J16";
		case KeyCode.JoystickButton17:
			return "J17";
		case KeyCode.JoystickButton18:
			return "J18";
		case KeyCode.JoystickButton19:
			return "J19";
		default:
			return null;
		}
	}

	public static KeyCode Method03109(string text803)
	{
		if (string.IsNullOrEmpty(text803))
		{
			return KeyCode.None;
		}
		switch (text803)
		{
		case "Backspace":
			return KeyCode.Backspace;
		case "Tab":
			return KeyCode.Tab;
		case "Clear":
			return KeyCode.Clear;
		case "Return":
			return KeyCode.Return;
		case "Pause":
			return KeyCode.Pause;
		case "Esc":
			return KeyCode.Escape;
		case "Space":
			return KeyCode.Space;
		case "!":
			return KeyCode.Exclaim;
		case "''":
			return KeyCode.DoubleQuote;
		case "#":
			return KeyCode.Hash;
		case "$":
			return KeyCode.Dollar;
		case "&":
			return KeyCode.Ampersand;
		case "'":
			return KeyCode.Quote;
		case "(":
			return KeyCode.LeftParen;
		case ")":
			return KeyCode.RightParen;
		case "*":
			return KeyCode.Asterisk;
		case "+":
			return KeyCode.Plus;
		case ",":
			return KeyCode.Comma;
		case "-":
			return KeyCode.Minus;
		case ".":
			return KeyCode.Period;
		case "/":
			return KeyCode.Slash;
		case "0":
			return KeyCode.Alpha0;
		case "1":
			return KeyCode.Alpha1;
		case "2":
			return KeyCode.Alpha2;
		case "3":
			return KeyCode.Alpha3;
		case "4":
			return KeyCode.Alpha4;
		case "5":
			return KeyCode.Alpha5;
		case "6":
			return KeyCode.Alpha6;
		case "7":
			return KeyCode.Alpha7;
		case "8":
			return KeyCode.Alpha8;
		case "9":
			return KeyCode.Alpha9;
		case ";//":
			return KeyCode.Colon;
		case ";":
			return KeyCode.Semicolon;
		case "<":
			return KeyCode.Less;
		case "=":
			return KeyCode.Equals;
		case ">":
			return KeyCode.Greater;
		case "?":
			return KeyCode.Question;
		case "@":
			return KeyCode.At;
		case "[":
			return KeyCode.LeftBracket;
		case "\\":
			return KeyCode.Backslash;
		case "]":
			return KeyCode.RightBracket;
		case "^":
			return KeyCode.Caret;
		case "_":
			return KeyCode.Underscore;
		case "`":
			return KeyCode.BackQuote;
		case "A":
			return KeyCode.A;
		case "B":
			return KeyCode.B;
		case "C":
			return KeyCode.C;
		case "D":
			return KeyCode.D;
		case "E":
			return KeyCode.E;
		case "F":
			return KeyCode.F;
		case "G":
			return KeyCode.G;
		case "H":
			return KeyCode.H;
		case "I":
			return KeyCode.I;
		case "J":
			return KeyCode.J;
		case "K":
			return KeyCode.K;
		case "L":
			return KeyCode.L;
		case "M":
			return KeyCode.M;
		case "N":
			return KeyCode.N;
		case "O":
			return KeyCode.O;
		case "P":
			return KeyCode.P;
		case "Q":
			return KeyCode.Q;
		case "R":
			return KeyCode.R;
		case "S":
			return KeyCode.S;
		case "T":
			return KeyCode.T;
		case "U":
			return KeyCode.U;
		case "V":
			return KeyCode.V;
		case "W":
			return KeyCode.W;
		case "X":
			return KeyCode.X;
		case "Y":
			return KeyCode.Y;
		case "Z":
			return KeyCode.Z;
		case "Del":
			return KeyCode.Delete;
		case "K0":
			return KeyCode.Keypad0;
		case "K1":
			return KeyCode.Keypad1;
		case "K2":
			return KeyCode.Keypad2;
		case "K3":
			return KeyCode.Keypad3;
		case "K4":
			return KeyCode.Keypad4;
		case "K5":
			return KeyCode.Keypad5;
		case "K6":
			return KeyCode.Keypad6;
		case "K7":
			return KeyCode.Keypad7;
		case "K8":
			return KeyCode.Keypad8;
		case "K9":
			return KeyCode.Keypad9;
		case "K.":
			return KeyCode.KeypadPeriod;
		case "K/":
			return KeyCode.KeypadDivide;
		case "K*":
			return KeyCode.KeypadMultiply;
		case "K-":
			return KeyCode.KeypadMinus;
		case "K+":
			return KeyCode.KeypadPlus;
		case "KE":
			return KeyCode.KeypadEnter;
		case "KQ":
			return KeyCode.KeypadEquals;
		case "UP":
			return KeyCode.UpArrow;
		case "DN":
			return KeyCode.DownArrow;
		case "LT":
			return KeyCode.RightArrow;
		case "RT":
			return KeyCode.LeftArrow;
		case "Ins":
			return KeyCode.Insert;
		case "Home":
			return KeyCode.Home;
		case "End":
			return KeyCode.End;
		case "PU":
			return KeyCode.PageUp;
		case "PD":
			return KeyCode.PageDown;
		case "F1":
			return KeyCode.F1;
		case "F2":
			return KeyCode.F2;
		case "F3":
			return KeyCode.F3;
		case "F4":
			return KeyCode.F4;
		case "F5":
			return KeyCode.F5;
		case "F6":
			return KeyCode.F6;
		case "F7":
			return KeyCode.F7;
		case "F8":
			return KeyCode.F8;
		case "F9":
			return KeyCode.F9;
		case "F10":
			return KeyCode.F10;
		case "F11":
			return KeyCode.F11;
		case "F12":
			return KeyCode.F12;
		case "F13":
			return KeyCode.F13;
		case "F14":
			return KeyCode.F14;
		case "F15":
			return KeyCode.F15;
		case "Num":
			return KeyCode.Numlock;
		case "Cap":
			return KeyCode.CapsLock;
		case "Scr":
			return KeyCode.ScrollLock;
		case "RS":
			return KeyCode.RightShift;
		case "LS":
			return KeyCode.LeftShift;
		case "RC":
			return KeyCode.RightControl;
		case "LC":
			return KeyCode.LeftControl;
		case "RA":
			return KeyCode.RightAlt;
		case "LA":
			return KeyCode.LeftAlt;
		case "M0":
			return KeyCode.Mouse0;
		case "M1":
			return KeyCode.Mouse1;
		case "M2":
			return KeyCode.Mouse2;
		case "M3":
			return KeyCode.Mouse3;
		case "M4":
			return KeyCode.Mouse4;
		case "M5":
			return KeyCode.Mouse5;
		case "M6":
			return KeyCode.Mouse6;
		case "(A)":
			return KeyCode.JoystickButton0;
		case "(B)":
			return KeyCode.JoystickButton1;
		case "(X)":
			return KeyCode.JoystickButton2;
		case "(Y)":
			return KeyCode.JoystickButton3;
		case "(RB)":
			return KeyCode.JoystickButton4;
		case "(LB)":
			return KeyCode.JoystickButton5;
		case "(Back)":
			return KeyCode.JoystickButton6;
		case "(Start)":
			return KeyCode.JoystickButton7;
		case "(LS)":
			return KeyCode.JoystickButton8;
		case "(RS)":
			return KeyCode.JoystickButton9;
		case "J10":
			return KeyCode.JoystickButton10;
		case "J11":
			return KeyCode.JoystickButton11;
		case "J12":
			return KeyCode.JoystickButton12;
		case "J13":
			return KeyCode.JoystickButton13;
		case "J14":
			return KeyCode.JoystickButton14;
		case "J15":
			return KeyCode.JoystickButton15;
		case "J16":
			return KeyCode.JoystickButton16;
		case "J17":
			return KeyCode.JoystickButton17;
		case "J18":
			return KeyCode.JoystickButton18;
		case "J19":
			return KeyCode.JoystickButton19;
		default:
			return KeyCode.None;
		}
	}

	public static T Method01353<T>(string text804, Delegate034<T> delegate034_1 = null) where T : MonoBehaviour301
	{
		MonoBehaviour301 value;
		if (dictionary51.TryGetValue(text804, out value) && (bool)value)
		{
			return (T)value;
		}
		if (monoBehaviour416_14 == null)
		{
			MonoBehaviour319 monoBehaviour319_8 = null;
			MonoBehaviour242 monoBehaviour242_7 = null;
			for (int i = 0; i < MonoBehaviour242.listOfMonoBehaviour242_1.Count; i++)
			{
				MonoBehaviour242 jIIJJJIIIJJIIJIIIIJJIJIJJJJJIIJIJIJJIIJIIIJJIJI2 = MonoBehaviour242.listOfMonoBehaviour242_1[i];
				if ((bool)jIIJJJIIIJJIIJIIIIJJIJIJJJJJIIJIJIJJIIJIIIJJIJI2)
				{
					MonoBehaviour319 jJIIIIIJJIJJJIIIIIJJJIJJIJJJIJIJIIJJJIJIIJIIIII2 = MonoBehaviour319.Method03060(jIIJJJIIIJJIIJIIIIJJIJIJJJJJIIJIJIJJIIJIIIJJIJI2.gameObject.layer);
					if ((bool)jJIIIIIJJIJJJIIIIIJJJIJJIJJJIJIJIIJJJIJIIJIIIII2 && jJIIIIIJJIJJJIIIIIJJJIJJIJJJIJIJIIJJJIJIIJIIIII2.Method00581().orthographic)
					{
						monoBehaviour319_8 = jJIIIIIJJIJJJIIIIIJJJIJJIJJJIJIJIIJJJIJIIJIIIII2;
						monoBehaviour242_7 = jIIJJJIIIJJIIJIIIIJJIJIJJJJJIIJIJIJJIIJIIIJJIJI2;
						break;
					}
				}
			}
			if (monoBehaviour319_8 == null)
			{
				monoBehaviour416_14 = Method03075(false, LayerMask.NameToLayer("UI"));
			}
			else
			{
				monoBehaviour416_14 = monoBehaviour242_7.gameObject.Method00992<MonoBehaviour416>();
			}
			monoBehaviour416_14.Method05455(100000);
			gameObject55 = monoBehaviour416_14.gameObject;
			gameObject55.name = "Immediate Mode GUI";
		}
		value = gameObject55.Method03077<T>();
		value.name = text804;
		dictionary51[text804] = value;
		if (delegate034_1 != null)
		{
			delegate034_1((T)value);
		}
		return (T)value;
	}

	public static Color Method03110(this Color color67)
	{
		if (colorSpace2 == ColorSpace.Uninitialized)
		{
			colorSpace2 = QualitySettings.activeColorSpace;
		}
		if (colorSpace2 == ColorSpace.Linear)
		{
			return new Color(Mathf.GammaToLinearSpace(color67.r), Mathf.GammaToLinearSpace(color67.g), Mathf.GammaToLinearSpace(color67.b), Mathf.GammaToLinearSpace(color67.a));
		}
		return color67;
	}

	public static Color Method03111(this Color color68)
	{
		if (colorSpace2 == ColorSpace.Uninitialized)
		{
			colorSpace2 = QualitySettings.activeColorSpace;
		}
		if (colorSpace2 == ColorSpace.Linear)
		{
			return new Color(Mathf.LinearToGammaSpace(color68.r), Mathf.LinearToGammaSpace(color68.g), Mathf.LinearToGammaSpace(color68.b), Mathf.LinearToGammaSpace(color68.a));
		}
		return color68;
	}

	public static bool Method03112(Interface001 interface001_5, Interface001 interface001_6)
	{
		if (interface001_5 == null || interface001_6 == null)
		{
			return false;
		}
		return interface001_5 == interface001_6 || interface001_5.Method00441(interface001_6) || interface001_6.Method00441(interface001_5);
	}

	public static void Method02277(Interface001 interface001_8, Interface001 interface001_7)
	{
		MonoBehaviour183[] array = Method03059<MonoBehaviour183>();
		int i = 0;
		for (int num = array.Length; i < num; i++)
		{
			MonoBehaviour183 monoBehaviour183_77 = array[i];
			if (monoBehaviour183_77.Method03618() == interface001_8)
			{
				monoBehaviour183_77.Method03611(interface001_7);
			}
		}
		MonoBehaviour321[] array2 = Resources.FindObjectsOfTypeAll<MonoBehaviour321>();
		int j = 0;
		for (int num2 = array2.Length; j < num2; j++)
		{
			MonoBehaviour321 monoBehaviour321_1 = array2[j];
			if (monoBehaviour321_1.get_atlas() == interface001_8)
			{
				monoBehaviour321_1.set_atlas(interface001_7);
			}
		}
		NGUIFont[] array3 = Resources.FindObjectsOfTypeAll<NGUIFont>();
		int k = 0;
		for (int num3 = array3.Length; k < num3; k++)
		{
			NGUIFont nGUIFont = array3[k];
			if (nGUIFont.atlas == interface001_8)
			{
				nGUIFont.atlas = interface001_7;
			}
		}
		MonoBehaviour419[] array4 = Method03059<MonoBehaviour419>();
		int l = 0;
		for (int num4 = array4.Length; l < num4; l++)
		{
			MonoBehaviour419 monoBehaviour419_176 = array4[l];
			if (monoBehaviour419_176.Method07176() != null && monoBehaviour419_176.Method03618() == interface001_8)
			{
				monoBehaviour419_176.Method03611(interface001_7);
			}
		}
	}

	public static bool Method03112(Interface011 interface011_2, Interface011 interface011_3)
	{
		if (interface011_2 == null || interface011_3 == null)
		{
			return false;
		}
		if (interface011_2.get_isDynamic() && interface011_3.get_isDynamic() && interface011_2.get_dynamicFont().fontNames[0] == interface011_3.get_dynamicFont().fontNames[0])
		{
			return true;
		}
		return interface011_2 == interface011_3 || interface011_2.Method00441(interface011_3) || interface011_3.Method00441(interface011_2);
	}
}
