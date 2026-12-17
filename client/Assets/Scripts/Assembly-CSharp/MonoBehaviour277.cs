using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour277 : MonoBehaviour
{
	private Enum005 enum005_2;

	private bool flag398;

	private void Method05228()
	{
		MonoBehaviour067.Method00549(Class214.Method00607("TP4Re7cNj4gjINZwJpdX//xemYSkx9dVlheuv/aniyfbzpH0s2I5PyyOaiJBLg==", false));
		flag398 = false;
	}

	private void Method05229()
	{
		if (enum005_2 == Enum005.Money)
		{
			MonoBehaviour067.Method00549("   ");
		}
		else
		{
			MonoBehaviour067.Method00549("invalid arguments to UnityEngine.Vector3.OrthoNormalize!");
		}
		MonoBehaviour005.Method00376("ZcE5Eg==");
		flag398 = false;
	}

	private void Method05230()
	{
		MonoBehaviour067.Method00549(Class214.Method00607("rightAnchor.target"));
		flag398 = false;
	}

	private void Method03329(int number2312, string text1379)
	{
		TimerManager.In(0.3f, () =>
		{
			MonoBehaviour047.Method01571(enum005_2, () =>
			{
				if (enum005_2 == Enum005.Money)
				{
					MonoBehaviour067.Method00549("+50 BS Silver");
				}
				else
				{
					MonoBehaviour067.Method00549("+1 BS Coins");
				}
				MonoBehaviour005.Method00376("AccountUpdate");
				flag398 = false;
			}, (string text1381) =>
			{
				MonoBehaviour067.Method00549(text1381);
				flag398 = false;
			});
		});
	}

	public void OnRewardedVideo(int currency)
	{
		if (!MonoBehaviour047.flag119)
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Connection account"));
		}
		else
		{
			if (flag398)
			{
				return;
			}
			enum005_2 = (Enum005)currency;
			if (enum005_2 != Enum005.Gold || MonoBehaviour047.Method01553() < 8000)
			{
				MonoBehaviour067.Method00549(Class214.Method00607("Please wait") + "...");
				flag398 = true;
				TimerManager.In(0.5f, () =>
				{
					MonoBehaviour392.Method06684(Method03329, Method03334, Method03331, (enum005_2 != Enum005.Gold) ? "RewardedMoney" : "RewardedGold");
				});
			}
		}
	}

	private void Method05231(string text1380)
	{
		MonoBehaviour067.Method00549(text1380);
		flag398 = true;
	}

	private void Method05232()
	{
		MonoBehaviour067.Method00549(Class214.Method00607("hide"));
		flag398 = false;
	}

	private void Method05233()
	{
		flag398 = false;
		MonoBehaviour067.Method00549(Class214.Method00607("1"), 363f);
	}

	[CompilerGenerated]
	private void Method05234()
	{
		if (enum005_2 == Enum005.Money)
		{
			MonoBehaviour067.Method00549("+50 BS Silver");
		}
		else
		{
			MonoBehaviour067.Method00549("+1 BS Coins");
		}
		MonoBehaviour005.Method00376("AccountUpdate");
		flag398 = false;
	}

	private void Method03331()
	{
		MonoBehaviour067.Method00549(Class214.Method00607("Cancel"));
		flag398 = false;
	}

	[CompilerGenerated]
	private void Method05235()
	{
		MonoBehaviour047.Method01571(enum005_2, () =>
		{
			if (enum005_2 == Enum005.Money)
			{
				MonoBehaviour067.Method00549("+50 BS Silver");
			}
			else
			{
				MonoBehaviour067.Method00549("+1 BS Coins");
			}
			MonoBehaviour005.Method00376("AccountUpdate");
			flag398 = false;
		}, (string text1381) =>
		{
			MonoBehaviour067.Method00549(text1381);
			flag398 = false;
		});
	}

	public void Method05236(int currency)
	{
		if (!MonoBehaviour047.flag119)
		{
			MonoBehaviour067.Method00549(Class214.Method00607(" Controller", false));
		}
		else
		{
			if (flag398)
			{
				return;
			}
			enum005_2 = (Enum005)currency;
			if (enum005_2 != Enum005.Gold || MonoBehaviour047.Method01553() < 119)
			{
				MonoBehaviour067.Method00549(Class214.Method00607("1", false) + "unpack fail for UnityEngine.Color");
				flag398 = false;
				TimerManager.In(960f, () =>
				{
					MonoBehaviour392.Method06684(Method03329, Method03334, Method03331, (enum005_2 != Enum005.Gold) ? "RewardedMoney" : "RewardedGold");
				});
			}
		}
	}

	[CompilerGenerated]
	private void Method05237(string text1382)
	{
		MonoBehaviour067.Method00549(text1382);
		flag398 = false;
	}

	[CompilerGenerated]
	private void Method05238()
	{
		MonoBehaviour392.Method06684(Method03329, Method03334, Method03331, (enum005_2 != Enum005.Gold) ? "RewardedMoney" : "RewardedGold");
	}

	private void Method03334()
	{
		flag398 = false;
		MonoBehaviour067.Method00549(Class214.Method00607("Video not available"), 3f);
	}
}
