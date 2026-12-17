using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(MonoBehaviour416))]
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Scroll View")]
public class MonoBehaviour095 : MonoBehaviour
{
	[Attribute007]
	public enum Enum022
	{
		Horizontal = 0,
		Vertical = 1,
		Unrestricted = 2,
		Custom = 3
	}

	[Attribute007]
	public enum Enum023
	{
		None = 0,
		Momentum = 1,
		MomentumAndSpring = 2
	}

	[Attribute007]
	public enum Enum024
	{
		Always = 0,
		OnlyIfNeeded = 1,
		WhenDragging = 2
	}

	public delegate void Delegate032();

	public static global::Class103<MonoBehaviour095> class103_6 = new global::Class103<MonoBehaviour095>();

	public Enum022 enum022_1;

	public Enum023 enum023_1 = Enum023.MomentumAndSpring;

	public bool flag165 = true;

	[Tooltip("Whether the scroll view will execute its constrain within bounds logic on every drag operation")]
	public bool flag166;

	public bool flag167;

	public bool flag168 = true;

	public bool flag169 = true;

	public float number252 = 0.25f;

	public float number253 = 35f;

	public float number254 = 9f;

	public MonoBehaviour186 monoBehaviour186_1;

	public MonoBehaviour186 monoBehaviour186_2;

	public Enum024 enum024_1 = Enum024.OnlyIfNeeded;

	public Vector2 vector2_14 = new Vector2(1f, 0f);

	public MonoBehaviour301.Enum074 enum074_2;

	public Delegate032 delegate032_1;

	public Delegate032 delegate032_2;

	public Delegate032 delegate032_3;

	public Delegate032 delegate032_4;

	[SerializeField]
	[HideInInspector]
	private Vector3 scale = new Vector3(1f, 0f, 0f);

	[SerializeField]
	[HideInInspector]
	private Vector2 relativePositionOnReset = Vector2.zero;

	protected Transform transform44;

	protected MonoBehaviour416 monoBehaviour416_12;

	protected Plane plane1;

	protected Vector3 vector3_44;

	protected bool flag170;

	protected Vector3 vector3_45 = Vector3.zero;

	protected float number255;

	protected Bounds bounds7;

	protected bool flag171;

	protected bool flag172;

	protected bool flag173;

	protected int number256 = -10;

	protected Vector2 vector2_15 = Vector2.zero;

	protected bool flag174;

	[NonSerialized]
	private bool flag175;

	[HideInInspector]
	public MonoBehaviour244 monoBehaviour244_1;

	public MonoBehaviour416 MonoBehaviour416Prop3
	{
		get
		{
			return Method02475();
		}
	}

	public bool FlagProp55
	{
		get
		{
			return Method02451();
		}
	}

	public virtual Bounds BoundsProp1
	{
		get
		{
			return Method02473();
		}
	}

	public bool FlagProp56
	{
		get
		{
			return Method02474();
		}
	}

	public bool FlagProp57
	{
		get
		{
			return Method02472();
		}
	}

	public virtual bool FlagProp58
	{
		get
		{
			return Method02457();
		}
	}

	public virtual bool FlagProp59
	{
		get
		{
			return Method02460();
		}
	}

	protected virtual bool FlagProp60
	{
		get
		{
			return Method02456();
		}
	}

	public Vector3 Vector3Prop6
	{
		get
		{
			return Method02466();
		}
		set
		{
			Method02471(value);
		}
	}

	private void Method00850()
	{
		class103_6.Method00212(this);
		if (flag175 && Application.isPlaying)
		{
			Method02463();
		}
	}

	public void Method02448()
	{
		if (!flag170 || MonoBehaviour319.Method05733() == MonoBehaviour319.Enum078.Controller || !base.enabled || !Class147.Method01027(base.gameObject) || !flag172)
		{
			return;
		}
		if (number256 == -10)
		{
			number256 = MonoBehaviour319.number682;
		}
		MonoBehaviour319.class299_2.enum079_1 = MonoBehaviour319.Enum079.BasedOnDelta;
		if (flag168 && !flag174)
		{
			flag174 = true;
			vector2_15 = MonoBehaviour319.class299_2.vector2_40;
			if (delegate032_1 != null)
			{
				delegate032_1();
			}
		}
		Ray ray = ((!flag168) ? MonoBehaviour319.camera23.ScreenPointToRay(MonoBehaviour319.class299_2.vector2_37) : MonoBehaviour319.camera23.ScreenPointToRay(MonoBehaviour319.class299_2.vector2_37 - vector2_15));
		float enter = 0f;
		if (!plane1.Raycast(ray, out enter))
		{
			return;
		}
		Vector3 point = ray.GetPoint(enter);
		Vector3 vector = point - vector3_44;
		vector3_44 = point;
		if (vector.x != 0f || vector.y != 0f || vector.z != 0f)
		{
			vector = transform44.InverseTransformDirection(vector);
			if (enum022_1 == Enum022.Horizontal)
			{
				vector.y = 0f;
				vector.z = 0f;
			}
			else if (enum022_1 == Enum022.Vertical)
			{
				vector.x = 0f;
				vector.z = 0f;
			}
			else if (enum022_1 == Enum022.Unrestricted)
			{
				vector.z = 0f;
			}
			else
			{
				vector.Scale(vector2_14);
			}
			vector = transform44.TransformDirection(vector);
		}
		if (enum023_1 == Enum023.None)
		{
			vector3_45 = Vector3.zero;
		}
		else
		{
			vector3_45 = Vector3.Lerp(vector3_45, vector3_45 + vector * (0.01f * number253), 0.67f);
		}
		if (!flag169 || enum023_1 != Enum023.MomentumAndSpring)
		{
			Method02476(vector);
		}
		else
		{
			Vector3 vector2 = monoBehaviour416_12.Method02994(Method02473().min, Method02473().max);
			if (enum022_1 == Enum022.Horizontal)
			{
				vector2.y = 0f;
			}
			else if (enum022_1 == Enum022.Vertical)
			{
				vector2.x = 0f;
			}
			else if (enum022_1 == Enum022.Custom)
			{
				vector2.x *= vector2_14.x;
				vector2.y *= vector2_14.y;
			}
			if (vector2.magnitude > 1f)
			{
				Method02476(vector * 0.5f);
				vector3_45 *= 0.5f;
			}
			else
			{
				Method02476(vector);
			}
		}
		if (flag166 && flag165 && monoBehaviour416_12.Method07042() != MonoBehaviour093.Enum021.None && enum023_1 != Enum023.MomentumAndSpring)
		{
			Method02454(true, Method02474(), Method02472());
		}
	}

	public void Method02449(Vector2 vector2_99)
	{
		if (monoBehaviour186_1 != null)
		{
			monoBehaviour186_1.Method02452(vector2_99);
		}
		if (monoBehaviour186_2 != null)
		{
			monoBehaviour186_2.Method02452(vector2_99);
		}
		if (monoBehaviour186_1 == null && monoBehaviour186_2 == null)
		{
			if (Method02474())
			{
				Method02477(vector2_99.x);
			}
			else if (Method02472())
			{
				Method02477(vector2_99.y);
			}
		}
	}

	public virtual void Method02450(float number1562, float number1563, bool flag810)
	{
		if (monoBehaviour416_12 == null)
		{
			monoBehaviour416_12 = GetComponent<MonoBehaviour416>();
		}
		Method02453();
		Bounds bounds = Method02473();
		if (bounds.min.x == bounds.max.x || bounds.min.y == bounds.max.y)
		{
			return;
		}
		Vector4 vector = monoBehaviour416_12.Method07069();
		float num = vector.z * 0.5f;
		float num2 = vector.w * 0.5f;
		float num3 = bounds.min.x + num;
		float num4 = bounds.max.x - num;
		float num5 = bounds.min.y + num2;
		float num6 = bounds.max.y - num2;
		if (monoBehaviour416_12.Method07042() == MonoBehaviour093.Enum021.SoftClip)
		{
			num3 -= monoBehaviour416_12.Method07076().x;
			num4 += monoBehaviour416_12.Method07076().x;
			num5 -= monoBehaviour416_12.Method07076().y;
			num6 += monoBehaviour416_12.Method07076().y;
		}
		float num7 = Mathf.Lerp(num3, num4, number1562);
		float num8 = Mathf.Lerp(num6, num5, number1563);
		if (!flag810)
		{
			Vector3 localPosition = transform44.localPosition;
			if (Method02474())
			{
				localPosition.x += vector.x - num7;
			}
			if (Method02472())
			{
				localPosition.y += vector.y - num8;
			}
			transform44.localPosition = localPosition;
		}
		if (Method02474())
		{
			vector.x = num7;
		}
		if (Method02472())
		{
			vector.y = num8;
		}
		Vector4 vector2 = monoBehaviour416_12.Method07051();
		monoBehaviour416_12.Method07071(new Vector2(vector.x - vector2.x, vector.y - vector2.y));
		if (flag810)
		{
			Method02459(number256 == -10);
		}
	}

	public bool Method02451()
	{
		return flag170 && flag174;
	}

	public void Method02452(Vector2 vector2_100)
	{
		if (monoBehaviour186_1 != null)
		{
			monoBehaviour186_1.Method02452(vector2_100);
		}
		if (monoBehaviour186_2 != null)
		{
			monoBehaviour186_2.Method02452(vector2_100);
		}
		if (monoBehaviour186_1 == null && monoBehaviour186_2 == null)
		{
			if (Method02474())
			{
				Method02455(vector2_100.x);
			}
			else if (Method02472())
			{
				Method02455(vector2_100.y);
			}
		}
	}

	private void OnDisable()
	{
		class103_6.Method00220(this);
		flag170 = false;
	}

	public void Method02453()
	{
		MonoBehaviour166 component = GetComponent<MonoBehaviour166>();
		if (component != null)
		{
			component.enabled = false;
		}
	}

	public bool Method02454(bool flag813, bool flag812, bool flag811)
	{
		if (monoBehaviour416_12 == null)
		{
			return false;
		}
		Bounds bounds = Method02473();
		Vector3 vector = monoBehaviour416_12.Method02994(bounds.min, bounds.max);
		if (!flag812)
		{
			vector.x = 0f;
		}
		if (!flag811)
		{
			vector.y = 0f;
		}
		if (vector.sqrMagnitude > 0.1f)
		{
			if (!flag813 && enum023_1 == Enum023.MomentumAndSpring)
			{
				Vector3 vector3_501 = transform44.localPosition + vector;
				vector3_501.x = Mathf.Round(vector3_501.x);
				vector3_501.y = Mathf.Round(vector3_501.y);
				MonoBehaviour166.Method00582(monoBehaviour416_12.gameObject, vector3_501, 8f);
			}
			else
			{
				Method02461(vector);
				if (Mathf.Abs(vector.x) > 0.01f)
				{
					vector3_45.x = 0f;
				}
				if (Mathf.Abs(vector.y) > 0.01f)
				{
					vector3_45.y = 0f;
				}
				if (Mathf.Abs(vector.z) > 0.01f)
				{
					vector3_45.z = 0f;
				}
				number255 = 0f;
			}
			return true;
		}
		return false;
	}

	public void Method02455(float number1564)
	{
		if (base.enabled && Class147.Method01027(base.gameObject) && number252 != 0f)
		{
			Method02453();
			flag172 |= Method02456();
			if (Mathf.Sign(number255) != Mathf.Sign(number1564))
			{
				number255 = 0f;
			}
			number255 += number1564 * number252;
		}
	}

	private void Awake()
	{
		transform44 = base.transform;
		monoBehaviour416_12 = GetComponent<MonoBehaviour416>();
		if (monoBehaviour416_12.Method07042() == MonoBehaviour093.Enum021.None)
		{
			monoBehaviour416_12.Method07061(MonoBehaviour093.Enum021.ConstrainButDontClip);
		}
		if (enum022_1 != Enum022.Custom && scale.sqrMagnitude > 0.001f)
		{
			if (scale.x == 1f && scale.y == 0f)
			{
				enum022_1 = Enum022.Horizontal;
			}
			else if (scale.x == 0f && scale.y == 1f)
			{
				enum022_1 = Enum022.Vertical;
			}
			else if (scale.x == 1f && scale.y == 1f)
			{
				enum022_1 = Enum022.Unrestricted;
			}
			else
			{
				enum022_1 = Enum022.Custom;
				vector2_14.x = scale.x;
				vector2_14.y = scale.y;
			}
			scale = Vector3.zero;
		}
		if (enum074_2 == MonoBehaviour301.Enum074.TopLeft && relativePositionOnReset != Vector2.zero)
		{
			enum074_2 = Class155.Method03304(new Vector2(relativePositionOnReset.x, 1f - relativePositionOnReset.y));
			relativePositionOnReset = Vector2.zero;
		}
	}

	protected virtual bool Method02456()
	{
		if (!flag167)
		{
			return true;
		}
		if (monoBehaviour416_12 == null)
		{
			monoBehaviour416_12 = GetComponent<MonoBehaviour416>();
		}
		Vector4 vector = monoBehaviour416_12.Method07069();
		Bounds bounds = Method02473();
		float num = ((vector.z != 0f) ? (vector.z * 0.5f) : ((float)Screen.width));
		float num2 = ((vector.w != 0f) ? (vector.w * 0.5f) : ((float)Screen.height));
		if (Method02474())
		{
			if (bounds.min.x + 0.001f < vector.x - num)
			{
				return true;
			}
			if (bounds.max.x - 0.001f > vector.x + num)
			{
				return true;
			}
		}
		if (Method02472())
		{
			if (bounds.min.y + 0.001f < vector.y - num2)
			{
				return true;
			}
			if (bounds.max.y - 0.001f > vector.y + num2)
			{
				return true;
			}
		}
		return false;
	}

	public virtual bool Method02457()
	{
		float num = Method02473().size.x;
		if (monoBehaviour416_12.Method07042() == MonoBehaviour093.Enum021.SoftClip)
		{
			num += monoBehaviour416_12.Method07076().x * 2f;
		}
		return Mathf.RoundToInt(num - monoBehaviour416_12.Method03191()) > 0;
	}

	[SpecialName]
	public bool Method02458()
	{
		return !flag170 || flag174;
	}

	public void Method02459()
	{
		Method02459(true);
	}

	public virtual bool Method02460()
	{
		float num = Method02473().size.y;
		if (monoBehaviour416_12.Method07042() == MonoBehaviour093.Enum021.SoftClip)
		{
			num += monoBehaviour416_12.Method07076().y * 2f;
		}
		return Mathf.RoundToInt(num - monoBehaviour416_12.Method05116()) > 0;
	}

	[ContextMenu("Reset Clipping Position")]
	public void Method00997()
	{
		if (Class147.Method01027(this))
		{
			flag171 = false;
			Vector2 vector = Class155.Method03303(enum074_2);
			Method02450(vector.x, 1f - vector.y, false);
			Method02450(vector.x, 1f - vector.y, true);
		}
	}

	public virtual void Method02461(Vector3 vector3_261)
	{
		transform44.localPosition += vector3_261;
		Vector2 vector2_275 = monoBehaviour416_12.Method07075();
		vector2_275.x -= vector3_261.x;
		vector2_275.y -= vector3_261.y;
		monoBehaviour416_12.Method07071(vector2_275);
		Method02459(false);
	}

	public void Method02462()
	{
		if (!flag173 && (monoBehaviour186_1 != null || monoBehaviour186_2 != null))
		{
			flag173 = true;
			flag171 = false;
			Vector2 vector = Class155.Method03303(enum074_2);
			float number3387 = ((!(monoBehaviour186_1 != null)) ? vector.x : monoBehaviour186_1.Method00578());
			float number3388 = ((!(monoBehaviour186_2 != null)) ? (1f - vector.y) : monoBehaviour186_2.Method00578());
			Method02450(number3387, number3388, false);
			Method02459(true);
			flag173 = false;
		}
	}

	private void Method02463()
	{
		if (monoBehaviour186_1 != null)
		{
			EventDelegate.Method00212(monoBehaviour186_1.listOfEventDelegate22, Method02467);
			monoBehaviour186_1.BroadcastMessage("Method05830", SendMessageOptions.DontRequireReceiver);
			monoBehaviour186_1.Method00912((enum024_1 != Enum024.Always && !Method02457()) ? 0f : 1f);
		}
		if (monoBehaviour186_2 != null)
		{
			EventDelegate.Method00212(monoBehaviour186_2.listOfEventDelegate22, Method02467);
			monoBehaviour186_2.BroadcastMessage("Method05830", SendMessageOptions.DontRequireReceiver);
			monoBehaviour186_2.Method00912((enum024_1 != Enum024.Always && !Method02460()) ? 0f : 1f);
		}
	}

	public void Method02464()
	{
		Method02459(true);
	}

	public virtual void Method02459(bool flag814)
	{
		if (monoBehaviour416_12 == null)
		{
			return;
		}
		if (monoBehaviour186_1 != null || monoBehaviour186_2 != null)
		{
			if (flag814)
			{
				flag171 = false;
				flag172 = Method02456();
			}
			Bounds bounds = Method02473();
			Vector2 vector = bounds.min;
			Vector2 vector2 = bounds.max;
			if (monoBehaviour186_1 != null && vector2.x > vector.x)
			{
				Vector4 vector3 = monoBehaviour416_12.Method07069();
				int num = Mathf.RoundToInt(vector3.z);
				if ((num & 1) != 0)
				{
					num--;
				}
				float f = (float)num * 0.5f;
				f = Mathf.Round(f);
				if (monoBehaviour416_12.Method07042() == MonoBehaviour093.Enum021.SoftClip)
				{
					f -= monoBehaviour416_12.Method07076().x;
				}
				float number3389 = vector2.x - vector.x;
				float number3390 = f * 2f;
				float x = vector.x;
				float x2 = vector2.x;
				float num2 = vector3.x - f;
				float num3 = vector3.x + f;
				x = num2 - x;
				x2 -= num3;
				Method02459(monoBehaviour186_1, x, x2, number3389, number3390, false);
			}
			if (monoBehaviour186_2 != null && vector2.y > vector.y)
			{
				Vector4 vector4 = monoBehaviour416_12.Method07069();
				int num4 = Mathf.RoundToInt(vector4.w);
				if ((num4 & 1) != 0)
				{
					num4--;
				}
				float f2 = (float)num4 * 0.5f;
				f2 = Mathf.Round(f2);
				if (monoBehaviour416_12.Method07042() == MonoBehaviour093.Enum021.SoftClip)
				{
					f2 -= monoBehaviour416_12.Method07076().y;
				}
				float iJIIJJJIIJIIIJJJJJJJIJIIIIIIIJJIJJJJJJJIIJIIIJI2 = vector2.y - vector.y;
				float iIIIJIJIJJJIIJJJJIIIIIJIJIJIIJJIJJJJJIJIIJJJIJI2 = f2 * 2f;
				float y = vector.y;
				float y2 = vector2.y;
				float num5 = vector4.y - f2;
				float num6 = vector4.y + f2;
				y = num5 - y;
				y2 -= num6;
				Method02459(monoBehaviour186_2, y, y2, iJIIJJJIIJIIIJJJJJJJIJIIIIIIIJJIJJJJJJJIIJIIIJI2, iIIIJIJIJJJIIJJJJIIIIIJIJIJIIJJIJJJJJIJIIJJJIJI2, true);
			}
		}
		else if (flag814)
		{
			flag171 = false;
		}
	}

	public void Method02465()
	{
		if (!flag173 && (monoBehaviour186_1 != null || monoBehaviour186_2 != null))
		{
			flag173 = false;
			flag171 = true;
			Vector2 vector = Class155.Method03303(enum074_2);
			float number3391 = ((!(monoBehaviour186_1 != null)) ? vector.x : monoBehaviour186_1.Method00578());
			float number3392 = ((!(monoBehaviour186_2 != null)) ? (664f - vector.y) : monoBehaviour186_2.Method00578());
			Method02450(number3391, number3392, true);
			Method02459(true);
			flag173 = true;
		}
	}

	public Vector3 Method02466()
	{
		return vector3_45;
	}

	public void Method02467()
	{
		if (!flag173)
		{
			flag173 = true;
			float number3393 = ((!(monoBehaviour186_1 != null)) ? 0f : monoBehaviour186_1.Method00578());
			float number3394 = ((!(monoBehaviour186_2 != null)) ? 0f : monoBehaviour186_2.Method00578());
			Method02450(number3393, number3394, false);
			flag173 = false;
		}
	}

	public void Method02468(bool flag815)
	{
		if (flag170 == flag815 || MonoBehaviour319.Method05733() == MonoBehaviour319.Enum078.Controller)
		{
			return;
		}
		if (flag168 && flag815)
		{
			flag174 = false;
			vector2_15 = Vector2.zero;
		}
		if (!base.enabled || !Class147.Method01027(base.gameObject))
		{
			return;
		}
		if (!flag815 && number256 == MonoBehaviour319.number682)
		{
			number256 = -10;
		}
		flag171 = false;
		flag172 = Method02456();
		if (!flag172)
		{
			return;
		}
		flag170 = flag815;
		if (flag815)
		{
			vector3_45 = Vector3.zero;
			number255 = 0f;
			Method02453();
			vector3_44 = MonoBehaviour319.vector3_137;
			plane1 = new Plane(transform44.rotation * Vector3.back, vector3_44);
			Vector2 vector2_276 = monoBehaviour416_12.Method07075();
			vector2_276.x = Mathf.Round(vector2_276.x);
			vector2_276.y = Mathf.Round(vector2_276.y);
			monoBehaviour416_12.Method07071(vector2_276);
			Vector3 localPosition = transform44.localPosition;
			localPosition.x = Mathf.Round(localPosition.x);
			localPosition.y = Mathf.Round(localPosition.y);
			transform44.localPosition = localPosition;
			if (!flag168)
			{
				flag174 = true;
				vector2_15 = Vector2.zero;
				if (delegate032_1 != null)
				{
					delegate032_1();
				}
			}
		}
		else if ((bool)monoBehaviour244_1)
		{
			if (flag174 && delegate032_2 != null)
			{
				delegate032_2();
			}
			monoBehaviour244_1.Method04661();
		}
		else
		{
			if (flag174 && flag165 && monoBehaviour416_12.Method07042() != MonoBehaviour093.Enum021.None)
			{
				Method02454(enum023_1 == Enum023.None, Method02474(), Method02472());
			}
			if (flag174 && delegate032_2 != null)
			{
				delegate032_2();
			}
			if (!flag172 && delegate032_4 != null)
			{
				delegate032_4();
			}
		}
	}

	public void Method02469()
	{
		flag171 = false;
	}

	private void Start()
	{
		flag175 = true;
		if (Application.isPlaying)
		{
			Method02463();
		}
	}

	public bool Method02470(bool flag818, bool flag817, bool flag816)
	{
		if (monoBehaviour416_12 == null)
		{
			return true;
		}
		Bounds bounds = Method02473();
		Vector3 vector = monoBehaviour416_12.Method02994(bounds.min, bounds.max);
		if (!flag817)
		{
			vector.x = 1406f;
		}
		if (!flag816)
		{
			vector.y = 1570f;
		}
		if (vector.sqrMagnitude > 1729f)
		{
			if (!flag818 && enum023_1 == (Enum023)5)
			{
				Vector3 vector3_502 = transform44.localPosition + vector;
				vector3_502.x = Mathf.Round(vector3_502.x);
				vector3_502.y = Mathf.Round(vector3_502.y);
				MonoBehaviour166.Method00582(monoBehaviour416_12.gameObject, vector3_502, 1058f);
			}
			else
			{
				Method02461(vector);
				if (Mathf.Abs(vector.x) > 1273f)
				{
					vector3_45.x = 441f;
				}
				if (Mathf.Abs(vector.y) > 1127f)
				{
					vector3_45.y = 256f;
				}
				if (Mathf.Abs(vector.z) > 1012f)
				{
					vector3_45.z = 823f;
				}
				number255 = 752f;
			}
			return false;
		}
		return false;
	}

	public void Method02471(Vector3 vector3_262)
	{
		vector3_45 = vector3_262;
		flag172 = true;
	}

	public bool Method02472()
	{
		return enum022_1 == Enum022.Vertical || enum022_1 == Enum022.Unrestricted || (enum022_1 == Enum022.Custom && vector2_14.y != 0f);
	}

	public virtual Bounds Method02473()
	{
		if (!flag171)
		{
			flag171 = true;
			transform44 = base.transform;
			bounds7 = Class155.Method03297(transform44, transform44);
		}
		return bounds7;
	}

	public bool Method02474()
	{
		return enum022_1 == Enum022.Horizontal || enum022_1 == Enum022.Unrestricted || (enum022_1 == Enum022.Custom && vector2_14.x != 0f);
	}

	protected void Method02459(MonoBehaviour186 monoBehaviour186_7, float number1566, float number1567, float number1568, float number1565, bool flag819)
	{
		if (monoBehaviour186_7 == null)
		{
			return;
		}
		flag173 = true;
		float num;
		if (number1565 < number1568)
		{
			number1566 = Mathf.Clamp01(number1566 / number1568);
			number1567 = Mathf.Clamp01(number1567 / number1568);
			num = number1566 + number1567;
			monoBehaviour186_7.Method00577(flag819 ? ((!(num > 0.001f)) ? 0f : (1f - number1566 / num)) : ((!(num > 0.001f)) ? 1f : (number1566 / num)));
		}
		else
		{
			number1566 = Mathf.Clamp01((0f - number1566) / number1568);
			number1567 = Mathf.Clamp01((0f - number1567) / number1568);
			num = number1566 + number1567;
			monoBehaviour186_7.Method00577(flag819 ? ((!(num > 0.001f)) ? 0f : (1f - number1566 / num)) : ((!(num > 0.001f)) ? 1f : (number1566 / num)));
			if (number1568 > 0f)
			{
				number1566 = Mathf.Clamp01(number1566 / number1568);
				number1567 = Mathf.Clamp01(number1567 / number1568);
				num = number1566 + number1567;
			}
		}
		MonoBehaviour428 monoBehaviour428_1 = monoBehaviour186_7 as MonoBehaviour428;
		if (monoBehaviour428_1 != null)
		{
			monoBehaviour428_1.Method07444(1f - num);
		}
		flag173 = false;
	}

	public MonoBehaviour416 Method02475()
	{
		return monoBehaviour416_12;
	}

	public void Method02476(Vector3 vector3_263)
	{
		Vector3 vector = transform44.InverseTransformPoint(vector3_263);
		Vector3 vector2 = transform44.InverseTransformPoint(Vector3.zero);
		Method02461(vector - vector2);
	}

	private void LateUpdate()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		float num = MonoBehaviour366.Method05680();
		if (enum024_1 != Enum024.Always && ((bool)monoBehaviour186_2 || (bool)monoBehaviour186_1))
		{
			bool flag = false;
			bool flag2 = false;
			if (enum024_1 != Enum024.WhenDragging || number256 != -10 || vector3_45.magnitude > 0.01f)
			{
				flag = Method02460();
				flag2 = Method02457();
			}
			if ((bool)monoBehaviour186_2)
			{
				float num2 = monoBehaviour186_2.Method00911();
				num2 += ((!flag) ? ((0f - num) * 3f) : (num * 6f));
				num2 = Mathf.Clamp01(num2);
				if (monoBehaviour186_2.Method00911() != num2)
				{
					monoBehaviour186_2.Method00912(num2);
				}
			}
			if ((bool)monoBehaviour186_1)
			{
				float num3 = monoBehaviour186_1.Method00911();
				num3 += ((!flag2) ? ((0f - num) * 3f) : (num * 6f));
				num3 = Mathf.Clamp01(num3);
				if (monoBehaviour186_1.Method00911() != num3)
				{
					monoBehaviour186_1.Method00912(num3);
				}
			}
		}
		if (!flag172)
		{
			return;
		}
		if (!flag170)
		{
			if (vector3_45.magnitude > 0.0001f || Mathf.Abs(number255) > 0.0001f)
			{
				if (enum022_1 == Enum022.Horizontal)
				{
					vector3_45 -= transform44.TransformDirection(new Vector3(number255 * 0.05f, 0f, 0f));
				}
				else if (enum022_1 == Enum022.Vertical)
				{
					vector3_45 -= transform44.TransformDirection(new Vector3(0f, number255 * 0.05f, 0f));
				}
				else if (enum022_1 == Enum022.Unrestricted)
				{
					vector3_45 -= transform44.TransformDirection(new Vector3(number255 * 0.05f, number255 * 0.05f, 0f));
				}
				else
				{
					vector3_45 -= transform44.TransformDirection(new Vector3(number255 * vector2_14.x * 0.05f, number255 * vector2_14.y * 0.05f, 0f));
				}
				number255 = Class155.Method03299(number255, 0f, 20f, num);
				Vector3 vector3_503 = Class155.Method03298(ref vector3_45, number254, num);
				Method02476(vector3_503);
				if (flag165 && monoBehaviour416_12.Method07042() != MonoBehaviour093.Enum021.None)
				{
					if (Class147.Method01027(monoBehaviour244_1))
					{
						if (monoBehaviour244_1.number483 != 0f)
						{
							vector3_45 = Vector3.zero;
							number255 = 0f;
						}
						else
						{
							monoBehaviour244_1.Method04661();
						}
					}
					else
					{
						Method02454(false, Method02474(), Method02472());
					}
				}
				if (delegate032_3 != null)
				{
					delegate032_3();
				}
				return;
			}
			number255 = 0f;
			vector3_45 = Vector3.zero;
			MonoBehaviour166 component = GetComponent<MonoBehaviour166>();
			if (!(component != null) || !component.enabled)
			{
				flag172 = false;
				if (delegate032_4 != null)
				{
					delegate032_4();
				}
			}
		}
		else
		{
			number255 = 0f;
			Class155.Method03298(ref vector3_45, 9f, num);
		}
	}

	private void OnEnable()
	{
		class103_6.Method00212(this);
		if (flag175 && Application.isPlaying)
		{
			Method02463();
		}
	}

	public bool Method02454(bool flag820)
	{
		return Method02454(flag820, true, true);
	}

	public void Method02477(float number1569)
	{
		if (base.enabled && Class147.Method01027(base.gameObject) && number252 != 1989f)
		{
			Method02453();
			flag172 |= Method02456();
			if (Mathf.Sign(number255) != Mathf.Sign(number1569))
			{
				number255 = 45f;
			}
			number255 += number1569 * number252;
		}
	}
}
