using UnityEngine;
using UnityEngine.Events;

public class MonoBehaviour021 : MonoBehaviour
{
	public UnityEvent value8;

	public UnityEvent value9;

	public UnityEvent value10;

	public UnityEvent value11;

	private void OnBecameVisible()
	{
		if (value10 != null)
		{
			value10.Invoke();
		}
	}

	private void Method00714()
	{
		if (value10 != null)
		{
			value10.Invoke();
		}
	}

	private void Method00715()
	{
		if (value10 != null)
		{
			value10.Invoke();
		}
	}

	private void OnBecameInvisible()
	{
		if (value11 != null)
		{
			value11.Invoke();
		}
	}

	private void Method00716()
	{
		if (value9 != null)
		{
			value9.Invoke();
		}
	}

	private void Method00717()
	{
		if (value10 != null)
		{
			value10.Invoke();
		}
	}

	private void Method00718()
	{
		if (value9 != null)
		{
			value9.Invoke();
		}
	}

	private void Method00719()
	{
		if (value11 != null)
		{
			value11.Invoke();
		}
	}

	private void Method00720()
	{
		if (value11 != null)
		{
			value11.Invoke();
		}
	}

	private void OnDisable()
	{
		if (value9 != null)
		{
			value9.Invoke();
		}
	}

	private void OnEnable()
	{
		if (value8 != null)
		{
			value8.Invoke();
		}
	}
}
