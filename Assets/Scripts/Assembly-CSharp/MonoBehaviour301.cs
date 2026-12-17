using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Invisible Widget")]
public class MonoBehaviour301 : MonoBehaviour028
{
	[Attribute007]
	public enum Enum074
	{
		TopLeft = 0,
		Top = 1,
		TopRight = 2,
		Left = 3,
		Center = 4,
		Right = 5,
		BottomLeft = 6,
		Bottom = 7,
		BottomRight = 8
	}

	[Attribute007]
	public enum Enum075
	{
		Free = 0,
		BasedOnWidth = 1,
		BasedOnHeight = 2
	}

	public delegate void Delegate058();

	public delegate void Delegate059(MonoBehaviour301 monoBehaviour301_42, int number2378, List<Vector3> listOfVector3_38, List<Vector2> listOfVector2_22, List<Color> listOfColor21);

	public delegate bool Delegate060(Vector3 vector3_364);

	public bool flag409;

	[HideInInspector]
	[SerializeField]
	protected Color mColor = Color.white;

	[SerializeField]
	[HideInInspector]
	protected Enum074 mPivot = Enum074.Center;

	[HideInInspector]
	[SerializeField]
	protected int mWidth = 100;

	[HideInInspector]
	[SerializeField]
	protected int mHeight = 100;

	[HideInInspector]
	[SerializeField]
	protected int mDepth;

	[HideInInspector]
	[SerializeField]
	[Tooltip("Custom material, if desired")]
	protected Material mMat;

	public Delegate058 delegate058_1;

	public Delegate059 delegate059_1;

	public MonoBehaviour093.Delegate030 delegate030_2;

	public bool flag410;

	public bool flag411;

	public Enum075 enum075_1;

	public float number626 = 1f;

	public Delegate060 delegate060_1;

	[NonSerialized]
	public MonoBehaviour416 monoBehaviour416_21;

	[NonSerialized]
	public Class108 class108_1 = new Class108();

	[NonSerialized]
	public bool flag412 = true;

	[NonSerialized]
	protected bool flag413 = true;

	[NonSerialized]
	protected Vector4 vector4_6 = new Vector4(0f, 0f, 1f, 1f);

	[NonSerialized]
	private Matrix4x4 matrix4x4_1;

	[NonSerialized]
	private bool flag414 = true;

	[NonSerialized]
	private bool flag415 = true;

	[NonSerialized]
	private bool flag416 = true;

	[NonSerialized]
	private float number627;

	[NonSerialized]
	private bool flag417;

	[NonSerialized]
	public MonoBehaviour093 monoBehaviour093_1;

	[NonSerialized]
	protected Vector3[] arrayOfVector3_13 = new Vector3[4];

	[NonSerialized]
	private int number628 = -1;

	private int number629 = -1;

	private Vector3 vector3_132;

	private Vector3 vector3_133;

	public MonoBehaviour093.Delegate030 Delegate030Prop1
	{
		get
		{
			return Method05457();
		}
		set
		{
			Method05451(value);
		}
	}

	public Vector4 Vector4Prop5
	{
		get
		{
			return Method05476();
		}
		set
		{
			Method05467(value);
		}
	}

	public Vector2 Vector2Prop5
	{
		get
		{
			return Method05471();
		}
	}

	public int NumberProp83
	{
		get
		{
			return Method03191();
		}
		set
		{
			Method03192(value);
		}
	}

	public int NumberProp84
	{
		get
		{
			return Method05116();
		}
		set
		{
			Method05119(value);
		}
	}

	public Color ColorProp9
	{
		get
		{
			return Method02947();
		}
		set
		{
			Method02946(value);
		}
	}

	public override float NumberProp14
	{
		get
		{
			return Method00911();
		}
		set
		{
			Method00912(value);
		}
	}

	public bool FlagProp111
	{
		get
		{
			return Method05465();
		}
	}

	public bool FlagProp112
	{
		get
		{
			return Method02261();
		}
	}

	public Enum074 Enum074Prop1
	{
		get
		{
			return Method05462();
		}
		set
		{
			Method05478(value);
		}
	}

	public Enum074 Enum074Prop2
	{
		get
		{
			return Method03629();
		}
		set
		{
			Method03614(value);
		}
	}

	public int NumberProp85
	{
		get
		{
			return Method05463();
		}
		set
		{
			Method05455(value);
		}
	}

	public int NumberProp86
	{
		get
		{
			return Method05447();
		}
	}

	public override Vector3[] ArrayOfVector3Prop1
	{
		get
		{
			return Method00914();
		}
	}

	public virtual Vector2 Vector2Prop6
	{
		get
		{
			return Method05473();
		}
	}

	public Vector3 Vector3Prop19
	{
		get
		{
			return Method05470();
		}
	}

	public override Vector3[] ArrayOfVector3Prop2
	{
		get
		{
			return Method00915();
		}
	}

	public Vector3 Vector3Prop20
	{
		get
		{
			return Method05454();
		}
	}

	public virtual Vector4 Vector4Prop4
	{
		get
		{
			return Method03874();
		}
	}

	public virtual Material MaterialProp3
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

	public virtual Texture TextureProp2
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

	public virtual Shader ShaderProp2
	{
		get
		{
			return Method02424();
		}
		set
		{
			Method02409(value);
		}
	}

	[Obsolete("There is no relative scale anymore. Widgets now have width and height instead")]
	public Vector2 Vector2Prop7
	{
		get
		{
			return Method05446();
		}
	}

	public bool FlagProp113
	{
		get
		{
			return Method05453();
		}
	}

	public virtual int NumberProp41
	{
		get
		{
			return Method02795();
		}
	}

	public virtual int NumberProp42
	{
		get
		{
			return Method02796();
		}
	}

	public virtual Vector4 Vector4Prop3
	{
		get
		{
			return Method03866();
		}
		set
		{
			Method04797(value);
		}
	}

	public void Method02946(Color color90)
	{
		if (mColor != color90)
		{
			bool flag1562 = mColor.a != color90.a;
			mColor = color90;
			Method00917(flag1562);
			if (flag76)
			{
				Method02863();
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		flag413 = Application.isPlaying;
	}

	public bool Method05443(int number2379)
	{
		flag413 = Application.isPlaying;
		if (flag417)
		{
			flag417 = true;
			number629 = -1;
			Method00902().hasChanged = false;
			Vector2 vector = Method05471();
			float num = (0f - vector.x) * (float)mWidth;
			float num2 = (0f - vector.y) * (float)mHeight;
			float x = num + (float)mWidth;
			float y = num2 + (float)mHeight;
			vector3_132 = monoBehaviour416_21.matrix4x4_2.MultiplyPoint3x4(Method00902().TransformPoint(num, num2, 0f));
			vector3_133 = monoBehaviour416_21.matrix4x4_2.MultiplyPoint3x4(Method00902().TransformPoint(x, y, 0f));
		}
		else if (Method00902().hasChanged)
		{
			number629 = -1;
			Method00902().hasChanged = false;
			Vector2 vector2 = Method05471();
			float num3 = (0f - vector2.x) * (float)mWidth;
			float num4 = (0f - vector2.y) * (float)mHeight;
			float x2 = num3 + (float)mWidth;
			float y2 = num4 + (float)mHeight;
			Vector3 vector3 = monoBehaviour416_21.matrix4x4_2.MultiplyPoint3x4(Method00902().TransformPoint(num3, num4, 0f));
			Vector3 vector4 = monoBehaviour416_21.matrix4x4_2.MultiplyPoint3x4(Method00902().TransformPoint(x2, y2, 0f));
			if (Vector3.SqrMagnitude(vector3_132 - vector3) > 1E-06f || Vector3.SqrMagnitude(vector3_133 - vector4) > 1E-06f)
			{
				flag417 = true;
				vector3_132 = vector3;
				vector3_133 = vector4;
			}
		}
		if (flag417 && delegate058_1 != null)
		{
			delegate058_1();
		}
		return flag417 || flag78;
	}

	[SpecialName]
	public bool Method05444()
	{
		return class108_1 != null && class108_1.Method02262();
	}

	public void Method05445()
	{
		BoxCollider component = GetComponent<BoxCollider>();
		if (component != null)
		{
			Class147.Method03062(this, component);
		}
		else
		{
			Class147.Method03062(this, GetComponent<BoxCollider2D>());
		}
	}

	public override Vector3[] Method00898(Transform transform232)
	{
		Vector2 vector = Method05471();
		float num = (0f - vector.x) * (float)mWidth;
		float num2 = (0f - vector.y) * (float)mHeight;
		float num3 = num + (float)mWidth;
		float num4 = num2 + (float)mHeight;
		float x = (num + num3) * 0.5f;
		float y = (num2 + num4) * 0.5f;
		Transform transform = Method00902();
		arrayOfVector3_13[0] = transform.TransformPoint(num, y, 0f);
		arrayOfVector3_13[1] = transform.TransformPoint(x, num4, 0f);
		arrayOfVector3_13[2] = transform.TransformPoint(num3, y, 0f);
		arrayOfVector3_13[3] = transform.TransformPoint(x, num2, 0f);
		if (transform232 != null)
		{
			for (int i = 0; i < 4; i++)
			{
				arrayOfVector3_13[i] = transform232.InverseTransformPoint(arrayOfVector3_13[i]);
			}
		}
		return arrayOfVector3_13;
	}

	public Enum074 Method03629()
	{
		return mPivot;
	}

	public Vector2 Method05446()
	{
		return Vector2.one;
	}

	public void Method02257(List<Vector3> listOfVector3_39, List<Vector2> listOfVector2_23, List<Color> listOfColor22, List<Vector3> listOfVector3_40, List<Vector4> listOfVector4_12, List<Vector4> listOfVector4_11)
	{
		class108_1.Method02257(listOfVector3_39, listOfVector2_23, listOfColor22, listOfVector3_40, listOfVector4_12, listOfVector4_11);
	}

	public int Method05116()
	{
		return mHeight;
	}

	public int Method05447()
	{
		if (monoBehaviour416_21 == null)
		{
			Method05479();
		}
		return (!(monoBehaviour416_21 != null)) ? mDepth : (mDepth + monoBehaviour416_21.Method05463() * 1000);
	}

	public void Method05119(int number2380)
	{
		int num = Method02796();
		if (number2380 < num)
		{
			number2380 = num;
		}
		if (mHeight != number2380 && enum075_1 != Enum075.BasedOnWidth)
		{
			if (Method00906())
			{
				if (anchorPoint3.target != null && anchorPoint4.target != null)
				{
					if (mPivot == Enum074.BottomLeft || mPivot == Enum074.Bottom || mPivot == Enum074.BottomRight)
					{
						Class155.Method03308(this, 0f, 0f, 0f, number2380 - mHeight);
					}
					else if (mPivot == Enum074.TopLeft || mPivot == Enum074.Top || mPivot == Enum074.TopRight)
					{
						Class155.Method03308(this, 0f, mHeight - number2380, 0f, 0f);
					}
					else
					{
						int num2 = number2380 - mHeight;
						num2 -= num2 & 1;
						if (num2 != 0)
						{
							Class155.Method03308(this, 0f, (float)(-num2) * 0.5f, 0f, (float)num2 * 0.5f);
						}
					}
				}
				else if (anchorPoint3.target != null)
				{
					Class155.Method03308(this, 0f, 0f, 0f, number2380 - mHeight);
				}
				else
				{
					Class155.Method03308(this, 0f, mHeight - number2380, 0f, 0f);
				}
			}
			else
			{
				Method05464(mWidth, number2380);
			}
		}
		Method02863();
	}

	public void Method03065()
	{
		if (monoBehaviour093_1 != null)
		{
			monoBehaviour093_1.flag162 = true;
		}
		else if (Method05465() && Method02261())
		{
			Method05479();
		}
	}

	public virtual void Method04797(Vector4 vector4_37)
	{
	}

	public virtual Shader Method02424()
	{
		Material material = Method03877();
		return (!(material != null)) ? null : material.shader;
	}

	public bool Method05443()
	{
		if (!base.isActiveAndEnabled)
		{
			return true;
		}
		flag417 = true;
		return Method05443(Time.frameCount);
	}

	public Bounds Method05448(Transform transform233)
	{
		if (transform233 == null)
		{
			Vector3[] array = Method00914();
			Bounds result = new Bounds(array[0], Vector3.zero);
			for (int i = 1; i < 4; i++)
			{
				result.Encapsulate(array[i]);
			}
			return result;
		}
		Matrix4x4 worldToLocalMatrix = transform233.worldToLocalMatrix;
		Vector3[] array2 = Method00915();
		Bounds result2 = new Bounds(worldToLocalMatrix.MultiplyPoint3x4(array2[0]), Vector3.zero);
		for (int j = 1; j < 4; j++)
		{
			result2.Encapsulate(worldToLocalMatrix.MultiplyPoint3x4(array2[j]));
		}
		return result2;
	}

	public virtual Vector4 Method03866()
	{
		return Vector4.zero;
	}

	[SpecialName]
	public virtual Vector3[] Method05449()
	{
		Vector2 vector = Method05471();
		float num = (0f - vector.x) * (float)mWidth;
		float num2 = (0f - vector.y) * (float)mHeight;
		float x = num + (float)mWidth;
		float y = num2 + (float)mHeight;
		arrayOfVector3_13[0] = new Vector3(num, num2);
		arrayOfVector3_13[1] = new Vector3(num, y);
		arrayOfVector3_13[2] = new Vector3(x, y);
		arrayOfVector3_13[0] = new Vector3(x, num2);
		return arrayOfVector3_13;
	}

	public Bounds Method05448()
	{
		return Method05448(null);
	}

	public void Method05450(Color color91)
	{
		if (mColor.r != color91.r || mColor.g != color91.g || mColor.b != color91.b)
		{
			mColor.r = color91.r;
			mColor.g = color91.g;
			mColor.b = color91.b;
			Method00917(false);
		}
	}

	private void OnDestroy()
	{
		Method05452();
	}

	public void Method05451(MonoBehaviour093.Delegate030 delegate030_4)
	{
		if (delegate030_2 != delegate030_4)
		{
			if (monoBehaviour093_1 != null && monoBehaviour093_1.delegate030_1 != null && delegate030_2 != null)
			{
				MonoBehaviour093 monoBehaviour093_11 = monoBehaviour093_1;
				monoBehaviour093_11.delegate030_1 = (MonoBehaviour093.Delegate030)Delegate.Remove(monoBehaviour093_11.delegate030_1, delegate030_2);
			}
			delegate030_2 = delegate030_4;
			if (monoBehaviour093_1 != null)
			{
				MonoBehaviour093 jIJIIIJJIIJJIIJIIIIJIJJJIJJJIJJIIIJIJIIJJIIIJJI2 = monoBehaviour093_1;
				jIJIIIJJIIJJIIJIIIIJIJJJIJJJIJJIIIJIJIIJJIIIJJI2.delegate030_1 = (MonoBehaviour093.Delegate030)Delegate.Combine(jIJIIIJJIIJJIIJIIIIJIJJJIJJJIJJIIIJIJIIJJIIIJJI2.delegate030_1, delegate030_4);
			}
		}
	}

	public void Method05452()
	{
		if (monoBehaviour416_21 != null)
		{
			monoBehaviour416_21.Method07066(this);
			monoBehaviour416_21 = null;
		}
		monoBehaviour093_1 = null;
	}

	public override void Method00917(bool flag1151)
	{
		flag78 = true;
		number628 = -1;
		if (monoBehaviour416_21 != null)
		{
			bool flag1563 = (!flag411 && !monoBehaviour416_21.Method07039()) || monoBehaviour416_21.Method05722(this);
			Method05459(Method05474(Time.frameCount) > 0.001f, flag1563);
			Method05472(Time.frameCount);
			if (flag1151)
			{
				base.Method00917(true);
			}
		}
	}

	public bool Method05453()
	{
		BoxCollider boxCollider = base.GetComponent<Collider>() as BoxCollider;
		if (boxCollider != null)
		{
			return true;
		}
		return GetComponent<BoxCollider2D>() != null;
	}

	protected override void Method00752()
	{
		Method00902().localPosition = new Vector3(Method00902().localPosition.x, Method00902().localPosition.y, (float)mDepth * -0.01f);
		Method05479();
	}

	public Vector3 Method05454()
	{
		return Method00902().TransformPoint(Method05470());
	}

	public void Method05455(int number2381)
	{
		if (mDepth == number2381)
		{
			return;
		}
		if (monoBehaviour416_21 != null)
		{
			monoBehaviour416_21.Method07066(this);
		}
		mDepth = number2381;
		if (monoBehaviour416_21 != null)
		{
			monoBehaviour416_21.Method03077(this);
			if (!Application.isPlaying)
			{
				monoBehaviour416_21.Method07062();
				monoBehaviour416_21.Method07068();
			}
		}
		Method00902().localPosition = new Vector3(Method00902().localPosition.x, Method00902().localPosition.y, (float)mDepth * -0.01f);
	}

	private void OnApplicationPause(bool flag1152)
	{
		if (!flag1152)
		{
			Method00063();
		}
	}

	public bool Method02261()
	{
		return class108_1 != null && class108_1.Method02261();
	}

	protected override void Method00922()
	{
		Class078.Method01810("UIWidget.OnAnchor");
		Transform transform = Method00902();
		Transform parent = transform.parent;
		Vector3 localPosition = transform.localPosition;
		Vector2 vector = Method05471();
		Class078.Method01810("1");
		float num;
		float num2;
		float num3;
		float num4;
		if (anchorPoint1.target == anchorPoint3.target && anchorPoint1.target == anchorPoint2.target && anchorPoint1.target == anchorPoint4.target)
		{
			Class078.Method01810("1");
			Class078.Method01810("1");
			Vector3[] array = anchorPoint1.Method00898(parent);
			Class078.Method01811();
			if (array != null)
			{
				Class078.Method01810("2");
				num = Class155.Method03279(array[0].x, array[2].x, anchorPoint1.relative) + (float)anchorPoint1.absolute;
				num2 = Class155.Method03279(array[0].x, array[2].x, anchorPoint2.relative) + (float)anchorPoint2.absolute;
				num3 = Class155.Method03279(array[3].y, array[1].y, anchorPoint3.relative) + (float)anchorPoint3.absolute;
				num4 = Class155.Method03279(array[3].y, array[1].y, anchorPoint4.relative) + (float)anchorPoint4.absolute;
				flag416 = true;
				Class078.Method01811();
			}
			else
			{
				Class078.Method01810("3");
				Vector3 vector2 = Method00918(anchorPoint1, parent);
				num = vector2.x + (float)anchorPoint1.absolute;
				num3 = vector2.y + (float)anchorPoint3.absolute;
				num2 = vector2.x + (float)anchorPoint2.absolute;
				num4 = vector2.y + (float)anchorPoint4.absolute;
				flag416 = !flag411 || vector2.z >= 0f;
				Class078.Method01811();
			}
			Class078.Method01811();
		}
		else
		{
			flag416 = true;
			if ((bool)anchorPoint1.target)
			{
				Vector3[] array2 = anchorPoint1.Method00898(parent);
				num = ((array2 == null) ? (Method00918(anchorPoint1, parent).x + (float)anchorPoint1.absolute) : (Class155.Method03279(array2[0].x, array2[2].x, anchorPoint1.relative) + (float)anchorPoint1.absolute));
			}
			else
			{
				num = localPosition.x - vector.x * (float)mWidth;
			}
			if ((bool)anchorPoint2.target)
			{
				Vector3[] array3 = anchorPoint2.Method00898(parent);
				num2 = ((array3 == null) ? (Method00918(anchorPoint2, parent).x + (float)anchorPoint2.absolute) : (Class155.Method03279(array3[0].x, array3[2].x, anchorPoint2.relative) + (float)anchorPoint2.absolute));
			}
			else
			{
				num2 = localPosition.x - vector.x * (float)mWidth + (float)mWidth;
			}
			if ((bool)anchorPoint3.target)
			{
				Vector3[] array4 = anchorPoint3.Method00898(parent);
				num3 = ((array4 == null) ? (Method00918(anchorPoint3, parent).y + (float)anchorPoint3.absolute) : (Class155.Method03279(array4[3].y, array4[1].y, anchorPoint3.relative) + (float)anchorPoint3.absolute));
			}
			else
			{
				num3 = localPosition.y - vector.y * (float)mHeight;
			}
			if ((bool)anchorPoint4.target)
			{
				Vector3[] array5 = anchorPoint4.Method00898(parent);
				num4 = ((array5 == null) ? (Method00918(anchorPoint4, parent).y + (float)anchorPoint4.absolute) : (Class155.Method03279(array5[3].y, array5[1].y, anchorPoint4.relative) + (float)anchorPoint4.absolute));
			}
			else
			{
				num4 = localPosition.y - vector.y * (float)mHeight + (float)mHeight;
			}
		}
		Class078.Method01811();
		Class078.Method01810("2");
		Vector3 vector3 = new Vector3(Mathf.Lerp(num, num2, vector.x), Mathf.Lerp(num3, num4, vector.y), localPosition.z);
		vector3.x = Mathf.Round(vector3.x);
		vector3.y = Mathf.Round(vector3.y);
		int num5 = Mathf.FloorToInt(num2 - num + 0.5f);
		int num6 = Mathf.FloorToInt(num4 - num3 + 0.5f);
		if (enum075_1 != Enum075.Free && number626 != 0f)
		{
			if (enum075_1 == Enum075.BasedOnHeight)
			{
				num5 = Mathf.RoundToInt((float)num6 * number626);
			}
			else
			{
				num6 = Mathf.RoundToInt((float)num5 / number626);
			}
		}
		if (num5 < Method02795())
		{
			num5 = Method02795();
		}
		if (num6 < Method02796())
		{
			num6 = Method02796();
		}
		if (Vector3.SqrMagnitude(localPosition - vector3) > 0.001f)
		{
			Method00902().localPosition = vector3;
			if (flag416)
			{
				flag78 = true;
			}
		}
		if (mWidth != num5 || mHeight != num6)
		{
			mWidth = num5;
			mHeight = num6;
			if (flag416)
			{
				flag78 = true;
			}
			if (flag410)
			{
				Method05445();
			}
		}
		Class078.Method01811();
		Class078.Method01811();
	}

	public void Method05456()
	{
		BoxCollider component = GetComponent<BoxCollider>();
		if (component != null)
		{
			Class147.Method03062(this, component);
		}
		else
		{
			Class147.Method03062(this, GetComponent<BoxCollider2D>());
		}
	}

	public MonoBehaviour093.Delegate030 Method05457()
	{
		return delegate030_2;
	}

	protected virtual void Method05458()
	{
		Vector3 localScale = Method00902().localScale;
		mWidth = Mathf.Abs(Mathf.RoundToInt(localScale.x));
		mHeight = Mathf.Abs(Mathf.RoundToInt(localScale.y));
		Class147.Method03062(base.gameObject, true);
	}

	public bool Method05459(bool flag1153, bool flag1154)
	{
		if (flag414 != flag1153 || flag415 != flag1154)
		{
			flag78 = true;
			flag414 = flag1153;
			flag415 = flag1154;
			return true;
		}
		return false;
	}

	public void Method05460()
	{
		if (monoBehaviour416_21 != null && monoBehaviour416_21.Method00901().layer != Method00901().layer)
		{
			UnityEngine.Debug.LogWarning("You can't place widgets on a layer different than the UIPanel that manages them.\nIf you want to move widgets to a different layer, parent them to a new panel instead.", this);
			Method00901().layer = monoBehaviour416_21.Method00901().layer;
		}
	}

	public virtual void Method02411(Texture texture27)
	{
		throw new NotImplementedException(string.Concat(GetType(), " has no mainTexture setter"));
	}

	[ContextMenu("Update Wigdet")]
	public void Method02863()
	{
		if (!flag77)
		{
			flag77 = true;
		}
		if (monoBehaviour416_21 != null && monoBehaviour416_21.flag76)
		{
			monoBehaviour416_21.flag77 = true;
		}
	}

	public override void Method00927(float number2382, float number2383, float number2385, float number2384)
	{
		Vector2 vector = Method05471();
		float num = Mathf.Lerp(number2382, number2382 + number2385, vector.x);
		float num2 = Mathf.Lerp(number2383, number2383 + number2384, vector.y);
		int num3 = Mathf.FloorToInt(number2385 + 0.5f);
		int num4 = Mathf.FloorToInt(number2384 + 0.5f);
		if (vector.x == 0.5f)
		{
			num3 = num3 >> 1 << 1;
		}
		if (vector.y == 0.5f)
		{
			num4 = num4 >> 1 << 1;
		}
		Transform transform = Method00902();
		Vector3 localPosition = transform.localPosition;
		localPosition.x = Mathf.Floor(num + 0.5f);
		localPosition.y = Mathf.Floor(num2 + 0.5f);
		if (num3 < Method02795())
		{
			num3 = Method02795();
		}
		if (num4 < Method02796())
		{
			num4 = Method02796();
		}
		transform.localPosition = localPosition;
		Method03192(num3);
		Method05119(num4);
		if (Method00910())
		{
			transform = transform.parent;
			if ((bool)anchorPoint1.target)
			{
				anchorPoint1.Method00893(transform, number2382);
			}
			if ((bool)anchorPoint2.target)
			{
				anchorPoint2.Method00893(transform, number2382 + number2385);
			}
			if ((bool)anchorPoint3.target)
			{
				anchorPoint3.Method00897(transform, number2383);
			}
			if ((bool)anchorPoint4.target)
			{
				anchorPoint4.Method00897(transform, number2383 + number2384);
			}
		}
	}

	public bool Method05461()
	{
		if (!base.isActiveAndEnabled)
		{
			return true;
		}
		flag417 = true;
		return Method05443(Time.frameCount);
	}

	public virtual Vector4 Method03874()
	{
		Vector2 vector = Method05471();
		float num = (0f - vector.x) * (float)mWidth;
		float num2 = (0f - vector.y) * (float)mHeight;
		float num3 = num + (float)mWidth;
		float num4 = num2 + (float)mHeight;
		return new Vector4((vector4_6.x != 0f) ? Mathf.Lerp(num, num3, vector4_6.x) : num, (vector4_6.y != 0f) ? Mathf.Lerp(num2, num4, vector4_6.y) : num2, (vector4_6.z != 1f) ? Mathf.Lerp(num, num3, vector4_6.z) : num3, (vector4_6.w != 1f) ? Mathf.Lerp(num2, num4, vector4_6.w) : num4);
	}

	public virtual void Method02409(Shader shader11)
	{
		throw new NotImplementedException(string.Concat(GetType(), " has no shader setter"));
	}

	public Enum074 Method05462()
	{
		return mPivot;
	}

	public int Method03191()
	{
		return mWidth;
	}

	public void Method03614(Enum074 enum074_9)
	{
		if (mPivot != enum074_9)
		{
			Vector3 vector = Method00915()[0];
			mPivot = enum074_9;
			flag78 = true;
			Vector3 vector2 = Method00915()[0];
			Transform transform = Method00902();
			Vector3 position = transform.position;
			float z = transform.localPosition.z;
			position.x += vector.x - vector2.x;
			position.y += vector.y - vector2.y;
			Method00902().position = position;
			position = Method00902().localPosition;
			position.x = Mathf.Round(position.x);
			position.y = Mathf.Round(position.y);
			position.z = z;
			Method00902().localPosition = position;
		}
	}

	public override Vector3[] Method00914()
	{
		Vector2 vector = Method05471();
		float num = (0f - vector.x) * (float)mWidth;
		float num2 = (0f - vector.y) * (float)mHeight;
		float x = num + (float)mWidth;
		float y = num2 + (float)mHeight;
		arrayOfVector3_13[0] = new Vector3(num, num2);
		arrayOfVector3_13[1] = new Vector3(num, y);
		arrayOfVector3_13[2] = new Vector3(x, y);
		arrayOfVector3_13[3] = new Vector3(x, num2);
		return arrayOfVector3_13;
	}

	public int Method05463()
	{
		return mDepth;
	}

	public virtual Material Method03877()
	{
		return mMat;
	}

	public void Method03192(int number2386)
	{
		int num = Method02795();
		if (number2386 < num)
		{
			number2386 = num;
		}
		if (mWidth != number2386 && enum075_1 != Enum075.BasedOnHeight)
		{
			if (Method00905())
			{
				if (anchorPoint1.target != null && anchorPoint2.target != null)
				{
					if (mPivot == Enum074.BottomLeft || mPivot == Enum074.Left || mPivot == Enum074.TopLeft)
					{
						Class155.Method03308(this, 0f, 0f, number2386 - mWidth, 0f);
					}
					else if (mPivot == Enum074.BottomRight || mPivot == Enum074.Right || mPivot == Enum074.TopRight)
					{
						Class155.Method03308(this, mWidth - number2386, 0f, 0f, 0f);
					}
					else
					{
						int num2 = number2386 - mWidth;
						num2 -= num2 & 1;
						if (num2 != 0)
						{
							Class155.Method03308(this, (float)(-num2) * 0.5f, 0f, (float)num2 * 0.5f, 0f);
						}
					}
				}
				else if (anchorPoint1.target != null)
				{
					Class155.Method03308(this, 0f, 0f, number2386 - mWidth, 0f);
				}
				else
				{
					Class155.Method03308(this, mWidth - number2386, 0f, 0f, 0f);
				}
			}
			else
			{
				Method05464(number2386, mHeight);
			}
		}
		Method02863();
	}

	public override void Method00912(float number2387)
	{
		if (mColor.a != number2387)
		{
			mColor.a = number2387;
			Method00917(true);
			if (flag76)
			{
				Method02863();
			}
		}
	}

	public virtual void Method03868(Material material33)
	{
		if (mMat != material33)
		{
			Method05452();
			mMat = material33;
			Method00063();
		}
	}

	public virtual void Method00063()
	{
		if (Class147.Method01027(this))
		{
			flag78 = true;
			if (monoBehaviour416_21 != null && base.enabled && Class147.Method01027(base.gameObject) && !flag413)
			{
				Method03065();
				Method05460();
			}
		}
	}

	public Color Method02947()
	{
		return mColor;
	}

	public override void Method00929()
	{
		base.Method00929();
		if (monoBehaviour416_21 != null)
		{
			MonoBehaviour416 monoBehaviour416_41 = MonoBehaviour416.Method00589(Method00902(), true, Method00901().layer);
			if (monoBehaviour416_21 != monoBehaviour416_41)
			{
				Method05452();
				Method05479();
			}
		}
	}

	public void Method05464(int number2388, int number2389)
	{
		if (mWidth != number2388 || mHeight != number2389)
		{
			mWidth = number2388;
			mHeight = number2389;
			if (enum075_1 == Enum075.BasedOnWidth)
			{
				mHeight = Mathf.RoundToInt((float)mWidth / number626);
			}
			else if (enum075_1 == Enum075.BasedOnHeight)
			{
				mWidth = Mathf.RoundToInt((float)mHeight * number626);
			}
			else if (enum075_1 == Enum075.Free)
			{
				number626 = (float)mWidth / (float)mHeight;
			}
			flag417 = true;
			if (flag410)
			{
				Method05445();
			}
			Method00063();
		}
	}

	public bool Method02436(int number2390)
	{
		float num = Method00913(number2390);
		if (flag414 && number627 != num)
		{
			flag78 = true;
		}
		number627 = num;
		if (flag78)
		{
			if (flag414 && num > 0.001f && Method02424() != null)
			{
				bool result = class108_1.Method02261();
				if (flag412)
				{
					class108_1.Method00040();
					Method03859(class108_1.listOfVector3_1, class108_1.listOfVector2_2, class108_1.listOfColor1);
				}
				if (class108_1.Method02261())
				{
					if (number629 != number2390)
					{
						matrix4x4_1 = monoBehaviour416_21.matrix4x4_2 * Method00902().localToWorldMatrix;
						number629 = number2390;
					}
					class108_1.Method02258(matrix4x4_1, monoBehaviour416_21.flag598);
					flag417 = false;
					flag78 = false;
					return true;
				}
				flag78 = false;
				return result;
			}
			if (class108_1.Method02261())
			{
				if (flag412)
				{
					class108_1.Method00040();
				}
				flag417 = false;
				flag78 = false;
				return true;
			}
		}
		else if (flag417 && class108_1.Method02261())
		{
			if (number629 != number2390)
			{
				matrix4x4_1 = monoBehaviour416_21.matrix4x4_2 * Method00902().localToWorldMatrix;
				number629 = number2390;
			}
			class108_1.Method02258(matrix4x4_1, monoBehaviour416_21.flag598);
			flag417 = false;
			flag78 = false;
			return true;
		}
		flag417 = false;
		flag78 = false;
		return false;
	}

	public virtual int Method02795()
	{
		return 2;
	}

	public bool Method05465()
	{
		return flag415 && flag414 && flag416 && number71 > 0.001f && Class147.Method01027(this);
	}

	public virtual void Method03093()
	{
		Vector3 localPosition = Method00902().localPosition;
		localPosition.z = Mathf.Round(localPosition.z);
		localPosition.x = Mathf.Round(localPosition.x);
		localPosition.y = Mathf.Round(localPosition.y);
		Method00902().localPosition = localPosition;
		Vector3 localScale = Method00902().localScale;
		Method00902().localScale = new Vector3(Mathf.Sign(localScale.x), Mathf.Sign(localScale.y), 1f);
	}

	public virtual int Method02796()
	{
		return 2;
	}

	protected override void Method00571()
	{
		if (monoBehaviour416_21 == null)
		{
			Method05479();
		}
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public static int Method05466(MonoBehaviour301 monoBehaviour301_43, MonoBehaviour301 monoBehaviour301_44)
	{
		if (monoBehaviour301_43.mDepth < monoBehaviour301_44.mDepth)
		{
			return -1;
		}
		if (monoBehaviour301_43.mDepth > monoBehaviour301_44.mDepth)
		{
			return 1;
		}
		Material material = monoBehaviour301_43.Method03877();
		Material material2 = monoBehaviour301_44.Method03877();
		if (material == material2)
		{
			return 0;
		}
		if (material == null)
		{
			return 1;
		}
		if (material2 == null)
		{
			return -1;
		}
		return (material.GetInstanceID() >= material2.GetInstanceID()) ? 1 : (-1);
	}

	public override float Method00911()
	{
		return mColor.a;
	}

	public void Method05467(Vector4 vector4_38)
	{
		if (vector4_6 != vector4_38)
		{
			vector4_6 = vector4_38;
			if (flag410)
			{
				Method05445();
			}
			Method00063();
		}
	}

	[SpecialName]
	public void Method05468(int number2391)
	{
		if (mDepth == number2391)
		{
			return;
		}
		if (monoBehaviour416_21 != null)
		{
			monoBehaviour416_21.Method07066(this);
		}
		mDepth = number2391;
		if (monoBehaviour416_21 != null)
		{
			monoBehaviour416_21.Method03077(this);
			if (!Application.isPlaying)
			{
				monoBehaviour416_21.Method07062();
				monoBehaviour416_21.Method07068();
			}
		}
		Method00902().localPosition = new Vector3(Method00902().localPosition.x, Method00902().localPosition.y, (float)mDepth * 761f);
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public static int Method05469(MonoBehaviour301 monoBehaviour301_45, MonoBehaviour301 monoBehaviour301_46)
	{
		int num = MonoBehaviour416.Method05757(monoBehaviour301_45.monoBehaviour416_21, monoBehaviour301_46.monoBehaviour416_21);
		return (num != 0) ? num : Method05466(monoBehaviour301_45, monoBehaviour301_46);
	}

	public Vector3 Method05470()
	{
		Vector3[] array = Method00914();
		return Vector3.Lerp(array[0], array[2], 0.5f);
	}

	protected override void OnDisable()
	{
		Method05452();
		base.OnDisable();
	}

	public Vector2 Method05471()
	{
		return Class155.Method03303(Method03629());
	}

	protected void Method05472(int number2392)
	{
		if (!flag414 || !flag416)
		{
			number71 = 0f;
		}
		else if (flag409)
		{
			number71 = ((!(Method00908() != null)) ? mColor.a : (Method00908().Method00913(number2392) * mColor.a));
		}
		else
		{
			number71 = mColor.a;
		}
	}

	public virtual Vector2 Method05473()
	{
		Vector3[] array = Method00914();
		return array[2] - array[0];
	}

	public float Method05474(int number2393)
	{
		MonoBehaviour028 monoBehaviour028_10 = Method00908();
		return (!(monoBehaviour028_10 != null)) ? mColor.a : (monoBehaviour028_10.Method00913(number2393) * mColor.a);
	}

	public virtual void Method03859(List<Vector3> listOfVector3_41, List<Vector2> listOfVector2_24, List<Color> listOfColor23)
	{
	}

	public virtual Texture Method02416()
	{
		Material material = Method03877();
		return (!(material != null)) ? null : material.mainTexture;
	}

	[SpecialName]
	public Vector3 Method05475()
	{
		Vector3[] array = Method00914();
		return Vector3.Lerp(array[1], array[8], 1265f);
	}

	public Vector4 Method05476()
	{
		return vector4_6;
	}

	public virtual void Method05477()
	{
		Vector3 localPosition = Method00902().localPosition;
		localPosition.z = Mathf.Round(localPosition.z);
		localPosition.x = Mathf.Round(localPosition.x);
		localPosition.y = Mathf.Round(localPosition.y);
		Method00902().localPosition = localPosition;
		Vector3 localScale = Method00902().localScale;
		Method00902().localScale = new Vector3(Mathf.Sign(localScale.x), Mathf.Sign(localScale.y), 1436f);
	}

	public void Method05478(Enum074 enum074_10)
	{
		if (mPivot != enum074_10)
		{
			mPivot = enum074_10;
			if (flag410)
			{
				Method05445();
			}
			Method00063();
		}
	}

	protected override void Method00919()
	{
		base.Method00919();
		Method05452();
		flag417 = true;
		nUpdate(Time.frameCount);
	}

	public MonoBehaviour416 Method05479()
	{
		if (flag83 && monoBehaviour416_21 == null && base.enabled && Class147.Method01027(Method00901()))
		{
			monoBehaviour416_21 = MonoBehaviour416.Method00589(Method00902(), true, Method00901().layer);
			if (monoBehaviour416_21 != null)
			{
				flag79 = false;
				monoBehaviour416_21.Method03077(this);
				Method05460();
				Method00917(true);
			}
		}
		return monoBehaviour416_21;
	}

	public override Vector3[] Method00915()
	{
		Vector2 vector = Method05471();
		float num = (0f - vector.x) * (float)mWidth;
		float num2 = (0f - vector.y) * (float)mHeight;
		float x = num + (float)mWidth;
		float y = num2 + (float)mHeight;
		Transform transform = Method00902();
		arrayOfVector3_13[0] = transform.TransformPoint(num, num2, 0f);
		arrayOfVector3_13[1] = transform.TransformPoint(num, y, 0f);
		arrayOfVector3_13[2] = transform.TransformPoint(x, y, 0f);
		arrayOfVector3_13[3] = transform.TransformPoint(x, num2, 0f);
		return arrayOfVector3_13;
	}

	public override float Method00913(int number2394)
	{
		if (number628 != number2394)
		{
			number628 = number2394;
			Method05472(number2394);
		}
		return number71;
	}
}
