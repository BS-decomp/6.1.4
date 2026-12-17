using System;
using System.Collections.Generic;

public abstract class Class099 : Class150
{
	private Type type18;

	private Delegate value17;

	private Dictionary<Type, Delegate> dictionary47;

	protected int number191;

	public Class099(int number1518, Class320 class320_11)
		: base(number1518, class320_11)
	{
		number191 = class320_11.number739;
	}

	public bool Method02136(Type type64, out Delegate value198)
	{
		if (type64 == type18)
		{
			value198 = value17;
			return true;
		}
		if (dictionary47 != null)
		{
			return dictionary47.TryGetValue(type64, out value198);
		}
		value198 = null;
		return false;
	}

	public void Method02137(Type type65, Delegate value199)
	{
		if (type65 == type18)
		{
			throw new ArgumentException("An element with the same key already exists in the dictionary.");
		}
		if (type18 == null && dictionary47 == null)
		{
			type18 = type65;
			value17 = value199;
		}
		else if (type18 != null && dictionary47 == null)
		{
			dictionary47 = new Dictionary<Type, Delegate>();
			dictionary47.Add(type18, value17);
			type18 = null;
			value17 = null;
			dictionary47.Add(type65, value199);
		}
		else
		{
			dictionary47.Add(type65, value199);
		}
	}

	public virtual Delegate Method02138(Type type66)
	{
		return null;
	}
}
