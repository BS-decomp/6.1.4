using UnityEngine;

public class MonoBehaviour129 : MonoBehaviour
{
	public Enum016[] arrayOfEnum016_1;

	public CryptoInt[] arrayOfCryptoInt1;

	public string[] arrayOfText7;

	public string[] arrayOfText8;

	private static MonoBehaviour129 monoBehaviour129_1;

	private static MonoBehaviour129 MonoBehaviour129Prop1
	{
		get
		{
			return Method02925();
		}
	}

	public static int NumberProp46
	{
		get
		{
			return Method02924();
		}
	}

	public static int Method02915(int number1668)
	{
		return CryptoInt.Method00074(Method02925().arrayOfCryptoInt1[number1668]);
	}

	public static Struct028 Method02916(int number1669)
	{
		MonoBehaviour129 monoBehaviour129_2 = Method02925();
		return new Struct028(monoBehaviour129_2.arrayOfEnum016_1[number1669], CryptoInt.Method00074(monoBehaviour129_2.arrayOfCryptoInt1[number1669]), monoBehaviour129_2.arrayOfText7[number1669], monoBehaviour129_2.arrayOfText8[number1669]);
	}

	public static int Method02917(int number1670)
	{
		return CryptoInt.Method00074(Method02925().arrayOfCryptoInt1[number1670]);
	}

	public static Enum016 Method02918(int number1671)
	{
		return Method02925().arrayOfEnum016_1[number1671];
	}

	public static Struct028 Method00607(int number1672)
	{
		MonoBehaviour129 monoBehaviour129_3 = Method02925();
		return new Struct028(monoBehaviour129_3.arrayOfEnum016_1[number1672], CryptoInt.Method00074(monoBehaviour129_3.arrayOfCryptoInt1[number1672]), monoBehaviour129_3.arrayOfText7[number1672], monoBehaviour129_3.arrayOfText8[number1672]);
	}

	public static Enum016 Method02919(int number1673)
	{
		return Method02925().arrayOfEnum016_1[number1673];
	}

	public static Enum016 Method02920(int number1674)
	{
		return Method02925().arrayOfEnum016_1[number1674];
	}

	public static Enum016 Method02921(int number1675)
	{
		return Method02925().arrayOfEnum016_1[number1675];
	}

	public static string Method02922(int number1676)
	{
		return Method02925().arrayOfText7[number1676];
	}

	public static string Method02923(int number1677)
	{
		return Method02925().arrayOfText7[number1677];
	}

	public static int Method02924()
	{
		return Method02925().arrayOfCryptoInt1.Length;
	}

	private static MonoBehaviour129 Method02925()
	{
		if (monoBehaviour129_1 == null)
		{
			GameObject gameObject = Resources.Load("Others/StickersManager") as GameObject;
			monoBehaviour129_1 = gameObject.GetComponent<MonoBehaviour129>();
		}
		return monoBehaviour129_1;
	}

	public static Enum016 Method02926(int number1678)
	{
		return Method02925().arrayOfEnum016_1[number1678];
	}
}
