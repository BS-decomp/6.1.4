using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Toggled Objects")]
public class MonoBehaviour126 : MonoBehaviour
{
	public List<GameObject> listOfGameObject4;

	public List<GameObject> listOfGameObject5;

	[SerializeField]
	[HideInInspector]
	private GameObject target;

	[HideInInspector]
	[SerializeField]
	private bool inverse;

	private void Method00210(GameObject gameObject210, bool flag860)
	{
		if (gameObject210 != null)
		{
			Class147.Method01023(gameObject210, flag860);
		}
	}

	private void Method00942()
	{
		if (target != null)
		{
			if (listOfGameObject4.Count == 0 && listOfGameObject5.Count == 0)
			{
				if (inverse)
				{
					listOfGameObject5.Add(target);
				}
				else
				{
					listOfGameObject4.Add(target);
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
			if (listOfGameObject4.Count == 0 && listOfGameObject5.Count == 0)
			{
				if (inverse)
				{
					listOfGameObject5.Add(target);
				}
				else
				{
					listOfGameObject4.Add(target);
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

	private void Method00217(GameObject gameObject211, bool flag861)
	{
		if (gameObject211 != null)
		{
			Class147.Method01023(gameObject211, flag861);
		}
	}

	private void Method00219(GameObject gameObject212, bool flag862)
	{
		if (gameObject212 != null)
		{
			Class147.Method01023(gameObject212, flag862);
		}
	}

	private void Method00646()
	{
		if (target != null)
		{
			if (listOfGameObject4.Count == 0 && listOfGameObject5.Count == 0)
			{
				if (inverse)
				{
					listOfGameObject5.Add(target);
				}
				else
				{
					listOfGameObject4.Add(target);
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

	private void Method00709()
	{
		if (target != null)
		{
			if (listOfGameObject4.Count == 0 && listOfGameObject5.Count == 0)
			{
				if (inverse)
				{
					listOfGameObject5.Add(target);
				}
				else
				{
					listOfGameObject4.Add(target);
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

	private void Method00900(GameObject gameObject213, bool flag863)
	{
		if (gameObject213 != null)
		{
			Class147.Method01023(gameObject213, flag863);
		}
	}

	private void Awake()
	{
		if (target != null)
		{
			if (listOfGameObject4.Count == 0 && listOfGameObject5.Count == 0)
			{
				if (inverse)
				{
					listOfGameObject5.Add(target);
				}
				else
				{
					listOfGameObject4.Add(target);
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

	public void Method00649()
	{
		bool flag = MonoBehaviour022.monoBehaviour022_1.Method00578();
		if (base.enabled)
		{
			for (int i = 0; i < listOfGameObject4.Count; i++)
			{
				Method00210(listOfGameObject4[i], flag);
			}
			for (int j = 0; j < listOfGameObject5.Count; j++)
			{
				Method00210(listOfGameObject5[j], !flag);
			}
		}
	}
}
