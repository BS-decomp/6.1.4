using System;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Drag Scroll View")]
public class MonoBehaviour151 : MonoBehaviour
{
	public MonoBehaviour095 monoBehaviour095_6;

	[HideInInspector]
	[SerializeField]
	private MonoBehaviour095 draggablePanel;

	private Transform transform60;

	private MonoBehaviour095 monoBehaviour095_7;

	private bool flag223;

	private bool flag224;

	private GameObject gameObject70;

	[NonSerialized]
	private bool flag225;

	private void Method00674(GameObject gameObject264, Vector2 vector2_131)
	{
		if (!(gameObject70 != gameObject264) && (bool)monoBehaviour095_6 && Class147.Method01027(this))
		{
			monoBehaviour095_6.Method02448();
		}
	}

	private void OnEnable()
	{
		gameObject70 = base.gameObject;
		transform60 = base.transform;
		if (monoBehaviour095_6 == null && draggablePanel != null)
		{
			monoBehaviour095_6 = draggablePanel;
			draggablePanel = null;
		}
		if (flag224 && (flag223 || monoBehaviour095_7 == null))
		{
			Method03359();
		}
		MonoBehaviour319.delegate072_2 = (MonoBehaviour319.Delegate072)Delegate.Combine(MonoBehaviour319.delegate072_2, new MonoBehaviour319.Delegate072(Method00675));
		MonoBehaviour319.delegate074_1 = (MonoBehaviour319.Delegate074)Delegate.Combine(MonoBehaviour319.delegate074_1, new MonoBehaviour319.Delegate074(Method00674));
		MonoBehaviour319.delegate073_1 = (MonoBehaviour319.Delegate073)Delegate.Combine(MonoBehaviour319.delegate073_1, new MonoBehaviour319.Delegate073(Method00668));
		MonoBehaviour319.delegate074_2 = (MonoBehaviour319.Delegate074)Delegate.Combine(MonoBehaviour319.delegate074_2, new MonoBehaviour319.Delegate074(Method02452));
	}

	private void Method03357(GameObject gameObject265, Vector2 vector2_132)
	{
		if (!(gameObject70 != gameObject265) && (bool)monoBehaviour095_6 && Class147.Method01027(this))
		{
			monoBehaviour095_6.Method02448();
		}
	}

	private void OnDisable()
	{
		if (flag225 && monoBehaviour095_7 != null && monoBehaviour095_7.GetComponentInChildren<MonoBehaviour412>() == null)
		{
			monoBehaviour095_7.Method02468(false);
			monoBehaviour095_7 = null;
		}
		MonoBehaviour319.delegate072_2 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_2, new MonoBehaviour319.Delegate072(Method00675));
		MonoBehaviour319.delegate074_1 = (MonoBehaviour319.Delegate074)Delegate.Remove(MonoBehaviour319.delegate074_1, new MonoBehaviour319.Delegate074(Method00674));
		MonoBehaviour319.delegate073_1 = (MonoBehaviour319.Delegate073)Delegate.Remove(MonoBehaviour319.delegate073_1, new MonoBehaviour319.Delegate073(Method00668));
		MonoBehaviour319.delegate074_2 = (MonoBehaviour319.Delegate074)Delegate.Remove(MonoBehaviour319.delegate074_2, new MonoBehaviour319.Delegate074(Method02452));
	}

	private void Method00586()
	{
		if (flag225 && monoBehaviour095_7 != null && monoBehaviour095_7.GetComponentInChildren<MonoBehaviour412>() == null)
		{
			monoBehaviour095_7.Method02468(true);
			monoBehaviour095_7 = null;
		}
		MonoBehaviour319.delegate072_2 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_2, new MonoBehaviour319.Delegate072(Method00675));
		MonoBehaviour319.delegate074_1 = (MonoBehaviour319.Delegate074)Delegate.Remove(MonoBehaviour319.delegate074_1, new MonoBehaviour319.Delegate074(Method00674));
		MonoBehaviour319.delegate073_1 = (MonoBehaviour319.Delegate073)Delegate.Remove(MonoBehaviour319.delegate073_1, new MonoBehaviour319.Delegate073(Method00668));
		MonoBehaviour319.delegate074_2 = (MonoBehaviour319.Delegate074)Delegate.Remove(MonoBehaviour319.delegate074_2, new MonoBehaviour319.Delegate074(Method02452));
	}

	private void Method00668(GameObject gameObject266, float number1904)
	{
		if (!(gameObject70 != gameObject266) && (bool)monoBehaviour095_6 && Class147.Method01027(this))
		{
			monoBehaviour095_6.Method02455(number1904);
		}
	}

	private void Method03358()
	{
		MonoBehaviour095 monoBehaviour095_15 = Class147.Method03080<MonoBehaviour095>(transform60);
		if (monoBehaviour095_6 == null || (flag223 && monoBehaviour095_15 != monoBehaviour095_6))
		{
			monoBehaviour095_6 = monoBehaviour095_15;
			flag223 = true;
		}
		else if (monoBehaviour095_6 == monoBehaviour095_15)
		{
			flag223 = true;
		}
		monoBehaviour095_7 = monoBehaviour095_6;
	}

	private void Method00723()
	{
		if (flag225 && monoBehaviour095_7 != null && monoBehaviour095_7.GetComponentInChildren<MonoBehaviour412>() == null)
		{
			monoBehaviour095_7.Method02468(false);
			monoBehaviour095_7 = null;
		}
		MonoBehaviour319.delegate072_2 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_2, new MonoBehaviour319.Delegate072(Method00675));
		MonoBehaviour319.delegate074_1 = (MonoBehaviour319.Delegate074)Delegate.Remove(MonoBehaviour319.delegate074_1, new MonoBehaviour319.Delegate074(Method00674));
		MonoBehaviour319.delegate073_1 = (MonoBehaviour319.Delegate073)Delegate.Remove(MonoBehaviour319.delegate073_1, new MonoBehaviour319.Delegate073(Method00668));
		MonoBehaviour319.delegate074_2 = (MonoBehaviour319.Delegate074)Delegate.Remove(MonoBehaviour319.delegate074_2, new MonoBehaviour319.Delegate074(Method02452));
	}

	private void Method03359()
	{
		MonoBehaviour095 monoBehaviour095_16 = Class147.Method03080<MonoBehaviour095>(transform60);
		if (monoBehaviour095_6 == null || (flag223 && monoBehaviour095_16 != monoBehaviour095_6))
		{
			monoBehaviour095_6 = monoBehaviour095_16;
			flag223 = true;
		}
		else if (monoBehaviour095_6 == monoBehaviour095_16)
		{
			flag223 = true;
		}
		monoBehaviour095_7 = monoBehaviour095_6;
	}

	private void Method00675(GameObject gameObject267, bool flag926)
	{
		if (gameObject70 != gameObject267)
		{
			return;
		}
		flag225 = flag926;
		if (flag223 && monoBehaviour095_7 != monoBehaviour095_6)
		{
			monoBehaviour095_7 = monoBehaviour095_6;
			flag223 = false;
		}
		if ((bool)monoBehaviour095_6 && base.enabled && Class147.Method01027(base.gameObject))
		{
			monoBehaviour095_6.Method02468(flag926);
			if (!flag926 && flag223)
			{
				monoBehaviour095_6 = Class147.Method03080<MonoBehaviour095>(transform60);
				monoBehaviour095_7 = monoBehaviour095_6;
			}
		}
	}

	public void Method02452(GameObject gameObject268, Vector2 vector2_133)
	{
		if (!(gameObject70 != gameObject268) && (bool)monoBehaviour095_6 && Class147.Method01027(this))
		{
			monoBehaviour095_6.Method02452(vector2_133);
		}
	}

	private void Start()
	{
		flag224 = true;
		Method03359();
	}

	private void Method00585()
	{
		gameObject70 = base.gameObject;
		transform60 = base.transform;
		if (monoBehaviour095_6 == null && draggablePanel != null)
		{
			monoBehaviour095_6 = draggablePanel;
			draggablePanel = null;
		}
		if (flag224 && (flag223 || monoBehaviour095_7 == null))
		{
			Method03359();
		}
		MonoBehaviour319.delegate072_2 = (MonoBehaviour319.Delegate072)Delegate.Combine(MonoBehaviour319.delegate072_2, new MonoBehaviour319.Delegate072(Method00675));
		MonoBehaviour319.delegate074_1 = (MonoBehaviour319.Delegate074)Delegate.Combine(MonoBehaviour319.delegate074_1, new MonoBehaviour319.Delegate074(Method03357));
		MonoBehaviour319.delegate073_1 = (MonoBehaviour319.Delegate073)Delegate.Combine(MonoBehaviour319.delegate073_1, new MonoBehaviour319.Delegate073(Method00668));
		MonoBehaviour319.delegate074_2 = (MonoBehaviour319.Delegate074)Delegate.Combine(MonoBehaviour319.delegate074_2, new MonoBehaviour319.Delegate074(Method02452));
	}
}
