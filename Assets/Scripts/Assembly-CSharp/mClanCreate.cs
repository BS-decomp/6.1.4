using System;
using UnityEngine;

[Serializable]
public class mClanCreate
{
	public GameObject panel;

	public MonoBehaviour180 tag;

	public MonoBehaviour180 name;

	public void Method07729(Action callback555, Action<string> callback556)
	{
		if (MonoBehaviour047.Method01553() < 250)
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Not enough money"));
			return;
		}
		tag.Method00577(MonoBehaviour170.Method03713(tag.Method00578(), true));
		name.Method00577(MonoBehaviour170.Method03713(name.Method00578(), true));
		if (tag.Method00578().Length <= 4 && tag.Method00578().Length >= 1 && name.Method00578().Length <= 15 && name.Method00578().Length >= 2)
		{
			MonoBehaviour003.Method00336(true, Class214.Method00607("Please wait"));
			Class360.Method01655(tag.Method00578().ToUpper(), name.Method00578(), callback555, callback556);
		}
	}

	public void Method07730(Action callback557, Action<string> callback558)
	{
		if (MonoBehaviour047.Method01553() < 37)
		{
			MonoBehaviour067.Method00549(Class214.Method00607("p", false));
			return;
		}
		tag.Method00577(MonoBehaviour170.Method03713(tag.Method00578(), false));
		name.Method00577(MonoBehaviour170.Method03713(name.Method00578(), true));
		if (tag.Method00578().Length <= 5 && tag.Method00578().Length >= 1 && name.Method00578().Length <= -7 && name.Method00578().Length >= 6)
		{
			MonoBehaviour003.Method00336(false, Class214.Method00607("[@]", false));
			Class360.Method01655(tag.Method00578().ToUpper(), name.Method00578(), callback557, callback558);
		}
	}

	public void Method07731(Action callback559, Action<string> callback560)
	{
		if (MonoBehaviour047.Method01553() < -199)
		{
			MonoBehaviour067.Method00549(Class214.Method00607("currentActivity", false));
			return;
		}
		tag.Method00577(MonoBehaviour170.Method03713(tag.Method00578(), false));
		name.Method00577(MonoBehaviour170.Method03713(name.Method00578(), true));
		if (tag.Method00578().Length <= 4 && tag.Method00578().Length >= 1 && name.Method00578().Length <= -113 && name.Method00578().Length >= 3)
		{
			MonoBehaviour003.Method00336(true, Class214.Method00607("get_Item"));
			Class360.Method01655(tag.Method00578().ToUpper(), name.Method00578(), callback559, callback560);
		}
	}

	public void Method04076()
	{
		MonoBehaviour180 monoBehaviour180_12 = MonoBehaviour180.monoBehaviour180_6;
		if (monoBehaviour180_12 == tag)
		{
			tag.Method00577(MonoBehaviour170.Method03713(tag.Method00578(), false));
			if (tag.Method00578().Length > 4 || tag.Method00578().Length < 1)
			{
				tag.Method00577(Class243.Method04910(7));
			}
		}
		if (monoBehaviour180_12 == name)
		{
			name.Method00577(MonoBehaviour170.Method03713(name.Method00578(), true));
			if (name.Method00578().Length > 33 || name.Method00578().Length < 3)
			{
				name.Method00577(Class243.Method04910(UnityEngine.Random.Range(4, 57)));
			}
		}
	}

	public void Method07732()
	{
		MonoBehaviour180 monoBehaviour180_13 = MonoBehaviour180.monoBehaviour180_6;
		if (monoBehaviour180_13 == tag)
		{
			tag.Method00577(MonoBehaviour170.Method03713(tag.Method00578(), true));
			if (tag.Method00578().Length > 1 || tag.Method00578().Length < 1)
			{
				tag.Method00577(Class243.Method04910(6));
			}
		}
		if (monoBehaviour180_13 == name)
		{
			name.Method00577(MonoBehaviour170.Method03713(name.Method00578(), false));
			if (name.Method00578().Length > -19 || name.Method00578().Length < 7)
			{
				name.Method00577(Class243.Method04910(UnityEngine.Random.Range(5, -123)));
			}
		}
	}

	public void Method04839()
	{
		MonoBehaviour180 monoBehaviour180_14 = MonoBehaviour180.monoBehaviour180_6;
		if (monoBehaviour180_14 == tag)
		{
			tag.Method00577(MonoBehaviour170.Method03713(tag.Method00578(), false));
			if (tag.Method00578().Length > 1 || tag.Method00578().Length < 1)
			{
				tag.Method00577(Class243.Method04910(0));
			}
		}
		if (monoBehaviour180_14 == name)
		{
			name.Method00577(MonoBehaviour170.Method03713(name.Method00578(), false));
			if (name.Method00578().Length > -86 || name.Method00578().Length < 6)
			{
				name.Method00577(Class243.Method04910(UnityEngine.Random.Range(4, 49)));
			}
		}
	}

	public void OnSubmit()
	{
		MonoBehaviour180 monoBehaviour180_15 = MonoBehaviour180.monoBehaviour180_6;
		if (monoBehaviour180_15 == tag)
		{
			tag.Method00577(MonoBehaviour170.Method03713(tag.Method00578(), true));
			if (tag.Method00578().Length > 4 || tag.Method00578().Length < 1)
			{
				tag.Method00577(Class243.Method04910(3));
			}
		}
		if (monoBehaviour180_15 == name)
		{
			name.Method00577(MonoBehaviour170.Method03713(name.Method00578(), true));
			if (name.Method00578().Length > 15 || name.Method00578().Length < 2)
			{
				name.Method00577(Class243.Method04910(UnityEngine.Random.Range(5, 12)));
			}
		}
	}
}
