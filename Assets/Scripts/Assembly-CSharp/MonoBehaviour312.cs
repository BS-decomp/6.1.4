using UnityEngine;
using UnityEngine.Events;

[AddComponentMenu("")]
public abstract class MonoBehaviour312 : MonoBehaviour
{
	protected const string text206 = "Anti-Cheat Toolkit Detectors";

	protected const string text207 = "Code Stage/Anti-Cheat Toolkit/";

	protected const string text208 = "GameObject/Create Other/Code Stage/Anti-Cheat Toolkit/";

	protected static GameObject gameObject114;

	[Tooltip("Automatically start detector. Detection Event will be called on detection.")]
	public bool flag434 = true;

	[Tooltip("Detector will survive new level (scene) load if checked.")]
	public bool flag435 = true;

	[Tooltip("Automatically dispose Detector after firing callback.")]
	public bool flag436 = true;

	[SerializeField]
	protected UnityEvent detectionEvent;

	protected UnityAction callback168;

	[SerializeField]
	protected bool detectionEventHasListener;

	protected bool flag437;

	protected bool flag438;

	private void Start()
	{
		if (gameObject114 == null && base.gameObject.name == "Anti-Cheat Toolkit Detectors")
		{
			gameObject114 = base.gameObject;
		}
		if (flag434 && !flag438)
		{
			Method04070();
		}
	}

	private void OnEnable()
	{
		if (flag438 && (detectionEventHasListener || callback168 != null || Method05591()))
		{
			Method04073();
		}
	}

	private void OnDisable()
	{
		if (flag438)
		{
			Method04062();
		}
	}

	private void OnApplicationQuit()
	{
		Method04065();
	}

	protected virtual void OnDestroy()
	{
		Method04061();
		if (base.transform.childCount == 0 && GetComponentsInChildren<Component>().Length <= 2)
		{
			Object.Destroy(base.gameObject);
		}
		else if (base.name == "Anti-Cheat Toolkit Detectors" && GetComponentsInChildren<MonoBehaviour312>().Length <= 1)
		{
			Object.Destroy(base.gameObject);
		}
	}

	protected virtual bool Method00385(MonoBehaviour312 monoBehaviour312_1, string text1488)
	{
		if (monoBehaviour312_1 != null && monoBehaviour312_1 != this && monoBehaviour312_1.flag435)
		{
			Debug.LogWarning("[ACTk] " + base.name + ": self-destroying, other instance already exists & only one instance allowed!", base.gameObject);
			Object.Destroy(this);
			return false;
		}
		Object.DontDestroyOnLoad(base.gameObject);
		return true;
	}

	protected virtual void Method04065()
	{
		Object.Destroy(this);
	}

	protected virtual bool Method05591()
	{
		return false;
	}

	internal virtual void Method05592()
	{
		if (callback168 != null)
		{
			callback168();
		}
		if (detectionEventHasListener)
		{
			detectionEvent.Invoke();
		}
		if (flag436)
		{
			Method04065();
		}
		else
		{
			Method04061();
		}
	}

	protected abstract void Method04070();

	protected abstract void Method04061();

	protected abstract void Method04062();

	protected abstract void Method04073();
}
