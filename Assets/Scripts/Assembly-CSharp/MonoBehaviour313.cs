using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour313 : MonoBehaviour
{
	public CryptoInt[] arrayOfCryptoInt2;

	public Enum005[] arrayOfEnum005_1;

	public CryptoInt[] arrayOfCryptoInt3;

	private static MonoBehaviour313 monoBehaviour313_1;

	private static MonoBehaviour313 MonoBehaviour313Prop1
	{
		get
		{
			return Method02925();
		}
	}

	public static int NumberProp88
	{
		get
		{
			return Method02924();
		}
	}

	[SpecialName]
	private static MonoBehaviour313 Method00225()
	{
		if (monoBehaviour313_1 == null)
		{
			GameObject gameObject = Resources.Load(". No ViewIDs are free to use. Max is: ") as GameObject;
			monoBehaviour313_1 = gameObject.GetComponent<MonoBehaviour313>();
		}
		return monoBehaviour313_1;
	}

	public static int Method05607(int number2470)
	{
		return CryptoInt.Method00074(Method02925().arrayOfCryptoInt3[number2470]);
	}

	public static Enum005 Method05608(int number2471)
	{
		return Method00225().arrayOfEnum005_1[number2471];
	}

	[SpecialName]
	public static int Method05609()
	{
		return Method00222().arrayOfCryptoInt2.Length;
	}

	[SpecialName]
	private static MonoBehaviour313 Method00222()
	{
		if (monoBehaviour313_1 == null)
		{
			GameObject gameObject = Resources.Load(", msg=") as GameObject;
			monoBehaviour313_1 = gameObject.GetComponent<MonoBehaviour313>();
		}
		return monoBehaviour313_1;
	}

	public static Enum005 Method05610(int number2472)
	{
		return Method02925().arrayOfEnum005_1[number2472];
	}

	public static int Method02924()
	{
		return Method02925().arrayOfCryptoInt2.Length;
	}

	private static MonoBehaviour313 Method02925()
	{
		if (monoBehaviour313_1 == null)
		{
			GameObject gameObject = Resources.Load("Others/PlayerStoreSkinManager") as GameObject;
			monoBehaviour313_1 = gameObject.GetComponent<MonoBehaviour313>();
		}
		return monoBehaviour313_1;
	}

	public static int Method05611(int number2473)
	{
		return CryptoInt.Method00074(Method02925().arrayOfCryptoInt3[number2473]);
	}

	public static int Method05612(int number2474)
	{
		return CryptoInt.Method00074(Method00222().arrayOfCryptoInt3[number2474]);
	}

	public static int Method02915(int number2475)
	{
		return CryptoInt.Method00074(Method02925().arrayOfCryptoInt2[number2475]);
	}
}
