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
	public int IJIIIIJIIIIIJIJIJIJJJIIIIIIJIIJIIJJIIJIJJIIIIJI()
	{
		return mSize;
	}

	public void JJJJJJJIJJIJIIIJJIJIIJJJJJIIJJJIIJJJIJJIJJIJJJI()
	{
		mDict.Clear();
		mSaved.Clear();
	}

	public BMGlyph JIIJIJJIJJJIJIJJJIJJJJJIJIJJIJIIJIIJIIIJIJJJJJI(int JJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ)
	{
		return JIJJJIIIJJJIIIJJIJJJJJIIIIIIIJJJJIIIIJJJJIIIJJJ(JJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ, false);
	}

	[SpecialName]
	public void JIIJIIJJJJJJJIIJJIJIIIIIIIJIJJIJJIIJIIJIIIJIIJJ(string IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI)
	{
		mSpriteName = IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI;
	}

	public BMGlyph JIJJJIIIJJJIIIJJIJJJJJIIIIIIIJJJJIIIIJJJJIIIJJJ(int JJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ, bool IIJJJIJJJIIIJIJJIIJJJIJIJJJIJIIIIIJIJJIIJIIIIJI)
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
		if (!mDict.TryGetValue(JJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ, out value) && IIJJJIJJJIIIJIJJIIJJJIJIJJJIJIIIIIJIJJIIJIIIIJI)
		{
			value = new BMGlyph();
			value.index = JJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ;
			mSaved.Add(value);
			mDict.Add(JJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ, value);
		}
		return value;
	}

	public void IIIJIJIJIIJJIIJIIIIIIIIJIIJJJJIIIIJJJIJIJIJJJIJ(int JJIIIIJJIJIIIIIJJJJIIIIJIIJJIIJIIIJJIJJIJJIIJJI, int JJJJIIIJIIJJJJJJJIJIIIJIJJJJIIIJJJJIIIIJIJJIJIJ, int IIIJJIJJJJIJJIJJJIIIJIJIJIIJJJIIIIJJIJIJIIJJJII, int IJJJJIIJIJJJIJIJJJJJIJJIJJJJJJIJJIIIJJJIJJJIIII)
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
				bMGlyph.IIIJIJIJIIJJIIJIIIIIIIIJIIJJJJIIIIJJJIJIJIJJJIJ(JJIIIIJJIJIIIIIJJJJIIIIJIIJJIIJIIIJJIJJIJJIIJJI, JJJJIIIJIIJJJJJJJIJIIIJIJJJJIIIJJJJIIIIJIJJIJIJ, IIIJJIJJJJIJJIJJJIIIJIJIJIIJJJIIIIJJIJIJIIJJJII, IJJJJIIJIJJJIJIJJJJJIJJIJJJJJJIJJIIIJJJIJJJIIII);
			}
		}
	}

	public BMGlyph JIJJJIIIJJJIIIJJIJJJJJIIIIIIIJJJJIIIIJJJJIIIJJJ(int JJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ)
	{
		return JIJJJIIIJJJIIIJJIJJJJJIIIIIIIJJJJIIIIJJJJIIIJJJ(JJJJIIIJIIIIIJIIIIJJIJIIJJIIIJJJIIJJJJJJJJJIIJJ, false);
	}

	[SpecialName]
	public void IJIIIIIJJIJJIIJJJJIJJIJJJIJJIJIJIIJJJIIJJJIJJII(string IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI)
	{
		mSpriteName = IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI;
	}

	[SpecialName]
	public void JJIIJJIIJJJJJJIIJIIJJJIJIJJIJJIIIJJJIIJJIIJIIII(int IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI)
	{
		mBase = IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI;
	}
}
