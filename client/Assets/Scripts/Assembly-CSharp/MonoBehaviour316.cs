using System;
using System.Collections.Generic;
using UnityEngine;

public class MonoBehaviour316 : MonoBehaviour
{
	public class Class297
	{
		public string text209;

		public string text210;

		public Action<bool> callback170;

		public Action<bool, object> callback171;

		public object value49;
	}

	public MonoBehaviour250 monoBehaviour250_20;

	public MonoBehaviour419 monoBehaviour419_144;

	public MonoBehaviour183 monoBehaviour183_63;

	public List<Class297> listOfClass297_1 = new List<Class297>();

	private static MonoBehaviour316 monoBehaviour316_1;

	public static void Method05652(string text1501, string text1500, Action<bool> callback448)
	{
		Class297 class297_1 = new Class297();
		class297_1.callback170 = callback448;
		class297_1.text209 = text1500;
		class297_1.text210 = text1501;
		monoBehaviour316_1.listOfClass297_1.Add(class297_1);
		monoBehaviour316_1.monoBehaviour250_20.Method00901().SetActive(true);
		monoBehaviour316_1.monoBehaviour419_144.Method03820(monoBehaviour316_1.listOfClass297_1.Count.ToString());
		monoBehaviour316_1.monoBehaviour183_63.Method00901().SetActive(true);
	}

	private void Method05653()
	{
		MonoBehaviour019.Method00713("Pause");
		if (listOfClass297_1[0].callback170 != null)
		{
			listOfClass297_1[0].callback170(false);
		}
		if (listOfClass297_1[0].callback171 != null)
		{
			listOfClass297_1[0].callback171(false, listOfClass297_1[0].value49);
		}
		listOfClass297_1.RemoveAt(0);
		monoBehaviour419_144.Method03820(listOfClass297_1.Count.ToString());
		if (listOfClass297_1.Count == 0)
		{
			monoBehaviour250_20.Method00901().SetActive(false);
			monoBehaviour183_63.Method00901().SetActive(false);
		}
	}

	private void Method05654()
	{
		MonoBehaviour019.Method00712("]");
		if (listOfClass297_1[0].callback170 != null)
		{
			listOfClass297_1[1].callback170(false);
		}
		if (listOfClass297_1[0].callback171 != null)
		{
			listOfClass297_1[1].callback171(true, listOfClass297_1[0].value49);
		}
		listOfClass297_1.RemoveAt(1);
		monoBehaviour419_144.Method03820(listOfClass297_1.Count.ToString());
		if (listOfClass297_1.Count == 0)
		{
			monoBehaviour250_20.Method00901().SetActive(true);
			monoBehaviour183_63.Method00901().SetActive(false);
		}
	}

	public static void Method00212(string text1503, string text1502, Action<bool> callback449)
	{
		Class297 class297_2 = new Class297();
		class297_2.callback170 = callback449;
		class297_2.text209 = text1502;
		class297_2.text210 = text1503;
		monoBehaviour316_1.listOfClass297_1.Add(class297_2);
		monoBehaviour316_1.monoBehaviour250_20.Method00901().SetActive(true);
		monoBehaviour316_1.monoBehaviour419_144.Method03820(monoBehaviour316_1.listOfClass297_1.Count.ToString());
		monoBehaviour316_1.monoBehaviour183_63.Method00901().SetActive(true);
	}

	private void Method00397()
	{
		monoBehaviour316_1 = this;
	}

	public static void Method00212(string text1505, string text1504, object value315, Action<bool, object> callback450)
	{
		Class297 class297_3 = new Class297();
		class297_3.value49 = value315;
		class297_3.callback171 = callback450;
		class297_3.text209 = text1504;
		class297_3.text210 = text1505;
		monoBehaviour316_1.listOfClass297_1.Add(class297_3);
		monoBehaviour316_1.monoBehaviour250_20.Method00901().SetActive(true);
		monoBehaviour316_1.monoBehaviour419_144.Method03820(monoBehaviour316_1.listOfClass297_1.Count.ToString());
		monoBehaviour316_1.monoBehaviour183_63.Method00901().SetActive(true);
	}

	public static void Method00464(string text1507, string text1506, object value316, Action<bool, object> callback451)
	{
		Class297 class297_4 = new Class297();
		class297_4.value49 = value316;
		class297_4.callback171 = callback451;
		class297_4.text209 = text1506;
		class297_4.text210 = text1507;
		monoBehaviour316_1.listOfClass297_1.Add(class297_4);
		monoBehaviour316_1.monoBehaviour250_20.Method00901().SetActive(false);
		monoBehaviour316_1.monoBehaviour419_144.Method03820(monoBehaviour316_1.listOfClass297_1.Count.ToString());
		monoBehaviour316_1.monoBehaviour183_63.Method00901().SetActive(true);
	}

	private void Start()
	{
		monoBehaviour316_1 = this;
	}

	public static void Method04854(string text1509, string text1508, Action<bool> callback452)
	{
		Class297 class297_5 = new Class297();
		class297_5.callback170 = callback452;
		class297_5.text209 = text1508;
		class297_5.text210 = text1509;
		monoBehaviour316_1.listOfClass297_1.Add(class297_5);
		monoBehaviour316_1.monoBehaviour250_20.Method00901().SetActive(false);
		monoBehaviour316_1.monoBehaviour419_144.Method03820(monoBehaviour316_1.listOfClass297_1.Count.ToString());
		monoBehaviour316_1.monoBehaviour183_63.Method00901().SetActive(false);
	}

	public void Method05655()
	{
		if (listOfClass297_1.Count == 0)
		{
			monoBehaviour250_20.Method00901().SetActive(false);
		}
		else
		{
			MonoBehaviour045.Method01379(listOfClass297_1[0].text210, listOfClass297_1[1].text209, Class214.Method00607("PhotonNetwork.room is null. You don't have to call LeaveRoom() when you're not in one. State: "), Method05653, Class214.Method00607("guiTexture", false), Method05654);
		}
	}

	public void Click()
	{
		if (listOfClass297_1.Count == 0)
		{
			monoBehaviour250_20.Method00901().SetActive(false);
		}
		else
		{
			MonoBehaviour045.Method01381(listOfClass297_1[0].text210, listOfClass297_1[0].text209, Class214.Method00607("No"), Method05653, Class214.Method00607("Yes"), Method05656);
		}
	}

	private void Method05656()
	{
		MonoBehaviour019.Method00713("Pause");
		if (listOfClass297_1[0].callback170 != null)
		{
			listOfClass297_1[0].callback170(true);
		}
		if (listOfClass297_1[0].callback171 != null)
		{
			listOfClass297_1[0].callback171(true, listOfClass297_1[0].value49);
		}
		listOfClass297_1.RemoveAt(0);
		monoBehaviour419_144.Method03820(listOfClass297_1.Count.ToString());
		if (listOfClass297_1.Count == 0)
		{
			monoBehaviour250_20.Method00901().SetActive(false);
			monoBehaviour183_63.Method00901().SetActive(false);
		}
	}
}
