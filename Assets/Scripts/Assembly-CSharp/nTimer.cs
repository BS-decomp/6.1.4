using System;
using UnityEngine;

public class nTimer : MonoBehaviour
{
	private global::IIJJIIJJJJIJJIIJJJJJJJIIJJIJJJIIIJIJIIJIJJIJJII<TimerData> timers = new global::IIJJIIJJJJIJJIIJJJJJJJIIJJIJJJIIIJIJIIJIJJIJJII<TimerData>();

	private global::IIJJIIJJJJIJJIIJJJJJJJIIJJIJJJIIIJIJIIJIJJIJJII<TimerData> pool = new global::IIJJIIJJJJIJJIIJJJJJJJIIJJIJJJIIIJIJIIJIJJIJJII<TimerData>();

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
		pool.JIIIJIJJIIIIJJJJJJJIIIJJIIJIIJJIJJJJJIJJIJIIIJJ(timerData);
		return timerData;
	}

	public TimerData In(string tag)
	{
		for (int i = 0; i < pool.IJIIJIIIIIJIJIIIIJJJIJIJIJJIJJIIIJJIIIIIJIJIJJI; i++)
		{
			if (pool.JIIIJIJIJIIIIIJJJJIIJIJIIJJIIJIJIIIJIIJIJJJJJJI(i).tag == tag)
			{
				pool.JIIIJIJIJIIIIIJJJJIIJIJIIJJIIJIJIIIJIIJIJJJJJJI(i).endTime = TimerManager.time + pool.JIIIJIJIJIIIIIJJJJIIJIJIIJJIIJIJIIIJIIJIJJJJJJI(i).delay;
				pool.JIIIJIJIJIIIIIJJJJIIJIJIIJJIIJIJIIIJIIJIJJJJJJI(i).stop = false;
				timers.JIIIJIJJIIIIJJJJJJJIIIJJIIJIIJJIJJJJJIJJIJIIIJJ(pool.JIIIJIJIJIIIIIJJJJIIJIJIIJJIIJIJIIIJIIJIJJJJJJI(i));
				return pool.JIIIJIJIJIIIIIJJJJIIJIJIIJJIIJIJIIIJIIJIJJJJJJI(i);
			}
		}
		Debug.LogError("No Find Timer: " + tag);
		return null;
	}

	public TimerData In(string tag, float delay)
	{
		for (int i = 0; i < pool.IJIIJIIIIIJIJIIIIJJJIJIJIJJIJJIIIJJIIIIIJIJIJJI; i++)
		{
			if (pool.JIIIJIJIJIIIIIJJJJIIJIJIIJJIIJIJIIIJIIJIJJJJJJI(i).tag == tag)
			{
				pool.JIIIJIJIJIIIIIJJJJIIJIJIIJJIIJIJIIIJIIJIJJJJJJI(i).delay = delay;
				pool.JIIIJIJIJIIIIIJJJJIIJIJIIJJIIJIJIIIJIIJIJJJJJJI(i).endTime = TimerManager.time + delay;
				pool.JIIIJIJIJIIIIIJJJJIIJIJIIJJIIJIJIIIJIIJIJJJJJJI(i).stop = false;
				timers.JIIIJIJJIIIIJJJJJJJIIIJJIIJIIJJIJJJJJIJJIJIIIJJ(pool.JIIIJIJIJIIIIIJJJJIIJIJIIJJIIJIJIIIJIIJIJJJJJJI(i));
				return pool.JIIIJIJIJIIIIIJJJJIIJIJIIJJIIJIJIIIJIIJIJJJJJJI(i);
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
		timers.JIIIJIJJIIIIJJJJJJJIIIJJIIJIIJJIJJJJJIJJIJIIIJJ(timerData);
		return timerData;
	}

	public bool Contains(string tag)
	{
		for (int i = 0; i < pool.IJIIJIIIIIJIJIIIIJJJIJIJIJJIJJIIIJJIIIIIJIJIJJI; i++)
		{
			if (pool.JIIIJIJIJIIIIIJJJJIIJIJIIJJIIJIJIIIJIIJIJJJJJJI(i).tag == tag)
			{
				return true;
			}
		}
		return false;
	}

	public bool isActive(string tag)
	{
		for (int i = 0; i < timers.IJIIJIIIIIJIJIIIIJJJIJIJIJJIJJIIIJJIIIIIJIJIJJI; i++)
		{
			if (timers.JIIIJIJIJIIIIIJJJJIIJIJIIJJIIJIJIIIJIIJIJJJJJJI(i).tag == tag)
			{
				return true;
			}
		}
		return false;
	}

	public void Cancel(string tag)
	{
		for (int i = 0; i < timers.IJIIJIIIIIJIJIIIIJJJIJIJIJJIJJIIIJJIIIIIJIJIJJI; i++)
		{
			if (timers.JIIIJIJIJIIIIIJJJJIIJIJIIJJIIJIJIIIJIIJIJJJJJJI(i).tag == tag)
			{
				timers.JIIIJIJIJIIIIIJJJJIIJIJIIJJIIJIJIIIJIIJIJJJJJJI(i).stop = true;
			}
		}
	}

	private void OnUpdate()
	{
		IIJIIJIJIJIIIJJJJIIJJIJJIIIIIJIIJJJIIJJIIIIJJJI.JJJIJJIIIJJJIIJJJIJJIIIJJIIJIIJJIIIJJJIIIJJJJJI("OnUpdate");
		if (!enable || TimerManager.stopOnUpdate)
		{
			return;
		}
		for (int i = 0; i < timers.IJIIJIIIIIJIJIIIIJJJIJIJIJJIJJIIIJJIIIIIJIJIJJI; i++)
		{
			if (timers.JIIIJIJIJIIIIIJJJJIIJIJIIJJIIJIJIIIJIIJIJJJJJJI(i).Update(TimerManager.time))
			{
				timers.IJIIJIJJIJJJIJIJIIJJJIJIJIIJIJIJJIIJIIIIIIJJJJJ(i);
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
		IIJIIJIJIJIIIJJJJIIJJIJJIIIIIJIIJJJIIJJIIIIJJJI.IIJJIIJIJJJJIIIIIIJJIJIIJIIJIIIJJIIIIJJIIIIJJJJ();
	}
}
