using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Saved Option")]
public class MonoBehaviour413 : MonoBehaviour
{
	public string text279;

	private MonoBehaviour147 monoBehaviour147_13;

	private MonoBehaviour022 monoBehaviour022_29;

	private MonoBehaviour186 monoBehaviour186_6;

	private string TextProp73
	{
		get
		{
			return Method07018();
		}
	}

	private void OnEnable()
	{
		if (monoBehaviour147_13 != null)
		{
			EventDelegate.Method00212(monoBehaviour147_13.listOfEventDelegate17, Method07022);
			string text = PlayerPrefs.GetString(Method07018());
			if (!string.IsNullOrEmpty(text))
			{
				monoBehaviour147_13.Method00577(text);
			}
			return;
		}
		if (monoBehaviour022_29 != null)
		{
			EventDelegate.Method00212(monoBehaviour022_29.listOfEventDelegate1, Method07021);
			monoBehaviour022_29.Method00577(PlayerPrefs.GetInt(Method07018(), monoBehaviour022_29.flag37 ? 1 : 0) != 0);
			return;
		}
		if (monoBehaviour186_6 != null)
		{
			EventDelegate.Method00212(monoBehaviour186_6.listOfEventDelegate22, Method07017);
			monoBehaviour186_6.Method00577(PlayerPrefs.GetFloat(Method07018(), monoBehaviour186_6.Method00578()));
			return;
		}
		string text2 = PlayerPrefs.GetString(Method07018());
		MonoBehaviour022[] componentsInChildren = GetComponentsInChildren<MonoBehaviour022>(true);
		int i = 0;
		for (int num = componentsInChildren.Length; i < num; i++)
		{
			MonoBehaviour022 monoBehaviour022_33 = componentsInChildren[i];
			monoBehaviour022_33.Method00577(monoBehaviour022_33.name == text2);
		}
	}

	private void OnDisable()
	{
		if (monoBehaviour022_29 != null)
		{
			EventDelegate.Method00220(monoBehaviour022_29.listOfEventDelegate1, Method07021);
			return;
		}
		if (monoBehaviour147_13 != null)
		{
			EventDelegate.Method00220(monoBehaviour147_13.listOfEventDelegate17, Method07022);
			return;
		}
		if (monoBehaviour186_6 != null)
		{
			EventDelegate.Method00220(monoBehaviour186_6.listOfEventDelegate22, Method07017);
			return;
		}
		MonoBehaviour022[] componentsInChildren = GetComponentsInChildren<MonoBehaviour022>(true);
		int i = 0;
		for (int num = componentsInChildren.Length; i < num; i++)
		{
			MonoBehaviour022 monoBehaviour022_34 = componentsInChildren[i];
			if (monoBehaviour022_34.Method00578())
			{
				PlayerPrefs.SetString(Method07018(), monoBehaviour022_34.name);
				break;
			}
		}
	}

	public void Method07015()
	{
		PlayerPrefs.SetInt(Method07018(), MonoBehaviour022.monoBehaviour022_1.Method00578() ? 1 : 0);
	}

	[SpecialName]
	private string Method07016()
	{
		return (!string.IsNullOrEmpty(text279)) ? text279 : ("%" + base.name);
	}

	private void Method01224()
	{
		if (monoBehaviour022_29 != null)
		{
			EventDelegate.Method00220(monoBehaviour022_29.listOfEventDelegate1, Method07021);
			return;
		}
		if (monoBehaviour147_13 != null)
		{
			EventDelegate.Method00220(monoBehaviour147_13.listOfEventDelegate17, Method07022);
			return;
		}
		if (monoBehaviour186_6 != null)
		{
			EventDelegate.Method00220(monoBehaviour186_6.listOfEventDelegate22, Method07017);
			return;
		}
		MonoBehaviour022[] componentsInChildren = GetComponentsInChildren<MonoBehaviour022>(false);
		int i = 0;
		for (int num = componentsInChildren.Length; i < num; i++)
		{
			MonoBehaviour022 monoBehaviour022_35 = componentsInChildren[i];
			if (monoBehaviour022_35.Method00578())
			{
				PlayerPrefs.SetString(Method07020(), monoBehaviour022_35.name);
				break;
			}
		}
	}

	public void Method07017()
	{
		PlayerPrefs.SetFloat(Method07018(), MonoBehaviour186.monoBehaviour186_5.Method00578());
	}

	private string Method07018()
	{
		return (!string.IsNullOrEmpty(text279)) ? text279 : ("NGUI State: " + base.name);
	}

	private void Awake()
	{
		monoBehaviour147_13 = GetComponent<MonoBehaviour147>();
		monoBehaviour022_29 = GetComponent<MonoBehaviour022>();
		monoBehaviour186_6 = GetComponent<MonoBehaviour186>();
	}

	private void Method00942()
	{
		monoBehaviour147_13 = GetComponent<MonoBehaviour147>();
		monoBehaviour022_29 = GetComponent<MonoBehaviour022>();
		monoBehaviour186_6 = GetComponent<MonoBehaviour186>();
	}

	public void Method07019()
	{
		PlayerPrefs.SetFloat(Method07016(), MonoBehaviour186.monoBehaviour186_5.Method00578());
	}

	[SpecialName]
	private string Method07020()
	{
		return (!string.IsNullOrEmpty(text279)) ? text279 : ("c# exception:" + base.name);
	}

	public void Method07021()
	{
		PlayerPrefs.SetInt(Method07018(), MonoBehaviour022.monoBehaviour022_1.Method00578() ? 1 : 0);
	}

	public void Method07022()
	{
		PlayerPrefs.SetString(Method07018(), MonoBehaviour147.monoBehaviour147_8.Method00578());
	}

	private void Method00647()
	{
		monoBehaviour147_13 = GetComponent<MonoBehaviour147>();
		monoBehaviour022_29 = GetComponent<MonoBehaviour022>();
		monoBehaviour186_6 = GetComponent<MonoBehaviour186>();
	}
}
