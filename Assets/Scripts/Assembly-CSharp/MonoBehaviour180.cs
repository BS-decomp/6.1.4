using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

[AddComponentMenu("NGUI/UI/Input Field")]
public class MonoBehaviour180 : MonoBehaviour
{
	[Attribute007]
	public enum Enum043
	{
		Standard = 0,
		AutoCorrect = 1,
		Password = 2
	}

	[Attribute007]
	public enum Enum044
	{
		None = 0,
		Integer = 1,
		Float = 2,
		Alphanumeric = 3,
		Username = 4,
		Name = 5,
		Filename = 6
	}

	[Attribute007]
	public enum Enum045
	{
		Default = 0,
		ASCIICapable = 1,
		NumbersAndPunctuation = 2,
		URL = 3,
		NumberPad = 4,
		PhonePad = 5,
		NamePhonePad = 6,
		EmailAddress = 7
	}

	[Attribute007]
	public enum Enum046
	{
		Default = 0,
		Submit = 1,
		NewLine = 2
	}

	public delegate char Delegate039(string text964, int number1941, char value252);

	private GameObject gameObject79;

	public static MonoBehaviour180 monoBehaviour180_6;

	public static MonoBehaviour180 monoBehaviour180_7;

	public MonoBehaviour419 monoBehaviour419_97;

	public Enum043 enum043_1;

	public Enum046 enum046_1;

	public Enum045 enum045_1;

	public bool flag259;

	[NonSerialized]
	public bool flag260 = true;

	public bool flag261;

	public Enum044 enum044_1;

	public int number364;

	public string text147;

	[SerializeField]
	[HideInInspector]
	private GameObject selectOnTab;

	public Color color18 = Color.white;

	public Color color19 = new Color(1f, 1f, 1f, 0.8f);

	public Color color20 = new Color(1f, 223f / 255f, 141f / 255f, 0.5f);

	public List<EventDelegate> listOfEventDelegate20 = new List<EventDelegate>();

	public List<EventDelegate> listOfEventDelegate21 = new List<EventDelegate>();

	public Delegate039 delegate039_1;

	[SerializeField]
	[HideInInspector]
	protected string mValue;

	[NonSerialized]
	protected string text148 = string.Empty;

	[NonSerialized]
	protected Color color21 = Color.white;

	[NonSerialized]
	protected float number365;

	[NonSerialized]
	protected bool flag262 = true;

	[NonSerialized]
	protected Class232.Enum067 enum067_2 = Class232.Enum067.Left;

	[NonSerialized]
	protected bool flag263 = true;

	protected static int number366;

	protected static string text149 = string.Empty;

	protected static TouchScreenKeyboard touchScreenKeyboard1;

	private static bool flag264;

	[NonSerialized]
	protected int number367;

	[NonSerialized]
	protected int number368;

	[NonSerialized]
	protected MonoBehaviour250 monoBehaviour250_15;

	[NonSerialized]
	protected MonoBehaviour250 monoBehaviour250_16;

	[NonSerialized]
	protected Texture2D texture12;

	[NonSerialized]
	protected float number369;

	[NonSerialized]
	protected float number370;

	[NonSerialized]
	protected string text150 = string.Empty;

	[NonSerialized]
	protected int number371 = -1;

	[NonSerialized]
	protected int number372 = -1;

	[NonSerialized]
	protected bool flag265;

	[NonSerialized]
	private MonoBehaviour319 monoBehaviour319_3;

	[NonSerialized]
	private bool flag266;

	private static int number373;

	[NonSerialized]
	public Action callback131;

	[NonSerialized]
	public Action callback132;

	public string TextProp32
	{
		get
		{
			return Method03805();
		}
		set
		{
			Method03811(value);
		}
	}

	public Color ColorProp5
	{
		get
		{
			return Method03827();
		}
		set
		{
			Method03821(value);
		}
	}

	public bool FlagProp84
	{
		get
		{
			return Method03800();
		}
	}

	[Obsolete("Use UIInput.value instead")]
	public string TextProp33
	{
		get
		{
			return Method03808();
		}
		set
		{
			Method03820(value);
		}
	}

	public string TextProp34
	{
		get
		{
			return Method00578();
		}
		set
		{
			Method00577(value);
		}
	}

	[Obsolete("Use UIInput.isSelected instead")]
	public bool FlagProp85
	{
		get
		{
			return Method03828();
		}
		set
		{
			Method03795(value);
		}
	}

	public bool FlagProp86
	{
		get
		{
			return Method03816();
		}
		set
		{
			Method03797(value);
		}
	}

	public int NumberProp59
	{
		get
		{
			return Method03819();
		}
		set
		{
			Method03833(value);
		}
	}

	public int NumberProp60
	{
		get
		{
			return Method03814();
		}
		set
		{
			Method03799(value);
		}
	}

	public int NumberProp61
	{
		get
		{
			return Method03831();
		}
		set
		{
			Method03829(value);
		}
	}

	public MonoBehaviour250 MonoBehaviour250Prop1
	{
		get
		{
			return Method03815();
		}
	}

	protected virtual void Method00450(string text965)
	{
		string text = Method03823();
		string text2 = Method03813();
		int length = text2.Length;
		StringBuilder stringBuilder = new StringBuilder(text.Length + text2.Length + text965.Length);
		stringBuilder.Append(text);
		int i = 0;
		for (int length2 = text965.Length; i < length2; i++)
		{
			char c = text965[i];
			if (c == '\b')
			{
				Method03798();
				continue;
			}
			if (number364 > 0 && stringBuilder.Length + length >= number364)
			{
				break;
			}
			if (delegate039_1 != null)
			{
				c = delegate039_1(stringBuilder.ToString(), stringBuilder.Length, c);
			}
			else if (enum044_1 != Enum044.None)
			{
				c = Method00057(stringBuilder.ToString(), stringBuilder.Length, c);
			}
			if (c != 0)
			{
				stringBuilder.Append(c);
			}
		}
		number367 = stringBuilder.Length;
		number368 = number367;
		int j = 0;
		for (int length3 = text2.Length; j < length3; j++)
		{
			char c2 = text2[j];
			if (delegate039_1 != null)
			{
				c2 = delegate039_1(stringBuilder.ToString(), stringBuilder.Length, c2);
			}
			else if (enum044_1 != Enum044.None)
			{
				c2 = Method00057(stringBuilder.ToString(), stringBuilder.Length, c2);
			}
			if (c2 != 0)
			{
				stringBuilder.Append(c2);
			}
		}
		mValue = stringBuilder.ToString();
		Method03826();
		Method03822();
	}

	public void Method03795(bool flag981)
	{
		Method03797(flag981);
	}

	protected string Method03796()
	{
		if (string.IsNullOrEmpty(mValue) || number367 == number368)
		{
			return string.Empty;
		}
		int num = Mathf.Min(number367, number368);
		int num2 = Mathf.Max(number367, number368);
		return mValue.Substring(num, num2 - num);
	}

	public void Method03797(bool flag982)
	{
		if (!flag982)
		{
			if (Method03816())
			{
				MonoBehaviour319.Method05705(null);
			}
		}
		else
		{
			MonoBehaviour319.Method05705(base.gameObject);
		}
	}

	protected void Method03798()
	{
		if (string.IsNullOrEmpty(mValue))
		{
			return;
		}
		if (number367 == number368)
		{
			if (number367 < 1)
			{
				return;
			}
			number368--;
		}
		Method00450(string.Empty);
	}

	public void Method03799(int number1942)
	{
		if (Method03816() && (touchScreenKeyboard1 == null || Method03800()))
		{
			number367 = number1942;
			Method03826();
		}
	}

	public bool Method03800()
	{
		return flag259 && monoBehaviour419_97 != null && !monoBehaviour419_97.Method07175() && enum043_1 != Enum043.Password;
	}

	protected virtual void Method03801()
	{
		if ((bool)monoBehaviour250_15)
		{
			monoBehaviour250_15.enabled = false;
		}
		if ((bool)monoBehaviour250_16)
		{
			monoBehaviour250_16.enabled = false;
		}
		if ((bool)texture12)
		{
			Class147.Method01179(texture12);
			texture12 = null;
		}
	}

	public void Method03802()
	{
		if (Class147.Method01027(this))
		{
			mValue = Method00578();
			if (monoBehaviour180_6 == null)
			{
				monoBehaviour180_6 = this;
				EventDelegate.Method00214(listOfEventDelegate20);
				monoBehaviour180_6 = null;
			}
			Method03832(mValue);
		}
	}

	[SpecialName]
	public int Method03803()
	{
		if (touchScreenKeyboard1 != null && !Method03800())
		{
			return 0;
		}
		return (!Method03816()) ? Method00578().Length : number367;
	}

	[SpecialName]
	public MonoBehaviour250 Method03804()
	{
		return monoBehaviour250_16;
	}

	public string Method03805()
	{
		if (flag262)
		{
			Method00385();
		}
		return text148;
	}

	protected virtual void Method00675(GameObject gameObject273, bool flag983)
	{
		if (!(gameObject79 != gameObject273) && flag983 && Method03816() && monoBehaviour419_97 != null && (MonoBehaviour319.Method05733() == MonoBehaviour319.Enum078.Mouse || MonoBehaviour319.Method05733() == MonoBehaviour319.Enum078.Touch))
		{
			Method03829(Method03834());
			if (!Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.RightShift))
			{
				Method03799(number368);
			}
		}
	}

	protected void Method03806()
	{
		if (flag262)
		{
			Method00385();
		}
		if (monoBehaviour419_97 != null)
		{
			monoBehaviour419_97.Method07127(flag266);
		}
		if (monoBehaviour419_97 != null && Class147.Method01027(this))
		{
			mValue = Method00578();
			if (touchScreenKeyboard1 != null)
			{
				flag264 = false;
				touchScreenKeyboard1.active = false;
				touchScreenKeyboard1 = null;
			}
			if (string.IsNullOrEmpty(mValue))
			{
				monoBehaviour419_97.Method03820(text148);
				monoBehaviour419_97.Method02946(color21);
			}
			else
			{
				monoBehaviour419_97.Method03820(mValue);
			}
			Input.imeCompositionMode = IMECompositionMode.Auto;
			monoBehaviour419_97.Method07101(enum067_2);
		}
		monoBehaviour180_7 = null;
		Method03826();
		if (flag261)
		{
			Method03802();
		}
	}

	protected void Method00385()
	{
		if (flag262 && monoBehaviour419_97 != null)
		{
			flag262 = false;
			text148 = monoBehaviour419_97.Method03808();
			color21 = monoBehaviour419_97.Method02947();
			flag266 = monoBehaviour419_97.Method07172();
			if (monoBehaviour419_97.Method07132() == Class232.Enum067.Justified)
			{
				monoBehaviour419_97.Method07101(Class232.Enum067.Left);
				Debug.LogWarning("Input fields using labels with justified alignment are not supported at this time", this);
			}
			enum067_2 = monoBehaviour419_97.Method07132();
			number365 = monoBehaviour419_97.Method00902().localPosition.x;
			Method03826();
		}
	}

	public void Method03807()
	{
		Method03832(mValue);
	}

	protected char Method00057(string text966, int number1943, char value253)
	{
		if (enum044_1 == Enum044.None || !base.enabled)
		{
			return value253;
		}
		if (enum044_1 == Enum044.Integer)
		{
			if (value253 >= '0' && value253 <= '9')
			{
				return value253;
			}
			if (value253 == '-' && number1943 == 0 && !text966.Contains("-"))
			{
				return value253;
			}
		}
		else if (enum044_1 == Enum044.Float)
		{
			if (value253 >= '0' && value253 <= '9')
			{
				return value253;
			}
			if (value253 == '-' && number1943 == 0 && !text966.Contains("-"))
			{
				return value253;
			}
			if (value253 == '.' && !text966.Contains("."))
			{
				return value253;
			}
		}
		else if (enum044_1 == Enum044.Alphanumeric)
		{
			if (value253 >= 'A' && value253 <= 'Z')
			{
				return value253;
			}
			if (value253 >= 'a' && value253 <= 'z')
			{
				return value253;
			}
			if (value253 >= '0' && value253 <= '9')
			{
				return value253;
			}
		}
		else if (enum044_1 == Enum044.Username)
		{
			if (value253 >= 'A' && value253 <= 'Z')
			{
				return (char)(value253 - 65 + 97);
			}
			if (value253 >= 'a' && value253 <= 'z')
			{
				return value253;
			}
			if (value253 >= '0' && value253 <= '9')
			{
				return value253;
			}
		}
		else
		{
			if (enum044_1 == Enum044.Filename)
			{
				switch (value253)
				{
				case ':':
					return '\0';
				case '/':
					return '\0';
				case '\\':
					return '\0';
				case '<':
					return '\0';
				case '>':
					return '\0';
				case '|':
					return '\0';
				case '^':
					return '\0';
				case '*':
					return '\0';
				case ';':
					return '\0';
				case '"':
					return '\0';
				case '`':
					return '\0';
				case '\t':
					return '\0';
				case '\n':
					return '\0';
				default:
					return value253;
				}
			}
			if (enum044_1 == Enum044.Name)
			{
				char c = ((text966.Length <= 0) ? ' ' : text966[Mathf.Clamp(number1943, 0, text966.Length - 1)]);
				char c2 = ((text966.Length <= 0) ? '\n' : text966[Mathf.Clamp(number1943 + 1, 0, text966.Length - 1)]);
				if (value253 >= 'a' && value253 <= 'z')
				{
					if (c == ' ')
					{
						return (char)(value253 - 97 + 65);
					}
					return value253;
				}
				if (value253 >= 'A' && value253 <= 'Z')
				{
					if (c != ' ' && c != '\'')
					{
						return (char)(value253 - 65 + 97);
					}
					return value253;
				}
				switch (value253)
				{
				case '\'':
					if (c != ' ' && c != '\'' && c2 != '\'' && !text966.Contains("'"))
					{
						return value253;
					}
					break;
				case ' ':
					if (c != ' ' && c != '\'' && c2 != ' ' && c2 != '\'')
					{
						return value253;
					}
					break;
				}
			}
		}
		return '\0';
	}

	public string Method03808()
	{
		return Method00578();
	}

	[SpecialName]
	public string Method03809()
	{
		return Method00578();
	}

	private void OnEnable()
	{
		MonoBehaviour319.delegate074_1 = (MonoBehaviour319.Delegate074)Delegate.Combine(MonoBehaviour319.delegate074_1, new MonoBehaviour319.Delegate074(Method00674));
		MonoBehaviour319.delegate072_3 = (MonoBehaviour319.Delegate072)Delegate.Combine(MonoBehaviour319.delegate072_3, new MonoBehaviour319.Delegate072(Method02360));
		MonoBehaviour319.delegate072_2 = (MonoBehaviour319.Delegate072)Delegate.Combine(MonoBehaviour319.delegate072_2, new MonoBehaviour319.Delegate072(Method00675));
		MonoBehaviour319.delegate076_1 = (MonoBehaviour319.Delegate076)Delegate.Combine(MonoBehaviour319.delegate076_1, new MonoBehaviour319.Delegate076(Method03264));
	}

	public void Method03810()
	{
		if (!string.IsNullOrEmpty(text147))
		{
			string text = mValue.Replace("\\n", "\n");
			mValue = string.Empty;
			Method00577((!PlayerPrefs.HasKey(text147)) ? text : PlayerPrefs.GetString(text147));
		}
	}

	public void Method03811(string text967)
	{
		if (flag262)
		{
			Method00385();
		}
		text148 = text967;
		Method03826();
	}

	private void OnDisable()
	{
		Method03801();
		MonoBehaviour319.delegate074_1 = (MonoBehaviour319.Delegate074)Delegate.Remove(MonoBehaviour319.delegate074_1, new MonoBehaviour319.Delegate074(Method00674));
		MonoBehaviour319.delegate072_3 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_3, new MonoBehaviour319.Delegate072(Method02360));
		MonoBehaviour319.delegate072_2 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_2, new MonoBehaviour319.Delegate072(Method00675));
		MonoBehaviour319.delegate076_1 = (MonoBehaviour319.Delegate076)Delegate.Remove(MonoBehaviour319.delegate076_1, new MonoBehaviour319.Delegate076(Method03264));
	}

	public string Method00578()
	{
		if (flag262)
		{
			Method00385();
		}
		return mValue;
	}

	protected void Method03812()
	{
		number372 = Time.frameCount;
		monoBehaviour180_7 = this;
		if (flag262)
		{
			Method00385();
		}
		if (monoBehaviour419_97 != null)
		{
			flag266 = monoBehaviour419_97.Method07172();
			monoBehaviour419_97.Method07127(false);
		}
		if (monoBehaviour419_97 != null && Class147.Method01027(this))
		{
			number371 = Time.frameCount;
		}
	}

	protected string Method03813()
	{
		int num = Mathf.Max(number367, number368);
		return (!string.IsNullOrEmpty(mValue) && num < mValue.Length) ? mValue.Substring(num) : string.Empty;
	}

	public int Method03814()
	{
		if (touchScreenKeyboard1 != null && !Method03800())
		{
			return 0;
		}
		return (!Method03816()) ? Method00578().Length : number367;
	}

	public MonoBehaviour250 Method03815()
	{
		return monoBehaviour250_16;
	}

	public bool Method03816()
	{
		return monoBehaviour180_7 == this;
	}

	protected int Method03817()
	{
		Vector3[] array = monoBehaviour419_97.Method00915();
		Ray ray = MonoBehaviour319.Method05689();
		float enter;
		return new Plane(array[0], array[1], array[7]).Raycast(ray, out enter) ? (number366 + monoBehaviour419_97.Method07113(ray.GetPoint(enter), true)) : 0;
	}

	private void Method03264(GameObject gameObject274, KeyCode keyCode18)
	{
		if (gameObject79 != gameObject274)
		{
			return;
		}
		int frameCount = Time.frameCount;
		if (number373 == frameCount)
		{
			return;
		}
		if (monoBehaviour319_3 != null && (keyCode18 == monoBehaviour319_3.keyCode8 || keyCode18 == monoBehaviour319_3.keyCode9))
		{
			number373 = frameCount;
			Method03797(false);
		}
		else if (keyCode18 == KeyCode.Tab)
		{
			number373 = frameCount;
			Method03797(false);
			MonoBehaviour216 component = GetComponent<MonoBehaviour216>();
			if (component != null)
			{
				component.Method03264(KeyCode.Tab);
			}
		}
	}

	public void Method03818()
	{
		Method03797(false);
	}

	public int Method03819()
	{
		if (touchScreenKeyboard1 != null && !Method03800())
		{
			return Method00578().Length;
		}
		return (!Method03816()) ? Method00578().Length : number368;
	}

	public void Method00577(string text968)
	{
		Method00210(text968);
	}

	public void Method03820(string text969)
	{
		Method00577(text969);
	}

	public void Start()
	{
		gameObject79 = base.gameObject;
		if (flag265)
		{
			return;
		}
		if (selectOnTab != null)
		{
			MonoBehaviour216 component = GetComponent<MonoBehaviour216>();
			if (component == null)
			{
				component = base.gameObject.AddComponent<MonoBehaviour216>();
				component.gameObject92 = selectOnTab;
			}
			selectOnTab = null;
			Class147.Method03065(this);
		}
		if (flag263 && !string.IsNullOrEmpty(text147))
		{
			Method03810();
		}
		else
		{
			Method00577(mValue.Replace("\\n", "\n"));
		}
		flag265 = true;
	}

	public void Method03821(Color color74)
	{
		color21 = color74;
		if (!Method03816())
		{
			monoBehaviour419_97.Method02946(color74);
		}
	}

	protected void Method03822()
	{
		if (monoBehaviour180_6 == null && EventDelegate.Method00216(listOfEventDelegate21))
		{
			monoBehaviour180_6 = this;
			EventDelegate.Method00214(listOfEventDelegate21);
			monoBehaviour180_6 = null;
		}
	}

	protected string Method03823()
	{
		int num = Mathf.Min(number367, number368, mValue.Length);
		return (!string.IsNullOrEmpty(mValue) && num >= 0) ? mValue.Substring(0, num) : string.Empty;
	}

	public void Method00210(string text970, bool flag984 = true)
	{
		if (flag262)
		{
			Method00385();
		}
		if (text970 == Method00578())
		{
			return;
		}
		number366 = 0;
		if (Application.platform == RuntimePlatform.BB10Player)
		{
			text970 = text970.Replace("\\b", "\b");
		}
		text970 = Method00057(text970);
		if (Method03816() && touchScreenKeyboard1 != null && text150 != text970)
		{
			touchScreenKeyboard1.text = text970;
			text150 = text970;
		}
		if (!(mValue != text970))
		{
			return;
		}
		mValue = text970;
		flag263 = false;
		if (Method03816())
		{
			if (string.IsNullOrEmpty(text970))
			{
				number367 = 0;
				number368 = 0;
			}
			else
			{
				number367 = text970.Length;
				number368 = number367;
			}
		}
		else if (flag265)
		{
			Method03832(text970);
		}
		Method03826();
		if (flag984)
		{
			Method03822();
		}
	}

	[SpecialName]
	public void Method03824(Color color75)
	{
		color21 = color75;
		if (!Method03816())
		{
			monoBehaviour419_97.Method02946(color75);
		}
	}

	protected void Method03825()
	{
		if (flag262 && monoBehaviour419_97 != null)
		{
			flag262 = true;
			text148 = monoBehaviour419_97.Method03808();
			color21 = monoBehaviour419_97.Method02947();
			flag266 = monoBehaviour419_97.Method07172();
			if (monoBehaviour419_97.Method07132() == Class232.Enum067.Automatic)
			{
				monoBehaviour419_97.Method07101(Class232.Enum067.Left);
				Debug.LogWarning("NotificationText", this);
			}
			enum067_2 = monoBehaviour419_97.Method07132();
			number365 = monoBehaviour419_97.Method00902().localPosition.x;
			Method03826();
		}
	}

	public void Method03826()
	{
		if (!(monoBehaviour419_97 != null))
		{
			return;
		}
		if (flag262)
		{
			Method00385();
		}
		bool flag = Method03816();
		string text = Method00578();
		bool flag2 = string.IsNullOrEmpty(text) && string.IsNullOrEmpty(Input.compositionString);
		monoBehaviour419_97.Method02946((!flag2 || flag) ? color18 : color21);
		string text2;
		if (flag2)
		{
			text2 = ((!flag) ? text148 : string.Empty);
			monoBehaviour419_97.Method07101(enum067_2);
		}
		else
		{
			if (enum043_1 == Enum043.Password)
			{
				text2 = string.Empty;
				string text3 = "*";
				Interface011 interface011_15 = monoBehaviour419_97.Method07176();
				if (interface011_15 != null && interface011_15.get_bmFont() != null && interface011_15.get_bmFont().Method00043(42) == null)
				{
					text3 = "x";
				}
				int i = 0;
				for (int length = text.Length; i < length; i++)
				{
					text2 += text3;
				}
			}
			else
			{
				text2 = text;
			}
			int num = (flag ? Mathf.Min(text2.Length, Method03819()) : 0);
			string text4 = text2.Substring(0, num);
			if (flag)
			{
				text4 += Input.compositionString;
			}
			text2 = text4 + text2.Substring(num, text2.Length - num);
			if (flag && monoBehaviour419_97.Method07131() == MonoBehaviour419.Enum101.ClampContent && monoBehaviour419_97.Method07179() == 1)
			{
				int num2 = monoBehaviour419_97.Method04691(text2);
				if (num2 == 0)
				{
					number366 = 0;
					monoBehaviour419_97.Method07101(enum067_2);
				}
				else if (num < number366)
				{
					number366 = num;
					monoBehaviour419_97.Method07101(Class232.Enum067.Left);
				}
				else if (num2 < number366)
				{
					number366 = num2;
					monoBehaviour419_97.Method07101(Class232.Enum067.Left);
				}
				else
				{
					num2 = monoBehaviour419_97.Method04691(text2.Substring(0, num));
					if (num2 > number366)
					{
						number366 = num2;
						monoBehaviour419_97.Method07101(Class232.Enum067.Right);
					}
				}
				if (number366 != 0)
				{
					text2 = text2.Substring(number366, text2.Length - number366);
				}
			}
			else
			{
				number366 = 0;
				monoBehaviour419_97.Method07101(enum067_2);
			}
		}
		monoBehaviour419_97.Method03820(text2);
		if (flag && (touchScreenKeyboard1 == null || Method03800()))
		{
			int num3 = number367 - number366;
			int num4 = number368 - number366;
			if (texture12 == null)
			{
				texture12 = new Texture2D(2, 2, TextureFormat.ARGB32, false);
				for (int j = 0; j < 2; j++)
				{
					for (int k = 0; k < 2; k++)
					{
						texture12.SetPixel(k, j, Color.white);
					}
				}
				texture12.Apply();
			}
			if (num3 != num4)
			{
				if (monoBehaviour250_15 == null)
				{
					monoBehaviour250_15 = monoBehaviour419_97.Method00901().Method03077<MonoBehaviour250>();
					monoBehaviour250_15.name = "Input Highlight";
					monoBehaviour250_15.Method02411(texture12);
					monoBehaviour250_15.flag412 = false;
					monoBehaviour250_15.Method03614(monoBehaviour419_97.Method03629());
					monoBehaviour250_15.Method00923(monoBehaviour419_97.Method00902());
				}
				else
				{
					monoBehaviour250_15.Method03614(monoBehaviour419_97.Method03629());
					monoBehaviour250_15.Method02411(texture12);
					monoBehaviour250_15.Method00063();
					monoBehaviour250_15.enabled = true;
				}
			}
			if (monoBehaviour250_16 == null)
			{
				monoBehaviour250_16 = monoBehaviour419_97.Method00901().Method03077<MonoBehaviour250>();
				monoBehaviour250_16.name = "Input Caret";
				monoBehaviour250_16.Method02411(texture12);
				monoBehaviour250_16.flag412 = false;
				monoBehaviour250_16.Method03614(monoBehaviour419_97.Method03629());
				monoBehaviour250_16.Method00923(monoBehaviour419_97.Method00902());
			}
			else
			{
				monoBehaviour250_16.Method03614(monoBehaviour419_97.Method03629());
				monoBehaviour250_16.Method02411(texture12);
				monoBehaviour250_16.Method00063();
				monoBehaviour250_16.enabled = true;
			}
			if (num3 != num4)
			{
				monoBehaviour419_97.Method07161(num3, num4, monoBehaviour250_16.class108_1, monoBehaviour250_15.class108_1, color19, color20);
				monoBehaviour250_15.enabled = monoBehaviour250_15.class108_1.Method02261();
			}
			else
			{
				monoBehaviour419_97.Method07161(num3, num4, monoBehaviour250_16.class108_1, null, color19, color20);
				if (monoBehaviour250_15 != null)
				{
					monoBehaviour250_15.enabled = false;
				}
			}
			number369 = MonoBehaviour366.Method01119() + 0.5f;
			number370 = monoBehaviour419_97.number71;
		}
		else
		{
			Method03801();
		}
	}

	public Color Method03827()
	{
		if (flag262)
		{
			Method00385();
		}
		return color21;
	}

	protected virtual void Update()
	{
		if (!Method03816() || number372 == Time.frameCount)
		{
			return;
		}
		if (flag262)
		{
			Method00385();
		}
		if (flag264)
		{
			if (touchScreenKeyboard1 != null && !touchScreenKeyboard1.active)
			{
				return;
			}
			flag264 = false;
		}
		if (number371 != -1 && number371 != Time.frameCount)
		{
			number371 = -1;
			number368 = ((!string.IsNullOrEmpty(mValue)) ? mValue.Length : 0);
			number366 = 0;
			number367 = ((!flag260) ? number368 : 0);
			monoBehaviour419_97.Method02946(color18);
			RuntimePlatform platform = Application.platform;
			if (platform == RuntimePlatform.IPhonePlayer || platform == RuntimePlatform.Android)
			{
				TouchScreenKeyboardType touchScreenKeyboardType1;
				string text;
				if (Method03800())
				{
					TouchScreenKeyboard.hideInput = true;
					touchScreenKeyboardType1 = (TouchScreenKeyboardType)enum045_1;
					text = "|";
				}
				else if (enum043_1 == Enum043.Password)
				{
					TouchScreenKeyboard.hideInput = false;
					touchScreenKeyboardType1 = (TouchScreenKeyboardType)enum045_1;
					text = mValue;
					number367 = number368;
				}
				else
				{
					TouchScreenKeyboard.hideInput = false;
					touchScreenKeyboardType1 = (TouchScreenKeyboardType)enum045_1;
					text = mValue;
					number367 = number368;
				}
				flag264 = true;
				touchScreenKeyboard1 = ((enum043_1 != Enum043.Password) ? TouchScreenKeyboard.Open(text, touchScreenKeyboardType1, !Method03800() && enum043_1 == Enum043.AutoCorrect, monoBehaviour419_97.Method07175() && !flag259, false, false, Method03805()) : TouchScreenKeyboard.Open(text, touchScreenKeyboardType1, false, false, true));
			}
			else
			{
				Vector2 compositionCursorPos = ((!(MonoBehaviour319.monoBehaviour319_4 != null) || !(MonoBehaviour319.monoBehaviour319_4.Method00581() != null)) ? monoBehaviour419_97.Method00915()[0] : MonoBehaviour319.monoBehaviour319_4.Method00581().WorldToScreenPoint(monoBehaviour419_97.Method00915()[0]));
				compositionCursorPos.y = (float)Screen.height - compositionCursorPos.y;
				Input.imeCompositionMode = IMECompositionMode.On;
				Input.compositionCursorPos = compositionCursorPos;
			}
			Method03826();
			if (string.IsNullOrEmpty(Input.inputString))
			{
				return;
			}
		}
		if (touchScreenKeyboard1 != null)
		{
			string text2 = ((!touchScreenKeyboard1.done && touchScreenKeyboard1.active) ? touchScreenKeyboard1.text : text150);
			if (Method03800())
			{
				if (text2 != "|")
				{
					if (!string.IsNullOrEmpty(text2))
					{
						Method00450(text2.Substring(1));
					}
					else if (!touchScreenKeyboard1.done && touchScreenKeyboard1.active)
					{
						Method03798();
					}
					touchScreenKeyboard1.text = "|";
				}
			}
			else if (text150 != text2)
			{
				text150 = text2;
				if (!touchScreenKeyboard1.done && touchScreenKeyboard1.active)
				{
					Method00577(text2);
				}
			}
			if (touchScreenKeyboard1.done || !touchScreenKeyboard1.active)
			{
				if (!touchScreenKeyboard1.wasCanceled)
				{
					Method03802();
				}
				touchScreenKeyboard1 = null;
				Method03797(false);
				text150 = string.Empty;
			}
		}
		else
		{
			string compositionString = Input.compositionString;
			if (string.IsNullOrEmpty(compositionString) && !string.IsNullOrEmpty(Input.inputString))
			{
				string inputString = Input.inputString;
				for (int i = 0; i < inputString.Length; i++)
				{
					char c = inputString[i];
					if (c >= ' ' && c != '\uf700' && c != '\uf701' && c != '\uf702' && c != '\uf703' && c != '\uf728')
					{
						Method00450(c.ToString());
					}
				}
			}
			if (text149 != compositionString)
			{
				number368 = ((!string.IsNullOrEmpty(compositionString)) ? (mValue.Length + compositionString.Length) : number367);
				text149 = compositionString;
				Method03826();
				Method03822();
			}
		}
		if (monoBehaviour250_16 != null && number369 < MonoBehaviour366.Method01119())
		{
			number369 = MonoBehaviour366.Method01119() + 0.5f;
			monoBehaviour250_16.enabled = !monoBehaviour250_16.enabled;
		}
		if (Method03816() && number370 != monoBehaviour419_97.number71)
		{
			Method03826();
		}
		if (monoBehaviour319_3 == null)
		{
			monoBehaviour319_3 = MonoBehaviour319.Method03060(base.gameObject.layer);
		}
		if (!(monoBehaviour319_3 != null))
		{
			return;
		}
		bool flag = false;
		if (monoBehaviour419_97.Method07175())
		{
			bool flag2 = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
			flag = ((enum046_1 != Enum046.Submit) ? (!flag2) : flag2);
		}
		if (MonoBehaviour319.delegate061_1(monoBehaviour319_3.keyCode6) || (monoBehaviour319_3.keyCode6 == KeyCode.Return && MonoBehaviour319.delegate061_1(KeyCode.KeypadEnter)))
		{
			if (flag)
			{
				Method00450("\n");
			}
			else
			{
				if (MonoBehaviour319.class299_3.gameObject116 != null)
				{
					MonoBehaviour319.class299_3.enum079_1 = MonoBehaviour319.Enum079.None;
				}
				MonoBehaviour319.Method05713(monoBehaviour319_3.keyCode6);
				Method03802();
			}
		}
		if (MonoBehaviour319.delegate061_1(monoBehaviour319_3.keyCode7) || (monoBehaviour319_3.keyCode7 == KeyCode.Return && MonoBehaviour319.delegate061_1(KeyCode.KeypadEnter)))
		{
			if (flag)
			{
				Method00450("\n");
			}
			else
			{
				if (MonoBehaviour319.class299_3.gameObject116 != null)
				{
					MonoBehaviour319.class299_3.enum079_1 = MonoBehaviour319.Enum079.None;
				}
				MonoBehaviour319.Method05713(monoBehaviour319_3.keyCode7);
				Method03802();
			}
		}
		if (!monoBehaviour319_3.flag456 && MonoBehaviour319.delegate061_2(KeyCode.Tab))
		{
			Method03264(gameObject79, KeyCode.Tab);
		}
	}

	public bool Method03828()
	{
		return Method03816();
	}

	public void Method03829(int number1944)
	{
		if (Method03816() && (touchScreenKeyboard1 == null || Method03800()))
		{
			number368 = number1944;
			Method03826();
		}
	}

	public string Method00057(string text971)
	{
		if (string.IsNullOrEmpty(text971))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(text971.Length);
		for (int i = 0; i < text971.Length; i++)
		{
			char c = text971[i];
			if (delegate039_1 != null)
			{
				c = delegate039_1(stringBuilder.ToString(), stringBuilder.Length, c);
			}
			else if (enum044_1 != Enum044.None)
			{
				c = Method00057(stringBuilder.ToString(), stringBuilder.Length, c);
			}
			if (c != 0)
			{
				stringBuilder.Append(c);
			}
		}
		if (number364 > 0 && stringBuilder.Length > number364)
		{
			return stringBuilder.ToString(0, number364);
		}
		return stringBuilder.ToString();
	}

	public void Method03830()
	{
		Method03832(mValue);
	}

	public int Method03831()
	{
		if (touchScreenKeyboard1 != null && !Method03800())
		{
			return Method00578().Length;
		}
		return (!Method03816()) ? Method00578().Length : number368;
	}

	protected void Method03832(string text972)
	{
		if (!string.IsNullOrEmpty(text147))
		{
			if (string.IsNullOrEmpty(text972))
			{
				PlayerPrefs.DeleteKey(text147);
			}
			else
			{
				PlayerPrefs.SetString(text147, text972);
			}
		}
	}

	protected virtual void Method02360(GameObject gameObject275, bool flag985)
	{
		if (gameObject79 != gameObject275)
		{
			return;
		}
		if (flag985)
		{
			if (monoBehaviour419_97 != null)
			{
				monoBehaviour419_97.Method07096(false);
			}
			Method03812();
		}
		else
		{
			Method03806();
		}
	}

	protected virtual void Method00674(GameObject gameObject276, Vector2 vector2_134)
	{
		if (!(gameObject79 != gameObject276) && monoBehaviour419_97 != null && (MonoBehaviour319.Method05733() == MonoBehaviour319.Enum078.Mouse || MonoBehaviour319.Method05733() == MonoBehaviour319.Enum078.Touch))
		{
			Method03829(Method03834());
		}
	}

	public void Method03833(int number1945)
	{
		if (Method03816() && (touchScreenKeyboard1 == null || Method03800()))
		{
			number368 = number1945;
			Method03826();
		}
	}

	protected int Method03834()
	{
		Vector3[] array = monoBehaviour419_97.Method00915();
		Ray ray = MonoBehaviour319.Method05689();
		float enter;
		return new Plane(array[0], array[1], array[2]).Raycast(ray, out enter) ? (number366 + monoBehaviour419_97.Method07113(ray.GetPoint(enter), false)) : 0;
	}
}
