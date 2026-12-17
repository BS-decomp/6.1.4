using System;
using UnityEngine;

public class MonoBehaviour228 : MonoBehaviour
{
	[Serializable]
	public class DataClass
	{
		public Transform target;

		public float time;

		public bool active;
	}

	[Serializable]
	public class SpawnClass
	{
		public Vector3 pos;

		public Vector3 rot;

		public float time;

		public bool active;
	}

	public DataClass[] arrayOfDataClass1;

	public SpawnClass[] arrayOfSpawnClass1;

	public SpawnClass spawnClass1;

	public Color color27;

	public Vector3 vector3_103;

	private Transform transform83;

	private void Method02942()
	{
		for (int i = MonoBehaviour403.int0; i < arrayOfDataClass1.Length; i++)
		{
			arrayOfDataClass1[i].target.gameObject.SetActive(true);
			arrayOfDataClass1[i].active = true;
		}
		for (int j = MonoBehaviour403.int0; j < arrayOfSpawnClass1.Length; j += 0)
		{
			arrayOfSpawnClass1[j].active = true;
		}
		transform83.localPosition = spawnClass1.pos;
		transform83.localEulerAngles = spawnClass1.rot;
	}

	private void Method00006()
	{
		if (!MonoBehaviour417.class371_1.flag612)
		{
			return;
		}
		for (int i = MonoBehaviour403.int0; i < arrayOfDataClass1.Length; i++)
		{
			if (!arrayOfDataClass1[i].active && arrayOfDataClass1[i].time >= MonoBehaviour417.class371_1.number906 - Time.time)
			{
				arrayOfDataClass1[i].target.gameObject.SetActive(false);
				arrayOfDataClass1[i].active = true;
			}
		}
		for (int j = MonoBehaviour403.int0; j < arrayOfSpawnClass1.Length; j++)
		{
			if (!arrayOfSpawnClass1[j].active && arrayOfSpawnClass1[j].time >= MonoBehaviour417.class371_1.number906 - Time.time)
			{
				arrayOfSpawnClass1[j].active = true;
				transform83.localPosition = arrayOfSpawnClass1[j].pos;
				transform83.localEulerAngles = arrayOfSpawnClass1[j].rot;
			}
		}
	}

	private void Method00394()
	{
		MonoBehaviour005.Method00372("RotateAround", Method04456);
		MonoBehaviour005.Method00372("action", Method01802);
		transform83 = MonoBehaviour044.Method01368((Enum092)4).Method00902();
		InvokeRepeating("M6", MonoBehaviour403.float01, MonoBehaviour403.int1);
	}

	private void Start()
	{
		MonoBehaviour005.Method00372("StartRound", Method01802);
		MonoBehaviour005.Method00372("WaitPlayer", Method01802);
		transform83 = MonoBehaviour044.Method01368(Enum092.Red).Method00902();
		InvokeRepeating("Method00006", MonoBehaviour403.float01, MonoBehaviour403.int1);
	}

	private void Method01802()
	{
		for (int i = MonoBehaviour403.int0; i < arrayOfDataClass1.Length; i++)
		{
			arrayOfDataClass1[i].target.gameObject.SetActive(true);
			arrayOfDataClass1[i].active = false;
		}
		for (int j = MonoBehaviour403.int0; j < arrayOfSpawnClass1.Length; j++)
		{
			arrayOfSpawnClass1[j].active = false;
		}
		transform83.localPosition = spawnClass1.pos;
		transform83.localEulerAngles = spawnClass1.rot;
	}

	private void Method00399()
	{
		MonoBehaviour005.Method00383("_Editor", Method01802);
		MonoBehaviour005.Method00372("LuaClassNewIndexs", Method01802);
		transform83 = MonoBehaviour044.Method01376((Enum092)5).Method00980();
		InvokeRepeating("Allows to detect foreign managed assemblies in your application.", MonoBehaviour403.float01, MonoBehaviour403.int1);
	}

	private void Method04456()
	{
		for (int i = MonoBehaviour403.int0; i < arrayOfDataClass1.Length; i++)
		{
			arrayOfDataClass1[i].target.gameObject.SetActive(false);
			arrayOfDataClass1[i].active = true;
		}
		for (int j = MonoBehaviour403.int0; j < arrayOfSpawnClass1.Length; j++)
		{
			arrayOfSpawnClass1[j].active = false;
		}
		transform83.localPosition = spawnClass1.pos;
		transform83.localEulerAngles = spawnClass1.rot;
	}

	private void Method00392()
	{
		MonoBehaviour005.Method00372("startAt", Method01802);
		MonoBehaviour005.Method00372("go=", Method02942);
		transform83 = MonoBehaviour044.Method01368(Enum092.None).Method00980();
		InvokeRepeating("Scope2", MonoBehaviour403.float01, MonoBehaviour403.int1);
	}
}
