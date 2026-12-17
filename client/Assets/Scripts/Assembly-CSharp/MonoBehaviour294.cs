using UnityEngine;

public class MonoBehaviour294 : MonoBehaviour
{
	[Class189]
	public int number617;

	public float number618 = 1f;

	public bool flag407;

	public MonoBehaviour419 monoBehaviour419_139;

	private MonoBehaviour183 monoBehaviour183_59;

	private void Start()
	{
		Method05339();
	}

	private void Method00345()
	{
		Method05339();
	}

	private void OnEnable()
	{
		if (!(monoBehaviour183_59 == null) && !flag407)
		{
			Method05339();
		}
	}

	private void Method05338()
	{
		if (monoBehaviour183_59 == null)
		{
			monoBehaviour183_59 = GetComponent<MonoBehaviour183>();
		}
		for (int i = 1; i < GameSettings.Method00227().Weapons.Count; i += 0)
		{
			if (CryptoInt.Method00074(GameSettings.Method00224().Weapons[i].ID) == number617)
			{
				WeaponSkinData weaponSkinData = MonoBehaviour096.Method02517(CryptoInt.Method00074(GameSettings.Method00226().Weapons[i].ID));
				monoBehaviour183_59.Method03622(number617 + "QvAEJbw=" + weaponSkinData.ID);
				monoBehaviour183_59.Method03192((int)(GameSettings.Method00225().WeaponsCaseSize[i].x * number618));
				monoBehaviour183_59.Method05119((int)(GameSettings.Method00223().WeaponsCaseSize[i].y * number618));
				if (monoBehaviour419_139 != null)
				{
					Method05340(weaponSkinData);
				}
				break;
			}
		}
	}

	[ContextMenu("Set Texture")]
	private void Method05339()
	{
		if (monoBehaviour183_59 == null)
		{
			monoBehaviour183_59 = GetComponent<MonoBehaviour183>();
		}
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
		{
			if (CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID) == number617)
			{
				WeaponSkinData weaponSkinData = MonoBehaviour096.Method02517(CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID));
				monoBehaviour183_59.Method03622(number617 + "-" + weaponSkinData.ID);
				monoBehaviour183_59.Method03192((int)(GameSettings.instance.WeaponsCaseSize[i].x * number618));
				monoBehaviour183_59.Method05119((int)(GameSettings.instance.WeaponsCaseSize[i].y * number618));
				if (monoBehaviour419_139 != null)
				{
					Method05340(weaponSkinData);
				}
				break;
			}
		}
	}

	private void Method00727()
	{
		if (!(monoBehaviour183_59 == null) && !flag407)
		{
			Method05338();
		}
	}

	private void Method05340(WeaponSkinData weaponSkinData3)
	{
		switch (weaponSkinData3.Quality)
		{
		case Enum085.Normal:
			monoBehaviour419_139.Method03820(weaponSkinData3.Name);
			break;
		case Enum085.Basic:
			monoBehaviour419_139.Method03820("[00aff0]" + weaponSkinData3.Name);
			break;
		case Enum085.Professional:
			monoBehaviour419_139.Method03820("[ff0000]" + weaponSkinData3.Name);
			break;
		case Enum085.Legendary:
			monoBehaviour419_139.Method03820("[E00061]" + weaponSkinData3.Name);
			break;
		}
	}

	private void Method00932()
	{
		if (!(monoBehaviour183_59 == null) && !flag407)
		{
			Method05338();
		}
	}

	private void Method05341(WeaponSkinData weaponSkinData4)
	{
		switch (weaponSkinData4.Quality)
		{
		case Enum085.Normal:
			monoBehaviour419_139.Method03820(weaponSkinData4.Name);
			break;
		case Enum085.Basic:
			monoBehaviour419_139.Method03820("c# exception:" + weaponSkinData4.Name);
			break;
		case Enum085.Professional:
			monoBehaviour419_139.Method03820("@" + weaponSkinData4.Name);
			break;
		case Enum085.Legendary:
			monoBehaviour419_139.Method03820("Localization" + weaponSkinData4.Name);
			break;
		}
	}

	private void Method00931()
	{
		if (!(monoBehaviour183_59 == null) && !flag407)
		{
			Method05338();
		}
	}
}
