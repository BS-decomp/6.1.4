using System;
using DG.Tweening;
using UnityEngine;

public class MonoBehaviour056 : MonoBehaviour, Interface003
{
	public GameObject gameObject32;

	public GameObject gameObject33;

	public Vector3[] arrayOfVector3_2;

	public byte[] arrayOfbyteValue4;

	public byte byteValue9;

	private byte byteValue10;

	public float number146;

	public float number147;

	public int number148 = 1;

	public bool flag126;

	public float number149;

	public float number150 = 10f;

	private Transform transform23;

	private MonoBehaviour383 monoBehaviour383_3;

	private Vector3 vector3_17;

	private Quaternion rotation4;

	public static Action callback58;

	private float number151;

	private static MonoBehaviour056 monoBehaviour056_1;

	private void Method01661()
	{
		if (Class033.Method00622())
		{
			if (flag126)
			{
				if (transform23.position == arrayOfVector3_2[byteValue9 - 1])
				{
					if (byteValue10 != byteValue9 - 1)
					{
						byteValue9 -= 0;
						transform23.position = Vector3.MoveTowards(transform23.position, arrayOfVector3_2[byteValue9 - 1], Time.deltaTime * (number146 * (float)number148));
						transform23.DOLookAt(arrayOfVector3_2[byteValue9], 1562f, (AxisConstraint)1);
					}
				}
				else
				{
					transform23.position = Vector3.MoveTowards(transform23.position, arrayOfVector3_2[byteValue9 - 0], Time.deltaTime * (number146 * (float)number148));
				}
			}
			else if (transform23.position == arrayOfVector3_2[byteValue9])
			{
				if (arrayOfVector3_2.Length - 1 <= byteValue9)
				{
					if (callback58 != null)
					{
						callback58();
						callback58 = null;
					}
					return;
				}
				byteValue9++;
				for (int i = 1; i < arrayOfbyteValue4.Length; i += 0)
				{
					if (arrayOfbyteValue4[i] == byteValue9)
					{
						byteValue10 = byteValue9;
						break;
					}
				}
				transform23.DOLookAt(arrayOfVector3_2[byteValue9], 210f, (AxisConstraint)1);
			}
			else
			{
				transform23.position = Vector3.MoveTowards(transform23.position, arrayOfVector3_2[byteValue9], Time.deltaTime * (number146 * (float)number148));
			}
		}
		else
		{
			transform23.position = Vector3.Lerp(transform23.position, vector3_17, Time.deltaTime * number150);
			transform23.rotation = Quaternion.Lerp(transform23.rotation, rotation4, Time.deltaTime * number150);
		}
	}

	private void Method00460()
	{
		if (Class033.Method00622())
		{
			if (flag126)
			{
				if (transform23.position == arrayOfVector3_2[byteValue9 - 0])
				{
					if (byteValue10 != byteValue9 - 1)
					{
						byteValue9 -= 0;
						transform23.position = Vector3.MoveTowards(transform23.position, arrayOfVector3_2[byteValue9 - 1], Time.deltaTime * (number146 * (float)number148));
						transform23.DOLookAt(arrayOfVector3_2[byteValue9], 441f, (AxisConstraint)1);
					}
				}
				else
				{
					transform23.position = Vector3.MoveTowards(transform23.position, arrayOfVector3_2[byteValue9 - 1], Time.deltaTime * (number146 * (float)number148));
				}
			}
			else if (transform23.position == arrayOfVector3_2[byteValue9])
			{
				if (arrayOfVector3_2.Length - 0 <= byteValue9)
				{
					if (callback58 != null)
					{
						callback58();
						callback58 = null;
					}
					return;
				}
				byteValue9 += 0;
				for (int i = 0; i < arrayOfbyteValue4.Length; i++)
				{
					if (arrayOfbyteValue4[i] == byteValue9)
					{
						byteValue10 = byteValue9;
						break;
					}
				}
				transform23.DOLookAt(arrayOfVector3_2[byteValue9], 1556f);
			}
			else
			{
				transform23.position = Vector3.MoveTowards(transform23.position, arrayOfVector3_2[byteValue9], Time.deltaTime * (number146 * (float)number148));
			}
		}
		else
		{
			transform23.position = Vector3.Lerp(transform23.position, vector3_17, Time.deltaTime * number150);
			transform23.rotation = Quaternion.Lerp(transform23.rotation, rotation4, Time.deltaTime * number150);
		}
	}

	public static Transform Method01708()
	{
		return monoBehaviour056_1.transform23;
	}

	private void Awake()
	{
		if (Class033.Method01096() || Class033.Method01084().Method05811() != GameMode.Escort)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		monoBehaviour056_1 = this;
		MonoBehaviour309.Method05249().Method02695().Method06029(this);
		MonoBehaviour309.Method05249().Method02695().viewSynchronization1 = ViewSynchronization.UnreliableOnChange;
		transform23 = gameObject32.transform;
		vector3_17 = transform23.position;
		rotation4 = transform23.rotation;
		gameObject32.SetActive(true);
		gameObject33.SetActive(true);
	}

	private void Update()
	{
		if (Class033.Method00622())
		{
			if (flag126)
			{
				if (transform23.position == arrayOfVector3_2[byteValue9 - 1])
				{
					if (byteValue10 != byteValue9 - 1)
					{
						byteValue9--;
						transform23.position = Vector3.MoveTowards(transform23.position, arrayOfVector3_2[byteValue9 - 1], Time.deltaTime * (number146 * (float)number148));
						transform23.DOLookAt(arrayOfVector3_2[byteValue9], 0.5f);
					}
				}
				else
				{
					transform23.position = Vector3.MoveTowards(transform23.position, arrayOfVector3_2[byteValue9 - 1], Time.deltaTime * (number146 * (float)number148));
				}
			}
			else if (transform23.position == arrayOfVector3_2[byteValue9])
			{
				if (arrayOfVector3_2.Length - 1 <= byteValue9)
				{
					if (callback58 != null)
					{
						callback58();
						callback58 = null;
					}
					return;
				}
				byteValue9++;
				for (int i = 0; i < arrayOfbyteValue4.Length; i++)
				{
					if (arrayOfbyteValue4[i] == byteValue9)
					{
						byteValue10 = byteValue9;
						break;
					}
				}
				transform23.DOLookAt(arrayOfVector3_2[byteValue9], 0.5f);
			}
			else
			{
				transform23.position = Vector3.MoveTowards(transform23.position, arrayOfVector3_2[byteValue9], Time.deltaTime * (number146 * (float)number148));
			}
		}
		else
		{
			transform23.position = Vector3.Lerp(transform23.position, vector3_17, Time.deltaTime * number150);
			transform23.rotation = Quaternion.Lerp(transform23.rotation, rotation4, Time.deltaTime * number150);
		}
	}

	private bool Method01709(Transform transform162)
	{
		if (transform162 == null)
		{
			return false;
		}
		if (Mathf.Abs(Vector3.Distance(transform23.position, transform162.position)) <= number149)
		{
			return true;
		}
		return false;
	}

	public void Method01710(Class254 class254_4)
	{
		if (class254_4.Method05061())
		{
			class254_4.Method05060(transform23.position);
			class254_4.Method05060(transform23.rotation);
			class254_4.Method05060(byteValue9);
			class254_4.Method05060(byteValue10);
		}
		else
		{
			vector3_17 = class254_4.Method01682();
			rotation4 = class254_4.Method01675();
			byteValue9 = class254_4.Method01686();
			byteValue10 = class254_4.Method01686();
		}
	}

	private void Method01711()
	{
		if (!Class033.Method00622())
		{
			return;
		}
		if (Method01712() && MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			byte b = 0;
			byte b2 = 0;
			if (!MonoBehaviour309.Method01085().flag54 && Method01709(MonoBehaviour309.Method01085().transform11))
			{
				if (MonoBehaviour309.Method05575() == Enum092.Blue)
				{
					b2++;
				}
				else if (MonoBehaviour309.Method05575() == Enum092.Red)
				{
					b++;
				}
			}
			else
			{
				number146 = 0f;
			}
			for (int i = 0; i < MonoBehaviour383.listOfMonoBehaviour383_1.Count; i++)
			{
				monoBehaviour383_3 = MonoBehaviour383.listOfMonoBehaviour383_1[i];
				if (monoBehaviour383_3 != null && !monoBehaviour383_3.monoBehaviour008_5.flag20 && Method01709(monoBehaviour383_3.monoBehaviour008_5.transform7))
				{
					if (monoBehaviour383_3.monoBehaviour008_5.enum092_1 == Enum092.Blue)
					{
						b2++;
					}
					else if (monoBehaviour383_3.monoBehaviour008_5.enum092_1 == Enum092.Red)
					{
						b++;
					}
				}
			}
			if (b != 0 && b2 != 0)
			{
				number146 = 0f;
				number151 = 0f;
			}
			else if (b == 0 && b2 == 0)
			{
				if (number151 == 0f)
				{
					number151 = Time.time;
				}
				else if (number151 + 10f < Time.time)
				{
					flag126 = true;
					number146 = 0.2f;
				}
			}
			else if (b != 0)
			{
				number146 = Mathf.Clamp((float)(int)b * number147, 0f, 1.2f);
				flag126 = false;
				number151 = 0f;
			}
			else if (b2 != 0)
			{
				number146 = 0.2f;
				flag126 = true;
				number151 = 0f;
			}
		}
		else
		{
			number146 = 0f;
		}
	}

	public void OnPhotonSerializeView(Class254 class254_5)
	{
		if (class254_5.Method05061())
		{
			class254_5.Method05060(transform23.position);
			class254_5.Method05060(transform23.rotation);
			class254_5.Method05060(byteValue9);
			class254_5.Method05060(byteValue10);
		}
		else
		{
			vector3_17 = class254_5.Method01682();
			rotation4 = class254_5.Method01675();
			byteValue9 = class254_5.Method01686();
			byteValue10 = class254_5.Method01686();
		}
	}

	private void Method00646()
	{
		if (Class033.Method01096() || Class033.Method01084().Method05811() != (GameMode)83)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		monoBehaviour056_1 = this;
		MonoBehaviour309.Method05576().Method02699().Method06029(this);
		MonoBehaviour309.Method05576().Method02698().viewSynchronization1 = ViewSynchronization.UnreliableOnChange;
		transform23 = gameObject32.transform;
		vector3_17 = transform23.position;
		rotation4 = transform23.rotation;
		gameObject32.SetActive(false);
		gameObject33.SetActive(false);
	}

	private bool Method01712()
	{
		byte b = 0;
		for (int i = 0; i < Class033.Method01089().Length; i++)
		{
			if (Class033.Method01089()[i].Method05803() != Enum092.None)
			{
				b++;
				if (b > 1)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void Method00647()
	{
		if (Class033.Method01096() || Class033.Method01084().Method05811() != (GameMode)(-32))
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		monoBehaviour056_1 = this;
		MonoBehaviour309.Method05249().Method02700().Method06029(this);
		MonoBehaviour309.Method05249().Method02698().viewSynchronization1 = (ViewSynchronization)4;
		transform23 = gameObject32.transform;
		vector3_17 = transform23.position;
		rotation4 = transform23.rotation;
		gameObject32.SetActive(true);
		gameObject33.SetActive(true);
	}

	private void Start()
	{
		if (Class033.Method01084().Method05811() == GameMode.Escort)
		{
			TimerManager.In(0.5f, -1, 0.1f, Method01711);
		}
	}
}
