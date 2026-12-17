using UnityEngine;

public class Class139 : AndroidJavaProxy
{
	private Interface013 interface013_1;

	private void Method02936(bool isPrecache)
	{
		interface013_1.Method04567(isPrecache);
	}

	private void onInterstitialLoaded(bool isPrecache)
	{
		interface013_1.Method04567(isPrecache);
	}

	private void Method02937()
	{
		interface013_1.Method04569();
	}

	private void onInterstitialExpired()
	{
		interface013_1.Method04572();
	}

	private void onInterstitialClosed()
	{
		interface013_1.Method04570();
	}

	private void onInterstitialShown()
	{
		interface013_1.Method04569();
	}

	private void Method02938()
	{
		interface013_1.Method04570();
	}

	private void onInterstitialFailedToLoad()
	{
		interface013_1.Method04568();
	}

	private void Method02939()
	{
		interface013_1.Method04568();
	}

	private void onInterstitialClicked()
	{
		interface013_1.Method04571();
	}

	private void Method02940()
	{
		interface013_1.Method04569();
	}

	internal Class139(Interface013 interface013_2)
		: base("com.appodeal.ads.InterstitialCallbacks")
	{
		this.interface013_1 = interface013_2;
	}

	private void Method02941()
	{
		interface013_1.Method04570();
	}
}
