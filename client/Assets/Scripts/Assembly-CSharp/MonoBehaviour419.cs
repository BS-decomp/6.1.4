using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("NGUI/UI/Label")]
[ExecuteInEditMode]
public class MonoBehaviour419 : MonoBehaviour301
{
	[Attribute007]
	public enum Enum100
	{
		None = 0,
		Shadow = 1,
		Outline = 2,
		Outline8 = 3
	}

	[Attribute007]
	public enum Enum101
	{
		ShrinkContent = 0,
		ClampContent = 1,
		ResizeFreely = 2,
		ResizeHeight = 3
	}

	[Attribute007]
	public enum Enum102
	{
		Never = 0,
		OnDesktop = 1,
		Always = 2
	}

	[Attribute007]
	public enum Enum103
	{
		None = 0,
		ToUppercase = 1,
		ToLowercase = 2,
		Custom = 255
	}

	public delegate string Delegate096(string text1777);

	public Enum102 enum102_1 = Enum102.Always;

	[HideInInspector]
	[SerializeField]
	private Font mTrueTypeFont;

	[HideInInspector]
	[SerializeField]
	private UnityEngine.Object mFont;

	[Multiline(6)]
	[HideInInspector]
	[SerializeField]
	private string mText = string.Empty;

	[HideInInspector]
	[SerializeField]
	private int mFontSize = 16;

	[SerializeField]
	[HideInInspector]
	private FontStyle mFontStyle;

	[HideInInspector]
	[SerializeField]
	private Class232.Enum067 mAlignment;

	[HideInInspector]
	[SerializeField]
	private bool mEncoding;

	[HideInInspector]
	[SerializeField]
	private int mMaxLineCount = 1;

	[HideInInspector]
	[SerializeField]
	private Enum100 mEffectStyle;

	[HideInInspector]
	[SerializeField]
	private Color mEffectColor = Color.black;

	[HideInInspector]
	[SerializeField]
	private Class232.Enum068 mSymbols = Class232.Enum068.Normal;

	[HideInInspector]
	[SerializeField]
	private Vector2 mEffectDistance = Vector2.one;

	[SerializeField]
	[HideInInspector]
	private Enum101 mOverflow = Enum101.ResizeHeight;

	[SerializeField]
	[HideInInspector]
	private bool mApplyGradient;

	[SerializeField]
	[HideInInspector]
	private Color mGradientTop = Color.white;

	[HideInInspector]
	[SerializeField]
	private Color mGradientBottom = new Color(0.7f, 0.7f, 0.7f);

	[SerializeField]
	[HideInInspector]
	private int mSpacingX;

	[SerializeField]
	[HideInInspector]
	private int mSpacingY;

	[HideInInspector]
	[SerializeField]
	private bool mUseFloatSpacing;

	[HideInInspector]
	[SerializeField]
	private float mFloatSpacingX;

	[HideInInspector]
	[SerializeField]
	private float mFloatSpacingY;

	[HideInInspector]
	[SerializeField]
	private bool mOverflowEllipsis;

	[SerializeField]
	[HideInInspector]
	private int mOverflowWidth;

	[HideInInspector]
	[SerializeField]
	private int mOverflowHeight;

	[SerializeField]
	[HideInInspector]
	private Enum103 mModifier;

	[SerializeField]
	[HideInInspector]
	private bool mShrinkToFit;

	[HideInInspector]
	[SerializeField]
	private int mMaxLineWidth;

	[HideInInspector]
	[SerializeField]
	private int mMaxLineHeight;

	[SerializeField]
	[HideInInspector]
	private float mLineWidth;

	[HideInInspector]
	[SerializeField]
	private bool mMultiline = true;

	private Font font3;

	private float number908 = 1f;

	private bool flag616 = true;

	private string text280;

	private bool flag617;

	private Vector2 vector2_63 = Vector2.zero;

	private float number909 = 1f;

	private int number910;

	private int number911;

	private int number912;

	public Delegate096 delegate096_1;

	private static global::Class103<MonoBehaviour419> class103_29 = new global::Class103<MonoBehaviour419>();

	private static Dictionary<Font, int> dictionary127 = new Dictionary<Font, int>();

	[NonSerialized]
	private static global::Class103<MonoBehaviour093> class103_30;

	private static bool flag618 = false;

	private static List<Vector3> listOfVector3_6 = new List<Vector3>();

	private static List<int> listOfNumber17 = new List<int>();

	[CompilerGenerated]
	private static TimerManager.Callback callback240;

	public int NumberProp143
	{
		get
		{
			return Method07163();
		}
	}

	private bool FlagProp184
	{
		get
		{
			return Method07167();
		}
		set
		{
			Method07166(value);
		}
	}

	public override bool FlagProp21
	{
		get
		{
			return Method00905();
		}
	}

	public override bool FlagProp22
	{
		get
		{
			return Method00906();
		}
	}

	public override Material MaterialProp3
	{
		get
		{
			return Method03877();
		}
		set
		{
			Method03868(value);
		}
	}

	public override Texture TextureProp2
	{
		get
		{
			return Method02416();
		}
		set
		{
			Method02411(value);
		}
	}

	[Obsolete("Use UILabel.bitmapFont instead")]
	public UnityEngine.Object ObjectProp5
	{
		get
		{
			return Method07171();
		}
		set
		{
			Method07151(value);
		}
	}

	public Interface011 Interface011Prop2
	{
		get
		{
			return Method07176();
		}
		set
		{
			Method07153(value);
		}
	}

	public Interface001 Interface001Prop5
	{
		get
		{
			return Method03618();
		}
		set
		{
			Method03611(value);
		}
	}

	public Font FontProp2
	{
		get
		{
			return Method07116();
		}
		set
		{
			Method07135(value);
		}
	}

	public UnityEngine.Object ObjectProp6
	{
		get
		{
			return Method03273();
		}
		set
		{
			Method03269(value);
		}
	}

	public string TextProp75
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

	public int NumberProp144
	{
		get
		{
			return Method07100();
		}
	}

	public int NumberProp145
	{
		get
		{
			return Method07149();
		}
		set
		{
			Method07097(value);
		}
	}

	public FontStyle FontStyleProp2
	{
		get
		{
			return Method07155();
		}
		set
		{
			Method07119(value);
		}
	}

	public Class232.Enum067 Enum067Prop1
	{
		get
		{
			return Method07132();
		}
		set
		{
			Method07101(value);
		}
	}

	public bool FlagProp185
	{
		get
		{
			return Method03865();
		}
		set
		{
			Method03869(value);
		}
	}

	public Color ColorProp11
	{
		get
		{
			return Method03864();
		}
		set
		{
			Method03875(value);
		}
	}

	public Color ColorProp12
	{
		get
		{
			return Method03872();
		}
		set
		{
			Method03858(value);
		}
	}

	public int NumberProp146
	{
		get
		{
			return Method07160();
		}
		set
		{
			Method07122(value);
		}
	}

	public int NumberProp147
	{
		get
		{
			return Method07154();
		}
		set
		{
			Method07094(value);
		}
	}

	public bool FlagProp186
	{
		get
		{
			return Method07147();
		}
		set
		{
			Method07103(value);
		}
	}

	public float NumberProp148
	{
		get
		{
			return Method07169();
		}
		set
		{
			Method07099(value);
		}
	}

	public float NumberProp149
	{
		get
		{
			return Method07107();
		}
		set
		{
			Method07173(value);
		}
	}

	public float NumberProp150
	{
		get
		{
			return Method07114();
		}
	}

	public float NumberProp151
	{
		get
		{
			return Method07108();
		}
	}

	public bool FlagProp187
	{
		get
		{
			return Method07172();
		}
		set
		{
			Method07127(value);
		}
	}

	public int NumberProp152
	{
		get
		{
			return Method07139();
		}
		set
		{
			Method07102(value);
		}
	}

	public int NumberProp153
	{
		get
		{
			return Method07130();
		}
		set
		{
			Method07110(value);
		}
	}

	private bool FlagProp188
	{
		get
		{
			return Method07162();
		}
	}

	public bool FlagProp189
	{
		get
		{
			return Method07152();
		}
		set
		{
			Method07096(value);
		}
	}

	public Class232.Enum068 Enum068Prop1
	{
		get
		{
			return Method07104();
		}
		set
		{
			Method07124(value);
		}
	}

	public Enum101 Enum101Prop1
	{
		get
		{
			return Method07131();
		}
		set
		{
			Method07117(value);
		}
	}

	[Obsolete("Use 'width' instead")]
	public int NumberProp154
	{
		get
		{
			return Method07118();
		}
		set
		{
			Method07159(value);
		}
	}

	[Obsolete("Use 'height' instead")]
	public int NumberProp155
	{
		get
		{
			return Method03234();
		}
		set
		{
			Method07168(value);
		}
	}

	public bool FlagProp190
	{
		get
		{
			return Method07175();
		}
		set
		{
			Method07095(value);
		}
	}

	public override Vector3[] ArrayOfVector3Prop1
	{
		get
		{
			return Method00914();
		}
	}

	public override Vector3[] ArrayOfVector3Prop2
	{
		get
		{
			return Method00915();
		}
	}

	public override Vector4 Vector4Prop4
	{
		get
		{
			return Method03874();
		}
	}

	public int NumberProp156
	{
		get
		{
			return Method07179();
		}
		set
		{
			Method07133(value);
		}
	}

	public Enum100 Enum100Prop1
	{
		get
		{
			return Method07144();
		}
		set
		{
			Method07141(value);
		}
	}

	public Color ColorProp13
	{
		get
		{
			return Method07106();
		}
		set
		{
			Method07150(value);
		}
	}

	public Vector2 Vector2Prop22
	{
		get
		{
			return Method07098();
		}
		set
		{
			Method07112(value);
		}
	}

	public int NumberProp157
	{
		get
		{
			return Method07158();
		}
	}

	[Obsolete("Use 'overflowMethod == UILabel.Overflow.ShrinkContent' instead")]
	public bool FlagProp191
	{
		get
		{
			return Method07123();
		}
		set
		{
			Method07129(value);
		}
	}

	public string TextProp76
	{
		get
		{
			return Method07134();
		}
	}

	public Vector2 Vector2Prop23
	{
		get
		{
			return Method07164();
		}
	}

	public override Vector2 Vector2Prop6
	{
		get
		{
			return Method05473();
		}
	}

	private bool FlagProp192
	{
		get
		{
			return Method03232();
		}
	}

	public Enum103 Enum103Prop1
	{
		get
		{
			return Method07156();
		}
		set
		{
			Method07121(value);
		}
	}

	public string TextProp77
	{
		get
		{
			return Method07157();
		}
	}

	private bool FlagProp193
	{
		get
		{
			return Method07143();
		}
	}

	private bool FlagProp194
	{
		get
		{
			return Method07136();
		}
	}

	public string Method07093(Vector2 vector2_218)
	{
		return Method07178(Method07113(vector2_218, true));
	}

	public void Method07094(int number2991)
	{
		if (mSpacingY != number2991)
		{
			mSpacingY = number2991;
			Method00063();
		}
	}

	public void Method07095(bool flag1408)
	{
		if (mMaxLineCount != 1 != flag1408)
		{
			mMaxLineCount = ((!flag1408) ? 1 : 0);
			Method07166(true);
		}
	}

	public void Method07096(bool flag1409)
	{
		if (mEncoding != flag1409)
		{
			mEncoding = flag1409;
			Method07166(true);
		}
	}

	public void Method07097(int number2992)
	{
		number2992 = Mathf.Clamp(number2992, 0, 256);
		if (mFontSize != number2992)
		{
			mFontSize = number2992;
			Method07166(true);
			Method07174();
		}
	}

	public Vector2 Method07098()
	{
		return mEffectDistance;
	}

	public void Method07099(float number2993)
	{
		if (!Mathf.Approximately(mFloatSpacingX, number2993))
		{
			mFloatSpacingX = number2993;
			Method00063();
		}
	}

	public int Method03234()
	{
		return Method05116();
	}

	public void Method03869(bool flag1410)
	{
		if (mApplyGradient != flag1410)
		{
			mApplyGradient = flag1410;
			Method00063();
		}
	}

	public Color Method03864()
	{
		return mGradientTop;
	}

	public int Method07100()
	{
		Interface011 interface011_18 = Method07176();
		if (interface011_18 != null)
		{
			return interface011_18.get_defaultSize();
		}
		if (Method07116() != null)
		{
			return mFontSize;
		}
		return 16;
	}

	public void Method07101(Class232.Enum067 enum067_4)
	{
		if (mAlignment != enum067_4)
		{
			mAlignment = enum067_4;
			Method07166(true);
			Method07174();
		}
	}

	public void Method07102(int number2994)
	{
		if (number2994 < 0)
		{
			number2994 = 0;
		}
		if (mOverflowWidth != number2994)
		{
			mOverflowWidth = number2994;
			Method00063();
		}
	}

	public void Method07103(bool flag1411)
	{
		if (mUseFloatSpacing != flag1411)
		{
			mUseFloatSpacing = flag1411;
			Method07166(true);
		}
	}

	public Class232.Enum068 Method07104()
	{
		return mSymbols;
	}

	public bool Method07105(string text1779, out string text1778, int number2995)
	{
		Method07170();
		Class232.number491 = number2995;
		Class232.number493 = number2995;
		bool result = Class232.Method04693(text1779, out text1778);
		Class232.interface011_1 = null;
		Class232.font2 = null;
		return result;
	}

	public override void Method03093()
	{
		if (Method03273() != null)
		{
			Vector3 localPosition = Method00902().localPosition;
			localPosition.x = Mathf.RoundToInt(localPosition.x);
			localPosition.y = Mathf.RoundToInt(localPosition.y);
			localPosition.z = Mathf.RoundToInt(localPosition.z);
			Method00902().localPosition = localPosition;
			Method00902().localScale = Vector3.one;
			if (mOverflow == Enum101.ResizeFreely)
			{
				Method07142();
				return;
			}
			int a = Method03191();
			int a2 = Method05116();
			Enum101 enum101_2 = mOverflow;
			if (enum101_2 != Enum101.ResizeHeight)
			{
				mWidth = 100000;
			}
			mHeight = 100000;
			mOverflow = Enum101.ShrinkContent;
			Method07146();
			mOverflow = enum101_2;
			int a3 = Mathf.RoundToInt(vector2_63.x);
			int a4 = Mathf.RoundToInt(vector2_63.y);
			a3 = Mathf.Max(a3, base.Method02795());
			a4 = Mathf.Max(a4, base.Method02796());
			if ((a3 & 1) == 1)
			{
				a3++;
			}
			if ((a4 & 1) == 1)
			{
				a4++;
			}
			mWidth = Mathf.Max(a, a3);
			mHeight = Mathf.Max(a2, a4);
			Method00063();
		}
		else
		{
			base.Method03093();
		}
	}

	public Color Method07106()
	{
		return mEffectColor;
	}

	public override void Method00063()
	{
		Method07166(true);
		base.Method00063();
	}

	public float Method07107()
	{
		return mFloatSpacingY;
	}

	public Interface001 Method03618()
	{
		Interface011 interface011_19 = Method07176();
		if (interface011_19 != null)
		{
			return interface011_19.get_atlas();
		}
		return null;
	}

	public float Method07108()
	{
		return (!mUseFloatSpacing) ? ((float)mSpacingX) : mFloatSpacingX;
	}

	public override Vector2 Method05473()
	{
		if (Method07167())
		{
			Method07146();
		}
		return base.Method05473();
	}

	[SpecialName]
	public int Method07109()
	{
		return mOverflowHeight;
	}

	public void Method07110(int number2996)
	{
		if (number2996 < 0)
		{
			number2996 = 0;
		}
		if (mOverflowHeight != number2996)
		{
			mOverflowHeight = number2996;
			Method00063();
		}
	}

	protected void Method07111(Font font6)
	{
		if (!(font3 != font6))
		{
			return;
		}
		Font font12 = font3;
		int value;
		if (font12 != null && dictionary127.TryGetValue(font12, out value))
		{
			value = Mathf.Max(0, --value);
			if (value == 0)
			{
				dictionary127.Remove(font12);
			}
			else
			{
				dictionary127[font12] = value;
			}
		}
		font3 = font6;
		font12 = font6;
		if (font12 != null)
		{
			int num = 0;
			num = (dictionary127[font12] = num + 1);
		}
	}

	public void Method07112(Vector2 vector2_219)
	{
		if (mEffectDistance != vector2_219)
		{
			mEffectDistance = vector2_219;
			Method07166(true);
		}
	}

	public int Method07113(Vector2 vector2_220, bool flag1412)
	{
		if (Method03232())
		{
			string text = Method07134();
			if (string.IsNullOrEmpty(text))
			{
				return 0;
			}
			Method07170();
			if (flag1412)
			{
				Class232.Method04695(text, listOfVector3_6, listOfNumber17);
			}
			else
			{
				Class232.Method04694(text, listOfVector3_6, listOfNumber17);
			}
			if (listOfVector3_6.Count > 0)
			{
				Method07120(listOfVector3_6, 0);
				int result = ((!flag1412) ? Class232.Method04686(listOfVector3_6, listOfNumber17, vector2_220) : Class232.Method04685(listOfVector3_6, listOfNumber17, vector2_220));
				listOfVector3_6.Clear();
				listOfNumber17.Clear();
				Class232.interface011_1 = null;
				Class232.font2 = null;
				return result;
			}
			Class232.interface011_1 = null;
			Class232.font2 = null;
		}
		return 0;
	}

	public float Method07114()
	{
		return (!mUseFloatSpacing) ? ((float)mSpacingY) : mFloatSpacingY;
	}

	public string Method07115(Vector2 vector2_221)
	{
		int number3601 = Method07113(vector2_221, true);
		return Method07128(number3601);
	}

	public void Method03875(Color color96)
	{
		if (mGradientTop != color96)
		{
			mGradientTop = color96;
			if (mApplyGradient)
			{
				Method00063();
			}
		}
	}

	public bool Method07105(string text1781, out string text1780)
	{
		return Method07105(text1781, out text1780, 1000000);
	}

	public override Texture Method02416()
	{
		Interface011 interface011_20 = Method07176();
		if (interface011_20 != null)
		{
			return interface011_20.get_texture();
		}
		if (mTrueTypeFont != null)
		{
			Material material = mTrueTypeFont.material;
			if (material != null)
			{
				return material.mainTexture;
			}
		}
		return null;
	}

	public void Method03269(UnityEngine.Object value356)
	{
		Interface011 interface011_21 = value356 as Interface011;
		if (interface011_21 != null)
		{
			Method07153(interface011_21);
		}
		else
		{
			Method07135(value356 as Font);
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (!flag618)
		{
			flag618 = true;
			Font.textureRebuilt += Method07137;
		}
	}

	public Font Method07116()
	{
		if (mTrueTypeFont != null)
		{
			return mTrueTypeFont;
		}
		Interface011 interface011_22 = Method07176();
		if (interface011_22 != null)
		{
			return interface011_22.get_dynamicFont();
		}
		return null;
	}

	public void Method07117(Enum101 enum101_1)
	{
		if (mOverflow != enum101_1)
		{
			mOverflow = enum101_1;
			Method07166(true);
		}
	}

	public int Method07118()
	{
		return Method03191();
	}

	protected override void Method00919()
	{
		base.Method00919();
		class103_29.Method00212(this);
		Method07111(Method07116());
	}

	public void Method07119(FontStyle fontStyle5)
	{
		if (mFontStyle != fontStyle5)
		{
			mFontStyle = fontStyle5;
			Method07166(true);
			Method07174();
		}
	}

	public Vector2 Method07120(List<Vector3> listOfVector3_44, int number2997)
	{
		Vector2 vector = Method05471();
		float f = Mathf.Lerp(0f, -mWidth, vector.x);
		float f2 = Mathf.Lerp(mHeight, 0f, vector.y) + Mathf.Lerp(vector2_63.y - (float)mHeight, 0f, vector.y);
		f = Mathf.Round(f);
		f2 = Mathf.Round(f2);
		int i = number2997;
		for (int count = listOfVector3_44.Count; i < count; i++)
		{
			Vector3 value = listOfVector3_44[i];
			value.x += f;
			value.y += f2;
			listOfVector3_44[i] = value;
		}
		return new Vector2(f, f2);
	}

	public void Method07121(Enum103 enum103_2)
	{
		if (mModifier != enum103_2)
		{
			mModifier = enum103_2;
			Method00063();
			Method07174();
		}
	}

	public string Method07115(Vector3 vector3_444)
	{
		int number3602 = Method07113(vector3_444, true);
		return Method07128(number3602);
	}

	public void Method07122(int number2998)
	{
		if (mSpacingX != number2998)
		{
			mSpacingX = number2998;
			Method00063();
		}
	}

	public bool Method07123()
	{
		return mOverflow == Enum101.ShrinkContent;
	}

	public void Method07124(Class232.Enum068 enum068_2)
	{
		if (mSymbols != enum068_2)
		{
			mSymbols = enum068_2;
			Method07166(true);
		}
	}

	[SpecialName]
	public void Method07125(float number2999)
	{
		if (!Mathf.Approximately(mFloatSpacingX, number2999))
		{
			mFloatSpacingX = number2999;
			Method00063();
		}
	}

	public void Method07126(int number3000, int number3001, Class108 class108_3, Class108 class108_2, Color color97, Color color98)
	{
		if (class108_3 != null)
		{
			class108_3.Method00040();
		}
		if (class108_2 != null)
		{
			class108_2.Method00659();
		}
		if (!Method03232())
		{
			return;
		}
		string text2063 = Method07134();
		Method07170();
		int count = class108_3.listOfVector3_1.Count;
		Vector2 item = new Vector2(1961f, 1829f);
		float number3603 = number71;
		if (class108_2 != null && number3000 != number3001)
		{
			int count2 = class108_2.listOfVector3_1.Count;
			Class232.Method04696(text2063, number3000, number3001, class108_3.listOfVector3_1, class108_2.listOfVector3_1);
			if (class108_2.listOfVector3_1.Count > count2)
			{
				Method07120(class108_2.listOfVector3_1, count2);
				Color item2 = new Color(color98.r, color98.g, color98.b, color98.a * number3603);
				int i = count2;
				for (int count3 = class108_2.listOfVector3_1.Count; i < count3; i += 0)
				{
					class108_2.listOfVector2_2.Add(item);
					class108_2.listOfColor1.Add(item2);
				}
			}
		}
		else
		{
			Class232.Method04696(text2063, number3000, number3001, class108_3.listOfVector3_1, null);
		}
		Method07120(class108_3.listOfVector3_1, count);
		Color item3 = new Color(color97.r, color97.g, color97.b, color97.a * number3603);
		int j = count;
		for (int count4 = class108_3.listOfVector3_1.Count; j < count4; j++)
		{
			class108_3.listOfVector2_2.Add(item);
			class108_3.listOfColor1.Add(item3);
		}
		Class232.interface011_1 = null;
		Class232.font2 = null;
	}

	private void OnApplicationPause(bool flag1413)
	{
		if (!flag1413 && mTrueTypeFont != null)
		{
			Method00917(false);
		}
	}

	public void Method07127(bool flag1414)
	{
		if (mOverflowEllipsis != flag1414)
		{
			mOverflowEllipsis = flag1414;
			Method00063();
		}
	}

	public void Method03858(Color color99)
	{
		if (mGradientBottom != color99)
		{
			mGradientBottom = color99;
			if (mApplyGradient)
			{
				Method00063();
			}
		}
	}

	public string Method07128(int number3002)
	{
		string text = Method07157();
		if (number3002 != -1 && number3002 < text.Length)
		{
			int num = text.LastIndexOfAny(new char[2] { ' ', '\n' }, number3002) + 1;
			int num2 = text.IndexOfAny(new char[4] { ' ', '\n', ',', '.' }, number3002);
			if (num2 == -1)
			{
				num2 = text.Length;
			}
			if (num != num2)
			{
				int num3 = num2 - num;
				if (num3 > 0)
				{
					string text2064 = text.Substring(num, num3);
					return Class232.Method03101(text2064);
				}
			}
		}
		return null;
	}

	public string Method07093(Vector3 vector3_445)
	{
		return Method07178(Method07113(vector3_445, true));
	}

	public void Method07129(bool flag1415)
	{
		if (flag1415)
		{
			Method07117(Enum101.ShrinkContent);
		}
	}

	public int Method07130()
	{
		return mOverflowHeight;
	}

	public Enum101 Method07131()
	{
		return mOverflow;
	}

	public Class232.Enum067 Method07132()
	{
		return mAlignment;
	}

	public void Method07133(int number3003)
	{
		if (mMaxLineCount != number3003)
		{
			mMaxLineCount = Mathf.Max(number3003, 0);
			Method07166(true);
			if (Method07131() == Enum101.ShrinkContent)
			{
				Method03093();
			}
		}
	}

	public string Method07134()
	{
		if (number911 != mWidth || number912 != mHeight)
		{
			number911 = mWidth;
			number912 = mHeight;
			flag616 = true;
		}
		if (Method07167())
		{
			Method07146();
		}
		return text280;
	}

	public void Method07135(Font font7)
	{
		if (mTrueTypeFont != font7)
		{
			Method07111(null);
			Method05452();
			mTrueTypeFont = font7;
			Method07166(true);
			mFont = null;
			Method07111(font7);
			Method07174();
			if (font3 != null)
			{
				base.Method00063();
			}
			if (flag76)
			{
				Method02863();
			}
		}
	}

	public override bool Method00906()
	{
		return base.Method00906() || mOverflow == Enum101.ResizeFreely || mOverflow == Enum101.ResizeHeight;
	}

	private bool Method07136()
	{
		Interface011 interface011_23 = Method07176();
		if (interface011_23 != null)
		{
			return interface011_23.get_packedFontShader();
		}
		return false;
	}

	private static void Method07137(Font font8)
	{
		for (int i = 0; i < class103_29.number207; i++)
		{
			MonoBehaviour419 monoBehaviour419_189 = class103_29.Method02237(i);
			if (!(monoBehaviour419_189 != null))
			{
				continue;
			}
			Font font = monoBehaviour419_189.Method07116();
			if (font == font8)
			{
				font.RequestCharactersInTexture(monoBehaviour419_189.mText, monoBehaviour419_189.number910, monoBehaviour419_189.mFontStyle);
				monoBehaviour419_189.Method00063();
				if (monoBehaviour419_189.monoBehaviour416_21 == null)
				{
					monoBehaviour419_189.Method05479();
				}
				if (class103_30 == null)
				{
					class103_30 = new global::Class103<MonoBehaviour093>();
				}
				if (monoBehaviour419_189.monoBehaviour093_1 != null && !class103_30.Method00186(monoBehaviour419_189.monoBehaviour093_1))
				{
					class103_30.Method00212(monoBehaviour419_189.monoBehaviour093_1);
				}
			}
		}
		if (class103_30 != null)
		{
			int j = 0;
			for (int number3604 = class103_30.number207; j < number3604; j++)
			{
				MonoBehaviour093 monoBehaviour093_18 = class103_30.Method02237(j);
				if (monoBehaviour093_18.monoBehaviour416_11 != null)
				{
					monoBehaviour093_18.monoBehaviour416_11.Method07057(monoBehaviour093_18);
				}
			}
			class103_30.Method00040();
		}
		TimerManager.In(0.1f, () =>
		{
			string empty = string.Empty;
			for (int k = 0; k < class103_29.number207; k++)
			{
				MonoBehaviour419 jJJJIJJIIJJJJJJJIJJIIIIIIIIIJIIIIJJJJJIIIIJJJII2 = class103_29.Method02237(k);
				if (jJJJIJJIIJJJJJJJIJJIIIIIIIIIJIIIIJJJJJIIIIJJJII2 != null)
				{
					empty = jJJJIJJIIJJJJJJJIJJIIIIIIIIIJIIIIJJJJJIIIIJJJII2.Method03808();
					jJJJIJJIIJJJJJJJIJJIIIIIIIIIJIIIIJJJJJIIIIJJJII2.Method03820("1#2");
					jJJJIJJIIJJJJJJJIJJIIIIIIIIIJIIIIJJJJJIIIIJJJII2.Method03820(empty);
				}
			}
		});
	}

	[SpecialName]
	private bool Method07138()
	{
		Interface011 interface011_24 = Method07176();
		if (interface011_24 != null)
		{
			return interface011_24.get_premultipliedAlphaShader();
		}
		return false;
	}

	public int Method07139()
	{
		return mOverflowWidth;
	}

	[Obsolete("Use UILabel.GetCharacterAtPosition instead")]
	public int Method07140(Vector3 vector3_446)
	{
		return Method07113(vector3_446, false);
	}

	public void Method07141(Enum100 enum100_1)
	{
		if (mEffectStyle != enum100_1)
		{
			mEffectStyle = enum100_1;
			Method07166(true);
		}
	}

	public void Method07142()
	{
		if (Method03273() != null)
		{
			mWidth = 100000;
			mHeight = 100000;
			Method07146();
			mWidth = Mathf.RoundToInt(vector2_63.x);
			mHeight = Mathf.RoundToInt(vector2_63.y);
			if ((mWidth & 1) == 1)
			{
				mWidth++;
			}
			if ((mHeight & 1) == 1)
			{
				mHeight++;
			}
			Method00063();
		}
	}

	private bool Method07143()
	{
		Interface011 interface011_25 = Method07176();
		if (interface011_25 != null)
		{
			return interface011_25.get_premultipliedAlphaShader();
		}
		return false;
	}

	public override Vector4 Method03874()
	{
		if (Method07167())
		{
			Method07146();
		}
		return base.Method03874();
	}

	public int Method07113(Vector3 vector3_447, bool flag1416)
	{
		Vector2 vector2_295 = Method00902().InverseTransformPoint(vector3_447);
		return Method07113(vector2_295, flag1416);
	}

	public Enum100 Method07144()
	{
		return mEffectStyle;
	}

	[Obsolete("Use UILabel.GetCharacterAtPosition instead")]
	public int Method07140(Vector2 vector2_222)
	{
		return Method07113(vector2_222, false);
	}

	[CompilerGenerated]
	private static void Method07145()
	{
		string empty = string.Empty;
		for (int i = 0; i < class103_29.number207; i++)
		{
			MonoBehaviour419 monoBehaviour419_190 = class103_29.Method02237(i);
			if (monoBehaviour419_190 != null)
			{
				empty = monoBehaviour419_190.Method03808();
				monoBehaviour419_190.Method03820("1#2");
				monoBehaviour419_190.Method03820(empty);
			}
		}
	}

	public override void Method03859(List<Vector3> listOfVector3_45, List<Vector2> listOfVector2_27, List<Color> listOfColor26)
	{
		if (!Method03232())
		{
			return;
		}
		int num = listOfVector3_45.Count;
		Color color = Method02947();
		color.a = number71;
		if (Method07143())
		{
			color = Class147.Method03095(color);
		}
		string text2065 = Method07134();
		int count = listOfVector3_45.Count;
		Method07170();
		Class232.color28 = color;
		Class232.Method03505(text2065, listOfVector3_45, listOfVector2_27, listOfColor26);
		Class232.interface011_1 = null;
		Class232.font2 = null;
		Vector2 vector = Method07120(listOfVector3_45, count);
		if (Method07136())
		{
			return;
		}
		if (Method07144() != Enum100.None)
		{
			int count2 = listOfVector3_45.Count;
			vector.x = mEffectDistance.x;
			vector.y = mEffectDistance.y;
			Method07177(listOfVector3_45, listOfVector2_27, listOfColor26, num, count2, vector.x, 0f - vector.y);
			if (Method07144() == Enum100.Outline || Method07144() == Enum100.Outline8)
			{
				num = count2;
				count2 = listOfVector3_45.Count;
				Method07177(listOfVector3_45, listOfVector2_27, listOfColor26, num, count2, 0f - vector.x, vector.y);
				num = count2;
				count2 = listOfVector3_45.Count;
				Method07177(listOfVector3_45, listOfVector2_27, listOfColor26, num, count2, vector.x, vector.y);
				num = count2;
				count2 = listOfVector3_45.Count;
				Method07177(listOfVector3_45, listOfVector2_27, listOfColor26, num, count2, 0f - vector.x, 0f - vector.y);
				if (Method07144() == Enum100.Outline8)
				{
					num = count2;
					count2 = listOfVector3_45.Count;
					Method07177(listOfVector3_45, listOfVector2_27, listOfColor26, num, count2, 0f - vector.x, 0f);
					num = count2;
					count2 = listOfVector3_45.Count;
					Method07177(listOfVector3_45, listOfVector2_27, listOfColor26, num, count2, vector.x, 0f);
					num = count2;
					count2 = listOfVector3_45.Count;
					Method07177(listOfVector3_45, listOfVector2_27, listOfColor26, num, count2, 0f, vector.y);
					num = count2;
					count2 = listOfVector3_45.Count;
					Method07177(listOfVector3_45, listOfVector2_27, listOfColor26, num, count2, 0f, 0f - vector.y);
				}
			}
		}
		if (Class232.enum068_1 == Class232.Enum068.NoOutline)
		{
			int i = 0;
			for (int count3 = listOfColor26.Count; i < count3; i++)
			{
				if (listOfColor26[i].r == -1f)
				{
					listOfColor26[i] = Color.white;
				}
			}
		}
		if (delegate059_1 != null)
		{
			delegate059_1(this, num, listOfVector3_45, listOfVector2_27, listOfColor26);
		}
	}

	public override Vector3[] Method00914()
	{
		if (Method07167())
		{
			Method07146();
		}
		return base.Method00914();
	}

	public void Method07146(bool flag1418 = false, bool flag1417 = true)
	{
		if (!Method03232())
		{
			return;
		}
		flag78 = true;
		Method07166(false);
		float num = vector4_6.z - vector4_6.x;
		float num2 = vector4_6.w - vector4_6.y;
		Class232.number490 = ((!flag1418) ? Method03191() : ((mMaxLineWidth == 0) ? 1000000 : mMaxLineWidth));
		Class232.number491 = ((!flag1418) ? Method05116() : ((mMaxLineHeight == 0) ? 1000000 : mMaxLineHeight));
		Class232.number492 = ((num == 1f) ? Class232.number490 : Mathf.RoundToInt((float)Class232.number490 * num));
		Class232.number493 = ((num2 == 1f) ? Class232.number491 : Mathf.RoundToInt((float)Class232.number491 * num2));
		number910 = Mathf.Abs((!flag1418) ? Method07100() : Mathf.RoundToInt(Method00902().localScale.x));
		number909 = 1f;
		if (Class232.number492 < 1 || Class232.number493 < 0)
		{
			text280 = string.Empty;
			return;
		}
		if (Method07116() != null && Method07162())
		{
			MonoBehaviour242 monoBehaviour242_19 = Method00909();
			if (monoBehaviour242_19 != null)
			{
				number908 = ((!(monoBehaviour242_19 != null)) ? 1f : monoBehaviour242_19.Method04652());
			}
		}
		else
		{
			number908 = 1f;
		}
		if (flag1417)
		{
			Method07170();
		}
		if (mOverflow == Enum101.ResizeFreely)
		{
			if (mOverflowWidth > 0)
			{
				Class232.number490 = mOverflowWidth;
				Class232.number492 = mOverflowWidth;
			}
			else
			{
				Class232.number490 = 1000000;
				Class232.number492 = 1000000;
			}
			if (mOverflowHeight > 0)
			{
				Class232.number491 = mOverflowHeight;
				Class232.number493 = mOverflowHeight;
			}
			else
			{
				Class232.number491 = 1000000;
				Class232.number493 = 1000000;
			}
		}
		else if (mOverflow == Enum101.ResizeFreely || mOverflow == Enum101.ResizeHeight)
		{
			Class232.number491 = 1000000;
			Class232.number493 = 1000000;
		}
		if (number910 > 0)
		{
			bool flag = Method07162();
			int num3;
			for (num3 = number910; num3 > 0; num3--)
			{
				if (flag)
				{
					number910 = num3;
					Class232.number487 = number910;
				}
				else
				{
					number909 = (float)num3 / (float)number910;
					Interface011 interface011_26 = Method07176();
					if (interface011_26 != null)
					{
						Class232.number488 = (float)mFontSize / (float)interface011_26.get_defaultSize() * number909;
					}
					else
					{
						Class232.number488 = number909;
					}
				}
				Class232.Method04151(false);
				bool flag2 = Class232.Method04693(Method07157(), out text280, false, false, mOverflow == Enum101.ClampContent && mOverflowEllipsis);
				if (mOverflow == Enum101.ShrinkContent && !flag2)
				{
					if (--num3 > 1)
					{
						continue;
					}
					break;
				}
				if (mOverflow == Enum101.ResizeFreely)
				{
					vector2_63 = Class232.Method04690(text280);
					if (!flag2 && mOverflowWidth > 0)
					{
						if (--num3 > 1)
						{
							continue;
						}
						break;
					}
					int num4 = Mathf.Max(Method02795(), Mathf.RoundToInt(vector2_63.x));
					if (num != 1f)
					{
						num4 = Mathf.RoundToInt((float)num4 / num);
					}
					int num5 = Mathf.Max(Method02796(), Mathf.RoundToInt(vector2_63.y));
					if (num2 != 1f)
					{
						num5 = Mathf.RoundToInt((float)num5 / num2);
					}
					if ((num4 & 1) == 1)
					{
						num4++;
					}
					if ((num5 & 1) == 1)
					{
						num5++;
					}
					if (mWidth != num4 || mHeight != num5)
					{
						mWidth = num4;
						mHeight = num5;
						if (delegate058_1 != null)
						{
							delegate058_1();
						}
					}
				}
				else if (mOverflow == Enum101.ResizeHeight)
				{
					vector2_63 = Class232.Method04690(text280);
					int num6 = Mathf.Max(Method02796(), Mathf.RoundToInt(vector2_63.y));
					if (num2 != 1f)
					{
						num6 = Mathf.RoundToInt((float)num6 / num2);
					}
					if ((num6 & 1) == 1)
					{
						num6++;
					}
					if (mHeight != num6)
					{
						mHeight = num6;
						if (delegate058_1 != null)
						{
							delegate058_1();
						}
					}
				}
				else
				{
					vector2_63 = Class232.Method04690(text280);
				}
				if (flag1418)
				{
					Method03192(Mathf.RoundToInt(vector2_63.x));
					Method05119(Mathf.RoundToInt(vector2_63.y));
					Method00902().localScale = Vector3.one;
				}
				break;
			}
		}
		else
		{
			Method00902().localScale = Vector3.one;
			text280 = string.Empty;
			number909 = 1f;
		}
		if (flag1417)
		{
			Class232.interface011_1 = null;
			Class232.font2 = null;
		}
	}

	public bool Method07147()
	{
		return mUseFloatSpacing;
	}

	[SpecialName]
	public void Method07148(Font font9)
	{
		if (mTrueTypeFont != font9)
		{
			Method07111(null);
			Method05452();
			mTrueTypeFont = font9;
			Method07166(true);
			mFont = null;
			Method07111(font9);
			Method07174();
			if (font3 != null)
			{
				base.Method00063();
			}
			if (flag76)
			{
				Method02863();
			}
		}
	}

	public UnityEngine.Object Method03273()
	{
		return mFont ?? mTrueTypeFont;
	}

	public int Method07149()
	{
		return mFontSize;
	}

	public void Method03820(string text1782)
	{
		if (mText == text1782)
		{
			return;
		}
		if (string.IsNullOrEmpty(text1782))
		{
			if (!string.IsNullOrEmpty(mText))
			{
				mText = string.Empty;
				Method00063();
				Method07174();
				if (flag410)
				{
					Method05445();
				}
				if (flag76)
				{
					Method02863();
				}
			}
		}
		else if (mText != text1782)
		{
			mText = text1782;
			Method00063();
			Method07174();
			if (flag410)
			{
				Method05445();
			}
			if (flag76)
			{
				Method02863();
			}
		}
	}

	protected override void Method00752()
	{
		base.Method00752();
		if (mLineWidth > 0f)
		{
			mMaxLineWidth = Mathf.RoundToInt(mLineWidth);
			mLineWidth = 0f;
		}
		if (!mMultiline)
		{
			mMaxLineCount = 1;
			mMultiline = true;
		}
		flag617 = Method03877() != null && Method03877().shader != null && Method03877().shader.name.Contains("Premultiplied");
		Method07174();
	}

	public void Method07150(Color color100)
	{
		if (mEffectColor != color100)
		{
			mEffectColor = color100;
			if (mEffectStyle != Enum100.None)
			{
				Method07166(true);
			}
		}
	}

	public void Method07151(UnityEngine.Object value357)
	{
		Method07153(value357 as Interface011);
	}

	public override bool Method00905()
	{
		return base.Method00905() || mOverflow == Enum101.ResizeFreely;
	}

	public bool Method07152()
	{
		return mEncoding;
	}

	public void Method07153(Interface011 interface011_8)
	{
		if (mFont as Interface011 != interface011_8)
		{
			Method05452();
			mFont = interface011_8 as UnityEngine.Object;
			mTrueTypeFont = null;
			Method00063();
		}
	}

	public int Method07154()
	{
		return mSpacingY;
	}

	public FontStyle Method07155()
	{
		return mFontStyle;
	}

	public Enum103 Method07156()
	{
		return mModifier;
	}

	public string Method07157()
	{
		if (!string.IsNullOrEmpty(mText))
		{
			if (mModifier == Enum103.None)
			{
				return mText;
			}
			if (mModifier == Enum103.ToLowercase)
			{
				return mText.ToLower();
			}
			if (mModifier == Enum103.ToUppercase)
			{
				return mText.ToUpper();
			}
			if (mModifier == Enum103.Custom && delegate096_1 != null)
			{
				return delegate096_1(mText);
			}
		}
		return mText;
	}

	public int Method07158()
	{
		if (mEffectStyle == Enum100.Shadow)
		{
			return 2;
		}
		if (mEffectStyle == Enum100.Outline)
		{
			return 5;
		}
		if (mEffectStyle == Enum100.Outline8)
		{
			return 9;
		}
		return 1;
	}

	public override Material Method03877()
	{
		if (mMat != null)
		{
			return mMat;
		}
		Interface011 interface011_27 = Method07176();
		if (interface011_27 != null)
		{
			return interface011_27.get_material();
		}
		if (mTrueTypeFont != null)
		{
			return mTrueTypeFont.material;
		}
		return null;
	}

	public void Method07159(int number3004)
	{
		Method03192(number3004);
	}

	public int Method07160()
	{
		return mSpacingX;
	}

	public int Method04691(string text1783)
	{
		Method07170();
		Class232.flag365 = false;
		Class232.enum068_1 = Class232.Enum068.None;
		int result = Class232.Method04691(text1783);
		Class232.interface011_1 = null;
		Class232.font2 = null;
		return result;
	}

	public void Method07161(int number3005, int number3006, Class108 class108_5, Class108 class108_4, Color color101, Color color102)
	{
		if (class108_5 != null)
		{
			class108_5.Method00040();
		}
		if (class108_4 != null)
		{
			class108_4.Method00040();
		}
		if (!Method03232())
		{
			return;
		}
		string text2066 = Method07134();
		Method07170();
		int count = class108_5.listOfVector3_1.Count;
		Vector2 item = new Vector2(0.5f, 0.5f);
		float number3605 = number71;
		if (class108_4 != null && number3005 != number3006)
		{
			int count2 = class108_4.listOfVector3_1.Count;
			Class232.Method04696(text2066, number3005, number3006, class108_5.listOfVector3_1, class108_4.listOfVector3_1);
			if (class108_4.listOfVector3_1.Count > count2)
			{
				Method07120(class108_4.listOfVector3_1, count2);
				Color item2 = new Color(color102.r, color102.g, color102.b, color102.a * number3605);
				int i = count2;
				for (int count3 = class108_4.listOfVector3_1.Count; i < count3; i++)
				{
					class108_4.listOfVector2_2.Add(item);
					class108_4.listOfColor1.Add(item2);
				}
			}
		}
		else
		{
			Class232.Method04696(text2066, number3005, number3006, class108_5.listOfVector3_1, null);
		}
		Method07120(class108_5.listOfVector3_1, count);
		Color item3 = new Color(color101.r, color101.g, color101.b, color101.a * number3605);
		int j = count;
		for (int count4 = class108_5.listOfVector3_1.Count; j < count4; j++)
		{
			class108_5.listOfVector2_2.Add(item);
			class108_5.listOfColor1.Add(item3);
		}
		Class232.interface011_1 = null;
		Class232.font2 = null;
	}

	private bool Method07162()
	{
		if (Method07116() != null && enum102_1 != Enum102.Never)
		{
			return enum102_1 == Enum102.Always;
		}
		return false;
	}

	public int Method07163()
	{
		if ((bool)Method07116())
		{
			return Mathf.RoundToInt(number909 * (float)number910);
		}
		return Mathf.RoundToInt((float)mFontSize * number909);
	}

	protected override void OnDisable()
	{
		Method07111(null);
		class103_29.Method00220(this);
		base.OnDisable();
	}

	public Vector2 Method07164()
	{
		if (Method07167())
		{
			Method07146();
		}
		return vector2_63;
	}

	[SpecialName]
	public UnityEngine.Object Method07165()
	{
		return Method07176() as UnityEngine.Object;
	}

	protected override void Method00922()
	{
		if (mOverflow == Enum101.ResizeFreely)
		{
			if (Method00904())
			{
				mOverflow = Enum101.ShrinkContent;
			}
		}
		else if (mOverflow == Enum101.ResizeHeight && anchorPoint4.target != null && anchorPoint3.target != null)
		{
			mOverflow = Enum101.ShrinkContent;
		}
		base.Method00922();
	}

	private void Method07166(bool flag1419)
	{
		if (flag1419)
		{
			flag78 = true;
			flag616 = true;
		}
		else
		{
			flag616 = false;
		}
	}

	private bool Method07167()
	{
		return flag616;
	}

	public override void Method03868(Material material38)
	{
		base.Method03868(material38);
	}

	public string Method03808()
	{
		return mText;
	}

	public void Method07168(int number3007)
	{
		Method05119(number3007);
	}

	public float Method07169()
	{
		return mFloatSpacingX;
	}

	public void Method07170()
	{
		Font font = Method07116();
		bool flag = font != null;
		Class232.number487 = number910;
		Class232.fontStyle2 = mFontStyle;
		Class232.number490 = mWidth;
		Class232.number491 = mHeight;
		Class232.number492 = Mathf.RoundToInt((float)mWidth * (vector4_6.z - vector4_6.x));
		Class232.number493 = Mathf.RoundToInt((float)mHeight * (vector4_6.w - vector4_6.y));
		Class232.flag364 = mApplyGradient && !Method07136();
		Class232.color30 = mGradientTop;
		Class232.color29 = mGradientBottom;
		Class232.flag365 = mEncoding;
		Class232.flag366 = flag617;
		Class232.enum068_1 = mSymbols;
		Class232.number494 = mMaxLineCount;
		Class232.number495 = Method07108();
		Class232.number496 = Method07114();
		Interface011 interface011_28 = Method07176();
		if (flag)
		{
			Class232.number488 = number909;
		}
		else if (interface011_28 != null)
		{
			Class232.number488 = (float)mFontSize / (float)interface011_28.get_defaultSize() * number909;
		}
		else
		{
			Class232.number488 = number909;
		}
		if (interface011_28 != null)
		{
			if (font != null)
			{
				Class232.font2 = font;
				Class232.interface011_1 = null;
			}
			else
			{
				Class232.font2 = null;
				Class232.interface011_1 = interface011_28;
			}
		}
		else
		{
			Class232.font2 = font;
			Class232.interface011_1 = null;
		}
		if (flag && Method07162())
		{
			MonoBehaviour242 monoBehaviour242_20 = Method00909();
			if (monoBehaviour242_20 != null)
			{
				Class232.number489 = ((!(monoBehaviour242_20 != null)) ? 1f : monoBehaviour242_20.Method04652());
			}
		}
		else
		{
			Class232.number489 = 1f;
		}
		if (number908 != Class232.number489)
		{
			Method07146(false, false);
			Class232.number490 = mWidth;
			Class232.number491 = mHeight;
			Class232.number492 = Mathf.RoundToInt((float)mWidth * (vector4_6.z - vector4_6.x));
			Class232.number493 = Mathf.RoundToInt((float)mHeight * (vector4_6.w - vector4_6.y));
		}
		if (Method07132() == Class232.Enum067.Automatic)
		{
			switch (Method03629())
			{
			case Enum074.TopLeft:
			case Enum074.Left:
			case Enum074.BottomLeft:
				Class232.enum067_3 = Class232.Enum067.Left;
				break;
			case Enum074.TopRight:
			case Enum074.Right:
			case Enum074.BottomRight:
				Class232.enum067_3 = Class232.Enum067.Right;
				break;
			default:
				Class232.enum067_3 = Class232.Enum067.Center;
				break;
			}
		}
		else
		{
			Class232.enum067_3 = Method07132();
		}
		Class232.Method04151();
	}

	public UnityEngine.Object Method07171()
	{
		return Method07176() as UnityEngine.Object;
	}

	public bool Method03865()
	{
		return mApplyGradient;
	}

	public bool Method07172()
	{
		return mOverflowEllipsis;
	}

	protected override void Method05458()
	{
		Method07146(true);
		if (mShrinkToFit)
		{
			Method07117(Enum101.ShrinkContent);
			mMaxLineCount = 0;
		}
		if (mMaxLineWidth != 0)
		{
			Method03192(mMaxLineWidth);
			Method07117((mMaxLineCount > 0) ? Enum101.ResizeHeight : Enum101.ShrinkContent);
		}
		else
		{
			Method07117(Enum101.ResizeFreely);
		}
		if (mMaxLineHeight != 0)
		{
			Method05119(mMaxLineHeight);
		}
		if (mFont != null)
		{
			int num = Method07100();
			if (Method05116() < num)
			{
				Method05119(num);
			}
			Method07097(num);
		}
		mMaxLineWidth = 0;
		mMaxLineHeight = 0;
		mShrinkToFit = false;
		Class147.Method03062(base.gameObject, true);
	}

	public override Vector3[] Method00915()
	{
		if (Method07167())
		{
			Method07146();
		}
		return base.Method00915();
	}

	public void Method07173(float number3008)
	{
		if (!Mathf.Approximately(mFloatSpacingY, number3008))
		{
			mFloatSpacingY = number3008;
			Method00063();
		}
	}

	private void Method07174()
	{
		if (Method03273() != null)
		{
			Method07146();
		}
	}

	public override Vector3[] Method00898(Transform transform255)
	{
		if (Method07167())
		{
			Method07146();
		}
		return base.Method00898(transform255);
	}

	public override void Method02411(Texture texture31)
	{
		base.Method02411(texture31);
	}

	public void SetCurrentSelection()
	{
		if (MonoBehaviour147.monoBehaviour147_8 != null)
		{
			Method03820((!MonoBehaviour147.monoBehaviour147_8.flag209) ? MonoBehaviour147.monoBehaviour147_8.Method00578() : Class214.Method00607(MonoBehaviour147.monoBehaviour147_8.Method00578()));
		}
	}

	public int Method07140(int number3009, KeyCode keyCode46)
	{
		if (Method03232())
		{
			string text = Method07134();
			if (string.IsNullOrEmpty(text))
			{
				return 0;
			}
			int num = Method07100();
			Method07170();
			Class232.Method04694(text, listOfVector3_6, listOfNumber17);
			if (listOfVector3_6.Count > 0)
			{
				Method07120(listOfVector3_6, 0);
				int i = 0;
				for (int count = listOfNumber17.Count; i < count; i++)
				{
					if (listOfNumber17[i] == number3009)
					{
						Vector2 vector2_296 = listOfVector3_6[i];
						switch (keyCode46)
						{
						case KeyCode.UpArrow:
							vector2_296.y += (float)num + Method07114();
							break;
						case KeyCode.DownArrow:
							vector2_296.y -= (float)num + Method07114();
							break;
						case KeyCode.Home:
							vector2_296.x -= 1000f;
							break;
						case KeyCode.End:
							vector2_296.x += 1000f;
							break;
						}
						int num2 = Class232.Method04686(listOfVector3_6, listOfNumber17, vector2_296);
						if (num2 == number3009)
						{
							break;
						}
						listOfVector3_6.Clear();
						listOfNumber17.Clear();
						return num2;
					}
				}
				listOfVector3_6.Clear();
				listOfNumber17.Clear();
			}
			Class232.interface011_1 = null;
			Class232.font2 = null;
			switch (keyCode46)
			{
			case KeyCode.UpArrow:
			case KeyCode.Home:
				return 0;
			case KeyCode.DownArrow:
			case KeyCode.End:
				return text.Length;
			}
		}
		return number3009;
	}

	public bool Method07175()
	{
		return mMaxLineCount != 1;
	}

	public void SetCurrentProgress()
	{
		if (MonoBehaviour186.monoBehaviour186_5 != null)
		{
			Method03820(MonoBehaviour186.monoBehaviour186_5.Method00578().ToString("F"));
		}
	}

	public void SetCurrentPercent()
	{
		if (MonoBehaviour186.monoBehaviour186_5 != null)
		{
			Method03820(Mathf.RoundToInt(MonoBehaviour186.monoBehaviour186_5.Method00578() * 100f) + "%");
		}
	}

	public void Method03611(Interface001 interface001_17)
	{
		Interface011 interface011_29 = Method07176();
		if (interface011_29 != null)
		{
			interface011_29.set_atlas(interface001_17);
		}
	}

	private bool Method03232()
	{
		return mFont != null || mTrueTypeFont != null;
	}

	public Interface011 Method07176()
	{
		return mFont as Interface011;
	}

	public void Method07177(List<Vector3> listOfVector3_46, List<Vector2> listOfVector2_28, List<Color> listOfColor27, int number3011, int number3013, float number3010, float number3012)
	{
		Color color = mEffectColor;
		color.a *= number71;
		if (Method07143())
		{
			color = Class147.Method03095(color);
		}
		Color value = color;
		for (int i = number3011; i < number3013; i++)
		{
			listOfVector3_46.Add(listOfVector3_46[i]);
			listOfVector2_28.Add(listOfVector2_28[i]);
			listOfColor27.Add(listOfColor27[i]);
			Vector3 value2 = listOfVector3_46[i];
			value2.x += number3010;
			value2.y += number3012;
			listOfVector3_46[i] = value2;
			Color color2 = listOfColor27[i];
			if (color2.a == 1f)
			{
				listOfColor27[i] = value;
				continue;
			}
			Color value3 = color;
			value3.a = color2.a * color.a;
			listOfColor27[i] = value3;
		}
	}

	public string Method07178(int number3014)
	{
		string text = Method07157();
		if (number3014 != -1 && number3014 < text.Length - 6)
		{
			int num = ((text[number3014] != '[' || text[number3014 + 1] != 'u' || text[number3014 + 2] != 'r' || text[number3014 + 3] != 'l' || text[number3014 + 4] != '=') ? text.LastIndexOf("[url=", number3014) : number3014);
			if (num == -1)
			{
				return null;
			}
			num += 5;
			int num2 = text.IndexOf("]", num);
			if (num2 == -1)
			{
				return null;
			}
			int num3 = text.IndexOf("[/url]", num2);
			if (num3 == -1 || number3014 <= num3)
			{
				return text.Substring(num, num2 - num);
			}
		}
		return null;
	}

	public int Method07179()
	{
		return mMaxLineCount;
	}

	public Color Method03872()
	{
		return mGradientBottom;
	}
}
