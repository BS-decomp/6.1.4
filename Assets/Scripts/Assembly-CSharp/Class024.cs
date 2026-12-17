public static class Class024
{
	public static bool Method00768(int number1154)
	{
		return number1154 < Class257.arrayOfClass257_1.Length && Class257.arrayOfClass257_1[number1154] != null;
	}

	public static Class257 Method00607(int number1155)
	{
		return Class257.arrayOfClass257_1[number1155];
	}

	public static void Method00210(int number1156, Class257 class257_1)
	{
		if (number1156 >= Class257.arrayOfClass257_1.Length)
		{
			Class257[] array = new Class257[number1156 + 1];
			for (int i = 0; i < Class257.arrayOfClass257_1.Length; i++)
			{
				array[i] = Class257.arrayOfClass257_1[i];
			}
			Class257.arrayOfClass257_1 = array;
		}
		Class257.arrayOfClass257_1[number1156] = class257_1;
	}
}
