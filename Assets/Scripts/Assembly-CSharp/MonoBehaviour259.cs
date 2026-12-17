using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour259 : MonoBehaviour
{
	public MonoBehaviour282 monoBehaviour282_2;

	private Camera camera17;

	public Vector3 vector3_117;

	private MonoBehaviour383 monoBehaviour383_5;

	private int number516;

	private Dictionary<int, MonoBehaviour068> dictionary81 = new Dictionary<int, MonoBehaviour068>();

	private MonoBehaviour068 monoBehaviour068_2;

	private Transform transform93;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary82;

	public void Method04885()
	{
		foreach (KeyValuePair<int, MonoBehaviour068> item in dictionary81)
		{
			item.Value.Method00983();
		}
	}

	public void Method00985()
	{
		Method00985(-1);
	}

	public void Method00983()
	{
		if (MonoBehaviour282.Method02787() == Enum097.FirstPerson)
		{
			transform93.gameObject.SetActive(false);
			if (camera17 != null)
			{
				camera17.gameObject.SetActive(false);
			}
			Method04891();
			if (monoBehaviour383_5 != null)
			{
				monoBehaviour383_5.monoBehaviour008_5.monoBehaviour364_1.Method06302(Vector3.zero);
			}
			MonoBehaviour182.Method03846(false);
			MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
			MonoBehaviour383.Method06586(Method04893);
			MonoBehaviour383.Method06599(Method04887);
			MonoBehaviour383.Method06572(Method04895);
			MonoBehaviour383.Method06580(Method04892);
		}
	}

	public void Method04886()
	{
		Method00985(-1);
	}

	public void Method04442()
	{
		Method04442(-1);
	}

	private void Method04887(int number2193, bool flag1092)
	{
		if (MonoBehaviour282.Method02787() == Enum097.FirstPerson && monoBehaviour383_5 != null && MonoBehaviour282.Method05248() == number2193)
		{
			if (flag1092)
			{
				Method04891();
			}
			else
			{
				Method00482();
			}
		}
	}

	public void Method04442(int number2194)
	{
		if (number2194 != -1)
		{
			for (int i = 0; i < MonoBehaviour383.listOfMonoBehaviour383_1.Count; i++)
			{
				MonoBehaviour383 monoBehaviour383_12 = MonoBehaviour383.listOfMonoBehaviour383_1[i];
				if (monoBehaviour383_12.Method02695().number729 == number2194)
				{
					if (monoBehaviour383_12.monoBehaviour008_5 != null && monoBehaviour383_12.monoBehaviour008_5.flag16)
					{
						if (monoBehaviour383_5 != null)
						{
							monoBehaviour383_5.monoBehaviour008_5.monoBehaviour364_1.Method06302(Vector3.zero);
						}
						monoBehaviour383_5 = monoBehaviour383_12;
						monoBehaviour383_5.monoBehaviour008_5.monoBehaviour364_1.Method06302(Vector3.back * 2f);
						transform93.localPosition = monoBehaviour383_5.monoBehaviour008_5.vector3_1 + vector3_117;
						transform93.localRotation = monoBehaviour383_5.monoBehaviour008_5.rotation1 * Quaternion.Euler(monoBehaviour383_5.monoBehaviour008_5.number25 * -60f, 0f, 0f);
						Method00482();
						monoBehaviour282_2.Method01214(monoBehaviour383_5.Method02695().number729);
						return;
					}
					break;
				}
			}
		}
		List<MonoBehaviour383> list = new List<MonoBehaviour383>();
		for (int j = 0; j < MonoBehaviour383.listOfMonoBehaviour383_1.Count; j++)
		{
			MonoBehaviour383 monoBehaviour383_12 = MonoBehaviour383.listOfMonoBehaviour383_1[j];
			if (MonoBehaviour282.flag401)
			{
				if (!monoBehaviour383_12.Method02695().Method06021().Method03917() && monoBehaviour383_12.Method02695().Method06021().Method05803() == Class033.Method01085().Method05803())
				{
					list.Add(MonoBehaviour383.listOfMonoBehaviour383_1[j]);
				}
			}
			else if (!monoBehaviour383_12.Method02695().Method06021().Method03917())
			{
				list.Add(MonoBehaviour383.listOfMonoBehaviour383_1[j]);
			}
		}
		number516++;
		if (number516 > list.Count - 1)
		{
			number516 = 0;
		}
		if (list.Count != 0)
		{
			if (monoBehaviour383_5 != null)
			{
				monoBehaviour383_5.monoBehaviour008_5.monoBehaviour364_1.Method06302(Vector3.zero);
			}
			monoBehaviour383_5 = list[number516];
			if (monoBehaviour383_5 == null)
			{
				Method04442();
			}
			monoBehaviour383_5.monoBehaviour008_5.monoBehaviour364_1.Method06302(Vector3.back * 2f);
			transform93.localPosition = monoBehaviour383_5.monoBehaviour008_5.vector3_1 + vector3_117;
			transform93.localRotation = monoBehaviour383_5.monoBehaviour008_5.rotation1 * Quaternion.Euler(monoBehaviour383_5.monoBehaviour008_5.number25 * -60f, 0f, 0f);
			Method00482();
			monoBehaviour282_2.Method01214(monoBehaviour383_5.Method02695().number729);
		}
		else
		{
			MonoBehaviour282.Method05246(Enum097.Static);
			monoBehaviour282_2.Method01214(-1);
		}
		list = null;
	}

	private void Method00462(string text1300)
	{
		if (MonoBehaviour282.Method02787() == Enum097.FirstPerson)
		{
			switch (text1300)
			{
			case "Fire":
				Method04442();
				break;
			}
		}
	}

	public void Method04888(int number2195)
	{
		transform93.gameObject.SetActive(false);
		if (camera17 == null)
		{
			Method04894();
		}
		else
		{
			camera17.gameObject.SetActive(false);
		}
		Method04442(number2195);
		MonoBehaviour315.transform116 = transform93;
		MonoBehaviour165.Method03661().localEulerAngles = Vector3.zero;
		MonoBehaviour182.Method03846(false);
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
		MonoBehaviour383.Method06575(Method04890);
		MonoBehaviour383.Method06589(Method04887);
		MonoBehaviour383.Method06593(Method04889);
		MonoBehaviour383.Method06600(Method04892);
	}

	private void Method04889(int number2196)
	{
		if (MonoBehaviour282.Method02787() == Enum097.FirstPerson && monoBehaviour383_5 != null && MonoBehaviour282.Method05248() == number2196 && monoBehaviour068_2 != null)
		{
			monoBehaviour068_2.Method00417();
		}
	}

	private void Method00482()
	{
		if (MonoBehaviour282.Method02787() != Enum097.FirstPerson)
		{
			return;
		}
		Method04891();
		if (monoBehaviour383_5.monoBehaviour008_5.monoBehaviour291_1 != null)
		{
			MonoBehaviour291 monoBehaviour291_3 = monoBehaviour383_5.monoBehaviour008_5.monoBehaviour291_1;
			if (!dictionary81.ContainsKey(monoBehaviour291_3.dataClass2.weapon))
			{
				WeaponData weaponData = MonoBehaviour096.Method00499(monoBehaviour291_3.dataClass2.weapon);
				GameObject fpsPrefab = weaponData.FpsPrefab;
				fpsPrefab = Class243.Method00992(fpsPrefab, transform93);
				monoBehaviour068_2 = fpsPrefab.GetComponent<MonoBehaviour068>();
				monoBehaviour068_2.monoBehaviour371_1.flag531 = true;
				dictionary81.Add(CryptoInt.Method00074(weaponData.ID), monoBehaviour068_2);
				fpsPrefab.SetActive(true);
			}
			else
			{
				monoBehaviour068_2 = dictionary81[monoBehaviour291_3.dataClass2.weapon];
				monoBehaviour068_2.monoBehaviour371_1.Method03085();
			}
			monoBehaviour068_2.Method00475(monoBehaviour291_3.dataClass2.weapon, monoBehaviour291_3.dataClass2.skin, monoBehaviour291_3.Method01541(), monoBehaviour291_3.fireStatSettings2.value);
			monoBehaviour068_2.Method01968(monoBehaviour383_5.monoBehaviour008_5.enum092_1, monoBehaviour383_5.monoBehaviour008_5.number27);
			MonoBehaviour182.Method00473(CryptoFloat.Method00074(MonoBehaviour096.Method00499(monoBehaviour291_3.dataClass2.weapon).Accuracy));
		}
	}

	private void Method04890(int number2197, int number2198, int number2199)
	{
		if (MonoBehaviour282.Method02787() == Enum097.FirstPerson && monoBehaviour383_5 != null && MonoBehaviour282.Method05248() == number2197)
		{
			Method00482();
		}
	}

	public void Method00985(int number2200)
	{
		transform93.gameObject.SetActive(true);
		if (camera17 == null)
		{
			Method04894();
		}
		else
		{
			camera17.gameObject.SetActive(true);
		}
		Method04442(number2200);
		MonoBehaviour315.transform116 = transform93;
		MonoBehaviour165.Method03661().localEulerAngles = Vector3.zero;
		MonoBehaviour182.Method03846(true);
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
		MonoBehaviour383.Method06575(Method04893);
		MonoBehaviour383.Method06591(Method04887);
		MonoBehaviour383.Method06593(Method04895);
		MonoBehaviour383.Method06600(Method04892);
	}

	public void Method00979()
	{
		if (MonoBehaviour282.Method02787() == Enum097.FirstPerson)
		{
			transform93.gameObject.SetActive(true);
			if (camera17 != null)
			{
				camera17.gameObject.SetActive(false);
			}
			Method04885();
			if (monoBehaviour383_5 != null)
			{
				monoBehaviour383_5.monoBehaviour008_5.monoBehaviour364_1.Method06302(Vector3.zero);
			}
			MonoBehaviour182.Method03846(true);
			MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
			MonoBehaviour383.Method06586(Method04890);
			MonoBehaviour383.Method06599(Method04887);
			MonoBehaviour383.Method06572(Method04889);
			MonoBehaviour383.Method06580(Method04892);
		}
	}

	public void Method00985(object[] arrayOfObject40)
	{
		if (arrayOfObject40 != null && arrayOfObject40.Length > 0)
		{
			Method00985((int)arrayOfObject40[0]);
		}
		else
		{
			Method00985(-1);
		}
	}

	public void Method04891()
	{
		foreach (KeyValuePair<int, MonoBehaviour068> item in dictionary81)
		{
			item.Value.Method00983();
		}
	}

	private void Method04892(int number2201)
	{
		if (MonoBehaviour282.Method02787() == Enum097.FirstPerson && monoBehaviour383_5 != null && MonoBehaviour282.Method05248() == number2201 && monoBehaviour068_2 != null)
		{
			monoBehaviour068_2.Method00432();
		}
	}

	private void Method04893(int number2202, int number2203, int number2204)
	{
		if (MonoBehaviour282.Method02787() == Enum097.FirstPerson && monoBehaviour383_5 != null && MonoBehaviour282.Method05248() == number2202)
		{
			Method00482();
		}
	}

	public void Method00571()
	{
		if (MonoBehaviour282.Method02787() == Enum097.FirstPerson)
		{
			if (monoBehaviour383_5 == null)
			{
				MonoBehaviour282.Method05246(Enum097.Spectate);
			}
			transform93.localPosition = Vector3.Lerp(transform93.localPosition, monoBehaviour383_5.monoBehaviour008_5.vector3_1 + vector3_117, Time.deltaTime * 10f);
			transform93.localRotation = Quaternion.Lerp(transform93.localRotation, monoBehaviour383_5.monoBehaviour008_5.rotation1 * Quaternion.Euler(monoBehaviour383_5.monoBehaviour008_5.number25 * -60f, 0f, 0f), Time.deltaTime * 10f);
			if (monoBehaviour068_2 != null)
			{
				monoBehaviour068_2.monoBehaviour371_1.number789 = monoBehaviour383_5.monoBehaviour008_5.Method00436() * 30f;
			}
			MonoBehaviour165.Method03662().rotation = transform93.rotation;
		}
	}

	private void Method04894()
	{
		if (!(camera17 != null))
		{
			GameObject gameObject = new GameObject("WeaponCamera");
			gameObject.transform.SetParent(transform93);
			Camera camera = gameObject.AddComponent<Camera>();
			camera.transform.localPosition = Vector3.zero;
			camera.transform.localEulerAngles = Vector3.zero;
			camera.clearFlags = CameraClearFlags.Depth;
			camera.cullingMask = MonoBehaviour403.int1 << 31;
			camera.depth = MonoBehaviour403.int1;
			camera.farClipPlane = MonoBehaviour403.int100;
			camera.nearClipPlane = MonoBehaviour403.float001;
			camera.fieldOfView = MonoBehaviour403.int60;
			camera17 = camera;
			gameObject = null;
		}
	}

	private void Method04895(int number2205)
	{
		if (MonoBehaviour282.Method02787() == Enum097.FirstPerson && monoBehaviour383_5 != null && MonoBehaviour282.Method05248() == number2205 && monoBehaviour068_2 != null)
		{
			monoBehaviour068_2.Method00417();
		}
	}

	private void Start()
	{
		transform93 = monoBehaviour282_2.transform104;
	}
}
