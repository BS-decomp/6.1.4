using UnityEngine;

[ExecuteInEditMode]
public class MonoBehaviour281 : MonoBehaviour
{
	[Range(0f, 1f)]
	public float number586 = 1f;

	private MonoBehaviour301 monoBehaviour301_14;

	private MonoBehaviour416 monoBehaviour416_20;

	private void OnEnable()
	{
		monoBehaviour301_14 = GetComponent<MonoBehaviour301>();
		monoBehaviour416_20 = GetComponent<MonoBehaviour416>();
		LateUpdate();
	}

	private void Method01877()
	{
		if (monoBehaviour301_14 != null)
		{
			monoBehaviour301_14.Method00912(number586);
		}
		if (monoBehaviour416_20 != null)
		{
			monoBehaviour416_20.Method00912(number586);
		}
	}

	private void Method01878()
	{
		if (monoBehaviour301_14 != null)
		{
			monoBehaviour301_14.Method00912(number586);
		}
		if (monoBehaviour416_20 != null)
		{
			monoBehaviour416_20.Method00912(number586);
		}
	}

	private void Method00585()
	{
		monoBehaviour301_14 = GetComponent<MonoBehaviour301>();
		monoBehaviour416_20 = GetComponent<MonoBehaviour416>();
		Method01878();
	}

	private void Method00316()
	{
		if (monoBehaviour301_14 != null)
		{
			monoBehaviour301_14.Method00912(number586);
		}
		if (monoBehaviour416_20 != null)
		{
			monoBehaviour416_20.Method00912(number586);
		}
	}

	private void Method00310()
	{
		if (monoBehaviour301_14 != null)
		{
			monoBehaviour301_14.Method00912(number586);
		}
		if (monoBehaviour416_20 != null)
		{
			monoBehaviour416_20.Method00912(number586);
		}
	}

	private void Method00930()
	{
		monoBehaviour301_14 = GetComponent<MonoBehaviour301>();
		monoBehaviour416_20 = GetComponent<MonoBehaviour416>();
		Method01877();
	}

	private void LateUpdate()
	{
		if (monoBehaviour301_14 != null)
		{
			monoBehaviour301_14.Method00912(number586);
		}
		if (monoBehaviour416_20 != null)
		{
			monoBehaviour416_20.Method00912(number586);
		}
	}
}
