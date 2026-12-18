using System;
using UnityEngine;

public class TimerManager : MonoBehaviour
{
	private class Event
	{
		public int ID;

		public string tag;

		public Callback Function;

		public int Iterations = 1;

		public float Interval = -1f;

		public float StartTime;

		public float DueTime;

		public bool CancelOnLoad = true;

		public void Execute()
		{
			if (ID == 0 || DueTime == 0f)
			{
				Recycle();
			}
			else if (Function != null)
			{
				try
				{
					Function();
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
				if (Iterations > 0)
				{
					Iterations--;
					if (Iterations < 1)
					{
						Recycle();
						return;
					}
				}
				DueTime = Time.time + Interval;
			}
			else
			{
				Recycle();
			}
		}

		public void Recycle()
		{
			ID = 0;
			DueTime = 0f;
			StartTime = 0f;
			CancelOnLoad = true;
			Function = null;
			if (instance.list.Method00220(this))
			{
				instance.pool.Method00212(this);
			}
		}
	}

	public delegate void Callback();

	public static float time;

	private global::Class103<Event> list = new global::Class103<Event>();

	private global::Class103<Event> pool = new global::Class103<Event>();

	public static TimerDelegate OnUpdate;

	public static bool stopOnUpdate;

	public int eventCount;

	private static TimerManager instance;

	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}
	}

	private static void Init()
	{
		if (instance == null)
		{
			GameObject gameObject = new GameObject("TimerManager");
			gameObject.AddComponent<TimerManager>();
		}
	}

	private void Update()
	{
		stopOnUpdate = false;
		time = Time.time;
		for (int i = 0; i < list.number207; i++)
		{
			if (list.number207 > i && list.Method02237(i) != null && (time >= list.Method02237(i).DueTime || list.Method02237(i).ID == 0))
			{
				list.Method02237(i).Execute();
			}
		}
		if (OnUpdate != null)
		{
			OnUpdate();
		}
	}

	public static int Start()
	{
		return Start(true);
	}

	public static int Start(bool cancelOnLoad)
	{
		return In(315360000f, cancelOnLoad, null);
	}

	public static float GetDuration(int id)
	{
		for (int i = 0; i < instance.list.number207; i++)
		{
			if (instance.list.Method02237(i).ID == id)
			{
				return Time.time - instance.list.Method02237(i).StartTime;
			}
		}
		return 0f;
	}

	public static int In(float delay, Callback callback)
	{
		return In(string.Empty, delay, true, 1, 0f, callback);
	}

	public static int In(string tag, float delay, Callback callback)
	{
		return In(tag, delay, true, 1, 0f, callback);
	}

	public static int In(float delay, bool cancelOnLoad, Callback callback)
	{
		return In(string.Empty, delay, cancelOnLoad, 1, 0f, callback);
	}

	public static int In(string tag, float delay, bool cancelOnLoad, Callback callback)
	{
		return In(tag, delay, cancelOnLoad, 1, 0f, callback);
	}

	public static int In(float delay, int iterations, float interval, Callback callback)
	{
		return In(string.Empty, delay, true, iterations, interval, callback);
	}

	public static int In(string tag, float delay, int iterations, float interval, Callback callback)
	{
		return In(tag, delay, true, iterations, interval, callback);
	}

	public static int In(float delay, bool cancelOnLoad, int iterations, float interval, Callback callback)
	{
		return In(string.Empty, delay, true, iterations, interval, callback);
	}

	public static int In(string tag, float delay, bool cancelOnLoad, int iterations, float interval, Callback callback)
	{
		if (!Application.isPlaying)
		{
			return 0;
		}
		Init();
		delay = Mathf.Max(0f, delay);
		iterations = Mathf.Max(0, iterations);
		interval = Mathf.Max(0f, interval);
		Event obj = null;
		if (instance.pool.number207 > 0)
		{
			obj = instance.pool.Method02237(0);
			instance.pool.Method00220(obj);
		}
		else
		{
			obj = new Event();
		}
		instance.eventCount++;
		obj.ID = instance.eventCount;
		obj.tag = tag;
		obj.Function = callback;
		obj.Iterations = iterations;
		obj.Interval = interval;
		obj.StartTime = Time.time;
		obj.DueTime = Time.time + delay;
		obj.CancelOnLoad = cancelOnLoad;
		instance.list.Method00212(obj);
		return obj.ID;
	}

	public static void Cancel(int id)
	{
		if (0 >= id)
		{
			return;
		}
		for (int num = instance.list.number207 - 1; num > -1; num--)
		{
			if (instance.list.Method02237(num).ID == id)
			{
				instance.list.Method02237(num).ID = 0;
				break;
			}
		}
	}

	public static void Cancel(params int[] ids)
	{
		if (ids == null || ids.Length <= 0)
		{
			return;
		}
		for (int num = instance.list.number207 - 1; num > -1; num--)
		{
			if (ids.Method00186(instance.list.Method02237(num).ID))
			{
				instance.list.Method02237(num).ID = 0;
			}
		}
	}

	public static void Cancel(string tag)
	{
		if (string.IsNullOrEmpty(tag))
		{
			return;
		}
		for (int num = instance.list.number207 - 1; num > -1; num--)
		{
			if (instance.list.Method02237(num).tag == tag)
			{
				instance.list.Method02237(num).ID = 0;
			}
		}
	}

	public static void CancelAll()
	{
		for (int num = instance.list.number207 - 1; num > -1; num--)
		{
			instance.list.Method02237(num).ID = 0;
		}
	}

	private void OnLevelWasLoaded(int level)
	{
		for (int num = list.number207 - 1; num > -1; num--)
		{
			if (list.Method02237(num).CancelOnLoad)
			{
				list.Method02237(num).ID = 0;
			}
		}
	}

	public static bool IsActive(int id)
	{
		for (int num = instance.list.number207 - 1; num > -1; num--)
		{
			if (instance.list.Method02237(num).ID == id)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsActive(string tag)
	{
		for (int num = instance.list.number207 - 1; num > -1; num--)
		{
			if (instance.list.Method02237(num).tag == tag)
			{
				return true;
			}
		}
		return false;
	}
}
