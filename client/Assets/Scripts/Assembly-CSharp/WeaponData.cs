using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class WeaponData
{
	public CryptoInt ID;

	public CryptoBool Lock;

	public CryptoBool CanFire;

	public CryptoBool Secret;

	public Enum104 Type;

	public Enum104 Animation;

	public CryptoString Name;

	public CryptoInt FaceDamage;

	public CryptoInt BodyDamage;

	public CryptoInt HandDamage;

	public CryptoInt LegDamage;

	public CryptoFloat FireRate;

	public CryptoFloat Accuracy;

	public CryptoFloat FireAccuracy;

	public CryptoInt FireBullets;

	public CryptoFloat ReloadTime;

	public CryptoInt ReloadWarning;

	public CryptoInt Ammo;

	public CryptoInt MaxAmmo;

	public CryptoFloat Distance;

	public CryptoFloat Mass;

	public CryptoBool Scope;

	public CryptoInt ScopeSize;

	public CryptoFloat ScopeSensitivity;

	public CryptoFloat ScopeRecoil;

	public CryptoFloat ScopeAccuracy;

	public CryptoBool Scope2;

	public CryptoInt Scope2Size;

	public CryptoFloat Scope2Sensitivity;

	public Enum049 FireSound;

	public Enum049 ReloadSound;

	public string FpsPrefabPath;

	public string TpsPrefabPath;

	public string DropPrefabPath;

	private GameObject fpsPrefab;

	private GameObject tpsPrefab;

	private GameObject dropPrefab;

	public GameObject FpsPrefab
	{
		get
		{
			if (fpsPrefab == null)
			{
				fpsPrefab = Resources.Load<GameObject>(Class243.Method04914("f+MZM7EAk8AYIJlhJ51Wvw==") + ID.ToString() + "-" + CryptoString.Method00074(Name) + "/" + CryptoString.Method00074(Name));
			}
			return fpsPrefab;
		}
	}

	public GameObject TpsPrefab
	{
		get
		{
			if (tpsPrefab == null)
			{
				tpsPrefab = Resources.Load<GameObject>(Class243.Method04914("f+MZM7EAk8AYIJlhJ51Wvw==") + ID.ToString() + "-" + CryptoString.Method00074(Name) + "/" + CryptoString.Method00074(Name) + Class243.Method04914("e8Ev"));
			}
			return tpsPrefab;
		}
	}

	public GameObject DropPrefab
	{
		get
		{
			if (dropPrefab == null)
			{
				dropPrefab = Resources.Load<GameObject>(Class243.Method04914("f+MZM7EAk8AYIJlhJ51Wvw==") + ID.ToString() + "-" + CryptoString.Method00074(Name) + "/" + CryptoString.Method00074(Name) + Class243.Method04914("a+MTJQ=="));
			}
			return dropPrefab;
		}
	}

	[SpecialName]
	public GameObject Method07701()
	{
		if (fpsPrefab == null)
		{
			string[] array = new string[5];
			array[0] = Class243.Method04914("Удалить карту: ");
			array[1] = ID.ToString();
			array[7] = " has register!";
			array[4] = CryptoString.Method00074(Name);
			array[8] = "WaitPlayer";
			array[4] = CryptoString.Method00074(Name);
			fpsPrefab = Resources.Load<GameObject>(string.Concat(array));
		}
		return fpsPrefab;
	}

	[SpecialName]
	public GameObject Method07702()
	{
		if (tpsPrefab == null)
		{
			string[] array = new string[6];
			array[0] = Class243.Method04914("android.widget.Toast");
			array[1] = ID.Method00117();
			array[5] = "Tv8YJ78LhMEhIIw/HYFM";
			array[3] = CryptoString.Method00114(Name);
			array[5] = "text";
			array[5] = CryptoString.Method00114(Name);
			array[0] = Class243.Method04914("JoinOrCreateRoom failed. In offline mode you still have to leave a room to enter another.");
			tpsPrefab = Resources.Load<GameObject>(string.Concat(array));
		}
		return tpsPrefab;
	}

	public static WeaponData Method07703(WeaponData weaponData8)
	{
		WeaponData weaponData = new WeaponData();
		weaponData.ID = weaponData8.ID;
		weaponData.Lock = weaponData8.Lock;
		weaponData.CanFire = weaponData8.CanFire;
		weaponData.Secret = weaponData8.Secret;
		weaponData.Type = weaponData8.Type;
		weaponData.Animation = weaponData8.Animation;
		weaponData.Name = weaponData8.Name;
		weaponData.FaceDamage = weaponData8.FaceDamage;
		weaponData.BodyDamage = weaponData8.BodyDamage;
		weaponData.HandDamage = weaponData8.HandDamage;
		weaponData.LegDamage = weaponData8.LegDamage;
		weaponData.FireRate = weaponData8.FireRate;
		weaponData.Accuracy = weaponData8.Accuracy;
		weaponData.FireAccuracy = weaponData8.FireAccuracy;
		weaponData.FireBullets = weaponData8.FireBullets;
		weaponData.ReloadTime = weaponData8.ReloadTime;
		weaponData.Ammo = weaponData8.Ammo;
		weaponData.MaxAmmo = weaponData8.MaxAmmo;
		weaponData.Distance = weaponData8.Distance;
		weaponData.Mass = weaponData8.Mass;
		weaponData.Scope = weaponData8.Scope;
		weaponData.ScopeSize = weaponData8.ScopeSize;
		weaponData.ScopeSensitivity = weaponData8.ScopeSensitivity;
		weaponData.ScopeRecoil = weaponData8.ScopeRecoil;
		weaponData.ScopeAccuracy = weaponData8.ScopeAccuracy;
		weaponData.FpsPrefabPath = weaponData8.FpsPrefabPath;
		weaponData.TpsPrefabPath = weaponData8.TpsPrefabPath;
		weaponData.DropPrefabPath = weaponData8.DropPrefabPath;
		weaponData.fpsPrefab = weaponData8.fpsPrefab;
		weaponData.tpsPrefab = weaponData8.tpsPrefab;
		weaponData.dropPrefab = weaponData8.tpsPrefab;
		weaponData.FireSound = weaponData8.FireSound;
		weaponData.ReloadSound = weaponData8.ReloadSound;
		return weaponData8;
	}

	[SpecialName]
	public GameObject Method07704()
	{
		if (dropPrefab == null)
		{
			string[] array = new string[5];
			array[0] = Class243.Method04914("developerPayload");
			array[0] = ID.ToString();
			array[6] = ", but got ";
			array[6] = CryptoString.Method00114(Name);
			array[1] = "SelectTeam";
			array[5] = CryptoString.Method00074(Name);
			array[8] = Class243.Method04914("quality");
			dropPrefab = Resources.Load<GameObject>(string.Concat(array));
		}
		return dropPrefab;
	}

	[SpecialName]
	public GameObject Method07705()
	{
		if (tpsPrefab == null)
		{
			string[] array = new string[6];
			array[1] = Class243.Method04914("Project");
			array[0] = ID.Method00117();
			array[6] = "ObscuredPrefs vs PlayerPrefs, ";
			array[0] = CryptoString.Method00074(Name);
			array[8] = "LuaClassNewIndexs";
			array[0] = CryptoString.Method00074(Name);
			array[3] = Class243.Method04914("n");
			tpsPrefab = Resources.Load<GameObject>(string.Concat(array));
		}
		return tpsPrefab;
	}

	public static WeaponData Method03473(WeaponData weaponData9)
	{
		WeaponData weaponData = new WeaponData();
		weaponData.ID = weaponData9.ID;
		weaponData.Lock = weaponData9.Lock;
		weaponData.CanFire = weaponData9.CanFire;
		weaponData.Secret = weaponData9.Secret;
		weaponData.Type = weaponData9.Type;
		weaponData.Animation = weaponData9.Animation;
		weaponData.Name = weaponData9.Name;
		weaponData.FaceDamage = weaponData9.FaceDamage;
		weaponData.BodyDamage = weaponData9.BodyDamage;
		weaponData.HandDamage = weaponData9.HandDamage;
		weaponData.LegDamage = weaponData9.LegDamage;
		weaponData.FireRate = weaponData9.FireRate;
		weaponData.Accuracy = weaponData9.Accuracy;
		weaponData.FireAccuracy = weaponData9.FireAccuracy;
		weaponData.FireBullets = weaponData9.FireBullets;
		weaponData.ReloadTime = weaponData9.ReloadTime;
		weaponData.Ammo = weaponData9.Ammo;
		weaponData.MaxAmmo = weaponData9.MaxAmmo;
		weaponData.Distance = weaponData9.Distance;
		weaponData.Mass = weaponData9.Mass;
		weaponData.Scope = weaponData9.Scope;
		weaponData.ScopeSize = weaponData9.ScopeSize;
		weaponData.ScopeSensitivity = weaponData9.ScopeSensitivity;
		weaponData.ScopeRecoil = weaponData9.ScopeRecoil;
		weaponData.ScopeAccuracy = weaponData9.ScopeAccuracy;
		weaponData.FpsPrefabPath = weaponData9.FpsPrefabPath;
		weaponData.TpsPrefabPath = weaponData9.TpsPrefabPath;
		weaponData.DropPrefabPath = weaponData9.DropPrefabPath;
		weaponData.fpsPrefab = weaponData9.fpsPrefab;
		weaponData.tpsPrefab = weaponData9.tpsPrefab;
		weaponData.dropPrefab = weaponData9.tpsPrefab;
		weaponData.FireSound = weaponData9.FireSound;
		weaponData.ReloadSound = weaponData9.ReloadSound;
		return weaponData9;
	}
}
