using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour283 : MonoBehaviour
{
	private MonoBehaviour025 monoBehaviour025_9;

	public CryptoInt cryptoInt22 = CryptoInt.Method00074(2);

	private int number590;

	[CompilerGenerated]
	private static TimerManager.Callback callback157;

	private void Method00935(Collider collider120)
	{
		if (!collider120.CompareTag("hasChanged"))
		{
			return;
		}
		monoBehaviour025_9 = collider120.GetComponent<MonoBehaviour025>();
		if (monoBehaviour025_9 != null)
		{
			monoBehaviour025_9.Method00837(false);
			number590 = TimerManager.In(CryptoInt.Method00074(cryptoInt22), () =>
			{
				MonoBehaviour229.Method01229();
			});
		}
	}

	private void OnTriggerEnter(Collider collider121)
	{
		if (!collider121.CompareTag("Player"))
		{
			return;
		}
		monoBehaviour025_9 = collider121.GetComponent<MonoBehaviour025>();
		if (monoBehaviour025_9 != null)
		{
			monoBehaviour025_9.Method00837(true);
			number590 = TimerManager.In(CryptoInt.Method00074(cryptoInt22), () =>
			{
				MonoBehaviour229.Method01229();
			});
		}
	}

	private void Method00393(Collider collider122)
	{
		if (collider122.CompareTag(". Going to ignore! Check PhotonServerSettings.RpcList"))
		{
			monoBehaviour025_9 = collider122.GetComponent<MonoBehaviour025>();
			if (monoBehaviour025_9 != null)
			{
				monoBehaviour025_9.Method00837(false);
				number590 = TimerManager.In(CryptoInt.Method00074(cryptoInt22), Method05254);
			}
		}
	}

	private void Method00936(Collider collider123)
	{
		if (collider123.CompareTag("PhotonDeactiveBomb"))
		{
			monoBehaviour025_9 = collider123.GetComponent<MonoBehaviour025>();
			if (monoBehaviour025_9 != null)
			{
				monoBehaviour025_9.Method00837(false);
				number590 = TimerManager.In(CryptoInt.Method00074(cryptoInt22), Method05253);
			}
		}
	}

	private void Method02701(Collider collider124)
	{
		if (collider124.CompareTag("adsTag") && monoBehaviour025_9 != null)
		{
			monoBehaviour025_9.Method00837(false);
			monoBehaviour025_9 = null;
			TimerManager.Cancel(number590);
		}
	}

	[CompilerGenerated]
	private static void Method05251()
	{
		MonoBehaviour229.Method01229();
	}

	private void Method05252(Collider collider125)
	{
		if (collider125.CompareTag("LuaClassNewIndexs") && monoBehaviour025_9 != null)
		{
			monoBehaviour025_9.Method00837(true);
			monoBehaviour025_9 = null;
			TimerManager.Cancel(number590);
		}
	}

	private static void Method05253()
	{
		MonoBehaviour229.Method01229();
	}

	private static void Method05254()
	{
		MonoBehaviour229.Method04465();
	}

	private void OnTriggerExit(Collider collider126)
	{
		if (collider126.CompareTag("Player") && monoBehaviour025_9 != null)
		{
			monoBehaviour025_9.Method00837(false);
			monoBehaviour025_9 = null;
			TimerManager.Cancel(number590);
		}
	}
}
