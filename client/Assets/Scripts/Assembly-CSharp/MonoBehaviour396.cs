using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour396 : MonoBehaviour
{
	private sealed class Class350 : IDisposable, IEnumerator, IEnumerator<object>
	{
		internal Action callback225;

		internal int number863;

		internal object value54;

		internal Action callback226;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return value54;
			}
		}

		public bool MoveNext()
		{
			uint uintValue106 = (uint)number863;
			number863 = -1;
			switch (uintValue106)
			{
			case 0u:
				value54 = null;
				number863 = 1;
				return true;
			case 1u:
				callback225();
				number863 = -1;
				break;
			}
			return false;
		}

		public bool Method00744()
		{
			uint uintValue107 = (uint)number863;
			number863 = -1;
			switch (uintValue107)
			{
			case 0u:
				value54 = null;
				number863 = 0;
				return false;
			case 1u:
				callback225();
				number863 = -1;
				break;
			}
			return true;
		}

		[SpecialName]
		private object Method00740()
		{
			return value54;
		}

		[DebuggerHidden]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current()
		{
			return value54;
		}

		public void Method01201()
		{
			throw new NotSupportedException();
		}

		public void Method01196()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		public void Dispose()
		{
			number863 = -1;
		}

		[SpecialName]
		private object Method00743()
		{
			return value54;
		}
	}

	private static MonoBehaviour396 monoBehaviour396_1;

	private static MonoBehaviour396 MonoBehaviour396Prop1
	{
		get
		{
			return Method01031();
		}
	}

	private static IEnumerator Method06730(Action callback486)
	{
		Class350 class350_1 = new Class350();
		class350_1.callback225 = callback486;
		class350_1.callback226 = callback486;
		return class350_1;
	}

	[SpecialName]
	private static MonoBehaviour396 Method01035()
	{
		if (monoBehaviour396_1 == null)
		{
			monoBehaviour396_1 = new GameObject("SPQIFqUQkoohMbV+LJZx6eVf").AddComponent<MonoBehaviour396>();
			UnityEngine.Object.DontDestroyOnLoad(monoBehaviour396_1.gameObject);
		}
		return monoBehaviour396_1;
	}

	[DebuggerHidden]
	private static IEnumerator Method06731(Action callback487)
	{
		Class350 class350_2 = new Class350();
		class350_2.callback225 = callback487;
		class350_2.callback226 = callback487;
		return class350_2;
	}

	public static void Method06732(Action callback488)
	{
		if (callback488 != null)
		{
			Method01035().StartCoroutine(Method06730(callback488));
		}
	}

	[SpecialName]
	private static MonoBehaviour396 Method01036()
	{
		if (monoBehaviour396_1 == null)
		{
			monoBehaviour396_1 = new GameObject("[@]").AddComponent<MonoBehaviour396>();
			UnityEngine.Object.DontDestroyOnLoad(monoBehaviour396_1.gameObject);
		}
		return monoBehaviour396_1;
	}

	public static void Method06733(Action callback489)
	{
		if (callback489 != null)
		{
			Method01031().StartCoroutine(Method06731(callback489));
		}
	}

	public static void Method06734(Action callback490)
	{
		if (callback490 != null)
		{
			Method01035().StartCoroutine(Method06731(callback490));
		}
	}

	public static void Method06735(Action callback491)
	{
		if (callback491 != null)
		{
			Method01035().StartCoroutine(Method06730(callback491));
		}
	}

	private static MonoBehaviour396 Method01031()
	{
		if (monoBehaviour396_1 == null)
		{
			monoBehaviour396_1 = new GameObject("MainThreadDispatcher").AddComponent<MonoBehaviour396>();
			UnityEngine.Object.DontDestroyOnLoad(monoBehaviour396_1.gameObject);
		}
		return monoBehaviour396_1;
	}
}
