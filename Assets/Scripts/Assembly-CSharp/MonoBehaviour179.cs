using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Play Animation")]
[ExecuteInEditMode]
public class MonoBehaviour179 : MonoBehaviour
{
	public static MonoBehaviour179 monoBehaviour179_1;

	public Animation animation3;

	public Animator animator3;

	public string text146;

	public Enum013 enum013_1;

	public Enum105 enum105_3 = Enum105.Forward;

	public bool flag254;

	public bool flag255;

	public Enum056 enum056_1;

	public Enum091 enum091_1;

	public List<EventDelegate> listOfEventDelegate19 = new List<EventDelegate>();

	[SerializeField]
	[HideInInspector]
	private GameObject eventReceiver;

	[HideInInspector]
	[SerializeField]
	private string callWhenFinished;

	private bool flag256;

	private bool flag257;

	private bool flag258;

	private bool FlagProp83
	{
		get
		{
			return Method03791();
		}
	}

	private void Method02647(bool flag969)
	{
		if (base.enabled && (enum013_1 == Enum013.OnHover || (enum013_1 == Enum013.OnHover && flag969) || (enum013_1 == Enum013.OnPress && !flag969)))
		{
			Method01656(flag969, Method03791());
		}
	}

	public void Method01657(bool flag970, bool flag971)
	{
		if (!animation3 && !animator3)
		{
			return;
		}
		if (flag971)
		{
			if (flag257 == flag970)
			{
				return;
			}
			flag257 = flag970;
		}
		if (flag255 && MonoBehaviour319.Method05712() == base.gameObject)
		{
			MonoBehaviour319.Method05705(null);
		}
		int num = 0 - enum105_3;
		Enum105 enum105_12 = ((!flag970) ? ((Enum105)num) : enum105_3);
		MonoBehaviour072 monoBehaviour072_6 = ((!animation3) ? MonoBehaviour072.Method01657(animator3, text146, enum105_12, enum056_1, enum091_1) : MonoBehaviour072.Method01657(animation3, text146, enum105_12, enum056_1, enum091_1));
		if (monoBehaviour072_6 != null)
		{
			if (flag254)
			{
				monoBehaviour072_6.Reset();
			}
			for (int i = 0; i < listOfEventDelegate19.Count; i++)
			{
				EventDelegate.Method00212(monoBehaviour072_6.listOfEventDelegate2, Method03790, true);
			}
		}
	}

	private void Method00675(bool flag972)
	{
		if (base.enabled && MonoBehaviour319.number682 != -2 && MonoBehaviour319.number682 != -3 && (enum013_1 == Enum013.OnPress || (enum013_1 == Enum013.OnPressTrue && flag972) || (enum013_1 == Enum013.OnPressFalse && !flag972)))
		{
			Method01657(flag972, Method03791());
		}
	}

	private void OnEnable()
	{
		if (flag256)
		{
			Method02362(MonoBehaviour319.Method05700(base.gameObject));
		}
		if (MonoBehaviour319.class299_2 != null)
		{
			if (enum013_1 == Enum013.OnPress || enum013_1 == Enum013.OnPressTrue)
			{
				flag257 = MonoBehaviour319.class299_2.gameObject117 == base.gameObject;
			}
			if (enum013_1 == Enum013.OnHover || enum013_1 == Enum013.OnHoverTrue)
			{
				flag257 = MonoBehaviour319.class299_2.gameObject116 == base.gameObject;
			}
		}
		MonoBehaviour022 component = GetComponent<MonoBehaviour022>();
		if (component != null)
		{
			EventDelegate.Method00212(component.listOfEventDelegate1, Method03792);
		}
	}

	private void Method03788(GameObject gameObject271)
	{
		if (base.enabled && enum013_1 == Enum013.OnPress && MonoBehaviour319.class299_2.gameObject118 != base.gameObject)
		{
			Method01657(false, true);
		}
	}

	private void Method00728()
	{
		if (MonoBehaviour319.number682 != -2 && MonoBehaviour319.number682 != -3 && base.enabled && enum013_1 == Enum013.OnClick)
		{
			Method01657(true, false);
		}
	}

	private void Method02640()
	{
		if (base.enabled && Method03791())
		{
			if (MonoBehaviour319.class299_2.gameObject118 == base.gameObject)
			{
				Method01657(true, true);
			}
			else if (flag258 && enum013_1 == Enum013.OnPress)
			{
				Method01657(true, true);
			}
		}
	}

	private void Method02360(bool flag973)
	{
		if (base.enabled && (enum013_1 == Enum013.OnSelect || (enum013_1 == Enum013.OnSelectTrue && flag973) || (enum013_1 == Enum013.OnSelectFalse && !flag973)))
		{
			Method01657(flag973, Method03791());
		}
	}

	public void Method01657(bool flag974)
	{
		Method01657(flag974, true);
	}

	public void Method02363(bool flag975)
	{
		Method01656(flag975, true);
	}

	private void Method02362(bool flag976)
	{
		if (base.enabled && (enum013_1 == Enum013.OnHover || (enum013_1 == Enum013.OnHoverTrue && flag976) || (enum013_1 == Enum013.OnHoverFalse && !flag976)))
		{
			Method01657(flag976, Method03791());
		}
	}

	public void Method03789()
	{
		Method01657(true);
	}

	private void Method03790()
	{
		if (monoBehaviour179_1 == null)
		{
			monoBehaviour179_1 = this;
			EventDelegate.Method00214(listOfEventDelegate19);
			if (eventReceiver != null && !string.IsNullOrEmpty(callWhenFinished))
			{
				eventReceiver.SendMessage(callWhenFinished, SendMessageOptions.DontRequireReceiver);
			}
			eventReceiver = null;
			monoBehaviour179_1 = null;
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

	private void Method02639()
	{
		if (base.enabled && Method03791() && MonoBehaviour319.Method05720() != base.gameObject)
		{
			Method01657(false, true);
		}
	}

	public void Method01656(bool flag977, bool flag978)
	{
		if (!animation3 && !animator3)
		{
			return;
		}
		if (flag978)
		{
			if (flag257 == flag977)
			{
				return;
			}
			flag257 = flag977;
		}
		if (flag255 && MonoBehaviour319.Method05712() == base.gameObject)
		{
			MonoBehaviour319.Method05705(null);
		}
		int num = 0 - enum105_3;
		Enum105 enum105_13 = ((!flag977) ? ((Enum105)num) : enum105_3);
		MonoBehaviour072 monoBehaviour072_7 = ((!animation3) ? MonoBehaviour072.Method01657(animator3, text146, enum105_13, enum056_1, enum091_1) : MonoBehaviour072.Method01656(animation3, text146, enum105_13, enum056_1, enum091_1));
		if (monoBehaviour072_7 != null)
		{
			if (flag254)
			{
				monoBehaviour072_7.Reset();
			}
			for (int i = 0; i < listOfEventDelegate19.Count; i++)
			{
				EventDelegate.Method00212(monoBehaviour072_7.listOfEventDelegate2, Method03790, false);
			}
		}
	}

	private bool Method03791()
	{
		return enum013_1 == Enum013.OnPress || enum013_1 == Enum013.OnHover;
	}

	private void Awake()
	{
		MonoBehaviour176 component = GetComponent<MonoBehaviour176>();
		if (component != null)
		{
			flag258 = component.flag250;
		}
		if (eventReceiver != null && EventDelegate.Method00216(listOfEventDelegate19))
		{
			eventReceiver = null;
			callWhenFinished = null;
		}
	}

	private void Method03792()
	{
		if (base.enabled && !(MonoBehaviour022.monoBehaviour022_1 == null) && (enum013_1 == Enum013.OnActivate || (enum013_1 == Enum013.OnActivateTrue && MonoBehaviour022.monoBehaviour022_1.Method00578()) || (enum013_1 == Enum013.OnActivateFalse && !MonoBehaviour022.monoBehaviour022_1.Method00578())))
		{
			Method01657(MonoBehaviour022.monoBehaviour022_1.Method00578(), Method03791());
		}
	}

	public void Method02005(bool flag979, bool flag980)
	{
		if (!animation3 && !animator3)
		{
			return;
		}
		if (flag980)
		{
			if (flag257 == flag979)
			{
				return;
			}
			flag257 = flag979;
		}
		if (flag255 && MonoBehaviour319.Method05712() == base.gameObject)
		{
			MonoBehaviour319.Method05705(null);
		}
		int num = 0 - enum105_3;
		Enum105 enum105_14 = ((!flag979) ? ((Enum105)num) : enum105_3);
		MonoBehaviour072 monoBehaviour072_8 = ((!animation3) ? MonoBehaviour072.Method01657(animator3, text146, enum105_14, enum056_1, enum091_1) : MonoBehaviour072.Method01657(animation3, text146, enum105_14, enum056_1, enum091_1));
		if (monoBehaviour072_8 != null)
		{
			if (flag254)
			{
				monoBehaviour072_8.Reset();
			}
			for (int i = 0; i < listOfEventDelegate19.Count; i++)
			{
				EventDelegate.Method00212(monoBehaviour072_8.listOfEventDelegate2, Method03790, true);
			}
		}
	}

	private void Method02641()
	{
		if (MonoBehaviour319.number682 != -2 && MonoBehaviour319.number682 != -3 && base.enabled && enum013_1 == Enum013.OnDoubleClick)
		{
			Method01657(true, false);
		}
	}

	public void Method03793()
	{
		Method01657(false);
	}

	private void Start()
	{
		flag256 = true;
		if (animation3 == null && animator3 == null)
		{
			animator3 = GetComponentInChildren<Animator>();
		}
		if (animator3 != null)
		{
			if (animator3.enabled)
			{
				animator3.enabled = false;
			}
			return;
		}
		if (animation3 == null)
		{
			animation3 = GetComponentInChildren<Animation>();
		}
		if (animation3 != null && animation3.enabled)
		{
			animation3.enabled = false;
		}
	}

	private void Method03794(GameObject gameObject272)
	{
		if (base.enabled && enum013_1 == Enum013.OnHoverFalse && MonoBehaviour319.class299_2.gameObject118 != base.gameObject)
		{
			Method02005(true, false);
		}
	}
}
