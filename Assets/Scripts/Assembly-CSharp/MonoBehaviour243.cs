using UnityEngine;

[ExecuteInEditMode]
public class MonoBehaviour243 : MonoBehaviour
{
	public float number480 = 1f;

	public float number481 = 1f;

	private MonoBehaviour301 monoBehaviour301_12;

	private void Method00930()
	{
		monoBehaviour301_12 = GetComponent<MonoBehaviour301>();
		Method00316();
	}

	private void Method01209()
	{
		monoBehaviour301_12 = GetComponent<MonoBehaviour301>();
		Method00310();
	}

	private void OnEnable()
	{
		monoBehaviour301_12 = GetComponent<MonoBehaviour301>();
		LateUpdate();
	}

	private void LateUpdate()
	{
		if (monoBehaviour301_12 != null)
		{
			monoBehaviour301_12.Method03192(Mathf.RoundToInt(number480));
			monoBehaviour301_12.Method05119(Mathf.RoundToInt(number481));
		}
	}

	private void Method00931()
	{
		monoBehaviour301_12 = GetComponent<MonoBehaviour301>();
		Method00316();
	}

	private void Method00316()
	{
		if (monoBehaviour301_12 != null)
		{
			monoBehaviour301_12.Method03192(Mathf.RoundToInt(number480));
			monoBehaviour301_12.Method05119(Mathf.RoundToInt(number481));
		}
	}

	private void Method00585()
	{
		monoBehaviour301_12 = GetComponent<MonoBehaviour301>();
		LateUpdate();
	}

	private void Method00310()
	{
		if (monoBehaviour301_12 != null)
		{
			monoBehaviour301_12.Method03192(Mathf.RoundToInt(number480));
			monoBehaviour301_12.Method05119(Mathf.RoundToInt(number481));
		}
	}
}
