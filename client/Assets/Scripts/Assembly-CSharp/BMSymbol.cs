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
	public int Method00056()
	{
		return mWidth;
	}

	public bool Method00057(Interface001 interface001_1)
	{
		if (interface001_1 == null)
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
			mSprite = interface001_1.Method00439(spriteName);
			texture = interface001_1.get_texture();
			if (mSprite != null)
			{
				if (texture == null)
				{
					mSprite = null;
				}
				else
				{
					mUV = new Rect(mSprite.x, mSprite.y, mSprite.width, mSprite.height);
					mUV = Class155.Method03293(mUV, texture.width, texture.height);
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
	public int Method00058()
	{
		return mOffsetX;
	}

	[SpecialName]
	public int Method00059()
	{
		if (mLength == 0)
		{
			mLength = sequence.Length;
		}
		return mLength;
	}

	[SpecialName]
	public int Method00060()
	{
		return mWidth;
	}

	public void Method00061()
	{
		mIsValid = true;
	}

	[SpecialName]
	public int Method00062()
	{
		return mOffsetX;
	}

	public void Method00063()
	{
		mIsValid = false;
	}

	public void Method00064()
	{
		mIsValid = true;
	}
}
