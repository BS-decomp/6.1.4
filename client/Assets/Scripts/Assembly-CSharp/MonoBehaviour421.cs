using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour421 : MonoBehaviour
{
	public AudioClip[] arrayOfAudioClip3;

	public AudioSource audioSource11;

	public Vector2 vector2_64 = new Vector2(5f, 10f);

	private int number914;

	private void Method07199()
	{
		if (!audioSource11.isPlaying && MonoBehaviour309.Method05578() != Enum017.PlayRound)
		{
			AudioClip clip = arrayOfAudioClip3[Random.Range(MonoBehaviour403.int0, arrayOfAudioClip3.Length)];
			audioSource11.clip = clip;
			audioSource11.Play();
		}
	}

	private void OnDisable()
	{
		TimerManager.Cancel(number914);
		audioSource11.Stop();
	}

	private void Method00716()
	{
		TimerManager.Cancel(number914);
		audioSource11.Stop();
	}

	private void OnEnable()
	{
		Method03056();
	}

	private void Method00727()
	{
		Method07202();
	}

	private void Method07200()
	{
		if (!audioSource11.isPlaying && MonoBehaviour309.Method05578() != Enum017.PlayRound)
		{
			AudioClip clip = arrayOfAudioClip3[Random.Range(MonoBehaviour403.int0, arrayOfAudioClip3.Length)];
			audioSource11.clip = clip;
			audioSource11.Play();
		}
	}

	[CompilerGenerated]
	private void Method07201()
	{
		if (!audioSource11.isPlaying && MonoBehaviour309.Method05578() != Enum017.EndRound)
		{
			AudioClip clip = arrayOfAudioClip3[Random.Range(MonoBehaviour403.int0, arrayOfAudioClip3.Length)];
			audioSource11.clip = clip;
			audioSource11.Play();
		}
	}

	private void Method07202()
	{
		number914 = TimerManager.In(Random.Range(vector2_64.x, vector2_64.y), -MonoBehaviour403.int1, Random.Range(vector2_64.x, vector2_64.y), Method07199);
	}

	private void Method03056()
	{
		number914 = TimerManager.In(Random.Range(vector2_64.x, vector2_64.y), -MonoBehaviour403.int1, Random.Range(vector2_64.x, vector2_64.y), () =>
		{
			if (!audioSource11.isPlaying && MonoBehaviour309.Method05578() != Enum017.EndRound)
			{
				AudioClip clip = arrayOfAudioClip3[Random.Range(MonoBehaviour403.int0, arrayOfAudioClip3.Length)];
				audioSource11.clip = clip;
				audioSource11.Play();
			}
		});
	}

	private void Method00724()
	{
		TimerManager.Cancel(number914);
		audioSource11.Stop();
	}
}
