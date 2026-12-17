using System.Collections.Generic;
using UnityEngine;

public class MonoBehaviour338 : MonoBehaviour
{
	public MonoBehaviour301 monoBehaviour301_19;

	private bool flag483;

	private float number709;

	private bool flag484;

	private static MonoBehaviour338 monoBehaviour338_1;

	private void Method00930()
	{
		MonoBehaviour103.Method02653(Method05938);
	}

	private void Awake()
	{
		monoBehaviour338_1 = this;
	}

	private void Method00716()
	{
		MonoBehaviour103.Method02650(Method05938);
	}

	public static void Method05936(bool flag1236, bool flag1235)
	{
		if (!Class033.Method01084().Method05823())
		{
			monoBehaviour338_1.flag483 = flag1236;
			monoBehaviour338_1.flag484 = flag1235;
		}
	}

	private void Method00850()
	{
		MonoBehaviour103.Method02653(Method05938);
	}

	public void ChangeTeam()
	{
		if (Class033.Method01096() || !flag483 || number709 > Time.time)
		{
			return;
		}
		if (flag484 && !Class033.Method01085().Method03917())
		{
			monoBehaviour301_19.Method00901().SetActive(false);
			return;
		}
		Enum092 enum092_58 = Class033.Method01085().Method05803();
		Class012[] array = Class033.Method01089();
		List<Class012> list = new List<Class012>();
		List<Class012> list2 = new List<Class012>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Method05803() == Enum092.Blue)
			{
				list.Add(array[i]);
			}
		}
		for (int j = 0; j < array.Length; j++)
		{
			if (array[j].Method05803() == Enum092.Red)
			{
				list2.Add(array[j]);
			}
		}
		switch (enum092_58)
		{
		case Enum092.Blue:
			if (list.Count >= list2.Count)
			{
				number709 = Time.time + 60f;
				MonoBehaviour309.Method05570(Enum092.Red);
				MonoBehaviour005.Method00376("AutoBalance", Enum092.Red);
				Method05938();
			}
			break;
		case Enum092.Red:
			if (list2.Count >= list.Count)
			{
				number709 = Time.time + 60f;
				MonoBehaviour309.Method05570(Enum092.Blue);
				MonoBehaviour005.Method00376("AutoBalance", Enum092.Blue);
				Method05938();
			}
			break;
		}
	}

	public static void Method05937(bool flag1238, bool flag1237)
	{
		if (!Class033.Method01084().Method05823())
		{
			monoBehaviour338_1.flag483 = flag1238;
			monoBehaviour338_1.flag484 = flag1237;
		}
	}

	public static void Method05936(bool flag1239)
	{
		Method05936(flag1239, false);
	}

	private void OnDisable()
	{
		MonoBehaviour103.Method02650(Method05938);
	}

	private void Method05938()
	{
		if (Class033.Method01096() || !flag483)
		{
			return;
		}
		if (flag484 && !Class033.Method01085().Method03917())
		{
			monoBehaviour301_19.Method00901().SetActive(true);
			return;
		}
		if (number709 > Time.time)
		{
			monoBehaviour301_19.Method00901().SetActive(false);
			return;
		}
		Class012[] array = Class033.Method01089();
		byte b = 0;
		byte b2 = 0;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Method05803() == Enum092.Blue)
			{
				b++;
			}
			else if (array[i].Method05803() == Enum092.Red)
			{
				b2++;
			}
		}
		if (Class033.Method01085().Method05803() == Enum092.Blue)
		{
			monoBehaviour301_19.Method00901().SetActive(b >= b2);
		}
		else if (Class033.Method01085().Method05803() == Enum092.Red)
		{
			monoBehaviour301_19.Method00901().SetActive(b2 >= b);
		}
	}

	public static void Method05939(bool flag1240)
	{
		Method05936(flag1240, false);
	}

	private void OnEnable()
	{
		MonoBehaviour103.Method02653(Method05938);
	}

	private void Method01209()
	{
		MonoBehaviour103.Method02653(Method05938);
	}

	public static void Method05940(bool flag1242, bool flag1241)
	{
		if (!Class033.Method01084().Method05823())
		{
			monoBehaviour338_1.flag483 = flag1242;
			monoBehaviour338_1.flag484 = flag1241;
		}
	}
}
