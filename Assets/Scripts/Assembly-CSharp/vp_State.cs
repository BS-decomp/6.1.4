using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class vp_State
{
	public Class083 StateManager;

	public string TypeName;

	public string Name;

	public TextAsset TextAsset;

	public Class228 Preset;

	public List<int> StatesToBlock;

	[NonSerialized]
	protected bool m_Enabled;

	[NonSerialized]
	protected List<vp_State> m_CurrentlyBlockedBy;

	public bool Enabled
	{
		get
		{
			return m_Enabled;
		}
		set
		{
			m_Enabled = value;
			if (Application.isPlaying && StateManager != null)
			{
				if (m_Enabled)
				{
					StateManager.Method01873(this);
				}
				else
				{
					StateManager.Method01872(this);
				}
			}
		}
	}

	public bool Blocked
	{
		get
		{
			return CurrentlyBlockedBy.Count > 0;
		}
	}

	public int BlockCount
	{
		get
		{
			return CurrentlyBlockedBy.Count;
		}
	}

	protected List<vp_State> CurrentlyBlockedBy
	{
		get
		{
			if (m_CurrentlyBlockedBy == null)
			{
				m_CurrentlyBlockedBy = new List<vp_State>();
			}
			return m_CurrentlyBlockedBy;
		}
	}

	public vp_State(string text1985, string text1984 = "Untitled", string text1983 = null, TextAsset textAsset13 = null)
	{
		TypeName = text1985;
		Name = text1984;
		TextAsset = textAsset13;
	}

	public void Method07764(vp_State vp_State5)
	{
		if (CurrentlyBlockedBy.Contains(vp_State5))
		{
			CurrentlyBlockedBy.Remove(vp_State5);
		}
	}

	[SpecialName]
	public void Method07765(bool flag1465)
	{
		m_Enabled = flag1465;
		if (Application.isPlaying && StateManager != null)
		{
			if (m_Enabled)
			{
				StateManager.Method01873(this);
			}
			else
			{
				StateManager.Method01872(this);
			}
		}
	}

	public void Method07766(vp_State vp_State6)
	{
		if (!CurrentlyBlockedBy.Contains(vp_State6))
		{
			CurrentlyBlockedBy.Add(vp_State6);
		}
	}

	[SpecialName]
	public bool Method07767()
	{
		return m_Enabled;
	}

	public void Method07768(vp_State vp_State7)
	{
		if (CurrentlyBlockedBy.Contains(vp_State7))
		{
			CurrentlyBlockedBy.Remove(vp_State7);
		}
	}

	[SpecialName]
	public int Method07769()
	{
		return CurrentlyBlockedBy.Count;
	}

	[SpecialName]
	public bool Method07770()
	{
		return m_Enabled;
	}

	[SpecialName]
	public void Method07771(bool flag1466)
	{
		m_Enabled = flag1466;
		if (Application.isPlaying && StateManager != null)
		{
			if (m_Enabled)
			{
				StateManager.Method01873(this);
			}
			else
			{
				StateManager.Method01872(this);
			}
		}
	}
}
