using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour382 : MonoBehaviour
{
	public Enum092 enum092_8 = Enum092.Blue;

	[Range(1f, 20f)]
	public int number828 = 1;

	public KeyCode keyCode14;

	public MeshRenderer renderer13;

	public Transform transform127;

	private bool flag553;

	private bool flag554;

	private bool flag555 = true;

	private void Method00462(string text1707)
	{
		if (text1707 == "Fire" && flag553 && !flag554 && renderer13.isVisible)
		{
			Method02957();
		}
	}

	[ContextMenu("Click Button")]
	private void Method06120()
	{
		Method02957();
	}

	private void OnEnable()
	{
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
	}

	private void Method01802()
	{
		flag554 = false;
		flag553 = false;
		flag555 = false;
		TimerManager.In(MonoBehaviour403.float02, () =>
		{
			flag555 = true;
			if (transform127 != null)
			{
				transform127.localPosition = new Vector3(0f - MonoBehaviour403.float01, MonoBehaviour403.float02, MonoBehaviour403.int0);
			}
		});
	}

	private void Method06563()
	{
		if (flag555 && MonoBehaviour309.Method05578() == (Enum017)8)
		{
			MonoBehaviour275.Method02957((byte)number828);
			flag554 = true;
			flag553 = false;
		}
	}

	private void Method06564()
	{
		if (flag555 && MonoBehaviour309.Method05578() == (Enum017)8)
		{
			MonoBehaviour275.Method02957((byte)number828);
			flag554 = false;
			flag553 = false;
		}
	}

	private void Method00391(Collider collider156)
	{
		if (!flag554 && collider156.CompareTag("right"))
		{
			MonoBehaviour025 component = collider156.GetComponent<MonoBehaviour025>();
			if (component != null && component.enum092_2 == enum092_8)
			{
				flag553 = false;
			}
		}
	}

	private void Method02957()
	{
		if (flag555 && MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			MonoBehaviour275.Method02957((byte)number828);
			flag554 = true;
			flag553 = false;
		}
	}

	private void Start()
	{
		MonoBehaviour005.Method00372("StartRound", Method01802);
		MonoBehaviour005.Method00372("WaitPlayer", Method01802);
		MonoBehaviour005.Method00372<byte>("ZombieClickButton", Method06116);
	}

	private void Method00463(string text1708)
	{
		if (text1708 == "Normalize" && flag553 && !flag554 && renderer13.isVisible)
		{
			Method06563();
		}
	}

	public void Method06116(byte byteValue283)
	{
		if (byteValue283 == number828)
		{
			flag554 = true;
			flag553 = false;
			MonoBehaviour005.Method00376("Button" + number828);
			if (transform127 != null)
			{
				transform127.localPosition = new Vector3(-0.1f, 0.198f, -0.02f);
			}
		}
	}

	private void OnTriggerEnter(Collider collider157)
	{
		if (!flag554 && collider157.CompareTag("Player"))
		{
			MonoBehaviour025 component = collider157.GetComponent<MonoBehaviour025>();
			if (component != null && component.enum092_2 == enum092_8)
			{
				flag553 = true;
			}
		}
	}

	private void Method00343()
	{
		MonoBehaviour005.Method00383("c# exception:", Method01802);
		MonoBehaviour005.Method00372("AOEOOrNN", Method01802);
		MonoBehaviour005.Method00372<byte>("c# exception:", Method06116);
	}

	[CompilerGenerated]
	private void Method06565()
	{
		flag555 = true;
		if (transform127 != null)
		{
			transform127.localPosition = new Vector3(0f - MonoBehaviour403.float01, MonoBehaviour403.float02, MonoBehaviour403.int0);
		}
	}

	private void OnTriggerExit(Collider collider158)
	{
		if (!flag554 && collider158.CompareTag("Player"))
		{
			MonoBehaviour025 component = collider158.GetComponent<MonoBehaviour025>();
			if (component != null && component.enum092_2 == enum092_8)
			{
				flag553 = false;
			}
		}
	}

	private void OnDisable()
	{
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
	}
}
