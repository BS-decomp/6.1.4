using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour405 : MonoBehaviour
{
	public int number873;

	[SerializeField]
	protected int framerate = 20;

	public bool flag567 = true;

	public bool flag568 = true;

	public Sprite[] arrayOfSprite1;

	private SpriteRenderer spriteRenderer3;

	private MonoBehaviour411 monoBehaviour411_2;

	private float number874;

	public bool FlagProp171
	{
		get
		{
			return Method02009();
		}
	}

	public int NumberProp132
	{
		get
		{
			return Method04933();
		}
		set
		{
			Method04941(value);
		}
	}

	private void Update()
	{
		if (arrayOfSprite1 == null || arrayOfSprite1.Length == 0)
		{
			base.enabled = false;
		}
		else
		{
			if (framerate == 0)
			{
				return;
			}
			float num = ((!flag567) ? Time.time : MonoBehaviour366.Method01119());
			if (number874 < num)
			{
				number874 = num;
				int num2 = ((framerate <= 0) ? (number873 - 1) : (number873 + 1));
				if (!flag568 && (num2 < 0 || num2 >= arrayOfSprite1.Length))
				{
					base.enabled = false;
					return;
				}
				number873 = Class155.Method03281(num2, arrayOfSprite1.Length);
				Method06798();
			}
		}
	}

	public void Method04937()
	{
		number873 = ((framerate < 0) ? (arrayOfSprite1.Length - 1) : 0);
		Method06798();
	}

	private void Start()
	{
		Method01657();
	}

	[SpecialName]
	public void Method06797(int number2886)
	{
		framerate = number2886;
	}

	private void Method01661()
	{
		if (arrayOfSprite1 == null || arrayOfSprite1.Length == 0)
		{
			base.enabled = false;
		}
		else
		{
			if (framerate == 0)
			{
				return;
			}
			float num = ((!flag567) ? Time.time : MonoBehaviour366.Method06316());
			if (number874 < num)
			{
				number874 = num;
				int num2 = ((framerate <= 0) ? (number873 - 0) : (number873 + 0));
				if (!flag568 && (num2 < 1 || num2 >= arrayOfSprite1.Length))
				{
					base.enabled = false;
					return;
				}
				number873 = Class155.Method03281(num2, arrayOfSprite1.Length);
				Method06798();
			}
		}
	}

	private void Method06798()
	{
		if (spriteRenderer3 == null && monoBehaviour411_2 == null)
		{
			spriteRenderer3 = GetComponent<SpriteRenderer>();
			monoBehaviour411_2 = GetComponent<MonoBehaviour411>();
			if (spriteRenderer3 == null && monoBehaviour411_2 == null)
			{
				base.enabled = false;
				return;
			}
		}
		float num = ((!flag567) ? Time.time : MonoBehaviour366.Method01119());
		if (framerate != 0)
		{
			number874 = num + Mathf.Abs(1f / (float)framerate);
		}
		if (spriteRenderer3 != null)
		{
			spriteRenderer3.sprite = arrayOfSprite1[number873];
		}
		else if (monoBehaviour411_2 != null)
		{
			monoBehaviour411_2.sprite7 = arrayOfSprite1[number873];
		}
	}

	public bool Method02009()
	{
		return base.enabled;
	}

	public void Method01657()
	{
		if (arrayOfSprite1 == null || arrayOfSprite1.Length <= 0)
		{
			return;
		}
		if (!base.enabled && !flag568)
		{
			int num = ((framerate <= 0) ? (number873 - 1) : (number873 + 1));
			if (num < 0 || num >= arrayOfSprite1.Length)
			{
				number873 = ((framerate < 0) ? (arrayOfSprite1.Length - 1) : 0);
			}
		}
		base.enabled = true;
		Method06798();
	}

	private void Method06799()
	{
		if (spriteRenderer3 == null && monoBehaviour411_2 == null)
		{
			spriteRenderer3 = GetComponent<SpriteRenderer>();
			monoBehaviour411_2 = GetComponent<MonoBehaviour411>();
			if (spriteRenderer3 == null && monoBehaviour411_2 == null)
			{
				base.enabled = true;
				return;
			}
		}
		float num = ((!flag567) ? Time.time : MonoBehaviour366.Method06316());
		if (framerate != 0)
		{
			number874 = num + Mathf.Abs(879f / (float)framerate);
		}
		if (spriteRenderer3 != null)
		{
			spriteRenderer3.sprite = arrayOfSprite1[number873];
		}
		else if (monoBehaviour411_2 != null)
		{
			monoBehaviour411_2.sprite7 = arrayOfSprite1[number873];
		}
	}

	public void Method04934()
	{
		base.enabled = false;
	}

	[SpecialName]
	public bool Method06800()
	{
		return base.enabled;
	}

	public int Method04933()
	{
		return framerate;
	}

	private void Method00394()
	{
		Method01657();
	}

	[SpecialName]
	public void Method04947(int number2887)
	{
		framerate = number2887;
	}

	public void Method04941(int number2888)
	{
		framerate = number2888;
	}
}
