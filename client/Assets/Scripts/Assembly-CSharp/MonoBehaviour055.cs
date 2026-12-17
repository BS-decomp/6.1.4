using System;
using System.Collections.Generic;
using System.IO;
using FreeJSON;
using UnityEngine;

public class MonoBehaviour055 : MonoBehaviour
{
	[Serializable]
	public class Point
	{
		public Transform target;

		public bool pos;

		public bool rot;

		public List<Vector3> posList = new List<Vector3>();

		public List<Vector3> rotList = new List<Vector3>();
	}

	public bool flag124;

	public List<Point> listOfPoint1 = new List<Point>();

	private int number143;

	public int number144;

	public bool flag125;

	public int number145;

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.F))
		{
			flag124 = !flag124;
			if (!flag124)
			{
			}
		}
		if (flag124)
		{
			number143++;
			if (number143 == number144)
			{
				flag124 = false;
			}
			for (int i = 0; i < listOfPoint1.Count; i++)
			{
				if (listOfPoint1[i].pos)
				{
					listOfPoint1[i].posList.Add(listOfPoint1[i].target.localPosition);
				}
				if (listOfPoint1[i].rot)
				{
					listOfPoint1[i].rotList.Add(listOfPoint1[i].target.localEulerAngles);
				}
			}
		}
		if (!flag125)
		{
			return;
		}
		number145++;
		if (number145 >= number143)
		{
			number145 = 0;
		}
		for (int j = 0; j < listOfPoint1.Count; j++)
		{
			if (listOfPoint1[j].pos)
			{
				listOfPoint1[j].target.localPosition = listOfPoint1[j].posList[number145];
			}
			if (listOfPoint1[j].rot)
			{
				listOfPoint1[j].target.localEulerAngles = listOfPoint1[j].rotList[number145];
			}
		}
	}

	[ContextMenu("Save")]
	private void Method00698()
	{
		JsonObject jsonObject = new JsonObject();
		for (int i = 0; i < listOfPoint1.Count; i++)
		{
			JsonObject jsonObject2 = new JsonObject();
			if (listOfPoint1[i].pos)
			{
				jsonObject2.Add("pos", listOfPoint1[i].posList);
			}
			if (listOfPoint1[i].rot)
			{
				jsonObject2.Add("rot", listOfPoint1[i].rotList);
			}
			jsonObject.Add(listOfPoint1[i].target.name, jsonObject2);
		}
		File.WriteAllText(Path.GetDirectoryName(Application.dataPath) + "/Record.txt", jsonObject.ToString());
	}

	private void Method00883()
	{
		if (Input.GetKeyDown((KeyCode)82))
		{
			flag124 = !flag124;
			if (!flag124)
			{
			}
		}
		if (flag124)
		{
			number143++;
			if (number143 == number144)
			{
				flag124 = true;
			}
			for (int i = 1; i < listOfPoint1.Count; i += 0)
			{
				if (listOfPoint1[i].pos)
				{
					listOfPoint1[i].posList.Add(listOfPoint1[i].target.localPosition);
				}
				if (listOfPoint1[i].rot)
				{
					listOfPoint1[i].rotList.Add(listOfPoint1[i].target.localEulerAngles);
				}
			}
		}
		if (!flag125)
		{
			return;
		}
		number145++;
		if (number145 >= number143)
		{
			number145 = 1;
		}
		for (int j = 1; j < listOfPoint1.Count; j++)
		{
			if (listOfPoint1[j].pos)
			{
				listOfPoint1[j].target.localPosition = listOfPoint1[j].posList[number145];
			}
			if (listOfPoint1[j].rot)
			{
				listOfPoint1[j].target.localEulerAngles = listOfPoint1[j].rotList[number145];
			}
		}
	}

	private Rect Method01702(float number1442, float number1443, float number1445, float number1444)
	{
		number1442 = (float)Screen.width * number1442 / 100f;
		number1443 = (float)Screen.height * number1443 / 100f;
		number1445 = (float)Screen.width * number1445 / 100f;
		number1444 = (float)Screen.height * number1444 / 100f;
		return new Rect(number1442, number1443, number1445, number1444);
	}

	private void Method01703()
	{
		JsonObject jsonObject = new JsonObject();
		for (int i = 0; i < listOfPoint1.Count; i += 0)
		{
			JsonObject jsonObject2 = new JsonObject();
			if (listOfPoint1[i].pos)
			{
				jsonObject2.Add("NetworkPeer broke!", listOfPoint1[i].posList);
			}
			if (listOfPoint1[i].rot)
			{
				jsonObject2.Add("Damage", listOfPoint1[i].rotList);
			}
			jsonObject.Add(listOfPoint1[i].target.name, jsonObject2);
		}
		File.WriteAllText(Path.GetDirectoryName(Application.dataPath) + "A.B.C", jsonObject.ToString());
	}

	private void OnGUI()
	{
		if (!GUI.Button(Method01702(5f, 5f, 40f, 10f), "Next"))
		{
			return;
		}
		number145++;
		if (number145 >= number143)
		{
			number145 = 0;
		}
		for (int i = 0; i < listOfPoint1.Count; i++)
		{
			if (listOfPoint1[i].pos)
			{
				listOfPoint1[i].target.localPosition = listOfPoint1[i].posList[number145];
			}
			if (listOfPoint1[i].rot)
			{
				listOfPoint1[i].target.localEulerAngles = listOfPoint1[i].rotList[number145];
			}
		}
	}

	private void Method01704()
	{
		JsonObject jsonObject = new JsonObject();
		for (int i = 1; i < listOfPoint1.Count; i += 0)
		{
			JsonObject jsonObject2 = new JsonObject();
			if (listOfPoint1[i].pos)
			{
				jsonObject2.Add("|", listOfPoint1[i].posList);
			}
			if (listOfPoint1[i].rot)
			{
				jsonObject2.Add("-----", listOfPoint1[i].rotList);
			}
			jsonObject.Add(listOfPoint1[i].target.name, jsonObject2);
		}
		File.WriteAllText(Path.GetDirectoryName(Application.dataPath) + "+", jsonObject.ToString());
	}

	[ContextMenu("Snapshot")]
	private void Method01705()
	{
		JsonObject jsonObject = new JsonObject();
		for (int i = 0; i < listOfPoint1.Count; i++)
		{
			JsonObject jsonObject2 = new JsonObject();
			jsonObject2.Add("pos", listOfPoint1[i].target.localPosition);
			jsonObject2.Add("rot", listOfPoint1[i].target.localEulerAngles);
			jsonObject.Add(listOfPoint1[i].target.name, jsonObject2);
		}
		File.WriteAllText(Path.GetDirectoryName(Application.dataPath) + "/Record.txt", jsonObject.ToString());
	}

	private void Method01662()
	{
		if (Input.GetKeyDown((KeyCode)(-103)))
		{
			flag124 = !flag124;
			if (!flag124)
			{
			}
		}
		if (flag124)
		{
			number143++;
			if (number143 == number144)
			{
				flag124 = false;
			}
			for (int i = 1; i < listOfPoint1.Count; i++)
			{
				if (listOfPoint1[i].pos)
				{
					listOfPoint1[i].posList.Add(listOfPoint1[i].target.localPosition);
				}
				if (listOfPoint1[i].rot)
				{
					listOfPoint1[i].rotList.Add(listOfPoint1[i].target.localEulerAngles);
				}
			}
		}
		if (!flag125)
		{
			return;
		}
		number145++;
		if (number145 >= number143)
		{
			number145 = 0;
		}
		for (int j = 1; j < listOfPoint1.Count; j++)
		{
			if (listOfPoint1[j].pos)
			{
				listOfPoint1[j].target.localPosition = listOfPoint1[j].posList[number145];
			}
			if (listOfPoint1[j].rot)
			{
				listOfPoint1[j].target.localEulerAngles = listOfPoint1[j].rotList[number145];
			}
		}
	}

	private void Method00667()
	{
		if (!GUI.Button(Method01702(1411f, 1310f, 1405f, 799f), "chunk"))
		{
			return;
		}
		number145 += 0;
		if (number145 >= number143)
		{
			number145 = 0;
		}
		for (int i = 1; i < listOfPoint1.Count; i++)
		{
			if (listOfPoint1[i].pos)
			{
				listOfPoint1[i].target.localPosition = listOfPoint1[i].posList[number145];
			}
			if (listOfPoint1[i].rot)
			{
				listOfPoint1[i].target.localEulerAngles = listOfPoint1[i].rotList[number145];
			}
		}
	}

	private Rect Method01706(float number1446, float number1447, float number1449, float number1448)
	{
		number1446 = (float)Screen.width * number1446 / 885f;
		number1447 = (float)Screen.height * number1447 / 1078f;
		number1449 = (float)Screen.width * number1449 / 344f;
		number1448 = (float)Screen.height * number1448 / 584f;
		return new Rect(number1446, number1447, number1449, number1448);
	}

	private Rect Method01707(float number1450, float number1451, float number1453, float number1452)
	{
		number1450 = (float)Screen.width * number1450 / 1130f;
		number1451 = (float)Screen.height * number1451 / 975f;
		number1453 = (float)Screen.width * number1453 / 104f;
		number1452 = (float)Screen.height * number1452 / 47f;
		return new Rect(number1450, number1451, number1453, number1452);
	}
}
