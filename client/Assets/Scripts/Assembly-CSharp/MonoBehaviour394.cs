using System;
using UnityEngine;

public class MonoBehaviour394 : MonoBehaviour109
{
	public GameObject gameObject152;

	public GameObject gameObject153;

	public void Method06718()
	{
		gameObject152.SetActive(false);
		gameObject153.SetActive(false);
		PlayerPrefs.SetInt(Class243.Method04914("visible"), 1);
	}

	public void OnClickTraining(bool isTraining)
	{
		gameObject153.SetActive(false);
		if (isTraining)
		{
			Method06722();
		}
		else
		{
			Class280.Method05495(Class243.Method04914("YvQSIA=="));
		}
	}

	public void OnPrivacyPolicy()
	{
		Application.OpenURL(Class243.Method04914("R+UIJepNz50qPZ1lO4dQ9PxVmYuq35ZTkF2s4/OwkyvXyo22vWQu"));
	}

	public void Method06719()
	{
		Application.OpenURL(Class243.Method04914("a94oIrUHjtt5"));
	}

	private void Method00931()
	{
		Class033.delegate015_8 = (Class033.Delegate015)Delegate.Combine(Class033.delegate015_8, new Class033.Delegate015(OnJoinedRoom));
	}

	private void Method06720()
	{
		gameObject152.SetActive(true);
		MonoBehaviour285.Method02839();
	}

	private void Method04138()
	{
		Class280.Method05495(Class243.Method04914("Connection account"));
	}

	private void OnJoinedRoom()
	{
		Class280.Method05495(Class243.Method04914("YvAVO4QXlIA9LJl9"));
	}

	private void OnEnable()
	{
		Class033.delegate015_8 = (Class033.Delegate015)Delegate.Combine(Class033.delegate015_8, new Class033.Delegate015(OnJoinedRoom));
	}

	private void OnDisable()
	{
		Class033.delegate015_8 = (Class033.Delegate015)Delegate.Remove(Class033.delegate015_8, new Class033.Delegate015(OnJoinedRoom));
	}

	public void Method06721()
	{
		gameObject152.SetActive(true);
		gameObject153.SetActive(true);
		PlayerPrefs.SetInt(Class243.Method04914("packageName"), 0);
	}

	public void OnAccept()
	{
		gameObject152.SetActive(false);
		gameObject153.SetActive(true);
		PlayerPrefs.SetInt(Class243.Method04914("aNUsBw=="), 1);
	}

	private void Start()
	{
		if (PlayerPrefs.GetInt(Class243.Method04914("aNUsBw=="), 0) == 0)
		{
			Method06720();
		}
		else
		{
			Class280.Method05495(Class243.Method04914("YvQSIA=="));
		}
	}

	private void Method06722()
	{
		Class033.Method01097(true);
		Class033.Method01154(Class243.Method04914("W+QIOqILgYM="));
	}
}
