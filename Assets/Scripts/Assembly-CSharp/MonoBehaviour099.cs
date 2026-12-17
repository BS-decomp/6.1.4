using System;
using UnityEngine;

public class MonoBehaviour099 : MonoBehaviour
{
	public enum Enum026
	{
		Purchase = 0,
		Consume = 1
	}

	public Enum026 enum026_1;

	public string text72;

	public MonoBehaviour419 monoBehaviour419_79;

	private GameObject gameObject43;

	private void Method00392()
	{
		monoBehaviour419_79.Method03820(MonoBehaviour332.Method05611(text72));
		gameObject43 = base.gameObject;
	}

	private void Start()
	{
		monoBehaviour419_79.Method03820(MonoBehaviour332.Method05611(text72));
		gameObject43 = base.gameObject;
	}

	private void Method00716()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	private void Method02561(GameObject gameObject184)
	{
		if (!(gameObject184 != gameObject43))
		{
			if (!MonoBehaviour047.flag119)
			{
				MonoBehaviour067.Method00549(Class214.Method00607("2"));
			}
			else if (enum026_1 == Enum026.Purchase)
			{
				MonoBehaviour332.Method05887(text72);
			}
			else
			{
				MonoBehaviour332.Method05901(text72);
			}
		}
	}

	private void OnEnable()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	private void OnDisable()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	private void Method00728(GameObject gameObject185)
	{
		if (!(gameObject185 != gameObject43))
		{
			if (!MonoBehaviour047.flag119)
			{
				MonoBehaviour067.Method00549(Class214.Method00607("Connection account"));
			}
			else if (enum026_1 == Enum026.Purchase)
			{
				MonoBehaviour332.Method05905(text72);
			}
			else
			{
				MonoBehaviour332.Method05901(text72);
			}
		}
	}

	private void Method00727()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	private void Method00343()
	{
		monoBehaviour419_79.Method03820(MonoBehaviour332.Method05611(text72));
		gameObject43 = base.gameObject;
	}

	private void Method00932()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}
}
