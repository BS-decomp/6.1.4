using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour355 : MonoBehaviour
{
	public GameObject gameObject136;

	private bool flag500 = true;

	private static MonoBehaviour355 monoBehaviour355_1;

	[CompilerGenerated]
	private static TimerManager.Callback callback179;

	private static void Method06123()
	{
		monoBehaviour355_1.flag500 = false;
	}

	[Attribute012]
	private void Method06124(Class067 class067_185)
	{
		gameObject136.SetActive(false);
		int num = (MonoBehaviour167.number356 = class067_185.Method01687());
		if (Class033.Method01085().Method00620() == num)
		{
			MonoBehaviour096.Method02528(Enum104.Knife, 0);
			MonoBehaviour096.Method02528(Enum104.Pistol, 2);
			MonoBehaviour096.Method02528(Enum104.Rifle, 47);
			WeaponCustomData weaponCustomData = new WeaponCustomData();
			weaponCustomData.Ammo = CryptoInt.Method00074(1);
			weaponCustomData.AmmoTotal = CryptoInt.Method00074(1);
			weaponCustomData.AmmoMax = CryptoInt.Method00074(99);
			weaponCustomData.BodyDamage = CryptoInt.Method00074(100);
			weaponCustomData.FaceDamage = CryptoInt.Method00074(100);
			weaponCustomData.HandDamage = CryptoInt.Method00074(100);
			weaponCustomData.LegDamage = CryptoInt.Method00074(100);
			weaponCustomData.Skin = CryptoInt.Method00074(0);
			weaponCustomData.CustomData = false;
			MonoBehaviour025.monoBehaviour025_3.monoBehaviour408_1.Method06855(Enum104.Rifle, null, weaponCustomData, null);
		}
	}

	[CompilerGenerated]
	private static void Method06125()
	{
		monoBehaviour355_1.flag500 = true;
	}

	private static void Method06126()
	{
		monoBehaviour355_1.flag500 = false;
	}

	private void Awake()
	{
		if (Class033.Method01096())
		{
			Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != GameMode.Murder)
		{
			Object.Destroy(base.gameObject);
		}
		else
		{
			monoBehaviour355_1 = this;
		}
	}

	[Attribute012]
	private void Method04516(Class067 class067_186)
	{
		MonoBehaviour167.number356 = -1;
		Method00427(class067_186.Method01682(), class067_186.Method01682());
	}

	public void OnTriggerEnterPistol()
	{
		if (MonoBehaviour309.Method05578() == Enum017.PlayRound && flag500 && Class033.Method01085().Method00620() != MonoBehaviour167.number355)
		{
			Class183.Method01184("PhotonMasterPickupPistol", PhotonTargets.MasterClient);
		}
	}

	private void Start()
	{
		Class183.Method03784("PhotonMasterPickupPistol", Method06131);
		Class183.Method03784("PhotonPickupPistol", Method06124);
		Class183.Method03784("PhotonSetPosition", Method04516);
		MonoBehaviour005.Method00372("StartRound", Method01802);
	}

	public static void Method06127()
	{
		if (Class033.Method01085().Method00620() == MonoBehaviour167.number356)
		{
			RaycastHit hitInfo;
			if (Physics.Raycast(MonoBehaviour025.monoBehaviour025_3.transform11.position, Vector3.down, out hitInfo, MonoBehaviour403.int50))
			{
				Class315 class315_204 = Class183.Method03553();
				class315_204.Method05060(hitInfo.point);
				class315_204.Method05060(hitInfo.normal);
				Class183.Method01184("isDebugBuild", PhotonTargets.All, class315_204);
			}
			else
			{
				Method06132();
			}
		}
	}

	public void Method06128()
	{
		if (MonoBehaviour309.Method05578() == (Enum017)5 && flag500 && Class033.Method01085().Method00620() != MonoBehaviour167.number355)
		{
			Class183.Method01184("S/AINP8GgZsuag==", PhotonTargets.Others);
		}
	}

	public static void Method00427(Vector3 vector3_386, Vector3 vector3_385)
	{
		monoBehaviour355_1.gameObject136.transform.position = vector3_386 + vector3_385 * MonoBehaviour403.float001;
		monoBehaviour355_1.gameObject136.transform.rotation = Quaternion.LookRotation(vector3_385);
		monoBehaviour355_1.gameObject136.SetActive(true);
	}

	private void Method01802()
	{
		gameObject136.SetActive(false);
		flag500 = true;
	}

	private void Method06129(Class067 class067_187)
	{
		gameObject136.SetActive(true);
		int num = (MonoBehaviour167.number356 = class067_187.Method01687());
		if (Class033.Method01085().Method00620() == num)
		{
			MonoBehaviour096.Method02528(Enum104.Knife, 0);
			MonoBehaviour096.Method02528((Enum104)7, 6);
			MonoBehaviour096.Method02528(Enum104.Rifle, -81);
			WeaponCustomData weaponCustomData = new WeaponCustomData();
			weaponCustomData.Ammo = CryptoInt.Method00074(1);
			weaponCustomData.AmmoTotal = CryptoInt.Method00074(1);
			weaponCustomData.AmmoMax = CryptoInt.Method00074(84);
			weaponCustomData.BodyDamage = CryptoInt.Method00074(-62);
			weaponCustomData.FaceDamage = CryptoInt.Method00074(12);
			weaponCustomData.HandDamage = CryptoInt.Method00074(48);
			weaponCustomData.LegDamage = CryptoInt.Method00074(-105);
			weaponCustomData.Skin = CryptoInt.Method00074(0);
			weaponCustomData.CustomData = false;
			MonoBehaviour025.monoBehaviour025_3.monoBehaviour408_1.Method06855((Enum104)4, null, weaponCustomData, null);
		}
	}

	public static void Method06130()
	{
		monoBehaviour355_1.flag500 = false;
		TimerManager.In(30f, () =>
		{
			monoBehaviour355_1.flag500 = true;
		});
		RaycastHit hitInfo;
		if (Physics.Raycast(MonoBehaviour025.monoBehaviour025_3.transform11.position, Vector3.down, out hitInfo, MonoBehaviour403.int50))
		{
			Class315 class315_205 = Class183.Method03553();
			class315_205.Method05060(hitInfo.point);
			class315_205.Method05060(hitInfo.normal);
			Class183.Method01184("PhotonSetPosition", PhotonTargets.All, class315_205);
		}
		else
		{
			Method06132();
		}
	}

	[Attribute012]
	private void Method06131(Class067 class067_188)
	{
		if (gameObject136.activeSelf)
		{
			gameObject136.SetActive(false);
			Class183.Method01184("PhotonPickupPistol", PhotonTargets.All, class067_188.class012_3.Method00620());
		}
	}

	public static void Method03691()
	{
		if (Class033.Method01085().Method00620() == MonoBehaviour167.number356)
		{
			RaycastHit hitInfo;
			if (Physics.Raycast(MonoBehaviour025.monoBehaviour025_3.transform11.position, Vector3.down, out hitInfo, MonoBehaviour403.int50))
			{
				Class315 class315_206 = Class183.Method03553();
				class315_206.Method05060(hitInfo.point);
				class315_206.Method05060(hitInfo.normal);
				Class183.Method01184("PhotonSetPosition", PhotonTargets.All, class315_206);
			}
			else
			{
				Method06132();
			}
		}
	}

	public static void Method00427(Vector3 vector3_387)
	{
		monoBehaviour355_1.gameObject136.transform.position = vector3_387;
		monoBehaviour355_1.gameObject136.transform.rotation = Quaternion.Euler(-MonoBehaviour403.int90, Random.Range(MonoBehaviour403.int0, MonoBehaviour403.int360), MonoBehaviour403.int0);
		monoBehaviour355_1.gameObject136.SetActive(true);
	}

	public static void Method06132()
	{
		List<Class012> list = new List<Class012>();
		for (int i = 0; i < Class033.Method01089().Length; i++)
		{
			if (!Class033.Method01089()[i].Method03917() && Class033.Method01089()[i].Method00620() != MonoBehaviour167.number355)
			{
				list.Add(Class033.Method01089()[i]);
			}
		}
		if (list.Count > MonoBehaviour403.int0)
		{
			Class012 class012_210 = list[Random.Range(MonoBehaviour403.int0, list.Count)];
			Class183.Method01184("PhotonPickupPistol", PhotonTargets.All, class012_210.Method00620());
		}
	}
}
