using System;

public abstract class Class150 : IDisposable
{
	protected bool flag204;

	protected int number302;

	protected Class320 class320_3;

	public Class150(int number1811, Class320 class320_21)
	{
		number302 = number1811;
		class320_3 = class320_21;
	}

	~Class150()
	{
		Method03193(false);
	}

	public void Dispose()
	{
		Method03193(true);
		GC.SuppressFinalize(this);
	}

	public virtual void Method03193(bool flag901)
	{
		if (flag204)
		{
			return;
		}
		if (number302 != 0)
		{
			bool flag = this is Class099;
			if (flag901)
			{
				class320_3.class334_8.Method06481(class320_3.Method06091(), number302, flag);
			}
			else
			{
				class320_3.Method06085(new Class320.Struct027
				{
					number737 = number302,
					flag494 = flag
				});
			}
		}
		class320_3 = null;
		flag204 = true;
	}

	public override bool Equals(object value239)
	{
		if (value239 != null && GetType() == value239.GetType())
		{
			Class150 class150_2 = (Class150)value239;
			IntPtr intPtr = class320_3.Method06091();
			if (intPtr != class150_2.class320_3.Method06091())
			{
				return false;
			}
			int number3431 = Class383.Method07605(intPtr);
			Class383.Method07548(intPtr, class150_2.number302);
			Class383.Method07548(intPtr, number302);
			int num = Class383.Method07550(intPtr, -1, -2);
			Class383.Method07625(intPtr, number3431);
			return num != 0;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return number302 + ((class320_3 != null) ? class320_3.Method06091().ToInt32() : 0);
	}

	internal virtual void Method01052(IntPtr intPtr752)
	{
		Class383.Method07548(intPtr752, number302);
	}
}
