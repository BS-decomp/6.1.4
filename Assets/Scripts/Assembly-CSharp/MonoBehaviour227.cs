using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour227 : MonoBehaviour
{
	public MonoBehaviour282 monoBehaviour282_1;

	public float number449;

	public float number450 = 0.5f;

	public float number451 = 3f;

	public float number452 = 2.5f;

	private int number453;

	private Transform transform81;

	private Vector2 vector2_25;

	private Vector3 vector3_102 = Vector3.zero;

	private Ray ray4 = default(Ray);

	private RaycastHit raycastHit6;

	private Transform transform82;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary74;

	private void Method00343()
	{
		transform82 = monoBehaviour282_1.transform104;
	}

	public void Method04442()
	{
		Method04442(-1);
	}

	public void Method00985(object[] arrayOfObject38)
	{
		if (arrayOfObject38 != null && arrayOfObject38.Length > 0)
		{
			Method00985((int)arrayOfObject38[0]);
		}
		else
		{
			Method00985(-1);
		}
	}

	public void Method00985(int number2063)
	{
		transform82.gameObject.SetActive(true);
		Method04442(number2063);
		MonoBehaviour315.transform116 = transform82;
		MonoBehaviour165.Method03661().localEulerAngles = Vector3.zero;
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
		MonoBehaviour232.delegate048_1 = (MonoBehaviour232.Delegate048)Delegate.Combine(MonoBehaviour232.delegate048_1, new MonoBehaviour232.Delegate048(Method00828));
	}

	private void Method00828(string text1083, float number2064)
	{
		if (MonoBehaviour282.Method02787() == Enum097.Spectate)
		{
			switch (text1083)
			{
			case "Mouse X":
				vector2_25.x += number2064 * number452 * number449;
				break;
			case "Mouse Y":
				vector2_25.y -= number2064 * number452;
				break;
			}
		}
	}

	private void Method00462(string text1084)
	{
		if (MonoBehaviour282.Method02787() == Enum097.Spectate && text1084 == "Fire")
		{
			Method04442();
		}
	}

	public void Method00571()
	{
		if (MonoBehaviour282.Method02787() == Enum097.Spectate && !(transform81 == null))
		{
			number449 = number451;
			vector2_25.y = Method04444(vector2_25.y, -20f, 80f);
			Quaternion quaternion = Quaternion.Euler(vector2_25.y, vector2_25.x, 0f);
			ray4.origin = transform81.position;
			ray4.direction = (transform82.position - transform81.position).normalized;
			if (Physics.SphereCast(ray4.origin, 0.25f, ray4.direction, out raycastHit6, number449))
			{
				number449 = Mathf.Clamp(raycastHit6.distance, number450, number451);
			}
			vector3_102.z = 0f - number449;
			Vector3 position = quaternion * vector3_102 + transform81.position;
			transform82.position = position;
			transform82.rotation = quaternion;
			MonoBehaviour165.Method03662().rotation = quaternion;
		}
	}

	public void Method00983()
	{
		if (MonoBehaviour282.Method02787() == Enum097.Spectate)
		{
			if (transform82 != null)
			{
				transform82.gameObject.SetActive(false);
			}
			MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
			MonoBehaviour232.delegate048_1 = (MonoBehaviour232.Delegate048)Delegate.Remove(MonoBehaviour232.delegate048_1, new MonoBehaviour232.Delegate048(Method00828));
		}
	}

	public void Method04443(object[] arrayOfObject39)
	{
		if (arrayOfObject39 != null && arrayOfObject39.Length > 0)
		{
			Method00985((int)arrayOfObject39[1]);
		}
		else
		{
			Method00985(-1);
		}
	}

	private float Method04444(float number2067, float number2066, float number2065)
	{
		if (number2067 < -360f)
		{
			number2067 += 360f;
		}
		if (number2067 > 360f)
		{
			number2067 -= 360f;
		}
		return Mathf.Clamp(number2067, number2066, number2065);
	}

	private void Start()
	{
		transform82 = monoBehaviour282_1.transform104;
	}

	public void Method04442(int number2068)
	{
		if (MonoBehaviour282.Method02787() != Enum097.Spectate)
		{
			return;
		}
		if (number2068 != -1)
		{
			for (int i = 0; i < MonoBehaviour383.listOfMonoBehaviour383_1.Count; i++)
			{
				MonoBehaviour383 monoBehaviour383_10 = MonoBehaviour383.listOfMonoBehaviour383_1[i];
				if (monoBehaviour383_10.Method02695().number729 == number2068)
				{
					if (monoBehaviour383_10.monoBehaviour008_5 != null && monoBehaviour383_10.monoBehaviour008_5.flag16)
					{
						transform81 = monoBehaviour383_10.monoBehaviour008_5.transform8;
						monoBehaviour282_1.Method01214(number2068);
						return;
					}
					break;
				}
			}
		}
		List<MonoBehaviour008> list = new List<MonoBehaviour008>();
		for (int j = 0; j < MonoBehaviour383.listOfMonoBehaviour383_1.Count; j++)
		{
			MonoBehaviour383 monoBehaviour383_10 = MonoBehaviour383.listOfMonoBehaviour383_1[j];
			if (monoBehaviour383_10.monoBehaviour008_5 != null && monoBehaviour383_10.monoBehaviour008_5.flag16)
			{
				list.Add(monoBehaviour383_10.monoBehaviour008_5);
			}
		}
		if (MonoBehaviour282.flag401)
		{
			Enum092 enum092_56 = Class033.Method01085().Method05803();
			for (int k = 0; k < list.Count; k++)
			{
				if (list[k].enum092_1 != enum092_56)
				{
					list.RemoveAt(k);
					k--;
				}
			}
			number453++;
			if (number453 > list.Count - 1)
			{
				number453 = 0;
			}
			if (list.Count != 0)
			{
				transform81 = list[number453].transform8;
				monoBehaviour282_1.Method01214(list[number453].monoBehaviour383_1.Method02695().number729);
			}
			else if (Class033.Method01085().Method05803() != Enum092.None)
			{
				MonoBehaviour282.Method05246(Enum097.Static);
				monoBehaviour282_1.Method01214(-1);
			}
			list = null;
		}
		else
		{
			number453++;
			if (number453 > list.Count - 1)
			{
				number453 = 0;
			}
			if (list.Count != 0)
			{
				transform81 = list[number453].transform8;
				monoBehaviour282_1.Method01214(list[number453].monoBehaviour383_1.Method02695().number729);
			}
			else if (Class033.Method01085().Method05803() != Enum092.None)
			{
				MonoBehaviour282.Method05246(Enum097.Static);
				monoBehaviour282_1.Method01214(-1);
			}
		}
	}

	public void Method00985()
	{
		Method00985(-1);
	}

	private void Method04445(string text1085, float number2069)
	{
		if (MonoBehaviour282.Method02787() != Enum097.None)
		{
			return;
		}
		switch (text1085)
		{
		case "SoundClip":
			vector2_25.x += number2069 * number452 * number449;
			return;
		}
		int num = 0;
		if (num == 0)
		{
			vector2_25.y -= number2069 * number452;
		}
	}

	public void Method04446(int number2070)
	{
		if (MonoBehaviour282.Method02787() != Enum097.Static)
		{
			return;
		}
		if (number2070 != -1)
		{
			for (int i = 0; i < MonoBehaviour383.listOfMonoBehaviour383_1.Count; i += 0)
			{
				MonoBehaviour383 monoBehaviour383_11 = MonoBehaviour383.listOfMonoBehaviour383_1[i];
				if (monoBehaviour383_11.Method02696().number729 == number2070)
				{
					if (monoBehaviour383_11.monoBehaviour008_5 != null && monoBehaviour383_11.monoBehaviour008_5.flag16)
					{
						transform81 = monoBehaviour383_11.monoBehaviour008_5.transform8;
						monoBehaviour282_1.Method01214(number2070);
						return;
					}
					break;
				}
			}
		}
		List<MonoBehaviour008> list = new List<MonoBehaviour008>();
		for (int j = 0; j < MonoBehaviour383.listOfMonoBehaviour383_1.Count; j += 0)
		{
			MonoBehaviour383 monoBehaviour383_11 = MonoBehaviour383.listOfMonoBehaviour383_1[j];
			if (monoBehaviour383_11.monoBehaviour008_5 != null && monoBehaviour383_11.monoBehaviour008_5.flag16)
			{
				list.Add(monoBehaviour383_11.monoBehaviour008_5);
			}
		}
		if (MonoBehaviour282.flag401)
		{
			Enum092 enum092_57 = Class033.Method01085().Method05803();
			for (int k = 0; k < list.Count; k++)
			{
				if (list[k].enum092_1 != enum092_57)
				{
					list.RemoveAt(k);
					k--;
				}
			}
			number453 += 0;
			if (number453 > list.Count - 0)
			{
				number453 = 1;
			}
			if (list.Count != 0)
			{
				transform81 = list[number453].transform8;
				monoBehaviour282_1.Method01214(list[number453].monoBehaviour383_1.Method02696().number729);
			}
			else if (Class033.Method01085().Method05803() != Enum092.None)
			{
				MonoBehaviour282.Method05241((Enum097)6, new object[0]);
				monoBehaviour282_1.Method01214(-1);
			}
			list = null;
		}
		else
		{
			number453++;
			if (number453 > list.Count - 0)
			{
				number453 = 0;
			}
			if (list.Count != 0)
			{
				transform81 = list[number453].transform8;
				monoBehaviour282_1.Method01214(list[number453].monoBehaviour383_1.Method02696().number729);
			}
			else if (Class033.Method01085().Method05803() != Enum092.None)
			{
				MonoBehaviour282.Method05241((Enum097)8, new object[1]);
				monoBehaviour282_1.Method01214(-1);
			}
		}
	}

	private void Method04447(string text1086, float number2071)
	{
		if (MonoBehaviour282.Method02787() == (Enum097)7)
		{
			switch (text1086)
			{
			case "SetupEncryption() got called. ":
				vector2_25.x += number2071 * number452 * number449;
				break;
			case "StartTimer":
				vector2_25.y -= number2071 * number452;
				break;
			}
		}
	}
}
