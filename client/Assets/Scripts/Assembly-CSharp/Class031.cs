using System;

public class Class031 : Class150
{
	public object[] Method01045(object[] arrayOfObject12)
	{
		return Method01053(arrayOfObject12, null);
	}

	public object[] Method01046(object[] arrayOfObject13, Type[] arrayOfType3)
	{
		int number3348 = 0;
		IntPtr intPtr1403 = class320_3.Method06091();
		Class334 class334_153 = class320_3.class334_8;
		int number3349 = Class383.Method07605(intPtr1403);
		int num = Class383.Method07547(intPtr1403, class320_3.number739);
		Class383.Method07561(intPtr1403, number302);
		if (arrayOfObject13 != null)
		{
			number3348 = arrayOfObject13.Length;
			for (int i = 0; i < arrayOfObject13.Length; i++)
			{
				class334_153.Method06501(intPtr1403, arrayOfObject13[i]);
			}
		}
		if (Class383.Method07613(intPtr1403, number3348, -1, num) != 0)
		{
			class320_3.Method06104(number3349);
		}
		Class383.Method07505(intPtr1403, num);
		if (arrayOfType3 != null)
		{
			return class334_153.Method06535(intPtr1403, number3349, arrayOfType3);
		}
		return class334_153.Method06535(intPtr1403, number3349);
	}

	public Class031(int number1254, Class320 class320_10)
		: base(number1254, class320_10)
	{
	}

	public object[] Method01047(object[] arrayOfObject14, Type[] arrayOfType4)
	{
		int number3350 = 0;
		IntPtr intPtr1404 = class320_3.Method06091();
		Class334 class334_154 = class320_3.class334_8;
		int number3351 = Class383.Method07605(intPtr1404);
		int num = Class383.Method07547(intPtr1404, class320_3.number739);
		Class383.Method07548(intPtr1404, number302);
		if (arrayOfObject14 != null)
		{
			number3350 = arrayOfObject14.Length;
			for (int i = 0; i < arrayOfObject14.Length; i++)
			{
				class334_154.Method06501(intPtr1404, arrayOfObject14[i]);
			}
		}
		if (Class383.Method07613(intPtr1404, number3350, -1, num) != 0)
		{
			class320_3.Method06104(number3351);
		}
		Class383.Method07505(intPtr1404, num);
		if (arrayOfType4 != null)
		{
			return class334_154.Method06535(intPtr1404, number3351, arrayOfType4);
		}
		return class334_154.Method06535(intPtr1404, number3351);
	}

	internal virtual void Method01048(IntPtr intPtr112)
	{
		Class383.Method07561(intPtr112, number302);
	}

	internal virtual void Method01049(IntPtr intPtr113)
	{
		Class383.Method07561(intPtr113, number302);
	}

	public void Method01050<T>(T t31)
	{
		IntPtr intPtr1405 = class320_3.Method06091();
		Class334 class334_155 = class320_3.class334_8;
		int num = Class383.Method07605(intPtr1405);
		int number3352 = Class383.Method07547(intPtr1405, class320_3.number739);
		Class383.Method07548(intPtr1405, number302);
		class334_155.Method06484(intPtr1405, t31);
		if (Class383.Method07613(intPtr1405, 1, 0, number3352) != 0)
		{
			class320_3.Method06104(num);
		}
		Class383.Method07625(intPtr1405, num);
	}

	public void Method01050<T1, T2>(T1 t1_1, T2 t2_7)
	{
		IntPtr intPtr1406 = class320_3.Method06091();
		Class334 class334_156 = class320_3.class334_8;
		int num = Class383.Method07605(intPtr1406);
		int number3353 = Class383.Method07547(intPtr1406, class320_3.number739);
		Class383.Method07548(intPtr1406, number302);
		class334_156.Method06484(intPtr1406, t1_1);
		class334_156.Method06484(intPtr1406, t2_7);
		if (Class383.Method07613(intPtr1406, 2, 0, number3353) != 0)
		{
			class320_3.Method06104(num);
		}
		Class383.Method07625(intPtr1406, num);
	}

	internal virtual void Method01051(IntPtr intPtr114)
	{
		Class383.Method07548(intPtr114, number302);
	}

	internal override void Method01052(IntPtr intPtr115)
	{
		Class383.Method07548(intPtr115, number302);
	}

	public object[] Method01047(params object[] arrayOfObject15)
	{
		return Method01047(arrayOfObject15, null);
	}

	public object[] Method01053(object[] arrayOfObject16, Type[] arrayOfType5)
	{
		int number3354 = 0;
		IntPtr intPtr1407 = class320_3.Method06091();
		Class334 class334_157 = class320_3.class334_8;
		int number3355 = Class383.Method07605(intPtr1407);
		int num = Class383.Method07547(intPtr1407, class320_3.number739);
		Class383.Method07548(intPtr1407, number302);
		if (arrayOfObject16 != null)
		{
			number3354 = arrayOfObject16.Length;
			for (int i = 0; i < arrayOfObject16.Length; i++)
			{
				class334_157.Method06501(intPtr1407, arrayOfObject16[i]);
			}
		}
		if (Class383.Method07613(intPtr1407, number3354, -1, num) != 0)
		{
			class320_3.Method06104(number3355);
		}
		Class383.Method07505(intPtr1407, num);
		if (arrayOfType5 != null)
		{
			return class334_157.Method06535(intPtr1407, number3355, arrayOfType5);
		}
		return class334_157.Method06535(intPtr1407, number3355);
	}

	public virtual string Method00108()
	{
		return "Official Servers" + number302;
	}

	public override string ToString()
	{
		return "function :" + number302;
	}

	public T Method01054<T>()
	{
		if (!typeof(T).IsSubclassOf(typeof(Delegate)))
		{
			throw new InvalidOperationException(typeof(T).Name + " is not a delegate type");
		}
		IntPtr intPtr1408 = class320_3.Method06091();
		Class334 class334_158 = class320_3.class334_8;
		Method01052(intPtr1408);
		T result = (T)class334_158.Method02215(intPtr1408, -1, typeof(T));
		Class383.Method07634(class320_3.Method06091(), 1);
		return result;
	}

	public TResult Method01055<T1, T2, TResult>(T1 t1_2, T2 t2_8)
	{
		IntPtr intPtr1409 = class320_3.Method06091();
		Class334 class334_159 = class320_3.class334_8;
		int num = Class383.Method07605(intPtr1409);
		int number3356 = Class383.Method07547(intPtr1409, class320_3.number739);
		Class383.Method07548(intPtr1409, number302);
		class334_159.Method06484(intPtr1409, t1_2);
		class334_159.Method06484(intPtr1409, t2_8);
		if (Class383.Method07613(intPtr1409, 2, 1, number3356) != 0)
		{
			class320_3.Method06104(num);
		}
		try
		{
			TResult tResult1;
			class334_159.Method00607(intPtr1409, -1, out tResult1);
			return tResult1;
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			Class383.Method07625(intPtr1409, num);
		}
	}

	public void Method01056(Class105 class105_5)
	{
		IntPtr intPtr1410 = class320_3.Method06091();
		int number3357 = Class383.Method07605(intPtr1410);
		Method01052(intPtr1410);
		class105_5.Method01052(intPtr1410);
		Class383.Method07627(intPtr1410, -2);
		Class383.Method07625(intPtr1410, number3357);
	}

	public TResult Method01055<T, TResult>(T t32)
	{
		IntPtr intPtr1411 = class320_3.Method06091();
		Class334 class334_160 = class320_3.class334_8;
		int num = Class383.Method07605(intPtr1411);
		int number3358 = Class383.Method07547(intPtr1411, class320_3.number739);
		Class383.Method07548(intPtr1411, number302);
		class334_160.Method06484(intPtr1411, t32);
		if (Class383.Method07613(intPtr1411, 1, 1, number3358) != 0)
		{
			class320_3.Method06104(num);
		}
		try
		{
			TResult tResult2;
			class334_160.Method00607(intPtr1411, -1, out tResult2);
			return tResult2;
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			Class383.Method07625(intPtr1411, num);
		}
	}
}
