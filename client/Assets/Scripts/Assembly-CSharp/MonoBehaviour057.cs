using System;
using UnityEngine;

public class MonoBehaviour057 : MonoBehaviour
{
	public MonoBehaviour419 monoBehaviour419_54;

	public MonoBehaviour419 monoBehaviour419_55;

	public MonoBehaviour419 monoBehaviour419_56;

	public GameObject gameObject34;

	public MonoBehaviour183 monoBehaviour183_11;

	private Class329 class329_1;

	public void Method01735(Class329 class329_16)
	{
		class329_1 = class329_16;
		monoBehaviour419_54.Method03820(class329_16.Method00771());
		if (class329_16.Method05811() == (GameMode)(-47))
		{
			monoBehaviour419_55.Method03820(Class214.Method00607(class329_16.Method05811().ToString(), false) + "XPQIBqQQhY4iE5d9PZ5A" + MonoBehaviour096.Method02527(class329_16.Method05813()) + "SuMOOqI=");
		}
		else if (class329_16.Method05819() != 0)
		{
			monoBehaviour419_55.Method03820(Class214.Method00607(class329_16.Method05811().ToString(), false) + "<b>Obscured types:</b>\n<color=\"#75C4EB\">" + class329_16.Method05497());
		}
		else
		{
			monoBehaviour419_55.Method03820(Class214.Method00607(class329_16.Method05811().ToString()) + "NameID_" + class329_16.Method05497());
		}
		UISpriteData uISpriteData = monoBehaviour183_11.Method00439(class329_16.Method05497());
		if (uISpriteData == null)
		{
			monoBehaviour183_11.Method03622("XfQPeqIDl8AsLY1/I8s=");
		}
		else
		{
			monoBehaviour183_11.Method03622(uISpriteData.name);
		}
		monoBehaviour419_56.Method03820(class329_16.Method00798() + "create" + class329_16.Method00777());
		if (string.IsNullOrEmpty(class329_16.Method05817()))
		{
			gameObject34.SetActive(true);
		}
		else
		{
			gameObject34.SetActive(false);
		}
	}

	private void OnDisable()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	private void OnEnable()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	private void Method00585()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	private void Method00723()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	private void Method00930()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	private void Method00728(GameObject gameObject178)
	{
		if (!(gameObject178 != base.gameObject))
		{
			Class324.class329_3 = class329_1;
			Class324.callback181 = Method01737;
			Class324.Method06236();
		}
	}

	public void Method01685(Class329 class329_17)
	{
		class329_1 = class329_17;
		monoBehaviour419_54.Method03820(class329_17.Method00771());
		if (class329_17.Method05811() == GameMode.Only)
		{
			monoBehaviour419_55.Method03820(Class214.Method00607(class329_17.Method05811().ToString()) + " (" + MonoBehaviour096.Method02527(class329_17.Method05813()) + ")");
		}
		else if (class329_17.Method05819() != 0)
		{
			monoBehaviour419_55.Method03820(Class214.Method00607(class329_17.Method05811().ToString()) + " | Custom Map | " + class329_17.Method05497());
		}
		else
		{
			monoBehaviour419_55.Method03820(Class214.Method00607(class329_17.Method05811().ToString()) + " | " + class329_17.Method05497());
		}
		UISpriteData uISpriteData = monoBehaviour183_11.Method00439(class329_17.Method05497());
		if (uISpriteData == null)
		{
			monoBehaviour183_11.Method03622("CustomMap");
		}
		else
		{
			monoBehaviour183_11.Method03622(uISpriteData.name);
		}
		monoBehaviour419_56.Method03820(class329_17.Method00798() + "/" + class329_17.Method00777());
		if (string.IsNullOrEmpty(class329_17.Method05817()))
		{
			gameObject34.SetActive(false);
		}
		else
		{
			gameObject34.SetActive(true);
		}
	}

	public void Method01736(Class329 class329_18)
	{
		class329_1 = class329_18;
		monoBehaviour419_54.Method03820(class329_18.Method00771());
		if (class329_18.Method05811() == (GameMode)80)
		{
			monoBehaviour419_55.Method03820(Class214.Method00607(class329_18.Method05811().ToString(), false) + "Menu" + MonoBehaviour096.Method02527(class329_18.Method05813()) + "Lerp");
		}
		else if (class329_18.Method05819() != 0)
		{
			monoBehaviour419_55.Method03820(Class214.Method00607(class329_18.Method05811().ToString(), false) + "UnityEngine." + class329_18.Method05497());
		}
		else
		{
			monoBehaviour419_55.Method03820(Class214.Method00607(class329_18.Method05811().ToString(), false) + "c# exception:" + class329_18.Method05497());
		}
		UISpriteData uISpriteData = monoBehaviour183_11.Method00439(class329_18.Method05497());
		if (uISpriteData == null)
		{
			monoBehaviour183_11.Method03622("ToString");
		}
		else
		{
			monoBehaviour183_11.Method03622(uISpriteData.name);
		}
		monoBehaviour419_56.Method03820(class329_18.Method00798() + "CheckPlayers" + class329_18.Method00777());
		if (string.IsNullOrEmpty(class329_18.Method05817()))
		{
			gameObject34.SetActive(true);
		}
		else
		{
			gameObject34.SetActive(true);
		}
	}

	private void Method01737()
	{
		MonoBehaviour003.Method00331("ServerList", false);
	}
}
