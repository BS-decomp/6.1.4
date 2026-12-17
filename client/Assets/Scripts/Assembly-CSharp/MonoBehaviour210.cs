using System;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Drag and Drop Item")]
public class MonoBehaviour210 : MonoBehaviour
{
	[Attribute007]
	public enum Enum052
	{
		None = 0,
		Horizontal = 1,
		Vertical = 2,
		PressAndHold = 3
	}

	[Tooltip("What kind of restriction is applied to the drag & drop logic before dragging is made possible.")]
	public Enum052 enum052_1;

	[Tooltip("By default, dragging only happens while holding the mouse button / touch. If desired, you can opt to use a click-based approach instead. Note that this only works with a mouse.")]
	public bool flag332;

	[Tooltip("Whether a copy of the item will be dragged instead of the item itself.")]
	public bool flag333;

	[Tooltip("Whether this drag and drop item can be interacted with. If not, only tooltips will work.")]
	public bool flag334 = true;

	[Tooltip("How long the user has to press on an item before the drag action activates.")]
	[HideInInspector]
	public float number422 = 1f;

	[NonSerialized]
	protected Transform transform75;

	[NonSerialized]
	protected Transform transform76;

	[NonSerialized]
	protected Collider collider10;

	[NonSerialized]
	protected Collider2D collider2D1;

	[NonSerialized]
	protected MonoBehaviour176 monoBehaviour176_2;

	[NonSerialized]
	protected MonoBehaviour242 monoBehaviour242_3;

	[NonSerialized]
	protected MonoBehaviour033 monoBehaviour033_7;

	[NonSerialized]
	protected MonoBehaviour203 monoBehaviour203_3;

	[NonSerialized]
	protected float number423;

	[NonSerialized]
	protected MonoBehaviour151 monoBehaviour151_2;

	[NonSerialized]
	protected bool flag335;

	[NonSerialized]
	protected bool flag336;

	[NonSerialized]
	protected MonoBehaviour319.Class299 class299_1;

	[NonSerialized]
	public static List<MonoBehaviour210> listOfMonoBehaviour210_1 = new List<MonoBehaviour210>();

	protected void Method04224()
	{
		if (monoBehaviour151_2 != null)
		{
			monoBehaviour151_2.enabled = true;
		}
	}

	protected void Method04225(GameObject gameObject282, bool flag1018)
	{
		if (flag1018 && MonoBehaviour319.number682 != -1)
		{
			Method04229();
			MonoBehaviour319.delegate072_2 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_2, new MonoBehaviour319.Delegate072(Method04225));
			MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method04226));
			MonoBehaviour319.delegate070_1 = (MonoBehaviour319.Delegate070)Delegate.Remove(MonoBehaviour319.delegate070_1, new MonoBehaviour319.Delegate070(Method00674));
		}
	}

	protected virtual void OnDisable()
	{
		if (flag336)
		{
			Method04229();
			MonoBehaviour319.delegate072_2 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_2, new MonoBehaviour319.Delegate072(Method04231));
			MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method04226));
			MonoBehaviour319.delegate070_1 = (MonoBehaviour319.Delegate070)Delegate.Remove(MonoBehaviour319.delegate070_1, new MonoBehaviour319.Delegate070(Method00674));
		}
	}

	protected virtual void Start()
	{
		monoBehaviour176_2 = GetComponent<MonoBehaviour176>();
		monoBehaviour151_2 = GetComponent<MonoBehaviour151>();
	}

	protected void Method04226(GameObject gameObject283)
	{
		if (MonoBehaviour319.number682 == -1)
		{
			Method04229(gameObject283);
		}
		else
		{
			Method04229();
		}
		MonoBehaviour319.delegate072_2 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_2, new MonoBehaviour319.Delegate072(Method04231));
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method04226));
		MonoBehaviour319.delegate070_1 = (MonoBehaviour319.Delegate070)Delegate.Remove(MonoBehaviour319.delegate070_1, new MonoBehaviour319.Delegate070(Method00674));
	}

	protected virtual void Method04227()
	{
		if (!listOfMonoBehaviour210_1.Contains(this))
		{
			listOfMonoBehaviour210_1.Add(this);
		}
		if (monoBehaviour151_2 != null)
		{
			monoBehaviour151_2.enabled = false;
		}
		if (monoBehaviour176_2 != null)
		{
			monoBehaviour176_2.Method03743(false);
		}
		else if (collider10 != null)
		{
			collider10.enabled = false;
		}
		else if (collider2D1 != null)
		{
			collider2D1.enabled = false;
		}
		transform76 = transform75.parent;
		monoBehaviour242_3 = Class147.Method03080<MonoBehaviour242>(transform76);
		monoBehaviour033_7 = Class147.Method03080<MonoBehaviour033>(transform76);
		monoBehaviour203_3 = Class147.Method03080<MonoBehaviour203>(transform76);
		if (MonoBehaviour220.transform78 != null)
		{
			transform75.parent = MonoBehaviour220.transform78;
		}
		Vector3 localPosition = transform75.localPosition;
		localPosition.z = 0f;
		transform75.localPosition = localPosition;
		MonoBehaviour348 component = GetComponent<MonoBehaviour348>();
		if (component != null)
		{
			component.enabled = false;
		}
		MonoBehaviour430 component2 = GetComponent<MonoBehaviour430>();
		if (component2 != null)
		{
			component2.enabled = false;
		}
		Class147.Method03096(base.gameObject);
		if (monoBehaviour203_3 != null)
		{
			monoBehaviour203_3.Method00994(true);
		}
		if (monoBehaviour033_7 != null)
		{
			monoBehaviour033_7.Method00994(true);
		}
	}

	public static bool Method04228(GameObject gameObject284)
	{
		foreach (MonoBehaviour210 item in listOfMonoBehaviour210_1)
		{
			if (item.gameObject == gameObject284)
			{
				return false;
			}
		}
		return true;
	}

	public void Method04229(GameObject gameObject285 = null)
	{
		if (flag336)
		{
			flag336 = false;
			Method04237(gameObject285);
		}
	}

	protected virtual void Method00585()
	{
	}

	protected virtual void Method04230()
	{
		Class147.Method01179(base.gameObject);
	}

	protected void Method04231(GameObject gameObject286, bool flag1019)
	{
		if (flag1019 && MonoBehaviour319.number682 != -1)
		{
			Method04229();
			MonoBehaviour319.delegate072_2 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_2, new MonoBehaviour319.Delegate072(Method04231));
			MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method04226));
			MonoBehaviour319.delegate070_1 = (MonoBehaviour319.Delegate070)Delegate.Remove(MonoBehaviour319.delegate070_1, new MonoBehaviour319.Delegate070(Method00674));
		}
	}

	protected virtual void OnEnable()
	{
	}

	public static bool Method04232(GameObject gameObject287)
	{
		foreach (MonoBehaviour210 item in listOfMonoBehaviour210_1)
		{
			if (item.gameObject == gameObject287)
			{
				return true;
			}
		}
		return false;
	}

	protected virtual void Method00728()
	{
		if (flag332 && !flag336 && MonoBehaviour319.number682 == -1 && listOfMonoBehaviour210_1.Count == 0)
		{
			class299_1 = MonoBehaviour319.class299_2;
			MonoBehaviour210 monoBehaviour210_1 = Method04234();
			if (flag332 && monoBehaviour210_1 != null)
			{
				MonoBehaviour319.delegate070_1 = (MonoBehaviour319.Delegate070)Delegate.Combine(MonoBehaviour319.delegate070_1, new MonoBehaviour319.Delegate070(monoBehaviour210_1.Method00674));
				MonoBehaviour319.delegate072_2 = (MonoBehaviour319.Delegate072)Delegate.Combine(MonoBehaviour319.delegate072_2, new MonoBehaviour319.Delegate072(monoBehaviour210_1.Method04231));
				MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(monoBehaviour210_1.Method04226));
			}
		}
	}

	protected virtual void Update()
	{
		if (enum052_1 == Enum052.PressAndHold && flag335 && !flag336 && number423 < MonoBehaviour366.Method01119())
		{
			Method04234();
		}
	}

	protected virtual void Method02642()
	{
		if (flag334 && base.enabled && class299_1 == MonoBehaviour319.class299_2)
		{
			Method04229((!(MonoBehaviour319.raycastHit9.collider != null)) ? null : MonoBehaviour319.raycastHit9.collider.gameObject);
		}
	}

	protected virtual void Method04233(Vector2 vector2_139)
	{
		if (transform76 != null)
		{
			transform75.localPosition += transform75.InverseTransformDirection(vector2_139);
		}
	}

	protected virtual void Method02644()
	{
		if (!flag334 || !base.enabled || class299_1 != MonoBehaviour319.class299_2)
		{
			return;
		}
		if (enum052_1 != Enum052.None)
		{
			if (enum052_1 == Enum052.Horizontal)
			{
				Vector2 vector2_284 = class299_1.vector2_40;
				if (Mathf.Abs(vector2_284.x) < Mathf.Abs(vector2_284.y))
				{
					return;
				}
			}
			else if (enum052_1 == Enum052.Vertical)
			{
				Vector2 iJIJIIIIJIIJJIIIJJIIIJIJJIIJIJIJJJJJIJIIIJIIJJI2 = class299_1.vector2_40;
				if (Mathf.Abs(iJIJIIIIJIIJJIIIJJIIIJIJJIIJIJIJJJJJIJIIIJIIJJI2.x) > Mathf.Abs(iJIJIIIIJIIJJIIIJJIIIJIJJIIJIJIJJJJJIJIIIJIIJJI2.y))
				{
					return;
				}
			}
			else if (enum052_1 == Enum052.PressAndHold)
			{
				return;
			}
		}
		Method04234();
	}

	public virtual MonoBehaviour210 Method04234()
	{
		if (!flag334 || !base.transform || !base.transform.parent)
		{
			return null;
		}
		if (!flag336)
		{
			if (flag333)
			{
				flag335 = false;
				GameObject gameObject = base.transform.parent.gameObject.Method00992(base.gameObject);
				gameObject.transform.localPosition = base.transform.localPosition;
				gameObject.transform.localRotation = base.transform.localRotation;
				gameObject.transform.localScale = base.transform.localScale;
				MonoBehaviour327 component = gameObject.GetComponent<MonoBehaviour327>();
				if (component != null)
				{
					component.Method03821(GetComponent<MonoBehaviour327>().Method03827());
				}
				if (class299_1 != null && class299_1.gameObject117 == base.gameObject)
				{
					class299_1.gameObject116 = gameObject;
					class299_1.gameObject117 = gameObject;
					class299_1.gameObject118 = gameObject;
					class299_1.gameObject115 = gameObject;
				}
				MonoBehaviour210 component2 = gameObject.GetComponent<MonoBehaviour210>();
				component2.class299_1 = class299_1;
				component2.flag335 = true;
				component2.flag336 = true;
				component2.Start();
				component2.Method04235(base.gameObject);
				component2.Method04227();
				if (MonoBehaviour319.class299_2 == null)
				{
					MonoBehaviour319.class299_2 = class299_1;
				}
				class299_1 = null;
				MonoBehaviour319.Method05721(base.gameObject, "Method00675", false);
				MonoBehaviour319.Method05721(base.gameObject, "Method02362", false);
				return component2;
			}
			flag336 = true;
			Method04227();
			return this;
		}
		return null;
	}

	protected virtual void Method04235(GameObject gameObject288)
	{
	}

	protected virtual void Method00460()
	{
		if (enum052_1 == Enum052.Vertical && flag335 && !flag336 && number423 < MonoBehaviour366.Method06316())
		{
			Method04234();
		}
	}

	protected virtual void Awake()
	{
		transform75 = base.transform;
		collider10 = (Collider)base.GetComponent<Collider>();
		collider2D1 = (Collider2D)base.GetComponent<Collider2D>();
	}

	protected virtual void Method04236(GameObject gameObject289)
	{
		listOfMonoBehaviour210_1.Remove(this);
		transform76 = null;
	}

	protected virtual void Method00674(Vector2 vector2_140)
	{
		if (flag334 && flag336 && base.enabled && class299_1 == MonoBehaviour319.class299_2)
		{
			if (monoBehaviour242_3 != null)
			{
				Method04233(vector2_140 * monoBehaviour242_3.Method04652());
			}
			else
			{
				Method04233(vector2_140);
			}
		}
	}

	protected void OnApplicationFocus(bool flag1020)
	{
		if (!flag1020)
		{
			Method04229();
		}
	}

	protected virtual void Method04237(GameObject gameObject290)
	{
		if (!flag333)
		{
			MonoBehaviour151[] componentsInChildren = GetComponentsInChildren<MonoBehaviour151>();
			MonoBehaviour151[] array = componentsInChildren;
			foreach (MonoBehaviour151 monoBehaviour151_3 in array)
			{
				monoBehaviour151_3.monoBehaviour095_6 = null;
			}
			if (monoBehaviour176_2 != null)
			{
				monoBehaviour176_2.Method03743(true);
			}
			else if (collider10 != null)
			{
				collider10.enabled = true;
			}
			else if (collider2D1 != null)
			{
				collider2D1.enabled = true;
			}
			MonoBehaviour085 monoBehaviour085_1 = ((!gameObject290) ? null : Class147.Method03080<MonoBehaviour085>(gameObject290));
			if (monoBehaviour085_1 != null)
			{
				transform75.parent = ((!(monoBehaviour085_1.transform37 != null)) ? monoBehaviour085_1.transform : monoBehaviour085_1.transform37);
				Vector3 localPosition = transform75.localPosition;
				localPosition.z = 0f;
				transform75.localPosition = localPosition;
			}
			else
			{
				transform75.parent = transform76;
			}
			transform76 = transform75.parent;
			monoBehaviour033_7 = Class147.Method03080<MonoBehaviour033>(transform76);
			monoBehaviour203_3 = Class147.Method03080<MonoBehaviour203>(transform76);
			if (monoBehaviour151_2 != null)
			{
				Invoke("Method04224", 0.001f);
			}
			Class147.Method03096(base.gameObject);
			if (monoBehaviour203_3 != null)
			{
				monoBehaviour203_3.Method00994(true);
			}
			if (monoBehaviour033_7 != null)
			{
				monoBehaviour033_7.Method00994(true);
			}
		}
		Method04236(gameObject290);
		if (flag333)
		{
			Method04230();
		}
	}

	protected virtual void Method00675(bool flag1021)
	{
		if (!flag334 || MonoBehaviour319.number682 == -2 || MonoBehaviour319.number682 == -3)
		{
			return;
		}
		if (flag1021)
		{
			if (!flag335)
			{
				class299_1 = MonoBehaviour319.class299_2;
				number423 = MonoBehaviour366.Method01119() + number422;
				flag335 = true;
			}
		}
		else if (flag335 && class299_1 == MonoBehaviour319.class299_2)
		{
			flag335 = false;
			if (!flag336 || !flag332)
			{
				class299_1 = null;
			}
		}
	}

	protected virtual void Method04238()
	{
		Class147.Method01179(base.gameObject);
	}
}
