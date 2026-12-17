using System;
using System.Runtime.CompilerServices;

public class Class180
{
	private DateTime? dateTime1;

	private DateTime? dateTime2;

	private bool flag246;

	private bool flag247;

	public DateTime? DateTimeProp1
	{
		get
		{
			return Method03726();
		}
		private set
		{
			Method03722(value);
		}
	}

	public DateTime? DateTimeProp2
	{
		get
		{
			return Method03720();
		}
		private set
		{
			Method03715(value);
		}
	}

	public bool FlagProp80
	{
		get
		{
			return Method03728();
		}
		private set
		{
			Method03718(value);
		}
	}

	public bool FlagProp81
	{
		get
		{
			return Method03721();
		}
		private set
		{
			Method03724(value);
		}
	}

	private void Method03715(DateTime? dateTime4)
	{
		dateTime2 = dateTime4;
	}

	[SpecialName]
	public DateTime? Method03716()
	{
		return dateTime2;
	}

	[SpecialName]
	private void Method03717(bool flag958)
	{
		flag246 = flag958;
	}

	public Class180(DateTime? dateTime5 = null, DateTime? dateTime6 = null, bool flag960 = false, bool flag959 = false)
	{
		Method03715(dateTime5);
		Method03722(dateTime6);
		Method03718(flag960);
		Method03724(flag959);
	}

	private void Method03718(bool flag961)
	{
		flag246 = flag961;
	}

	[SpecialName]
	public DateTime? Method03719()
	{
		return dateTime2;
	}

	public DateTime? Method03720()
	{
		return dateTime2;
	}

	public bool Method03721()
	{
		return flag247;
	}

	private void Method03722(DateTime? dateTime7)
	{
		dateTime1 = dateTime7;
	}

	[SpecialName]
	private void Method03723(DateTime? dateTime8)
	{
		dateTime1 = dateTime8;
	}

	private void Method03724(bool flag962)
	{
		flag247 = flag962;
	}

	[SpecialName]
	private void Method03725(bool flag963)
	{
		flag247 = flag963;
	}

	public DateTime? Method03726()
	{
		return dateTime1;
	}

	[SpecialName]
	public DateTime? Method03727()
	{
		return dateTime1;
	}

	public bool Method03728()
	{
		return flag246;
	}

	[SpecialName]
	private void Method03729(DateTime? dateTime9)
	{
		dateTime1 = dateTime9;
	}
}
