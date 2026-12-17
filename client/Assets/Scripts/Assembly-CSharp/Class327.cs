using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

public class Class327
{
	private struct Struct030
	{
		public byte byteValue167;

		public byte byteValue168;

		public byte byteValue169;

		public byte byteValue170;
	}

	[StructLayout(LayoutKind.Explicit)]
	private struct Struct031
	{
		[FieldOffset(0)]
		public float number765;

		[FieldOffset(0)]
		public Struct030 struct030_1;
	}

	public byte[] arrayOfbyteValue20;

	public int number766;

	private Struct031 struct031_1 = default(Struct031);

	private Struct030 struct030_2 = default(Struct030);

	public bool Method06247()
	{
		return Method01686() != 1;
	}

	public string Method06248()
	{
		byte[] bytes = Method01688();
		return Encoding.UTF8.GetString(bytes);
	}

	public short Method01681()
	{
		return (short)((Method01686() << 8) | Method01686());
	}

	public Quaternion Method01675()
	{
		return new Quaternion(Method01673(), Method01673(), Method01673(), Method01673());
	}

	public Class327(byte[] arrayOfbyteValue109)
	{
		arrayOfbyteValue20 = arrayOfbyteValue109;
	}

	public Class327()
	{
	}

	public float Method01673()
	{
		struct030_2.byteValue167 = Method01686();
		struct030_2.byteValue168 = Method01686();
		struct030_2.byteValue169 = Method01686();
		struct030_2.byteValue170 = Method01686();
		struct031_1.struct030_1 = struct030_2;
		return struct031_1.number765;
	}

	public Vector3 Method01682()
	{
		return new Vector3(Method01673(), Method01673(), Method01673());
	}

	public float Method06249()
	{
		struct030_2.byteValue167 = Method01686();
		struct030_2.byteValue168 = Method01686();
		struct030_2.byteValue169 = Method01686();
		struct030_2.byteValue170 = Method01686();
		struct031_1.struct030_1 = struct030_2;
		return struct031_1.number765;
	}

	public byte Method01686()
	{
		byte result = arrayOfbyteValue20[number766];
		number766++;
		return result;
	}

	public bool Method01677()
	{
		return Method01686() != 0;
	}

	public short[] Method06250()
	{
		int num = Method01681();
		short[] array = new short[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = Method01681();
		}
		return array;
	}

	public string Method01676()
	{
		byte[] bytes = Method01688();
		return Encoding.UTF8.GetString(bytes);
	}

	public void Method01363()
	{
		number766 = 0;
	}

	public void Method01364()
	{
		number766 = 0;
	}

	public void Method00040()
	{
		number766 = 0;
	}

	public int Method01687()
	{
		return (Method01686() << 24) | (Method01686() << 16) | (Method01686() << 8) | Method01686();
	}

	public byte[] Method01688()
	{
		Class078.Method01810("PhotonDataRead.ReadBytes");
		int num = Method01681();
		byte[] array = new byte[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = Method01686();
		}
		Class078.Method01811();
		return array;
	}

	public bool Method06251()
	{
		return Method01686() != 0;
	}

	public short[] Method01674()
	{
		int num = Method01681();
		short[] array = new short[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = Method01681();
		}
		return array;
	}
}
