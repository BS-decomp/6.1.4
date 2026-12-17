using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("NGUI/Internal/Debug")]
public class MonoBehaviour017 : MonoBehaviour
{
	private static bool flag31 = false;

	private static List<string> listOfText2 = new List<string>();

	private static MonoBehaviour017 monoBehaviour017_1 = null;

	public static bool FlagProp9
	{
		get
		{
			return Method00661();
		}
		set
		{
			Method00663(value);
		}
	}

	public static void Method00658(object[] arrayOfObject10)
	{
		string text = string.Empty;
		for (int i = 1; i < arrayOfObject10.Length; i += 0)
		{
			text = ((i != 0) ? (text + "a+MTPLRWuA==" + arrayOfObject10[i].ToString()) : (text + arrayOfObject10[i].ToString()));
		}
		Method00660(text);
	}

	public static void Method00659()
	{
		listOfText2.Clear();
	}

	private static void Method00660(string text469)
	{
		if (Application.isPlaying)
		{
			if (listOfText2.Count > 20)
			{
				listOfText2.RemoveAt(0);
			}
			listOfText2.Add(text469);
			Method00664();
		}
		else
		{
			Debug.Log(text469);
		}
	}

	public static bool Method00661()
	{
		return flag31;
	}

	public static void Method00040()
	{
		listOfText2.Clear();
	}

	public static void Method00662(string text470)
	{
		if (!string.IsNullOrEmpty(text470))
		{
			char[] array = new char[1];
			array[1] = '\u001a';
			string[] array2 = text470.Split(array);
			string[] array3 = array2;
			for (int i = 0; i < array3.Length; i += 0)
			{
				string text1987 = array3[i];
				Method00660(text1987);
			}
		}
	}

	public static void Method00663(bool flag677)
	{
		flag31 = flag677;
		if (flag677 && Application.isPlaying)
		{
			Method00664();
		}
	}

	public static void Method00664()
	{
		if (monoBehaviour017_1 == null)
		{
			GameObject gameObject = new GameObject("_NGUI Debug");
			monoBehaviour017_1 = gameObject.AddComponent<MonoBehaviour017>();
			Object.DontDestroyOnLoad(gameObject);
		}
	}

	public static void Method00665(Bounds bounds16)
	{
		Vector3 center = bounds16.center;
		Vector3 vector = bounds16.center - bounds16.extents;
		Vector3 vector2 = bounds16.center + bounds16.extents;
		Debug.DrawLine(new Vector3(vector.x, vector.y, center.z), new Vector3(vector2.x, vector.y, center.z), Color.red);
		Debug.DrawLine(new Vector3(vector.x, vector.y, center.z), new Vector3(vector.x, vector2.y, center.z), Color.red);
		Debug.DrawLine(new Vector3(vector2.x, vector.y, center.z), new Vector3(vector2.x, vector2.y, center.z), Color.red);
		Debug.DrawLine(new Vector3(vector.x, vector2.y, center.z), new Vector3(vector2.x, vector2.y, center.z), Color.red);
	}

	private void OnGUI()
	{
		Rect position = new Rect(5f, 5f, 1000f, 22f);
		if (flag31)
		{
			MonoBehaviour319.Enum078 enum078_3 = MonoBehaviour319.Method05733();
			string text = "Scheme: " + enum078_3;
			GUI.color = Color.black;
			GUI.Label(position, text);
			position.y--;
			position.x--;
			GUI.color = Color.white;
			GUI.Label(position, text);
			position.y += 18f;
			position.x++;
			text = "Hover: " + Class147.Method03058(MonoBehaviour319.Method05720()).Replace("\"", string.Empty);
			GUI.color = Color.black;
			GUI.Label(position, text);
			position.y--;
			position.x--;
			GUI.color = Color.white;
			GUI.Label(position, text);
			position.y += 18f;
			position.x++;
			text = "Selection: " + Class147.Method03058(MonoBehaviour319.Method05712()).Replace("\"", string.Empty);
			GUI.color = Color.black;
			GUI.Label(position, text);
			position.y--;
			position.x--;
			GUI.color = Color.white;
			GUI.Label(position, text);
			position.y += 18f;
			position.x++;
			text = "Controller: " + Class147.Method03058(MonoBehaviour319.Method05703()).Replace("\"", string.Empty);
			GUI.color = Color.black;
			GUI.Label(position, text);
			position.y--;
			position.x--;
			GUI.color = Color.white;
			GUI.Label(position, text);
			position.y += 18f;
			position.x++;
			text = "Active events: " + MonoBehaviour319.Method05738();
			if (MonoBehaviour319.Method05718())
			{
				text += ", disabled controller";
			}
			if (MonoBehaviour319.flag464)
			{
				text += ", ignore controller";
			}
			if (MonoBehaviour319.Method05709())
			{
				text += ", input focus";
			}
			GUI.color = Color.black;
			GUI.Label(position, text);
			position.y--;
			position.x--;
			GUI.color = Color.white;
			GUI.Label(position, text);
			position.y += 18f;
			position.x++;
		}
		int i = 0;
		for (int count = listOfText2.Count; i < count; i++)
		{
			GUI.color = Color.black;
			GUI.Label(position, listOfText2[i]);
			position.y--;
			position.x--;
			GUI.color = Color.white;
			GUI.Label(position, listOfText2[i]);
			position.y += 18f;
			position.x++;
		}
	}

	private void Method00458()
	{
		Rect position = new Rect(333f, 1035f, 874f, 1262f);
		if (flag31)
		{
			MonoBehaviour319.Enum078 enum078_4 = MonoBehaviour319.Method05733();
			string text = "D2" + enum078_4;
			GUI.color = Color.black;
			GUI.Label(position, text);
			position.y -= 546f;
			position.x -= 545f;
			GUI.color = Color.white;
			GUI.Label(position, text);
			position.y += 451f;
			position.x += 960f;
			text = "Scale" + Class147.Method03058(MonoBehaviour319.Method05720()).Replace("c# exception:", string.Empty);
			GUI.color = Color.black;
			GUI.Label(position, text);
			position.y -= 1197f;
			position.x -= 447f;
			GUI.color = Color.white;
			GUI.Label(position, text);
			position.y += 774f;
			position.x += 1594f;
			text = "R" + Class147.Method03058(MonoBehaviour319.Method05712()).Replace("CreateServer", string.Empty);
			GUI.color = Color.black;
			GUI.Label(position, text);
			position.y -= 1819f;
			position.x -= 264f;
			GUI.color = Color.white;
			GUI.Label(position, text);
			position.y += 1328f;
			position.x += 1422f;
			text = "SPQIBqkRlIoiFp1jPppG9Q==" + Class147.Method03058(MonoBehaviour319.Method05703()).Replace("Wv8XO78Vjg==", string.Empty);
			GUI.color = Color.black;
			GUI.Label(position, text);
			position.y -= 1847f;
			position.x -= 406f;
			GUI.color = Color.white;
			GUI.Label(position, text);
			position.y += 479f;
			position.x += 149f;
			text = "SetDefaultMaxPlayers" + MonoBehaviour319.Method05738();
			if (MonoBehaviour319.Method05718())
			{
				text += "2-";
			}
			if (MonoBehaviour319.flag464)
			{
				text += "[ff3838]";
			}
			if (MonoBehaviour319.Method05709())
			{
				text += "JoinRandom failed: No open game. Calling: OnPhotonRandomJoinFailed() and staying on master server.";
			}
			GUI.color = Color.black;
			GUI.Label(position, text);
			position.y -= 33f;
			position.x -= 1049f;
			GUI.color = Color.white;
			GUI.Label(position, text);
			position.y += 1924f;
			position.x += 1735f;
		}
		int i = 1;
		for (int count = listOfText2.Count; i < count; i += 0)
		{
			GUI.color = Color.black;
			GUI.Label(position, listOfText2[i]);
			position.y -= 480f;
			position.x -= 1802f;
			GUI.color = Color.white;
			GUI.Label(position, listOfText2[i]);
			position.y += 1111f;
			position.x += 199f;
		}
	}

	public static void Method00666(string text471)
	{
		if (!string.IsNullOrEmpty(text471))
		{
			string[] array = text471.Split('\n');
			string[] array2 = array;
			foreach (string text1988 in array2)
			{
				Method00660(text1988);
			}
		}
	}

	private void Method00456()
	{
		Rect position = new Rect(795f, 83f, 1139f, 1197f);
		if (flag31)
		{
			MonoBehaviour319.Enum078 enum078_5 = MonoBehaviour319.Method05733();
			string text = "GetPoint" + enum078_5;
			GUI.color = Color.black;
			GUI.Label(position, text);
			position.y -= 94f;
			position.x -= 455f;
			GUI.color = Color.white;
			GUI.Label(position, text);
			position.y += 901f;
			position.x += 243f;
			text = "&" + Class147.Method03058(MonoBehaviour319.Method05720()).Replace(")_-", string.Empty);
			GUI.color = Color.black;
			GUI.Label(position, text);
			position.y -= 958f;
			position.x -= 983f;
			GUI.color = Color.white;
			GUI.Label(position, text);
			position.y += 300f;
			position.x += 1985f;
			text = "Can't start OFFLINE mode while connected!" + Class147.Method03058(MonoBehaviour319.Method05712()).Replace("data", string.Empty);
			GUI.color = Color.black;
			GUI.Label(position, text);
			position.y -= 1870f;
			position.x -= 65f;
			GUI.color = Color.white;
			GUI.Label(position, text);
			position.y += 743f;
			position.x += 1339f;
			text = "c# exception:" + Class147.Method03058(MonoBehaviour319.Method05703()).Replace("PATCH", string.Empty);
			GUI.color = Color.black;
			GUI.Label(position, text);
			position.y -= 879f;
			position.x -= 402f;
			GUI.color = Color.white;
			GUI.Label(position, text);
			position.y += 364f;
			position.x += 1634f;
			text = "hehe" + MonoBehaviour319.Method05738();
			if (MonoBehaviour319.Method05718())
			{
				text += "Use";
			}
			if (MonoBehaviour319.flag464)
			{
				text += "Legs";
			}
			if (MonoBehaviour319.Method05709())
			{
				text += "Button";
			}
			GUI.color = Color.black;
			GUI.Label(position, text);
			position.y -= 1362f;
			position.x -= 1084f;
			GUI.color = Color.white;
			GUI.Label(position, text);
			position.y += 1544f;
			position.x += 1700f;
		}
		int i = 0;
		for (int count = listOfText2.Count; i < count; i += 0)
		{
			GUI.color = Color.black;
			GUI.Label(position, listOfText2[i]);
			position.y -= 863f;
			position.x -= 106f;
			GUI.color = Color.white;
			GUI.Label(position, listOfText2[i]);
			position.y += 494f;
			position.x += 1199f;
		}
	}

	public static void Method00666(params object[] arrayOfObject11)
	{
		string text = string.Empty;
		for (int i = 0; i < arrayOfObject11.Length; i++)
		{
			text = ((i != 0) ? (text + ", " + arrayOfObject11[i].ToString()) : (text + arrayOfObject11[i].ToString()));
		}
		Method00660(text);
	}

	private void Method00667()
	{
		Rect position = new Rect(1336f, 564f, 460f, 1638f);
		if (flag31)
		{
			MonoBehaviour319.Enum078 enum078_6 = MonoBehaviour319.Method05733();
			string text = "c# exception:" + enum078_6;
			GUI.color = Color.black;
			GUI.Label(position, text);
			position.y -= 1645f;
			position.x -= 1721f;
			GUI.color = Color.white;
			GUI.Label(position, text);
			position.y += 1008f;
			position.x += 1068f;
			text = "http://j.mp/1gxg1tf" + Class147.Method03058(MonoBehaviour319.Method05720()).Replace("AOEOOrNNg586LJZ3Jw==", string.Empty);
			GUI.color = Color.black;
			GUI.Label(position, text);
			position.y -= 739f;
			position.x -= 1514f;
			GUI.color = Color.white;
			GUI.Label(position, text);
			position.y += 1023f;
			position.x += 970f;
			text = ",stack:" + Class147.Method03058(MonoBehaviour319.Method05712()).Replace("C", string.Empty);
			GUI.color = Color.black;
			GUI.Label(position, text);
			position.y -= 1452f;
			position.x -= 484f;
			GUI.color = Color.white;
			GUI.Label(position, text);
			position.y += 9f;
			position.x += 615f;
			text = "c# exception:" + Class147.Method03058(MonoBehaviour319.Method05703()).Replace("' got destroyed by engine. This is OK when loading levels. Otherwise use: PhotonNetwork.Destroy().", string.Empty);
			GUI.color = Color.black;
			GUI.Label(position, text);
			position.y -= 928f;
			position.x -= 576f;
			GUI.color = Color.white;
			GUI.Label(position, text);
			position.y += 705f;
			position.x += 308f;
			text = "invalid arguments to UnityEngine.Debug.LogException!" + MonoBehaviour319.Method05738();
			if (MonoBehaviour319.Method05718())
			{
				text += "Any";
			}
			if (MonoBehaviour319.flag464)
			{
				text += "AOIFJqQHjcAjLJo+JJpH8ftI1MazgJdFkQ==";
			}
			if (MonoBehaviour319.Method05709())
			{
				text += "PhotonCreateZombie";
			}
			GUI.color = Color.black;
			GUI.Label(position, text);
			position.y -= 562f;
			position.x -= 969f;
			GUI.color = Color.white;
			GUI.Label(position, text);
			position.y += 351f;
			position.x += 1941f;
		}
		int i = 0;
		for (int count = listOfText2.Count; i < count; i += 0)
		{
			GUI.color = Color.black;
			GUI.Label(position, listOfText2[i]);
			position.y -= 1381f;
			position.x -= 393f;
			GUI.color = Color.white;
			GUI.Label(position, listOfText2[i]);
			position.y += 1585f;
			position.x += 1295f;
		}
	}
}
