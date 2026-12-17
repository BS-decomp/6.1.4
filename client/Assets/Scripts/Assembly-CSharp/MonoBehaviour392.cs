using System;
using UnityEngine;

public class MonoBehaviour392 : MonoBehaviour, Interface013, Interface012
{
	private sealed class Class342
	{
		internal int number846;

		internal int number847;

		internal string text264;

		internal void Method06670()
		{
			int number3592 = number846;
			if (number3592 != 0)
			{
				if (number3592 == 0)
				{
					if (callback223 != null)
					{
						callback223();
					}
				}
				else if (callback222 != null)
				{
					callback222();
				}
			}
			else if (callback221 != null)
			{
				callback221(number847, text264);
			}
			callback221 = null;
			callback222 = null;
			callback223 = null;
		}

		internal void Method06671()
		{
			switch (number846)
			{
			case 0:
				if (callback221 != null)
				{
					callback221(number847, text264);
				}
				break;
			case 1:
				if (callback223 != null)
				{
					callback223();
				}
				break;
			default:
				if (callback222 != null)
				{
					callback222();
				}
				break;
			}
			callback221 = null;
			callback222 = null;
			callback223 = null;
		}

		internal void Method06672()
		{
			switch (number846)
			{
			case 0:
				if (callback221 != null)
				{
					callback221(number847, text264);
				}
				break;
			case 1:
				if (callback223 != null)
				{
					callback223();
				}
				break;
			default:
				if (callback222 != null)
				{
					callback222();
				}
				break;
			}
			callback221 = null;
			callback222 = null;
			callback223 = null;
		}

		internal void Method06673()
		{
			switch (number846)
			{
			case 0:
				if (callback221 != null)
				{
					callback221(number847, text264);
				}
				break;
			case 1:
				if (callback223 != null)
				{
					callback223();
				}
				break;
			default:
				if (callback222 != null)
				{
					callback222();
				}
				break;
			}
			callback221 = null;
			callback222 = null;
			callback223 = null;
		}

		internal void Method06674()
		{
			int number3593 = number846;
			if (number3593 != 0)
			{
				if (number3593 == 0)
				{
					if (callback223 != null)
					{
						callback223();
					}
				}
				else if (callback222 != null)
				{
					callback222();
				}
			}
			else if (callback221 != null)
			{
				callback221(number847, text264);
			}
			callback221 = null;
			callback222 = null;
			callback223 = null;
		}

		internal void Method06675()
		{
			switch (number846)
			{
			case 0:
				if (callback221 != null)
				{
					callback221(number847, text264);
				}
				break;
			case 1:
				if (callback223 != null)
				{
					callback223();
				}
				break;
			default:
				if (callback222 != null)
				{
					callback222();
				}
				break;
			}
			callback221 = null;
			callback222 = null;
			callback223 = null;
		}

		internal void Method06676()
		{
			int number3594 = number846;
			if (number3594 != 0)
			{
				if (number3594 == 0)
				{
					if (callback223 != null)
					{
						callback223();
					}
				}
				else if (callback222 != null)
				{
					callback222();
				}
			}
			else if (callback221 != null)
			{
				callback221(number847, text264);
			}
			callback221 = null;
			callback222 = null;
			callback223 = null;
		}
	}

	private sealed class Class343
	{
		internal string text265;

		internal void Method06677()
		{
			MonoBehaviour175.Method00666(text265);
		}

		internal void Method06678()
		{
			MonoBehaviour175.Method03734(text265);
		}

		internal void Method06679()
		{
			MonoBehaviour175.Method00666(text265);
		}

		internal void Method06680()
		{
			MonoBehaviour175.Method03734(text265);
		}

		internal void Method06681()
		{
			MonoBehaviour175.Method03734(text265);
		}

		internal void Method06682()
		{
			MonoBehaviour175.Method00666(text265);
		}

		internal void Method06683()
		{
			MonoBehaviour175.Method03734(text265);
		}
	}

	public static bool flag559;

	private static Action<int, string> callback221;

	private static Action callback222;

	private static Action callback223;

	private static string text266 = "adsTag";

	private static int number848 = -1;

	public void Method04561()
	{
		Method03505("Rewarded Video shown");
	}

	public static void Method06684(Action<int, string> callback480, Action callback481, Action callback479)
	{
		Method06684(callback480, callback481, callback479, "default");
	}

	public static void Method06685(string text1723)
	{
		if (Class283.Method05123(3))
		{
			flag559 = true;
			Class283.Method05122(3, text1723);
		}
	}

	public static void Method06684(Action<int, string> callback483, Action callback484, Action callback482, string text1724)
	{
		callback221 = callback483;
		callback222 = callback484;
		callback223 = callback482;
		number848 = -1;
		if (Class283.Method05123(128))
		{
			flag559 = true;
			Class283.Method05122(128, text1724);
		}
		else
		{
			Method06690(2);
		}
	}

	public void Method06686()
	{
		Method03505("data is empty and no options are set.  This token will have no effect on Firebase.");
	}

	public void Method06687()
	{
	}

	public void Method04567(bool flag1340)
	{
		Method03505("Interstitial loaded");
	}

	public void Method04562(double doubleValue51, string text1725)
	{
		Method06690(0);
		Method03505("Rewarded Video finished");
		flag559 = false;
	}

	private static void Method06688(int number2866)
	{
		Method06690(number2866, 1, string.Empty);
	}

	public void Method04572()
	{
	}

	public static void Method06689(string text1726)
	{
		if (Class283.Method05123(2))
		{
			flag559 = false;
			Class283.Method05122(2, text1726);
		}
	}

	public void Method04559(bool flag1341)
	{
		Method03505("Rewarded Video loaded");
	}

	public void Method04568()
	{
		Method03505("Interstitial failed");
	}

	private void Start()
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		Method00385();
	}

	private void Method03505(string text1727)
	{
		Class343 class343_1 = new Class343();
		class343_1.text265 = text1727;
		if (Class198.flag300)
		{
			TimerManager.In(0.1f, class343_1.Method06682);
		}
	}

	private static void Method06690(int number2867, int number2868, string text1728)
	{
		Class342 class342_1 = new Class342();
		class342_1.number846 = number2867;
		class342_1.number847 = number2868;
		class342_1.text264 = text1728;
		if (number848 != 0)
		{
			number848 = class342_1.number846;
		}
		if (!TimerManager.IsActive(text266))
		{
			TimerManager.In(text266, 0.2f, class342_1.Method06675);
		}
	}

	public static void Method06691()
	{
		Method06691("default");
	}

	public void Method04569()
	{
		Method03505("Interstitial opened");
	}

	public static void Method06692(string text1729)
	{
		if (Class283.Method05123(1))
		{
			flag559 = false;
			Class283.Method05122(8, text1729);
		}
	}

	public void Method04560()
	{
		Method06690(1);
		Method03505("Rewarded Video failed");
	}

	public void Method04564()
	{
	}

	public static void Method06691(string text1730)
	{
		if (Class283.Method05123(3))
		{
			flag559 = true;
			Class283.Method05122(3, text1730);
		}
		else if (Class283.Method05123(128))
		{
			flag559 = true;
			Class283.Method05122(128, text1730);
		}
	}

	private void Method00392()
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		Method00385();
	}

	private void Method00385()
	{
		Class283.Method05143(true);
		Class283.Method05157(this);
		Class283.Method05155(this);
		Class283.Method05120("fd12215587d2499bf80048b3ef940e61a2f341760ce6d1b4", 131);
	}

	public void Method04571()
	{
		Method03505("Interstitial clicked");
		flag559 = false;
	}

	private static void Method06690(int number2869)
	{
		Method06690(number2869, 0, string.Empty);
	}

	public static void Method06685()
	{
		Method06685("default");
	}

	public void Method04563(bool flag1342)
	{
		Method03505("Rewarded Video closed");
		flag559 = false;
		Method06690((!flag1342) ? 1 : 0);
	}

	public void Method06693(bool flag1343)
	{
		Method03505("Blue Win");
		flag559 = false;
		Method06690(flag1343 ? 1 : 0);
	}

	public void Method04570()
	{
		Method03505("Interstitial closed");
		flag559 = false;
	}
}
