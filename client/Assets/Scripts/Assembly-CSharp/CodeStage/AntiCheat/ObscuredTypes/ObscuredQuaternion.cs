using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	[Serializable]
	public struct ObscuredQuaternion
	{
		[Serializable]
		public struct RawEncryptedQuaternion
		{
			public int x;

			public int y;

			public int z;

			public int w;
		}

		private static int cryptoKey = 120205;

		private static readonly Quaternion initialFakeValue = Quaternion.identity;

		[SerializeField]
		private int currentCryptoKey;

		[SerializeField]
		private RawEncryptedQuaternion hiddenValue;

		[SerializeField]
		private Quaternion fakeValue;

		[SerializeField]
		private bool inited;

		public void Method00082(RawEncryptedQuaternion rawEncryptedQuaternion1)
		{
			inited = true;
			hiddenValue = rawEncryptedQuaternion1;
			if (MonoBehaviour199.Method04071())
			{
				fakeValue = Method00077();
			}
		}

		public static Quaternion Method00104(RawEncryptedQuaternion rawEncryptedQuaternion2, int number1021)
		{
			if (number1021 == 0)
			{
				number1021 = cryptoKey;
			}
			Quaternion result = default(Quaternion);
			result.x = ObscuredFloat.Method00081(rawEncryptedQuaternion2.x, number1021);
			result.y = ObscuredFloat.Method00081(rawEncryptedQuaternion2.y, number1021);
			result.z = ObscuredFloat.Method00081(rawEncryptedQuaternion2.z, number1021);
			result.w = ObscuredFloat.Method00081(rawEncryptedQuaternion2.w, number1021);
			return result;
		}

		public static RawEncryptedQuaternion Method00073(Quaternion rotation14)
		{
			return Method00073(rotation14, 0);
		}

		public static Quaternion Method00081(RawEncryptedQuaternion rawEncryptedQuaternion3)
		{
			return Method00081(rawEncryptedQuaternion3, 0);
		}

		public int Method00124()
		{
			return Method00077().GetHashCode();
		}

		public string Method00088(string text326)
		{
			return Method00086().ToString(text326);
		}

		public void Method00076()
		{
			Quaternion rotation64 = Method00077();
			do
			{
				currentCryptoKey = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
			}
			while (currentCryptoKey == 0);
			hiddenValue = Method00073(rotation64, currentCryptoKey);
		}

		public static RawEncryptedQuaternion Method00073(Quaternion rotation15, int number1022)
		{
			if (number1022 == 0)
			{
				number1022 = cryptoKey;
			}
			RawEncryptedQuaternion result = default(RawEncryptedQuaternion);
			result.x = ObscuredFloat.Method00073(rotation15.x, number1022);
			result.y = ObscuredFloat.Method00073(rotation15.y, number1022);
			result.z = ObscuredFloat.Method00073(rotation15.z, number1022);
			result.w = ObscuredFloat.Method00073(rotation15.w, number1022);
			return result;
		}

		private ObscuredQuaternion(RawEncryptedQuaternion rawEncryptedQuaternion4)
		{
			currentCryptoKey = cryptoKey;
			hiddenValue = rawEncryptedQuaternion4;
			fakeValue = initialFakeValue;
			inited = true;
		}

		public RawEncryptedQuaternion Method00078()
		{
			Method00085();
			return hiddenValue;
		}

		public string Method00089(string text327)
		{
			return Method00077().ToString(text327);
		}

		private Quaternion Method00077()
		{
			if (!inited)
			{
				currentCryptoKey = cryptoKey;
				hiddenValue = Method00073(initialFakeValue);
				fakeValue = initialFakeValue;
				inited = true;
			}
			Quaternion quaternion = default(Quaternion);
			quaternion.x = ObscuredFloat.Method00081(hiddenValue.x, currentCryptoKey);
			quaternion.y = ObscuredFloat.Method00081(hiddenValue.y, currentCryptoKey);
			quaternion.z = ObscuredFloat.Method00081(hiddenValue.z, currentCryptoKey);
			quaternion.w = ObscuredFloat.Method00081(hiddenValue.w, currentCryptoKey);
			if (MonoBehaviour199.Method04071() && !fakeValue.Equals(initialFakeValue) && !Method00126(quaternion, fakeValue))
			{
				MonoBehaviour199.Method01031().Method05592();
			}
			return quaternion;
		}

		public static Quaternion Method00081(RawEncryptedQuaternion rawEncryptedQuaternion5, int number1023)
		{
			if (number1023 == 0)
			{
				number1023 = cryptoKey;
			}
			Quaternion result = default(Quaternion);
			result.x = ObscuredFloat.Method00081(rawEncryptedQuaternion5.x, number1023);
			result.y = ObscuredFloat.Method00081(rawEncryptedQuaternion5.y, number1023);
			result.z = ObscuredFloat.Method00081(rawEncryptedQuaternion5.z, number1023);
			result.w = ObscuredFloat.Method00081(rawEncryptedQuaternion5.w, number1023);
			return result;
		}

		public override string ToString()
		{
			return Method00077().ToString();
		}

		public void Method00085()
		{
			if (currentCryptoKey != cryptoKey)
			{
				hiddenValue = Method00073(Method00077(), cryptoKey);
				currentCryptoKey = cryptoKey;
			}
		}

		public static RawEncryptedQuaternion Method00125(Quaternion rotation16)
		{
			return Method00073(rotation16, 0);
		}

		public override int GetHashCode()
		{
			return Method00077().GetHashCode();
		}

		private Quaternion Method00086()
		{
			if (!inited)
			{
				currentCryptoKey = cryptoKey;
				hiddenValue = Method00125(initialFakeValue);
				fakeValue = initialFakeValue;
				inited = false;
			}
			Quaternion quaternion = default(Quaternion);
			quaternion.x = ObscuredFloat.Method00081(hiddenValue.x, currentCryptoKey);
			quaternion.y = ObscuredFloat.Method00081(hiddenValue.y, currentCryptoKey);
			quaternion.z = ObscuredFloat.Method00081(hiddenValue.z, currentCryptoKey);
			quaternion.w = ObscuredFloat.Method00081(hiddenValue.w, currentCryptoKey);
			if (MonoBehaviour199.Method04071() && !fakeValue.Equals(initialFakeValue) && !Method00126(quaternion, fakeValue))
			{
				MonoBehaviour199.Method01037().Method05592();
			}
			return quaternion;
		}

		private bool Method00126(Quaternion rotation18, Quaternion rotation17)
		{
			float number3332 = MonoBehaviour199.Method01031().number397;
			return Math.Abs(rotation18.x - rotation17.x) < number3332 && Math.Abs(rotation18.y - rotation17.y) < number3332 && Math.Abs(rotation18.z - rotation17.z) < number3332 && Math.Abs(rotation18.w - rotation17.w) < number3332;
		}

		[SpecialName]
		public static ObscuredQuaternion Method00074(Quaternion rotation19)
		{
			ObscuredQuaternion result = new ObscuredQuaternion(Method00073(rotation19));
			if (MonoBehaviour199.Method04071())
			{
				result.fakeValue = rotation19;
			}
			return result;
		}

		[SpecialName]
		public static Quaternion Method00114(ObscuredQuaternion obscuredQuaternion1)
		{
			return obscuredQuaternion1.Method00086();
		}

		public static void Method00075(int number1024)
		{
			cryptoKey = number1024;
		}

		[SpecialName]
		public static Quaternion Method00074(ObscuredQuaternion obscuredQuaternion2)
		{
			return obscuredQuaternion2.Method00077();
		}
	}
}
