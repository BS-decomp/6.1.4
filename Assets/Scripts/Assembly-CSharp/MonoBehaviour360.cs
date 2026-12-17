using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour360 : MonoBehaviour109
{
	[Range(1f, 50f)]
	public int number756 = 1;

	public int number757 = 50;

	[Range(1f, 20f)]
	public int number758 = 1;

	public GameObject gameObject137;

	[HideInInspector]
	public int number759 = 50;

	private GameObject gameObject138;

	public GameObject GameObjectProp13
	{
		get
		{
			return Method00901();
		}
	}

	public bool FlagProp149
	{
		get
		{
			return Method06177();
		}
		set
		{
			Method02270(value);
		}
	}

	public void Method00419(Struct016 struct016_80)
	{
		if (struct016_80.enum092_3 == Enum092.Red)
		{
			MonoBehaviour182.Method03849();
			MonoBehaviour275.Method05225((byte)number756);
		}
	}

	public GameObject Method00901()
	{
		if (gameObject138 == null)
		{
			gameObject138 = base.gameObject;
		}
		return gameObject138;
	}

	[SpecialName]
	public void Method06172(bool flag1292)
	{
		Method04022().SetActive(flag1292);
		if (gameObject137 != null)
		{
			gameObject137.SetActive(!flag1292);
		}
	}

	private void Method03636()
	{
		Method06172(true);
	}

	[SpecialName]
	public GameObject Method04022()
	{
		if (gameObject138 == null)
		{
			gameObject138 = base.gameObject;
		}
		return gameObject138;
	}

	public void Method02270(bool flag1293)
	{
		Method00901().SetActive(flag1293);
		if (gameObject137 != null)
		{
			gameObject137.SetActive(!flag1293);
		}
	}

	private void Method06173()
	{
		Method06172(true);
		number757 = number759;
	}

	private void Method06174()
	{
		Method02270(true);
		number757 = number759;
	}

	public void Method03996()
	{
		number757 -= MonoBehaviour403.int1;
		number757 = Mathf.Clamp(number757, MonoBehaviour403.int0, number759);
	}

	public void Method06175()
	{
		number757 -= MonoBehaviour403.int1;
		number757 = Mathf.Clamp(number757, MonoBehaviour403.int0, number759);
	}

	private void Start()
	{
		if (Class033.Method01084().Method05811() == GameMode.ZombieSurvival)
		{
			number759 = number757;
			MonoBehaviour005.Method00372("Button" + number758, Method06174);
			MonoBehaviour005.Method00372("StartRound", Method01802);
			MonoBehaviour005.Method00372("WaitPlayer", Method01802);
		}
	}

	private void Method06176()
	{
		Method02270(true);
		number757 = number759;
	}

	public bool Method06177()
	{
		return Method00901().activeSelf;
	}

	private void Method01802()
	{
		Method02270(false);
	}
}
