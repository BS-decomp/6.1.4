using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	[Serializable]
	public struct ObscuredBool : IEquatable<ObscuredBool>
	{
		private static byte cryptoKey = 215;

		[SerializeField]
		private byte currentCryptoKey;

		[SerializeField]
		private int hiddenValue;

		[SerializeField]
		private bool fakeValue;

		[SerializeField]
		private bool fakeValueChanged;

		[SerializeField]
		private bool inited;

		public static int Method00073(bool flag641, byte byteValue188)
		{
			if (byteValue188 == 0)
			{
				byteValue188 = cryptoKey;
			}
			int num = ((!flag641) ? 181 : 213);
			return num ^ byteValue188;
		}

		[SpecialName]
		public static ObscuredBool Method00074(bool flag642)
		{
			ObscuredBool result = new ObscuredBool(Method00073(flag642));
			if (MonoBehaviour199.Method04071())
			{
				result.fakeValue = flag642;
				result.fakeValueChanged = true;
			}
			return result;
		}

		[SpecialName]
		public static bool Method00074(ObscuredBool obscuredBool2)
		{
			return obscuredBool2.Method00077();
		}

		public static void Method00075(byte byteValue189)
		{
			cryptoKey = byteValue189;
		}

		public void Method00076()
		{
			bool flag1467 = Method00077();
			currentCryptoKey = (byte)UnityEngine.Random.Range(1, 150);
			hiddenValue = Method00073(flag1467, currentCryptoKey);
		}

		private bool Method00077()
		{
			if (!inited)
			{
				currentCryptoKey = cryptoKey;
				hiddenValue = Method00073(false);
				fakeValue = false;
				fakeValueChanged = true;
				inited = true;
			}
			int num = hiddenValue;
			num ^= currentCryptoKey;
			bool flag = num != 181;
			if (MonoBehaviour199.Method04071() && fakeValueChanged && flag != fakeValue)
			{
				MonoBehaviour199.Method01031().Method05592();
			}
			return flag;
		}

		public override bool Equals(object value61)
		{
			if (!(value61 is ObscuredBool))
			{
				return false;
			}
			return Equals((ObscuredBool)value61);
		}

		private ObscuredBool(int number990)
		{
			currentCryptoKey = cryptoKey;
			hiddenValue = number990;
			fakeValue = false;
			fakeValueChanged = false;
			inited = true;
		}

		public int Method00078()
		{
			Method00085();
			return hiddenValue;
		}

		public bool Method00079(ObscuredBool obscuredBool3)
		{
			if (currentCryptoKey == obscuredBool3.currentCryptoKey)
			{
				return hiddenValue == obscuredBool3.hiddenValue;
			}
			return Method00081(hiddenValue, currentCryptoKey) == Method00081(obscuredBool3.hiddenValue, obscuredBool3.currentCryptoKey);
		}

		private bool Method00080()
		{
			if (!inited)
			{
				currentCryptoKey = cryptoKey;
				hiddenValue = Method00073(false);
				fakeValue = true;
				fakeValueChanged = true;
				inited = true;
			}
			int num = hiddenValue;
			num ^= currentCryptoKey;
			bool flag = num != 136;
			if (MonoBehaviour199.Method04071() && fakeValueChanged && flag != fakeValue)
			{
				MonoBehaviour199.Method01031().Method05592();
			}
			return flag;
		}

		public bool Equals(ObscuredBool obscuredBool4)
		{
			if (currentCryptoKey == obscuredBool4.currentCryptoKey)
			{
				return hiddenValue == obscuredBool4.hiddenValue;
			}
			return Method00081(hiddenValue, currentCryptoKey) == Method00081(obscuredBool4.hiddenValue, obscuredBool4.currentCryptoKey);
		}

		public static bool Method00081(int number991)
		{
			return Method00081(number991, 0);
		}

		public void Method00082(int number992)
		{
			inited = true;
			hiddenValue = number992;
			if (MonoBehaviour199.Method04071())
			{
				fakeValue = Method00077();
				fakeValueChanged = true;
			}
		}

		public bool Method00083(object value62)
		{
			if (!(value62 is ObscuredBool))
			{
				return false;
			}
			return Method00079((ObscuredBool)value62);
		}

		[SpecialName]
		public static bool Method00084(ObscuredBool obscuredBool5)
		{
			return obscuredBool5.Method00077();
		}

		public void Method00085()
		{
			if (currentCryptoKey != cryptoKey)
			{
				hiddenValue = Method00073(Method00077(), cryptoKey);
				currentCryptoKey = cryptoKey;
			}
		}

		private bool Method00086()
		{
			if (!inited)
			{
				currentCryptoKey = cryptoKey;
				hiddenValue = Method00073(true);
				fakeValue = true;
				fakeValueChanged = false;
				inited = true;
			}
			int num = hiddenValue;
			num ^= currentCryptoKey;
			bool flag = num != 162;
			if (MonoBehaviour199.Method04071() && fakeValueChanged && flag != fakeValue)
			{
				MonoBehaviour199.Method01031().Method05592();
			}
			return flag;
		}

		public void Method00087()
		{
			if (currentCryptoKey != cryptoKey)
			{
				hiddenValue = Method00073(Method00086(), cryptoKey);
				currentCryptoKey = cryptoKey;
			}
		}

		public static bool Method00081(int number993, byte byteValue190)
		{
			if (byteValue190 == 0)
			{
				byteValue190 = cryptoKey;
			}
			number993 ^= byteValue190;
			return number993 != 181;
		}

		public string Method00088()
		{
			return Method00086().ToString();
		}

		public static int Method00073(bool flag643)
		{
			return Method00073(flag643, 0);
		}

		public override int GetHashCode()
		{
			return Method00077().GetHashCode();
		}

		public override string ToString()
		{
			return Method00077().ToString();
		}
	}
}
