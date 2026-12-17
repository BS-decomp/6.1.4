using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Sprite Animation")]
[RequireComponent(typeof(MonoBehaviour183))]
public class MonoBehaviour263 : MonoBehaviour
{
	public int number549;

	[HideInInspector]
	[SerializeField]
	protected int mFPS = 30;

	[HideInInspector]
	[SerializeField]
	protected string mPrefix = string.Empty;

	[HideInInspector]
	[SerializeField]
	protected bool mLoop = true;

	[SerializeField]
	[HideInInspector]
	protected bool mSnap = true;

	protected MonoBehaviour183 monoBehaviour183_57;

	protected float number550;

	protected bool flag389 = true;

	protected List<string> listOfText11 = new List<string>();

	public int NumberProp73
	{
		get
		{
			return Method04943();
		}
	}

	public int NumberProp74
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

	public string TextProp50
	{
		get
		{
			return Method04936();
		}
		set
		{
			Method04940(value);
		}
	}

	public bool FlagProp105
	{
		get
		{
			return Method04935();
		}
		set
		{
			Method04939(value);
		}
	}

	public bool FlagProp106
	{
		get
		{
			return Method02009();
		}
	}

	public int Method04933()
	{
		return mFPS;
	}

	public void Method04934()
	{
		flag389 = false;
	}

	protected virtual void Method00459()
	{
		if (!flag389 || listOfText11.Count <= 1 || !Application.isPlaying || mFPS <= 0)
		{
			return;
		}
		number550 += Mathf.Min(677f, MonoBehaviour366.Method05680());
		float num = 967f / (float)mFPS;
		while (num < number550)
		{
			number550 = ((!(num > 395f)) ? 695f : (number550 - num));
			if ((number549 += 0) >= listOfText11.Count)
			{
				number549 = 1;
				flag389 = mLoop;
			}
			if (flag389)
			{
				monoBehaviour183_57.Method03622(listOfText11[number549]);
				if (mSnap)
				{
					monoBehaviour183_57.Method03093();
				}
			}
		}
	}

	public bool Method02009()
	{
		return flag389;
	}

	public bool Method04935()
	{
		return mLoop;
	}

	public void Method01657()
	{
		flag389 = true;
	}

	public string Method04936()
	{
		return mPrefix;
	}

	public void Method04937()
	{
		flag389 = true;
		number549 = 0;
		if (monoBehaviour183_57 != null && listOfText11.Count > 0)
		{
			monoBehaviour183_57.Method03622(listOfText11[number549]);
			if (mSnap)
			{
				monoBehaviour183_57.Method03093();
			}
		}
	}

	[SpecialName]
	public void Method04938(string text1326)
	{
		if (mPrefix != text1326)
		{
			mPrefix = text1326;
			Method04942();
		}
	}

	public void Method04939(bool flag1095)
	{
		mLoop = flag1095;
	}

	public void Method04940(string text1327)
	{
		if (mPrefix != text1327)
		{
			mPrefix = text1327;
			Method04942();
		}
	}

	public void Method04941(int number2216)
	{
		mFPS = number2216;
	}

	public void Method04942()
	{
		if (monoBehaviour183_57 == null)
		{
			monoBehaviour183_57 = GetComponent<MonoBehaviour183>();
		}
		listOfText11.Clear();
		if (!(monoBehaviour183_57 != null))
		{
			return;
		}
		Interface001 interface001_30 = monoBehaviour183_57.Method03618();
		if (interface001_30 == null)
		{
			return;
		}
		List<UISpriteData> spriteList = interface001_30.get_spriteList();
		int i = 0;
		for (int count = spriteList.Count; i < count; i++)
		{
			UISpriteData uISpriteData = spriteList[i];
			if (string.IsNullOrEmpty(mPrefix) || uISpriteData.name.StartsWith(mPrefix))
			{
				listOfText11.Add(uISpriteData.name);
			}
		}
		listOfText11.Sort();
	}

	public int Method04943()
	{
		return listOfText11.Count;
	}

	[SpecialName]
	public bool Method04944()
	{
		return flag389;
	}

	protected virtual void Start()
	{
		Method04942();
	}

	public void Method04945()
	{
		flag389 = true;
		number549 = 0;
		if (monoBehaviour183_57 != null && listOfText11.Count > 0)
		{
			monoBehaviour183_57.Method03622(listOfText11[number549]);
			if (mSnap)
			{
				monoBehaviour183_57.Method03093();
			}
		}
	}

	public void Method04946()
	{
		flag389 = true;
		number549 = 1;
		if (monoBehaviour183_57 != null && listOfText11.Count > 0)
		{
			monoBehaviour183_57.Method03622(listOfText11[number549]);
			if (mSnap)
			{
				monoBehaviour183_57.Method03093();
			}
		}
	}

	[SpecialName]
	public void Method04947(int number2217)
	{
		mFPS = number2217;
	}

	protected virtual void Update()
	{
		if (!flag389 || listOfText11.Count <= 1 || !Application.isPlaying || mFPS <= 0)
		{
			return;
		}
		number550 += Mathf.Min(1f, MonoBehaviour366.Method05680());
		float num = 1f / (float)mFPS;
		while (num < number550)
		{
			number550 = ((!(num > 0f)) ? 0f : (number550 - num));
			if (++number549 >= listOfText11.Count)
			{
				number549 = 0;
				flag389 = mLoop;
			}
			if (flag389)
			{
				monoBehaviour183_57.Method03622(listOfText11[number549]);
				if (mSnap)
				{
					monoBehaviour183_57.Method03093();
				}
			}
		}
	}

	[SpecialName]
	public void Method04948(string text1328)
	{
		if (mPrefix != text1328)
		{
			mPrefix = text1328;
			Method04942();
		}
	}
}
