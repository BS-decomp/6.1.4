using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Wrap Content")]
public class MonoBehaviour412 : MonoBehaviour
{
	public delegate void Delegate092(GameObject gameObject398, int number2941, int number2940);

	public int number893 = 100;

	public bool flag592 = true;

	public int number894;

	public int number895;

	public bool flag593;

	public Delegate092 delegate092_1;

	protected Transform transform132;

	protected MonoBehaviour416 monoBehaviour416_23;

	protected MonoBehaviour095 monoBehaviour095_11;

	protected bool flag594;

	protected bool flag595 = true;

	protected List<Transform> listOfTransform3 = new List<Transform>();

	protected bool Method07006()
	{
		transform132 = base.transform;
		monoBehaviour416_23 = Class147.Method03080<MonoBehaviour416>(base.gameObject);
		monoBehaviour095_11 = monoBehaviour416_23.GetComponent<MonoBehaviour095>();
		if (monoBehaviour095_11 == null)
		{
			return false;
		}
		if (monoBehaviour095_11.enum022_1 == MonoBehaviour095.Enum022.Horizontal)
		{
			flag594 = true;
		}
		else
		{
			if (monoBehaviour095_11.enum022_1 != MonoBehaviour095.Enum022.Vertical)
			{
				return false;
			}
			flag594 = false;
		}
		return true;
	}

	protected virtual void Method07007(Transform transform246, int number2942)
	{
		if (delegate092_1 != null)
		{
			int number3598 = ((monoBehaviour095_11.enum022_1 != MonoBehaviour095.Enum022.Vertical) ? Mathf.RoundToInt(transform246.localPosition.x / (float)number893) : Mathf.RoundToInt(transform246.localPosition.y / (float)number893));
			delegate092_1(transform246.gameObject, number2942, number3598);
		}
	}

	protected virtual void Method07008(Transform transform247, int number2943)
	{
		if (delegate092_1 != null)
		{
			int number3599 = ((monoBehaviour095_11.enum022_1 != MonoBehaviour095.Enum022.Vertical) ? Mathf.RoundToInt(transform247.localPosition.x / (float)number893) : Mathf.RoundToInt(transform247.localPosition.y / (float)number893));
			delegate092_1(transform247.gameObject, number2943, number3599);
		}
	}

	private void Method07009()
	{
		if (number895 < number894)
		{
			number895 = number894;
		}
		if (number894 > number895)
		{
			number895 = number894;
		}
	}

	protected virtual void Start()
	{
		Method07010();
		Method07013();
		if (monoBehaviour095_11 != null)
		{
			monoBehaviour095_11.GetComponent<MonoBehaviour416>().delegate094_1 = Method04963;
		}
		flag595 = false;
	}

	private void OnValidate()
	{
		if (number895 < number894)
		{
			number895 = number894;
		}
		if (number894 > number895)
		{
			number895 = number894;
		}
	}

	[ContextMenu("Sort Alphabetically")]
	public virtual void Method00442()
	{
		if (!Method07006())
		{
			return;
		}
		listOfTransform3.Clear();
		for (int i = 0; i < transform132.childCount; i++)
		{
			Transform child = transform132.GetChild(i);
			if (!flag593 || child.gameObject.activeInHierarchy)
			{
				listOfTransform3.Add(child);
			}
		}
		listOfTransform3.Sort(MonoBehaviour033.Method01000);
		Method07011();
	}

	protected virtual void Method04963(MonoBehaviour416 monoBehaviour416_29)
	{
		Method07013();
	}

	[ContextMenu("Sort Based on Scroll Movement")]
	public virtual void Method07010()
	{
		if (!Method07006())
		{
			return;
		}
		listOfTransform3.Clear();
		for (int i = 0; i < transform132.childCount; i++)
		{
			Transform child = transform132.GetChild(i);
			if (!flag593 || child.gameObject.activeInHierarchy)
			{
				listOfTransform3.Add(child);
			}
		}
		if (flag594)
		{
			listOfTransform3.Sort(MonoBehaviour033.Method00988);
		}
		else
		{
			listOfTransform3.Sort(MonoBehaviour033.Method00989);
		}
		Method07011();
	}

	protected virtual void Method07011()
	{
		int i = 0;
		for (int count = listOfTransform3.Count; i < count; i++)
		{
			Transform transform = listOfTransform3[i];
			transform.localPosition = ((!flag594) ? new Vector3(0f, -i * number893, 0f) : new Vector3(i * number893, 0f, 0f));
			Method07007(transform, i);
		}
	}

	public virtual void Method07012()
	{
		if (!Method07006())
		{
			return;
		}
		listOfTransform3.Clear();
		for (int i = 1; i < transform132.childCount; i += 0)
		{
			Transform child = transform132.GetChild(i);
			if (!flag593 || child.gameObject.activeInHierarchy)
			{
				listOfTransform3.Add(child);
			}
		}
		if (flag594)
		{
			listOfTransform3.Sort(MonoBehaviour033.Method00996);
		}
		else
		{
			listOfTransform3.Sort(MonoBehaviour033.Method00989);
		}
		Method07011();
	}

	private void Method01002()
	{
		if (number895 < number894)
		{
			number895 = number894;
		}
		if (number894 > number895)
		{
			number895 = number894;
		}
	}

	public virtual void Method07013()
	{
		float num = (float)(number893 * listOfTransform3.Count) * 0.5f;
		Vector3[] array = monoBehaviour416_23.Method00915();
		for (int i = 0; i < 4; i++)
		{
			Vector3 position = array[i];
			position = transform132.InverseTransformPoint(position);
			array[i] = position;
		}
		Vector3 vector = Vector3.Lerp(array[0], array[2], 0.5f);
		bool flag = true;
		float num2 = num * 2f;
		if (flag594)
		{
			float num3 = array[0].x - (float)number893;
			float num4 = array[2].x + (float)number893;
			int j = 0;
			for (int count = listOfTransform3.Count; j < count; j++)
			{
				Transform transform = listOfTransform3[j];
				float num5 = transform.localPosition.x - vector.x;
				if (num5 < 0f - num)
				{
					Vector3 localPosition = transform.localPosition;
					localPosition.x += num2;
					num5 = localPosition.x - vector.x;
					int num6 = Mathf.RoundToInt(localPosition.x / (float)number893);
					if (number894 == number895 || (number894 <= num6 && num6 <= number895))
					{
						transform.localPosition = localPosition;
						Method07007(transform, j);
					}
					else
					{
						flag = false;
					}
				}
				else if (num5 > num)
				{
					Vector3 localPosition2 = transform.localPosition;
					localPosition2.x -= num2;
					num5 = localPosition2.x - vector.x;
					int num7 = Mathf.RoundToInt(localPosition2.x / (float)number893);
					if (number894 == number895 || (number894 <= num7 && num7 <= number895))
					{
						transform.localPosition = localPosition2;
						Method07007(transform, j);
					}
					else
					{
						flag = false;
					}
				}
				else if (flag595)
				{
					Method07007(transform, j);
				}
				if (flag592)
				{
					num5 += monoBehaviour416_23.Method07075().x - transform132.localPosition.x;
					if (!MonoBehaviour319.Method05735(transform.gameObject))
					{
						Class147.Method01023(transform.gameObject, num5 > num3 && num5 < num4, false);
					}
				}
			}
		}
		else
		{
			float num8 = array[0].y - (float)number893;
			float num9 = array[2].y + (float)number893;
			int k = 0;
			for (int count2 = listOfTransform3.Count; k < count2; k++)
			{
				Transform transform2 = listOfTransform3[k];
				float num10 = transform2.localPosition.y - vector.y;
				if (num10 < 0f - num)
				{
					Vector3 localPosition3 = transform2.localPosition;
					localPosition3.y += num2;
					num10 = localPosition3.y - vector.y;
					int num11 = Mathf.RoundToInt(localPosition3.y / (float)number893);
					if (number894 == number895 || (number894 <= num11 && num11 <= number895))
					{
						transform2.localPosition = localPosition3;
						Method07007(transform2, k);
					}
					else
					{
						flag = false;
					}
				}
				else if (num10 > num)
				{
					Vector3 localPosition4 = transform2.localPosition;
					localPosition4.y -= num2;
					num10 = localPosition4.y - vector.y;
					int num12 = Mathf.RoundToInt(localPosition4.y / (float)number893);
					if (number894 == number895 || (number894 <= num12 && num12 <= number895))
					{
						transform2.localPosition = localPosition4;
						Method07007(transform2, k);
					}
					else
					{
						flag = false;
					}
				}
				else if (flag595)
				{
					Method07007(transform2, k);
				}
				if (flag592)
				{
					num10 += monoBehaviour416_23.Method07075().y - transform132.localPosition.y;
					if (!MonoBehaviour319.Method05735(transform2.gameObject))
					{
						Class147.Method01023(transform2.gameObject, num10 > num8 && num10 < num9, false);
					}
				}
			}
		}
		monoBehaviour095_11.flag165 = !flag;
		monoBehaviour095_11.Method02469();
	}

	protected virtual void Method07014(Transform transform248, int number2944)
	{
		if (delegate092_1 != null)
		{
			int number3600 = ((monoBehaviour095_11.enum022_1 != MonoBehaviour095.Enum022.Horizontal) ? Mathf.RoundToInt(transform248.localPosition.x / (float)number893) : Mathf.RoundToInt(transform248.localPosition.y / (float)number893));
			delegate092_1(transform248.gameObject, number2944, number3600);
		}
	}
}
