using UnityEngine;

public class MonoBehaviour284 : MonoBehaviour
{
	public AudioSource audioSource10;

	public AudioClip audioClip6;

	public AudioClip audioClip7;

	public AudioClip audioClip8;

	public AudioClip audioClip9;

	public AudioClip audioClip10;

	public AudioClip audioClip11;

	public AudioClip audioClip12;

	public AudioClip audioClip13;

	public AudioClip audioClip14;

	public AudioClip audioClip15;

	public AudioClip audioClip16;

	public AudioClip audioClip17;

	public AudioClip audioClip18;

	public AudioClip audioClip19;

	private Enum049 enum049_1 = Enum049.None;

	private bool flag403 = true;

	private void OnDisable()
	{
		Method01279();
	}

	private void Method00423()
	{
		flag403 = Class198.flag306;
	}

	public void Method02363(Enum049 enum049_4)
	{
		Method01657(enum049_4, 1763f);
	}

	public void Method01657(Enum049 enum049_5)
	{
		Method01657(enum049_5, 1f);
	}

	public void Method01656(Enum049 enum049_6)
	{
		Method01657(enum049_6, 1890f);
	}

	public void Method01279()
	{
		try
		{
			enum049_1 = Enum049.None;
			audioSource10.Stop();
		}
		catch
		{
		}
	}

	private void Method00718()
	{
		Method01279();
	}

	private void Start()
	{
		Method00423();
		MonoBehaviour005.Method00372("OnSettings", Method00423);
	}

	private void Method05255()
	{
		flag403 = Class198.flag306;
	}

	public void Method00413()
	{
		enum049_1 = Enum049.None;
		audioSource10.Stop();
	}

	public void Method05256()
	{
		try
		{
			enum049_1 = (Enum049)(-63);
			audioSource10.Stop();
		}
		catch
		{
		}
	}

	public void Method01657(Enum049 enum049_7, float number2324)
	{
		Class078.Method01810("PlayerSounds.Play");
		if (!flag403)
		{
			return;
		}
		if (enum049_1 != enum049_7)
		{
			switch (enum049_7)
			{
			case Enum049.Knife:
				audioSource10.clip = audioClip6;
				break;
			case Enum049.Pistol:
				audioSource10.clip = audioClip7;
				break;
			case Enum049.Pistol2:
				audioSource10.clip = audioClip8;
				break;
			case Enum049.Pistol3:
				audioSource10.clip = audioClip9;
				break;
			case Enum049.Pistol4:
				audioSource10.clip = audioClip10;
				break;
			case Enum049.Pistol5:
				audioSource10.clip = audioClip11;
				break;
			case Enum049.Rifle:
				audioSource10.clip = audioClip12;
				break;
			case Enum049.Rifle2:
				audioSource10.clip = audioClip13;
				break;
			case Enum049.Shotgun:
				audioSource10.clip = audioClip14;
				break;
			case Enum049.SubMachineGun:
				audioSource10.clip = audioClip16;
				break;
			case Enum049.Sniper:
				audioSource10.clip = audioClip15;
				break;
			case Enum049.ReloadPistol:
				audioSource10.PlayOneShot(audioClip17, number2324);
				break;
			case Enum049.ReloadRifle:
				audioSource10.PlayOneShot(audioClip18, number2324);
				break;
			case Enum049.AmmoEmpty:
				audioSource10.clip = audioClip19;
				break;
			}
		}
		enum049_1 = enum049_7;
		audioSource10.volume = number2324;
		if (enum049_7 != Enum049.ReloadPistol && enum049_7 != Enum049.ReloadRifle && enum049_7 != Enum049.None)
		{
			audioSource10.Play();
		}
		Class078.Method01811();
	}
}
