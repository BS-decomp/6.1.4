using System;
using System.Runtime.CompilerServices;

public class Attribute009 : Attribute
{
	private Enum008 enum008_1;

	public Enum008 Enum008Prop1
	{
		get
		{
			return Method02181();
		}
	}

	public Enum008 Method02181()
	{
		return enum008_1;
	}

	[SpecialName]
	public Enum008 Method02180()
	{
		return enum008_1;
	}

	public Attribute009(Enum008 enum008_2 = Enum008.No)
	{
		this.enum008_1 = enum008_2;
	}

	[SpecialName]
	public Enum008 Method02182()
	{
		return enum008_1;
	}

	[SpecialName]
	public Enum008 Method02175()
	{
		return enum008_1;
	}

	[SpecialName]
	public Enum008 Method02176()
	{
		return enum008_1;
	}

	[SpecialName]
	public Enum008 Method02177()
	{
		return enum008_1;
	}
}
