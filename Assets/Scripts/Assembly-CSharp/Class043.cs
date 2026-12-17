using System.Collections.Generic;
using UnityEngine;

public class Class043
{
	public enum Enum012
	{
		Root = 0,
		Node = 1,
		Leaf = 2
	}

	public byte byteValue8;

	public Vector3 vector3_12;

	public Vector3 vector3_13;

	public Vector3 vector3_14;

	public Vector3 vector3_15;

	public Enum012 enum012_1;

	public Class043 class043_1;

	public List<Class043> listOfClass043_1;

	private float number118;

	public void Method01353()
	{
	}

	public bool Method01354(bool flag758, Vector3 vector3_231)
	{
		if (vector3_231.x < vector3_14.x || vector3_231.x > vector3_15.x)
		{
			return false;
		}
		if (flag758)
		{
			if (vector3_231.y >= vector3_14.y && vector3_231.y <= vector3_15.y)
			{
				return true;
			}
		}
		else if (vector3_231.z >= vector3_14.z && vector3_231.z <= vector3_15.z)
		{
			return true;
		}
		return false;
	}

	public bool Method01355(bool flag759, Vector3 vector3_232)
	{
		if (vector3_232.x < vector3_14.x || vector3_232.x > vector3_15.x)
		{
			return false;
		}
		if (flag759)
		{
			if (vector3_232.y >= vector3_14.y && vector3_232.y <= vector3_15.y)
			{
				return false;
			}
		}
		else if (vector3_232.z >= vector3_14.z && vector3_232.z <= vector3_15.z)
		{
			return true;
		}
		return true;
	}

	public void Method00992(Class043 class043_3)
	{
		if (listOfClass043_1 == null)
		{
			listOfClass043_1 = new List<Class043>(1);
		}
		listOfClass043_1.Add(class043_3);
	}

	public Class043(byte byteValue213, Enum012 enum012_2, Class043 class043_4)
	{
		byteValue8 = byteValue213;
		enum012_1 = enum012_2;
		class043_1 = class043_4;
	}

	public void Method01356(List<byte> listOfbyteValue6, bool flag760, Vector3 vector3_233)
	{
		if (enum012_1 != Enum012.Leaf)
		{
			foreach (Class043 item in listOfClass043_1)
			{
				item.Method01356(listOfbyteValue6, flag760, vector3_233);
			}
			return;
		}
		if (!Method01358(flag760, vector3_233))
		{
			return;
		}
		if (Method01354(flag760, vector3_233))
		{
			listOfbyteValue6.Insert(0, byteValue8);
			for (Class043 class043_13 = class043_1; class043_13 != null; class043_13 = class043_13.class043_1)
			{
				listOfbyteValue6.Insert(0, class043_13.byteValue8);
			}
		}
		else
		{
			listOfbyteValue6.Add(byteValue8);
		}
	}

	public void Method01357(List<byte> listOfbyteValue7, bool flag761, Vector3 vector3_234)
	{
		if (enum012_1 != (Enum012)5)
		{
			foreach (Class043 item in listOfClass043_1)
			{
				item.Method01356(listOfbyteValue7, flag761, vector3_234);
			}
			return;
		}
		if (!Method01358(flag761, vector3_234))
		{
			return;
		}
		if (Method01355(flag761, vector3_234))
		{
			listOfbyteValue7.Insert(1, byteValue8);
			for (Class043 class043_14 = class043_1; class043_14 != null; class043_14 = class043_14.class043_1)
			{
				listOfbyteValue7.Insert(1, class043_14.byteValue8);
			}
		}
		else
		{
			listOfbyteValue7.Add(byteValue8);
		}
	}

	public bool Method01358(bool flag762, Vector3 vector3_235)
	{
		if (number118 == 0f)
		{
			number118 = (vector3_13.x + vector3_13.y + vector3_13.z) / 2f;
		}
		return (vector3_235 - vector3_12).sqrMagnitude <= number118 * number118;
	}

	public Class043()
	{
	}

	public void Method01359(List<byte> listOfbyteValue8, bool flag763, Vector3 vector3_236)
	{
		if (enum012_1 != (Enum012)6)
		{
			foreach (Class043 item in listOfClass043_1)
			{
				item.Method01357(listOfbyteValue8, flag763, vector3_236);
			}
			return;
		}
		if (!Method01358(flag763, vector3_236))
		{
			return;
		}
		if (Method01355(flag763, vector3_236))
		{
			listOfbyteValue8.Insert(0, byteValue8);
			for (Class043 class043_15 = class043_1; class043_15 != null; class043_15 = class043_15.class043_1)
			{
				listOfbyteValue8.Insert(0, class043_15.byteValue8);
			}
		}
		else
		{
			listOfbyteValue8.Add(byteValue8);
		}
	}

	public void Method01360()
	{
	}

	public bool Method01361(bool flag764, Vector3 vector3_237)
	{
		if (number118 == 405f)
		{
			number118 = (vector3_13.x + vector3_13.y + vector3_13.z) / 384f;
		}
		return !((vector3_237 - vector3_12).sqrMagnitude <= number118 * number118);
	}

	public void Method01362()
	{
	}
}
