using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour222 : MonoBehaviour
{
	private void Method04379()
	{
		MonoBehaviour309.Method05570(Enum092.None);
		Method00349();
	}

	private void Awake()
	{
		if (Class033.Method01096())
		{
			Object.Destroy(this);
		}
		else if (Class033.Method01084().Method05811() != GameMode.Meeting)
		{
			Object.Destroy(this);
		}
	}

	private void Method04380()
	{
		Method00349();
	}

	[CompilerGenerated]
	private void Method04381()
	{
		MonoBehaviour309.Method05570(Enum092.Blue);
		Method00349();
	}

	private void Method00350(Struct016 struct016_44)
	{
		MonoBehaviour214.Method00549(struct016_44);
		MonoBehaviour256.Method00212(struct016_44);
		Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_44.vector3_59);
		MonoBehaviour282.Method05246(Enum097.Dead, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles, vector * MonoBehaviour403.int100);
		MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_44.flag197);
		TimerManager.In(MonoBehaviour403.int3, () =>
		{
			Method00349();
		});
	}

	private void Method04382()
	{
		Method00349();
	}

	public void Method04383(bool flag1034)
	{
		MonoBehaviour025.monoBehaviour025_3.Method00836(flag1034);
	}

	public void Method04384(int number2054)
	{
		MonoBehaviour096.Method02528(Enum104.Knife, number2054);
		MonoBehaviour025 monoBehaviour025_40 = MonoBehaviour309.Method01085();
		monoBehaviour025_40.monoBehaviour408_1.Method06855(Enum104.Knife);
	}

	public void Method04385(bool flag1035)
	{
		MonoBehaviour025.monoBehaviour025_3.Method00830(flag1035);
	}

	public void Method04386(float number2055)
	{
		MonoBehaviour008[] array = Object.FindObjectsOfType<MonoBehaviour008>();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].monoBehaviour383_1.transform.localScale = Vector3.one * number2055;
		}
	}

	private void Method00392()
	{
		MonoBehaviour309.Method05568((Enum017)4);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(MonoBehaviour403.int2);
		MonoBehaviour417.Method06972(true);
		MonoBehaviour019.Method00713("WfgOIaUDjA==");
		MonoBehaviour039.flag109 = true;
		MonoBehaviour282.Method05241((Enum097)7, new object[1]);
		TimerManager.In(MonoBehaviour403.float05, Method04390);
		MonoBehaviour005.Method00372<Struct016>("\n", Method00350);
	}

	public void Method04387(float number2056)
	{
		MonoBehaviour025.monoBehaviour025_3.monoBehaviour226_1.Method01262(new Vector3(0f, number2056, 0f));
	}

	[CompilerGenerated]
	private void Method04388()
	{
		Method00349();
	}

	private void Method00349()
	{
		MonoBehaviour025 monoBehaviour025_41 = MonoBehaviour309.Method01085();
		monoBehaviour025_41.Method00847(MonoBehaviour403.int100);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour309.monoBehaviour383_6.Method06596(MonoBehaviour044.Method01368().Method04809(), MonoBehaviour044.Method01368().Method04815());
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
		monoBehaviour025_41.monoBehaviour408_1.Method06855(Enum104.Knife);
		monoBehaviour025_41.monoBehaviour408_1.flag572 = false;
	}

	private void Method04389()
	{
		MonoBehaviour309.Method05569(Enum092.Blue);
		Method00349();
	}

	private void Method04390()
	{
		MonoBehaviour309.Method05570(Enum092.None);
		Method00349();
	}

	private void Start()
	{
		MonoBehaviour309.Method05568(Enum017.PlayRound);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(MonoBehaviour403.int2);
		MonoBehaviour417.Method06972(false);
		MonoBehaviour019.Method00713("Display");
		MonoBehaviour039.flag109 = true;
		MonoBehaviour282.Method05246(Enum097.Static);
		TimerManager.In(MonoBehaviour403.float05, () =>
		{
			MonoBehaviour309.Method05570(Enum092.Blue);
			Method00349();
		});
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", Method00350);
	}

	public void Method04391(bool flag1036)
	{
		MonoBehaviour025.monoBehaviour025_3.Method00836(flag1036);
	}
}
