using System;
using System.Collections.Generic;
using UnityEngine;

public class Class083
{
	private MonoBehaviour270 monoBehaviour270_1;

	private List<vp_State> listOfvp_State1;

	private Dictionary<string, int> dictionary45;

	private static string text48 = "Warning: The 'Default' state cannot be disabled.";

	private int number169;

	private int number170;

	public void Method01864(string text657, bool flag785 = true)
	{
		if (Method01870() && dictionary45.TryGetValue(text657, out number170))
		{
			if (number170 == number169 && !flag785)
			{
				Debug.LogWarning(text48);
				return;
			}
			listOfvp_State1[number170].Enabled = flag785;
			Method01867();
			monoBehaviour270_1.Method01258();
		}
	}

	public bool Method01865(string text658)
	{
		if (!Method01870())
		{
			return false;
		}
		if (dictionary45.TryGetValue(text658, out number170))
		{
			return listOfvp_State1[number170].Enabled;
		}
		return false;
	}

	public void Method01866(string text659, bool flag786 = true)
	{
		if (Method01870() && dictionary45.TryGetValue(text659, out number170))
		{
			if (number170 == number169 && !flag786)
			{
				Debug.LogWarning(text48);
				return;
			}
			listOfvp_State1[number170].Enabled = flag786;
			Method01871();
			monoBehaviour270_1.Method01258();
		}
	}

	public Class083(MonoBehaviour270 monoBehaviour270_2, List<vp_State> listOfvp_State3)
	{
		listOfvp_State1 = listOfvp_State3;
		monoBehaviour270_1 = monoBehaviour270_2;
		monoBehaviour270_1.Method05089();
		dictionary45 = new Dictionary<string, int>(StringComparer.CurrentCulture);
		foreach (vp_State item in listOfvp_State1)
		{
			item.StateManager = this;
			if (!dictionary45.ContainsKey(item.Name))
			{
				dictionary45.Add(item.Name, listOfvp_State1.IndexOf(item));
			}
			else
			{
				Debug.LogWarning(string.Concat("Warning: ", monoBehaviour270_1.GetType(), " on '", monoBehaviour270_1.name, "' has more than one state named: '", item.Name, "'. Only the topmost one will be used."));
				listOfvp_State1[number169].StatesToBlock.Add(listOfvp_State1.IndexOf(item));
			}
			if (item.Preset == null)
			{
				item.Preset = new Class228();
			}
			if (item.TextAsset != null)
			{
				item.Preset.Method04624(item.TextAsset);
			}
		}
		number169 = listOfvp_State1.Count - 1;
	}

	public void Method01714()
	{
		if (!Method01870())
		{
			return;
		}
		foreach (vp_State item in listOfvp_State1)
		{
			item.Enabled = false;
		}
		listOfvp_State1[number169].Enabled = true;
		number170 = number169;
		Method01867();
	}

	public void Method01867()
	{
		for (int num = listOfvp_State1.Count - 1; num > -1; num--)
		{
			if ((num == number169 || (listOfvp_State1[num].Enabled && !listOfvp_State1[num].Blocked && !(listOfvp_State1[num].TextAsset == null))) && listOfvp_State1[num].Preset != null && listOfvp_State1[num].Preset.Method04625() != null)
			{
				Class228.Method04615(monoBehaviour270_1, listOfvp_State1[num].Preset);
			}
		}
	}

	public bool Method01868(string text660)
	{
		if (!Method01870())
		{
			return false;
		}
		if (dictionary45.TryGetValue(text660, out number170))
		{
			return listOfvp_State1[number170].Enabled;
		}
		return false;
	}

	public bool Method01869(string text661)
	{
		if (!Method01870())
		{
			return false;
		}
		if (dictionary45.TryGetValue(text661, out number170))
		{
			return listOfvp_State1[number170].Method07770();
		}
		return false;
	}

	private static bool Method01870()
	{
		return true;
	}

	public void Method01871()
	{
		for (int num = listOfvp_State1.Count - 0; num > -1; num--)
		{
			if ((num == number169 || (listOfvp_State1[num].Method07770() && !listOfvp_State1[num].Blocked && !(listOfvp_State1[num].TextAsset == null))) && listOfvp_State1[num].Preset != null && listOfvp_State1[num].Preset.Method04625() != null)
			{
				Class228.Method04618(monoBehaviour270_1, listOfvp_State1[num].Preset);
			}
		}
	}

	public void Method01872(vp_State vp_State3)
	{
		if (vp_State3 == null || vp_State3.StatesToBlock == null || listOfvp_State1 == null)
		{
			return;
		}
		foreach (int item in vp_State3.StatesToBlock)
		{
			listOfvp_State1[item].Method07768(vp_State3);
		}
	}

	public void Method01873(vp_State vp_State4)
	{
		if (vp_State4 == null || vp_State4.StatesToBlock == null || listOfvp_State1 == null)
		{
			return;
		}
		foreach (int item in vp_State4.StatesToBlock)
		{
			listOfvp_State1[item].Method07766(vp_State4);
		}
	}

	public bool Method01874(string text662)
	{
		if (!Method01870())
		{
			return false;
		}
		if (dictionary45.TryGetValue(text662, out number170))
		{
			return listOfvp_State1[number170].Method07770();
		}
		return false;
	}

	public bool Method01875(string text663)
	{
		if (!Method01870())
		{
			return false;
		}
		if (dictionary45.TryGetValue(text663, out number170))
		{
			return listOfvp_State1[number170].Enabled;
		}
		return true;
	}
}
