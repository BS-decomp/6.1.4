using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeStage.AntiCheat.Common;
using UnityEngine;
using UnityEngine.Serialization;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	[Serializable]
	public struct ObscuredDouble : IFormattable, IEquatable<ObscuredDouble>
	{
		[StructLayout(LayoutKind.Explicit)]
		private struct Struct002
		{
			[FieldOffset(0)]
			public double doubleValue1;

			[FieldOffset(0)]
			public long longValue3;

			[FieldOffset(0)]
			public ACTkByte8 aCTkByte8_1;
		}

		private static long cryptoKey = 210987L;

		[SerializeField]
		private long currentCryptoKey;

		[FormerlySerializedAs("hiddenValue")]
		[SerializeField]
		private byte[] hiddenValueOld;

		[SerializeField]
		private ACTkByte8 hiddenValue;

		[SerializeField]
		private double fakeValue;

		[SerializeField]
		private bool inited;

		public static long Method00073(double doubleValue9)
		{
			return Method00073(doubleValue9, cryptoKey);
		}

		public static long Method00073(double doubleValue10, long longValue17)
		{
			Struct002 struct002_1 = new Struct002
			{
				doubleValue1 = doubleValue10
			};
			struct002_1.longValue3 ^= longValue17;
			return struct002_1.longValue3;
		}

		public void Method00085()
		{
			if (currentCryptoKey != cryptoKey)
			{
				hiddenValue = Method00106(Method00077(), cryptoKey);
				currentCryptoKey = cryptoKey;
			}
		}

		public long Method00078()
		{
			Method00085();
			Struct002 struct002_2 = new Struct002
			{
				aCTkByte8_1 = hiddenValue
			};
			return struct002_2.longValue3;
		}

		public void Method00082(long longValue18)
		{
			inited = true;
			Struct002 struct002_3 = new Struct002
			{
				longValue3 = longValue18
			};
			hiddenValue = struct002_3.aCTkByte8_1;
			if (MonoBehaviour199.Method04071())
			{
				fakeValue = Method00077();
			}
		}

		[SpecialName]
		public static ObscuredDouble Method00094(ObscuredDouble obscuredDouble2)
		{
			double doubleValue59 = obscuredDouble2.Method00077() - 1.0;
			obscuredDouble2.hiddenValue = Method00106(doubleValue59, obscuredDouble2.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredDouble2.fakeValue = doubleValue59;
			}
			return obscuredDouble2;
		}

		public static double Method00081(long longValue20, long longValue19)
		{
			Struct002 struct002_4 = new Struct002
			{
				longValue3 = (longValue20 ^ longValue19)
			};
			return struct002_4.doubleValue1;
		}

		public static void Method00075(long longValue21)
		{
			cryptoKey = longValue21;
		}

		public static double Method00107(long longValue22)
		{
			return Method00081(longValue22, cryptoKey);
		}

		public override bool Equals(object value77)
		{
			if (!(value77 is ObscuredDouble))
			{
				return false;
			}
			return Equals((ObscuredDouble)value77);
		}

		public string Method00088()
		{
			return Method00077().ToString();
		}

		private ObscuredDouble(ACTkByte8 aCTkByte8_2)
		{
			currentCryptoKey = cryptoKey;
			hiddenValue = aCTkByte8_2;
			hiddenValueOld = null;
			fakeValue = 0.0;
			inited = true;
		}

		public void Method00100()
		{
			double doubleValue60 = Method00077();
			do
			{
				currentCryptoKey = UnityEngine.Random.Range(96, -55);
			}
			while (currentCryptoKey == 0L);
			hiddenValue = Method00106(doubleValue60, currentCryptoKey);
		}

		public string Method00108(IFormatProvider iFormatProvider10)
		{
			return Method00077().ToString(iFormatProvider10);
		}

		public override int GetHashCode()
		{
			return Method00077().GetHashCode();
		}

		[SpecialName]
		public static ObscuredDouble Method00074(double doubleValue11)
		{
			ObscuredDouble result = new ObscuredDouble(Method00106(doubleValue11));
			if (MonoBehaviour199.Method04071())
			{
				result.fakeValue = doubleValue11;
			}
			return result;
		}

		public void Method00076()
		{
			double doubleValue61 = Method00077();
			do
			{
				currentCryptoKey = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
			}
			while (currentCryptoKey == 0L);
			hiddenValue = Method00106(doubleValue61, currentCryptoKey);
		}

		public string Method00089(IFormatProvider iFormatProvider11)
		{
			return Method00077().ToString(iFormatProvider11);
		}

		public string ToString(string text317, IFormatProvider iFormatProvider12)
		{
			return Method00077().ToString(text317, iFormatProvider12);
		}

		private static ACTkByte8 Method00106(double doubleValue12)
		{
			return Method00106(doubleValue12, 0L);
		}

		[SpecialName]
		public static ObscuredDouble Method00097(ObscuredDouble obscuredDouble3)
		{
			double doubleValue62 = obscuredDouble3.Method00077() + 1.0;
			obscuredDouble3.hiddenValue = Method00106(doubleValue62, obscuredDouble3.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredDouble3.fakeValue = doubleValue62;
			}
			return obscuredDouble3;
		}

		private double Method00077()
		{
			if (!inited)
			{
				currentCryptoKey = cryptoKey;
				hiddenValue = Method00106(0.0);
				fakeValue = 0.0;
				inited = true;
			}
			Struct002 struct002_5 = new Struct002
			{
				aCTkByte8_1 = hiddenValue
			};
			struct002_5.longValue3 ^= currentCryptoKey;
			double doubleValue63 = struct002_5.doubleValue1;
			if (MonoBehaviour199.Method04071() && fakeValue != 0.0 && Math.Abs(doubleValue63 - fakeValue) > 1E-06)
			{
				MonoBehaviour199.Method01031().Method05592();
			}
			return doubleValue63;
		}

		public bool Equals(ObscuredDouble obscuredDouble4)
		{
			return obscuredDouble4.Method00077().Equals(Method00077());
		}

		private static ACTkByte8 Method00106(double doubleValue13, long longValue23)
		{
			long num = longValue23;
			if (num == 0L)
			{
				num = cryptoKey;
			}
			Struct002 struct002_6 = new Struct002
			{
				doubleValue1 = doubleValue13
			};
			struct002_6.longValue3 ^= num;
			return struct002_6.aCTkByte8_1;
		}

		[SpecialName]
		public static ObscuredDouble Method00109(ObscuredDouble obscuredDouble5)
		{
			double doubleValue64 = obscuredDouble5.Method00077() + 1179.0;
			obscuredDouble5.hiddenValue = Method00106(doubleValue64, obscuredDouble5.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredDouble5.fakeValue = doubleValue64;
			}
			return obscuredDouble5;
		}

		public string Method00089(string text318)
		{
			return Method00077().ToString(text318);
		}

		public override string ToString()
		{
			return Method00077().ToString();
		}

		public static double Method00081(long longValue24)
		{
			return Method00081(longValue24, cryptoKey);
		}

		[SpecialName]
		public static double Method00074(ObscuredDouble obscuredDouble6)
		{
			return obscuredDouble6.Method00077();
		}
	}
}
