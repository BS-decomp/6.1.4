using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("NGUI/UI/Localize")]
[RequireComponent(typeof(MonoBehaviour301))]
[ExecuteInEditMode]
public class MonoBehaviour015 : MonoBehaviour
{
	public string text21;

	public string text22;

	private MonoBehaviour419 monoBehaviour419_23;

	private bool flag28;

	public string TextProp4
	{
		set
		{
			Method00577(value);
		}
	}

	[SpecialName]
	public void Method00584(string text452)
	{
		if (!string.IsNullOrEmpty(text452))
		{
			if (monoBehaviour419_23 == null)
			{
				monoBehaviour419_23 = GetComponent<MonoBehaviour419>();
			}
			monoBehaviour419_23.Method03820(text452);
		}
	}

	private void Method00585()
	{
		Class214.delegate046_1 = (Class214.Delegate046)Delegate.Combine(Class214.delegate046_1, new Class214.Delegate046(Method00587));
		if (flag28)
		{
			Method00587();
		}
	}

	private void Method00586()
	{
		Class214.delegate046_1 = (Class214.Delegate046)Delegate.Remove(Class214.delegate046_1, new Class214.Delegate046(Method00587));
	}

	private void Method00587()
	{
		if (string.IsNullOrEmpty(text21))
		{
			MonoBehaviour419 component = GetComponent<MonoBehaviour419>();
			if (component != null)
			{
				text21 = component.Method03808();
			}
		}
		if (!string.IsNullOrEmpty(text21))
		{
			Method00577(Class214.Method00607(text21) + text22);
		}
	}

	private void OnEnable()
	{
		Class214.delegate046_1 = (Class214.Delegate046)Delegate.Combine(Class214.delegate046_1, new Class214.Delegate046(Method00587));
		if (flag28)
		{
			Method00587();
		}
	}

	private void OnDisable()
	{
		Class214.delegate046_1 = (Class214.Delegate046)Delegate.Remove(Class214.delegate046_1, new Class214.Delegate046(Method00587));
	}

	[SpecialName]
	public void Method00207(string text453)
	{
		if (!string.IsNullOrEmpty(text453))
		{
			if (monoBehaviour419_23 == null)
			{
				monoBehaviour419_23 = GetComponent<MonoBehaviour419>();
			}
			monoBehaviour419_23.Method03820(text453);
		}
	}

	public void Method00577(string text454)
	{
		if (!string.IsNullOrEmpty(text454))
		{
			if (monoBehaviour419_23 == null)
			{
				monoBehaviour419_23 = GetComponent<MonoBehaviour419>();
			}
			monoBehaviour419_23.Method03820(text454);
		}
	}

	private void Method00392()
	{
		flag28 = false;
		Method00587();
	}

	private void Start()
	{
		flag28 = true;
		Method00587();
	}

	[SpecialName]
	public void Method00572(string text455)
	{
		if (!string.IsNullOrEmpty(text455))
		{
			if (monoBehaviour419_23 == null)
			{
				monoBehaviour419_23 = GetComponent<MonoBehaviour419>();
			}
			monoBehaviour419_23.Method03820(text455);
		}
	}
}
