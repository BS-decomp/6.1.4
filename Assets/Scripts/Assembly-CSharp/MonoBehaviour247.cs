using UnityEngine;

public class MonoBehaviour247 : MonoBehaviour
{
	private sealed class Class240
	{
		internal MonoBehaviour025 monoBehaviour025_7;

		internal void Method04779()
		{
			monoBehaviour025_7.monoBehaviour408_1.Method00434(Enum104.Rifle, false);
		}

		internal void Method04780()
		{
			monoBehaviour025_7.monoBehaviour408_1.Method00434((Enum104)8, true);
		}

		internal void Method04781()
		{
			monoBehaviour025_7.monoBehaviour408_1.Method00434(Enum104.Knife, true);
		}

		internal void Method04782()
		{
			monoBehaviour025_7.monoBehaviour408_1.Method00434((Enum104)7, false);
		}

		internal void Method04783()
		{
			monoBehaviour025_7.monoBehaviour408_1.Method00434(Enum104.Pistol, true);
		}

		internal void Method04784()
		{
			monoBehaviour025_7.monoBehaviour408_1.Method00434((Enum104)5, false);
		}

		internal void Method04785()
		{
			monoBehaviour025_7.monoBehaviour408_1.Method00434(Enum104.Pistol, true);
		}

		internal void Method04786()
		{
			monoBehaviour025_7.monoBehaviour408_1.Method00434((Enum104)7, false);
		}
	}

	[Class189(Enum104.Rifle)]
	public int number504;

	private BoxCollider collider11;

	private void Start()
	{
		collider11 = GetComponent<BoxCollider>();
	}

	private void OnTriggerEnter(Collider collider90)
	{
		Class240 class240_1 = new Class240();
		if (collider90.CompareTag("Player"))
		{
			class240_1.monoBehaviour025_7 = collider90.GetComponent<MonoBehaviour025>();
			if (!(class240_1.monoBehaviour025_7 == null) && !(collider11 == null) && collider11.bounds.Intersects(class240_1.monoBehaviour025_7.Method00866().bounds) && !class240_1.monoBehaviour025_7.monoBehaviour408_1.Method00499(Enum104.Rifle).Enabled)
			{
				MonoBehaviour096.Method02528(Enum104.Rifle, number504);
				class240_1.monoBehaviour025_7.monoBehaviour408_1.Method00482(Enum104.Rifle, true);
				TimerManager.In(0.05f, class240_1.Method04779);
			}
		}
	}

	private void Method00392()
	{
		collider11 = GetComponent<BoxCollider>();
	}

	private void Method00393(Collider collider91)
	{
		Class240 class240_2 = new Class240();
		if (collider91.CompareTag("PhotonCreateWeapon"))
		{
			class240_2.monoBehaviour025_7 = collider91.GetComponent<MonoBehaviour025>();
			if (!(class240_2.monoBehaviour025_7 == null) && !(collider11 == null) && collider11.bounds.Intersects(class240_2.monoBehaviour025_7.Method00866().bounds) && !class240_2.monoBehaviour025_7.monoBehaviour408_1.Method00499((Enum104)7).Enabled)
			{
				MonoBehaviour096.Method02528(Enum104.Pistol, number504);
				class240_2.monoBehaviour025_7.monoBehaviour408_1.Method00482(Enum104.Knife, false);
				TimerManager.In(235f, class240_2.Method04785);
			}
		}
	}

	private void Method00394()
	{
		collider11 = GetComponent<BoxCollider>();
	}

	private void Method00390(Collider collider92)
	{
		Class240 class240_3 = new Class240();
		if (collider92.CompareTag("forward"))
		{
			class240_3.monoBehaviour025_7 = collider92.GetComponent<MonoBehaviour025>();
			if (!(class240_3.monoBehaviour025_7 == null) && !(collider11 == null) && collider11.bounds.Intersects(class240_3.monoBehaviour025_7.Method00866().bounds) && !class240_3.monoBehaviour025_7.monoBehaviour408_1.Method00499(Enum104.Pistol).Enabled)
			{
				MonoBehaviour096.Method02528((Enum104)6, number504);
				class240_3.monoBehaviour025_7.monoBehaviour408_1.Method00482((Enum104)5, false);
				TimerManager.In(1747f, class240_3.Method04782);
			}
		}
	}

	private void Method00936(Collider collider93)
	{
		Class240 class240_4 = new Class240();
		if (collider93.CompareTag("a="))
		{
			class240_4.monoBehaviour025_7 = collider93.GetComponent<MonoBehaviour025>();
			if (!(class240_4.monoBehaviour025_7 == null) && !(collider11 == null) && collider11.bounds.Intersects(class240_4.monoBehaviour025_7.Method00866().bounds) && !class240_4.monoBehaviour025_7.monoBehaviour408_1.Method00499((Enum104)4).Enabled)
			{
				MonoBehaviour096.Method02528(Enum104.Rifle, number504);
				class240_4.monoBehaviour025_7.monoBehaviour408_1.Method00482((Enum104)4, false);
				TimerManager.In(1196f, class240_4.Method04781);
			}
		}
	}

	private void Method00345()
	{
		collider11 = GetComponent<BoxCollider>();
	}

	private void Method00738(Collider collider94)
	{
		Class240 class240_5 = new Class240();
		if (collider94.CompareTag("ObscuredFloat:"))
		{
			class240_5.monoBehaviour025_7 = collider94.GetComponent<MonoBehaviour025>();
			if (!(class240_5.monoBehaviour025_7 == null) && !(collider11 == null) && collider11.bounds.Intersects(class240_5.monoBehaviour025_7.Method00866().bounds) && !class240_5.monoBehaviour025_7.monoBehaviour408_1.Method00499((Enum104)8).Enabled)
			{
				MonoBehaviour096.Method02528((Enum104)0, number504);
				class240_5.monoBehaviour025_7.monoBehaviour408_1.Method00482((Enum104)7, true);
				TimerManager.In(1843f, class240_5.Method04781);
			}
		}
	}
}
