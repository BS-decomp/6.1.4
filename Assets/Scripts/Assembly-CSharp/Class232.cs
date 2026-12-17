using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

public static class Class232
{
	[Attribute007]
	public enum Enum067
	{
		Automatic = 0,
		Left = 1,
		Center = 2,
		Right = 3,
		Justified = 4
	}

	[Attribute007]
	public enum Enum068
	{
		None = 0,
		Normal = 1,
		Colored = 2,
		NoOutline = 3
	}

	public class Class233
	{
		public Vector2 vector2_26;

		public Vector2 vector2_27;

		public Vector2 vector2_28;

		public Vector2 vector2_29;

		public Vector2 vector2_30;

		public Vector2 vector2_31;

		public float number484;

		public int number485;
	}

	private const float number486 = 0.75f;

	public static Interface011 interface011_1;

	public static Font font2;

	public static Class233 class233_1 = new Class233();

	public static int number487 = 16;

	public static float number488 = 1f;

	public static float number489 = 1f;

	public static FontStyle fontStyle2 = FontStyle.Normal;

	public static Enum067 enum067_3 = Enum067.Left;

	public static Color color28 = Color.white;

	public static int number490 = 1000000;

	public static int number491 = 1000000;

	public static int number492 = 1000000;

	public static int number493 = 1000000;

	public static int number494 = 0;

	public static bool flag364 = false;

	public static Color color29 = Color.white;

	public static Color color30 = Color.white;

	public static bool flag365 = false;

	public static float number495 = 0f;

	public static float number496 = 0f;

	public static bool flag366 = false;

	public static Enum068 enum068_1;

	public static int number497 = 0;

	public static float number498 = 0f;

	public static float number499 = 0f;

	public static float number500 = 0f;

	public static bool flag367 = false;

	private static Color color31 = new Color(0f, 0f, 0f, 0f);

	private static global::Class103<Color> class103_13 = new global::Class103<Color>();

	private static float number501 = 1f;

	private static CharacterInfo characterInfo1;

	private static global::Class103<float> class103_14 = new global::Class103<float>();

	private static Color color32;

	private static Color color33;

	private static float[] arrayOfNumber13 = new float[8] { -0.25f, 0f, 0.25f, 0f, 0f, -0.25f, 0f, 0.25f };

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary77;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary78;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary79;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary80;

	public static bool FlagProp103
	{
		get
		{
			return Method04672();
		}
	}

	public static bool Method04672()
	{
		return interface011_1 == null;
	}

	public static void Method04151()
	{
		Method04151(true);
	}

	public static void Method04151(bool flag1051)
	{
		number497 = Mathf.RoundToInt((float)number487 / number489);
		number498 = number495 * number488;
		number499 = ((float)number487 + number496) * number488;
		flag367 = (font2 != null || interface011_1 != null) && flag365 && enum068_1 != Enum068.None;
		Font font11 = font2;
		if (!(font11 != null) || !flag1051)
		{
			return;
		}
		font11.RequestCharactersInTexture(")_-", number497, fontStyle2);
		if (!font11.GetCharacterInfo(')', out characterInfo1, number497, fontStyle2) || characterInfo1.vert.height == 0f)
		{
			font11.RequestCharactersInTexture("A", number497, fontStyle2);
			if (!font11.GetCharacterInfo('A', out characterInfo1, number497, fontStyle2))
			{
				number500 = 0f;
				return;
			}
		}
		float yMax = characterInfo1.vert.yMax;
		float yMin = characterInfo1.vert.yMin;
		number500 = Mathf.Round(yMax + ((float)number497 - yMax + yMin) * 0.5f);
	}

	public static void Method04673(string text1125)
	{
		class103_13.Method00040();
		if (font2 != null)
		{
			font2.RequestCharactersInTexture(text1125, number497, fontStyle2);
		}
	}

	public static BMSymbol Method04674(string text1126, int number2146, int number2145)
	{
		if (interface011_1 != null)
		{
			return interface011_1.Method04119(text1126, number2146, number2145);
		}
		return null;
	}

	public static float Method04675(int number2149, int number2147, float number2148)
	{
		if (interface011_1 != null)
		{
			bool flag = false;
			if (number2149 == 8201)
			{
				flag = true;
				number2149 = 32;
			}
			BMGlyph bMGlyph = null;
			if (interface011_1 != null)
			{
				bMGlyph = interface011_1.get_bmFont().Method00043(number2149);
			}
			if (bMGlyph != null)
			{
				int num = bMGlyph.advance;
				if (flag)
				{
					num >>= 1;
				}
				return number2148 * (float)((number2147 == 0) ? bMGlyph.advance : (num + bMGlyph.Method00054(number2147)));
			}
		}
		else if (font2 != null && font2.GetCharacterInfo((char)number2149, out characterInfo1, number497, fontStyle2))
		{
			return characterInfo1.width * number2148 * number489;
		}
		return 0f;
	}

	public static Class233 Method00043(int number2152, int number2150, float number2151 = 1f)
	{
		if (interface011_1 != null)
		{
			bool flag = false;
			if (number2152 == 8201)
			{
				flag = true;
				number2152 = 32;
			}
			BMGlyph bMGlyph = null;
			if (interface011_1 != null)
			{
				bMGlyph = interface011_1.get_bmFont().Method00043(number2152);
			}
			if (bMGlyph != null)
			{
				int num = ((number2150 != 0) ? bMGlyph.Method00054(number2150) : 0);
				class233_1.vector2_26.x = ((number2150 == 0) ? bMGlyph.offsetX : (bMGlyph.offsetX + num));
				class233_1.vector2_27.y = -bMGlyph.offsetY;
				class233_1.vector2_27.x = class233_1.vector2_26.x + (float)bMGlyph.width;
				class233_1.vector2_26.y = class233_1.vector2_27.y - (float)bMGlyph.height;
				class233_1.vector2_28.x = bMGlyph.x;
				class233_1.vector2_28.y = bMGlyph.y + bMGlyph.height;
				class233_1.vector2_30.x = bMGlyph.x + bMGlyph.width;
				class233_1.vector2_30.y = bMGlyph.y;
				class233_1.vector2_29.x = class233_1.vector2_28.x;
				class233_1.vector2_29.y = class233_1.vector2_30.y;
				class233_1.vector2_31.x = class233_1.vector2_30.x;
				class233_1.vector2_31.y = class233_1.vector2_28.y;
				int num2 = bMGlyph.advance;
				if (flag)
				{
					num2 >>= 1;
				}
				class233_1.number484 = num2 + num;
				class233_1.number485 = bMGlyph.channel;
				if (number2151 != 1f)
				{
					class233_1.vector2_26 *= number2151;
					class233_1.vector2_27 *= number2151;
					class233_1.number484 *= number2151;
				}
				return class233_1;
			}
		}
		else if (font2 != null && font2.GetCharacterInfo((char)number2152, out characterInfo1, number497, fontStyle2))
		{
			class233_1.vector2_26.x = characterInfo1.vert.xMin;
			class233_1.vector2_27.x = class233_1.vector2_26.x + characterInfo1.vert.width;
			class233_1.vector2_26.y = characterInfo1.vert.yMax - number500;
			class233_1.vector2_27.y = class233_1.vector2_26.y - characterInfo1.vert.height;
			class233_1.vector2_28.x = characterInfo1.uv.xMin;
			class233_1.vector2_28.y = characterInfo1.uv.yMin;
			class233_1.vector2_30.x = characterInfo1.uv.xMax;
			class233_1.vector2_30.y = characterInfo1.uv.yMax;
			if (characterInfo1.flipped)
			{
				class233_1.vector2_29 = new Vector2(class233_1.vector2_30.x, class233_1.vector2_28.y);
				class233_1.vector2_31 = new Vector2(class233_1.vector2_28.x, class233_1.vector2_30.y);
			}
			else
			{
				class233_1.vector2_29 = new Vector2(class233_1.vector2_28.x, class233_1.vector2_30.y);
				class233_1.vector2_31 = new Vector2(class233_1.vector2_30.x, class233_1.vector2_28.y);
			}
			class233_1.number484 = characterInfo1.width;
			class233_1.number485 = 0;
			class233_1.vector2_26.x = Mathf.Round(class233_1.vector2_26.x);
			class233_1.vector2_26.y = Mathf.Round(class233_1.vector2_26.y);
			class233_1.vector2_27.x = Mathf.Round(class233_1.vector2_27.x);
			class233_1.vector2_27.y = Mathf.Round(class233_1.vector2_27.y);
			float num3 = number2151 * number489;
			if (num3 != 1f)
			{
				class233_1.vector2_26 *= num3;
				class233_1.vector2_27 *= num3;
				class233_1.number484 *= num3;
			}
			return class233_1;
		}
		return null;
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static float Method04676(string text1127, int number2153)
	{
		int num = (Class155.Method03284(text1127[number2153 + 1]) << 4) | Class155.Method03284(text1127[number2153 + 2]);
		return Mathf.Clamp01((float)num / 255f);
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public static Color Method03100(string text1128, int number2154 = 0)
	{
		return Method04677(text1128, number2154);
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public static Color Method04677(string text1129, int number2155 = 0)
	{
		int num = (Class155.Method03284(text1129[number2155]) << 4) | Class155.Method03284(text1129[number2155 + 1]);
		int num2 = (Class155.Method03284(text1129[number2155 + 2]) << 4) | Class155.Method03284(text1129[number2155 + 3]);
		int num3 = (Class155.Method03284(text1129[number2155 + 4]) << 4) | Class155.Method03284(text1129[number2155 + 5]);
		float num4 = 1f / 255f;
		return new Color(num4 * (float)num, num4 * (float)num2, num4 * (float)num3);
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static Color Method04678(string text1130, int number2156)
	{
		int num = (Class155.Method03284(text1130[number2156]) << 4) | Class155.Method03284(text1130[number2156 + 1]);
		int num2 = (Class155.Method03284(text1130[number2156 + 2]) << 4) | Class155.Method03284(text1130[number2156 + 3]);
		int num3 = (Class155.Method03284(text1130[number2156 + 4]) << 4) | Class155.Method03284(text1130[number2156 + 5]);
		int num4 = (Class155.Method03284(text1130[number2156 + 6]) << 4) | Class155.Method03284(text1130[number2156 + 7]);
		float num5 = 1f / 255f;
		return new Color(num5 * (float)num, num5 * (float)num2, num5 * (float)num3, num5 * (float)num4);
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public static string Method03099(Color color80)
	{
		return Method04680(color80);
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static string Method03099(string text1131, Color color81)
	{
		return "[c][" + Method04680(color81) + "]" + text1131 + "[-][/c]";
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static string Method04679(float number2157)
	{
		int number3483 = Mathf.Clamp(Mathf.RoundToInt(number2157 * 255f), 0, 255);
		return Class155.Method03286(number3483);
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static string Method04680(Color color82)
	{
		int number3484 = 0xFFFFFF & (Class155.Method03289(color82) >> 8);
		return Class155.Method03287(number3484);
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static string Method04681(Color color83)
	{
		int number3485 = Class155.Method03289(color83);
		return Class155.Method03288(number3485);
	}

	public static bool Method04682(string text1132, ref int number2158)
	{
		int number3486 = 0;
		bool flag1516 = false;
		bool flag1517 = false;
		bool flag1518 = false;
		bool flag1519 = false;
		bool flag1520 = false;
		return Method04682(text1132, ref number2158, null, false, ref number3486, ref flag1516, ref flag1517, ref flag1518, ref flag1519, ref flag1520);
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public static bool Method04683(char value264)
	{
		return (value264 >= '0' && value264 <= '9') || (value264 >= 'a' && value264 <= 'f') || (value264 >= 'A' && value264 <= 'F');
	}

	public static bool Method04682(string text1133, ref int number2160, global::Class103<Color> class103_35, bool flag1053, ref int number2159, ref bool flag1057, ref bool flag1056, ref bool flag1052, ref bool flag1054, ref bool flag1055)
	{
		int length = text1133.Length;
		if (number2160 + 3 > length || text1133[number2160] != '[')
		{
			return false;
		}
		if (text1133[number2160 + 2] == ']')
		{
			if (text1133[number2160 + 1] == '-')
			{
				if (class103_35 != null && class103_35.number207 > 1)
				{
					class103_35.Method02238(class103_35.number207 - 1);
				}
				number2160 += 3;
				return true;
			}
			switch (text1133.Substring(number2160, 3))
			{
			case "[b]":
			case "[B]":
				flag1057 = true;
				number2160 += 3;
				return true;
			case "[i]":
			case "[I]":
				flag1056 = true;
				number2160 += 3;
				return true;
			case "[u]":
			case "[U]":
				flag1052 = true;
				number2160 += 3;
				return true;
			case "[s]":
			case "[S]":
				flag1054 = true;
				number2160 += 3;
				return true;
			case "[c]":
			case "[C]":
				flag1055 = true;
				number2160 += 3;
				return true;
			}
		}
		if (number2160 + 4 > length)
		{
			return false;
		}
		if (text1133[number2160 + 3] == ']')
		{
			switch (text1133.Substring(number2160, 4))
			{
			case "[/b]":
			case "[/B]":
				flag1057 = false;
				number2160 += 4;
				return true;
			case "[/i]":
			case "[/I]":
				flag1056 = false;
				number2160 += 4;
				return true;
			case "[/u]":
			case "[/U]":
				flag1052 = false;
				number2160 += 4;
				return true;
			case "[/s]":
			case "[/S]":
				flag1054 = false;
				number2160 += 4;
				return true;
			case "[/c]":
			case "[/C]":
				flag1055 = false;
				number2160 += 4;
				return true;
			}
			char value411 = text1133[number2160 + 1];
			char jJIIIIJIIJIJIJIJJJIJJJIIJJJJIJJIIIJIIJIJJJJJIJI2 = text1133[number2160 + 2];
			if (Method04683(value411) && Method04683(jJIIIIJIIJIJIJIJJJIJJJIIJJJJIJJIIIJIIJIJJJJJIJI2))
			{
				int num = (Class155.Method03284(value411) << 4) | Class155.Method03284(jJIIIIJIIJIJIJIJJJIJJJIIJJJJIJJIIIJIIJIJJJJJIJI2);
				number501 = (float)num / 255f;
				number2160 += 4;
				return true;
			}
		}
		if (number2160 + 5 > length)
		{
			return false;
		}
		if (text1133[number2160 + 4] == ']')
		{
			switch (text1133.Substring(number2160, 5))
			{
			case "[sub]":
			case "[SUB]":
				number2159 = 1;
				number2160 += 5;
				return true;
			case "[sup]":
			case "[SUP]":
				number2159 = 2;
				number2160 += 5;
				return true;
			}
		}
		if (number2160 + 6 > length)
		{
			return false;
		}
		if (text1133[number2160 + 5] == ']')
		{
			switch (text1133.Substring(number2160, 6))
			{
			case "[/sub]":
			case "[/SUB]":
				number2159 = 0;
				number2160 += 6;
				return true;
			case "[/sup]":
			case "[/SUP]":
				number2159 = 0;
				number2160 += 6;
				return true;
			case "[/url]":
			case "[/URL]":
				number2160 += 6;
				return true;
			}
		}
		if (text1133[number2160 + 1] == 'u' && text1133[number2160 + 2] == 'r' && text1133[number2160 + 3] == 'l' && text1133[number2160 + 4] == '=')
		{
			int num2 = text1133.IndexOf(']', number2160 + 4);
			if (num2 != -1)
			{
				number2160 = num2 + 1;
				return true;
			}
			number2160 = text1133.Length;
			return true;
		}
		if (number2160 + 8 > length)
		{
			return false;
		}
		if (text1133[number2160 + 7] == ']')
		{
			Color color = Method04677(text1133, number2160 + 1);
			if (Method04680(color) != text1133.Substring(number2160 + 1, 6).ToUpper())
			{
				return false;
			}
			if (class103_35 != null && class103_35.number207 > 0)
			{
				color.a = class103_35.Method02237(class103_35.number207 - 1).a;
				if (flag1053 && color.a != 1f)
				{
					color = Color.Lerp(color31, color, color.a);
				}
				class103_35.Method00212(color);
			}
			number2160 += 8;
			return true;
		}
		if (number2160 + 10 > length)
		{
			return false;
		}
		if (text1133[number2160 + 9] == ']')
		{
			Color color2 = Method04678(text1133, number2160 + 1);
			if (Method04681(color2) != text1133.Substring(number2160 + 1, 8).ToUpper())
			{
				return false;
			}
			if (class103_35 != null)
			{
				if (flag1053 && color2.a != 1f)
				{
					color2 = Color.Lerp(color31, color2, color2.a);
				}
				class103_35.Method00212(color2);
			}
			number2160 += 10;
			return true;
		}
		return false;
	}

	public static string Method03101(string text1134)
	{
		if (text1134 != null)
		{
			int num = 0;
			int length = text1134.Length;
			while (num < length)
			{
				char c = text1134[num];
				if (c == '[')
				{
					int number3487 = 0;
					bool flag1521 = false;
					bool flag1522 = false;
					bool flag1523 = false;
					bool flag1524 = false;
					bool flag1525 = false;
					int number3488 = num;
					if (Method04682(text1134, ref number3488, null, false, ref number3487, ref flag1521, ref flag1522, ref flag1523, ref flag1524, ref flag1525))
					{
						text1134 = text1134.Remove(num, number3488 - num);
						length = text1134.Length;
						continue;
					}
				}
				num++;
			}
		}
		return text1134;
	}

	public static void Method04684(List<Vector3> listOfVector3_28, int number2161, float number2162, int number2163 = 4)
	{
		switch (enum067_3)
		{
		case Enum067.Right:
		{
			float num14 = (float)number490 - number2162;
			if (!(num14 < 0f))
			{
				int j = number2161;
				for (int count3 = listOfVector3_28.Count; j < count3; j++)
				{
					Vector3 value3 = listOfVector3_28[j];
					value3.x += num14;
					listOfVector3_28[j] = value3;
				}
			}
			break;
		}
		case Enum067.Center:
		{
			float num11 = ((float)number490 - number2162) * 0.5f;
			if (!(num11 < 0f))
			{
				int num12 = Mathf.RoundToInt((float)number490 - number2162);
				int num13 = Mathf.RoundToInt(number490);
				bool flag = (num12 & 1) == 1;
				bool flag2 = (num13 & 1) == 1;
				if ((flag && !flag2) || (!flag && flag2))
				{
					num11 += 0.5f * number488;
				}
				int i = number2161;
				for (int count2 = listOfVector3_28.Count; i < count2; i++)
				{
					Vector3 value2 = listOfVector3_28[i];
					value2.x += num11;
					listOfVector3_28[i] = value2;
				}
			}
			break;
		}
		case Enum067.Justified:
		{
			if (number2162 < (float)number490 * 0.65f)
			{
				break;
			}
			float num = ((float)number490 - number2162) * 0.5f;
			if (num < 1f)
			{
				break;
			}
			int num2 = (listOfVector3_28.Count - number2161) / number2163;
			if (num2 < 1)
			{
				break;
			}
			float num3 = 1f / (float)(num2 - 1);
			float num4 = (float)number490 / number2162;
			int num5 = number2161 + number2163;
			int num6 = 1;
			int count = listOfVector3_28.Count;
			while (num5 < count)
			{
				float x = listOfVector3_28[num5].x;
				float x2 = listOfVector3_28[num5 + number2163 / 2].x;
				float num7 = x2 - x;
				float num8 = x * num4;
				float num9 = num8 + num7;
				float num10 = x2 * num4;
				float to = num10 - num7;
				float t = (float)num6 * num3;
				x2 = Mathf.Lerp(num9, num10, t);
				x = Mathf.Lerp(num8, to, t);
				x = Mathf.Round(x);
				x2 = Mathf.Round(x2);
				switch (number2163)
				{
				case 4:
				{
					Vector3 value = listOfVector3_28[num5];
					value.x = x;
					listOfVector3_28[num5++] = value;
					value = listOfVector3_28[num5];
					value.x = x;
					listOfVector3_28[num5++] = value;
					value = listOfVector3_28[num5];
					value.x = x2;
					listOfVector3_28[num5++] = value;
					value = listOfVector3_28[num5];
					value.x = x2;
					listOfVector3_28[num5++] = value;
					break;
				}
				case 2:
				{
					Vector3 value = listOfVector3_28[num5];
					value.x = x;
					listOfVector3_28[num5++] = value;
					value = listOfVector3_28[num5];
					value.x = x2;
					listOfVector3_28[num5++] = value;
					break;
				}
				case 1:
				{
					Vector3 value = listOfVector3_28[num5];
					value.x = x;
					listOfVector3_28[num5++] = value;
					break;
				}
				}
				num6++;
			}
			break;
		}
		}
	}

	public static int Method04685(List<Vector3> listOfVector3_29, List<int> listOfNumber18, Vector2 vector2_146)
	{
		int i = 0;
		for (int count = listOfNumber18.Count; i < count; i++)
		{
			int num = i << 1;
			int index = num + 1;
			float x = listOfVector3_29[num].x;
			if (vector2_146.x < x)
			{
				continue;
			}
			float x2 = listOfVector3_29[index].x;
			if (vector2_146.x > x2)
			{
				continue;
			}
			float y = listOfVector3_29[num].y;
			if (!(vector2_146.y < y))
			{
				float y2 = listOfVector3_29[index].y;
				if (!(vector2_146.y > y2))
				{
					return listOfNumber18[i];
				}
			}
		}
		return 0;
	}

	public static int Method04686(List<Vector3> listOfVector3_30, List<int> listOfNumber19, Vector2 vector2_147)
	{
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		int index = 0;
		int i = 0;
		for (int count = listOfVector3_30.Count; i < count; i++)
		{
			float num3 = Mathf.Abs(vector2_147.y - listOfVector3_30[i].y);
			if (!(num3 > num2))
			{
				float num4 = Mathf.Abs(vector2_147.x - listOfVector3_30[i].x);
				if (num3 < num2)
				{
					num2 = num3;
					num = num4;
					index = i;
				}
				else if (num4 < num)
				{
					num = num4;
					index = i;
				}
			}
		}
		return listOfNumber19[index];
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static bool Method04687(int number2164)
	{
		return number2164 == 32 || number2164 == 8202 || number2164 == 8203 || number2164 == 8201;
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static void Method04688(ref StringBuilder stringBuilder14)
	{
		int num = stringBuilder14.Length - 1;
		if (num > 0 && Method04687(stringBuilder14[num]))
		{
			stringBuilder14[num] = '\n';
		}
		else
		{
			stringBuilder14.Append('\n');
		}
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	private static void Method04689(ref StringBuilder stringBuilder15)
	{
		int num = stringBuilder15.Length - 1;
		if (num > 0 && Method04687(stringBuilder15[num]))
		{
			stringBuilder15[num] = '\n';
		}
	}

	public static Vector2 Method04690(string text1135)
	{
		Vector2 zero = Vector2.zero;
		if (!string.IsNullOrEmpty(text1135))
		{
			Method04673(text1135);
			int num = 0;
			int number3489 = 0;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = (float)number492 + 0.01f;
			int length = text1135.Length;
			int number3490 = 0;
			bool flag1526 = false;
			bool flag1527 = false;
			bool flag1528 = false;
			bool flag1529 = false;
			bool flag1530 = false;
			for (int i = 0; i < length; i++)
			{
				num = text1135[i];
				if (num == 10)
				{
					if (num2 > num4)
					{
						num4 = num2;
					}
					num2 = 0f;
					num3 += number499;
					number3489 = 0;
					continue;
				}
				if (num < 32)
				{
					number3489 = num;
					continue;
				}
				if (flag365 && Method04682(text1135, ref i, class103_13, flag366, ref number3490, ref flag1526, ref flag1527, ref flag1528, ref flag1529, ref flag1530))
				{
					i--;
					continue;
				}
				BMSymbol bMSymbol = ((!flag367) ? null : Method04674(text1135, i, length));
				float num6 = ((number3490 != 0) ? (number488 * 0.75f) : number488);
				if (bMSymbol != null)
				{
					float num7 = (float)bMSymbol.advance * num6;
					float num8 = num2 + num7;
					if (num8 > num5)
					{
						if (num2 == 0f)
						{
							break;
						}
						if (num2 > num4)
						{
							num4 = num2;
						}
						num2 = 0f;
						num3 += number499;
					}
					else if (num8 > num4)
					{
						num4 = num8;
					}
					num2 += num7 + number498;
					i += bMSymbol.length - 1;
					number3489 = 0;
					continue;
				}
				Class233 class233_2 = Method00043(num, number3489, num6);
				if (class233_2 == null)
				{
					continue;
				}
				number3489 = num;
				float number3491 = class233_2.number484;
				switch (number3490)
				{
				case 1:
				{
					float num10 = number488 * (float)number487 * 0.4f;
					class233_2.vector2_26.y -= num10;
					class233_2.vector2_27.y -= num10;
					break;
				}
				default:
				{
					float num9 = number488 * (float)number487 * 0.05f;
					class233_2.vector2_26.y += num9;
					class233_2.vector2_27.y += num9;
					break;
				}
				case 0:
					break;
				}
				number3491 += number498;
				float num11 = num2 + number3491;
				if (num11 > num5)
				{
					if (num2 == 0f)
					{
						continue;
					}
					num2 = 0f;
					num3 += number499;
				}
				else if (num11 > num4)
				{
					num4 = num11;
				}
				if (Method04687(num))
				{
					if (flag1528)
					{
						num = 95;
					}
					else if (flag1529)
					{
						num = 45;
					}
				}
				num2 = num11;
				if (number3490 != 0)
				{
					num2 = Mathf.Round(num2);
				}
				if (!Method04687(num))
				{
				}
			}
			zero.x = Mathf.Ceil((!(num2 > num4)) ? num4 : (num2 - number498));
			zero.y = Mathf.Ceil(num3 + number499);
		}
		return zero;
	}

	public static int Method04691(string text1136)
	{
		if (string.IsNullOrEmpty(text1136) || number492 < 1)
		{
			return 0;
		}
		Method04673(text1136);
		int length = text1136.Length;
		int num = 0;
		int number3492 = 0;
		int number3493 = 0;
		bool flag1531 = false;
		bool flag1532 = false;
		bool flag1533 = false;
		bool flag1534 = false;
		bool flag1535 = false;
		int i = 0;
		for (int length2 = text1136.Length; i < length2; i++)
		{
			float num2 = ((number3493 != 0) ? (number488 * 0.75f) : number488);
			BMSymbol bMSymbol = ((!flag367) ? null : Method04674(text1136, i, length));
			if (flag365 && Method04682(text1136, ref i, class103_13, flag366, ref number3493, ref flag1531, ref flag1532, ref flag1533, ref flag1534, ref flag1535))
			{
				i--;
				continue;
			}
			if (bMSymbol == null)
			{
				num = text1136[i];
				float num3 = Method04675(num, number3492, num2);
				if (num3 != 0f)
				{
					class103_14.Method00212(number498 + num3);
				}
				number3492 = num;
				continue;
			}
			class103_14.Method00212(number498 + (float)bMSymbol.advance * num2);
			int j = 0;
			for (int num4 = bMSymbol.sequence.Length - 1; j < num4; j++)
			{
				class103_14.Method00212(0f);
			}
			i += bMSymbol.sequence.Length - 1;
			number3492 = 0;
		}
		float num5 = number492;
		int num6 = class103_14.number207;
		while (num6 > 0 && num5 > 0f)
		{
			num5 -= class103_14.Method02237(--num6);
		}
		class103_14.Method00040();
		if (num5 < 0f)
		{
			num6++;
		}
		return num6;
	}

	public static string Method04692(string text1137)
	{
		int length = text1137.Length;
		int num = Method04691(text1137);
		return text1137.Substring(num, length - num);
	}

	public static bool Method04693(string text1139, out string text1138, bool flag1058 = false)
	{
		return Method04693(text1139, out text1138, false, flag1058);
	}

	public static bool Method04693(string text1141, out string text1140, bool flag1059, bool flag1061, bool flag1060 = false)
	{
		if (number492 < 1 || number493 < 1 || number499 < 1f)
		{
			text1140 = string.Empty;
			return false;
		}
		float num = ((number494 <= 0) ? ((float)number493) : Mathf.Min(number493, number499 * (float)number494));
		int num2 = ((number494 <= 0) ? 1000000 : number494);
		num2 = Mathf.FloorToInt(Mathf.Min(num2, num / number499) + 0.01f);
		if (num2 == 0)
		{
			text1140 = string.Empty;
			return false;
		}
		if (string.IsNullOrEmpty(text1141))
		{
			text1141 = " ";
		}
		int length = text1141.Length;
		Method04673(text1141);
		StringBuilder stringBuilder16 = new StringBuilder();
		float num3 = number492;
		float num4 = 0f;
		int i = 0;
		int j = 0;
		int num5 = 1;
		int number3494 = 0;
		bool flag = true;
		bool flag2 = true;
		bool flag3 = false;
		Color color138 = color28;
		int number3495 = 0;
		bool flag1536 = false;
		bool flag1537 = false;
		bool flag1538 = false;
		bool flag1539 = false;
		bool flag1540 = false;
		float num6 = ((!flag1060) ? number498 : ((number498 + Method04675(46, 46, number488)) * 3f));
		int num7 = 0;
		class103_13.Method00212(color138);
		if (!flag367)
		{
			flag1061 = false;
		}
		if (flag1061)
		{
			stringBuilder16.Append("[");
			stringBuilder16.Append(Method03099(color138));
			stringBuilder16.Append("]");
		}
		for (; j < length; j++)
		{
			char c = text1141[j];
			bool flag4 = Method04687(c);
			if (c > '⿿')
			{
				flag3 = true;
			}
			if (c == '\n')
			{
				if (num5 == num2)
				{
					break;
				}
				num4 = 0f;
				if (i < j)
				{
					stringBuilder16.Append(text1141.Substring(i, j - i + 1));
				}
				else
				{
					stringBuilder16.Append(c);
				}
				if (flag1061)
				{
					for (int k = 0; k < class103_13.number207; k++)
					{
						stringBuilder16.Insert(stringBuilder16.Length - 1, "[-]");
					}
					for (int l = 0; l < class103_13.number207; l++)
					{
						stringBuilder16.Append("[");
						stringBuilder16.Append(Method03099(class103_13.Method02237(l)));
						stringBuilder16.Append("]");
					}
				}
				flag = true;
				num5++;
				i = j + 1;
				number3494 = 0;
				continue;
			}
			bool flag5 = flag || num5 == num2;
			int num8 = number3495;
			if (flag365 && Method04682(text1141, ref j, class103_13, flag366, ref number3495, ref flag1536, ref flag1537, ref flag1538, ref flag1539, ref flag1540))
			{
				if (num5 == num2 && flag1060 && i < num7)
				{
					flag = false;
					if (num7 > i)
					{
						stringBuilder16.Append(text1141.Substring(i, num7 - i + 1));
					}
					if (num8 != 0)
					{
						stringBuilder16.Append("[/sub]");
					}
					stringBuilder16.Append("...");
					i = j;
					break;
				}
				if (num7 + 1 > j)
				{
					stringBuilder16.Append(text1141.Substring(i, j - i));
					i = j;
					num7 = j;
				}
				if (flag1061)
				{
					if (flag1540)
					{
						color138 = class103_13.Method02237(class103_13.number207 - 1);
						color138.a *= number501 * color28.a;
					}
					else
					{
						color138 = color28 * class103_13.Method02237(class103_13.number207 - 1);
						color138.a *= number501;
					}
					int m = 0;
					for (int num9 = class103_13.number207 - 2; m < num9; m++)
					{
						color138.a *= class103_13.Method02237(m).a;
					}
				}
				if (i < j)
				{
					stringBuilder16.Append(text1141.Substring(i, j - i));
				}
				else
				{
					stringBuilder16.Append(c);
				}
				i = j--;
				num7 = i;
				continue;
			}
			BMSymbol bMSymbol = ((!flag367) ? null : Method04674(text1141, j, length));
			float num10 = ((number3495 != 0) ? (number488 * 0.75f) : number488);
			float num12;
			if (bMSymbol == null)
			{
				float num11 = Method04675(c, number3494, num10);
				if (num11 == 0f && !flag4)
				{
					continue;
				}
				num12 = number498 + num11;
			}
			else
			{
				num12 = number498 + (float)bMSymbol.advance * num10;
			}
			if (number3495 != 0)
			{
				num12 = Mathf.Round(num12);
			}
			num4 += num12;
			number3494 = c;
			float num13 = ((!flag1060 || !flag5) ? num3 : (num3 - num6));
			if (flag4 && !flag3 && i < j)
			{
				int num14 = j - i;
				if (num5 == num2 && num4 >= num13 && j < length)
				{
					char c2 = text1141[j];
					if (c2 < ' ' || Method04687(c2))
					{
						num14--;
					}
				}
				if (flag5 && flag1060 && i < num7 && num4 < num3 && num4 > num13)
				{
					if (num7 > i)
					{
						stringBuilder16.Append(text1141.Substring(i, num7 - i + 1));
					}
					if (number3495 != 0)
					{
						stringBuilder16.Append("[/sub]");
					}
					stringBuilder16.Append("...");
					i = j;
					break;
				}
				stringBuilder16.Append(text1141.Substring(i, num14 + 1));
				flag = false;
				i = j + 1;
			}
			if (flag1060 && !flag4 && num4 < num13)
			{
				num7 = j;
			}
			if (num4 > num13)
			{
				if (!flag5)
				{
					for (; i < length && Method04687(text1141[i]); i++)
					{
					}
					flag = true;
					num4 = 0f;
					j = i - 1;
					number3494 = 0;
					if (num5++ == num2)
					{
						break;
					}
					if (flag1059)
					{
						Method04689(ref stringBuilder16);
					}
					else
					{
						Method04688(ref stringBuilder16);
					}
					if (flag1061)
					{
						for (int n = 0; n < class103_13.number207; n++)
						{
							stringBuilder16.Insert(stringBuilder16.Length - 1, "[-]");
						}
						for (int num15 = 0; num15 < class103_13.number207; num15++)
						{
							stringBuilder16.Append("[");
							stringBuilder16.Append(Method03099(class103_13.Method02237(num15)));
							stringBuilder16.Append("]");
						}
					}
					continue;
				}
				if (flag1060 && j > 0)
				{
					if (num7 > i)
					{
						stringBuilder16.Append(text1141.Substring(i, num7 - i + 1));
					}
					if (number3495 != 0)
					{
						stringBuilder16.Append("[/sub]");
					}
					stringBuilder16.Append("...");
					i = j;
					break;
				}
				stringBuilder16.Append(text1141.Substring(i, Mathf.Max(0, j - i)));
				if (!flag4 && !flag3)
				{
					flag2 = false;
				}
				if (flag1061 && class103_13.number207 > 0)
				{
					stringBuilder16.Append("[-]");
				}
				if (num5++ == num2)
				{
					i = j;
					break;
				}
				if (flag1059)
				{
					Method04689(ref stringBuilder16);
				}
				else
				{
					Method04688(ref stringBuilder16);
				}
				if (flag1061)
				{
					for (int num16 = 0; num16 < class103_13.number207; num16++)
					{
						stringBuilder16.Insert(stringBuilder16.Length - 1, "[-]");
					}
					for (int num17 = 0; num17 < class103_13.number207; num17++)
					{
						stringBuilder16.Append("[");
						stringBuilder16.Append(Method03099(class103_13.Method02237(num17)));
						stringBuilder16.Append("]");
					}
				}
				flag = true;
				if (flag4)
				{
					i = j + 1;
					num4 = 0f;
				}
				else
				{
					i = j;
					num4 = num12;
				}
				num7 = j;
				number3494 = 0;
			}
			if (bMSymbol != null)
			{
				j += bMSymbol.length - 1;
				number3494 = 0;
			}
		}
		if (i < j)
		{
			stringBuilder16.Append(text1141.Substring(i, j - i));
		}
		if (flag1061 && class103_13.number207 > 0)
		{
			stringBuilder16.Append("[-]");
		}
		text1140 = stringBuilder16.ToString();
		class103_13.Method00040();
		return flag2 && (j == length || ((number494 == 0) ? (num5 == 0) : (num5 == number494)));
	}

	public static void Method03505(string text1142, List<Vector3> listOfVector3_31, List<Vector2> listOfVector2_19, List<Color> listOfColor18)
	{
		if (string.IsNullOrEmpty(text1142))
		{
			return;
		}
		int count = listOfVector3_31.Count;
		Method04673(text1142);
		class103_13.Method00212(Color.white);
		number501 = 1f;
		int num = 0;
		int number3496 = 0;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		float num5 = number497;
		Color a = color28 * color29;
		Color b = color28 * color30;
		Color color = color28;
		int length = text1142.Length;
		Rect rect = default(Rect);
		float num6 = 0f;
		float num7 = 0f;
		float num8 = num5 * number489;
		float num9 = 0f;
		float num10 = (float)number492 + 0.01f;
		int number3497 = 0;
		bool flag1541 = false;
		bool flag1542 = false;
		bool flag1543 = false;
		bool flag1544 = false;
		bool flag1545 = false;
		if (interface011_1 != null)
		{
			rect = interface011_1.get_uvRect();
			num6 = rect.width / (float)interface011_1.get_texWidth();
			num7 = rect.height / (float)interface011_1.get_texHeight();
		}
		for (int i = 0; i < length; i++)
		{
			num = text1142[i];
			num9 = num2;
			if (num == 10)
			{
				if (num2 > num4)
				{
					num4 = num2;
				}
				if (enum067_3 != Enum067.Left)
				{
					Method04684(listOfVector3_31, count, num2 - number498);
					count = listOfVector3_31.Count;
				}
				num2 = 0f;
				num3 += number499;
				number3496 = 0;
				continue;
			}
			if (num < 32)
			{
				number3496 = num;
				continue;
			}
			if (flag365 && Method04682(text1142, ref i, class103_13, flag366, ref number3497, ref flag1541, ref flag1542, ref flag1543, ref flag1544, ref flag1545))
			{
				if (flag1545)
				{
					color = class103_13.Method02237(class103_13.number207 - 1);
					color.a *= number501 * color28.a;
				}
				else
				{
					color = color28 * class103_13.Method02237(class103_13.number207 - 1);
					color.a *= number501;
				}
				int j = 0;
				for (int num11 = class103_13.number207 - 2; j < num11; j++)
				{
					color.a *= class103_13.Method02237(j).a;
				}
				if (flag364)
				{
					a = color29 * color;
					b = color30 * color;
				}
				i--;
				continue;
			}
			BMSymbol bMSymbol = ((!flag367) ? null : Method04674(text1142, i, length));
			float num12 = ((number3497 != 0) ? (number488 * 0.75f) : number488);
			float num13;
			float num14;
			float num16;
			float num15;
			if (bMSymbol != null)
			{
				num13 = num2 + (float)bMSymbol.offsetX * number488;
				num14 = num13 + (float)bMSymbol.width * number488;
				num15 = 0f - (num3 + (float)bMSymbol.offsetY * number488);
				num16 = num15 - (float)bMSymbol.height * number488;
				float num17 = (float)bMSymbol.advance * num12;
				if (num2 + num17 > num10)
				{
					if (num2 == 0f)
					{
						return;
					}
					if (enum067_3 != Enum067.Left && count < listOfVector3_31.Count)
					{
						Method04684(listOfVector3_31, count, num2 - number498);
						count = listOfVector3_31.Count;
					}
					num13 -= num2;
					num14 -= num2;
					num16 -= number499;
					num15 -= number499;
					num2 = 0f;
					num3 += number499;
					num9 = 0f;
				}
				listOfVector3_31.Add(new Vector3(num13, num16));
				listOfVector3_31.Add(new Vector3(num13, num15));
				listOfVector3_31.Add(new Vector3(num14, num15));
				listOfVector3_31.Add(new Vector3(num14, num16));
				num2 += num17 + number498;
				i += bMSymbol.length - 1;
				number3496 = 0;
				if (listOfVector2_19 != null)
				{
					Rect uvRect = bMSymbol.uvRect;
					float xMin = uvRect.xMin;
					float yMin = uvRect.yMin;
					float xMax = uvRect.xMax;
					float yMax = uvRect.yMax;
					listOfVector2_19.Add(new Vector2(xMin, yMin));
					listOfVector2_19.Add(new Vector2(xMin, yMax));
					listOfVector2_19.Add(new Vector2(xMax, yMax));
					listOfVector2_19.Add(new Vector2(xMax, yMin));
				}
				if (listOfColor18 == null)
				{
					continue;
				}
				if (enum068_1 == Enum068.Colored)
				{
					for (int k = 0; k < 4; k++)
					{
						listOfColor18.Add(color);
					}
					continue;
				}
				Color white = Color.white;
				if (enum068_1 == Enum068.NoOutline)
				{
					white.r = -1f;
					white.a = 0f;
				}
				else
				{
					white.a = color.a;
				}
				for (int l = 0; l < 4; l++)
				{
					listOfColor18.Add(white);
				}
				continue;
			}
			Class233 class233_3 = Method00043(num, number3496, num12);
			if (class233_3 == null)
			{
				continue;
			}
			number3496 = num;
			float number3498 = class233_3.number484;
			switch (number3497)
			{
			case 1:
			{
				float num19 = number488 * (float)number487 * 0.4f;
				class233_3.vector2_26.y -= num19;
				class233_3.vector2_27.y -= num19;
				break;
			}
			default:
			{
				float num18 = number488 * (float)number487 * 0.05f;
				class233_3.vector2_26.y += num18;
				class233_3.vector2_27.y += num18;
				break;
			}
			case 0:
				break;
			}
			number3498 += number498;
			num13 = class233_3.vector2_26.x + num2;
			num16 = class233_3.vector2_26.y - num3;
			num14 = class233_3.vector2_27.x + num2;
			num15 = class233_3.vector2_27.y - num3;
			if (num2 + number3498 > num10)
			{
				if (num2 == 0f)
				{
					return;
				}
				if (enum067_3 != Enum067.Left && count < listOfVector3_31.Count)
				{
					Method04684(listOfVector3_31, count, num2 - number498);
					count = listOfVector3_31.Count;
				}
				num13 -= num2;
				num14 -= num2;
				num16 -= number499;
				num15 -= number499;
				num2 = 0f;
				num3 += number499;
				num9 = 0f;
			}
			if (Method04687(num))
			{
				if (flag1543)
				{
					num = 95;
				}
				else if (flag1544)
				{
					num = 45;
				}
			}
			num2 += number3498;
			if (number3497 != 0)
			{
				num2 = Mathf.Round(num2);
			}
			if (Method04687(num))
			{
				continue;
			}
			if (listOfVector2_19 != null)
			{
				if (interface011_1 != null)
				{
					class233_3.vector2_28.x = rect.xMin + num6 * class233_3.vector2_28.x;
					class233_3.vector2_30.x = rect.xMin + num6 * class233_3.vector2_30.x;
					class233_3.vector2_28.y = rect.yMax - num7 * class233_3.vector2_28.y;
					class233_3.vector2_30.y = rect.yMax - num7 * class233_3.vector2_30.y;
					class233_3.vector2_29.x = class233_3.vector2_28.x;
					class233_3.vector2_29.y = class233_3.vector2_30.y;
					class233_3.vector2_31.x = class233_3.vector2_30.x;
					class233_3.vector2_31.y = class233_3.vector2_28.y;
				}
				int m = 0;
				for (int num20 = ((!flag1541) ? 1 : 4); m < num20; m++)
				{
					listOfVector2_19.Add(class233_3.vector2_28);
					listOfVector2_19.Add(class233_3.vector2_29);
					listOfVector2_19.Add(class233_3.vector2_30);
					listOfVector2_19.Add(class233_3.vector2_31);
				}
			}
			if (listOfColor18 != null)
			{
				if (class233_3.number485 == 0 || class233_3.number485 == 15)
				{
					if (flag364)
					{
						float num21 = num8 + class233_3.vector2_26.y / number488;
						float num22 = num8 + class233_3.vector2_27.y / number488;
						num21 /= num8;
						num22 /= num8;
						color32 = Color.Lerp(a, b, num21);
						color33 = Color.Lerp(a, b, num22);
						int n = 0;
						for (int num23 = ((!flag1541) ? 1 : 4); n < num23; n++)
						{
							listOfColor18.Add(color32);
							listOfColor18.Add(color33);
							listOfColor18.Add(color33);
							listOfColor18.Add(color32);
						}
					}
					else
					{
						int num24 = 0;
						for (int num25 = ((!flag1541) ? 4 : 16); num24 < num25; num24++)
						{
							listOfColor18.Add(color);
						}
					}
				}
				else
				{
					Color item = color;
					item *= 0.49f;
					switch (class233_3.number485)
					{
					case 1:
						item.b += 0.51f;
						break;
					case 2:
						item.g += 0.51f;
						break;
					case 4:
						item.r += 0.51f;
						break;
					case 8:
						item.a += 0.51f;
						break;
					}
					int num26 = 0;
					for (int num27 = ((!flag1541) ? 4 : 16); num26 < num27; num26++)
					{
						listOfColor18.Add(item);
					}
				}
			}
			if (!flag1541)
			{
				if (!flag1542)
				{
					listOfVector3_31.Add(new Vector3(num13, num16));
					listOfVector3_31.Add(new Vector3(num13, num15));
					listOfVector3_31.Add(new Vector3(num14, num15));
					listOfVector3_31.Add(new Vector3(num14, num16));
				}
				else
				{
					float num28 = (float)number487 * 0.1f * ((num15 - num16) / (float)number487);
					listOfVector3_31.Add(new Vector3(num13 - num28, num16));
					listOfVector3_31.Add(new Vector3(num13 + num28, num15));
					listOfVector3_31.Add(new Vector3(num14 + num28, num15));
					listOfVector3_31.Add(new Vector3(num14 - num28, num16));
				}
			}
			else
			{
				for (int num29 = 0; num29 < 4; num29++)
				{
					float num30 = arrayOfNumber13[num29 * 2];
					float num31 = arrayOfNumber13[num29 * 2 + 1];
					float num32 = ((!flag1542) ? 0f : ((float)number487 * 0.1f * ((num15 - num16) / (float)number487)));
					listOfVector3_31.Add(new Vector3(num13 + num30 - num32, num16 + num31));
					listOfVector3_31.Add(new Vector3(num13 + num30 + num32, num15 + num31));
					listOfVector3_31.Add(new Vector3(num14 + num30 + num32, num15 + num31));
					listOfVector3_31.Add(new Vector3(num14 + num30 - num32, num16 + num31));
				}
			}
			if (!flag1543 && !flag1544)
			{
				continue;
			}
			Class233 iIJJIIJJIJJJJJJIIIIIIJJIIJJJIIIJJJJJIIJJJJJIJIJ2 = Method00043((!flag1544) ? 95 : 45, number3496, num12);
			if (iIJJIIJJIJJJJJJIIIIIIJJIIJJJIIIJJJJJIIJJJJJIJIJ2 == null)
			{
				continue;
			}
			if (listOfVector2_19 != null)
			{
				if (interface011_1 != null)
				{
					iIJJIIJJIJJJJJJIIIIIIJJIIJJJIIIJJJJJIIJJJJJIJIJ2.vector2_28.x = rect.xMin + num6 * iIJJIIJJIJJJJJJIIIIIIJJIIJJJIIIJJJJJIIJJJJJIJIJ2.vector2_28.x;
					iIJJIIJJIJJJJJJIIIIIIJJIIJJJIIIJJJJJIIJJJJJIJIJ2.vector2_30.x = rect.xMin + num6 * iIJJIIJJIJJJJJJIIIIIIJJIIJJJIIIJJJJJIIJJJJJIJIJ2.vector2_30.x;
					iIJJIIJJIJJJJJJIIIIIIJJIIJJJIIIJJJJJIIJJJJJIJIJ2.vector2_28.y = rect.yMax - num7 * iIJJIIJJIJJJJJJIIIIIIJJIIJJJIIIJJJJJIIJJJJJIJIJ2.vector2_28.y;
					iIJJIIJJIJJJJJJIIIIIIJJIIJJJIIIJJJJJIIJJJJJIJIJ2.vector2_30.y = rect.yMax - num7 * iIJJIIJJIJJJJJJIIIIIIJJIIJJJIIIJJJJJIIJJJJJIJIJ2.vector2_30.y;
				}
				float x = (iIJJIIJJIJJJJJJIIIIIIJJIIJJJIIIJJJJJIIJJJJJIJIJ2.vector2_28.x + iIJJIIJJIJJJJJJIIIIIIJJIIJJJIIIJJJJJIIJJJJJIJIJ2.vector2_30.x) * 0.5f;
				int num33 = 0;
				for (int num34 = ((!flag1541) ? 1 : 4); num33 < num34; num33++)
				{
					listOfVector2_19.Add(new Vector2(x, iIJJIIJJIJJJJJJIIIIIIJJIIJJJIIIJJJJJIIJJJJJIJIJ2.vector2_28.y));
					listOfVector2_19.Add(new Vector2(x, iIJJIIJJIJJJJJJIIIIIIJJIIJJJIIIJJJJJIIJJJJJIJIJ2.vector2_30.y));
					listOfVector2_19.Add(new Vector2(x, iIJJIIJJIJJJJJJIIIIIIJJIIJJJIIIJJJJJIIJJJJJIJIJ2.vector2_30.y));
					listOfVector2_19.Add(new Vector2(x, iIJJIIJJIJJJJJJIIIIIIJJIIJJJIIIJJJJJIIJJJJJIJIJ2.vector2_28.y));
				}
			}
			num16 = 0f - num3 + iIJJIIJJIJJJJJJIIIIIIJJIIJJJIIIJJJJJIIJJJJJIJIJ2.vector2_26.y;
			num15 = 0f - num3 + iIJJIIJJIJJJJJJIIIIIIJJIIJJJIIIJJJJJIIJJJJJIJIJ2.vector2_27.y;
			if (flag1541)
			{
				for (int num35 = 0; num35 < 4; num35++)
				{
					float num36 = arrayOfNumber13[num35 * 2];
					float num37 = arrayOfNumber13[num35 * 2 + 1];
					listOfVector3_31.Add(new Vector3(num9 + num36, num16 + num37));
					listOfVector3_31.Add(new Vector3(num9 + num36, num15 + num37));
					listOfVector3_31.Add(new Vector3(num2 + num36, num15 + num37));
					listOfVector3_31.Add(new Vector3(num2 + num36, num16 + num37));
				}
			}
			else
			{
				listOfVector3_31.Add(new Vector3(num9, num16));
				listOfVector3_31.Add(new Vector3(num9, num15));
				listOfVector3_31.Add(new Vector3(num2, num15));
				listOfVector3_31.Add(new Vector3(num2, num16));
			}
			if (flag364)
			{
				float num38 = num8 + iIJJIIJJIJJJJJJIIIIIIJJIIJJJIIIJJJJJIIJJJJJIJIJ2.vector2_26.y / num12;
				float num39 = num8 + iIJJIIJJIJJJJJJIIIIIIJJIIJJJIIIJJJJJIIJJJJJIJIJ2.vector2_27.y / num12;
				num38 /= num8;
				num39 /= num8;
				color32 = Color.Lerp(a, b, num38);
				color33 = Color.Lerp(a, b, num39);
				int num40 = 0;
				for (int num41 = ((!flag1541) ? 1 : 4); num40 < num41; num40++)
				{
					listOfColor18.Add(color32);
					listOfColor18.Add(color33);
					listOfColor18.Add(color33);
					listOfColor18.Add(color32);
				}
			}
			else
			{
				int num42 = 0;
				for (int num43 = ((!flag1541) ? 4 : 16); num42 < num43; num42++)
				{
					listOfColor18.Add(color);
				}
			}
		}
		if (enum067_3 != Enum067.Left && count < listOfVector3_31.Count)
		{
			Method04684(listOfVector3_31, count, num2 - number498);
			count = listOfVector3_31.Count;
		}
		class103_13.Method00040();
	}

	public static void Method04694(string text1143, List<Vector3> listOfVector3_32, List<int> listOfNumber20)
	{
		if (string.IsNullOrEmpty(text1143))
		{
			text1143 = " ";
		}
		Method04673(text1143);
		float num = 0f;
		float num2 = 0f;
		float num3 = (float)number492 + 0.01f;
		int length = text1143.Length;
		int count = listOfVector3_32.Count;
		int num4 = 0;
		int number3499 = 0;
		int number3500 = 0;
		bool flag1546 = false;
		bool flag1547 = false;
		bool flag1548 = false;
		bool flag1549 = false;
		bool flag1550 = false;
		for (int i = 0; i < length; i++)
		{
			num4 = text1143[i];
			float num5 = ((number3500 != 0) ? (number488 * 0.75f) : number488);
			float num6 = num5 * 0.5f;
			listOfVector3_32.Add(new Vector3(num, 0f - num2 - num6));
			listOfNumber20.Add(i);
			if (num4 == 10)
			{
				if (enum067_3 != Enum067.Left)
				{
					Method04684(listOfVector3_32, count, num - number498, 1);
					count = listOfVector3_32.Count;
				}
				num = 0f;
				num2 += number499;
				number3499 = 0;
				continue;
			}
			if (num4 < 32)
			{
				number3499 = 0;
				continue;
			}
			if (flag365 && Method04682(text1143, ref i, class103_13, flag366, ref number3500, ref flag1546, ref flag1547, ref flag1548, ref flag1549, ref flag1550))
			{
				i--;
				continue;
			}
			BMSymbol bMSymbol = ((!flag367) ? null : Method04674(text1143, i, length));
			if (bMSymbol == null)
			{
				float num7 = Method04675(num4, number3499, num5);
				if (num7 == 0f)
				{
					continue;
				}
				num7 += number498;
				if (num + num7 > num3)
				{
					if (num == 0f)
					{
						return;
					}
					if (enum067_3 != Enum067.Left && count < listOfVector3_32.Count)
					{
						Method04684(listOfVector3_32, count, num - number498, 1);
						count = listOfVector3_32.Count;
					}
					num = num7;
					num2 += number499;
				}
				else
				{
					num += num7;
				}
				listOfVector3_32.Add(new Vector3(num, 0f - num2 - num6));
				listOfNumber20.Add(i + 1);
				number3499 = num4;
				continue;
			}
			float num8 = (float)bMSymbol.advance * num5 + number498;
			if (num + num8 > num3)
			{
				if (num == 0f)
				{
					return;
				}
				if (enum067_3 != Enum067.Left && count < listOfVector3_32.Count)
				{
					Method04684(listOfVector3_32, count, num - number498, 1);
					count = listOfVector3_32.Count;
				}
				num = num8;
				num2 += number499;
			}
			else
			{
				num += num8;
			}
			listOfVector3_32.Add(new Vector3(num, 0f - num2 - num6));
			listOfNumber20.Add(i + 1);
			i += bMSymbol.sequence.Length - 1;
			number3499 = 0;
		}
		if (enum067_3 != Enum067.Left && count < listOfVector3_32.Count)
		{
			Method04684(listOfVector3_32, count, num - number498, 1);
		}
	}

	public static void Method04695(string text1144, List<Vector3> listOfVector3_33, List<int> listOfNumber21)
	{
		if (string.IsNullOrEmpty(text1144))
		{
			text1144 = " ";
		}
		Method04673(text1144);
		float num = 0f;
		float num2 = 0f;
		float num3 = (float)number492 + 0.01f;
		float num4 = (float)number487 * number488;
		int length = text1144.Length;
		int count = listOfVector3_33.Count;
		int num5 = 0;
		int number3501 = 0;
		int number3502 = 0;
		bool flag1551 = false;
		bool flag1552 = false;
		bool flag1553 = false;
		bool flag1554 = false;
		bool flag1555 = false;
		for (int i = 0; i < length; i++)
		{
			num5 = text1144[i];
			float num6 = ((number3502 != 0) ? (number488 * 0.75f) : number488);
			if (num5 == 10)
			{
				if (enum067_3 != Enum067.Left)
				{
					Method04684(listOfVector3_33, count, num - number498, 2);
					count = listOfVector3_33.Count;
				}
				num = 0f;
				num2 += number499;
				number3501 = 0;
				continue;
			}
			if (num5 < 32)
			{
				number3501 = 0;
				continue;
			}
			if (flag365 && Method04682(text1144, ref i, class103_13, flag366, ref number3502, ref flag1551, ref flag1552, ref flag1553, ref flag1554, ref flag1555))
			{
				i--;
				continue;
			}
			BMSymbol bMSymbol = ((!flag367) ? null : Method04674(text1144, i, length));
			if (bMSymbol == null)
			{
				float num7 = Method04675(num5, number3501, num6);
				if (num7 == 0f)
				{
					continue;
				}
				float num8 = num7 + number498;
				if (num + num8 > num3)
				{
					if (num == 0f)
					{
						return;
					}
					if (enum067_3 != Enum067.Left && count < listOfVector3_33.Count)
					{
						Method04684(listOfVector3_33, count, num - number498, 2);
						count = listOfVector3_33.Count;
					}
					num = 0f;
					num2 += number499;
					number3501 = 0;
					i--;
				}
				else
				{
					listOfNumber21.Add(i);
					listOfVector3_33.Add(new Vector3(num, 0f - num2 - num4));
					listOfVector3_33.Add(new Vector3(num + num8, 0f - num2));
					number3501 = num5;
					num += num8;
				}
				continue;
			}
			float num9 = (float)bMSymbol.advance * num6 + number498;
			if (num + num9 > num3)
			{
				if (num == 0f)
				{
					return;
				}
				if (enum067_3 != Enum067.Left && count < listOfVector3_33.Count)
				{
					Method04684(listOfVector3_33, count, num - number498, 2);
					count = listOfVector3_33.Count;
				}
				num = 0f;
				num2 += number499;
				number3501 = 0;
				i--;
			}
			else
			{
				listOfNumber21.Add(i);
				listOfVector3_33.Add(new Vector3(num, 0f - num2 - num4));
				listOfVector3_33.Add(new Vector3(num + num9, 0f - num2));
				i += bMSymbol.sequence.Length - 1;
				num += num9;
				number3501 = 0;
			}
		}
		if (enum067_3 != Enum067.Left && count < listOfVector3_33.Count)
		{
			Method04684(listOfVector3_33, count, num - number498, 2);
		}
	}

	public static void Method04696(string text1145, int number2165, int number2166, List<Vector3> listOfVector3_35, List<Vector3> listOfVector3_34)
	{
		if (string.IsNullOrEmpty(text1145))
		{
			text1145 = " ";
		}
		Method04673(text1145);
		int num = number2166;
		if (number2165 > number2166)
		{
			number2166 = number2165;
			number2165 = num;
		}
		float num2 = 0f;
		float num3 = 0f;
		float num4 = (float)number487 * number488;
		int number3503 = ((listOfVector3_35 != null) ? listOfVector3_35.Count : 0);
		int num5 = ((listOfVector3_34 != null) ? listOfVector3_34.Count : 0);
		int length = text1145.Length;
		int i = 0;
		int num6 = 0;
		int number3504 = 0;
		bool flag = false;
		bool flag2 = false;
		int number3505 = 0;
		bool flag1556 = false;
		bool flag1557 = false;
		bool flag1558 = false;
		bool flag1559 = false;
		bool flag1560 = false;
		Vector2 vector = Vector2.zero;
		Vector2 vector2 = Vector2.zero;
		for (; i < length; i++)
		{
			float num7 = ((number3505 != 0) ? (number488 * 0.75f) : number488);
			if (listOfVector3_35 != null && !flag2 && num <= i)
			{
				flag2 = true;
				listOfVector3_35.Add(new Vector3(num2 - 1f, 0f - num3 - num4));
				listOfVector3_35.Add(new Vector3(num2 - 1f, 0f - num3));
				listOfVector3_35.Add(new Vector3(num2 + 1f, 0f - num3));
				listOfVector3_35.Add(new Vector3(num2 + 1f, 0f - num3 - num4));
			}
			num6 = text1145[i];
			if (num6 == 10)
			{
				if (listOfVector3_35 != null && flag2)
				{
					if (enum067_3 != Enum067.Left)
					{
						Method04684(listOfVector3_35, number3503, num2 - number498);
					}
					listOfVector3_35 = null;
				}
				if (listOfVector3_34 != null)
				{
					if (flag)
					{
						flag = false;
						listOfVector3_34.Add(vector2);
						listOfVector3_34.Add(vector);
					}
					else if (number2165 <= i && number2166 > i)
					{
						listOfVector3_34.Add(new Vector3(num2, 0f - num3 - num4));
						listOfVector3_34.Add(new Vector3(num2, 0f - num3));
						listOfVector3_34.Add(new Vector3(num2 + 2f, 0f - num3));
						listOfVector3_34.Add(new Vector3(num2 + 2f, 0f - num3 - num4));
					}
					if (enum067_3 != Enum067.Left && num5 < listOfVector3_34.Count)
					{
						Method04684(listOfVector3_34, num5, num2 - number498);
						num5 = listOfVector3_34.Count;
					}
				}
				num2 = 0f;
				num3 += number499;
				number3504 = 0;
				continue;
			}
			if (num6 < 32)
			{
				number3504 = 0;
				continue;
			}
			if (flag365 && Method04682(text1145, ref i, class103_13, flag366, ref number3505, ref flag1556, ref flag1557, ref flag1558, ref flag1559, ref flag1560))
			{
				i--;
				continue;
			}
			BMSymbol bMSymbol = ((!flag367) ? null : Method04674(text1145, i, length));
			float num8 = ((bMSymbol == null) ? Method04675(num6, number3504, num7) : ((float)bMSymbol.advance * num7));
			if (num8 == 0f)
			{
				continue;
			}
			float num9 = num2;
			float num10 = num2 + num8;
			float num11 = 0f - num3 - num4;
			float num12 = 0f - num3;
			if (num10 + number498 > (float)number492)
			{
				if (num2 == 0f)
				{
					return;
				}
				if (listOfVector3_35 != null && flag2)
				{
					if (enum067_3 != Enum067.Left)
					{
						Method04684(listOfVector3_35, number3503, num2 - number498);
					}
					listOfVector3_35 = null;
				}
				if (listOfVector3_34 != null)
				{
					if (flag)
					{
						flag = false;
						listOfVector3_34.Add(vector2);
						listOfVector3_34.Add(vector);
					}
					else if (number2165 <= i && number2166 > i)
					{
						listOfVector3_34.Add(new Vector3(num2, 0f - num3 - num4));
						listOfVector3_34.Add(new Vector3(num2, 0f - num3));
						listOfVector3_34.Add(new Vector3(num2 + 2f, 0f - num3));
						listOfVector3_34.Add(new Vector3(num2 + 2f, 0f - num3 - num4));
					}
					if (enum067_3 != Enum067.Left && num5 < listOfVector3_34.Count)
					{
						Method04684(listOfVector3_34, num5, num2 - number498);
						num5 = listOfVector3_34.Count;
					}
				}
				num9 -= num2;
				num10 -= num2;
				num11 -= number499;
				num12 -= number499;
				num2 = 0f;
				num3 += number499;
			}
			num2 += num8 + number498;
			if (listOfVector3_34 != null)
			{
				if (number2165 > i || number2166 <= i)
				{
					if (flag)
					{
						flag = false;
						listOfVector3_34.Add(vector2);
						listOfVector3_34.Add(vector);
					}
				}
				else if (!flag)
				{
					flag = true;
					listOfVector3_34.Add(new Vector3(num9, num11));
					listOfVector3_34.Add(new Vector3(num9, num12));
				}
			}
			vector = new Vector2(num10, num11);
			vector2 = new Vector2(num10, num12);
			number3504 = num6;
		}
		if (listOfVector3_35 != null)
		{
			if (!flag2)
			{
				listOfVector3_35.Add(new Vector3(num2 - 1f, 0f - num3 - num4));
				listOfVector3_35.Add(new Vector3(num2 - 1f, 0f - num3));
				listOfVector3_35.Add(new Vector3(num2 + 1f, 0f - num3));
				listOfVector3_35.Add(new Vector3(num2 + 1f, 0f - num3 - num4));
			}
			if (enum067_3 != Enum067.Left)
			{
				Method04684(listOfVector3_35, number3503, num2 - number498);
			}
		}
		if (listOfVector3_34 != null)
		{
			if (flag)
			{
				listOfVector3_34.Add(vector2);
				listOfVector3_34.Add(vector);
			}
			else if (number2165 < i && number2166 == i)
			{
				listOfVector3_34.Add(new Vector3(num2, 0f - num3 - num4));
				listOfVector3_34.Add(new Vector3(num2, 0f - num3));
				listOfVector3_34.Add(new Vector3(num2 + 2f, 0f - num3));
				listOfVector3_34.Add(new Vector3(num2 + 2f, 0f - num3 - num4));
			}
			if (enum067_3 != Enum067.Left && num5 < listOfVector3_34.Count)
			{
				Method04684(listOfVector3_34, num5, num2 - number498);
			}
		}
		class103_13.Method00040();
	}

	public static bool Method04697(ref string text1149, ref int number2167, string text1148, string text1146 = null, string text1147 = null)
	{
		if (number2167 == -1)
		{
			return false;
		}
		number2167 = text1149.IndexOf(text1148, number2167);
		if (number2167 == -1)
		{
			return false;
		}
		if (number2167 > 5)
		{
			for (int num = number2167 - 5; num >= 0; num--)
			{
				if (text1149[num] == '[')
				{
					if (text1149[num + 1] == 'u' && text1149[num + 2] == 'r' && text1149[num + 3] == 'l' && text1149[num + 4] == '=')
					{
						number2167 += text1148.Length;
						return Method04697(ref text1149, ref number2167, text1148, text1146, text1147);
					}
					if (text1149[num + 1] == '/' && text1149[num + 2] == 'u' && text1149[num + 3] == 'r' && text1149[num + 4] == 'l')
					{
						break;
					}
				}
			}
		}
		int num2 = number2167 + text1148.Length;
		int num3 = text1149.IndexOfAny(new char[5] { ' ', '\n', '\u200a', '\u200b', '\u2009' }, num2);
		if (num3 == -1)
		{
			num3 = text1149.Length;
		}
		int num4 = text1149.IndexOfAny(new char[2] { '/', ' ' }, num2);
		if (num4 == -1 || num4 == num2)
		{
			number2167 += text1148.Length;
			return true;
		}
		string text = text1149.Substring(0, number2167);
		string text2 = text1149.Substring(number2167, num3 - number2167);
		string text3 = text1149.Substring(num3);
		string text4 = text1149.Substring(num2, num4 - num2);
		if (!string.IsNullOrEmpty(text1146))
		{
			text += text1146;
		}
		text1149 = text + "[url=" + text2 + "][u]" + text4 + "[/u][/url]";
		number2167 = text1149.Length;
		if (string.IsNullOrEmpty(text1147))
		{
			text1149 += text3;
		}
		else
		{
			text1149 = text1149 + text1147 + text3;
		}
		return true;
	}

	public static bool Method04698(ref string text1153, ref int number2168, string text1154, string text1151, string text1150 = null, string text1152 = null)
	{
		int num = text1153.IndexOf(text1154, number2168, StringComparison.CurrentCultureIgnoreCase);
		if (num == -1)
		{
			return false;
		}
		if (num > 5)
		{
			for (int num2 = num - 5; num2 >= 0; num2--)
			{
				if (text1153[num2] == '[')
				{
					if (text1153[num2 + 1] == 'u' && text1153[num2 + 2] == 'r' && text1153[num2 + 3] == 'l' && text1153[num2 + 4] == '=')
					{
						number2168 = num + text1154.Length;
						return Method04698(ref text1153, ref number2168, text1154, text1151, text1150, text1152);
					}
					if (text1153[num2 + 1] == '/' && text1153[num2 + 2] == 'u' && text1153[num2 + 3] == 'r' && text1153[num2 + 4] == 'l')
					{
						break;
					}
				}
			}
		}
		string text = text1153.Substring(0, num);
		string text2 = "[url=" + text1151 + "][u]";
		string text3 = text1153.Substring(num, text1154.Length);
		if (!string.IsNullOrEmpty(text1150))
		{
			text3 = text1150 + text3;
		}
		if (!string.IsNullOrEmpty(text1152))
		{
			text3 += text1152;
		}
		string text4 = text1153.Substring(num + text1154.Length);
		text1153 = text + text2 + text3 + "[/u][/url]";
		number2168 = text1153.Length;
		text1153 += text4;
		return true;
	}

	public static void Method04699(ref string text1157, string text1155 = null, string text1156 = null)
	{
		int number3506 = 0;
		while (number3506 < text1157.Length && Method04697(ref text1157, ref number3506, "http://", text1155, text1156))
		{
		}
		int JJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ2 = 0;
		while (JJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ2 < text1157.Length && Method04697(ref text1157, ref JJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ2, "https://", text1155, text1156))
		{
		}
	}
}
