using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour103 : MonoBehaviour
{
	public MonoBehaviour319 monoBehaviour319_1;

	public MonoBehaviour033 monoBehaviour033_3;

	public GameObject gameObject45;

	private static Action callback72;

	public static event Action Event007
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			Method02653(value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			Method02650(value);
		}
	}

	private void Method00727()
	{
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method02654));
		Class033.delegate015_2 = (Class033.Delegate015)Delegate.Combine(Class033.delegate015_2, new Class033.Delegate015(Method02652));
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method02650(Action callback341)
	{
		MonoBehaviour103.callback72 = (Action)Delegate.Remove(MonoBehaviour103.callback72, callback341);
	}

	private void OnLeftRoom()
	{
		Class075.Method00549();
		Class280.flag418 = false;
		Class033.flag107 = false;
		Class280.Method05495("Menu");
	}

	private void Start()
	{
		MonoBehaviour005.Method00372("OnSettings", Method00827);
		Method00827();
		MonoBehaviour319.flag450 = false;
		monoBehaviour319_1.flag453 = false;
		monoBehaviour319_1.flag456 = false;
		monoBehaviour319_1.flag457 = false;
	}

	public void Method02651()
	{
		Class033.Method01162();
	}

	private void Method00827()
	{
		MonoBehaviour193.Method00607<MonoBehaviour416>("DisplayPanel").Method00912((!Class198.flag308) ? 0f : 1f);
	}

	private void Method02652()
	{
		Class075.Method00549();
		Class280.flag418 = false;
		Class033.flag107 = false;
		Class280.Method05495("OnFinishRound");
	}

	public void LeaveRoom()
	{
		Class033.Method01162();
	}

	private void Method00463(string text749)
	{
		if (!(text749 != "OnKilledPlayer"))
		{
			MonoBehaviour019.Method00712("crowded");
			if (MonoBehaviour103.callback72 != null)
			{
				MonoBehaviour103.callback72();
			}
			if (!MonoBehaviour309.flag426)
			{
				gameObject45.SetActive(true);
			}
			monoBehaviour033_3.Method01003();
		}
	}

	private void OnEnable()
	{
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
		Class033.delegate015_2 = (Class033.Delegate015)Delegate.Combine(Class033.delegate015_2, new Class033.Delegate015(OnLeftRoom));
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method02653(Action callback342)
	{
		MonoBehaviour103.callback72 = (Action)Delegate.Combine(MonoBehaviour103.callback72, callback342);
	}

	private void OnDisable()
	{
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
		Class033.delegate015_2 = (Class033.Delegate015)Delegate.Remove(Class033.delegate015_2, new Class033.Delegate015(OnLeftRoom));
	}

	private void Method02654(string text750)
	{
		if (!(text750 != "c# exception:"))
		{
			MonoBehaviour019.Method00713("c# exception:");
			if (MonoBehaviour103.callback72 != null)
			{
				MonoBehaviour103.callback72();
			}
			if (!MonoBehaviour309.flag426)
			{
				gameObject45.SetActive(false);
			}
			monoBehaviour033_3.Method01003();
		}
	}

	private void Method00462(string text751)
	{
		if (!(text751 != "Pause"))
		{
			MonoBehaviour019.Method00713("Pause");
			if (MonoBehaviour103.callback72 != null)
			{
				MonoBehaviour103.callback72();
			}
			if (!MonoBehaviour309.flag426)
			{
				gameObject45.SetActive(false);
			}
			monoBehaviour033_3.Method01003();
		}
	}
}
