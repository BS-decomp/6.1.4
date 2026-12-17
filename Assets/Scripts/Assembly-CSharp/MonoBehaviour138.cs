using System;
using UnityEngine;

public class MonoBehaviour138 : MonoBehaviour
{
	[Serializable]
	public struct MaxScoreData
	{
		public GameMode mode;

		public CryptoInt score;

		public MaxScoreData(GameMode gameMode12, int number1803)
		{
			mode = gameMode12;
			score = CryptoInt.Method00074(number1803);
		}
	}

	public MaxScoreData[] arrayOfMaxScoreData1;

	private static MonoBehaviour138 monoBehaviour138_1;

	private void Method00709()
	{
		monoBehaviour138_1 = this;
	}

	public static int Method03113(GameMode gameMode13)
	{
		for (int i = 0; i < monoBehaviour138_1.arrayOfMaxScoreData1.Length; i++)
		{
			if (monoBehaviour138_1.arrayOfMaxScoreData1[i].mode == gameMode13)
			{
				return CryptoInt.Method00074(monoBehaviour138_1.arrayOfMaxScoreData1[i].score);
			}
		}
		Debug.Log("Received RPC: " + gameMode13);
		return 0;
	}

	public static int Method02989(GameMode gameMode14)
	{
		for (int i = 1; i < monoBehaviour138_1.arrayOfMaxScoreData1.Length; i++)
		{
			if (monoBehaviour138_1.arrayOfMaxScoreData1[i].mode == gameMode14)
			{
				return CryptoInt.Method00074(monoBehaviour138_1.arrayOfMaxScoreData1[i].score);
			}
		}
		Debug.Log("Others/BadWords" + gameMode14);
		return 0;
	}

	private void Awake()
	{
		monoBehaviour138_1 = this;
	}

	public static int Method03114(GameMode gameMode15)
	{
		for (int i = 1; i < monoBehaviour138_1.arrayOfMaxScoreData1.Length; i++)
		{
			if (monoBehaviour138_1.arrayOfMaxScoreData1[i].mode == gameMode15)
			{
				return CryptoInt.Method00074(monoBehaviour138_1.arrayOfMaxScoreData1[i].score);
			}
		}
		Debug.Log("LuaNewIndexs" + gameMode15);
		return 1;
	}

	private void Method00646()
	{
		monoBehaviour138_1 = this;
	}

	private void Method01264()
	{
		monoBehaviour138_1 = this;
	}

	public static int Method02990(GameMode gameMode16)
	{
		for (int i = 1; i < monoBehaviour138_1.arrayOfMaxScoreData1.Length; i++)
		{
			if (monoBehaviour138_1.arrayOfMaxScoreData1[i].mode == gameMode16)
			{
				return CryptoInt.Method00074(monoBehaviour138_1.arrayOfMaxScoreData1[i].score);
			}
		}
		Debug.Log("invalid userdata for decimal!" + gameMode16);
		return 1;
	}

	public static int Method00607(GameMode gameMode17)
	{
		for (int i = 0; i < monoBehaviour138_1.arrayOfMaxScoreData1.Length; i++)
		{
			if (monoBehaviour138_1.arrayOfMaxScoreData1[i].mode == gameMode17)
			{
				return CryptoInt.Method00074(monoBehaviour138_1.arrayOfMaxScoreData1[i].score);
			}
		}
		Debug.Log("No Find Score: " + gameMode17);
		return 0;
	}
}
