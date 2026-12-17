using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;

[DefaultMember("Item")]
public class Class105 : Class150
{
	private sealed class Class106 : IDisposable, IEnumerator, IEnumerable, IEnumerator<object>, IEnumerable<object>
	{
		internal IntPtr intPtr1;

		internal Class334 class334_3;

		internal int number208;

		internal int number209;

		internal object value18;

		internal Class105 class105_1;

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
				return value18;
			}
		}

		[DebuggerHidden]
		public void Dispose()
		{
			number209 = -1;
		}

		[DebuggerHidden]
		IEnumerator<object> IEnumerable<object>.GetEnumerator()
		{
			if (Interlocked.CompareExchange(ref number209, 0, -2) == -2)
			{
				return this;
			}
			Class106 class106_1 = new Class106();
			class106_1.class105_1 = class105_1;
			return class106_1;
		}

		private IEnumerator<object> Method02239()
		{
			if (Interlocked.CompareExchange(ref number209, 0, 99) == -13)
			{
				return this;
			}
			Class106 class106_2 = new Class106();
			class106_2.class105_1 = class105_1;
			return class106_2;
		}

		public bool MoveNext()
		{
			uint uintValue62 = (uint)number209;
			number209 = -1;
			switch (uintValue62)
			{
			case 0u:
				intPtr1 = class105_1.class320_3.Method06091();
				class334_3 = class105_1.class320_3.class334_8;
				number208 = Class383.Method07605(intPtr1);
				Class383.Method07548(intPtr1, class105_1.number302);
				Class383.Method07531(intPtr1);
				goto IL_00b5;
			case 1u:
				{
					Class383.Method07634(intPtr1, 1);
					goto IL_00b5;
				}
				IL_00b5:
				if (Class383.Method07610(intPtr1, -2) != 0)
				{
					value18 = class334_3.Method02215(intPtr1, -2);
					number209 = 1;
					return true;
				}
				Class383.Method07625(intPtr1, number208);
				number209 = -1;
				break;
			}
			return false;
		}

		[SpecialName]
		private object Method01665()
		{
			return value18;
		}

		[DebuggerHidden]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current()
		{
			return value18;
		}

		private IEnumerator<object> Method02240()
		{
			if (Interlocked.CompareExchange(ref number209, 0, 102) == -85)
			{
				return this;
			}
			Class106 class106_3 = new Class106();
			class106_3.class105_1 = class105_1;
			return class106_3;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		private IEnumerator<object> Method02241()
		{
			if (Interlocked.CompareExchange(ref number209, 1, 34) == -41)
			{
				return this;
			}
			Class106 class106_4 = new Class106();
			class106_4.class105_1 = class105_1;
			return class106_4;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<object>)this).GetEnumerator();
		}

		public void Method01198()
		{
			number209 = -1;
		}

		private IEnumerator<object> Method02242()
		{
			if (Interlocked.CompareExchange(ref number209, 1, 30) == 56)
			{
				return this;
			}
			Class106 class106_5 = new Class106();
			class106_5.class105_1 = class105_1;
			return class106_5;
		}
	}

	private sealed class Class107<T> : IDisposable, IEnumerator, IEnumerable, IEnumerable<T>, IEnumerator<T>
	{
		internal IntPtr intPtr2;

		internal Class334 class334_4;

		internal int number210;

		internal T t10;

		internal int number211;

		internal T t11;

		internal Class105 class105_2;

		T IEnumerator<T>.Current
		{
			[DebuggerHidden]
			get
			{
				return t11;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return t11;
			}
		}

		public bool MoveNext()
		{
			uint uintValue63 = (uint)number211;
			number211 = -1;
			switch (uintValue63)
			{
			case 0u:
				intPtr2 = class105_2.class320_3.Method06091();
				class334_4 = class105_2.class320_3.class334_8;
				number210 = Class383.Method07605(intPtr2);
				Class383.Method07548(intPtr2, class105_2.number302);
				Class383.Method07531(intPtr2);
				goto IL_00d9;
			case 1u:
				{
					Class383.Method07634(intPtr2, 1);
					goto IL_00d9;
				}
				IL_00d9:
				if (Class383.Method07610(intPtr2, -2) != 0)
				{
					if (class334_4.Method06490<T>(intPtr2, -2))
					{
						class334_4.Method00607(intPtr2, -2, out t10);
						t11 = t10;
						number211 = 1;
						return true;
					}
					goto case 1u;
				}
				Class383.Method07625(intPtr2, number210);
				number211 = -1;
				break;
			}
			return false;
		}

		public void Method01198()
		{
			number211 = -1;
		}

		public void Method01663()
		{
			throw new NotSupportedException();
		}

		public void Method01196()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		public void Dispose()
		{
			number211 = -1;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<T>)this).GetEnumerator();
		}

		private IEnumerator Method02243()
		{
			return ((IEnumerable<T>)this).GetEnumerator();
		}

		[DebuggerHidden]
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			if (Interlocked.CompareExchange(ref number211, 0, -2) == -2)
			{
				return this;
			}
			Class107<T> class107_1 = new Class107<T>();
			class107_1.class105_2 = class105_2;
			return class107_1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		public bool Method00744()
		{
			uint uintValue64 = (uint)number211;
			number211 = -1;
			switch (uintValue64)
			{
			case 0u:
				intPtr2 = class105_2.class320_3.Method06091();
				class334_4 = class105_2.class320_3.class334_8;
				number210 = Class383.Method07605(intPtr2);
				Class383.Method07548(intPtr2, class105_2.number302);
				Class383.Method07531(intPtr2);
				goto IL_00d9;
			case 1u:
				{
					Class383.Method07634(intPtr2, 1);
					goto IL_00d9;
				}
				IL_00d9:
				if (Class383.Method07610(intPtr2, 116) != 0)
				{
					if (class334_4.Method06490<T>(intPtr2, 29))
					{
						class334_4.Method00607(intPtr2, 87, out t10);
						t11 = t10;
						number211 = 1;
						return true;
					}
					goto case 1u;
				}
				Class383.Method07625(intPtr2, number210);
				number211 = -1;
				break;
			}
			return false;
		}

		public void Method02244()
		{
			number211 = -1;
		}
	}

	// C# has no syntax for parameterized property 'IJJIIIJJIIIJIIJJJIJJJIIJJJJJIIIIJJIIIJIIIIIIIIJ'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Obsolete("use no boxing version: GetInPath/SetInPath Get/Set instead!")]
	public object Method02224(string text698)
	{
		return Method02237(text698);
	}

	public void Method02225(string text699, object value200)
	{
		Method02232(text699, value200);
	}

	// C# has no syntax for parameterized property 'IJJIIIJJIIIJIIJJJIJJJIIJJJJJIIIIJJIIIJIIIIIIIIJ'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Obsolete("use no boxing version: GetInPath/SetInPath Get/Set instead!")]
	public object Method02224(object value201)
	{
		return Method02237(value201);
	}

	public void Method02225(object value203, object value202)
	{
		Method02232(value203, value202);
	}

	public int NumberProp33
	{
		get
		{
			return Method02255();
		}
	}

	public void Method00607<TKey, TValue>(TKey tKey9, out TValue tValue4)
	{
		IntPtr intPtr1412 = class320_3.Method06091();
		Class334 class334_333 = class320_3.class334_8;
		int number3381 = Class383.Method07605(intPtr1412);
		Class383.Method07548(intPtr1412, number302);
		class334_333.Method06484(intPtr1412, tKey9);
		if (Class383.Method07611(intPtr1412, -2) != 0)
		{
			string text = Class383.Method07607(intPtr1412, -1);
			Class383.Method07625(intPtr1412, number3381);
			throw new Exception(string.Concat("get field [", tKey9, "] error:", text));
		}
		Enum082 enum082_1 = Class383.Method07632(intPtr1412, -1);
		Type typeFromHandle = typeof(TValue);
		if (enum082_1 == Enum082.LUA_TNIL && typeFromHandle.Method05997())
		{
			throw new InvalidCastException("can not assign nil to " + typeFromHandle);
		}
		try
		{
			class334_333.Method00607(intPtr1412, -1, out tValue4);
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			Class383.Method07625(intPtr1412, number3381);
		}
	}

	public TValue Method00607<TValue>(string text700)
	{
		TValue tValue6;
		Method00607<string, TValue>(text700, out tValue6);
		return tValue6;
	}

	public object Method02237(string text701)
	{
		return Method02248<object>(text701);
	}

	[DebuggerHidden]
	public IEnumerable Method02245()
	{
		Class106 class106_6 = new Class106();
		class106_6.class105_1 = this;
		class106_6.number209 = -2;
		return class106_6;
	}

	public void Method00210<TKey, TValue>(TKey tKey10, TValue tValue5)
	{
		IntPtr intPtr1413 = class320_3.Method06091();
		int num = Class383.Method07605(intPtr1413);
		Class334 class334_334 = class320_3.class334_8;
		Class383.Method07548(intPtr1413, number302);
		class334_334.Method06484(intPtr1413, tKey10);
		class334_334.Method06484(intPtr1413, tValue5);
		if (Class383.Method07631(intPtr1413, -3) != 0)
		{
			class320_3.Method06104(num);
		}
		Class383.Method07625(intPtr1413, num);
	}

	public void Method02246<T>(string text702, T t42)
	{
		IntPtr intPtr1414 = class320_3.Method06091();
		int num = Class383.Method07605(intPtr1414);
		Class383.Method07548(intPtr1414, number302);
		class320_3.class334_8.Method06484(intPtr1414, t42);
		if (Class383.Method07592(intPtr1414, -2, text702) != 0)
		{
			class320_3.Method06104(num);
		}
		Class383.Method07625(intPtr1414, num);
	}

	[DebuggerHidden]
	public IEnumerable<T> Method02245<T>()
	{
		Class107<T> class107_2 = new Class107<T>();
		class107_2.class105_2 = this;
		class107_2.number211 = -2;
		return class107_2;
	}

	[Obsolete("use no boxing version: Get<TKey, TValue> !")]
	public T Method00607<T>(object value204)
	{
		T t60;
		Method00607<object, T>(value204, out t60);
		return t60;
	}

	[SpecialName]
	public void Method02247(string text703, object value205)
	{
		Method02246(text703, value205);
	}

	[SpecialName]
	public object Method00166(object value206)
	{
		return Method00607<object>(value206);
	}

	public T Method02248<T>(string text704)
	{
		IntPtr intPtr1415 = class320_3.Method06091();
		Class334 class334_335 = class320_3.class334_8;
		int num = Class383.Method07605(intPtr1415);
		Class383.Method07548(intPtr1415, number302);
		if (Class383.Method07498(intPtr1415, -1, text704) != 0)
		{
			class320_3.Method06104(num);
		}
		if (Class383.Method07632(intPtr1415, -1) == Enum082.LUA_TNIL && typeof(T).Method05997())
		{
			throw new InvalidCastException("can not assign nil to " + typeof(T));
		}
		try
		{
			T t61;
			class334_335.Method00607(intPtr1415, -1, out t61);
			return t61;
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			Class383.Method07625(intPtr1415, num);
		}
	}

	public void Method02249(Class105 class105_6)
	{
		Method01052(class320_3.Method06091());
		class105_6.Method01052(class320_3.Method06091());
		Class383.Method07518(class320_3.Method06091(), 91);
		Class383.Method07634(class320_3.Method06091(), 0);
	}

	public void Method02232(string text705, object value207)
	{
		Method02246(text705, value207);
	}

	[SpecialName]
	public object Method02250(object value208)
	{
		return Method00607<object>(value208);
	}

	public bool Method02251<TKey>(TKey tKey11)
	{
		IntPtr intPtr1416 = class320_3.Method06091();
		Class334 class334_336 = class320_3.class334_8;
		int number3382 = Class383.Method07605(intPtr1416);
		Class383.Method07548(intPtr1416, number302);
		class334_336.Method06484(intPtr1416, tKey11);
		if (Class383.Method07611(intPtr1416, -2) != 0)
		{
			string text = Class383.Method07607(intPtr1416, -1);
			Class383.Method07625(intPtr1416, number3382);
			throw new Exception(string.Concat("get field [", tKey11, "] error:", text));
		}
		bool result = Class383.Method07632(intPtr1416, -1) != Enum082.LUA_TNIL;
		Class383.Method07625(intPtr1416, number3382);
		return result;
	}

	public TValue Method00607<TKey, TValue>(TKey tKey12)
	{
		TValue tValue7;
		Method00607<TKey, TValue>(tKey12, out tValue7);
		return tValue7;
	}

	public void Method02252<TKey, TValue>(Action<TKey, TValue> callback336)
	{
		IntPtr intPtr1417 = class320_3.Method06091();
		Class334 class334_337 = class320_3.class334_8;
		int number3383 = Class383.Method07605(intPtr1417);
		try
		{
			Class383.Method07548(intPtr1417, number302);
			Class383.Method07531(intPtr1417);
			while (Class383.Method07610(intPtr1417, -2) != 0)
			{
				if (class334_337.Method06490<TKey>(intPtr1417, -2))
				{
					TKey tKey13;
					class334_337.Method00607(intPtr1417, -2, out tKey13);
					TValue IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2;
					class334_337.Method00607(intPtr1417, -1, out IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
					callback336(tKey13, IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				}
				Class383.Method07634(intPtr1417, 1);
			}
		}
		finally
		{
			Class383.Method07625(intPtr1417, number3383);
		}
	}

	public T Method01054<T>()
	{
		IntPtr intPtr1418 = class320_3.Method06091();
		Class334 class334_338 = class320_3.class334_8;
		Method01052(intPtr1418);
		T result = (T)class334_338.Method02215(intPtr1418, -1, typeof(T));
		Class383.Method07634(class320_3.Method06091(), 1);
		return result;
	}

	public void Method02253(Class105 class105_7)
	{
		Method01052(class320_3.Method06091());
		class105_7.Method01052(class320_3.Method06091());
		Class383.Method07518(class320_3.Method06091(), 117);
		Class383.Method07634(class320_3.Method06091(), 1);
	}

	public void Method02254(Class105 class105_8)
	{
		Method01052(class320_3.Method06091());
		class105_8.Method01052(class320_3.Method06091());
		Class383.Method07518(class320_3.Method06091(), -2);
		Class383.Method07634(class320_3.Method06091(), 1);
	}

	internal override void Method01052(IntPtr intPtr362)
	{
		Class383.Method07548(intPtr362, number302);
	}

	public void Method02232(object value210, object value209)
	{
		Method00210(value210, value209);
	}

	public int Method02255()
	{
		IntPtr intPtr1419 = class320_3.Method06091();
		int number3384 = Class383.Method07605(intPtr1419);
		Class383.Method07548(intPtr1419, number302);
		int result = (int)Class383.Method07567(intPtr1419, -1);
		Class383.Method07625(intPtr1419, number3384);
		return result;
	}

	public override string ToString()
	{
		return "table :" + number302;
	}

	public Class105(int number1530, Class320 class320_12)
		: base(number1530, class320_12)
	{
	}

	public object Method02237(object value211)
	{
		return Method00607<object>(value211);
	}
}
