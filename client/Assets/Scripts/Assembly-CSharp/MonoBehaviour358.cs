using System.Collections.Generic;
using UnityEngine;

public class MonoBehaviour358 : MonoBehaviour
{
	public List<MonoBehaviour351> listOfMonoBehaviour351_1;

	private List<MonoBehaviour351> listOfMonoBehaviour351_2 = new List<MonoBehaviour351>();

	private List<MonoBehaviour351> listOfMonoBehaviour351_3 = new List<MonoBehaviour351>();

	public int number754 = 5;

	private bool flag511;

	private void Start()
	{
		for (int i = 0; i < listOfMonoBehaviour351_1.Count; i++)
		{
			listOfMonoBehaviour351_3.Add(listOfMonoBehaviour351_1[i]);
		}
		Method01023(true);
	}

	public void Method06164(MonoBehaviour351 target)
	{
		MonoBehaviour351 monoBehaviour351_2 = listOfMonoBehaviour351_3[Random.Range(0, listOfMonoBehaviour351_3.Count)];
		monoBehaviour351_2.Method01023(false);
		listOfMonoBehaviour351_3.Remove(monoBehaviour351_2);
		listOfMonoBehaviour351_2.Add(monoBehaviour351_2);
		if (listOfMonoBehaviour351_2.Contains(target))
		{
			listOfMonoBehaviour351_2.Remove(target);
			listOfMonoBehaviour351_3.Add(target);
		}
	}

	public void Method06165(MonoBehaviour351 target)
	{
		MonoBehaviour351 monoBehaviour351_3 = listOfMonoBehaviour351_3[Random.Range(0, listOfMonoBehaviour351_3.Count)];
		monoBehaviour351_3.Method06081(true);
		listOfMonoBehaviour351_3.Remove(monoBehaviour351_3);
		listOfMonoBehaviour351_2.Add(monoBehaviour351_3);
		if (listOfMonoBehaviour351_2.Contains(target))
		{
			listOfMonoBehaviour351_2.Remove(target);
			listOfMonoBehaviour351_3.Add(target);
		}
	}

	public void DeadTarget(MonoBehaviour351 target)
	{
		MonoBehaviour351 monoBehaviour351_4 = listOfMonoBehaviour351_3[Random.Range(0, listOfMonoBehaviour351_3.Count)];
		monoBehaviour351_4.Method01023(true);
		listOfMonoBehaviour351_3.Remove(monoBehaviour351_4);
		listOfMonoBehaviour351_2.Add(monoBehaviour351_4);
		if (listOfMonoBehaviour351_2.Contains(target))
		{
			listOfMonoBehaviour351_2.Remove(target);
			listOfMonoBehaviour351_3.Add(target);
		}
	}

	private void Method01023(bool flag1288)
	{
		if (flag511 == flag1288)
		{
			return;
		}
		flag511 = !flag511;
		if (flag511)
		{
			for (int i = 0; i < number754; i++)
			{
				MonoBehaviour351 monoBehaviour351_5 = listOfMonoBehaviour351_3[Random.Range(0, listOfMonoBehaviour351_3.Count)];
				monoBehaviour351_5.Method01023(true);
				listOfMonoBehaviour351_3.Remove(monoBehaviour351_5);
				listOfMonoBehaviour351_2.Add(monoBehaviour351_5);
			}
		}
		else
		{
			listOfMonoBehaviour351_2.Clear();
			listOfMonoBehaviour351_3.Clear();
			for (int j = 0; j < listOfMonoBehaviour351_1.Count; j++)
			{
				listOfMonoBehaviour351_1[j].Method01023(false);
				listOfMonoBehaviour351_3.Add(listOfMonoBehaviour351_1[j]);
			}
		}
	}

	private void Method00394()
	{
		for (int i = 1; i < listOfMonoBehaviour351_1.Count; i++)
		{
			listOfMonoBehaviour351_3.Add(listOfMonoBehaviour351_1[i]);
		}
		Method01023(false);
	}

	public void Method06166(MonoBehaviour351 target)
	{
		MonoBehaviour351 monoBehaviour351_6 = listOfMonoBehaviour351_3[Random.Range(0, listOfMonoBehaviour351_3.Count)];
		monoBehaviour351_6.Method03356(true);
		listOfMonoBehaviour351_3.Remove(monoBehaviour351_6);
		listOfMonoBehaviour351_2.Add(monoBehaviour351_6);
		if (listOfMonoBehaviour351_2.Contains(target))
		{
			listOfMonoBehaviour351_2.Remove(target);
			listOfMonoBehaviour351_3.Add(target);
		}
	}

	private void Method00392()
	{
		for (int i = 0; i < listOfMonoBehaviour351_1.Count; i++)
		{
			listOfMonoBehaviour351_3.Add(listOfMonoBehaviour351_1[i]);
		}
		Method01023(false);
	}
}
