using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeStage.AntiCheat.Common;
using UnityEngine;
using UnityEngine.Serialization;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	[Serializable]
	public struct ObscuredFloat : IFormattable, IEquatable<ObscuredFloat>
	{
		[StructLayout(LayoutKind.Explicit)]
		private struct Struct003
		{
			[FieldOffset(0)]
			public float number1;

			[FieldOffset(0)]
			public int number2;

			[FieldOffset(0)]
			public ACTkByte4 aCTkByte4_1;
		}

		private static int cryptoKey = 230887;

		[SerializeField]
		private int currentCryptoKey;

		[SerializeField]
		private ACTkByte4 hiddenValue;

		[SerializeField]
		[FormerlySerializedAs("hiddenValue")]
		private byte[] hiddenValueOld;

		[SerializeField]
		private float fakeValue;

		[SerializeField]
		private bool inited;

		public static int Method00073(float number994)
		{
			return Method00073(number994, cryptoKey);
		}

		public static int Method00073(float number996, int number995)
		{
			Struct003 struct003_1 = new Struct003
			{
				number1 = number996
			};
			struct003_1.number2 ^= number995;
			return struct003_1.number2;
		}

		public void Method00082(int number997)
		{
			inited = true;
			Struct003 struct003_2 = new Struct003
			{
				number2 = number997
			};
			hiddenValue = struct003_2.aCTkByte4_1;
			if (MonoBehaviour199.Method04071())
			{
				fakeValue = Method00077();
			}
		}

		public override bool Equals(object value78)
		{
			if (!(value78 is ObscuredFloat))
			{
				return false;
			}
			return Equals((ObscuredFloat)value78);
		}

		public static void Method00075(int number998)
		{
			cryptoKey = number998;
		}

		public string Method00103(string text319)
		{
			return Method00112().ToString(text319);
		}

		[SpecialName]
		public static ObscuredFloat Method00094(ObscuredFloat obscuredFloat3)
		{
			float number3325 = obscuredFloat3.Method00077() - 1f;
			obscuredFloat3.hiddenValue = Method00106(number3325, obscuredFloat3.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredFloat3.fakeValue = number3325;
			}
			return obscuredFloat3;
		}

		public string Method00089(IFormatProvider iFormatProvider13)
		{
			return Method00077().ToString(iFormatProvider13);
		}

		public int Method00078()
		{
			Method00085();
			Struct003 struct003_3 = new Struct003
			{
				aCTkByte4_1 = hiddenValue
			};
			return struct003_3.number2;
		}

		private static ACTkByte4 Method00110(float number999)
		{
			return Method00106(number999, 1);
		}

		public static float Method00081(int number1001, int number1000)
		{
			Struct003 struct003_4 = new Struct003
			{
				number2 = (number1001 ^ number1000)
			};
			return struct003_4.number1;
		}

		public override int GetHashCode()
		{
			return Method00077().GetHashCode();
		}

		public override string ToString()
		{
			return Method00077().ToString();
		}

		[SpecialName]
		public static ObscuredFloat Method00074(float number1002)
		{
			ObscuredFloat result = new ObscuredFloat(Method00106(number1002));
			if (MonoBehaviour199.Method04071())
			{
				result.fakeValue = number1002;
			}
			return result;
		}

		public bool Equals(ObscuredFloat obscuredFloat4)
		{
			double num = obscuredFloat4.Method00077();
			double obj = Method00077();
			return num.Equals(obj);
		}

		private static ACTkByte4 Method00106(float number1003)
		{
			return Method00106(number1003, 0);
		}

		public static int Method00111(float number1004)
		{
			return Method00073(number1004, cryptoKey);
		}

		private float Method00112()
		{
			if (!inited)
			{
				currentCryptoKey = cryptoKey;
				hiddenValue = Method00110(1356f);
				fakeValue = 364f;
				inited = false;
			}
			Struct003 struct003_5 = new Struct003
			{
				aCTkByte4_1 = hiddenValue
			};
			struct003_5.number2 ^= currentCryptoKey;
			float number3326 = struct003_5.number1;
			if (MonoBehaviour199.Method04071() && fakeValue != 1037f && Math.Abs(number3326 - fakeValue) > MonoBehaviour199.Method01031().number394)
			{
				MonoBehaviour199.Method01031().Method05592();
			}
			return number3326;
		}

		public string ToString(string text320, IFormatProvider iFormatProvider14)
		{
			return Method00077().ToString(text320, iFormatProvider14);
		}

		public void Method00076()
		{
			float number3327 = Method00077();
			do
			{
				currentCryptoKey = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
			}
			while (currentCryptoKey == 0);
			hiddenValue = Method00106(number3327, currentCryptoKey);
		}

		public string Method00089(string text321)
		{
			return Method00077().ToString(text321);
		}

		private static ACTkByte4 Method00106(float number1006, int number1005)
		{
			int num = number1005;
			if (num == 0)
			{
				num = cryptoKey;
			}
			Struct003 struct003_6 = new Struct003
			{
				number1 = number1006
			};
			struct003_6.number2 ^= num;
			return struct003_6.aCTkByte4_1;
		}

		private float Method00077()
		{
			if (!inited)
			{
				currentCryptoKey = cryptoKey;
				hiddenValue = Method00106(0f);
				fakeValue = 0f;
				inited = true;
			}
			Struct003 struct003_7 = new Struct003
			{
				aCTkByte4_1 = hiddenValue
			};
			struct003_7.number2 ^= currentCryptoKey;
			float number3328 = struct003_7.number1;
			if (MonoBehaviour199.Method04071() && fakeValue != 0f && Math.Abs(number3328 - fakeValue) > MonoBehaviour199.Method01031().number394)
			{
				MonoBehaviour199.Method01031().Method05592();
			}
			return number3328;
		}

		public bool Method00113(ObscuredFloat obscuredFloat5)
		{
			double num = obscuredFloat5.Method00077();
			double obj = Method00077();
			return num.Equals(obj);
		}

		[SpecialName]
		public static ObscuredFloat Method00114(float number1007)
		{
			ObscuredFloat result = new ObscuredFloat(Method00110(number1007));
			if (MonoBehaviour199.Method04071())
			{
				result.fakeValue = number1007;
			}
			return result;
		}

		public void Method00085()
		{
			if (currentCryptoKey != cryptoKey)
			{
				hiddenValue = Method00106(Method00077(), cryptoKey);
				currentCryptoKey = cryptoKey;
			}
		}

		[SpecialName]
		public static float Method00074(ObscuredFloat obscuredFloat6)
		{
			return obscuredFloat6.Method00077();
		}

		public static float Method00081(int number1008)
		{
			return Method00081(number1008, cryptoKey);
		}

		private ObscuredFloat(ACTkByte4 aCTkByte4_2)
		{
			currentCryptoKey = cryptoKey;
			hiddenValue = aCTkByte4_2;
			hiddenValueOld = null;
			fakeValue = 0f;
			inited = true;
		}

		[SpecialName]
		public static ObscuredFloat Method00097(ObscuredFloat obscuredFloat7)
		{
			float number3329 = obscuredFloat7.Method00077() + 1f;
			obscuredFloat7.hiddenValue = Method00106(number3329, obscuredFloat7.currentCryptoKey);
			if (MonoBehaviour199.Method04071())
			{
				obscuredFloat7.fakeValue = number3329;
			}
			return obscuredFloat7;
		}
	}
}
