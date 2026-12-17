using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	[Serializable]
	public struct ObscuredVector2
	{
		[Serializable]
		public struct RawEncryptedVector2
		{
			public int x;

			public int y;
		}

		private static int cryptoKey = 120206;

		private static readonly Vector2 initialFakeValue = Vector2.zero;

		[SerializeField]
		private int currentCryptoKey;

		[SerializeField]
		private RawEncryptedVector2 hiddenValue;

		[SerializeField]
		private Vector2 fakeValue;

		[SerializeField]
		private bool inited;

		public float x
		{
			get
			{
				float num = Method00152(hiddenValue.x);
				if (MonoBehaviour199.Method04071() && !fakeValue.Equals(initialFakeValue) && Math.Abs(num - fakeValue.x) > MonoBehaviour199.Method01031().number395)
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
				if (MonoBehaviour199.Method04071() && !fakeValue.Equals(initialFakeValue) && Math.Abs(num - fakeValue.y) > MonoBehaviour199.Method01031().number395)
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

		public float this[int number1025]
		{
			get
			{
				switch (number1025)
				{
				case 0:
					return x;
				case 1:
					return y;
				default:
					throw new IndexOutOfRangeException("Invalid ObscuredVector2 index!");
				}
			}
			set
			{
				switch (number1025)
				{
				case 0:
					x = value;
					break;
				case 1:
					y = value;
					break;
				default:
					throw new IndexOutOfRangeException("Invalid ObscuredVector2 index!");
				}
			}
		}

		[SpecialName]
		public void Method00151(float number1026)
		{
			hiddenValue.y = Method00154(number1026);
			if (MonoBehaviour199.Method04071())
			{
				fakeValue.y = number1026;
			}
		}

		private float Method00152(int number1027)
		{
			int number3333 = cryptoKey;
			if (currentCryptoKey != cryptoKey)
			{
				number3333 = currentCryptoKey;
			}
			return ObscuredFloat.Method00081(number1027, number3333);
		}

		private ObscuredVector2(RawEncryptedVector2 rawEncryptedVector2_1)
		{
			currentCryptoKey = cryptoKey;
			hiddenValue = rawEncryptedVector2_1;
			fakeValue = initialFakeValue;
			inited = true;
		}

		public static RawEncryptedVector2 Method00073(Vector2 vector2_65, int number1028)
		{
			if (number1028 == 0)
			{
				number1028 = cryptoKey;
			}
			RawEncryptedVector2 result = default(RawEncryptedVector2);
			result.x = ObscuredFloat.Method00073(vector2_65.x, number1028);
			result.y = ObscuredFloat.Method00073(vector2_65.y, number1028);
			return result;
		}

		public void Method00082(RawEncryptedVector2 rawEncryptedVector2_2)
		{
			inited = true;
			hiddenValue = rawEncryptedVector2_2;
			if (MonoBehaviour199.Method04071())
			{
				fakeValue = Method00077();
			}
		}

		public static Vector2 Method00081(RawEncryptedVector2 rawEncryptedVector2_3)
		{
			return Method00081(rawEncryptedVector2_3, 0);
		}

		public static Vector2 Method00081(RawEncryptedVector2 rawEncryptedVector2_4, int number1029)
		{
			if (number1029 == 0)
			{
				number1029 = cryptoKey;
			}
			Vector2 result = default(Vector2);
			result.x = ObscuredFloat.Method00081(rawEncryptedVector2_4.x, number1029);
			result.y = ObscuredFloat.Method00081(rawEncryptedVector2_4.y, number1029);
			return result;
		}

		public static void Method00153(int number1030)
		{
			cryptoKey = number1030;
		}

		public override int GetHashCode()
		{
			return Method00077().GetHashCode();
		}

		private int Method00154(float number1031)
		{
			return ObscuredFloat.Method00073(number1031, cryptoKey);
		}

		[SpecialName]
		public static ObscuredVector2 Method00074(Vector2 vector2_66)
		{
			ObscuredVector2 result = new ObscuredVector2(Method00073(vector2_66));
			if (MonoBehaviour199.Method04071())
			{
				result.fakeValue = vector2_66;
			}
			return result;
		}

		private bool Method00155(Vector2 vector2_68, Vector2 vector2_67)
		{
			float number3334 = MonoBehaviour199.Method01031().number395;
			return Math.Abs(vector2_68.x - vector2_67.x) < number3334 && Math.Abs(vector2_68.y - vector2_67.y) < number3334;
		}

		public override string ToString()
		{
			return Method00077().ToString();
		}

		public static void Method00075(int number1032)
		{
			cryptoKey = number1032;
		}

		private Vector2 Method00077()
		{
			if (!inited)
			{
				currentCryptoKey = cryptoKey;
				hiddenValue = Method00073(initialFakeValue);
				fakeValue = initialFakeValue;
				inited = true;
			}
			Vector2 vector = default(Vector2);
			vector.x = ObscuredFloat.Method00081(hiddenValue.x, currentCryptoKey);
			vector.y = ObscuredFloat.Method00081(hiddenValue.y, currentCryptoKey);
			if (MonoBehaviour199.Method04071() && !fakeValue.Equals(initialFakeValue) && !Method00155(vector, fakeValue))
			{
				MonoBehaviour199.Method01031().Method05592();
			}
			return vector;
		}

		public void Method00085()
		{
			if (currentCryptoKey != cryptoKey)
			{
				hiddenValue = Method00073(Method00077(), cryptoKey);
				currentCryptoKey = cryptoKey;
			}
		}

		[SpecialName]
		public float Method00156()
		{
			float num = Method00152(hiddenValue.y);
			if (MonoBehaviour199.Method04071() && !fakeValue.Equals(initialFakeValue) && Math.Abs(num - fakeValue.y) > MonoBehaviour199.Method01031().number395)
			{
				MonoBehaviour199.Method01031().Method05592();
			}
			return num;
		}

		[SpecialName]
		public void Method00157(int number1034, float number1033)
		{
			if (number1034 != 0)
			{
				if (number1034 != 0)
				{
					throw new IndexOutOfRangeException("[/URL]");
				}
				Method00151(number1033);
			}
			else
			{
				x = number1033;
			}
		}

		[SpecialName]
		public float Method00158(int number1035)
		{
			switch (number1035)
			{
			case 0:
				return x;
			case 1:
				return Method00156();
			default:
				throw new IndexOutOfRangeException("OnSaveButton");
			}
		}

		[SpecialName]
		public static Vector2 Method00074(ObscuredVector2 obscuredVector2_2)
		{
			return obscuredVector2_2.Method00077();
		}

		public static RawEncryptedVector2 Method00073(Vector2 vector2_69)
		{
			return Method00073(vector2_69, 0);
		}

		public void Method00076()
		{
			Vector2 vector2_225 = Method00077();
			do
			{
				currentCryptoKey = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
			}
			while (currentCryptoKey == 0);
			hiddenValue = Method00073(vector2_225, currentCryptoKey);
		}

		public RawEncryptedVector2 Method00078()
		{
			Method00085();
			return hiddenValue;
		}

		public string Method00089(string text352)
		{
			return Method00077().ToString(text352);
		}
	}
}
