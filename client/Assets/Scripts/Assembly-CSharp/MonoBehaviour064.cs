using System;
using System.Collections.Generic;
using UnityEngine;

public class MonoBehaviour064 : MonoBehaviour
{
	[Serializable]
	public class WeaponData
	{
		[Class189]
		public int Weapon;
	}

	[Range(1f, 50f)]
	public int number168 = 1;

	public bool flag131;

	public List<WeaponData> listOfWeaponData1 = new List<WeaponData>();

	public MonoBehaviour310 monoBehaviour310_1;

	private GameObject gameObject36;

	private void Method01799(int number1467, int number1466)
	{
		if (number1467 == number168)
		{
			gameObject36.SetActive(false);
			if (number1466 == Class033.Method01085().Method00620())
			{
				Method01807();
			}
		}
	}

	public void Method01800()
	{
		MonoBehaviour272.Method05190(number168);
	}

	private void Method01801()
	{
		gameObject36.SetActive(true);
		monoBehaviour310_1.number664 = listOfWeaponData1[UnityEngine.Random.Range(0, listOfWeaponData1.Count)].Weapon;
	}

	private void Method01802()
	{
		gameObject36.SetActive(true);
		monoBehaviour310_1.number664 = listOfWeaponData1[UnityEngine.Random.Range(0, listOfWeaponData1.Count)].Weapon;
	}

	private void Method01803(int number1469, int number1468)
	{
		if (number1469 == number168)
		{
			gameObject36.SetActive(false);
			if (number1468 == Class033.Method01085().Method00620())
			{
				Method01807();
			}
		}
	}

	private void Method01804(int number1471, int number1470)
	{
		if (number1471 == number168)
		{
			gameObject36.SetActive(true);
			if (number1470 == Class033.Method01085().Method00620())
			{
				Method01807();
			}
		}
	}

	private void Start()
	{
		gameObject36 = base.gameObject;
		MonoBehaviour005.Method00372("StartRound", Method01802);
		MonoBehaviour005.Method00372<int, int>("EventPickupBox", Method01805);
		monoBehaviour310_1.Method05581(Method01806);
	}

	private void Method01805(int number1473, int number1472)
	{
		if (number1473 == number168)
		{
			gameObject36.SetActive(false);
			if (number1472 == Class033.Method01085().Method00620())
			{
				Method01807();
			}
		}
	}

	public void Method01806()
	{
		MonoBehaviour272.Method05190(number168);
	}

	private void Method01807()
	{
		flag131 = true;
		MonoBehaviour272.Method00434(monoBehaviour310_1.number664);
	}

	private void Method01808()
	{
		flag131 = true;
		MonoBehaviour272.Method00434(monoBehaviour310_1.number664);
	}

	private void Method01809()
	{
		gameObject36.SetActive(true);
		monoBehaviour310_1.number664 = listOfWeaponData1[UnityEngine.Random.Range(1, listOfWeaponData1.Count)].Weapon;
	}
}
