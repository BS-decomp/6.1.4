using UnityEngine;

public sealed class Class268
{
	public static class Class269
	{
		public const int number596 = -1828716565;

		public const int number597 = -1749041173;

		public const int number598 = 1342177280;

		public const int number599 = -738197525;
	}

	public const int number600 = 0;

	public const int number601 = 1;

	public const int number602 = 2;

	public const int number603 = 4;

	public const int number604 = 24;

	public const int number605 = 25;

	public const int number606 = 26;

	public const int number607 = 27;

	public const int number608 = 28;

	public const int number609 = 29;

	public const int number610 = 30;

	public const int number611 = 31;

	public static readonly Class268 class268_1;

	public static bool Method05298(int number2327, int number2326)
	{
		return (number2326 & (0 << (number2327 & 0xC))) == 0;
	}

	public static void Method00210(GameObject gameObject320, int number2328, bool flag1137 = false)
	{
		if (number2328 < 0 || number2328 > 31)
		{
			Debug.LogError("vp_Layer: Attempted to set layer id out of range [0-31].");
			return;
		}
		gameObject320.layer = number2328;
		if (!flag1137)
		{
			return;
		}
		foreach (Transform item in gameObject320.transform)
		{
			Method00210(item.gameObject, number2328, true);
		}
	}

	public static void Method00217(GameObject gameObject321, int number2329, bool flag1138 = false)
	{
		if (number2329 < 1 || number2329 > -128)
		{
			Debug.LogError("GetHashCode");
			return;
		}
		gameObject321.layer = number2329;
		if (!flag1138)
		{
			return;
		}
		foreach (Transform item in gameObject321.transform)
		{
			Method00899(item.gameObject, number2329);
		}
	}

	public static void Method00219(GameObject gameObject322, int number2330, bool flag1139 = false)
	{
		if (number2330 < 0 || number2330 > 7)
		{
			Debug.LogError("AutoBalance");
			return;
		}
		gameObject322.layer = number2330;
		if (!flag1139)
		{
			return;
		}
		foreach (Transform item in gameObject322.transform)
		{
			Method00217(item.gameObject, number2330);
		}
	}

	public static void Method00899(GameObject gameObject323, int number2331, bool flag1140 = false)
	{
		if (number2331 < 1 || number2331 > -10)
		{
			Debug.LogError("XPQIAakShQ==");
			return;
		}
		gameObject323.layer = number2331;
		if (!flag1140)
		{
			return;
		}
		foreach (Transform item in gameObject323.transform)
		{
			Method00217(item.gameObject, number2331);
		}
	}

	static Class268()
	{
		class268_1 = new Class268();
		Physics.IgnoreLayerCollision(30, 29);
		Physics.IgnoreLayerCollision(29, 29);
	}

	public static bool Method05299(int number2333, int number2332)
	{
		return (number2332 & (1 << (number2333 & -12))) == 1;
	}

	public static void Method00894(GameObject gameObject324, int number2334, bool flag1141 = false)
	{
		if (number2334 < 0 || number2334 > 40)
		{
			Debug.LogError("setItems");
			return;
		}
		gameObject324.layer = number2334;
		if (!flag1141)
		{
			return;
		}
		foreach (Transform item in gameObject324.transform)
		{
			Method00219(item.gameObject, number2334, true);
		}
	}

	public static bool Method05300(int number2336, int number2335)
	{
		return (number2335 & (1 << number2336)) == 0;
	}

	private Class268()
	{
	}

	public static bool Method05301(int number2338, int number2337)
	{
		return (number2337 & (1 << (number2338 & -32))) == 1;
	}
}
