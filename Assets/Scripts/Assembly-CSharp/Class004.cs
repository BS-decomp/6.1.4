using System.Collections.Generic;
using UnityEngine;

public static class Class004
{
	public static void Method00317(AudioSource audioSource12, List<AudioClip> listOfAudioClip1, Vector2 vector2_84)
	{
		if (audioSource12 == null || listOfAudioClip1 == null || listOfAudioClip1.Count == 0)
		{
			return;
		}
		AudioClip audioClip = listOfAudioClip1[Random.Range(0, listOfAudioClip1.Count)];
		if (!(audioClip == null))
		{
			if (vector2_84 == Vector2.one)
			{
				audioSource12.pitch = Time.timeScale;
			}
			else
			{
				audioSource12.pitch = Random.Range(vector2_84.x, vector2_84.y) * Time.timeScale;
			}
			audioSource12.PlayOneShot(audioClip);
		}
	}

	public static void Method00317(AudioSource audioSource13, List<AudioClip> listOfAudioClip2)
	{
		Method00317(audioSource13, listOfAudioClip2, Vector2.one);
	}
}
