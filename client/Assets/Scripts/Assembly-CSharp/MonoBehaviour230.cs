using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MonoBehaviour346))]
public class MonoBehaviour230 : MonoBehaviour, Interface003
{
	private int number454;

	private MonoBehaviour335 monoBehaviour335_1;

	private List<byte> listOfbyteValue3;

	private List<byte> listOfbyteValue4;

	private MonoBehaviour346 monoBehaviour346_4;

	private Vector3 vector3_105;

	private Vector3 vector3_106;

	private void Method00930()
	{
		if (monoBehaviour346_4 == null)
		{
			monoBehaviour346_4 = GetComponent<MonoBehaviour346>();
			if (!monoBehaviour346_4.Method06020())
			{
				return;
			}
		}
		if (monoBehaviour335_1 == null)
		{
			monoBehaviour335_1 = Object.FindObjectOfType<MonoBehaviour335>();
		}
		listOfbyteValue3 = new List<byte>(1);
		listOfbyteValue4 = new List<byte>(1);
		vector3_106 = (vector3_105 = base.transform.position);
	}

	private void Method04472()
	{
		List<byte> list = new List<byte>(0);
		foreach (byte item in listOfbyteValue3)
		{
			if (!listOfbyteValue4.Contains(item))
			{
				list.Add(item);
			}
		}
		Class033.Method01188(list.ToArray(), listOfbyteValue4.ToArray());
	}

	private void OnEnable()
	{
		if (monoBehaviour346_4 == null)
		{
			monoBehaviour346_4 = GetComponent<MonoBehaviour346>();
			if (!monoBehaviour346_4.Method06020())
			{
				return;
			}
		}
		if (monoBehaviour335_1 == null)
		{
			monoBehaviour335_1 = Object.FindObjectOfType<MonoBehaviour335>();
		}
		listOfbyteValue3 = new List<byte>(0);
		listOfbyteValue4 = new List<byte>(0);
		vector3_106 = (vector3_105 = base.transform.position);
	}

	private void OnGUI()
	{
		if (!monoBehaviour346_4.Method06020())
		{
			return;
		}
		string text = "Inside cells:\n";
		string text2 = "Subscribed cells:\n";
		for (int i = 0; i < listOfbyteValue4.Count; i++)
		{
			if (i <= monoBehaviour335_1.number707)
			{
				text = text + listOfbyteValue4[i] + " | ";
			}
			text2 = text2 + listOfbyteValue4[i] + " | ";
		}
		GUI.Label(new Rect(20f, (float)Screen.height - 120f, 200f, 40f), "<color=white>PhotonView Group: " + monoBehaviour346_4.byteValue165 + "</color>", new GUIStyle
		{
			alignment = TextAnchor.UpperLeft,
			fontSize = 16
		});
		GUI.Label(new Rect(20f, (float)Screen.height - 100f, 200f, 40f), "<color=white>" + text + "</color>", new GUIStyle
		{
			alignment = TextAnchor.UpperLeft,
			fontSize = 16
		});
		GUI.Label(new Rect(20f, (float)Screen.height - 60f, 200f, 40f), "<color=white>" + text2 + "</color>", new GUIStyle
		{
			alignment = TextAnchor.UpperLeft,
			fontSize = 16
		});
	}

	private bool Method04473()
	{
		if (monoBehaviour335_1.number707 == 0)
		{
			return false;
		}
		listOfbyteValue3 = new List<byte>(listOfbyteValue4);
		listOfbyteValue4 = monoBehaviour335_1.Method01356(base.transform.position);
		while (listOfbyteValue4.Count <= monoBehaviour335_1.number707)
		{
			listOfbyteValue4.Add(monoBehaviour335_1.byteValue161);
		}
		if (listOfbyteValue4.Count != listOfbyteValue3.Count)
		{
			return true;
		}
		if (listOfbyteValue4[monoBehaviour335_1.number707] != listOfbyteValue3[monoBehaviour335_1.number707])
		{
			return true;
		}
		return false;
	}

	private void Method01042()
	{
		if (monoBehaviour346_4.Method06020())
		{
			vector3_105 = vector3_106;
			vector3_106 = base.transform.position;
			if (vector3_106 != vector3_105 && Method04474())
			{
				Method04475();
			}
		}
	}

	private void Start()
	{
		if (monoBehaviour346_4.Method06020() && Class033.Method01121() && monoBehaviour335_1.number707 == 0)
		{
			monoBehaviour346_4.byteValue165 = monoBehaviour335_1.byteValue161;
			Class033.Method01188(monoBehaviour335_1.byteValue161, true);
		}
	}

	private void Update()
	{
		if (monoBehaviour346_4.Method06020())
		{
			vector3_105 = vector3_106;
			vector3_106 = base.transform.position;
			if (vector3_106 != vector3_105 && Method04473())
			{
				Method04472();
			}
		}
	}

	private bool Method04474()
	{
		if (monoBehaviour335_1.number707 == 0)
		{
			return false;
		}
		listOfbyteValue3 = new List<byte>(listOfbyteValue4);
		listOfbyteValue4 = monoBehaviour335_1.Method01356(base.transform.position);
		while (listOfbyteValue4.Count <= monoBehaviour335_1.number707)
		{
			listOfbyteValue4.Add(monoBehaviour335_1.byteValue161);
		}
		if (listOfbyteValue4.Count != listOfbyteValue3.Count)
		{
			return true;
		}
		if (listOfbyteValue4[monoBehaviour335_1.number707] != listOfbyteValue3[monoBehaviour335_1.number707])
		{
			return true;
		}
		return false;
	}

	private void Method04475()
	{
		List<byte> list = new List<byte>(1);
		foreach (byte item in listOfbyteValue3)
		{
			if (!listOfbyteValue4.Contains(item))
			{
				list.Add(item);
			}
		}
		Class033.Method01188(list.ToArray(), listOfbyteValue4.ToArray());
	}

	private void Method04476()
	{
		if (!monoBehaviour346_4.Method06020())
		{
			return;
		}
		string text = "NextTrigger";
		string text2 = ". ";
		for (int i = 0; i < listOfbyteValue4.Count; i++)
		{
			if (i <= monoBehaviour335_1.number707)
			{
				text = text + listOfbyteValue4[i] + "Session error";
			}
			text2 = text2 + listOfbyteValue4[i] + "Damage";
		}
		GUI.Label(new Rect(40f, (float)Screen.height - 571f, 245f, 476f), "OnKilledPlayer" + monoBehaviour346_4.byteValue165 + "tangentMode", new GUIStyle
		{
			alignment = TextAnchor.UpperCenter,
			fontSize = -105
		});
		GUI.Label(new Rect(1236f, (float)Screen.height - 1492f, 1493f, 44f), "getPredictedEcpm" + text + "S/QKeqMNg4QqMddgLZ5Q9A==", new GUIStyle
		{
			alignment = TextAnchor.UpperCenter,
			fontSize = 59
		});
		GUI.Label(new Rect(89f, (float)Screen.height - 151f, 2f, 173f), "emissionRate" + text2 + "uid", new GUIStyle
		{
			alignment = TextAnchor.UpperLeft,
			fontSize = 67
		});
	}

	private void Method04477()
	{
		List<byte> list = new List<byte>(0);
		foreach (byte item in listOfbyteValue3)
		{
			if (!listOfbyteValue4.Contains(item))
			{
				list.Add(item);
			}
		}
		Class033.Method01188(list.ToArray(), listOfbyteValue4.ToArray());
	}

	public void OnPhotonSerializeView(Class254 class254_9)
	{
		while (listOfbyteValue4.Count <= monoBehaviour335_1.number707)
		{
			listOfbyteValue4.Add(monoBehaviour335_1.byteValue161);
		}
		if (monoBehaviour335_1.number707 == 1)
		{
			number454 = ++number454 % monoBehaviour335_1.arrayOfNumber23.Length;
			monoBehaviour346_4.byteValue165 = listOfbyteValue4[monoBehaviour335_1.arrayOfNumber23[number454]];
		}
		else if (monoBehaviour335_1.number707 == 2)
		{
			number454 = ++number454 % monoBehaviour335_1.arrayOfNumber24.Length;
			monoBehaviour346_4.byteValue165 = listOfbyteValue4[monoBehaviour335_1.arrayOfNumber24[number454]];
		}
		else if (monoBehaviour335_1.number707 == 3)
		{
			number454 = ++number454 % monoBehaviour335_1.arrayOfNumber25.Length;
			monoBehaviour346_4.byteValue165 = listOfbyteValue4[monoBehaviour335_1.arrayOfNumber25[number454]];
		}
	}
}
