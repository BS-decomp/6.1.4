using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class vp_State
{
	public IIJIIJJIJJIIIJJJIJJIIJJJIJJIIJIIIIJIJJJJIJJIJII StateManager;

	public string TypeName;

	public string Name;

	public TextAsset TextAsset;

	public JIIJJIJJJIIJJIJJJIIJJIIJIJIJJJJJJJIIIIJIIIIIIII Preset;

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
					StateManager.IJIIJJJJJIIIIJIJJIJIJIIJJJJIIJIJJJJIIJIIIIJJIJJ(this);
				}
				else
				{
					StateManager.IIJIIJJIJIIIJJIJIJJIJJIIJJIJJIIJJIJIIJJJIIIIIIJ(this);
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

	public vp_State(string IJJJIIIJIIIIJJIJJIJJIIJJIIIIIIJIIIIIIJJIJIIIJIJ, string IJIJJIJIIJIIIIIIIJJIJJIJJJIJIIIIIIJIJIIIJJIJIIJ = "Untitled", string IJIIJIJIJIJJIJJJIJIJIIJIJIIJJJJIIIIIIIJIIJIIJIJ = null, TextAsset IIJJJIJIIJIJIJIIJIJIJJJIIIIIJIJJJJJJJJJJIIJIIJI = null)
	{
		TypeName = IJJJIIIJIIIIJJIJJIJJIIJJIIIIIIJIIIIIIJJIJIIIJIJ;
		Name = IJIJJIJIIJIIIIIIIJJIJJIJJJIJIIIIIIJIJIIIJJIJIIJ;
		TextAsset = IIJJJIJIIJIJIJIIJIJIJJJIIIIIJIJJJJJJJJJJIIJIIJI;
	}

	public void JJJIJJJIJIJIIIJIJJIJJJJIJIJJIIIIIJIJJJJIIJIIIIJ(vp_State JJJJJJJIJJJIIIIJIJJIJIJJJJJIIIJJJJJJIIIJJIJIJIJ)
	{
		if (CurrentlyBlockedBy.Contains(JJJJJJJIJJJIIIIJIJJIJIJJJJJIIIJJJJJJIIIJJIJIJIJ))
		{
			CurrentlyBlockedBy.Remove(JJJJJJJIJJJIIIIJIJJIJIJJJJJIIIJJJJJJIIIJJIJIJIJ);
		}
	}

	[SpecialName]
	public void JJJJJJIIJJIIIJIIIJJJJJJIIIJIIIJJIJJJJJJJJIIIJII(bool IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI)
	{
		m_Enabled = IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI;
		if (Application.isPlaying && StateManager != null)
		{
			if (m_Enabled)
			{
				StateManager.IJIIJJJJJIIIIJIJJIJIJIIJJJJIIJIJJJJIIJIIIIJJIJJ(this);
			}
			else
			{
				StateManager.IIJIIJJIJIIIJJIJIJJIJJIIJJIJJIIJJIJIIJJJIIIIIIJ(this);
			}
		}
	}

	public void JJIIIIIJIIIJJJIIJJJJIIJIIJIJIIJJIJJIIIJJIIIIJIJ(vp_State JJJJJJJIJJJIIIIJIJJIJIJJJJJIIIJJJJJJIIIJJIJIJIJ)
	{
		if (!CurrentlyBlockedBy.Contains(JJJJJJJIJJJIIIIJIJJIJIJJJJJIIIJJJJJJIIIJJIJIJIJ))
		{
			CurrentlyBlockedBy.Add(JJJJJJJIJJJIIIIJIJJIJIJJJJJIIIJJJJJJIIIJJIJIJIJ);
		}
	}

	[SpecialName]
	public bool IIIIIIIJIJIJJJIIIIJJIIJIIJIJIJJIJJJJJIJIJIIIIIJ()
	{
		return m_Enabled;
	}

	public void IIJIIIJIIIJJIIIJJJJIJIJJIIJJIJJJIJIJJIIIJJIJIJJ(vp_State JJJJJJJIJJJIIIIJIJJIJIJJJJJIIIJJJJJJIIIJJIJIJIJ)
	{
		if (CurrentlyBlockedBy.Contains(JJJJJJJIJJJIIIIJIJJIJIJJJJJIIIJJJJJJIIIJJIJIJIJ))
		{
			CurrentlyBlockedBy.Remove(JJJJJJJIJJJIIIIJIJJIJIJJJJJIIIJJJJJJIIIJJIJIJIJ);
		}
	}

	[SpecialName]
	public int JIJJJIIIJJJJIIIJIIIIJJJJJIJJJJIIIJIJJIIJJJJJIII()
	{
		return CurrentlyBlockedBy.Count;
	}

	[SpecialName]
	public bool IIJIJIJIIJIIJJIJIJIIJIJJJIIJIIJJIIIIJIJJIJJJJJI()
	{
		return m_Enabled;
	}

	[SpecialName]
	public void IIIJJJJIIIJJIIIJJJIJIIIIIJIJJIJIJIIJIIJIIJJJIJJ(bool IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI)
	{
		m_Enabled = IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI;
		if (Application.isPlaying && StateManager != null)
		{
			if (m_Enabled)
			{
				StateManager.IJIIJJJJJIIIIJIJJIJIJIIJJJJIIJIJJJJIIJIIIIJJIJJ(this);
			}
			else
			{
				StateManager.IIJIIJJIJIIIJJIJIJJIJJIIJJIJJIIJJIJIIJJJIIIIIIJ(this);
			}
		}
	}
}
