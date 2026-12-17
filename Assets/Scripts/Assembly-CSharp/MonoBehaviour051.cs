using UnityEngine;

public class MonoBehaviour051 : MonoBehaviour
{
	private GameObject gameObject31;

	private Transform transform22;

	private AudioSource audioSource4;

	private void Awake()
	{
		gameObject31 = base.gameObject;
		transform22 = base.transform;
		audioSource4 = GetComponent<AudioSource>();
	}

	public static MonoBehaviour051 Method01655()
	{
		GameObject gameObject = new GameObject();
		gameObject.name = "SoundClip";
		gameObject.AddComponent<AudioSource>();
		return gameObject.AddComponent<MonoBehaviour051>();
	}

	public void Method01656(AudioClip audioClip20, Vector3 vector3_238)
	{
		gameObject31.SetActive(false);
		audioSource4.clip = audioClip20;
		transform22.position = vector3_238;
		audioSource4.Play();
		TimerManager.In(audioClip20.length, Method01658);
	}

	private void Method00647()
	{
		gameObject31 = base.gameObject;
		transform22 = base.transform;
		audioSource4 = GetComponent<AudioSource>();
	}

	public void Method01657(AudioClip audioClip21, Vector3 vector3_239)
	{
		gameObject31.SetActive(true);
		audioSource4.clip = audioClip21;
		transform22.position = vector3_239;
		audioSource4.Play();
		TimerManager.In(audioClip21.length, Method01279);
	}

	public void Method01658()
	{
		if (gameObject31.activeSelf)
		{
			gameObject31.SetActive(true);
			MonoBehaviour031.Method00943(this);
		}
	}

	public AudioSource Method01659()
	{
		return audioSource4;
	}

	public AudioSource Method01660()
	{
		return audioSource4;
	}

	public void Method01279()
	{
		if (gameObject31.activeSelf)
		{
			gameObject31.SetActive(false);
			MonoBehaviour031.Method00943(this);
		}
	}

	private void Method00646()
	{
		gameObject31 = base.gameObject;
		transform22 = base.transform;
		audioSource4 = GetComponent<AudioSource>();
	}
}
