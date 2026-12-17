using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	[Serializable]
	public struct ObscuredVector3
	{
		[Serializable]
		public struct RawEncryptedVector3
		{
			public int x;

			public int y;

			public int z;
		}

		private static int cryptoKey = 542369;

		private static readonly Vector3 initialFakeValue = Vector3.zero;

		[SerializeField]
		private int currentCryptoKey;

		[SerializeField]
		private RawEncryptedVector3 hiddenValue;

		[SerializeField]
		private Vector3 fakeValue;

		[SerializeField]
		private bool inited;

		public float x
		{
			get
			{
				float num = Method00152(hiddenValue.x);
				if (MonoBehaviour199.Method04071() && !fakeValue.Equals(initialFakeValue) && Math.Abs(num - fakeValue.x) > MonoBehaviour199.Method01031().number396)
				{
					MonoBehaviour199.Method01031().Method05592();
				}
				return num;
			}
			set
			{
				hiddenValue.x = Method00154(value);
				if (MonoBehaviour199.Method04071())
				{
					fakeValue.x = value;
				}
			}
		}

		public float y
		{
			get
			{
				float num = Method00152(hiddenValue.y);
				if (MonoBehaviour199.Method04071() && !fakeValue.Equals(initialFakeValue) && Math.Abs(num - fakeValue.y) > MonoBehaviour199.Method01031().number396)
				{
					MonoBehaviour199.Method01031().Method05592();
				}
				return num;
			}
			set
			{
				hiddenValue.y = Method00154(value);
				if (MonoBehaviour199.Method04071())
				{
					fakeValue.y = value;
				}
			}
		}

		public float z
		{
			get
			{
				float num = Method00152(hiddenValue.z);
				if (MonoBehaviour199.Method04071() && !fakeValue.Equals(initialFakeValue) && Math.Abs(num - fakeValue.z) > MonoBehaviour199.Method01031().number396)
				{
					MonoBehaviour199.Method01031().Method05592();
				}
				return num;
			}
			set
			{
				hiddenValue.z = Method00154(value);
				if (MonoBehaviour199.Method04071())
				{
					fakeValue.z = value;
				}
			}
		}

		public float this[int number1036]
		{
			get
			{
				switch (number1036)
				{
				case 0:
					return x;
				case 1:
					return y;
				case 2:
					return z;
				default:
					throw new IndexOutOfRangeException("Invalid ObscuredVector3 index!");
				}
			}
			set
			{
				switch (number1036)
				{
				case 0:
					x = value;
					break;
				case 1:
					y = value;
					break;
				case 2:
					z = value;
					break;
				default:
					throw new IndexOutOfRangeException("Invalid ObscuredVector3 index!");
				}
			}
		}

		public string Method00089(string text353)
		{
			return Method00077().ToString(text353);
		}

		public static RawEncryptedVector3 Method00073(Vector3 vector3_172, int number1037)
		{
			if (number1037 == 0)
			{
				number1037 = cryptoKey;
			}
			RawEncryptedVector3 result = default(RawEncryptedVector3);
			result.x = ObscuredFloat.Method00073(vector3_172.x, number1037);
			result.y = ObscuredFloat.Method00073(vector3_172.y, number1037);
			result.z = ObscuredFloat.Method00073(vector3_172.z, number1037);
			return result;
		}

		[SpecialName]
		public static ObscuredVector3 Method00074(Vector3 vector3_173)
		{
			ObscuredVector3 result = new ObscuredVector3(Method00073(vector3_173, cryptoKey));
			if (MonoBehaviour199.Method04071())
			{
				result.fakeValue = vector3_173;
			}
			return result;
		}

		[SpecialName]
		public static ObscuredVector3 Method00159(float number1038, ObscuredVector3 obscuredVector3_2)
		{
			return Method00074(number1038 * obscuredVector3_2.Method00077());
		}

		public override int GetHashCode()
		{
			return Method00077().GetHashCode();
		}

		public int Method00160()
		{
			return Method00077().GetHashCode();
		}

		private int Method00154(float number1039)
		{
			return ObscuredFloat.Method00073(number1039, cryptoKey);
		}

		private Vector3 Method00077()
		{
			if (!inited)
			{
				currentCryptoKey = cryptoKey;
				hiddenValue = Method00073(initialFakeValue, cryptoKey);
				fakeValue = initialFakeValue;
				inited = true;
			}
			Vector3 vector = default(Vector3);
			vector.x = ObscuredFloat.Method00081(hiddenValue.x, currentCryptoKey);
			vector.y = ObscuredFloat.Method00081(hiddenValue.y, currentCryptoKey);
			vector.z = ObscuredFloat.Method00081(hiddenValue.z, currentCryptoKey);
			if (MonoBehaviour199.Method04071() && !fakeValue.Equals(Vector3.zero) && !Method00155(vector, fakeValue))
			{
				MonoBehaviour199.Method01031().Method05592();
			}
			return vector;
		}

		public void Method00082(RawEncryptedVector3 rawEncryptedVector3_1)
		{
			inited = true;
			hiddenValue = rawEncryptedVector3_1;
			if (MonoBehaviour199.Method04071())
			{
				fakeValue = Method00077();
			}
		}

		[SpecialName]
		public static bool Method00140(ObscuredVector3 obscuredVector3_3, ObscuredVector3 obscuredVector3_4)
		{
			return obscuredVector3_3.Method00077() != obscuredVector3_4.Method00077();
		}

		[SpecialName]
		public static ObscuredVector3 Method00159(ObscuredVector3 obscuredVector3_5, float number1040)
		{
			return Method00074(obscuredVector3_5.Method00077() * number1040);
		}

		private int Method00161(float number1041)
		{
			return ObscuredFloat.Method00073(number1041, cryptoKey);
		}

		[SpecialName]
		public static bool Method00140(Vector3 vector3_174, ObscuredVector3 obscuredVector3_6)
		{
			return vector3_174 != obscuredVector3_6.Method00077();
		}

		[SpecialName]
		public static bool Method00141(Vector3 vector3_175, ObscuredVector3 obscuredVector3_7)
		{
			return vector3_175 == obscuredVector3_7.Method00077();
		}

		[SpecialName]
		public static ObscuredVector3 Method00162(ObscuredVector3 obscuredVector3_8)
		{
			return Method00074(-obscuredVector3_8.Method00077());
		}

		public override string ToString()
		{
			return Method00077().ToString();
		}

		[SpecialName]
		public static bool Method00140(ObscuredVector3 obscuredVector3_9, Vector3 vector3_176)
		{
			return obscuredVector3_9.Method00077() != vector3_176;
		}

		[SpecialName]
		public static ObscuredVector3 Method00163(Vector3 vector3_177, ObscuredVector3 obscuredVector3_10)
		{
			return Method00074(vector3_177 - obscuredVector3_10.Method00077());
		}

		[SpecialName]
		public static ObscuredVector3 Method00164(ObscuredVector3 obscuredVector3_11, float number1042)
		{
			return Method00074(obscuredVector3_11.Method00077() / number1042);
		}

		[SpecialName]
		public static ObscuredVector3 Method00165(ObscuredVector3 obscuredVector3_12, ObscuredVector3 obscuredVector3_13)
		{
			return Method00074(obscuredVector3_12.Method00077() + obscuredVector3_13.Method00077());
		}

		[SpecialName]
		public static bool Method00141(ObscuredVector3 obscuredVector3_14, Vector3 vector3_178)
		{
			return obscuredVector3_14.Method00077() == vector3_178;
		}

		public static Vector3 Method00081(RawEncryptedVector3 rawEncryptedVector3_2)
		{
			return Method00081(rawEncryptedVector3_2, 0);
		}

		public static Vector3 Method00081(RawEncryptedVector3 rawEncryptedVector3_3, int number1043)
		{
			if (number1043 == 0)
			{
				number1043 = cryptoKey;
			}
			Vector3 result = default(Vector3);
			result.x = ObscuredFloat.Method00081(rawEncryptedVector3_3.x, number1043);
			result.y = ObscuredFloat.Method00081(rawEncryptedVector3_3.y, number1043);
			result.z = ObscuredFloat.Method00081(rawEncryptedVector3_3.z, number1043);
			return result;
		}

		public override bool Equals(object value91)
		{
			return Method00077().Equals(value91);
		}

		[SpecialName]
		public static ObscuredVector3 Method00163(ObscuredVector3 obscuredVector3_15, ObscuredVector3 obscuredVector3_16)
		{
			return Method00074(obscuredVector3_15.Method00077() - obscuredVector3_16.Method00077());
		}

		public static RawEncryptedVector3 Method00073(Vector3 vector3_179)
		{
			return Method00073(vector3_179, 0);
		}

		[SpecialName]
		public static ObscuredVector3 Method00165(ObscuredVector3 obscuredVector3_17, Vector3 vector3_180)
		{
			return Method00074(obscuredVector3_17.Method00077() + vector3_180);
		}

		[SpecialName]
		public static bool Method00141(ObscuredVector3 obscuredVector3_18, ObscuredVector3 obscuredVector3_19)
		{
			return obscuredVector3_18.Method00077() == obscuredVector3_19.Method00077();
		}

		[SpecialName]
		public static Vector3 Method00074(ObscuredVector3 obscuredVector3_20)
		{
			return obscuredVector3_20.Method00077();
		}

		private ObscuredVector3(RawEncryptedVector3 rawEncryptedVector3_4)
		{
			currentCryptoKey = cryptoKey;
			hiddenValue = rawEncryptedVector3_4;
			fakeValue = initialFakeValue;
			inited = true;
		}

		[SpecialName]
		public static ObscuredVector3 Method00165(Vector3 vector3_181, ObscuredVector3 obscuredVector3_21)
		{
			return Method00074(vector3_181 + obscuredVector3_21.Method00077());
		}

		[SpecialName]
		public float Method00166(int number1044)
		{
			switch (number1044)
			{
			case 0:
				return x;
			case 1:
				return y;
			case 2:
				return z;
			default:
				throw new IndexOutOfRangeException("LT");
			}
		}

		public static void Method00075(int number1045)
		{
			cryptoKey = number1045;
		}

		[SpecialName]
		public void Method00167(float number1046)
		{
			hiddenValue.y = Method00161(number1046);
			if (MonoBehaviour199.Method04071())
			{
				fakeValue.y = number1046;
			}
		}

		public RawEncryptedVector3 Method00078()
		{
			Method00085();
			return hiddenValue;
		}

		public void Method00076()
		{
			Vector3 vector3_466 = Method00077();
			do
			{
				currentCryptoKey = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
			}
			while (currentCryptoKey == 0);
			hiddenValue = Method00073(vector3_466, currentCryptoKey);
		}

		[SpecialName]
		public static ObscuredVector3 Method00163(ObscuredVector3 obscuredVector3_22, Vector3 vector3_182)
		{
			return Method00074(obscuredVector3_22.Method00077() - vector3_182);
		}

		public void Method00085()
		{
			if (currentCryptoKey != cryptoKey)
			{
				hiddenValue = Method00073(Method00077(), cryptoKey);
				currentCryptoKey = cryptoKey;
			}
		}

		private bool Method00155(Vector3 vector3_184, Vector3 vector3_183)
		{
			float number3335 = MonoBehaviour199.Method01031().number396;
			return Math.Abs(vector3_184.x - vector3_183.x) < number3335 && Math.Abs(vector3_184.y - vector3_183.y) < number3335 && Math.Abs(vector3_184.z - vector3_183.z) < number3335;
		}

		private float Method00152(int number1047)
		{
			int number3336 = cryptoKey;
			if (currentCryptoKey != cryptoKey)
			{
				number3336 = currentCryptoKey;
			}
			return ObscuredFloat.Method00081(number1047, number3336);
		}

		public void Method00168()
		{
			Vector3 vector3_467 = Method00077();
			do
			{
				currentCryptoKey = UnityEngine.Random.Range(43, 35);
			}
			while (currentCryptoKey == 0);
			hiddenValue = Method00073(vector3_467, currentCryptoKey);
		}
	}
}
