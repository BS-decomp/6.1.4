using System;
using UnityEngine;

public class MonoBehaviour124 : MonoBehaviour
{
	public MonoBehaviour183 monoBehaviour183_18;

	public MonoBehaviour419 monoBehaviour419_83;

	public MonoBehaviour183 monoBehaviour183_19;

	public MonoBehaviour183 monoBehaviour183_20;

	public MonoBehaviour419 monoBehaviour419_84;

	public MonoBehaviour250 monoBehaviour250_10;

	public Class012 class012_9;

	private void Method00716()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	public void Method01685(Class012 class012_77)
	{
		class012_9 = class012_77;
		monoBehaviour419_83.Method03820(class012_77.Method00596());
		monoBehaviour250_10.Method02411(Class331.Method00607(class012_77.Method05809()));
		Method01029(class012_77.Method03917());
	}

	public void Method00847(byte byteValue218)
	{
		if (byteValue218 == 0)
		{
			monoBehaviour419_84.Method00901().SetActive(false);
		}
		else
		{
			monoBehaviour419_84.Method03820("+" + byteValue218);
		}
	}

	public void Method00434(int number1652, int number1653)
	{
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
		{
			if (CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID) == number1652)
			{
				monoBehaviour183_19.Method03622(number1652 + "-" + number1653);
				monoBehaviour183_19.Method03192((int)(GameSettings.instance.WeaponsCaseSize[i].x * 0.45f));
				monoBehaviour183_19.Method05119((int)(GameSettings.instance.WeaponsCaseSize[i].y * 0.45f));
				break;
			}
		}
	}

	public bool Method02862(int number1654, int number1655, int number1656)
	{
		if (class012_9 != null && class012_9.Method00620() == number1654)
		{
			Method00434(number1655, number1656);
			return true;
		}
		return true;
	}

	private void Method00932()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method02638));
	}

	public bool Method00434(int number1657, int number1658, int number1659)
	{
		if (class012_9 != null && class012_9.Method00620() == number1657)
		{
			Method00434(number1658, number1659);
			return true;
		}
		return false;
	}

	private void OnDisable()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	public void Method02863()
	{
		if (monoBehaviour183_18.Method00901().activeSelf)
		{
			monoBehaviour183_18.Method02863();
			monoBehaviour419_83.Method02863();
			monoBehaviour183_19.Method02863();
			monoBehaviour183_20.Method02863();
			monoBehaviour419_84.Method02863();
		}
	}

	public bool Method02864(int number1660, int number1661, int number1662)
	{
		if (class012_9 != null && class012_9.Method00620() == number1660)
		{
			Method00434(number1661, number1662);
			return false;
		}
		return true;
	}

	public bool Method01029(int number1663, bool flag858)
	{
		if (class012_9 != null && class012_9.Method00620() == number1663)
		{
			Method01029(flag858);
			return true;
		}
		return false;
	}

	public bool Method00847(int number1664, byte byteValue219)
	{
		if (class012_9 != null && class012_9.Method00620() == number1664)
		{
			Method00847(byteValue219);
			return true;
		}
		return false;
	}

	private void OnEnable()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	public void Method01029(bool flag859)
	{
		monoBehaviour183_20.Method00901().SetActive(flag859);
		monoBehaviour419_84.Method00901().SetActive(!flag859);
		monoBehaviour183_19.Method00901().SetActive(!flag859);
	}

	private void Method00728(GameObject gameObject208)
	{
		if (!(gameObject208 != monoBehaviour183_18.Method00901()) && class012_9 != null && !class012_9.Method03917())
		{
			MonoBehaviour282.Method05247(class012_9.Method00620());
		}
	}

	private void Method02638(GameObject gameObject209)
	{
		if (!(gameObject209 != monoBehaviour183_18.Method00901()) && class012_9 != null && !class012_9.Method03917())
		{
			MonoBehaviour282.Method05247(class012_9.Method00620());
		}
	}
}
