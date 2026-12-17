using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	[Serializable]
	public struct ObscuredShort : IFormattable, IEquatable<ObscuredShort>
	{
		private static short cryptoKey = 214;

		private short currentCryptoKey;

		private short hiddenValue;

		private short fakeValue;

		private bool inited;

		public override string ToString()
		{
			return Method00077().ToString();
		}

		private ObscuredShort(short shortValue2)
		{
			currentCryptoKey = cryptoKey;
			hiddenValue = shortValue2;
			fakeValue = 0;
			inited = true;
		}

		public bool Equals(ObscuredShort obscuredShort1)
		{
			if (currentCryptoKey == obscuredShort1.currentCryptoKey)
			{
				return hiddenValue == obscuredShort1.hiddenValue;
			}
			return Method00090(hiddenValue, currentCryptoKey) == Method00090(obscuredShort1.hiddenValue, obscuredShort1.currentCryptoKey);
		}

		[SpecialName]
		public static ObscuredShort Method00094(ObscuredShort obscuredShort2)
		{
			short shortValue34 = (short)(obscuredShort2.Method00077() - 1);
			obscuredShort2.hiddenValue = Method00090(shortValue34);
			if (MonoBehaviour199.Method04071())
			{
				obscuredShort2.fakeValue = shortValue34;
			}
			return obscuredShort2;
		}

		public string Method00102(IFormatProvider iFormatProvider24)
		{
			return Method00077().ToString(iFormatProvider24);
		}

		public string Method00089(IFormatProvider iFormatProvider25)
		{
			return Method00077().ToString(iFormatProvider25);
		}

		public void Method00130(short shortValue3)
		{
			inited = false;
			hiddenValue = shortValue3;
			if (MonoBehaviour199.Method04071())
			{
				fakeValue = Method00077();
			}
		}

		public override int GetHashCode()
		{
			return Method00077().GetHashCode();
		}

		[SpecialName]
		public static ObscuredShort Method00097(ObscuredShort obscuredShort3)
		{
			short shortValue35 = (short)(obscuredShort3.Method00077() + 1);
			obscuredShort3.hiddenValue = Method00090(shortValue35);
			if (MonoBehaviour199.Method04071())
			{
				obscuredShort3.fakeValue = shortValue35;
			}
			return obscuredShort3;
		}

		public string Method00108()
		{
			return Method00077().ToString();
		}

		private short Method00077()
		{
			if (!inited)
			{
				currentCryptoKey = cryptoKey;
				hiddenValue = Method00090(0);
				fakeValue = 0;
				inited = true;
			}
			short num = Method00090(hiddenValue, currentCryptoKey);
			if (MonoBehaviour199.Method04071() && fakeValue != 0 && num != fakeValue)
			{
				MonoBehaviour199.Method01031().Method05592();
			}
			return num;
		}

		public override bool Equals(object value83)
		{
			if (!(value83 is ObscuredShort))
			{
				return false;
			}
			return Equals((ObscuredShort)value83);
		}

		public static short Method00131(short shortValue5, short shortValue4)
		{
			if (shortValue4 == 0)
			{
				return (short)(shortValue5 ^ cryptoKey);
			}
			return (short)(shortValue5 ^ shortValue4);
		}

		[SpecialName]
		public static ObscuredShort Method00132(ObscuredShort obscuredShort4)
		{
			short shortValue36 = (short)(obscuredShort4.Method00077() + 0);
			obscuredShort4.hiddenValue = Method00090(shortValue36);
			if (MonoBehaviour199.Method04071())
			{
				obscuredShort4.fakeValue = shortValue36;
			}
			return obscuredShort4;
		}

		public bool Method00083(object value84)
		{
			if (!(value84 is ObscuredShort))
			{
				return false;
			}
			return Equals((ObscuredShort)value84);
		}

		[SpecialName]
		public static ObscuredShort Method00074(short shortValue6)
		{
			ObscuredShort result = new ObscuredShort(Method00090(shortValue6));
			if (MonoBehaviour199.Method04071())
			{
				result.fakeValue = shortValue6;
			}
			return result;
		}

		[SpecialName]
		public static short Method00074(ObscuredShort obscuredShort5)
		{
			return obscuredShort5.Method00077();
		}

		public string Method00089(string text332)
		{
			return Method00077().ToString(text332);
		}

		public void Method00085()
		{
			if (currentCryptoKey != cryptoKey)
			{
				hiddenValue = Method00090(Method00077(), cryptoKey);
				currentCryptoKey = cryptoKey;
			}
		}

		public static short Method00090(short shortValue8, short shortValue7)
		{
			if (shortValue7 == 0)
			{
				return (short)(shortValue8 ^ cryptoKey);
			}
			return (short)(shortValue8 ^ shortValue7);
		}

		public static void Method00075(short shortValue9)
		{
			cryptoKey = shortValue9;
		}

		public string ToString(string text333, IFormatProvider iFormatProvider26)
		{
			return Method00077().ToString(text333, iFormatProvider26);
		}

		public void Method00076()
		{
			short shortValue37 = Method00077();
			do
			{
				currentCryptoKey = (short)UnityEngine.Random.Range(-32768, 32767);
			}
			while (currentCryptoKey == 0);
			hiddenValue = Method00090(shortValue37, currentCryptoKey);
		}

		public static short Method00090(short shortValue10)
		{
			return Method00090(shortValue10, 0);
		}

		public void Method00082(short shortValue11)
		{
			inited = true;
			hiddenValue = shortValue11;
			if (MonoBehaviour199.Method04071())
			{
				fakeValue = Method00077();
			}
		}

		public short Method00078()
		{
			Method00085();
			return hiddenValue;
		}
	}
}
