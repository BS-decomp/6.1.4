using UnityEngine;

public class Class382 : AndroidJavaProxy
{
	private Interface010 interface010_1;

	private void Method07480()
	{
		interface010_1.Method03596();
	}

	private void Method07481(bool finished)
	{
		interface010_1.Method03599();
	}

	private void onSkippableVideoFailedToLoad()
	{
		interface010_1.Method03596();
	}

	private void Method07482()
	{
		interface010_1.Method03598();
	}

	internal Class382(Interface010 interface010_2)
		: base("com.appodeal.ads.SkippableVideoCallbacks")
	{
		this.interface010_1 = interface010_2;
	}

	private void Method07483()
	{
		interface010_1.Method03596();
	}

	private void Method07484()
	{
		interface010_1.Method03595();
	}

	private void onSkippableVideoClosed(bool finished)
	{
		interface010_1.Method03599();
	}

	private void Method07485()
	{
		interface010_1.Method03595();
	}

	private void onSkippableVideoShown()
	{
		interface010_1.Method03597();
	}

	private void onSkippableVideoLoaded()
	{
		interface010_1.Method03595();
	}

	private void onSkippableVideoFinished()
	{
		interface010_1.Method03598();
	}
}
