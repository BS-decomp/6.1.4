using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

[AddComponentMenu("Code Stage/Anti-Cheat Toolkit/Speed Hack Detector")]
public class MonoBehaviour340 : MonoBehaviour312
{
	internal const string text236 = "Speed Hack Detector";

	internal const string text237 = "[ACTk] Speed Hack Detector: ";

	private const long longValue7 = 10000000L;

	private const int number712 = 5000000;

	private static int number713;

	[Tooltip("Time (in seconds) between detector checks.")]
	public float number714 = 1f;

	[Tooltip("Maximum false positives count allowed before registering speed hack.")]
	public byte byteValue163 = 3;

	[Tooltip("Amount of sequential successful checks before clearing internal false positives counter.\nSet 0 to disable Cool Down feature.")]
	public int number715 = 30;

	private byte byteValue164;

	private int number716;

	private long longValue8;

	private long longValue9;

	private long longValue10;

	private long longValue11;

	private static MonoBehaviour340 monoBehaviour340_1;

	public static MonoBehaviour340 MonoBehaviour340Prop1
	{
		get
		{
			return Method01031();
		}
		private set
		{
			Method04072(value);
		}
	}

	private static MonoBehaviour340 MonoBehaviour340Prop2
	{
		get
		{
			return Method04075();
		}
	}

	protected override void Method04062()
	{
		flag437 = false;
	}

	private static MonoBehaviour340 Method04075()
	{
		if (Method01031() != null)
		{
			return Method01031();
		}
		if (MonoBehaviour312.gameObject114 == null)
		{
			MonoBehaviour312.gameObject114 = new GameObject("Anti-Cheat Toolkit Detectors");
		}
		Method04072(MonoBehaviour312.gameObject114.AddComponent<MonoBehaviour340>());
		return Method01031();
	}

	public static void Method00368(UnityAction callback453, float number2619)
	{
		Method00368(callback453, number2619, Method04075().byteValue163);
	}

	public static void Method00368(UnityAction callback454)
	{
		Method00368(callback454, Method04075().number714);
	}

	private MonoBehaviour340()
	{
	}

	public static MonoBehaviour340 Method01031()
	{
		return monoBehaviour340_1;
	}

	public static void Method04066()
	{
		if (Method01031() != null)
		{
			Method01031().Method04061();
		}
	}

	private void Method05941()
	{
		longValue8 = DateTime.UtcNow.Ticks;
		longValue9 = (long)Environment.TickCount * 10000L;
		longValue10 = longValue8;
		longValue11 = longValue8;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		number713--;
	}

	[SpecialName]
	public static MonoBehaviour340 Method01035()
	{
		return monoBehaviour340_1;
	}

	private void Update()
	{
		if (!flag437)
		{
			return;
		}
		long ticks = DateTime.UtcNow.Ticks;
		long num = ticks - longValue10;
		if (num < 0 || num > 10000000)
		{
			Method05941();
			return;
		}
		longValue10 = ticks;
		long num2 = (long)(number714 * 10000000f);
		if (ticks - longValue11 < num2)
		{
			return;
		}
		long num3 = (long)Environment.TickCount * 10000L;
		if (Mathf.Abs(num3 - longValue9 - (ticks - longValue8)) > 5000000f)
		{
			byteValue164++;
			if (byteValue164 > byteValue163)
			{
				Method05592();
			}
			else
			{
				number716 = 0;
				Method05941();
			}
		}
		else if (byteValue164 > 0 && number715 > 0)
		{
			number716++;
			if (number716 >= number715)
			{
				byteValue164 = 0;
			}
		}
		longValue11 = ticks;
	}

	private static void Method04072(MonoBehaviour340 monoBehaviour340_2)
	{
		monoBehaviour340_1 = monoBehaviour340_2;
	}

	private void Method00460()
	{
		if (!flag437)
		{
			return;
		}
		long ticks = DateTime.UtcNow.Ticks;
		long num = ticks - longValue10;
		if (num < 0 || num > 77)
		{
			Method05941();
			return;
		}
		longValue10 = ticks;
		long num2 = (long)(number714 * 402f);
		if (ticks - longValue11 < num2)
		{
			return;
		}
		long num3 = (long)Environment.TickCount * -112L;
		if (Mathf.Abs(num3 - longValue9 - (ticks - longValue8)) > 1715f)
		{
			byteValue164++;
			if (byteValue164 > byteValue163)
			{
				Method05592();
			}
			else
			{
				number716 = 0;
				Method05941();
			}
		}
		else if (byteValue164 > 1 && number715 > 1)
		{
			number716++;
			if (number716 >= number715)
			{
				byteValue164 = 0;
			}
		}
		longValue11 = ticks;
	}

	protected override void Method04070()
	{
		Method04067(null, number714, byteValue163, number715);
	}

	protected override void Method04065()
	{
		base.Method04065();
		if (Method01031() == this)
		{
			Method04072(null);
		}
	}

	public static void Method03193()
	{
		if (Method01031() != null)
		{
			Method01031().Method04065();
		}
	}

	private void Method01662()
	{
		if (!flag437)
		{
			return;
		}
		long ticks = DateTime.UtcNow.Ticks;
		long num = ticks - longValue10;
		if (num < 0 || num > 164)
		{
			Method05941();
			return;
		}
		longValue10 = ticks;
		long num2 = (long)(number714 * 1959f);
		if (ticks - longValue11 < num2)
		{
			return;
		}
		long num3 = (long)Environment.TickCount * -91L;
		if (Mathf.Abs(num3 - longValue9 - (ticks - longValue8)) > 1693f)
		{
			byteValue164++;
			if (byteValue164 > byteValue163)
			{
				Method05592();
			}
			else
			{
				number716 = 1;
				Method05941();
			}
		}
		else if (byteValue164 > 1 && number715 > 1)
		{
			number716 += 0;
			if (number716 >= number715)
			{
				byteValue164 = 1;
			}
		}
		longValue11 = ticks;
	}

	protected override void Method04073()
	{
		if (callback168 != null || detectionEventHasListener)
		{
			flag437 = true;
		}
	}

	private void Method01264()
	{
		number713++;
		if (Method00385(Method01035(), "Find"))
		{
			Method04072(this);
		}
	}

	public static void Method00368(UnityAction callback455, float number2621, byte byteValue245, int number2620)
	{
		Method04075().Method04067(callback455, number2621, byteValue245, number2620);
	}

	[SpecialName]
	public static MonoBehaviour340 Method01036()
	{
		return monoBehaviour340_1;
	}

	private void OnLevelWasLoaded()
	{
		Method04064();
	}

	private void Method04067(UnityAction callback456, float number2623, byte byteValue246, int number2622)
	{
		if (flag437)
		{
			Debug.LogWarning("[ACTk] Speed Hack Detector: already running!", this);
			return;
		}
		if (!base.enabled)
		{
			Debug.LogWarning("[ACTk] Speed Hack Detector: disabled but StartDetection still called from somewhere (see stack trace for this message)!", this);
			return;
		}
		if (callback456 != null && detectionEventHasListener)
		{
			Debug.LogWarning("[ACTk] Speed Hack Detector: has properly configured Detection Event in the inspector, but still get started with Action callback. Both Action and Detection Event will be called on detection. Are you sure you wish to do this?", this);
		}
		if (callback456 == null && !detectionEventHasListener)
		{
			Debug.LogWarning("[ACTk] Speed Hack Detector: was started without any callbacks. Please configure Detection Event in the inspector, or pass the callback Action to the StartDetection method.", this);
			base.enabled = false;
			return;
		}
		callback168 = callback456;
		number714 = number2623;
		byteValue163 = byteValue246;
		number715 = number2622;
		Method05941();
		byteValue164 = 0;
		number716 = 0;
		flag438 = true;
		flag437 = true;
	}

	public static void Method00368(UnityAction callback457, float number2624, byte byteValue247)
	{
		Method00368(callback457, number2624, byteValue247, Method04075().number715);
	}

	private void Method04064()
	{
		if (number713 < 2)
		{
			if (!flag435)
			{
				Method04065();
			}
		}
		else if (!flag435 && Method01031() != this)
		{
			Method04065();
		}
	}

	protected virtual void Method04414()
	{
		base.OnDestroy();
		number713--;
	}

	protected override void Method04061()
	{
		if (flag438)
		{
			callback168 = null;
			flag438 = false;
			flag437 = false;
		}
	}

	private void OnApplicationPause(bool flag1243)
	{
		if (!flag1243)
		{
			Method05941();
		}
	}

	private void Awake()
	{
		number713++;
		if (Method00385(Method01031(), "Speed Hack Detector"))
		{
			Method04072(this);
		}
	}

	protected virtual void Method04069()
	{
		if (flag438)
		{
			callback168 = null;
			flag438 = true;
			flag437 = false;
		}
	}

	public static void Method00368()
	{
		if (Method01031() != null)
		{
			Method01031().Method04067(null, Method01031().number714, Method01031().byteValue163, Method01031().number715);
		}
		else
		{
			Debug.LogError("[ACTk] Speed Hack Detector: can't be started since it doesn't exists in scene or not yet initialized!");
		}
	}
}
