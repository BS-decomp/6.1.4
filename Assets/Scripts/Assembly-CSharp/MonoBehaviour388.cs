using System.Collections.Generic;
using UnityEngine;

public class MonoBehaviour388 : MonoBehaviour
{
	private sealed class Class341
	{
		internal MonoBehaviour419 monoBehaviour419_149;

		internal void Method06647()
		{
			monoBehaviour419_149.Method00901().SetActive(false);
			monoBehaviour388_1.monoBehaviour033_9.Method00994(false);
			monoBehaviour388_1.listOfMonoBehaviour419_1.Add(monoBehaviour419_149);
		}

		internal void Method06648()
		{
			monoBehaviour419_149.Method00901().SetActive(false);
			monoBehaviour388_1.monoBehaviour033_9.Method00994(true);
			monoBehaviour388_1.listOfMonoBehaviour419_1.Add(monoBehaviour419_149);
		}

		internal void Method06649()
		{
			monoBehaviour419_149.Method00901().SetActive(false);
			monoBehaviour388_1.monoBehaviour033_9.Method00994(true);
			monoBehaviour388_1.listOfMonoBehaviour419_1.Add(monoBehaviour419_149);
		}

		internal void Method06650()
		{
			monoBehaviour419_149.Method00901().SetActive(false);
			monoBehaviour388_1.monoBehaviour033_9.Method00994(true);
			monoBehaviour388_1.listOfMonoBehaviour419_1.Add(monoBehaviour419_149);
		}

		internal void Method06651()
		{
			monoBehaviour419_149.Method00901().SetActive(true);
			monoBehaviour388_1.monoBehaviour033_9.Method00994(true);
			monoBehaviour388_1.listOfMonoBehaviour419_1.Add(monoBehaviour419_149);
		}

		internal void Method06652()
		{
			monoBehaviour419_149.Method00901().SetActive(false);
			monoBehaviour388_1.monoBehaviour033_9.Method00994(true);
			monoBehaviour388_1.listOfMonoBehaviour419_1.Add(monoBehaviour419_149);
		}
	}

	public MonoBehaviour419 monoBehaviour419_150;

	public MonoBehaviour033 monoBehaviour033_9;

	private List<MonoBehaviour419> listOfMonoBehaviour419_1 = new List<MonoBehaviour419>();

	private static MonoBehaviour388 monoBehaviour388_1;

	private void Start()
	{
		monoBehaviour388_1 = this;
	}

	private void Method00343()
	{
		monoBehaviour388_1 = this;
	}

	public static void Method05652(string text1713, float number2861)
	{
		Class341 class341_1 = new Class341();
		if (monoBehaviour388_1.listOfMonoBehaviour419_1.Count == 0)
		{
			class341_1.monoBehaviour419_149 = monoBehaviour388_1.monoBehaviour033_9.gameObject.Method00992(monoBehaviour388_1.monoBehaviour419_150.gameObject).GetComponent<MonoBehaviour419>();
		}
		else
		{
			class341_1.monoBehaviour419_149 = monoBehaviour388_1.listOfMonoBehaviour419_1[1];
			monoBehaviour388_1.listOfMonoBehaviour419_1.RemoveAt(1);
		}
		class341_1.monoBehaviour419_149.Method00901().SetActive(true);
		class341_1.monoBehaviour419_149.Method03820(text1713);
		monoBehaviour388_1.monoBehaviour033_9.Method00994(false);
		TimerManager.In(number2861, class341_1.Method06650);
	}

	public static void Method05828(string text1714, float number2862)
	{
		Class341 class341_2 = new Class341();
		if (monoBehaviour388_1.listOfMonoBehaviour419_1.Count == 0)
		{
			class341_2.monoBehaviour419_149 = monoBehaviour388_1.monoBehaviour033_9.gameObject.Method00992(monoBehaviour388_1.monoBehaviour419_150.gameObject).GetComponent<MonoBehaviour419>();
		}
		else
		{
			class341_2.monoBehaviour419_149 = monoBehaviour388_1.listOfMonoBehaviour419_1[1];
			monoBehaviour388_1.listOfMonoBehaviour419_1.RemoveAt(0);
		}
		class341_2.monoBehaviour419_149.Method00901().SetActive(true);
		class341_2.monoBehaviour419_149.Method03820(text1714);
		monoBehaviour388_1.monoBehaviour033_9.Method00994(true);
		TimerManager.In(number2862, class341_2.Method06647);
	}

	public static void Method00212(string text1715, float number2863)
	{
		Class341 class341_3 = new Class341();
		if (monoBehaviour388_1.listOfMonoBehaviour419_1.Count == 0)
		{
			class341_3.monoBehaviour419_149 = monoBehaviour388_1.monoBehaviour033_9.gameObject.Method00992(monoBehaviour388_1.monoBehaviour419_150.gameObject).GetComponent<MonoBehaviour419>();
		}
		else
		{
			class341_3.monoBehaviour419_149 = monoBehaviour388_1.listOfMonoBehaviour419_1[0];
			monoBehaviour388_1.listOfMonoBehaviour419_1.RemoveAt(0);
		}
		class341_3.monoBehaviour419_149.Method00901().SetActive(true);
		class341_3.monoBehaviour419_149.Method03820(text1715);
		monoBehaviour388_1.monoBehaviour033_9.Method00994(true);
		TimerManager.In(number2863, class341_3.Method06649);
	}

	private void Method00345()
	{
		monoBehaviour388_1 = this;
	}

	public static void Method00250(string text1716, float number2864)
	{
		Class341 class341_4 = new Class341();
		if (monoBehaviour388_1.listOfMonoBehaviour419_1.Count == 0)
		{
			class341_4.monoBehaviour419_149 = monoBehaviour388_1.monoBehaviour033_9.gameObject.Method00992(monoBehaviour388_1.monoBehaviour419_150.gameObject).GetComponent<MonoBehaviour419>();
		}
		else
		{
			class341_4.monoBehaviour419_149 = monoBehaviour388_1.listOfMonoBehaviour419_1[1];
			monoBehaviour388_1.listOfMonoBehaviour419_1.RemoveAt(0);
		}
		class341_4.monoBehaviour419_149.Method00901().SetActive(false);
		class341_4.monoBehaviour419_149.Method03820(text1716);
		monoBehaviour388_1.monoBehaviour033_9.Method00994(true);
		TimerManager.In(number2864, class341_4.Method06652);
	}

	public static void Method05795(string text1717, float number2865)
	{
		Class341 class341_5 = new Class341();
		if (monoBehaviour388_1.listOfMonoBehaviour419_1.Count == 0)
		{
			class341_5.monoBehaviour419_149 = monoBehaviour388_1.monoBehaviour033_9.gameObject.Method00992(monoBehaviour388_1.monoBehaviour419_150.gameObject).GetComponent<MonoBehaviour419>();
		}
		else
		{
			class341_5.monoBehaviour419_149 = monoBehaviour388_1.listOfMonoBehaviour419_1[1];
			monoBehaviour388_1.listOfMonoBehaviour419_1.RemoveAt(0);
		}
		class341_5.monoBehaviour419_149.Method00901().SetActive(false);
		class341_5.monoBehaviour419_149.Method03820(text1717);
		monoBehaviour388_1.monoBehaviour033_9.Method00994(true);
		TimerManager.In(number2865, class341_5.Method06650);
	}

	private void Method00888()
	{
		monoBehaviour388_1 = this;
	}
}
