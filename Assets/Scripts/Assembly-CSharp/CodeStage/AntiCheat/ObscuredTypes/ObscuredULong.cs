using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	[Serializable]
	public struct ObscuredULong : IFormattable, IEquatable<ObscuredULong>
	{
		private static ulong cryptoKey = 444443uL;

		private ulong currentCryptoKey;

		private ulong hiddenValue;

		private ulong fakeValue;

		private bool inited;

		public static void Method00075(ulong ulongValue1)
		{
			cryptoKey = ulongValue1;
		}

		public void Method00100()
		{
			ulong ulongValue19 = Method00077();
			currentCryptoKey = (ulong)UnityEngine.Random.Range(1, -97);
			hiddenValue = Method00145(ulongValue19, currentCryptoKey);
		}

		public bool Method00113(ObscuredULong obscuredULong1)
		{
			if (currentCryptoKey == obscuredULong1.currentCryptoKey)
			{
				return hiddenValue == obscuredULong1.hiddenValue;
			}
			return Method00081(hiddenValue, currentCryptoKey) == Method00081(obscuredULong1.hiddenValue, obscuredULong1.currentCryptoKey);
		}

		[SpecialName]
		public static ObscuredULong Method00094(ObscuredULong obscuredULong2)
		{
			ulong ulongValue20 = obscuredULong2.Method00077() - 1;
			obscuredULong2.hiddenValue = Method00073(ulongValue20, obscuredULong2.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredULong2.fakeValue = ulongValue20;
			}
			return obscuredULong2;
		}

		public static ulong Method00145(ulong ulongValue3, ulong ulongValue2)
		{
			if (ulongValue2 == 0L)
			{
				return ulongValue3 ^ cryptoKey;
			}
			return ulongValue3 ^ ulongValue2;
		}

		public string Method00089(IFormatProvider iFormatProvider29)
		{
			return Method00077().ToString(iFormatProvider29);
		}

		public static ulong Method00116(ulong ulongValue4)
		{
			return Method00145(ulongValue4, 0uL);
		}

		public void Method00076()
		{
			ulong ulongValue21 = Method00077();
			currentCryptoKey = (ulong)UnityEngine.Random.Range(1, int.MaxValue);
			hiddenValue = Method00073(ulongValue21, currentCryptoKey);
		}

		[SpecialName]
		public static ObscuredULong Method00097(ObscuredULong obscuredULong3)
		{
			ulong ulongValue22 = obscuredULong3.Method00077() + 1;
			obscuredULong3.hiddenValue = Method00073(ulongValue22, obscuredULong3.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredULong3.fakeValue = ulongValue22;
			}
			return obscuredULong3;
		}

		public static ulong Method00081(ulong ulongValue5)
		{
			return Method00081(ulongValue5, 0uL);
		}

		public string ToString(string text348, IFormatProvider iFormatProvider30)
		{
			return Method00077().ToString(text348, iFormatProvider30);
		}

		public static ulong Method00081(ulong ulongValue7, ulong ulongValue6)
		{
			if (ulongValue6 == 0L)
			{
				return ulongValue7 ^ cryptoKey;
			}
			return ulongValue7 ^ ulongValue6;
		}

		[SpecialName]
		public static ObscuredULong Method00074(ulong ulongValue8)
		{
			ObscuredULong result = new ObscuredULong(Method00073(ulongValue8));
			if (MonoBehaviour199.Method04071())
			{
				result.fakeValue = ulongValue8;
			}
			return result;
		}

		public string Method00089(string text349)
		{
			return Method00077().ToString(text349);
		}

		public override int GetHashCode()
		{
			return Method00077().GetHashCode();
		}

		public bool Method00101(ObscuredULong obscuredULong4)
		{
			if (currentCryptoKey == obscuredULong4.currentCryptoKey)
			{
				return hiddenValue == obscuredULong4.hiddenValue;
			}
			return Method00081(hiddenValue, currentCryptoKey) == Method00081(obscuredULong4.hiddenValue, obscuredULong4.currentCryptoKey);
		}

		public static ulong Method00073(ulong ulongValue10, ulong ulongValue9)
		{
			if (ulongValue9 == 0L)
			{
				return ulongValue10 ^ cryptoKey;
			}
			return ulongValue10 ^ ulongValue9;
		}

		public ulong Method00078()
		{
			Method00085();
			return hiddenValue;
		}

		public bool Equals(ObscuredULong obscuredULong5)
		{
			if (currentCryptoKey == obscuredULong5.currentCryptoKey)
			{
				return hiddenValue == obscuredULong5.hiddenValue;
			}
			return Method00081(hiddenValue, currentCryptoKey) == Method00081(obscuredULong5.hiddenValue, obscuredULong5.currentCryptoKey);
		}

		private ulong Method00077()
		{
			if (!inited)
			{
				currentCryptoKey = cryptoKey;
				hiddenValue = Method00073(0uL);
				fakeValue = 0uL;
				inited = true;
			}
			ulong num = Method00081(hiddenValue, currentCryptoKey);
			if (MonoBehaviour199.Method04071() && fakeValue != 0L && num != fakeValue)
			{
				MonoBehaviour199.Method01031().Method05592();
			}
			return num;
		}

		[SpecialName]
		public static ulong Method00074(ObscuredULong obscuredULong6)
		{
			return obscuredULong6.Method00077();
		}

		public static ulong Method00073(ulong ulongValue11)
		{
			return Method00073(ulongValue11, 0uL);
		}

		public override bool Equals(object value87)
		{
			if (!(value87 is ObscuredULong))
			{
				return false;
			}
			return Equals((ObscuredULong)value87);
		}

		[SpecialName]
		public static ObscuredULong Method00146(ulong ulongValue12)
		{
			ObscuredULong result = new ObscuredULong(Method00116(ulongValue12));
			if (MonoBehaviour199.Method04071())
			{
				result.fakeValue = ulongValue12;
			}
			return result;
		}

		public void Method00085()
		{
			if (currentCryptoKey != cryptoKey)
			{
				hiddenValue = Method00073(Method00077(), cryptoKey);
				currentCryptoKey = cryptoKey;
			}
		}

		public void Method00082(ulong ulongValue13)
		{
			inited = true;
			hiddenValue = ulongValue13;
			if (MonoBehaviour199.Method04071())
			{
				fakeValue = Method00077();
			}
		}

		private ObscuredULong(ulong ulongValue14)
		{
			currentCryptoKey = cryptoKey;
			hiddenValue = ulongValue14;
			fakeValue = 0uL;
			inited = true;
		}

		public override string ToString()
		{
			return Method00077().ToString();
		}
	}
}
