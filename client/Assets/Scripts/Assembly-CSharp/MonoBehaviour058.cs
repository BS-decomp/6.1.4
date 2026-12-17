using UnityEngine;

public class MonoBehaviour058 : MonoBehaviour
{
	private sealed class Class071
	{
		internal Struct016 struct016_1;

		internal MonoBehaviour058 monoBehaviour058_1;

		internal void Method01738()
		{
			if (!MonoBehaviour309.Method01085().flag54 && monoBehaviour058_1.bounds6.Intersects(MonoBehaviour309.Method01085().Method00866().bounds))
			{
				MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_1);
			}
		}

		internal void Method01739()
		{
			if (!MonoBehaviour309.Method01085().flag54 && monoBehaviour058_1.bounds6.Intersects(MonoBehaviour309.Method01085().Method00866().bounds))
			{
				MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_1);
			}
		}

		internal void Method01740()
		{
			if (!MonoBehaviour309.Method01085().flag54 && monoBehaviour058_1.bounds6.Intersects(MonoBehaviour309.Method01085().Method00866().bounds))
			{
				MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_1);
			}
		}

		internal void Method01741()
		{
			if (!MonoBehaviour309.Method01085().flag54 && monoBehaviour058_1.bounds6.Intersects(MonoBehaviour309.Method01085().Method00866().bounds))
			{
				MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_1);
			}
		}

		internal void Method01742()
		{
			if (!MonoBehaviour309.Method01085().flag54 && monoBehaviour058_1.bounds6.Intersects(MonoBehaviour309.Method01085().Method00866().bounds))
			{
				MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_1);
			}
		}

		internal void Method01743()
		{
			if (!MonoBehaviour309.Method01085().flag54 && monoBehaviour058_1.bounds6.Intersects(MonoBehaviour309.Method01085().Method00866().bounds))
			{
				MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_1);
			}
		}

		internal void Method01744()
		{
			if (!MonoBehaviour309.Method01085().flag54 && monoBehaviour058_1.bounds6.Intersects(MonoBehaviour309.Method01085().Method00866().bounds))
			{
				MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_1);
			}
		}

		internal void Method01745()
		{
			if (!MonoBehaviour309.Method01085().flag54 && monoBehaviour058_1.bounds6.Intersects(MonoBehaviour309.Method01085().Method00866().bounds))
			{
				MonoBehaviour025.monoBehaviour025_3.Method00419(struct016_1);
			}
		}
	}

	public bool flag128;

	private BoxCollider collider5;

	private Bounds bounds6;

	private bool flag129;

	private void Method00739(Collider collider37)
	{
		if (collider37.CompareTag("ToAngleAxis"))
		{
			Class071 class071_1 = new Class071();
			class071_1.monoBehaviour058_1 = this;
			class071_1.struct016_1 = Struct016.Method00607(MonoBehaviour403.int10000, Vector3.zero, Enum092.None, MonoBehaviour403.int0, MonoBehaviour403.int0, -MonoBehaviour403.int1, false);
			MonoBehaviour025.monoBehaviour025_3.Method00419(class071_1.struct016_1);
			if (flag128)
			{
				TimerManager.In(1854f, class071_1.Method01741);
			}
		}
	}

	private void Start()
	{
		base.gameObject.layer = 2;
		if (flag128)
		{
			collider5 = GetComponent<BoxCollider>();
			bounds6 = collider5.bounds;
		}
	}

	private void Method00394()
	{
		base.gameObject.layer = 8;
		if (flag128)
		{
			collider5 = GetComponent<BoxCollider>();
			bounds6 = collider5.bounds;
		}
	}

	private void Method00343()
	{
		base.gameObject.layer = 1;
		if (flag128)
		{
			collider5 = GetComponent<BoxCollider>();
			bounds6 = collider5.bounds;
		}
	}

	private void Method00888()
	{
		base.gameObject.layer = 0;
		if (flag128)
		{
			collider5 = GetComponent<BoxCollider>();
			bounds6 = collider5.bounds;
		}
	}

	private void Method00399()
	{
		base.gameObject.layer = 8;
		if (flag128)
		{
			collider5 = GetComponent<BoxCollider>();
			bounds6 = collider5.bounds;
		}
	}

	private void OnTriggerEnter(Collider collider38)
	{
		if (collider38.CompareTag("Player"))
		{
			Class071 class071_2 = new Class071();
			class071_2.monoBehaviour058_1 = this;
			class071_2.struct016_1 = Struct016.Method00607(MonoBehaviour403.int10000, Vector3.zero, Enum092.None, MonoBehaviour403.int0, MonoBehaviour403.int0, -MonoBehaviour403.int1, false);
			MonoBehaviour025.monoBehaviour025_3.Method00419(class071_2.struct016_1);
			if (flag128)
			{
				TimerManager.In(0.1f, class071_2.Method01745);
			}
		}
	}

	private void Method00345()
	{
		base.gameObject.layer = 1;
		if (flag128)
		{
			collider5 = GetComponent<BoxCollider>();
			bounds6 = collider5.bounds;
		}
	}

	private void Method00397()
	{
		base.gameObject.layer = 0;
		if (flag128)
		{
			collider5 = GetComponent<BoxCollider>();
			bounds6 = collider5.bounds;
		}
	}
}
