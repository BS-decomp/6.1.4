using System;
using UnityEngine;

[Attribute009(Enum008.No)]
public class Class267
{
	public void Method05280<T>(T t48) where T : Class312
	{
		Debug.Log(string.Format("Test1<{0}>", typeof(T)));
	}

	public void Method05281<T>(T t49)
	{
		Debug.Log("UnsupportedMethod1");
	}

	public T1 Method05282<T1, T2>(T1 t1_3, T2 t2_9, GameObject gameObject319) where T1 : Class312 where T2 : Class281
	{
		Debug.Log(string.Format("Test2<{0},{1}>", typeof(T1), typeof(T2)), gameObject319);
		return t1_3;
	}

	public void Method05283<T>() where T : Class312
	{
		Debug.Log(string.Format("UnsupportedMethod2<{0}>", typeof(T)));
	}

	public void Method05284<T>(T t50) where T : IDisposable
	{
		Debug.Log(string.Format("UnsupportedMethod3<{0}>", typeof(T)));
	}
}
