using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Panel")]
public class MonoBehaviour416 : MonoBehaviour028
{
	[Attribute007]
	public enum Enum099
	{
		Automatic = 0,
		StartAt = 1,
		Explicit = 2
	}

	public delegate void Delegate093();

	public delegate void Delegate094(MonoBehaviour416 monoBehaviour416_30);

	public delegate Material Delegate095(MonoBehaviour301 monoBehaviour301_47, Material material37);

	public static List<MonoBehaviour416> listOfMonoBehaviour416_2 = new List<MonoBehaviour416>();

	public Delegate093 delegate093_1;

	public bool flag597 = true;

	public bool flag598;

	public bool flag599;

	public int number899;

	public bool flag600 = true;

	public bool flag601;

	public bool flag602;

	public bool flag603 = true;

	public Enum099 enum099_1;

	public int number900 = 3000;

	[NonSerialized]
	public List<MonoBehaviour301> listOfMonoBehaviour301_1 = new List<MonoBehaviour301>();

	[NonSerialized]
	public List<MonoBehaviour093> listOfMonoBehaviour093_1 = new List<MonoBehaviour093>();

	[NonSerialized]
	public Matrix4x4 matrix4x4_2 = Matrix4x4.identity;

	[NonSerialized]
	public Vector4 vector4_9 = new Vector4(0f, 0f, 1f, 1f);

	public Delegate094 delegate094_1;

	public Delegate095 delegate095_1;

	public MonoBehaviour093.Delegate031 delegate031_2;

	[SerializeField]
	[HideInInspector]
	private Texture2D mClipTexture;

	[HideInInspector]
	[SerializeField]
	private float mAlpha = 1f;

	[SerializeField]
	[HideInInspector]
	private MonoBehaviour093.Enum021 mClipping;

	[SerializeField]
	[HideInInspector]
	private Vector4 mClipRange = new Vector4(0f, 0f, 300f, 200f);

	[SerializeField]
	[HideInInspector]
	private Vector2 mClipSoftness = new Vector2(4f, 4f);

	[HideInInspector]
	[SerializeField]
	private int mDepth;

	[SerializeField]
	[HideInInspector]
	private int mSortingOrder;

	[HideInInspector]
	[SerializeField]
	private string mSortingLayerName;

	private bool flag604;

	private bool flag605;

	[SerializeField]
	private Vector2 mClipOffset = Vector2.zero;

	private int number901 = -1;

	private int number902;

	private int number903 = -1;

	private static float[] arrayOfNumber27 = new float[4];

	private Vector2 vector2_61 = Vector2.zero;

	private Vector2 vector2_62 = Vector2.zero;

	private bool flag606;

	private bool flag607;

	private bool flag608;

	public bool flag609;

	private MonoBehaviour416 monoBehaviour416_24;

	private static Vector3[] arrayOfVector3_16 = new Vector3[4];

	private static int number904 = -1;

	private int number905 = -1;

	[NonSerialized]
	private bool flag610;

	private MonoBehaviour093.Delegate030 delegate030_3;

	private bool flag611;

	public string TextProp74
	{
		get
		{
			return Method02417();
		}
		set
		{
			Method02406(value);
		}
	}

	public static int NumberProp137
	{
		get
		{
			return Method07052();
		}
	}

	public override bool FlagProp23
	{
		get
		{
			return Method00907();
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

	public int NumberProp138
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

	public int NumberProp139
	{
		get
		{
			return Method02438();
		}
		set
		{
			Method02432(value);
		}
	}

	public float NumberProp140
	{
		get
		{
			return Method03191();
		}
	}

	public float NumberProp141
	{
		get
		{
			return Method05116();
		}
	}

	public bool FlagProp179
	{
		get
		{
			return Method07073();
		}
	}

	public bool FlagProp180
	{
		get
		{
			return Method07036();
		}
	}

	public Vector3 Vector3Prop24
	{
		get
		{
			return Method07033();
		}
	}

	public MonoBehaviour093.Enum021 Enum021Prop1
	{
		get
		{
			return Method07042();
		}
		set
		{
			Method07061(value);
		}
	}

	public MonoBehaviour416 MonoBehaviour416Prop5
	{
		get
		{
			return Method07053();
		}
	}

	public int NumberProp142
	{
		get
		{
			return Method07056();
		}
	}

	public bool FlagProp181
	{
		get
		{
			return Method07050();
		}
	}

	public bool FlagProp182
	{
		get
		{
			return Method07039();
		}
	}

	[Obsolete("Use 'hasClipping' or 'hasCumulativeClipping' instead")]
	public bool FlagProp183
	{
		get
		{
			return Method07035();
		}
	}

	public Vector2 Vector2Prop20
	{
		get
		{
			return Method07075();
		}
		set
		{
			Method07071(value);
		}
	}

	public Texture2D TextureProp5
	{
		get
		{
			return Method07059();
		}
		set
		{
			Method07048(value);
		}
	}

	[Obsolete("Use 'finalClipRegion' or 'baseClipRegion' instead")]
	public Vector4 Vector4Prop6
	{
		get
		{
			return Method07065();
		}
		set
		{
			Method07070(value);
		}
	}

	public Vector4 Vector4Prop7
	{
		get
		{
			return Method07051();
		}
		set
		{
			Method07060(value);
		}
	}

	public Vector4 Vector4Prop8
	{
		get
		{
			return Method07069();
		}
	}

	public Vector2 Vector2Prop21
	{
		get
		{
			return Method07076();
		}
		set
		{
			Method07034(value);
		}
	}

	public override Vector3[] ArrayOfVector3Prop1
	{
		get
		{
			return Method00914();
		}
	}

	public override Vector3[] ArrayOfVector3Prop2
	{
		get
		{
			return Method00915();
		}
	}

	public Vector2 Method07032()
	{
		MonoBehaviour242 monoBehaviour242_17 = Method00909();
		Vector2 result = Class147.Method03107();
		if (monoBehaviour242_17 != null)
		{
			result *= monoBehaviour242_17.Method04650(Mathf.RoundToInt(result.y));
		}
		return result;
	}

	public Vector3 Method07033()
	{
		if (Method00903() != null && camera6.orthographic)
		{
			Vector2 vector = Method07032();
			float num = ((!(Method00909() != null)) ? 1f : Method00909().Method04652());
			float num2 = num / vector.y / camera6.orthographicSize;
			bool flag = flag606;
			bool flag2 = flag606;
			if ((Mathf.RoundToInt(vector.x) & 1) == 1)
			{
				flag = !flag;
			}
			if ((Mathf.RoundToInt(vector.y) & 1) == 1)
			{
				flag2 = !flag2;
			}
			return new Vector3((!flag) ? 0f : (0f - num2), (!flag2) ? 0f : num2);
		}
		return Vector3.zero;
	}

	public override bool Method00907()
	{
		return mClipping != MonoBehaviour093.Enum021.None;
	}

	public override void Method00929()
	{
		base.Method00929();
		Method07067();
	}

	public void Method07034(Vector2 vector2_211)
	{
		if (mClipSoftness != vector2_211)
		{
			mClipSoftness = vector2_211;
		}
	}

	public bool Method07035()
	{
		return Method07039();
	}

	public bool Method05722(MonoBehaviour301 monoBehaviour301_48)
	{
		MonoBehaviour416 monoBehaviour416_54 = this;
		Vector3[] array = null;
		while (monoBehaviour416_54 != null)
		{
			if ((monoBehaviour416_54.mClipping == MonoBehaviour093.Enum021.None || monoBehaviour416_54.mClipping == MonoBehaviour093.Enum021.ConstrainButDontClip) && !monoBehaviour301_48.flag411)
			{
				monoBehaviour416_54 = monoBehaviour416_54.monoBehaviour416_24;
				continue;
			}
			if (array == null)
			{
				array = monoBehaviour301_48.Method00915();
			}
			if (!monoBehaviour416_54.Method05722(array[0], array[1], array[2], array[3]))
			{
				return false;
			}
			monoBehaviour416_54 = monoBehaviour416_54.monoBehaviour416_24;
		}
		return true;
	}

	public override Vector3[] Method00915()
	{
		if (mClipping != MonoBehaviour093.Enum021.None)
		{
			float num = mClipOffset.x + mClipRange.x - 0.5f * mClipRange.z;
			float num2 = mClipOffset.y + mClipRange.y - 0.5f * mClipRange.w;
			float x = num + mClipRange.z;
			float y = num2 + mClipRange.w;
			Transform transform = Method00902();
			arrayOfVector3_16[0] = transform.TransformPoint(num, num2, 0f);
			arrayOfVector3_16[1] = transform.TransformPoint(num, y, 0f);
			arrayOfVector3_16[2] = transform.TransformPoint(x, y, 0f);
			arrayOfVector3_16[3] = transform.TransformPoint(x, num2, 0f);
		}
		else
		{
			if (Method00903() != null)
			{
				return camera6.Method03103(Method00916());
			}
			Vector2 vector = Method07045();
			float num3 = -0.5f * vector.x;
			float num4 = -0.5f * vector.y;
			float x2 = num3 + vector.x;
			float y2 = num4 + vector.y;
			arrayOfVector3_16[0] = new Vector3(num3, num4);
			arrayOfVector3_16[1] = new Vector3(num3, y2);
			arrayOfVector3_16[2] = new Vector3(x2, y2);
			arrayOfVector3_16[3] = new Vector3(x2, num4);
			if (flag602 && (camera6 == null || camera6.transform.parent != Method00902()))
			{
				Vector3 position = Method00902().position;
				for (int i = 0; i < 4; i++)
				{
					arrayOfVector3_16[i] += position;
				}
			}
		}
		return arrayOfVector3_16;
	}

	public bool Method07036()
	{
		return Method00903() != null && camera6.orthographic;
	}

	public bool Method07037(Transform transform249, bool flag1389)
	{
		Bounds bounds58 = Class155.Method03297(Method00902(), transform249);
		return Method07037(transform249, ref bounds58, flag1389);
	}

	private void Method07038()
	{
		if (flag76 && !flag77 && Application.isPlaying)
		{
			return;
		}
		Class078.Method01810("UIPanel.UpdateSelf");
		flag77 = false;
		flag610 = Method00902().hasChanged;
		Method07044();
		Method07040();
		Class078.Method01810("1");
		if (flag604)
		{
			Class078.Method01810("1");
			flag604 = false;
			Method07055();
			Class078.Method01811();
		}
		else
		{
			Class078.Method01810("2");
			bool flag1578 = camera6 == null || camera6.useOcclusionCulling;
			int num = 0;
			while (num < listOfMonoBehaviour093_1.Count)
			{
				MonoBehaviour093 monoBehaviour093_12 = listOfMonoBehaviour093_1[num];
				if (monoBehaviour093_12.flag162 && !Method07057(monoBehaviour093_12, flag1578))
				{
					MonoBehaviour093.Method01179(monoBehaviour093_12);
					listOfMonoBehaviour093_1.RemoveAt(num);
				}
				else
				{
					num++;
				}
			}
			Class078.Method01811();
		}
		Class078.Method01811();
		Class078.Method01810("2");
		if (flag608)
		{
			Class078.Method01810("1");
			flag608 = false;
			MonoBehaviour095 component = GetComponent<MonoBehaviour095>();
			if (component != null)
			{
				component.Method02459();
			}
		}
		Class078.Method01811();
		Class078.Method01810("3");
		if (flag610)
		{
			flag610 = false;
			transform12.hasChanged = false;
		}
		Class078.Method01811();
		Class078.Method01811();
	}

	public override void Method00927(float number2954, float number2955, float number2957, float number2956)
	{
		int num = Mathf.FloorToInt(number2957 + 0.5f);
		int num2 = Mathf.FloorToInt(number2956 + 0.5f);
		num = num >> 1 << 1;
		num2 = num2 >> 1 << 1;
		Transform transform = Method00902();
		Vector3 localPosition = transform.localPosition;
		localPosition.x = Mathf.Floor(number2954 + 0.5f);
		localPosition.y = Mathf.Floor(number2955 + 0.5f);
		if (num < 2)
		{
			num = 2;
		}
		if (num2 < 2)
		{
			num2 = 2;
		}
		Method07060(new Vector4(localPosition.x, localPosition.y, num, num2));
		if (Method00910())
		{
			transform = transform.parent;
			if ((bool)anchorPoint1.target)
			{
				anchorPoint1.Method00893(transform, number2954);
			}
			if ((bool)anchorPoint2.target)
			{
				anchorPoint2.Method00893(transform, number2954 + number2957);
			}
			if ((bool)anchorPoint3.target)
			{
				anchorPoint3.Method00897(transform, number2955);
			}
			if ((bool)anchorPoint4.target)
			{
				anchorPoint4.Method00897(transform, number2955 + number2956);
			}
		}
	}

	protected override void OnEnable()
	{
		flag604 = true;
		number902 = -1;
		number901 = -1;
		Method00752();
		base.OnEnable();
		number901 = -1;
	}

	public void Method02432(int number2958)
	{
		if (mSortingOrder != number2958)
		{
			mSortingOrder = number2958;
			Method07074(listOfMonoBehaviour416_2.IndexOf(this));
		}
	}

	public override float Method00911()
	{
		return mAlpha;
	}

	public bool Method07039()
	{
		return Method07056() != 0;
	}

	private void Method07040()
	{
		Class078.Method01810("UIPanel.UpdateWidgets");
		bool flag = false;
		bool flag2 = false;
		bool flag3 = Method07039();
		Class078.Method01810("1");
		if (!flag600)
		{
			for (int i = 0; i < MonoBehaviour095.class103_6.number207; i++)
			{
				MonoBehaviour095 monoBehaviour095_17 = MonoBehaviour095.class103_6.Method02237(i);
				if (monoBehaviour095_17.Method02475() == this && monoBehaviour095_17.Method02451())
				{
					flag2 = true;
				}
			}
		}
		Class078.Method01811();
		Class078.Method01810("2");
		if (flag611 != flag2)
		{
			flag611 = flag2;
			flag605 = true;
		}
		Class078.Method01811();
		Class078.Method01810("3");
		int frameCount = Time.frameCount;
		int j = 0;
		for (int count = listOfMonoBehaviour301_1.Count; j < count; j++)
		{
			MonoBehaviour301 monoBehaviour301_61 = listOfMonoBehaviour301_1[j];
			if (!(monoBehaviour301_61.monoBehaviour416_21 == this) || !monoBehaviour301_61.enabled || (monoBehaviour301_61.flag76 && !monoBehaviour301_61.flag77 && Application.isPlaying))
			{
				continue;
			}
			if (Application.isPlaying)
			{
				monoBehaviour301_61.flag77 = false;
			}
			if (monoBehaviour301_61.Method05443(frameCount) || flag605 || (flag610 && !flag601))
			{
				bool flag1579 = flag2 || monoBehaviour301_61.Method05474(frameCount) > 0.001f;
				monoBehaviour301_61.Method05459(flag1579, flag2 || flag601 || (!flag3 && !monoBehaviour301_61.flag411) || Method05722(monoBehaviour301_61));
			}
			if (!monoBehaviour301_61.Method02436(frameCount))
			{
				continue;
			}
			flag = true;
			if (!flag604)
			{
				if (monoBehaviour301_61.monoBehaviour093_1 != null)
				{
					monoBehaviour301_61.monoBehaviour093_1.flag162 = true;
				}
				else
				{
					Method07043(monoBehaviour301_61);
				}
			}
		}
		Class078.Method01811();
		Class078.Method01810("4");
		if (flag && delegate093_1 != null)
		{
			delegate093_1();
		}
		flag605 = false;
		Class078.Method01811();
		Class078.Method01811();
	}

	public void Method02406(string text1776)
	{
		if (mSortingLayerName != text1776)
		{
			mSortingLayerName = text1776;
			Method07074(listOfMonoBehaviour416_2.IndexOf(this));
		}
	}

	public static MonoBehaviour416 Method00589(Transform transform250, bool flag1390)
	{
		return Method00589(transform250, flag1390, -1);
	}

	[SpecialName]
	public void Method07041(int number2959)
	{
		if (mSortingOrder != number2959)
		{
			mSortingOrder = number2959;
			Method07074(listOfMonoBehaviour416_2.IndexOf(this));
		}
	}

	public MonoBehaviour093.Enum021 Method07042()
	{
		return mClipping;
	}

	public void Method03065()
	{
		int i = 0;
		for (int count = listOfMonoBehaviour093_1.Count; i < count; i++)
		{
			listOfMonoBehaviour093_1[i].flag162 = true;
		}
		Method00917(true);
	}

	public static int Method05757(MonoBehaviour416 monoBehaviour416_31, MonoBehaviour416 monoBehaviour416_32)
	{
		if (monoBehaviour416_31 != monoBehaviour416_32 && monoBehaviour416_31 != null && monoBehaviour416_32 != null)
		{
			if (monoBehaviour416_31.mDepth < monoBehaviour416_32.mDepth)
			{
				return -1;
			}
			if (monoBehaviour416_31.mDepth > monoBehaviour416_32.mDepth)
			{
				return 1;
			}
			return (monoBehaviour416_31.GetInstanceID() >= monoBehaviour416_32.GetInstanceID()) ? 1 : (-1);
		}
		return 0;
	}

	public MonoBehaviour093 Method07043(MonoBehaviour301 monoBehaviour301_49)
	{
		Material material = monoBehaviour301_49.Method03877();
		Texture texture = monoBehaviour301_49.Method02416();
		Shader shader = monoBehaviour301_49.Method02424();
		int num = monoBehaviour301_49.Method05463();
		for (int i = 0; i < listOfMonoBehaviour093_1.Count; i++)
		{
			MonoBehaviour093 monoBehaviour093_13 = listOfMonoBehaviour093_1[i];
			int num2 = ((i != 0) ? (listOfMonoBehaviour093_1[i - 1].number245 + 1) : int.MinValue);
			int num3 = ((i + 1 != listOfMonoBehaviour093_1.Count) ? (listOfMonoBehaviour093_1[i + 1].number244 - 1) : int.MaxValue);
			if (num2 > num || num3 < num)
			{
				continue;
			}
			if (monoBehaviour093_13.Method02431() == material && monoBehaviour093_13.Method02424() == shader && monoBehaviour093_13.Method02416() == texture)
			{
				if (monoBehaviour301_49.Method05465())
				{
					monoBehaviour301_49.monoBehaviour093_1 = monoBehaviour093_13;
					if (monoBehaviour301_49.Method02261())
					{
						monoBehaviour093_13.flag162 = true;
					}
					return monoBehaviour093_13;
				}
			}
			else
			{
				flag604 = true;
			}
			return null;
		}
		flag604 = true;
		return null;
	}

	private void Method07044()
	{
		Class078.Method01810("UIPanel.UpdateTransformMatrix");
		int frameCount = Time.frameCount;
		if (flag610 || number901 != frameCount)
		{
			number901 = frameCount + 120;
			matrix4x4_2 = Method00902().worldToLocalMatrix;
			Vector2 vector = Method07045() * 0.5f;
			float num = mClipOffset.x + mClipRange.x;
			float num2 = mClipOffset.y + mClipRange.y;
			vector2_61.x = num - vector.x;
			vector2_61.y = num2 - vector.y;
			vector2_62.x = num + vector.x;
			vector2_62.y = num2 + vector.y;
		}
		Class078.Method01811();
	}

	public override float Method00913(int number2960)
	{
		if (number902 != number2960)
		{
			number902 = number2960;
			MonoBehaviour028 monoBehaviour028_13 = Method00908();
			number71 = ((!(Method00908() != null)) ? mAlpha : (monoBehaviour028_13.Method00913(number2960) * mAlpha));
		}
		return number71;
	}

	public void Method05455(int number2961)
	{
		if (mDepth != number2961)
		{
			mDepth = number2961;
			listOfMonoBehaviour416_2.Sort(Method05757);
		}
	}

	public float Method03191()
	{
		return Method07045().x;
	}

	public virtual Vector3 Method02994(Vector2 vector2_213, Vector2 vector2_212)
	{
		Vector4 vector = Method07069();
		float num = vector.z * 0.5f;
		float num2 = vector.w * 0.5f;
		Vector2 vector2_291 = new Vector2(vector2_213.x, vector2_213.y);
		Vector2 vector2_292 = new Vector2(vector2_212.x, vector2_212.y);
		Vector2 vector2_293 = new Vector2(vector.x - num, vector.y - num2);
		Vector2 vector2_294 = new Vector2(vector.x + num, vector.y + num2);
		if (flag603 && Method07042() == MonoBehaviour093.Enum021.SoftClip)
		{
			vector2_293.x += mClipSoftness.x;
			vector2_293.y += mClipSoftness.y;
			vector2_294.x -= mClipSoftness.x;
			vector2_294.y -= mClipSoftness.y;
		}
		return Class155.Method03295(vector2_291, vector2_292, vector2_293, vector2_294);
	}

	public Vector2 Method07045()
	{
		if (mClipping != MonoBehaviour093.Enum021.None)
		{
			return new Vector2(mClipRange.z, mClipRange.w);
		}
		return Class147.Method03107();
	}

	public virtual void Method07046(bool flag1391)
	{
		number902 = -1;
		base.Method00917(flag1391);
	}

	[SpecialName]
	public void Method07047(Vector2 vector2_214)
	{
		if (Mathf.Abs(mClipOffset.x - vector2_214.x) > 1393f || Mathf.Abs(mClipOffset.y - vector2_214.y) > 596f)
		{
			mClipOffset = vector2_214;
			Method07058();
			if (delegate094_1 != null)
			{
				delegate094_1(this);
			}
		}
	}

	public override void Method00912(float number2962)
	{
		float num = Mathf.Clamp01(number2962);
		if (mAlpha != num)
		{
			bool flag = mAlpha > 0.001f;
			number902 = -1;
			flag605 = true;
			mAlpha = num;
			int i = 0;
			for (int count = listOfMonoBehaviour093_1.Count; i < count; i++)
			{
				listOfMonoBehaviour093_1[i].flag162 = true;
			}
			Method00917(!flag && mAlpha > 0.001f);
		}
	}

	public void Method03077(MonoBehaviour301 monoBehaviour301_50)
	{
		flag608 = true;
		if (listOfMonoBehaviour301_1.Count == 0)
		{
			listOfMonoBehaviour301_1.Add(monoBehaviour301_50);
		}
		else if (flag607)
		{
			listOfMonoBehaviour301_1.Add(monoBehaviour301_50);
			Method07062();
		}
		else if (MonoBehaviour301.Method05466(monoBehaviour301_50, listOfMonoBehaviour301_1[0]) == -1)
		{
			listOfMonoBehaviour301_1.Insert(0, monoBehaviour301_50);
		}
		else
		{
			int num = listOfMonoBehaviour301_1.Count;
			while (num > 0)
			{
				if (MonoBehaviour301.Method05466(monoBehaviour301_50, listOfMonoBehaviour301_1[--num]) == -1)
				{
					continue;
				}
				listOfMonoBehaviour301_1.Insert(num + 1, monoBehaviour301_50);
				break;
			}
		}
		Method07043(monoBehaviour301_50);
	}

	public void Method07048(Texture2D texture30)
	{
		if (mClipTexture != texture30)
		{
			mClipTexture = texture30;
		}
	}

	public bool Method07049(MonoBehaviour301 monoBehaviour301_51)
	{
		if (monoBehaviour301_51 == null)
		{
			return false;
		}
		MonoBehaviour416 monoBehaviour416_55 = monoBehaviour301_51.monoBehaviour416_21;
		if (monoBehaviour416_55 == null)
		{
			return false;
		}
		MonoBehaviour416 monoBehaviour416_56 = this;
		while (monoBehaviour416_56 != null)
		{
			if (monoBehaviour416_56 == monoBehaviour416_55)
			{
				return true;
			}
			if (!monoBehaviour416_56.Method07039())
			{
				return false;
			}
			monoBehaviour416_56 = monoBehaviour416_56.monoBehaviour416_24;
		}
		return false;
	}

	public bool Method07050()
	{
		return mClipping == MonoBehaviour093.Enum021.SoftClip || mClipping == MonoBehaviour093.Enum021.TextureMask;
	}

	public Vector4 Method07051()
	{
		return mClipRange;
	}

	public static int Method07052()
	{
		int num = int.MinValue;
		int i = 0;
		for (int count = listOfMonoBehaviour416_2.Count; i < count; i++)
		{
			num = Mathf.Max(num, listOfMonoBehaviour416_2[i].Method05463());
		}
		return (num != int.MinValue) ? (num + 1) : 0;
	}

	public MonoBehaviour416 Method07053()
	{
		return monoBehaviour416_24;
	}

	public virtual float Method07054(int number2963)
	{
		if (number902 != number2963)
		{
			number902 = number2963;
			MonoBehaviour028 monoBehaviour028_14 = Method00908();
			number71 = ((!(Method00908() != null)) ? mAlpha : (monoBehaviour028_14.Method00913(number2963) * mAlpha));
		}
		return number71;
	}

	protected override void Awake()
	{
		base.Awake();
		flag606 = Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.XBOX360 || Application.platform == (RuntimePlatform)(-1) || Application.platform == RuntimePlatform.WindowsEditor;
		if (flag606 && SystemInfo.graphicsDeviceVersion.Contains("Direct3D"))
		{
			flag606 = SystemInfo.graphicsShaderLevel < 40;
		}
	}

	public bool Method05722(Vector3 vector3_438, Vector3 vector3_440, Vector3 vector3_437, Vector3 vector3_439)
	{
		Method07044();
		vector3_438 = matrix4x4_2.MultiplyPoint3x4(vector3_438);
		vector3_440 = matrix4x4_2.MultiplyPoint3x4(vector3_440);
		vector3_437 = matrix4x4_2.MultiplyPoint3x4(vector3_437);
		vector3_439 = matrix4x4_2.MultiplyPoint3x4(vector3_439);
		arrayOfNumber27[0] = vector3_438.x;
		arrayOfNumber27[1] = vector3_440.x;
		arrayOfNumber27[2] = vector3_437.x;
		arrayOfNumber27[3] = vector3_439.x;
		float num = Mathf.Min(arrayOfNumber27);
		float num2 = Mathf.Max(arrayOfNumber27);
		arrayOfNumber27[0] = vector3_438.y;
		arrayOfNumber27[1] = vector3_440.y;
		arrayOfNumber27[2] = vector3_437.y;
		arrayOfNumber27[3] = vector3_439.y;
		float num3 = Mathf.Min(arrayOfNumber27);
		float num4 = Mathf.Max(arrayOfNumber27);
		if (num2 < vector2_61.x)
		{
			return false;
		}
		if (num4 < vector2_61.y)
		{
			return false;
		}
		if (num > vector2_62.x)
		{
			return false;
		}
		if (num3 > vector2_62.y)
		{
			return false;
		}
		return true;
	}

	public int Method05463()
	{
		return mDepth;
	}

	public override void nLateUpdate(int number2964)
	{
		if (!flag84 || (flag76 && !flag77 && Application.isPlaying) || number905 > number2964 || number904 == number2964)
		{
			return;
		}
		number904 = number2964;
		number905 = number904 + number899;
		Class078.Method01810("1");
		int i = 0;
		for (int count = listOfMonoBehaviour416_2.Count; i < count; i++)
		{
			listOfMonoBehaviour416_2[i].Method07038();
		}
		Class078.Method01811();
		int num = 3000;
		Class078.Method01810("2");
		int j = 0;
		for (int count2 = listOfMonoBehaviour416_2.Count; j < count2; j++)
		{
			MonoBehaviour416 monoBehaviour416_57 = listOfMonoBehaviour416_2[j];
			if (monoBehaviour416_57.enum099_1 == Enum099.Automatic)
			{
				Class078.Method01810("1");
				monoBehaviour416_57.number900 = num;
				monoBehaviour416_57.Method07074(j);
				num += monoBehaviour416_57.listOfMonoBehaviour093_1.Count;
				Class078.Method01811();
			}
			else if (monoBehaviour416_57.enum099_1 == Enum099.StartAt)
			{
				Class078.Method01810("2");
				monoBehaviour416_57.Method07074(j);
				if (monoBehaviour416_57.listOfMonoBehaviour093_1.Count != 0)
				{
					num = Mathf.Max(num, monoBehaviour416_57.number900 + monoBehaviour416_57.listOfMonoBehaviour093_1.Count);
				}
				Class078.Method01811();
			}
			else
			{
				Class078.Method01810("3");
				monoBehaviour416_57.Method07074(j);
				if (monoBehaviour416_57.listOfMonoBehaviour093_1.Count != 0)
				{
					num = Mathf.Max(num, monoBehaviour416_57.number900 + 1);
				}
				Class078.Method01811();
			}
		}
		Class078.Method01811();
	}

	private void Method07055()
	{
		for (int i = 0; i < listOfMonoBehaviour093_1.Count; i++)
		{
			MonoBehaviour093.Method01179(listOfMonoBehaviour093_1[i]);
		}
		listOfMonoBehaviour093_1.Clear();
		Material material = null;
		Texture texture = null;
		Shader shader = null;
		MonoBehaviour093 monoBehaviour093_14 = null;
		int num = 0;
		bool flag1580 = camera6 == null || camera6.useOcclusionCulling;
		if (flag607)
		{
			Method07062();
		}
		for (int j = 0; j < listOfMonoBehaviour301_1.Count; j++)
		{
			MonoBehaviour301 monoBehaviour301_62 = listOfMonoBehaviour301_1[j];
			if (monoBehaviour301_62.Method05465() && monoBehaviour301_62.Method02261())
			{
				Material material2 = monoBehaviour301_62.Method03877();
				if (delegate095_1 != null)
				{
					material2 = delegate095_1(monoBehaviour301_62, material2);
				}
				Texture texture2 = monoBehaviour301_62.Method02416();
				Shader shader2 = monoBehaviour301_62.Method02424();
				if (material != material2 || texture != texture2 || shader != shader2)
				{
					if (monoBehaviour093_14 != null && monoBehaviour093_14.listOfVector3_3.Count != 0)
					{
						listOfMonoBehaviour093_1.Add(monoBehaviour093_14);
						monoBehaviour093_14.Method02436(num, flag1580);
						monoBehaviour093_14.delegate030_1 = delegate030_3;
						delegate030_3 = null;
						num = 0;
						monoBehaviour093_14 = null;
					}
					material = material2;
					texture = texture2;
					shader = shader2;
				}
				if (!(material != null) && !(shader != null) && !(texture != null))
				{
					continue;
				}
				if (monoBehaviour093_14 == null)
				{
					if (true)
					{
						monoBehaviour093_14 = MonoBehaviour093.Method01655(this, material, texture, shader);
						monoBehaviour093_14.number244 = monoBehaviour301_62.Method05463();
						monoBehaviour093_14.number245 = monoBehaviour093_14.number244;
						monoBehaviour093_14.monoBehaviour416_11 = this;
						monoBehaviour093_14.delegate031_1 = delegate031_2;
					}
				}
				else
				{
					int num2 = monoBehaviour301_62.Method05463();
					if (num2 < monoBehaviour093_14.number244)
					{
						monoBehaviour093_14.number244 = num2;
					}
					if (num2 > monoBehaviour093_14.number245)
					{
						monoBehaviour093_14.number245 = num2;
					}
				}
				monoBehaviour301_62.monoBehaviour093_1 = monoBehaviour093_14;
				if (!(monoBehaviour093_14 != null))
				{
					continue;
				}
				num++;
				if (flag598)
				{
					monoBehaviour301_62.Method02257(monoBehaviour093_14.listOfVector3_3, monoBehaviour093_14.listOfVector2_3, monoBehaviour093_14.listOfColor2, monoBehaviour093_14.listOfVector3_4, monoBehaviour093_14.listOfVector4_1, (!flag599) ? null : monoBehaviour093_14.listOfVector4_2);
				}
				else
				{
					monoBehaviour301_62.Method02257(monoBehaviour093_14.listOfVector3_3, monoBehaviour093_14.listOfVector2_3, monoBehaviour093_14.listOfColor2, null, null, (!flag599) ? null : monoBehaviour093_14.listOfVector4_2);
				}
				if (monoBehaviour301_62.delegate030_2 != null)
				{
					if (delegate030_3 == null)
					{
						delegate030_3 = monoBehaviour301_62.delegate030_2;
					}
					else
					{
						delegate030_3 = (MonoBehaviour093.Delegate030)Delegate.Combine(delegate030_3, monoBehaviour301_62.delegate030_2);
					}
				}
			}
			else
			{
				monoBehaviour301_62.monoBehaviour093_1 = null;
			}
		}
		if (monoBehaviour093_14 != null && monoBehaviour093_14.listOfVector3_3.Count != 0)
		{
			listOfMonoBehaviour093_1.Add(monoBehaviour093_14);
			monoBehaviour093_14.Method02436(num, flag1580);
			monoBehaviour093_14.delegate030_1 = delegate030_3;
			delegate030_3 = null;
		}
	}

	public int Method07056()
	{
		int num = 0;
		MonoBehaviour416 monoBehaviour416_58 = this;
		while (monoBehaviour416_58 != null)
		{
			if (monoBehaviour416_58.mClipping == MonoBehaviour093.Enum021.SoftClip || monoBehaviour416_58.mClipping == MonoBehaviour093.Enum021.TextureMask)
			{
				num++;
			}
			monoBehaviour416_58 = monoBehaviour416_58.monoBehaviour416_24;
		}
		return num;
	}

	public bool Method07057(MonoBehaviour093 monoBehaviour093_4)
	{
		bool flag1581 = camera6 == null || camera6.useOcclusionCulling;
		return Method07057(monoBehaviour093_4, flag1581);
	}

	protected override void Method00922()
	{
		if (mClipping == MonoBehaviour093.Enum021.None)
		{
			return;
		}
		Transform transform = Method00902();
		Transform parent = transform.parent;
		Vector2 vector = Method07045();
		Vector2 vector2 = transform.localPosition;
		float num;
		float num2;
		float num3;
		float num4;
		if (anchorPoint1.target == anchorPoint3.target && anchorPoint1.target == anchorPoint2.target && anchorPoint1.target == anchorPoint4.target)
		{
			Vector3[] array = anchorPoint1.Method00898(parent);
			if (array != null)
			{
				num = Class155.Method03279(array[0].x, array[2].x, anchorPoint1.relative) + (float)anchorPoint1.absolute;
				num2 = Class155.Method03279(array[0].x, array[2].x, anchorPoint2.relative) + (float)anchorPoint2.absolute;
				num3 = Class155.Method03279(array[3].y, array[1].y, anchorPoint3.relative) + (float)anchorPoint3.absolute;
				num4 = Class155.Method03279(array[3].y, array[1].y, anchorPoint4.relative) + (float)anchorPoint4.absolute;
			}
			else
			{
				Vector2 vector3 = Method00918(anchorPoint1, parent);
				num = vector3.x + (float)anchorPoint1.absolute;
				num3 = vector3.y + (float)anchorPoint3.absolute;
				num2 = vector3.x + (float)anchorPoint2.absolute;
				num4 = vector3.y + (float)anchorPoint4.absolute;
			}
		}
		else
		{
			if ((bool)anchorPoint1.target)
			{
				Vector3[] array2 = anchorPoint1.Method00898(parent);
				num = ((array2 == null) ? (Method00918(anchorPoint1, parent).x + (float)anchorPoint1.absolute) : (Class155.Method03279(array2[0].x, array2[2].x, anchorPoint1.relative) + (float)anchorPoint1.absolute));
			}
			else
			{
				num = mClipRange.x - 0.5f * vector.x;
			}
			if ((bool)anchorPoint2.target)
			{
				Vector3[] array3 = anchorPoint2.Method00898(parent);
				num2 = ((array3 == null) ? (Method00918(anchorPoint2, parent).x + (float)anchorPoint2.absolute) : (Class155.Method03279(array3[0].x, array3[2].x, anchorPoint2.relative) + (float)anchorPoint2.absolute));
			}
			else
			{
				num2 = mClipRange.x + 0.5f * vector.x;
			}
			if ((bool)anchorPoint3.target)
			{
				Vector3[] array4 = anchorPoint3.Method00898(parent);
				num3 = ((array4 == null) ? (Method00918(anchorPoint3, parent).y + (float)anchorPoint3.absolute) : (Class155.Method03279(array4[3].y, array4[1].y, anchorPoint3.relative) + (float)anchorPoint3.absolute));
			}
			else
			{
				num3 = mClipRange.y - 0.5f * vector.y;
			}
			if ((bool)anchorPoint4.target)
			{
				Vector3[] array5 = anchorPoint4.Method00898(parent);
				num4 = ((array5 == null) ? (Method00918(anchorPoint4, parent).y + (float)anchorPoint4.absolute) : (Class155.Method03279(array5[3].y, array5[1].y, anchorPoint4.relative) + (float)anchorPoint4.absolute));
			}
			else
			{
				num4 = mClipRange.y + 0.5f * vector.y;
			}
		}
		num -= vector2.x + mClipOffset.x;
		num2 -= vector2.x + mClipOffset.x;
		num3 -= vector2.y + mClipOffset.y;
		num4 -= vector2.y + mClipOffset.y;
		float x = Mathf.Lerp(num, num2, 0.5f);
		float y = Mathf.Lerp(num3, num4, 0.5f);
		float num5 = num2 - num;
		float num6 = num4 - num3;
		float num7 = Mathf.Max(2f, mClipSoftness.x);
		float num8 = Mathf.Max(2f, mClipSoftness.y);
		if (num5 < num7)
		{
			num5 = num7;
		}
		if (num6 < num8)
		{
			num6 = num8;
		}
		Method07060(new Vector4(x, y, num5, num6));
	}

	private void Method07058()
	{
		flag605 = true;
		number901 = -1;
		int i = 0;
		for (int count = listOfMonoBehaviour416_2.Count; i < count; i++)
		{
			MonoBehaviour416 monoBehaviour416_59 = listOfMonoBehaviour416_2[i];
			if (monoBehaviour416_59 != this && monoBehaviour416_59.Method07053() == this)
			{
				monoBehaviour416_59.Method07058();
			}
		}
	}

	public Texture2D Method07059()
	{
		return mClipTexture;
	}

	public override Vector3[] Method00898(Transform transform251)
	{
		if (mClipping != MonoBehaviour093.Enum021.None)
		{
			float num = mClipOffset.x + mClipRange.x - 0.5f * mClipRange.z;
			float num2 = mClipOffset.y + mClipRange.y - 0.5f * mClipRange.w;
			float num3 = num + mClipRange.z;
			float num4 = num2 + mClipRange.w;
			float x = (num + num3) * 0.5f;
			float y = (num2 + num4) * 0.5f;
			Transform transform = Method00902();
			MonoBehaviour028.arrayOfVector3_1[0] = transform.TransformPoint(num, y, 0f);
			MonoBehaviour028.arrayOfVector3_1[1] = transform.TransformPoint(x, num4, 0f);
			MonoBehaviour028.arrayOfVector3_1[2] = transform.TransformPoint(num3, y, 0f);
			MonoBehaviour028.arrayOfVector3_1[3] = transform.TransformPoint(x, num2, 0f);
			if (transform251 != null)
			{
				for (int i = 0; i < 4; i++)
				{
					MonoBehaviour028.arrayOfVector3_1[i] = transform251.InverseTransformPoint(MonoBehaviour028.arrayOfVector3_1[i]);
				}
			}
			return MonoBehaviour028.arrayOfVector3_1;
		}
		if (Method00903() != null && flag602)
		{
			Vector3[] array = camera6.Method00898(Method00916());
			Vector3 position = Method00902().position;
			for (int j = 0; j < 4; j++)
			{
				array[j] += position;
			}
			if (transform251 != null)
			{
				for (int k = 0; k < 4; k++)
				{
					array[k] = transform251.InverseTransformPoint(array[k]);
				}
			}
			return array;
		}
		return base.Method00898(transform251);
	}

	public bool Method05722(Vector3 vector3_441)
	{
		if (mAlpha < 0.001f)
		{
			return false;
		}
		if (mClipping == MonoBehaviour093.Enum021.None || mClipping == MonoBehaviour093.Enum021.ConstrainButDontClip)
		{
			return true;
		}
		Method07044();
		Vector3 vector = matrix4x4_2.MultiplyPoint3x4(vector3_441);
		if (vector.x < vector2_61.x)
		{
			return false;
		}
		if (vector.y < vector2_61.y)
		{
			return false;
		}
		if (vector.x > vector2_62.x)
		{
			return false;
		}
		if (vector.y > vector2_62.y)
		{
			return false;
		}
		return true;
	}

	public string Method02417()
	{
		return mSortingLayerName;
	}

	public void Method07060(Vector4 vector4_44)
	{
		if (Mathf.Abs(mClipRange.x - vector4_44.x) > 0.001f || Mathf.Abs(mClipRange.y - vector4_44.y) > 0.001f || Mathf.Abs(mClipRange.z - vector4_44.z) > 0.001f || Mathf.Abs(mClipRange.w - vector4_44.w) > 0.001f)
		{
			flag605 = true;
			mClipRange = vector4_44;
			number901 = -1;
			MonoBehaviour095 component = GetComponent<MonoBehaviour095>();
			if (component != null)
			{
				component.Method02462();
			}
			if (delegate094_1 != null)
			{
				delegate094_1(this);
			}
		}
	}

	public void Method07061(MonoBehaviour093.Enum021 enum021_1)
	{
		if (mClipping != enum021_1)
		{
			flag605 = true;
			mClipping = enum021_1;
			number901 = -1;
		}
	}

	protected override void OnDisable()
	{
		int i = 0;
		for (int count = listOfMonoBehaviour093_1.Count; i < count; i++)
		{
			MonoBehaviour093 monoBehaviour093_15 = listOfMonoBehaviour093_1[i];
			if (monoBehaviour093_15 != null)
			{
				MonoBehaviour093.Method01179(monoBehaviour093_15);
			}
		}
		listOfMonoBehaviour093_1.Clear();
		listOfMonoBehaviour416_2.Remove(this);
		number902 = -1;
		number901 = -1;
		if (listOfMonoBehaviour416_2.Count == 0)
		{
			MonoBehaviour093.Method02420();
			number904 = -1;
		}
		base.OnDisable();
	}

	public void Method07062()
	{
		flag607 = false;
		listOfMonoBehaviour301_1.Sort(MonoBehaviour301.Method05466);
	}

	[SpecialName]
	public bool Method07063()
	{
		return Method07039();
	}

	private void Method07064(int number2965)
	{
		Transform transform = Method00902();
		bool flag = Method07036();
		if (Method07042() != MonoBehaviour093.Enum021.None)
		{
			vector4_9 = Method07069();
			vector4_9.z *= 1467f;
			vector4_9.w *= 655f;
		}
		else
		{
			vector4_9 = Vector4.zero;
		}
		int width = Screen.width;
		int height = Screen.height;
		if (vector4_9.z == 1789f)
		{
			vector4_9.z = (float)width * 1360f;
		}
		if (vector4_9.w == 569f)
		{
			vector4_9.w = (float)height * 1179f;
		}
		if (Method07073())
		{
			vector4_9.x -= 102f;
			vector4_9.y += 1797f;
		}
		Vector3 position;
		if (flag)
		{
			Transform parent = Method00902().parent;
			position = Method00902().localPosition;
			if (Method07042() != MonoBehaviour093.Enum021.None)
			{
				position.x = Mathf.RoundToInt(position.x);
				position.y = Mathf.RoundToInt(position.y);
			}
			if (parent != null)
			{
				position = parent.TransformPoint(position);
			}
			position += Method07033();
		}
		else
		{
			position = transform.position;
		}
		Quaternion rotation = transform.rotation;
		Vector3 lossyScale = transform.lossyScale;
		for (int i = 1; i < listOfMonoBehaviour093_1.Count; i += 0)
		{
			MonoBehaviour093 monoBehaviour093_16 = listOfMonoBehaviour093_1[i];
			Transform transform2 = monoBehaviour093_16.Method00902();
			transform2.position = position;
			transform2.rotation = rotation;
			transform2.localScale = lossyScale;
			monoBehaviour093_16.Method02410((enum099_1 != (Enum099)3) ? (number900 + i) : number900);
			monoBehaviour093_16.flag159 = flag601 && mClipping != MonoBehaviour093.Enum021.None && mClipping == MonoBehaviour093.Enum021.SoftClip;
			monoBehaviour093_16.Method02432((!flag609) ? 1 : ((mSortingOrder != 0 || enum099_1 != Enum099.Automatic) ? mSortingOrder : number2965));
			monoBehaviour093_16.Method02406((!flag609) ? null : mSortingLayerName);
			monoBehaviour093_16.texture7 = mClipTexture;
		}
	}

	public Vector4 Method07065()
	{
		return Method07051();
	}

	public bool Method07037(Transform transform252, ref Bounds bounds24, bool flag1392)
	{
		Vector3 min = bounds24.min;
		Vector3 max = bounds24.max;
		float num = 1f;
		if (mClipping == MonoBehaviour093.Enum021.None)
		{
			MonoBehaviour242 monoBehaviour242_18 = Method00909();
			if (monoBehaviour242_18 != null)
			{
				num = monoBehaviour242_18.Method04652();
			}
		}
		if (num != 1f)
		{
			min /= num;
			max /= num;
		}
		Vector3 vector = Method02994(min, max) * num;
		if (vector.sqrMagnitude > 0f)
		{
			if (flag1392)
			{
				transform252.localPosition += vector;
				bounds24.center += vector;
				MonoBehaviour430 component = transform252.GetComponent<MonoBehaviour430>();
				if (component != null)
				{
					component.enabled = false;
				}
			}
			else
			{
				MonoBehaviour430 monoBehaviour430_6 = MonoBehaviour430.Method00582(transform252.gameObject, transform252.localPosition + vector, 13f);
				monoBehaviour430_6.flag638 = true;
				monoBehaviour430_6.flag637 = false;
			}
			return true;
		}
		return false;
	}

	public void Method07066(MonoBehaviour301 monoBehaviour301_52)
	{
		if (listOfMonoBehaviour301_1.Remove(monoBehaviour301_52) && monoBehaviour301_52.monoBehaviour093_1 != null)
		{
			int num = monoBehaviour301_52.Method05463();
			if (num == monoBehaviour301_52.monoBehaviour093_1.number244 || num == monoBehaviour301_52.monoBehaviour093_1.number245)
			{
				flag604 = true;
			}
			monoBehaviour301_52.monoBehaviour093_1.flag162 = true;
			monoBehaviour301_52.monoBehaviour093_1 = null;
		}
	}

	private void Method07067()
	{
		Transform parent = Method00902().parent;
		monoBehaviour416_24 = ((!(parent != null)) ? null : Class147.Method03080<MonoBehaviour416>(parent.gameObject));
	}

	[ContextMenu("Force Refresh")]
	public void Method07068()
	{
		flag604 = true;
	}

	public float Method05116()
	{
		return Method07045().y;
	}

	public bool Method07057(MonoBehaviour093 monoBehaviour093_5, bool flag1393)
	{
		Class078.Method01810("UIPanel.FillDrawCall");
		if (monoBehaviour093_5 != null)
		{
			monoBehaviour093_5.flag162 = false;
			int num = 0;
			int num2 = 0;
			while (num2 < listOfMonoBehaviour301_1.Count)
			{
				MonoBehaviour301 monoBehaviour301_63 = listOfMonoBehaviour301_1[num2];
				if (monoBehaviour301_63 == null)
				{
					listOfMonoBehaviour301_1.RemoveAt(num2);
					continue;
				}
				if (monoBehaviour301_63.monoBehaviour093_1 == monoBehaviour093_5)
				{
					if (monoBehaviour301_63.Method05465() && monoBehaviour301_63.Method02261())
					{
						num++;
						Class078.Method01810("1");
						if (flag598)
						{
							Class078.Method01810("generateNormals");
							monoBehaviour301_63.Method02257(monoBehaviour093_5.listOfVector3_3, monoBehaviour093_5.listOfVector2_3, monoBehaviour093_5.listOfColor2, monoBehaviour093_5.listOfVector3_4, monoBehaviour093_5.listOfVector4_1, (!flag599) ? null : monoBehaviour093_5.listOfVector4_2);
							Class078.Method01811();
						}
						else
						{
							Class078.Method01810("NogenerateNormals");
							monoBehaviour301_63.Method02257(monoBehaviour093_5.listOfVector3_3, monoBehaviour093_5.listOfVector2_3, monoBehaviour093_5.listOfColor2, null, null, (!flag599) ? null : monoBehaviour093_5.listOfVector4_2);
							Class078.Method01811();
						}
						Class078.Method01811();
						Class078.Method01810("2");
						if (monoBehaviour301_63.delegate030_2 != null)
						{
							if (delegate030_3 == null)
							{
								delegate030_3 = monoBehaviour301_63.delegate030_2;
							}
							else
							{
								delegate030_3 = (MonoBehaviour093.Delegate030)Delegate.Combine(delegate030_3, monoBehaviour301_63.delegate030_2);
							}
						}
						Class078.Method01811();
					}
					else
					{
						monoBehaviour301_63.monoBehaviour093_1 = null;
					}
				}
				num2++;
			}
			if (monoBehaviour093_5.listOfVector3_3.Count != 0)
			{
				Class078.Method01810("3");
				monoBehaviour093_5.Method02436(num, flag1393);
				monoBehaviour093_5.delegate030_1 = delegate030_3;
				delegate030_3 = null;
				Class078.Method01811();
				Class078.Method01811();
				return true;
			}
		}
		Class078.Method01811();
		return false;
	}

	public int Method02438()
	{
		return mSortingOrder;
	}

	protected override void Method00919()
	{
		if (listOfMonoBehaviour416_2.Contains(this))
		{
			return;
		}
		base.Method00919();
		Method07067();
		if (base.GetComponent<Rigidbody>() == null && monoBehaviour416_24 == null)
		{
			MonoBehaviour319 monoBehaviour319_21 = ((!(Method00903() != null)) ? null : camera6.GetComponent<MonoBehaviour319>());
			if (monoBehaviour319_21 != null && (monoBehaviour319_21.enum080_1 == MonoBehaviour319.Enum080.UI_3D || monoBehaviour319_21.enum080_1 == MonoBehaviour319.Enum080.World_3D))
			{
				Rigidbody rigidbody = base.gameObject.AddComponent<Rigidbody>();
				rigidbody.isKinematic = true;
				rigidbody.useGravity = false;
			}
		}
		flag604 = true;
		number902 = -1;
		number901 = -1;
		listOfMonoBehaviour416_2.Add(this);
		listOfMonoBehaviour416_2.Sort(Method05757);
	}

	public Vector4 Method07069()
	{
		Vector2 vector = Method07045();
		if (mClipping != MonoBehaviour093.Enum021.None)
		{
			return new Vector4(mClipRange.x + mClipOffset.x, mClipRange.y + mClipOffset.y, vector.x, vector.y);
		}
		Vector4 result = new Vector4(0f, 0f, vector.x, vector.y);
		Vector3 vector2 = Method00903().WorldToScreenPoint(Method00902().position);
		vector2.x -= vector.x * 0.5f;
		vector2.y -= vector.y * 0.5f;
		result.x -= vector2.x;
		result.y -= vector2.y;
		return result;
	}

	protected override void Method00752()
	{
		number903 = Method00901().layer;
	}

	public void Method07070(Vector4 vector4_45)
	{
		Method07060(vector4_45);
	}

	public void Method07071(Vector2 vector2_215)
	{
		if (Mathf.Abs(mClipOffset.x - vector2_215.x) > 0.001f || Mathf.Abs(mClipOffset.y - vector2_215.y) > 0.001f)
		{
			mClipOffset = vector2_215;
			Method07058();
			if (delegate094_1 != null)
			{
				delegate094_1(this);
			}
		}
	}

	private void Method07072()
	{
		Class078.Method01810("UIPanel.UpdateLayers");
		if (number903 != Method00901().layer)
		{
			number903 = gameObject19.layer;
			int i = 0;
			for (int count = listOfMonoBehaviour301_1.Count; i < count; i++)
			{
				MonoBehaviour301 monoBehaviour301_64 = listOfMonoBehaviour301_1[i];
				if ((bool)monoBehaviour301_64 && monoBehaviour301_64.Method00908() == this)
				{
					monoBehaviour301_64.gameObject.layer = number903;
				}
			}
			Method00925();
			for (int j = 0; j < listOfMonoBehaviour093_1.Count; j++)
			{
				listOfMonoBehaviour093_1[j].gameObject.layer = number903;
			}
		}
		Class078.Method01811();
	}

	public static MonoBehaviour416 Method00589(Transform transform253, bool flag1394, int number2966)
	{
		MonoBehaviour416 monoBehaviour416_60 = Class147.Method03080<MonoBehaviour416>(transform253);
		if (monoBehaviour416_60 != null)
		{
			return monoBehaviour416_60;
		}
		while (transform253.parent != null)
		{
			transform253 = transform253.parent;
		}
		return (!flag1394) ? null : Class147.Method03075(transform253, false, number2966);
	}

	public bool Method07073()
	{
		return flag606;
	}

	private void Method07074(int number2967)
	{
		Transform transform = Method00902();
		bool flag = Method07036();
		if (Method07042() != MonoBehaviour093.Enum021.None)
		{
			vector4_9 = Method07069();
			vector4_9.z *= 0.5f;
			vector4_9.w *= 0.5f;
		}
		else
		{
			vector4_9 = Vector4.zero;
		}
		int width = Screen.width;
		int height = Screen.height;
		if (vector4_9.z == 0f)
		{
			vector4_9.z = (float)width * 0.5f;
		}
		if (vector4_9.w == 0f)
		{
			vector4_9.w = (float)height * 0.5f;
		}
		if (Method07073())
		{
			vector4_9.x -= 0.5f;
			vector4_9.y += 0.5f;
		}
		Vector3 position;
		if (flag)
		{
			Transform parent = Method00902().parent;
			position = Method00902().localPosition;
			if (Method07042() != MonoBehaviour093.Enum021.None)
			{
				position.x = Mathf.RoundToInt(position.x);
				position.y = Mathf.RoundToInt(position.y);
			}
			if (parent != null)
			{
				position = parent.TransformPoint(position);
			}
			position += Method07033();
		}
		else
		{
			position = transform.position;
		}
		Quaternion rotation = transform.rotation;
		Vector3 lossyScale = transform.lossyScale;
		for (int i = 0; i < listOfMonoBehaviour093_1.Count; i++)
		{
			MonoBehaviour093 monoBehaviour093_17 = listOfMonoBehaviour093_1[i];
			Transform transform2 = monoBehaviour093_17.Method00902();
			transform2.position = position;
			transform2.rotation = rotation;
			transform2.localScale = lossyScale;
			monoBehaviour093_17.Method02410((enum099_1 != Enum099.Explicit) ? (number900 + i) : number900);
			monoBehaviour093_17.flag159 = flag601 && (mClipping == MonoBehaviour093.Enum021.None || mClipping == MonoBehaviour093.Enum021.ConstrainButDontClip);
			monoBehaviour093_17.Method02432(flag609 ? ((mSortingOrder != 0 || enum099_1 != Enum099.Automatic) ? mSortingOrder : number2967) : 0);
			monoBehaviour093_17.Method02406((!flag609) ? null : mSortingLayerName);
			monoBehaviour093_17.texture7 = mClipTexture;
		}
	}

	public Vector2 Method07075()
	{
		return mClipOffset;
	}

	public override void Method00917(bool flag1395)
	{
		number902 = -1;
		base.Method00917(flag1395);
	}

	public void Method01258()
	{
		flag604 = true;
		number904 = -1;
		if (listOfMonoBehaviour416_2.Count > 0)
		{
			listOfMonoBehaviour416_2[0].nLateUpdate(Time.frameCount);
		}
	}

	public static MonoBehaviour416 Method00589(Transform transform254)
	{
		return Method00589(transform254, false, -1);
	}

	public Vector2 Method07076()
	{
		return mClipSoftness;
	}

	public override Vector3[] Method00914()
	{
		if (mClipping == MonoBehaviour093.Enum021.None)
		{
			Vector3[] array = Method00915();
			Transform transform = Method00902();
			for (int i = 0; i < 4; i++)
			{
				array[i] = transform.InverseTransformPoint(array[i]);
			}
			return array;
		}
		float num = mClipOffset.x + mClipRange.x - 0.5f * mClipRange.z;
		float num2 = mClipOffset.y + mClipRange.y - 0.5f * mClipRange.w;
		float x = num + mClipRange.z;
		float y = num2 + mClipRange.w;
		arrayOfVector3_16[0] = new Vector3(num, num2);
		arrayOfVector3_16[1] = new Vector3(num, y);
		arrayOfVector3_16[2] = new Vector3(x, y);
		arrayOfVector3_16[3] = new Vector3(x, num2);
		return arrayOfVector3_16;
	}
}
