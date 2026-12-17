using System;
using System.Collections;
using System.Runtime.CompilerServices;

public class Class374 : EventArgs
{
	private Enum035 enum035_1;

	private IList iList2;

	private IList iList3;

	private int number915 = -1;

	private int number916 = -1;

	public Enum035 Enum035Prop1
	{
		get
		{
			return Method07212();
		}
	}

	public IList IListProp1
	{
		get
		{
			return Method07206();
		}
	}

	public IList IListProp2
	{
		get
		{
			return Method07215();
		}
	}

	public int NumberProp158
	{
		get
		{
			return Method07209();
		}
	}

	public int NumberProp159
	{
		get
		{
			return Method07205();
		}
	}

	[SpecialName]
	public IList Method07203()
	{
		return iList2;
	}

	public Class374(Enum035 enum035_7, IList iList9, IList iList10, int number3015)
	{
		if (enum035_7 != Enum035.Replace)
		{
			throw new ArgumentException("action");
		}
		if (iList9 == null)
		{
			throw new ArgumentNullException("newItems");
		}
		if (iList10 == null)
		{
			throw new ArgumentNullException("oldItems");
		}
		Method07204(enum035_7, iList9, iList10, number3015, number3015);
	}

	public Class374(Enum035 enum035_8, IList iList11, int number3017, int number3016)
	{
		if (enum035_8 != Enum035.Move)
		{
			throw new ArgumentException("action");
		}
		if (number3017 < 0)
		{
			throw new ArgumentException("index");
		}
		Method07204(enum035_8, iList11, iList11, number3017, number3016);
	}

	private void Method07204(Enum035 enum035_9, IList iList12, IList iList13, int number3018, int number3019)
	{
		Method07216(enum035_9, iList12, number3018);
		Method07207(enum035_9, iList13, number3019);
	}

	public Class374(Enum035 enum035_10, object value373, object value372)
	{
		if (enum035_10 != Enum035.Replace)
		{
			throw new ArgumentException("action");
		}
		Method07204(enum035_10, new object[1] { value373 }, new object[1] { value372 }, -1, -1);
	}

	public int Method07205()
	{
		return number916;
	}

	public Class374(Enum035 enum035_11, IList iList14)
	{
		if (enum035_11 != Enum035.Add && enum035_11 != Enum035.Remove && enum035_11 != Enum035.Reset)
		{
			throw new ArgumentException("action");
		}
		if (enum035_11 == Enum035.Reset)
		{
			if (iList14 != null)
			{
				throw new ArgumentException("action");
			}
			Method07216(enum035_11, null, -1);
		}
		else
		{
			if (iList14 == null)
			{
				throw new ArgumentNullException("changedItems");
			}
			Method07214(enum035_11, iList14, -1);
		}
	}

	public Class374(Enum035 enum035_12, object value374, int number3020)
	{
		if (enum035_12 != Enum035.Add && enum035_12 != Enum035.Remove && enum035_12 != Enum035.Reset)
		{
			throw new ArgumentException("action");
		}
		if (enum035_12 == Enum035.Reset)
		{
			if (value374 != null)
			{
				throw new ArgumentException("action");
			}
			if (number3020 != -1)
			{
				throw new ArgumentException("action");
			}
			Method07216(enum035_12, null, -1);
		}
		else
		{
			Method07214(enum035_12, new object[1] { value374 }, number3020);
		}
	}

	public IList Method07206()
	{
		return iList2;
	}

	private void Method07207(Enum035 enum035_13, IList iList15, int number3021)
	{
		enum035_1 = enum035_13;
		iList3 = ((iList15 != null) ? new Class079(iList15) : null);
		number916 = number3021;
	}

	[SpecialName]
	public IList Method07208()
	{
		return iList3;
	}

	public int Method07209()
	{
		return number915;
	}

	public Class374(Enum035 enum035_14)
	{
		if (enum035_14 != Enum035.Reset)
		{
			throw new ArgumentException("action");
		}
		Method07216(enum035_14, null, -1);
	}

	[SpecialName]
	public IList Method07210()
	{
		return iList2;
	}

	private void Method07211(Enum035 enum035_15, IList iList16, int number3022)
	{
		enum035_1 = enum035_15;
		iList3 = ((iList16 != null) ? new Class079(iList16) : null);
		number916 = number3022;
	}

	internal Class374(Enum035 enum035_16, IList iList17, IList iList18, int number3024, int number3023)
	{
		enum035_1 = enum035_16;
		iList2 = ((iList17 != null) ? new Class079(iList17) : null);
		iList3 = ((iList18 != null) ? new Class079(iList18) : null);
		number915 = number3024;
		number916 = number3023;
	}

	public Enum035 Method07212()
	{
		return enum035_1;
	}

	public Class374(Enum035 enum035_17, IList iList19, int number3025)
	{
		if (enum035_17 != Enum035.Add && enum035_17 != Enum035.Remove && enum035_17 != Enum035.Reset)
		{
			throw new ArgumentException("action");
		}
		if (enum035_17 == Enum035.Reset)
		{
			if (iList19 != null)
			{
				throw new ArgumentException("action");
			}
			if (number3025 != -1)
			{
				throw new ArgumentException("action");
			}
			Method07216(enum035_17, null, -1);
		}
		else
		{
			if (iList19 == null)
			{
				throw new ArgumentNullException("changedItems");
			}
			if (number3025 < -1)
			{
				throw new ArgumentException("startingIndex");
			}
			Method07214(enum035_17, iList19, number3025);
		}
	}

	private void Method07213(Enum035 enum035_18, IList iList20, int number3026)
	{
		enum035_1 = enum035_18;
		iList2 = ((iList20 != null) ? new Class079(iList20) : null);
		number915 = number3026;
	}

	private void Method07214(Enum035 enum035_19, IList iList21, int number3027)
	{
		switch (enum035_19)
		{
		case Enum035.Add:
			Method07216(enum035_19, iList21, number3027);
			break;
		case Enum035.Remove:
			Method07207(enum035_19, iList21, number3027);
			break;
		}
	}

	public Class374(Enum035 enum035_20, object value376, object value375, int number3028)
	{
		if (enum035_20 != Enum035.Replace)
		{
			throw new ArgumentException("action");
		}
		Method07204(enum035_20, new object[1] { value376 }, new object[1] { value375 }, number3028, number3028);
	}

	public Class374(Enum035 enum035_21, object value377)
	{
		if (enum035_21 != Enum035.Add && enum035_21 != Enum035.Remove && enum035_21 != Enum035.Reset)
		{
			throw new ArgumentException("action");
		}
		if (enum035_21 == Enum035.Reset)
		{
			if (value377 != null)
			{
				throw new ArgumentException("action");
			}
			Method07216(enum035_21, null, -1);
		}
		else
		{
			Method07214(enum035_21, new object[1] { value377 }, -1);
		}
	}

	public IList Method07215()
	{
		return iList3;
	}

	public Class374(Enum035 enum035_22, IList iList22, IList iList23)
	{
		if (enum035_22 != Enum035.Replace)
		{
			throw new ArgumentException("action");
		}
		if (iList22 == null)
		{
			throw new ArgumentNullException("newItems");
		}
		if (iList23 == null)
		{
			throw new ArgumentNullException("oldItems");
		}
		Method07204(enum035_22, iList22, iList23, -1, -1);
	}

	private void Method07216(Enum035 enum035_23, IList iList24, int number3029)
	{
		enum035_1 = enum035_23;
		iList2 = ((iList24 != null) ? new Class079(iList24) : null);
		number915 = number3029;
	}

	private void Method07217(Enum035 enum035_24, IList iList25, int number3030)
	{
		enum035_1 = enum035_24;
		iList3 = ((iList25 != null) ? new Class079(iList25) : null);
		number916 = number3030;
	}

	public Class374(Enum035 enum035_25, object value378, int number3032, int number3031)
	{
		if (enum035_25 != Enum035.Move)
		{
			throw new ArgumentException("action");
		}
		if (number3032 < 0)
		{
			throw new ArgumentException("index");
		}
		object[] array = new object[1] { value378 };
		Method07204(enum035_25, array, array, number3032, number3031);
	}

	[SpecialName]
	public IList Method07218()
	{
		return iList2;
	}
}
