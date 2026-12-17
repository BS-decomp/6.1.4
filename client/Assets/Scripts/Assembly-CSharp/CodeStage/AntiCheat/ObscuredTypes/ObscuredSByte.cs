using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	[Serializable]
	public struct ObscuredSByte : IFormattable, IEquatable<ObscuredSByte>
	{
		private static sbyte cryptoKey = 112;

		private sbyte currentCryptoKey;

		private sbyte hiddenValue;

		private sbyte fakeValue;

		private bool inited;

		public string Method00108(string text328, IFormatProvider iFormatProvider20)
		{
			return Method00077().ToString(text328, iFormatProvider20);
		}

		public bool Method00127(object value81)
		{
			if (!(value81 is ObscuredSByte))
			{
				return false;
			}
			return Equals((ObscuredSByte)value81);
		}

		public override int GetHashCode()
		{
			return Method00077().GetHashCode();
		}

		public static sbyte Method00099(sbyte sbyteValue2, sbyte sbyteValue1)
		{
			if (sbyteValue1 == 0)
			{
				return (sbyte)(sbyteValue2 ^ cryptoKey);
			}
			return (sbyte)(sbyteValue2 ^ sbyteValue1);
		}

		[SpecialName]
		public static sbyte Method00074(ObscuredSByte obscuredSByte1)
		{
			return obscuredSByte1.Method00077();
		}

		public void Method00128()
		{
			if (currentCryptoKey != cryptoKey)
			{
				hiddenValue = Method00090(Method00077(), cryptoKey);
				currentCryptoKey = cryptoKey;
			}
		}

		public string ToString(string text329, IFormatProvider iFormatProvider21)
		{
			return Method00077().ToString(text329, iFormatProvider21);
		}

		private sbyte Method00077()
		{
			if (!inited)
			{
				currentCryptoKey = cryptoKey;
				hiddenValue = Method00090(0);
				fakeValue = 0;
				inited = true;
			}
			sbyte b = Method00090(hiddenValue, currentCryptoKey);
			if (MonoBehaviour199.Method04071() && fakeValue != 0 && b != fakeValue)
			{
				MonoBehaviour199.Method01031().Method05592();
			}
			return b;
		}

		[SpecialName]
		public static ObscuredSByte Method00094(ObscuredSByte obscuredSByte2)
		{
			sbyte sbyteValue14 = (sbyte)(obscuredSByte2.Method00077() - 1);
			obscuredSByte2.hiddenValue = Method00090(sbyteValue14, obscuredSByte2.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredSByte2.fakeValue = sbyteValue14;
			}
			return obscuredSByte2;
		}

		public sbyte Method00078()
		{
			Method00085();
			return hiddenValue;
		}

		public string Method00089(string text330)
		{
			return Method00077().ToString(text330);
		}

		[SpecialName]
		public static ObscuredSByte Method00074(sbyte sbyteValue3)
		{
			ObscuredSByte result = new ObscuredSByte(Method00090(sbyteValue3));
			if (MonoBehaviour199.Method04071())
			{
				result.fakeValue = sbyteValue3;
			}
			return result;
		}

		public void Method00082(sbyte sbyteValue4)
		{
			inited = true;
			hiddenValue = sbyteValue4;
			if (MonoBehaviour199.Method04071())
			{
				fakeValue = Method00077();
			}
		}

		[SpecialName]
		public static ObscuredSByte Method00097(ObscuredSByte obscuredSByte3)
		{
			sbyte sbyteValue15 = (sbyte)(obscuredSByte3.Method00077() + 1);
			obscuredSByte3.hiddenValue = Method00090(sbyteValue15, obscuredSByte3.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredSByte3.fakeValue = sbyteValue15;
			}
			return obscuredSByte3;
		}

		private ObscuredSByte(sbyte sbyteValue5)
		{
			currentCryptoKey = cryptoKey;
			hiddenValue = sbyteValue5;
			fakeValue = 0;
			inited = true;
		}

		public override bool Equals(object value82)
		{
			if (!(value82 is ObscuredSByte))
			{
				return false;
			}
			return Equals((ObscuredSByte)value82);
		}

		public void Method00085()
		{
			if (currentCryptoKey != cryptoKey)
			{
				hiddenValue = Method00090(Method00077(), cryptoKey);
				currentCryptoKey = cryptoKey;
			}
		}

		public bool Equals(ObscuredSByte obscuredSByte4)
		{
			if (currentCryptoKey == obscuredSByte4.currentCryptoKey)
			{
				return hiddenValue == obscuredSByte4.hiddenValue;
			}
			return Method00090(hiddenValue, currentCryptoKey) == Method00090(obscuredSByte4.hiddenValue, obscuredSByte4.currentCryptoKey);
		}

		public void Method00076()
		{
			sbyte sbyteValue16 = Method00077();
			do
			{
				currentCryptoKey = (sbyte)UnityEngine.Random.Range(-128, 127);
			}
			while (currentCryptoKey == 0);
			hiddenValue = Method00090(sbyteValue16, currentCryptoKey);
		}

		public string Method00089(IFormatProvider iFormatProvider22)
		{
			return Method00077().ToString(iFormatProvider22);
		}

		public static sbyte Method00090(sbyte sbyteValue6)
		{
			return Method00090(sbyteValue6, 0);
		}

		public override string ToString()
		{
			return Method00077().ToString();
		}

		public static void Method00075(sbyte sbyteValue7)
		{
			cryptoKey = sbyteValue7;
		}

		public static void Method00129(sbyte sbyteValue8)
		{
			cryptoKey = sbyteValue8;
		}

		public string Method00117(string text331, IFormatProvider iFormatProvider23)
		{
			return Method00077().ToString(text331, iFormatProvider23);
		}

		public static sbyte Method00090(sbyte sbyteValue10, sbyte sbyteValue9)
		{
			if (sbyteValue9 == 0)
			{
				return (sbyte)(sbyteValue10 ^ cryptoKey);
			}
			return (sbyte)(sbyteValue10 ^ sbyteValue9);
		}
	}
}
