public class Class121
{
	public enum Enum025
	{
		OTHER = 0,
		MALE = 1,
		FEMALE = 2
	}

	private static Interface014 interface014_1;

	private static Interface014 Method02533()
	{
		if (interface014_1 == null)
		{
			interface014_1 = Class006.Method00364();
		}
		return interface014_1;
	}

	private static Interface014 Method02534()
	{
		if (interface014_1 == null)
		{
			interface014_1 = Class006.Method00360();
		}
		return interface014_1;
	}

	public Class121()
	{
		Method02534().Method05153();
	}

	public Class121 Method02535(string text741)
	{
		Method02541().Method02537(text741);
		return this;
	}

	public Class121 Method02536(int number1590)
	{
		Method02533().Method02542(number1590);
		return this;
	}

	public Class121 Method02537(string text742)
	{
		Method02534().Method02537(text742);
		return this;
	}

	public Class121 Method02538(Enum025 enum025_1)
	{
		Method02534().Method02538(enum025_1);
		return this;
	}

	public Class121 Method02539(Enum025 enum025_2)
	{
		Method02534().Method02538(enum025_2);
		return this;
	}

	public Class121 Method02540(int number1591)
	{
		Method02541().Method02542(number1591);
		return this;
	}

	private static Interface014 Method02541()
	{
		if (interface014_1 == null)
		{
			interface014_1 = Class006.Method00364();
		}
		return interface014_1;
	}

	public Class121 Method02542(int number1592)
	{
		Method02534().Method02542(number1592);
		return this;
	}

	public Class121 Method02543(Enum025 enum025_3)
	{
		Method02541().Method02538(enum025_3);
		return this;
	}
}
