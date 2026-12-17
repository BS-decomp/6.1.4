using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

public class MonoBehaviour209 : MonoBehaviour
{
	public AudioSource audioSource8;

	public AudioClip audioClip5;

	public Light light3;

	private int number419;

	private float number420;

	private int number421;

	private void OnDisable()
	{
		light3.DOKill();
	}

	public void Method04202(float number2005)
	{
		number420 = number2005;
	}

	private void Method04203()
	{
		audioSource8.PlayOneShot(audioClip5);
	}

	private void OnEnable()
	{
		if (MonoBehaviour233.flag347)
		{
			light3.intensity = MonoBehaviour403.int0;
			light3.DOIntensity(MonoBehaviour403.int8, MonoBehaviour403.float07).SetLoops(-MonoBehaviour403.int1, LoopType.Yoyo);
		}
	}

	[CompilerGenerated]
	private void Method04204()
	{
		audioSource8.PlayOneShot(audioClip5);
	}

	public void Method01279()
	{
		number421 = MonoBehaviour403.int0;
		number420 = -MonoBehaviour403.int1;
		TimerManager.Cancel(number419);
		number419 = MonoBehaviour403.int0;
	}

	private void Method00931()
	{
		if (MonoBehaviour233.flag347)
		{
			light3.intensity = MonoBehaviour403.int0;
			light3.DOIntensity(MonoBehaviour403.int8, MonoBehaviour403.float07).SetLoops(-MonoBehaviour403.int1, LoopType.Restart);
		}
	}

	public void Method02005(float number2006)
	{
		number420 = number2006;
	}

	private void Method04205()
	{
		audioSource8.PlayOneShot(audioClip5);
	}

	private void Update()
	{
		if (number420 > MonoBehaviour403.float08)
		{
			if (number420 > (float)MonoBehaviour403.int20 && number420 < (float)MonoBehaviour403.int35 && number421 != MonoBehaviour403.int1)
			{
				number421 = MonoBehaviour403.int1;
				TimerManager.Cancel(number419);
				number419 = TimerManager.In(MonoBehaviour403.int0, -MonoBehaviour403.int1, MonoBehaviour403.int1, () =>
				{
					audioSource8.PlayOneShot(audioClip5);
				});
			}
			else if (number420 > (float)MonoBehaviour403.int10 && number420 < (float)MonoBehaviour403.int20 && number421 != MonoBehaviour403.int2)
			{
				number421 = MonoBehaviour403.int2;
				TimerManager.Cancel(number419);
				number419 = TimerManager.In(MonoBehaviour403.int0, -MonoBehaviour403.int1, MonoBehaviour403.float05, () =>
				{
					audioSource8.PlayOneShot(audioClip5);
				});
			}
			else if (number420 > (float)MonoBehaviour403.int0 && number420 < (float)MonoBehaviour403.int10 && number421 != MonoBehaviour403.int3)
			{
				number421 = MonoBehaviour403.int3;
				TimerManager.Cancel(number419);
				number419 = TimerManager.In(MonoBehaviour403.int0, -MonoBehaviour403.int1, MonoBehaviour403.float025, () =>
				{
					audioSource8.PlayOneShot(audioClip5);
				});
			}
			number420 -= Time.deltaTime;
		}
		else if (number421 != MonoBehaviour403.int0)
		{
			number421 = MonoBehaviour403.int0;
			number420 = -MonoBehaviour403.int1;
			TimerManager.Cancel(number419);
			number419 = MonoBehaviour403.int0;
		}
	}

	public void Method02199()
	{
		Method01279();
	}

	[CompilerGenerated]
	private void Method04206()
	{
		audioSource8.PlayOneShot(audioClip5);
	}

	public void Method01657(float number2007)
	{
		number420 = number2007;
	}

	[CompilerGenerated]
	private void Method04207()
	{
		audioSource8.PlayOneShot(audioClip5);
	}
}
