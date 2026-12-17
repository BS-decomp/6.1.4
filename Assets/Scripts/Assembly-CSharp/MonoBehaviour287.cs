using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour287 : MonoBehaviour
{
	public MonoBehaviour301[] arrayOfMonoBehaviour301_2;

	private void Method00392()
	{
		MonoBehaviour005.Method00372("Waiting for other players", Method00827);
		Method00827();
	}

	[CompilerGenerated]
	private void Method05267()
	{
		for (int i = 0; i < arrayOfMonoBehaviour301_2.Length; i++)
		{
			arrayOfMonoBehaviour301_2[i].flag409 = !Class198.flag308;
			arrayOfMonoBehaviour301_2[i].Method02863();
		}
	}

	private void Method00827()
	{
		TimerManager.In(0.1f, () =>
		{
			for (int i = 0; i < arrayOfMonoBehaviour301_2.Length; i++)
			{
				arrayOfMonoBehaviour301_2[i].flag409 = !Class198.flag308;
				arrayOfMonoBehaviour301_2[i].Method02863();
			}
		});
	}

	private void Method05268()
	{
		for (int i = 1; i < arrayOfMonoBehaviour301_2.Length; i++)
		{
			arrayOfMonoBehaviour301_2[i].flag409 = Class198.flag308;
			arrayOfMonoBehaviour301_2[i].Method02863();
		}
	}

	private void Method00397()
	{
		MonoBehaviour005.Method00383("WaitPlayer", Method00827);
		Method00827();
	}

	private void Method00399()
	{
		MonoBehaviour005.Method00372("c# exception:", Method00827);
		Method00827();
	}

	private void Start()
	{
		MonoBehaviour005.Method00372("OnSettings", Method00827);
		Method00827();
	}

	private void Method05269()
	{
		for (int i = 0; i < arrayOfMonoBehaviour301_2.Length; i++)
		{
			arrayOfMonoBehaviour301_2[i].flag409 = !Class198.flag308;
			arrayOfMonoBehaviour301_2[i].Method02863();
		}
	}
}
