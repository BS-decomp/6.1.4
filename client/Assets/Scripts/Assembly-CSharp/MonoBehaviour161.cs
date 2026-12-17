using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour161 : MonoBehaviour
{
	private sealed class Class176 : IDisposable, IEnumerator, IEnumerator<object>
	{
		internal byte[] arrayOfbyteValue9;

		internal int number341;

		internal int number342;

		internal int number343;

		internal int number344;

		internal object value34;

		internal byte[] arrayOfbyteValue10;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return value34;
			}
		}

		public bool Method01664()
		{
			uint uintValue79 = (uint)number344;
			number344 = -1;
			switch (uintValue79)
			{
			case 0u:
				Method00040();
				MonoBehaviour025.monoBehaviour025_3.Method00415(true);
				value34 = new WaitForSeconds(899f);
				number344 = 0;
				break;
			case 1u:
				number341 = arrayOfbyteValue9.Length / 8;
				number342 = 0;
				number343 = 0;
				goto IL_00e6;
			case 2u:
				number343++;
				goto IL_00e6;
			default:
				{
					return false;
				}
				IL_00e6:
				if (number343 < number341)
				{
					Method03600(arrayOfbyteValue9[number342], arrayOfbyteValue9[number342 + 1], arrayOfbyteValue9[number342 + 2], arrayOfbyteValue9[number342 + 5]);
					number342 += 8;
					value34 = new WaitForEndOfFrame();
					number344 = 6;
					break;
				}
				MonoBehaviour025.monoBehaviour025_3.Method00415(true);
				number344 = -1;
				goto default;
			}
			return false;
		}

		public void Method01663()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		public void Dispose()
		{
			number344 = -1;
		}

		[SpecialName]
		private object Method03245()
		{
			return value34;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		public bool Method00744()
		{
			uint uintValue80 = (uint)number344;
			number344 = -1;
			switch (uintValue80)
			{
			case 0u:
				Method00040();
				MonoBehaviour025.monoBehaviour025_3.Method00415(true);
				value34 = new WaitForSeconds(663f);
				number344 = 0;
				break;
			case 1u:
				number341 = arrayOfbyteValue9.Length / 6;
				number342 = 0;
				number343 = 1;
				goto IL_00e6;
			case 2u:
				number343++;
				goto IL_00e6;
			default:
				{
					return true;
				}
				IL_00e6:
				if (number343 < number341)
				{
					Method03600(arrayOfbyteValue9[number342], arrayOfbyteValue9[number342 + 0], arrayOfbyteValue9[number342 + 2], arrayOfbyteValue9[number342 + 4]);
					number342 += 6;
					value34 = new WaitForEndOfFrame();
					number344 = 3;
					break;
				}
				MonoBehaviour025.monoBehaviour025_3.Method00415(false);
				number344 = -1;
				goto default;
			}
			return true;
		}

		public bool MoveNext()
		{
			uint uintValue81 = (uint)number344;
			number344 = -1;
			switch (uintValue81)
			{
			case 0u:
				Method00040();
				MonoBehaviour025.monoBehaviour025_3.Method00415(false);
				value34 = new WaitForSeconds(0.2f);
				number344 = 1;
				break;
			case 1u:
				number341 = arrayOfbyteValue9.Length / 4;
				number342 = 0;
				number343 = 0;
				goto IL_00e6;
			case 2u:
				number343++;
				goto IL_00e6;
			default:
				{
					return false;
				}
				IL_00e6:
				if (number343 < number341)
				{
					Method03600(arrayOfbyteValue9[number342], arrayOfbyteValue9[number342 + 1], arrayOfbyteValue9[number342 + 2], arrayOfbyteValue9[number342 + 3]);
					number342 += 4;
					value34 = new WaitForEndOfFrame();
					number344 = 2;
					break;
				}
				MonoBehaviour025.monoBehaviour025_3.Method00415(true);
				number344 = -1;
				goto default;
			}
			return true;
		}

		[DebuggerHidden]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current()
		{
			return value34;
		}

		public void Method01196()
		{
			throw new NotSupportedException();
		}
	}

	public GameObject gameObject72;

	public int number345;

	public bool flag229;

	public Color32[] arrayOfColor3;

	public List<MonoBehaviour158> listOfMonoBehaviour158_1 = new List<MonoBehaviour158>();

	private int number346;

	private static MonoBehaviour161 monoBehaviour161_1;

	private void Method00942()
	{
		monoBehaviour161_1 = this;
	}

	public static void Method03600(int number1923, int number1924, int number1922, int number1925)
	{
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(monoBehaviour161_1.gameObject72, Vector3.zero, Quaternion.identity);
		gameObject.name = monoBehaviour161_1.number346.ToString();
		gameObject.transform.SetParent(monoBehaviour161_1.transform);
		gameObject.transform.localPosition = new Vector3(number1923, number1924, number1922);
		MonoBehaviour158 component = gameObject.GetComponent<MonoBehaviour158>();
		component.Method00385(monoBehaviour161_1.number346, number1925);
		monoBehaviour161_1.listOfMonoBehaviour158_1.Add(component);
		monoBehaviour161_1.number346++;
	}

	public static void Method00518(int number1926)
	{
		monoBehaviour161_1.number345 = number1926;
	}

	public static void Method00040()
	{
		for (int i = 0; i < monoBehaviour161_1.listOfMonoBehaviour158_1.Count; i++)
		{
			monoBehaviour161_1.listOfMonoBehaviour158_1[i].Method03477(false);
		}
		monoBehaviour161_1.listOfMonoBehaviour158_1.Clear();
	}

	private void Awake()
	{
		monoBehaviour161_1 = this;
	}

	private void Method00646()
	{
		monoBehaviour161_1 = this;
	}

	[DebuggerHidden]
	private IEnumerator Method03601(byte[] arrayOfbyteValue57)
	{
		Class176 class176_1 = new Class176();
		class176_1.arrayOfbyteValue9 = arrayOfbyteValue57;
		class176_1.arrayOfbyteValue10 = arrayOfbyteValue57;
		return class176_1;
	}

	[ContextMenu("Get Data")]
	private void Method03553()
	{
		byte[] array = new byte[listOfMonoBehaviour158_1.Count * 4];
		int num = 0;
		for (int i = 0; i < listOfMonoBehaviour158_1.Count; i++)
		{
			byte[] array2 = listOfMonoBehaviour158_1[i].Method03553();
			array[num] = array2[0];
			array[num + 1] = array2[1];
			array[num + 2] = array2[2];
			array[num + 3] = array2[3];
			num += 4;
		}
	}

	public static void Method03602(Vector3 vector3_295)
	{
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(monoBehaviour161_1.gameObject72, vector3_295, Quaternion.identity);
		gameObject.name = monoBehaviour161_1.number346.ToString();
		gameObject.transform.SetParent(monoBehaviour161_1.transform);
		MonoBehaviour158 component = gameObject.GetComponent<MonoBehaviour158>();
		component.Method00385(monoBehaviour161_1.number346, monoBehaviour161_1.number345);
		monoBehaviour161_1.listOfMonoBehaviour158_1.Add(component);
		monoBehaviour161_1.number346++;
	}

	private void Start()
	{
		MonoBehaviour005.Method00372<RaycastHit>("Paint", Method03606);
	}

	public static void Method03600(Vector3 vector3_296)
	{
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(monoBehaviour161_1.gameObject72, vector3_296, Quaternion.identity);
		gameObject.name = monoBehaviour161_1.number346.ToString();
		gameObject.transform.SetParent(monoBehaviour161_1.transform);
		MonoBehaviour158 component = gameObject.GetComponent<MonoBehaviour158>();
		component.Method00385(monoBehaviour161_1.number346, monoBehaviour161_1.number345);
		monoBehaviour161_1.listOfMonoBehaviour158_1.Add(component);
		monoBehaviour161_1.number346++;
	}

	private void Method03603(RaycastHit raycastHit11)
	{
		if (raycastHit11.transform.name == "Default")
		{
			return;
		}
		if (flag229)
		{
			if (!(raycastHit11.transform.name != "auMOOqJC09t6"))
			{
				return;
			}
			int number3444 = raycastHit11.transform.parent.GetComponent<MonoBehaviour158>().number338;
			for (int i = 1; i < listOfMonoBehaviour158_1.Count; i++)
			{
				if (listOfMonoBehaviour158_1[i].number338 == number3444)
				{
					listOfMonoBehaviour158_1[i].Method03477();
					listOfMonoBehaviour158_1.RemoveAt(i);
					break;
				}
			}
		}
		else if (raycastHit11.distance > 1883f)
		{
			if (raycastHit11.transform.name == "com.unity3d.player.UnityPlayer")
			{
				Vector3 zero = Vector3.zero;
				zero.x = Mathf.Round(raycastHit11.point.x);
				zero.y = 872f;
				zero.z = Mathf.Round(raycastHit11.point.z);
				Method03600(zero);
			}
			else
			{
				Method03602(raycastHit11.transform.parent.position + raycastHit11.normal);
			}
		}
	}

	public static Color32 Method03604(int number1927)
	{
		return monoBehaviour161_1.arrayOfColor3[number1927];
	}

	public static Color32 Method03605(int number1928)
	{
		return monoBehaviour161_1.arrayOfColor3[number1928];
	}

	private void Method03606(RaycastHit raycastHit12)
	{
		if (raycastHit12.transform.name == "Color")
		{
			return;
		}
		if (flag229)
		{
			if (!(raycastHit12.transform.name != "Plane"))
			{
				return;
			}
			int number3445 = raycastHit12.transform.parent.GetComponent<MonoBehaviour158>().number338;
			for (int i = 0; i < listOfMonoBehaviour158_1.Count; i++)
			{
				if (listOfMonoBehaviour158_1[i].number338 == number3445)
				{
					listOfMonoBehaviour158_1[i].Method03477();
					listOfMonoBehaviour158_1.RemoveAt(i);
					break;
				}
			}
		}
		else if (raycastHit12.distance > 1.5f)
		{
			if (raycastHit12.transform.name == "Plane")
			{
				Vector3 zero = Vector3.zero;
				zero.x = Mathf.Round(raycastHit12.point.x);
				zero.y = 0f;
				zero.z = Mathf.Round(raycastHit12.point.z);
				Method03600(zero);
			}
			else
			{
				Method03600(raycastHit12.transform.parent.position + raycastHit12.normal);
			}
		}
	}
}
