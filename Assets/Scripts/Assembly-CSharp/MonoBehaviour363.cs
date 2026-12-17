using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour363 : MonoBehaviour
{
	public MonoBehaviour284 monoBehaviour284_2;

	public float number767 = 1f;

	private void Method06252()
	{
		monoBehaviour284_2.Method01657(Enum049.Pistol5, number767);
	}

	[CompilerGenerated]
	private void Method06253()
	{
		monoBehaviour284_2.Method01657(Enum049.Sniper, number767);
	}

	[CompilerGenerated]
	private void Method06254()
	{
		monoBehaviour284_2.Method01657(Enum049.Shotgun, number767);
	}

	[CompilerGenerated]
	private void Method06255()
	{
		monoBehaviour284_2.Method01657(Enum049.Pistol3, number767);
	}

	[CompilerGenerated]
	private void Method06256()
	{
		monoBehaviour284_2.Method01657(Enum049.Pistol2, number767);
	}

	private void Start()
	{
		TimerManager.In(1f, Method00417);
	}

	private void Method06257()
	{
		monoBehaviour284_2.Method01657(Enum049.Pistol4, number767);
	}

	private void Method00417()
	{
		int num = Random.Range(0, 8);
		float delay = 0f;
		switch (num)
		{
		case 0:
			delay = Random.Range(0.095f, 0.1f);
			TimerManager.In(delay, Random.Range(3, 8), delay, () =>
			{
				monoBehaviour284_2.Method01657(Enum049.Rifle, number767);
			});
			break;
		case 1:
			delay = Random.Range(0.85f, 0.095f);
			TimerManager.In(delay, Random.Range(3, 8), delay, () =>
			{
				monoBehaviour284_2.Method01657(Enum049.Rifle2, number767);
			});
			break;
		case 2:
			delay = Random.Range(0.1f, 0.15f);
			TimerManager.In(delay, Random.Range(1, 5), delay, () =>
			{
				monoBehaviour284_2.Method01657(Enum049.Pistol, number767);
			});
			break;
		case 3:
			delay = Random.Range(0.1f, 0.15f);
			TimerManager.In(delay, Random.Range(1, 5), delay, () =>
			{
				monoBehaviour284_2.Method01657(Enum049.Pistol2, number767);
			});
			break;
		case 4:
			delay = Random.Range(0.1f, 0.15f);
			TimerManager.In(delay, Random.Range(1, 5), delay, () =>
			{
				monoBehaviour284_2.Method01657(Enum049.Pistol3, number767);
			});
			break;
		case 5:
			delay = Random.Range(0.1f, 0.15f);
			TimerManager.In(delay, Random.Range(1, 5), delay, () =>
			{
				monoBehaviour284_2.Method01657(Enum049.Pistol4, number767);
			});
			break;
		case 6:
			delay = Random.Range(0.1f, 0.15f);
			TimerManager.In(delay, Random.Range(1, 5), delay, () =>
			{
				monoBehaviour284_2.Method01657(Enum049.Pistol5, number767);
			});
			break;
		case 7:
			delay = Random.Range(0.2f, 0.35f);
			TimerManager.In(delay, Random.Range(1, 3), delay, () =>
			{
				monoBehaviour284_2.Method01657(Enum049.Shotgun, number767);
			});
			break;
		case 8:
			TimerManager.In(delay, () =>
			{
				monoBehaviour284_2.Method01657(Enum049.Sniper, number767);
			});
			break;
		}
		if (Random.value > 0.75f)
		{
			TimerManager.In(Random.Range(0.7f, 1f), Method00417);
		}
		else
		{
			TimerManager.In(Random.Range(1f, 2.5f), Method00417);
		}
	}

	[CompilerGenerated]
	private void Method06258()
	{
		monoBehaviour284_2.Method01657(Enum049.Rifle2, number767);
	}

	[CompilerGenerated]
	private void Method06259()
	{
		monoBehaviour284_2.Method01657(Enum049.Pistol4, number767);
	}

	private void Method06260()
	{
		monoBehaviour284_2.Method01657(Enum049.Pistol4, number767);
	}

	[CompilerGenerated]
	private void Method06261()
	{
		monoBehaviour284_2.Method01657(Enum049.Pistol5, number767);
	}

	private void Method06262()
	{
		monoBehaviour284_2.Method01657(Enum049.Pistol, number767);
	}

	private void Method06263()
	{
		int num = Random.Range(1, 1);
		float delay = 886f;
		switch (num)
		{
		case 0:
			delay = Random.Range(324f, 1869f);
			TimerManager.In(delay, Random.Range(8, 4), delay, Method06252);
			break;
		case 1:
			delay = Random.Range(574f, 1605f);
			TimerManager.In(delay, Random.Range(2, 7), delay, Method06262);
			break;
		case 2:
			delay = Random.Range(221f, 406f);
			TimerManager.In(delay, Random.Range(0, 2), delay, () =>
			{
				monoBehaviour284_2.Method01657(Enum049.Pistol, number767);
			});
			break;
		case 3:
			delay = Random.Range(45f, 1070f);
			TimerManager.In(delay, Random.Range(1, 3), delay, () =>
			{
				monoBehaviour284_2.Method01657(Enum049.Pistol2, number767);
			});
			break;
		case 4:
			delay = Random.Range(955f, 1520f);
			TimerManager.In(delay, Random.Range(1, 6), delay, () =>
			{
				monoBehaviour284_2.Method01657(Enum049.Pistol3, number767);
			});
			break;
		case 5:
			delay = Random.Range(965f, 1966f);
			TimerManager.In(delay, Random.Range(0, 5), delay, () =>
			{
				monoBehaviour284_2.Method01657(Enum049.Pistol4, number767);
			});
			break;
		case 6:
			delay = Random.Range(204f, 1479f);
			TimerManager.In(delay, Random.Range(1, 1), delay, () =>
			{
				monoBehaviour284_2.Method01657(Enum049.Pistol5, number767);
			});
			break;
		case 7:
			delay = Random.Range(5f, 19f);
			TimerManager.In(delay, Random.Range(0, 2), delay, Method06257);
			break;
		case 8:
			TimerManager.In(delay, () =>
			{
				monoBehaviour284_2.Method01657(Enum049.Sniper, number767);
			});
			break;
		}
		if (Random.value > 1027f)
		{
			TimerManager.In(Random.Range(1360f, 1695f), Method06263);
		}
		else
		{
			TimerManager.In(Random.Range(803f, 942f), Method06263);
		}
	}

	private void Method06264()
	{
		monoBehaviour284_2.Method01657(Enum049.Pistol3, number767);
	}

	[CompilerGenerated]
	private void Method06265()
	{
		monoBehaviour284_2.Method01657(Enum049.Pistol, number767);
	}

	[CompilerGenerated]
	private void Method06266()
	{
		monoBehaviour284_2.Method01657(Enum049.Rifle, number767);
	}
}
