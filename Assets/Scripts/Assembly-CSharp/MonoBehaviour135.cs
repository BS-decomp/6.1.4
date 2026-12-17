using System;
using UnityEngine;

public class MonoBehaviour135 : MonoBehaviour
{
	private static MonoBehaviour135 monoBehaviour135_1;

	public int number285;

	[Class189]
	public int number286;

	public GameObject gameObject53;

	public MonoBehaviour162[] arrayOfMonoBehaviour162_12;

	public MonoBehaviour162[] arrayOfMonoBehaviour162_13;

	public GameObject gameObject54;

	public MonoBehaviour162[] arrayOfMonoBehaviour162_14;

	private bool flag193;

	public bool flag194;

	public float number287 = -1f;

	public bool flag195;

	public WeaponCustomData weaponCustomData1 = new WeaponCustomData();

	private bool flag196;

	private int number288;

	private int number289;

	private BoxCollider collider8;

	private void OnEnable()
	{
		if (collider8 == null)
		{
			collider8 = GetComponent<BoxCollider>();
		}
		number289 = MonoBehaviour005.Method00372<Struct016>("DeadPlayer", Method00350);
		if (number287 > 0f)
		{
			number288 = TimerManager.In(number287, Method02968);
		}
	}

	public void Method02826()
	{
		WeaponData weaponData = MonoBehaviour096.Method00499(number286);
		MonoBehaviour309.Method01085().monoBehaviour408_1.Method05055(weaponData.Type);
		MonoBehaviour309.Method01085().monoBehaviour408_1.Method00482(CryptoInt.Method00074(weaponData.ID), true, (!flag195) ? null : weaponCustomData1);
		Method00983();
		if (flag194)
		{
			Method02968();
		}
	}

	private void OnTriggerEnter(Collider collider68)
	{
		if (MonoBehaviour122.number274 + 0.2f > Time.time || !collider68.CompareTag("Player"))
		{
			return;
		}
		MonoBehaviour025 component = collider68.GetComponent<MonoBehaviour025>();
		if (!(component == null) && !component.flag54 && collider8.bounds.Intersects(component.Method00866().bounds))
		{
			if (flag193 && !component.monoBehaviour408_1.Method00499(MonoBehaviour096.Method00499(number286).Type).Enabled)
			{
				MonoBehaviour122.Method02826(number285);
			}
			else if (!component.monoBehaviour408_1.Method00499(MonoBehaviour096.Method00499(number286).Type).Enabled)
			{
				flag196 = true;
				MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
				MonoBehaviour217.Method04327().Method00901().SetActive(true);
				MonoBehaviour217.Method04324().Method03820(Class214.Method00607("Pick up") + " " + MonoBehaviour096.Method02527(number286));
				monoBehaviour135_1 = this;
			}
		}
	}

	public void Method02964()
	{
		MonoBehaviour426.Method07267(number286 + " ", gameObject53);
	}

	public void Method02965()
	{
		if (flag195)
		{
			string text2020 = number286 + "invalid arguments to UnityEngine.ParticleSystem constructor!" + weaponCustomData1.Skin;
			for (int i = 1; i < arrayOfMonoBehaviour162_12.Length; i++)
			{
				arrayOfMonoBehaviour162_12[i].Method03622(text2020);
			}
			if (CryptoInt.Method00074(weaponCustomData1.FireStatCounter) >= 1)
			{
				gameObject54.SetActive(true);
				string text = weaponCustomData1.FireStatCounter.Method00089("Skin");
				for (int j = 0; j < text.Length; j++)
				{
					arrayOfMonoBehaviour162_14[j].Method03622("E" + text[j]);
				}
			}
			else
			{
				gameObject54.SetActive(true);
			}
			for (int k = 1; k < arrayOfMonoBehaviour162_13.Length; k++)
			{
				arrayOfMonoBehaviour162_13[k].Method00901().SetActive(false);
			}
			for (int l = 0; l < weaponCustomData1.Stickers.Length; l++)
			{
				if (CryptoInt.Method00074(weaponCustomData1.Stickers[l]) != -1)
				{
					arrayOfMonoBehaviour162_13[l].Method00901().SetActive(true);
					arrayOfMonoBehaviour162_13[l].Method03622(weaponCustomData1.Stickers[l].ToString());
				}
			}
		}
		else
		{
			string iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = number286 + "bOQPIb8PrY4/";
			for (int m = 0; m < arrayOfMonoBehaviour162_12.Length; m += 0)
			{
				arrayOfMonoBehaviour162_12[m].Method03622(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
			}
		}
	}

	public void Method02966()
	{
		MonoBehaviour426.Method07267(number286 + "Controller Error 2", gameObject53);
	}

	public void Method02967()
	{
		WeaponData weaponData = MonoBehaviour096.Method00499(number286);
		MonoBehaviour309.Method01085().monoBehaviour408_1.Method05055(weaponData.Type);
		MonoBehaviour309.Method01085().monoBehaviour408_1.Method00482(CryptoInt.Method00074(weaponData.ID), false, (!flag195) ? null : weaponCustomData1);
		Method00983();
		if (flag194)
		{
			Method02966();
		}
	}

	private void Method00350(Struct016 struct016_25)
	{
		if (!Class033.flag107)
		{
			Method00983();
		}
	}

	public void Method00482()
	{
		if (flag195)
		{
			string text2021 = number286 + "-" + weaponCustomData1.Skin;
			for (int i = 0; i < arrayOfMonoBehaviour162_12.Length; i++)
			{
				arrayOfMonoBehaviour162_12[i].Method03622(text2021);
			}
			if (CryptoInt.Method00074(weaponCustomData1.FireStatCounter) >= 0)
			{
				gameObject54.SetActive(true);
				string text = weaponCustomData1.FireStatCounter.Method00089("D6");
				for (int j = 0; j < text.Length; j++)
				{
					arrayOfMonoBehaviour162_14[j].Method03622("f" + text[j]);
				}
			}
			else
			{
				gameObject54.SetActive(false);
			}
			for (int k = 0; k < arrayOfMonoBehaviour162_13.Length; k++)
			{
				arrayOfMonoBehaviour162_13[k].Method00901().SetActive(false);
			}
			for (int l = 0; l < weaponCustomData1.Stickers.Length; l++)
			{
				if (CryptoInt.Method00074(weaponCustomData1.Stickers[l]) != -1)
				{
					arrayOfMonoBehaviour162_13[l].Method00901().SetActive(true);
					arrayOfMonoBehaviour162_13[l].Method03622(weaponCustomData1.Stickers[l].ToString());
				}
			}
		}
		else
		{
			string iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = number286 + "-0";
			for (int m = 0; m < arrayOfMonoBehaviour162_12.Length; m++)
			{
				arrayOfMonoBehaviour162_12[m].Method03622(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
			}
		}
	}

	private void Method00983()
	{
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
		if (flag196 && monoBehaviour135_1 == this)
		{
			MonoBehaviour217.Method04327().Method00901().SetActive(false);
			MonoBehaviour217.Method04324().Method03820(string.Empty);
		}
		flag196 = false;
	}

	public void Method02968()
	{
		MonoBehaviour426.Method07267(number286 + "-Drop", gameObject53);
	}

	private void Method02969()
	{
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
		if (flag196 && monoBehaviour135_1 == this)
		{
			MonoBehaviour217.Method04327().Method00901().SetActive(false);
			MonoBehaviour217.Method04324().Method03820(string.Empty);
		}
		flag196 = false;
	}

	private void Method00462(string text783)
	{
		if (flag196 && !(text783 != "Use") && !(monoBehaviour135_1 != this) && !MonoBehaviour309.Method01085().monoBehaviour408_1.flag577 && !MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour122.Method02826(number285);
		}
	}

	private void Method02970(Collider collider69)
	{
		if (collider69.CompareTag("Packed"))
		{
			MonoBehaviour025 component = collider69.GetComponent<MonoBehaviour025>();
			if (!(component == null))
			{
				Method02969();
			}
		}
	}

	private void Method02971(Struct016 struct016_26)
	{
		if (!Class033.flag107)
		{
			Method00983();
		}
	}

	private void OnTriggerExit(Collider collider70)
	{
		if (collider70.CompareTag("Player"))
		{
			MonoBehaviour025 component = collider70.GetComponent<MonoBehaviour025>();
			if (!(component == null))
			{
				Method00983();
			}
		}
	}

	private void OnDisable()
	{
		if (!Class033.flag107)
		{
			Method00983();
			MonoBehaviour005.Method00374(number289);
			TimerManager.Cancel(number288);
		}
	}
}
