using System;
using UnityEngine;

public class nTimer : MonoBehaviour
{
	private global::Class103<TimerData> timers = new global::Class103<TimerData>();

	private global::Class103<TimerData> pool = new global::Class103<TimerData>();

	private static int maxInvokeInUpdate = 5;

	private bool enable;

	private void Start()
	{
		TimerManager.OnUpdate = (TimerDelegate)Delegate.Combine(TimerManager.OnUpdate, new TimerDelegate(OnUpdate));
	}

	private void OnEnable()
	{
		enable = true;
	}

	private void OnDisable()
	{
		enable = false;
	}

	private void OnDestroy()
	{
		TimerManager.OnUpdate = (TimerDelegate)Delegate.Remove(TimerManager.OnUpdate, new TimerDelegate(OnUpdate));
	}

	public TimerData Create(string tag, float delay, TimerDelegate callback)
	{
		return Create(tag, delay, false, callback);
	}

	public TimerData Create(string tag, float delay, bool loop, TimerDelegate callback)
	{
		TimerData timerData = new TimerData();
		timerData.tag = tag;
		timerData.delay = delay;
		timerData.endTime = TimerManager.time + timerData.delay;
		timerData.loop = loop;
		timerData.callback = callback;
		timerData.stop = false;
		pool.Method00212(timerData);
		return timerData;
	}

	public TimerData In(string tag)
	{
		for (int i = 0; i < pool.number207; i++)
		{
			if (pool.Method02237(i).tag == tag)
			{
				pool.Method02237(i).endTime = TimerManager.time + pool.Method02237(i).delay;
				pool.Method02237(i).stop = false;
				timers.Method00212(pool.Method02237(i));
				return pool.Method02237(i);
			}
		}
		Debug.LogError("No Find Timer: " + tag);
		return null;
	}

	public TimerData In(string tag, float delay)
	{
		for (int i = 0; i < pool.number207; i++)
		{
			if (pool.Method02237(i).tag == tag)
			{
				pool.Method02237(i).delay = delay;
				pool.Method02237(i).endTime = TimerManager.time + delay;
				pool.Method02237(i).stop = false;
				timers.Method00212(pool.Method02237(i));
				return pool.Method02237(i);
			}
		}
		Debug.LogError("No Find Timer: " + tag);
		return null;
	}

	public TimerData In(float delay, TimerDelegate callback)
	{
		return In(string.Empty, delay, false, callback);
	}

	public TimerData In(float delay, bool loop, TimerDelegate callback)
	{
		return In(string.Empty, delay, loop, callback);
	}

	public TimerData In(string tag, float delay, bool loop, TimerDelegate callback)
	{
		TimerData timerData = new TimerData();
		timerData.tag = tag;
		timerData.delay = delay;
		timerData.endTime = TimerManager.time + timerData.delay;
		timerData.loop = loop;
		timerData.callback = callback;
		timerData.stop = false;
		timers.Method00212(timerData);
		return timerData;
	}

	public bool Contains(string tag)
	{
		for (int i = 0; i < pool.number207; i++)
		{
			if (pool.Method02237(i).tag == tag)
			{
				return true;
			}
		}
		return false;
	}

	public bool isActive(string tag)
	{
		for (int i = 0; i < timers.number207; i++)
		{
			if (timers.Method02237(i).tag == tag)
			{
				return true;
			}
		}
		return false;
	}

	public void Cancel(string tag)
	{
		for (int i = 0; i < timers.number207; i++)
		{
			if (timers.Method02237(i).tag == tag)
			{
				timers.Method02237(i).stop = true;
			}
		}
	}

	private void OnUpdate()
	{
		Class078.Method01810("OnUpdate");
		if (!enable || TimerManager.stopOnUpdate)
		{
			return;
		}
		for (int i = 0; i < timers.number207; i++)
		{
			if (timers.Method02237(i).Update(TimerManager.time))
			{
				timers.Method02238(i);
				i--;
				if (maxInvokeInUpdate < 0)
				{
					maxInvokeInUpdate = 5;
					TimerManager.stopOnUpdate = true;
					break;
				}
				maxInvokeInUpdate--;
			}
		}
		Class078.Method01811();
	}
}
