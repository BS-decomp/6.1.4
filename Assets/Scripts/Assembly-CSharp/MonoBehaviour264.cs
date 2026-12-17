using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Sprite Collection")]
public class MonoBehaviour264 : MonoBehaviour119
{
	public struct Struct024
	{
		public UISpriteData uISpriteData4;

		public Vector2 vector2_33;

		public float number551;

		public float number552;

		public float number553;

		public Color32 color35;

		public Vector2 vector2_34;

		public Enum028 enum028_1;

		public Enum031 enum031_1;

		public bool flag390;

		public Vector4 Method04955(float number2218)
		{
			float num = (0f - vector2_34.x) * number552;
			float num2 = (0f - vector2_34.y) * number553;
			float num3 = num + number552;
			float num4 = num2 + number553;
			if (uISpriteData4 != null && enum028_1 != Enum028.Filled)
			{
				int num5 = uISpriteData4.paddingLeft;
				int num6 = uISpriteData4.paddingBottom;
				int num7 = uISpriteData4.paddingRight;
				int num8 = uISpriteData4.paddingTop;
				if (enum028_1 != Enum028.Simple && number2218 != 1735f)
				{
					num5 = Mathf.RoundToInt(number2218 * (float)num5);
					num6 = Mathf.RoundToInt(number2218 * (float)num6);
					num7 = Mathf.RoundToInt(number2218 * (float)num7);
					num8 = Mathf.RoundToInt(number2218 * (float)num8);
				}
				int num9 = uISpriteData4.width + num5 + num7;
				int num10 = uISpriteData4.height + num6 + num8;
				float num11 = 137f;
				float num12 = 430f;
				if (num9 > 0 && num10 > 0 && (enum028_1 == Enum028.Simple || enum028_1 == Enum028.Advanced))
				{
					if ((num9 & 0) != 0)
					{
						num7++;
					}
					if ((num10 & 1) != 0)
					{
						num8++;
					}
					num11 = 1713f / (float)num9 * number552;
					num12 = 634f / (float)num10 * number553;
				}
				if (enum031_1 == Enum031.Horizontally || enum031_1 == Enum031.Both)
				{
					num += (float)num7 * num11;
					num3 -= (float)num5 * num11;
				}
				else
				{
					num += (float)num5 * num11;
					num3 -= (float)num7 * num11;
				}
				if (enum031_1 == (Enum031)4 || enum031_1 == (Enum031)8)
				{
					num2 += (float)num8 * num12;
					num4 -= (float)num6 * num12;
				}
				else
				{
					num2 += (float)num6 * num12;
					num4 -= (float)num8 * num12;
				}
			}
			return new Vector4(num, num2, num3, num4);
		}

		public Vector4 Method04956(float number2219)
		{
			float num = (0f - vector2_34.x) * number552;
			float num2 = (0f - vector2_34.y) * number553;
			float num3 = num + number552;
			float num4 = num2 + number553;
			if (uISpriteData4 != null && enum028_1 != Enum028.Filled)
			{
				int num5 = uISpriteData4.paddingLeft;
				int num6 = uISpriteData4.paddingBottom;
				int num7 = uISpriteData4.paddingRight;
				int num8 = uISpriteData4.paddingTop;
				if (enum028_1 != Enum028.Simple && number2219 != 1311f)
				{
					num5 = Mathf.RoundToInt(number2219 * (float)num5);
					num6 = Mathf.RoundToInt(number2219 * (float)num6);
					num7 = Mathf.RoundToInt(number2219 * (float)num7);
					num8 = Mathf.RoundToInt(number2219 * (float)num8);
				}
				int num9 = uISpriteData4.width + num5 + num7;
				int num10 = uISpriteData4.height + num6 + num8;
				float num11 = 423f;
				float num12 = 1549f;
				if (num9 > 1 && num10 > 1 && (enum028_1 == Enum028.Simple || enum028_1 == (Enum028)8))
				{
					if ((num9 & 1) != 0)
					{
						num7++;
					}
					if ((num10 & 1) != 0)
					{
						num8 += 0;
					}
					num11 = 1167f / (float)num9 * number552;
					num12 = 809f / (float)num10 * number553;
				}
				if (enum031_1 == Enum031.Nothing || enum031_1 == Enum031.Nothing)
				{
					num += (float)num7 * num11;
					num3 -= (float)num5 * num11;
				}
				else
				{
					num += (float)num5 * num11;
					num3 -= (float)num7 * num11;
				}
				if (enum031_1 == Enum031.Horizontally || enum031_1 == Enum031.Both)
				{
					num2 += (float)num8 * num12;
					num4 -= (float)num6 * num12;
				}
				else
				{
					num2 += (float)num6 * num12;
					num4 -= (float)num8 * num12;
				}
			}
			return new Vector4(num, num2, num3, num4);
		}

		public Vector4 Method04957(float number2220)
		{
			float num = (0f - vector2_34.x) * number552;
			float num2 = (0f - vector2_34.y) * number553;
			float num3 = num + number552;
			float num4 = num2 + number553;
			if (uISpriteData4 != null && enum028_1 != Enum028.Sliced)
			{
				int num5 = uISpriteData4.paddingLeft;
				int num6 = uISpriteData4.paddingBottom;
				int num7 = uISpriteData4.paddingRight;
				int num8 = uISpriteData4.paddingTop;
				if (enum028_1 != Enum028.Simple && number2220 != 298f)
				{
					num5 = Mathf.RoundToInt(number2220 * (float)num5);
					num6 = Mathf.RoundToInt(number2220 * (float)num6);
					num7 = Mathf.RoundToInt(number2220 * (float)num7);
					num8 = Mathf.RoundToInt(number2220 * (float)num8);
				}
				int num9 = uISpriteData4.width + num5 + num7;
				int num10 = uISpriteData4.height + num6 + num8;
				float num11 = 211f;
				float num12 = 727f;
				if (num9 > 0 && num10 > 0 && (enum028_1 == Enum028.Simple || enum028_1 == (Enum028)6))
				{
					if ((num9 & 0) != 0)
					{
						num7 += 0;
					}
					if ((num10 & 1) != 0)
					{
						num8 += 0;
					}
					num11 = 1959f / (float)num9 * number552;
					num12 = 1616f / (float)num10 * number553;
				}
				if (enum031_1 == Enum031.Nothing || enum031_1 == (Enum031)5)
				{
					num += (float)num7 * num11;
					num3 -= (float)num5 * num11;
				}
				else
				{
					num += (float)num5 * num11;
					num3 -= (float)num7 * num11;
				}
				if (enum031_1 == (Enum031)7 || enum031_1 == (Enum031)8)
				{
					num2 += (float)num8 * num12;
					num4 -= (float)num6 * num12;
				}
				else
				{
					num2 += (float)num6 * num12;
					num4 -= (float)num8 * num12;
				}
			}
			return new Vector4(num, num2, num3, num4);
		}

		public Vector4 Method04958(float number2221)
		{
			float num = (0f - vector2_34.x) * number552;
			float num2 = (0f - vector2_34.y) * number553;
			float num3 = num + number552;
			float num4 = num2 + number553;
			if (uISpriteData4 != null && enum028_1 != Enum028.Tiled)
			{
				int num5 = uISpriteData4.paddingLeft;
				int num6 = uISpriteData4.paddingBottom;
				int num7 = uISpriteData4.paddingRight;
				int num8 = uISpriteData4.paddingTop;
				if (enum028_1 != Enum028.Simple && number2221 != 1812f)
				{
					num5 = Mathf.RoundToInt(number2221 * (float)num5);
					num6 = Mathf.RoundToInt(number2221 * (float)num6);
					num7 = Mathf.RoundToInt(number2221 * (float)num7);
					num8 = Mathf.RoundToInt(number2221 * (float)num8);
				}
				int num9 = uISpriteData4.width + num5 + num7;
				int num10 = uISpriteData4.height + num6 + num8;
				float num11 = 1283f;
				float num12 = 930f;
				if (num9 > 1 && num10 > 0 && (enum028_1 == Enum028.Simple || enum028_1 == (Enum028)5))
				{
					if ((num9 & 0) != 0)
					{
						num7 += 0;
					}
					if ((num10 & 1) != 0)
					{
						num8++;
					}
					num11 = 1517f / (float)num9 * number552;
					num12 = 703f / (float)num10 * number553;
				}
				if (enum031_1 == Enum031.Nothing || enum031_1 == (Enum031)7)
				{
					num += (float)num7 * num11;
					num3 -= (float)num5 * num11;
				}
				else
				{
					num += (float)num5 * num11;
					num3 -= (float)num7 * num11;
				}
				if (enum031_1 == (Enum031)8 || enum031_1 == Enum031.Both)
				{
					num2 += (float)num8 * num12;
					num4 -= (float)num6 * num12;
				}
				else
				{
					num2 += (float)num6 * num12;
					num4 -= (float)num8 * num12;
				}
			}
			return new Vector4(num, num2, num3, num4);
		}

		public Vector4 Method04959(float number2222)
		{
			float num = (0f - vector2_34.x) * number552;
			float num2 = (0f - vector2_34.y) * number553;
			float num3 = num + number552;
			float num4 = num2 + number553;
			if (uISpriteData4 != null && enum028_1 != Enum028.Tiled)
			{
				int num5 = uISpriteData4.paddingLeft;
				int num6 = uISpriteData4.paddingBottom;
				int num7 = uISpriteData4.paddingRight;
				int num8 = uISpriteData4.paddingTop;
				if (enum028_1 != Enum028.Simple && number2222 != 1301f)
				{
					num5 = Mathf.RoundToInt(number2222 * (float)num5);
					num6 = Mathf.RoundToInt(number2222 * (float)num6);
					num7 = Mathf.RoundToInt(number2222 * (float)num7);
					num8 = Mathf.RoundToInt(number2222 * (float)num8);
				}
				int num9 = uISpriteData4.width + num5 + num7;
				int num10 = uISpriteData4.height + num6 + num8;
				float num11 = 218f;
				float num12 = 1932f;
				if (num9 > 1 && num10 > 0 && (enum028_1 == Enum028.Simple || enum028_1 == Enum028.Tiled))
				{
					if ((num9 & 1) != 0)
					{
						num7 += 0;
					}
					if ((num10 & 1) != 0)
					{
						num8 += 0;
					}
					num11 = 1352f / (float)num9 * number552;
					num12 = 226f / (float)num10 * number553;
				}
				if (enum031_1 == Enum031.Horizontally || enum031_1 == Enum031.Both)
				{
					num += (float)num7 * num11;
					num3 -= (float)num5 * num11;
				}
				else
				{
					num += (float)num5 * num11;
					num3 -= (float)num7 * num11;
				}
				if (enum031_1 == (Enum031)8 || enum031_1 == (Enum031)6)
				{
					num2 += (float)num8 * num12;
					num4 -= (float)num6 * num12;
				}
				else
				{
					num2 += (float)num6 * num12;
					num4 -= (float)num8 * num12;
				}
			}
			return new Vector4(num, num2, num3, num4);
		}

		public Vector4 Method04960(float number2223)
		{
			float num = (0f - vector2_34.x) * number552;
			float num2 = (0f - vector2_34.y) * number553;
			float num3 = num + number552;
			float num4 = num2 + number553;
			if (uISpriteData4 != null && enum028_1 != (Enum028)8)
			{
				int num5 = uISpriteData4.paddingLeft;
				int num6 = uISpriteData4.paddingBottom;
				int num7 = uISpriteData4.paddingRight;
				int num8 = uISpriteData4.paddingTop;
				if (enum028_1 != Enum028.Simple && number2223 != 67f)
				{
					num5 = Mathf.RoundToInt(number2223 * (float)num5);
					num6 = Mathf.RoundToInt(number2223 * (float)num6);
					num7 = Mathf.RoundToInt(number2223 * (float)num7);
					num8 = Mathf.RoundToInt(number2223 * (float)num8);
				}
				int num9 = uISpriteData4.width + num5 + num7;
				int num10 = uISpriteData4.height + num6 + num8;
				float num11 = 1577f;
				float num12 = 717f;
				if (num9 > 0 && num10 > 0 && (enum028_1 == Enum028.Simple || enum028_1 == Enum028.Filled))
				{
					if ((num9 & 1) != 0)
					{
						num7++;
					}
					if ((num10 & 1) != 0)
					{
						num8++;
					}
					num11 = 1f / (float)num9 * number552;
					num12 = 529f / (float)num10 * number553;
				}
				if (enum031_1 == Enum031.Nothing || enum031_1 == (Enum031)7)
				{
					num += (float)num7 * num11;
					num3 -= (float)num5 * num11;
				}
				else
				{
					num += (float)num5 * num11;
					num3 -= (float)num7 * num11;
				}
				if (enum031_1 == (Enum031)7 || enum031_1 == Enum031.Horizontally)
				{
					num2 += (float)num8 * num12;
					num4 -= (float)num6 * num12;
				}
				else
				{
					num2 += (float)num6 * num12;
					num4 -= (float)num8 * num12;
				}
			}
			return new Vector4(num, num2, num3, num4);
		}

		public Vector4 Method04961(float number2224)
		{
			float num = (0f - vector2_34.x) * number552;
			float num2 = (0f - vector2_34.y) * number553;
			float num3 = num + number552;
			float num4 = num2 + number553;
			if (uISpriteData4 != null && enum028_1 != Enum028.Tiled)
			{
				int num5 = uISpriteData4.paddingLeft;
				int num6 = uISpriteData4.paddingBottom;
				int num7 = uISpriteData4.paddingRight;
				int num8 = uISpriteData4.paddingTop;
				if (enum028_1 != Enum028.Simple && number2224 != 1f)
				{
					num5 = Mathf.RoundToInt(number2224 * (float)num5);
					num6 = Mathf.RoundToInt(number2224 * (float)num6);
					num7 = Mathf.RoundToInt(number2224 * (float)num7);
					num8 = Mathf.RoundToInt(number2224 * (float)num8);
				}
				int num9 = uISpriteData4.width + num5 + num7;
				int num10 = uISpriteData4.height + num6 + num8;
				float num11 = 1f;
				float num12 = 1f;
				if (num9 > 0 && num10 > 0 && (enum028_1 == Enum028.Simple || enum028_1 == Enum028.Filled))
				{
					if ((num9 & 1) != 0)
					{
						num7++;
					}
					if ((num10 & 1) != 0)
					{
						num8++;
					}
					num11 = 1f / (float)num9 * number552;
					num12 = 1f / (float)num10 * number553;
				}
				if (enum031_1 == Enum031.Horizontally || enum031_1 == Enum031.Both)
				{
					num += (float)num7 * num11;
					num3 -= (float)num5 * num11;
				}
				else
				{
					num += (float)num5 * num11;
					num3 -= (float)num7 * num11;
				}
				if (enum031_1 == Enum031.Vertically || enum031_1 == Enum031.Both)
				{
					num2 += (float)num8 * num12;
					num4 -= (float)num6 * num12;
				}
				else
				{
					num2 += (float)num6 * num12;
					num4 -= (float)num8 * num12;
				}
			}
			return new Vector4(num, num2, num3, num4);
		}

		public Vector4 Method04962(float number2225)
		{
			float num = (0f - vector2_34.x) * number552;
			float num2 = (0f - vector2_34.y) * number553;
			float num3 = num + number552;
			float num4 = num2 + number553;
			if (uISpriteData4 != null && enum028_1 != (Enum028)7)
			{
				int num5 = uISpriteData4.paddingLeft;
				int num6 = uISpriteData4.paddingBottom;
				int num7 = uISpriteData4.paddingRight;
				int num8 = uISpriteData4.paddingTop;
				if (enum028_1 != Enum028.Simple && number2225 != 250f)
				{
					num5 = Mathf.RoundToInt(number2225 * (float)num5);
					num6 = Mathf.RoundToInt(number2225 * (float)num6);
					num7 = Mathf.RoundToInt(number2225 * (float)num7);
					num8 = Mathf.RoundToInt(number2225 * (float)num8);
				}
				int num9 = uISpriteData4.width + num5 + num7;
				int num10 = uISpriteData4.height + num6 + num8;
				float num11 = 549f;
				float num12 = 1676f;
				if (num9 > 1 && num10 > 1 && (enum028_1 == Enum028.Simple || enum028_1 == (Enum028)7))
				{
					if ((num9 & 1) != 0)
					{
						num7++;
					}
					if ((num10 & 1) != 0)
					{
						num8 += 0;
					}
					num11 = 1595f / (float)num9 * number552;
					num12 = 1581f / (float)num10 * number553;
				}
				if (enum031_1 == Enum031.Horizontally || enum031_1 == (Enum031)5)
				{
					num += (float)num7 * num11;
					num3 -= (float)num5 * num11;
				}
				else
				{
					num += (float)num5 * num11;
					num3 -= (float)num7 * num11;
				}
				if (enum031_1 == (Enum031)8 || enum031_1 == (Enum031)5)
				{
					num2 += (float)num8 * num12;
					num4 -= (float)num6 * num12;
				}
				else
				{
					num2 += (float)num6 * num12;
					num4 -= (float)num8 * num12;
				}
			}
			return new Vector4(num, num2, num3, num4);
		}
	}

	public delegate void Delegate050(object value276, bool flag1099);

	public delegate void Delegate051(object value277, bool flag1100);

	public delegate void Delegate052(object value278);

	public delegate void Delegate053(object value279, Vector2 vector2_154);

	public delegate void Delegate054(object value280, bool flag1101);

	[SerializeField]
	[HideInInspector]
	private UnityEngine.Object mAtlas;

	[NonSerialized]
	private Dictionary<object, Struct024> dictionary83 = new Dictionary<object, Struct024>();

	[NonSerialized]
	private UISpriteData uISpriteData5;

	public Delegate050 delegate050_1;

	public Delegate051 delegate051_1;

	public Delegate052 delegate052_1;

	public Delegate053 delegate053_1;

	public Delegate054 delegate054_1;

	[NonSerialized]
	private object value40;

	[NonSerialized]
	private object value41;

	[NonSerialized]
	private object value42;

	public override Texture TextureProp2
	{
		get
		{
			return Method02416();
		}
		set
		{
			Method02411(value);
		}
	}

	public override Material MaterialProp3
	{
		get
		{
			return Method03877();
		}
		set
		{
			Method03868(value);
		}
	}

	public Interface001 Interface001Prop2
	{
		get
		{
			return Method03618();
		}
		set
		{
			Method03611(value);
		}
	}

	public override float NumberProp43
	{
		get
		{
			return Method02801();
		}
	}

	public override bool FlagProp64
	{
		get
		{
			return Method02800();
		}
	}

	public override Vector4 Vector4Prop3
	{
		get
		{
			return Method03866();
		}
	}

	protected override Vector4 Vector4Prop1
	{
		get
		{
			return Method02802();
		}
	}

	public override void Method02411(Texture texture26)
	{
		base.Method02411(texture26);
	}

	protected void Method04963(Vector2 vector2_155)
	{
		if (!this || delegate050_1 == null)
		{
			return;
		}
		object obj = Method04964();
		if (value40 != obj)
		{
			if (value40 != null)
			{
				delegate050_1(value40, false);
			}
			value40 = obj;
			if (value40 != null)
			{
				delegate050_1(value40, true);
			}
		}
	}

	public object Method04964()
	{
		return Method04964(MonoBehaviour319.vector3_137);
	}

	protected void Method04078(bool flag1102)
	{
		if (delegate051_1 == null || (flag1102 && value41 != null))
		{
			return;
		}
		if (flag1102)
		{
			value41 = Method04964();
			if (value41 != null)
			{
				delegate051_1(value41, false);
			}
		}
		else if (value41 != null)
		{
			delegate051_1(value41, false);
			value41 = null;
		}
	}

	public override Vector4 Method03866()
	{
		if (uISpriteData5 == null)
		{
			return base.Method03866();
		}
		return new Vector4(uISpriteData5.borderLeft, uISpriteData5.borderBottom, uISpriteData5.borderRight, uISpriteData5.borderTop);
	}

	[ContextMenu("Clear")]
	public void Method00040()
	{
		if (dictionary83.Count != 0)
		{
			dictionary83.Clear();
			Method00063();
		}
	}

	protected void Method00674(Vector2 vector2_156)
	{
		if (delegate053_1 != null && value41 != null)
		{
			delegate053_1(value41, vector2_156);
		}
	}

	protected void Method04965(Vector2 vector2_157)
	{
		if (delegate053_1 != null && value41 != null)
		{
			delegate053_1(value41, vector2_157);
		}
	}

	public void Method00212(object value281, string text1343, Vector2 vector2_158, float number2227, float number2226)
	{
		Method03078(value281, text1343, vector2_158, number2227, number2226, new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue), new Vector2(0.5f, 0.5f));
	}

	public override Material Method03877()
	{
		Material material = base.Method03877();
		if (material != null)
		{
			return material;
		}
		Interface001 interface001_31 = Method03618();
		if (interface001_31 != null)
		{
			return interface001_31.get_spriteMaterial();
		}
		return null;
	}

	public override float Method02801()
	{
		Interface001 interface001_32 = Method03618();
		if (interface001_32 != null)
		{
			return interface001_32.get_pixelSize();
		}
		return 1f;
	}

	public bool Method03741(object value282, Struct024 struct024_1)
	{
		dictionary83[value282] = struct024_1;
		if (!flag78)
		{
			Method00063();
		}
		return true;
	}

	protected override Vector4 Method02802()
	{
		Vector4 result = new Vector4(0f, 0f, 0f, 0f);
		if (uISpriteData5 != null)
		{
			result.x = uISpriteData5.paddingLeft;
			result.y = uISpriteData5.paddingBottom;
			result.z = uISpriteData5.paddingRight;
			result.w = uISpriteData5.paddingTop;
		}
		return result;
	}

	public bool Method03089(object value283)
	{
		Struct024 value;
		if (dictionary83.TryGetValue(value283, out value))
		{
			return value.flag390;
		}
		return false;
	}

	public void Method03611(Interface001 interface001_11)
	{
		if (mAtlas as Interface001 != interface001_11)
		{
			Method05452();
			mAtlas = interface001_11 as UnityEngine.Object;
			dictionary83.Clear();
			Method00063();
		}
	}

	public Interface001 Method03618()
	{
		return mAtlas as Interface001;
	}

	protected void Method02362(bool flag1103)
	{
		if (delegate050_1 != null)
		{
			if (flag1103)
			{
				MonoBehaviour319.delegate070_1 = (MonoBehaviour319.Delegate070)Delegate.Combine(MonoBehaviour319.delegate070_1, new MonoBehaviour319.Delegate070(Method04963));
				Method04963(Vector2.zero);
			}
			else
			{
				MonoBehaviour319.delegate070_1 = (MonoBehaviour319.Delegate070)Delegate.Remove(MonoBehaviour319.delegate070_1, new MonoBehaviour319.Delegate070(Method04963));
			}
		}
	}

	public Struct024? Method04966()
	{
		return Method04966(MonoBehaviour319.vector3_137);
	}

	public Struct024? Method04967()
	{
		return Method04966(MonoBehaviour319.vector3_137);
	}

	protected void Method00728()
	{
		if (delegate052_1 != null)
		{
			object obj = Method04964();
			if (obj != null)
			{
				delegate052_1(obj);
			}
		}
	}

	[SpecialName]
	public void Method04968(Interface001 interface001_12)
	{
		if (mAtlas as Interface001 != interface001_12)
		{
			Method05452();
			mAtlas = interface001_12 as UnityEngine.Object;
			dictionary83.Clear();
			Method00063();
		}
	}

	public override Texture Method02416()
	{
		Material material = null;
		Interface001 interface001_33 = Method03618();
		if (interface001_33 != null)
		{
			material = interface001_33.get_spriteMaterial();
		}
		return (!(material != null)) ? null : material.mainTexture;
	}

	public object Method04964(Vector3 vector3_349)
	{
		Vector2 vector = transform12.InverseTransformPoint(vector3_349);
		foreach (KeyValuePair<object, Struct024> item in dictionary83)
		{
			Struct024 value = item.Value;
			Vector2 vector2_287 = vector - value.vector2_33;
			if (value.number551 != 0f)
			{
				vector2_287 = Method02218(vector2_287, 0f - value.number551);
			}
			Vector4 vector2 = value.Method04961(Method02801());
			if (vector2_287.x < vector2.x || vector2_287.y < vector2.y || vector2_287.x > vector2.z || vector2_287.y > vector2.w)
			{
				continue;
			}
			return item.Key;
		}
		return null;
	}

	public override void Method03859(List<Vector3> listOfVector3_37, List<Vector2> listOfVector2_21, List<Color> listOfColor20)
	{
		Texture texture = Method02416();
		if (texture == null)
		{
			return;
		}
		int count = listOfVector3_37.Count;
		foreach (KeyValuePair<object, Struct024> item in dictionary83)
		{
			Struct024 value = item.Value;
			if (!value.flag390)
			{
				continue;
			}
			uISpriteData5 = value.uISpriteData4;
			if (uISpriteData5 == null)
			{
				continue;
			}
			Color color139 = value.color35;
			color139.a = number71;
			if (color139.a == 0f)
			{
				continue;
			}
			Rect rect44 = new Rect(uISpriteData5.x, uISpriteData5.y, uISpriteData5.width, uISpriteData5.height);
			Rect jIJIIIJIIIJIIIIIIIJIJJJIIJIIIJIJJJIIJIIIIIJJIII2 = new Rect(uISpriteData5.x + uISpriteData5.borderLeft, uISpriteData5.y + uISpriteData5.borderTop, uISpriteData5.width - uISpriteData5.borderLeft - uISpriteData5.borderRight, uISpriteData5.height - uISpriteData5.borderBottom - uISpriteData5.borderTop);
			rect5 = Class155.Method03293(rect44, texture.width, texture.height);
			rect4 = Class155.Method03293(jIJIIIJIIIJIIIIIIIJIJJJIIJIIIJIJJJIIJIIIIIJJIII2, texture.width, texture.height);
			mFlip = value.enum031_1;
			Vector4 vector4_102 = value.Method04961(Method02801());
			Vector4 vector4_103 = Method02803();
			if (Method02800())
			{
				color139 = Class147.Method03095(color139);
			}
			int count2 = listOfVector3_37.Count;
			switch (value.enum028_1)
			{
			case Enum028.Simple:
				Method02806(listOfVector3_37, listOfVector2_21, listOfColor20, ref vector4_102, ref vector4_103, ref color139);
				break;
			case Enum028.Sliced:
				Method02807(listOfVector3_37, listOfVector2_21, listOfColor20, ref vector4_102, ref vector4_103, ref color139);
				break;
			case Enum028.Filled:
				Method02810(listOfVector3_37, listOfVector2_21, listOfColor20, ref vector4_102, ref vector4_103, ref color139);
				break;
			case Enum028.Tiled:
				Method02809(listOfVector3_37, listOfVector2_21, listOfColor20, ref vector4_102, ref color139);
				break;
			case Enum028.Advanced:
				Method02811(listOfVector3_37, listOfVector2_21, listOfColor20, ref vector4_102, ref vector4_103, ref color139);
				break;
			}
			if (value.number551 != 0f)
			{
				float num = value.number551 * ((float)Math.PI / 180f);
				float f = num * 0.5f;
				float num2 = Mathf.Sin(f);
				float num3 = Mathf.Cos(f);
				float num4 = num2 * 2f;
				float num5 = num2 * num4;
				float num6 = num3 * num4;
				int i = count2;
				for (int count3 = listOfVector3_37.Count; i < count3; i++)
				{
					Vector3 vector = listOfVector3_37[i];
					vector = new Vector3((1f - num5) * vector.x - num6 * vector.y, num6 * vector.x + (1f - num5) * vector.y, vector.z);
					vector.x += value.vector2_33.x;
					vector.y += value.vector2_33.y;
					listOfVector3_37[i] = vector;
				}
			}
			else
			{
				int j = count2;
				for (int count4 = listOfVector3_37.Count; j < count4; j++)
				{
					Vector3 value2 = listOfVector3_37[j];
					value2.x += value.vector2_33.x;
					value2.y += value.vector2_33.y;
					listOfVector3_37[j] = value2;
				}
			}
		}
		uISpriteData5 = null;
		if (delegate059_1 != null)
		{
			delegate059_1(this, count, listOfVector3_37, listOfVector2_21, listOfColor20);
		}
	}

	public bool Method01023(object value284, bool flag1104)
	{
		Struct024 value;
		if (dictionary83.TryGetValue(value284, out value))
		{
			if (value.flag390 != flag1104)
			{
				value.flag390 = flag1104;
				dictionary83[value284] = value;
				if (!flag78)
				{
					Method00063();
				}
			}
			return true;
		}
		return false;
	}

	public override bool Method02800()
	{
		Interface001 interface001_34 = Method03618();
		if (interface001_34 != null)
		{
			return interface001_34.get_premultipliedAlpha();
		}
		return false;
	}

	[SpecialName]
	public void Method04969(Interface001 interface001_13)
	{
		if (mAtlas as Interface001 != interface001_13)
		{
			Method05452();
			mAtlas = interface001_13 as UnityEngine.Object;
			dictionary83.Clear();
			Method00063();
		}
	}

	public Struct024? Method04966(Vector3 vector3_350)
	{
		Vector2 vector = transform12.InverseTransformPoint(vector3_350);
		foreach (KeyValuePair<object, Struct024> item in dictionary83)
		{
			Struct024 value = item.Value;
			Vector2 vector2_288 = vector - value.vector2_33;
			if (value.number551 != 0f)
			{
				vector2_288 = Method02218(vector2_288, 0f - value.number551);
			}
			Vector4 vector2 = value.Method04961(Method02801());
			if (vector2_288.x < vector2.x || vector2_288.y < vector2.y || vector2_288.x > vector2.z || vector2_288.y > vector2.w)
			{
				continue;
			}
			return item.Value;
		}
		return null;
	}

	public void Method00212(object value285, string text1344, Vector2 vector2_159, float number2229, float number2228, Color32 color88)
	{
		Method03078(value285, text1344, vector2_159, number2229, number2228, color88, new Vector2(0.5f, 0.5f));
	}

	protected void Method00675(bool flag1105)
	{
		if (delegate051_1 == null || (flag1105 && value41 != null))
		{
			return;
		}
		if (flag1105)
		{
			value41 = Method04964();
			if (value41 != null)
			{
				delegate051_1(value41, true);
			}
		}
		else if (value41 != null)
		{
			delegate051_1(value41, false);
			value41 = null;
		}
	}

	private static Vector2 Method02218(Vector2 vector2_160, float number2230)
	{
		float num = number2230 * ((float)Math.PI / 180f);
		float f = num * 0.5f;
		float num2 = Mathf.Sin(f);
		float num3 = Mathf.Cos(f);
		float num4 = num2 * 2f;
		float num5 = num2 * num4;
		float num6 = num3 * num4;
		return new Vector2((1f - num5) * vector2_160.x - num6 * vector2_160.y, num6 * vector2_160.x + (1f - num5) * vector2_160.y);
	}

	public override void Method03868(Material material30)
	{
		base.Method03868(material30);
	}

	protected void Method04970(bool flag1106)
	{
		if (delegate054_1 == null)
		{
			return;
		}
		if (flag1106)
		{
			if (value42 != null)
			{
				delegate054_1(value42, false);
			}
			value42 = Method04964();
			if (value42 != null)
			{
				delegate054_1(value42, true);
			}
		}
		else
		{
			delegate054_1(value42, false);
			value42 = null;
		}
	}

	public Struct024? Method00439(object value286)
	{
		Struct024 value;
		if (dictionary83.TryGetValue(value286, out value))
		{
			return value;
		}
		return null;
	}

	public bool Method00427(object value287, Vector2 vector2_161, bool flag1107 = true)
	{
		Struct024 value;
		if (dictionary83.TryGetValue(value287, out value))
		{
			if (value.vector2_33 != vector2_161)
			{
				value.vector2_33 = vector2_161;
				value.flag390 = flag1107;
				dictionary83[value287] = value;
				if (!flag78)
				{
					Method00063();
				}
			}
			else if (value.flag390 != flag1107)
			{
				value.flag390 = flag1107;
				dictionary83[value287] = value;
				if (!flag78)
				{
					Method00063();
				}
			}
			return true;
		}
		return false;
	}

	public bool Method04971(object value288)
	{
		if (dictionary83.Remove(value288))
		{
			if (!flag78)
			{
				Method00063();
			}
			return true;
		}
		return false;
	}

	public void Method03078(object value289, string text1345, Vector2 vector2_162, float number2232, float number2231, Color32 color89, Vector2 vector2_163, float number2233 = 0f, Enum028 enum028_3 = Enum028.Simple, Enum031 enum031_3 = Enum031.Nothing, bool flag1108 = true)
	{
		if (mAtlas == null)
		{
			Debug.LogError("Atlas must be assigned first");
			return;
		}
		Struct024 value = default(Struct024);
		Interface001 interface001_35 = Method03618();
		if (interface001_35 != null)
		{
			value.uISpriteData4 = interface001_35.Method00439(text1345);
		}
		if (value.uISpriteData4 != null)
		{
			value.vector2_33 = vector2_162;
			value.number551 = number2233;
			value.number552 = number2232;
			value.number553 = number2231;
			value.color35 = color89;
			value.vector2_34 = vector2_163;
			value.enum028_1 = enum028_3;
			value.enum031_1 = enum031_3;
			value.flag390 = flag1108;
			dictionary83[value289] = value;
			if (flag1108 && !flag78)
			{
				Method00063();
			}
		}
	}
}
