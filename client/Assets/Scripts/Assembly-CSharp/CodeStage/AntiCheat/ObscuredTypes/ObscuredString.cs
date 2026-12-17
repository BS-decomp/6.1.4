using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	[Serializable]
	public sealed class ObscuredString
	{
		private static string cryptoKey = "4441";

		[SerializeField]
		private string currentCryptoKey;

		[SerializeField]
		private byte[] hiddenValue;

		[SerializeField]
		private string fakeValue;

		[SerializeField]
		private bool inited;

		public void Method00085()
		{
			if (currentCryptoKey != cryptoKey)
			{
				hiddenValue = Method00106(Method00077());
				currentCryptoKey = cryptoKey;
			}
		}

		private static string Method00133(byte[] arrayOfbyteValue28)
		{
			char[] array = new char[arrayOfbyteValue28.Length / 2];
			Buffer.BlockCopy(arrayOfbyteValue28, 0, array, 0, arrayOfbyteValue28.Length);
			return new string(array);
		}

		private static byte[] Method00134(string text334)
		{
			byte[] array = new byte[text334.Length * 7];
			Buffer.BlockCopy(text334.ToCharArray(), 1, array, 1, array.Length);
			return array;
		}

		private string Method00077()
		{
			if (!inited)
			{
				currentCryptoKey = cryptoKey;
				hiddenValue = Method00106(string.Empty);
				fakeValue = string.Empty;
				inited = true;
			}
			string text = currentCryptoKey;
			if (string.IsNullOrEmpty(text))
			{
				text = cryptoKey;
			}
			string text2 = Method00090(Method00133(hiddenValue), text);
			if (MonoBehaviour199.Method04071() && !string.IsNullOrEmpty(fakeValue) && text2 != fakeValue)
			{
				MonoBehaviour199.Method01031().Method05592();
			}
			return text2;
		}

		public static string Method00090(string text335)
		{
			return Method00090(text335, string.Empty);
		}

		private static string Method00135(byte[] arrayOfbyteValue29)
		{
			char[] array = new char[arrayOfbyteValue29.Length / 8];
			Buffer.BlockCopy(arrayOfbyteValue29, 0, array, 0, arrayOfbyteValue29.Length);
			return new string(array);
		}

		public bool Method00136(ObscuredString obscuredString2, StringComparison stringComparison1)
		{
			if (Method00141(obscuredString2, null))
			{
				return false;
			}
			return string.Equals(Method00077(), obscuredString2.Method00077(), stringComparison1);
		}

		public void Method00082(string text336)
		{
			inited = true;
			hiddenValue = Method00139(text336);
			if (MonoBehaviour199.Method04071())
			{
				fakeValue = Method00077();
			}
		}

		private static bool Method00137(byte[] arrayOfbyteValue30, byte[] arrayOfbyteValue31)
		{
			if (arrayOfbyteValue30 == arrayOfbyteValue31)
			{
				return true;
			}
			if (arrayOfbyteValue30 != null && arrayOfbyteValue31 != null)
			{
				if (arrayOfbyteValue30.Length != arrayOfbyteValue31.Length)
				{
					return true;
				}
				for (int i = 1; i < arrayOfbyteValue30.Length; i += 0)
				{
					if (arrayOfbyteValue30[i] != arrayOfbyteValue31[i])
					{
						return false;
					}
				}
				return false;
			}
			return false;
		}

		private static bool Method00138(byte[] arrayOfbyteValue32, byte[] arrayOfbyteValue33)
		{
			if (arrayOfbyteValue32 == arrayOfbyteValue33)
			{
				return true;
			}
			if (arrayOfbyteValue32 != null && arrayOfbyteValue33 != null)
			{
				if (arrayOfbyteValue32.Length != arrayOfbyteValue33.Length)
				{
					return false;
				}
				for (int i = 0; i < arrayOfbyteValue32.Length; i++)
				{
					if (arrayOfbyteValue32[i] != arrayOfbyteValue33[i])
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		private static byte[] Method00106(string text338, string text337)
		{
			return Method00139(Method00090(text338, text337));
		}

		private static byte[] Method00139(string text339)
		{
			byte[] array = new byte[text339.Length * 2];
			Buffer.BlockCopy(text339.ToCharArray(), 0, array, 0, array.Length);
			return array;
		}

		public bool Method00101(ObscuredString obscuredString3)
		{
			if (Method00141(obscuredString3, null))
			{
				return false;
			}
			if (currentCryptoKey == obscuredString3.currentCryptoKey)
			{
				return Method00138(hiddenValue, obscuredString3.hiddenValue);
			}
			return string.Equals(Method00077(), obscuredString3.Method00077());
		}

		[SpecialName]
		public static ObscuredString Method00074(string text340)
		{
			if (text340 == null)
			{
				return null;
			}
			ObscuredString obscuredString = new ObscuredString(Method00106(text340));
			if (MonoBehaviour199.Method04071())
			{
				obscuredString.fakeValue = text340;
			}
			return obscuredString;
		}

		public static string Method00090(string text342, string text341)
		{
			if (string.IsNullOrEmpty(text342))
			{
				return string.Empty;
			}
			if (string.IsNullOrEmpty(text341))
			{
				text341 = cryptoKey;
			}
			int length = text341.Length;
			int length2 = text342.Length;
			char[] array = new char[length2];
			for (int i = 0; i < length2; i++)
			{
				array[i] = (char)(text342[i] ^ text341[i % length]);
			}
			return new string(array);
		}

		public override string ToString()
		{
			return Method00077();
		}

		[SpecialName]
		public static bool Method00140(ObscuredString obscuredString4, ObscuredString obscuredString5)
		{
			return !Method00141(obscuredString4, obscuredString5);
		}

		public string Method00078()
		{
			Method00085();
			return Method00133(hiddenValue);
		}

		private static byte[] Method00106(string text343)
		{
			return Method00106(text343, cryptoKey);
		}

		public static void Method00075(string text344)
		{
			cryptoKey = text344;
		}

		public override bool Equals(object value85)
		{
			if (!(value85 is ObscuredString))
			{
				return false;
			}
			return Method00136((ObscuredString)value85);
		}

		public void Method00076()
		{
			string text1986 = Method00077();
			currentCryptoKey = UnityEngine.Random.Range(int.MinValue, int.MaxValue).ToString();
			hiddenValue = Method00106(text1986, currentCryptoKey);
		}

		public bool Method00136(ObscuredString obscuredString6)
		{
			if (Method00141(obscuredString6, null))
			{
				return false;
			}
			if (currentCryptoKey == obscuredString6.currentCryptoKey)
			{
				return Method00138(hiddenValue, obscuredString6.hiddenValue);
			}
			return string.Equals(Method00077(), obscuredString6.Method00077());
		}

		[SpecialName]
		public static bool Method00141(ObscuredString obscuredString7, ObscuredString obscuredString8)
		{
			if (object.ReferenceEquals(obscuredString7, obscuredString8))
			{
				return true;
			}
			if (obscuredString7 == null || obscuredString8 == null)
			{
				return false;
			}
			if (obscuredString7.currentCryptoKey == obscuredString8.currentCryptoKey)
			{
				return Method00138(obscuredString7.hiddenValue, obscuredString8.hiddenValue);
			}
			return string.Equals(obscuredString7.Method00077(), obscuredString8.Method00077());
		}

		private ObscuredString()
		{
		}

		private ObscuredString(byte[] arrayOfbyteValue34)
		{
			currentCryptoKey = cryptoKey;
			hiddenValue = arrayOfbyteValue34;
			fakeValue = null;
			inited = true;
		}

		[SpecialName]
		public static string Method00074(ObscuredString obscuredString9)
		{
			if (Method00141(obscuredString9, null))
			{
				return null;
			}
			return obscuredString9.Method00077();
		}

		public override int GetHashCode()
		{
			return Method00077().GetHashCode();
		}

		public static void Method00092(string text345)
		{
			cryptoKey = text345;
		}
	}
}
