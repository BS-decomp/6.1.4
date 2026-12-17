using System;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Table")]
public class MonoBehaviour203 : MonoBehaviour198
{
	[Attribute007]
	public enum Enum050
	{
		Down = 0,
		Up = 1
	}

	[Attribute007]
	public enum Enum051
	{
		None = 0,
		Alphabetic = 1,
		Horizontal = 2,
		Vertical = 3,
		Custom = 4
	}

	public delegate void Delegate043();

	public int number407;

	public Enum050 enum050_1;

	public Enum051 enum051_1;

	public MonoBehaviour301.Enum074 enum074_3;

	public MonoBehaviour301.Enum074 enum074_4;

	public bool flag319 = true;

	public bool flag320;

	public Vector2 vector2_22 = Vector2.zero;

	public Delegate043 delegate043_1;

	public Comparison<Transform> comparison4;

	protected MonoBehaviour416 monoBehaviour416_17;

	protected bool flag321;

	protected bool flag322;

	public bool FlagProp97
	{
		set
		{
			Method00994(value);
		}
	}

	protected virtual void Method00394()
	{
		Method00385();
		Method00991();
		base.enabled = false;
	}

	protected virtual void Start()
	{
		Method00385();
		Method01003();
		base.enabled = false;
	}

	protected virtual void Method04124(List<Transform> listOfTransform6)
	{
		listOfTransform6.Sort(MonoBehaviour033.Method01000);
	}

	private void Method04125()
	{
		if (!Application.isPlaying && Class147.Method01027(this))
		{
			Method01003();
		}
	}

	private void OnValidate()
	{
		if (!Application.isPlaying && Class147.Method01027(this))
		{
			Method01003();
		}
	}

	public virtual void Method00991()
	{
		if (Application.isPlaying && !flag321 && Class147.Method01027(this))
		{
			Method00385();
		}
		flag322 = true;
		Transform transform259 = base.transform;
		List<Transform> list = Method00990();
		if (list.Count > 0)
		{
			Method04126(list);
		}
		if (flag320 && monoBehaviour416_17 != null)
		{
			monoBehaviour416_17.Method07037(transform259, false);
			MonoBehaviour095 component = monoBehaviour416_17.GetComponent<MonoBehaviour095>();
			if (component != null)
			{
				component.Method02459(true);
			}
		}
		if (delegate043_1 != null)
		{
			delegate043_1();
		}
	}

	protected void Method04126(List<Transform> listOfTransform7)
	{
		float num = 0f;
		float num2 = 0f;
		int num3 = ((number407 <= 0) ? 1 : (listOfTransform7.Count / number407 + 1));
		int num4 = ((number407 <= 0) ? listOfTransform7.Count : number407);
		Bounds[,] array = new Bounds[num3, num4];
		Bounds[] array2 = new Bounds[num4];
		Bounds[] array3 = new Bounds[num3];
		int num5 = 0;
		int num6 = 0;
		int i = 0;
		for (int count = listOfTransform7.Count; i < count; i++)
		{
			Transform transform = listOfTransform7[i];
			Bounds bounds = Class155.Method03297(transform, !flag319);
			Vector3 localScale = transform.localScale;
			bounds.min = Vector3.Scale(bounds.min, localScale);
			bounds.max = Vector3.Scale(bounds.max, localScale);
			array[num6, num5] = bounds;
			array2[num5].Encapsulate(bounds);
			array3[num6].Encapsulate(bounds);
			if (++num5 >= number407 && number407 > 0)
			{
				num5 = 0;
				num6++;
			}
		}
		num5 = 0;
		num6 = 0;
		Vector2 vector = Class155.Method03303(enum074_4);
		int j = 0;
		for (int count2 = listOfTransform7.Count; j < count2; j++)
		{
			Transform transform2 = listOfTransform7[j];
			Bounds bounds2 = array[num6, num5];
			Bounds bounds3 = array2[num5];
			Bounds bounds4 = array3[num6];
			Vector3 localPosition = transform2.localPosition;
			localPosition.x = num + bounds2.extents.x - bounds2.center.x;
			localPosition.x -= Mathf.Lerp(0f, bounds2.max.x - bounds2.min.x - bounds3.max.x + bounds3.min.x, vector.x) - vector2_22.x;
			if (enum050_1 == Enum050.Down)
			{
				localPosition.y = 0f - num2 - bounds2.extents.y - bounds2.center.y;
				localPosition.y += Mathf.Lerp(bounds2.max.y - bounds2.min.y - bounds4.max.y + bounds4.min.y, 0f, vector.y) - vector2_22.y;
			}
			else
			{
				localPosition.y = num2 + bounds2.extents.y - bounds2.center.y;
				localPosition.y -= Mathf.Lerp(0f, bounds2.max.y - bounds2.min.y - bounds4.max.y + bounds4.min.y, vector.y) - vector2_22.y;
			}
			num += bounds3.size.x + vector2_22.x * 2f;
			transform2.localPosition = localPosition;
			if (++num5 >= number407 && number407 > 0)
			{
				num5 = 0;
				num6++;
				num = 0f;
				num2 += bounds4.size.y + vector2_22.y * 2f;
			}
		}
		if (enum074_3 == MonoBehaviour301.Enum074.TopLeft)
		{
			return;
		}
		vector = Class155.Method03303(enum074_3);
		Bounds bounds5 = Class155.Method03297(base.transform);
		float num7 = Mathf.Lerp(0f, bounds5.size.x, vector.x);
		float num8 = Mathf.Lerp(0f - bounds5.size.y, 0f, vector.y);
		Transform transform3 = base.transform;
		for (int k = 0; k < transform3.childCount; k++)
		{
			Transform child = transform3.GetChild(k);
			MonoBehaviour430 component = child.GetComponent<MonoBehaviour430>();
			if (component != null)
			{
				component.enabled = false;
				component.vector3_171.x -= num7;
				component.vector3_171.y -= num8;
				component.enabled = true;
			}
			else
			{
				Vector3 localPosition2 = child.localPosition;
				localPosition2.x -= num7;
				localPosition2.y -= num8;
				child.localPosition = localPosition2;
			}
		}
	}

	public List<Transform> Method00990()
	{
		Transform transform = base.transform;
		List<Transform> list = new List<Transform>();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (!flag319 || ((bool)child && Class147.Method01027(child.gameObject)))
			{
				list.Add(child);
			}
		}
		if (enum051_1 != Enum051.None)
		{
			if (enum051_1 == Enum051.Alphabetic)
			{
				list.Sort(MonoBehaviour033.Method01000);
			}
			else if (enum051_1 == Enum051.Horizontal)
			{
				list.Sort(MonoBehaviour033.Method00988);
			}
			else if (enum051_1 == Enum051.Vertical)
			{
				list.Sort(MonoBehaviour033.Method00989);
			}
			else if (comparison4 != null)
			{
				list.Sort(comparison4);
			}
			else
			{
				Method01001(list);
			}
		}
		return list;
	}

	protected virtual void Method01001(List<Transform> listOfTransform8)
	{
		listOfTransform8.Sort(MonoBehaviour033.Method01000);
	}

	protected virtual void LateUpdate()
	{
		if (flag322)
		{
			Method01003();
		}
		base.enabled = false;
	}

	public void Method00994(bool flag1014)
	{
		if (flag1014)
		{
			flag322 = true;
			base.enabled = true;
		}
	}

	protected virtual void Method00385()
	{
		flag321 = true;
		monoBehaviour416_17 = Class147.Method03080<MonoBehaviour416>(base.gameObject);
	}

	[ContextMenu("Execute")]
	public virtual void Method01003()
	{
		if (Application.isPlaying && !flag321 && Class147.Method01027(this))
		{
			Method00385();
		}
		flag322 = false;
		Transform transform260 = base.transform;
		List<Transform> list = Method00990();
		if (list.Count > 0)
		{
			Method04126(list);
		}
		if (flag320 && monoBehaviour416_17 != null)
		{
			monoBehaviour416_17.Method07037(transform260, true);
			MonoBehaviour095 component = monoBehaviour416_17.GetComponent<MonoBehaviour095>();
			if (component != null)
			{
				component.Method02459(true);
			}
		}
		if (delegate043_1 != null)
		{
			delegate043_1();
		}
	}

	protected virtual void Method04127(List<Transform> listOfTransform9)
	{
		listOfTransform9.Sort(MonoBehaviour033.Method01000);
	}
}
