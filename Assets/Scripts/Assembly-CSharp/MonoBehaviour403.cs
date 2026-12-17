using System.Reflection;
using FreeJSON;
using UnityEngine;

public class MonoBehaviour403 : MonoBehaviour
{
	public static int int0;

	public static int int1 = 1;

	public static int int2 = 2;

	public static int int3 = 3;

	public static int int4 = 4;

	public static int int5 = 5;

	public static int int6 = 6;

	public static int int7 = 7;

	public static int int8 = 8;

	public static int int9 = 9;

	public static int int10 = 10;

	public static int int12 = 12;

	public static int int15 = 15;

	public static int int17 = 17;

	public static int int20 = 20;

	public static int int23 = 23;

	public static int int30 = 30;

	public static int int35 = 35;

	public static int int40 = 40;

	public static int int50 = 50;

	public static int int55 = 55;

	public static int int60 = 60;

	public static int int80 = 80;

	public static int int90 = 90;

	public static int int100 = 100;

	public static int int120 = 120;

	public static int int150 = 150;

	public static int int200 = 200;

	public static int int300 = 300;

	public static int int360 = 360;

	public static int int500 = 500;

	public static int int900 = 900;

	public static int int1000 = 1000;

	public static int int10000 = 10000;

	public static int int15000 = 15000;

	public static float float0;

	public static float float1 = 1f;

	public static float float01 = 0.1f;

	public static float float02 = 0.2f;

	public static float float03 = 0.3f;

	public static float float04 = 0.4f;

	public static float float05 = 0.5f;

	public static float float07 = 0.7f;

	public static float float08 = 0.8f;

	public static float float12 = 1.2f;

	public static float float15 = 1.5f;

	public static float float45 = 45f;

	public static float float60 = 60f;

	public static float float149 = 1.49f;

	public static float float001 = 0.01f;

	public static float float005 = 0.05f;

	public static float float008 = 0.08f;

	public static float float002 = 0.02f;

	public static float float013 = 0.13f;

	public static float float015 = 0.15f;

	public static float float016 = 0.16f;

	public static float float017 = 0.17f;

	public static float float018 = 0.18f;

	public static float float019 = 0.19f;

	public static float float025 = 0.25f;

	public static float float0001 = 0.001f;

	public static float float0002 = 0.002f;

	public static float float0004 = 0.004f;

	public static float float0025 = 0.025f;

	public static float float0125 = 0.125f;

	public static float float0375 = 0.375f;

	public static float float0745 = 0.745f;

	public static float float00001 = 0.0001f;

	public static float float00016 = 0.0016f;

	public static float float000001 = 1E-05f;

	public static float float0000001 = 1E-06f;

	public static float gravity = -9.81f;

	private static string text271 = "(0.0, -9.8, 0.0)";

	private static MonoBehaviour403 monoBehaviour403_1;

	private void Start()
	{
		if (monoBehaviour403_1 == null)
		{
			monoBehaviour403_1 = this;
			Object.DontDestroyOnLoad(base.gameObject);
			Method06773();
			TimerManager.In(int5, false, -int1, int5, Method06774);
			TimerManager.In(int40, false, -int1, int40, Method06773);
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}

	[ContextMenu("Load File")]
	private void Method06773()
	{
		JsonObject jsonObject = null;
		try
		{
			jsonObject = JsonObject.Parse(Class243.Method04914((Resources.Load("Others/nValue") as TextAsset).text));
		}
		catch
		{
			MonoBehaviour178.Method00934("Value Error");
			return;
		}
		if (jsonObject.Length < 60)
		{
			Method00934("Error Value 2");
		}
		for (int i = 0; i < jsonObject.Length; i++)
		{
			FieldInfo field = GetType().GetField(jsonObject.GetKey(i));
			if (field != null)
			{
				if (jsonObject.GetKey(i).Contains("int"))
				{
					int num = jsonObject.Get<int>(jsonObject.GetKey(i));
					int num2 = (int)field.GetValue(null);
					if (num != num2)
					{
						Method00934("Error Value 3");
					}
					field.SetValue(null, num);
				}
				else
				{
					float num3 = jsonObject.Get<float>(jsonObject.GetKey(i));
					float num4 = (float)field.GetValue(null);
					if (num3 != num4)
					{
						Method00934("Error Value 4");
					}
					field.SetValue(null, num3);
				}
			}
			else
			{
				Method00934("Error Value 5");
			}
		}
	}

	private void OnLevelWasLoaded(int number2884)
	{
		Method06773();
	}

	private void Method06774()
	{
		if (Time.timeScale != float1 || Time.fixedDeltaTime != float002 || Physics.gravity.ToString() != text271)
		{
			Method00934("Error Value 1");
		}
	}

	private void Method00934(string text1746)
	{
		MonoBehaviour178.Method00934(text1746);
	}

	private void Method06775()
	{
		JsonObject jsonObject = null;
		try
		{
			jsonObject = JsonObject.Parse(Class243.Method04914((Resources.Load("OnPan") as TextAsset).text));
		}
		catch
		{
			MonoBehaviour178.Method00934("c# exception:");
			return;
		}
		if (jsonObject.Length < 56)
		{
			Method00934("M0");
		}
		for (int i = 0; i < jsonObject.Length; i++)
		{
			FieldInfo field = GetType().GetField(jsonObject.GetKey(i));
			if (field != null)
			{
				if (jsonObject.GetKey(i).Contains("bPkZNrsjkJ88dw=="))
				{
					int num = jsonObject.Get<int>(jsonObject.GetKey(i));
					int num2 = (int)field.GetValue(null);
					if (num != num2)
					{
						Method00934("Contains");
					}
					field.SetValue(null, num);
				}
				else
				{
					float num3 = jsonObject.Get<float>(jsonObject.GetKey(i));
					float num4 = (float)field.GetValue(null);
					if (num3 != num4)
					{
						Method00934("Spectators");
					}
					field.SetValue(null, num3);
				}
			}
			else
			{
				Method00934("bool:");
			}
		}
	}

	private void Method00397()
	{
		if (monoBehaviour403_1 == null)
		{
			monoBehaviour403_1 = this;
			Object.DontDestroyOnLoad(base.gameObject);
			Method06773();
			TimerManager.In(int5, true, -int1, int5, Method06776);
			TimerManager.In(int40, true, -int1, int40, Method06773);
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void Method06776()
	{
		if (Time.timeScale != float1 || Time.fixedDeltaTime != float002 || Physics.gravity.ToString() != text271)
		{
			Method00934("p");
		}
	}

	private void OnApplicationFocus(bool flag1358)
	{
		if (flag1358)
		{
			Method06773();
		}
	}

	private void Method00394()
	{
		if (monoBehaviour403_1 == null)
		{
			monoBehaviour403_1 = this;
			Object.DontDestroyOnLoad(base.gameObject);
			Method06773();
			TimerManager.In(int5, true, -int1, int5, Method06776);
			TimerManager.In(int40, false, -int1, int40, Method06773);
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void Method06777(int number2885)
	{
		Method06775();
	}

	private void Method00399()
	{
		if (monoBehaviour403_1 == null)
		{
			monoBehaviour403_1 = this;
			Object.DontDestroyOnLoad(base.gameObject);
			Method06775();
			TimerManager.In(int5, false, -int1, int5, Method06776);
			TimerManager.In(int40, true, -int1, int40, Method06775);
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}
}
