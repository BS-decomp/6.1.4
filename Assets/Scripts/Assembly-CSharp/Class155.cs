using System.Diagnostics;
using UnityEngine;

public static class Class155
{
	[DebuggerStepThrough]
	[DebuggerHidden]
	public static float Method03279(float number1823, float number1825, float number1824)
	{
		return number1823 * (1f - number1824) + number1825 * number1824;
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public static int Method03280(int number1827, int number1826)
	{
		return (number1827 >= 0) ? ((number1827 >= number1826) ? (number1826 - 1) : number1827) : 0;
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static int Method03281(int number1829, int number1828)
	{
		if (number1828 < 1)
		{
			return 0;
		}
		while (number1829 < 0)
		{
			number1829 += number1828;
		}
		while (number1829 >= number1828)
		{
			number1829 -= number1828;
		}
		return number1829;
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public static float Method03282(float number1830)
	{
		while (number1830 > 180f)
		{
			number1830 -= 360f;
		}
		while (number1830 < -180f)
		{
			number1830 += 360f;
		}
		return number1830;
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public static float Method03283(float number1831)
	{
		return number1831 - (float)Mathf.FloorToInt(number1831);
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static int Method03284(char value244)
	{
		switch (value244)
		{
		case '0':
			return 0;
		case '1':
			return 1;
		case '2':
			return 2;
		case '3':
			return 3;
		case '4':
			return 4;
		case '5':
			return 5;
		case '6':
			return 6;
		case '7':
			return 7;
		case '8':
			return 8;
		case '9':
			return 9;
		case 'A':
		case 'a':
			return 10;
		case 'B':
		case 'b':
			return 11;
		case 'C':
		case 'c':
			return 12;
		case 'D':
		case 'd':
			return 13;
		case 'E':
		case 'e':
			return 14;
		case 'F':
		case 'f':
			return 15;
		default:
			return 15;
		}
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public static char Method03285(int number1832)
	{
		if (number1832 > 15)
		{
			return 'F';
		}
		if (number1832 < 10)
		{
			return (char)(48 + number1832);
		}
		return (char)(65 + number1832 - 10);
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public static string Method03286(int number1833)
	{
		number1833 &= 0xFF;
		return number1833.ToString("X2");
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static string Method03287(int number1834)
	{
		number1834 &= 0xFFFFFF;
		return number1834.ToString("X6");
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public static string Method03288(int number1835)
	{
		return number1835.ToString("X8");
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static int Method03289(Color color72)
	{
		int num = 0;
		num |= Mathf.RoundToInt(color72.r * 255f) << 24;
		num |= Mathf.RoundToInt(color72.g * 255f) << 16;
		num |= Mathf.RoundToInt(color72.b * 255f) << 8;
		return num | Mathf.RoundToInt(color72.a * 255f);
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static Color Method03290(int number1836)
	{
		float num = 1f / 255f;
		Color black = Color.black;
		black.r = num * (float)((number1836 >> 24) & 0xFF);
		black.g = num * (float)((number1836 >> 16) & 0xFF);
		black.b = num * (float)((number1836 >> 8) & 0xFF);
		black.a = num * (float)(number1836 & 0xFF);
		return black;
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public static string Method03291(int number1837, int number1838)
	{
		string text = string.Empty;
		int num = number1838;
		while (num > 0)
		{
			if (num == 8 || num == 16 || num == 24)
			{
				text += " ";
			}
			text += (((number1837 & (1 << --num)) == 0) ? '0' : '1');
		}
		return text;
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static Color Method03292(uint uintValue22)
	{
		return Method03290((int)uintValue22);
	}

	public static Rect Method03293(Rect rect18, int number1840, int number1839)
	{
		Rect result = rect18;
		if ((float)number1840 != 0f && (float)number1839 != 0f)
		{
			result.xMin = rect18.xMin / (float)number1840;
			result.xMax = rect18.xMax / (float)number1840;
			result.yMin = 1f - rect18.yMax / (float)number1839;
			result.yMax = 1f - rect18.yMin / (float)number1839;
		}
		return result;
	}

	public static Rect Method03294(Rect rect19, int number1842, int number1841, bool flag916)
	{
		Rect result = rect19;
		if (flag916)
		{
			result.xMin = Mathf.RoundToInt(rect19.xMin * (float)number1842);
			result.xMax = Mathf.RoundToInt(rect19.xMax * (float)number1842);
			result.yMin = Mathf.RoundToInt((1f - rect19.yMax) * (float)number1841);
			result.yMax = Mathf.RoundToInt((1f - rect19.yMin) * (float)number1841);
		}
		else
		{
			result.xMin = rect19.xMin * (float)number1842;
			result.xMax = rect19.xMax * (float)number1842;
			result.yMin = (1f - rect19.yMax) * (float)number1841;
			result.yMax = (1f - rect19.yMin) * (float)number1841;
		}
		return result;
	}

	public static Rect Method03093(Rect rect20)
	{
		rect20.xMin = Mathf.RoundToInt(rect20.xMin);
		rect20.yMin = Mathf.RoundToInt(rect20.yMin);
		rect20.xMax = Mathf.RoundToInt(rect20.xMax);
		rect20.yMax = Mathf.RoundToInt(rect20.yMax);
		return rect20;
	}

	public static Rect Method03093(Rect rect21, int number1844, int number1843)
	{
		rect21 = Method03294(rect21, number1844, number1843, true);
		rect21.xMin = Mathf.RoundToInt(rect21.xMin);
		rect21.yMin = Mathf.RoundToInt(rect21.yMin);
		rect21.xMax = Mathf.RoundToInt(rect21.xMax);
		rect21.yMax = Mathf.RoundToInt(rect21.yMax);
		return Method03293(rect21, number1844, number1843);
	}

	public static Vector2 Method03295(Vector2 vector2_116, Vector2 vector2_115, Vector2 vector2_118, Vector2 vector2_117)
	{
		Vector2 zero = Vector2.zero;
		float num = vector2_115.x - vector2_116.x;
		float num2 = vector2_115.y - vector2_116.y;
		float num3 = vector2_117.x - vector2_118.x;
		float num4 = vector2_117.y - vector2_118.y;
		if (num > num3)
		{
			float num5 = num - num3;
			vector2_118.x -= num5;
			vector2_117.x += num5;
		}
		if (num2 > num4)
		{
			float num6 = num2 - num4;
			vector2_118.y -= num6;
			vector2_117.y += num6;
		}
		if (vector2_116.x < vector2_118.x)
		{
			zero.x += vector2_118.x - vector2_116.x;
		}
		if (vector2_115.x > vector2_117.x)
		{
			zero.x -= vector2_115.x - vector2_117.x;
		}
		if (vector2_116.y < vector2_118.y)
		{
			zero.y += vector2_118.y - vector2_116.y;
		}
		if (vector2_115.y > vector2_117.y)
		{
			zero.y -= vector2_115.y - vector2_117.y;
		}
		return zero;
	}

	public static Bounds Method03296(Transform transform191)
	{
		if (transform191 != null)
		{
			MonoBehaviour301[] componentsInChildren = transform191.GetComponentsInChildren<MonoBehaviour301>();
			if (componentsInChildren.Length == 0)
			{
				return new Bounds(transform191.position, Vector3.zero);
			}
			Vector3 center = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
			Vector3 point = new Vector3(float.MinValue, float.MinValue, float.MinValue);
			int i = 0;
			for (int num = componentsInChildren.Length; i < num; i++)
			{
				MonoBehaviour301 monoBehaviour301_57 = componentsInChildren[i];
				if (!monoBehaviour301_57.enabled)
				{
					continue;
				}
				Vector3[] array = monoBehaviour301_57.Method00915();
				for (int j = 0; j < 4; j++)
				{
					Vector3 vector = array[j];
					if (vector.x > point.x)
					{
						point.x = vector.x;
					}
					if (vector.y > point.y)
					{
						point.y = vector.y;
					}
					if (vector.z > point.z)
					{
						point.z = vector.z;
					}
					if (vector.x < center.x)
					{
						center.x = vector.x;
					}
					if (vector.y < center.y)
					{
						center.y = vector.y;
					}
					if (vector.z < center.z)
					{
						center.z = vector.z;
					}
				}
			}
			Bounds result = new Bounds(center, Vector3.zero);
			result.Encapsulate(point);
			return result;
		}
		return new Bounds(Vector3.zero, Vector3.zero);
	}

	public static Bounds Method03297(Transform transform192)
	{
		return Method03297(transform192, transform192, !transform192.gameObject.activeSelf);
	}

	public static Bounds Method03297(Transform transform193, bool flag917)
	{
		return Method03297(transform193, transform193, flag917);
	}

	public static Bounds Method03297(Transform transform194, Transform transform195)
	{
		return Method03297(transform194, transform195, !transform195.gameObject.activeSelf);
	}

	public static Bounds Method03297(Transform transform196, Transform transform197, bool flag918, bool flag919 = true)
	{
		if (transform197 != null && transform196 != null)
		{
			bool flag1496 = false;
			Matrix4x4 matrix4x4_5 = transform196.worldToLocalMatrix;
			Vector3 vector3_571 = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
			Vector3 vector3_572 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
			Method03297(transform197, flag918, true, ref matrix4x4_5, ref vector3_571, ref vector3_572, ref flag1496, flag919);
			if (flag1496)
			{
				Bounds result = new Bounds(vector3_571, Vector3.zero);
				result.Encapsulate(vector3_572);
				return result;
			}
		}
		return new Bounds(Vector3.zero, Vector3.zero);
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	private static void Method03297(Transform transform198, bool flag921, bool flag920, ref Matrix4x4 matrix4x4_4, ref Vector3 vector3_288, ref Vector3 vector3_287, ref bool flag922, bool flag923)
	{
		if (transform198 == null || (!flag921 && !Class147.Method01027(transform198.gameObject)))
		{
			return;
		}
		MonoBehaviour416 monoBehaviour416_40 = ((!flag920) ? transform198.GetComponent<MonoBehaviour416>() : null);
		if (monoBehaviour416_40 != null && !monoBehaviour416_40.enabled)
		{
			return;
		}
		if (monoBehaviour416_40 != null && monoBehaviour416_40.Method07042() != MonoBehaviour093.Enum021.None)
		{
			Vector3[] array = monoBehaviour416_40.Method00915();
			for (int i = 0; i < 4; i++)
			{
				Vector3 vector = matrix4x4_4.MultiplyPoint3x4(array[i]);
				if (vector.x > vector3_287.x)
				{
					vector3_287.x = vector.x;
				}
				if (vector.y > vector3_287.y)
				{
					vector3_287.y = vector.y;
				}
				if (vector.z > vector3_287.z)
				{
					vector3_287.z = vector.z;
				}
				if (vector.x < vector3_288.x)
				{
					vector3_288.x = vector.x;
				}
				if (vector.y < vector3_288.y)
				{
					vector3_288.y = vector.y;
				}
				if (vector.z < vector3_288.z)
				{
					vector3_288.z = vector.z;
				}
				flag922 = true;
			}
			return;
		}
		MonoBehaviour301 component = transform198.GetComponent<MonoBehaviour301>();
		if (component != null && component.enabled)
		{
			Vector3[] array2 = component.Method00915();
			for (int j = 0; j < 4; j++)
			{
				Vector3 vector2 = matrix4x4_4.MultiplyPoint3x4(array2[j]);
				if (vector2.x > vector3_287.x)
				{
					vector3_287.x = vector2.x;
				}
				if (vector2.y > vector3_287.y)
				{
					vector3_287.y = vector2.y;
				}
				if (vector2.z > vector3_287.z)
				{
					vector3_287.z = vector2.z;
				}
				if (vector2.x < vector3_288.x)
				{
					vector3_288.x = vector2.x;
				}
				if (vector2.y < vector3_288.y)
				{
					vector3_288.y = vector2.y;
				}
				if (vector2.z < vector3_288.z)
				{
					vector3_288.z = vector2.z;
				}
				flag922 = true;
			}
			if (!flag923)
			{
				return;
			}
		}
		int k = 0;
		for (int childCount = transform198.childCount; k < childCount; k++)
		{
			Method03297(transform198.GetChild(k), flag921, false, ref matrix4x4_4, ref vector3_288, ref vector3_287, ref flag922, true);
		}
	}

	public static Vector3 Method03298(ref Vector3 vector3_289, float number1846, float number1845)
	{
		if (number1845 > 1f)
		{
			number1845 = 1f;
		}
		float f = 1f - number1846 * 0.001f;
		int num = Mathf.RoundToInt(number1845 * 1000f);
		float num2 = Mathf.Pow(f, num);
		Vector3 vector = vector3_289 * ((num2 - 1f) / Mathf.Log(f));
		vector3_289 *= num2;
		return vector * 0.06f;
	}

	public static Vector2 Method03298(ref Vector2 vector2_119, float number1848, float number1847)
	{
		if (number1847 > 1f)
		{
			number1847 = 1f;
		}
		float f = 1f - number1848 * 0.001f;
		int num = Mathf.RoundToInt(number1847 * 1000f);
		float num2 = Mathf.Pow(f, num);
		Vector2 vector = vector2_119 * ((num2 - 1f) / Mathf.Log(f));
		vector2_119 *= num2;
		return vector * 0.06f;
	}

	public static float Method03299(float number1850, float number1849)
	{
		if (number1849 > 1f)
		{
			number1849 = 1f;
		}
		int num = Mathf.RoundToInt(number1849 * 1000f);
		number1849 = 0.001f * number1850;
		float num2 = 0f;
		for (int i = 0; i < num; i++)
		{
			num2 = Mathf.Lerp(num2, 1f, number1849);
		}
		return num2;
	}

	public static float Method03299(float number1851, float number1853, float number1854, float number1852)
	{
		if (number1852 > 1f)
		{
			number1852 = 1f;
		}
		int num = Mathf.RoundToInt(number1852 * 1000f);
		number1852 = 0.001f * number1854;
		for (int i = 0; i < num; i++)
		{
			number1851 = Mathf.Lerp(number1851, number1853, number1852);
		}
		return number1851;
	}

	public static Vector2 Method03299(Vector2 vector2_120, Vector2 vector2_121, float number1856, float number1855)
	{
		return Vector2.Lerp(vector2_120, vector2_121, Method03299(number1856, number1855));
	}

	public static Vector3 Method03299(Vector3 vector3_290, Vector3 vector3_291, float number1858, float number1857)
	{
		return Vector3.Lerp(vector3_290, vector3_291, Method03299(number1858, number1857));
	}

	public static Quaternion Method03299(Quaternion rotation39, Quaternion rotation40, float number1860, float number1859)
	{
		return Quaternion.Slerp(rotation39, rotation40, Method03299(number1860, number1859));
	}

	public static float Method03300(float number1861, float number1862, float number1863)
	{
		float num = Method03282(number1862 - number1861);
		if (Mathf.Abs(num) > number1863)
		{
			num = number1863 * Mathf.Sign(num);
		}
		return number1861 + num;
	}

	private static float Method03301(Vector2 vector2_123, Vector2 vector2_122, Vector2 vector2_124)
	{
		float sqrMagnitude = (vector2_124 - vector2_122).sqrMagnitude;
		if (sqrMagnitude == 0f)
		{
			return (vector2_123 - vector2_122).magnitude;
		}
		float num = Vector2.Dot(vector2_123 - vector2_122, vector2_124 - vector2_122) / sqrMagnitude;
		if (num < 0f)
		{
			return (vector2_123 - vector2_122).magnitude;
		}
		if (num > 1f)
		{
			return (vector2_123 - vector2_124).magnitude;
		}
		Vector2 vector = vector2_122 + num * (vector2_124 - vector2_122);
		return (vector2_123 - vector).magnitude;
	}

	public static float Method03302(Vector2[] arrayOfVector2_10, Vector2 vector2_125)
	{
		bool flag = false;
		int number3438 = 4;
		for (int i = 0; i < 5; i++)
		{
			Vector3 vector = arrayOfVector2_10[Method03281(i, 4)];
			Vector3 vector2 = arrayOfVector2_10[Method03281(number3438, 4)];
			if (vector.y > vector2_125.y != vector2.y > vector2_125.y && vector2_125.x < (vector2.x - vector.x) * (vector2_125.y - vector.y) / (vector2.y - vector.y) + vector.x)
			{
				flag = !flag;
			}
			number3438 = i;
		}
		if (!flag)
		{
			float num = -1f;
			for (int j = 0; j < 4; j++)
			{
				Vector3 vector3 = arrayOfVector2_10[j];
				Vector3 vector4 = arrayOfVector2_10[Method03281(j + 1, 4)];
				float num2 = Method03301(vector2_125, vector3, vector4);
				if (num2 < num || num < 0f)
				{
					num = num2;
				}
			}
			return num;
		}
		return 0f;
	}

	public static float Method03302(Vector3[] arrayOfVector3_17, Vector2 vector2_126, Camera camera48)
	{
		Vector2[] array = new Vector2[4];
		for (int i = 0; i < 4; i++)
		{
			array[i] = camera48.WorldToScreenPoint(arrayOfVector3_17[i]);
		}
		return Method03302(array, vector2_126);
	}

	public static Vector2 Method03303(MonoBehaviour301.Enum074 enum074_6)
	{
		Vector2 zero = Vector2.zero;
		switch (enum074_6)
		{
		case MonoBehaviour301.Enum074.Top:
		case MonoBehaviour301.Enum074.Center:
		case MonoBehaviour301.Enum074.Bottom:
			zero.x = 0.5f;
			break;
		case MonoBehaviour301.Enum074.TopRight:
		case MonoBehaviour301.Enum074.Right:
		case MonoBehaviour301.Enum074.BottomRight:
			zero.x = 1f;
			break;
		default:
			zero.x = 0f;
			break;
		}
		switch (enum074_6)
		{
		case MonoBehaviour301.Enum074.Left:
		case MonoBehaviour301.Enum074.Center:
		case MonoBehaviour301.Enum074.Right:
			zero.y = 0.5f;
			break;
		case MonoBehaviour301.Enum074.TopLeft:
		case MonoBehaviour301.Enum074.Top:
		case MonoBehaviour301.Enum074.TopRight:
			zero.y = 1f;
			break;
		default:
			zero.y = 0f;
			break;
		}
		return zero;
	}

	public static MonoBehaviour301.Enum074 Method03304(Vector2 vector2_127)
	{
		if (vector2_127.x == 0f)
		{
			if (vector2_127.y == 0f)
			{
				return MonoBehaviour301.Enum074.BottomLeft;
			}
			if (vector2_127.y == 1f)
			{
				return MonoBehaviour301.Enum074.TopLeft;
			}
			return MonoBehaviour301.Enum074.Left;
		}
		if (vector2_127.x == 1f)
		{
			if (vector2_127.y == 0f)
			{
				return MonoBehaviour301.Enum074.BottomRight;
			}
			if (vector2_127.y == 1f)
			{
				return MonoBehaviour301.Enum074.TopRight;
			}
			return MonoBehaviour301.Enum074.Right;
		}
		if (vector2_127.y == 0f)
		{
			return MonoBehaviour301.Enum074.Bottom;
		}
		if (vector2_127.y == 1f)
		{
			return MonoBehaviour301.Enum074.Top;
		}
		return MonoBehaviour301.Enum074.Center;
	}

	public static void Method03305(MonoBehaviour028 monoBehaviour028_5, float number1864, float number1865)
	{
		Method03306(monoBehaviour028_5, number1864, number1865);
	}

	public static void Method03306(MonoBehaviour028 monoBehaviour028_6, float number1866, float number1867)
	{
		int num = Mathf.FloorToInt(number1866 + 0.5f);
		int num2 = Mathf.FloorToInt(number1867 + 0.5f);
		monoBehaviour028_6.Method00902().localPosition += new Vector3(num, num2);
		int num3 = 0;
		if ((bool)monoBehaviour028_6.anchorPoint1.target)
		{
			num3++;
			monoBehaviour028_6.anchorPoint1.absolute += num;
		}
		if ((bool)monoBehaviour028_6.anchorPoint2.target)
		{
			num3++;
			monoBehaviour028_6.anchorPoint2.absolute += num;
		}
		if ((bool)monoBehaviour028_6.anchorPoint3.target)
		{
			num3++;
			monoBehaviour028_6.anchorPoint3.absolute += num2;
		}
		if ((bool)monoBehaviour028_6.anchorPoint4.target)
		{
			num3++;
			monoBehaviour028_6.anchorPoint4.absolute += num2;
		}
		if (num3 != 0)
		{
			monoBehaviour028_6.Method00921();
		}
	}

	public static void Method03307(MonoBehaviour301 monoBehaviour301_31, MonoBehaviour301.Enum074 enum074_7, float number1869, float number1871, int number1868, int number1870)
	{
		Method03307(monoBehaviour301_31, enum074_7, number1869, number1871, 2, 2, 100000, 100000);
	}

	public static void Method03307(MonoBehaviour301 monoBehaviour301_32, MonoBehaviour301.Enum074 enum074_8, float number1874, float number1877, int number1873, int number1875, int number1872, int number1876)
	{
		if (enum074_8 == MonoBehaviour301.Enum074.Center)
		{
			int num = Mathf.RoundToInt(number1874 - (float)monoBehaviour301_32.Method03191());
			int num2 = Mathf.RoundToInt(number1877 - (float)monoBehaviour301_32.Method05116());
			num -= num & 1;
			num2 -= num2 & 1;
			if ((num | num2) != 0)
			{
				num >>= 1;
				num2 >>= 1;
				Method03308(monoBehaviour301_32, -num, -num2, num, num2, number1873, number1875);
			}
			return;
		}
		Vector3 vector = new Vector3(number1874, number1877);
		vector = Quaternion.Inverse(monoBehaviour301_32.Method00902().localRotation) * vector;
		switch (enum074_8)
		{
		case MonoBehaviour301.Enum074.BottomLeft:
			Method03308(monoBehaviour301_32, vector.x, vector.y, 0f, 0f, number1873, number1875, number1872, number1876);
			break;
		case MonoBehaviour301.Enum074.Left:
			Method03308(monoBehaviour301_32, vector.x, 0f, 0f, 0f, number1873, number1875, number1872, number1876);
			break;
		case MonoBehaviour301.Enum074.TopLeft:
			Method03308(monoBehaviour301_32, vector.x, 0f, 0f, vector.y, number1873, number1875, number1872, number1876);
			break;
		case MonoBehaviour301.Enum074.Top:
			Method03308(monoBehaviour301_32, 0f, 0f, 0f, vector.y, number1873, number1875, number1872, number1876);
			break;
		case MonoBehaviour301.Enum074.TopRight:
			Method03308(monoBehaviour301_32, 0f, 0f, vector.x, vector.y, number1873, number1875, number1872, number1876);
			break;
		case MonoBehaviour301.Enum074.Right:
			Method03308(monoBehaviour301_32, 0f, 0f, vector.x, 0f, number1873, number1875, number1872, number1876);
			break;
		case MonoBehaviour301.Enum074.BottomRight:
			Method03308(monoBehaviour301_32, 0f, vector.y, vector.x, 0f, number1873, number1875, number1872, number1876);
			break;
		case MonoBehaviour301.Enum074.Bottom:
			Method03308(monoBehaviour301_32, 0f, vector.y, 0f, 0f, number1873, number1875, number1872, number1876);
			break;
		case MonoBehaviour301.Enum074.Center:
			break;
		}
	}

	public static void Method03308(MonoBehaviour301 monoBehaviour301_33, float number1878, float number1879, float number1880, float number1881)
	{
		Method03308(monoBehaviour301_33, number1878, number1879, number1880, number1881, 2, 2, 100000, 100000);
	}

	public static void Method03308(MonoBehaviour301 monoBehaviour301_34, float number1882, float number1883, float number1885, float number1887, int number1884, int number1886)
	{
		Method03308(monoBehaviour301_34, number1882, number1883, number1885, number1887, number1884, number1886, 100000, 100000);
	}

	public static void Method03308(MonoBehaviour301 monoBehaviour301_35, float number1889, float number1890, float number1892, float number1895, int number1891, int number1893, int number1888, int number1894)
	{
		Vector2 vector = monoBehaviour301_35.Method05471();
		Transform transform = monoBehaviour301_35.Method00902();
		Quaternion localRotation = transform.localRotation;
		int num = Mathf.FloorToInt(number1889 + 0.5f);
		int num2 = Mathf.FloorToInt(number1890 + 0.5f);
		int num3 = Mathf.FloorToInt(number1892 + 0.5f);
		int num4 = Mathf.FloorToInt(number1895 + 0.5f);
		if (vector.x == 0.5f && (num == 0 || num3 == 0))
		{
			num = num >> 1 << 1;
			num3 = num3 >> 1 << 1;
		}
		if (vector.y == 0.5f && (num2 == 0 || num4 == 0))
		{
			num2 = num2 >> 1 << 1;
			num4 = num4 >> 1 << 1;
		}
		Vector3 vector2 = localRotation * new Vector3(num, num4);
		Vector3 vector3 = localRotation * new Vector3(num3, num4);
		Vector3 vector4 = localRotation * new Vector3(num, num2);
		Vector3 vector5 = localRotation * new Vector3(num3, num2);
		Vector3 vector6 = localRotation * new Vector3(num, 0f);
		Vector3 vector7 = localRotation * new Vector3(num3, 0f);
		Vector3 vector8 = localRotation * new Vector3(0f, num4);
		Vector3 vector9 = localRotation * new Vector3(0f, num2);
		Vector3 zero = Vector3.zero;
		if (vector.x == 0f && vector.y == 1f)
		{
			zero.x = vector2.x;
			zero.y = vector2.y;
		}
		else if (vector.x == 1f && vector.y == 0f)
		{
			zero.x = vector5.x;
			zero.y = vector5.y;
		}
		else if (vector.x == 0f && vector.y == 0f)
		{
			zero.x = vector4.x;
			zero.y = vector4.y;
		}
		else if (vector.x == 1f && vector.y == 1f)
		{
			zero.x = vector3.x;
			zero.y = vector3.y;
		}
		else if (vector.x == 0f && vector.y == 0.5f)
		{
			zero.x = vector6.x + (vector8.x + vector9.x) * 0.5f;
			zero.y = vector6.y + (vector8.y + vector9.y) * 0.5f;
		}
		else if (vector.x == 1f && vector.y == 0.5f)
		{
			zero.x = vector7.x + (vector8.x + vector9.x) * 0.5f;
			zero.y = vector7.y + (vector8.y + vector9.y) * 0.5f;
		}
		else if (vector.x == 0.5f && vector.y == 1f)
		{
			zero.x = vector8.x + (vector6.x + vector7.x) * 0.5f;
			zero.y = vector8.y + (vector6.y + vector7.y) * 0.5f;
		}
		else if (vector.x == 0.5f && vector.y == 0f)
		{
			zero.x = vector9.x + (vector6.x + vector7.x) * 0.5f;
			zero.y = vector9.y + (vector6.y + vector7.y) * 0.5f;
		}
		else if (vector.x == 0.5f && vector.y == 0.5f)
		{
			zero.x = (vector6.x + vector7.x + vector8.x + vector9.x) * 0.5f;
			zero.y = (vector8.y + vector9.y + vector6.y + vector7.y) * 0.5f;
		}
		number1891 = Mathf.Max(number1891, monoBehaviour301_35.Method02795());
		number1893 = Mathf.Max(number1893, monoBehaviour301_35.Method02796());
		int num5 = monoBehaviour301_35.Method03191() + num3 - num;
		int num6 = monoBehaviour301_35.Method05116() + num4 - num2;
		Vector3 zero2 = Vector3.zero;
		int num7 = num5;
		if (num5 < number1891)
		{
			num7 = number1891;
		}
		else if (num5 > number1888)
		{
			num7 = number1888;
		}
		if (num5 != num7)
		{
			if (num != 0)
			{
				zero2.x -= Mathf.Lerp(num7 - num5, 0f, vector.x);
			}
			else
			{
				zero2.x += Mathf.Lerp(0f, num7 - num5, vector.x);
			}
			num5 = num7;
		}
		int num8 = num6;
		if (num6 < number1893)
		{
			num8 = number1893;
		}
		else if (num6 > number1894)
		{
			num8 = number1894;
		}
		if (num6 != num8)
		{
			if (num2 != 0)
			{
				zero2.y -= Mathf.Lerp(num8 - num6, 0f, vector.y);
			}
			else
			{
				zero2.y += Mathf.Lerp(0f, num8 - num6, vector.y);
			}
			num6 = num8;
		}
		if (vector.x == 0.5f)
		{
			num5 = num5 >> 1 << 1;
		}
		if (vector.y == 0.5f)
		{
			num6 = num6 >> 1 << 1;
		}
		Vector3 vector10 = (transform.localPosition = transform.localPosition + zero + localRotation * zero2);
		monoBehaviour301_35.Method05464(num5, num6);
		if (monoBehaviour301_35.Method00910())
		{
			transform = transform.parent;
			float num9 = vector10.x - vector.x * (float)num5;
			float num10 = vector10.y - vector.y * (float)num6;
			if ((bool)monoBehaviour301_35.anchorPoint1.target)
			{
				monoBehaviour301_35.anchorPoint1.Method00893(transform, num9);
			}
			if ((bool)monoBehaviour301_35.anchorPoint2.target)
			{
				monoBehaviour301_35.anchorPoint2.Method00893(transform, num9 + (float)num5);
			}
			if ((bool)monoBehaviour301_35.anchorPoint3.target)
			{
				monoBehaviour301_35.anchorPoint3.Method00897(transform, num10);
			}
			if ((bool)monoBehaviour301_35.anchorPoint4.target)
			{
				monoBehaviour301_35.anchorPoint4.Method00897(transform, num10 + (float)num6);
			}
		}
	}

	public static int Method03309(float number1896)
	{
		float num = Screen.dpi;
		RuntimePlatform platform = Application.platform;
		if (num == 0f)
		{
			num = ((platform != RuntimePlatform.Android && platform != RuntimePlatform.IPhonePlayer) ? 96f : 160f);
		}
		int num2 = Mathf.RoundToInt(number1896 * (96f / num));
		if ((num2 & 1) == 1)
		{
			num2++;
		}
		return num2;
	}

	public static Vector2 Method03310(Vector2 vector2_128, Transform transform199)
	{
		int layer = transform199.gameObject.layer;
		Camera camera = Class147.Method03060(layer);
		if (camera == null)
		{
			UnityEngine.Debug.LogWarning("No camera found for layer " + layer);
			return vector2_128;
		}
		Vector3 position = camera.ScreenToWorldPoint(vector2_128);
		return transform199.InverseTransformPoint(position);
	}

	public static Vector2 Method03311(Vector2 vector2_129, Transform transform200)
	{
		int layer = transform200.gameObject.layer;
		if (transform200.parent != null)
		{
			transform200 = transform200.parent;
		}
		Camera camera = Class147.Method03060(layer);
		if (camera == null)
		{
			UnityEngine.Debug.LogWarning("No camera found for layer " + layer);
			return vector2_129;
		}
		Vector3 vector = camera.ScreenToWorldPoint(vector2_129);
		return (!(transform200 != null)) ? vector : transform200.InverseTransformPoint(vector);
	}

	public static Vector3 Method03312(Vector3 vector3_292, Camera camera49, Camera camera50, Transform transform201)
	{
		vector3_292 = camera49.WorldToViewportPoint(vector3_292);
		vector3_292 = camera50.ViewportToWorldPoint(vector3_292);
		if (transform201 == null)
		{
			return vector3_292;
		}
		transform201 = transform201.parent;
		if (transform201 == null)
		{
			return vector3_292;
		}
		return transform201.InverseTransformPoint(vector3_292);
	}

	public static void Method03313(this Transform transform202, Vector3 vector3_293, Camera camera51, Camera camera52)
	{
		vector3_293 = camera51.WorldToViewportPoint(vector3_293);
		vector3_293 = camera52.ViewportToWorldPoint(vector3_293);
		Transform parent = transform202.parent;
		transform202.localPosition = ((!(parent != null)) ? vector3_293 : parent.InverseTransformPoint(vector3_293));
	}

	public static void Method03313(this Transform transform203, Vector3 vector3_294, Camera camera53)
	{
		Camera camera = Class147.Method03060(transform203.gameObject.layer);
		if (camera != null)
		{
			transform203.Method03313(vector3_294, camera53, camera);
		}
	}

	public static void Method03313(this Transform transform204, Transform transform205)
	{
		Camera camera = Class147.Method03060(transform204.gameObject.layer);
		Camera camera2 = Class147.Method03060(transform205.gameObject.layer);
		if (camera != null && camera2 != null)
		{
			transform204.Method03313(transform205.position, camera2, camera);
		}
	}
}
