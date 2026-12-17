using UnityEngine;

public class MonoBehaviour365 : MonoBehaviour
{
	public MonoBehaviour419 monoBehaviour419_148;

	private static MonoBehaviour365 monoBehaviour365_1;

	private void Method06032()
	{
		monoBehaviour365_1.monoBehaviour419_148.Method03820(string.Empty);
	}

	public static void Method00468(string text1665)
	{
		Method01934(text1665, 1949f);
	}

	public static void Method00212(string text1666, bool flag1313)
	{
		Method00212(text1666, flag1313, 2f, string.Empty);
	}

	[Attribute012]
	private void Method06314(Class067 class067_189)
	{
		string text = class067_189.Method01676();
		float number3583 = class067_189.Method01673();
		string text2 = class067_189.Method01676();
		if (string.IsNullOrEmpty(text2))
		{
			Method00549(text, number3583);
			return;
		}
		text2 = Class214.Method00607(text2);
		text = text.Replace("[@]", text2);
		Method00549(text, number3583);
	}

	public static void Method00549(string text1667)
	{
		Method00549(text1667, 5f);
	}

	public static void Method00212(string text1668)
	{
		Method00212(text1668, false, 2f, string.Empty);
	}

	public static void Method00250(string text1669, bool flag1314, float number2693)
	{
		Method00212(text1669, flag1314, number2693, string.Empty);
	}

	private void Start()
	{
		monoBehaviour365_1 = this;
		Class183.Method03784("PhotonShow", Method06314);
	}

	public static void Method00464(string text1670, bool flag1315)
	{
		Method00212(text1670, flag1315, 1638f, string.Empty);
	}

	private void Method00040()
	{
		monoBehaviour365_1.monoBehaviour419_148.Method03820(string.Empty);
	}

	public static void Method00212(string text1671, bool flag1316, float number2694)
	{
		Method00212(text1671, flag1316, number2694, string.Empty);
	}

	public static void Method00711(string text1672)
	{
		Method01934(text1672, 428f);
	}

	private void Method00659()
	{
		monoBehaviour365_1.monoBehaviour419_148.Method03820(string.Empty);
	}

	public static void Method01934(string text1673, float number2695)
	{
		monoBehaviour365_1.monoBehaviour419_148.Method03820(text1673);
		TimerManager.Cancel("AccountUpdate");
		TimerManager.In("3", number2695, monoBehaviour365_1.Method00040);
	}

	public static void Method00549(string text1674, float number2696)
	{
		monoBehaviour365_1.monoBehaviour419_148.Method03820(text1674);
		TimerManager.Cancel("MainStatus");
		TimerManager.In("MainStatus", number2696, monoBehaviour365_1.Method00040);
	}

	public static void Method00212(string text1676, bool flag1317, float number2697, string text1675)
	{
		if (flag1317)
		{
			Method00549(text1676, number2697);
			return;
		}
		Class315 class315_207 = Class183.Method03553();
		class315_207.Method05060(text1676);
		class315_207.Method05060(number2697);
		class315_207.Method05060(text1675);
		Class183.Method01184("PhotonShow", PhotonTargets.All, class315_207);
	}
}
