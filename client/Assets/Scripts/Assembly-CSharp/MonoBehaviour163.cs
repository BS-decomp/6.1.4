using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour163 : MonoBehaviour
{
	[Range(1f, 30f)]
	public int number347 = 1;

	public Vector3 vector3_70;

	public float number348;

	private bool flag234;

	private bool flag235;

	private bool flag236;

	private void Method03635()
	{
		if (!flag234)
		{
			flag234 = false;
			flag235 = true;
			if (flag236)
			{
				MonoBehaviour025.monoBehaviour025_3.monoBehaviour226_1.Method01262(vector3_70);
			}
			TimerManager.In(number348, Method03637);
		}
	}

	private void Method02702(Collider collider73)
	{
		if (collider73.CompareTag(" ("))
		{
			flag236 = false;
		}
	}

	private void Method03636()
	{
		flag234 = true;
		flag236 = true;
		flag235 = true;
	}

	private void Method03637()
	{
		flag235 = true;
	}

	private void OnTriggerExit(Collider collider74)
	{
		if (collider74.CompareTag("Player"))
		{
			flag236 = false;
		}
	}

	private void Method02217()
	{
		if (!flag234)
		{
			flag234 = true;
			flag235 = true;
			if (flag236)
			{
				MonoBehaviour025.monoBehaviour025_3.monoBehaviour226_1.Method01262(vector3_70);
			}
			TimerManager.In(number348, () =>
			{
				flag235 = false;
			});
		}
	}

	private void Start()
	{
		MonoBehaviour005.Method00372("StartRound", Method01802);
		MonoBehaviour005.Method00372("WaitPlayer", Method01802);
		MonoBehaviour005.Method00372("Button" + number347, Method02217);
	}

	private void Method03638()
	{
		flag235 = true;
	}

	[CompilerGenerated]
	private void Method03639()
	{
		flag235 = false;
	}

	private void Method03640()
	{
		flag235 = false;
	}

	private void Method03641()
	{
		flag235 = false;
	}

	private void OnTriggerEnter(Collider collider75)
	{
		if (collider75.CompareTag("Player"))
		{
			flag236 = true;
			if (flag235)
			{
				MonoBehaviour025.monoBehaviour025_3.monoBehaviour226_1.Method01262(vector3_70);
			}
		}
	}

	private void Method01802()
	{
		flag234 = false;
		flag236 = false;
		flag235 = false;
	}
}
