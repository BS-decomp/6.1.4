using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	[Serializable]
	public struct ObscuredChar : IEquatable<ObscuredChar>
	{
		private static char cryptoKey = '—';

		private char currentCryptoKey;

		private char hiddenValue;

		private char fakeValue;

		private bool inited;

		public bool Equals(ObscuredChar obscuredChar1)
		{
			if (currentCryptoKey == obscuredChar1.currentCryptoKey)
			{
				return hiddenValue == obscuredChar1.hiddenValue;
			}
			return Method00090(hiddenValue, currentCryptoKey) == Method00090(obscuredChar1.hiddenValue, obscuredChar1.currentCryptoKey);
		}

		public char Method00078()
		{
			Method00085();
			return hiddenValue;
		}

		public override string ToString()
		{
			return Method00077().ToString();
		}

		public static void Method00075(char value64)
		{
			cryptoKey = value64;
		}

		public void Method00085()
		{
			if (currentCryptoKey != cryptoKey)
			{
				hiddenValue = Method00090(Method00077(), cryptoKey);
				currentCryptoKey = cryptoKey;
			}
		}

		[SpecialName]
		public static char Method00074(ObscuredChar obscuredChar2)
		{
			return obscuredChar2.Method00077();
		}

		private ObscuredChar(char value65)
		{
			currentCryptoKey = cryptoKey;
			hiddenValue = value65;
			fakeValue = '\0';
			inited = true;
		}

		public void Method00076()
		{
			char value391 = Method00077();
			currentCryptoKey = (char)UnityEngine.Random.Range(1, 65535);
			hiddenValue = Method00090(value391, currentCryptoKey);
		}

		public override int GetHashCode()
		{
			return Method00077().GetHashCode();
		}

		[SpecialName]
		public static ObscuredChar Method00097(ObscuredChar obscuredChar3)
		{
			char value392 = (char)(obscuredChar3.Method00077() + 1);
			obscuredChar3.hiddenValue = Method00090(value392, obscuredChar3.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredChar3.fakeValue = value392;
			}
			return obscuredChar3;
		}

		public override bool Equals(object value66)
		{
			if (!(value66 is ObscuredChar))
			{
				return false;
			}
			return Equals((ObscuredChar)value66);
		}

		public static char Method00098(char value68, char value67)
		{
			if (value67 == '\0')
			{
				return (char)(value68 ^ cryptoKey);
			}
			return (char)(value68 ^ value67);
		}

		public static char Method00099(char value69)
		{
			return Method00090(value69, '\u0001');
		}

		public void Method00082(char value70)
		{
			inited = true;
			hiddenValue = value70;
			if (MonoBehaviour199.Method04071())
			{
				fakeValue = Method00077();
			}
		}

		public void Method00100()
		{
			char value393 = Method00077();
			currentCryptoKey = (char)UnityEngine.Random.Range(0, -18);
			hiddenValue = Method00090(value393, currentCryptoKey);
		}

		[SpecialName]
		public static ObscuredChar Method00084(char value71)
		{
			ObscuredChar result = new ObscuredChar(Method00099(value71));
			if (MonoBehaviour199.Method04071())
			{
				result.fakeValue = value71;
			}
			return result;
		}

		public bool Method00101(ObscuredChar obscuredChar4)
		{
			if (currentCryptoKey == obscuredChar4.currentCryptoKey)
			{
				return hiddenValue == obscuredChar4.hiddenValue;
			}
			return Method00090(hiddenValue, currentCryptoKey) == Method00098(obscuredChar4.hiddenValue, obscuredChar4.currentCryptoKey);
		}

		public string Method00089(IFormatProvider iFormatProvider4)
		{
			return Method00077().ToString(iFormatProvider4);
		}

		[SpecialName]
		public static ObscuredChar Method00094(ObscuredChar obscuredChar5)
		{
			char value394 = (char)(obscuredChar5.Method00077() - 1);
			obscuredChar5.hiddenValue = Method00090(value394, obscuredChar5.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredChar5.fakeValue = value394;
			}
			return obscuredChar5;
		}

		[SpecialName]
		public static ObscuredChar Method00074(char value72)
		{
			ObscuredChar result = new ObscuredChar(Method00090(value72));
			if (MonoBehaviour199.Method04071())
			{
				result.fakeValue = value72;
			}
			return result;
		}

		public static char Method00090(char value73)
		{
			return Method00090(value73, '\0');
		}

		public static char Method00090(char value75, char value74)
		{
			if (value74 == '\0')
			{
				return (char)(value75 ^ cryptoKey);
			}
			return (char)(value75 ^ value74);
		}

		private char Method00077()
		{
			if (!inited)
			{
				currentCryptoKey = cryptoKey;
				hiddenValue = Method00090('\0');
				fakeValue = '\0';
				inited = true;
			}
			char c = Method00090(hiddenValue, currentCryptoKey);
			if (MonoBehaviour199.Method04071() && fakeValue != 0 && c != fakeValue)
			{
				MonoBehaviour199.Method01031().Method05592();
			}
			return c;
		}
	}
}
