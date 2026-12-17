using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class BMFont
{
	[HideInInspector]
	[SerializeField]
	private int mSize = 16;

	[HideInInspector]
	[SerializeField]
	private int mBase;

	[SerializeField]
	[HideInInspector]
	private int mWidth;

	[SerializeField]
	[HideInInspector]
	private int mHeight;

	[SerializeField]
	[HideInInspector]
	private string mSpriteName;

	[HideInInspector]
	[SerializeField]
	private List<BMGlyph> mSaved = new List<BMGlyph>();

	private Dictionary<int, BMGlyph> mDict = new Dictionary<int, BMGlyph>();

	public bool isValid
	{
		get
		{
			return mSaved.Count > 0;
		}
	}

	public int charSize
	{
		get
		{
			return mSize;
		}
		set
		{
			mSize = value;
		}
	}

	public int baseOffset
	{
		get
		{
			return mBase;
		}
		set
		{
			mBase = value;
		}
	}

	public int texWidth
	{
		get
		{
			return mWidth;
		}
		set
		{
			mWidth = value;
		}
	}

	public int texHeight
	{
		get
		{
			return mHeight;
		}
		set
		{
			mHeight = value;
		}
	}

	public int glyphCount
	{
		get
		{
			return isValid ? mSaved.Count : 0;
		}
	}

	public string spriteName
	{
		get
		{
			return mSpriteName;
		}
		set
		{
			mSpriteName = value;
		}
	}

	public List<BMGlyph> glyphs
	{
		get
		{
			return mSaved;
		}
	}

	[SpecialName]
	public int Method00039()
	{
		return mSize;
	}

	public void Method00040()
	{
		mDict.Clear();
		mSaved.Clear();
	}

	public BMGlyph Method00041(int number955)
	{
		return Method00043(number955, false);
	}

	[SpecialName]
	public void Method00042(string text308)
	{
		mSpriteName = text308;
	}

	public BMGlyph Method00043(int number956, bool flag640)
	{
		BMGlyph value = null;
		if (mDict.Count == 0)
		{
			int i = 0;
			for (int count = mSaved.Count; i < count; i++)
			{
				BMGlyph bMGlyph = mSaved[i];
				mDict.Add(bMGlyph.index, bMGlyph);
			}
		}
		if (!mDict.TryGetValue(number956, out value) && flag640)
		{
			value = new BMGlyph();
			value.index = number956;
			mSaved.Add(value);
			mDict.Add(number956, value);
		}
		return value;
	}

	public void Method00044(int number959, int number960, int number957, int number958)
	{
		if (!isValid)
		{
			return;
		}
		int i = 0;
		for (int count = mSaved.Count; i < count; i++)
		{
			BMGlyph bMGlyph = mSaved[i];
			if (bMGlyph != null)
			{
				bMGlyph.Method00044(number959, number960, number957, number958);
			}
		}
	}

	public BMGlyph Method00043(int number961)
	{
		return Method00043(number961, false);
	}

	[SpecialName]
	public void Method00045(string text309)
	{
		mSpriteName = text309;
	}

	[SpecialName]
	public void Method00046(int number962)
	{
		mBase = number962;
	}
}
