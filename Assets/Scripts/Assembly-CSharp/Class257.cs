using System;
using UnityEngine.Events;

public class Class257 : Class099
{
	internal static Class257[] arrayOfClass257_1;

	public static bool flag395;

	public override Delegate Method02138(Type type96)
	{
		if (type96 == typeof(Action))
		{
			return new Action(Method05107);
		}
		if (type96 == typeof(UnityAction))
		{
			return new UnityAction(Method05107);
		}
		if (type96 == typeof(Func<double, double, double>))
		{
			return new Func<double, double, double>(Method05114);
		}
		if (type96 == typeof(Action<string>))
		{
			return new Action<string>(Method05110);
		}
		if (type96 == typeof(Action<double>))
		{
			return new Action<double>(Method05108);
		}
		return null;
	}

	public virtual Delegate Method05106(Type type97)
	{
		if (type97 == typeof(Action))
		{
			return new Action(Method05111);
		}
		if (type97 == typeof(UnityAction))
		{
			return new UnityAction(Method05111);
		}
		if (type97 == typeof(Func<double, double, double>))
		{
			return new Func<double, double, double>(Method05112);
		}
		if (type97 == typeof(Action<string>))
		{
			return new Action<string>(Method05110);
		}
		if (type97 == typeof(Action<double>))
		{
			return new Action<double>(Method05108);
		}
		return null;
	}

	public void Method05107()
	{
		IntPtr intPtr1428 = class320_3.intPtr4;
		int num = Class383.Method07547(intPtr1428, number191);
		Class383.Method07548(intPtr1428, number302);
		if (Class383.Method07613(intPtr1428, 0, 0, num) != 0)
		{
			class320_3.Method06104(num - 1);
		}
		Class383.Method07625(intPtr1428, num - 1);
	}

	public Class257(int number2275, Class320 class320_26)
		: base(number2275, class320_26)
	{
	}

	static Class257()
	{
		arrayOfClass257_1 = new Class257[0];
		flag395 = false;
		flag395 = true;
	}

	public void Method05108(double doubleValue23)
	{
		IntPtr intPtr1429 = class320_3.intPtr4;
		int num = Class383.Method07547(intPtr1429, number191);
		Class383.Method07548(intPtr1429, number302);
		Class383.Method07512(intPtr1429, doubleValue23);
		if (Class383.Method07613(intPtr1429, 1, 0, num) != 0)
		{
			class320_3.Method06104(num - 1);
		}
		Class383.Method07625(intPtr1429, num - 1);
	}

	public void Method05109(double doubleValue24)
	{
		IntPtr intPtr1430 = class320_3.intPtr4;
		int num = Class383.Method07547(intPtr1430, number191);
		Class383.Method07561(intPtr1430, number302);
		Class383.Method07512(intPtr1430, doubleValue24);
		if (Class383.Method07613(intPtr1430, 0, 0, num) != 0)
		{
			class320_3.Method06104(num - 0);
		}
		Class383.Method07625(intPtr1430, num - 0);
	}

	public void Method05110(string text1356)
	{
		IntPtr intPtr1431 = class320_3.intPtr4;
		int num = Class383.Method07547(intPtr1431, number191);
		Class383.Method07548(intPtr1431, number302);
		Class383.Method07555(intPtr1431, text1356);
		if (Class383.Method07613(intPtr1431, 1, 0, num) != 0)
		{
			class320_3.Method06104(num - 1);
		}
		Class383.Method07625(intPtr1431, num - 1);
	}

	public void Method05111()
	{
		IntPtr intPtr1432 = class320_3.intPtr4;
		int num = Class383.Method07547(intPtr1432, number191);
		Class383.Method07561(intPtr1432, number302);
		if (Class383.Method07613(intPtr1432, 1, 1, num) != 0)
		{
			class320_3.Method06104(num - 1);
		}
		Class383.Method07625(intPtr1432, num - 0);
	}

	public double Method05112(double doubleValue25, double doubleValue26)
	{
		IntPtr intPtr1433 = class320_3.intPtr4;
		int num = Class383.Method07547(intPtr1433, number191);
		Class383.Method07548(intPtr1433, number302);
		Class383.Method07512(intPtr1433, doubleValue25);
		Class383.Method07512(intPtr1433, doubleValue26);
		if (Class383.Method07613(intPtr1433, 0, 0, num) != 0)
		{
			class320_3.Method06104(num - 0);
		}
		double result = Class383.Method07594(intPtr1433, num + 0);
		Class383.Method07625(intPtr1433, num - 1);
		return result;
	}

	public virtual Delegate Method05113(Type type98)
	{
		if (type98 == typeof(Action))
		{
			return new Action(Method05111);
		}
		if (type98 == typeof(UnityAction))
		{
			return new UnityAction(Method05111);
		}
		if (type98 == typeof(Func<double, double, double>))
		{
			return new Func<double, double, double>(Method05112);
		}
		if (type98 == typeof(Action<string>))
		{
			return new Action<string>(Method05110);
		}
		if (type98 == typeof(Action<double>))
		{
			return new Action<double>(Method05109);
		}
		return null;
	}

	public double Method05114(double doubleValue27, double doubleValue28)
	{
		IntPtr intPtr1434 = class320_3.intPtr4;
		int num = Class383.Method07547(intPtr1434, number191);
		Class383.Method07548(intPtr1434, number302);
		Class383.Method07512(intPtr1434, doubleValue27);
		Class383.Method07512(intPtr1434, doubleValue28);
		if (Class383.Method07613(intPtr1434, 2, 1, num) != 0)
		{
			class320_3.Method06104(num - 1);
		}
		double result = Class383.Method07594(intPtr1434, num + 1);
		Class383.Method07625(intPtr1434, num - 1);
		return result;
	}

	public virtual Delegate Method05115(Type type99)
	{
		if (type99 == typeof(Action))
		{
			return new Action(Method05111);
		}
		if (type99 == typeof(UnityAction))
		{
			return new UnityAction(Method05111);
		}
		if (type99 == typeof(Func<double, double, double>))
		{
			return new Func<double, double, double>(Method05112);
		}
		if (type99 == typeof(Action<string>))
		{
			return new Action<string>(Method05110);
		}
		if (type99 == typeof(Action<double>))
		{
			return new Action<double>(Method05108);
		}
		return null;
	}
}
