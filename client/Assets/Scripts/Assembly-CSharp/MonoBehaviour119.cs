using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public abstract class MonoBehaviour119 : MonoBehaviour301
{
	[Attribute007]
	public enum Enum028
	{
		Simple = 0,
		Sliced = 1,
		Tiled = 2,
		Filled = 3,
		Advanced = 4
	}

	[Attribute007]
	public enum Enum029
	{
		Horizontal = 0,
		Vertical = 1,
		Radial90 = 2,
		Radial180 = 3,
		Radial360 = 4
	}

	[Attribute007]
	public enum Enum030
	{
		Invisible = 0,
		Sliced = 1,
		Tiled = 2
	}

	[Attribute007]
	public enum Enum031
	{
		Nothing = 0,
		Horizontally = 1,
		Vertically = 2,
		Both = 3
	}

	[SerializeField]
	[HideInInspector]
	protected Enum028 mType;

	[SerializeField]
	[HideInInspector]
	protected Enum029 mFillDirection = Enum029.Radial360;

	[HideInInspector]
	[Range(0f, 1f)]
	[SerializeField]
	protected float mFillAmount = 1f;

	[HideInInspector]
	[SerializeField]
	protected bool mInvert;

	[SerializeField]
	[HideInInspector]
	protected Enum031 mFlip;

	[HideInInspector]
	[SerializeField]
	protected bool mApplyGradient;

	[HideInInspector]
	[SerializeField]
	protected Color mGradientTop = Color.white;

	[HideInInspector]
	[SerializeField]
	protected Color mGradientBottom = new Color(0.7f, 0.7f, 0.7f);

	[NonSerialized]
	protected Rect rect4 = default(Rect);

	[NonSerialized]
	protected Rect rect5 = default(Rect);

	public Enum030 enum030_1 = Enum030.Sliced;

	public Enum030 enum030_2 = Enum030.Sliced;

	public Enum030 enum030_3 = Enum030.Sliced;

	public Enum030 enum030_4 = Enum030.Sliced;

	public Enum030 enum030_5 = Enum030.Sliced;

	protected static Vector2[] arrayOfVector2_4 = new Vector2[4];

	protected static Vector2[] arrayOfVector2_5 = new Vector2[4];

	public virtual Enum028 Enum028Prop1
	{
		get
		{
			return Method02787();
		}
		set
		{
			Method02788(value);
		}
	}

	public Enum031 Enum031Prop1
	{
		get
		{
			return Method02789();
		}
		set
		{
			Method02790(value);
		}
	}

	public Enum029 Enum029Prop1
	{
		get
		{
			return Method02791();
		}
		set
		{
			Method02792(value);
		}
	}

	public float NumberProp40
	{
		get
		{
			return Method02793();
		}
		set
		{
			Method02794(value);
		}
	}

	public override int NumberProp41
	{
		get
		{
			return Method02795();
		}
	}

	public override int NumberProp42
	{
		get
		{
			return Method02796();
		}
	}

	public bool FlagProp62
	{
		get
		{
			return Method02797();
		}
		set
		{
			Method02798(value);
		}
	}

	public bool FlagProp63
	{
		get
		{
			return Method02799();
		}
	}

	public virtual bool FlagProp64
	{
		get
		{
			return Method02800();
		}
	}

	public virtual float NumberProp43
	{
		get
		{
			return Method02801();
		}
	}

	protected virtual Vector4 Vector4Prop1
	{
		get
		{
			return Method02802();
		}
	}

	protected Vector4 Vector4Prop2
	{
		get
		{
			return Method02803();
		}
	}

	protected Color ColorProp1
	{
		get
		{
			return Method02804();
		}
	}

	public virtual Enum028 Method02787()
	{
		return mType;
	}

	public virtual void Method02788(Enum028 enum028_2)
	{
		if (mType != enum028_2)
		{
			mType = enum028_2;
			Method00063();
		}
	}

	public Enum031 Method02789()
	{
		return mFlip;
	}

	public void Method02790(Enum031 enum031_2)
	{
		if (mFlip != enum031_2)
		{
			mFlip = enum031_2;
			Method00063();
		}
	}

	public Enum029 Method02791()
	{
		return mFillDirection;
	}

	public void Method02792(Enum029 enum029_1)
	{
		if (mFillDirection != enum029_1)
		{
			mFillDirection = enum029_1;
			flag78 = true;
		}
	}

	public float Method02793()
	{
		return mFillAmount;
	}

	public void Method02794(float number1615)
	{
		float num = Mathf.Clamp01(number1615);
		if (mFillAmount != num)
		{
			mFillAmount = num;
			flag78 = true;
		}
	}

	public override int Method02795()
	{
		if (Method02787() == Enum028.Sliced || Method02787() == Enum028.Advanced)
		{
			Vector4 vector = Method03866() * Method02801();
			int num = Mathf.RoundToInt(vector.x + vector.z);
			return Mathf.Max(base.Method02795(), ((num & 1) != 1) ? num : (num + 1));
		}
		return base.Method02795();
	}

	public override int Method02796()
	{
		if (Method02787() == Enum028.Sliced || Method02787() == Enum028.Advanced)
		{
			Vector4 vector = Method03866() * Method02801();
			int num = Mathf.RoundToInt(vector.y + vector.w);
			return Mathf.Max(base.Method02796(), ((num & 1) != 1) ? num : (num + 1));
		}
		return base.Method02796();
	}

	public bool Method02797()
	{
		return mInvert;
	}

	public void Method02798(bool flag848)
	{
		if (mInvert != flag848)
		{
			mInvert = flag848;
			flag78 = true;
		}
	}

	public bool Method02799()
	{
		Vector4 vector = Method03866();
		return vector.x != 0f || vector.y != 0f || vector.z != 0f || vector.w != 0f;
	}

	public virtual bool Method02800()
	{
		return false;
	}

	public virtual float Method02801()
	{
		return 1f;
	}

	protected virtual Vector4 Method02802()
	{
		return new Vector4(0f, 0f, 0f, 0f);
	}

	protected Vector4 Method02803()
	{
		switch (mFlip)
		{
		case Enum031.Horizontally:
			return new Vector4(rect5.xMax, rect5.yMin, rect5.xMin, rect5.yMax);
		case Enum031.Vertically:
			return new Vector4(rect5.xMin, rect5.yMax, rect5.xMax, rect5.yMin);
		case Enum031.Both:
			return new Vector4(rect5.xMax, rect5.yMax, rect5.xMin, rect5.yMin);
		default:
			return new Vector4(rect5.xMin, rect5.yMin, rect5.xMax, rect5.yMax);
		}
	}

	protected Color Method02804()
	{
		Color color = Method02947();
		color.a = number71;
		if (Method02800())
		{
			color = Class147.Method03095(color);
		}
		return color;
	}

	protected void Method02805(List<Vector3> listOfVector3_15, List<Vector2> listOfVector2_9, List<Color> listOfColor7, Rect rect16, Rect rect17)
	{
		rect5 = rect16;
		rect4 = rect17;
		Vector4 vector4_100 = Method03874();
		Vector4 vector4_101 = Method02803();
		Color color105 = Method02804();
		switch (Method02787())
		{
		case Enum028.Simple:
			Method02806(listOfVector3_15, listOfVector2_9, listOfColor7, ref vector4_100, ref vector4_101, ref color105);
			break;
		case Enum028.Sliced:
			Method02807(listOfVector3_15, listOfVector2_9, listOfColor7, ref vector4_100, ref vector4_101, ref color105);
			break;
		case Enum028.Filled:
			Method02810(listOfVector3_15, listOfVector2_9, listOfColor7, ref vector4_100, ref vector4_101, ref color105);
			break;
		case Enum028.Tiled:
			Method02809(listOfVector3_15, listOfVector2_9, listOfColor7, ref vector4_100, ref color105);
			break;
		case Enum028.Advanced:
			Method02811(listOfVector3_15, listOfVector2_9, listOfColor7, ref vector4_100, ref vector4_101, ref color105);
			break;
		}
	}

	protected void Method02806(List<Vector3> listOfVector3_16, List<Vector2> listOfVector2_10, List<Color> listOfColor8, ref Vector4 vector4_24, ref Vector4 vector4_25, ref Color color51)
	{
		listOfVector3_16.Add(new Vector3(vector4_24.x, vector4_24.y));
		listOfVector3_16.Add(new Vector3(vector4_24.x, vector4_24.w));
		listOfVector3_16.Add(new Vector3(vector4_24.z, vector4_24.w));
		listOfVector3_16.Add(new Vector3(vector4_24.z, vector4_24.y));
		listOfVector2_10.Add(new Vector2(vector4_25.x, vector4_25.y));
		listOfVector2_10.Add(new Vector2(vector4_25.x, vector4_25.w));
		listOfVector2_10.Add(new Vector2(vector4_25.z, vector4_25.w));
		listOfVector2_10.Add(new Vector2(vector4_25.z, vector4_25.y));
		if (!mApplyGradient)
		{
			listOfColor8.Add(color51);
			listOfColor8.Add(color51);
			listOfColor8.Add(color51);
			listOfColor8.Add(color51);
		}
		else
		{
			Method02808(listOfColor8, ref color51, 1, 1);
			Method02808(listOfColor8, ref color51, 1, 2);
			Method02808(listOfColor8, ref color51, 2, 2);
			Method02808(listOfColor8, ref color51, 2, 1);
		}
	}

	protected void Method02807(List<Vector3> listOfVector3_17, List<Vector2> listOfVector2_11, List<Color> listOfColor9, ref Vector4 vector4_26, ref Vector4 vector4_27, ref Color color52)
	{
		Vector4 vector = Method03866() * Method02801();
		if (vector.x == 0f && vector.y == 0f && vector.z == 0f && vector.w == 0f)
		{
			Method02806(listOfVector3_17, listOfVector2_11, listOfColor9, ref vector4_26, ref vector4_27, ref color52);
			return;
		}
		arrayOfVector2_4[0].x = vector4_26.x;
		arrayOfVector2_4[0].y = vector4_26.y;
		arrayOfVector2_4[3].x = vector4_26.z;
		arrayOfVector2_4[3].y = vector4_26.w;
		if (mFlip == Enum031.Horizontally || mFlip == Enum031.Both)
		{
			arrayOfVector2_4[1].x = arrayOfVector2_4[0].x + vector.z;
			arrayOfVector2_4[2].x = arrayOfVector2_4[3].x - vector.x;
			arrayOfVector2_5[3].x = rect5.xMin;
			arrayOfVector2_5[2].x = rect4.xMin;
			arrayOfVector2_5[1].x = rect4.xMax;
			arrayOfVector2_5[0].x = rect5.xMax;
		}
		else
		{
			arrayOfVector2_4[1].x = arrayOfVector2_4[0].x + vector.x;
			arrayOfVector2_4[2].x = arrayOfVector2_4[3].x - vector.z;
			arrayOfVector2_5[0].x = rect5.xMin;
			arrayOfVector2_5[1].x = rect4.xMin;
			arrayOfVector2_5[2].x = rect4.xMax;
			arrayOfVector2_5[3].x = rect5.xMax;
		}
		if (mFlip == Enum031.Vertically || mFlip == Enum031.Both)
		{
			arrayOfVector2_4[1].y = arrayOfVector2_4[0].y + vector.w;
			arrayOfVector2_4[2].y = arrayOfVector2_4[3].y - vector.y;
			arrayOfVector2_5[3].y = rect5.yMin;
			arrayOfVector2_5[2].y = rect4.yMin;
			arrayOfVector2_5[1].y = rect4.yMax;
			arrayOfVector2_5[0].y = rect5.yMax;
		}
		else
		{
			arrayOfVector2_4[1].y = arrayOfVector2_4[0].y + vector.y;
			arrayOfVector2_4[2].y = arrayOfVector2_4[3].y - vector.w;
			arrayOfVector2_5[0].y = rect5.yMin;
			arrayOfVector2_5[1].y = rect4.yMin;
			arrayOfVector2_5[2].y = rect4.yMax;
			arrayOfVector2_5[3].y = rect5.yMax;
		}
		for (int i = 0; i < 3; i++)
		{
			int num = i + 1;
			for (int j = 0; j < 3; j++)
			{
				if (enum030_1 != Enum030.Invisible || i != 1 || j != 1)
				{
					int num2 = j + 1;
					listOfVector3_17.Add(new Vector3(arrayOfVector2_4[i].x, arrayOfVector2_4[j].y));
					listOfVector3_17.Add(new Vector3(arrayOfVector2_4[i].x, arrayOfVector2_4[num2].y));
					listOfVector3_17.Add(new Vector3(arrayOfVector2_4[num].x, arrayOfVector2_4[num2].y));
					listOfVector3_17.Add(new Vector3(arrayOfVector2_4[num].x, arrayOfVector2_4[j].y));
					listOfVector2_11.Add(new Vector2(arrayOfVector2_5[i].x, arrayOfVector2_5[j].y));
					listOfVector2_11.Add(new Vector2(arrayOfVector2_5[i].x, arrayOfVector2_5[num2].y));
					listOfVector2_11.Add(new Vector2(arrayOfVector2_5[num].x, arrayOfVector2_5[num2].y));
					listOfVector2_11.Add(new Vector2(arrayOfVector2_5[num].x, arrayOfVector2_5[j].y));
					if (!mApplyGradient)
					{
						listOfColor9.Add(color52);
						listOfColor9.Add(color52);
						listOfColor9.Add(color52);
						listOfColor9.Add(color52);
					}
					else
					{
						Method02808(listOfColor9, ref color52, i, j);
						Method02808(listOfColor9, ref color52, i, num2);
						Method02808(listOfColor9, ref color52, num, num2);
						Method02808(listOfColor9, ref color52, num, j);
					}
				}
			}
		}
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	private void Method02808(List<Color> listOfColor10, ref Color color53, int number1616, int number1617)
	{
		Vector4 vector = Method03866() * Method02801();
		if (Method02787() == Enum028.Simple || (vector.x == 0f && vector.y == 0f && vector.z == 0f && vector.w == 0f))
		{
			switch (number1617)
			{
			case 0:
			case 1:
				listOfColor10.Add(color53 * mGradientBottom);
				break;
			case 2:
			case 3:
				listOfColor10.Add(color53 * mGradientTop);
				break;
			}
			return;
		}
		if (number1617 == 0)
		{
			listOfColor10.Add(color53 * mGradientBottom);
		}
		if (number1617 == 1)
		{
			Color color = Color.Lerp(mGradientBottom, mGradientTop, vector.y / (float)mHeight);
			listOfColor10.Add(color53 * color);
		}
		if (number1617 == 2)
		{
			Color color2 = Color.Lerp(mGradientTop, mGradientBottom, vector.w / (float)mHeight);
			listOfColor10.Add(color53 * color2);
		}
		if (number1617 == 3)
		{
			listOfColor10.Add(color53 * mGradientTop);
		}
	}

	protected void Method02809(List<Vector3> listOfVector3_18, List<Vector2> listOfVector2_12, List<Color> listOfColor11, ref Vector4 vector4_28, ref Color color54)
	{
		Texture texture = Method02416();
		if (texture == null)
		{
			return;
		}
		Vector2 vector = new Vector2(rect4.width * (float)texture.width, rect4.height * (float)texture.height);
		vector *= Method02801();
		if (vector.x < 2f || vector.y < 2f)
		{
			return;
		}
		Vector4 vector2 = Method02802();
		Vector4 vector3 = default(Vector4);
		Vector4 vector4 = default(Vector4);
		if (mFlip == Enum031.Horizontally || mFlip == Enum031.Both)
		{
			vector3.x = rect4.xMax;
			vector3.z = rect4.xMin;
			vector4.x = vector2.z * Method02801();
			vector4.z = vector2.x * Method02801();
		}
		else
		{
			vector3.x = rect4.xMin;
			vector3.z = rect4.xMax;
			vector4.x = vector2.x * Method02801();
			vector4.z = vector2.z * Method02801();
		}
		if (mFlip == Enum031.Vertically || mFlip == Enum031.Both)
		{
			vector3.y = rect4.yMax;
			vector3.w = rect4.yMin;
			vector4.y = vector2.w * Method02801();
			vector4.w = vector2.y * Method02801();
		}
		else
		{
			vector3.y = rect4.yMin;
			vector3.w = rect4.yMax;
			vector4.y = vector2.y * Method02801();
			vector4.w = vector2.w * Method02801();
		}
		float x = vector4_28.x;
		float num = vector4_28.y;
		float x2 = vector3.x;
		float y = vector3.y;
		while (num < vector4_28.w)
		{
			num += vector4.y;
			x = vector4_28.x;
			float num2 = num + vector.y;
			float y2 = vector3.w;
			if (num2 > vector4_28.w)
			{
				y2 = Mathf.Lerp(vector3.y, vector3.w, (vector4_28.w - num) / vector.y);
				num2 = vector4_28.w;
			}
			while (x < vector4_28.z)
			{
				x += vector4.x;
				float num3 = x + vector.x;
				float x3 = vector3.z;
				if (num3 > vector4_28.z)
				{
					x3 = Mathf.Lerp(vector3.x, vector3.z, (vector4_28.z - x) / vector.x);
					num3 = vector4_28.z;
				}
				listOfVector3_18.Add(new Vector3(x, num));
				listOfVector3_18.Add(new Vector3(x, num2));
				listOfVector3_18.Add(new Vector3(num3, num2));
				listOfVector3_18.Add(new Vector3(num3, num));
				listOfVector2_12.Add(new Vector2(x2, y));
				listOfVector2_12.Add(new Vector2(x2, y2));
				listOfVector2_12.Add(new Vector2(x3, y2));
				listOfVector2_12.Add(new Vector2(x3, y));
				listOfColor11.Add(color54);
				listOfColor11.Add(color54);
				listOfColor11.Add(color54);
				listOfColor11.Add(color54);
				x += vector.x + vector4.z;
			}
			num += vector.y + vector4.w;
		}
	}

	protected void Method02810(List<Vector3> listOfVector3_19, List<Vector2> listOfVector2_13, List<Color> listOfColor12, ref Vector4 vector4_29, ref Vector4 vector4_30, ref Color color55)
	{
		if (mFillAmount < 0.001f)
		{
			return;
		}
		if (mFillDirection == Enum029.Horizontal || mFillDirection == Enum029.Vertical)
		{
			if (mFillDirection == Enum029.Horizontal)
			{
				float num = (vector4_30.z - vector4_30.x) * mFillAmount;
				if (mInvert)
				{
					vector4_29.x = vector4_29.z - (vector4_29.z - vector4_29.x) * mFillAmount;
					vector4_30.x = vector4_30.z - num;
				}
				else
				{
					vector4_29.z = vector4_29.x + (vector4_29.z - vector4_29.x) * mFillAmount;
					vector4_30.z = vector4_30.x + num;
				}
			}
			else if (mFillDirection == Enum029.Vertical)
			{
				float num2 = (vector4_30.w - vector4_30.y) * mFillAmount;
				if (mInvert)
				{
					vector4_29.y = vector4_29.w - (vector4_29.w - vector4_29.y) * mFillAmount;
					vector4_30.y = vector4_30.w - num2;
				}
				else
				{
					vector4_29.w = vector4_29.y + (vector4_29.w - vector4_29.y) * mFillAmount;
					vector4_30.w = vector4_30.y + num2;
				}
			}
		}
		arrayOfVector2_4[0] = new Vector2(vector4_29.x, vector4_29.y);
		arrayOfVector2_4[1] = new Vector2(vector4_29.x, vector4_29.w);
		arrayOfVector2_4[2] = new Vector2(vector4_29.z, vector4_29.w);
		arrayOfVector2_4[3] = new Vector2(vector4_29.z, vector4_29.y);
		arrayOfVector2_5[0] = new Vector2(vector4_30.x, vector4_30.y);
		arrayOfVector2_5[1] = new Vector2(vector4_30.x, vector4_30.w);
		arrayOfVector2_5[2] = new Vector2(vector4_30.z, vector4_30.w);
		arrayOfVector2_5[3] = new Vector2(vector4_30.z, vector4_30.y);
		if (mFillAmount < 1f)
		{
			if (mFillDirection == Enum029.Radial90)
			{
				if (Method02812(arrayOfVector2_4, arrayOfVector2_5, mFillAmount, mInvert, 0))
				{
					for (int i = 0; i < 4; i++)
					{
						listOfVector3_19.Add(arrayOfVector2_4[i]);
						listOfVector2_13.Add(arrayOfVector2_5[i]);
						listOfColor12.Add(color55);
					}
				}
				return;
			}
			if (mFillDirection == Enum029.Radial180)
			{
				for (int j = 0; j < 2; j++)
				{
					float t = 0f;
					float t2 = 1f;
					float t3;
					float t4;
					if (j == 0)
					{
						t3 = 0f;
						t4 = 0.5f;
					}
					else
					{
						t3 = 0.5f;
						t4 = 1f;
					}
					arrayOfVector2_4[0].x = Mathf.Lerp(vector4_29.x, vector4_29.z, t3);
					arrayOfVector2_4[1].x = arrayOfVector2_4[0].x;
					arrayOfVector2_4[2].x = Mathf.Lerp(vector4_29.x, vector4_29.z, t4);
					arrayOfVector2_4[3].x = arrayOfVector2_4[2].x;
					arrayOfVector2_4[0].y = Mathf.Lerp(vector4_29.y, vector4_29.w, t);
					arrayOfVector2_4[1].y = Mathf.Lerp(vector4_29.y, vector4_29.w, t2);
					arrayOfVector2_4[2].y = arrayOfVector2_4[1].y;
					arrayOfVector2_4[3].y = arrayOfVector2_4[0].y;
					arrayOfVector2_5[0].x = Mathf.Lerp(vector4_30.x, vector4_30.z, t3);
					arrayOfVector2_5[1].x = arrayOfVector2_5[0].x;
					arrayOfVector2_5[2].x = Mathf.Lerp(vector4_30.x, vector4_30.z, t4);
					arrayOfVector2_5[3].x = arrayOfVector2_5[2].x;
					arrayOfVector2_5[0].y = Mathf.Lerp(vector4_30.y, vector4_30.w, t);
					arrayOfVector2_5[1].y = Mathf.Lerp(vector4_30.y, vector4_30.w, t2);
					arrayOfVector2_5[2].y = arrayOfVector2_5[1].y;
					arrayOfVector2_5[3].y = arrayOfVector2_5[0].y;
					float value = (mInvert ? (mFillAmount * 2f - (float)(1 - j)) : (Method02793() * 2f - (float)j));
					if (Method02812(arrayOfVector2_4, arrayOfVector2_5, Mathf.Clamp01(value), !mInvert, Class155.Method03281(j + 3, 4)))
					{
						for (int k = 0; k < 4; k++)
						{
							listOfVector3_19.Add(arrayOfVector2_4[k]);
							listOfVector2_13.Add(arrayOfVector2_5[k]);
							listOfColor12.Add(color55);
						}
					}
				}
				return;
			}
			if (mFillDirection == Enum029.Radial360)
			{
				for (int l = 0; l < 4; l++)
				{
					float t5;
					float t6;
					if (l < 2)
					{
						t5 = 0f;
						t6 = 0.5f;
					}
					else
					{
						t5 = 0.5f;
						t6 = 1f;
					}
					float t7;
					float t8;
					if (l == 0 || l == 3)
					{
						t7 = 0f;
						t8 = 0.5f;
					}
					else
					{
						t7 = 0.5f;
						t8 = 1f;
					}
					arrayOfVector2_4[0].x = Mathf.Lerp(vector4_29.x, vector4_29.z, t5);
					arrayOfVector2_4[1].x = arrayOfVector2_4[0].x;
					arrayOfVector2_4[2].x = Mathf.Lerp(vector4_29.x, vector4_29.z, t6);
					arrayOfVector2_4[3].x = arrayOfVector2_4[2].x;
					arrayOfVector2_4[0].y = Mathf.Lerp(vector4_29.y, vector4_29.w, t7);
					arrayOfVector2_4[1].y = Mathf.Lerp(vector4_29.y, vector4_29.w, t8);
					arrayOfVector2_4[2].y = arrayOfVector2_4[1].y;
					arrayOfVector2_4[3].y = arrayOfVector2_4[0].y;
					arrayOfVector2_5[0].x = Mathf.Lerp(vector4_30.x, vector4_30.z, t5);
					arrayOfVector2_5[1].x = arrayOfVector2_5[0].x;
					arrayOfVector2_5[2].x = Mathf.Lerp(vector4_30.x, vector4_30.z, t6);
					arrayOfVector2_5[3].x = arrayOfVector2_5[2].x;
					arrayOfVector2_5[0].y = Mathf.Lerp(vector4_30.y, vector4_30.w, t7);
					arrayOfVector2_5[1].y = Mathf.Lerp(vector4_30.y, vector4_30.w, t8);
					arrayOfVector2_5[2].y = arrayOfVector2_5[1].y;
					arrayOfVector2_5[3].y = arrayOfVector2_5[0].y;
					float value2 = ((!mInvert) ? (mFillAmount * 4f - (float)(3 - Class155.Method03281(l + 2, 4))) : (mFillAmount * 4f - (float)Class155.Method03281(l + 2, 4)));
					if (Method02812(arrayOfVector2_4, arrayOfVector2_5, Mathf.Clamp01(value2), mInvert, Class155.Method03281(l + 2, 4)))
					{
						for (int m = 0; m < 4; m++)
						{
							listOfVector3_19.Add(arrayOfVector2_4[m]);
							listOfVector2_13.Add(arrayOfVector2_5[m]);
							listOfColor12.Add(color55);
						}
					}
				}
				return;
			}
		}
		for (int n = 0; n < 4; n++)
		{
			listOfVector3_19.Add(arrayOfVector2_4[n]);
			listOfVector2_13.Add(arrayOfVector2_5[n]);
			listOfColor12.Add(color55);
		}
	}

	protected void Method02811(List<Vector3> listOfVector3_20, List<Vector2> listOfVector2_14, List<Color> listOfColor13, ref Vector4 vector4_31, ref Vector4 vector4_32, ref Color color56)
	{
		Texture texture = Method02416();
		if (texture == null)
		{
			return;
		}
		Vector4 vector = Method03866() * Method02801();
		if (vector.x == 0f && vector.y == 0f && vector.z == 0f && vector.w == 0f)
		{
			Method02806(listOfVector3_20, listOfVector2_14, listOfColor13, ref vector4_31, ref vector4_32, ref color56);
			return;
		}
		Vector2 vector2 = new Vector2(rect4.width * (float)texture.width, rect4.height * (float)texture.height);
		vector2 *= Method02801();
		if (vector2.x < 1f)
		{
			vector2.x = 1f;
		}
		if (vector2.y < 1f)
		{
			vector2.y = 1f;
		}
		arrayOfVector2_4[0].x = vector4_31.x;
		arrayOfVector2_4[0].y = vector4_31.y;
		arrayOfVector2_4[3].x = vector4_31.z;
		arrayOfVector2_4[3].y = vector4_31.w;
		if (mFlip == Enum031.Horizontally || mFlip == Enum031.Both)
		{
			arrayOfVector2_4[1].x = arrayOfVector2_4[0].x + vector.z;
			arrayOfVector2_4[2].x = arrayOfVector2_4[3].x - vector.x;
			arrayOfVector2_5[3].x = rect5.xMin;
			arrayOfVector2_5[2].x = rect4.xMin;
			arrayOfVector2_5[1].x = rect4.xMax;
			arrayOfVector2_5[0].x = rect5.xMax;
		}
		else
		{
			arrayOfVector2_4[1].x = arrayOfVector2_4[0].x + vector.x;
			arrayOfVector2_4[2].x = arrayOfVector2_4[3].x - vector.z;
			arrayOfVector2_5[0].x = rect5.xMin;
			arrayOfVector2_5[1].x = rect4.xMin;
			arrayOfVector2_5[2].x = rect4.xMax;
			arrayOfVector2_5[3].x = rect5.xMax;
		}
		if (mFlip == Enum031.Vertically || mFlip == Enum031.Both)
		{
			arrayOfVector2_4[1].y = arrayOfVector2_4[0].y + vector.w;
			arrayOfVector2_4[2].y = arrayOfVector2_4[3].y - vector.y;
			arrayOfVector2_5[3].y = rect5.yMin;
			arrayOfVector2_5[2].y = rect4.yMin;
			arrayOfVector2_5[1].y = rect4.yMax;
			arrayOfVector2_5[0].y = rect5.yMax;
		}
		else
		{
			arrayOfVector2_4[1].y = arrayOfVector2_4[0].y + vector.y;
			arrayOfVector2_4[2].y = arrayOfVector2_4[3].y - vector.w;
			arrayOfVector2_5[0].y = rect5.yMin;
			arrayOfVector2_5[1].y = rect4.yMin;
			arrayOfVector2_5[2].y = rect4.yMax;
			arrayOfVector2_5[3].y = rect5.yMax;
		}
		for (int i = 0; i < 3; i++)
		{
			int num = i + 1;
			for (int j = 0; j < 3; j++)
			{
				if (enum030_1 == Enum030.Invisible && i == 1 && j == 1)
				{
					continue;
				}
				int num2 = j + 1;
				if (i == 1 && j == 1)
				{
					if (enum030_1 == Enum030.Tiled)
					{
						float x = arrayOfVector2_4[i].x;
						float x2 = arrayOfVector2_4[num].x;
						float y = arrayOfVector2_4[j].y;
						float y2 = arrayOfVector2_4[num2].y;
						float x3 = arrayOfVector2_5[i].x;
						float y3 = arrayOfVector2_5[j].y;
						for (float num3 = y; num3 < y2; num3 += vector2.y)
						{
							float num4 = x;
							float num5 = arrayOfVector2_5[num2].y;
							float num6 = num3 + vector2.y;
							if (num6 > y2)
							{
								num5 = Mathf.Lerp(y3, num5, (y2 - num3) / vector2.y);
								num6 = y2;
							}
							for (; num4 < x2; num4 += vector2.x)
							{
								float num7 = num4 + vector2.x;
								float num8 = arrayOfVector2_5[num].x;
								if (num7 > x2)
								{
									num8 = Mathf.Lerp(x3, num8, (x2 - num4) / vector2.x);
									num7 = x2;
								}
								Method02805(listOfVector3_20, listOfVector2_14, listOfColor13, num4, num7, num3, num6, x3, num8, y3, num5, color56);
							}
						}
					}
					else if (enum030_1 == Enum030.Sliced)
					{
						Method02805(listOfVector3_20, listOfVector2_14, listOfColor13, arrayOfVector2_4[i].x, arrayOfVector2_4[num].x, arrayOfVector2_4[j].y, arrayOfVector2_4[num2].y, arrayOfVector2_5[i].x, arrayOfVector2_5[num].x, arrayOfVector2_5[j].y, arrayOfVector2_5[num2].y, color56);
					}
					continue;
				}
				if (i == 1)
				{
					if ((j == 0 && enum030_4 == Enum030.Tiled) || (j == 2 && enum030_5 == Enum030.Tiled))
					{
						float x4 = arrayOfVector2_4[i].x;
						float x5 = arrayOfVector2_4[num].x;
						float y4 = arrayOfVector2_4[j].y;
						float y5 = arrayOfVector2_4[num2].y;
						float x6 = arrayOfVector2_5[i].x;
						float y6 = arrayOfVector2_5[j].y;
						float y7 = arrayOfVector2_5[num2].y;
						for (float num9 = x4; num9 < x5; num9 += vector2.x)
						{
							float num10 = num9 + vector2.x;
							float num11 = arrayOfVector2_5[num].x;
							if (num10 > x5)
							{
								num11 = Mathf.Lerp(x6, num11, (x5 - num9) / vector2.x);
								num10 = x5;
							}
							Method02805(listOfVector3_20, listOfVector2_14, listOfColor13, num9, num10, y4, y5, x6, num11, y6, y7, color56);
						}
					}
					else if ((j == 0 && enum030_4 != Enum030.Invisible) || (j == 2 && enum030_5 != Enum030.Invisible))
					{
						Method02805(listOfVector3_20, listOfVector2_14, listOfColor13, arrayOfVector2_4[i].x, arrayOfVector2_4[num].x, arrayOfVector2_4[j].y, arrayOfVector2_4[num2].y, arrayOfVector2_5[i].x, arrayOfVector2_5[num].x, arrayOfVector2_5[j].y, arrayOfVector2_5[num2].y, color56);
					}
					continue;
				}
				switch (j)
				{
				case 1:
					if ((i == 0 && enum030_2 == Enum030.Tiled) || (i == 2 && enum030_3 == Enum030.Tiled))
					{
						float x7 = arrayOfVector2_4[i].x;
						float x8 = arrayOfVector2_4[num].x;
						float y8 = arrayOfVector2_4[j].y;
						float y9 = arrayOfVector2_4[num2].y;
						float x9 = arrayOfVector2_5[i].x;
						float x10 = arrayOfVector2_5[num].x;
						float y10 = arrayOfVector2_5[j].y;
						for (float num12 = y8; num12 < y9; num12 += vector2.y)
						{
							float num13 = arrayOfVector2_5[num2].y;
							float num14 = num12 + vector2.y;
							if (num14 > y9)
							{
								num13 = Mathf.Lerp(y10, num13, (y9 - num12) / vector2.y);
								num14 = y9;
							}
							Method02805(listOfVector3_20, listOfVector2_14, listOfColor13, x7, x8, num12, num14, x9, x10, y10, num13, color56);
						}
					}
					else if ((i == 0 && enum030_2 != Enum030.Invisible) || (i == 2 && enum030_3 != Enum030.Invisible))
					{
						Method02805(listOfVector3_20, listOfVector2_14, listOfColor13, arrayOfVector2_4[i].x, arrayOfVector2_4[num].x, arrayOfVector2_4[j].y, arrayOfVector2_4[num2].y, arrayOfVector2_5[i].x, arrayOfVector2_5[num].x, arrayOfVector2_5[j].y, arrayOfVector2_5[num2].y, color56);
					}
					continue;
				case 0:
					if (enum030_4 == Enum030.Invisible)
					{
						continue;
					}
					break;
				}
				if ((j != 2 || enum030_5 != Enum030.Invisible) && (i != 0 || enum030_2 != Enum030.Invisible) && (i != 2 || enum030_3 != Enum030.Invisible))
				{
					Method02805(listOfVector3_20, listOfVector2_14, listOfColor13, arrayOfVector2_4[i].x, arrayOfVector2_4[num].x, arrayOfVector2_4[j].y, arrayOfVector2_4[num2].y, arrayOfVector2_5[i].x, arrayOfVector2_5[num].x, arrayOfVector2_5[j].y, arrayOfVector2_5[num2].y, color56);
				}
			}
		}
	}

	private static bool Method02812(Vector2[] arrayOfVector2_7, Vector2[] arrayOfVector2_8, float number1618, bool flag849, int number1619)
	{
		if (number1618 < 0.001f)
		{
			return false;
		}
		if ((number1619 & 1) == 1)
		{
			flag849 = !flag849;
		}
		if (!flag849 && number1618 > 0.999f)
		{
			return true;
		}
		float num = Mathf.Clamp01(number1618);
		if (flag849)
		{
			num = 1f - num;
		}
		num *= (float)Math.PI / 2f;
		float number3404 = Mathf.Cos(num);
		float number3405 = Mathf.Sin(num);
		Method02812(arrayOfVector2_7, number3404, number3405, flag849, number1619);
		Method02812(arrayOfVector2_8, number3404, number3405, flag849, number1619);
		return true;
	}

	private static void Method02812(Vector2[] arrayOfVector2_9, float number1621, float number1620, bool flag850, int number1622)
	{
		int num = Class155.Method03281(number1622 + 1, 4);
		int num2 = Class155.Method03281(number1622 + 2, 4);
		int num3 = Class155.Method03281(number1622 + 3, 4);
		if ((number1622 & 1) == 1)
		{
			if (number1620 > number1621)
			{
				number1621 /= number1620;
				number1620 = 1f;
				if (flag850)
				{
					arrayOfVector2_9[num].x = Mathf.Lerp(arrayOfVector2_9[number1622].x, arrayOfVector2_9[num2].x, number1621);
					arrayOfVector2_9[num2].x = arrayOfVector2_9[num].x;
				}
			}
			else if (number1621 > number1620)
			{
				number1620 /= number1621;
				number1621 = 1f;
				if (!flag850)
				{
					arrayOfVector2_9[num2].y = Mathf.Lerp(arrayOfVector2_9[number1622].y, arrayOfVector2_9[num2].y, number1620);
					arrayOfVector2_9[num3].y = arrayOfVector2_9[num2].y;
				}
			}
			else
			{
				number1621 = 1f;
				number1620 = 1f;
			}
			if (!flag850)
			{
				arrayOfVector2_9[num3].x = Mathf.Lerp(arrayOfVector2_9[number1622].x, arrayOfVector2_9[num2].x, number1621);
			}
			else
			{
				arrayOfVector2_9[num].y = Mathf.Lerp(arrayOfVector2_9[number1622].y, arrayOfVector2_9[num2].y, number1620);
			}
			return;
		}
		if (number1621 > number1620)
		{
			number1620 /= number1621;
			number1621 = 1f;
			if (!flag850)
			{
				arrayOfVector2_9[num].y = Mathf.Lerp(arrayOfVector2_9[number1622].y, arrayOfVector2_9[num2].y, number1620);
				arrayOfVector2_9[num2].y = arrayOfVector2_9[num].y;
			}
		}
		else if (number1620 > number1621)
		{
			number1621 /= number1620;
			number1620 = 1f;
			if (flag850)
			{
				arrayOfVector2_9[num2].x = Mathf.Lerp(arrayOfVector2_9[number1622].x, arrayOfVector2_9[num2].x, number1621);
				arrayOfVector2_9[num3].x = arrayOfVector2_9[num2].x;
			}
		}
		else
		{
			number1621 = 1f;
			number1620 = 1f;
		}
		if (flag850)
		{
			arrayOfVector2_9[num3].y = Mathf.Lerp(arrayOfVector2_9[number1622].y, arrayOfVector2_9[num2].y, number1620);
		}
		else
		{
			arrayOfVector2_9[num].x = Mathf.Lerp(arrayOfVector2_9[number1622].x, arrayOfVector2_9[num2].x, number1621);
		}
	}

	private static void Method02805(List<Vector3> listOfVector3_21, List<Vector2> listOfVector2_15, List<Color> listOfColor14, float number1628, float number1629, float number1623, float number1627, float number1624, float number1626, float number1630, float number1625, Color color57)
	{
		listOfVector3_21.Add(new Vector3(number1628, number1623));
		listOfVector3_21.Add(new Vector3(number1628, number1627));
		listOfVector3_21.Add(new Vector3(number1629, number1627));
		listOfVector3_21.Add(new Vector3(number1629, number1623));
		listOfVector2_15.Add(new Vector2(number1624, number1630));
		listOfVector2_15.Add(new Vector2(number1624, number1625));
		listOfVector2_15.Add(new Vector2(number1626, number1625));
		listOfVector2_15.Add(new Vector2(number1626, number1630));
		listOfColor14.Add(color57);
		listOfColor14.Add(color57);
		listOfColor14.Add(color57);
		listOfColor14.Add(color57);
	}
}
