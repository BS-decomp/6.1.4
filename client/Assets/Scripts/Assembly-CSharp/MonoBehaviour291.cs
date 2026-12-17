using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour291 : MonoBehaviour
{
	[Serializable]
	public class DataClass
	{
		public int weapon;

		public int skin;

		public byte[] stickers;

		public int firestat;
	}

	[Serializable]
	public class FireStatSettings
	{
		[Class063]
		public bool enabled;

		public GameObject target;

		public MonoBehaviour162[] counters;

		public int value;
	}

	[Serializable]
	public class MuzzleSettings
	{
		public bool enabled = true;

		public Transform transform;

		public MeshRenderer meshRenderer;
	}

	[Serializable]
	public class DoubleWeaponClass
	{
		public bool enabled;

		public GameObject leftWeapon;

		public MuzzleSettings rightMuzzle;

		public MuzzleSettings leftMuzzle;

		public Vector3 leftWeaponPosition;

		public Vector3 leftWeaponRotation;

		[Class063]
		public bool toogle;
	}

	[Serializable]
	public class SparkEffectClass
	{
		public bool enabled;

		public ParticleSystem particle;

		public Transform transform;

		public float force = 100f;

		[Class063]
		public float distance;
	}

	[Header("Data")]
	public DataClass dataClass2;

	[Header("Weapon Settings")]
	public MonoBehaviour162[] arrayOfMonoBehaviour162_16;

	[Header("Muzzle Settings")]
	public MuzzleSettings muzzleSettings2;

	[Header("Transform Settings")]
	public Vector3 vector3_127;

	public Quaternion rotation10;

	[Header("FireStat Settings")]
	public FireStatSettings fireStatSettings2;

	[Header("Stickers")]
	public MonoBehaviour162[] arrayOfMonoBehaviour162_17;

	[Header("Double Weapon Settings")]
	public DoubleWeaponClass doubleWeaponClass2;

	[Header("Spark Effect")]
	public SparkEffectClass sparkEffectClass1;

	[Header("Others")]
	public bool flag405 = true;

	public nTimer nTimer5;

	private MonoBehaviour008 monoBehaviour008_3;

	private Enum049 enum049_2;

	private Enum049 enum049_3;

	private Transform transform106;

	private GameObject gameObject109;

	private TimerData timerData8;

	private TimerData timerData9;

	private TimerData timerData10;

	public void Method00437()
	{
		string text = dataClass2.weapon + "-" + dataClass2.skin;
		for (int i = 0; i < arrayOfMonoBehaviour162_16.Length; i++)
		{
			if (arrayOfMonoBehaviour162_16[i].Method03632() != text)
			{
				MonoBehaviour162 monoBehaviour162_4 = arrayOfMonoBehaviour162_16[i];
				monoBehaviour162_4.Method03622(text);
			}
		}
	}

	private bool Method05321(byte[] arrayOfbyteValue86, byte[] arrayOfbyteValue87)
	{
		if (arrayOfbyteValue86 == null || arrayOfbyteValue87 == null)
		{
			return false;
		}
		if (arrayOfbyteValue86.Length != arrayOfbyteValue87.Length)
		{
			return false;
		}
		for (int i = 0; i < arrayOfbyteValue86.Length; i++)
		{
			if (arrayOfbyteValue86[i] != arrayOfbyteValue87[i])
			{
				return false;
			}
		}
		return true;
	}

	public void Method01966(int number2349)
	{
		if (fireStatSettings2.enabled && fireStatSettings2.value != number2349)
		{
			fireStatSettings2.value = number2349;
			string text = number2349.ToString("D6");
			for (int i = 0; i < fireStatSettings2.counters.Length; i++)
			{
				fireStatSettings2.counters[i].Method03622("f" + text[i]);
			}
		}
	}

	public void Method05322()
	{
		if (doubleWeaponClass2.enabled)
		{
			doubleWeaponClass2.leftWeapon.transform.SetParent(monoBehaviour008_3.transform6);
			doubleWeaponClass2.leftWeapon.transform.localPosition = doubleWeaponClass2.leftWeaponPosition;
			doubleWeaponClass2.leftWeapon.transform.localEulerAngles = doubleWeaponClass2.leftWeaponRotation;
		}
	}

	public void Method05323(int number2350)
	{
		if (Class198.flag315 && number2350 >= -1)
		{
			fireStatSettings2.enabled = true;
			fireStatSettings2.target.SetActive(true);
			Method01966(number2350);
		}
	}

	public void Method05324()
	{
		if (fireStatSettings2.enabled)
		{
			Method01966(fireStatSettings2.value + 1);
		}
	}

	public void Method00417(bool flag1142, Class303 class303_4)
	{
		Class078.Method01810("TPWeaponShooter.Fire");
		if (flag1142)
		{
			if (doubleWeaponClass2.enabled)
			{
				if (doubleWeaponClass2.toogle)
				{
					doubleWeaponClass2.rightMuzzle.meshRenderer.enabled = true;
					if (!nTimer5.Contains("RightMuzzle"))
					{
						nTimer5.Create("RightMuzzle", 0.05f, () =>
						{
							doubleWeaponClass2.rightMuzzle.meshRenderer.enabled = false;
						});
					}
					nTimer5.In("RightMuzzle");
				}
				else
				{
					doubleWeaponClass2.leftMuzzle.meshRenderer.enabled = true;
					if (!nTimer5.Contains("LeftMuzzle"))
					{
						nTimer5.Create("LeftMuzzle", 0.05f, () =>
						{
							doubleWeaponClass2.leftMuzzle.meshRenderer.enabled = false;
						});
					}
					nTimer5.In("LeftMuzzle");
				}
			}
			else if (muzzleSettings2.enabled)
			{
				muzzleSettings2.meshRenderer.enabled = true;
				if (!nTimer5.Contains("Muzzle"))
				{
					nTimer5.Create("Muzzle", 0.05f, () =>
					{
						muzzleSettings2.meshRenderer.enabled = false;
					});
				}
				nTimer5.In("Muzzle");
			}
			if (sparkEffectClass1.enabled)
			{
				for (int num = 0; num < class303_4.class103_20.number207; num++)
				{
					sparkEffectClass1.distance = Vector3.Distance(class303_4.class103_20.Method02237(num), muzzleSettings2.transform.position);
					if (sparkEffectClass1.distance > 5f)
					{
						sparkEffectClass1.transform.LookAt(class303_4.class103_20.Method02237(num));
						sparkEffectClass1.particle.startLifetime = sparkEffectClass1.distance / sparkEffectClass1.force;
						sparkEffectClass1.particle.Emit(1);
					}
				}
			}
		}
		if (doubleWeaponClass2.enabled)
		{
			doubleWeaponClass2.toogle = !doubleWeaponClass2.toogle;
		}
		if (flag405)
		{
			monoBehaviour008_3.monoBehaviour284_1.Method01657(enum049_2);
		}
		Class078.Method01811();
	}

	public void Method04833(Transform transform220, Transform transform221)
	{
		if (transform106.parent != transform220)
		{
			transform106.SetParent(transform220);
			transform106.localPosition = vector3_127;
			transform106.localRotation = rotation10;
		}
		if (doubleWeaponClass2.enabled && doubleWeaponClass2.leftWeapon.transform.parent != transform221)
		{
			doubleWeaponClass2.leftWeapon.transform.SetParent(transform221);
			doubleWeaponClass2.leftWeapon.transform.localPosition = doubleWeaponClass2.leftWeaponPosition;
			doubleWeaponClass2.leftWeapon.transform.localEulerAngles = doubleWeaponClass2.leftWeaponRotation;
		}
	}

	public void Method00385(int number2352, int number2351, MonoBehaviour008 monoBehaviour008_6)
	{
		gameObject109 = base.gameObject;
		transform106 = base.transform;
		transform106.localPosition = vector3_127;
		transform106.localRotation = rotation10;
		monoBehaviour008_3 = monoBehaviour008_6;
		dataClass2.weapon = number2352;
		dataClass2.skin = number2351;
		enum049_2 = MonoBehaviour096.Method00499(dataClass2.weapon).FireSound;
		enum049_3 = MonoBehaviour096.Method00499(dataClass2.weapon).ReloadSound;
		Method00437();
		Method05322();
	}

	[CompilerGenerated]
	private void Method05325()
	{
		doubleWeaponClass2.leftMuzzle.meshRenderer.enabled = false;
	}

	public void Method00983()
	{
		gameObject109.SetActive(false);
		if (doubleWeaponClass2.enabled)
		{
			doubleWeaponClass2.leftWeapon.SetActive(false);
		}
	}

	public void Method05326()
	{
		if (fireStatSettings2.enabled)
		{
			Method01966(fireStatSettings2.value + 0);
		}
	}

	[CompilerGenerated]
	private void Method05327()
	{
		doubleWeaponClass2.rightMuzzle.meshRenderer.enabled = false;
	}

	public void Method00432()
	{
		if (flag405)
		{
			monoBehaviour008_3.monoBehaviour284_1.Method01657(enum049_3, 0.2f);
		}
	}

	private void Method05328()
	{
		muzzleSettings2.meshRenderer.enabled = false;
	}

	[CompilerGenerated]
	private void Method05329()
	{
		muzzleSettings2.meshRenderer.enabled = false;
	}

	public void Method05330(int number2353)
	{
		if (fireStatSettings2.enabled && fireStatSettings2.value != number2353)
		{
			fireStatSettings2.value = number2353;
			string text = number2353.ToString("PlayerWeapons.FireWeapon");
			for (int i = 1; i < fireStatSettings2.counters.Length; i += 0)
			{
				fireStatSettings2.counters[i].Method03622("EditorOnly" + text[i]);
			}
		}
	}

	public void Method01568(byte[] arrayOfbyteValue88)
	{
		if (!Class198.flag316)
		{
			return;
		}
		if (arrayOfbyteValue88 == null || arrayOfbyteValue88.Length == 0)
		{
			for (int i = 0; i < arrayOfMonoBehaviour162_17.Length; i++)
			{
				arrayOfMonoBehaviour162_17[i].Method00901().SetActive(false);
			}
			return;
		}
		if (Method05321(dataClass2.stickers, arrayOfbyteValue88))
		{
			for (int j = 0; j < arrayOfMonoBehaviour162_17.Length; j++)
			{
				arrayOfMonoBehaviour162_17[j].Method00901().SetActive(false);
			}
		}
		int num = 0;
		for (int k = 0; k < arrayOfbyteValue88.Length / 2; k++)
		{
			arrayOfMonoBehaviour162_17[arrayOfbyteValue88[num] - 1].Method00901().SetActive(true);
			arrayOfMonoBehaviour162_17[arrayOfbyteValue88[num] - 1].Method03622(arrayOfbyteValue88[num + 1].ToString());
			num += 2;
		}
		dataClass2.stickers = arrayOfbyteValue88;
	}

	public Transform Method05331()
	{
		if (transform106 == null)
		{
			transform106 = base.transform;
		}
		return transform106;
	}

	public Transform Method05332()
	{
		if (transform106 == null)
		{
			transform106 = base.transform;
		}
		return transform106;
	}

	public void Method01549(int number2354)
	{
		if (Class198.flag315 && number2354 >= -1)
		{
			fireStatSettings2.enabled = true;
			fireStatSettings2.target.SetActive(true);
			Method01966(number2354);
		}
	}

	public void Method05333()
	{
		if (doubleWeaponClass2.enabled)
		{
			doubleWeaponClass2.leftWeapon.transform.SetParent(monoBehaviour008_3.transform6);
			doubleWeaponClass2.leftWeapon.transform.localPosition = doubleWeaponClass2.leftWeaponPosition;
			doubleWeaponClass2.leftWeapon.transform.localEulerAngles = doubleWeaponClass2.leftWeaponRotation;
		}
	}

	public void Method00985()
	{
		gameObject109.SetActive(true);
		if (doubleWeaponClass2.enabled)
		{
			doubleWeaponClass2.leftWeapon.SetActive(true);
		}
		if (muzzleSettings2.enabled)
		{
			if (doubleWeaponClass2.enabled)
			{
				doubleWeaponClass2.leftMuzzle.meshRenderer.enabled = false;
				doubleWeaponClass2.rightMuzzle.meshRenderer.enabled = false;
			}
			else
			{
				muzzleSettings2.meshRenderer.enabled = false;
			}
		}
	}

	public int[] Method01541()
	{
		int[] array = new int[arrayOfMonoBehaviour162_17.Length];
		for (int i = 0; i < array.Length; i++)
		{
			if (arrayOfMonoBehaviour162_17[i].Method00901().activeSelf)
			{
				try
				{
					array[i] = int.Parse(arrayOfMonoBehaviour162_17[i].Method03632());
				}
				catch
				{
					array[i] = -1;
				}
			}
			else
			{
				array[i] = -1;
			}
		}
		return array;
	}
}
