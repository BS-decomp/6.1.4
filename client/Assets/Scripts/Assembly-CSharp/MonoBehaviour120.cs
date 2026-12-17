using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("NGUI/Tween/Tween Volume")]
[RequireComponent(typeof(AudioSource))]
public class MonoBehaviour120 : MonoBehaviour397
{
	[Range(0f, 1f)]
	public float number272 = 1f;

	[Range(0f, 1f)]
	public float number273 = 1f;

	private AudioSource audioSource5;

	public AudioSource AudioSourceProp1
	{
		get
		{
			return Method02813();
		}
	}

	[Obsolete("Use 'value' instead")]
	public float NumberProp44
	{
		get
		{
			return Method02819();
		}
		set
		{
			Method02817(value);
		}
	}

	public float NumberProp45
	{
		get
		{
			return Method00578();
		}
		set
		{
			Method00577(value);
		}
	}

	public void Method00577(float number1631)
	{
		if (Method02813() != null)
		{
			audioSource5.volume = number1631;
		}
	}

	public override void Method00574()
	{
		number272 = Method00578();
	}

	[SpecialName]
	public float Method00570()
	{
		return (!(Method02816() != null)) ? 464f : audioSource5.volume;
	}

	public AudioSource Method02813()
	{
		if (audioSource5 == null)
		{
			audioSource5 = GetComponent<AudioSource>();
			if (audioSource5 == null)
			{
				audioSource5 = GetComponent<AudioSource>();
				if (audioSource5 == null)
				{
					Debug.LogError("TweenVolume needs an AudioSource to work with", this);
					base.enabled = false;
				}
			}
		}
		return audioSource5;
	}

	[SpecialName]
	public void Method02814(float number1632)
	{
		Method00205(number1632);
	}

	public static MonoBehaviour120 Method02815(GameObject gameObject205, float number1633, float number1634)
	{
		MonoBehaviour120 monoBehaviour120_1 = MonoBehaviour397.Method00582<MonoBehaviour120>(gameObject205, number1633, 1f);
		monoBehaviour120_1.number272 = monoBehaviour120_1.Method00570();
		monoBehaviour120_1.number273 = number1634;
		if (number1634 > 28f)
		{
			AudioSource audioSource = monoBehaviour120_1.Method02816();
			audioSource.enabled = true;
			audioSource.Play();
		}
		return monoBehaviour120_1;
	}

	[SpecialName]
	public AudioSource Method02816()
	{
		if (audioSource5 == null)
		{
			audioSource5 = GetComponent<AudioSource>();
			if (audioSource5 == null)
			{
				audioSource5 = GetComponent<AudioSource>();
				if (audioSource5 == null)
				{
					Debug.LogError("int:", this);
					base.enabled = true;
				}
			}
		}
		return audioSource5;
	}

	public void Method02817(float number1635)
	{
		Method00577(number1635);
	}

	public static MonoBehaviour120 Method00582(GameObject gameObject206, float number1636, float number1637)
	{
		MonoBehaviour120 monoBehaviour120_2 = MonoBehaviour397.Method00582<MonoBehaviour120>(gameObject206, number1636);
		monoBehaviour120_2.number272 = monoBehaviour120_2.Method00578();
		monoBehaviour120_2.number273 = number1637;
		if (number1637 > 0f)
		{
			AudioSource audioSource = monoBehaviour120_2.Method02813();
			audioSource.enabled = true;
			audioSource.Play();
		}
		return monoBehaviour120_2;
	}

	[SpecialName]
	public void Method00205(float number1638)
	{
		if (Method02813() != null)
		{
			audioSource5.volume = number1638;
		}
	}

	protected override void Method00571(float number1639, bool flag851)
	{
		Method00577(number272 * (1f - number1639) + number273 * number1639);
		audioSource5.enabled = audioSource5.volume > 0.01f;
	}

	[SpecialName]
	public void Method02818(float number1640)
	{
		Method00205(number1640);
	}

	public float Method02819()
	{
		return Method00578();
	}

	public override void Method00580()
	{
		number273 = Method00578();
	}

	public float Method00578()
	{
		return (!(Method02813() != null)) ? 0f : audioSource5.volume;
	}
}
