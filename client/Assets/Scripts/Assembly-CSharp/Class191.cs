using System.Runtime.CompilerServices;

public class Class191
{
	private Enum047 enum047_1;

	private string text157;

	public Enum047 Enum047Prop1
	{
		get
		{
			return Method03980();
		}
		private set
		{
			Method03979(value);
		}
	}

	public string TextProp42
	{
		get
		{
			return Method03982();
		}
		private set
		{
			Method03975(value);
		}
	}

	private void Method03975(string text984)
	{
		text157 = text984;
	}

	[SpecialName]
	private void Method03976(string text985)
	{
		text157 = text985;
	}

	public Class191(Enum047 enum047_2, string text986)
	{
		Method03979(enum047_2);
		Method03975(text986);
	}

	[SpecialName]
	private void Method03977(Enum047 enum047_3)
	{
		enum047_1 = enum047_3;
	}

	[SpecialName]
	private void Method03978(string text987)
	{
		text157 = text987;
	}

	private void Method03979(Enum047 enum047_4)
	{
		enum047_1 = enum047_4;
	}

	public Enum047 Method03980()
	{
		return enum047_1;
	}

	[SpecialName]
	public Enum047 Method03981()
	{
		return enum047_1;
	}

	public string Method03982()
	{
		return text157;
	}

	[SpecialName]
	private void Method03983(Enum047 enum047_5)
	{
		enum047_1 = enum047_5;
	}
}
