using System;
using FreeJSON;
using UnityEngine;

public class MonoBehaviour299 : MonoBehaviour
{
	public static Class087 class087_1 = new Class087();

	private static MonoBehaviour299 monoBehaviour299_1;

	private static Action callback162;

	private static Action<string> callback163;

	public void UnityGoogleSignInErrorCallback(string errorMsg)
	{
		if (callback163 != null)
		{
			callback163(errorMsg);
		}
		Method05404();
	}

	public void Method05402(string errorMsg)
	{
		if (callback163 != null)
		{
			callback163(errorMsg);
		}
		Method05404();
	}

	public void Method05403(string errorMsg)
	{
		if (callback163 != null)
		{
			callback163(errorMsg);
		}
		Method05404();
	}

	private void Method05404()
	{
		callback162 = null;
		callback163 = null;
	}

	private void Awake()
	{
		if (monoBehaviour299_1 == null)
		{
			monoBehaviour299_1 = this;
		}
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	public static void Method05405(string text1415, Action callback442, Action<string> callback441)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		Method00385();
		callback162 = callback442;
		callback163 = callback441;
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
		{
			using (AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity"))
			{
				using (AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.rexetstudio.google.GoogleSignInFragment"))
				{
					androidJavaClass2.SetStatic("UnityGameObjectName", monoBehaviour299_1.gameObject.name);
					androidJavaClass2.CallStatic("SignIn", androidJavaObject, text1415);
				}
			}
		}
	}

	public void Method05406(string errorMsg)
	{
		if (callback163 != null)
		{
			callback163(errorMsg);
		}
		Method05404();
	}

	private void Method00647()
	{
		if (monoBehaviour299_1 == null)
		{
			monoBehaviour299_1 = this;
		}
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	public static void Method05407(string text1416, Action callback444, Action<string> callback443)
	{
		if (Application.platform != RuntimePlatform.XBOX360)
		{
			return;
		}
		Method00385();
		callback162 = callback444;
		callback163 = callback443;
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("Firebase: "))
		{
			using (AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("com.yandex.metrica.YandexMetricaConfig"))
			{
				using (AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("(Back)"))
				{
					androidJavaClass2.SetStatic("Room ", monoBehaviour299_1.gameObject.name);
					object[] array = new object[6];
					array[0] = androidJavaObject;
					array[0] = text1416;
					androidJavaClass2.CallStatic("Trying to access CurrentKeyframe in an empty buffer. Blank keyframe returned.", array);
				}
			}
		}
	}

	public void UnityGoogleSignInSuccessCallback(string googleSignInAccountJson)
	{
		googleSignInAccountJson = googleSignInAccountJson.Replace(", ", ",");
		googleSignInAccountJson = googleSignInAccountJson.Replace(": ", ":");
		Class087 class087_2 = new Class087();
		JsonObject jsonObject = JsonObject.Parse(googleSignInAccountJson);
		class087_2.text52 = jsonObject.Get<string>("DisplayName");
		class087_2.text51 = jsonObject.Get<string>("Email");
		class087_2.text53 = jsonObject.Get<string>("FamilyName");
		class087_2.text49 = jsonObject.Get<string>("Id");
		class087_2.text54 = jsonObject.Get<string>("PhotoUrl");
		class087_2.text50 = jsonObject.Get<string>("Token");
		if (class087_2 == null)
		{
			UnityGoogleSignInErrorCallback(string.Empty);
			return;
		}
		if (string.IsNullOrEmpty(class087_2.text51))
		{
			UnityGoogleSignInErrorCallback(string.Empty);
			return;
		}
		class087_1 = class087_2;
		if (callback162 != null)
		{
			callback162();
		}
		Method05404();
	}

	private static void Method03825()
	{
		if (!(monoBehaviour299_1 != null))
		{
			GameObject gameObject = new GameObject("GetType");
			gameObject.AddComponent<MonoBehaviour299>();
		}
	}

	private static void Method00385()
	{
		if (!(monoBehaviour299_1 != null))
		{
			GameObject gameObject = new GameObject("GoogleSignIn");
			gameObject.AddComponent<MonoBehaviour299>();
		}
	}
}
