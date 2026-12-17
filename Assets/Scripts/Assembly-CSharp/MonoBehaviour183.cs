using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Sprite")]
public class MonoBehaviour183 : MonoBehaviour119
{
	[HideInInspector]
	[SerializeField]
	private Vector4 mBorder = Vector4.zero;

	[HideInInspector]
	[SerializeField]
	private Vector4 mPadding = Vector4.zero;

	[SerializeField]
	[HideInInspector]
	private UnityEngine.Object mAtlas;

	[SerializeField]
	[HideInInspector]
	private string mSpriteName;

	[HideInInspector]
	[SerializeField]
	private bool mFillCenter = true;

	[NonSerialized]
	protected UISpriteData uISpriteData1;

	[NonSerialized]
	private bool flag274;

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

	public Interface001 Interface001Prop1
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

	public string TextProp35
	{
		get
		{
			return Method03632();
		}
		set
		{
			Method03622(value);
		}
	}

	public bool FlagProp91
	{
		get
		{
			return Method03232();
		}
	}

	[Obsolete("Use 'centerType' instead")]
	public bool FlagProp92
	{
		get
		{
			return Method03870();
		}
		set
		{
			Method03860(value);
		}
	}

	public bool FlagProp93
	{
		get
		{
			return Method03865();
		}
		set
		{
			Method03869(value);
		}
	}

	public Color ColorProp7
	{
		get
		{
			return Method03864();
		}
		set
		{
			Method03875(value);
		}
	}

	public Color ColorProp8
	{
		get
		{
			return Method03872();
		}
		set
		{
			Method03858(value);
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

	public override float NumberProp43
	{
		get
		{
			return Method02801();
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

	public override Vector4 Vector4Prop4
	{
		get
		{
			return Method03874();
		}
	}

	public override bool FlagProp64
	{
		get
		{
			return Method02800();
		}
	}

	public void Method03622(string text973)
	{
		if (string.IsNullOrEmpty(text973))
		{
			if (!string.IsNullOrEmpty(mSpriteName))
			{
				mSpriteName = string.Empty;
				uISpriteData1 = null;
				flag78 = true;
				flag274 = false;
			}
		}
		else if (mSpriteName != text973)
		{
			mSpriteName = text973;
			uISpriteData1 = null;
			flag78 = true;
			flag274 = false;
		}
	}

	public void Method03858(Color color78)
	{
		if (mGradientBottom != color78)
		{
			mGradientBottom = color78;
			if (mApplyGradient)
			{
				Method00063();
			}
		}
	}

	public override void Method03859(List<Vector3> listOfVector3_22, List<Vector2> listOfVector2_16, List<Color> listOfColor15)
	{
		Texture texture = Method02416();
		if (!(texture == null) && ((flag274 && uISpriteData1 != null) || Method03861() != null))
		{
			Rect rect39 = new Rect(uISpriteData1.x, uISpriteData1.y, uISpriteData1.width, uISpriteData1.height);
			Rect jIJIIIJIIIJIIIIIIIJIJJJIIJIIIJIJJJIIJIIIIIJJIII2 = new Rect(uISpriteData1.x + uISpriteData1.borderLeft, uISpriteData1.y + uISpriteData1.borderTop, uISpriteData1.width - uISpriteData1.borderLeft - uISpriteData1.borderRight, uISpriteData1.height - uISpriteData1.borderBottom - uISpriteData1.borderTop);
			rect39 = Class155.Method03293(rect39, texture.width, texture.height);
			jIJIIIJIIIJIIIIIIIJIJJJIIJIIIJIJJJIIJIIIIIJJIII2 = Class155.Method03293(jIJIIIJIIIJIIIIIIIJIJJJIIJIIIJIJJJIIJIIIIIJJIII2, texture.width, texture.height);
			int count = listOfVector3_22.Count;
			Method02805(listOfVector3_22, listOfVector2_16, listOfColor15, rect39, jIJIIIJIIIJIIIIIIIJIJJJIIJIIIJIJJJIIJIIIIIJJIII2);
			if (delegate059_1 != null)
			{
				delegate059_1(this, count, listOfVector3_22, listOfVector2_16, listOfColor15);
			}
		}
	}

	public UISpriteData Method00439(string text974)
	{
		Interface001 interface001_22 = Method03618();
		if (interface001_22 == null)
		{
			return null;
		}
		return interface001_22.Method00439(text974);
	}

	public void Method03860(bool flag992)
	{
		if (flag992 != (enum030_1 != Enum030.Invisible))
		{
			enum030_1 = (flag992 ? Enum030.Sliced : Enum030.Invisible);
			Method00063();
		}
	}

	public UISpriteData Method03861()
	{
		if (!flag274)
		{
			uISpriteData1 = null;
		}
		if (uISpriteData1 == null)
		{
			Interface001 interface001_23 = mAtlas as Interface001;
			if (interface001_23 != null)
			{
				if (!string.IsNullOrEmpty(mSpriteName))
				{
					UISpriteData uISpriteData = interface001_23.Method00439(mSpriteName);
					if (uISpriteData == null)
					{
						return null;
					}
					Method03871(uISpriteData);
				}
				if (uISpriteData1 == null && interface001_23.get_spriteList().Count > 0)
				{
					UISpriteData uISpriteData2 = interface001_23.get_spriteList()[0];
					if (uISpriteData2 == null)
					{
						return null;
					}
					Method03871(uISpriteData2);
					if (uISpriteData1 == null)
					{
						Debug.LogError((interface001_23 as UnityEngine.Object).name + " seems to have a null sprite!");
						return null;
					}
					mSpriteName = uISpriteData1.name;
				}
			}
		}
		return uISpriteData1;
	}

	public override int Method02795()
	{
		if (Method02787() == Enum028.Sliced || Method02787() == Enum028.Advanced)
		{
			float num = Method02801();
			Vector4 vector = Method03866() * Method02801();
			int num2 = Mathf.RoundToInt(vector.x + vector.z);
			UISpriteData uISpriteData = Method03861();
			if (uISpriteData != null)
			{
				num2 += Mathf.RoundToInt(num * ((float)(uISpriteData.paddingLeft + uISpriteData.paddingRight) + mPadding.x + mPadding.y));
			}
			return Mathf.Max(base.Method02795(), ((num2 & 1) != 1) ? num2 : (num2 + 1));
		}
		return base.Method02795();
	}

	[SpecialName]
	public void Method03862(bool flag993)
	{
		if (mApplyGradient != flag993)
		{
			mApplyGradient = flag993;
			Method00063();
		}
	}

	[SpecialName]
	public void Method03863(bool flag994)
	{
		if (flag994 != (enum030_1 == Enum030.Invisible))
		{
			enum030_1 = ((!flag994) ? Enum030.Sliced : Enum030.Invisible);
			Method00063();
		}
	}

	public Color Method03864()
	{
		return mGradientTop;
	}

	public bool Method03865()
	{
		return mApplyGradient;
	}

	public override Vector4 Method03866()
	{
		UISpriteData uISpriteData = Method03861();
		if (uISpriteData == null)
		{
			return base.Method03866();
		}
		return new Vector4((float)uISpriteData.borderLeft + mBorder.x, (float)uISpriteData.borderBottom + mBorder.y, (float)uISpriteData.borderRight + mBorder.z, (float)uISpriteData.borderTop + mBorder.w);
	}

	[SpecialName]
	public virtual Texture Method03867()
	{
		Material material = null;
		Interface001 interface001_24 = mAtlas as Interface001;
		if (interface001_24 != null)
		{
			material = interface001_24.get_spriteMaterial();
		}
		return (!(material != null)) ? null : material.mainTexture;
	}

	public override void Method03868(Material material24)
	{
		base.Method03868(material24);
	}

	public override int Method02796()
	{
		if (Method02787() == Enum028.Sliced || Method02787() == Enum028.Advanced)
		{
			float num = Method02801();
			Vector4 vector = Method03866() * Method02801();
			int num2 = Mathf.RoundToInt(vector.y + vector.w);
			UISpriteData uISpriteData = Method03861();
			if (uISpriteData != null)
			{
				num2 += Mathf.RoundToInt(num * ((float)(uISpriteData.paddingTop + uISpriteData.paddingBottom) + mPadding.x + mPadding.w));
			}
			return Mathf.Max(base.Method02796(), ((num2 & 1) != 1) ? num2 : (num2 + 1));
		}
		return base.Method02796();
	}

	public void Method03869(bool flag995)
	{
		if (mApplyGradient != flag995)
		{
			mApplyGradient = flag995;
			Method00063();
		}
	}

	public override Texture Method02416()
	{
		Material material = null;
		Interface001 interface001_25 = mAtlas as Interface001;
		if (interface001_25 != null)
		{
			material = interface001_25.get_spriteMaterial();
		}
		return (!(material != null)) ? null : material.mainTexture;
	}

	protected override Vector4 Method02802()
	{
		UISpriteData uISpriteData = Method03861();
		Vector4 result = new Vector4(0f, 0f, 0f, 0f);
		if (uISpriteData != null)
		{
			result.x = (float)uISpriteData.paddingLeft + mPadding.x;
			result.y = (float)uISpriteData.paddingBottom + mPadding.y;
			result.z = (float)uISpriteData.paddingRight + mPadding.z;
			result.w = (float)uISpriteData.paddingTop + mPadding.w;
		}
		return result;
	}

	public bool Method03232()
	{
		return Method03861() != null;
	}

	public bool Method03870()
	{
		return enum030_1 != Enum030.Invisible;
	}

	protected override void Method00919()
	{
		if (!mFillCenter)
		{
			mFillCenter = true;
			enum030_1 = Enum030.Invisible;
		}
		base.Method00919();
	}

	protected void Method03871(UISpriteData uISpriteData7)
	{
		flag78 = true;
		flag274 = true;
		if (uISpriteData7 != null)
		{
			uISpriteData1 = uISpriteData7;
			mSpriteName = uISpriteData1.name;
		}
		else
		{
			mSpriteName = ((uISpriteData1 == null) ? string.Empty : uISpriteData1.name);
			uISpriteData1 = uISpriteData7;
		}
	}

	public Color Method03872()
	{
		return mGradientBottom;
	}

	[SpecialName]
	public virtual void Method03873(Material material25)
	{
		base.Method03868(material25);
	}

	public override Vector4 Method03874()
	{
		Vector2 vector = Method05471();
		float num = (0f - vector.x) * (float)mWidth;
		float num2 = (0f - vector.y) * (float)mHeight;
		float num3 = num + (float)mWidth;
		float num4 = num2 + (float)mHeight;
		if (Method03861() != null && mType != Enum028.Tiled)
		{
			int num5 = uISpriteData1.paddingLeft + (int)mPadding.x;
			int num6 = uISpriteData1.paddingBottom + (int)mPadding.y;
			int num7 = uISpriteData1.paddingRight + (int)mPadding.z;
			int num8 = uISpriteData1.paddingTop + (int)mPadding.w;
			if (mType != Enum028.Simple)
			{
				float num9 = Method02801();
				if (num9 != 1f)
				{
					num5 = Mathf.RoundToInt(num9 * (float)num5);
					num6 = Mathf.RoundToInt(num9 * (float)num6);
					num7 = Mathf.RoundToInt(num9 * (float)num7);
					num8 = Mathf.RoundToInt(num9 * (float)num8);
				}
			}
			int num10 = uISpriteData1.width + num5 + num7;
			int num11 = uISpriteData1.height + num6 + num8;
			float num12 = 1f;
			float num13 = 1f;
			if (num10 > 0 && num11 > 0 && (mType == Enum028.Simple || mType == Enum028.Filled))
			{
				if ((num10 & 1) != 0)
				{
					num7++;
				}
				if ((num11 & 1) != 0)
				{
					num8++;
				}
				num12 = 1f / (float)num10 * (float)mWidth;
				num13 = 1f / (float)num11 * (float)mHeight;
			}
			if (mFlip == Enum031.Horizontally || mFlip == Enum031.Both)
			{
				num += (float)num7 * num12;
				num3 -= (float)num5 * num12;
			}
			else
			{
				num += (float)num5 * num12;
				num3 -= (float)num7 * num12;
			}
			if (mFlip == Enum031.Vertically || mFlip == Enum031.Both)
			{
				num2 += (float)num8 * num13;
				num4 -= (float)num6 * num13;
			}
			else
			{
				num2 += (float)num6 * num13;
				num4 -= (float)num8 * num13;
			}
		}
		if (vector4_6.x != 0f || vector4_6.y != 0f || vector4_6.z != 1f || vector4_6.w != 0f)
		{
			Vector4 vector2 = ((!(mAtlas != null)) ? Vector4.zero : (Method03866() * Method02801()));
			float num14 = vector2.x + vector2.z;
			float num15 = vector2.y + vector2.w;
			float x = Mathf.Lerp(num, num3 - num14, vector4_6.x);
			float y = Mathf.Lerp(num2, num4 - num15, vector4_6.y);
			float z = Mathf.Lerp(num + num14, num3, vector4_6.z);
			float w = Mathf.Lerp(num2 + num15, num4, vector4_6.w);
			return new Vector4(x, y, z, w);
		}
		return new Vector4(num, num2, num3, num4);
	}

	public string Method03632()
	{
		return mSpriteName;
	}

	public void Method03875(Color color79)
	{
		if (mGradientTop != color79)
		{
			mGradientTop = color79;
			if (mApplyGradient)
			{
				Method00063();
			}
		}
	}

	[SpecialName]
	public string Method03876()
	{
		return mSpriteName;
	}

	protected override void Method00571()
	{
		base.Method00571();
		if (flag78 || !flag274)
		{
			flag274 = true;
			uISpriteData1 = null;
			flag78 = true;
		}
	}

	public override float Method02801()
	{
		if (mAtlas == null)
		{
			return 1f;
		}
		Interface001 interface001_26 = mAtlas as Interface001;
		if (interface001_26 != null)
		{
			return interface001_26.get_pixelSize();
		}
		return 1f;
	}

	public Interface001 Method03618()
	{
		return mAtlas as Interface001;
	}

	public override void Method02411(Texture texture24)
	{
		base.Method02411(texture24);
	}

	public override void Method00063()
	{
		uISpriteData1 = null;
		flag274 = false;
		base.Method00063();
	}

	public override void Method03093()
	{
		if (!Method03232())
		{
			return;
		}
		base.Method03093();
		if (mType == Enum028.Tiled)
		{
			return;
		}
		UISpriteData uISpriteData = Method03861();
		if (uISpriteData == null)
		{
			return;
		}
		Texture texture = Method02416();
		if (!(texture == null) && (mType == Enum028.Simple || mType == Enum028.Filled || !uISpriteData.hasBorder) && texture != null)
		{
			int num = Mathf.RoundToInt(Method02801() * ((float)(uISpriteData.width + uISpriteData.paddingLeft + uISpriteData.paddingRight) + mPadding.x + mPadding.y));
			int num2 = Mathf.RoundToInt(Method02801() * ((float)(uISpriteData.height + uISpriteData.paddingTop + uISpriteData.paddingBottom) + mPadding.z + mPadding.w));
			if ((num & 1) == 1)
			{
				num++;
			}
			if ((num2 & 1) == 1)
			{
				num2++;
			}
			Method03192(num);
			Method05119(num2);
		}
	}

	public override Material Method03877()
	{
		Material material = base.Method03877();
		if (material != null)
		{
			return material;
		}
		Interface001 interface001_27 = mAtlas as Interface001;
		if (interface001_27 != null)
		{
			return interface001_27.get_spriteMaterial();
		}
		return null;
	}

	public void Method03611(Interface001 interface001_9)
	{
		if (mAtlas as Interface001 == interface001_9)
		{
			return;
		}
		Method05452();
		mAtlas = interface001_9 as UnityEngine.Object;
		flag274 = false;
		uISpriteData1 = null;
		if (string.IsNullOrEmpty(mSpriteName))
		{
			Interface001 interface001_28 = mAtlas as Interface001;
			if (interface001_28 != null && interface001_28.get_spriteList().Count > 0)
			{
				Method03871(interface001_28.get_spriteList()[0]);
				mSpriteName = uISpriteData1.name;
			}
		}
		if (!string.IsNullOrEmpty(mSpriteName))
		{
			string text2033 = mSpriteName;
			mSpriteName = string.Empty;
			Method03622(text2033);
			Method00063();
		}
	}

	public override bool Method02800()
	{
		Interface001 interface001_29 = mAtlas as Interface001;
		if (interface001_29 != null)
		{
			return interface001_29.get_premultipliedAlpha();
		}
		return false;
	}
}
