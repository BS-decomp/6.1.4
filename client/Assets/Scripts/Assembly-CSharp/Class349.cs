using UnityEngine;

public class Class349 : AndroidJavaProxy
{
	private Interface012 interface012_1;

	private void Method06713(double amount, string name)
	{
		interface012_1.Method04562(amount, name);
	}

	private void onRewardedVideoShown()
	{
		interface012_1.Method04561();
	}

	private void onRewardedVideoFailedToLoad()
	{
		interface012_1.Method04560();
	}

	private void Method06714()
	{
		interface012_1.Method04564();
	}

	private void onRewardedVideoFinished(double amount, string name)
	{
		interface012_1.Method04562(amount, name);
	}

	private void onRewardedVideoExpired()
	{
		interface012_1.Method04564();
	}

	private void Method06715(bool finished)
	{
		interface012_1.Method04563(finished);
	}

	private void onRewardedVideoFinished(double amount, AndroidJavaObject name)
	{
		interface012_1.Method04562(amount, null);
	}

	private void Method06716(double amount, AndroidJavaObject name)
	{
		interface012_1.Method04562(amount, null);
	}

	internal Class349(Interface012 interface012_6)
		: base("com.appodeal.ads.RewardedVideoCallbacks")
	{
		this.interface012_1 = interface012_6;
	}

	private void onRewardedVideoLoaded(bool precache)
	{
		interface012_1.Method04559(precache);
	}

	private void Method06717(bool precache)
	{
		interface012_1.Method04559(precache);
	}

	private void onRewardedVideoClosed(bool finished)
	{
		interface012_1.Method04563(finished);
	}
}
