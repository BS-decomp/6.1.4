using UnityEngine;

public class Class252 : AndroidJavaProxy
{
	private Interface006 interface006_1;

	private void Method05035()
	{
		interface006_1.Method02893();
	}

	internal Class252(Interface006 interface006_2)
		: base("com.appodeal.ads.NonSkippableVideoCallbacks")
	{
		this.interface006_1 = interface006_2;
	}

	private void Method05036()
	{
		interface006_1.Method02894();
	}

	private void Method05037()
	{
		interface006_1.Method02892();
	}

	private void Method05038()
	{
		interface006_1.Method02892();
	}

	private void onNonSkippableVideoClosed(bool finished)
	{
		interface006_1.Method02895(finished);
	}

	private void onNonSkippableVideoShown()
	{
		interface006_1.Method02893();
	}

	private void onNonSkippableVideoFinished()
	{
		interface006_1.Method02894();
	}

	private void Method05039()
	{
		interface006_1.Method02894();
	}

	private void onNonSkippableVideoFailedToLoad()
	{
		interface006_1.Method02892();
	}

	private void Method05040(bool finished)
	{
		interface006_1.Method02895(finished);
	}

	private void onNonSkippableVideoLoaded(bool isPrecache)
	{
		interface006_1.Method02891(isPrecache);
	}

	private void onNonSkippableVideoExpired()
	{
		interface006_1.Method02896();
	}
}
