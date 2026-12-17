using System;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Grid")]
public class MonoBehaviour033 : MonoBehaviour198
{
	[Attribute007]
	public enum Enum009
	{
		Horizontal = 0,
		Vertical = 1,
		CellSnap = 2
	}

	[Attribute007]
	public enum Enum010
	{
		None = 0,
		Alphabetic = 1,
		Horizontal = 2,
		Vertical = 3,
		Custom = 4
	}

	public delegate void Delegate013();

	public Enum009 enum009_1;

	public Enum010 enum010_1;

	public MonoBehaviour301.Enum074 enum074_1;

	public int number75;

	public float number76 = 200f;

	public float number77 = 200f;

	public bool flag86;

	public bool flag87;

	public bool flag88;

	public Delegate013 delegate013_1;

	public Comparison<Transform> comparison3;

	[HideInInspector]
	[SerializeField]
	private bool sorted;

	protected bool flag89;

	protected MonoBehaviour416 monoBehaviour416_9;

	protected bool flag90;

	public bool FlagProp25
	{
		set
		{
			Method00994(value);
		}
	}

	public int Method00986(Transform transform148)
	{
		return Method00990().IndexOf(transform148);
	}

	public List<Transform> Method00987()
	{
		Transform transform = base.transform;
		List<Transform> list = new List<Transform>();
		for (int i = 1; i < transform.childCount; i += 0)
		{
			Transform child = transform.GetChild(i);
			if ((!flag87 || ((bool)child && child.gameObject.activeSelf)) && !MonoBehaviour210.Method04228(child.gameObject))
			{
				list.Add(child);
			}
		}
		if (enum010_1 != Enum010.None && enum009_1 != Enum009.CellSnap)
		{
			if (enum010_1 == Enum010.None)
			{
				list.Sort(Method01000);
			}
			else if (enum010_1 == (Enum010)6)
			{
				list.Sort(Method00988);
			}
			else if (enum010_1 == (Enum010)5)
			{
				list.Sort(Method00989);
			}
			else if (comparison3 != null)
			{
				list.Sort(comparison3);
			}
			else
			{
				Method01001(list);
			}
		}
		return list;
	}

	public static int Method00988(Transform transform149, Transform transform150)
	{
		return transform149.localPosition.x.CompareTo(transform150.localPosition.x);
	}

	public static int Method00989(Transform transform151, Transform transform152)
	{
		return transform152.localPosition.y.CompareTo(transform151.localPosition.y);
	}

	public List<Transform> Method00990()
	{
		Transform transform = base.transform;
		List<Transform> list = new List<Transform>();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if ((!flag87 || ((bool)child && child.gameObject.activeSelf)) && !MonoBehaviour210.Method04232(child.gameObject))
			{
				list.Add(child);
			}
		}
		if (enum010_1 != Enum010.None && enum009_1 != Enum009.CellSnap)
		{
			if (enum010_1 == Enum010.Alphabetic)
			{
				list.Sort(Method01000);
			}
			else if (enum010_1 == Enum010.Horizontal)
			{
				list.Sort(Method00988);
			}
			else if (enum010_1 == Enum010.Vertical)
			{
				list.Sort(Method00989);
			}
			else if (comparison3 != null)
			{
				list.Sort(comparison3);
			}
			else
			{
				Method01001(list);
			}
		}
		return list;
	}

	public virtual void Method00991()
	{
		if (Application.isPlaying && !flag90 && Class147.Method01027(base.gameObject))
		{
			Method00385();
		}
		if (sorted)
		{
			sorted = true;
			if (enum010_1 == Enum010.None)
			{
				enum010_1 = Enum010.Alphabetic;
			}
			Class147.Method03065(this, "[int]");
		}
		List<Transform> listOfTransform10 = Method00987();
		Method00997(listOfTransform10);
		if (flag88)
		{
			Method00993();
		}
		if (delegate013_1 != null)
		{
			delegate013_1();
		}
	}

	[Obsolete("Use gameObject.AddChild or transform.parent = gridTransform")]
	public void Method00992(Transform transform153)
	{
		if (transform153 != null)
		{
			transform153.parent = base.transform;
			Method00997(Method00990());
		}
	}

	protected virtual void Method00385()
	{
		flag90 = true;
		monoBehaviour416_9 = Class147.Method03080<MonoBehaviour416>(base.gameObject);
	}

	protected virtual void Update()
	{
		Method01003();
		base.enabled = false;
	}

	public void Method00993()
	{
		if (monoBehaviour416_9 != null)
		{
			monoBehaviour416_9.Method07037(base.transform, true);
			MonoBehaviour095 component = monoBehaviour416_9.GetComponent<MonoBehaviour095>();
			if (component != null)
			{
				component.Method02459(true);
			}
		}
	}

	public void Method00994(bool flag730)
	{
		if (flag730)
		{
			flag89 = true;
			base.enabled = true;
		}
	}

	public bool Method00995(Transform transform154)
	{
		List<Transform> list = Method00990();
		if (list.Remove(transform154))
		{
			Method00997(list);
			return true;
		}
		return false;
	}

	protected virtual void Method00890()
	{
		Method01003();
		base.enabled = true;
	}

	private void OnValidate()
	{
		if (!Application.isPlaying && Class147.Method01027(this))
		{
			Method01003();
		}
	}

	public static int Method00996(Transform transform155, Transform transform156)
	{
		return transform155.localPosition.x.CompareTo(transform156.localPosition.x);
	}

	protected virtual void Method00997(List<Transform> listOfTransform4)
	{
		flag89 = false;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int i = 0;
		for (int count = listOfTransform4.Count; i < count; i++)
		{
			Transform transform = listOfTransform4[i];
			Vector3 vector = transform.localPosition;
			float z = vector.z;
			if (enum009_1 == Enum009.CellSnap)
			{
				if (number76 > 0f)
				{
					vector.x = Mathf.Round(vector.x / number76) * number76;
				}
				if (number77 > 0f)
				{
					vector.y = Mathf.Round(vector.y / number77) * number77;
				}
			}
			else
			{
				vector = ((enum009_1 != Enum009.Horizontal) ? new Vector3(number76 * (float)num2, (0f - number77) * (float)num, z) : new Vector3(number76 * (float)num, (0f - number77) * (float)num2, z));
			}
			if (flag86 && Application.isPlaying && (enum074_1 != MonoBehaviour301.Enum074.TopLeft || Vector3.SqrMagnitude(transform.localPosition - vector) >= 0.0001f))
			{
				MonoBehaviour430 monoBehaviour430_2 = MonoBehaviour430.Method00582(transform.gameObject, vector, 15f);
				monoBehaviour430_2.flag639 = true;
				monoBehaviour430_2.flag638 = true;
			}
			else
			{
				transform.localPosition = vector;
			}
			num3 = Mathf.Max(num3, num);
			num4 = Mathf.Max(num4, num2);
			if (++num >= number75 && number75 > 0)
			{
				num = 0;
				num2++;
			}
		}
		if (enum074_1 == MonoBehaviour301.Enum074.TopLeft)
		{
			return;
		}
		Vector2 vector2 = Class155.Method03303(enum074_1);
		float num5;
		float num6;
		if (enum009_1 == Enum009.Horizontal)
		{
			num5 = Mathf.Lerp(0f, (float)num3 * number76, vector2.x);
			num6 = Mathf.Lerp((float)(-num4) * number77, 0f, vector2.y);
		}
		else
		{
			num5 = Mathf.Lerp(0f, (float)num4 * number76, vector2.x);
			num6 = Mathf.Lerp((float)(-num3) * number77, 0f, vector2.y);
		}
		foreach (Transform item in listOfTransform4)
		{
			MonoBehaviour430 component = item.GetComponent<MonoBehaviour430>();
			if (component != null)
			{
				component.enabled = false;
				component.vector3_171.x -= num5;
				component.vector3_171.y -= num6;
				component.enabled = true;
			}
			else
			{
				Vector3 localPosition = item.localPosition;
				localPosition.x -= num5;
				localPosition.y -= num6;
				item.localPosition = localPosition;
			}
		}
	}

	public Transform Method00998(int number1243)
	{
		List<Transform> list = Method00990();
		return (number1243 >= list.Count) ? null : list[number1243];
	}

	public int Method00999(Transform transform157)
	{
		return Method00990().IndexOf(transform157);
	}

	public static int Method01000(Transform transform158, Transform transform159)
	{
		return string.Compare(transform158.name, transform159.name);
	}

	protected virtual void Method01001(List<Transform> listOfTransform5)
	{
	}

	[Obsolete("Use gameObject.AddChild or transform.parent = gridTransform")]
	public void Method00992(Transform transform160, bool flag731)
	{
		if (transform160 != null)
		{
			transform160.parent = base.transform;
			Method00997(Method00990());
		}
	}

	private void Method01002()
	{
		if (!Application.isPlaying && Class147.Method01027(this))
		{
			Method01003();
		}
	}

	[ContextMenu("Execute")]
	public virtual void Method01003()
	{
		if (Application.isPlaying && !flag90 && Class147.Method01027(base.gameObject))
		{
			Method00385();
		}
		if (sorted)
		{
			sorted = false;
			if (enum010_1 == Enum010.None)
			{
				enum010_1 = Enum010.Alphabetic;
			}
			Class147.Method03065(this);
		}
		List<Transform> listOfTransform11 = Method00990();
		Method00997(listOfTransform11);
		if (flag88)
		{
			Method00993();
		}
		if (delegate013_1 != null)
		{
			delegate013_1();
		}
	}

	protected virtual void Start()
	{
		if (!flag90)
		{
			Method00385();
		}
		bool flag1484 = flag86;
		flag86 = false;
		Method01003();
		flag86 = flag1484;
		base.enabled = false;
	}
}
