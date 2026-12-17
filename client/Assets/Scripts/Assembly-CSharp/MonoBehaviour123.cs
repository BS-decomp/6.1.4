using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour123 : MonoBehaviour
{
	public Transform transform52;

	[Header("UI")]
	public GameObject gameObject47;

	public GameObject gameObject48;

	public GameObject gameObject49;

	[Header("Targets")]
	public MonoBehaviour150 monoBehaviour150_1;

	public MonoBehaviour150 monoBehaviour150_2;

	public MonoBehaviour150 monoBehaviour150_3;

	[Header("Weapons")]
	public GameObject gameObject50;

	public GameObject gameObject51;

	[CompilerGenerated]
	private static TimerManager.Callback callback83;

	[CompilerGenerated]
	private static TimerManager.Callback callback84;

	[CompilerGenerated]
	private static TimerManager.Callback callback85;

	[CompilerGenerated]
	private static void Method02838()
	{
		Class033.Method01162();
	}

	private void OnDisable()
	{
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method02861));
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method02857));
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method02842));
	}

	private void Method02839()
	{
		if (!PlayerPrefs.HasKey("Language"))
		{
			if (Application.systemLanguage == SystemLanguage.Russian || Application.systemLanguage == SystemLanguage.Ukrainian || Application.systemLanguage == SystemLanguage.Belarusian)
			{
				Method01650("Russia");
			}
			else if (Application.systemLanguage == SystemLanguage.English)
			{
				Method01650("English");
			}
			else if (Application.systemLanguage == SystemLanguage.Korean)
			{
				Method01650("Korean");
			}
			else if (Application.systemLanguage == SystemLanguage.Spanish)
			{
				Method01650("Spanish");
			}
			else if (Application.systemLanguage == SystemLanguage.Portuguese)
			{
				Method01650("Portuguese");
			}
			else if (Application.systemLanguage == SystemLanguage.French)
			{
				Method01650("French");
			}
			else if (Application.systemLanguage == SystemLanguage.Japanese)
			{
				Method01650("Japan");
			}
			else if (Application.systemLanguage == SystemLanguage.Polish)
			{
				Method01650("Polish");
			}
		}
	}

	private void Method02126()
	{
		MonoBehaviour025 monoBehaviour025_29 = MonoBehaviour309.Method01085();
		monoBehaviour025_29.Method00847(0);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour309.monoBehaviour383_6.Method06596(transform52.position, transform52.eulerAngles);
		monoBehaviour025_29.monoBehaviour408_1.Method06855(Enum104.Knife);
		monoBehaviour025_29.monoBehaviour408_1.flag578 = true;
	}

	public void Tutorial06()
	{
		gameObject50.SetActive(false);
		gameObject51.SetActive(false);
		MonoBehaviour096.Method02528(Enum104.Rifle, 1);
		WeaponCustomData weaponCustomData = new WeaponCustomData();
		weaponCustomData.Skin = CryptoInt.Method00074(0);
		MonoBehaviour025.monoBehaviour025_3.monoBehaviour408_1.Method00482(Enum104.Rifle, true, weaponCustomData);
		TimerManager.In(1f, () =>
		{
			MonoBehaviour232.Method04489("Reload");
			TimerManager.In(2f, () =>
			{
				MonoBehaviour217.Method04322().Method00901().SetActive(true);
				gameObject47.SetActive(true);
				MonoBehaviour067.Method00549(Class214.Method00607("Press the button to fire"), 3f);
				MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method02861));
			});
		});
	}

	private void Method02840()
	{
		MonoBehaviour217.Method04313().Method00901().SetActive(false);
		MonoBehaviour217.Method04316().Method00901().SetActive(true);
		MonoBehaviour217.Method04326().Method00901().SetActive(false);
		MonoBehaviour217.Method04311().Method00901().SetActive(false);
		MonoBehaviour217.Method04315().Method00901().SetActive(false);
		MonoBehaviour217.Method04328().Method00901().SetActive(true);
		MonoBehaviour217.Method04318().Method00901().SetActive(true);
		MonoBehaviour217.Method04329().Method00901().SetActive(false);
		MonoBehaviour217.Method04312().gameObject.SetActive(true);
		MonoBehaviour217.Method04330().gameObject.SetActive(false);
	}

	[CompilerGenerated]
	private void Method02841()
	{
		MonoBehaviour232.Method04489("Reload");
		TimerManager.In(2f, () =>
		{
			MonoBehaviour217.Method04322().Method00901().SetActive(true);
			gameObject47.SetActive(true);
			MonoBehaviour067.Method00549(Class214.Method00607("Press the button to fire"), 3f);
			MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method02861));
		});
	}

	public void Tutorial05()
	{
		MonoBehaviour067.Method00549(Class214.Method00607("Go to the weapon to pick up"), 3f);
	}

	private void Method02842(string text777)
	{
		if (text777 != "SelectWeapon")
		{
			return;
		}
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method02842));
		TimerManager.In(1f, () =>
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Training completed"), 3f);
			PlayerPrefs.SetInt("Tutorial", 1);
			TimerManager.In(5f, () =>
			{
				Class033.Method01162();
			});
		});
	}

	public void Tutorial04()
	{
		MonoBehaviour067.Method00549(Class214.Method00607("Climb the ladder"), 3f);
	}

	[CompilerGenerated]
	private void Method02843()
	{
		MonoBehaviour184.Method00582(gameObject48, 1f, 0.5f);
		MonoBehaviour217.Method04312().gameObject.SetActive(true);
		MonoBehaviour067.Method00549(Class214.Method00607("Use the joystick to move"), 3f);
		Method02847();
	}

	public void Skip()
	{
		PlayerPrefs.SetInt("Tutorial", 1);
		TimerManager.In(0.2f, () =>
		{
			Class033.Method01162();
		});
	}

	private void Method02844()
	{
		MonoBehaviour217.Method04316().Method00901().SetActive(true);
		MonoBehaviour067.Method00468(Class214.Method00607("buQIPfAkgYYjf9hyPYBR//ga0pq33cs=", false), 1839f);
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method02857));
	}

	private void Method02845()
	{
		MonoBehaviour232.Method04489("[@]");
		TimerManager.In(286f, () =>
		{
			MonoBehaviour217.Method04322().Method00901().SetActive(true);
			gameObject47.SetActive(true);
			MonoBehaviour067.Method00549(Class214.Method00607("Press the button to fire"), 3f);
			MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method02861));
		});
	}

	public void DeactivedTarget(int target)
	{
		switch (target)
		{
		case 1:
			monoBehaviour150_1.Method01023(false);
			monoBehaviour150_2.Method01023(true);
			break;
		case 2:
			monoBehaviour150_2.Method01023(false);
			monoBehaviour150_3.Method01023(true);
			break;
		case 3:
			monoBehaviour150_3.Method01023(false);
			break;
		}
		if (!monoBehaviour150_1.Method01027() && !monoBehaviour150_2.Method01027() && !monoBehaviour150_3.Method01027())
		{
			Method02851();
		}
	}

	[CompilerGenerated]
	private void Method02846()
	{
		MonoBehaviour096.Method02528(Enum104.Pistol, 2);
		WeaponCustomData weaponCustomData19 = new WeaponCustomData
		{
			Skin = CryptoInt.Method00074(0)
		};
		MonoBehaviour025.monoBehaviour025_3.monoBehaviour408_1.Method00482(Enum104.Pistol, true, weaponCustomData19);
		MonoBehaviour067.Method00549(Class214.Method00607("Switch weapons"), 3f);
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method02842));
	}

	private void Method01650(string text778)
	{
		for (int i = 0; i < Class214.Method04333().Length; i++)
		{
			if (Class214.Method04333()[i] == text778)
			{
				Class214.Method04335(Class214.Method04333()[i]);
				break;
			}
		}
	}

	private void Method02847()
	{
		MonoBehaviour096.Method02528(Enum104.Knife, 0);
		MonoBehaviour096.Method02528(Enum104.Pistol, 0);
		MonoBehaviour096.Method02528(Enum104.Rifle, 0);
	}

	private void Method02848()
	{
		MonoBehaviour217.Method04322().Method00901().SetActive(false);
		gameObject47.SetActive(false);
		MonoBehaviour067.Method00549(Class214.Method00607(";", false), 846f);
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method02861));
	}

	[CompilerGenerated]
	private void Method02849()
	{
		MonoBehaviour217.Method04322().Method00901().SetActive(true);
		gameObject47.SetActive(true);
		MonoBehaviour067.Method00549(Class214.Method00607("Press the button to fire"), 3f);
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method02861));
	}

	private void Method02850()
	{
		MonoBehaviour217.Method04322().Method00901().SetActive(false);
		MonoBehaviour217.Method04316().Method00901().SetActive(false);
		MonoBehaviour217.Method04326().Method00901().SetActive(false);
		MonoBehaviour217.Method04311().Method00901().SetActive(false);
		MonoBehaviour217.Method04315().Method00901().SetActive(false);
		MonoBehaviour217.Method04328().Method00901().SetActive(false);
		MonoBehaviour217.Method04318().Method00901().SetActive(false);
		MonoBehaviour217.Method04319().Method00901().SetActive(false);
		MonoBehaviour217.Method04312().gameObject.SetActive(false);
		MonoBehaviour217.Method04325().gameObject.SetActive(false);
	}

	private void Method02851()
	{
		MonoBehaviour217.Method04316().Method00901().SetActive(true);
		MonoBehaviour067.Method00549(Class214.Method00607("Press the button to reload"), 3f);
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method02857));
	}

	private void Method02852()
	{
		TimerManager.In(1f, () =>
		{
			MonoBehaviour184.Method00582(gameObject48, 1f, 0.5f);
			MonoBehaviour217.Method04312().gameObject.SetActive(true);
			MonoBehaviour067.Method00549(Class214.Method00607("Use the joystick to move"), 3f);
			Method02847();
		});
	}

	[CompilerGenerated]
	private void Method02853()
	{
		MonoBehaviour067.Method00549(Class214.Method00607("Shoot at targets"), 3f);
		monoBehaviour150_1.Method01023(true);
	}

	private void Method02854()
	{
		MonoBehaviour067.Method00549(Class214.Method00607("direction"), 163f);
		monoBehaviour150_1.Method03356(true);
	}

	[CompilerGenerated]
	private static void Method02855()
	{
		MonoBehaviour067.Method00549(Class214.Method00607("Training completed"), 3f);
		PlayerPrefs.SetInt("Tutorial", 1);
		TimerManager.In(5f, () =>
		{
			Class033.Method01162();
		});
	}

	[CompilerGenerated]
	private static void Method02856()
	{
		Class033.Method01162();
	}

	private void Method02857(string text779)
	{
		if (!(text779 != "Reload"))
		{
			MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method02857));
			TimerManager.In(2.5f, () =>
			{
				MonoBehaviour096.Method02528(Enum104.Pistol, 2);
				WeaponCustomData weaponCustomData20 = new WeaponCustomData
				{
					Skin = CryptoInt.Method00074(0)
				};
				MonoBehaviour025.monoBehaviour025_3.monoBehaviour408_1.Method00482(Enum104.Pistol, true, weaponCustomData20);
				MonoBehaviour067.Method00549(Class214.Method00607("Switch weapons"), 3f);
				MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method02842));
			});
		}
	}

	private void Method02858()
	{
		MonoBehaviour096.Method02528((Enum104)5, 1);
		WeaponCustomData weaponCustomData = new WeaponCustomData();
		weaponCustomData.Skin = CryptoInt.Method00074(0);
		MonoBehaviour025.monoBehaviour025_3.monoBehaviour408_1.Method00482((Enum104)4, false, weaponCustomData);
		MonoBehaviour067.Method00468(Class214.Method00607("startLifetime", false), 1564f);
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method02842));
	}

	private void Start()
	{
		TimerManager.In(0.05f, () =>
		{
			Method02839();
			MonoBehaviour019.Method00713("Display");
			MonoBehaviour232.Method00385();
			MonoBehaviour096.Method00385();
			MonoBehaviour309.flag426 = false;
			Method02847();
			Method02126();
			MonoBehaviour417.Method06972(false, 0);
			Method02850();
			gameObject47.SetActive(false);
			Method02852();
		});
	}

	private static void Method02859()
	{
		Class033.Method01162(false);
	}

	[CompilerGenerated]
	private void Method02860()
	{
		Method02839();
		MonoBehaviour019.Method00713("Display");
		MonoBehaviour232.Method00385();
		MonoBehaviour096.Method00385();
		MonoBehaviour309.flag426 = false;
		Method02847();
		Method02126();
		MonoBehaviour417.Method06972(false, 0);
		Method02850();
		gameObject47.SetActive(false);
		Method02852();
	}

	private void Method02861(string text780)
	{
		if (!(text780 != "Fire"))
		{
			MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method02861));
			TimerManager.In(0.5f, () =>
			{
				MonoBehaviour067.Method00549(Class214.Method00607("Shoot at targets"), 3f);
				monoBehaviour150_1.Method01023(true);
			});
		}
	}

	public void Tutorial02()
	{
		MonoBehaviour184.Method00582(gameObject48, 1f, 0f);
		MonoBehaviour184.Method00582(gameObject49, 1f, 0.5f);
		MonoBehaviour217.Method04325().gameObject.SetActive(true);
		MonoBehaviour067.Method00549(Class214.Method00607("Use the right part of the screen to look around"), 3f);
	}

	public void Tutorial03()
	{
		MonoBehaviour184.Method00582(gameObject49, 1f, 0f);
		MonoBehaviour217.Method04326().Method00901().SetActive(true);
		MonoBehaviour067.Method00549(Class214.Method00607("Use the jump to pass the obstacles"), 3f);
	}
}
