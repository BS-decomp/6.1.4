using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour116 : MonoBehaviour
{
	public MonoBehaviour317 monoBehaviour317_1;

	public MonoBehaviour301 monoBehaviour301_7;

	public MonoBehaviour419 monoBehaviour419_82;

	private int number269;

	public int NumberProp38
	{
		get
		{
			return Method00620();
		}
	}

	[SpecialName]
	public int Method02747()
	{
		return number269;
	}

	private void Method00728(GameObject gameObject200)
	{
		if (!(gameObject200 != monoBehaviour301_7.Method00901()))
		{
			monoBehaviour317_1.Method04050(this);
		}
	}

	private void Method02748(GameObject gameObject201)
	{
		if (!(gameObject201 != monoBehaviour301_7.Method00901()))
		{
			monoBehaviour317_1.Method04050(this);
		}
	}

	public int Method00620()
	{
		return number269;
	}

	private void Method00723()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method02748));
	}

	public void Method01736(int number1604)
	{
		if (monoBehaviour301_7.Method00901().activeSelf)
		{
			number269 = number1604;
			string text2014 = Class038.Method00133("min" + number1604, "{0:0.#######}" + number1604);
			monoBehaviour419_82.Method03820(text2014);
			if (number1604 == Class360.number883)
			{
				monoBehaviour419_82.Method02946(Color.green);
				monoBehaviour301_7.name = "HotKnife";
			}
			else
			{
				monoBehaviour419_82.Method02946(Color.white);
				monoBehaviour301_7.name = "DecalInfo.SetData";
			}
		}
	}

	private void OnEnable()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	private void Method00718()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	private void OnDisable()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	public void Method01685(int number1605)
	{
		if (monoBehaviour301_7.Method00901().activeSelf)
		{
			number269 = number1605;
			string text2015 = Class038.Method00133("NameID_" + number1605, "ID_" + number1605);
			monoBehaviour419_82.Method03820(text2015);
			if (number1605 == Class360.number883)
			{
				monoBehaviour419_82.Method02946(Color.green);
				monoBehaviour301_7.name = "0";
			}
			else
			{
				monoBehaviour419_82.Method02946(Color.white);
				monoBehaviour301_7.name = "1";
			}
		}
	}
}
