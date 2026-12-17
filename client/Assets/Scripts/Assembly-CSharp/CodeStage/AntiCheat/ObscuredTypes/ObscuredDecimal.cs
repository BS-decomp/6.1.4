using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeStage.AntiCheat.Common;
using UnityEngine;
using UnityEngine.Serialization;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	[Serializable]
	public struct ObscuredDecimal : IFormattable, IEquatable<ObscuredDecimal>
	{
		[StructLayout(LayoutKind.Explicit)]
		private struct Struct001
		{
			[FieldOffset(0)]
			public decimal decimalValue1;

			[FieldOffset(0)]
			public long longValue1;

			[FieldOffset(8)]
			public long longValue2;

			[FieldOffset(0)]
			public ACTkByte16 aCTkByte16_1;
		}

		private static long cryptoKey = 209208L;

		private long currentCryptoKey;

		[FormerlySerializedAs("hiddenValue")]
		private byte[] hiddenValueOld;

		private ACTkByte16 hiddenValue;

		private decimal fakeValue;

		private bool inited;

		public string Method00088(string text314, IFormatProvider iFormatProvider5)
		{
			return Method00077().ToString(text314, iFormatProvider5);
		}

		public void Method00082(decimal decimalValue3)
		{
			inited = true;
			Struct001 struct001_1 = new Struct001
			{
				decimalValue1 = decimalValue3
			};
			hiddenValue = struct001_1.aCTkByte16_1;
			if (MonoBehaviour199.Method04071())
			{
				fakeValue = Method00077();
			}
		}

		public string Method00102(IFormatProvider iFormatProvider6)
		{
			return Method00077().ToString(iFormatProvider6);
		}

		public string Method00103(IFormatProvider iFormatProvider7)
		{
			return Method00077().ToString(iFormatProvider7);
		}

		public static decimal Method00073(decimal decimalValue4, long longValue13)
		{
			Struct001 struct001_2 = new Struct001
			{
				decimalValue1 = decimalValue4
			};
			struct001_2.longValue1 ^= longValue13;
			struct001_2.longValue2 ^= longValue13;
			return struct001_2.decimalValue1;
		}

		[SpecialName]
		public static ObscuredDecimal Method00074(decimal decimalValue5)
		{
			ObscuredDecimal result = new ObscuredDecimal(Method00106(decimalValue5));
			if (MonoBehaviour199.Method04071())
			{
				result.fakeValue = decimalValue5;
			}
			return result;
		}

		public override int GetHashCode()
		{
			return Method00077().GetHashCode();
		}

		public static decimal Method00104(decimal decimalValue6)
		{
			return Method00081(decimalValue6, cryptoKey);
		}

		[SpecialName]
		public static ObscuredDecimal Method00105(ObscuredFloat obscuredFloat2)
		{
			return Method00074((decimal)ObscuredFloat.Method00074(obscuredFloat2));
		}

		public static decimal Method00081(decimal decimalValue7)
		{
			return Method00081(decimalValue7, cryptoKey);
		}

		public static void Method00075(long longValue14)
		{
			cryptoKey = longValue14;
		}

		public decimal Method00091()
		{
			Method00085();
			Struct001 struct001_3 = new Struct001
			{
				aCTkByte16_1 = hiddenValue
			};
			return struct001_3.decimalValue1;
		}

		public string ToString(string text315, IFormatProvider iFormatProvider8)
		{
			return Method00077().ToString(text315, iFormatProvider8);
		}

		public bool Equals(ObscuredDecimal obscuredDecimal1)
		{
			return obscuredDecimal1.Method00077().Equals(Method00077());
		}

		public static decimal Method00081(decimal decimalValue8, long longValue15)
		{
			Struct001 struct001_4 = new Struct001
			{
				decimalValue1 = decimalValue8
			};
			struct001_4.longValue1 ^= longValue15;
			struct001_4.longValue2 ^= longValue15;
			return struct001_4.decimalValue1;
		}

		private ObscuredDecimal(ACTkByte16 aCTkByte16_2)
		{
			currentCryptoKey = cryptoKey;
			hiddenValue = aCTkByte16_2;
			hiddenValueOld = null;
			fakeValue = 0m;
			inited = true;
		}

		public string Method00089(string text316)
		{
			return Method00077().ToString(text316);
		}

		public string Method00089(IFormatProvider iFormatProvider9)
		{
			return Method00077().ToString(iFormatProvider9);
		}

		[SpecialName]
		public static decimal Method00074(ObscuredDecimal obscuredDecimal2)
		{
			return obscuredDecimal2.Method00077();
		}

		private static ACTkByte16 Method00106(decimal decimalValue9)
		{
			return Method00106(decimalValue9, 0L);
		}

		private decimal Method00077()
		{
			if (!inited)
			{
				currentCryptoKey = cryptoKey;
				hiddenValue = Method00106(0m);
				fakeValue = 0m;
				inited = true;
			}
			Struct001 struct001_5 = new Struct001
			{
				aCTkByte16_1 = hiddenValue
			};
			struct001_5.longValue1 ^= currentCryptoKey;
			struct001_5.longValue2 ^= currentCryptoKey;
			decimal decimalValue21 = struct001_5.decimalValue1;
			if (MonoBehaviour199.Method04071() && fakeValue != 0m && decimalValue21 != fakeValue)
			{
				MonoBehaviour199.Method01031().Method05592();
			}
			return decimalValue21;
		}

		[SpecialName]
		public static ObscuredDecimal Method00097(ObscuredDecimal obscuredDecimal3)
		{
			decimal decimalValue22 = obscuredDecimal3.Method00077() + 1m;
			obscuredDecimal3.hiddenValue = Method00106(decimalValue22, obscuredDecimal3.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredDecimal3.fakeValue = decimalValue22;
			}
			return obscuredDecimal3;
		}

		public void Method00085()
		{
			if (currentCryptoKey != cryptoKey)
			{
				hiddenValue = Method00106(Method00077(), cryptoKey);
				currentCryptoKey = cryptoKey;
			}
		}

		public override bool Equals(object value76)
		{
			if (!(value76 is ObscuredDecimal))
			{
				return false;
			}
			return Equals((ObscuredDecimal)value76);
		}

		public static decimal Method00073(decimal decimalValue10)
		{
			return Method00073(decimalValue10, cryptoKey);
		}

		public decimal Method00078()
		{
			Method00085();
			Struct001 struct001_6 = new Struct001
			{
				aCTkByte16_1 = hiddenValue
			};
			return struct001_6.decimalValue1;
		}

		[SpecialName]
		public static ObscuredDecimal Method00094(ObscuredDecimal obscuredDecimal4)
		{
			decimal decimalValue23 = obscuredDecimal4.Method00077() - 1m;
			obscuredDecimal4.hiddenValue = Method00106(decimalValue23, obscuredDecimal4.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredDecimal4.fakeValue = decimalValue23;
			}
			return obscuredDecimal4;
		}

		[SpecialName]
		public static ObscuredDecimal Method00084(decimal decimalValue11)
		{
			ObscuredDecimal result = new ObscuredDecimal(Method00106(decimalValue11));
			if (MonoBehaviour199.Method04071())
			{
				result.fakeValue = decimalValue11;
			}
			return result;
		}

		public void Method00076()
		{
			decimal decimalValue24 = Method00077();
			do
			{
				currentCryptoKey = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
			}
			while (currentCryptoKey == 0L);
			hiddenValue = Method00106(decimalValue24, currentCryptoKey);
		}

		public override string ToString()
		{
			return Method00077().ToString();
		}

		private static ACTkByte16 Method00106(decimal decimalValue12, long longValue16)
		{
			long num = longValue16;
			if (num == 0L)
			{
				num = cryptoKey;
			}
			Struct001 struct001_7 = new Struct001
			{
				decimalValue1 = decimalValue12
			};
			struct001_7.longValue1 ^= num;
			struct001_7.longValue2 ^= num;
			return struct001_7.aCTkByte16_1;
		}
	}
}
