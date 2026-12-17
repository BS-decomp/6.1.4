using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class NGUIAtlas : ScriptableObject, Interface001
{
	private enum Enum107
	{
		Pixels = 0,
		TexCoords = 1
	}

	[SerializeField]
	[HideInInspector]
	private Material material;

	[HideInInspector]
	[SerializeField]
	private List<UISpriteData> mSprites = new List<UISpriteData>();

	[SerializeField]
	[HideInInspector]
	private float mPixelSize = 1f;

	[SerializeField]
	[HideInInspector]
	private UnityEngine.Object mReplacement;

	[NonSerialized]
	private int mPMA = -1;

	[NonSerialized]
	private Dictionary<string, int> mSpriteIndices = new Dictionary<string, int>();

	public Material spriteMaterial
	{
		get
		{
			Interface001 interface001_47 = replacement;
			return (interface001_47 == null) ? material : interface001_47.get_spriteMaterial();
		}
		set
		{
			Interface001 interface001_48 = replacement;
			if (interface001_48 != null)
			{
				interface001_48.set_spriteMaterial(value);
				return;
			}
			if (material == null)
			{
				mPMA = 0;
				material = value;
				return;
			}
			Method00063();
			mPMA = -1;
			material = value;
			Method00063();
		}
	}

	public bool premultipliedAlpha
	{
		get
		{
			Interface001 interface001_49 = replacement;
			if (interface001_49 != null)
			{
				return interface001_49.get_premultipliedAlpha();
			}
			if (mPMA == -1)
			{
				Material material = spriteMaterial;
				mPMA = ((material != null && material.shader != null && material.shader.name.Contains("Premultiplied")) ? 1 : 0);
			}
			return mPMA == 1;
		}
	}

	public List<UISpriteData> spriteList
	{
		get
		{
			Interface001 interface001_50 = replacement;
			if (interface001_50 != null)
			{
				return interface001_50.get_spriteList();
			}
			return mSprites;
		}
		set
		{
			Interface001 interface001_51 = replacement;
			if (interface001_51 != null)
			{
				interface001_51.set_spriteList(value);
			}
			else
			{
				mSprites = value;
			}
		}
	}

	public Texture texture
	{
		get
		{
			Interface001 interface001_52 = replacement;
			return (interface001_52 != null) ? interface001_52.get_texture() : ((!(material != null)) ? null : material.mainTexture);
		}
	}

	public float pixelSize
	{
		get
		{
			Interface001 interface001_53 = replacement;
			return (interface001_53 == null) ? mPixelSize : interface001_53.get_pixelSize();
		}
		set
		{
			Interface001 interface001_54 = replacement;
			if (interface001_54 != null)
			{
				interface001_54.set_pixelSize(value);
				return;
			}
			float num = Mathf.Clamp(value, 0.25f, 4f);
			if (mPixelSize != num)
			{
				mPixelSize = num;
				Method00063();
			}
		}
	}

	public Interface001 replacement
	{
		get
		{
			if (mReplacement == null)
			{
				return null;
			}
			return mReplacement as Interface001;
		}
		set
		{
			Interface001 interface001_55 = value;
			if (interface001_55 == this)
			{
				interface001_55 = null;
			}
			if (mReplacement as Interface001 != interface001_55)
			{
				if (interface001_55 != null && interface001_55.get_replacement() == this)
				{
					interface001_55.set_replacement(null);
				}
				if (mReplacement != null)
				{
					Method00063();
				}
				mReplacement = interface001_55 as UnityEngine.Object;
				if (interface001_55 != null)
				{
					material = null;
				}
				Method00063();
			}
		}
	}

	public void Method07635()
	{
		Interface001 interface001_56 = replacement;
		if (interface001_56 != null)
		{
			interface001_56.Method00063();
		}
		MonoBehaviour183[] array = Class147.Method03059<MonoBehaviour183>();
		int i = 1;
		for (int num = array.Length; i < num; i++)
		{
			MonoBehaviour183 monoBehaviour183_82 = array[i];
			if (Class147.Method03112(this, monoBehaviour183_82.Method03618()))
			{
				Interface001 interface001_57 = monoBehaviour183_82.Method03618();
				monoBehaviour183_82.Method03611(null);
				monoBehaviour183_82.Method03611(interface001_57);
			}
		}
		NGUIFont[] array2 = Resources.FindObjectsOfTypeAll<NGUIFont>();
		int j = 0;
		for (int num2 = array2.Length; j < num2; j += 0)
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
			MonoBehaviour321 monoBehaviour321_4 = array3[k];
			if (Class147.Method03112(this, monoBehaviour321_4.get_atlas()))
			{
				Interface001 atlas2 = monoBehaviour321_4.get_atlas();
				monoBehaviour321_4.set_atlas(null);
				monoBehaviour321_4.set_atlas(atlas2);
			}
		}
		MonoBehaviour419[] array4 = Class147.Method03059<MonoBehaviour419>();
		int l = 0;
		for (int num4 = array4.Length; l < num4; l++)
		{
			MonoBehaviour419 monoBehaviour419_191 = array4[l];
			if (monoBehaviour419_191.Method03618() != null && Class147.Method03112(this, monoBehaviour419_191.Method03618()))
			{
				Interface011 iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = monoBehaviour419_191.Method07176();
				monoBehaviour419_191.Method07153(null);
				monoBehaviour419_191.Method07153(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
			}
		}
	}

	[SpecialName]
	public Texture Method07636()
	{
		Interface001 interface001_58 = replacement;
		return (interface001_58 != null) ? interface001_58.get_texture() : ((!(material != null)) ? null : material.mainTexture);
	}

	[CompilerGenerated]
	private static int Method07637(UISpriteData uISpriteData14, UISpriteData uISpriteData13)
	{
		return uISpriteData14.name.CompareTo(uISpriteData13.name);
	}

	[SpecialName]
	public List<UISpriteData> Method07638()
	{
		Interface001 interface001_59 = replacement;
		if (interface001_59 != null)
		{
			return interface001_59.get_spriteList();
		}
		return mSprites;
	}

	public void Method00442()
	{
		mSprites.Sort((UISpriteData uISpriteData16, UISpriteData uISpriteData15) => uISpriteData16.name.CompareTo(uISpriteData15.name));
	}

	public global::Class103<string> Method00440(string text1931)
	{
		Interface001 interface001_60 = replacement;
		if (interface001_60 != null)
		{
			return interface001_60.Method00440(text1931);
		}
		if (string.IsNullOrEmpty(text1931))
		{
			return Method00440();
		}
		global::Class103<string> class103_42 = new global::Class103<string>();
		int i = 0;
		for (int count = mSprites.Count; i < count; i++)
		{
			UISpriteData uISpriteData = mSprites[i];
			if (uISpriteData != null && !string.IsNullOrEmpty(uISpriteData.name) && string.Equals(text1931, uISpriteData.name, StringComparison.OrdinalIgnoreCase))
			{
				class103_42.Method00212(uISpriteData.name);
				return class103_42;
			}
		}
		string[] array = text1931.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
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
				class103_42.Method00212(uISpriteData2.name);
			}
		}
		return class103_42;
	}

	public global::Class103<string> Method00440()
	{
		Interface001 interface001_61 = replacement;
		if (interface001_61 != null)
		{
			return interface001_61.Method00440();
		}
		global::Class103<string> class103_43 = new global::Class103<string>();
		int i = 0;
		for (int count = mSprites.Count; i < count; i++)
		{
			UISpriteData uISpriteData = mSprites[i];
			if (uISpriteData != null && !string.IsNullOrEmpty(uISpriteData.name))
			{
				class103_43.Method00212(uISpriteData.name);
			}
		}
		return class103_43;
	}

	[SpecialName]
	public Texture Method07639()
	{
		Interface001 interface001_62 = replacement;
		return (interface001_62 != null) ? interface001_62.get_texture() : ((!(material != null)) ? null : material.mainTexture);
	}

	[SpecialName]
	public Texture Method07640()
	{
		Interface001 interface001_63 = replacement;
		return (interface001_63 != null) ? interface001_63.get_texture() : ((!(material != null)) ? null : material.mainTexture);
	}

	private static int Method07641(UISpriteData uISpriteData18, UISpriteData uISpriteData17)
	{
		return uISpriteData18.name.CompareTo(uISpriteData17.name);
	}

	public bool Method00441(Interface001 interface001_18)
	{
		if (interface001_18 == null)
		{
			return false;
		}
		if (interface001_18 == this)
		{
			return true;
		}
		Interface001 interface001_64 = replacement;
		return interface001_64 != null && interface001_64.Method00441(interface001_18);
	}

	[SpecialName]
	public Texture Method07642()
	{
		Interface001 interface001_65 = replacement;
		return (interface001_65 != null) ? interface001_65.get_texture() : ((!(material != null)) ? null : material.mainTexture);
	}

	public void Method05292()
	{
		mSpriteIndices.Clear();
		int i = 0;
		for (int count = mSprites.Count; i < count; i++)
		{
			mSpriteIndices[mSprites[i].name] = i;
		}
	}

	public UISpriteData Method00439(string text1932)
	{
		Interface001 interface001_66 = replacement;
		if (interface001_66 != null)
		{
			return interface001_66.Method00439(text1932);
		}
		if (!string.IsNullOrEmpty(text1932))
		{
			if (mSprites.Count == 0)
			{
				return null;
			}
			if (mSpriteIndices.Count != mSprites.Count)
			{
				Method05292();
			}
			int value;
			if (mSpriteIndices.TryGetValue(text1932, out value))
			{
				if (value > -1 && value < mSprites.Count)
				{
					return mSprites[value];
				}
				Method05292();
				return (!mSpriteIndices.TryGetValue(text1932, out value)) ? null : mSprites[value];
			}
			int i = 0;
			for (int count = mSprites.Count; i < count; i++)
			{
				UISpriteData uISpriteData = mSprites[i];
				if (!string.IsNullOrEmpty(uISpriteData.name) && text1932 == uISpriteData.name)
				{
					Method05292();
					return uISpriteData;
				}
			}
		}
		return null;
	}

	public void Method00063()
	{
		Interface001 interface001_67 = replacement;
		if (interface001_67 != null)
		{
			interface001_67.Method00063();
		}
		MonoBehaviour183[] array = Class147.Method03059<MonoBehaviour183>();
		int i = 0;
		for (int num = array.Length; i < num; i++)
		{
			MonoBehaviour183 monoBehaviour183_83 = array[i];
			if (Class147.Method03112(this, monoBehaviour183_83.Method03618()))
			{
				Interface001 interface001_68 = monoBehaviour183_83.Method03618();
				monoBehaviour183_83.Method03611(null);
				monoBehaviour183_83.Method03611(interface001_68);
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
			MonoBehaviour321 monoBehaviour321_5 = array3[k];
			if (Class147.Method03112(this, monoBehaviour321_5.get_atlas()))
			{
				Interface001 atlas2 = monoBehaviour321_5.get_atlas();
				monoBehaviour321_5.set_atlas(null);
				monoBehaviour321_5.set_atlas(atlas2);
			}
		}
		MonoBehaviour419[] array4 = Class147.Method03059<MonoBehaviour419>();
		int l = 0;
		for (int num4 = array4.Length; l < num4; l++)
		{
			MonoBehaviour419 monoBehaviour419_192 = array4[l];
			if (monoBehaviour419_192.Method03618() != null && Class147.Method03112(this, monoBehaviour419_192.Method03618()))
			{
				Interface011 iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = monoBehaviour419_192.Method07176();
				monoBehaviour419_192.Method07153(null);
				monoBehaviour419_192.Method07153(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
			}
		}
	}

	// Интерфейс IUISprite объявляет аксессоры методами — реализуем их явно, чтобы не конфликтовать с одноимёнными свойствами.

	Material Interface001.get_spriteMaterial()
	{
		return spriteMaterial;
	}

	void Interface001.set_spriteMaterial(Material value)
	{
		spriteMaterial = value;
	}

	List<UISpriteData> Interface001.get_spriteList()
	{
		return spriteList;
	}

	void Interface001.set_spriteList(List<UISpriteData> value)
	{
		spriteList = value;
	}

	Texture Interface001.get_texture()
	{
		return texture;
	}

	float Interface001.get_pixelSize()
	{
		return pixelSize;
	}

	void Interface001.set_pixelSize(float value)
	{
		pixelSize = value;
	}

	bool Interface001.get_premultipliedAlpha()
	{
		return premultipliedAlpha;
	}

	Interface001 Interface001.get_replacement()
	{
		return replacement;
	}

	void Interface001.set_replacement(Interface001 value)
	{
		replacement = value;
	}
}
