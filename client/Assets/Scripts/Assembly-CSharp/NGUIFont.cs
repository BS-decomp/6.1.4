using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteInEditMode]
public class NGUIFont : ScriptableObject, Interface011
{
	[SerializeField]
	[HideInInspector]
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

	[SerializeField]
	[HideInInspector]
	private UnityEngine.Object mReplacement;

	[SerializeField]
	[HideInInspector]
	private List<BMSymbol> mSymbols = new List<BMSymbol>();

	[HideInInspector]
	[SerializeField]
	private Font mDynamicFont;

	[SerializeField]
	[HideInInspector]
	private int mDynamicFontSize = 16;

	[SerializeField]
	[HideInInspector]
	private FontStyle mDynamicFontStyle;

	[NonSerialized]
	private UISpriteData mSprite;

	[NonSerialized]
	private int mPMA = -1;

	[NonSerialized]
	private int mPacked = -1;

	public BMFont bmFont
	{
		get
		{
			Interface011 interface011_30 = replacement;
			return (interface011_30 == null) ? mFont : interface011_30.get_bmFont();
		}
		set
		{
			Interface011 interface011_31 = replacement;
			if (interface011_31 != null)
			{
				interface011_31.set_bmFont(value);
			}
			else
			{
				mFont = value;
			}
		}
	}

	public int texWidth
	{
		get
		{
			Interface011 interface011_32 = replacement;
			return (interface011_32 != null) ? interface011_32.get_texWidth() : ((mFont == null) ? 1 : mFont.texWidth);
		}
		set
		{
			Interface011 interface011_33 = replacement;
			if (interface011_33 != null)
			{
				interface011_33.set_texWidth(value);
			}
			else if (mFont != null)
			{
				mFont.texWidth = value;
			}
		}
	}

	public int texHeight
	{
		get
		{
			Interface011 interface011_34 = replacement;
			return (interface011_34 != null) ? interface011_34.get_texHeight() : ((mFont == null) ? 1 : mFont.texHeight);
		}
		set
		{
			Interface011 interface011_35 = replacement;
			if (interface011_35 != null)
			{
				interface011_35.set_texHeight(value);
			}
			else if (mFont != null)
			{
				mFont.texHeight = value;
			}
		}
	}

	public bool hasSymbols
	{
		get
		{
			Interface011 interface011_36 = replacement;
			return (interface011_36 != null) ? interface011_36.get_hasSymbols() : (mSymbols != null && mSymbols.Count != 0);
		}
	}

	public List<BMSymbol> symbols
	{
		get
		{
			Interface011 interface011_37 = replacement;
			return (interface011_37 == null) ? mSymbols : interface011_37.get_symbols();
		}
		set
		{
			Interface011 interface011_38 = replacement;
			if (interface011_38 != null)
			{
				interface011_38.set_symbols(value);
			}
			else
			{
				mSymbols = value;
			}
		}
	}

	public Interface001 atlas
	{
		get
		{
			Interface011 interface011_39 = replacement;
			if (interface011_39 != null)
			{
				return interface011_39.get_atlas();
			}
			return mAtlas as Interface001;
		}
		set
		{
			Interface011 interface011_40 = replacement;
			if (interface011_40 != null)
			{
				interface011_40.set_atlas(value);
			}
			else
			{
				if (mAtlas as Interface001 == value)
				{
					return;
				}
				mPMA = -1;
				mAtlas = value as UnityEngine.Object;
				if (value != null)
				{
					mMat = value.get_spriteMaterial();
					if (sprite != null)
					{
						mUVRect = uvRect;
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
	}

	public Material material
	{
		get
		{
			Interface011 interface011_41 = replacement;
			if (interface011_41 != null)
			{
				return interface011_41.get_material();
			}
			Interface001 interface001_69 = mAtlas as Interface001;
			if (interface001_69 != null)
			{
				return interface001_69.get_spriteMaterial();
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
		set
		{
			Interface011 interface011_42 = replacement;
			if (interface011_42 != null)
			{
				interface011_42.set_material(value);
			}
			else if (mMat != value)
			{
				mPMA = -1;
				mMat = value;
				Method00063();
			}
		}
	}

	[Obsolete("Use premultipliedAlphaShader instead")]
	public bool premultipliedAlpha
	{
		get
		{
			return premultipliedAlphaShader;
		}
	}

	public bool premultipliedAlphaShader
	{
		get
		{
			Interface011 interface011_43 = replacement;
			if (interface011_43 != null)
			{
				return interface011_43.get_premultipliedAlphaShader();
			}
			Interface001 interface001_70 = mAtlas as Interface001;
			if (interface001_70 != null)
			{
				return interface001_70.get_premultipliedAlpha();
			}
			if (mPMA == -1)
			{
				Material material = this.material;
				mPMA = ((material != null && material.shader != null && material.shader.name.Contains("Premultiplied")) ? 1 : 0);
			}
			return mPMA == 1;
		}
	}

	public bool packedFontShader
	{
		get
		{
			Interface011 interface011_44 = replacement;
			if (interface011_44 != null)
			{
				return interface011_44.get_packedFontShader();
			}
			if (mAtlas != null)
			{
				return false;
			}
			if (mPacked == -1)
			{
				Material material = this.material;
				mPacked = ((material != null && material.shader != null && material.shader.name.Contains("Packed")) ? 1 : 0);
			}
			return mPacked == 1;
		}
	}

	public Texture2D texture
	{
		get
		{
			Interface011 interface011_45 = replacement;
			if (interface011_45 != null)
			{
				return interface011_45.get_texture();
			}
			Material material = this.material;
			return (!(material != null)) ? null : (material.mainTexture as Texture2D);
		}
	}

	public Rect uvRect
	{
		get
		{
			Interface011 interface011_46 = replacement;
			if (interface011_46 != null)
			{
				return interface011_46.get_uvRect();
			}
			return (!(mAtlas != null) || sprite == null) ? new Rect(0f, 0f, 1f, 1f) : mUVRect;
		}
		set
		{
			Interface011 interface011_47 = replacement;
			if (interface011_47 != null)
			{
				interface011_47.set_uvRect(value);
			}
			else if (sprite == null && mUVRect != value)
			{
				mUVRect = value;
				Method00063();
			}
		}
	}

	public string spriteName
	{
		get
		{
			Interface011 interface011_48 = replacement;
			return (interface011_48 == null) ? mFont.spriteName : interface011_48.get_spriteName();
		}
		set
		{
			Interface011 interface011_49 = replacement;
			if (interface011_49 != null)
			{
				interface011_49.set_spriteName(value);
			}
			else if (mFont.spriteName != value)
			{
				mFont.spriteName = value;
				Method00063();
			}
		}
	}

	public bool isValid
	{
		get
		{
			return mDynamicFont != null || mFont.isValid;
		}
	}

	[Obsolete("Use defaultSize instead")]
	public int size
	{
		get
		{
			return defaultSize;
		}
		set
		{
			defaultSize = value;
		}
	}

	public int defaultSize
	{
		get
		{
			Interface011 interface011_50 = replacement;
			if (interface011_50 != null)
			{
				return interface011_50.get_defaultSize();
			}
			if (isDynamic || mFont == null)
			{
				return mDynamicFontSize;
			}
			return mFont.charSize;
		}
		set
		{
			Interface011 interface011_51 = replacement;
			if (interface011_51 != null)
			{
				interface011_51.set_defaultSize(value);
			}
			else
			{
				mDynamicFontSize = value;
			}
		}
	}

	public UISpriteData sprite
	{
		get
		{
			Interface011 interface011_52 = replacement;
			if (interface011_52 != null)
			{
				return interface011_52.get_sprite();
			}
			Interface001 interface001_71 = mAtlas as Interface001;
			if (mSprite == null && interface001_71 != null && mFont != null && !string.IsNullOrEmpty(mFont.spriteName))
			{
				mSprite = interface001_71.Method00439(mFont.spriteName);
				if (mSprite == null)
				{
					mSprite = interface001_71.Method00439(base.name);
				}
				if (mSprite == null)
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
					symbols[i].Method00063();
				}
			}
			return mSprite;
		}
	}

	public Interface011 replacement
	{
		get
		{
			if (mReplacement == null)
			{
				return null;
			}
			return mReplacement as Interface011;
		}
		set
		{
			Interface011 interface011_53 = value;
			if (interface011_53 == this)
			{
				interface011_53 = null;
			}
			if (mReplacement as Interface011 != interface011_53)
			{
				if (interface011_53 != null && interface011_53.get_replacement() == this)
				{
					interface011_53.set_replacement(null);
				}
				if (mReplacement != null)
				{
					Method00063();
				}
				mReplacement = interface011_53 as UnityEngine.Object;
				if (interface011_53 != null)
				{
					mPMA = -1;
					mMat = null;
					mFont = null;
					mDynamicFont = null;
				}
				Method00063();
			}
		}
	}

	public bool isDynamic
	{
		get
		{
			Interface011 interface011_54 = replacement;
			return (interface011_54 == null) ? (mDynamicFont != null) : interface011_54.get_isDynamic();
		}
	}

	public Font dynamicFont
	{
		get
		{
			Interface011 interface011_55 = replacement;
			return (interface011_55 == null) ? mDynamicFont : interface011_55.get_dynamicFont();
		}
		set
		{
			Interface011 interface011_56 = replacement;
			if (interface011_56 != null)
			{
				interface011_56.set_dynamicFont(value);
			}
			else if (mDynamicFont != value)
			{
				if (mDynamicFont != null)
				{
					material = null;
				}
				mDynamicFont = value;
				Method00063();
			}
		}
	}

	public FontStyle dynamicFontStyle
	{
		get
		{
			Interface011 interface011_57 = replacement;
			return (interface011_57 == null) ? mDynamicFontStyle : interface011_57.get_dynamicFontStyle();
		}
		set
		{
			Interface011 interface011_58 = replacement;
			if (interface011_58 != null)
			{
				interface011_58.set_dynamicFontStyle(value);
			}
			else if (mDynamicFontStyle != value)
			{
				mDynamicFontStyle = value;
				Method00063();
			}
		}
	}

	public BMSymbol Method04119(string text1933, int number3292, int number3291)
	{
		int count = mSymbols.Count;
		if (count == 0)
		{
			return null;
		}
		number3291 -= number3292;
		for (int i = 0; i < count; i++)
		{
			BMSymbol bMSymbol = mSymbols[i];
			int length = bMSymbol.length;
			if (length == 0 || number3291 < length)
			{
				continue;
			}
			bool flag = true;
			for (int j = 0; j < length; j++)
			{
				if (text1933[number3292 + j] != bMSymbol.sequence[j])
				{
					flag = false;
					break;
				}
			}
			if (flag && bMSymbol.Method00057(atlas))
			{
				return bMSymbol;
			}
		}
		return null;
	}

	[SpecialName]
	public void Method07643(int number3293)
	{
		defaultSize = number3293;
	}

	public void Method04122(string text1935, string text1934)
	{
		BMSymbol bMSymbol = Method04674(text1935, false);
		if (bMSymbol != null)
		{
			bMSymbol.sequence = text1934;
		}
		Method00063();
	}

	public void Method04121(string text1936)
	{
		BMSymbol bMSymbol = Method04674(text1936, false);
		if (bMSymbol != null)
		{
			symbols.Remove(bMSymbol);
		}
		Method00063();
	}

	[SpecialName]
	public void Method07644(Interface011 interface011_9)
	{
		Interface011 interface011_59 = interface011_9;
		if (interface011_59 == this)
		{
			interface011_59 = null;
		}
		if (mReplacement as Interface011 != interface011_59)
		{
			if (interface011_59 != null && interface011_59.get_replacement() == this)
			{
				interface011_59.set_replacement(null);
			}
			if (mReplacement != null)
			{
				Method00063();
			}
			mReplacement = interface011_59 as UnityEngine.Object;
			if (interface011_59 != null)
			{
				mPMA = -1;
				mMat = null;
				mFont = null;
				mDynamicFont = null;
			}
			Method00063();
		}
	}

	[SpecialName]
	public Material Method07645()
	{
		Interface011 interface011_60 = replacement;
		if (interface011_60 != null)
		{
			return interface011_60.get_material();
		}
		Interface001 interface001_72 = mAtlas as Interface001;
		if (interface001_72 != null)
		{
			return interface001_72.get_spriteMaterial();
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

	private BMSymbol Method04674(string text1937, bool flag1464)
	{
		int i = 0;
		for (int count = mSymbols.Count; i < count; i++)
		{
			BMSymbol bMSymbol = mSymbols[i];
			if (bMSymbol.sequence == text1937)
			{
				return bMSymbol;
			}
		}
		if (flag1464)
		{
			BMSymbol bMSymbol2 = new BMSymbol();
			bMSymbol2.sequence = text1937;
			mSymbols.Add(bMSymbol2);
			return bMSymbol2;
		}
		return null;
	}

	public void Method04120(string text1939, string text1938)
	{
		BMSymbol bMSymbol = Method04674(text1939, true);
		bMSymbol.spriteName = text1938;
		Method00063();
	}

	[SpecialName]
	public void Method07646(int number3294)
	{
		Interface011 interface011_61 = replacement;
		if (interface011_61 != null)
		{
			interface011_61.set_texWidth(number3294);
		}
		else if (mFont != null)
		{
			mFont.texWidth = number3294;
		}
	}

	public void Method07647(string text1941, string text1940)
	{
		BMSymbol bMSymbol = Method04674(text1941, true);
		bMSymbol.spriteName = text1940;
		Method00063();
	}

	public bool Method04123(string text1942)
	{
		if (!string.IsNullOrEmpty(text1942))
		{
			if (text1942.Equals(spriteName))
			{
				return true;
			}
			int i = 0;
			for (int count = symbols.Count; i < count; i++)
			{
				BMSymbol bMSymbol = symbols[i];
				if (text1942.Equals(bMSymbol.spriteName))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void Method04118()
	{
		if (mAtlas == null)
		{
			return;
		}
		Texture texture = null;
		Interface001 interface001_73 = mAtlas as Interface001;
		if (interface001_73 != null)
		{
			texture = interface001_73.get_texture();
		}
		if (texture != null)
		{
			mUVRect = new Rect(mSprite.x - mSprite.paddingLeft, mSprite.y - mSprite.paddingTop, mSprite.width + mSprite.paddingLeft + mSprite.paddingRight, mSprite.height + mSprite.paddingTop + mSprite.paddingBottom);
			mUVRect = Class155.Method03293(mUVRect, texture.width, texture.height);
			if (mSprite.hasPadding)
			{
				Method00044();
			}
		}
	}

	public UISpriteData Method00439(string text1943)
	{
		Interface001 interface001_74 = atlas;
		if (interface001_74 != null)
		{
			return interface001_74.Method00439(text1943);
		}
		return null;
	}

	private void Method00044()
	{
		Texture texture = null;
		Interface001 interface001_75 = mAtlas as Interface001;
		if (interface001_75 != null)
		{
			texture = interface001_75.get_texture();
		}
		if (texture != null && mSprite != null)
		{
			Rect rect = Class155.Method03294(mUVRect, this.texture.width, this.texture.height, true);
			Rect rect2 = new Rect(mSprite.x, mSprite.y, mSprite.width, mSprite.height);
			int number3623 = Mathf.RoundToInt(rect2.xMin - rect.xMin);
			int number3624 = Mathf.RoundToInt(rect2.yMin - rect.yMin);
			int number3625 = Mathf.RoundToInt(rect2.xMax - rect.xMin);
			int number3626 = Mathf.RoundToInt(rect2.yMax - rect.yMin);
			mFont.Method00044(number3623, number3624, number3625, number3626);
		}
	}

	public bool Method00441(Interface011 interface011_10)
	{
		if (interface011_10 == null)
		{
			return false;
		}
		if (interface011_10 == this)
		{
			return true;
		}
		Interface011 interface011_62 = replacement;
		return interface011_62 != null && interface011_62.Method00441(interface011_10);
	}

	[SpecialName]
	public Rect Method07648()
	{
		Interface011 interface011_63 = replacement;
		if (interface011_63 != null)
		{
			return interface011_63.get_uvRect();
		}
		return (!(mAtlas != null) || sprite == null) ? new Rect(1732f, 1288f, 323f, 1423f) : mUVRect;
	}

	public void Method00063()
	{
		Interface011 interface011_64 = replacement;
		if (interface011_64 != null)
		{
			interface011_64.Method00063();
		}
		mSprite = null;
		MonoBehaviour419[] array = Class147.Method03059<MonoBehaviour419>();
		int i = 0;
		for (int num = array.Length; i < num; i++)
		{
			MonoBehaviour419 monoBehaviour419_193 = array[i];
			if (monoBehaviour419_193.enabled && Class147.Method01027(monoBehaviour419_193.gameObject) && Class147.Method03112(this, monoBehaviour419_193.Method07176()))
			{
				Interface011 interface011_65 = monoBehaviour419_193.Method07176();
				monoBehaviour419_193.Method07153(null);
				monoBehaviour419_193.Method07153(interface011_65);
			}
		}
		int j = 0;
		for (int count = symbols.Count; j < count; j++)
		{
			symbols[j].Method00063();
		}
	}

	public void Method07649(string text1945, string text1944)
	{
		BMSymbol bMSymbol = Method04674(text1945, true);
		bMSymbol.spriteName = text1944;
		Method00063();
	}

	// Интерфейс IFont объявляет аксессоры методами — реализуем их явно, чтобы не конфликтовать с одноимёнными свойствами.

	BMFont Interface011.get_bmFont()
	{
		return bmFont;
	}

	void Interface011.set_bmFont(BMFont value)
	{
		bmFont = value;
	}

	int Interface011.get_texWidth()
	{
		return texWidth;
	}

	void Interface011.set_texWidth(int value)
	{
		texWidth = value;
	}

	int Interface011.get_texHeight()
	{
		return texHeight;
	}

	void Interface011.set_texHeight(int value)
	{
		texHeight = value;
	}

	bool Interface011.get_hasSymbols()
	{
		return hasSymbols;
	}

	List<BMSymbol> Interface011.get_symbols()
	{
		return symbols;
	}

	void Interface011.set_symbols(List<BMSymbol> value)
	{
		symbols = value;
	}

	Interface001 Interface011.get_atlas()
	{
		return atlas;
	}

	void Interface011.set_atlas(Interface001 value)
	{
		atlas = value;
	}

	Material Interface011.get_material()
	{
		return material;
	}

	void Interface011.set_material(Material value)
	{
		material = value;
	}

	bool Interface011.get_premultipliedAlphaShader()
	{
		return premultipliedAlphaShader;
	}

	bool Interface011.get_packedFontShader()
	{
		return packedFontShader;
	}

	Texture2D Interface011.get_texture()
	{
		return texture;
	}

	Rect Interface011.get_uvRect()
	{
		return uvRect;
	}

	void Interface011.set_uvRect(Rect value)
	{
		uvRect = value;
	}

	string Interface011.get_spriteName()
	{
		return spriteName;
	}

	void Interface011.set_spriteName(string value)
	{
		spriteName = value;
	}

	bool Interface011.get_isValid()
	{
		return isValid;
	}

	int Interface011.get_defaultSize()
	{
		return defaultSize;
	}

	void Interface011.set_defaultSize(int value)
	{
		defaultSize = value;
	}

	UISpriteData Interface011.get_sprite()
	{
		return sprite;
	}

	Interface011 Interface011.get_replacement()
	{
		return replacement;
	}

	void Interface011.set_replacement(Interface011 value)
	{
		replacement = value;
	}

	bool Interface011.get_isDynamic()
	{
		return isDynamic;
	}

	Font Interface011.get_dynamicFont()
	{
		return dynamicFont;
	}

	void Interface011.set_dynamicFont(Font value)
	{
		dynamicFont = value;
	}

	FontStyle Interface011.get_dynamicFontStyle()
	{
		return dynamicFontStyle;
	}

	void Interface011.set_dynamicFontStyle(FontStyle value)
	{
		dynamicFontStyle = value;
	}
}
