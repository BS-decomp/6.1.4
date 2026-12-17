using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

public class MonoBehaviour039 : MonoBehaviour109
{
	public class Class034
	{
		public int number92;

		public int number93;

		public int number94;

		public int number95;
	}

	private sealed class Class035 : IDisposable, IEnumerator, IEnumerator<object>
	{
		internal StringBuilder stringBuilder1;

		internal StringBuilder stringBuilder3;

		internal Class012[] arrayOfClass012_1;

		internal List<Class012> listOfClass012_1;

		internal List<Class012> listOfClass012_2;

		internal List<string> listOfText3;

		internal byte byteValue6;

		internal byte byteValue7;

		internal int number96;

		internal int number97;

		internal MonoBehaviour082 monoBehaviour082_1;

		internal int number98;

		internal MonoBehaviour082 monoBehaviour082_2;

		internal int number99;

		internal object value14;

		internal MonoBehaviour039 monoBehaviour039_1;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return value14;
			}
		}

		[DebuggerHidden]
		public void Dispose()
		{
			number99 = -1;
		}

		public void Method01196()
		{
			throw new NotSupportedException();
		}

		[SpecialName]
		private object Method01197()
		{
			return value14;
		}

		public void Method01198()
		{
			number99 = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		[SpecialName]
		private object Method01199()
		{
			return value14;
		}

		public bool MoveNext()
		{
			uint uintValue50 = (uint)number99;
			number99 = -1;
			switch (uintValue50)
			{
			case 0u:
				monoBehaviour039_1.gameObject22.SetActive(true);
				stringBuilder1 = new StringBuilder();
				stringBuilder3 = new StringBuilder();
				if (Class033.Method01084().Method05823())
				{
					stringBuilder1.Append(Class033.Method01084().Method00771().Replace("off", Class214.Method00607("Official Servers")));
				}
				else
				{
					stringBuilder1.Append(Class033.Method01084().Method00771());
				}
				stringBuilder1.Append(" | ");
				if (Class033.Method01084().Method05811() == GameMode.Only)
				{
					stringBuilder1.Append(Class214.Method00607(Class033.Method01084().Method05811().ToString()) + " (" + MonoBehaviour096.Method02527(Class033.Method01084().Method05813()) + ")");
				}
				else
				{
					stringBuilder1.Append(Class214.Method00607(Class033.Method01084().Method05811().ToString()));
				}
				stringBuilder3.Append(Class033.Method01084().Method05497());
				stringBuilder3.Append(" | ");
				stringBuilder3.Append(Class137.Method00607(Class033.Method01084().Method00798()) + "/" + Class137.Method00607(Class033.Method01084().Method00777()));
				monoBehaviour039_1.monoBehaviour419_36.Method03820(stringBuilder1.ToString());
				monoBehaviour039_1.monoBehaviour419_37.Method03820(stringBuilder3.ToString());
				monoBehaviour039_1.monoBehaviour419_40.Method03820(Class137.Method00607(CryptoInt.Method00074(MonoBehaviour309.cryptoInt24)));
				monoBehaviour039_1.monoBehaviour419_41.Method03820(Class137.Method00607(CryptoInt.Method00074(MonoBehaviour309.cryptoInt25)));
				arrayOfClass012_1 = Class033.Method01089();
				listOfClass012_1 = new List<Class012>();
				listOfClass012_2 = new List<Class012>();
				listOfText3 = new List<string>();
				byteValue6 = 0;
				byteValue7 = 0;
				for (number96 = 0; number96 < arrayOfClass012_1.Length; number96++)
				{
					if (arrayOfClass012_1[number96].Method05803() == Enum092.Blue)
					{
						listOfClass012_1.Add(arrayOfClass012_1[number96]);
						if (!arrayOfClass012_1[number96].Method03917())
						{
							byteValue6++;
						}
					}
					else if (arrayOfClass012_1[number96].Method05803() == Enum092.Red)
					{
						listOfClass012_2.Add(arrayOfClass012_1[number96]);
						if (!arrayOfClass012_1[number96].Method03917())
						{
							byteValue7++;
						}
					}
					else if (arrayOfClass012_1[number96].Method05803() == Enum092.None)
					{
						listOfText3.Add(arrayOfClass012_1[number96].Method00596());
					}
				}
				monoBehaviour039_1.monoBehaviour419_42.Method03820(Class137.Method00607(byteValue6) + "/" + Class137.Method00607(listOfClass012_1.Count));
				monoBehaviour039_1.monoBehaviour419_43.Method03820(Class137.Method00607(byteValue7) + "/" + Class137.Method00607(listOfClass012_2.Count));
				listOfClass012_1.Sort(Method01026);
				listOfClass012_2.Sort(Method01026);
				if (listOfText3.Count == 0)
				{
					monoBehaviour039_1.monoBehaviour419_34.Method03820(string.Empty);
				}
				else
				{
					monoBehaviour039_1.monoBehaviour419_34.Method03820(Class214.Method00607("Spectators") + ": " + string.Join(",", listOfText3.ToArray()));
				}
				number97 = 0;
				goto IL_05b3;
			case 1u:
				monoBehaviour082_1 = monoBehaviour039_1.Method01215(listOfClass012_1[number97].Method00596());
				monoBehaviour082_1.Method01685(listOfClass012_1[number97]);
				monoBehaviour082_1.monoBehaviour151_1.monoBehaviour095_6 = monoBehaviour039_1.monoBehaviour095_4;
				monoBehaviour082_1.Method00902().SetParent(monoBehaviour039_1.transform17);
				if (number97 == 0)
				{
					monoBehaviour082_1.Method00902().localPosition = Vector3.zero;
				}
				else
				{
					monoBehaviour082_1.Method00902().localPosition = Vector3.down * monoBehaviour039_1.number100 * number97;
				}
				monoBehaviour082_1.Method00902().localPosition = new Vector3(monoBehaviour082_1.Method00902().localPosition.x, monoBehaviour082_1.Method00902().localPosition.y, 0f);
				monoBehaviour039_1.listOfMonoBehaviour082_1.Add(monoBehaviour082_1);
				number97++;
				goto IL_05b3;
			case 2u:
				monoBehaviour082_2 = monoBehaviour039_1.Method01215(listOfClass012_2[number98].Method00596());
				monoBehaviour082_2.Method01685(listOfClass012_2[number98]);
				monoBehaviour082_2.monoBehaviour151_1.monoBehaviour095_6 = monoBehaviour039_1.monoBehaviour095_3;
				monoBehaviour082_2.Method00902().SetParent(monoBehaviour039_1.transform18);
				if (number98 == 0)
				{
					monoBehaviour082_2.Method00902().localPosition = Vector3.zero;
				}
				else
				{
					monoBehaviour082_2.Method00902().localPosition = Vector3.down * monoBehaviour039_1.number100 * number98;
				}
				monoBehaviour082_2.Method00902().localPosition = new Vector3(monoBehaviour082_2.Method00902().localPosition.x, monoBehaviour082_2.Method00902().localPosition.y, 0f);
				monoBehaviour039_1.listOfMonoBehaviour082_1.Add(monoBehaviour082_2);
				number98++;
				goto IL_072f;
			default:
				{
					return false;
				}
				IL_05b3:
				if (number97 < listOfClass012_1.Count)
				{
					value14 = new WaitForSeconds(0.005f);
					number99 = 1;
					break;
				}
				number98 = 0;
				goto IL_072f;
				IL_072f:
				if (number98 < listOfClass012_2.Count)
				{
					value14 = new WaitForSeconds(0.005f);
					number99 = 2;
					break;
				}
				number99 = -1;
				goto default;
			}
			return true;
		}

		public void Method01200()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current()
		{
			return value14;
		}

		public void Method01201()
		{
			throw new NotSupportedException();
		}
	}

	[Header("Panel")]
	public GameObject gameObject22;

	public GameObject gameObject23;

	[Header("Scrolls")]
	public MonoBehaviour095 monoBehaviour095_3;

	public MonoBehaviour095 monoBehaviour095_4;

	public MonoBehaviour095 monoBehaviour095_5;

	[Header("Parents")]
	public Transform transform17;

	public Transform transform18;

	public Transform transform19;

	[Header("Panel Labels")]
	public MonoBehaviour419 monoBehaviour419_34;

	public MonoBehaviour419 monoBehaviour419_35;

	[Header("Server")]
	public MonoBehaviour419 monoBehaviour419_36;

	public MonoBehaviour419 monoBehaviour419_37;

	public MonoBehaviour419 monoBehaviour419_38;

	public MonoBehaviour419 monoBehaviour419_39;

	[Header("Score")]
	public MonoBehaviour419 monoBehaviour419_40;

	public MonoBehaviour419 monoBehaviour419_41;

	[Header("Deaths")]
	public MonoBehaviour419 monoBehaviour419_42;

	public MonoBehaviour419 monoBehaviour419_43;

	[Header("Player Info")]
	public GameObject gameObject24;

	public MonoBehaviour419 monoBehaviour419_44;

	public MonoBehaviour419 monoBehaviour419_45;

	public MonoBehaviour419 monoBehaviour419_46;

	public MonoBehaviour419 monoBehaviour419_47;

	public MonoBehaviour419 monoBehaviour419_48;

	public MonoBehaviour419 monoBehaviour419_49;

	public MonoBehaviour250 monoBehaviour250_4;

	private Dictionary<string, Class034> dictionary8 = new Dictionary<string, Class034>();

	[Header("Others")]
	public GameObject gameObject25;

	public float number100 = 25f;

	public GameObject gameObject26;

	public GameObject gameObject27;

	public static Class012 class012_2;

	public static bool flag109;

	private bool flag110;

	private List<MonoBehaviour082> listOfMonoBehaviour082_1 = new List<MonoBehaviour082>();

	private List<MonoBehaviour082> listOfMonoBehaviour082_2 = new List<MonoBehaviour082>();

	[DebuggerHidden]
	private IEnumerator Method01202()
	{
		Class035 class035_1 = new Class035();
		class035_1.monoBehaviour039_1 = this;
		return class035_1;
	}

	private void Method01203(int number1273, int number1271, int number1274, int number1272)
	{
		monoBehaviour419_47.Method03820(Class137.Method00607(number1273));
		monoBehaviour419_48.Method03820(((float)number1274 / (float)number1271).ToString("f2"));
		monoBehaviour419_49.Method03820(((float)number1272 / (float)number1274).ToString("f2"));
	}

	[Attribute012]
	private void Method01203(Class067 class067_15)
	{
		int number3359 = class067_15.Method01687();
		int number3360 = class067_15.Method01687();
		int number3361 = class067_15.Method01687();
		int number3362 = class067_15.Method01687();
		if (!dictionary8.ContainsKey(class067_15.class012_3.Method00596()))
		{
			Class034 class034_1 = new Class034();
			class034_1.number92 = number3359;
			class034_1.number93 = number3360;
			class034_1.number94 = number3361;
			class034_1.number95 = number3362;
			dictionary8.Add(class067_15.class012_3.Method00596(), class034_1);
		}
		Method01203(number3359, number3360, number3361, number3362);
	}

	public static int Method01204(Class012 class012_46)
	{
		List<Class012> list = new List<Class012>();
		for (int i = 0; i < Class033.Method01089().Length; i++)
		{
			if (Class033.Method01089()[i].Method05803() == class012_46.Method05803())
			{
				list.Add(Class033.Method01089()[i]);
			}
		}
		list.Sort(Method01026);
		for (int j = 0; j < list.Count; j++)
		{
			if (list[j] == class012_46)
			{
				return j + 1;
			}
		}
		return 1;
	}

	[Attribute012]
	private void Method01205(Class067 class067_16)
	{
		int number3363 = MonoBehaviour047.Method01546();
		int iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = MonoBehaviour047.Method01565();
		int iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3 = MonoBehaviour047.Method01554();
		int iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI4 = MonoBehaviour047.Method01570();
		Class315 class315_16 = Class183.Method03553();
		class315_16.Method05060(number3363);
		class315_16.Method05060(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
		class315_16.Method05060(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3);
		class315_16.Method05060(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI4);
		Class183.Method01184("PhotonSetSelectPlayerInfo", class067_16.class012_3, class315_16);
	}

	public static int Method01026(Class012 class012_47, Class012 class012_48)
	{
		if (class012_47.Method01554() == class012_48.Method01554())
		{
			if (class012_47.Method01565() == class012_48.Method01565())
			{
				if (class012_47.Method01572() == class012_48.Method01572())
				{
					return class012_48.Method00596().CompareTo(class012_47.Method00596());
				}
				return class012_48.Method01572().CompareTo(class012_47.Method01572());
			}
			return class012_47.Method01565().CompareTo(class012_48.Method01565());
		}
		return class012_48.Method01554().CompareTo(class012_47.Method01554());
	}

	private void Method01206()
	{
		gameObject23.SetActive(true);
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder.Append(Class033.Method01084().Method00771());
		stringBuilder.Append("Can't connect: ServerSettings asset must be in any 'Resources' folder as: PhotonServerSettings");
		stringBuilder.Append(Class214.Method00607(Class033.Method01084().Method05811().ToString()));
		stringBuilder2.Append(Class033.Method01084().Method05497());
		stringBuilder2.Append("DeadPlayer");
		stringBuilder2.Append(Class137.Method00607(Class033.Method01084().Method00798()) + "s" + Class137.Method00607(Class033.Method01084().Method00777()));
		monoBehaviour419_38.Method03820(stringBuilder.ToString());
		monoBehaviour419_39.Method03820(stringBuilder2.ToString());
		Class012[] array = Class033.Method01089();
		List<Class012> list = new List<Class012>();
		List<string> list2 = new List<string>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Method05803() == Enum092.None)
			{
				list.Add(array[i]);
			}
			else if (array[i].Method05803() == Enum092.None)
			{
				list2.Add(array[i].Method00596());
			}
		}
		list.Sort(Method01026);
		if (list2.Count == 0)
		{
			monoBehaviour419_35.Method03820(string.Empty);
		}
		else
		{
			monoBehaviour419_35.Method03820(Class214.Method00607("__eq", false) + "DeadPlayer" + string.Join("Controller Error 23", list2.ToArray()));
		}
		for (int j = 0; j < list.Count; j++)
		{
			MonoBehaviour082 monoBehaviour082_4 = Method01215(list[j].Method00596());
			monoBehaviour082_4.Method01685(list[j]);
			monoBehaviour082_4.monoBehaviour151_1.monoBehaviour095_6 = monoBehaviour095_5;
			monoBehaviour082_4.Method00902().SetParent(transform19);
			if (j == 0)
			{
				monoBehaviour082_4.Method02004().localPosition = new Vector3(1485f, 269f, 1738f);
			}
			else
			{
				monoBehaviour082_4.Method00902().localPosition = new Vector3(1059f, 854f - number100 * (float)j, 958f);
			}
			listOfMonoBehaviour082_1.Add(monoBehaviour082_4);
		}
	}

	private void Method01207()
	{
		if (listOfMonoBehaviour082_1.Count != 0)
		{
			for (int i = 0; i < listOfMonoBehaviour082_1.Count; i++)
			{
				listOfMonoBehaviour082_2.Add(listOfMonoBehaviour082_1[i]);
			}
			listOfMonoBehaviour082_1.Clear();
			for (int j = 0; j < listOfMonoBehaviour082_2.Count; j++)
			{
				listOfMonoBehaviour082_2[j].monoBehaviour301_5.Method00912(0f);
			}
		}
	}

	[CompilerGenerated]
	private void Method01208(Texture2D texture17)
	{
		monoBehaviour250_4.Method00901().SetActive(true);
		monoBehaviour250_4.Method02411(texture17);
	}

	private void Method01209()
	{
		flag109 = true;
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
	}

	private void Start()
	{
		Class183.Method03784("PhotonGetSelectPlayerInfo", Method01205);
		Class183.Method03784("PhotonSetSelectPlayerInfo", Method01203);
	}

	private void OnDisable()
	{
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
	}

	public void Method01210()
	{
		StopAllCoroutines();
		MonoBehaviour019.Method00712("name");
		Method01207();
	}

	private void Method00549()
	{
		if (!Class033.Method01096() && !MonoBehaviour309.flag430)
		{
			MonoBehaviour019.Method00713("Statistics");
			if (flag109)
			{
				Method01213();
			}
			else
			{
				StartCoroutine(Method01202());
			}
		}
	}

	private IEnumerator Method01211()
	{
		Class035 class035_2 = new Class035();
		class035_2.monoBehaviour039_1 = this;
		return class035_2;
	}

	private MonoBehaviour082 Method01212(string text583)
	{
		if (listOfMonoBehaviour082_2.Count > 1)
		{
			MonoBehaviour082 monoBehaviour082_5 = null;
			for (int i = 0; i < listOfMonoBehaviour082_2.Count; i += 0)
			{
				if (listOfMonoBehaviour082_2[i].monoBehaviour419_69.Method03808() == text583)
				{
					monoBehaviour082_5 = listOfMonoBehaviour082_2[i];
					listOfMonoBehaviour082_2.RemoveAt(i);
					return monoBehaviour082_5;
				}
			}
			GameObject gameObject = ((!flag109) ? gameObject26 : gameObject27).Method00992(gameObject25);
			return gameObject.GetComponent<MonoBehaviour082>();
		}
		GameObject gameObject2 = ((!flag109) ? gameObject26 : gameObject27).Method00992(gameObject25);
		return gameObject2.GetComponent<MonoBehaviour082>();
	}

	private void Method01213()
	{
		gameObject23.SetActive(true);
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder.Append(Class033.Method01084().Method00771());
		stringBuilder.Append(" | ");
		stringBuilder.Append(Class214.Method00607(Class033.Method01084().Method05811().ToString()));
		stringBuilder2.Append(Class033.Method01084().Method05497());
		stringBuilder2.Append(" | ");
		stringBuilder2.Append(Class137.Method00607(Class033.Method01084().Method00798()) + "/" + Class137.Method00607(Class033.Method01084().Method00777()));
		monoBehaviour419_38.Method03820(stringBuilder.ToString());
		monoBehaviour419_39.Method03820(stringBuilder2.ToString());
		Class012[] array = Class033.Method01089();
		List<Class012> list = new List<Class012>();
		List<string> list2 = new List<string>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Method05803() == Enum092.Blue)
			{
				list.Add(array[i]);
			}
			else if (array[i].Method05803() == Enum092.None)
			{
				list2.Add(array[i].Method00596());
			}
		}
		list.Sort(Method01026);
		if (list2.Count == 0)
		{
			monoBehaviour419_35.Method03820(string.Empty);
		}
		else
		{
			monoBehaviour419_35.Method03820(Class214.Method00607("Spectators") + ": " + string.Join(",", list2.ToArray()));
		}
		for (int j = 0; j < list.Count; j++)
		{
			MonoBehaviour082 monoBehaviour082_6 = Method01215(list[j].Method00596());
			monoBehaviour082_6.Method01685(list[j]);
			monoBehaviour082_6.monoBehaviour151_1.monoBehaviour095_6 = monoBehaviour095_5;
			monoBehaviour082_6.Method00902().SetParent(transform19);
			if (j == 0)
			{
				monoBehaviour082_6.Method00902().localPosition = new Vector3(0f, 50f, 0f);
			}
			else
			{
				monoBehaviour082_6.Method00902().localPosition = new Vector3(0f, 50f - number100 * (float)j, 0f);
			}
			listOfMonoBehaviour082_1.Add(monoBehaviour082_6);
		}
	}

	private void Method00931()
	{
		flag109 = true;
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
	}

	public void Method01214(MonoBehaviour082 monoBehaviour082_3)
	{
		if (monoBehaviour082_3 == null || monoBehaviour082_3.class012_6 == null || monoBehaviour082_3.class012_6.flag29)
		{
			return;
		}
		monoBehaviour250_4.Method00901().SetActive(false);
		class012_2 = monoBehaviour082_3.class012_6;
		gameObject24.SetActive(true);
		monoBehaviour419_44.Method03820(monoBehaviour082_3.class012_6.Method00596());
		monoBehaviour419_45.Method03820("ID: " + monoBehaviour082_3.class012_6.Method05807());
		monoBehaviour419_46.Method03820(Class137.Method00607(monoBehaviour082_3.class012_6.Method01572()));
		if (dictionary8.ContainsKey(monoBehaviour082_3.class012_6.Method00596()))
		{
			Class034 class034_2 = dictionary8[monoBehaviour082_3.class012_6.Method00596()];
			Method01203(class034_2.number92, class034_2.number93, class034_2.number94, class034_2.number95);
		}
		else
		{
			monoBehaviour419_47.Method03820("-");
			monoBehaviour419_48.Method03820("-");
			monoBehaviour419_49.Method03820("-");
			Class183.Method01184("PhotonGetSelectPlayerInfo", monoBehaviour082_3.class012_6);
		}
		if (Class198.flag317)
		{
			Class331.Method00607(monoBehaviour082_3.class012_6.Method05809(), (Texture2D texture28) =>
			{
				monoBehaviour250_4.Method00901().SetActive(true);
				monoBehaviour250_4.Method02411(texture28);
			});
		}
		else
		{
			monoBehaviour250_4.Method00901().SetActive(true);
			monoBehaviour250_4.Method02411(GameSettings.instance.NoAvatarTexture);
		}
	}

	private MonoBehaviour082 Method01215(string text584)
	{
		if (listOfMonoBehaviour082_2.Count > 1)
		{
			MonoBehaviour082 monoBehaviour082_7 = null;
			for (int i = 0; i < listOfMonoBehaviour082_2.Count; i++)
			{
				if (listOfMonoBehaviour082_2[i].monoBehaviour419_69.Method03808() == text584)
				{
					monoBehaviour082_7 = listOfMonoBehaviour082_2[i];
					listOfMonoBehaviour082_2.RemoveAt(i);
					return monoBehaviour082_7;
				}
			}
			GameObject gameObject = ((!flag109) ? gameObject26 : gameObject27).Method00992(gameObject25);
			return gameObject.GetComponent<MonoBehaviour082>();
		}
		GameObject gameObject2 = ((!flag109) ? gameObject26 : gameObject27).Method00992(gameObject25);
		return gameObject2.GetComponent<MonoBehaviour082>();
	}

	private void Method00930()
	{
		flag109 = false;
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
	}

	public void Close()
	{
		StopAllCoroutines();
		MonoBehaviour019.Method00713("Display");
		Method01207();
	}

	private void OnEnable()
	{
		flag109 = false;
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
	}

	private void Method00462(string text585)
	{
		if (text585 == "Statistics")
		{
			Method00549();
		}
	}
}
