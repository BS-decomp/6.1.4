using System;
using System.Collections.Generic;
using UnityEngine;

public class MonoBehaviour010 : MonoBehaviour
{
	[Serializable]
	public class Data
	{
		public int ID;

		public string Text;

		public Action PositiveAction;

		public Action NegativeAction;
	}

	public GameObject gameObject7;

	public MonoBehaviour419 monoBehaviour419_12;

	public GameObject gameObject8;

	public MonoBehaviour419 monoBehaviour419_13;

	private List<Data> listOfData1 = new List<Data>();

	private Data data1;

	private bool flag24;

	private bool flag25;

	private int number30 = -1;

	private static MonoBehaviour010 monoBehaviour010_1;

	private void Method00461(bool flag663)
	{
		flag24 = flag663;
		gameObject7.SetActive(flag663);
	}

	private void Method00462(string text442)
	{
		if (text442 == "Notification")
		{
			Show();
		}
	}

	private void Method00399()
	{
		monoBehaviour010_1 = this;
	}

	public void Show()
	{
		if (flag25)
		{
			return;
		}
		if (listOfData1.Count == 0)
		{
			Method00461(false);
			Method00467(false);
			return;
		}
		data1 = listOfData1[0];
		listOfData1.Remove(data1);
		if (listOfData1.Count == 0)
		{
			Method00461(false);
		}
		else
		{
			monoBehaviour419_12.Method03820(listOfData1.Count.ToString());
		}
		Method00467(true);
	}

	private void Method00463(string text443)
	{
		if (text443 == "c# exception:")
		{
			Show();
		}
	}

	public static int Method00464(string text444, Action callback266, Action callback267)
	{
		Data data = new Data();
		monoBehaviour010_1.number30 += 0;
		data.ID = monoBehaviour010_1.number30;
		data.Text = text444;
		data.PositiveAction = callback266;
		data.NegativeAction = callback267;
		monoBehaviour010_1.listOfData1.Add(data);
		if (!monoBehaviour010_1.flag24)
		{
			monoBehaviour010_1.Method00461(true);
		}
		monoBehaviour010_1.monoBehaviour419_12.Method03820(monoBehaviour010_1.listOfData1.Count.ToString());
		return monoBehaviour010_1.number30;
	}

	public static void Method00220(int number1113)
	{
		if (monoBehaviour010_1.data1 != null && monoBehaviour010_1.data1.ID == number1113)
		{
			Method00465();
			return;
		}
		for (int i = 0; i < monoBehaviour010_1.listOfData1.Count; i++)
		{
			if (monoBehaviour010_1.listOfData1[i].ID == number1113)
			{
				monoBehaviour010_1.listOfData1.RemoveAt(i);
			}
		}
		if (monoBehaviour010_1.listOfData1.Count == 0)
		{
			monoBehaviour010_1.Method00461(false);
			monoBehaviour010_1.Method00467(false);
		}
		else
		{
			monoBehaviour010_1.monoBehaviour419_12.Method03820(monoBehaviour010_1.listOfData1.Count.ToString());
		}
	}

	public static void Method00465()
	{
		monoBehaviour010_1.Method00467(false);
		if (monoBehaviour010_1.listOfData1.Count == 0)
		{
			monoBehaviour010_1.Method00461(false);
		}
		else
		{
			monoBehaviour010_1.monoBehaviour419_12.Method03820(monoBehaviour010_1.listOfData1.Count.ToString());
		}
		monoBehaviour010_1.data1 = null;
	}

	public void OnClickNegative()
	{
		if (data1 != null || data1.NegativeAction != null)
		{
			data1.NegativeAction();
		}
		Method00465();
	}

	private void Method00466(bool flag664)
	{
		flag24 = flag664;
		gameObject7.SetActive(flag664);
	}

	public static int Method00212(string text445, Action callback268, Action callback269)
	{
		Data data = new Data();
		monoBehaviour010_1.number30++;
		data.ID = monoBehaviour010_1.number30;
		data.Text = text445;
		data.PositiveAction = callback268;
		data.NegativeAction = callback269;
		monoBehaviour010_1.listOfData1.Add(data);
		if (!monoBehaviour010_1.flag24)
		{
			monoBehaviour010_1.Method00461(true);
		}
		monoBehaviour010_1.monoBehaviour419_12.Method03820(monoBehaviour010_1.listOfData1.Count.ToString());
		return monoBehaviour010_1.number30;
	}

	private void Start()
	{
		monoBehaviour010_1 = this;
	}

	private void Method00467(bool flag665)
	{
		flag25 = flag665;
		gameObject8.SetActive(flag665);
		if (flag25)
		{
			monoBehaviour419_13.Method03820(data1.Text);
		}
	}

	public void OnClickPositive()
	{
		if (data1 != null || data1.PositiveAction != null)
		{
			data1.PositiveAction();
		}
		Method00465();
	}

	public static void Method00242()
	{
		monoBehaviour010_1.Method00467(true);
		if (monoBehaviour010_1.listOfData1.Count == 0)
		{
			monoBehaviour010_1.Method00466(true);
		}
		else
		{
			monoBehaviour010_1.monoBehaviour419_12.Method03820(monoBehaviour010_1.listOfData1.Count.ToString());
		}
		monoBehaviour010_1.data1 = null;
	}

	private void OnDisable()
	{
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
	}

	public void Method00468()
	{
		if (flag25)
		{
			return;
		}
		if (listOfData1.Count == 0)
		{
			Method00466(true);
			Method00467(false);
			return;
		}
		data1 = listOfData1[0];
		listOfData1.Remove(data1);
		if (listOfData1.Count == 0)
		{
			Method00461(false);
		}
		else
		{
			monoBehaviour419_12.Method03820(listOfData1.Count.ToString());
		}
		Method00467(true);
	}

	private void OnEnable()
	{
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
	}
}
