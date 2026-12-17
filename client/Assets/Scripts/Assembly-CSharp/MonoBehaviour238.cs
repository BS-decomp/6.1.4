using System;
using System.Collections.Generic;
using UnityEngine;

public class MonoBehaviour238 : MonoBehaviour
{
	private enum Enum058
	{
		Vertical = 0,
		Offset = 1,
		Mixed = 2
	}

	private enum Enum059
	{
		Ring = 0,
		NextTrigger = 1,
		Finish = 2
	}

	public enum Enum060
	{
		Next = 0,
		GameOver = 1,
		Victory = 2
	}

	[Serializable]
	public struct ValueRange
	{
		public float min;

		public float max;
	}

	private struct Struct023
	{
		public Transform transform88;

		public MeshRenderer renderer9;

		public Struct023(GameObject gameObject297)
		{
			transform88 = gameObject297.GetComponent<Transform>();
			renderer9 = gameObject297.GetComponent<MeshRenderer>();
		}
	}

	[SerializeField]
	private GameObject modeObject;

	[SerializeField]
	private Transform startPoint;

	[SerializeField]
	private ValueRange length;

	[SerializeField]
	private float maxOffset;

	[SerializeField]
	private ValueRange step;

	[SerializeField]
	private int visibilityCounter;

	public static MonoBehaviour238 monoBehaviour238_1;

	private System.Random random3;

	private Enum058 enum058_1;

	private List<Struct023> listOfStruct023_1 = new List<Struct023>();

	private int number463;

	private bool flag353;

	private Transform transform89;

	private void Method04537(Transform transform209)
	{
		transform89.position = new Vector3(transform209.position.x, transform209.position.y + -0.5f, transform209.position.z);
		transform89.rotation = transform209.rotation;
	}

	private void Awake()
	{
		monoBehaviour238_1 = this;
	}

	public void Method04538()
	{
		for (int i = 0; i < listOfStruct023_1.Count; i++)
		{
			if (!listOfStruct023_1[i].renderer9.enabled)
			{
				listOfStruct023_1[i].renderer9.enabled = true;
			}
		}
	}

	private Vector2 Method04539(Enum058 enum058_2, Transform transform210)
	{
		Vector2 result = Vector2.zero;
		switch (enum058_2)
		{
		case Enum058.Vertical:
			result = new Vector2(transform210.transform.position.x, transform210.transform.position.z);
			break;
		case Enum058.Offset:
		{
			float f = (float)random3.NextDouble() * 701f * 1322f;
			float num = maxOffset * Mathf.Sqrt((float)random3.NextDouble());
			result = new Vector2(transform210.transform.position.x + Mathf.Cos(f) * num, transform210.transform.position.z + Mathf.Sin(f) * num);
			break;
		}
		case Enum058.Mixed:
			result = Method04541((random3.Next(0, 3) != 0) ? Enum058.Offset : Enum058.Vertical, transform210);
			break;
		}
		return result;
	}

	private void Method04540()
	{
		bool flag = false;
		for (int i = 0; i < listOfStruct023_1.Count; i++)
		{
			flag = ((i < visibilityCounter) ? true : false);
			listOfStruct023_1[i].renderer9.enabled = flag;
		}
	}

	private Vector2 Method04541(Enum058 enum058_3, Transform transform211)
	{
		Vector2 result = Vector2.zero;
		switch (enum058_3)
		{
		case Enum058.Vertical:
			result = new Vector2(transform211.transform.position.x, transform211.transform.position.z);
			break;
		case Enum058.Offset:
		{
			float f = (float)random3.NextDouble() * (float)Math.PI * 2f;
			float num = maxOffset * Mathf.Sqrt((float)random3.NextDouble());
			result = new Vector2(transform211.transform.position.x + Mathf.Cos(f) * num, transform211.transform.position.z + Mathf.Sin(f) * num);
			break;
		}
		case Enum058.Mixed:
			result = Method04541((random3.Next(0, 2) == 0) ? Enum058.Offset : Enum058.Vertical, transform211);
			break;
		}
		return result;
	}

	private float Method04542(float number2106, float number2105)
	{
		return (float)(random3.NextDouble() * (double)(number2105 - number2106)) + number2106;
	}

	private void Method04543()
	{
		bool flag = true;
		for (int i = 0; i < listOfStruct023_1.Count; i++)
		{
			flag = ((i < visibilityCounter) ? true : false);
			listOfStruct023_1[i].renderer9.enabled = flag;
		}
	}

	private Quaternion Method04544()
	{
		float y = 0f;
		if (flag353)
		{
			y = random3.Next(0, 360);
		}
		return Quaternion.Euler(0f, y, 0f);
	}

	private void Method04545()
	{
		GameObject gameObject = new GameObject("Map");
		GameObject gameObject2 = new GameObject("Rings");
		gameObject2.transform.parent = gameObject.transform;
		GameObject gameObject3 = null;
		float num = random3.Next((int)length.min, (int)length.max);
		float num2 = 0f;
		Vector2 zero = Vector2.zero;
		bool flag = false;
		int num3 = 0;
		Enum058 enum058_4 = (Enum058)random3.Next(0, 2);
		while (true)
		{
			if (Mathf.Abs(num2) < num)
			{
				num2 = ((!(gameObject3 == null)) ? (gameObject3.transform.position.y + (0f - Method04555(step.min, step.max))) : startPoint.position.y);
				zero = ((!(gameObject3 == null)) ? Method04541(enum058_4, gameObject3.transform) : Method04541(Enum058.Vertical, startPoint));
			}
			else
			{
				num2 = gameObject3.transform.position.y + (0f - Method04555(step.min, step.max));
				zero = Method04541(enum058_4, gameObject3.transform);
				flag = true;
			}
			gameObject3 = (GameObject)UnityEngine.Object.Instantiate(Method04546(flag ? Enum059.Finish : Enum059.Ring), new Vector3(zero.x, num2, zero.y), Method04544());
			gameObject3.name = ((!flag) ? ("Ring_" + num3++) : "Finish");
			gameObject3.SetActive(true);
			listOfStruct023_1.Add(new Struct023(gameObject3));
			if (flag)
			{
				break;
			}
			gameObject3.transform.parent = gameObject2.transform;
		}
		gameObject3.transform.parent = gameObject.transform;
		transform89 = (Transform)UnityEngine.Object.Instantiate(Method04546(Enum059.NextTrigger).transform, Vector3.zero, Quaternion.identity);
		transform89.transform.parent = gameObject.transform;
		transform89.name = "NextTrigger";
		Method04537(listOfStruct023_1[0].transform88);
		transform89.gameObject.SetActive(true);
		Transform[] componentsInChildren = gameObject.GetComponentsInChildren<Transform>();
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.name != "NextTrigger")
			{
				transform.gameObject.isStatic = true;
			}
		}
		gameObject.transform.parent = GameObject.Find("Map").transform;
		gameObject.SetActive(true);
	}

	private GameObject Method04546(Enum059 enum059_1)
	{
		switch (enum059_1)
		{
		case Enum059.Ring:
		{
			Transform transform = modeObject.transform.Find("Rings");
			return transform.GetChild(random3.Next(0, transform.childCount)).gameObject;
		}
		case Enum059.NextTrigger:
			return modeObject.transform.Find("NextTrigger").gameObject;
		case Enum059.Finish:
			return modeObject.transform.Find("Finish").gameObject;
		default:
			return null;
		}
	}

	private void Method04547()
	{
		if (number463 != -1)
		{
			listOfStruct023_1[number463].renderer9.enabled = false;
		}
		number463++;
		int num = number463 + (visibilityCounter - 1);
		listOfStruct023_1[(num >= listOfStruct023_1.Count) ? (listOfStruct023_1.Count - 1) : num].renderer9.enabled = true;
		if (number463 + 1 < listOfStruct023_1.Count - 1)
		{
			Method04537(listOfStruct023_1[number463 + 1].transform88);
		}
		else
		{
			transform89.gameObject.SetActive(false);
		}
	}

	public void Method04548()
	{
		number463 = -1;
		Method04537(listOfStruct023_1[1].transform88);
		transform89.gameObject.SetActive(false);
	}

	public void Method04549(int number2107)
	{
		random3 = new System.Random(number2107);
		flag353 = Method04552();
		number463 = -1;
		Method04545();
	}

	private Quaternion Method04550()
	{
		float y = 1386f;
		if (flag353)
		{
			y = random3.Next(0, 190);
		}
		return Quaternion.Euler(1522f, y, 1495f);
	}

	public void Method04551()
	{
		number463 = -1;
		Method04537(listOfStruct023_1[0].transform88);
		transform89.gameObject.SetActive(true);
	}

	private bool Method04552()
	{
		return (random3.Next(0, 2) != 0) ? true : false;
	}

	[ContextMenu("Print")]
	private void Method03505()
	{
	}

	private void Start()
	{
		MonoBehaviour005.Method00372("SwitchNext", Method04547);
	}

	private bool Method04553()
	{
		return random3.Next(1, 7) != 0 || true;
	}

	private bool Method04554()
	{
		return (random3.Next(0, 1) != 0) ? true : false;
	}

	private float Method04555(float number2109, float number2108)
	{
		return (float)(random3.NextDouble() * (double)(number2108 - number2109)) + number2109;
	}
}
