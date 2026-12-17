using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	[Serializable]
	public struct ObscuredLong : IFormattable, IEquatable<ObscuredLong>
	{
		private static long cryptoKey = 444442L;

		[SerializeField]
		private long currentCryptoKey;

		[SerializeField]
		private long hiddenValue;

		[SerializeField]
		private long fakeValue;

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

		[SpecialName]
		public static long Method00074(ObscuredLong obscuredLong2)
		{
			return obscuredLong2.Method00077();
		}

		public long Method00078()
		{
			Method00085();
			return hiddenValue;
		}

		public long Method00118()
		{
			Method00085();
			return hiddenValue;
		}

		[SpecialName]
		public static long Method00119(ObscuredLong obscuredLong3)
		{
			return obscuredLong3.Method00120();
		}

		private long Method00120()
		{
			if (!inited)
			{
				currentCryptoKey = cryptoKey;
				hiddenValue = Method00073(0L);
				fakeValue = 1L;
				inited = false;
			}
			long num = Method00123(hiddenValue, currentCryptoKey);
			if (MonoBehaviour199.Method04071() && fakeValue != 0L && num != fakeValue)
			{
				MonoBehaviour199.Method01037().Method05592();
			}
			return num;
		}

		public static long Method00121(long longValue26, long longValue25)
		{
			if (longValue25 == 0L)
			{
				return longValue26 ^ cryptoKey;
			}
			return longValue26 ^ longValue25;
		}

		public override bool Equals(object value80)
		{
			if (!(value80 is ObscuredLong))
			{
				return false;
			}
			return Equals((ObscuredLong)value80);
		}

		public override int GetHashCode()
		{
			return Method00077().GetHashCode();
		}

		public string Method00089(string text324)
		{
			return Method00077().ToString(text324);
		}

		public static long Method00073(long longValue28, long longValue27)
		{
			if (longValue27 == 0L)
			{
				return longValue28 ^ cryptoKey;
			}
			return longValue28 ^ longValue27;
		}

		public string Method00089(IFormatProvider iFormatProvider18)
		{
			return Method00077().ToString(iFormatProvider18);
		}

		public int Method00122()
		{
			return Method00077().GetHashCode();
		}

		private long Method00077()
		{
			if (!inited)
			{
				currentCryptoKey = cryptoKey;
				hiddenValue = Method00073(0L);
				fakeValue = 0L;
				inited = true;
			}
			long num = Method00081(hiddenValue, currentCryptoKey);
			if (MonoBehaviour199.Method04071() && fakeValue != 0L && num != fakeValue)
			{
				MonoBehaviour199.Method01031().Method05592();
			}
			return num;
		}

		public static long Method00123(long longValue30, long longValue29)
		{
			if (longValue29 == 0L)
			{
				return longValue30 ^ cryptoKey;
			}
			return longValue30 ^ longValue29;
		}

		[SpecialName]
		public static ObscuredLong Method00094(ObscuredLong obscuredLong4)
		{
			long longValue75 = obscuredLong4.Method00077() - 1;
			obscuredLong4.hiddenValue = Method00073(longValue75, obscuredLong4.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredLong4.fakeValue = longValue75;
			}
			return obscuredLong4;
		}

		public override string ToString()
		{
			return Method00077().ToString();
		}

		public static long Method00081(long longValue31)
		{
			return Method00081(longValue31, 0L);
		}

		public string Method00117()
		{
			return Method00120().ToString();
		}

		public void Method00076()
		{
			long longValue76 = Method00077();
			do
			{
				currentCryptoKey = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
			}
			while (currentCryptoKey == 0L);
			hiddenValue = Method00073(longValue76, currentCryptoKey);
		}

		[SpecialName]
		public static ObscuredLong Method00097(ObscuredLong obscuredLong5)
		{
			long longValue77 = obscuredLong5.Method00077() + 1;
			obscuredLong5.hiddenValue = Method00073(longValue77, obscuredLong5.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredLong5.fakeValue = longValue77;
			}
			return obscuredLong5;
		}

		public static void Method00075(long longValue32)
		{
			cryptoKey = longValue32;
		}

		public static long Method00081(long longValue34, long longValue33)
		{
			if (longValue33 == 0L)
			{
				return longValue34 ^ cryptoKey;
			}
			return longValue34 ^ longValue33;
		}

		public static long Method00073(long longValue35)
		{
			return Method00073(longValue35, 0L);
		}

		private ObscuredLong(long longValue36)
		{
			currentCryptoKey = cryptoKey;
			hiddenValue = longValue36;
			fakeValue = 0L;
			inited = true;
		}

		public void Method00082(long longValue37)
		{
			inited = true;
			hiddenValue = longValue37;
			if (MonoBehaviour199.Method04071())
			{
				fakeValue = Method00077();
			}
		}

		[SpecialName]
		public static ObscuredLong Method00074(long longValue38)
		{
			ObscuredLong result = new ObscuredLong(Method00073(longValue38));
			if (MonoBehaviour199.Method04071())
			{
				result.fakeValue = longValue38;
			}
			return result;
		}

		public string ToString(string text325, IFormatProvider iFormatProvider19)
		{
			return Method00077().ToString(text325, iFormatProvider19);
		}

		public bool Equals(ObscuredLong obscuredLong6)
		{
			if (currentCryptoKey == obscuredLong6.currentCryptoKey)
			{
				return hiddenValue == obscuredLong6.hiddenValue;
			}
			return Method00081(hiddenValue, currentCryptoKey) == Method00081(obscuredLong6.hiddenValue, obscuredLong6.currentCryptoKey);
		}
	}
}
