using UnityEngine;

[Attribute009(Enum008.No)]
public static class Class369
{
	public static void Method07024(this Class312 class312_1)
	{
		Debug.Log("PlainExtension");
	}

	public static T Method07025<T>(this T t58) where T : Class312
	{
		Debug.Log(string.Format("Extension1<{0}>", typeof(T)));
		return t58;
	}

	public static T Method07026<T>(this T t59, GameObject gameObject399) where T : Class312
	{
		Debug.Log(string.Format("Extension2<{0}>", typeof(T)), gameObject399);
		return t59;
	}

	public static void Method07026<T1, T2>(this T1 t1_8, T2 t2_14) where T1 : Class312 where T2 : Class281
	{
		Debug.Log(string.Format("Extension2<{0},{1}>", typeof(T1), typeof(T2)));
	}

	public static T Method07027<T>(this GameObject gameObject400) where T : Component
	{
		return gameObject400.GetComponent<T>();
	}
}
