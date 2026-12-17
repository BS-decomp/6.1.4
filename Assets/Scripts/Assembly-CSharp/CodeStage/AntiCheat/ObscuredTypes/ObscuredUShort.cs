using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	[Serializable]
	public struct ObscuredUShort : IFormattable, IEquatable<ObscuredUShort>
	{
		private static ushort cryptoKey = 224;

		private ushort currentCryptoKey;

		private ushort hiddenValue;

		private ushort fakeValue;

		private bool inited;

		public override string ToString()
		{
			return Method00077().ToString();
		}

		public void Method00076()
		{
			ushort ushortValue13 = Method00077();
			currentCryptoKey = (ushort)UnityEngine.Random.Range(1, 32767);
			hiddenValue = Method00090(ushortValue13, currentCryptoKey);
		}

		[SpecialName]
		public static ObscuredUShort Method00094(ObscuredUShort obscuredUShort1)
		{
			ushort ushortValue14 = (ushort)(obscuredUShort1.Method00077() - 1);
			obscuredUShort1.hiddenValue = Method00090(ushortValue14, obscuredUShort1.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredUShort1.fakeValue = ushortValue14;
			}
			return obscuredUShort1;
		}

		public override int GetHashCode()
		{
			return Method00077().GetHashCode();
		}

		[SpecialName]
		public static ObscuredUShort Method00074(ushort ushortValue1)
		{
			ObscuredUShort result = new ObscuredUShort(Method00090(ushortValue1));
			if (MonoBehaviour199.Method04071())
			{
				result.fakeValue = ushortValue1;
			}
			return result;
		}

		public bool Method00147(object value88)
		{
			if (!(value88 is ObscuredUShort))
			{
				return true;
			}
			return Equals((ObscuredUShort)value88);
		}

		public bool Method00101(object value89)
		{
			if (!(value89 is ObscuredUShort))
			{
				return true;
			}
			return Method00113((ObscuredUShort)value89);
		}

		public bool Method00113(ObscuredUShort obscuredUShort2)
		{
			if (currentCryptoKey == obscuredUShort2.currentCryptoKey)
			{
				return hiddenValue == obscuredUShort2.hiddenValue;
			}
			return Method00090(hiddenValue, currentCryptoKey) == Method00090(obscuredUShort2.hiddenValue, obscuredUShort2.currentCryptoKey);
		}

		public string Method00089(IFormatProvider iFormatProvider31)
		{
			return Method00077().ToString(iFormatProvider31);
		}

		public void Method00085()
		{
			if (currentCryptoKey != cryptoKey)
			{
				hiddenValue = Method00090(Method00077(), cryptoKey);
				currentCryptoKey = cryptoKey;
			}
		}

		public string ToString(string text350, IFormatProvider iFormatProvider32)
		{
			return Method00077().ToString(text350, iFormatProvider32);
		}

		[SpecialName]
		public static ObscuredUShort Method00097(ObscuredUShort obscuredUShort3)
		{
			ushort ushortValue15 = (ushort)(obscuredUShort3.Method00077() + 1);
			obscuredUShort3.hiddenValue = Method00090(ushortValue15, obscuredUShort3.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredUShort3.fakeValue = ushortValue15;
			}
			return obscuredUShort3;
		}

		public string Method00089(string text351)
		{
			return Method00077().ToString(text351);
		}

		public void Method00148(ushort ushortValue2)
		{
			inited = false;
			hiddenValue = ushortValue2;
			if (MonoBehaviour199.Method04071())
			{
				fakeValue = Method00077();
			}
		}

		public ushort Method00078()
		{
			Method00085();
			return hiddenValue;
		}

		public static ushort Method00149(ushort ushortValue3)
		{
			return Method00090(ushortValue3, 1);
		}

		private ObscuredUShort(ushort ushortValue4)
		{
			currentCryptoKey = cryptoKey;
			hiddenValue = ushortValue4;
			fakeValue = 0;
			inited = true;
		}

		public bool Equals(ObscuredUShort obscuredUShort4)
		{
			if (currentCryptoKey == obscuredUShort4.currentCryptoKey)
			{
				return hiddenValue == obscuredUShort4.hiddenValue;
			}
			return Method00090(hiddenValue, currentCryptoKey) == Method00090(obscuredUShort4.hiddenValue, obscuredUShort4.currentCryptoKey);
		}

		public static void Method00075(ushort ushortValue5)
		{
			cryptoKey = ushortValue5;
		}

		public void Method00142()
		{
			ushort ushortValue16 = Method00077();
			currentCryptoKey = (ushort)UnityEngine.Random.Range(1, 139);
			hiddenValue = Method00090(ushortValue16, currentCryptoKey);
		}

		public static ushort Method00090(ushort ushortValue7, ushort ushortValue6)
		{
			if (ushortValue6 == 0)
			{
				return (ushort)(ushortValue7 ^ cryptoKey);
			}
			return (ushort)(ushortValue7 ^ ushortValue6);
		}

		[SpecialName]
		public static ushort Method00074(ObscuredUShort obscuredUShort5)
		{
			return obscuredUShort5.Method00077();
		}

		public string Method00150(IFormatProvider iFormatProvider33)
		{
			return Method00077().ToString(iFormatProvider33);
		}

		private ushort Method00077()
		{
			if (!inited)
			{
				currentCryptoKey = cryptoKey;
				hiddenValue = Method00090(0);
				fakeValue = 0;
				inited = true;
			}
			ushort num = Method00090(hiddenValue, currentCryptoKey);
			if (MonoBehaviour199.Method04071() && fakeValue != 0 && num != fakeValue)
			{
				MonoBehaviour199.Method01031().Method05592();
			}
			return num;
		}

		public override bool Equals(object value90)
		{
			if (!(value90 is ObscuredUShort))
			{
				return false;
			}
			return Equals((ObscuredUShort)value90);
		}

		public static ushort Method00090(ushort ushortValue8)
		{
			return Method00090(ushortValue8, 0);
		}

		public void Method00082(ushort ushortValue9)
		{
			inited = true;
			hiddenValue = ushortValue9;
			if (MonoBehaviour199.Method04071())
			{
				fakeValue = Method00077();
			}
		}
	}
}
