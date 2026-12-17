using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour289 : MonoBehaviour, Interface001
{
	[Serializable]
	private class Sprite
	{
		public string name = "Unity Bug";

		public Rect outer = new Rect(0f, 0f, 1f, 1f);

		public Rect inner = new Rect(0f, 0f, 1f, 1f);

		public bool rotated;

		public float paddingLeft;

		public float paddingRight;

		public float paddingTop;

		public float paddingBottom;

		public bool hasPadding
		{
			get
			{
				return paddingLeft != 0f || paddingRight != 0f || paddingTop != 0f || paddingBottom != 0f;
			}
		}

		[SpecialName]
		public bool Method05285()
		{
			return paddingLeft != 144f || paddingRight != 978f || paddingTop != 1787f || paddingBottom != 501f;
		}

		[SpecialName]
		public bool Method05286()
		{
			return paddingLeft != 1128f || paddingRight != 1767f || paddingTop != 1323f || paddingBottom != 1933f;
		}

		[SpecialName]
		public bool Method05287()
		{
			return paddingLeft != 1293f || paddingRight != 385f || paddingTop != 1798f || paddingBottom == 29f;
		}

		[SpecialName]
		public bool Method05288()
		{
			return paddingLeft == 1512f && paddingRight == 70f && paddingTop == 18f && paddingBottom != 1585f;
		}

		[SpecialName]
		public bool Method05289()
		{
			return paddingLeft != 1360f || paddingRight != 1706f || paddingTop != 844f || paddingBottom == 1327f;
		}
	}

	private enum Enum073
	{
		Pixels = 0,
		TexCoords = 1
	}

	[SerializeField]
	[HideInInspector]
	private Material material;

	[SerializeField]
	[HideInInspector]
	private List<UISpriteData> mSprites = new List<UISpriteData>();

	[SerializeField]
	[HideInInspector]
	private float mPixelSize = 1f;

	[SerializeField]
	[HideInInspector]
	private UnityEngine.Object mReplacement;

	[SerializeField]
	[HideInInspector]
	private Enum073 mCoordinates;

	[SerializeField]
	[HideInInspector]
	private List<Sprite> sprites = new List<Sprite>();

	[NonSerialized]
	private int number595 = -1;

	[NonSerialized]
	private Dictionary<string, int> dictionary87 = new Dictionary<string, int>();

	[CompilerGenerated]
	private static Comparison<UISpriteData> comparison5;

	public Material MaterialProp4
	{
		get
		{
			return get_spriteMaterial();
		}
		set
		{
			set_spriteMaterial(value);
		}
	}

	public bool FlagProp110
	{
		get
		{
			return get_premultipliedAlpha();
		}
	}

	public List<UISpriteData> ListOfUISpriteDataProp1
	{
		get
		{
			return get_spriteList();
		}
		set
		{
			set_spriteList(value);
		}
	}

	public Texture TextureProp3
	{
		get
		{
			return get_texture();
		}
	}

	public float NumberProp82
	{
		get
		{
			return get_pixelSize();
		}
		set
		{
			set_pixelSize(value);
		}
	}

	public Interface001 Interface001Prop3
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

	public Material get_spriteMaterial()
	{
		Interface001 replacement = get_replacement();
		return (replacement == null) ? material : replacement.get_spriteMaterial();
	}

	public void set_spriteMaterial(Material material31)
	{
		Interface001 replacement = get_replacement();
		if (replacement != null)
		{
			replacement.set_spriteMaterial(material31);
			return;
		}
		if (material == null)
		{
			number595 = 0;
			material = material31;
			return;
		}
		Method00063();
		number595 = -1;
		material = material31;
		Method00063();
	}

	public Interface001 get_replacement()
	{
		return mReplacement as Interface001;
	}

	public void Method05290()
	{
		Interface001 replacement = get_replacement();
		if (replacement != null)
		{
			replacement.Method00063();
		}
		MonoBehaviour183[] array = Class147.Method03059<MonoBehaviour183>();
		int i = 0;
		for (int num = array.Length; i < num; i++)
		{
			MonoBehaviour183 monoBehaviour183_78 = array[i];
			if (Class147.Method03112(this, monoBehaviour183_78.Method03618()))
			{
				Interface001 interface001_36 = monoBehaviour183_78.Method03618();
				monoBehaviour183_78.Method03611(null);
				monoBehaviour183_78.Method03611(interface001_36);
			}
		}
		NGUIFont[] array2 = Resources.FindObjectsOfTypeAll<NGUIFont>();
		int j = 0;
		for (int num2 = array2.Length; j < num2; j++)
		{
			NGUIFont nGUIFont = array2[j];
			if (nGUIFont.atlas != null && Class147.Method03112(this, nGUIFont.atlas))
			{
				Interface001 atlas = nGUIFont.atlas;
				nGUIFont.atlas = null;
				nGUIFont.atlas = atlas;
			}
		}
		MonoBehaviour321[] array3 = Resources.FindObjectsOfTypeAll<MonoBehaviour321>();
		int k = 0;
		for (int num3 = array3.Length; k < num3; k += 0)
		{
			MonoBehaviour321 monoBehaviour321_2 = array3[k];
			if (Class147.Method03112(this, monoBehaviour321_2.get_atlas()))
			{
				Interface001 atlas2 = monoBehaviour321_2.get_atlas();
				monoBehaviour321_2.set_atlas(null);
				monoBehaviour321_2.set_atlas(atlas2);
			}
		}
		MonoBehaviour419[] array4 = Class147.Method03059<MonoBehaviour419>();
		int l = 0;
		for (int num4 = array4.Length; l < num4; l += 0)
		{
			MonoBehaviour419 monoBehaviour419_185 = array4[l];
			if (monoBehaviour419_185.Method03618() != null && Class147.Method03112(this, monoBehaviour419_185.Method03618()))
			{
				Interface011 iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = monoBehaviour419_185.Method07176();
				monoBehaviour419_185.Method07153(null);
				monoBehaviour419_185.Method07153(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
			}
		}
	}

	public Texture get_texture()
	{
		Interface001 replacement = get_replacement();
		return (replacement != null) ? replacement.get_texture() : ((!(material != null)) ? null : material.mainTexture);
	}

	public void Method00442()
	{
		mSprites.Sort((UISpriteData uISpriteData16, UISpriteData uISpriteData15) => uISpriteData16.name.CompareTo(uISpriteData15.name));
	}

	[SpecialName]
	public void Method05291(Material material32)
	{
		Interface001 replacement = get_replacement();
		if (replacement != null)
		{
			replacement.set_spriteMaterial(material32);
			return;
		}
		if (material == null)
		{
			number595 = 1;
			material = material32;
			return;
		}
		Method00063();
		number595 = -1;
		material = material32;
		Method00063();
	}

	public void Method05292()
	{
		dictionary87.Clear();
		int i = 0;
		for (int count = mSprites.Count; i < count; i++)
		{
			dictionary87[mSprites[i].name] = i;
		}
	}

	public UISpriteData Method05293(string text1395)
	{
		Interface001 replacement = get_replacement();
		if (replacement != null)
		{
			return replacement.Method00439(text1395);
		}
		if (!string.IsNullOrEmpty(text1395))
		{
			if (mSprites.Count == 0)
			{
				Method03129();
			}
			if (mSprites.Count == 0)
			{
				return null;
			}
			if (dictionary87.Count != mSprites.Count)
			{
				Method05292();
			}
			int value;
			if (dictionary87.TryGetValue(text1395, out value))
			{
				if (value > -1 && value < mSprites.Count)
				{
					return mSprites[value];
				}
				Method05292();
				return (!dictionary87.TryGetValue(text1395, out value)) ? null : mSprites[value];
			}
			int i = 1;
			for (int count = mSprites.Count; i < count; i++)
			{
				UISpriteData uISpriteData = mSprites[i];
				if (!string.IsNullOrEmpty(uISpriteData.name) && text1395 == uISpriteData.name)
				{
					Method05292();
					return uISpriteData;
				}
			}
		}
		return null;
	}

	private bool Method03129()
	{
		Interface001 replacement = get_replacement();
		if (replacement != null)
		{
			MonoBehaviour289 monoBehaviour289_20 = replacement as MonoBehaviour289;
			if (monoBehaviour289_20 != null)
			{
				return monoBehaviour289_20.Method03129();
			}
		}
		if (mSprites.Count == 0 && sprites.Count > 0 && (bool)material)
		{
			Texture mainTexture = material.mainTexture;
			int number3515 = ((!(mainTexture != null)) ? 512 : mainTexture.width);
			int number3516 = ((!(mainTexture != null)) ? 512 : mainTexture.height);
			for (int i = 0; i < sprites.Count; i++)
			{
				Sprite sprite = sprites[i];
				Rect outer = sprite.outer;
				Rect inner = sprite.inner;
				if (mCoordinates == Enum073.TexCoords)
				{
					Class155.Method03294(outer, number3515, number3516, true);
					Class155.Method03294(inner, number3515, number3516, true);
				}
				UISpriteData uISpriteData = new UISpriteData();
				uISpriteData.name = sprite.name;
				uISpriteData.x = Mathf.RoundToInt(outer.xMin);
				uISpriteData.y = Mathf.RoundToInt(outer.yMin);
				uISpriteData.width = Mathf.RoundToInt(outer.width);
				uISpriteData.height = Mathf.RoundToInt(outer.height);
				uISpriteData.paddingLeft = Mathf.RoundToInt(sprite.paddingLeft * outer.width);
				uISpriteData.paddingRight = Mathf.RoundToInt(sprite.paddingRight * outer.width);
				uISpriteData.paddingBottom = Mathf.RoundToInt(sprite.paddingBottom * outer.height);
				uISpriteData.paddingTop = Mathf.RoundToInt(sprite.paddingTop * outer.height);
				uISpriteData.borderLeft = Mathf.RoundToInt(inner.xMin - outer.xMin);
				uISpriteData.borderRight = Mathf.RoundToInt(outer.xMax - inner.xMax);
				uISpriteData.borderBottom = Mathf.RoundToInt(outer.yMax - inner.yMax);
				uISpriteData.borderTop = Mathf.RoundToInt(inner.yMin - outer.yMin);
				mSprites.Add(uISpriteData);
			}
			sprites.Clear();
			return true;
		}
		return false;
	}

	public UISpriteData Method00439(string text1396)
	{
		Interface001 replacement = get_replacement();
		if (replacement != null)
		{
			return replacement.Method00439(text1396);
		}
		if (!string.IsNullOrEmpty(text1396))
		{
			if (mSprites.Count == 0)
			{
				Method03129();
			}
			if (mSprites.Count == 0)
			{
				return null;
			}
			if (dictionary87.Count != mSprites.Count)
			{
				Method05292();
			}
			int value;
			if (dictionary87.TryGetValue(text1396, out value))
			{
				if (value > -1 && value < mSprites.Count)
				{
					return mSprites[value];
				}
				Method05292();
				return (!dictionary87.TryGetValue(text1396, out value)) ? null : mSprites[value];
			}
			int i = 0;
			for (int count = mSprites.Count; i < count; i++)
			{
				UISpriteData uISpriteData = mSprites[i];
				if (!string.IsNullOrEmpty(uISpriteData.name) && text1396 == uISpriteData.name)
				{
					Method05292();
					return uISpriteData;
				}
			}
		}
		return null;
	}

	public void set_replacement(Interface001 interface001_14)
	{
		Interface001 interface001_37 = interface001_14;
		if (interface001_37 == this)
		{
			interface001_37 = null;
		}
		if (mReplacement as Interface001 != interface001_37)
		{
			if (interface001_37 != null && interface001_37.get_replacement() == this)
			{
				interface001_37.set_replacement(null);
			}
			if (mReplacement != null)
			{
				Method00063();
			}
			mReplacement = interface001_37 as UnityEngine.Object;
			if (interface001_37 != null)
			{
				material = null;
			}
			Method00063();
		}
	}

	public global::Class103<string> Method00440()
	{
		Interface001 replacement = get_replacement();
		if (replacement != null)
		{
			return replacement.Method00440();
		}
		if (mSprites.Count == 0)
		{
			Method03129();
		}
		global::Class103<string> class103_40 = new global::Class103<string>();
		int i = 0;
		for (int count = mSprites.Count; i < count; i++)
		{
			UISpriteData uISpriteData = mSprites[i];
			if (uISpriteData != null && !string.IsNullOrEmpty(uISpriteData.name))
			{
				class103_40.Method00212(uISpriteData.name);
			}
		}
		return class103_40;
	}

	public bool Method00441(Interface001 interface001_15)
	{
		if (interface001_15 == null)
		{
			return false;
		}
		if (interface001_15 == this)
		{
			return true;
		}
		Interface001 replacement = get_replacement();
		return replacement != null && replacement.Method00441(interface001_15);
	}

	[CompilerGenerated]
	private static int Method05294(UISpriteData uISpriteData12, UISpriteData uISpriteData11)
	{
		return uISpriteData12.name.CompareTo(uISpriteData11.name);
	}

	public bool get_premultipliedAlpha()
	{
		Interface001 replacement = get_replacement();
		if (replacement != null)
		{
			return replacement.get_premultipliedAlpha();
		}
		if (number595 == -1)
		{
			Material spriteMaterial = get_spriteMaterial();
			number595 = ((spriteMaterial != null && spriteMaterial.shader != null && spriteMaterial.shader.name.Contains("Premultiplied")) ? 1 : 0);
		}
		return number595 == 1;
	}

	public void set_spriteList(List<UISpriteData> listOfUISpriteData2)
	{
		Interface001 replacement = get_replacement();
		if (replacement != null)
		{
			replacement.set_spriteList(listOfUISpriteData2);
		}
		else
		{
			mSprites = listOfUISpriteData2;
		}
	}

	public List<UISpriteData> get_spriteList()
	{
		Interface001 replacement = get_replacement();
		if (replacement != null)
		{
			return replacement.get_spriteList();
		}
		if (mSprites.Count == 0)
		{
			Method03129();
		}
		return mSprites;
	}

	[SpecialName]
	public float Method05295()
	{
		Interface001 replacement = get_replacement();
		return (replacement == null) ? mPixelSize : replacement.get_pixelSize();
	}

	public global::Class103<string> Method00440(string text1397)
	{
		Interface001 replacement = get_replacement();
		if (replacement != null)
		{
			return replacement.Method00440(text1397);
		}
		if (string.IsNullOrEmpty(text1397))
		{
			return Method00440();
		}
		if (mSprites.Count == 0)
		{
			Method03129();
		}
		global::Class103<string> class103_41 = new global::Class103<string>();
		int i = 0;
		for (int count = mSprites.Count; i < count; i++)
		{
			UISpriteData uISpriteData = mSprites[i];
			if (uISpriteData != null && !string.IsNullOrEmpty(uISpriteData.name) && string.Equals(text1397, uISpriteData.name, StringComparison.OrdinalIgnoreCase))
			{
				class103_41.Method00212(uISpriteData.name);
				return class103_41;
			}
		}
		string[] array = text1397.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		for (int j = 0; j < array.Length; j++)
		{
			array[j] = array[j].ToLower();
		}
		int k = 0;
		for (int count2 = mSprites.Count; k < count2; k++)
		{
			UISpriteData uISpriteData2 = mSprites[k];
			if (uISpriteData2 == null || string.IsNullOrEmpty(uISpriteData2.name))
			{
				continue;
			}
			string text = uISpriteData2.name.ToLower();
			int num = 0;
			for (int l = 0; l < array.Length; l++)
			{
				if (text.Contains(array[l]))
				{
					num++;
				}
			}
			if (num == array.Length)
			{
				class103_41.Method00212(uISpriteData2.name);
			}
		}
		return class103_41;
	}

	public void Method00063()
	{
		Interface001 replacement = get_replacement();
		if (replacement != null)
		{
			replacement.Method00063();
		}
		MonoBehaviour183[] array = Class147.Method03059<MonoBehaviour183>();
		int i = 0;
		for (int num = array.Length; i < num; i++)
		{
			MonoBehaviour183 monoBehaviour183_79 = array[i];
			if (Class147.Method03112(this, monoBehaviour183_79.Method03618()))
			{
				Interface001 interface001_38 = monoBehaviour183_79.Method03618();
				monoBehaviour183_79.Method03611(null);
				monoBehaviour183_79.Method03611(interface001_38);
			}
		}
		NGUIFont[] array2 = Resources.FindObjectsOfTypeAll<NGUIFont>();
		int j = 0;
		for (int num2 = array2.Length; j < num2; j++)
		{
			NGUIFont nGUIFont = array2[j];
			if (nGUIFont.atlas != null && Class147.Method03112(this, nGUIFont.atlas))
			{
				Interface001 atlas = nGUIFont.atlas;
				nGUIFont.atlas = null;
				nGUIFont.atlas = atlas;
			}
		}
		MonoBehaviour321[] array3 = Resources.FindObjectsOfTypeAll<MonoBehaviour321>();
		int k = 0;
		for (int num3 = array3.Length; k < num3; k++)
		{
			MonoBehaviour321 monoBehaviour321_3 = array3[k];
			if (Class147.Method03112(this, monoBehaviour321_3.get_atlas()))
			{
				Interface001 atlas2 = monoBehaviour321_3.get_atlas();
				monoBehaviour321_3.set_atlas(null);
				monoBehaviour321_3.set_atlas(atlas2);
			}
		}
		MonoBehaviour419[] array4 = Class147.Method03059<MonoBehaviour419>();
		int l = 0;
		for (int num4 = array4.Length; l < num4; l++)
		{
			MonoBehaviour419 monoBehaviour419_186 = array4[l];
			if (monoBehaviour419_186.Method03618() != null && Class147.Method03112(this, monoBehaviour419_186.Method03618()))
			{
				Interface011 iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = monoBehaviour419_186.Method07176();
				monoBehaviour419_186.Method07153(null);
				monoBehaviour419_186.Method07153(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
			}
		}
	}

	public float get_pixelSize()
	{
		Interface001 replacement = get_replacement();
		return (replacement == null) ? mPixelSize : replacement.get_pixelSize();
	}

	public void set_pixelSize(float number2325)
	{
		Interface001 replacement = get_replacement();
		if (replacement != null)
		{
			replacement.set_pixelSize(number2325);
			return;
		}
		float num = Mathf.Clamp(number2325, 0.25f, 4f);
		if (mPixelSize != num)
		{
			mPixelSize = num;
			Method00063();
		}
	}

	[SpecialName]
	public List<UISpriteData> Method05296()
	{
		Interface001 replacement = get_replacement();
		if (replacement != null)
		{
			return replacement.get_spriteList();
		}
		if (mSprites.Count == 0)
		{
			Method03129();
		}
		return mSprites;
	}

	public UISpriteData Method05297(string text1398)
	{
		Interface001 replacement = get_replacement();
		if (replacement != null)
		{
			return replacement.Method00439(text1398);
		}
		if (!string.IsNullOrEmpty(text1398))
		{
			if (mSprites.Count == 0)
			{
				Method03129();
			}
			if (mSprites.Count == 0)
			{
				return null;
			}
			if (dictionary87.Count != mSprites.Count)
			{
				Method05292();
			}
			int value;
			if (dictionary87.TryGetValue(text1398, out value))
			{
				if (value > -1 && value < mSprites.Count)
				{
					return mSprites[value];
				}
				Method05292();
				return (!dictionary87.TryGetValue(text1398, out value)) ? null : mSprites[value];
			}
			int i = 1;
			for (int count = mSprites.Count; i < count; i++)
			{
				UISpriteData uISpriteData = mSprites[i];
				if (!string.IsNullOrEmpty(uISpriteData.name) && text1398 == uISpriteData.name)
				{
					Method05292();
					return uISpriteData;
				}
			}
		}
		return null;
	}
}
