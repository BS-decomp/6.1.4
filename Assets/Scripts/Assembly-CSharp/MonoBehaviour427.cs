using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour427 : MonoBehaviour
{
	public GameMode gameMode6;

	public MonoBehaviour147 monoBehaviour147_14;

	public MonoBehaviour147 monoBehaviour147_15;

	public GameObject gameObject163;

	public MonoBehaviour419[] arrayOfMonoBehaviour419_5;

	public MonoBehaviour033 monoBehaviour033_10;

	private int number949;

	private Class329 class329_4;

	private bool flag636 = true;

	[CompilerGenerated]
	private static Action callback243;

	[CompilerGenerated]
	private static Action callback244;

	private void Method07428(string text1909, string text1908, int number3111)
	{
		Class329[] array = Class033.Method01164();
		List<Class329> list = new List<Class329>();
		for (int i = 0; i < array.Length; i++)
		{
			if (string.IsNullOrEmpty(array[i].Method05817()) && array[i].Method00798() != array[i].Method00777() && array[i].Method05819() == 0 && (text1909 == "Any" || array[i].Method05811().ToString() == text1909) && (text1908 == Class214.Method00607("Any") || array[i].Method05497() == text1908 || text1909 == "Any") && (number3111 == 0 || array[i].Method00777() == number3111))
			{
				list.Add(array[i]);
			}
		}
		if (list.Count == 0)
		{
			MonoBehaviour003.Method00331("Server");
			MonoBehaviour003.Method00338(Class214.Method00607("The server with the selected data was not found. You want to create your own server?"), Class214.Method00607("Search Server"), Class214.Method00607("Yes"), () =>
			{
				MonoBehaviour349.Method02148();
				MonoBehaviour003.Method00331("CreateServer");
			}, Class214.Method00607("No"), () =>
			{
				MonoBehaviour003.Method00331("Server");
			});
			return;
		}
		if (number3111 == 0)
		{
			class329_4 = list[UnityEngine.Random.Range(0, list.Count)];
		}
		else
		{
			list.Sort(Method07434);
			int num = list[0].Method00798();
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				if (list[num2].Method00798() != num)
				{
					list.RemoveAt(num2);
					num2 = 0;
				}
			}
			class329_4 = list[UnityEngine.Random.Range(0, list.Count)];
		}
		MonoBehaviour065.Method01844(class329_4);
	}

	public void Method07429()
	{
		Method00870();
		if (monoBehaviour147_14.Method00578() != "Any" && monoBehaviour147_15.Method00578() != "Any")
		{
			gameMode6 = (GameMode)(int)Enum.Parse(typeof(GameMode), monoBehaviour147_14.Method00578());
			MonoBehaviour352.Method01577(gameMode6, monoBehaviour147_15.Method00578());
		}
		else
		{
			SetDefaultMaxPlayers();
		}
	}

	public void Method07430()
	{
		Method00870();
		if (monoBehaviour147_14.Method00578() != "Connect to the account" && monoBehaviour147_15.Method00578() != "UnloadAsset")
		{
			gameMode6 = (GameMode)(int)Enum.Parse(typeof(GameMode), monoBehaviour147_14.Method00578());
			MonoBehaviour352.Method01575(gameMode6, monoBehaviour147_15.Method00578());
		}
		else
		{
			SetDefaultMaxPlayers();
		}
	}

	public void Method07431()
	{
		if (monoBehaviour147_14.Method00578() != "Any" && monoBehaviour147_15.Method00578() != "Any")
		{
			MonoBehaviour352.Method01577(gameMode6, monoBehaviour147_15.Method00578());
		}
		else
		{
			SetDefaultMaxPlayers();
		}
	}

	private static void Method07432()
	{
		MonoBehaviour003.Method00331("PhotonMasterPickupWeapon");
	}

	public void Method07433()
	{
		if (monoBehaviour147_14.Method00578() != "Bystander" && monoBehaviour147_15.Method00578() != "null")
		{
			MonoBehaviour352.Method01577(gameMode6, monoBehaviour147_15.Method00578());
		}
		else
		{
			SetDefaultMaxPlayers();
		}
	}

	public static int Method07434(Class329 class329_33, Class329 class329_34)
	{
		return class329_34.Method00798().CompareTo(class329_33.Method00798());
	}

	[CompilerGenerated]
	private void Method07435()
	{
		Method07428(monoBehaviour147_14.Method00578(), monoBehaviour147_15.Method00578(), number949);
	}

	public void SetMaxPlayers(int[] arrayOfNumber56)
	{
		if (arrayOfNumber56.Length > 5)
		{
			Debug.LogError("Max list <=5");
			return;
		}
		flag636 = false;
		for (int i = 0; i < arrayOfMonoBehaviour419_5.Length; i++)
		{
			MonoBehaviour.print(i);
			arrayOfMonoBehaviour419_5[i].Method00901().SetActive(false);
		}
		for (int j = 0; j < arrayOfNumber56.Length; j++)
		{
			arrayOfMonoBehaviour419_5[j].Method00901().SetActive(true);
			arrayOfMonoBehaviour419_5[j].Method00901().name = arrayOfNumber56[j].ToString();
			arrayOfMonoBehaviour419_5[j].Method03820(arrayOfNumber56[j].ToString());
		}
		Method02142(arrayOfMonoBehaviour419_5[0].Method00901());
	}

	public void Method02155()
	{
		monoBehaviour147_14.Method00040();
		monoBehaviour147_14.Method03247("Any");
		GameMode[] array = Class165.Method03460();
		for (int i = 0; i < array.Length; i++)
		{
			monoBehaviour147_14.Method03247(array[i].ToString());
		}
		monoBehaviour147_14.Method00577(monoBehaviour147_14.listOfText7[0]);
		Method00870();
	}

	public void Method07436()
	{
		MonoBehaviour003.Method00327(Class214.Method00607("Search Server") + "...");
		TimerManager.In(0.2f + UnityEngine.Random.value, () =>
		{
			Method07428(monoBehaviour147_14.Method00578(), monoBehaviour147_15.Method00578(), number949);
		});
	}

	public void Method07437(GameObject gameObject416)
	{
		if (gameObject416.name == "LuaClassNewIndexs")
		{
			number949 = 0;
		}
		else
		{
			number949 = int.Parse(gameObject416.name);
		}
		MonoBehaviour348.Method00582(gameObject163, 757f, gameObject416.transform.localPosition);
	}

	[CompilerGenerated]
	private static void Method07438()
	{
		MonoBehaviour349.Method02148();
		MonoBehaviour003.Method00331("CreateServer");
	}

	public void SetDefaultMaxPlayers()
	{
		if (!flag636)
		{
			SetMaxPlayers(new int[5] { 4, 6, 8, 10, 12 });
			flag636 = true;
		}
	}

	public static int Method07439(Class329 class329_35, Class329 class329_36)
	{
		return class329_36.Method00798().CompareTo(class329_35.Method00798());
	}

	private void Method00870()
	{
		if (monoBehaviour147_14.Method00578() == "Any")
		{
			monoBehaviour147_15.transform.parent.gameObject.SetActive(false);
		}
		else
		{
			monoBehaviour147_15.transform.parent.gameObject.SetActive(true);
			List<string> list = Class280.Method05484((GameMode)(int)Enum.Parse(typeof(GameMode), monoBehaviour147_14.Method00578()));
			monoBehaviour147_15.Method00040();
			monoBehaviour147_15.Method03247(Class214.Method00607("Any"));
			for (int i = 0; i < list.Count; i++)
			{
				monoBehaviour147_15.Method03247(list[i]);
			}
			monoBehaviour147_15.Method00577(monoBehaviour147_15.listOfText7[0]);
		}
		monoBehaviour033_10.Method00994(true);
	}

	[CompilerGenerated]
	private static void Method07440()
	{
		MonoBehaviour003.Method00331("Server");
	}

	public void Method07441(GameObject gameObject417)
	{
		if (gameObject417.name == "<color=yellow>Warning:</color> ")
		{
			number949 = 1;
		}
		else
		{
			number949 = int.Parse(gameObject417.name);
		}
		MonoBehaviour348.Method00582(gameObject163, 1479f, gameObject417.transform.localPosition);
	}

	public void Method02142(GameObject gameObject418)
	{
		if (gameObject418.name == "-")
		{
			number949 = 0;
		}
		else
		{
			number949 = int.Parse(gameObject418.name);
		}
		MonoBehaviour348.Method00582(gameObject163, 0.2f, gameObject418.transform.localPosition);
	}
}
