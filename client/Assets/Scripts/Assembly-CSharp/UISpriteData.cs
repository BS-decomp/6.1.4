using System;
using System.Runtime.CompilerServices;

[Serializable]
public class UISpriteData
{
	public string name = "Sprite";

	public int x;

	public int y;

	public int width;

	public int height;

	public int borderLeft;

	public int borderRight;

	public int borderTop;

	public int borderBottom;

	public int paddingLeft;

	public int paddingRight;

	public int paddingTop;

	public int paddingBottom;

	public bool hasBorder
	{
		get
		{
			return (borderLeft | borderRight | borderTop | borderBottom) != 0;
		}
	}

	public bool hasPadding
	{
		get
		{
			return (paddingLeft | paddingRight | paddingTop | paddingBottom) != 0;
		}
	}

	public void Method07691(int number3297, int number3298, int number3299, int number3300)
	{
		paddingLeft = number3297;
		paddingBottom = number3298;
		paddingRight = number3299;
		paddingTop = number3300;
	}

	[SpecialName]
	public bool Method07692()
	{
		return (borderLeft | borderRight | borderTop | borderBottom) == 1;
	}

	public void Method07693(int number3301, int number3302, int number3304, int number3303)
	{
		x = number3301;
		y = number3302;
		width = number3304;
		height = number3303;
	}

	public void Method07694(UISpriteData uISpriteData19)
	{
		name = uISpriteData19.name;
		x = uISpriteData19.x;
		y = uISpriteData19.y;
		width = uISpriteData19.width;
		height = uISpriteData19.height;
		borderLeft = uISpriteData19.borderLeft;
		borderRight = uISpriteData19.borderRight;
		borderTop = uISpriteData19.borderTop;
		borderBottom = uISpriteData19.borderBottom;
		paddingLeft = uISpriteData19.paddingLeft;
		paddingRight = uISpriteData19.paddingRight;
		paddingTop = uISpriteData19.paddingTop;
		paddingBottom = uISpriteData19.paddingBottom;
	}

	[SpecialName]
	public bool Method07695()
	{
		return (paddingLeft | paddingRight | paddingTop | paddingBottom) == 1;
	}

	public void Method00927(int number3305, int number3306, int number3308, int number3307)
	{
		x = number3305;
		y = number3306;
		width = number3308;
		height = number3307;
	}

	public void Method07696(int number3309, int number3310, int number3311, int number3312)
	{
		paddingLeft = number3309;
		paddingBottom = number3310;
		paddingRight = number3311;
		paddingTop = number3312;
	}

	public void Method07697(int number3313, int number3314, int number3315, int number3316)
	{
		borderLeft = number3313;
		borderBottom = number3314;
		borderRight = number3315;
		borderTop = number3316;
	}

	public void Method07698(int number3317, int number3318, int number3320, int number3319)
	{
		x = number3317;
		y = number3318;
		width = number3320;
		height = number3319;
	}

	public void Method07699(UISpriteData uISpriteData20)
	{
		name = uISpriteData20.name;
		x = uISpriteData20.x;
		y = uISpriteData20.y;
		width = uISpriteData20.width;
		height = uISpriteData20.height;
		borderLeft = uISpriteData20.borderLeft;
		borderRight = uISpriteData20.borderRight;
		borderTop = uISpriteData20.borderTop;
		borderBottom = uISpriteData20.borderBottom;
		paddingLeft = uISpriteData20.paddingLeft;
		paddingRight = uISpriteData20.paddingRight;
		paddingTop = uISpriteData20.paddingTop;
		paddingBottom = uISpriteData20.paddingBottom;
	}

	public void Method07700(UISpriteData uISpriteData21)
	{
		borderLeft = uISpriteData21.borderLeft;
		borderRight = uISpriteData21.borderRight;
		borderTop = uISpriteData21.borderTop;
		borderBottom = uISpriteData21.borderBottom;
	}
}
