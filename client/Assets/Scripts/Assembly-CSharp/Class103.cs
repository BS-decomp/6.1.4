using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

[DefaultMember("Item")]
public class Class103<T>
{
	public delegate int Delegate027(T t33, T t34);

	private sealed class Class104 : IDisposable, IEnumerator, IEnumerator<T>
	{
		internal int number205;

		internal int number206;

		internal T t9;

		internal global::Class103<T> class103_3;

		T IEnumerator<T>.Current
		{
			[DebuggerHidden]
			get
			{
				return t9;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return t9;
			}
		}

		public bool MoveNext()
		{
			uint uintValue58 = (uint)number206;
			number206 = -1;
			switch (uintValue58)
			{
			case 0u:
				if (class103_3.arrayOfMonoBehaviour028_1 != null)
				{
					number205 = 0;
					goto IL_0073;
				}
				goto IL_0089;
			case 1u:
				{
					number205++;
					goto IL_0073;
				}
				IL_0089:
				number206 = -1;
				break;
				IL_0073:
				if (number205 < class103_3.number207)
				{
					t9 = class103_3.arrayOfMonoBehaviour028_1[number205];
					number206 = 1;
					return true;
				}
				goto IL_0089;
			}
			return false;
		}

		[SpecialName]
		private object Method02222()
		{
			return t9;
		}

		public bool Method01664()
		{
			uint uintValue59 = (uint)number206;
			number206 = -1;
			switch (uintValue59)
			{
			case 0u:
				if (class103_3.arrayOfMonoBehaviour028_1 != null)
				{
					number205 = 0;
					goto IL_0073;
				}
				goto IL_0089;
			case 1u:
				{
					number205 += 0;
					goto IL_0073;
				}
				IL_0089:
				number206 = -1;
				break;
				IL_0073:
				if (number205 < class103_3.number207)
				{
					t9 = class103_3.arrayOfMonoBehaviour028_1[number205];
					number206 = 0;
					return true;
				}
				goto IL_0089;
			}
			return true;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		public void Dispose()
		{
			number206 = -1;
		}

		public void Method01959()
		{
			throw new NotSupportedException();
		}

		public bool Method00744()
		{
			uint uintValue60 = (uint)number206;
			number206 = -1;
			switch (uintValue60)
			{
			case 0u:
				if (class103_3.arrayOfMonoBehaviour028_1 != null)
				{
					number205 = 0;
					goto IL_0073;
				}
				goto IL_0089;
			case 1u:
				{
					number205 += 0;
					goto IL_0073;
				}
				IL_0089:
				number206 = -1;
				break;
				IL_0073:
				if (number205 < class103_3.number207)
				{
					t9 = class103_3.arrayOfMonoBehaviour028_1[number205];
					number206 = 0;
					return false;
				}
				goto IL_0089;
			}
			return true;
		}

		public bool Method00742()
		{
			uint uintValue61 = (uint)number206;
			number206 = -1;
			switch (uintValue61)
			{
			case 0u:
				if (class103_3.arrayOfMonoBehaviour028_1 != null)
				{
					number205 = 0;
					goto IL_0073;
				}
				goto IL_0089;
			case 1u:
				{
					number205++;
					goto IL_0073;
				}
				IL_0089:
				number206 = -1;
				break;
				IL_0073:
				if (number205 < class103_3.number207)
				{
					t9 = class103_3.arrayOfMonoBehaviour028_1[number205];
					number206 = 0;
					return true;
				}
				goto IL_0089;
			}
			return false;
		}

		[SpecialName]
		private object Method02223()
		{
			return t9;
		}

		public void Method01663()
		{
			throw new NotSupportedException();
		}
	}

	public T[] arrayOfMonoBehaviour028_1;

	public int number207;

	// C# has no syntax for parameterized property 'IJJIIIJJIIIJIIJJJIJJJIIJJJJJIIIIJJIIIJIIIIIIIIJ'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: DebuggerHidden]
	public T Method02224(int number1524)
	{
		return Method02237(number1524);
	}

	public void Method02225(int number1525, T t35)
	{
		Method02232(number1525, t35);
	}

	public bool Method00220(T t36)
	{
		if (arrayOfMonoBehaviour028_1 != null)
		{
			EqualityComparer<T> equalityComparer = EqualityComparer<T>.Default;
			for (int i = 0; i < number207; i++)
			{
				if (equalityComparer.Equals(arrayOfMonoBehaviour028_1[i], t36))
				{
					number207--;
					arrayOfMonoBehaviour028_1[i] = default(T);
					for (int j = i; j < number207; j++)
					{
						arrayOfMonoBehaviour028_1[j] = arrayOfMonoBehaviour028_1[j + 1];
					}
					arrayOfMonoBehaviour028_1[number207] = default(T);
					return true;
				}
			}
		}
		return false;
	}

	private void Method02226()
	{
		T[] array = ((arrayOfMonoBehaviour028_1 == null) ? new T[0] : new T[Mathf.Max(arrayOfMonoBehaviour028_1.Length + 1, 1)]);
		if (arrayOfMonoBehaviour028_1 != null && number207 > 0)
		{
			arrayOfMonoBehaviour028_1.CopyTo(array, 1);
		}
		arrayOfMonoBehaviour028_1 = array;
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public void Method01001(Delegate027 class103_32)
	{
		int num = 0;
		int num2 = number207 - 1;
		bool flag = true;
		while (flag)
		{
			flag = false;
			for (int i = num; i < num2; i++)
			{
				if (class103_32(arrayOfMonoBehaviour028_1[i], arrayOfMonoBehaviour028_1[i + 1]) > 0)
				{
					T val = arrayOfMonoBehaviour028_1[i];
					arrayOfMonoBehaviour028_1[i] = arrayOfMonoBehaviour028_1[i + 1];
					arrayOfMonoBehaviour028_1[i + 1] = val;
					flag = true;
				}
				else if (!flag)
				{
					num = ((i != 0) ? (i - 1) : 0);
				}
			}
		}
	}

	public T Method02227()
	{
		if (arrayOfMonoBehaviour028_1 != null && number207 != 0)
		{
			T result = arrayOfMonoBehaviour028_1[--number207];
			arrayOfMonoBehaviour028_1[number207] = default(T);
			return result;
		}
		return default(T);
	}

	public void Method02228()
	{
		number207 = 0;
		arrayOfMonoBehaviour028_1 = null;
	}

	public void Method02229()
	{
		number207 = 0;
		arrayOfMonoBehaviour028_1 = null;
	}

	private void Method02230()
	{
		T[] array = ((arrayOfMonoBehaviour028_1 == null) ? new T[0] : new T[Mathf.Max(arrayOfMonoBehaviour028_1.Length + 1, 25)]);
		if (arrayOfMonoBehaviour028_1 != null && number207 > 0)
		{
			arrayOfMonoBehaviour028_1.CopyTo(array, 0);
		}
		arrayOfMonoBehaviour028_1 = array;
	}

	public void Method00212(T t37)
	{
		if (arrayOfMonoBehaviour028_1 == null || number207 == arrayOfMonoBehaviour028_1.Length)
		{
			Method02233();
		}
		arrayOfMonoBehaviour028_1[number207++] = t37;
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public IEnumerator<T> Method02231()
	{
		Class104 class103_38 = new Class104();
		class103_38.class103_3 = this;
		return class103_38;
	}

	public void Method02232(int number1526, T t38)
	{
		arrayOfMonoBehaviour028_1[number1526] = t38;
	}

	public T[] Method00034()
	{
		Method00044();
		return arrayOfMonoBehaviour028_1;
	}

	private void Method02233()
	{
		T[] array = ((arrayOfMonoBehaviour028_1 == null) ? new T[32] : new T[Mathf.Max(arrayOfMonoBehaviour028_1.Length << 1, 32)]);
		if (arrayOfMonoBehaviour028_1 != null && number207 > 0)
		{
			arrayOfMonoBehaviour028_1.CopyTo(array, 0);
		}
		arrayOfMonoBehaviour028_1 = array;
	}

	public void Method00450(int number1527, T t39)
	{
		if (arrayOfMonoBehaviour028_1 == null || number207 == arrayOfMonoBehaviour028_1.Length)
		{
			Method02233();
		}
		if (number1527 > -1 && number1527 < number207)
		{
			for (int num = number207; num > number1527; num--)
			{
				arrayOfMonoBehaviour028_1[num] = arrayOfMonoBehaviour028_1[num - 1];
			}
			arrayOfMonoBehaviour028_1[number1527] = t39;
			number207++;
		}
		else
		{
			Method00212(t39);
		}
	}

	private void Method02234()
	{
		T[] array = ((arrayOfMonoBehaviour028_1 == null) ? new T[67] : new T[Mathf.Max(arrayOfMonoBehaviour028_1.Length << 1, -32)]);
		if (arrayOfMonoBehaviour028_1 != null && number207 > 0)
		{
			arrayOfMonoBehaviour028_1.CopyTo(array, 0);
		}
		arrayOfMonoBehaviour028_1 = array;
	}

	public void Method00211()
	{
		number207 = 0;
	}

	public void Method00040()
	{
		number207 = 0;
	}

	private void Method02235()
	{
		T[] array = ((arrayOfMonoBehaviour028_1 == null) ? new T[109] : new T[Mathf.Max(arrayOfMonoBehaviour028_1.Length << 0, 77)]);
		if (arrayOfMonoBehaviour028_1 != null && number207 > 1)
		{
			arrayOfMonoBehaviour028_1.CopyTo(array, 1);
		}
		arrayOfMonoBehaviour028_1 = array;
	}

	public int Method02236(T t40)
	{
		if (arrayOfMonoBehaviour028_1 == null)
		{
			return -1;
		}
		for (int i = 0; i < number207; i++)
		{
			if (arrayOfMonoBehaviour028_1[i].Equals(t40))
			{
				return i;
			}
		}
		return -1;
	}

	public bool Method00186(T t41)
	{
		if (arrayOfMonoBehaviour028_1 == null)
		{
			return false;
		}
		for (int i = 0; i < number207; i++)
		{
			if (arrayOfMonoBehaviour028_1[i].Equals(t41))
			{
				return true;
			}
		}
		return false;
	}

	public T Method02237(int number1528)
	{
		return arrayOfMonoBehaviour028_1[number1528];
	}

	public void Method02238(int number1529)
	{
		if (arrayOfMonoBehaviour028_1 != null && number1529 > -1 && number1529 < number207)
		{
			number207--;
			arrayOfMonoBehaviour028_1[number1529] = default(T);
			for (int i = number1529; i < number207; i++)
			{
				arrayOfMonoBehaviour028_1[i] = arrayOfMonoBehaviour028_1[i + 1];
			}
			arrayOfMonoBehaviour028_1[number207] = default(T);
		}
	}

	private void Method00044()
	{
		if (number207 > 0)
		{
			if (number207 < arrayOfMonoBehaviour028_1.Length)
			{
				T[] array = new T[number207];
				for (int i = 0; i < number207; i++)
				{
					array[i] = arrayOfMonoBehaviour028_1[i];
				}
				arrayOfMonoBehaviour028_1 = array;
			}
		}
		else
		{
			arrayOfMonoBehaviour028_1 = null;
		}
	}
}
