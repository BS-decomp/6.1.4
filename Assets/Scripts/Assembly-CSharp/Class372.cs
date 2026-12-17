using System.Collections.Generic;
using ExitGames.Client.Photon;
using UnityEngine;

internal static class Class372
{
	public static readonly byte[] arrayOfbyteValue21 = new byte[12];

	public static readonly byte[] arrayOfbyteValue22 = new byte[8];

	public static readonly byte[] arrayOfbyteValue23 = new byte[16];

	public static readonly byte[] arrayOfbyteValue24 = new byte[4];

	internal static void Method01561()
	{
		PhotonPeer.RegisterType(typeof(Vector2), 87, Method07182, Method07183);
		PhotonPeer.RegisterType(typeof(Vector3), 86, Method07180, Method07181);
		PhotonPeer.RegisterType(typeof(Quaternion), 81, Method07184, Method07185);
	}

	private static short Method07180(StreamBuffer streamBuffer1, object value358)
	{
		Vector3 vector = (Vector3)value358;
		int targetOffset = 0;
		lock (arrayOfbyteValue21)
		{
			byte[] arrayOfbyteValue180 = arrayOfbyteValue21;
			Protocol.Serialize(vector.x, arrayOfbyteValue180, ref targetOffset);
			Protocol.Serialize(vector.y, arrayOfbyteValue180, ref targetOffset);
			Protocol.Serialize(vector.z, arrayOfbyteValue180, ref targetOffset);
			streamBuffer1.Write(arrayOfbyteValue180, 0, 12);
		}
		return 12;
	}

	private static object Method07181(StreamBuffer streamBuffer2, short shortValue26)
	{
		Vector3 vector = default(Vector3);
		lock (arrayOfbyteValue21)
		{
			streamBuffer2.Read(arrayOfbyteValue21, 0, 12);
			int offset = 0;
			Protocol.Deserialize(out vector.x, arrayOfbyteValue21, ref offset);
			Protocol.Deserialize(out vector.y, arrayOfbyteValue21, ref offset);
			Protocol.Deserialize(out vector.z, arrayOfbyteValue21, ref offset);
		}
		return vector;
	}

	private static short Method07182(StreamBuffer streamBuffer3, object value359)
	{
		Vector2 vector = (Vector2)value359;
		lock (arrayOfbyteValue22)
		{
			byte[] arrayOfbyteValue181 = arrayOfbyteValue22;
			int targetOffset = 0;
			Protocol.Serialize(vector.x, arrayOfbyteValue181, ref targetOffset);
			Protocol.Serialize(vector.y, arrayOfbyteValue181, ref targetOffset);
			streamBuffer3.Write(arrayOfbyteValue181, 0, 8);
		}
		return 8;
	}

	private static object Method07183(StreamBuffer streamBuffer4, short shortValue27)
	{
		Vector2 vector = default(Vector2);
		lock (arrayOfbyteValue22)
		{
			streamBuffer4.Read(arrayOfbyteValue22, 0, 8);
			int offset = 0;
			Protocol.Deserialize(out vector.x, arrayOfbyteValue22, ref offset);
			Protocol.Deserialize(out vector.y, arrayOfbyteValue22, ref offset);
		}
		return vector;
	}

	private static short Method07184(StreamBuffer streamBuffer5, object value360)
	{
		Quaternion quaternion = (Quaternion)value360;
		lock (arrayOfbyteValue23)
		{
			byte[] arrayOfbyteValue182 = arrayOfbyteValue23;
			int targetOffset = 0;
			Protocol.Serialize(quaternion.w, arrayOfbyteValue182, ref targetOffset);
			Protocol.Serialize(quaternion.x, arrayOfbyteValue182, ref targetOffset);
			Protocol.Serialize(quaternion.y, arrayOfbyteValue182, ref targetOffset);
			Protocol.Serialize(quaternion.z, arrayOfbyteValue182, ref targetOffset);
			streamBuffer5.Write(arrayOfbyteValue182, 0, 16);
		}
		return 16;
	}

	private static object Method07185(StreamBuffer streamBuffer6, short shortValue28)
	{
		Quaternion quaternion = default(Quaternion);
		lock (arrayOfbyteValue23)
		{
			streamBuffer6.Read(arrayOfbyteValue23, 0, 16);
			int offset = 0;
			Protocol.Deserialize(out quaternion.w, arrayOfbyteValue23, ref offset);
			Protocol.Deserialize(out quaternion.x, arrayOfbyteValue23, ref offset);
			Protocol.Deserialize(out quaternion.y, arrayOfbyteValue23, ref offset);
			Protocol.Deserialize(out quaternion.z, arrayOfbyteValue23, ref offset);
		}
		return quaternion;
	}

	private static short Method07186(StreamBuffer streamBuffer7, object value361)
	{
		int value = ((Class012)value361).Method00620();
		lock (arrayOfbyteValue24)
		{
			byte[] arrayOfbyteValue183 = arrayOfbyteValue24;
			int targetOffset = 0;
			Protocol.Serialize(value, arrayOfbyteValue183, ref targetOffset);
			streamBuffer7.Write(arrayOfbyteValue183, 0, 4);
			return 4;
		}
	}

	private static object Method07187(StreamBuffer streamBuffer8, short shortValue29)
	{
		int value;
		lock (arrayOfbyteValue24)
		{
			streamBuffer8.Read(arrayOfbyteValue24, 0, shortValue29);
			int offset = 0;
			Protocol.Deserialize(out value, arrayOfbyteValue24, ref offset);
		}
		if (Class033.class378_1.dictionary131.ContainsKey(value))
		{
			return Class033.class378_1.dictionary131[value];
		}
		return null;
	}

	private static byte[] Method07188(object value362)
	{
		List<Vector3> list = (List<Vector3>)value362;
		byte[] array = new byte[3 * list.Count * 4 + 4];
		int targetOffset = 0;
		Protocol.Serialize(list.Count, array, ref targetOffset);
		for (int i = 0; i < list.Count; i++)
		{
			Protocol.Serialize(list[i].x, array, ref targetOffset);
			Protocol.Serialize(list[i].y, array, ref targetOffset);
			Protocol.Serialize(list[i].z, array, ref targetOffset);
		}
		return array;
	}

	private static object Method07189(byte[] arrayOfbyteValue114)
	{
		List<Vector3> result = new List<Vector3>();
		int offset = 0;
		int value = 0;
		Protocol.Deserialize(out value, arrayOfbyteValue114, ref offset);
		for (int i = 0; i < value; i++)
		{
			Vector3 vector = default(Vector3);
			Protocol.Deserialize(out vector.x, arrayOfbyteValue114, ref offset);
			Protocol.Deserialize(out vector.y, arrayOfbyteValue114, ref offset);
			Protocol.Deserialize(out vector.z, arrayOfbyteValue114, ref offset);
		}
		return result;
	}
}
