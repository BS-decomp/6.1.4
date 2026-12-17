using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[Attribute009(Enum008.No)]
public class MonoBehaviour420 : MonoBehaviour
{
	private sealed class Class373 : IDisposable, IEnumerator, IEnumerator<object>
	{
		internal object value56;

		internal Action callback241;

		internal int number913;

		internal object value57;

		internal object value58;

		internal Action callback242;

		internal MonoBehaviour420 monoBehaviour420_1;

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
				return value57;
			}
		}

		[SpecialName]
		private object Method03245()
		{
			return value57;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current()
		{
			return value57;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			number913 = -1;
		}

		[SpecialName]
		private object Method03471()
		{
			return value57;
		}

		public void Method01663()
		{
			throw new NotSupportedException();
		}

		public bool MoveNext()
		{
			uint uintValue108 = (uint)number913;
			number913 = -1;
			switch (uintValue108)
			{
			case 0u:
				if (value56 is IEnumerator)
				{
					value57 = monoBehaviour420_1.StartCoroutine((IEnumerator)value56);
					number913 = 1;
				}
				else
				{
					value57 = value56;
					number913 = 2;
				}
				return true;
			case 1u:
			case 2u:
				callback241();
				number913 = -1;
				break;
			}
			return false;
		}

		public void Method01957()
		{
			number913 = -1;
		}

		[SpecialName]
		private object Method01199()
		{
			return value57;
		}
	}

	private IEnumerator Method07190(object value363, Action callback519)
	{
		Class373 class373_1 = new Class373();
		class373_1.value56 = value363;
		class373_1.callback241 = callback519;
		class373_1.value58 = value363;
		class373_1.callback242 = callback519;
		class373_1.monoBehaviour420_1 = this;
		return class373_1;
	}

	public void Method07191(object value364, Action callback520)
	{
		StartCoroutine(Method07195(value364, callback520));
	}

	private IEnumerator Method07192(object value365, Action callback521)
	{
		Class373 class373_2 = new Class373();
		class373_2.value56 = value365;
		class373_2.callback241 = callback521;
		class373_2.value58 = value365;
		class373_2.callback242 = callback521;
		class373_2.monoBehaviour420_1 = this;
		return class373_2;
	}

	public void Method07193(object value366, Action callback522)
	{
		StartCoroutine(Method07198(value366, callback522));
	}

	public void Method07194(object value367, Action callback523)
	{
		StartCoroutine(Method07190(value367, callback523));
	}

	[DebuggerHidden]
	private IEnumerator Method07195(object value368, Action callback524)
	{
		Class373 class373_3 = new Class373();
		class373_3.value56 = value368;
		class373_3.callback241 = callback524;
		class373_3.value58 = value368;
		class373_3.callback242 = callback524;
		class373_3.monoBehaviour420_1 = this;
		return class373_3;
	}

	public void Method07196(object value369, Action callback525)
	{
		StartCoroutine(Method07192(value369, callback525));
	}

	private IEnumerator Method07197(object value370, Action callback526)
	{
		Class373 class373_4 = new Class373();
		class373_4.value56 = value370;
		class373_4.callback241 = callback526;
		class373_4.value58 = value370;
		class373_4.callback242 = callback526;
		class373_4.monoBehaviour420_1 = this;
		return class373_4;
	}

	private IEnumerator Method07198(object value371, Action callback527)
	{
		Class373 class373_5 = new Class373();
		class373_5.value56 = value371;
		class373_5.callback241 = callback527;
		class373_5.value58 = value371;
		class373_5.callback242 = callback527;
		class373_5.monoBehaviour420_1 = this;
		return class373_5;
	}
}
