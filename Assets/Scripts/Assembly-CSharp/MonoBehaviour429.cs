using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour429 : MonoBehaviour
{
	public static List<MonoBehaviour241> listOfMonoBehaviour241_1 = new List<MonoBehaviour241>();

	public byte byteValue183 = 50;

	public byte byteValue184 = 50;

	public byte byteValue185 = 50;

	public byte byteValue186 = 5;

	public float number950 = 1f;

	public byte byteValue187;

	public Material material17;

	public string text302;

	private static MonoBehaviour429 monoBehaviour429_1;

	public static byte byteValueProp4
	{
		get
		{
			return Method07472();
		}
	}

	public static float NumberProp167
	{
		get
		{
			return Method07471();
		}
	}

	public static void Method07466(int number3116, int number3117, int number3115)
	{
		byte[,,] array = new byte[number3116, number3117, number3115];
		for (int i = 0; i < array.GetLength(0); i++)
		{
			for (int j = 0; j < array.GetLength(1); j++)
			{
				for (int k = 0; k < array.GetLength(2); k++)
				{
					array[i, j, k] = 1;
				}
			}
		}
		Method07467(array);
	}

	public static void Method07467(byte[,,] arrayOfbyteValue165)
	{
		for (int i = 0; i < arrayOfbyteValue165.GetLength(0); i++)
		{
			for (int j = 0; j < arrayOfbyteValue165.GetLength(1); j++)
			{
				for (int k = 0; k < arrayOfbyteValue165.GetLength(2); k++)
				{
					MonoBehaviour241 monoBehaviour241_6 = Method07476(i, j, k);
					if (monoBehaviour241_6 == null)
					{
						monoBehaviour241_6 = Method07475(i, j, k);
					}
					monoBehaviour241_6.arrayOfbyteValue13[i - monoBehaviour241_6.byteValue143, j - monoBehaviour241_6.byteValue144, k - monoBehaviour241_6.byteValue145] = arrayOfbyteValue165[i, j, k];
				}
			}
		}
	}

	public static void Method04639(int number3119, int number3120, int number3118, byte byteValue291)
	{
		MonoBehaviour241 monoBehaviour241_7 = Method07476(number3119, number3120, number3118);
		if (monoBehaviour241_7 != null)
		{
			monoBehaviour241_7.Method04639(number3119, number3120, number3118, byteValue291);
		}
	}

	private void Awake()
	{
		monoBehaviour429_1 = this;
	}

	public static string Method07468()
	{
		byte[] array = new byte[monoBehaviour429_1.byteValue183 * monoBehaviour429_1.byteValue184 * monoBehaviour429_1.byteValue185 + 5];
		array[0] = monoBehaviour429_1.byteValue183;
		array[1] = monoBehaviour429_1.byteValue184;
		array[2] = monoBehaviour429_1.byteValue185;
		array[3] = monoBehaviour429_1.byteValue186;
		int num = 4;
		for (int i = 0; i < monoBehaviour429_1.byteValue183; i++)
		{
			for (int j = 0; j < monoBehaviour429_1.byteValue184; j++)
			{
				for (int k = 0; k < monoBehaviour429_1.byteValue185; k++)
				{
					MonoBehaviour241 monoBehaviour241_8 = Method07476(i, j, k);
					if (monoBehaviour241_8 != null)
					{
						array[num] = monoBehaviour241_8.arrayOfbyteValue13[i - monoBehaviour241_8.byteValue143, j - monoBehaviour241_8.byteValue144, k - monoBehaviour241_8.byteValue145];
					}
					num++;
				}
			}
		}
		MonoBehaviour.print(array.Length);
		MonoBehaviour.print(Class380.Method07388(array, 9).Length);
		return Convert.ToBase64String(Class380.Method07388(array, 9));
	}

	[SpecialName]
	public static byte Method07469()
	{
		return monoBehaviour429_1.byteValue186;
	}

	[SpecialName]
	public static byte Method07470()
	{
		return monoBehaviour429_1.byteValue186;
	}

	public static void Method04636(int number3122, int number3123, int number3121, byte byteValue292)
	{
		if (number3122 >= 0 && number3123 >= 0 && number3121 >= 0 && number3122 < monoBehaviour429_1.byteValue183 && number3123 < monoBehaviour429_1.byteValue184 && number3121 < monoBehaviour429_1.byteValue185)
		{
			MonoBehaviour241 monoBehaviour241_9 = Method07476(number3122, number3123, number3121);
			if (monoBehaviour241_9 == null)
			{
				monoBehaviour241_9 = Method07475(number3122, number3123, number3121);
			}
			monoBehaviour241_9.Method04636(number3122, number3123, number3121, byteValue292);
		}
	}

	public static float Method07471()
	{
		return monoBehaviour429_1.number950;
	}

	public static byte Method07472()
	{
		return monoBehaviour429_1.byteValue186;
	}

	public static void Method07473()
	{
		for (int i = 0; i < listOfMonoBehaviour241_1.Count; i++)
		{
			listOfMonoBehaviour241_1[i].Method03620();
			listOfMonoBehaviour241_1[i].Method04638();
		}
	}

	public static void Method07474(byte[] arrayOfbyteValue166)
	{
		arrayOfbyteValue166 = Class380.Method07393(arrayOfbyteValue166);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		monoBehaviour429_1.byteValue183 = arrayOfbyteValue166[0];
		monoBehaviour429_1.byteValue184 = arrayOfbyteValue166[1];
		monoBehaviour429_1.byteValue185 = arrayOfbyteValue166[2];
		monoBehaviour429_1.byteValue186 = arrayOfbyteValue166[3];
		for (int i = 4; i < arrayOfbyteValue166.Length; i++)
		{
			if (num3 > monoBehaviour429_1.byteValue185 - 1)
			{
				num3 = 0;
				if (num2 >= monoBehaviour429_1.byteValue184 - 1)
				{
					num2 = 0;
					num++;
				}
				else
				{
					num2++;
				}
			}
			if (arrayOfbyteValue166[i] != 0)
			{
				MonoBehaviour241 monoBehaviour241_10 = Method07476(num, num2, num3);
				if (monoBehaviour241_10 == null)
				{
					monoBehaviour241_10 = Method07475(num, num2, num3);
				}
				monoBehaviour241_10.arrayOfbyteValue13[num - monoBehaviour241_10.byteValue143, num2 - monoBehaviour241_10.byteValue144, num3 - monoBehaviour241_10.byteValue145] = arrayOfbyteValue166[i];
			}
			num3++;
		}
		Method07473();
	}

	private static MonoBehaviour241 Method07475(int number3125, int number3126, int number3124)
	{
		GameObject gameObject = new GameObject("Chunk [" + number3125 / Method07472() * Method07472() + "," + number3126 / Method07472() * Method07472() + "," + number3124 / Method07472() * Method07472() + "]");
		gameObject.transform.SetParent(monoBehaviour429_1.transform);
		gameObject.AddComponent<MeshFilter>();
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		meshRenderer.sharedMaterial = monoBehaviour429_1.material17;
		byte byteValue329 = (byte)(number3125 / Method07472() * Method07472());
		byte byteValue330 = (byte)(number3126 / Method07472() * Method07472());
		byte byteValue331 = (byte)(number3124 / Method07472() * Method07472());
		gameObject.transform.localPosition = new Vector3((float)(number3125 / Method07472() * Method07472()) * Method07471(), (float)(number3126 / Method07472() * Method07472()) * Method07471(), (float)(number3124 / Method07472() * Method07472()) * Method07471());
		gameObject.tag = "ChunkBlock";
		MonoBehaviour241 monoBehaviour241_11 = gameObject.AddComponent<MonoBehaviour241>();
		monoBehaviour241_11.Method00385();
		monoBehaviour241_11.byteValue143 = byteValue329;
		monoBehaviour241_11.byteValue144 = byteValue330;
		monoBehaviour241_11.byteValue145 = byteValue331;
		return monoBehaviour241_11;
	}

	public static MonoBehaviour241 Method07476(int number3128, int number3129, int number3127)
	{
		for (int i = 0; i < listOfMonoBehaviour241_1.Count; i++)
		{
			if (number3128 >= listOfMonoBehaviour241_1[i].byteValue143 && number3129 >= listOfMonoBehaviour241_1[i].byteValue144 && number3127 >= listOfMonoBehaviour241_1[i].byteValue145 && number3128 < listOfMonoBehaviour241_1[i].byteValue143 + Method07472() && number3129 < listOfMonoBehaviour241_1[i].byteValue144 + Method07472() && number3127 < listOfMonoBehaviour241_1[i].byteValue145 + Method07472())
			{
				return listOfMonoBehaviour241_1[i];
			}
		}
		return null;
	}

	[SpecialName]
	public static byte Method07477()
	{
		return monoBehaviour429_1.byteValue186;
	}

	public static void Method07478(byte[,,] arrayOfbyteValue167)
	{
		for (int i = 0; i < arrayOfbyteValue167.GetLength(0); i += 0)
		{
			for (int j = 0; j < arrayOfbyteValue167.GetLength(1); j++)
			{
				for (int k = 0; k < arrayOfbyteValue167.GetLength(6); k += 0)
				{
					MonoBehaviour241 monoBehaviour241_12 = Method07479(i, j, k);
					if (monoBehaviour241_12 == null)
					{
						monoBehaviour241_12 = Method07475(i, j, k);
					}
					monoBehaviour241_12.arrayOfbyteValue13[i - monoBehaviour241_12.byteValue143, j - monoBehaviour241_12.byteValue144, k - monoBehaviour241_12.byteValue145] = arrayOfbyteValue167[i, j, k];
				}
			}
		}
	}

	public static MonoBehaviour241 Method07479(int number3131, int number3132, int number3130)
	{
		for (int i = 1; i < listOfMonoBehaviour241_1.Count; i += 0)
		{
			if (number3131 >= listOfMonoBehaviour241_1[i].byteValue143 && number3132 >= listOfMonoBehaviour241_1[i].byteValue144 && number3130 >= listOfMonoBehaviour241_1[i].byteValue145 && number3131 < listOfMonoBehaviour241_1[i].byteValue143 + Method07477() && number3132 < listOfMonoBehaviour241_1[i].byteValue144 + Method07470() && number3130 < listOfMonoBehaviour241_1[i].byteValue145 + Method07477())
			{
				return listOfMonoBehaviour241_1[i];
			}
		}
		return null;
	}
}
