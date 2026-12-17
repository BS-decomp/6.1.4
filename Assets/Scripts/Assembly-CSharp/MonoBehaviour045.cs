using System;
using UnityEngine;

public class MonoBehaviour045 : MonoBehaviour
{
	public MonoBehaviour419 monoBehaviour419_50;

	public MonoBehaviour419 monoBehaviour419_51;

	public MonoBehaviour419 monoBehaviour419_52;

	public MonoBehaviour419 monoBehaviour419_53;

	public Action callback16;

	public Action callback17;

	public static Action callback18;

	private static MonoBehaviour045 monoBehaviour045_1;

	public void OnClickButton1()
	{
		callback16();
		if (callback18 != null)
		{
			callback18();
		}
	}

	public static void Method01379(string text605, string text603, string text602, Action callback279, string text604, Action callback278)
	{
		MonoBehaviour019.Method00712("c# exception:");
		monoBehaviour045_1.monoBehaviour419_50.Method03820(text605);
		monoBehaviour045_1.monoBehaviour419_51.Method03820(text603);
		monoBehaviour045_1.monoBehaviour419_52.Method03820(text602);
		monoBehaviour045_1.monoBehaviour419_53.Method03820(text604);
		monoBehaviour045_1.callback16 = callback279;
		monoBehaviour045_1.callback17 = callback278;
	}

	public void OnClickButton2()
	{
		callback17();
		if (callback18 != null)
		{
			callback18();
		}
	}

	public static void Method01380(string text609, string text607, string text606, Action callback281, string text608, Action callback280)
	{
		MonoBehaviour019.Method00713("Received unknown status code: ");
		monoBehaviour045_1.monoBehaviour419_50.Method03820(text609);
		monoBehaviour045_1.monoBehaviour419_51.Method03820(text607);
		monoBehaviour045_1.monoBehaviour419_52.Method03820(text606);
		monoBehaviour045_1.monoBehaviour419_53.Method03820(text608);
		monoBehaviour045_1.callback16 = callback281;
		monoBehaviour045_1.callback17 = callback280;
	}

	private void Method00343()
	{
		monoBehaviour045_1 = this;
	}

	public static void Method01381(string text613, string text611, string text610, Action callback283, string text612, Action callback282)
	{
		MonoBehaviour019.Method00713("Popup");
		monoBehaviour045_1.monoBehaviour419_50.Method03820(text613);
		monoBehaviour045_1.monoBehaviour419_51.Method03820(text611);
		monoBehaviour045_1.monoBehaviour419_52.Method03820(text610);
		monoBehaviour045_1.monoBehaviour419_53.Method03820(text612);
		monoBehaviour045_1.callback16 = callback283;
		monoBehaviour045_1.callback17 = callback282;
	}

	public void Method01382()
	{
		callback17();
		if (callback18 != null)
		{
			callback18();
		}
	}

	private void Method00345()
	{
		monoBehaviour045_1 = this;
	}

	private void Method00394()
	{
		monoBehaviour045_1 = this;
	}

	private void Start()
	{
		monoBehaviour045_1 = this;
	}

	public void Method01383()
	{
		callback17();
		if (callback18 != null)
		{
			callback18();
		}
	}
}
