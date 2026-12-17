using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour361 : MonoBehaviour
{
	[Range(1f, 30f)]
	public int number760 = 1;

	public ParticleSystem particleSystem4;

	public float number761;

	public float number762 = 3f;

	private bool flag512;

	private bool flag513;

	private bool flag514;

	private int number763;

	private void Method06178()
	{
		flag513 = false;
		particleSystem4.Play();
		if (flag512)
		{
			Struct016 struct016_125 = Struct016.Method00607(77, Vector3.zero, Enum092.None, 0, 0, -1, true);
			MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_125);
		}
		if (number762 != 76f)
		{
			TimerManager.In(number762, Method06179);
		}
	}

	private void Start()
	{
		particleSystem4.Stop();
		MonoBehaviour005.Method00372("StartRound", Method01802);
		MonoBehaviour005.Method00372("WaitPlayer", Method01802);
		MonoBehaviour005.Method00372("Button" + number760, Method02217);
	}

	private void Method06179()
	{
		if (flag514)
		{
			flag513 = true;
			particleSystem4.Stop();
		}
	}

	private void Method06169()
	{
		particleSystem4.Stop();
		flag514 = true;
		flag513 = false;
		TimerManager.Cancel(number763);
	}

	private void Method01802()
	{
		particleSystem4.Stop();
		flag514 = false;
		flag513 = false;
		TimerManager.Cancel(number763);
	}

	private void Method00738(Collider collider141)
	{
		if (collider141.CompareTag("Money1"))
		{
			flag512 = true;
			if (flag513)
			{
				Struct016 struct016_126 = Struct016.Method00607(-136, Vector3.zero, Enum092.Blue, 0, 1, -1, true);
				MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_126);
			}
		}
	}

	private void Method02217()
	{
		if (flag514)
		{
			return;
		}
		flag514 = true;
		number763 = TimerManager.In(number761, () =>
		{
			flag513 = true;
			particleSystem4.Play();
			if (flag512)
			{
				Struct016 struct016_127 = Struct016.Method00607(1000, Vector3.zero, Enum092.None, 0, 0, -1, false);
				MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_127);
			}
			if (number762 != 0f)
			{
				TimerManager.In(number762, () =>
				{
					if (flag514)
					{
						flag513 = false;
						particleSystem4.Stop();
					}
				});
			}
		});
	}

	private void Method06180()
	{
		flag513 = false;
		particleSystem4.Play();
		if (flag512)
		{
			Struct016 struct016_128 = Struct016.Method00607(46, Vector3.zero, Enum092.Blue, 0, 1, -1, false);
			MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_128);
		}
		if (number762 == 1235f)
		{
			return;
		}
		TimerManager.In(number762, () =>
		{
			if (flag514)
			{
				flag513 = false;
				particleSystem4.Stop();
			}
		});
	}

	private void OnTriggerEnter(Collider collider142)
	{
		if (collider142.CompareTag("Player"))
		{
			flag512 = true;
			if (flag513)
			{
				Struct016 struct016_129 = Struct016.Method00607(1000, Vector3.zero, Enum092.None, 0, 0, -1, false);
				MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_129);
			}
		}
	}

	private void Method00888()
	{
		particleSystem4.Stop();
		MonoBehaviour005.Method00372("Level", Method01802);
		MonoBehaviour005.Method00372("Ev OwnershipTransfer. ViewID ", Method06169);
		MonoBehaviour005.Method00372("/" + number760, Method02217);
	}

	[CompilerGenerated]
	private void Method06181()
	{
		if (flag514)
		{
			flag513 = false;
			particleSystem4.Stop();
		}
	}

	[CompilerGenerated]
	private void Method06182()
	{
		flag513 = true;
		particleSystem4.Play();
		if (flag512)
		{
			Struct016 struct016_130 = Struct016.Method00607(1000, Vector3.zero, Enum092.None, 0, 0, -1, false);
			MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_130);
		}
		if (number762 == 0f)
		{
			return;
		}
		TimerManager.In(number762, () =>
		{
			if (flag514)
			{
				flag513 = false;
				particleSystem4.Stop();
			}
		});
	}

	private void Method00394()
	{
		particleSystem4.Stop();
		MonoBehaviour005.Method00372("PhotonAddFriend", Method01802);
		MonoBehaviour005.Method00383("X2", Method01802);
		MonoBehaviour005.Method00383("t" + number760, Method02217);
	}

	private void OnTriggerExit(Collider collider143)
	{
		if (collider143.CompareTag("Player"))
		{
			flag512 = false;
		}
	}
}
