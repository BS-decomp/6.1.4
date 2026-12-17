using UnityEngine;

public class Class318 : AndroidJavaProxy
{
	private Interface009 interface009_1;

	private void onBannerExpired()
	{
		interface009_1.Method03222();
	}

	private void Method06047()
	{
		interface009_1.Method03219();
	}

	private void onBannerFailedToLoad()
	{
		interface009_1.Method03219();
	}

	private void Method06048()
	{
		interface009_1.Method03221();
	}

	private void Method06049(int height, bool isPrecache)
	{
		interface009_1.Method03218(isPrecache);
	}

	internal Class318(Interface009 interface009_8)
		: base("com.appodeal.ads.BannerCallbacks")
	{
		this.interface009_1 = interface009_8;
	}

	private void onBannerShown()
	{
		interface009_1.Method03220();
	}

	private void Method06050()
	{
		interface009_1.Method03220();
	}

	private void onBannerClicked()
	{
		interface009_1.Method03221();
	}

	private void onBannerLoaded(int height, bool isPrecache)
	{
		interface009_1.Method03218(isPrecache);
	}

	private void Method06051()
	{
		interface009_1.Method03219();
	}
}
