using System;
using UnityEngine;

public static class Class140
{
	public static void Method02972(Class334 class334_23, IntPtr intPtr559, int number1688, out Vector2 vector2_107)
	{
		vector2_107 = default(Vector2);
		int num = Class383.Method07605(intPtr559);
		if (Class089.Method02084(intPtr559, number1688, "x"))
		{
			class334_23.Method00607(intPtr559, num + 1, out vector2_107.x);
		}
		Class383.Method07634(intPtr559, 1);
		if (Class089.Method02084(intPtr559, number1688, "y"))
		{
			class334_23.Method00607(intPtr559, num + 1, out vector2_107.y);
		}
		Class383.Method07634(intPtr559, 1);
	}

	public static bool Method02973(IntPtr intPtr560, int number1689, Vector2 vector2_108)
	{
		if (!Class383.Method07503(intPtr560, number1689, vector2_108.x, vector2_108.y))
		{
			return false;
		}
		return true;
	}

	public static bool Method02972(IntPtr intPtr561, int number1690, out Vector2 vector2_109)
	{
		vector2_109 = default(Vector2);
		float number3410 = 0f;
		float number3411 = 0f;
		if (!Class383.Method07546(intPtr561, number1690, out number3410, out number3411))
		{
			return false;
		}
		vector2_109.x = number3410;
		vector2_109.y = number3411;
		return true;
	}

	public static void Method02972(Class334 class334_24, IntPtr intPtr562, int number1691, out Vector3 vector3_277)
	{
		vector3_277 = default(Vector3);
		int num = Class383.Method07605(intPtr562);
		if (Class089.Method02084(intPtr562, number1691, "x"))
		{
			class334_24.Method00607(intPtr562, num + 1, out vector3_277.x);
		}
		Class383.Method07634(intPtr562, 1);
		if (Class089.Method02084(intPtr562, number1691, "y"))
		{
			class334_24.Method00607(intPtr562, num + 1, out vector3_277.y);
		}
		Class383.Method07634(intPtr562, 1);
		if (Class089.Method02084(intPtr562, number1691, "z"))
		{
			class334_24.Method00607(intPtr562, num + 1, out vector3_277.z);
		}
		Class383.Method07634(intPtr562, 1);
	}

	public static bool Method02973(IntPtr intPtr563, int number1692, Vector3 vector3_278)
	{
		if (!Class383.Method07524(intPtr563, number1692, vector3_278.x, vector3_278.y, vector3_278.z))
		{
			return false;
		}
		return true;
	}

	public static bool Method02972(IntPtr intPtr564, int number1693, out Vector3 vector3_279)
	{
		vector3_279 = default(Vector3);
		float number3412 = 0f;
		float number3413 = 0f;
		float number3414 = 0f;
		if (!Class383.Method07633(intPtr564, number1693, out number3412, out number3413, out number3414))
		{
			return false;
		}
		vector3_279.x = number3412;
		vector3_279.y = number3413;
		vector3_279.z = number3414;
		return true;
	}

	public static void Method02972(Class334 class334_25, IntPtr intPtr565, int number1694, out Vector4 vector4_33)
	{
		vector4_33 = default(Vector4);
		int num = Class383.Method07605(intPtr565);
		if (Class089.Method02084(intPtr565, number1694, "x"))
		{
			class334_25.Method00607(intPtr565, num + 1, out vector4_33.x);
		}
		Class383.Method07634(intPtr565, 1);
		if (Class089.Method02084(intPtr565, number1694, "y"))
		{
			class334_25.Method00607(intPtr565, num + 1, out vector4_33.y);
		}
		Class383.Method07634(intPtr565, 1);
		if (Class089.Method02084(intPtr565, number1694, "z"))
		{
			class334_25.Method00607(intPtr565, num + 1, out vector4_33.z);
		}
		Class383.Method07634(intPtr565, 1);
		if (Class089.Method02084(intPtr565, number1694, "w"))
		{
			class334_25.Method00607(intPtr565, num + 1, out vector4_33.w);
		}
		Class383.Method07634(intPtr565, 1);
	}

	public static bool Method02973(IntPtr intPtr566, int number1695, Vector4 vector4_34)
	{
		if (!Class383.Method07572(intPtr566, number1695, vector4_34.x, vector4_34.y, vector4_34.z, vector4_34.w))
		{
			return false;
		}
		return true;
	}

	public static bool Method02972(IntPtr intPtr567, int number1696, out Vector4 vector4_35)
	{
		vector4_35 = default(Vector4);
		float number3415 = 0f;
		float number3416 = 0f;
		float number3417 = 0f;
		float number3418 = 0f;
		if (!Class383.Method07517(intPtr567, number1696, out number3415, out number3416, out number3417, out number3418))
		{
			return false;
		}
		vector4_35.x = number3415;
		vector4_35.y = number3416;
		vector4_35.z = number3417;
		vector4_35.w = number3418;
		return true;
	}

	public static void Method02972(Class334 class334_26, IntPtr intPtr568, int number1697, out Color color62)
	{
		color62 = default(Color);
		int num = Class383.Method07605(intPtr568);
		if (Class089.Method02084(intPtr568, number1697, "r"))
		{
			class334_26.Method00607(intPtr568, num + 1, out color62.r);
		}
		Class383.Method07634(intPtr568, 1);
		if (Class089.Method02084(intPtr568, number1697, "g"))
		{
			class334_26.Method00607(intPtr568, num + 1, out color62.g);
		}
		Class383.Method07634(intPtr568, 1);
		if (Class089.Method02084(intPtr568, number1697, "b"))
		{
			class334_26.Method00607(intPtr568, num + 1, out color62.b);
		}
		Class383.Method07634(intPtr568, 1);
		if (Class089.Method02084(intPtr568, number1697, "a"))
		{
			class334_26.Method00607(intPtr568, num + 1, out color62.a);
		}
		Class383.Method07634(intPtr568, 1);
	}

	public static bool Method02973(IntPtr intPtr569, int number1698, Color color63)
	{
		if (!Class383.Method07572(intPtr569, number1698, color63.r, color63.g, color63.b, color63.a))
		{
			return false;
		}
		return true;
	}

	public static bool Method02972(IntPtr intPtr570, int number1699, out Color color64)
	{
		color64 = default(Color);
		float number3419 = 0f;
		float number3420 = 0f;
		float number3421 = 0f;
		float number3422 = 0f;
		if (!Class383.Method07517(intPtr570, number1699, out number3419, out number3420, out number3421, out number3422))
		{
			return false;
		}
		color64.r = number3419;
		color64.g = number3420;
		color64.b = number3421;
		color64.a = number3422;
		return true;
	}

	public static void Method02972(Class334 class334_27, IntPtr intPtr571, int number1700, out Quaternion rotation36)
	{
		rotation36 = default(Quaternion);
		int num = Class383.Method07605(intPtr571);
		if (Class089.Method02084(intPtr571, number1700, "x"))
		{
			class334_27.Method00607(intPtr571, num + 1, out rotation36.x);
		}
		Class383.Method07634(intPtr571, 1);
		if (Class089.Method02084(intPtr571, number1700, "y"))
		{
			class334_27.Method00607(intPtr571, num + 1, out rotation36.y);
		}
		Class383.Method07634(intPtr571, 1);
		if (Class089.Method02084(intPtr571, number1700, "z"))
		{
			class334_27.Method00607(intPtr571, num + 1, out rotation36.z);
		}
		Class383.Method07634(intPtr571, 1);
		if (Class089.Method02084(intPtr571, number1700, "w"))
		{
			class334_27.Method00607(intPtr571, num + 1, out rotation36.w);
		}
		Class383.Method07634(intPtr571, 1);
	}

	public static bool Method02973(IntPtr intPtr572, int number1701, Quaternion rotation37)
	{
		if (!Class383.Method07572(intPtr572, number1701, rotation37.x, rotation37.y, rotation37.z, rotation37.w))
		{
			return false;
		}
		return true;
	}

	public static bool Method02972(IntPtr intPtr573, int number1702, out Quaternion rotation38)
	{
		rotation38 = default(Quaternion);
		float number3423 = 0f;
		float number3424 = 0f;
		float number3425 = 0f;
		float number3426 = 0f;
		if (!Class383.Method07517(intPtr573, number1702, out number3423, out number3424, out number3425, out number3426))
		{
			return false;
		}
		rotation38.x = number3423;
		rotation38.y = number3424;
		rotation38.z = number3425;
		rotation38.w = number3426;
		return true;
	}

	public static void Method02972(Class334 class334_28, IntPtr intPtr574, int number1703, out Ray ray8)
	{
		ray8 = default(Ray);
		int num = Class383.Method07605(intPtr574);
		if (Class089.Method02084(intPtr574, number1703, "origin"))
		{
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2 = ray8.origin;
			class334_28.Method00607(intPtr574, num + 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			ray8.origin = IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
		}
		Class383.Method07634(intPtr574, 1);
		if (Class089.Method02084(intPtr574, number1703, "direction"))
		{
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3 = ray8.direction;
			class334_28.Method00607(intPtr574, num + 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
			ray8.direction = IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3;
		}
		Class383.Method07634(intPtr574, 1);
	}

	public static bool Method02973(IntPtr intPtr575, int number1704, Ray ray9)
	{
		if (!Method02973(intPtr575, number1704, ray9.origin))
		{
			return false;
		}
		if (!Method02973(intPtr575, number1704 + 12, ray9.direction))
		{
			return false;
		}
		return true;
	}

	public static bool Method02972(IntPtr intPtr576, int number1705, out Ray ray10)
	{
		ray10 = default(Ray);
		Vector3 JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII2 = ray10.origin;
		if (!Method02972(intPtr576, number1705, out JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII2))
		{
			return false;
		}
		ray10.origin = JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII2;
		Vector3 JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII3 = ray10.direction;
		if (!Method02972(intPtr576, number1705 + 12, out JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII3))
		{
			return false;
		}
		ray10.direction = JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII3;
		return true;
	}

	public static void Method02972(Class334 class334_29, IntPtr intPtr577, int number1706, out Bounds bounds17)
	{
		bounds17 = default(Bounds);
		int num = Class383.Method07605(intPtr577);
		if (Class089.Method02084(intPtr577, number1706, "center"))
		{
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2 = bounds17.center;
			class334_29.Method00607(intPtr577, num + 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			bounds17.center = IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
		}
		Class383.Method07634(intPtr577, 1);
		if (Class089.Method02084(intPtr577, number1706, "extents"))
		{
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3 = bounds17.extents;
			class334_29.Method00607(intPtr577, num + 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
			bounds17.extents = IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3;
		}
		Class383.Method07634(intPtr577, 1);
	}

	public static bool Method02973(IntPtr intPtr578, int number1707, Bounds bounds18)
	{
		if (!Method02973(intPtr578, number1707, bounds18.center))
		{
			return false;
		}
		if (!Method02973(intPtr578, number1707 + 12, bounds18.extents))
		{
			return false;
		}
		return true;
	}

	public static bool Method02972(IntPtr intPtr579, int number1708, out Bounds bounds19)
	{
		bounds19 = default(Bounds);
		Vector3 JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII2 = bounds19.center;
		if (!Method02972(intPtr579, number1708, out JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII2))
		{
			return false;
		}
		bounds19.center = JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII2;
		Vector3 JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII3 = bounds19.extents;
		if (!Method02972(intPtr579, number1708 + 12, out JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII3))
		{
			return false;
		}
		bounds19.extents = JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII3;
		return true;
	}

	public static void Method02972(Class334 class334_30, IntPtr intPtr580, int number1709, out Ray2D ray2D1)
	{
		ray2D1 = default(Ray2D);
		int num = Class383.Method07605(intPtr580);
		if (Class089.Method02084(intPtr580, number1709, "origin"))
		{
			Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2 = ray2D1.origin;
			class334_30.Method00607(intPtr580, num + 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			ray2D1.origin = IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
		}
		Class383.Method07634(intPtr580, 1);
		if (Class089.Method02084(intPtr580, number1709, "direction"))
		{
			Vector2 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3 = ray2D1.direction;
			class334_30.Method00607(intPtr580, num + 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
			ray2D1.direction = IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3;
		}
		Class383.Method07634(intPtr580, 1);
	}

	public static bool Method02973(IntPtr intPtr581, int number1710, Ray2D ray2D2)
	{
		if (!Method02973(intPtr581, number1710, ray2D2.origin))
		{
			return false;
		}
		if (!Method02973(intPtr581, number1710 + 8, ray2D2.direction))
		{
			return false;
		}
		return true;
	}

	public static bool Method02972(IntPtr intPtr582, int number1711, out Ray2D ray2D3)
	{
		ray2D3 = default(Ray2D);
		Vector2 JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII2 = ray2D3.origin;
		if (!Method02972(intPtr582, number1711, out JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII2))
		{
			return false;
		}
		ray2D3.origin = JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII2;
		Vector2 JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII3 = ray2D3.direction;
		if (!Method02972(intPtr582, number1711 + 8, out JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII3))
		{
			return false;
		}
		ray2D3.direction = JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII3;
		return true;
	}

	public static bool Method02973(IntPtr intPtr583, int number1712, byte byteValue222)
	{
		return Class383.Method07544(intPtr583, number1712, byteValue222);
	}

	public static bool Method02972(IntPtr intPtr584, int number1713, out byte byteValue223)
	{
		return Class383.Method07521(intPtr584, number1713, out byteValue223);
	}

	public static bool Method02973(IntPtr intPtr585, int number1714, sbyte sbyteValue11)
	{
		return Class383.Method07544(intPtr585, number1714, (byte)sbyteValue11);
	}

	public static bool Method02972(IntPtr intPtr586, int number1715, out sbyte sbyteValue12)
	{
		byte JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII2;
		bool result = Class383.Method07521(intPtr586, number1715, out JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII2);
		sbyteValue12 = (sbyte)JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII2;
		return result;
	}

	public static bool Method02973(IntPtr intPtr587, int number1716, short shortValue17)
	{
		return Class383.Method07525(intPtr587, number1716, shortValue17);
	}

	public static bool Method02972(IntPtr intPtr588, int number1717, out short shortValue18)
	{
		return Class383.Method07536(intPtr588, number1717, out shortValue18);
	}

	public static bool Method02973(IntPtr intPtr589, int number1718, ushort ushortValue10)
	{
		return Class383.Method07525(intPtr589, number1718, (short)ushortValue10);
	}

	public static bool Method02972(IntPtr intPtr590, int number1719, out ushort ushortValue11)
	{
		short JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII2;
		bool result = Class383.Method07536(intPtr590, number1719, out JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII2);
		ushortValue11 = (ushort)JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII2;
		return result;
	}

	public static bool Method02973(IntPtr intPtr591, int number1720, int number1721)
	{
		return Class383.Method07553(intPtr591, number1720, number1721);
	}

	public static bool Method02972(IntPtr intPtr592, int number1722, out int number1723)
	{
		return Class383.Method07617(intPtr592, number1722, out number1723);
	}

	public static bool Method02973(IntPtr intPtr593, int number1724, uint uintValue20)
	{
		return Class383.Method07553(intPtr593, number1724, (int)uintValue20);
	}

	public static bool Method02972(IntPtr intPtr594, int number1725, out uint uintValue21)
	{
		int JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII2;
		bool result = Class383.Method07617(intPtr594, number1725, out JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII2);
		uintValue21 = (uint)JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII2;
		return result;
	}

	public static bool Method02973(IntPtr intPtr595, int number1726, long longValue44)
	{
		return Class383.Method07586(intPtr595, number1726, longValue44);
	}

	public static bool Method02972(IntPtr intPtr596, int number1727, out long longValue45)
	{
		return Class383.Method07626(intPtr596, number1727, out longValue45);
	}

	public static bool Method02973(IntPtr intPtr597, int number1728, ulong ulongValue15)
	{
		return Class383.Method07586(intPtr597, number1728, (long)ulongValue15);
	}

	public static bool Method02972(IntPtr intPtr598, int number1729, out ulong ulongValue16)
	{
		long JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII2;
		bool result = Class383.Method07626(intPtr598, number1729, out JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII2);
		ulongValue16 = (ulong)JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII2;
		return result;
	}

	public static bool Method02973(IntPtr intPtr599, int number1730, float number1731)
	{
		return Class383.Method07533(intPtr599, number1730, number1731);
	}

	public static bool Method02972(IntPtr intPtr600, int number1732, out float number1733)
	{
		return Class383.Method07582(intPtr600, number1732, out number1733);
	}

	public static bool Method02973(IntPtr intPtr601, int number1734, double doubleValue16)
	{
		return Class383.Method07598(intPtr601, number1734, doubleValue16);
	}

	public static bool Method02972(IntPtr intPtr602, int number1735, out double doubleValue17)
	{
		return Class383.Method07545(intPtr602, number1735, out doubleValue17);
	}

	public static bool Method02973(IntPtr intPtr603, int number1736, decimal decimalValue14)
	{
		return Class383.Method07554(intPtr603, number1736, ref decimalValue14);
	}

	public static bool Method02972(IntPtr intPtr604, int number1737, out decimal decimalValue15)
	{
		byte byteValue310;
		byte byteValue311;
		int number3427;
		ulong ulongValue23;
		if (!Class383.Method07574(intPtr604, number1737, out byteValue310, out byteValue311, out number3427, out ulongValue23))
		{
			decimalValue15 = 0m;
			return false;
		}
		decimalValue15 = new decimal((int)(ulongValue23 & 0xFFFFFFFFu), (int)(ulongValue23 >> 32), number3427, (byteValue311 & 0x80) != 0, byteValue310);
		return true;
	}

	public static bool Method02974(Type type76)
	{
		return type76.Method05997() && !type76.Method05998() && !type76.Method05999();
	}
}
