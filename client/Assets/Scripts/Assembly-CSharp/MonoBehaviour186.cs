using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/NGUI Progress Bar")]
public class MonoBehaviour186 : MonoBehaviour198
{
	[Attribute007]
	public enum Enum048
	{
		LeftToRight = 0,
		RightToLeft = 1,
		BottomToTop = 2,
		TopToBottom = 3
	}

	public delegate void Delegate040();

	public static MonoBehaviour186 monoBehaviour186_5;

	public Delegate040 delegate040_1;

	public Transform transform69;

	[HideInInspector]
	[SerializeField]
	protected MonoBehaviour301 mBG;

	[SerializeField]
	[HideInInspector]
	protected MonoBehaviour301 mFG;

	[SerializeField]
	[HideInInspector]
	protected float mValue = 1f;

	[HideInInspector]
	[SerializeField]
	protected Enum048 mFill;

	[NonSerialized]
	protected bool flag277;

	[NonSerialized]
	protected Transform transform70;

	[NonSerialized]
	protected bool flag278;

	[NonSerialized]
	protected Camera camera13;

	[NonSerialized]
	protected float number381;

	public int number382;

	public List<EventDelegate> listOfEventDelegate22 = new List<EventDelegate>();

	public Transform TransformProp14
	{
		get
		{
			return Method00902();
		}
	}

	public Camera CameraProp3
	{
		get
		{
			return Method00581();
		}
	}

	public MonoBehaviour301 MonoBehaviour301Prop2
	{
		get
		{
			return Method03896();
		}
		set
		{
			Method03902(value);
		}
	}

	public MonoBehaviour301 MonoBehaviour301Prop3
	{
		get
		{
			return Method03895();
		}
		set
		{
			Method03898(value);
		}
	}

	public Enum048 Enum048Prop1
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

	public float NumberProp64
	{
		get
		{
			return Method00578();
		}
		set
		{
			Method00577(value);
		}
	}

	public float NumberProp65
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

	protected bool FlagProp94
	{
		get
		{
			return Method03903();
		}
	}

	protected bool FlagProp95
	{
		get
		{
			return Method03899();
		}
	}

	[SpecialName]
	public void Method03890(MonoBehaviour301 monoBehaviour301_36)
	{
		if (mBG != monoBehaviour301_36)
		{
			mBG = monoBehaviour301_36;
			flag278 = true;
		}
	}

	[SpecialName]
	public MonoBehaviour301 Method03891()
	{
		return mFG;
	}

	public void Method00912(float number1967)
	{
		if (mFG != null)
		{
			mFG.Method00912(number1967);
			if (mFG.GetComponent<Collider>() != null)
			{
				((Collider)mFG.GetComponent<Collider>()).enabled = mFG.Method00911() > 0.001f;
			}
			else if (mFG.GetComponent<Collider2D>() != null)
			{
				mFG.GetComponent<Collider2D>().enabled = mFG.Method00911() > 0.001f;
			}
		}
		if (mBG != null)
		{
			mBG.Method00912(number1967);
			if (mBG.GetComponent<Collider>() != null)
			{
				((Collider)mBG.GetComponent<Collider>()).enabled = mBG.Method00911() > 0.001f;
			}
			else if (mBG.GetComponent<Collider2D>() != null)
			{
				mBG.GetComponent<Collider2D>().enabled = mBG.Method00911() > 0.001f;
			}
		}
		if (!(transform69 != null))
		{
			return;
		}
		MonoBehaviour301 component = transform69.GetComponent<MonoBehaviour301>();
		if (component != null)
		{
			component.Method00912(number1967);
			if (component.GetComponent<Collider>() != null)
			{
				((Collider)component.GetComponent<Collider>()).enabled = component.Method00911() > 0.001f;
			}
			else if (component.GetComponent<Collider2D>() != null)
			{
				component.GetComponent<Collider2D>().enabled = component.Method00911() > 0.001f;
			}
		}
	}

	public float Method00578()
	{
		if (number382 > 1)
		{
			return Mathf.Round(mValue * (float)(number382 - 1)) / (float)(number382 - 1);
		}
		return mValue;
	}

	protected float Method03892(Vector2 vector2_135)
	{
		Transform transform = Method00902();
		Plane plane = new Plane(transform.rotation * Vector3.back, transform.position);
		Ray ray = Method00581().ScreenPointToRay(vector2_135);
		float enter;
		if (!plane.Raycast(ray, out enter))
		{
			return Method00578();
		}
		return Method03901(transform.InverseTransformPoint(ray.GetPoint(enter)));
	}

	public virtual void Method03893()
	{
		flag278 = false;
		bool flag = false;
		if (mFG != null)
		{
			MonoBehaviour119 monoBehaviour119_2 = mFG as MonoBehaviour119;
			if (Method03903())
			{
				if (monoBehaviour119_2 != null && monoBehaviour119_2.Method02787() == MonoBehaviour119.Enum028.Filled)
				{
					if (monoBehaviour119_2.Method02791() == MonoBehaviour119.Enum029.Horizontal || monoBehaviour119_2.Method02791() == MonoBehaviour119.Enum029.Vertical)
					{
						monoBehaviour119_2.Method02792(MonoBehaviour119.Enum029.Horizontal);
						monoBehaviour119_2.Method02798(Method03899());
					}
					monoBehaviour119_2.Method02794(Method00578());
				}
				else
				{
					mFG.Method05467((!Method03899()) ? new Vector4(0f, 0f, Method00578(), 1f) : new Vector4(1f - Method00578(), 0f, 1f, 1f));
					mFG.enabled = true;
					flag = Method00578() < 0.001f;
				}
			}
			else if (monoBehaviour119_2 != null && monoBehaviour119_2.Method02787() == MonoBehaviour119.Enum028.Filled)
			{
				if (monoBehaviour119_2.Method02791() == MonoBehaviour119.Enum029.Horizontal || monoBehaviour119_2.Method02791() == MonoBehaviour119.Enum029.Vertical)
				{
					monoBehaviour119_2.Method02792(MonoBehaviour119.Enum029.Vertical);
					monoBehaviour119_2.Method02798(Method03899());
				}
				monoBehaviour119_2.Method02794(Method00578());
			}
			else
			{
				mFG.Method05467((!Method03899()) ? new Vector4(0f, 0f, 1f, Method00578()) : new Vector4(0f, 1f - Method00578(), 1f, 1f));
				mFG.enabled = true;
				flag = Method00578() < 0.001f;
			}
		}
		if (transform69 != null && (mFG != null || mBG != null))
		{
			Vector3[] array = ((!(mFG != null)) ? mBG.Method00914() : mFG.Method00914());
			Vector4 vector = ((!(mFG != null)) ? mBG.Method03866() : mFG.Method03866());
			array[0].x += vector.x;
			array[1].x += vector.x;
			array[2].x -= vector.z;
			array[3].x -= vector.z;
			array[0].y += vector.y;
			array[1].y -= vector.w;
			array[2].y -= vector.w;
			array[3].y += vector.y;
			Transform transform = ((!(mFG != null)) ? mBG.Method00902() : mFG.Method00902());
			for (int i = 0; i < 4; i++)
			{
				array[i] = transform.TransformPoint(array[i]);
			}
			if (Method03903())
			{
				Vector3 vector2 = Vector3.Lerp(array[0], array[1], 0.5f);
				Vector3 to = Vector3.Lerp(array[2], array[3], 0.5f);
				Method03894(Vector3.Lerp(vector2, to, (!Method03899()) ? Method00578() : (1f - Method00578())));
			}
			else
			{
				Vector3 vector3 = Vector3.Lerp(array[0], array[3], 0.5f);
				Vector3 to2 = Vector3.Lerp(array[1], array[2], 0.5f);
				Method03894(Vector3.Lerp(vector3, to2, (!Method03899()) ? Method00578() : (1f - Method00578())));
			}
		}
		if (flag)
		{
			mFG.enabled = false;
		}
	}

	protected void OnValidate()
	{
		if (Class147.Method01027(this))
		{
			Method03129();
			flag278 = true;
			float num = Mathf.Clamp01(mValue);
			if (mValue != num)
			{
				mValue = num;
			}
			if (number382 < 0)
			{
				number382 = 0;
			}
			else if (number382 > 21)
			{
				number382 = 21;
			}
			Method03893();
		}
		else
		{
			float num2 = Mathf.Clamp01(mValue);
			if (mValue != num2)
			{
				mValue = num2;
			}
			if (number382 < 0)
			{
				number382 = 0;
			}
			else if (number382 > 21)
			{
				number382 = 21;
			}
		}
	}

	protected void Method03894(Vector3 vector3_302)
	{
		Transform parent = transform69.parent;
		if (parent != null)
		{
			vector3_302 = parent.InverseTransformPoint(vector3_302);
			vector3_302.x = Mathf.Round(vector3_302.x);
			vector3_302.y = Mathf.Round(vector3_302.y);
			vector3_302.z = 0f;
			if (Vector3.Distance(transform69.localPosition, vector3_302) > 0.001f)
			{
				transform69.localPosition = vector3_302;
			}
		}
		else if (Vector3.Distance(transform69.position, vector3_302) > 1E-05f)
		{
			transform69.position = vector3_302;
		}
	}

	public void Method02792(Enum048 enum048_1)
	{
		if (mFill != enum048_1)
		{
			mFill = enum048_1;
			if (flag277)
			{
				Method03893();
			}
		}
	}

	protected virtual void Method00752()
	{
	}

	public void Start()
	{
		if (flag277)
		{
			return;
		}
		flag277 = true;
		Method03129();
		if (Application.isPlaying)
		{
			if (mBG != null)
			{
				mBG.flag410 = true;
			}
			Method00752();
			if (monoBehaviour186_5 == null && listOfEventDelegate22 != null)
			{
				monoBehaviour186_5 = this;
				EventDelegate.Method00214(listOfEventDelegate22);
				monoBehaviour186_5 = null;
			}
		}
		Method03893();
	}

	public void Method00392()
	{
		if (flag277)
		{
			return;
		}
		flag277 = false;
		Method03129();
		if (Application.isPlaying)
		{
			if (mBG != null)
			{
				mBG.flag410 = false;
			}
			Method00752();
			if (monoBehaviour186_5 == null && listOfEventDelegate22 != null)
			{
				monoBehaviour186_5 = this;
				EventDelegate.Method00214(listOfEventDelegate22);
				monoBehaviour186_5 = null;
			}
		}
		Method03893();
	}

	public MonoBehaviour301 Method03895()
	{
		return mBG;
	}

	public MonoBehaviour301 Method03896()
	{
		return mFG;
	}

	protected void Update()
	{
		if (flag278)
		{
			Method03893();
		}
	}

	[SpecialName]
	protected bool Method03897()
	{
		return mFill != Enum048.LeftToRight && mFill == Enum048.LeftToRight;
	}

	public void Method03898(MonoBehaviour301 monoBehaviour301_37)
	{
		if (mBG != monoBehaviour301_37)
		{
			mBG = monoBehaviour301_37;
			flag278 = true;
		}
	}

	protected bool Method03899()
	{
		return mFill == Enum048.RightToLeft || mFill == Enum048.TopToBottom;
	}

	public void Method00345()
	{
		if (flag277)
		{
			return;
		}
		flag277 = true;
		Method03129();
		if (Application.isPlaying)
		{
			if (mBG != null)
			{
				mBG.flag410 = true;
			}
			Method00752();
			if (monoBehaviour186_5 == null && listOfEventDelegate22 != null)
			{
				monoBehaviour186_5 = this;
				EventDelegate.Method00214(listOfEventDelegate22);
				monoBehaviour186_5 = null;
			}
		}
		Method03893();
	}

	public virtual void Method02452(Vector2 vector2_136)
	{
		if (base.enabled)
		{
			switch (mFill)
			{
			case Enum048.LeftToRight:
			{
				float iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI4 = Mathf.Clamp01(mValue + vector2_136.x);
				Method00577(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI4);
				mValue = iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI4;
				break;
			}
			case Enum048.RightToLeft:
			{
				float iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3 = Mathf.Clamp01(mValue - vector2_136.x);
				Method00577(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3);
				mValue = iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3;
				break;
			}
			case Enum048.BottomToTop:
			{
				float iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = Mathf.Clamp01(mValue + vector2_136.y);
				Method00577(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
				mValue = iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2;
				break;
			}
			case Enum048.TopToBottom:
			{
				float number3452 = Mathf.Clamp01(mValue - vector2_136.y);
				Method00577(number3452);
				mValue = number3452;
				break;
			}
			}
		}
	}

	public float Method00911()
	{
		if (mFG != null)
		{
			return mFG.Method00911();
		}
		if (mBG != null)
		{
			return mBG.Method00911();
		}
		return 1f;
	}

	public void Method00577(float number1968)
	{
		Method00210(number1968);
	}

	[SpecialName]
	public Enum048 Method03900()
	{
		return mFill;
	}

	protected virtual float Method03901(Vector2 vector2_137)
	{
		if (mFG != null)
		{
			Vector3[] array = mFG.Method00914();
			Vector3 vector = array[2] - array[0];
			if (Method03903())
			{
				float num = (vector2_137.x - array[0].x) / vector.x;
				return (!Method03899()) ? num : (1f - num);
			}
			float num2 = (vector2_137.y - array[0].y) / vector.y;
			return (!Method03899()) ? num2 : (1f - num2);
		}
		return Method00578();
	}

	public void Method03902(MonoBehaviour301 monoBehaviour301_38)
	{
		if (mFG != monoBehaviour301_38)
		{
			mFG = monoBehaviour301_38;
			flag278 = true;
		}
	}

	protected bool Method03903()
	{
		return mFill == Enum048.LeftToRight || mFill == Enum048.RightToLeft;
	}

	public Enum048 Method02791()
	{
		return mFill;
	}

	[SpecialName]
	public Enum048 Method03904()
	{
		return mFill;
	}

	protected virtual void Method03129()
	{
	}

	public Transform Method00902()
	{
		if (transform70 == null)
		{
			transform70 = base.transform;
		}
		return transform70;
	}

	public void Method00210(float number1969, bool flag999 = true)
	{
		number1969 = Mathf.Clamp01(number1969);
		if (mValue == number1969)
		{
			return;
		}
		float num = Method00578();
		mValue = number1969;
		if (flag277 && num != Method00578())
		{
			if (flag999 && Class147.Method01027(this) && EventDelegate.Method00216(listOfEventDelegate22))
			{
				monoBehaviour186_5 = this;
				EventDelegate.Method00214(listOfEventDelegate22);
				monoBehaviour186_5 = null;
			}
			Method03893();
		}
	}

	public Camera Method00581()
	{
		if (camera13 == null)
		{
			camera13 = Class147.Method03060(base.gameObject.layer);
		}
		return camera13;
	}
}
