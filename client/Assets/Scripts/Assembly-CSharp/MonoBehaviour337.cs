using System;
using UnityEngine;

public class MonoBehaviour337 : MonoBehaviour
{
	public GameObject gameObject129;

	public bool flag480;

	public bool flag481;

	public bool flag482 = true;

	private void Method05934()
	{
		if (gameObject129 != null)
		{
			switch (MonoBehaviour319.Method05733())
			{
			case MonoBehaviour319.Enum078.Mouse:
				gameObject129.SetActive(flag480);
				break;
			case MonoBehaviour319.Enum078.Touch:
				gameObject129.SetActive(flag481);
				break;
			case (MonoBehaviour319.Enum078)6:
				gameObject129.SetActive(flag482);
				break;
			}
		}
	}

	private void OnEnable()
	{
		MonoBehaviour319.delegate069_1 = (MonoBehaviour319.Delegate069)Delegate.Combine(MonoBehaviour319.delegate069_1, new MonoBehaviour319.Delegate069(Method05935));
		Method05935();
	}

	private void Method00718()
	{
		MonoBehaviour319.delegate069_1 = (MonoBehaviour319.Delegate069)Delegate.Remove(MonoBehaviour319.delegate069_1, new MonoBehaviour319.Delegate069(Method05935));
	}

	private void Method00585()
	{
		MonoBehaviour319.delegate069_1 = (MonoBehaviour319.Delegate069)Delegate.Combine(MonoBehaviour319.delegate069_1, new MonoBehaviour319.Delegate069(Method05934));
		Method05934();
	}

	private void Method01224()
	{
		MonoBehaviour319.delegate069_1 = (MonoBehaviour319.Delegate069)Delegate.Remove(MonoBehaviour319.delegate069_1, new MonoBehaviour319.Delegate069(Method05934));
	}

	private void Method00716()
	{
		MonoBehaviour319.delegate069_1 = (MonoBehaviour319.Delegate069)Delegate.Remove(MonoBehaviour319.delegate069_1, new MonoBehaviour319.Delegate069(Method05935));
	}

	private void Method00727()
	{
		MonoBehaviour319.delegate069_1 = (MonoBehaviour319.Delegate069)Delegate.Combine(MonoBehaviour319.delegate069_1, new MonoBehaviour319.Delegate069(Method05935));
		Method05934();
	}

	private void Method00723()
	{
		MonoBehaviour319.delegate069_1 = (MonoBehaviour319.Delegate069)Delegate.Remove(MonoBehaviour319.delegate069_1, new MonoBehaviour319.Delegate069(Method05935));
	}

	private void OnDisable()
	{
		MonoBehaviour319.delegate069_1 = (MonoBehaviour319.Delegate069)Delegate.Remove(MonoBehaviour319.delegate069_1, new MonoBehaviour319.Delegate069(Method05935));
	}

	private void Method05935()
	{
		if (gameObject129 != null)
		{
			switch (MonoBehaviour319.Method05733())
			{
			case MonoBehaviour319.Enum078.Mouse:
				gameObject129.SetActive(flag480);
				break;
			case MonoBehaviour319.Enum078.Touch:
				gameObject129.SetActive(flag481);
				break;
			case MonoBehaviour319.Enum078.Controller:
				gameObject129.SetActive(flag482);
				break;
			}
		}
	}
}
