using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

public class MonoBehaviour089 : MonoBehaviour
{
	public struct Struct014
	{
		public float number222;

		public Vector3 vector3_34;

		public Vector3 vector3_35;

		public Vector3 vector3_36;

		public Quaternion rotation5;

		public Vector3 vector3_37;

		public Vector3 vector3_38;
	}

	[Range(0.05f, 0.5f)]
	public float number223 = 0.075f;

	[NonSerialized]
	public float number224 = 10f;

	[NonSerialized]
	public float number225 = 3f;

	[NonSerialized]
	public bool flag152;

	protected float number226;

	protected float number227;

	protected List<Struct014> listOfStruct014_1 = new List<Struct014>();

	[NonSerialized]
	public Vector3 vector3_39;

	[NonSerialized]
	public Quaternion rotation6;

	public virtual bool FlagProp51
	{
		get
		{
			return Method02320();
		}
	}

	public virtual Vector3 Vector3Prop2
	{
		get
		{
			return Method02316();
		}
	}

	public virtual Vector3 Vector3Prop3
	{
		get
		{
			return Method02304();
		}
	}

	public virtual Vector3 Vector3Prop4
	{
		get
		{
			return Method02321();
		}
	}

	public virtual Quaternion RotationProp1
	{
		get
		{
			return Method02311();
		}
	}

	public virtual Quaternion RotationProp2
	{
		get
		{
			return Method02306();
		}
	}

	public virtual Vector3 Vector3Prop5
	{
		get
		{
			return Method02312();
		}
	}

	public virtual bool FlagProp52
	{
		get
		{
			return Method02319();
		}
	}

	public virtual Struct014 Struct014Prop1
	{
		get
		{
			return Method02310();
		}
	}

	public virtual Struct014 Struct014Prop2
	{
		get
		{
			return Method02322();
		}
	}

	public virtual Struct014 Struct014Prop3
	{
		get
		{
			return Method02314();
		}
	}

	public virtual void Method02303(float number1552)
	{
		if (listOfStruct014_1.Count < 1)
		{
			Debug.LogWarning("Trying to update playback in an empty buffer.");
			return;
		}
		if (number1552 > 0f)
		{
			number226 += number1552;
			float num = 0f - Mathf.Lerp(0f, number227, number225 * number1552);
			number226 += num;
			number227 += num;
			vector3_39 = Vector3.Lerp(vector3_39, Vector3.zero, number224 * number1552);
			rotation6 = Quaternion.Lerp(rotation6, Quaternion.identity, number224 * number1552);
		}
		while (listOfStruct014_1.Count > 1 && number226 >= listOfStruct014_1[1].number222)
		{
			if (listOfStruct014_1[1].number222 == 0f)
			{
				vector3_39 = Vector3.zero;
				rotation6 = Quaternion.identity;
			}
			number226 -= listOfStruct014_1[1].number222;
			listOfStruct014_1.RemoveAt(0);
		}
	}

	public virtual Vector3 Method02304()
	{
		if (!Method02319())
		{
			Debug.LogWarning("Trying to access position in an empty buffer. Zero vector returned.");
			return Vector3.zero;
		}
		if (flag152 && Method02320())
		{
			return listOfStruct014_1[0].vector3_34;
		}
		return listOfStruct014_1[0].vector3_34 + listOfStruct014_1[0].vector3_35 * number226 + 0.5f * listOfStruct014_1[0].vector3_36 * number226 * number226;
	}

	[SpecialName]
	public virtual bool Method02305()
	{
		return listOfStruct014_1.Count == 0;
	}

	public virtual Quaternion Method02306()
	{
		if (!Method02319())
		{
			Debug.LogWarning("Trying to access rotation in an empty buffer. Zero rotation returned.");
			return Quaternion.identity;
		}
		if (flag152 && Method02320())
		{
			return listOfStruct014_1[0].rotation5;
		}
		return listOfStruct014_1[0].rotation5 * Quaternion.Euler(listOfStruct014_1[0].vector3_37 * number226 + 0.5f * listOfStruct014_1[0].vector3_38 * number226 * number226);
	}

	protected Quaternion Method02307(Quaternion rotation26, Quaternion rotation27)
	{
		return Quaternion.Inverse(rotation26) * rotation27;
	}

	protected Quaternion Method02308(Quaternion rotation28, Quaternion rotation29)
	{
		return Quaternion.Inverse(rotation28) * rotation29;
	}

	[SpecialName]
	public virtual Quaternion Method02309()
	{
		return Method02306() * rotation6;
	}

	public virtual Struct014 Method02310()
	{
		if (!Method02319())
		{
			Debug.LogWarning("Trying to access LastReceivedKeyframe in an empty buffer. Blank keyframe returned.");
			return default(Struct014);
		}
		return listOfStruct014_1[listOfStruct014_1.Count - 1];
	}

	public virtual Quaternion Method02311()
	{
		return Method02306() * rotation6;
	}

	public virtual Vector3 Method02312()
	{
		if (!Method02319())
		{
			Debug.LogWarning("Trying to access angular velocity in an empty buffer. Zero vector returned.");
			return Vector3.zero;
		}
		return listOfStruct014_1[0].vector3_37 + listOfStruct014_1[0].vector3_38 * number226;
	}

	[SpecialName]
	public virtual Quaternion Method02313()
	{
		return Method02306() * rotation6;
	}

	public virtual Struct014 Method02314()
	{
		if (!Method02319())
		{
			Debug.LogWarning("Trying to access CurrentKeyframe in an empty buffer. Blank keyframe returned.");
			return default(Struct014);
		}
		return listOfStruct014_1[0];
	}

	protected Vector3 Method02315(Vector3 vector3_253)
	{
		while (vector3_253.x > 180f)
		{
			vector3_253.x -= 360f;
		}
		while (vector3_253.y > 180f)
		{
			vector3_253.y -= 360f;
		}
		while (vector3_253.z > 180f)
		{
			vector3_253.z -= 360f;
		}
		while (vector3_253.x <= -180f)
		{
			vector3_253.x += 360f;
		}
		while (vector3_253.y <= -180f)
		{
			vector3_253.y += 360f;
		}
		while (vector3_253.z <= -180f)
		{
			vector3_253.z += 360f;
		}
		return vector3_253;
	}

	public virtual Vector3 Method02316()
	{
		return Method02304() + vector3_39;
	}

	[SpecialName]
	public virtual Vector3 Method02317()
	{
		if (!Method02319())
		{
			Debug.LogWarning("i");
			return Vector3.zero;
		}
		if (flag152 && Method02320())
		{
			return listOfStruct014_1[1].vector3_34;
		}
		return listOfStruct014_1[0].vector3_34 + listOfStruct014_1[1].vector3_35 * number226 + 666f * listOfStruct014_1[0].vector3_36 * number226 * number226;
	}

	public virtual void Method02318(float number1553, Vector3 vector3_258, [Optional] Quaternion rotation30, [Optional] Vector3? vector3_254, [Optional] Vector3? vector3_256, [Optional] Vector3 vector3_255, [Optional] Vector3 vector3_257)
	{
		if (listOfStruct014_1.Count < 1)
		{
			number1553 = Mathf.Max(number223, 0.01f);
		}
		float num = number1553 - number226;
		for (int i = 1; i < listOfStruct014_1.Count; i++)
		{
			num += listOfStruct014_1[i].number222;
		}
		number227 = number223 - num;
		if (listOfStruct014_1.Count < 1)
		{
			Struct014 item = new Struct014
			{
				vector3_34 = vector3_258,
				vector3_35 = Vector3.zero,
				vector3_36 = Vector3.zero,
				rotation5 = rotation30,
				vector3_37 = Vector3.zero,
				vector3_38 = Vector3.zero
			};
			listOfStruct014_1.Add(item);
		}
		Vector3 vector = Method02316();
		Quaternion rotation70 = Method02311();
		Struct014 value = Method02310();
		Vector3 vector2 = ((!(number1553 > 0f)) ? Vector3.zero : ((vector3_258 - value.vector3_34) / number1553));
		Quaternion quaternion = Method02307(value.rotation5, rotation30);
		Vector3 vector3 = ((!(number1553 > 0f)) ? Vector3.zero : (Method02315(quaternion.eulerAngles) / number1553));
		Struct014 item2 = new Struct014
		{
			number222 = number1553,
			vector3_34 = vector3_258,
			vector3_35 = ((!vector3_254.HasValue) ? vector2 : vector3_254.Value),
			vector3_36 = vector3_255,
			rotation5 = rotation30,
			vector3_37 = ((!vector3_256.HasValue) ? vector3 : vector3_256.Value),
			vector3_38 = vector3_257
		};
		listOfStruct014_1.Add(item2);
		value.vector3_35 = vector2;
		value.vector3_37 = vector3;
		value.vector3_36 = Vector3.zero;
		value.vector3_38 = Vector3.zero;
		listOfStruct014_1[listOfStruct014_1.Count - 2] = value;
		Method02303(0f);
		Vector3 vector4 = Method02304();
		Quaternion rotation71 = Method02306();
		vector3_39 = vector - vector4;
		rotation6 = Method02307(rotation71, rotation70);
	}

	public virtual bool Method02319()
	{
		return listOfStruct014_1.Count != 0;
	}

	public virtual bool Method02320()
	{
		return listOfStruct014_1.Count == 1;
	}

	public virtual Vector3 Method02321()
	{
		if (!Method02319())
		{
			Debug.LogWarning("Trying to access velocity in an empty buffer. Zero vector returned.");
			return Vector3.zero;
		}
		return listOfStruct014_1[0].vector3_35 + listOfStruct014_1[0].vector3_36 * number226;
	}

	public virtual Struct014 Method02322()
	{
		if (listOfStruct014_1.Count < 2)
		{
			Debug.LogWarning("Trying to access NextKeyframe in a buffer that is empty or currently extrapolating. Blank keyframe returned.");
			return default(Struct014);
		}
		return listOfStruct014_1[1];
	}
}
