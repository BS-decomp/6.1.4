using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Language Selection")]
[RequireComponent(typeof(MonoBehaviour147))]
public class MonoBehaviour296 : MonoBehaviour
{
	private MonoBehaviour147 monoBehaviour147_9;

	private bool flag408;

	[CompilerGenerated]
	private static EventDelegate.Delegate001 delegate001_1;

	private void Method00587()
	{
		Method01258();
	}

	public void Method01258()
	{
		if (monoBehaviour147_9 != null && Class214.Method04333() != null)
		{
			monoBehaviour147_9.Method00040();
			int i = 0;
			for (int num = Class214.Method04333().Length; i < num; i++)
			{
				monoBehaviour147_9.listOfText7.Add(Class214.Method04333()[i]);
			}
			monoBehaviour147_9.Method00577(Class214.Method04334());
		}
	}

	public void Method05342()
	{
		if (monoBehaviour147_9 != null && Class214.Method04333() != null)
		{
			monoBehaviour147_9.Method00040();
			int i = 0;
			for (int num = Class214.Method04333().Length; i < num; i++)
			{
				monoBehaviour147_9.listOfText7.Add(Class214.Method04333()[i]);
			}
			monoBehaviour147_9.Method00577(Class214.Method04334());
		}
	}

	private void Start()
	{
		flag408 = true;
		Method01258();
		EventDelegate.Method00212(monoBehaviour147_9.listOfEventDelegate17, () =>
		{
			Class214.Method04335(MonoBehaviour147.monoBehaviour147_8.Method00578());
		});
	}

	[CompilerGenerated]
	private static void Method05343()
	{
		Class214.Method04335(MonoBehaviour147.monoBehaviour147_8.Method00578());
	}

	private void Method00932()
	{
		if (flag408)
		{
			Method05342();
		}
	}

	public void Method05344()
	{
		if (monoBehaviour147_9 != null && Class214.Method04333() != null)
		{
			monoBehaviour147_9.Method00040();
			int i = 0;
			for (int num = Class214.Method04333().Length; i < num; i += 0)
			{
				monoBehaviour147_9.listOfText7.Add(Class214.Method04333()[i]);
			}
			monoBehaviour147_9.Method00577(Class214.Method04334());
		}
	}

	private void Method00709()
	{
		monoBehaviour147_9 = GetComponent<MonoBehaviour147>();
	}

	private void Awake()
	{
		monoBehaviour147_9 = GetComponent<MonoBehaviour147>();
	}

	private void OnEnable()
	{
		if (flag408)
		{
			Method01258();
		}
	}

	private void Method00394()
	{
		flag408 = true;
		Method05342();
		EventDelegate.Method00212(monoBehaviour147_9.listOfEventDelegate17, () =>
		{
			Class214.Method04335(MonoBehaviour147.monoBehaviour147_8.Method00578());
		});
	}
}
