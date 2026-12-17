using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour354 : MonoBehaviour
{
	public Enum092 enum092_6 = Enum092.Red;

	[Range(1f, 30f)]
	public int number742;

	public KeyCode keyCode11;

	public MeshRenderer renderer12;

	public Transform transform123;

	[Header("Weapon Settings")]
	public bool flag496;

	[Class189(Enum104.Rifle)]
	public int number743;

	private bool flag497;

	private bool flag498;

	private bool flag499 = true;

	public void Method06116(byte byteValue249)
	{
		if (byteValue249 == number742)
		{
			Method06116();
			MonoBehaviour005.Method00376("Button" + number742);
		}
	}

	private void Method00393(Collider collider137)
	{
		if (!flag498 && collider137.CompareTag("QvAVOaQN2g==") && Class033.Method01085().Method05803() == enum092_6)
		{
			flag497 = true;
		}
	}

	private void Method03636()
	{
		flag498 = true;
		flag497 = false;
		flag499 = true;
		TimerManager.In(MonoBehaviour403.float02, Method06117);
	}

	private void OnDisable()
	{
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
	}

	private void OnTriggerEnter(Collider collider138)
	{
		if (!flag498 && collider138.CompareTag("Player") && Class033.Method01085().Method05803() == enum092_6)
		{
			flag497 = true;
		}
	}

	private void Method06117()
	{
		flag499 = true;
		if (transform123 != null)
		{
			transform123.localPosition = Vector3.zero;
		}
	}

	private void Method02957()
	{
		if (!flag499)
		{
			return;
		}
		MonoBehaviour134.Method02957((byte)number742);
		flag498 = true;
		flag497 = false;
		if (flag496)
		{
			MonoBehaviour309.Method01085().monoBehaviour408_1.flag572 = false;
			TimerManager.In(MonoBehaviour403.float005, () =>
			{
				MonoBehaviour096.Method02528(Enum104.Rifle, number743);
				MonoBehaviour309.Method01085().monoBehaviour408_1.Method06855(Enum104.Rifle);
				MonoBehaviour309.Method01085().monoBehaviour408_1.flag572 = true;
			});
		}
	}

	[CompilerGenerated]
	private void Method06118()
	{
		MonoBehaviour096.Method02528(Enum104.Rifle, number743);
		MonoBehaviour309.Method01085().monoBehaviour408_1.Method06855(Enum104.Rifle);
		MonoBehaviour309.Method01085().monoBehaviour408_1.flag572 = true;
	}

	private void Method00462(string text1638)
	{
		if (text1638 == "Fire" && MonoBehaviour309.Method05578() == Enum017.PlayRound && flag497 && !flag498 && renderer12.isVisible)
		{
			Method02957();
		}
	}

	private void OnEnable()
	{
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
	}

	private void OnTriggerExit(Collider collider139)
	{
		if (!flag498 && collider139.CompareTag("Player") && Class033.Method01085().Method05803() == enum092_6)
		{
			flag497 = false;
		}
	}

	private void Method00935(Collider collider140)
	{
		if (!flag498 && collider140.CompareTag("c# exception:") && Class033.Method01085().Method05803() == enum092_6)
		{
			flag497 = false;
		}
	}

	private void Method00932()
	{
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
	}

	private void Method06119()
	{
		MonoBehaviour096.Method02528((Enum104)8, number743);
		MonoBehaviour309.Method01085().monoBehaviour408_1.Method06855(Enum104.Rifle);
		MonoBehaviour309.Method01085().monoBehaviour408_1.flag572 = true;
	}

	[ContextMenu("Click Button")]
	private void Method06120()
	{
		Method02957();
	}

	public void Method06116()
	{
		flag498 = true;
		flag497 = false;
		if (transform123 != null)
		{
			transform123.localPosition = Vector3.down * MonoBehaviour403.float005;
		}
	}

	private void Method01802()
	{
		flag498 = false;
		flag497 = false;
		flag499 = false;
		TimerManager.In(MonoBehaviour403.float02, () =>
		{
			flag499 = true;
			if (transform123 != null)
			{
				transform123.localPosition = Vector3.zero;
			}
		});
	}

	[CompilerGenerated]
	private void Method06121()
	{
		flag499 = true;
		if (transform123 != null)
		{
			transform123.localPosition = Vector3.zero;
		}
	}

	public void Method06122(byte byteValue250)
	{
		if (byteValue250 == number742)
		{
			Method06116();
			MonoBehaviour005.Method00376("[" + number742);
		}
	}

	private void Start()
	{
		MonoBehaviour005.Method00372("StartRound", Method01802);
		MonoBehaviour005.Method00372("WaitPlayer", Method01802);
		MonoBehaviour005.Method00372<byte>("DeathRunClickButton", Method06116);
	}
}
