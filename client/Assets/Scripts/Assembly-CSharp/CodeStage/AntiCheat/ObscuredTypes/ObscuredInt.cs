using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	[Serializable]
	public struct ObscuredInt : IFormattable, IEquatable<ObscuredInt>
	{
		private static int cryptoKey = 244444;

		public static bool randomCryptoKey;

		[SerializeField]
		private int currentCryptoKey;

		[SerializeField]
		private int hiddenValue;

		[SerializeField]
		private int fakeValue;

		[SerializeField]
		private bool inited;

		public void Method00085()
		{
			if (currentCryptoKey != cryptoKey)
			{
				hiddenValue = Method00073(Method00077(), cryptoKey);
				currentCryptoKey = cryptoKey;
			}
		}

		public static void Method00075(int number1009)
		{
			cryptoKey = number1009;
		}

		public string Method00089(IFormatProvider iFormatProvider15)
		{
			return Method00077().ToString(iFormatProvider15);
		}

		public string Method00089(string text322)
		{
			return Method00077().ToString(text322);
		}

		public override bool Equals(object value79)
		{
			if (!(value79 is ObscuredInt))
			{
				return false;
			}
			return Equals((ObscuredInt)value79);
		}

		[SpecialName]
		public static int Method00084(ObscuredInt obscuredInt2)
		{
			return obscuredInt2.Method00077();
		}

		public void Method00076()
		{
			hiddenValue = Method00077();
			do
			{
				currentCryptoKey = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
			}
			while (currentCryptoKey == 0);
			hiddenValue = Method00073(hiddenValue, currentCryptoKey);
		}

		[SpecialName]
		public static ObscuredFloat Method00114(ObscuredInt obscuredInt3)
		{
			return ObscuredFloat.Method00074(obscuredInt3.Method00077());
		}

		public override string ToString()
		{
			return Method00077().ToString();
		}

		[SpecialName]
		public static int Method00074(ObscuredInt obscuredInt4)
		{
			return obscuredInt4.Method00077();
		}

		public override int GetHashCode()
		{
			return Method00077().GetHashCode();
		}

		public string ToString(string text323, IFormatProvider iFormatProvider16)
		{
			return Method00077().ToString(text323, iFormatProvider16);
		}

		[SpecialName]
		public static ObscuredUInt Method00105(ObscuredInt obscuredInt5)
		{
			return ObscuredUInt.Method00074((uint)obscuredInt5.Method00077());
		}

		public static int Method00081(int number1011, int number1010)
		{
			if (number1010 == 0)
			{
				return number1011 ^ cryptoKey;
			}
			return number1011 ^ number1010;
		}

		public int Method00115()
		{
			Method00085();
			return hiddenValue;
		}

		[SpecialName]
		public static ObscuredInt Method00094(ObscuredInt obscuredInt6)
		{
			int number3330 = obscuredInt6.Method00077() - 1;
			obscuredInt6.hiddenValue = Method00073(number3330, obscuredInt6.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredInt6.fakeValue = number3330;
			}
			return obscuredInt6;
		}

		[SpecialName]
		public static ObscuredInt Method00097(ObscuredInt obscuredInt7)
		{
			int number3331 = obscuredInt7.Method00077() + 1;
			obscuredInt7.hiddenValue = Method00073(number3331, obscuredInt7.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredInt7.fakeValue = number3331;
			}
			return obscuredInt7;
		}

		public int Method00078()
		{
			Method00085();
			return hiddenValue;
		}

		public static int Method00116(int number1013, int number1012)
		{
			if (number1012 == 0)
			{
				return number1013 ^ cryptoKey;
			}
			return number1013 ^ number1012;
		}

		public void Method00082(int number1014)
		{
			inited = true;
			hiddenValue = number1014;
			if (MonoBehaviour199.Method04071())
			{
				fakeValue = Method00077();
			}
		}

		private int Method00077()
		{
			if (!inited)
			{
				if (randomCryptoKey)
				{
					int num = cryptoKey;
					num ^= num << 21;
					num ^= num >> 3;
					num ^= num << 4;
					currentCryptoKey = num;
				}
				else
				{
					currentCryptoKey = cryptoKey;
				}
				hiddenValue = Method00073(0);
				fakeValue = 0;
				inited = true;
			}
			int num2 = Method00081(hiddenValue, currentCryptoKey);
			if (MonoBehaviour199.Method04071() && fakeValue != 0 && num2 != fakeValue)
			{
				MonoBehaviour199.Method01031().Method05592();
			}
			return num2;
		}

		[SpecialName]
		public static ObscuredInt Method00074(int number1015)
		{
			ObscuredInt result = new ObscuredInt(Method00073(number1015));
			if (MonoBehaviour199.Method04071())
			{
				result.fakeValue = number1015;
			}
			return result;
		}

		public static int Method00073(int number1017, int number1016)
		{
			if (number1016 == 0)
			{
				return number1017 ^ cryptoKey;
			}
			return number1017 ^ number1016;
		}

		public bool Equals(ObscuredInt obscuredInt8)
		{
			if (currentCryptoKey == obscuredInt8.currentCryptoKey)
			{
				return hiddenValue == obscuredInt8.hiddenValue;
			}
			return Method00081(hiddenValue, currentCryptoKey) == Method00081(obscuredInt8.hiddenValue, obscuredInt8.currentCryptoKey);
		}

		private ObscuredInt(int number1018)
		{
			if (randomCryptoKey)
			{
				int num = cryptoKey + number1018;
				num ^= num << 21;
				num ^= num >> 3;
				num ^= num << 4;
				currentCryptoKey = num;
			}
			else
			{
				currentCryptoKey = cryptoKey;
			}
			hiddenValue = number1018;
			fakeValue = 0;
			inited = true;
		}

		public string Method00117(IFormatProvider iFormatProvider17)
		{
			return Method00077().ToString(iFormatProvider17);
		}

		public static int Method00081(int number1019)
		{
			return Method00081(number1019, 0);
		}

		public static int Method00073(int number1020)
		{
			return Method00073(number1020, 0);
		}
	}
}
