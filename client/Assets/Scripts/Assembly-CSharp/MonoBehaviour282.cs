using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour282 : MonoBehaviour
{
	public Enum097 enum097_1;

	public Transform transform104;

	public Transform transform105;

	public MonoBehaviour385 monoBehaviour385_1;

	public MonoBehaviour322 monoBehaviour322_1;

	public MonoBehaviour227 monoBehaviour227_1;

	public MonoBehaviour259 monoBehaviour259_1;

	private int number587 = -1;

	private static MonoBehaviour282 monoBehaviour282_3;

	public static bool flag401;

	public static bool flag402;

	private static Action<int> callback156;

	public static int NumberProp81
	{
		get
		{
			return Method05248();
		}
		set
		{
			Method05247(value);
		}
	}

	public static Enum097 Enum097Prop1
	{
		get
		{
			return Method02787();
		}
	}

	public static Transform TransformProp23
	{
		get
		{
			return Method05250();
		}
	}

	public static MonoBehaviour282 MonoBehaviour282Prop1
	{
		get
		{
			return Method05249();
		}
	}

	public static event Action<int> Event009
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			Method05245(value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			Method05243(value);
		}
	}

	public static void Method05241(Enum097 enum097_2, object[] arrayOfObject41)
	{
		monoBehaviour282_3.Method05244();
		monoBehaviour282_3.enum097_1 = enum097_2;
		switch (enum097_2)
		{
		case Enum097.Dead:
			monoBehaviour282_3.monoBehaviour385_1.Method05912(arrayOfObject41);
			break;
		case Enum097.Static:
			monoBehaviour282_3.monoBehaviour322_1.Method05770();
			break;
		case Enum097.Spectate:
			monoBehaviour282_3.monoBehaviour227_1.Method04443(arrayOfObject41);
			break;
		case Enum097.FirstPerson:
			monoBehaviour282_3.monoBehaviour259_1.Method00985(arrayOfObject41);
			break;
		}
	}

	private void OnDisable()
	{
		flag401 = false;
		flag402 = false;
	}

	private void LateUpdate()
	{
		switch (enum097_1)
		{
		case Enum097.Dead:
			monoBehaviour385_1.Method00571();
			break;
		case Enum097.Spectate:
			monoBehaviour227_1.Method00571();
			break;
		case Enum097.FirstPerson:
			monoBehaviour259_1.Method00571();
			break;
		case Enum097.Static:
			break;
		}
	}

	private void Method00724()
	{
		flag401 = false;
		flag402 = false;
	}

	[SpecialName]
	public static void Method05242(Action<int> callback433)
	{
		MonoBehaviour282.callback156 = (Action<int>)Delegate.Remove(MonoBehaviour282.callback156, callback433);
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method05243(Action<int> callback434)
	{
		MonoBehaviour282.callback156 = (Action<int>)Delegate.Remove(MonoBehaviour282.callback156, callback434);
	}

	public static Enum097 Method02787()
	{
		return monoBehaviour282_3.enum097_1;
	}

	private void Method05244()
	{
		monoBehaviour385_1.Method00983();
		monoBehaviour322_1.Method00983();
		monoBehaviour227_1.Method00983();
		monoBehaviour259_1.Method00983();
		enum097_1 = Enum097.None;
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method05245(Action<int> callback435)
	{
		MonoBehaviour282.callback156 = (Action<int>)Delegate.Combine(MonoBehaviour282.callback156, callback435);
	}

	private void Method01876()
	{
		switch (enum097_1)
		{
		case Enum097.None:
			monoBehaviour385_1.Method00571();
			break;
		case Enum097.Static:
			monoBehaviour227_1.Method00571();
			break;
		case Enum097.Spectate:
			monoBehaviour259_1.Method00571();
			break;
		case Enum097.Dead:
			break;
		}
	}

	public static void Method05246(Enum097 enum097_3, params object[] arrayOfObject42)
	{
		monoBehaviour282_3.Method04046();
		monoBehaviour282_3.enum097_1 = enum097_3;
		switch (enum097_3)
		{
		case Enum097.Dead:
			monoBehaviour282_3.monoBehaviour385_1.Method00985(arrayOfObject42);
			break;
		case Enum097.Static:
			monoBehaviour282_3.monoBehaviour322_1.Method00985();
			break;
		case Enum097.Spectate:
			monoBehaviour282_3.monoBehaviour227_1.Method00985(arrayOfObject42);
			break;
		case Enum097.FirstPerson:
			monoBehaviour282_3.monoBehaviour259_1.Method00985(arrayOfObject42);
			break;
		}
	}

	private void Method04046()
	{
		monoBehaviour385_1.Method00983();
		monoBehaviour322_1.Method00983();
		monoBehaviour227_1.Method00983();
		monoBehaviour259_1.Method00983();
		enum097_1 = Enum097.None;
	}

	public static void Method05247(int number2320)
	{
		switch (Method02787())
		{
		case Enum097.Spectate:
			monoBehaviour282_3.monoBehaviour227_1.Method04442(number2320);
			break;
		case Enum097.FirstPerson:
			monoBehaviour282_3.monoBehaviour259_1.Method04442(number2320);
			break;
		}
	}

	public void Method01214(int number2321)
	{
		if (MonoBehaviour282.callback156 != null)
		{
			number587 = number2321;
			MonoBehaviour282.callback156(number587);
		}
	}

	public static int Method05248()
	{
		return monoBehaviour282_3.number587;
	}

	public static MonoBehaviour282 Method05249()
	{
		return monoBehaviour282_3;
	}

	private void Awake()
	{
		monoBehaviour282_3 = this;
	}

	public static Transform Method05250()
	{
		if (Method02787() == Enum097.None)
		{
			if (MonoBehaviour025.monoBehaviour025_3 == null)
			{
				return null;
			}
			return MonoBehaviour025.monoBehaviour025_3.monoBehaviour041_1.Method05069();
		}
		return monoBehaviour282_3.transform104;
	}
}
