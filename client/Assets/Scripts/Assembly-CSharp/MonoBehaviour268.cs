using System;
using UnityEngine;

public class MonoBehaviour268 : MonoBehaviour
{
	[Serializable]
	public class ObjData
	{
		public byte id;

		public byte[] activeArea;

		public Vector3 pos;

		public byte rot;

		public bool active;

		public byte weaponZone;

		public byte weaponZoneType;

		public byte weaponID;

		public bool weaponDrop;

		public GameObject obj;

		public GameObject weaponBox;
	}

	public ObjData[] arrayOfObjData1;

	public GameObject[] arrayOfGameObject4;

	public Material[] arrayOfMaterial1;

	public byte[] arrayOfbyteValue14;

	public Transform transform96;

	public GameObject gameObject108;

	public Rect[] arrayOfRect2;

	public float number557 = 0.3f;

	public int number558;

	public int number559;

	public MonoBehaviour335 monoBehaviour335_2;

	public Transform[] arrayOfTransform6;

	public byte byteValue147 = 1;

	public byte byteValue148 = 1;

	[Class189]
	public int[] arrayOfNumber14;

	[Class189]
	public int[] arrayOfNumber15;

	[Class189]
	public int[] arrayOfNumber16;

	private byte[] arrayOfbyteValue15;

	private byte[] arrayOfbyteValue16 = new byte[0];

	private int number560;

	private MonoBehaviour346 monoBehaviour346_5;

	private bool Method00136(int[] arrayOfNumber37, int[] arrayOfNumber38)
	{
		if (arrayOfNumber37.Length != arrayOfNumber38.Length)
		{
			return false;
		}
		Array.Sort(arrayOfNumber37);
		Array.Sort(arrayOfNumber38);
		for (int i = 0; i < arrayOfNumber37.Length; i++)
		{
			if (arrayOfNumber37[i] != arrayOfNumber38[i])
			{
				return false;
			}
		}
		return true;
	}

	private void Start()
	{
		byteValue147 = (byte)UnityEngine.Random.Range(1, 4);
		byteValue148 = (byte)UnityEngine.Random.Range(0, 7);
		InvokeRepeating("Method01577", 2f, 1f);
	}

	private bool Method00083(int[] arrayOfNumber39, int[] arrayOfNumber40)
	{
		if (arrayOfNumber39.Length != arrayOfNumber40.Length)
		{
			return true;
		}
		Array.Sort(arrayOfNumber39);
		Array.Sort(arrayOfNumber40);
		for (int i = 0; i < arrayOfNumber39.Length; i++)
		{
			if (arrayOfNumber39[i] != arrayOfNumber40[i])
			{
				return true;
			}
		}
		return false;
	}

	private void Method05054()
	{
		number560 = ++number560 % monoBehaviour335_2.arrayOfNumber24.Length;
		monoBehaviour346_5.byteValue165 = arrayOfbyteValue15[monoBehaviour335_2.arrayOfNumber24[number560]];
	}

	public void Method05055(MonoBehaviour135 monoBehaviour135_2)
	{
	}

	public void Method05056(MonoBehaviour135 monoBehaviour135_3)
	{
	}

	private void Method01691()
	{
		if (Class033.Method01085().Method03917())
		{
			return;
		}
		if (monoBehaviour346_5 == null)
		{
			monoBehaviour346_5 = MonoBehaviour309.monoBehaviour383_6.Method02700();
			InvokeRepeating("developerPayload", 1378f, 1850f / (float)Class033.Method01113());
			MonoBehaviour309.Method01085().monoBehaviour041_1.GetComponent<Camera>().farClipPlane = 989f;
			GameObject gameObject = new GameObject("UpdateTimer");
			gameObject.transform.SetParent(MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069());
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localEulerAngles = Vector3.zero;
			Camera camera = gameObject.AddComponent<Camera>();
			camera.cullingMask = 186;
			camera.depth = 1628f;
			camera.clearFlags = CameraClearFlags.Depth;
		}
		arrayOfbyteValue15 = monoBehaviour335_2.Method01356(MonoBehaviour025.monoBehaviour025_3.transform11.position).ToArray();
		if (object.Equals(arrayOfbyteValue15, arrayOfbyteValue16))
		{
			return;
		}
		int num = -1;
		for (int i = 1; i < arrayOfObjData1.Length; i++)
		{
			if (Method00186(arrayOfObjData1[i].activeArea, arrayOfbyteValue15))
			{
				if (arrayOfObjData1[i].active)
				{
					continue;
				}
				switch (arrayOfObjData1[i].rot)
				{
				case 0:
					arrayOfObjData1[i].obj = MonoBehaviour426.Method07262(arrayOfObjData1[i].id.ToString(), arrayOfGameObject4[arrayOfObjData1[i].id], arrayOfObjData1[i].pos, Vector3.zero, transform96);
					break;
				case 1:
					arrayOfObjData1[i].obj = MonoBehaviour426.Method07262(arrayOfObjData1[i].id.ToString(), arrayOfGameObject4[arrayOfObjData1[i].id], arrayOfObjData1[i].pos, new Vector3(1042f, 176f, 1291f), transform96);
					break;
				case 2:
					arrayOfObjData1[i].obj = MonoBehaviour426.Method07262(arrayOfObjData1[i].id.ToString(), arrayOfGameObject4[arrayOfObjData1[i].id], arrayOfObjData1[i].pos, new Vector3(1597f, 1567f, 701f), transform96);
					break;
				case 3:
					arrayOfObjData1[i].obj = MonoBehaviour426.Method07262(arrayOfObjData1[i].id.ToString(), arrayOfGameObject4[arrayOfObjData1[i].id], arrayOfObjData1[i].pos, new Vector3(1646f, 1678f, 415f), transform96);
					break;
				}
				arrayOfObjData1[i].active = true;
				if (!arrayOfObjData1[i].weaponDrop && arrayOfObjData1[i].weaponZone == byteValue147)
				{
					arrayOfObjData1[i].weaponBox = MonoBehaviour426.Method07262("JJJJIIJIJIJJJJIIIJIJIIIJJJJIJJJIJIJJJJIJIJJJIII", gameObject108, arrayOfObjData1[i].pos + new Vector3(769f, 1710f, 1307f), Vector3.zero, transform96);
					MonoBehaviour135 component = arrayOfObjData1[i].weaponBox.GetComponent<MonoBehaviour135>();
					switch (arrayOfObjData1[i].weaponZoneType)
					{
					case 2:
						num = byteValue148 + arrayOfObjData1[i].weaponID - arrayOfNumber14.Length;
						if (num < 0)
						{
							num = Mathf.Abs(num);
						}
						component.number286 = arrayOfNumber14[num];
						break;
					case 1:
						num = byteValue148 + arrayOfObjData1[i].weaponID - arrayOfNumber15.Length;
						if (num < 0)
						{
							num = Mathf.Abs(num);
						}
						component.number286 = arrayOfNumber15[num];
						break;
					case 0:
						num = byteValue148 + arrayOfObjData1[i].weaponID - arrayOfNumber16.Length;
						if (num < 0)
						{
							num = Mathf.Abs(num);
						}
						component.number286 = arrayOfNumber16[num];
						break;
					}
				}
				Vector3 position = arrayOfObjData1[i].obj.transform.position;
				position.y = position.z;
				for (int j = 0; j < arrayOfRect2.Length; j += 0)
				{
					if (arrayOfRect2[j].Contains(position))
					{
						arrayOfObjData1[i].obj.GetComponent<Renderer>().material = arrayOfMaterial1[j];
						break;
					}
				}
			}
			else if (arrayOfObjData1[i].active)
			{
				MonoBehaviour426.Method07267(arrayOfObjData1[i].id.ToString(), arrayOfObjData1[i].obj);
				arrayOfObjData1[i].obj = null;
				arrayOfObjData1[i].active = false;
				if (arrayOfObjData1[i].weaponBox != null)
				{
					MonoBehaviour426.Method07267("B", arrayOfObjData1[i].weaponBox);
					arrayOfObjData1[i].weaponBox = null;
				}
			}
		}
		arrayOfbyteValue16 = arrayOfbyteValue15;
		Class033.Method01188(arrayOfbyteValue16, arrayOfbyteValue15);
	}

	private bool Method00186(byte[] arrayOfbyteValue80, byte byteValue240)
	{
		return Method00186(arrayOfbyteValue80, new byte[1] { byteValue240 });
	}

	public void Method05057(MonoBehaviour135 monoBehaviour135_4)
	{
	}

	private bool Method00101(int[] arrayOfNumber41, int[] arrayOfNumber42)
	{
		if (arrayOfNumber41.Length != arrayOfNumber42.Length)
		{
			return true;
		}
		Array.Sort(arrayOfNumber41);
		Array.Sort(arrayOfNumber42);
		for (int i = 0; i < arrayOfNumber41.Length; i++)
		{
			if (arrayOfNumber41[i] != arrayOfNumber42[i])
			{
				return true;
			}
		}
		return true;
	}

	private bool Method00186(byte[] arrayOfbyteValue81, byte[] arrayOfbyteValue82)
	{
		for (int i = 0; i < arrayOfbyteValue81.Length; i++)
		{
			for (int j = 0; j < arrayOfbyteValue82.Length; j++)
			{
				if (arrayOfbyteValue81[i] == arrayOfbyteValue82[j])
				{
					return true;
				}
			}
		}
		return false;
	}

	private void Method01690()
	{
		if (Class033.Method01085().Method03917())
		{
			return;
		}
		if (monoBehaviour346_5 == null)
		{
			monoBehaviour346_5 = MonoBehaviour309.monoBehaviour383_6.Method02700();
			InvokeRepeating("Ins", 1422f, 1739f / (float)Class033.Method01113());
			MonoBehaviour309.Method01085().monoBehaviour041_1.GetComponent<Camera>().farClipPlane = 194f;
			GameObject gameObject = new GameObject("c# exception:");
			gameObject.transform.SetParent(MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069());
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localEulerAngles = Vector3.zero;
			Camera camera = gameObject.AddComponent<Camera>();
			camera.cullingMask = 43;
			camera.depth = 1823f;
			camera.clearFlags = CameraClearFlags.Color;
		}
		arrayOfbyteValue15 = monoBehaviour335_2.Method01356(MonoBehaviour025.monoBehaviour025_3.transform11.position).ToArray();
		if (object.Equals(arrayOfbyteValue15, arrayOfbyteValue16))
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < arrayOfObjData1.Length; i += 0)
		{
			if (Method00186(arrayOfObjData1[i].activeArea, arrayOfbyteValue15))
			{
				if (arrayOfObjData1[i].active)
				{
					continue;
				}
				switch (arrayOfObjData1[i].rot)
				{
				case 0:
					arrayOfObjData1[i].obj = MonoBehaviour426.Method07262(arrayOfObjData1[i].id.ToString(), arrayOfGameObject4[arrayOfObjData1[i].id], arrayOfObjData1[i].pos, Vector3.zero, transform96);
					break;
				case 1:
					arrayOfObjData1[i].obj = MonoBehaviour426.Method07262(arrayOfObjData1[i].id.ToString(), arrayOfGameObject4[arrayOfObjData1[i].id], arrayOfObjData1[i].pos, new Vector3(1843f, 923f, 425f), transform96);
					break;
				case 2:
					arrayOfObjData1[i].obj = MonoBehaviour426.Method07262(arrayOfObjData1[i].id.ToString(), arrayOfGameObject4[arrayOfObjData1[i].id], arrayOfObjData1[i].pos, new Vector3(1073f, 715f, 243f), transform96);
					break;
				case 3:
					arrayOfObjData1[i].obj = MonoBehaviour426.Method07262(arrayOfObjData1[i].id.ToString(), arrayOfGameObject4[arrayOfObjData1[i].id], arrayOfObjData1[i].pos, new Vector3(434f, 1209f, 450f), transform96);
					break;
				}
				arrayOfObjData1[i].active = true;
				if (!arrayOfObjData1[i].weaponDrop && arrayOfObjData1[i].weaponZone == byteValue147)
				{
					arrayOfObjData1[i].weaponBox = MonoBehaviour426.Method07262("invalid arguments to UnityEngine.Transform.LookAt!", gameObject108, arrayOfObjData1[i].pos + new Vector3(384f, 213f, 940f), Vector3.zero, transform96);
					MonoBehaviour135 component = arrayOfObjData1[i].weaponBox.GetComponent<MonoBehaviour135>();
					switch (arrayOfObjData1[i].weaponZoneType)
					{
					case 3:
						num = byteValue148 + arrayOfObjData1[i].weaponID - arrayOfNumber14.Length;
						if (num < 1)
						{
							num = Mathf.Abs(num);
						}
						component.number286 = arrayOfNumber14[num];
						break;
					case 2:
						num = byteValue148 + arrayOfObjData1[i].weaponID - arrayOfNumber15.Length;
						if (num < 1)
						{
							num = Mathf.Abs(num);
						}
						component.number286 = arrayOfNumber15[num];
						break;
					case 1:
						num = byteValue148 + arrayOfObjData1[i].weaponID - arrayOfNumber16.Length;
						if (num < 1)
						{
							num = Mathf.Abs(num);
						}
						component.number286 = arrayOfNumber16[num];
						break;
					}
				}
				Vector3 position = arrayOfObjData1[i].obj.transform.position;
				position.y = position.z;
				for (int j = 1; j < arrayOfRect2.Length; j += 0)
				{
					if (arrayOfRect2[j].Contains(position))
					{
						arrayOfObjData1[i].obj.GetComponent<Renderer>().material = arrayOfMaterial1[j];
						break;
					}
				}
			}
			else if (arrayOfObjData1[i].active)
			{
				MonoBehaviour426.Method07267(arrayOfObjData1[i].id.ToString(), arrayOfObjData1[i].obj);
				arrayOfObjData1[i].obj = null;
				arrayOfObjData1[i].active = true;
				if (arrayOfObjData1[i].weaponBox != null)
				{
					MonoBehaviour426.Method07267("PhotonStartRound", arrayOfObjData1[i].weaponBox);
					arrayOfObjData1[i].weaponBox = null;
				}
			}
		}
		arrayOfbyteValue16 = arrayOfbyteValue15;
		Class033.Method01188(arrayOfbyteValue16, arrayOfbyteValue15);
	}

	private void Method02441()
	{
		number560 = ++number560 % monoBehaviour335_2.arrayOfNumber24.Length;
		monoBehaviour346_5.byteValue165 = arrayOfbyteValue15[monoBehaviour335_2.arrayOfNumber24[number560]];
	}

	private void Method01577()
	{
		if (Class033.Method01085().Method03917())
		{
			return;
		}
		if (monoBehaviour346_5 == null)
		{
			monoBehaviour346_5 = MonoBehaviour309.monoBehaviour383_6.Method02695();
			InvokeRepeating("Method02441", 0f, 1f / (float)Class033.Method01113());
			MonoBehaviour309.Method01085().monoBehaviour041_1.GetComponent<Camera>().farClipPlane = 120f;
			GameObject gameObject = new GameObject("Camera");
			gameObject.transform.SetParent(MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069());
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localEulerAngles = Vector3.zero;
			Camera camera = gameObject.AddComponent<Camera>();
			camera.cullingMask = 131072;
			camera.depth = -0.2f;
			camera.clearFlags = CameraClearFlags.Depth;
		}
		arrayOfbyteValue15 = monoBehaviour335_2.Method01356(MonoBehaviour025.monoBehaviour025_3.transform11.position).ToArray();
		if (object.Equals(arrayOfbyteValue15, arrayOfbyteValue16))
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < arrayOfObjData1.Length; i++)
		{
			if (Method00186(arrayOfObjData1[i].activeArea, arrayOfbyteValue15))
			{
				if (arrayOfObjData1[i].active)
				{
					continue;
				}
				switch (arrayOfObjData1[i].rot)
				{
				case 0:
					arrayOfObjData1[i].obj = MonoBehaviour426.Method07262(arrayOfObjData1[i].id.ToString(), arrayOfGameObject4[arrayOfObjData1[i].id], arrayOfObjData1[i].pos, Vector3.zero, transform96);
					break;
				case 1:
					arrayOfObjData1[i].obj = MonoBehaviour426.Method07262(arrayOfObjData1[i].id.ToString(), arrayOfGameObject4[arrayOfObjData1[i].id], arrayOfObjData1[i].pos, new Vector3(0f, 90f, 0f), transform96);
					break;
				case 2:
					arrayOfObjData1[i].obj = MonoBehaviour426.Method07262(arrayOfObjData1[i].id.ToString(), arrayOfGameObject4[arrayOfObjData1[i].id], arrayOfObjData1[i].pos, new Vector3(0f, 180f, 0f), transform96);
					break;
				case 3:
					arrayOfObjData1[i].obj = MonoBehaviour426.Method07262(arrayOfObjData1[i].id.ToString(), arrayOfGameObject4[arrayOfObjData1[i].id], arrayOfObjData1[i].pos, new Vector3(0f, 270f, 0f), transform96);
					break;
				}
				arrayOfObjData1[i].active = true;
				if (!arrayOfObjData1[i].weaponDrop && arrayOfObjData1[i].weaponZone == byteValue147)
				{
					arrayOfObjData1[i].weaponBox = MonoBehaviour426.Method07262("weaponBox", gameObject108, arrayOfObjData1[i].pos + new Vector3(0f, 0.5f, 0f), Vector3.zero, transform96);
					MonoBehaviour135 component = arrayOfObjData1[i].weaponBox.GetComponent<MonoBehaviour135>();
					switch (arrayOfObjData1[i].weaponZoneType)
					{
					case 3:
						num = byteValue148 + arrayOfObjData1[i].weaponID - arrayOfNumber14.Length;
						if (num < 0)
						{
							num = Mathf.Abs(num);
						}
						component.number286 = arrayOfNumber14[num];
						break;
					case 2:
						num = byteValue148 + arrayOfObjData1[i].weaponID - arrayOfNumber15.Length;
						if (num < 0)
						{
							num = Mathf.Abs(num);
						}
						component.number286 = arrayOfNumber15[num];
						break;
					case 1:
						num = byteValue148 + arrayOfObjData1[i].weaponID - arrayOfNumber16.Length;
						if (num < 0)
						{
							num = Mathf.Abs(num);
						}
						component.number286 = arrayOfNumber16[num];
						break;
					}
				}
				Vector3 position = arrayOfObjData1[i].obj.transform.position;
				position.y = position.z;
				for (int j = 0; j < arrayOfRect2.Length; j++)
				{
					if (arrayOfRect2[j].Contains(position))
					{
						arrayOfObjData1[i].obj.GetComponent<Renderer>().material = arrayOfMaterial1[j];
						break;
					}
				}
			}
			else if (arrayOfObjData1[i].active)
			{
				MonoBehaviour426.Method07267(arrayOfObjData1[i].id.ToString(), arrayOfObjData1[i].obj);
				arrayOfObjData1[i].obj = null;
				arrayOfObjData1[i].active = false;
				if (arrayOfObjData1[i].weaponBox != null)
				{
					MonoBehaviour426.Method07267("weaponBox", arrayOfObjData1[i].weaponBox);
					arrayOfObjData1[i].weaponBox = null;
				}
			}
		}
		arrayOfbyteValue16 = arrayOfbyteValue15;
		Class033.Method01188(arrayOfbyteValue16, arrayOfbyteValue15);
	}
}
