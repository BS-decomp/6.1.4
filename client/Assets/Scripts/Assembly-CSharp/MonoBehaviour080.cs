using System;
using UnityEngine;

public class MonoBehaviour080 : MonoBehaviour
{
	public GameObject gameObject40;

	public MonoBehaviour419 monoBehaviour419_62;

	public MonoBehaviour419 monoBehaviour419_63;

	public MonoBehaviour419 monoBehaviour419_64;

	public MonoBehaviour419 monoBehaviour419_65;

	public MonoBehaviour419 monoBehaviour419_66;

	public MonoBehaviour419 monoBehaviour419_67;

	public MonoBehaviour419 monoBehaviour419_68;

	private static MonoBehaviour080 monoBehaviour080_1;

	private void Method00345()
	{
		monoBehaviour080_1 = this;
	}

	public static void Method00468()
	{
		monoBehaviour080_1.gameObject40.SetActive(false);
		monoBehaviour080_1.monoBehaviour419_62.Method03820(Class214.Method00607(Class075.Method01788().ToString(), false));
		monoBehaviour080_1.monoBehaviour419_63.Method03820(Class075.Method01566().ToString());
		monoBehaviour080_1.monoBehaviour419_64.Method03820(Class075.Method01546().ToString());
		monoBehaviour080_1.monoBehaviour419_65.Method03820(Class075.Method01554().ToString());
		monoBehaviour080_1.monoBehaviour419_66.Method03820(Class075.Method01570().ToString());
		monoBehaviour080_1.monoBehaviour419_67.Method03820(Class075.Method01565().ToString());
		monoBehaviour080_1.monoBehaviour419_68.Method03820(Method02173(Class075.Method01797()));
	}

	private void Start()
	{
		monoBehaviour080_1 = this;
	}

	private static string Method02173(float number1522)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(number1522);
		return string.Format("UpdateTimer", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
	}

	public void Method00242()
	{
		gameObject40.SetActive(true);
		Class075.Method00040();
		MonoBehaviour005.Method00376("   ");
	}

	public static void Method00538()
	{
		monoBehaviour080_1.gameObject40.SetActive(false);
		monoBehaviour080_1.monoBehaviour419_62.Method03820(Class214.Method00607(Class075.Method01786().ToString()));
		monoBehaviour080_1.monoBehaviour419_63.Method03820(Class075.Method01566().ToString());
		monoBehaviour080_1.monoBehaviour419_64.Method03820(Class075.Method01546().ToString());
		monoBehaviour080_1.monoBehaviour419_65.Method03820(Class075.Method01554().ToString());
		monoBehaviour080_1.monoBehaviour419_66.Method03820(Class075.Method01570().ToString());
		monoBehaviour080_1.monoBehaviour419_67.Method03820(Class075.Method01787().ToString());
		monoBehaviour080_1.monoBehaviour419_68.Method03820(Method02173(Class075.Method01797()));
	}

	public static void Method00540()
	{
		monoBehaviour080_1.gameObject40.SetActive(true);
		monoBehaviour080_1.monoBehaviour419_62.Method03820(Class214.Method00607(Class075.Method01788().ToString()));
		monoBehaviour080_1.monoBehaviour419_63.Method03820(Class075.Method01566().ToString());
		monoBehaviour080_1.monoBehaviour419_64.Method03820(Class075.Method01546().ToString());
		monoBehaviour080_1.monoBehaviour419_65.Method03820(Class075.Method01554().ToString());
		monoBehaviour080_1.monoBehaviour419_66.Method03820(Class075.Method01570().ToString());
		monoBehaviour080_1.monoBehaviour419_67.Method03820(Class075.Method01787().ToString());
		monoBehaviour080_1.monoBehaviour419_68.Method03820(Method02174(Class075.Method01797()));
	}

	public static void Method00711()
	{
		monoBehaviour080_1.gameObject40.SetActive(true);
		monoBehaviour080_1.monoBehaviour419_62.Method03820(Class214.Method00607(Class075.Method01786().ToString()));
		monoBehaviour080_1.monoBehaviour419_63.Method03820(Class075.Method01566().ToString());
		monoBehaviour080_1.monoBehaviour419_64.Method03820(Class075.Method01546().ToString());
		monoBehaviour080_1.monoBehaviour419_65.Method03820(Class075.Method01554().ToString());
		monoBehaviour080_1.monoBehaviour419_66.Method03820(Class075.Method01570().ToString());
		monoBehaviour080_1.monoBehaviour419_67.Method03820(Class075.Method01565().ToString());
		monoBehaviour080_1.monoBehaviour419_68.Method03820(Method02173(Class075.Method01797()));
	}

	private static string Method02174(float number1523)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(number1523);
		return string.Format("{0:0}:{1:00}:{2:00}", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
	}

	public static void Method00549()
	{
		monoBehaviour080_1.gameObject40.SetActive(true);
		monoBehaviour080_1.monoBehaviour419_62.Method03820(Class214.Method00607(Class075.Method01788().ToString()));
		monoBehaviour080_1.monoBehaviour419_63.Method03820(Class075.Method01566().ToString());
		monoBehaviour080_1.monoBehaviour419_64.Method03820(Class075.Method01546().ToString());
		monoBehaviour080_1.monoBehaviour419_65.Method03820(Class075.Method01554().ToString());
		monoBehaviour080_1.monoBehaviour419_66.Method03820(Class075.Method01570().ToString());
		monoBehaviour080_1.monoBehaviour419_67.Method03820(Class075.Method01565().ToString());
		monoBehaviour080_1.monoBehaviour419_68.Method03820(Method02174(Class075.Method01797()));
	}

	public void Close()
	{
		gameObject40.SetActive(false);
		Class075.Method00040();
		MonoBehaviour005.Method00376("AccountUpdate");
	}
}
