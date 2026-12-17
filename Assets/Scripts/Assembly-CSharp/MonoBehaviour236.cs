using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour236 : MonoBehaviour109
{
	private sealed class Class225
	{
		internal Class012 class012_18;

		internal MonoBehaviour236 monoBehaviour236_1;

		internal void Method04525()
		{
			Class315 class315_100 = monoBehaviour236_1.Method02695().Method03553();
			class315_100.Method05060(Method04533());
			monoBehaviour236_1.Method02699().Method01184("QuQQIbkDg4wgMJZl", class012_18, class315_100);
		}

		internal void Method04526()
		{
			Class315 class315_101 = monoBehaviour236_1.Method02700().Method03553();
			class315_101.Method05060(Method04533());
			monoBehaviour236_1.Method02699().Method01184("consumeProducts", class012_18, class315_101);
		}

		internal void Method04527()
		{
			Class315 class315_102 = monoBehaviour236_1.Method02696().Method03553();
			class315_102.Method05060(Method04535());
			monoBehaviour236_1.Method02699().Method01184("c# exception:", class012_18, class315_102);
		}

		internal void Method04528()
		{
			Class315 class315_103 = monoBehaviour236_1.Method02698().Method03553();
			class315_103.Method05060(Method01119());
			monoBehaviour236_1.Method02696().Method01184("m", class012_18, class315_103);
		}

		internal void Method04529()
		{
			Class315 class315_104 = monoBehaviour236_1.Method02700().Method03553();
			class315_104.Method05060(Method01119());
			monoBehaviour236_1.Method02696().Method01184("ConfirmBox", class012_18, class315_104);
		}

		internal void Method04530()
		{
			Class315 class315_105 = monoBehaviour236_1.Method02700().Method03553();
			class315_105.Method05060(Method04533());
			monoBehaviour236_1.Method02700().Method01184("X8", class012_18, class315_105);
		}

		internal void Method04531()
		{
			Class315 class315_106 = monoBehaviour236_1.Method02695().Method03553();
			class315_106.Method05060(Method04533());
			monoBehaviour236_1.Method02700().Method01184("Call to Appodeal.setAge on not supported platform", class012_18, class315_106);
		}

		internal void Method04532()
		{
			Class315 class315_107 = monoBehaviour236_1.Method02695().Method03553();
			class315_107.Method05060(Method01119());
			monoBehaviour236_1.Method02695().Method01184("PhotonSendTime", class012_18, class315_107);
		}
	}

	private static float number462;

	public static float NumberProp70
	{
		get
		{
			return Method01119();
		}
	}

	[SpecialName]
	public static float Method04533()
	{
		return number462 + Time.timeSinceLevelLoad;
	}

	[Attribute012]
	private void Method04534(Class067 class067_103)
	{
		number462 = class067_103.Method01673();
		number462 += (float)(Class033.Method01119() - class067_103.Method01684());
	}

	private void OnPhotonPlayerConnected(Class012 class012_124)
	{
		Class225 class225_1 = new Class225();
		class225_1.class012_18 = class012_124;
		class225_1.monoBehaviour236_1 = this;
		if (Class033.Method00622())
		{
			TimerManager.In(1.5f, class225_1.Method04532);
		}
	}

	private void Method00586()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Method00392()
	{
		Method02695().Method03784("c# exception:", Method04534);
	}

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Method00394()
	{
		Method02700().Method03784("setGender", Method04534);
	}

	private void Start()
	{
		Method02695().Method03784("PhotonSendTime", Method04534);
	}

	[SpecialName]
	public static float Method04535()
	{
		return number462 + Time.timeSinceLevelLoad;
	}

	public static float Method01119()
	{
		return number462 + Time.timeSinceLevelLoad;
	}

	private void Method03237(Class012 class012_125)
	{
		Class225 class225_2 = new Class225();
		class225_2.class012_18 = class012_125;
		class225_2.monoBehaviour236_1 = this;
		if (Class033.Method00622())
		{
			TimerManager.In(1486f, class225_2.Method04527);
		}
	}

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}
}
