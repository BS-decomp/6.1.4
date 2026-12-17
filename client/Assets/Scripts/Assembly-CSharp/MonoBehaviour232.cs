using UnityEngine;

public class MonoBehaviour232 : MonoBehaviour
{
	public struct Struct021
	{
		public string text174;

		public KeyCode keyCode3;
	}

	public struct Struct022
	{
		public string text175;

		public bool flag346;
	}

	public delegate void Delegate047(string text1088);

	public delegate void Delegate048(string text1089, float number2103);

	private static global::Class103<Struct021> class103_11 = new global::Class103<Struct021>();

	private static global::Class103<Struct022> class103_12 = new global::Class103<Struct022>();

	public static Delegate047 delegate047_1;

	public static Delegate047 delegate047_2;

	public static Delegate047 delegate047_3;

	public static Delegate048 delegate048_1;

	private static MonoBehaviour232 monoBehaviour232_1;

	private void Method00345()
	{
		monoBehaviour232_1 = this;
		Object.DontDestroyOnLoad(base.gameObject);
	}

	public static void Method04486(string text1090)
	{
		if (delegate047_1 != null)
		{
			delegate047_1(text1090);
		}
	}

	private void Method04487(string text1091, KeyCode keyCode22)
	{
		Struct021 struct021_1 = new Struct021
		{
			text174 = text1091,
			keyCode3 = keyCode22
		};
		class103_11.Method00212(struct021_1);
	}

	public static void Method04488(string text1092)
	{
		if (delegate047_3 != null)
		{
			delegate047_3(text1092);
		}
	}

	private void Start()
	{
		monoBehaviour232_1 = this;
		Object.DontDestroyOnLoad(base.gameObject);
	}

	public static void Method04489(string text1093)
	{
		if (delegate047_1 != null)
		{
			delegate047_1(text1093);
		}
	}

	private void Method04490(string text1094, KeyCode keyCode23)
	{
		Struct021 struct021_2 = new Struct021
		{
			text174 = text1094,
			keyCode3 = keyCode23
		};
		class103_11.Method00212(struct021_2);
	}

	private void Method04491(string text1095, bool flag1040)
	{
		Struct022 struct022_1 = new Struct022
		{
			text175 = text1095,
			flag346 = flag1040
		};
		class103_12.Method00212(struct022_1);
	}

	public static void Method00385()
	{
		if (monoBehaviour232_1 == null)
		{
			GameObject gameObject = new GameObject("InputManager");
			gameObject.AddComponent<MonoBehaviour232>();
		}
	}

	private void Method04492(string text1096, bool flag1041)
	{
		Struct022 struct022_2 = new Struct022
		{
			text175 = text1096,
			flag346 = flag1041
		};
		class103_12.Method00212(struct022_2);
	}

	private void Method00392()
	{
		monoBehaviour232_1 = this;
		Object.DontDestroyOnLoad(base.gameObject);
	}

	public static void Method04493(string text1097, float number2104)
	{
		if (delegate048_1 != null)
		{
			delegate048_1(text1097, number2104);
		}
	}

	private void Method00397()
	{
		monoBehaviour232_1 = this;
		Object.DontDestroyOnLoad(base.gameObject);
	}
}
