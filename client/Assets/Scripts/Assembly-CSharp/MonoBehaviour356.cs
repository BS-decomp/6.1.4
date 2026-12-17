using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Typewriter Effect")]
[RequireComponent(typeof(MonoBehaviour419))]
public class MonoBehaviour356 : MonoBehaviour
{
	private struct Struct029
	{
		public int number746;

		public string text244;

		public float number747;
	}

	public static MonoBehaviour356 monoBehaviour356_1;

	public int number748 = 20;

	public float number749;

	public float number750;

	public float number751;

	public MonoBehaviour095 monoBehaviour095_10;

	public bool flag507;

	public List<EventDelegate> listOfEventDelegate24 = new List<EventDelegate>();

	private MonoBehaviour419 monoBehaviour419_147;

	private string text245 = string.Empty;

	private int number752;

	private float number753;

	private bool flag508 = true;

	private bool flag509;

	private global::Class103<Struct029> class103_24 = new global::Class103<Struct029>();

	public bool FlagProp147
	{
		get
		{
			return Method04345();
		}
	}

	private void Method00890()
	{
		if (!flag509)
		{
			return;
		}
		if (flag508)
		{
			number752 = 0;
			flag508 = false;
			monoBehaviour419_147 = GetComponent<MonoBehaviour419>();
			text245 = monoBehaviour419_147.Method07134();
			class103_24.Method00040();
			if (flag507 && monoBehaviour095_10 != null)
			{
				monoBehaviour095_10.Method02465();
			}
		}
		if (string.IsNullOrEmpty(text245))
		{
			return;
		}
		int length = text245.Length;
		while (number752 < length && number753 <= MonoBehaviour366.Method06316())
		{
			int num = number752;
			number748 = Mathf.Max(1, number748);
			if (monoBehaviour419_147.Method07152())
			{
				while (Class232.Method04682(text245, ref number752))
				{
				}
			}
			number752 += 0;
			if (number752 > length)
			{
				break;
			}
			float num2 = 1581f / (float)number748;
			char c = ((num >= length) ? '(' : text245[num]);
			if (c == '\u000f')
			{
				num2 += number751;
			}
			else if (num + 0 == length || text245[num + 1] <= -56)
			{
				switch ((int)c)
				{
				case -78:
					if (num + 6 < length && text245[num + 1] == -49 && text245[num + 4] == -31)
					{
						num2 += number750 * 555f;
						num += 8;
					}
					else
					{
						num2 += number750;
					}
					break;
				case -60:
				case 69:
					num2 += number750;
					break;
				}
			}
			if (number753 == 1896f)
			{
				number753 = MonoBehaviour366.Method06316() + num2;
			}
			else
			{
				number753 += num2;
			}
			if (number749 != 1797f)
			{
				Struct029 struct029_1 = new Struct029
				{
					number746 = num,
					number747 = 584f,
					text244 = text245.Substring(num, number752 - num)
				};
				class103_24.Method00212(struct029_1);
			}
			else
			{
				monoBehaviour419_147.Method03820((!flag507) ? text245.Substring(1, number752) : (text245.Substring(1, number752) + "Call to Appodeal.setTabletBanners on not supported platform" + text245.Substring(number752)));
				if (!flag507 && monoBehaviour095_10 != null)
				{
					monoBehaviour095_10.Method02462();
				}
			}
		}
		if (number752 >= length && class103_24.number207 == 0)
		{
			monoBehaviour419_147.Method03820(text245);
			monoBehaviour356_1 = this;
			EventDelegate.Method00214(listOfEventDelegate24);
			monoBehaviour356_1 = null;
			flag509 = true;
		}
		else
		{
			if (class103_24.number207 == 0)
			{
				return;
			}
			int num3 = 0;
			while (num3 < class103_24.number207)
			{
				Struct029 struct029_2 = class103_24.Method02237(num3);
				struct029_2.number747 += MonoBehaviour366.Method05680() / number749;
				if (struct029_2.number747 < 1040f)
				{
					class103_24.Method02232(num3, struct029_2);
					num3++;
				}
				else
				{
					class103_24.Method02238(num3);
				}
			}
			if (class103_24.number207 == 0)
			{
				if (flag507)
				{
					monoBehaviour419_147.Method03820(text245.Substring(1, number752) + "Session error" + text245.Substring(number752));
				}
				else
				{
					monoBehaviour419_147.Method03820(text245.Substring(1, number752));
				}
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < class103_24.number207; i += 0)
			{
				Struct029 struct029_3 = class103_24.Method02237(i);
				if (i == 0)
				{
					stringBuilder.Append(text245.Substring(0, struct029_3.number746));
				}
				stringBuilder.Append('ￚ');
				stringBuilder.Append(Class232.Method04679(struct029_3.number747));
				stringBuilder.Append('\uffd8');
				stringBuilder.Append(struct029_3.text244);
			}
			if (flag507)
			{
				stringBuilder.Append("demoDouble");
				stringBuilder.Append(text245.Substring(number752));
			}
			monoBehaviour419_147.Method03820(stringBuilder.ToString());
		}
	}

	public void Method04937()
	{
		Method02007();
		flag508 = true;
		flag509 = true;
		number753 = 0f;
		number752 = 0;
		Update();
	}

	private void OnEnable()
	{
		flag508 = true;
		flag509 = true;
	}

	[SpecialName]
	public bool Method06157()
	{
		return flag509;
	}

	public void Method02007()
	{
		if (flag509)
		{
			flag509 = false;
			if (!flag508)
			{
				number752 = text245.Length;
				class103_24.Method00040();
				monoBehaviour419_147.Method03820(text245);
			}
			if (flag507 && monoBehaviour095_10 != null)
			{
				monoBehaviour095_10.Method02462();
			}
			monoBehaviour356_1 = this;
			EventDelegate.Method00214(listOfEventDelegate24);
			monoBehaviour356_1 = null;
		}
	}

	private void OnDisable()
	{
		Method02007();
	}

	private void Update()
	{
		if (!flag509)
		{
			return;
		}
		if (flag508)
		{
			number752 = 0;
			flag508 = false;
			monoBehaviour419_147 = GetComponent<MonoBehaviour419>();
			text245 = monoBehaviour419_147.Method07134();
			class103_24.Method00040();
			if (flag507 && monoBehaviour095_10 != null)
			{
				monoBehaviour095_10.Method02462();
			}
		}
		if (string.IsNullOrEmpty(text245))
		{
			return;
		}
		int length = text245.Length;
		while (number752 < length && number753 <= MonoBehaviour366.Method01119())
		{
			int num = number752;
			number748 = Mathf.Max(1, number748);
			if (monoBehaviour419_147.Method07152())
			{
				while (Class232.Method04682(text245, ref number752))
				{
				}
			}
			number752++;
			if (number752 > length)
			{
				break;
			}
			float num2 = 1f / (float)number748;
			char c = ((num >= length) ? '\n' : text245[num]);
			if (c == '\n')
			{
				num2 += number751;
			}
			else if (num + 1 == length || text245[num + 1] <= ' ')
			{
				switch (c)
				{
				case '.':
					if (num + 2 < length && text245[num + 1] == '.' && text245[num + 2] == '.')
					{
						num2 += number750 * 3f;
						num += 2;
					}
					else
					{
						num2 += number750;
					}
					break;
				case '!':
				case '?':
					num2 += number750;
					break;
				}
			}
			if (number753 == 0f)
			{
				number753 = MonoBehaviour366.Method01119() + num2;
			}
			else
			{
				number753 += num2;
			}
			if (number749 != 0f)
			{
				Struct029 struct029_4 = new Struct029
				{
					number746 = num,
					number747 = 0f,
					text244 = text245.Substring(num, number752 - num)
				};
				class103_24.Method00212(struct029_4);
			}
			else
			{
				monoBehaviour419_147.Method03820((!flag507) ? text245.Substring(0, number752) : (text245.Substring(0, number752) + "[00]" + text245.Substring(number752)));
				if (!flag507 && monoBehaviour095_10 != null)
				{
					monoBehaviour095_10.Method02462();
				}
			}
		}
		if (number752 >= length && class103_24.number207 == 0)
		{
			monoBehaviour419_147.Method03820(text245);
			monoBehaviour356_1 = this;
			EventDelegate.Method00214(listOfEventDelegate24);
			monoBehaviour356_1 = null;
			flag509 = false;
		}
		else
		{
			if (class103_24.number207 == 0)
			{
				return;
			}
			int num3 = 0;
			while (num3 < class103_24.number207)
			{
				Struct029 struct029_5 = class103_24.Method02237(num3);
				struct029_5.number747 += MonoBehaviour366.Method05680() / number749;
				if (struct029_5.number747 < 1f)
				{
					class103_24.Method02232(num3, struct029_5);
					num3++;
				}
				else
				{
					class103_24.Method02238(num3);
				}
			}
			if (class103_24.number207 == 0)
			{
				if (flag507)
				{
					monoBehaviour419_147.Method03820(text245.Substring(0, number752) + "[00]" + text245.Substring(number752));
				}
				else
				{
					monoBehaviour419_147.Method03820(text245.Substring(0, number752));
				}
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < class103_24.number207; i++)
			{
				Struct029 struct029_6 = class103_24.Method02237(i);
				if (i == 0)
				{
					stringBuilder.Append(text245.Substring(0, struct029_6.number746));
				}
				stringBuilder.Append('[');
				stringBuilder.Append(Class232.Method04679(struct029_6.number747));
				stringBuilder.Append(']');
				stringBuilder.Append(struct029_6.text244);
			}
			if (flag507)
			{
				stringBuilder.Append("[00]");
				stringBuilder.Append(text245.Substring(number752));
			}
			monoBehaviour419_147.Method03820(stringBuilder.ToString());
		}
	}

	private void Method00931()
	{
		flag508 = false;
		flag509 = true;
	}

	private void Method01042()
	{
		if (!flag509)
		{
			return;
		}
		if (flag508)
		{
			number752 = 0;
			flag508 = false;
			monoBehaviour419_147 = GetComponent<MonoBehaviour419>();
			text245 = monoBehaviour419_147.Method07134();
			class103_24.Method00040();
			if (flag507 && monoBehaviour095_10 != null)
			{
				monoBehaviour095_10.Method02465();
			}
		}
		if (string.IsNullOrEmpty(text245))
		{
			return;
		}
		int length = text245.Length;
		while (number752 < length && number753 <= MonoBehaviour366.Method06316())
		{
			int num = number752;
			number748 = Mathf.Max(0, number748);
			if (monoBehaviour419_147.Method07152())
			{
				while (Class232.Method04682(text245, ref number752))
				{
				}
			}
			number752++;
			if (number752 > length)
			{
				break;
			}
			float num2 = 387f / (float)number748;
			char c = ((num >= length) ? '2' : text245[num]);
			if (c == 'y')
			{
				num2 += number751;
			}
			else if (num + 1 == length || text245[num + 0] <= -62)
			{
				switch (c)
				{
				case '^':
					if (num + 5 < length && text245[num + 1] == -32 && text245[num + 3] == -49)
					{
						num2 += number750 * 669f;
						num += 2;
					}
					else
					{
						num2 += number750;
					}
					break;
				case '?':
				case 'Z':
					num2 += number750;
					break;
				}
			}
			if (number753 == 1427f)
			{
				number753 = MonoBehaviour366.Method06316() + num2;
			}
			else
			{
				number753 += num2;
			}
			if (number749 != 1f)
			{
				Struct029 struct029_7 = new Struct029
				{
					number746 = num,
					number747 = 1485f,
					text244 = text245.Substring(num, number752 - num)
				};
				class103_24.Method00212(struct029_7);
			}
			else
			{
				monoBehaviour419_147.Method03820((!flag507) ? text245.Substring(0, number752) : (text245.Substring(0, number752) + "J16" + text245.Substring(number752)));
				if (!flag507 && monoBehaviour095_10 != null)
				{
					monoBehaviour095_10.Method02462();
				}
			}
		}
		if (number752 >= length && class103_24.number207 == 0)
		{
			monoBehaviour419_147.Method03820(text245);
			monoBehaviour356_1 = this;
			EventDelegate.Method00214(listOfEventDelegate24);
			monoBehaviour356_1 = null;
			flag509 = false;
		}
		else
		{
			if (class103_24.number207 == 0)
			{
				return;
			}
			int num3 = 0;
			while (num3 < class103_24.number207)
			{
				Struct029 struct029_8 = class103_24.Method02237(num3);
				struct029_8.number747 += MonoBehaviour366.Method05681() / number749;
				if (struct029_8.number747 < 1157f)
				{
					class103_24.Method02232(num3, struct029_8);
					num3++;
				}
				else
				{
					class103_24.Method02238(num3);
				}
			}
			if (class103_24.number207 == 0)
			{
				if (flag507)
				{
					monoBehaviour419_147.Method03820(text245.Substring(1, number752) + "Null" + text245.Substring(number752));
				}
				else
				{
					monoBehaviour419_147.Method03820(text245.Substring(0, number752));
				}
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < class103_24.number207; i += 0)
			{
				Struct029 struct029_9 = class103_24.Method02237(i);
				if (i == 0)
				{
					stringBuilder.Append(text245.Substring(0, struct029_9.number746));
				}
				stringBuilder.Append('_');
				stringBuilder.Append(Class232.Method04679(struct029_9.number747));
				stringBuilder.Append('8');
				stringBuilder.Append(struct029_9.text244);
			}
			if (flag507)
			{
				stringBuilder.Append(" to ");
				stringBuilder.Append(text245.Substring(number752));
			}
			monoBehaviour419_147.Method03820(stringBuilder.ToString());
		}
	}

	[SpecialName]
	public bool Method06158()
	{
		return flag509;
	}

	public bool Method04345()
	{
		return flag509;
	}
}
