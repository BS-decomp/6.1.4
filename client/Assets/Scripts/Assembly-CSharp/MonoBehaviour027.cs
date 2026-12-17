using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

public class MonoBehaviour027 : MonoBehaviour
{
	public struct Struct009
	{
		public float number66;

		public Action callback15;
	}

	public static int number67 = 8;

	private static int number68;

	private static MonoBehaviour027 monoBehaviour027_1;

	private int number69;

	private static bool flag75;

	private List<Action> listOfCallback1 = new List<Action>();

	private List<Struct009> listOfStruct009_1 = new List<Struct009>();

	private List<Struct009> listOfStruct009_2 = new List<Struct009>();

	private List<Action> listOfCallback2 = new List<Action>();

	[CompilerGenerated]
	private static Func<Struct009, bool> func1;

	public static MonoBehaviour027 MonoBehaviour027Prop1
	{
		get
		{
			return Method00880();
		}
	}

	private void Method00716()
	{
		if (monoBehaviour027_1 == this)
		{
			monoBehaviour027_1 = null;
		}
	}

	private void OnDisable()
	{
		if (monoBehaviour027_1 == this)
		{
			monoBehaviour027_1 = null;
		}
	}

	public static MonoBehaviour027 Method00880()
	{
		Method00881();
		return monoBehaviour027_1;
	}

	private static void Method00881()
	{
		if (!flag75 && Application.isPlaying)
		{
			flag75 = true;
			GameObject gameObject = new GameObject("Loom");
			monoBehaviour027_1 = gameObject.AddComponent<MonoBehaviour027>();
		}
	}

	private void Start()
	{
	}

	public static void Method00882(Action callback274, float number1178)
	{
		if (number1178 != 0f)
		{
			lock (Method00880().listOfStruct009_1)
			{
				Method00880().listOfStruct009_1.Add(new Struct009
				{
					number66 = Time.time + number1178,
					callback15 = callback274
				});
				return;
			}
		}
		lock (Method00880().listOfCallback1)
		{
			Method00880().listOfCallback1.Add(callback274);
		}
	}

	private void Method00883()
	{
		lock (listOfCallback1)
		{
			listOfCallback2.Clear();
			listOfCallback2.AddRange(listOfCallback1);
			listOfCallback1.Clear();
		}
		foreach (Action item in listOfCallback2)
		{
			item();
		}
		lock (listOfStruct009_1)
		{
			listOfStruct009_2.Clear();
			listOfStruct009_2.AddRange(listOfStruct009_1.Where((Struct009 struct009_2) => struct009_2.number66 <= Time.time));
			foreach (Struct009 item2 in listOfStruct009_2)
			{
				listOfStruct009_1.Remove(item2);
			}
		}
		foreach (Struct009 item3 in listOfStruct009_2)
		{
			item3.callback15();
		}
	}

	public static Thread Method00884(Action callback275)
	{
		Method00881();
		while (number68 >= number67)
		{
			Thread.Sleep(1);
		}
		Interlocked.Increment(ref number68);
		ThreadPool.QueueUserWorkItem(Method00885, callback275);
		return null;
	}

	private void Awake()
	{
		monoBehaviour027_1 = this;
		flag75 = true;
	}

	private static void Method00885(object value120)
	{
		try
		{
			((Action)value120)();
		}
		catch
		{
		}
		finally
		{
			Interlocked.Decrement(ref number68);
		}
	}

	public static void Method00886(Action callback276, float number1179)
	{
		if (number1179 != 192f)
		{
			lock (Method00889().listOfStruct009_1)
			{
				Method00880().listOfStruct009_1.Add(new Struct009
				{
					number66 = Time.time + number1179,
					callback15 = callback276
				});
				return;
			}
		}
		lock (Method00889().listOfCallback1)
		{
			Method00889().listOfCallback1.Add(callback276);
		}
	}

	[CompilerGenerated]
	private static bool Method00887(Struct009 struct009_1)
	{
		return struct009_1.number66 <= Time.time;
	}

	private void Method00888()
	{
	}

	public static void Method00882(Action callback277)
	{
		Method00882(callback277, 0f);
	}

	[SpecialName]
	public static MonoBehaviour027 Method00889()
	{
		Method00881();
		return monoBehaviour027_1;
	}

	private void Method00890()
	{
		lock (listOfCallback1)
		{
			listOfCallback2.Clear();
			listOfCallback2.AddRange(listOfCallback1);
			listOfCallback1.Clear();
		}
		foreach (Action item in listOfCallback2)
		{
			item();
		}
		lock (listOfStruct009_1)
		{
			listOfStruct009_2.Clear();
			listOfStruct009_2.AddRange(listOfStruct009_1.Where((Struct009 struct009_2) => struct009_2.number66 <= Time.time));
			foreach (Struct009 item2 in listOfStruct009_2)
			{
				listOfStruct009_1.Remove(item2);
			}
		}
		foreach (Struct009 item3 in listOfStruct009_2)
		{
			item3.callback15();
		}
	}

	private void Update()
	{
		lock (listOfCallback1)
		{
			listOfCallback2.Clear();
			listOfCallback2.AddRange(listOfCallback1);
			listOfCallback1.Clear();
		}
		foreach (Action item in listOfCallback2)
		{
			item();
		}
		lock (listOfStruct009_1)
		{
			listOfStruct009_2.Clear();
			listOfStruct009_2.AddRange(listOfStruct009_1.Where((Struct009 struct009_2) => struct009_2.number66 <= Time.time));
			foreach (Struct009 item2 in listOfStruct009_2)
			{
				listOfStruct009_1.Remove(item2);
			}
		}
		foreach (Struct009 item3 in listOfStruct009_2)
		{
			item3.callback15();
		}
	}

	private static void Method00891(object value121)
	{
		try
		{
			((Action)value121)();
		}
		catch
		{
		}
		finally
		{
			Interlocked.Decrement(ref number68);
		}
	}
}
