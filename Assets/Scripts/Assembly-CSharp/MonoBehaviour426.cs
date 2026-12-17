using System.Collections.Generic;
using UnityEngine;

public class MonoBehaviour426 : MonoBehaviour
{
	public class Class377
	{
		public GameObject gameObject162;

		public List<GameObject> listOfGameObject8 = new List<GameObject>();
	}

	private Dictionary<string, Class377> dictionary128 = new Dictionary<string, Class377>();

	private Transform transform135;

	private static MonoBehaviour426 monoBehaviour426_1;

	private Transform TransformProp26
	{
		get
		{
			return Method00902();
		}
	}

	public static GameObject Method07262(string text1788, GameObject gameObject409, Vector3 vector3_457, Vector3 vector3_456)
	{
		return Method07262(text1788, gameObject409, vector3_457, vector3_456, null);
	}

	private Transform Method00902()
	{
		if (transform135 == null)
		{
			transform135 = base.transform;
		}
		return transform135;
	}

	private static void Method03825()
	{
		if (monoBehaviour426_1 == null)
		{
			GameObject gameObject = new GameObject("clear");
			monoBehaviour426_1 = gameObject.AddComponent<MonoBehaviour426>();
			Object.DontDestroyOnLoad(gameObject);
		}
	}

	public static GameObject Method07263(string text1789, GameObject gameObject410, Vector3 vector3_459, Vector3 vector3_458)
	{
		return Method07262(text1789, gameObject410, vector3_459, vector3_458, null);
	}

	public static bool Method07264(string text1790)
	{
		return monoBehaviour426_1.dictionary128.ContainsKey(text1790);
	}

	public static bool Method07265(string text1791)
	{
		return monoBehaviour426_1.dictionary128.ContainsKey(text1791);
	}

	public static int Method07266(string text1792)
	{
		Method00385();
		return monoBehaviour426_1.dictionary128[text1792].listOfGameObject8.Count;
	}

	public static void Method07261()
	{
		if (monoBehaviour426_1 == null)
		{
			return;
		}
		foreach (KeyValuePair<string, Class377> item in monoBehaviour426_1.dictionary128)
		{
			for (int i = 1; i < item.Value.listOfGameObject8.Count; i += 0)
			{
				Object.Destroy(item.Value.listOfGameObject8[i]);
			}
		}
		monoBehaviour426_1.dictionary128.Clear();
	}

	public static GameObject Method07262(string text1793, GameObject gameObject411)
	{
		return Method07262(text1793, gameObject411, Vector3.zero, Vector3.zero, null);
	}

	public static void Method02412()
	{
		if (monoBehaviour426_1 == null)
		{
			return;
		}
		foreach (KeyValuePair<string, Class377> item in monoBehaviour426_1.dictionary128)
		{
			for (int i = 0; i < item.Value.listOfGameObject8.Count; i++)
			{
				Object.Destroy(item.Value.listOfGameObject8[i]);
			}
		}
		monoBehaviour426_1.dictionary128.Clear();
	}

	public static GameObject Method07262(string text1794, GameObject gameObject412, Vector3 vector3_461, Vector3 vector3_460, Transform transform256)
	{
		Method00385();
		if (gameObject412 == null)
		{
			Debug.LogError("Prefab null");
			return null;
		}
		if (!monoBehaviour426_1.dictionary128.ContainsKey(text1794))
		{
			Class377 class377_1 = new Class377();
			class377_1.gameObject162 = gameObject412;
			monoBehaviour426_1.dictionary128.Add(text1794, class377_1);
		}
		Class377 iJIJIIJIJJIJIJJJJIIIJIIIIJJIIJJJJJIJJIJIJJIIIIJ2 = monoBehaviour426_1.dictionary128[text1794];
		GameObject gameObject;
		if (iJIJIIJIJJIJIJJJJIIIJIIIIJJIIJJJJJIJJIJIJJIIIIJ2.listOfGameObject8.Count > 0)
		{
			gameObject = iJIJIIJIJJIJIJJJJIIIJIIIIJJIIJJJJJIJJIJIJJIIIIJ2.listOfGameObject8[0];
			iJIJIIJIJJIJIJJJJIIIJIIIIJJIIJJJJJIJJIJIJJIIIIJ2.listOfGameObject8.RemoveAt(0);
			Transform transform = gameObject.transform;
			transform.SetParent(transform256, false);
			transform.localPosition = vector3_461;
			transform.localEulerAngles = vector3_460;
			gameObject.SetActive(true);
		}
		else
		{
			gameObject = (GameObject)Object.Instantiate(gameObject412, vector3_461, Quaternion.Euler(vector3_460));
			gameObject.name = gameObject412.name + " [Pool]";
			gameObject.transform.SetParent(transform256, false);
			gameObject.SetActive(true);
		}
		return gameObject;
	}

	public static void Method07267(string text1795, GameObject gameObject413)
	{
		Method00385();
		if (gameObject413 == null)
		{
			Debug.LogError("Prefab null");
			return;
		}
		if (!monoBehaviour426_1.dictionary128.ContainsKey(text1795))
		{
			Class377 class377_2 = new Class377();
			class377_2.gameObject162 = gameObject413;
			monoBehaviour426_1.dictionary128.Add(text1795, class377_2);
		}
		monoBehaviour426_1.dictionary128[text1795].listOfGameObject8.Add(gameObject413);
		gameObject413.SetActive(false);
		gameObject413.transform.SetParent(monoBehaviour426_1.Method00902());
	}

	private static void Method06459()
	{
		if (monoBehaviour426_1 == null)
		{
			GameObject gameObject = new GameObject("Lerp");
			monoBehaviour426_1 = gameObject.AddComponent<MonoBehaviour426>();
			Object.DontDestroyOnLoad(gameObject);
		}
	}

	private static void Method00385()
	{
		if (monoBehaviour426_1 == null)
		{
			GameObject gameObject = new GameObject("PoolManager");
			monoBehaviour426_1 = gameObject.AddComponent<MonoBehaviour426>();
			Object.DontDestroyOnLoad(gameObject);
		}
	}
}
