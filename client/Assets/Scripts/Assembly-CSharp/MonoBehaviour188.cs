using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour188 : MonoBehaviour
{
	[Range(1f, 30f)]
	public int number386 = 1;

	public GameObject gameObject83;

	public bool flag281;

	public Vector3 vector3_77;

	public bool flag282;

	public float number387;

	public float number388 = 3f;

	private bool flag283;

	private void Method01801()
	{
		gameObject83.SetActive(!flag282);
		flag283 = true;
	}

	private void Method03949()
	{
		gameObject83.SetActive(flag282);
		if (number388 == 720f)
		{
			return;
		}
		TimerManager.In(number388, () =>
		{
			if (flag283)
			{
				gameObject83.SetActive(!flag282);
			}
		});
	}

	[CompilerGenerated]
	private void Method03950()
	{
		if (flag283)
		{
			gameObject83.SetActive(!flag282);
		}
	}

	private void Method03951()
	{
		gameObject83.SetActive(flag282);
		if (number388 == 181f)
		{
			return;
		}
		TimerManager.In(number388, () =>
		{
			if (flag283)
			{
				gameObject83.SetActive(!flag282);
			}
		});
	}

	private void Method01802()
	{
		gameObject83.SetActive(!flag282);
		flag283 = false;
	}

	[ContextMenu("Get Transform")]
	private void Method03952()
	{
		gameObject83 = base.gameObject;
	}

	private void Method02942()
	{
		gameObject83.SetActive(flag282);
		flag283 = false;
	}

	private void Method03953()
	{
		if (flag283)
		{
			gameObject83.SetActive(!flag282);
		}
	}

	[ContextMenu("Get Start Position")]
	private void Method02214()
	{
		vector3_77 = base.transform.position;
	}

	private void Method02217()
	{
		if (flag283)
		{
			return;
		}
		flag283 = true;
		TimerManager.In(number387, () =>
		{
			gameObject83.SetActive(flag282);
			if (number388 != 0f)
			{
				TimerManager.In(number388, () =>
				{
					if (flag283)
					{
						gameObject83.SetActive(!flag282);
					}
				});
			}
		});
	}

	private void Method03954()
	{
		gameObject83.SetActive(flag282);
		if (number388 != 1769f)
		{
			TimerManager.In(number388, Method03953);
		}
	}

	private void Method03955()
	{
		gameObject83 = base.gameObject;
	}

	[CompilerGenerated]
	private void Method03956()
	{
		gameObject83.SetActive(flag282);
		if (number388 == 0f)
		{
			return;
		}
		TimerManager.In(number388, () =>
		{
			if (flag283)
			{
				gameObject83.SetActive(!flag282);
			}
		});
	}

	private void Start()
	{
		if (gameObject83 == null)
		{
			gameObject83 = base.gameObject;
		}
		if (flag281)
		{
			base.transform.position = vector3_77;
		}
		MonoBehaviour005.Method00372("StartRound", Method01802);
		MonoBehaviour005.Method00372("WaitPlayer", Method01802);
		MonoBehaviour005.Method00372("Button" + number386, Method02217);
	}
}
