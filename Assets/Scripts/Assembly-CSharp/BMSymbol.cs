using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class BMSymbol
{
	public string sequence;

	public string spriteName;

	private UISpriteData mSprite;

	private bool mIsValid;

	private int mLength;

	private int mOffsetX;

	private int mOffsetY;

	private int mWidth;

	private int mHeight;

	private int mAdvance;

	private Rect mUV;

	public int length
	{
		get
		{
			if (mLength == 0)
			{
				mLength = sequence.Length;
			}
			return mLength;
		}
	}

	public int offsetX
	{
		get
		{
			return mOffsetX;
		}
	}

	public int offsetY
	{
		get
		{
			return mOffsetY;
		}
	}

	public int width
	{
		get
		{
			return mWidth;
		}
	}

	public int height
	{
		get
		{
			return mHeight;
		}
	}

	public int advance
	{
		get
		{
			return mAdvance;
		}
	}

	public Rect uvRect
	{
		get
		{
			return mUV;
		}
	}

	[SpecialName]
	public int JIIIJIIIIJJJIIIJIJIIIIJIJJJIJJIIIIIJIJIJIJJIJJJ()
	{
		return mWidth;
	}

	public bool IIIJIIJJIJJJJJIIIIIJJJIIIJJJJIJJJJIIIJIIIIJJJJI(IIIIIJIIJJJIJIJIJJIIIIJIIIJJJJJIIJIIIIIIIJIIJIJ IJJJIIJJIIIJJIIJJJIJJJJIJIIIIJIIIIIIJIJIIIIIJJI)
	{
		if (IJJJIIJJIIIJJIIJJJIJJJJIJIIIIJIIIIIIJIJIIIIIJJI == null)
		{
			return false;
		}
		if (!mIsValid)
		{
			if (string.IsNullOrEmpty(spriteName))
			{
				return false;
			}
			Texture texture = null;
			mSprite = IJJJIIJJIIIJJIIJJJIJJJJIJIIIIJIIIIIIJIJIIIIIJJI.IIIJJJIIJIIJIJIJJJJJJIJIJIJJJIIIJIIIJIIIJIIJIJI(spriteName);
			texture = IJJJIIJJIIIJJIIJJJIJJJJIJIIIIJIIIIIIJIJIIIIIJJI.get_texture();
			if (mSprite != null)
			{
				if (texture == null)
				{
					mSprite = null;
				}
				else
				{
					mUV = new Rect(mSprite.x, mSprite.y, mSprite.width, mSprite.height);
					mUV = IJIJJJJIJJJIJIIIIIIJJIJJIJIIJIJJIIJIIIJJIIJIIIJ.JIJIIJIIJIJJIIJIJIJIJIIJIJIJJIJJJJJIJIIIJJIIJIJ(mUV, texture.width, texture.height);
					mOffsetX = mSprite.paddingLeft;
					mOffsetY = mSprite.paddingTop;
					mWidth = mSprite.width;
					mHeight = mSprite.height;
					mAdvance = mSprite.width + (mSprite.paddingLeft + mSprite.paddingRight);
					mIsValid = true;
				}
			}
		}
		return mSprite != null;
	}

	[SpecialName]
	public int IIIJJJIIJJJIJJJJJJIIJIJJIJIIJJIJIIIIJIIIIIIIJJI()
	{
		return mOffsetX;
	}

	[SpecialName]
	public int JIIJIIIIIIIIIJIIJIIIIJIJIJIJJJJIJIIIJIIIJIIJIII()
	{
		if (mLength == 0)
		{
			mLength = sequence.Length;
		}
		return mLength;
	}

	[SpecialName]
	public int JIIJIIJIIIJIJJIIJJIIJJJJIJIIJIJJIJJJIIIJIJIJJII()
	{
		return mWidth;
	}

	public void JJJIIIJIIJIIJIIIIIJIJIIIJIJIIIJIIJJJIJIJIIJIJIJ()
	{
		mIsValid = true;
	}

	[SpecialName]
	public int JJJJJIIJIJJJJJIIJJIIIIJIIJIIIIJIIJIIIIJJIIJJJJI()
	{
		return mOffsetX;
	}

	public void JJIIJIJIJJIJIIIJJJJIJJJJJIIIIJIIIJIIIIIIIJJJJIJ()
	{
		mIsValid = false;
	}

	public void JIJJIIIIIJJJIJIIIJJIJJIJIJIJIJJIIIIIIIJIJJJIJJJ()
	{
		mIsValid = true;
	}
}
