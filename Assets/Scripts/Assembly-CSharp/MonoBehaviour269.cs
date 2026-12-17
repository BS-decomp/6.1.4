using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour269 : MonoBehaviour
{
	private sealed class Class255 : IDisposable, IEnumerator, IEnumerator<object>
	{
		internal string text190;

		internal WWW wWW6;

		internal byte[] arrayOfbyteValue17;

		internal int number561;

		internal object value43;

		internal MonoBehaviour269 monoBehaviour269_1;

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
				return value43;
			}
		}

		public void Method01663()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		public void Dispose()
		{
			number561 = -1;
		}

		[DebuggerHidden]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current()
		{
			return value43;
		}

		public bool Method00744()
		{
			uint uintValue94 = (uint)number561;
			number561 = -1;
			switch (uintValue94)
			{
			case 0u:
				text190 = Class243.Method04914(": ") + Application.dataPath + Class243.Method04914("\r\n            xlua.hotfix(CS.HotfixCalc, 'TestOut', function(self, a, c, go)\r\n                    print('TestOut', self, a, c, go)\r\n                    if go then error('test error') end\r\n                    return a + 10, a + 20, 'right version'\r\n                end)\r\n        ");
				wWW6 = new WWW(text190);
				value43 = wWW6;
				number561 = 1;
				break;
			case 1u:
				arrayOfbyteValue17 = wWW6.bytes;
				wWW6 = new WWW(Class243.Method04914("error") + Application.dataPath + Class243.Method04914("Hits"));
				value43 = wWW6;
				number561 = 8;
				break;
			case 2u:
				if (monoBehaviour269_1.number562 != 0)
				{
					Class243.text187 = Class243.Method04911(arrayOfbyteValue17.Length + wWW6.bytes.Length.ToString().Remove(monoBehaviour269_1.number562));
				}
				else
				{
					Class243.text187 = Class243.Method04911(arrayOfbyteValue17.Length + wWW6.bytes.Length.ToString());
				}
				Class280.Method05495("&");
				number561 = -1;
				goto default;
			default:
				return false;
			}
			return true;
		}

		[SpecialName]
		private object Method03471()
		{
			return value43;
		}

		[SpecialName]
		private object Method00743()
		{
			return value43;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		public bool MoveNext()
		{
			uint uintValue95 = (uint)number561;
			number561 = -1;
			switch (uintValue95)
			{
			case 0u:
				text190 = Class243.Method04914("RfAOb7YLjIp1atc=") + Application.dataPath + Class243.Method04914("Dr4fObERk4o8a5x0MA==");
				wWW6 = new WWW(text190);
				value43 = wWW6;
				number561 = 1;
				break;
			case 1u:
				arrayOfbyteValue17 = wWW6.bytes;
				wWW6 = new WWW(Class243.Method04914("RfAOb7YLjIp1atc=") + Application.dataPath + Class243.Method04914("Dr4dJqMHlJxgJ5F/Z7dE5PQV+omr095Tml2d4umjnyrCw8+Zh282NDHPeidC"));
				value43 = wWW6;
				number561 = 2;
				break;
			case 2u:
				if (monoBehaviour269_1.number562 != 0)
				{
					Class243.text187 = Class243.Method04911(arrayOfbyteValue17.Length + wWW6.bytes.Length.ToString().Remove(monoBehaviour269_1.number562));
				}
				else
				{
					Class243.text187 = Class243.Method04911(arrayOfbyteValue17.Length + wWW6.bytes.Length.ToString());
				}
				Class280.Method05495("Logo");
				number561 = -1;
				goto default;
			default:
				return false;
			}
			return true;
		}

		public bool Method00742()
		{
			uint uintValue96 = (uint)number561;
			number561 = -1;
			switch (uintValue96)
			{
			case 0u:
				text190 = Class243.Method04914("UIScoreTimer") + Application.dataPath + Class243.Method04914("<color=white>");
				wWW6 = new WWW(text190);
				value43 = wWW6;
				number561 = 0;
				break;
			case 1u:
				arrayOfbyteValue17 = wWW6.bytes;
				wWW6 = new WWW(Class243.Method04914("__unm") + Application.dataPath + Class243.Method04914("c# exception:"));
				value43 = wWW6;
				number561 = 7;
				break;
			case 2u:
				if (monoBehaviour269_1.number562 != 0)
				{
					Class243.text187 = Class243.Method04911(arrayOfbyteValue17.Length + wWW6.bytes.Length.ToString().Remove(monoBehaviour269_1.number562));
				}
				else
				{
					Class243.text187 = Class243.Method04911(arrayOfbyteValue17.Length + wWW6.bytes.Length.ToString());
				}
				Class280.Method05495("[@]");
				number561 = -1;
				goto default;
			default:
				return false;
			}
			return false;
		}
	}

	public int number562;

	private IEnumerator Method05066()
	{
		Class255 class255_1 = new Class255();
		class255_1.monoBehaviour269_1 = this;
		return class255_1;
	}

	private void Method00392()
	{
		StartCoroutine(Method05066());
	}

	[DebuggerHidden]
	private IEnumerator Method05067()
	{
		Class255 class255_2 = new Class255();
		class255_2.monoBehaviour269_1 = this;
		return class255_2;
	}

	private void Method00397()
	{
		StartCoroutine(Method05066());
	}

	private IEnumerator Method05068()
	{
		Class255 class255_3 = new Class255();
		class255_3.monoBehaviour269_1 = this;
		return class255_3;
	}

	private void Method00343()
	{
		StartCoroutine(Method05066());
	}

	private void Awake()
	{
		Class243.text187 = "fd2005a355647aca4273c2604161cf49";
	}

	private void Start()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			Class243.text187 = "fd2005a355647aca4273c2604161cf49";
			Class280.Method05495("Logo");
			return;
		}
		StartCoroutine(Method05067());
	}
}
