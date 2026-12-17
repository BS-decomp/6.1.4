using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteInEditMode]
public class MonoBehaviour321 : MonoBehaviour, Interface011
{
	[HideInInspector]
	[SerializeField]
	private Material mMat;

	[HideInInspector]
	[SerializeField]
	private Rect mUVRect = new Rect(0f, 0f, 1f, 1f);

	[SerializeField]
	[HideInInspector]
	private BMFont mFont = new BMFont();

	[HideInInspector]
	[SerializeField]
	private UnityEngine.Object mAtlas;

	[HideInInspector]
	[SerializeField]
	private UnityEngine.Object mReplacement;

	[SerializeField]
	[HideInInspector]
	private List<BMSymbol> mSymbols = new List<BMSymbol>();

	[SerializeField]
	[HideInInspector]
	private Font mDynamicFont;

	[SerializeField]
	[HideInInspector]
	private int mDynamicFontSize = 16;

	[HideInInspector]
	[SerializeField]
	private FontStyle mDynamicFontStyle;

	[NonSerialized]
	private UISpriteData uISpriteData6;

	[NonSerialized]
	private int number693 = -1;

	[NonSerialized]
	private int number694 = -1;

	public BMFont BMFontProp1
	{
		get
		{
			return get_bmFont();
		}
		set
		{
			set_bmFont(value);
		}
	}

	public int NumberProp93
	{
		get
		{
			return get_texWidth();
		}
		set
		{
			set_texWidth(value);
		}
	}

	public int NumberProp94
	{
		get
		{
			return get_texHeight();
		}
		set
		{
			set_texHeight(value);
		}
	}

	public bool FlagProp125
	{
		get
		{
			return get_hasSymbols();
		}
	}

	public List<BMSymbol> ListOfBMSymbolProp1
	{
		get
		{
			return get_symbols();
		}
		set
		{
			set_symbols(value);
		}
	}

	public Interface001 Interface001Prop4
	{
		get
		{
			return get_atlas();
		}
		set
		{
			set_atlas(value);
		}
	}

	public Material MaterialProp5
	{
		get
		{
			return get_material();
		}
		set
		{
			set_material(value);
		}
	}

	[Obsolete("Use premultipliedAlphaShader instead")]
	public bool FlagProp126
	{
		get
		{
			return Method02800();
		}
	}

	public bool FlagProp127
	{
		get
		{
			return get_premultipliedAlphaShader();
		}
	}

	public bool FlagProp128
	{
		get
		{
			return get_packedFontShader();
		}
	}

	public Texture2D TextureProp4
	{
		get
		{
			return get_texture();
		}
	}

	public Rect RectProp4
	{
		get
		{
			return get_uvRect();
		}
		set
		{
			set_uvRect(value);
		}
	}

	public string TextProp52
	{
		get
		{
			return get_spriteName();
		}
		set
		{
			set_spriteName(value);
		}
	}

	public bool FlagProp129
	{
		get
		{
			return get_isValid();
		}
	}

	[Obsolete("Use defaultSize instead")]
	public int NumberProp95
	{
		get
		{
			return Method05763();
		}
		set
		{
			Method05762(value);
		}
	}

	public int NumberProp96
	{
		get
		{
			return get_defaultSize();
		}
		set
		{
			set_defaultSize(value);
		}
	}

	public UISpriteData UISpriteDataProp1
	{
		get
		{
			return get_sprite();
		}
	}

	public Interface011 Interface011Prop1
	{
		get
		{
			return get_replacement();
		}
		set
		{
			set_replacement(value);
		}
	}

	public bool FlagProp130
	{
		get
		{
			return get_isDynamic();
		}
	}

	public Font FontProp1
	{
		get
		{
			return get_dynamicFont();
		}
		set
		{
			set_dynamicFont(value);
		}
	}

	public FontStyle FontStyleProp1
	{
		get
		{
			return get_dynamicFontStyle();
		}
		set
		{
			set_dynamicFontStyle(value);
		}
	}

	public void set_dynamicFontStyle(FontStyle fontStyle4)
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			replacement.set_dynamicFontStyle(fontStyle4);
		}
		else if (mDynamicFontStyle != fontStyle4)
		{
			mDynamicFontStyle = fontStyle4;
			Method00063();
		}
	}

	public void Method04120(string text1520, string text1519)
	{
		BMSymbol bMSymbol = Method04674(text1520, true);
		bMSymbol.spriteName = text1519;
		Method00063();
	}

	public Rect get_uvRect()
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			return replacement.get_uvRect();
		}
		return (!(mAtlas != null) || get_sprite() == null) ? new Rect(0f, 0f, 1f, 1f) : mUVRect;
	}

	public bool Method02800()
	{
		return get_premultipliedAlphaShader();
	}

	public void set_material(Material material34)
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			replacement.set_material(material34);
		}
		else if (mMat != material34)
		{
			number693 = -1;
			mMat = material34;
			Method00063();
		}
	}

	public bool get_premultipliedAlphaShader()
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			return replacement.get_premultipliedAlphaShader();
		}
		Interface001 interface001_39 = mAtlas as Interface001;
		if (interface001_39 != null)
		{
			return interface001_39.get_premultipliedAlpha();
		}
		if (number693 == -1)
		{
			Material material = get_material();
			number693 = ((material != null && material.shader != null && material.shader.name.Contains("Premultiplied")) ? 1 : 0);
		}
		return number693 == 1;
	}

	public Interface001 get_atlas()
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			return replacement.get_atlas();
		}
		return mAtlas as Interface001;
	}

	public void set_uvRect(Rect rect37)
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			replacement.set_uvRect(rect37);
		}
		else if (get_sprite() == null && mUVRect != rect37)
		{
			mUVRect = rect37;
			Method00063();
		}
	}

	public void set_spriteName(string text1521)
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			replacement.set_spriteName(text1521);
		}
		else if (mFont.spriteName != text1521)
		{
			mFont.spriteName = text1521;
			Method00063();
		}
	}

	public void Method05762(int number2497)
	{
		set_defaultSize(number2497);
	}

	public void Method04121(string text1522)
	{
		BMSymbol bMSymbol = Method04674(text1522, false);
		if (bMSymbol != null)
		{
			get_symbols().Remove(bMSymbol);
		}
		Method00063();
	}

	private void Method00044()
	{
		Texture texture = null;
		Interface001 interface001_40 = mAtlas as Interface001;
		if (interface001_40 != null)
		{
			texture = interface001_40.get_texture();
		}
		if (texture != null && uISpriteData6 != null)
		{
			Rect rect = Class155.Method03294(mUVRect, get_texture().width, get_texture().height, true);
			Rect rect2 = new Rect(uISpriteData6.x, uISpriteData6.y, uISpriteData6.width, uISpriteData6.height);
			int number3528 = Mathf.RoundToInt(rect2.xMin - rect.xMin);
			int number3529 = Mathf.RoundToInt(rect2.yMin - rect.yMin);
			int number3530 = Mathf.RoundToInt(rect2.xMax - rect.xMin);
			int number3531 = Mathf.RoundToInt(rect2.yMax - rect.yMin);
			mFont.Method00044(number3528, number3529, number3530, number3531);
		}
	}

	public int Method05763()
	{
		return get_defaultSize();
	}

	[SpecialName]
	public void Method05764(string text1523)
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			replacement.set_spriteName(text1523);
		}
		else if (mFont.spriteName != text1523)
		{
			mFont.spriteName = text1523;
			Method00063();
		}
	}

	public void set_texWidth(int number2498)
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			replacement.set_texWidth(number2498);
		}
		else if (mFont != null)
		{
			mFont.texWidth = number2498;
		}
	}

	public void set_dynamicFont(Font font5)
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			replacement.set_dynamicFont(font5);
		}
		else if (mDynamicFont != font5)
		{
			if (mDynamicFont != null)
			{
				set_material(null);
			}
			mDynamicFont = font5;
			Method00063();
		}
	}

	public Material get_material()
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			return replacement.get_material();
		}
		Interface001 interface001_41 = mAtlas as Interface001;
		if (interface001_41 != null)
		{
			return interface001_41.get_spriteMaterial();
		}
		if (mMat != null)
		{
			if (mDynamicFont != null && mMat != mDynamicFont.material)
			{
				mMat.mainTexture = mDynamicFont.material.mainTexture;
			}
			return mMat;
		}
		if (mDynamicFont != null)
		{
			return mDynamicFont.material;
		}
		return null;
	}

	public void Method00063()
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			replacement.Method00063();
		}
		uISpriteData6 = null;
		MonoBehaviour419[] array = Class147.Method03059<MonoBehaviour419>();
		int i = 0;
		for (int num = array.Length; i < num; i++)
		{
			MonoBehaviour419 monoBehaviour419_188 = array[i];
			if (monoBehaviour419_188.enabled && Class147.Method01027(monoBehaviour419_188.gameObject) && Class147.Method03112(this, monoBehaviour419_188.Method07176()))
			{
				Interface011 interface011_16 = monoBehaviour419_188.Method07176();
				monoBehaviour419_188.Method07153(null);
				monoBehaviour419_188.Method07153(interface011_16);
			}
		}
		int j = 0;
		for (int count = get_symbols().Count; j < count; j++)
		{
			get_symbols()[j].Method00063();
		}
	}

	public void Method04122(string text1525, string text1524)
	{
		BMSymbol bMSymbol = Method04674(text1525, false);
		if (bMSymbol != null)
		{
			bMSymbol.sequence = text1524;
		}
		Method00063();
	}

	[SpecialName]
	public bool Method05765()
	{
		return get_premultipliedAlphaShader();
	}

	public BMFont get_bmFont()
	{
		Interface011 replacement = get_replacement();
		return (replacement == null) ? mFont : replacement.get_bmFont();
	}

	public int get_texHeight()
	{
		Interface011 replacement = get_replacement();
		return (replacement != null) ? replacement.get_texHeight() : ((mFont == null) ? 1 : mFont.texHeight);
	}

	public Font get_dynamicFont()
	{
		Interface011 replacement = get_replacement();
		return (replacement == null) ? mDynamicFont : replacement.get_dynamicFont();
	}

	public Interface011 get_replacement()
	{
		if (mReplacement == null)
		{
			return null;
		}
		return mReplacement as Interface011;
	}

	public void set_bmFont(BMFont bMFont2)
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			replacement.set_bmFont(bMFont2);
		}
		else
		{
			mFont = bMFont2;
		}
	}

	public bool Method04123(string text1526)
	{
		if (!string.IsNullOrEmpty(text1526))
		{
			if (text1526.Equals(get_spriteName()))
			{
				return true;
			}
			int i = 0;
			for (int count = get_symbols().Count; i < count; i++)
			{
				BMSymbol bMSymbol = get_symbols()[i];
				if (text1526.Equals(bMSymbol.spriteName))
				{
					return true;
				}
			}
		}
		return false;
	}

	public int get_defaultSize()
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			return replacement.get_defaultSize();
		}
		if (get_isDynamic() || mFont == null)
		{
			return mDynamicFontSize;
		}
		return mFont.charSize;
	}

	public bool get_hasSymbols()
	{
		Interface011 replacement = get_replacement();
		return (replacement != null) ? replacement.get_hasSymbols() : (mSymbols != null && mSymbols.Count != 0);
	}

	public FontStyle get_dynamicFontStyle()
	{
		Interface011 replacement = get_replacement();
		return (replacement == null) ? mDynamicFontStyle : replacement.get_dynamicFontStyle();
	}

	private void Method05766()
	{
		Texture texture = null;
		Interface001 interface001_42 = mAtlas as Interface001;
		if (interface001_42 != null)
		{
			texture = interface001_42.get_texture();
		}
		if (texture != null && uISpriteData6 != null)
		{
			Rect rect = Class155.Method03294(mUVRect, get_texture().width, get_texture().height, true);
			Rect rect2 = new Rect(uISpriteData6.x, uISpriteData6.y, uISpriteData6.width, uISpriteData6.height);
			int number3532 = Mathf.RoundToInt(rect2.xMin - rect.xMin);
			int number3533 = Mathf.RoundToInt(rect2.yMin - rect.yMin);
			int number3534 = Mathf.RoundToInt(rect2.xMax - rect.xMin);
			int number3535 = Mathf.RoundToInt(rect2.yMax - rect.yMin);
			mFont.Method00044(number3532, number3533, number3534, number3535);
		}
	}

	public UISpriteData Method00439(string text1527)
	{
		Interface001 atlas = get_atlas();
		if (atlas != null)
		{
			return atlas.Method00439(text1527);
		}
		return null;
	}

	public void set_replacement(Interface011 interface011_6)
	{
		Interface011 interface011_17 = interface011_6;
		if (interface011_17 == this)
		{
			interface011_17 = null;
		}
		if (mReplacement as Interface011 != interface011_17)
		{
			if (interface011_17 != null && interface011_17.get_replacement() == this)
			{
				interface011_17.set_replacement(null);
			}
			if (mReplacement != null)
			{
				Method00063();
			}
			mReplacement = interface011_17 as UnityEngine.Object;
			if (interface011_17 != null)
			{
				number693 = -1;
				mMat = null;
				mFont = null;
				mDynamicFont = null;
			}
			Method00063();
		}
	}

	[SpecialName]
	public void Method05767(BMFont bMFont3)
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			replacement.set_bmFont(bMFont3);
		}
		else
		{
			mFont = bMFont3;
		}
	}

	public bool get_isValid()
	{
		return mDynamicFont != null || mFont.isValid;
	}

	public bool Method00441(Interface011 interface011_7)
	{
		if (interface011_7 == null)
		{
			return false;
		}
		if (interface011_7 == this)
		{
			return true;
		}
		Interface011 replacement = get_replacement();
		return replacement != null && replacement.Method00441(interface011_7);
	}

	public int get_texWidth()
	{
		Interface011 replacement = get_replacement();
		return (replacement != null) ? replacement.get_texWidth() : ((mFont == null) ? 1 : mFont.texWidth);
	}

	public void set_symbols(List<BMSymbol> listOfBMSymbol2)
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			replacement.set_symbols(listOfBMSymbol2);
		}
		else
		{
			mSymbols = listOfBMSymbol2;
		}
	}

	public void Method04118()
	{
		if (mAtlas == null)
		{
			return;
		}
		Texture texture = null;
		Interface001 interface001_43 = mAtlas as Interface001;
		if (interface001_43 != null)
		{
			texture = interface001_43.get_texture();
		}
		if (texture != null)
		{
			mUVRect = new Rect(uISpriteData6.x - uISpriteData6.paddingLeft, uISpriteData6.y - uISpriteData6.paddingTop, uISpriteData6.width + uISpriteData6.paddingLeft + uISpriteData6.paddingRight, uISpriteData6.height + uISpriteData6.paddingTop + uISpriteData6.paddingBottom);
			mUVRect = Class155.Method03293(mUVRect, texture.width, texture.height);
			if (uISpriteData6.hasPadding)
			{
				Method00044();
			}
		}
	}

	private BMSymbol Method04674(string text1528, bool flag1202)
	{
		int i = 0;
		for (int count = mSymbols.Count; i < count; i++)
		{
			BMSymbol bMSymbol = mSymbols[i];
			if (bMSymbol.sequence == text1528)
			{
				return bMSymbol;
			}
		}
		if (flag1202)
		{
			BMSymbol bMSymbol2 = new BMSymbol();
			bMSymbol2.sequence = text1528;
			mSymbols.Add(bMSymbol2);
			return bMSymbol2;
		}
		return null;
	}

	public void set_atlas(Interface001 interface001_16)
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			replacement.set_atlas(interface001_16);
		}
		else
		{
			if (mAtlas as Interface001 == interface001_16)
			{
				return;
			}
			number693 = -1;
			mAtlas = interface001_16 as UnityEngine.Object;
			if (interface001_16 != null)
			{
				mMat = interface001_16.get_spriteMaterial();
				if (get_sprite() != null)
				{
					mUVRect = get_uvRect();
				}
			}
			else
			{
				mAtlas = null;
				mMat = null;
			}
			Method00063();
		}
	}

	public UISpriteData get_sprite()
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			return replacement.get_sprite();
		}
		Interface001 interface001_44 = mAtlas as Interface001;
		if (uISpriteData6 == null && interface001_44 != null && mFont != null && !string.IsNullOrEmpty(mFont.spriteName))
		{
			uISpriteData6 = interface001_44.Method00439(mFont.spriteName);
			if (uISpriteData6 == null)
			{
				uISpriteData6 = interface001_44.Method00439(base.name);
			}
			if (uISpriteData6 == null)
			{
				mFont.spriteName = null;
			}
			else
			{
				Method04118();
			}
			int i = 0;
			for (int count = mSymbols.Count; i < count; i++)
			{
				get_symbols()[i].Method00063();
			}
		}
		return uISpriteData6;
	}

	[SpecialName]
	public bool Method05768()
	{
		return get_premultipliedAlphaShader();
	}

	public string get_spriteName()
	{
		Interface011 replacement = get_replacement();
		return (replacement == null) ? mFont.spriteName : replacement.get_spriteName();
	}

	public bool get_packedFontShader()
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			return replacement.get_packedFontShader();
		}
		if (mAtlas != null)
		{
			return false;
		}
		if (number694 == -1)
		{
			Material material = get_material();
			number694 = ((material != null && material.shader != null && material.shader.name.Contains("Packed")) ? 1 : 0);
		}
		return number694 == 1;
	}

	public BMSymbol Method04119(string text1529, int number2500, int number2499)
	{
		int count = mSymbols.Count;
		if (count == 0)
		{
			return null;
		}
		number2499 -= number2500;
		for (int i = 0; i < count; i++)
		{
			BMSymbol bMSymbol = mSymbols[i];
			int length = bMSymbol.length;
			if (length == 0 || number2499 < length)
			{
				continue;
			}
			bool flag = true;
			for (int j = 0; j < length; j++)
			{
				if (text1529[number2500 + j] != bMSymbol.sequence[j])
				{
					flag = false;
					break;
				}
			}
			if (flag && bMSymbol.Method00057(get_atlas()))
			{
				return bMSymbol;
			}
		}
		return null;
	}

	public void set_texHeight(int number2501)
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			replacement.set_texHeight(number2501);
		}
		else if (mFont != null)
		{
			mFont.texHeight = number2501;
		}
	}

	public List<BMSymbol> get_symbols()
	{
		Interface011 replacement = get_replacement();
		return (replacement == null) ? mSymbols : replacement.get_symbols();
	}

	public Texture2D get_texture()
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			return replacement.get_texture();
		}
		Material material = get_material();
		return (!(material != null)) ? null : (material.mainTexture as Texture2D);
	}

	public void set_defaultSize(int number2502)
	{
		Interface011 replacement = get_replacement();
		if (replacement != null)
		{
			replacement.set_defaultSize(number2502);
		}
		else
		{
			mDynamicFontSize = number2502;
		}
	}

	public bool get_isDynamic()
	{
		Interface011 replacement = get_replacement();
		return (replacement == null) ? (mDynamicFont != null) : replacement.get_isDynamic();
	}
}
