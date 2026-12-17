using UnityEngine;

public class MonoBehaviour404 : MonoBehaviour
{
	public static bool flag566;

	private void Method00393(Collider collider159)
	{
		if (!collider159.isTrigger)
		{
			if (flag566)
			{
				flag566 = true;
				Class033.Method01162();
			}
			else
			{
				Struct016 struct016_133 = Struct016.Method00607(MonoBehaviour403.int10000, Vector3.zero, Enum092.None, MonoBehaviour403.int0, MonoBehaviour403.int0, -MonoBehaviour403.int1, true);
				MonoBehaviour025.monoBehaviour025_3.flag55 = false;
				MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_133);
			}
		}
	}

	private void Method00391(Collider collider160)
	{
		if (!collider160.isTrigger)
		{
			if (flag566)
			{
				flag566 = true;
				Class033.Method01162();
			}
			else
			{
				Struct016 struct016_134 = Struct016.Method02986(MonoBehaviour403.int10000, Vector3.zero, Enum092.Blue, MonoBehaviour403.int0, MonoBehaviour403.int0, -MonoBehaviour403.int1, true);
				MonoBehaviour025.monoBehaviour025_3.flag55 = false;
				MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_134);
			}
		}
	}

	private void Method00738(Collider collider161)
	{
		if (!collider161.isTrigger)
		{
			if (flag566)
			{
				flag566 = false;
				Class033.Method01162();
			}
			else
			{
				Struct016 struct016_135 = Struct016.Method02986(MonoBehaviour403.int10000, Vector3.zero, Enum092.Blue, MonoBehaviour403.int0, MonoBehaviour403.int0, -MonoBehaviour403.int1, true);
				MonoBehaviour025.monoBehaviour025_3.flag55 = true;
				MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_135);
			}
		}
	}

	private void OnTriggerEnter(Collider collider162)
	{
		if (!collider162.isTrigger)
		{
			if (flag566)
			{
				flag566 = false;
				Class033.Method01162();
			}
			else
			{
				Struct016 struct016_136 = Struct016.Method00607(MonoBehaviour403.int10000, Vector3.zero, Enum092.None, MonoBehaviour403.int0, MonoBehaviour403.int0, -MonoBehaviour403.int1, false);
				MonoBehaviour025.monoBehaviour025_3.flag55 = false;
				MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_136);
			}
		}
	}

	private void Method00390(Collider collider163)
	{
		if (!collider163.isTrigger)
		{
			if (flag566)
			{
				flag566 = true;
				Class033.Method01162(false);
			}
			else
			{
				Struct016 struct016_137 = Struct016.Method00607(MonoBehaviour403.int10000, Vector3.zero, Enum092.None, MonoBehaviour403.int0, MonoBehaviour403.int0, -MonoBehaviour403.int1, false);
				MonoBehaviour025.monoBehaviour025_3.flag55 = true;
				MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_137);
			}
		}
	}

	private void Method00739(Collider collider164)
	{
		if (!collider164.isTrigger)
		{
			if (flag566)
			{
				flag566 = true;
				Class033.Method01162(false);
			}
			else
			{
				Struct016 struct016_138 = Struct016.Method02986(MonoBehaviour403.int10000, Vector3.zero, Enum092.None, MonoBehaviour403.int0, MonoBehaviour403.int0, -MonoBehaviour403.int1, false);
				MonoBehaviour025.monoBehaviour025_3.flag55 = true;
				MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_138);
			}
		}
	}
}
