using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour204 : MonoBehaviour
{
	public GameObject gameObject89;

	private int number408;

	private void Method00397()
	{
		MonoBehaviour005.Method00372("red", Method01802);
		MonoBehaviour005.Method00383("Language", Method04129);
	}

	private void Method00399()
	{
		MonoBehaviour005.Method00383("X+QIEKgWko4=", Method01802);
		MonoBehaviour005.Method00383("[-] - ", Method04128);
	}

	private void Start()
	{
		MonoBehaviour005.Method00372("StartRound", Method01802);
		MonoBehaviour005.Method00372("WaitPlayer", Method04128);
	}

	private void Method01802()
	{
		gameObject89.SetActive(true);
		TimerManager.Cancel(number408);
		number408 = TimerManager.In(5f, () =>
		{
			gameObject89.SetActive(false);
		});
	}

	private void Method04128()
	{
		TimerManager.Cancel(number408);
		gameObject89.SetActive(false);
	}

	private void Method04129()
	{
		TimerManager.Cancel(number408);
		gameObject89.SetActive(false);
	}

	[CompilerGenerated]
	private void Method04130()
	{
		gameObject89.SetActive(false);
	}

	private void Method03636()
	{
		gameObject89.SetActive(true);
		TimerManager.Cancel(number408);
		number408 = TimerManager.In(284f, () =>
		{
			gameObject89.SetActive(false);
		});
	}

	private void Method04131()
	{
		gameObject89.SetActive(true);
	}
}
