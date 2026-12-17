using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

[AddComponentMenu("NGUI/UI/Text List")]
public class MonoBehaviour145 : MonoBehaviour
{
	[Attribute007]
	public enum Enum036
	{
		Text = 0,
		Chat = 1
	}

	protected class Class152
	{
		public string text100;

		public string[] arrayOfText10;
	}

	public MonoBehaviour419 monoBehaviour419_88;

	public MonoBehaviour186 monoBehaviour186_4;

	public Enum036 enum036_1;

	public int number313 = 100;

	protected char[] arrayOfChar1 = new char[1] { '\n' };

	protected float number314;

	protected int number315;

	protected int number316;

	protected int number317;

	private global::Class103<Class152> class103_7;

	private static Dictionary<string, global::Class103<Class152>> dictionary52 = new Dictionary<string, global::Class103<Class152>>();

	protected global::Class103<Class152> Class103Prop4
	{
		get
		{
			return Method03228();
		}
	}

	public int NumberProp52
	{
		get
		{
			return Method03231();
		}
	}

	public bool FlagProp69
	{
		get
		{
			return Method03232();
		}
	}

	public float NumberProp53
	{
		get
		{
			return Method03230();
		}
		set
		{
			Method03233(value);
		}
	}

	protected float NumberProp54
	{
		get
		{
			return Method03234();
		}
	}

	protected int NumberProp55
	{
		get
		{
			return Method03223();
		}
	}

	private void Update()
	{
		if (Method03232() && (monoBehaviour419_88.Method03191() != number316 || monoBehaviour419_88.Method05116() != number317))
		{
			Method03229();
		}
	}

	protected int Method03223()
	{
		if (!Method03232())
		{
			return 0;
		}
		int num = Mathf.FloorToInt((float)monoBehaviour419_88.Method05116() / Method03234());
		return Mathf.Max(0, number315 - num);
	}

	private void Start()
	{
		if (monoBehaviour419_88 == null)
		{
			monoBehaviour419_88 = GetComponentInChildren<MonoBehaviour419>();
		}
		if (monoBehaviour186_4 != null)
		{
			EventDelegate.Method00212(monoBehaviour186_4.listOfEventDelegate22, Method02467);
		}
		monoBehaviour419_88.Method07117(MonoBehaviour419.Enum101.ClampContent);
		if (enum036_1 == Enum036.Chat)
		{
			monoBehaviour419_88.Method03614(MonoBehaviour301.Enum074.BottomLeft);
			Method03233(1f);
		}
		else
		{
			monoBehaviour419_88.Method03614(MonoBehaviour301.Enum074.TopLeft);
			Method03233(0f);
		}
	}

	protected void Method03224()
	{
		if (!Method03232())
		{
			return;
		}
		if (number315 == 0)
		{
			monoBehaviour419_88.Method03820(string.Empty);
			return;
		}
		int num = Mathf.FloorToInt((float)monoBehaviour419_88.Method05116() / Method03234());
		int num2 = Mathf.Max(0, number315 - num);
		int num3 = Mathf.RoundToInt(number314 * (float)num2);
		if (num3 < 0)
		{
			num3 = 0;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num4 = 0;
		int number3432 = Method03228().number207;
		while (num > 0 && num4 < number3432)
		{
			Class152 class152_1 = class103_7.arrayOfMonoBehaviour028_1[num4];
			int num5 = 0;
			int num6 = class152_1.arrayOfText10.Length;
			while (num > 0 && num5 < num6)
			{
				string value = class152_1.arrayOfText10[num5];
				if (num3 > 0)
				{
					num3--;
				}
				else
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append("\n");
					}
					stringBuilder.Append(value);
					num--;
				}
				num5++;
			}
			num4++;
		}
		monoBehaviour419_88.Method03820(stringBuilder.ToString());
	}

	public void Method00212(string text809)
	{
		Method00212(text809, true);
	}

	private void Method03225()
	{
		number314 = MonoBehaviour186.monoBehaviour186_5.Method00578();
		Method03224();
	}

	[SpecialName]
	public float Method03226()
	{
		return number314;
	}

	[SpecialName]
	public bool Method03227()
	{
		return monoBehaviour419_88 != null && monoBehaviour419_88.Method07116() != null;
	}

	protected global::Class103<Class152> Method03228()
	{
		if (class103_7 == null && !dictionary52.TryGetValue(base.name, out class103_7))
		{
			class103_7 = new global::Class103<Class152>();
			dictionary52.Add(base.name, class103_7);
		}
		return class103_7;
	}

	protected void Method03229()
	{
		if (!Method03232())
		{
			return;
		}
		number316 = monoBehaviour419_88.Method03191();
		number317 = monoBehaviour419_88.Method05116();
		monoBehaviour419_88.Method07170();
		Class232.number491 = 1000000;
		Class232.number493 = 1000000;
		number315 = 0;
		for (int i = 0; i < Method03228().number207; i++)
		{
			Class152 class152_2 = class103_7.arrayOfMonoBehaviour028_1[i];
			string text2023;
			Class232.Method04693(class152_2.text100, out text2023, false, true);
			class152_2.arrayOfText10 = text2023.Split('\n');
			number315 += class152_2.arrayOfText10.Length;
		}
		number315 = 0;
		int j = 0;
		for (int number3433 = class103_7.number207; j < number3433; j++)
		{
			number315 += class103_7.arrayOfMonoBehaviour028_1[j].arrayOfText10.Length;
		}
		if (monoBehaviour186_4 != null)
		{
			MonoBehaviour428 monoBehaviour428_2 = monoBehaviour186_4 as MonoBehaviour428;
			if (monoBehaviour428_2 != null)
			{
				monoBehaviour428_2.Method07444((number315 != 0) ? (1f - (float)Method03223() / (float)number315) : 1f);
			}
		}
		Method03224();
	}

	protected void Method00212(string text810, bool flag904)
	{
		Class152 class152_3 = null;
		if (Method03228().number207 < number313)
		{
			class152_3 = new Class152();
		}
		else
		{
			class152_3 = class103_7.Method02237(0);
			class103_7.Method02238(0);
		}
		class152_3.text100 = text810;
		class103_7.Method00212(class152_3);
		Method03229();
	}

	private void Method01042()
	{
		if (Method03227() && (monoBehaviour419_88.Method03191() != number316 || monoBehaviour419_88.Method05116() != number317))
		{
			Method03229();
		}
	}

	public float Method03230()
	{
		return number314;
	}

	public void Method00211()
	{
		Method03228().Method00040();
		Method03224();
	}

	public int Method03231()
	{
		return Method03228().number207;
	}

	public bool Method03232()
	{
		return monoBehaviour419_88 != null && monoBehaviour419_88.Method07116() != null;
	}

	public void Method03233(float number1817)
	{
		number1817 = Mathf.Clamp01(number1817);
		if (Method03232() && number314 != number1817)
		{
			if (monoBehaviour186_4 != null)
			{
				monoBehaviour186_4.Method00577(number1817);
				return;
			}
			number314 = number1817;
			Method03224();
		}
	}

	public void Method00040()
	{
		Method03228().Method00040();
		Method03224();
	}

	private void Method02467()
	{
		number314 = MonoBehaviour186.monoBehaviour186_5.Method00578();
		Method03224();
	}

	public void Method00668(float number1818)
	{
		int num = Method03223();
		if (num != 0)
		{
			number1818 *= Method03234();
			Method03233(number314 - number1818 / (float)num);
		}
	}

	protected float Method03234()
	{
		return (!(monoBehaviour419_88 != null)) ? 20f : ((float)monoBehaviour419_88.Method07149() + monoBehaviour419_88.Method07114());
	}

	[SpecialName]
	public float Method03235()
	{
		return number314;
	}

	public void Method00674(Vector2 vector2_114)
	{
		int num = Method03223();
		if (num != 0)
		{
			float num2 = vector2_114.y / Method03234();
			Method03233(number314 + num2 / (float)num);
		}
	}
}
