using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class MonoBehaviour397 : MonoBehaviour
{
	[Attribute007]
	public enum Enum093
	{
		Linear = 0,
		EaseIn = 1,
		EaseOut = 2,
		EaseInOut = 3,
		BounceIn = 4,
		BounceOut = 5
	}

	[Attribute007]
	public enum Enum094
	{
		Once = 0,
		Loop = 1,
		PingPong = 2
	}

	public static MonoBehaviour397 monoBehaviour397_2;

	[HideInInspector]
	public Enum093 enum093_1;

	[HideInInspector]
	public Enum094 enum094_1;

	[HideInInspector]
	public AnimationCurve animationCurve5 = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

	[HideInInspector]
	public bool flag561 = true;

	[HideInInspector]
	public float number864;

	[HideInInspector]
	public float number865 = 1f;

	[HideInInspector]
	public bool flag562;

	[HideInInspector]
	public int number866;

	[Tooltip("By default, Update() will be used for tweening. Setting this to 'true' will make the tween happen in FixedUpdate() insted.")]
	public bool flag563;

	[HideInInspector]
	public List<EventDelegate> listOfEventDelegate25 = new List<EventDelegate>();

	[HideInInspector]
	public GameObject gameObject154;

	[HideInInspector]
	public string text268;

	[NonSerialized]
	public float number867 = 1f;

	private bool flag564;

	private float number868;

	private float number869;

	private float number870 = 1000f;

	private float number871;

	private List<EventDelegate> listOfEventDelegate26;

	public float NumberProp129
	{
		get
		{
			return Method06736();
		}
	}

	public float NumberProp130
	{
		get
		{
			return Method06737();
		}
		set
		{
			Method06738(value);
		}
	}

	public Enum105 Enum105Prop1
	{
		get
		{
			return Method06739();
		}
	}

	public float Method06736()
	{
		if (number865 == 0f)
		{
			return 1000f;
		}
		if (number869 != number865)
		{
			number869 = number865;
			number870 = Mathf.Abs(1f / number865) * Mathf.Sign(number870);
		}
		return number870;
	}

	public float Method06737()
	{
		return number871;
	}

	public void Method06738(float number2874)
	{
		number871 = Mathf.Clamp01(number2874);
	}

	public Enum105 Method06739()
	{
		return (!(Method06736() < 0f)) ? Enum105.Forward : Enum105.Reverse;
	}

	private void Reset()
	{
		if (!flag564)
		{
			Method00574();
			Method00580();
		}
	}

	protected virtual void Start()
	{
		Method06740();
	}

	protected void Update()
	{
		if (!flag563)
		{
			Method06740();
		}
	}

	protected void FixedUpdate()
	{
		if (flag563)
		{
			Method06740();
		}
	}

	protected void Method06740()
	{
		float num = ((!flag561 || flag563) ? Time.deltaTime : Time.unscaledDeltaTime);
		float num2 = ((!flag561 || flag563) ? Time.time : Time.unscaledTime);
		if (!flag564)
		{
			num = 0f;
			flag564 = true;
			number868 = num2 + number864;
		}
		if (num2 < number868)
		{
			return;
		}
		number871 += ((number865 != 0f) ? (Method06736() * num * number867) : 1f);
		if (enum094_1 == Enum094.Loop)
		{
			if (number871 > 1f)
			{
				number871 -= Mathf.Floor(number871);
			}
		}
		else if (enum094_1 == Enum094.PingPong)
		{
			if (number871 > 1f)
			{
				number871 = 1f - (number871 - Mathf.Floor(number871));
				number870 = 0f - number870;
			}
			else if (number871 < 0f)
			{
				number871 = 0f - number871;
				number871 -= Mathf.Floor(number871);
				number870 = 0f - number870;
			}
		}
		if (enum094_1 == Enum094.Once && (number865 == 0f || number871 > 1f || number871 < 0f))
		{
			number871 = Mathf.Clamp01(number871);
			Method02713(number871, true);
			base.enabled = false;
			if (!(monoBehaviour397_2 != this))
			{
				return;
			}
			MonoBehaviour397 monoBehaviour397_7 = monoBehaviour397_2;
			monoBehaviour397_2 = this;
			if (listOfEventDelegate25 != null)
			{
				listOfEventDelegate26 = listOfEventDelegate25;
				listOfEventDelegate25 = new List<EventDelegate>();
				EventDelegate.Method00214(listOfEventDelegate26);
				for (int i = 0; i < listOfEventDelegate26.Count; i++)
				{
					EventDelegate eventDelegate = listOfEventDelegate26[i];
					if (eventDelegate != null && !eventDelegate.oneShot)
					{
						EventDelegate.Method00212(listOfEventDelegate25, eventDelegate, eventDelegate.oneShot);
					}
				}
				listOfEventDelegate26 = null;
			}
			if (gameObject154 != null && !string.IsNullOrEmpty(text268))
			{
				gameObject154.SendMessage(text268, this, SendMessageOptions.DontRequireReceiver);
			}
			monoBehaviour397_2 = monoBehaviour397_7;
		}
		else
		{
			Method02713(number871, false);
		}
	}

	public void Method06741(EventDelegate.Delegate001 delegate001_13)
	{
		EventDelegate.Method00210(listOfEventDelegate25, delegate001_13);
	}

	public void Method06741(EventDelegate eventDelegate6)
	{
		EventDelegate.Method00210(listOfEventDelegate25, eventDelegate6);
	}

	public void Method06742(EventDelegate.Delegate001 delegate001_14)
	{
		EventDelegate.Method00212(listOfEventDelegate25, delegate001_14);
	}

	public void Method06742(EventDelegate eventDelegate7)
	{
		EventDelegate.Method00212(listOfEventDelegate25, eventDelegate7);
	}

	public void Method06743(EventDelegate eventDelegate8)
	{
		if (listOfEventDelegate25 != null)
		{
			listOfEventDelegate25.Remove(eventDelegate8);
		}
		if (listOfEventDelegate26 != null)
		{
			listOfEventDelegate26.Remove(eventDelegate8);
		}
	}

	private void OnDisable()
	{
		flag564 = false;
	}

	public void Method02007()
	{
		if (base.enabled)
		{
			Method02713((!(number870 > 0f)) ? 0f : 1f, true);
			base.enabled = false;
		}
	}

	public void Method02713(float number2875, bool flag1345)
	{
		float num = Mathf.Clamp01(number2875);
		if (enum093_1 == Enum093.EaseIn)
		{
			num = 1f - Mathf.Sin((float)Math.PI / 2f * (1f - num));
			if (flag562)
			{
				num *= num;
			}
		}
		else if (enum093_1 == Enum093.EaseOut)
		{
			num = Mathf.Sin((float)Math.PI / 2f * num);
			if (flag562)
			{
				num = 1f - num;
				num = 1f - num * num;
			}
		}
		else if (enum093_1 == Enum093.EaseInOut)
		{
			num -= Mathf.Sin(num * ((float)Math.PI * 2f)) / ((float)Math.PI * 2f);
			if (flag562)
			{
				num = num * 2f - 1f;
				float num2 = Mathf.Sign(num);
				num = 1f - Mathf.Abs(num);
				num = 1f - num * num;
				num = num2 * num * 0.5f + 0.5f;
			}
		}
		else if (enum093_1 == Enum093.BounceIn)
		{
			num = Method06744(num);
		}
		else if (enum093_1 == Enum093.BounceOut)
		{
			num = 1f - Method06744(1f - num);
		}
		Method00571((animationCurve5 == null) ? num : animationCurve5.Evaluate(num), flag1345);
	}

	private float Method06744(float number2876)
	{
		number2876 = ((number2876 < 0.363636f) ? (7.5685f * number2876 * number2876) : ((number2876 < 0.727272f) ? (7.5625f * (number2876 -= 0.545454f) * number2876 + 0.75f) : ((!(number2876 < 0.90909f)) ? (7.5625f * (number2876 -= 0.9545454f) * number2876 + 63f / 64f) : (7.5625f * (number2876 -= 0.818181f) * number2876 + 0.9375f))));
		return number2876;
	}

	[Obsolete("Use PlayForward() instead")]
	public void Method01657()
	{
		Method01657(true);
	}

	public void Method03789()
	{
		Method01657(true);
	}

	public void Method03793()
	{
		Method01657(false);
	}

	public virtual void Method01657(bool flag1346)
	{
		number870 = Mathf.Abs(Method06736());
		if (!flag1346)
		{
			number870 = 0f - number870;
		}
		if (!base.enabled)
		{
			base.enabled = true;
			flag564 = false;
		}
		Method06740();
	}

	public void Method04937()
	{
		flag564 = false;
		number871 = ((!(Method06736() < 0f)) ? 0f : 1f);
		Method02713(number871, false);
	}

	public void Method00649()
	{
		if (number871 > 0f)
		{
			number870 = 0f - Method06736();
		}
		else
		{
			number870 = Mathf.Abs(Method06736());
		}
		base.enabled = true;
	}

	protected abstract void Method00571(float number2877, bool flag1347);

	public static T Method00582<T>(GameObject gameObject364, float number2878, float number2879 = 0f) where T : MonoBehaviour397
	{
		T val = gameObject364.GetComponent<T>();
		if (val != null && val.number866 != 0)
		{
			val = (T)null;
			T[] components = gameObject364.GetComponents<T>();
			int i = 0;
			for (int num = components.Length; i < num; i++)
			{
				val = components[i];
				if (val != null && val.number866 == 0)
				{
					break;
				}
				val = (T)null;
			}
		}
		if (val == null)
		{
			val = gameObject364.AddComponent<T>();
			if (val == null)
			{
				Debug.LogError(string.Concat("Unable to add ", typeof(T), " to ", Class147.Method03058(gameObject364)), gameObject364);
				return (T)null;
			}
		}
		val.flag564 = false;
		val.number871 = 0f;
		val.number865 = number2878;
		val.number869 = number2878;
		val.number864 = number2879;
		val.number870 = ((!(number2878 > 0f)) ? 1000f : Mathf.Abs(1f / number2878));
		val.enum094_1 = Enum094.Once;
		val.animationCurve5 = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));
		val.gameObject154 = null;
		val.text268 = null;
		val.listOfEventDelegate25.Clear();
		if (val.listOfEventDelegate26 != null)
		{
			val.listOfEventDelegate26.Clear();
		}
		val.enabled = true;
		return val;
	}

	public virtual void Method00574()
	{
	}

	public virtual void Method00580()
	{
	}
}
