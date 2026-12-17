using UnityEngine;

public class Class231 : AndroidJavaProxy
{
	private Interface004 interface004_1;

	private void onMrecShown()
	{
		interface004_1.Method02707();
	}

	private void onMrecClicked()
	{
		interface004_1.Method02708();
	}

	private void onMrecLoaded(bool isPrecache)
	{
		interface004_1.Method02705(isPrecache);
	}

	private void Method04667()
	{
		interface004_1.Method02707();
	}

	private void onMrecFailedToLoad()
	{
		interface004_1.Method02706();
	}

	internal Class231(Interface004 interface004_2)
		: base("com.appodeal.ads.MrecCallbacks")
	{
		this.interface004_1 = interface004_2;
	}

	private void Method04668()
	{
		interface004_1.Method02708();
	}

	private void Method04669()
	{
		interface004_1.Method02708();
	}

	private void Method04670()
	{
		interface004_1.Method02707();
	}

	private void onMrecExpired()
	{
		interface004_1.Method02709();
	}

	private void Method04671()
	{
		interface004_1.Method02709();
	}
}
