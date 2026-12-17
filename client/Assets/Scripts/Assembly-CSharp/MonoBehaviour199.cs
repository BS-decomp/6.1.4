using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

[AddComponentMenu("Code Stage/Anti-Cheat Toolkit/Obscured Cheating Detector")]
public class MonoBehaviour199 : MonoBehaviour312
{
	internal const string text160 = "Obscured Cheating Detector";

	internal const string text161 = "[ACTk] Obscured Cheating Detector: ";

	private static int number393;

	[Tooltip("Max allowed difference between encrypted and fake values in ObscuredFloat. Increase in case of false positives.")]
	public float number394 = 0.0001f;

	[Tooltip("Max allowed difference between encrypted and fake values in ObscuredVector2. Increase in case of false positives.")]
	public float number395 = 0.1f;

	[Tooltip("Max allowed difference between encrypted and fake values in ObscuredVector3. Increase in case of false positives.")]
	public float number396 = 0.1f;

	[Tooltip("Max allowed difference between encrypted and fake values in ObscuredQuaternion. Increase in case of false positives.")]
	public float number397 = 0.1f;

	private static MonoBehaviour199 monoBehaviour199_1;

	public static MonoBehaviour199 MonoBehaviour199Prop1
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

	private static MonoBehaviour199 MonoBehaviour199Prop2
	{
		get
		{
			return Method04075();
		}
	}

	internal static bool FlagProp96
	{
		get
		{
			return Method04071();
		}
	}

	[SpecialName]
	public static MonoBehaviour199 Method01037()
	{
		return monoBehaviour199_1;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		number393--;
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

	protected override void Method04062()
	{
		flag437 = false;
	}

	protected virtual void Method04063()
	{
		base.Method04065();
		if (Method01037() == this)
		{
			Method04072(null);
		}
	}

	private void Method04064()
	{
		if (number393 < 2)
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

	protected override void Method04065()
	{
		base.Method04065();
		if (Method01031() == this)
		{
			Method04072(null);
		}
	}

	public static void Method04066()
	{
		if (Method01031() != null)
		{
			Method01031().Method04061();
		}
	}

	public static void Method00368()
	{
		if (Method01031() != null)
		{
			Method01031().Method04067(null);
		}
		else
		{
			Debug.LogError("[ACTk] Obscured Cheating Detector: can't be started since it doesn't exists in scene or not yet initialized!");
		}
	}

	public static void Method00368(UnityAction callback411)
	{
		Method04075().Method04067(callback411);
	}

	public static void Method03193()
	{
		if (Method01031() != null)
		{
			Method01031().Method04065();
		}
	}

	private void Method04067(UnityAction callback412)
	{
		if (flag437)
		{
			Debug.LogWarning("[ACTk] Obscured Cheating Detector: already running!", this);
			return;
		}
		if (!base.enabled)
		{
			Debug.LogWarning("[ACTk] Obscured Cheating Detector: disabled but StartDetection still called from somewhere (see stack trace for this message)!", this);
			return;
		}
		if (callback412 != null && detectionEventHasListener)
		{
			Debug.LogWarning("[ACTk] Obscured Cheating Detector: has properly configured Detection Event in the inspector, but still get started with Action callback. Both Action and Detection Event will be called on detection. Are you sure you wish to do this?", this);
		}
		if (callback412 == null && !detectionEventHasListener)
		{
			Debug.LogWarning("[ACTk] Obscured Cheating Detector: was started without any callbacks. Please configure Detection Event in the inspector, or pass the callback Action to the StartDetection method.", this);
			base.enabled = false;
		}
		else
		{
			callback168 = callback412;
			flag438 = true;
			flag437 = true;
		}
	}

	private void OnLevelWasLoaded()
	{
		Method04064();
	}

	protected virtual void Method04068()
	{
		if (callback168 != null || detectionEventHasListener)
		{
			flag437 = false;
		}
	}

	protected virtual void Method04069()
	{
		if (flag438)
		{
			callback168 = null;
			flag438 = false;
			flag437 = true;
		}
	}

	private MonoBehaviour199()
	{
	}

	protected override void Method04070()
	{
		Method04067(null);
	}

	internal static bool Method04071()
	{
		return (object)Method01031() != null && Method01031().flag437;
	}

	public static MonoBehaviour199 Method01031()
	{
		return monoBehaviour199_1;
	}

	private static void Method04072(MonoBehaviour199 monoBehaviour199_2)
	{
		monoBehaviour199_1 = monoBehaviour199_2;
	}

	private void Awake()
	{
		number393++;
		if (Method00385(Method01031(), "Obscured Cheating Detector"))
		{
			Method04072(this);
		}
	}

	protected override void Method04073()
	{
		if (callback168 != null || detectionEventHasListener)
		{
			flag437 = true;
		}
	}

	[SpecialName]
	private static MonoBehaviour199 Method04074()
	{
		if (Method01031() != null)
		{
			return Method01037();
		}
		if (MonoBehaviour312.gameObject114 == null)
		{
			MonoBehaviour312.gameObject114 = new GameObject(" ");
		}
		Method04072(MonoBehaviour312.gameObject114.AddComponent<MonoBehaviour199>());
		return Method01037();
	}

	private static MonoBehaviour199 Method04075()
	{
		if (Method01031() != null)
		{
			return Method01031();
		}
		if (MonoBehaviour312.gameObject114 == null)
		{
			MonoBehaviour312.gameObject114 = new GameObject("Anti-Cheat Toolkit Detectors");
		}
		Method04072(MonoBehaviour312.gameObject114.AddComponent<MonoBehaviour199>());
		return Method01031();
	}
}
