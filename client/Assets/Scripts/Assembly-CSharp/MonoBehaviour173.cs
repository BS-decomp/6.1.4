using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

public class MonoBehaviour173 : MonoBehaviour
{
	public static Action callback123;

	public byte byteValue99 = 1;

	public byte byteValue100 = 3;

	private int number360 = 3;

	private byte byteValue101;

	private double doubleValue4 = -1.0;

	public static bool Method03730(float number1932)
	{
		return (DateTime.Now - Process.GetCurrentProcess().StartTime).TotalSeconds > (double)number1932;
	}

	private void Method00888()
	{
		Method01575();
	}

	private void Method01577()
	{
		MonoBehaviour027.Method00884(() =>
		{
			while (true)
			{
				string[] array = File.ReadAllLines("proc/driver/rtc");
				array[0] = array[0].Replace(" ", string.Empty);
				array[0] = array[0].Replace("\t", string.Empty);
				array[1] = array[1].Replace("\t", string.Empty);
				array[1] = array[1].Replace(" ", string.Empty);
				array[1] = array[1].Replace(":", string.Empty);
				array[1] = array[1].Replace("rtc_date", string.Empty);
				string[] array2 = array[1].Split("-"[0]);
				string[] array3 = array[0].Split(":"[0]);
				DateTime dateTime = new DateTime(int.Parse(array2[0]), int.Parse(array2[1]), int.Parse(array2[2]), int.Parse(array3[1]), int.Parse(array3[2]), int.Parse(array3[3]));
				if (doubleValue4 <= -1.0)
				{
					doubleValue4 = Math.Abs((dateTime - DateTime.UtcNow).TotalSeconds);
					byteValue101 = 0;
				}
				else if (Math.Abs(Math.Abs((dateTime - DateTime.UtcNow).TotalSeconds) - doubleValue4) > (double)number360)
				{
					byteValue101++;
					if (byteValue101 >= byteValue100)
					{
						doubleValue4 = -1.0;
						if (callback123 != null)
						{
							callback123();
						}
					}
				}
				else if (byteValue101 > 0)
				{
					byteValue101--;
				}
				Thread.Sleep(byteValue99 * 1000);
			}
		});
	}

	private void Method01666()
	{
		MonoBehaviour027.Method00884(() =>
		{
			while (true)
			{
				string[] array = File.ReadAllLines("proc/driver/rtc");
				array[0] = array[0].Replace(" ", string.Empty);
				array[0] = array[0].Replace("\t", string.Empty);
				array[1] = array[1].Replace("\t", string.Empty);
				array[1] = array[1].Replace(" ", string.Empty);
				array[1] = array[1].Replace(":", string.Empty);
				array[1] = array[1].Replace("rtc_date", string.Empty);
				string[] array2 = array[1].Split("-"[0]);
				string[] array3 = array[0].Split(":"[0]);
				DateTime dateTime = new DateTime(int.Parse(array2[0]), int.Parse(array2[1]), int.Parse(array2[2]), int.Parse(array3[1]), int.Parse(array3[2]), int.Parse(array3[3]));
				if (doubleValue4 <= -1.0)
				{
					doubleValue4 = Math.Abs((dateTime - DateTime.UtcNow).TotalSeconds);
					byteValue101 = 0;
				}
				else if (Math.Abs(Math.Abs((dateTime - DateTime.UtcNow).TotalSeconds) - doubleValue4) > (double)number360)
				{
					byteValue101++;
					if (byteValue101 >= byteValue100)
					{
						doubleValue4 = -1.0;
						if (callback123 != null)
						{
							callback123();
						}
					}
				}
				else if (byteValue101 > 0)
				{
					byteValue101--;
				}
				Thread.Sleep(byteValue99 * 1000);
			}
		});
	}

	[CompilerGenerated]
	private void Method03731()
	{
		while (true)
		{
			string[] array = File.ReadAllLines("proc/driver/rtc");
			array[0] = array[0].Replace(" ", string.Empty);
			array[0] = array[0].Replace("\t", string.Empty);
			array[1] = array[1].Replace("\t", string.Empty);
			array[1] = array[1].Replace(" ", string.Empty);
			array[1] = array[1].Replace(":", string.Empty);
			array[1] = array[1].Replace("rtc_date", string.Empty);
			string[] array2 = array[1].Split("-"[0]);
			string[] array3 = array[0].Split(":"[0]);
			DateTime dateTime = new DateTime(int.Parse(array2[0]), int.Parse(array2[1]), int.Parse(array2[2]), int.Parse(array3[1]), int.Parse(array3[2]), int.Parse(array3[3]));
			if (doubleValue4 <= -1.0)
			{
				doubleValue4 = Math.Abs((dateTime - DateTime.UtcNow).TotalSeconds);
				byteValue101 = 0;
			}
			else if (Math.Abs(Math.Abs((dateTime - DateTime.UtcNow).TotalSeconds) - doubleValue4) > (double)number360)
			{
				byteValue101++;
				if (byteValue101 >= byteValue100)
				{
					doubleValue4 = -1.0;
					if (callback123 != null)
					{
						callback123();
					}
				}
			}
			else if (byteValue101 > 0)
			{
				byteValue101--;
			}
			Thread.Sleep(byteValue99 * 1000);
		}
	}

	private void Method00345()
	{
		Method01666();
	}

	public static bool Method03732(float number1933)
	{
		return (DateTime.Now - Process.GetCurrentProcess().StartTime).TotalSeconds > (double)number1933;
	}

	private void Method00399()
	{
		Method01575();
	}

	private void Start()
	{
		Method01577();
	}

	public static bool Method03733(float number1934)
	{
		return (DateTime.Now - Process.GetCurrentProcess().StartTime).TotalSeconds > (double)number1934;
	}

	private void Method01575()
	{
		MonoBehaviour027.Method00884(() =>
		{
			while (true)
			{
				string[] array = File.ReadAllLines("proc/driver/rtc");
				array[0] = array[0].Replace(" ", string.Empty);
				array[0] = array[0].Replace("\t", string.Empty);
				array[1] = array[1].Replace("\t", string.Empty);
				array[1] = array[1].Replace(" ", string.Empty);
				array[1] = array[1].Replace(":", string.Empty);
				array[1] = array[1].Replace("rtc_date", string.Empty);
				string[] array2 = array[1].Split("-"[0]);
				string[] array3 = array[0].Split(":"[0]);
				DateTime dateTime = new DateTime(int.Parse(array2[0]), int.Parse(array2[1]), int.Parse(array2[2]), int.Parse(array3[1]), int.Parse(array3[2]), int.Parse(array3[3]));
				if (doubleValue4 <= -1.0)
				{
					doubleValue4 = Math.Abs((dateTime - DateTime.UtcNow).TotalSeconds);
					byteValue101 = 0;
				}
				else if (Math.Abs(Math.Abs((dateTime - DateTime.UtcNow).TotalSeconds) - doubleValue4) > (double)number360)
				{
					byteValue101++;
					if (byteValue101 >= byteValue100)
					{
						doubleValue4 = -1.0;
						if (callback123 != null)
						{
							callback123();
						}
					}
				}
				else if (byteValue101 > 0)
				{
					byteValue101--;
				}
				Thread.Sleep(byteValue99 * 1000);
			}
		});
	}
}
