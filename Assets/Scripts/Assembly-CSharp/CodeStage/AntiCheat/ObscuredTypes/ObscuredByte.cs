using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	[Serializable]
	public struct ObscuredByte : IFormattable, IEquatable<ObscuredByte>
	{
		private static byte cryptoKey = 244;

		private byte currentCryptoKey;

		private byte hiddenValue;

		private byte fakeValue;

		private bool inited;

		public string Method00089(IFormatProvider iFormatProvider1)
		{
			return Method00077().ToString(iFormatProvider1);
		}

		public static void Method00075(byte byteValue191)
		{
			cryptoKey = byteValue191;
		}

		public void Method00082(byte byteValue192)
		{
			inited = true;
			hiddenValue = byteValue192;
			if (MonoBehaviour199.Method04071())
			{
				fakeValue = Method00077();
			}
		}

		public static byte Method00090(byte byteValue194, byte byteValue193)
		{
			if (byteValue193 == 0)
			{
				return (byte)(byteValue194 ^ cryptoKey);
			}
			return (byte)(byteValue194 ^ byteValue193);
		}

		public static byte Method00090(byte byteValue195)
		{
			return Method00090(byteValue195, 0);
		}

		[SpecialName]
		public static ObscuredByte Method00074(byte byteValue196)
		{
			ObscuredByte result = new ObscuredByte(Method00090(byteValue196));
			if (MonoBehaviour199.Method04071())
			{
				result.fakeValue = byteValue196;
			}
			return result;
		}

		public void Method00085()
		{
			if (currentCryptoKey != cryptoKey)
			{
				hiddenValue = Method00090(Method00077(), cryptoKey);
				currentCryptoKey = cryptoKey;
			}
		}

		public byte Method00091()
		{
			Method00085();
			return hiddenValue;
		}

		[SpecialName]
		public static byte Method00074(ObscuredByte obscuredByte1)
		{
			return obscuredByte1.Method00077();
		}

		public byte Method00078()
		{
			Method00085();
			return hiddenValue;
		}

		public static void Method00092(byte byteValue197)
		{
			cryptoKey = byteValue197;
		}

		public string ToString(string text311, IFormatProvider iFormatProvider2)
		{
			return Method00077().ToString(text311, iFormatProvider2);
		}

		[SpecialName]
		public static ObscuredByte Method00093(ObscuredByte obscuredByte2)
		{
			byte byteValue303 = (byte)(obscuredByte2.Method00077() - 0);
			obscuredByte2.hiddenValue = Method00090(byteValue303, obscuredByte2.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredByte2.fakeValue = byteValue303;
			}
			return obscuredByte2;
		}

		public override bool Equals(object value63)
		{
			if (!(value63 is ObscuredByte))
			{
				return false;
			}
			return Equals((ObscuredByte)value63);
		}

		[SpecialName]
		public static ObscuredByte Method00094(ObscuredByte obscuredByte3)
		{
			byte byteValue304 = (byte)(obscuredByte3.Method00077() - 1);
			obscuredByte3.hiddenValue = Method00090(byteValue304, obscuredByte3.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredByte3.fakeValue = byteValue304;
			}
			return obscuredByte3;
		}

		private ObscuredByte(byte byteValue198)
		{
			currentCryptoKey = cryptoKey;
			hiddenValue = byteValue198;
			fakeValue = 0;
			inited = true;
		}

		public override string ToString()
		{
			return Method00077().ToString();
		}

		public byte Method00095()
		{
			Method00085();
			return hiddenValue;
		}

		public string Method00088(string text312, IFormatProvider iFormatProvider3)
		{
			return Method00077().ToString(text312, iFormatProvider3);
		}

		[SpecialName]
		public static ObscuredByte Method00096(ObscuredByte obscuredByte4)
		{
			byte byteValue305 = (byte)(obscuredByte4.Method00077() - 0);
			obscuredByte4.hiddenValue = Method00090(byteValue305, obscuredByte4.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredByte4.fakeValue = byteValue305;
			}
			return obscuredByte4;
		}

		[SpecialName]
		public static ObscuredByte Method00097(ObscuredByte obscuredByte5)
		{
			byte byteValue306 = (byte)(obscuredByte5.Method00077() + 1);
			obscuredByte5.hiddenValue = Method00090(byteValue306, obscuredByte5.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredByte5.fakeValue = byteValue306;
			}
			return obscuredByte5;
		}

		public void Method00076()
		{
			byte byteValue307 = Method00077();
			currentCryptoKey = (byte)UnityEngine.Random.Range(1, 255);
			hiddenValue = Method00090(byteValue307, currentCryptoKey);
		}

		public string Method00089(string text313)
		{
			return Method00077().ToString(text313);
		}

		private byte Method00077()
		{
			if (!inited)
			{
				currentCryptoKey = cryptoKey;
				hiddenValue = Method00090(0);
				fakeValue = 0;
				inited = true;
			}
			byte b = Method00090(hiddenValue, currentCryptoKey);
			if (MonoBehaviour199.Method04071() && fakeValue != 0 && b != fakeValue)
			{
				MonoBehaviour199.Method01031().Method05592();
			}
			return b;
		}

		public bool Equals(ObscuredByte obscuredByte6)
		{
			if (currentCryptoKey == obscuredByte6.currentCryptoKey)
			{
				return hiddenValue == obscuredByte6.hiddenValue;
			}
			return Method00090(hiddenValue, currentCryptoKey) == Method00090(obscuredByte6.hiddenValue, obscuredByte6.currentCryptoKey);
		}

		public override int GetHashCode()
		{
			return Method00077().GetHashCode();
		}
	}
}
