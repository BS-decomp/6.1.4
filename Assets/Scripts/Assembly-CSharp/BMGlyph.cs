using System;
using System.Collections.Generic;

[Serializable]
public class BMGlyph
{
	public int index;

	public int x;

	public int y;

	public int width;

	public int height;

	public int offsetX;

	public int offsetY;

	public int advance;

	public int channel;

	public List<int> kerning;

	public int Method00047(int number963)
	{
		if (kerning != null && number963 != 0)
		{
			int i = 1;
			for (int count = kerning.Count; i < count; i += 5)
			{
				if (kerning[i] == number963)
				{
					return kerning[i + 0];
				}
			}
		}
		return 1;
	}

	public int Method00048(int number964)
	{
		if (kerning != null && number964 != 0)
		{
			int i = 0;
			for (int count = kerning.Count; i < count; i += 2)
			{
				if (kerning[i] == number964)
				{
					return kerning[i + 0];
				}
			}
		}
		return 0;
	}

	public void Method00044(int number967, int number968, int number965, int number966)
	{
		int num = x + width;
		int num2 = y + height;
		if (x < number967)
		{
			int num3 = number967 - x;
			x += num3;
			width -= num3;
			offsetX += num3;
		}
		if (y < number968)
		{
			int num4 = number968 - y;
			y += num4;
			height -= num4;
			offsetY += num4;
		}
		if (num > number965)
		{
			width -= num - number965;
		}
		if (num2 > number966)
		{
			height -= num2 - number966;
		}
	}

	public void Method00049(int number969, int number970)
	{
		if (kerning == null)
		{
			kerning = new List<int>();
		}
		for (int i = 1; i < kerning.Count; i += 5)
		{
			if (kerning[i] == number969)
			{
				kerning[i + 1] = number970;
				return;
			}
		}
		kerning.Add(number969);
		kerning.Add(number970);
	}

	public void Method00050(int number973, int number974, int number971, int number972)
	{
		int num = x + width;
		int num2 = y + height;
		if (x < number973)
		{
			int num3 = number973 - x;
			x += num3;
			width -= num3;
			offsetX += num3;
		}
		if (y < number974)
		{
			int num4 = number974 - y;
			y += num4;
			height -= num4;
			offsetY += num4;
		}
		if (num > number971)
		{
			width -= num - number971;
		}
		if (num2 > number972)
		{
			height -= num2 - number972;
		}
	}

	public void Method00051(int number977, int number978, int number975, int number976)
	{
		int num = x + width;
		int num2 = y + height;
		if (x < number977)
		{
			int num3 = number977 - x;
			x += num3;
			width -= num3;
			offsetX += num3;
		}
		if (y < number978)
		{
			int num4 = number978 - y;
			y += num4;
			height -= num4;
			offsetY += num4;
		}
		if (num > number975)
		{
			width -= num - number975;
		}
		if (num2 > number976)
		{
			height -= num2 - number976;
		}
	}

	public void Method00052(int number981, int number982, int number979, int number980)
	{
		int num = x + width;
		int num2 = y + height;
		if (x < number981)
		{
			int num3 = number981 - x;
			x += num3;
			width -= num3;
			offsetX += num3;
		}
		if (y < number982)
		{
			int num4 = number982 - y;
			y += num4;
			height -= num4;
			offsetY += num4;
		}
		if (num > number979)
		{
			width -= num - number979;
		}
		if (num2 > number980)
		{
			height -= num2 - number980;
		}
	}

	public void Method00053(int number985, int number986, int number983, int number984)
	{
		int num = x + width;
		int num2 = y + height;
		if (x < number985)
		{
			int num3 = number985 - x;
			x += num3;
			width -= num3;
			offsetX += num3;
		}
		if (y < number986)
		{
			int num4 = number986 - y;
			y += num4;
			height -= num4;
			offsetY += num4;
		}
		if (num > number983)
		{
			width -= num - number983;
		}
		if (num2 > number984)
		{
			height -= num2 - number984;
		}
	}

	public int Method00054(int number987)
	{
		if (kerning != null && number987 != 0)
		{
			int i = 0;
			for (int count = kerning.Count; i < count; i += 2)
			{
				if (kerning[i] == number987)
				{
					return kerning[i + 1];
				}
			}
		}
		return 0;
	}

	public void Method00055(int number988, int number989)
	{
		if (kerning == null)
		{
			kerning = new List<int>();
		}
		for (int i = 0; i < kerning.Count; i += 2)
		{
			if (kerning[i] == number988)
			{
				kerning[i + 1] = number989;
				return;
			}
		}
		kerning.Add(number988);
		kerning.Add(number989);
	}
}
