using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class GameSettings : ScriptableObject
{
	public CryptoString[] Keys;

	public string PhotonID;

	public string InAppPublicKey;

	public List<WeaponData> Weapons = new List<WeaponData>();

	public List<WeaponStoreData> WeaponsStore = new List<WeaponStoreData>();

	public List<Vector2> WeaponsCaseSize = new List<Vector2>();

	public List<PlayerStoreSkinData> PlayerStoreHead = new List<PlayerStoreSkinData>();

	public List<PlayerStoreSkinData> PlayerStoreBody = new List<PlayerStoreSkinData>();

	public List<PlayerStoreSkinData> PlayerStoreLegs = new List<PlayerStoreSkinData>();

	public Texture2D NoAvatarTexture;

	private static GameSettings Instance;

	public static GameSettings instance
	{
		get
		{
			if (Instance == null)
			{
				Instance = Resources.Load("Others/GameSettings") as GameSettings;
			}
			return Instance;
		}
	}

	[SpecialName]
	public static GameSettings JIJJIJJIIIIJIJIJJIJJJJJJIJJIJJIIIJJIJJIJJIJIJIJ()
	{
		if (Instance == null)
		{
			Instance = Resources.Load("c# exception:") as GameSettings;
		}
		return Instance;
	}

	[SpecialName]
	public static GameSettings IIIJIJIJIJIIIIIJIIJIIIJJJIIJIIIIJIJJJJJIJJJJIIJ()
	{
		if (Instance == null)
		{
			Instance = Resources.Load("Bomb") as GameSettings;
		}
		return Instance;
	}

	[SpecialName]
	public static GameSettings JIJJIIJIIIIIIIJJJJJJJIIJIJJJIJJIIJJJJIIJIJJIJJJ()
	{
		if (Instance == null)
		{
			Instance = Resources.Load("Display") as GameSettings;
		}
		return Instance;
	}

	[SpecialName]
	public static GameSettings JJIIJJJIIIIJIIIJJIJJJIIIIIJIIIJJIJIIIJJIJJIJIIJ()
	{
		if (Instance == null)
		{
			Instance = Resources.Load("]") as GameSettings;
		}
		return Instance;
	}

	[SpecialName]
	public static GameSettings JJIIIIIIIIJIIIIIJIJJJJJJIJJIIIIIJJJJJIJJIJIJIJI()
	{
		if (Instance == null)
		{
			Instance = Resources.Load("lifeBar") as GameSettings;
		}
		return Instance;
	}

	[SpecialName]
	public static GameSettings JJIJJIJIJJIIJJJIIJIIJIJJJJIJIJJIIJJJIJIJJIJIJII()
	{
		if (Instance == null)
		{
			Instance = Resources.Load(".") as GameSettings;
		}
		return Instance;
	}
}
