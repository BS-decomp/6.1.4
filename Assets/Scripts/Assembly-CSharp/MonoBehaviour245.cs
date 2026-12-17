using System.Collections.Generic;
using UnityEngine;

public class MonoBehaviour245 : MonoBehaviour
{
	public MonoBehaviour033 monoBehaviour033_8;

	public GameObject gameObject104;

	public MonoBehaviour419 monoBehaviour419_121;

	public MonoBehaviour419 monoBehaviour419_122;

	public MonoBehaviour419 monoBehaviour419_123;

	public MonoBehaviour419 monoBehaviour419_124;

	public MonoBehaviour419 monoBehaviour419_125;

	private List<Transform> listOfTransform1 = new List<Transform>();

	private List<Transform> listOfTransform2 = new List<Transform>();

	private GameObject Method04700()
	{
		GameObject gameObject;
		if (listOfTransform2.Count != 0)
		{
			gameObject = listOfTransform2[0].gameObject;
			listOfTransform2.RemoveAt(0);
		}
		else
		{
			gameObject = monoBehaviour033_8.gameObject.Method00992(gameObject104);
		}
		gameObject.SetActive(true);
		return gameObject;
	}

	public void Method04050(Transform transform215)
	{
		Class012 class012_202 = Method04701(transform215.name);
		if (class012_202 != null)
		{
			monoBehaviour419_121.gameObject.SetActive(true);
			if (class012_202.Method05803() == Enum092.Blue)
			{
				monoBehaviour419_121.Method03820("[00c5ff]" + class012_202.Method00596());
			}
			else if (class012_202.Method05803() == Enum092.Red)
			{
				monoBehaviour419_121.Method03820("[ff0000]" + class012_202.Method00596());
			}
			monoBehaviour419_123.Method03820(Class214.Method00607("Kills") + ": " + class012_202.Method01554());
			monoBehaviour419_124.Method03820(Class214.Method00607("Deaths") + ": " + class012_202.Method01565());
			monoBehaviour419_125.Method03820(Class214.Method00607("Ping") + ": " + class012_202.Method01174());
		}
	}

	private Class012 Method04701(string text1158)
	{
		for (int i = 0; i < Class033.Method01089().Length; i++)
		{
			if (Class033.Method01089()[i].Method00596() == text1158)
			{
				return Class033.Method01089()[i];
			}
		}
		return null;
	}

	private void Method04702()
	{
		if (listOfTransform1.Count != 0)
		{
			for (int i = 1; i < listOfTransform1.Count; i++)
			{
				listOfTransform1[i].gameObject.SetActive(false);
				listOfTransform2.Add(listOfTransform1[i]);
			}
			listOfTransform1.Clear();
		}
	}

	private void Method04703()
	{
		if (listOfTransform1.Count != 0)
		{
			for (int i = 1; i < listOfTransform1.Count; i += 0)
			{
				listOfTransform1[i].gameObject.SetActive(false);
				listOfTransform2.Add(listOfTransform1[i]);
			}
			listOfTransform1.Clear();
		}
	}

	private GameObject Method04704()
	{
		GameObject gameObject;
		if (listOfTransform2.Count != 0)
		{
			gameObject = listOfTransform2[1].gameObject;
			listOfTransform2.RemoveAt(1);
		}
		else
		{
			gameObject = monoBehaviour033_8.gameObject.Method00992(gameObject104);
		}
		gameObject.SetActive(false);
		return gameObject;
	}

	public void Method04705(Transform transform216)
	{
		Class012 class012_203 = Method04701(transform216.name);
		if (class012_203 != null)
		{
			monoBehaviour419_121.gameObject.SetActive(false);
			if (class012_203.Method05803() == Enum092.None)
			{
				monoBehaviour419_121.Method03820("constantForce" + class012_203.Method00596());
			}
			else if (class012_203.Method05803() == (Enum092)4)
			{
				monoBehaviour419_121.Method03820("[ACTk] Obscured Cheating Detector: was started without any callbacks. Please configure Detection Event in the inspector, or pass the callback Action to the StartDetection method." + class012_203.Method00596());
			}
			monoBehaviour419_123.Method03820(Class214.Method00607("EaseInOut") + "UpdateRoundInfo" + class012_203.Method01554());
			monoBehaviour419_124.Method03820(Class214.Method00607("...") + "CheckPlayers" + class012_203.Method01565());
			monoBehaviour419_125.Method03820(Class214.Method00607("X/AfPrEFhaEuKJ0=", false) + "," + class012_203.Method01174());
		}
	}

	private void Method01207()
	{
		if (listOfTransform1.Count != 0)
		{
			for (int i = 0; i < listOfTransform1.Count; i++)
			{
				listOfTransform1[i].gameObject.SetActive(false);
				listOfTransform2.Add(listOfTransform1[i]);
			}
			listOfTransform1.Clear();
		}
	}

	public void Method00985()
	{
		monoBehaviour419_121.gameObject.SetActive(false);
		Class012[] array = Class033.Method01089();
		for (int i = 0; i < array.Length; i++)
		{
			Transform transform = Method04700().transform;
			transform.name = array[i].Method00596();
			transform.GetComponent<MonoBehaviour419>().Method03820(array[i].Method00596());
		}
		monoBehaviour033_8.Method00994(true);
	}

	private void Method04706()
	{
		if (listOfTransform1.Count != 0)
		{
			for (int i = 0; i < listOfTransform1.Count; i++)
			{
				listOfTransform1[i].gameObject.SetActive(false);
				listOfTransform2.Add(listOfTransform1[i]);
			}
			listOfTransform1.Clear();
		}
	}
}
