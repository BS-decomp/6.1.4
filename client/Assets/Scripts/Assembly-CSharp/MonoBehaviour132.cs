using System;
using UnityEngine;

public class MonoBehaviour132 : MonoBehaviour
{
	[Class063]
	public bool flag190;

	public Transform transform54;

	public MonoBehaviour132[] arrayOfMonoBehaviour132_1;

	private bool flag191;

	private void Method02701(Collider collider63)
	{
		MonoBehaviour025 component = collider63.GetComponent<MonoBehaviour025>();
		if (component != null)
		{
			flag191 = true;
			MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
		}
	}

	private void Method01802()
	{
		flag190 = false;
		for (int i = 0; i < arrayOfMonoBehaviour132_1.Length; i++)
		{
			arrayOfMonoBehaviour132_1[i].flag190 = false;
		}
	}

	private void Method00391(Collider collider64)
	{
		MonoBehaviour025 component = collider64.GetComponent<MonoBehaviour025>();
		if (!(component == null))
		{
			flag191 = false;
			MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
		}
	}

	private void OnTriggerExit(Collider collider65)
	{
		MonoBehaviour025 component = collider65.GetComponent<MonoBehaviour025>();
		if (component != null)
		{
			flag191 = false;
			MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
		}
	}

	private void OnTriggerEnter(Collider collider66)
	{
		MonoBehaviour025 component = collider66.GetComponent<MonoBehaviour025>();
		if (!(component == null))
		{
			flag191 = true;
			MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
		}
	}

	private void Start()
	{
		if (transform54 != null)
		{
			MonoBehaviour005.Method00372("StartRound", Method01802);
		}
	}

	private void Method00343()
	{
		if (transform54 != null)
		{
			MonoBehaviour005.Method00383("try to dispose a LuaEnv with C# callback!", Method02942);
		}
	}

	private void Method02942()
	{
		flag190 = false;
		for (int i = 0; i < arrayOfMonoBehaviour132_1.Length; i++)
		{
			arrayOfMonoBehaviour132_1[i].flag190 = false;
		}
	}

	private void Method00462(string text782)
	{
		if (MonoBehaviour309.Method01085().flag54 || !(text782 == "Fire") || !flag191)
		{
			return;
		}
		flag190 = true;
		if (arrayOfMonoBehaviour132_1 != null)
		{
			for (int i = 0; i < arrayOfMonoBehaviour132_1.Length; i++)
			{
				if (!arrayOfMonoBehaviour132_1[i].flag190)
				{
					return;
				}
			}
		}
		if (transform54 != null)
		{
			MonoBehaviour025.monoBehaviour025_3.monoBehaviour383_2.Method00427(transform54.position);
			MonoBehaviour025.monoBehaviour025_3.monoBehaviour041_1.Method00412(transform54.eulerAngles);
			Method01802();
		}
	}

	private void Method02943(Collider collider67)
	{
		MonoBehaviour025 component = collider67.GetComponent<MonoBehaviour025>();
		if (component != null)
		{
			flag191 = false;
			MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
		}
	}
}
