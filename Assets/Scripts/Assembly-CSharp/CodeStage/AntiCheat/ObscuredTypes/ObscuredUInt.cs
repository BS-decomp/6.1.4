using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	[Serializable]
	public struct ObscuredUInt : IFormattable, IEquatable<ObscuredUInt>
	{
		private static uint cryptoKey = 240513u;

		private uint currentCryptoKey;

		private uint hiddenValue;

		private uint fakeValue;

		private bool inited;

		public void Method00076()
		{
			uint uintValue42 = Method00077();
			currentCryptoKey = (uint)UnityEngine.Random.Range(1, int.MaxValue);
			hiddenValue = Method00073(uintValue42, currentCryptoKey);
		}

		[SpecialName]
		public static ObscuredUInt Method00074(uint uintValue7)
		{
			ObscuredUInt result = new ObscuredUInt(Method00073(uintValue7));
			if (MonoBehaviour199.Method04071())
			{
				result.fakeValue = uintValue7;
			}
			return result;
		}

		[SpecialName]
		public static ObscuredUInt Method00097(ObscuredUInt obscuredUInt1)
		{
			uint uintValue43 = obscuredUInt1.Method00077() + 1;
			obscuredUInt1.hiddenValue = Method00073(uintValue43, obscuredUInt1.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredUInt1.fakeValue = uintValue43;
			}
			return obscuredUInt1;
		}

		public string Method00103()
		{
			return Method00077().ToString();
		}

		public override bool Equals(object value86)
		{
			if (!(value86 is ObscuredUInt))
			{
				return false;
			}
			return Equals((ObscuredUInt)value86);
		}

		private uint Method00077()
		{
			if (!inited)
			{
				currentCryptoKey = cryptoKey;
				hiddenValue = Method00073(0u);
				fakeValue = 0u;
				inited = true;
			}
			uint num = Method00081(hiddenValue, currentCryptoKey);
			if (MonoBehaviour199.Method04071() && fakeValue != 0 && num != fakeValue)
			{
				MonoBehaviour199.Method01031().Method05592();
			}
			return num;
		}

		public static uint Method00081(uint uintValue8)
		{
			return Method00081(uintValue8, 0u);
		}

		public static uint Method00107(uint uintValue9)
		{
			return Method00081(uintValue9, 1u);
		}

		public static uint Method00073(uint uintValue11, uint uintValue10)
		{
			if (uintValue10 == 0)
			{
				return uintValue11 ^ cryptoKey;
			}
			return uintValue11 ^ uintValue10;
		}

		public void Method00082(uint uintValue12)
		{
			inited = true;
			hiddenValue = uintValue12;
			if (MonoBehaviour199.Method04071())
			{
				fakeValue = Method00077();
			}
		}

		public void Method00142()
		{
			uint uintValue44 = Method00077();
			currentCryptoKey = (uint)UnityEngine.Random.Range(1, 135);
			hiddenValue = Method00073(uintValue44, currentCryptoKey);
		}

		public string Method00117()
		{
			return Method00077().ToString();
		}

		public static uint Method00073(uint uintValue13)
		{
			return Method00073(uintValue13, 0u);
		}

		[SpecialName]
		public static ObscuredUInt Method00094(ObscuredUInt obscuredUInt2)
		{
			uint uintValue45 = obscuredUInt2.Method00077() - 1;
			obscuredUInt2.hiddenValue = Method00073(uintValue45, obscuredUInt2.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredUInt2.fakeValue = uintValue45;
			}
			return obscuredUInt2;
		}

		public string Method00089(IFormatProvider iFormatProvider27)
		{
			return Method00077().ToString(iFormatProvider27);
		}

		public uint Method00078()
		{
			Method00085();
			return hiddenValue;
		}

		public void Method00085()
		{
			if (currentCryptoKey != cryptoKey)
			{
				hiddenValue = Method00073(Method00077(), cryptoKey);
				currentCryptoKey = cryptoKey;
			}
		}

		public override int GetHashCode()
		{
			return Method00077().GetHashCode();
		}

		public bool Equals(ObscuredUInt obscuredUInt3)
		{
			if (currentCryptoKey == obscuredUInt3.currentCryptoKey)
			{
				return hiddenValue == obscuredUInt3.hiddenValue;
			}
			return Method00081(hiddenValue, currentCryptoKey) == Method00081(obscuredUInt3.hiddenValue, obscuredUInt3.currentCryptoKey);
		}

		[SpecialName]
		public static ObscuredInt Method00105(ObscuredUInt obscuredUInt4)
		{
			return ObscuredInt.Method00074((int)obscuredUInt4.Method00077());
		}

		public string ToString(string text346, IFormatProvider iFormatProvider28)
		{
			return Method00077().ToString(text346, iFormatProvider28);
		}

		public static void Method00075(uint uintValue14)
		{
			cryptoKey = uintValue14;
		}

		public override string ToString()
		{
			return Method00077().ToString();
		}

		public string Method00089(string text347)
		{
			return Method00077().ToString(text347);
		}

		private ObscuredUInt(uint uintValue15)
		{
			currentCryptoKey = cryptoKey;
			hiddenValue = uintValue15;
			fakeValue = 0u;
			inited = true;
		}

		public static uint Method00143(uint uintValue16)
		{
			return Method00081(uintValue16, 1u);
		}

		[SpecialName]
		public static ObscuredInt Method00144(ObscuredUInt obscuredUInt5)
		{
			return ObscuredInt.Method00074((int)obscuredUInt5.Method00077());
		}

		public static uint Method00081(uint uintValue18, uint uintValue17)
		{
			if (uintValue17 == 0)
			{
				return uintValue18 ^ cryptoKey;
			}
			return uintValue18 ^ uintValue17;
		}

		[SpecialName]
		public static uint Method00074(ObscuredUInt obscuredUInt6)
		{
			return obscuredUInt6.Method00077();
		}
	}
}
