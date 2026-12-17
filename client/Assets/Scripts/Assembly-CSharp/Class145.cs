using System;
using System.Collections.Generic;

public class Class145
{
	private sealed class Class146
	{
		internal Type type19;

		internal Delegate033 delegate033_1;

		internal Class145 class145_1;

		internal bool Method03020(IntPtr intPtr605, int number1751)
		{
			return !Class383.Method07579(intPtr605, number1751) && delegate033_1(intPtr605, number1751);
		}

		internal bool Method03021(IntPtr intPtr606, int number1752)
		{
			return Class383.Method07579(intPtr606, number1752) || Class383.Method07541(intPtr606, number1752) || delegate033_1(intPtr606, number1752);
		}

		internal bool Method03022(IntPtr intPtr607, int number1753)
		{
			if (Class383.Method07632(intPtr607, number1753) == Enum082.LUA_TUSERDATA)
			{
				object obj = class145_1.class334_5.Method06504(intPtr607, number1753);
				if (obj != null)
				{
					return type19.IsAssignableFrom(obj.GetType());
				}
				Type type = class145_1.class334_5.Method06515(intPtr607, number1753);
				if (type != null)
				{
					return type19.IsAssignableFrom(type);
				}
			}
			return false;
		}

		internal bool Method03023(IntPtr intPtr608, int number1754)
		{
			return Class383.Method07596(intPtr608, number1754) || delegate033_1(intPtr608, number1754);
		}

		internal bool Method03024(IntPtr intPtr609, int number1755)
		{
			return Class383.Method07579(intPtr609, number1755) || delegate033_1(intPtr609, number1755);
		}

		internal bool Method03025(IntPtr intPtr610, int number1756)
		{
			return Class383.Method07579(intPtr610, number1756) || Class383.Method07541(intPtr610, number1756) || delegate033_1(intPtr610, number1756);
		}

		internal bool Method03026(IntPtr intPtr611, int number1757)
		{
			return Class383.Method07579(intPtr611, number1757) || Class383.Method07596(intPtr611, number1757) || delegate033_1(intPtr611, number1757);
		}

		internal bool Method03027(IntPtr intPtr612, int number1758)
		{
			return !Class383.Method07579(intPtr612, number1758) && !Class383.Method07541(intPtr612, number1758) && delegate033_1(intPtr612, number1758);
		}

		internal bool Method03028(IntPtr intPtr613, int number1759)
		{
			return Class383.Method07629(intPtr613, number1759) || delegate033_1(intPtr613, number1759);
		}

		internal bool Method03029(IntPtr intPtr614, int number1760)
		{
			return Class383.Method07579(intPtr614, number1760) || Class383.Method07596(intPtr614, number1760) || delegate033_1(intPtr614, number1760);
		}

		internal bool Method03030(IntPtr intPtr615, int number1761)
		{
			return Class383.Method07629(intPtr615, number1761) || Class383.Method07596(intPtr615, number1761) || delegate033_1(intPtr615, number1761);
		}

		internal bool Method03031(IntPtr intPtr616, int number1762)
		{
			return Class383.Method07579(intPtr616, number1762) || Class383.Method07596(intPtr616, number1762) || delegate033_1(intPtr616, number1762);
		}

		internal bool Method03032(IntPtr intPtr617, int number1763)
		{
			return Class383.Method07579(intPtr617, number1763) || Class383.Method07603(intPtr617, number1763) || delegate033_1(intPtr617, number1763);
		}
	}

	private Dictionary<Type, Delegate033> dictionary49 = new Dictionary<Type, Delegate033>();

	private Class334 class334_5;

	private static bool Method03033(IntPtr intPtr618, int number1764)
	{
		return true;
	}

	private bool Method03034(IntPtr intPtr619, int number1765)
	{
		return Class383.Method07632(intPtr619, number1765) != Enum082.LUA_TUSERDATA && Class383.Method07629(intPtr619, number1765);
	}

	public Class145(Class334 class334_31)
	{
		this.class334_5 = class334_31;
		dictionary49[typeof(sbyte)] = Method03050;
		dictionary49[typeof(byte)] = Method03050;
		dictionary49[typeof(short)] = Method03050;
		dictionary49[typeof(ushort)] = Method03050;
		dictionary49[typeof(int)] = Method03050;
		dictionary49[typeof(uint)] = Method03050;
		dictionary49[typeof(long)] = Method03035;
		dictionary49[typeof(ulong)] = Method03044;
		dictionary49[typeof(double)] = Method03050;
		dictionary49[typeof(char)] = Method03050;
		dictionary49[typeof(float)] = Method03050;
		dictionary49[typeof(decimal)] = Method03048;
		dictionary49[typeof(bool)] = Method03046;
		dictionary49[typeof(string)] = Method03036;
		dictionary49[typeof(object)] = Method03039;
		dictionary49[typeof(byte[])] = Method03038;
		dictionary49[typeof(IntPtr)] = Method03045;
		dictionary49[typeof(Class105)] = Method03043;
		dictionary49[typeof(Class031)] = Method03040;
	}

	private bool Method03035(IntPtr intPtr620, int number1766)
	{
		return Class383.Method07632(intPtr620, number1766) == Enum082.LUA_TNUMBER || Class383.Method07556(intPtr620, number1766);
	}

	private bool Method03036(IntPtr intPtr621, int number1767)
	{
		return Class383.Method07632(intPtr621, number1767) == Enum082.LUA_TSTRING || Class383.Method07579(intPtr621, number1767);
	}

	public Delegate033 Method03037(Type type77)
	{
		if (type77.IsByRef)
		{
			type77 = type77.GetElementType();
		}
		Type underlyingType = Nullable.GetUnderlyingType(type77);
		if (underlyingType != null)
		{
			type77 = underlyingType;
		}
		Delegate033 value;
		if (!dictionary49.TryGetValue(type77, out value))
		{
			value = Method03047(type77);
			dictionary49.Add(type77, value);
		}
		return value;
	}

	private bool Method03038(IntPtr intPtr622, int number1768)
	{
		return Class383.Method07632(intPtr622, number1768) == Enum082.LUA_TSTRING || Class383.Method07579(intPtr622, number1768) || (Class383.Method07632(intPtr622, number1768) == Enum082.LUA_TUSERDATA && class334_5.Method06504(intPtr622, number1768) is byte[]);
	}

	private static bool Method03039(IntPtr intPtr623, int number1769)
	{
		return true;
	}

	private bool Method03040(IntPtr intPtr624, int number1770)
	{
		return Class383.Method07579(intPtr624, number1770) || Class383.Method07603(intPtr624, number1770) || (Class383.Method07632(intPtr624, number1770) == Enum082.LUA_TUSERDATA && class334_5.Method06504(intPtr624, number1770) is Class031);
	}

	private bool Method03041(IntPtr intPtr625, int number1771)
	{
		return Class383.Method07632(intPtr625, number1771) == Enum082.LUA_TBOOLEAN;
	}

	private bool Method03042(IntPtr intPtr626, int number1772)
	{
		return Class383.Method07632(intPtr626, number1772) != Enum082.LUA_TUSERDATA && class334_5.Method06523(intPtr626, number1772);
	}

	private bool Method03043(IntPtr intPtr627, int number1773)
	{
		return Class383.Method07579(intPtr627, number1773) || Class383.Method07596(intPtr627, number1773) || (Class383.Method07632(intPtr627, number1773) == Enum082.LUA_TUSERDATA && class334_5.Method06504(intPtr627, number1773) is Class105);
	}

	private bool Method03044(IntPtr intPtr628, int number1774)
	{
		return Class383.Method07632(intPtr628, number1774) == Enum082.LUA_TNUMBER || Class383.Method07510(intPtr628, number1774);
	}

	private bool Method03045(IntPtr intPtr629, int number1775)
	{
		return Class383.Method07632(intPtr629, number1775) == Enum082.LUA_TLIGHTUSERDATA;
	}

	private bool Method03046(IntPtr intPtr630, int number1776)
	{
		return Class383.Method07632(intPtr630, number1776) == Enum082.LUA_TBOOLEAN;
	}

	private Delegate033 Method03047(Type type78)
	{
		Class146 class146_1 = new Class146();
		class146_1.type19 = type78;
		class146_1.class145_1 = this;
		class146_1.delegate033_1 = class146_1.Method03022;
		if (!class146_1.type19.Method06000() && typeof(Delegate).IsAssignableFrom(class146_1.type19))
		{
			return class146_1.Method03032;
		}
		if (class146_1.type19.Method05998())
		{
			return class146_1.delegate033_1;
		}
		if (class146_1.type19.Method06002())
		{
			return class146_1.Method03031;
		}
		if (class146_1.type19.Method06003() && class146_1.type19.GetConstructor(Type.EmptyTypes) != null)
		{
			return class146_1.Method03026;
		}
		if (class146_1.type19.Method05997())
		{
			return class146_1.Method03023;
		}
		if (class146_1.type19.IsArray)
		{
			return class146_1.Method03029;
		}
		return class146_1.Method03024;
	}

	private bool Method03048(IntPtr intPtr631, int number1777)
	{
		return Class383.Method07632(intPtr631, number1777) == Enum082.LUA_TNUMBER || class334_5.Method06523(intPtr631, number1777);
	}

	private bool Method03049(IntPtr intPtr632, int number1778)
	{
		return Class383.Method07632(intPtr632, number1778) == Enum082.LUA_TTHREAD || Class383.Method07629(intPtr632, number1778);
	}

	private bool Method03050(IntPtr intPtr633, int number1779)
	{
		return Class383.Method07632(intPtr633, number1779) == Enum082.LUA_TNUMBER;
	}

	private bool Method03051(IntPtr intPtr634, int number1780)
	{
		return Class383.Method07632(intPtr634, number1780) == Enum082.LUA_TTABLE || Class383.Method07556(intPtr634, number1780);
	}

	private Delegate033 Method03052(Type type79)
	{
		Class146 class146_2 = new Class146();
		class146_2.type19 = type79;
		class146_2.class145_1 = this;
		class146_2.delegate033_1 = class146_2.Method03022;
		if (!class146_2.type19.Method06000() && typeof(Delegate).IsAssignableFrom(class146_2.type19))
		{
			return class146_2.Method03032;
		}
		if (class146_2.type19.Method05998())
		{
			return class146_2.delegate033_1;
		}
		if (class146_2.type19.Method06002())
		{
			return class146_2.Method03031;
		}
		if (class146_2.type19.Method06003() && class146_2.type19.GetConstructor(Type.EmptyTypes) != null)
		{
			return class146_2.Method03026;
		}
		if (class146_2.type19.Method05997())
		{
			return class146_2.Method03023;
		}
		if (class146_2.type19.IsArray)
		{
			return class146_2.Method03021;
		}
		return class146_2.Method03028;
	}
}
