using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("NGUI/UI/Image Button")]
public class MonoBehaviour357 : MonoBehaviour
{
	public MonoBehaviour183 monoBehaviour183_69;

	public string text246;

	public string text247;

	public string text248;

	public string text249;

	public bool flag510 = true;

	public bool FlagProp148
	{
		get
		{
			return Method03739();
		}
		set
		{
			Method03743(value);
		}
	}

	[SpecialName]
	public void Method03747(bool flag1281)
	{
		Collider collider = (Collider)base.GetComponent<Collider>();
		if ((bool)collider && collider.enabled != flag1281)
		{
			collider.enabled = flag1281;
			Method06160();
		}
	}

	private void OnEnable()
	{
		if (monoBehaviour183_69 == null)
		{
			monoBehaviour183_69 = GetComponentInChildren<MonoBehaviour183>();
		}
		Method06162();
	}

	private void Method00675(bool flag1282)
	{
		if (flag1282)
		{
			Method03741(text248);
		}
		else
		{
			Method06162();
		}
	}

	private void Method06159(bool flag1283)
	{
		if (flag1283)
		{
			Method03741(text248);
		}
		else
		{
			Method06162();
		}
	}

	private void Method06160()
	{
		if (monoBehaviour183_69 != null)
		{
			if (Method03739())
			{
				Method03741((!MonoBehaviour319.Method05700(base.gameObject)) ? text246 : text247);
			}
			else
			{
				Method03741(text249);
			}
		}
	}

	[SpecialName]
	public bool Method06161()
	{
		Collider collider = (Collider)base.GetComponent<Collider>();
		return !collider || collider.enabled;
	}

	private void Method04078(bool flag1284)
	{
		if (flag1284)
		{
			Method06163(text248);
		}
		else
		{
			Method06162();
		}
	}

	private void OnValidate()
	{
		if (monoBehaviour183_69 != null)
		{
			if (string.IsNullOrEmpty(text246))
			{
				text246 = monoBehaviour183_69.Method03632();
			}
			if (string.IsNullOrEmpty(text247))
			{
				text247 = monoBehaviour183_69.Method03632();
			}
			if (string.IsNullOrEmpty(text248))
			{
				text248 = monoBehaviour183_69.Method03632();
			}
			if (string.IsNullOrEmpty(text249))
			{
				text249 = monoBehaviour183_69.Method03632();
			}
		}
	}

	private void Method03741(string text1641)
	{
		if (string.IsNullOrEmpty(text1641))
		{
			return;
		}
		Interface001 interface001_45 = monoBehaviour183_69.Method03618();
		if (interface001_45 == null)
		{
			return;
		}
		Interface001 iIIIIJIIJJJIJIJIJJIIIIJIIIJJJJJIIJIIIIIIIJIIJIJ2 = interface001_45;
		if (iIIIIJIIJJJIJIJIJJIIIIJIIIJJJJJIIJIIIIIIIJIIJIJ2 != null && iIIIIJIIJJJIJIJIJJIIIIJIIIJJJJJIIJIIIIIIIJIIJIJ2.Method00439(text1641) != null)
		{
			monoBehaviour183_69.Method03622(text1641);
			if (flag510)
			{
				monoBehaviour183_69.Method03093();
			}
		}
	}

	private void Method06162()
	{
		if (monoBehaviour183_69 != null)
		{
			if (Method03739())
			{
				Method03741((!MonoBehaviour319.Method05700(base.gameObject)) ? text246 : text247);
			}
			else
			{
				Method03741(text249);
			}
		}
	}

	public bool Method03739()
	{
		Collider collider = (Collider)base.GetComponent<Collider>();
		return (bool)collider && collider.enabled;
	}

	private void Method02364(bool flag1285)
	{
		if (flag1285)
		{
			Method06163(text248);
		}
		else
		{
			Method06162();
		}
	}

	public void Method03743(bool flag1286)
	{
		Collider collider = (Collider)base.GetComponent<Collider>();
		if ((bool)collider && collider.enabled != flag1286)
		{
			collider.enabled = flag1286;
			Method06162();
		}
	}

	private void Method06163(string text1642)
	{
		if (string.IsNullOrEmpty(text1642))
		{
			return;
		}
		Interface001 interface001_46 = monoBehaviour183_69.Method03618();
		if (interface001_46 == null)
		{
			return;
		}
		Interface001 iIIIIJIIJJJIJIJIJJIIIIJIIIJJJJJIIJIIIIIIIJIIJIJ2 = interface001_46;
		if (iIIIIJIIJJJIJIJIJJIIIIJIIIJJJJJIIJIIIIIIIJIIJIJ2 != null && iIIIIJIIJJJIJIJIJJIIIIJIIIJJJJJIIJIIIIIIIJIIJIJ2.Method00439(text1642) != null)
		{
			monoBehaviour183_69.Method03622(text1642);
			if (flag510)
			{
				monoBehaviour183_69.Method03093();
			}
		}
	}

	private void Method02362(bool flag1287)
	{
		if (Method03739() && monoBehaviour183_69 != null)
		{
			Method03741((!flag1287) ? text246 : text247);
		}
	}
}
