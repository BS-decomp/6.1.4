using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

public class IJJIJIJIJIJIIJJIJIIIIIJIIIIJIIJJIJJIJIIJJJIIJJJ : MonoBehaviour
{
	public static Action IIIJJIIIIJIJJIIIJJJJIJIJJJJIJJIJJJIJJIJJJJJIIJJ;

	public byte JIJJIJJIJIJJIJJJJIJJIIIIIIJJJJIIIIJJIJJIIJIJJJJ = 1;

	public byte IJIIIJJIJIJJJJJJIJIJJJIIJIJIIIIIJJIIIIJJJIIIJIJ = 3;

	private int IJJJJJIIIJJIIJIIIIJJJJJIIJIJIIIIIJJIIJIIIJIIIJJ = 3;

	private byte IJJIJJJJJIJJJIIJIJIJJJJJIJJJIIIJJIIJIJIIJIJIJJJ;

	private double JJIIIJIIJJJJIJJIJJIJIIJJIJIJJIJJJJJJIJIIJIIJJIJ = -1.0;

	public static bool IJJIJJIJIIIJJIIIIJIIIJJIJJIJJJJIIIIIJIIJIJJJJJI(float JJIJJIIIIJIIIIIJJIJIIJJIIJJJJJJJJJIJIIJIJIIJIII)
	{
		return (DateTime.Now - Process.GetCurrentProcess().StartTime).TotalSeconds > (double)JJIJJIIIIJIIIIIJJIJIIJJIIJJJJJJJJJIJIIJIJIIJIII;
	}

	private void IIJJJIIIIJJIJJIIIIIIIIIIIIIIJIJIIIIJIIJJJJJIIII()
	{
		IJJIIJJIJJJJJIJJJJIIJIJIJJJIJJIIIJIJJIIIIJIJJIJ();
	}

	private void IJIIIJJJIJIIJIIIIJIJIIIJIJIIJJIJJIJIIIIJJIIJJII()
	{
		IIIIJJIJJJJIJIJJIJJIIIJJIIJJIIJIJJJJIIIJIJJJIIJ.IIIIIJJJJIIIJIIIIIJJIIJJJIIJJIIJIIIIIJJJJJJIIJI(() =>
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
				if (JJIIIJIIJJJJIJJIJJIJIIJJIJIJJIJJJJJJIJIIJIIJJIJ <= -1.0)
				{
					JJIIIJIIJJJJIJJIJJIJIIJJIJIJJIJJJJJJIJIIJIIJJIJ = Math.Abs((dateTime - DateTime.UtcNow).TotalSeconds);
					IJJIJJJJJIJJJIIJIJIJJJJJIJJJIIIJJIIJIJIIJIJIJJJ = 0;
				}
				else if (Math.Abs(Math.Abs((dateTime - DateTime.UtcNow).TotalSeconds) - JJIIIJIIJJJJIJJIJJIJIIJJIJIJJIJJJJJJIJIIJIIJJIJ) > (double)IJJJJJIIIJJIIJIIIIJJJJJIIJIJIIIIIJJIIJIIIJIIIJJ)
				{
					IJJIJJJJJIJJJIIJIJIJJJJJIJJJIIIJJIIJIJIIJIJIJJJ++;
					if (IJJIJJJJJIJJJIIJIJIJJJJJIJJJIIIJJIIJIJIIJIJIJJJ >= IJIIIJJIJIJJJJJJIJIJJJIIJIJIIIIIJJIIIIJJJIIIJIJ)
					{
						JJIIIJIIJJJJIJJIJJIJIIJJIJIJJIJJJJJJIJIIJIIJJIJ = -1.0;
						if (IIIJJIIIIJIJJIIIJJJJIJIJJJJIJJIJJJIJJIJJJJJIIJJ != null)
						{
							IIIJJIIIIJIJJIIIJJJJIJIJJJJIJJIJJJIJJIJJJJJIIJJ();
						}
					}
				}
				else if (IJJIJJJJJIJJJIIJIJIJJJJJIJJJIIIJJIIJIJIIJIJIJJJ > 0)
				{
					IJJIJJJJJIJJJIIJIJIJJJJJIJJJIIIJJIIJIJIIJIJIJJJ--;
				}
				Thread.Sleep(JIJJIJJIJIJJIJJJJIJJIIIIIIJJJJIIIIJJIJJIIJIJJJJ * 1000);
			}
		});
	}

	private void JJJIIJJJIIIIIIIJJIJIIJJJIJIIJJIIIJIIIJIIIIJIJJJ()
	{
		IIIIJJIJJJJIJIJJIJJIIIJJIIJJIIJIJJJJIIIJIJJJIIJ.IIIIIJJJJIIIJIIIIIJJIIJJJIIJJIIJIIIIIJJJJJJIIJI(() =>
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
				if (JJIIIJIIJJJJIJJIJJIJIIJJIJIJJIJJJJJJIJIIJIIJJIJ <= -1.0)
				{
					JJIIIJIIJJJJIJJIJJIJIIJJIJIJJIJJJJJJIJIIJIIJJIJ = Math.Abs((dateTime - DateTime.UtcNow).TotalSeconds);
					IJJIJJJJJIJJJIIJIJIJJJJJIJJJIIIJJIIJIJIIJIJIJJJ = 0;
				}
				else if (Math.Abs(Math.Abs((dateTime - DateTime.UtcNow).TotalSeconds) - JJIIIJIIJJJJIJJIJJIJIIJJIJIJJIJJJJJJIJIIJIIJJIJ) > (double)IJJJJJIIIJJIIJIIIIJJJJJIIJIJIIIIIJJIIJIIIJIIIJJ)
				{
					IJJIJJJJJIJJJIIJIJIJJJJJIJJJIIIJJIIJIJIIJIJIJJJ++;
					if (IJJIJJJJJIJJJIIJIJIJJJJJIJJJIIIJJIIJIJIIJIJIJJJ >= IJIIIJJIJIJJJJJJIJIJJJIIJIJIIIIIJJIIIIJJJIIIJIJ)
					{
						JJIIIJIIJJJJIJJIJJIJIIJJIJIJJIJJJJJJIJIIJIIJJIJ = -1.0;
						if (IIIJJIIIIJIJJIIIJJJJIJIJJJJIJJIJJJIJJIJJJJJIIJJ != null)
						{
							IIIJJIIIIJIJJIIIJJJJIJIJJJJIJJIJJJIJJIJJJJJIIJJ();
						}
					}
				}
				else if (IJJIJJJJJIJJJIIJIJIJJJJJIJJJIIIJJIIJIJIIJIJIJJJ > 0)
				{
					IJJIJJJJJIJJJIIJIJIJJJJJIJJJIIIJJIIJIJIIJIJIJJJ--;
				}
				Thread.Sleep(JIJJIJJIJIJJIJJJJIJJIIIIIIJJJJIIIIJJIJJIIJIJJJJ * 1000);
			}
		});
	}

	[CompilerGenerated]
	private void JJIJJJIIJIJIJIJJIJIIIJIIJJIJJJJIJIJIJJIJJJJIJJI()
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
			if (JJIIIJIIJJJJIJJIJJIJIIJJIJIJJIJJJJJJIJIIJIIJJIJ <= -1.0)
			{
				JJIIIJIIJJJJIJJIJJIJIIJJIJIJJIJJJJJJIJIIJIIJJIJ = Math.Abs((dateTime - DateTime.UtcNow).TotalSeconds);
				IJJIJJJJJIJJJIIJIJIJJJJJIJJJIIIJJIIJIJIIJIJIJJJ = 0;
			}
			else if (Math.Abs(Math.Abs((dateTime - DateTime.UtcNow).TotalSeconds) - JJIIIJIIJJJJIJJIJJIJIIJJIJIJJIJJJJJJIJIIJIIJJIJ) > (double)IJJJJJIIIJJIIJIIIIJJJJJIIJIJIIIIIJJIIJIIIJIIIJJ)
			{
				IJJIJJJJJIJJJIIJIJIJJJJJIJJJIIIJJIIJIJIIJIJIJJJ++;
				if (IJJIJJJJJIJJJIIJIJIJJJJJIJJJIIIJJIIJIJIIJIJIJJJ >= IJIIIJJIJIJJJJJJIJIJJJIIJIJIIIIIJJIIIIJJJIIIJIJ)
				{
					JJIIIJIIJJJJIJJIJJIJIIJJIJIJJIJJJJJJIJIIJIIJJIJ = -1.0;
					if (IIIJJIIIIJIJJIIIJJJJIJIJJJJIJJIJJJIJJIJJJJJIIJJ != null)
					{
						IIIJJIIIIJIJJIIIJJJJIJIJJJJIJJIJJJIJJIJJJJJIIJJ();
					}
				}
			}
			else if (IJJIJJJJJIJJJIIJIJIJJJJJIJJJIIIJJIIJIJIIJIJIJJJ > 0)
			{
				IJJIJJJJJIJJJIIJIJIJJJJJIJJJIIIJJIIJIJIIJIJIJJJ--;
			}
			Thread.Sleep(JIJJIJJIJIJJIJJJJIJJIIIIIIJJJJIIIIJJIJJIIJIJJJJ * 1000);
		}
	}

	private void JJIIJIIIIIIIIJJIIJJIIIIJJIJIIJIIJIIJIJJIIJJIJJJ()
	{
		JJJIIJJJIIIIIIIJJIJIIJJJIJIIJJIIIJIIIJIIIIJIJJJ();
	}

	public static bool JIIJJIIJIIIIIIJIJJJJIJIIJIIIJIJIIIIIJIIJJJIIIJI(float JJIJJIIIIJIIIIIJJIJIIJJIIJJJJJJJJJIJIIJIJIIJIII)
	{
		return (DateTime.Now - Process.GetCurrentProcess().StartTime).TotalSeconds > (double)JJIJJIIIIJIIIIIJJIJIIJJIIJJJJJJJJJIJIIJIJIIJIII;
	}

	private void IJJJIJIIJIJJIJJJIJIIIIIIIIIIJJJIIIIIJJJIJIIIJIJ()
	{
		IJJIIJJIJJJJJIJJJJIIJIJIJJJIJJIIIJIJJIIIIJIJJIJ();
	}

	private void Start()
	{
		IJIIIJJJIJIIJIIIIJIJIIIJIJIIJJIJJIJIIIIJJIIJJII();
	}

	public static bool JIIIIJIJJIIJIIJJJJIJIIJIJIIJJJJIIIJIIJJIIIIJJIJ(float JJIJJIIIIJIIIIIJJIJIIJJIIJJJJJJJJJIJIIJIJIIJIII)
	{
		return (DateTime.Now - Process.GetCurrentProcess().StartTime).TotalSeconds > (double)JJIJJIIIIJIIIIIJJIJIIJJIIJJJJJJJJJIJIIJIJIIJIII;
	}

	private void IJJIIJJIJJJJJIJJJJIIJIJIJJJIJJIIIJIJJIIIIJIJJIJ()
	{
		IIIIJJIJJJJIJIJJIJJIIIJJIIJJIIJIJJJJIIIJIJJJIIJ.IIIIIJJJJIIIJIIIIIJJIIJJJIIJJIIJIIIIIJJJJJJIIJI(() =>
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
				if (JJIIIJIIJJJJIJJIJJIJIIJJIJIJJIJJJJJJIJIIJIIJJIJ <= -1.0)
				{
					JJIIIJIIJJJJIJJIJJIJIIJJIJIJJIJJJJJJIJIIJIIJJIJ = Math.Abs((dateTime - DateTime.UtcNow).TotalSeconds);
					IJJIJJJJJIJJJIIJIJIJJJJJIJJJIIIJJIIJIJIIJIJIJJJ = 0;
				}
				else if (Math.Abs(Math.Abs((dateTime - DateTime.UtcNow).TotalSeconds) - JJIIIJIIJJJJIJJIJJIJIIJJIJIJJIJJJJJJIJIIJIIJJIJ) > (double)IJJJJJIIIJJIIJIIIIJJJJJIIJIJIIIIIJJIIJIIIJIIIJJ)
				{
					IJJIJJJJJIJJJIIJIJIJJJJJIJJJIIIJJIIJIJIIJIJIJJJ++;
					if (IJJIJJJJJIJJJIIJIJIJJJJJIJJJIIIJJIIJIJIIJIJIJJJ >= IJIIIJJIJIJJJJJJIJIJJJIIJIJIIIIIJJIIIIJJJIIIJIJ)
					{
						JJIIIJIIJJJJIJJIJJIJIIJJIJIJJIJJJJJJIJIIJIIJJIJ = -1.0;
						if (IIIJJIIIIJIJJIIIJJJJIJIJJJJIJJIJJJIJJIJJJJJIIJJ != null)
						{
							IIIJJIIIIJIJJIIIJJJJIJIJJJJIJJIJJJIJJIJJJJJIIJJ();
						}
					}
				}
				else if (IJJIJJJJJIJJJIIJIJIJJJJJIJJJIIIJJIIJIJIIJIJIJJJ > 0)
				{
					IJJIJJJJJIJJJIIJIJIJJJJJIJJJIIIJJIIJIJIIJIJIJJJ--;
				}
				Thread.Sleep(JIJJIJJIJIJJIJJJJIJJIIIIIIJJJJIIIIJJIJJIIJIJJJJ * 1000);
			}
		});
	}
}
