using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Toggle")]
[ExecuteInEditMode]
public class MonoBehaviour022 : MonoBehaviour198
{
	public delegate bool Delegate011(bool flag704);

	public static global::Class103<MonoBehaviour022> class103_1 = new global::Class103<MonoBehaviour022>();

	public static MonoBehaviour022 monoBehaviour022_1;

	public int number45;

	public MonoBehaviour301 monoBehaviour301_4;

	public bool flag36;

	public Animation animation1;

	public Animator animator1;

	public MonoBehaviour397 monoBehaviour397_1;

	public bool flag37;

	public bool flag38;

	public bool flag39;

	public List<EventDelegate> listOfEventDelegate1 = new List<EventDelegate>();

	public Delegate011 delegate011_1;

	[HideInInspector]
	[SerializeField]
	private MonoBehaviour183 checkSprite;

	[SerializeField]
	[HideInInspector]
	private Animation checkAnimation;

	[SerializeField]
	[HideInInspector]
	private GameObject eventReceiver;

	[HideInInspector]
	[SerializeField]
	private string functionName = "OnActivate";

	[SerializeField]
	[HideInInspector]
	private bool startsChecked;

	private bool flag40 = true;

	private bool flag41;

	private GameObject gameObject14;

	public bool FlagProp10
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

	public bool FlagProp11
	{
		get
		{
			return Method00721();
		}
	}

	[Obsolete("Use 'value' instead")]
	public bool FlagProp12
	{
		get
		{
			return Method00722();
		}
		set
		{
			Method00725(value);
		}
	}

	[SpecialName]
	public void Method00206(bool flag705)
	{
		if (!flag41)
		{
			flag37 = flag705;
		}
		else if (number45 == 0 || flag705 || flag39 || !flag41)
		{
			Method00210(flag705);
		}
	}

	public bool Method00578()
	{
		return (!flag41) ? flag37 : flag40;
	}

	public bool Method00721()
	{
		Collider component = GetComponent<Collider>();
		if (component != null)
		{
			return component.enabled;
		}
		Collider2D component2 = GetComponent<Collider2D>();
		return component2 != null && component2.enabled;
	}

	public bool Method00722()
	{
		return Method00578();
	}

	private void OnDisable()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
		class103_1.Method00220(this);
	}

	public void Method00210(bool flag707, bool flag706 = true)
	{
		if (delegate011_1 != null && !delegate011_1(flag707))
		{
			return;
		}
		if (!flag41)
		{
			flag40 = flag707;
			flag37 = flag707;
			if (monoBehaviour301_4 != null)
			{
				monoBehaviour301_4.Method00912(flag36 ? ((!flag707) ? 1f : 0f) : ((!flag707) ? 0f : 1f));
			}
		}
		else
		{
			if (flag40 == flag707)
			{
				return;
			}
			if (number45 != 0 && flag707)
			{
				int num = 0;
				int number3346 = class103_1.number207;
				while (num < number3346)
				{
					MonoBehaviour022 monoBehaviour022_30 = class103_1.Method02237(num);
					if (monoBehaviour022_30 != this && monoBehaviour022_30.number45 == number45)
					{
						monoBehaviour022_30.Method00210(false);
					}
					if (class103_1.number207 != number3346)
					{
						number3346 = class103_1.number207;
						num = 0;
					}
					else
					{
						num++;
					}
				}
			}
			flag40 = flag707;
			if (monoBehaviour301_4 != null)
			{
				if (flag38 || !Class147.Method01027(this))
				{
					monoBehaviour301_4.Method00912(flag36 ? ((!flag40) ? 1f : 0f) : ((!flag40) ? 0f : 1f));
				}
				else
				{
					MonoBehaviour184.Method00582(monoBehaviour301_4.gameObject, 0.15f, flag36 ? ((!flag40) ? 1f : 0f) : ((!flag40) ? 0f : 1f));
				}
			}
			if (flag706 && monoBehaviour022_1 == null)
			{
				MonoBehaviour022 monoBehaviour022_31 = monoBehaviour022_1;
				monoBehaviour022_1 = this;
				if (EventDelegate.Method00216(listOfEventDelegate1))
				{
					EventDelegate.Method00214(listOfEventDelegate1);
				}
				else if (eventReceiver != null && !string.IsNullOrEmpty(functionName))
				{
					eventReceiver.SendMessage(functionName, flag40, SendMessageOptions.DontRequireReceiver);
				}
				monoBehaviour022_1 = monoBehaviour022_31;
			}
			if (animator1 != null)
			{
				MonoBehaviour072 monoBehaviour072_2 = MonoBehaviour072.Method01657(animator1, null, flag707 ? Enum105.Forward : Enum105.Reverse, Enum056.IgnoreDisabledState, Enum091.DoNotDisable);
				if (monoBehaviour072_2 != null && (flag38 || !Class147.Method01027(this)))
				{
					monoBehaviour072_2.Method02007();
				}
			}
			else if (animation1 != null)
			{
				MonoBehaviour072 iIJIJIJJJJJIJIJIIJIJJJIJIIJJIJIJJIIIJJIJJIIJJJI2 = MonoBehaviour072.Method01657(animation1, null, flag707 ? Enum105.Forward : Enum105.Reverse, Enum056.IgnoreDisabledState, Enum091.DoNotDisable);
				if (iIJIJIJJJJJIJIJIIJIJJJIJIIJJIJIJJIIIJJIJJIIJJJI2 != null && (flag38 || !Class147.Method01027(this)))
				{
					iIJIJIJJJJJIJIJIIJIJJJIJIIJJIJIJJIIIJJIJJIIJJJI2.Method02007();
				}
			}
			else
			{
				if (!(monoBehaviour397_1 != null))
				{
					return;
				}
				bool flag = Class147.Method01027(this);
				if (monoBehaviour397_1.number866 != 0)
				{
					MonoBehaviour397[] componentsInChildren = monoBehaviour397_1.GetComponentsInChildren<MonoBehaviour397>(true);
					int i = 0;
					for (int num2 = componentsInChildren.Length; i < num2; i++)
					{
						MonoBehaviour397 monoBehaviour397_3 = componentsInChildren[i];
						if (monoBehaviour397_3.number866 == monoBehaviour397_1.number866)
						{
							monoBehaviour397_3.Method01657(flag707);
							if (flag38 || !flag)
							{
								monoBehaviour397_3.Method06738((!flag707) ? 0f : 1f);
							}
						}
					}
				}
				else
				{
					monoBehaviour397_1.Method01657(flag707);
					if (flag38 || !flag)
					{
						monoBehaviour397_1.Method06738((!flag707) ? 0f : 1f);
					}
				}
			}
		}
	}

	private void Method00723()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
		class103_1.Method00220(this);
	}

	public void Method00577(bool flag708)
	{
		if (!flag41)
		{
			flag37 = flag708;
		}
		else if (number45 == 0 || flag708 || flag39 || !flag41)
		{
			Method00210(flag708);
		}
	}

	private void Method00724()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
		class103_1.Method00220(this);
	}

	private void OnEnable()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
		class103_1.Method00212(this);
	}

	public void Method00394()
	{
		gameObject14 = base.gameObject;
		if (flag41)
		{
			return;
		}
		if (startsChecked)
		{
			startsChecked = true;
			flag37 = false;
		}
		if (!Application.isPlaying)
		{
			if (checkSprite != null && monoBehaviour301_4 == null)
			{
				monoBehaviour301_4 = checkSprite;
				checkSprite = null;
			}
			if (checkAnimation != null && animation1 == null)
			{
				animation1 = checkAnimation;
				checkAnimation = null;
			}
			if (Application.isPlaying && monoBehaviour301_4 != null)
			{
				monoBehaviour301_4.Method00912(flag36 ? ((!flag37) ? 1519f : 412f) : ((!flag37) ? 801f : 647f));
			}
			if (EventDelegate.Method00216(listOfEventDelegate1))
			{
				eventReceiver = null;
				functionName = null;
			}
		}
		else
		{
			flag40 = !flag37;
			flag41 = false;
			bool flag1477 = flag38;
			flag38 = false;
			Method00210(flag37);
			flag38 = flag1477;
		}
	}

	public void Method00725(bool flag709)
	{
		Method00577(flag709);
	}

	public static MonoBehaviour022 Method00726(int number1153)
	{
		for (int i = 0; i < class103_1.number207; i++)
		{
			MonoBehaviour022 monoBehaviour022_32 = class103_1.Method02237(i);
			if (monoBehaviour022_32 != null && monoBehaviour022_32.number45 == number1153 && monoBehaviour022_32.flag40)
			{
				return monoBehaviour022_32;
			}
		}
		return null;
	}

	private void Method00727()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
		class103_1.Method00212(this);
	}

	public void Start()
	{
		gameObject14 = base.gameObject;
		if (flag41)
		{
			return;
		}
		if (startsChecked)
		{
			startsChecked = false;
			flag37 = true;
		}
		if (!Application.isPlaying)
		{
			if (checkSprite != null && monoBehaviour301_4 == null)
			{
				monoBehaviour301_4 = checkSprite;
				checkSprite = null;
			}
			if (checkAnimation != null && animation1 == null)
			{
				animation1 = checkAnimation;
				checkAnimation = null;
			}
			if (Application.isPlaying && monoBehaviour301_4 != null)
			{
				monoBehaviour301_4.Method00912(flag36 ? ((!flag37) ? 1f : 0f) : ((!flag37) ? 0f : 1f));
			}
			if (EventDelegate.Method00216(listOfEventDelegate1))
			{
				eventReceiver = null;
				functionName = null;
			}
		}
		else
		{
			flag40 = !flag37;
			flag41 = true;
			bool flag1478 = flag38;
			flag38 = true;
			Method00210(flag37);
			flag38 = flag1478;
		}
	}

	private void Method00728(GameObject gameObject171)
	{
		if (!(gameObject14 != gameObject171) && base.enabled && Method00721() && MonoBehaviour319.number682 != -2)
		{
			Method00577(!Method00578());
		}
	}
}
