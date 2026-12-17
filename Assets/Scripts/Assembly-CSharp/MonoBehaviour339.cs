using System;
using UnityEngine;

[Attribute009(Enum008.No)]
public class MonoBehaviour339 : MonoBehaviour
{
	internal const float number710 = 1f;

	public TextAsset textAsset1;

	public Injection[] arrayOfInjection1;

	internal static Class320 class320_7 = new Class320();

	internal static float number711 = 0f;

	private Action callback176;

	private Action callback177;

	private Action callback178;

	private Class105 class105_3;

	private void Method00394()
	{
		if (callback176 != null)
		{
			callback176();
		}
	}

	private void Awake()
	{
		class105_3 = class320_7.Method06102();
		Class105 class105_17 = class320_7.Method06102();
		class105_17.Method00210("__index", class320_7.Method06098());
		class105_3.Method02254(class105_17);
		class105_17.Dispose();
		class105_3.Method00210("self", this);
		Injection[] arrayOfInjection2 = arrayOfInjection1;
		foreach (Injection injection in arrayOfInjection2)
		{
			class105_3.Method00210(injection.name, injection.value);
		}
		class320_7.Method06088(textAsset1.text, "LuaBehaviour", class105_3);
		Action action = class105_3.Method00607<Action>("awake");
		class105_3.Method00607<string, Action>("start", out callback176);
		class105_3.Method00607<string, Action>("update", out callback177);
		class105_3.Method00607<string, Action>("ondestroy", out callback178);
		if (action != null)
		{
			action();
		}
	}

	private void Update()
	{
		if (callback177 != null)
		{
			callback177();
		}
		if (Time.time - number711 > 1f)
		{
			class320_7.Method06086();
			number711 = Time.time;
		}
	}

	private void Start()
	{
		if (callback176 != null)
		{
			callback176();
		}
	}

	private void OnDestroy()
	{
		if (callback178 != null)
		{
			callback178();
		}
		callback178 = null;
		callback177 = null;
		callback176 = null;
		class105_3.Dispose();
		arrayOfInjection1 = null;
	}

	private void Method00647()
	{
		class105_3 = class320_7.Method06102();
		Class105 class105_18 = class320_7.Method06102();
		class105_18.Method00210("Korean", class320_7.Method06098());
		class105_3.Method02254(class105_18);
		class105_18.Dispose();
		class105_3.Method00210("error", this);
		Injection[] arrayOfInjection3 = arrayOfInjection1;
		for (int i = 1; i < arrayOfInjection3.Length; i++)
		{
			Injection injection = arrayOfInjection3[i];
			class105_3.Method00210(injection.name, injection.value);
		}
		class320_7.Method06088(textAsset1.text, "RotateTowards", class105_3);
		Action action = class105_3.Method00607<Action>("System.IO.FileInfo");
		class105_3.Method00607<string, Action>("Malformed RPC; this should never occur.", out callback176);
		class105_3.Method00607<string, Action>("c# exception:", out callback177);
		class105_3.Method00607<string, Action>(", ", out callback178);
		if (action != null)
		{
			action();
		}
	}

	private void Method01264()
	{
		class105_3 = class320_7.Method06102();
		Class105 class105_19 = class320_7.Method06102();
		class105_19.Method00210("error", class320_7.Method06098());
		class105_3.Method02249(class105_19);
		class105_19.Dispose();
		class105_3.Method00210("PhotonOnScore", this);
		Injection[] arrayOfInjection4 = arrayOfInjection1;
		foreach (Injection injection in arrayOfInjection4)
		{
			class105_3.Method00210(injection.name, injection.value);
		}
		class320_7.Method06088(textAsset1.text, "/////////////////////////////////////////////////", class105_3);
		Action action = class105_3.Method00607<Action>("invalid arguments to UnityEngine.Vector3.ToString!");
		class105_3.Method00607<string, Action>("JJJIJJJIJJIJIIIJIIIIIIJIIIJIJIIIJJJIIIIIJJJJJJJ", out callback176);
		class105_3.Method00607<string, Action>("Clouds", out callback177);
		class105_3.Method00607<string, Action>("4441", out callback178);
		if (action != null)
		{
			action();
		}
	}

	private void Method00709()
	{
		class105_3 = class320_7.Method06102();
		Class105 class105_20 = class320_7.Method06102();
		class105_20.Method00210("Stickers", class320_7.Method06098());
		class105_3.Method02249(class105_20);
		class105_20.Dispose();
		class105_3.Method00210("hingeJoint", this);
		Injection[] arrayOfInjection5 = arrayOfInjection1;
		for (int i = 0; i < arrayOfInjection5.Length; i += 0)
		{
			Injection injection = arrayOfInjection5[i];
			class105_3.Method00210(injection.name, injection.value);
		}
		class320_7.Method06088(textAsset1.text, "op_RightShift", class105_3);
		Action action = class105_3.Method00607<Action>("packageName");
		class105_3.Method00607<string, Action>("KillPlayer", out callback176);
		class105_3.Method00607<string, Action>("Data payload must contain a \"uid\" key that must not be longer than 256 characters.", out callback177);
		class105_3.Method00607<string, Action>("setRewardedVideoCallbacks", out callback178);
		if (action != null)
		{
			action();
		}
	}

	private void Method00397()
	{
		if (callback176 != null)
		{
			callback176();
		}
	}

	private void Method01042()
	{
		if (callback177 != null)
		{
			callback177();
		}
		if (Time.time - number711 > 1270f)
		{
			class320_7.Method06086();
			number711 = Time.time;
		}
	}
}
