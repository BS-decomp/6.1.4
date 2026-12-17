using System;
using UnityEngine;
using UnityEngine.Events;

public class MonoBehaviour208 : MonoBehaviour
{
	public UnityEvent value37;

	private GameObject gameObject90;

	private void Start()
	{
		gameObject90 = base.gameObject;
	}

	private void OnDisable()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	private void Method00888()
	{
		gameObject90 = base.gameObject;
	}

	private void Method00727()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method04166));
	}

	private void Method04166(GameObject gameObject280)
	{
		if (!(gameObject280 != gameObject90) && value37 != null)
		{
			value37.Invoke();
		}
	}

	private void OnEnable()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	private void Method00392()
	{
		gameObject90 = base.gameObject;
	}

	private void Method01224()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	private void Method00724()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method04166));
	}

	private void Method00399()
	{
		gameObject90 = base.gameObject;
	}

	private void Method00728(GameObject gameObject281)
	{
		if (!(gameObject281 != gameObject90) && value37 != null)
		{
			value37.Invoke();
		}
	}
}
