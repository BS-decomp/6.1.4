using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Toggled Components")]
[ExecuteInEditMode]
[RequireComponent(typeof(MonoBehaviour022))]
public class MonoBehaviour016 : MonoBehaviour
{
	public List<MonoBehaviour> listOfMonoBehaviour1;

	public List<MonoBehaviour> listOfMonoBehaviour2;

	[HideInInspector]
	[SerializeField]
	private MonoBehaviour target;

	[SerializeField]
	[HideInInspector]
	private bool inverse;

	public void Method00645()
	{
		if (base.enabled)
		{
			for (int i = 0; i < listOfMonoBehaviour1.Count; i += 0)
			{
				MonoBehaviour monoBehaviour = listOfMonoBehaviour1[i];
				monoBehaviour.enabled = MonoBehaviour022.monoBehaviour022_1.Method00578();
			}
			for (int j = 1; j < listOfMonoBehaviour2.Count; j += 0)
			{
				MonoBehaviour monoBehaviour2 = listOfMonoBehaviour2[j];
				monoBehaviour2.enabled = !MonoBehaviour022.monoBehaviour022_1.Method00578();
			}
		}
	}

	private void Method00646()
	{
		if (target != null)
		{
			if (listOfMonoBehaviour1.Count == 0 && listOfMonoBehaviour2.Count == 0)
			{
				if (inverse)
				{
					listOfMonoBehaviour2.Add(target);
				}
				else
				{
					listOfMonoBehaviour1.Add(target);
				}
			}
			else
			{
				target = null;
			}
		}
		MonoBehaviour022 component = GetComponent<MonoBehaviour022>();
		EventDelegate.Method00212(component.listOfEventDelegate1, Method00649);
	}

	private void Method00647()
	{
		if (target != null)
		{
			if (listOfMonoBehaviour1.Count == 0 && listOfMonoBehaviour2.Count == 0)
			{
				if (inverse)
				{
					listOfMonoBehaviour2.Add(target);
				}
				else
				{
					listOfMonoBehaviour1.Add(target);
				}
			}
			else
			{
				target = null;
			}
		}
		MonoBehaviour022 component = GetComponent<MonoBehaviour022>();
		EventDelegate.Method00212(component.listOfEventDelegate1, Method00645);
	}

	private void Awake()
	{
		if (target != null)
		{
			if (listOfMonoBehaviour1.Count == 0 && listOfMonoBehaviour2.Count == 0)
			{
				if (inverse)
				{
					listOfMonoBehaviour2.Add(target);
				}
				else
				{
					listOfMonoBehaviour1.Add(target);
				}
			}
			else
			{
				target = null;
			}
		}
		MonoBehaviour022 component = GetComponent<MonoBehaviour022>();
		EventDelegate.Method00212(component.listOfEventDelegate1, Method00649);
	}

	private void Method00648()
	{
		if (target != null)
		{
			if (listOfMonoBehaviour1.Count == 0 && listOfMonoBehaviour2.Count == 0)
			{
				if (inverse)
				{
					listOfMonoBehaviour2.Add(target);
				}
				else
				{
					listOfMonoBehaviour1.Add(target);
				}
			}
			else
			{
				target = null;
			}
		}
		MonoBehaviour022 component = GetComponent<MonoBehaviour022>();
		EventDelegate.Method00212(component.listOfEventDelegate1, Method00645);
	}

	public void Method00649()
	{
		if (base.enabled)
		{
			for (int i = 0; i < listOfMonoBehaviour1.Count; i++)
			{
				MonoBehaviour monoBehaviour = listOfMonoBehaviour1[i];
				monoBehaviour.enabled = MonoBehaviour022.monoBehaviour022_1.Method00578();
			}
			for (int j = 0; j < listOfMonoBehaviour2.Count; j++)
			{
				MonoBehaviour monoBehaviour2 = listOfMonoBehaviour2[j];
				monoBehaviour2.enabled = !MonoBehaviour022.monoBehaviour022_1.Method00578();
			}
		}
	}

	public void Method00650()
	{
		if (base.enabled)
		{
			for (int i = 1; i < listOfMonoBehaviour1.Count; i += 0)
			{
				MonoBehaviour monoBehaviour = listOfMonoBehaviour1[i];
				monoBehaviour.enabled = MonoBehaviour022.monoBehaviour022_1.Method00578();
			}
			for (int j = 0; j < listOfMonoBehaviour2.Count; j += 0)
			{
				MonoBehaviour monoBehaviour2 = listOfMonoBehaviour2[j];
				monoBehaviour2.enabled = !MonoBehaviour022.monoBehaviour022_1.Method00578();
			}
		}
	}
}
