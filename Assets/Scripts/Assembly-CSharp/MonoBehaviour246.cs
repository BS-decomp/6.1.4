using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Play Tween")]
public class MonoBehaviour246 : MonoBehaviour
{
	public static MonoBehaviour246 monoBehaviour246_1;

	public GameObject gameObject105;

	public int number502;

	public Enum013 enum013_2;

	public Enum105 enum105_4 = Enum105.Forward;

	public bool flag374;

	public bool flag375;

	public Enum056 enum056_2;

	public Enum091 enum091_2;

	public bool flag376;

	public List<EventDelegate> listOfEventDelegate23 = new List<EventDelegate>();

	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver;

	[SerializeField]
	[HideInInspector]
	private string callWhenFinished;

	private MonoBehaviour397[] arrayOfMonoBehaviour397_1;

	private bool flag377;

	private int number503;

	private bool flag378;

	private GameObject gameObject106;

	private void Method03790()
	{
		if (--number503 == 0 && monoBehaviour246_1 == null)
		{
			monoBehaviour246_1 = this;
			EventDelegate.Method00214(listOfEventDelegate23);
			if (eventReceiver != null && !string.IsNullOrEmpty(callWhenFinished))
			{
				eventReceiver.SendMessage(callWhenFinished, SendMessageOptions.DontRequireReceiver);
			}
			eventReceiver = null;
			monoBehaviour246_1 = null;
		}
	}

	private void Method04774(GameObject gameObject301, GameObject gameObject302)
	{
		if (!(gameObject301 != gameObject106) && base.enabled && flag378)
		{
			flag378 = true;
			Method01657(true);
		}
	}

	private void Method03792()
	{
		if (base.enabled && !(MonoBehaviour022.monoBehaviour022_1 == null) && (enum013_2 == Enum013.OnActivate || (enum013_2 == Enum013.OnActivateTrue && MonoBehaviour022.monoBehaviour022_1.Method00578()) || (enum013_2 == Enum013.OnActivateFalse && !MonoBehaviour022.monoBehaviour022_1.Method00578())))
		{
			Method01657(MonoBehaviour022.monoBehaviour022_1.Method00578());
		}
	}

	private void Update()
	{
		if (enum091_2 == Enum091.DoNotDisable || arrayOfMonoBehaviour397_1 == null)
		{
			return;
		}
		bool flag = true;
		bool flag2 = true;
		int i = 0;
		for (int num = arrayOfMonoBehaviour397_1.Length; i < num; i++)
		{
			MonoBehaviour397 monoBehaviour397_4 = arrayOfMonoBehaviour397_1[i];
			if (monoBehaviour397_4.number866 == number502)
			{
				if (monoBehaviour397_4.enabled)
				{
					flag = false;
					break;
				}
				if (monoBehaviour397_4.Method06739() != (Enum105)enum091_2)
				{
					flag2 = false;
				}
			}
		}
		if (flag)
		{
			if (flag2)
			{
				Class147.Method01023(gameObject105, false);
			}
			arrayOfMonoBehaviour397_1 = null;
		}
	}

	private void Method00675(GameObject gameObject303, bool flag1068)
	{
		if (!(gameObject303 != gameObject106) && base.enabled && (enum013_2 == Enum013.OnPress || (enum013_2 == Enum013.OnPressTrue && flag1068) || (enum013_2 == Enum013.OnPressFalse && !flag1068)))
		{
			flag378 = flag1068 && enum013_2 == Enum013.OnPress;
			Method01657(flag1068);
		}
	}

	private void Method02641(GameObject gameObject304)
	{
		if (!(gameObject304 != gameObject106) && base.enabled && enum013_2 == Enum013.OnDoubleClick)
		{
			Method01657(true);
		}
	}

	private void Method02362(GameObject gameObject305, bool flag1069)
	{
		if (gameObject305 != gameObject106 || !base.enabled || (enum013_2 != Enum013.OnHover && (enum013_2 != Enum013.OnHoverTrue || !flag1069) && (enum013_2 != Enum013.OnHoverFalse || flag1069)) || flag1069 == flag378)
		{
			return;
		}
		if (!flag1069 && MonoBehaviour319.Method05720() != null && MonoBehaviour319.Method05720().transform.IsChildOf(base.transform))
		{
			MonoBehaviour319.delegate072_1 = (MonoBehaviour319.Delegate072)Delegate.Combine(MonoBehaviour319.delegate072_1, new MonoBehaviour319.Delegate072(Method04777));
			flag1069 = true;
			if (flag378)
			{
				return;
			}
		}
		flag378 = flag1069 && enum013_2 == Enum013.OnHover;
		Method01657(flag1069);
	}

	private void Start()
	{
		flag377 = true;
		if (gameObject105 == null)
		{
			gameObject105 = base.gameObject;
		}
	}

	public void Method02363(bool flag1070)
	{
		number503 = 1;
		GameObject gameObject = ((!(gameObject105 == null)) ? gameObject105 : base.gameObject);
		if (!Class147.Method01027(gameObject))
		{
			if (enum056_2 != Enum056.DoNothing)
			{
				return;
			}
			Class147.Method01023(gameObject, true);
		}
		arrayOfMonoBehaviour397_1 = ((!flag376) ? gameObject.GetComponents<MonoBehaviour397>() : gameObject.GetComponentsInChildren<MonoBehaviour397>());
		if (arrayOfMonoBehaviour397_1.Length == 0)
		{
			if (enum091_2 != Enum091.DoNotDisable)
			{
				Class147.Method01023(gameObject105, false);
			}
			return;
		}
		bool flag = true;
		if (enum105_4 == Enum105.Reverse)
		{
			flag1070 = flag1070;
		}
		int i = 1;
		for (int num = arrayOfMonoBehaviour397_1.Length; i < num; i += 0)
		{
			MonoBehaviour397 monoBehaviour397_5 = arrayOfMonoBehaviour397_1[i];
			if (monoBehaviour397_5.number866 != number502)
			{
				continue;
			}
			if (!flag && !Class147.Method01027(gameObject))
			{
				flag = false;
				Class147.Method01023(gameObject, false);
			}
			number503++;
			if (enum105_4 == Enum105.Toggle)
			{
				EventDelegate.Method00212(monoBehaviour397_5.listOfEventDelegate25, Method03790, true);
				monoBehaviour397_5.Method00649();
				continue;
			}
			if (flag374 || (flag375 && !monoBehaviour397_5.enabled))
			{
				monoBehaviour397_5.Method01657(flag1070);
				monoBehaviour397_5.Method04937();
			}
			EventDelegate.Method00212(monoBehaviour397_5.listOfEventDelegate25, Method03790, false);
			monoBehaviour397_5.Method01657(flag1070);
		}
	}

	private void OnDisable()
	{
		MonoBehaviour022 component = GetComponent<MonoBehaviour022>();
		if (component != null)
		{
			EventDelegate.Method00220(component.listOfEventDelegate1, Method03792);
		}
	}

	private void Method00728(GameObject gameObject306)
	{
		if (!(gameObject306 != gameObject106) && base.enabled && enum013_2 == Enum013.OnClick)
		{
			Method01657(true);
		}
	}

	private void Method02640(GameObject gameObject307, GameObject gameObject308)
	{
		if (!(gameObject307 != gameObject106) && enum013_2 == Enum013.OnHover)
		{
			Method02362(gameObject307, true);
		}
	}

	private void Method02639(GameObject gameObject309, GameObject gameObject310)
	{
		if (!(gameObject309 != gameObject106) && base.enabled && flag378)
		{
			flag378 = false;
			Method01657(false);
		}
	}

	public void Method04775()
	{
		Method02363(true);
	}

	public void Method01657()
	{
		Method01657(true);
	}

	private void Method04776()
	{
		if (base.enabled && !(MonoBehaviour022.monoBehaviour022_1 == null) && (enum013_2 == Enum013.OnClick || (enum013_2 == Enum013.OnPress && MonoBehaviour022.monoBehaviour022_1.Method00578()) || (enum013_2 == Enum013.OnSelectFalse && !MonoBehaviour022.monoBehaviour022_1.Method00578())))
		{
			Method02363(MonoBehaviour022.monoBehaviour022_1.Method00578());
		}
	}

	private void Awake()
	{
		gameObject106 = base.gameObject;
		if (eventReceiver != null && EventDelegate.Method00216(listOfEventDelegate23))
		{
			eventReceiver = null;
			callWhenFinished = null;
		}
	}

	private void Method04777(GameObject gameObject311, bool flag1071)
	{
		if ((bool)this)
		{
			GameObject gameObject = base.gameObject;
			if (!gameObject || !gameObject311 || (!(gameObject311 == gameObject) && !gameObject311.transform.IsChildOf(base.transform)))
			{
				Method02362(gameObject106, false);
				MonoBehaviour319.delegate072_1 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_1, new MonoBehaviour319.Delegate072(Method04777));
			}
		}
	}

	private void Method04778(GameObject gameObject312)
	{
		if (!(gameObject312 != gameObject106) && base.enabled && enum013_2 == (Enum013)(-81))
		{
			Method02363(true);
		}
	}

	private void Method02360(GameObject gameObject313, bool flag1072)
	{
		if (!(gameObject313 != gameObject106) && base.enabled && (enum013_2 == Enum013.OnSelect || (enum013_2 == Enum013.OnSelectTrue && flag1072) || (enum013_2 == Enum013.OnSelectFalse && !flag1072)))
		{
			flag378 = flag1072 && enum013_2 == Enum013.OnSelect;
			Method01657(flag1072);
		}
	}

	private void Method02646(GameObject gameObject314, GameObject gameObject315)
	{
		if (!(gameObject314 != gameObject106) && base.enabled && flag378)
		{
			flag378 = true;
			Method02363(true);
		}
	}

	public void Method01657(bool flag1073)
	{
		number503 = 0;
		GameObject gameObject = ((!(gameObject105 == null)) ? gameObject105 : base.gameObject);
		if (!Class147.Method01027(gameObject))
		{
			if (enum056_2 != Enum056.EnableThenPlay)
			{
				return;
			}
			Class147.Method01023(gameObject, true);
		}
		arrayOfMonoBehaviour397_1 = ((!flag376) ? gameObject.GetComponents<MonoBehaviour397>() : gameObject.GetComponentsInChildren<MonoBehaviour397>());
		if (arrayOfMonoBehaviour397_1.Length == 0)
		{
			if (enum091_2 != Enum091.DoNotDisable)
			{
				Class147.Method01023(gameObject105, false);
			}
			return;
		}
		bool flag = false;
		if (enum105_4 == Enum105.Reverse)
		{
			flag1073 = !flag1073;
		}
		int i = 0;
		for (int num = arrayOfMonoBehaviour397_1.Length; i < num; i++)
		{
			MonoBehaviour397 monoBehaviour397_6 = arrayOfMonoBehaviour397_1[i];
			if (monoBehaviour397_6.number866 != number502)
			{
				continue;
			}
			if (!flag && !Class147.Method01027(gameObject))
			{
				flag = true;
				Class147.Method01023(gameObject, true);
			}
			number503++;
			if (enum105_4 == Enum105.Toggle)
			{
				EventDelegate.Method00212(monoBehaviour397_6.listOfEventDelegate25, Method03790, true);
				monoBehaviour397_6.Method00649();
				continue;
			}
			if (flag374 || (flag375 && !monoBehaviour397_6.enabled))
			{
				monoBehaviour397_6.Method01657(flag1073);
				monoBehaviour397_6.Method04937();
			}
			EventDelegate.Method00212(monoBehaviour397_6.listOfEventDelegate25, Method03790, true);
			monoBehaviour397_6.Method01657(flag1073);
		}
	}

	private void OnEnable()
	{
		if (flag377)
		{
			Method02362(gameObject106, MonoBehaviour319.Method05700(gameObject106));
		}
		if (MonoBehaviour319.class299_2 != null)
		{
			if (enum013_2 == Enum013.OnPress || enum013_2 == Enum013.OnPressTrue)
			{
				flag378 = MonoBehaviour319.class299_2.gameObject117 == base.gameObject;
			}
			if (enum013_2 == Enum013.OnHover || enum013_2 == Enum013.OnHoverTrue)
			{
				flag378 = MonoBehaviour319.class299_2.gameObject116 == base.gameObject;
			}
		}
		MonoBehaviour022 component = GetComponent<MonoBehaviour022>();
		if (component != null)
		{
			EventDelegate.Method00212(component.listOfEventDelegate1, Method03792);
		}
		MonoBehaviour319.delegate075_1 = (MonoBehaviour319.Delegate075)Delegate.Combine(MonoBehaviour319.delegate075_1, new MonoBehaviour319.Delegate075(Method02640));
		MonoBehaviour319.delegate072_1 = (MonoBehaviour319.Delegate072)Delegate.Combine(MonoBehaviour319.delegate072_1, new MonoBehaviour319.Delegate072(Method02362));
		MonoBehaviour319.delegate075_2 = (MonoBehaviour319.Delegate075)Delegate.Combine(MonoBehaviour319.delegate075_2, new MonoBehaviour319.Delegate075(Method02639));
		MonoBehaviour319.delegate072_2 = (MonoBehaviour319.Delegate072)Delegate.Combine(MonoBehaviour319.delegate072_2, new MonoBehaviour319.Delegate072(Method00675));
		MonoBehaviour319.delegate071_2 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_2, new MonoBehaviour319.Delegate071(Method02641));
		MonoBehaviour319.delegate072_3 = (MonoBehaviour319.Delegate072)Delegate.Combine(MonoBehaviour319.delegate072_3, new MonoBehaviour319.Delegate072(Method02360));
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}
}
