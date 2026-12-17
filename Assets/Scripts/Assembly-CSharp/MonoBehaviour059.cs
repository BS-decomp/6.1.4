using System;
using System.Text;
using UnityEngine;

public class MonoBehaviour059 : MonoBehaviour
{
	public MonoBehaviour419 monoBehaviour419_57;

	public MonoBehaviour419 monoBehaviour419_58;

	public MonoBehaviour419 monoBehaviour419_59;

	public MonoBehaviour419 monoBehaviour419_60;

	public GameObject gameObject35;

	private bool flag130;

	private int number158;

	private int number159;

	private int number160;

	private Action<Enum092> callback59;

	private static MonoBehaviour059 monoBehaviour059_1;

	public void Method01752(int team)
	{
		if (Method01753((Enum092)team) || team == 0)
		{
			MonoBehaviour309.Method05570((Enum092)team);
			if (callback59 != null)
			{
				callback59(MonoBehaviour309.Method05575());
			}
			TimerManager.Cancel(number160);
		}
	}

	private bool Method01753(Enum092 enum092_16)
	{
		switch (enum092_16)
		{
		case Enum092.Blue:
			if (number159 - number158 >= 1)
			{
				return false;
			}
			if (Class033.Method01084().Method00777() / 2 == number159)
			{
				return false;
			}
			return true;
		case Enum092.Red:
			if (number158 - number159 >= 1)
			{
				return false;
			}
			if (Class033.Method01084().Method00777() / 2 == number158)
			{
				return false;
			}
			return true;
		default:
			return false;
		}
	}

	public static void Method01754()
	{
		monoBehaviour059_1.flag130 = true;
	}

	public static void Method01755()
	{
		monoBehaviour059_1.flag130 = false;
	}

	private void Awake()
	{
		monoBehaviour059_1 = this;
	}

	public void Method01756(int team)
	{
		if (Method01753((Enum092)team) || team == 0)
		{
			MonoBehaviour309.Method05569((Enum092)team);
			if (callback59 != null)
			{
				callback59(MonoBehaviour309.Method05575());
			}
			TimerManager.Cancel(number160);
		}
	}

	private void Method01024()
	{
		Class012[] array = Class033.Method01090();
		number158 = 0;
		number159 = 0;
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Method05803() == Enum092.Blue)
			{
				stringBuilder2.AppendLine(array[i].Method00596());
				number159++;
			}
			else if (array[i].Method05803() == Enum092.Red)
			{
				stringBuilder.AppendLine(array[i].Method00596());
				number158++;
			}
		}
		monoBehaviour419_57.Method03820(stringBuilder2.ToString());
		monoBehaviour419_58.Method03820(stringBuilder.ToString());
		monoBehaviour419_59.Method03820(number159 + "/" + Class033.Method01084().Method00777() / 2);
		monoBehaviour419_60.Method03820(number158 + "/" + Class033.Method01084().Method00777() / 2);
		if (flag130)
		{
			if (number159 > 1 && number158 > 0 && !Class033.Method00622())
			{
				monoBehaviour059_1.gameObject35.SetActive(true);
			}
		}
		else
		{
			monoBehaviour059_1.gameObject35.SetActive(false);
		}
	}

	public void Method01757(int team)
	{
		if (Method01753((Enum092)team) || team == 0)
		{
			MonoBehaviour309.Method05569((Enum092)team);
			if (callback59 != null)
			{
				callback59(MonoBehaviour309.Method05575());
			}
			TimerManager.Cancel(number160);
		}
	}

	public static void Method00752(Action<Enum092> callback335)
	{
		MonoBehaviour019.Method00713("SelectTeam");
		monoBehaviour059_1.Method01024();
		monoBehaviour059_1.number160 = TimerManager.In(0.1f, -1, 0.1f, monoBehaviour059_1.Method01024);
		monoBehaviour059_1.callback59 = callback335;
	}

	private void Method00942()
	{
		monoBehaviour059_1 = this;
	}

	public void SelectTeam(int team)
	{
		if (Method01753((Enum092)team) || team == 0)
		{
			MonoBehaviour309.Method05570((Enum092)team);
			if (callback59 != null)
			{
				callback59(MonoBehaviour309.Method05575());
			}
			TimerManager.Cancel(number160);
		}
	}

	public static void Method01758()
	{
		monoBehaviour059_1.flag130 = true;
	}
}
