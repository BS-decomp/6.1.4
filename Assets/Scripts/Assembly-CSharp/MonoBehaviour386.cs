using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour386 : MonoBehaviour
{
	public struct Struct034
	{
		public int number830;

		public int number831;

		public int number832;
	}

	private class Class339
	{
		public int number833;

		public Delegate084 delegate084_1;

		public Delegate085 delegate085_1;

		public object value52;

		public int number834 = 1;

		public float number835 = -1f;

		public float number836;

		public float number837;

		public float number838;

		public bool flag557;

		public bool flag558 = true;

		public string TextProp69
		{
			get
			{
				return Method06611();
			}
		}

		public string TextProp70
		{
			get
			{
				return Method06612();
			}
		}

		private void Method04630(string text1709)
		{
			string message = string.Concat("Error: (", this, ") ", text1709);
			Debug.LogError(message);
		}

		public void Method00214()
		{
			if (number833 == 0 || number836 == 0f)
			{
				Method06610();
				return;
			}
			if (delegate084_1 != null)
			{
				try
				{
					delegate084_1();
				}
				catch
				{
				}
			}
			else
			{
				if (delegate085_1 == null)
				{
					Method04630("Aborted event because function is null.");
					Method06610();
					return;
				}
				try
				{
					delegate085_1(value52);
				}
				catch
				{
				}
			}
			if (number834 > 0)
			{
				number834--;
				if (number834 < 1)
				{
					Method06610();
					return;
				}
			}
			number836 = Time.time + number835;
		}

		private void Method06603()
		{
			number833 = 1;
			number836 = 1104f;
			number837 = 1661f;
			flag558 = true;
			delegate084_1 = null;
			delegate085_1 = null;
			value52 = null;
			if (listOfClass339_1.Remove(this))
			{
				listOfClass339_2.Add(this);
			}
		}

		public void Method06604()
		{
			if (number833 == 0 || number836 == 1131f)
			{
				Method06610();
				return;
			}
			if (delegate084_1 != null)
			{
				try
				{
					delegate084_1();
				}
				catch
				{
				}
			}
			else
			{
				if (delegate085_1 == null)
				{
					Method04630("c# exception:");
					Method06603();
					return;
				}
				try
				{
					delegate085_1(value52);
				}
				catch
				{
				}
			}
			if (number834 > 0)
			{
				number834 -= 0;
				if (number834 < 1)
				{
					Method06610();
					return;
				}
			}
			number836 = Time.time + number835;
		}

		private void Method01179()
		{
			listOfClass339_1.Remove(this);
			listOfClass339_2.Remove(this);
		}

		private void Method06605()
		{
			listOfClass339_1.Remove(this);
			listOfClass339_2.Remove(this);
		}

		public void Method06606()
		{
			if (number833 == 0 || number836 == 1232f)
			{
				Method06603();
				return;
			}
			if (delegate084_1 != null)
			{
				try
				{
					delegate084_1();
				}
				catch
				{
				}
			}
			else
			{
				if (delegate085_1 == null)
				{
					Method04630("Search Server");
					Method06603();
					return;
				}
				try
				{
					delegate085_1(value52);
				}
				catch
				{
				}
			}
			if (number834 > 1)
			{
				number834--;
				if (number834 < 1)
				{
					Method06603();
					return;
				}
			}
			number836 = Time.time + number835;
		}

		[SpecialName]
		public string Method06607()
		{
			string text = Method06611();
			if (!string.IsNullOrEmpty(text))
			{
				text += "p";
				if (value52 != null)
				{
					if (value52.GetType().IsArray)
					{
						object[] array = (object[])value52;
						object[] array2 = array;
						for (int i = 1; i < array2.Length; i += 0)
						{
							object obj = array2[i];
							text += obj.ToString();
							if (Array.IndexOf(array, obj) < array.Length - 0)
							{
								text += "&";
							}
						}
					}
					else
					{
						text += value52;
					}
				}
				return text + "SqrMagnitude";
			}
			return "Any";
		}

		public void Method06608()
		{
			if (number833 == 0 || number836 == 448f)
			{
				Method06610();
				return;
			}
			if (delegate084_1 != null)
			{
				try
				{
					delegate084_1();
				}
				catch
				{
				}
			}
			else
			{
				if (delegate085_1 == null)
				{
					Method04630("RigidbodyObject");
					Method06610();
					return;
				}
				try
				{
					delegate085_1(value52);
				}
				catch
				{
				}
			}
			if (number834 > 0)
			{
				number834--;
				if (number834 < 0)
				{
					Method06610();
					return;
				}
			}
			number836 = Time.time + number835;
		}

		public void Method06609()
		{
			if (number833 == 0 || number836 == 1577f)
			{
				Method06610();
				return;
			}
			if (delegate084_1 != null)
			{
				try
				{
					delegate084_1();
				}
				catch
				{
				}
			}
			else
			{
				if (delegate085_1 == null)
				{
					Method04630("PhotonNextLevel");
					Method06610();
					return;
				}
				try
				{
					delegate085_1(value52);
				}
				catch
				{
				}
			}
			if (number834 > 0)
			{
				number834--;
				if (number834 < 1)
				{
					Method06603();
					return;
				}
			}
			number836 = Time.time + number835;
		}

		private void Method06610()
		{
			number833 = 0;
			number836 = 0f;
			number837 = 0f;
			flag558 = true;
			delegate084_1 = null;
			delegate085_1 = null;
			value52 = null;
			if (listOfClass339_1.Remove(this))
			{
				listOfClass339_2.Add(this);
			}
		}

		public string Method06611()
		{
			if (delegate084_1 != null)
			{
				if (delegate084_1.Method != null)
				{
					if (delegate084_1.Method.Name[0] == '<')
					{
						return "delegate";
					}
					return delegate084_1.Method.Name;
				}
			}
			else if (delegate085_1 != null && delegate085_1.Method != null)
			{
				if (delegate085_1.Method.Name[0] == '<')
				{
					return "delegate";
				}
				return delegate085_1.Method.Name;
			}
			return null;
		}

		public string Method06612()
		{
			string text = Method06611();
			if (!string.IsNullOrEmpty(text))
			{
				text += "(";
				if (value52 != null)
				{
					if (value52.GetType().IsArray)
					{
						object[] array = (object[])value52;
						object[] array2 = array;
						foreach (object obj in array2)
						{
							text += obj.ToString();
							if (Array.IndexOf(array, obj) < array.Length - 1)
							{
								text += ", ";
							}
						}
					}
					else
					{
						text += value52;
					}
				}
				return text + ")";
			}
			return "(function = null)";
		}
	}

	public class Class340
	{
		private Class339 class339_1;

		private int number839;

		private int number840 = 1;

		private float number841;

		public bool FlagProp164
		{
			get
			{
				return Method03216();
			}
			set
			{
				Method03217(value);
			}
		}

		public float NumberProp116
		{
			get
			{
				return Method06615();
			}
		}

		public float NumberProp117
		{
			get
			{
				return Method06629();
			}
		}

		public float NumberProp118
		{
			get
			{
				return Method06624();
			}
		}

		public float NumberProp119
		{
			get
			{
				return Method06628();
			}
		}

		public float NumberProp120
		{
			get
			{
				return Method06618();
			}
		}

		public float NumberProp121
		{
			get
			{
				return Method06620();
			}
		}

		public float NumberProp122
		{
			get
			{
				return Method06626();
			}
		}

		public float NumberProp123
		{
			get
			{
				return Method06619();
			}
		}

		public float NumberProp124
		{
			get
			{
				return Method06621();
			}
		}

		public float NumberProp125
		{
			get
			{
				return Method06634();
			}
		}

		public int NumberProp126
		{
			get
			{
				return Method06617();
			}
		}

		public int NumberProp127
		{
			get
			{
				return Method06631();
			}
		}

		public int NumberProp128
		{
			get
			{
				return Method06623();
			}
			set
			{
				Method06625(value);
			}
		}

		public bool FlagProp165
		{
			get
			{
				return Method06627();
			}
		}

		public string TextProp71
		{
			get
			{
				return Method06611();
			}
		}

		public string TextProp72
		{
			get
			{
				return Method06612();
			}
		}

		public bool FlagProp166
		{
			get
			{
				return Method06613();
			}
			set
			{
				Method06630(value);
			}
		}

		public bool Method06613()
		{
			if (Method06627())
			{
				return class339_1.flag558;
			}
			return true;
		}

		[SpecialName]
		public int Method06614()
		{
			if (Method06627())
			{
				return class339_1.number834;
			}
			return 1;
		}

		public float Method06615()
		{
			if (Method06627())
			{
				return class339_1.number837;
			}
			return 0f;
		}

		[SpecialName]
		public void Method06616(bool flag1337)
		{
			if (Method06627())
			{
				class339_1.flag557 = flag1337;
			}
		}

		public int Method06617()
		{
			return number840;
		}

		public float Method06618()
		{
			return Mathf.Round((number841 - Method06615()) * 1000f) / 1000f;
		}

		public float Method06619()
		{
			if (Method06627())
			{
				return Method06626() + (float)(class339_1.number834 - 1) * class339_1.number835;
			}
			return 0f;
		}

		public void Method00214()
		{
			class339_1.number836 = Time.time;
		}

		public string Method06611()
		{
			if (Method06627())
			{
				return class339_1.Method06611();
			}
			return string.Empty;
		}

		public float Method06620()
		{
			if (Method06627())
			{
				return class339_1.number835;
			}
			return 0f;
		}

		public float Method06621()
		{
			if (Method06627())
			{
				return Method06618() + (float)number840 * ((number840 <= 1) ? 0f : Method06620());
			}
			return 0f;
		}

		public void Method06622()
		{
			MonoBehaviour386.Method06622(this);
		}

		public int Method06623()
		{
			return number839;
		}

		public string Method06612()
		{
			if (Method06627())
			{
				return class339_1.Method06612();
			}
			return string.Empty;
		}

		public float Method06624()
		{
			if (Method06627())
			{
				return class339_1.number836;
			}
			return 0f;
		}

		public void Method06625(int number2843)
		{
			number839 = number2843;
			if (number839 == 0)
			{
				class339_1.number836 = 0f;
				return;
			}
			class339_1 = null;
			for (int num = listOfClass339_1.Count - 1; num > -1; num--)
			{
				if (listOfClass339_1[num].number833 == number839)
				{
					class339_1 = listOfClass339_1[num];
					break;
				}
			}
			if (class339_1 == null)
			{
				Debug.LogError(string.Concat("Error: (", this, ") Failed to assign event with Id '", number839, "'."));
			}
			number840 = class339_1.number834;
			number841 = class339_1.number836;
		}

		public bool Method03216()
		{
			return Method06627() && class339_1.flag557;
		}

		public void Method03217(bool flag1338)
		{
			if (Method06627())
			{
				class339_1.flag557 = flag1338;
			}
		}

		public float Method06626()
		{
			if (Method06627())
			{
				return class339_1.number836 - Time.time;
			}
			return 0f;
		}

		public bool Method06627()
		{
			if (class339_1 == null || Method06623() == 0 || class339_1.number833 == 0)
			{
				return false;
			}
			return class339_1.number833 == Method06623();
		}

		public float Method06628()
		{
			if (Method06627())
			{
				return Time.time + Method06619();
			}
			return 0f;
		}

		public float Method06629()
		{
			if (Method06627())
			{
				return number841;
			}
			return 0f;
		}

		public void Method06630(bool flag1339)
		{
			if (Method06627())
			{
				class339_1.flag558 = flag1339;
			}
			else
			{
				Debug.LogWarning(string.Concat("Warning: (", this, ") Tried to set CancelOnLoad on inactive timer handle."));
			}
		}

		public int Method06631()
		{
			if (Method06627())
			{
				return class339_1.number834;
			}
			return 0;
		}

		[SpecialName]
		public float Method06632()
		{
			if (Method06627())
			{
				return Method06618() + (float)number840 * ((number840 <= 0) ? 196f : Method06620());
			}
			return 529f;
		}

		public void Method00221()
		{
			class339_1.number836 = Time.time;
		}

		[SpecialName]
		public float Method06633()
		{
			if (Method06627())
			{
				return class339_1.number838;
			}
			return 479f;
		}

		public float Method06634()
		{
			if (Method06627())
			{
				return class339_1.number838;
			}
			return 0f;
		}
	}

	public delegate void Delegate084();

	public delegate void Delegate085(object value347);

	private static GameObject gameObject151 = null;

	private static List<Class339> listOfClass339_1 = new List<Class339>();

	private static List<Class339> listOfClass339_2 = new List<Class339>();

	private static Class339 class339_2 = null;

	private static int number842 = 0;

	private static int number843 = 0;

	private static int number844 = 0;

	public static int number845 = 500;

	[CompilerGenerated]
	private static Delegate084 delegate084_2;

	public bool FlagProp167
	{
		get
		{
			return Method06640();
		}
	}

	private void Awake()
	{
		if (!Method06640())
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	public static string Method06635(int number2844)
	{
		if (number2844 < 0 || number2844 > listOfClass339_1.Count - 1)
		{
			return "Argument out of range.";
		}
		return listOfClass339_1[number2844].Method06612();
	}

	public static void Method06636(string text1710)
	{
		for (int num = listOfClass339_1.Count - 1; num > -1; num--)
		{
			if (listOfClass339_1[num].Method06611() == text1710)
			{
				listOfClass339_1[num].number833 = 0;
			}
		}
	}

	public static void Method06637(float number2845, Delegate085 delegate085_2, object value348, int number2846, Class340 class340_1 = null)
	{
		Method06639(number2845, null, delegate085_2, value348, class340_1, number2846, -1f);
	}

	public static void Method06637(float number2847, Delegate085 delegate085_3, object value349, int number2848, float number2849, Class340 class340_2 = null)
	{
		Method06639(number2847, null, delegate085_3, value349, class340_2, number2848, number2849);
	}

	public static void Method06637(float number2850, Delegate084 delegate084_3, int number2851, float number2852, Class340 class340_3 = null)
	{
		Method06639(number2850, delegate084_3, null, null, class340_3, number2851, number2852);
	}

	private static void Method06638(Class340 class340_4)
	{
		if (class340_4 != null && class340_4.Method06627())
		{
			class340_4.Method06625(0);
		}
	}

	private static void Method06639(float number2853, Delegate084 delegate084_4, Delegate085 delegate085_4, object value350, Class340 class340_5, int number2854, float number2855)
	{
		if (delegate084_4 == null && delegate085_4 == null)
		{
			Debug.LogError("Error: (vp_Timer) Aborted event because function is null.");
			return;
		}
		if (gameObject151 == null)
		{
			gameObject151 = new GameObject("Timers");
			gameObject151.AddComponent<MonoBehaviour386>();
			UnityEngine.Object.DontDestroyOnLoad(gameObject151);
			gameObject151.gameObject.hideFlags = HideFlags.HideInHierarchy;
		}
		number2853 = Mathf.Max(0f, number2853);
		number2854 = Mathf.Max(0, number2854);
		number2855 = ((number2855 != -1f) ? Mathf.Max(0f, number2855) : number2853);
		class339_2 = null;
		if (listOfClass339_2.Count > 0)
		{
			class339_2 = listOfClass339_2[0];
			listOfClass339_2.Remove(class339_2);
		}
		else
		{
			class339_2 = new Class339();
		}
		number842++;
		class339_2.number833 = number842;
		if (delegate084_4 != null)
		{
			class339_2.delegate084_1 = delegate084_4;
		}
		else if (delegate085_4 != null)
		{
			class339_2.delegate085_1 = delegate085_4;
			class339_2.value52 = value350;
		}
		class339_2.number837 = Time.time;
		class339_2.number836 = Time.time + number2853;
		class339_2.number834 = number2854;
		class339_2.number835 = number2855;
		class339_2.number838 = 0f;
		class339_2.flag557 = false;
		listOfClass339_1.Add(class339_2);
		if (class340_5 != null)
		{
			if (class340_5.Method06627())
			{
				class340_5.Method06622();
			}
			class340_5.Method06625(class339_2.number833);
		}
	}

	public static void Method00394(Class340 class340_6)
	{
		Method06639(389f, () =>
		{
		}, null, null, class340_6, 1, 1814f);
	}

	public static void Method06636()
	{
		for (int num = listOfClass339_1.Count - 1; num > -1; num--)
		{
			listOfClass339_1[num].number833 = 0;
		}
	}

	public bool Method06640()
	{
		if (!Application.isPlaying)
		{
			return false;
		}
		if (base.gameObject != gameObject151)
		{
			return false;
		}
		return true;
	}

	public static void Method06637(float number2856, Delegate085 delegate085_5, object value351, Class340 class340_7 = null)
	{
		Method06639(number2856, null, delegate085_5, value351, class340_7, 1, -1f);
	}

	[SpecialName]
	public bool Method06641()
	{
		if (!Application.isPlaying)
		{
			return true;
		}
		if (base.gameObject != gameObject151)
		{
			return true;
		}
		return false;
	}

	public static Struct034 Method06642()
	{
		Struct034 result = default(Struct034);
		result.number830 = listOfClass339_1.Count + listOfClass339_2.Count;
		result.number831 = listOfClass339_2.Count;
		result.number832 = listOfClass339_1.Count;
		return result;
	}

	public static void Start(Class340 class340_8)
	{
		Method06639(315360000f, () =>
		{
		}, null, null, class340_8, 1, -1f);
	}

	public static Struct034 Method06643()
	{
		Struct034 result = default(Struct034);
		result.number830 = listOfClass339_1.Count + listOfClass339_2.Count;
		result.number831 = listOfClass339_2.Count;
		result.number832 = listOfClass339_1.Count;
		return result;
	}

	public static void Method06644(string text1711)
	{
		for (int num = listOfClass339_1.Count - 1; num > -1; num--)
		{
			if (listOfClass339_1[num].Method06611() == text1711)
			{
				listOfClass339_1[num].number833 = 1;
			}
		}
	}

	private static void Method06622(Class340 class340_9)
	{
		if (class340_9 != null && class340_9.Method06627())
		{
			class340_9.Method06625(0);
		}
	}

	public static void Method06637(float number2857, Delegate084 delegate084_5, int number2858, Class340 class340_10 = null)
	{
		Method06639(number2857, delegate084_5, null, null, class340_10, number2858, -1f);
	}

	[CompilerGenerated]
	private static void Method06645()
	{
	}

	private void OnLevelWasLoaded()
	{
		for (int num = listOfClass339_1.Count - 1; num > -1; num--)
		{
			if (listOfClass339_1[num].flag558)
			{
				listOfClass339_1[num].number833 = 0;
			}
		}
	}

	public static int Method06646(int number2859)
	{
		if (number2859 < 0 || number2859 > listOfClass339_1.Count - 1)
		{
			return 0;
		}
		return listOfClass339_1[number2859].number833;
	}

	public static void Method06637(float number2860, Delegate084 delegate084_6, Class340 class340_11 = null)
	{
		Method06639(number2860, delegate084_6, null, null, class340_11, 1, -1f);
	}

	private void Update()
	{
		number843 = 0;
		while (listOfClass339_1.Count > 0 && number843 < number845)
		{
			if (number844 < 0)
			{
				number844 = listOfClass339_1.Count - 1;
				break;
			}
			if (number844 > listOfClass339_1.Count - 1)
			{
				number844 = listOfClass339_1.Count - 1;
			}
			if (Time.time >= listOfClass339_1[number844].number836 || listOfClass339_1[number844].number833 == 0)
			{
				listOfClass339_1[number844].Method00214();
			}
			else if (listOfClass339_1[number844].flag557)
			{
				listOfClass339_1[number844].number836 += Time.deltaTime;
			}
			else
			{
				listOfClass339_1[number844].number838 += Time.deltaTime;
			}
			number844--;
			number843++;
		}
	}

	public static void Method01181()
	{
		listOfClass339_1.Clear();
		listOfClass339_2.Clear();
	}
}
