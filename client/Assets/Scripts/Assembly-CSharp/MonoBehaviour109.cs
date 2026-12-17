using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour109 : MonoBehaviour
{
	private MonoBehaviour346 monoBehaviour346_2;

	public MonoBehaviour346 MonoBehaviour346Prop1
	{
		get
		{
			return Method02695();
		}
	}

	[Obsolete("Use a photonView")]
	public MonoBehaviour346 MonoBehaviour346Prop2
	{
		get
		{
			return Method02697();
		}
	}

	[SpecialName]
	public MonoBehaviour346 Method02694()
	{
		Debug.LogWarning("name");
		return MonoBehaviour346.Method00607(this);
	}

	public MonoBehaviour346 Method02695()
	{
		if (monoBehaviour346_2 == null)
		{
			monoBehaviour346_2 = MonoBehaviour346.Method00607(this);
		}
		return monoBehaviour346_2;
	}

	[SpecialName]
	public MonoBehaviour346 Method02696()
	{
		if (monoBehaviour346_2 == null)
		{
			monoBehaviour346_2 = MonoBehaviour346.Method00607(this);
		}
		return monoBehaviour346_2;
	}

	public MonoBehaviour346 Method02697()
	{
		Debug.LogWarning("Why are you still using networkView? should be PhotonView?");
		return MonoBehaviour346.Method00607(this);
	}

	[SpecialName]
	public MonoBehaviour346 Method02698()
	{
		if (monoBehaviour346_2 == null)
		{
			monoBehaviour346_2 = MonoBehaviour346.Method00607(this);
		}
		return monoBehaviour346_2;
	}

	[SpecialName]
	public MonoBehaviour346 Method02699()
	{
		if (monoBehaviour346_2 == null)
		{
			monoBehaviour346_2 = MonoBehaviour346.Method00607(this);
		}
		return monoBehaviour346_2;
	}

	[SpecialName]
	public MonoBehaviour346 Method02700()
	{
		if (monoBehaviour346_2 == null)
		{
			monoBehaviour346_2 = MonoBehaviour346.Method00607(this);
		}
		return monoBehaviour346_2;
	}
}
