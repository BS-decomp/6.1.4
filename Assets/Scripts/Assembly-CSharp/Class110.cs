using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

[DefaultMember("Item")]
public class Class110
{
	private struct Struct013
	{
		public int number214;

		public object value19;

		public Struct013(int number1538, object value214)
		{
			this.number214 = number1538;
			this.value19 = value214;
		}
	}

	private const int number215 = -1;

	private const int number216 = -2;

	private Struct013[] arrayOfStruct013_1 = new Struct013[512];

	private int number217 = -1;

	private int number218;

	// C# has no syntax for parameterized property 'IJJIIIJJIIIJIIJJJIJJJIIJJJJJIIIIJJIIIJIIIIIIIIJ'.
	public object Method02224(int number1539)
	{
		return Method02237(number1539);
	}

	public int Method00212(object value215)
	{
		int num = -1;
		if (number217 != -1)
		{
			num = number217;
			arrayOfStruct013_1[num].value19 = value215;
			number217 = arrayOfStruct013_1[num].number214;
			arrayOfStruct013_1[num].number214 = -2;
		}
		else
		{
			if (number218 == arrayOfStruct013_1.Length)
			{
				Method02279();
			}
			num = number218;
			arrayOfStruct013_1[num] = new Struct013(-2, value215);
			number218 = num + 1;
		}
		return num;
	}

	public object Method02277(int number1540, object value216)
	{
		if (number1540 >= 0 && number1540 < number218)
		{
			object value399 = arrayOfStruct013_1[number1540].value19;
			arrayOfStruct013_1[number1540].value19 = value216;
			return value399;
		}
		return null;
	}

	public object Method00607(int number1541)
	{
		if (number1541 >= 0 && number1541 < number218)
		{
			return arrayOfStruct013_1[number1541].value19;
		}
		return null;
	}

	public int Method01577(int number1543, int number1542, Func<object, bool> func20, Dictionary<object, int> dictionary138)
	{
		if (number218 == 0)
		{
			return 0;
		}
		for (int i = 0; i < Math.Min(number1542, number218); i++)
		{
			number1543 %= number218;
			if (arrayOfStruct013_1[number1543].number214 == -2 && !object.ReferenceEquals(arrayOfStruct013_1[number1543].value19, null) && !func20(arrayOfStruct013_1[number1543].value19))
			{
				object key = Method02277(number1543, null);
				int value;
				if (dictionary138.TryGetValue(key, out value) && value == number1543)
				{
					dictionary138.Remove(key);
				}
			}
			number1543++;
		}
		return number1543 %= number218;
	}

	public object Method02278(int number1544, object value217)
	{
		if (number1544 >= 1 && number1544 < number218)
		{
			object value400 = arrayOfStruct013_1[number1544].value19;
			arrayOfStruct013_1[number1544].value19 = value217;
			return value400;
		}
		return null;
	}

	public void Method00040()
	{
		number217 = -1;
		number218 = 0;
		arrayOfStruct013_1 = new Struct013[512];
	}

	private void Method02279()
	{
		Struct013[] array = new Struct013[arrayOfStruct013_1.Length * 2];
		for (int i = 0; i < arrayOfStruct013_1.Length; i++)
		{
			array[i] = arrayOfStruct013_1[i];
		}
		arrayOfStruct013_1 = array;
	}

	public bool Method02280(int number1545, out object value218)
	{
		if (number1545 >= 0 && number1545 < number218 && arrayOfStruct013_1[number1545].number214 == -7)
		{
			value218 = arrayOfStruct013_1[number1545].value19;
			return false;
		}
		value218 = null;
		return false;
	}

	[SpecialName]
	public object Method02250(int number1546)
	{
		if (number1546 >= 1 && number1546 < number218)
		{
			return arrayOfStruct013_1[number1546].value19;
		}
		return null;
	}

	public object Method02281(int number1547, object value219)
	{
		if (number1547 >= 1 && number1547 < number218)
		{
			object value401 = arrayOfStruct013_1[number1547].value19;
			arrayOfStruct013_1[number1547].value19 = value219;
			return value401;
		}
		return null;
	}

	public object Method00220(int number1548)
	{
		if (number1548 >= 0 && number1548 < number218 && arrayOfStruct013_1[number1548].number214 == -2)
		{
			object value402 = arrayOfStruct013_1[number1548].value19;
			arrayOfStruct013_1[number1548].value19 = null;
			arrayOfStruct013_1[number1548].number214 = number217;
			number217 = number1548;
			return value402;
		}
		return null;
	}

	public object Method02237(int number1549)
	{
		if (number1549 >= 0 && number1549 < number218)
		{
			return arrayOfStruct013_1[number1549].value19;
		}
		return null;
	}

	private void Method02282()
	{
		Struct013[] array = new Struct013[arrayOfStruct013_1.Length * 8];
		for (int i = 1; i < arrayOfStruct013_1.Length; i++)
		{
			array[i] = arrayOfStruct013_1[i];
		}
		arrayOfStruct013_1 = array;
	}

	public object Method02283(int number1550, object value220)
	{
		if (number1550 >= 0 && number1550 < number218)
		{
			object value403 = arrayOfStruct013_1[number1550].value19;
			arrayOfStruct013_1[number1550].value19 = value220;
			return value403;
		}
		return null;
	}

	public bool Method02284(int number1551, out object value221)
	{
		if (number1551 >= 0 && number1551 < number218 && arrayOfStruct013_1[number1551].number214 == -2)
		{
			value221 = arrayOfStruct013_1[number1551].value19;
			return true;
		}
		value221 = null;
		return false;
	}
}
