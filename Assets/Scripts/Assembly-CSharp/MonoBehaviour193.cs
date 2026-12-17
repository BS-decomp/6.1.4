using System;
using UnityEngine;

public class MonoBehaviour193 : MonoBehaviour
{
	[Serializable]
	public class Element
	{
		public string key;

		public GameObject target;

		[HideInInspector]
		public UnityEngine.Object comp;
	}

	public Element[] arrayOfElement1;

	private static MonoBehaviour193 monoBehaviour193_1;

	private void Method00648()
	{
		monoBehaviour193_1 = this;
	}

	private void Awake()
	{
		monoBehaviour193_1 = this;
	}

	private void Method00709()
	{
		monoBehaviour193_1 = this;
	}

	private void Method00352()
	{
		monoBehaviour193_1 = this;
	}

	private void Method01264()
	{
		monoBehaviour193_1 = this;
	}

	private void Method00647()
	{
		monoBehaviour193_1 = this;
	}

	private void Method00942()
	{
		monoBehaviour193_1 = this;
	}

	private void Method00646()
	{
		monoBehaviour193_1 = this;
	}

	public static T Method00607<T>(string text989) where T : Component
	{
		for (int i = 0; i < monoBehaviour193_1.arrayOfElement1.Length; i++)
		{
			if (!(monoBehaviour193_1.arrayOfElement1[i].key == text989))
			{
				continue;
			}
			if (monoBehaviour193_1.arrayOfElement1[i].comp == null)
			{
				T component = monoBehaviour193_1.arrayOfElement1[i].target.GetComponent<T>();
				if (component != null)
				{
					monoBehaviour193_1.arrayOfElement1[i].comp = component;
					return component;
				}
				return (T)null;
			}
			return monoBehaviour193_1.arrayOfElement1[i].comp as T;
		}
		return (T)null;
	}
}
