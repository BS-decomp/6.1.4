using System;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

public class Class315
{
	[Serializable]
	private struct Byte4
	{
		public byte b1;

		public byte b2;

		public byte b3;

		public byte b4;
	}

	[StructLayout(LayoutKind.Explicit)]
	private struct Struct026
	{
		[FieldOffset(0)]
		public float number728;

		[FieldOffset(0)]
		public Byte4 byte4_2;
	}

	public global::Class103<byte> class103_22;

	private Struct026 struct026_1 = default(Struct026);

	public void Method05060(float number2637)
	{
		struct026_1.number728 = number2637;
		class103_22.Method00212(struct026_1.byte4_2.b1);
		class103_22.Method00212(struct026_1.byte4_2.b2);
		class103_22.Method00212(struct026_1.byte4_2.b3);
		class103_22.Method00212(struct026_1.byte4_2.b4);
	}

	public void Method05996(bool flag1252)
	{
		class103_22.Method00212((!flag1252) ? ((byte)1) : ((byte)0));
	}

	public void Method05060(Class012 class012_162)
	{
		Method05060(class012_162.Method00620());
	}

	public void Method05060(int number2638)
	{
		class103_22.Method00212((byte)(number2638 >> 24));
		class103_22.Method00212((byte)(number2638 >> 16));
		class103_22.Method00212((byte)(number2638 >> 8));
		class103_22.Method00212((byte)number2638);
	}

	public void Method05065(short shortValue21)
	{
		class103_22.Method00212((byte)(shortValue21 >> 8));
		class103_22.Method00212((byte)shortValue21);
	}

	public void Method05060(int[] arrayOfNumber44)
	{
		Method05060((short)arrayOfNumber44.Length);
		for (int i = 0; i < arrayOfNumber44.Length; i++)
		{
			Method05060(arrayOfNumber44[i]);
		}
	}

	public Class315(int number2639)
	{
		class103_22 = new global::Class103<byte>();
		class103_22.number207 = number2639;
	}

	public void Method05060(string text1599)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(text1599);
		Method05060(bytes);
	}

	public void Method05060(Vector2 vector2_172)
	{
		Method05060(vector2_172.x);
		Method05060(vector2_172.y);
	}

	public void Method01364()
	{
		class103_22.Method00040();
	}

	public void Method05060(Quaternion rotation51)
	{
		Method05060(rotation51.x);
		Method05060(rotation51.y);
		Method05060(rotation51.z);
		Method05060(rotation51.w);
	}

	public void Method00040()
	{
		class103_22.Method00040();
	}

	public void Method00659()
	{
		class103_22.Method00040();
	}

	public void Method05060(Vector3 vector3_377)
	{
		Method05060(vector3_377.x);
		Method05060(vector3_377.y);
		Method05060(vector3_377.z);
	}

	public void Method05060(bool flag1253)
	{
		class103_22.Method00212((byte)(flag1253 ? 1u : 0u));
	}

	public Class315()
	{
		class103_22 = new global::Class103<byte>();
	}

	public void Method05060(short shortValue22)
	{
		class103_22.Method00212((byte)(shortValue22 >> 8));
		class103_22.Method00212((byte)shortValue22);
	}

	public byte[] Method00034()
	{
		return class103_22.Method00034();
	}

	public void Method05060(byte[] arrayOfbyteValue93)
	{
		Method05060((short)arrayOfbyteValue93.Length);
		for (int i = 0; i < arrayOfbyteValue93.Length; i++)
		{
			class103_22.Method00212(arrayOfbyteValue93[i]);
		}
	}

	public void Method05060(short[] arrayOfshortValue1)
	{
		Method05060((short)arrayOfshortValue1.Length);
		for (int i = 0; i < arrayOfshortValue1.Length; i++)
		{
			Method05060(arrayOfshortValue1[i]);
		}
	}

	public void Method05060(byte byteValue248)
	{
		class103_22.Method00212(byteValue248);
	}

	public void Method05058(short shortValue23)
	{
		class103_22.Method00212((byte)(shortValue23 >> 8));
		class103_22.Method00212((byte)shortValue23);
	}
}
