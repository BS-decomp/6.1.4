using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour333 : MonoBehaviour
{
	public string text235;

	public bool flag475 = true;

	private Vector2 vector2_43 = new Vector2(35f, 150f);

	private Vector3 vector3_138;

	private Vector2 vector2_44;

	private MonoBehaviour183 monoBehaviour183_66;

	private void OnEnable()
	{
		MonoBehaviour319.delegate074_1 = (MonoBehaviour319.Delegate074)Delegate.Combine(MonoBehaviour319.delegate074_1, new MonoBehaviour319.Delegate074(Method00674));
		MonoBehaviour319.delegate071_2 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_2, new MonoBehaviour319.Delegate071(Method02641));
	}

	private void Method00674(GameObject gameObject356, Vector2 vector2_171)
	{
		if (!(monoBehaviour183_66.Method00901() != gameObject356))
		{
			monoBehaviour183_66.Method00902().localPosition += new Vector3(vector2_171.x, vector2_171.y, 0f);
		}
	}

	private void OnDisable()
	{
		MonoBehaviour319.delegate074_1 = (MonoBehaviour319.Delegate074)Delegate.Remove(MonoBehaviour319.delegate074_1, new MonoBehaviour319.Delegate074(Method00674));
		MonoBehaviour319.delegate071_2 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_2, new MonoBehaviour319.Delegate071(Method02641));
	}

	private void Method05906(GameObject gameObject357)
	{
		if (!(monoBehaviour183_66.Method00901() != gameObject357) && flag475)
		{
			MonoBehaviour183 monoBehaviour183_80 = monoBehaviour183_66;
			monoBehaviour183_80.Method03192(monoBehaviour183_80.Method03191() + 5);
			MonoBehaviour183 jJJJJJJJIJJIIJIJIJIIIIIIIJIIIJIJJJJIIJJJJIJIIIJ2 = monoBehaviour183_66;
			jJJJJJJJIJJIIJIJIJIIIIIIIJIIIJIJJJJIIJJJJIJIIIJ2.Method05119(jJJJJJJJIJJIIJIJIJIIIIIIIJIIIJIJJJJIIJJJJIJIIIJ2.Method05116() + 5);
			if ((float)monoBehaviour183_66.Method03191() > vector2_43.y)
			{
				monoBehaviour183_66.Method03192((int)vector2_43.x);
				monoBehaviour183_66.Method05119((int)vector2_43.x);
			}
		}
	}

	private void Method00724()
	{
		MonoBehaviour319.delegate074_1 = (MonoBehaviour319.Delegate074)Delegate.Remove(MonoBehaviour319.delegate074_1, new MonoBehaviour319.Delegate074(Method00674));
		MonoBehaviour319.delegate071_2 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_2, new MonoBehaviour319.Delegate071(Method02641));
	}

	private void Method02641(GameObject gameObject358)
	{
		if (!(monoBehaviour183_66.Method00901() != gameObject358) && flag475)
		{
			MonoBehaviour183 monoBehaviour183_81 = monoBehaviour183_66;
			monoBehaviour183_81.Method03192(monoBehaviour183_81.Method03191() + 5);
			MonoBehaviour183 jJJJJJJJIJJIIJIJIJIIIIIIIJIIIJIJJJJIIJJJJIJIIIJ2 = monoBehaviour183_66;
			jJJJJJJJIJJIIJIJIJIIIIIIIJIIIJIJJJJIIJJJJIJIIIJ2.Method05119(jJJJJJJJIJJIIJIJIJIIIIIIIJIIIJIJJJJIIJJJJIJIIIJ2.Method05116() + 5);
			if ((float)monoBehaviour183_66.Method03191() > vector2_43.y)
			{
				monoBehaviour183_66.Method03192((int)vector2_43.x);
				monoBehaviour183_66.Method05119((int)vector2_43.x);
			}
		}
	}

	private void Method05907()
	{
		Class236.Method04709("c# exception:" + text235, monoBehaviour183_66.Method00902().localPosition);
		if (flag475)
		{
			Class236.Method04711("isLoaded" + text235, new Vector2(monoBehaviour183_66.Method03191(), monoBehaviour183_66.Method05116()));
		}
	}

	private void Method05908()
	{
		monoBehaviour183_66.transform.localPosition = vector3_138;
		if (flag475)
		{
			monoBehaviour183_66.Method03192((int)vector2_44.x);
			monoBehaviour183_66.Method05119((int)vector2_44.y);
		}
	}

	[CompilerGenerated]
	private void Method05909()
	{
		if (!Class236.Method01282("Button_Pos_" + text235))
		{
			return;
		}
		monoBehaviour183_66.Method00902().localPosition = Class236.Method04279("Button_Pos_" + text235);
		if (flag475 && Class236.Method01282("Button_Size_" + text235))
		{
			Vector2 vector = Class236.Method04710("Button_Size_" + text235);
			if (vector != Vector2.zero)
			{
				monoBehaviour183_66.Method03192((int)vector.x);
				monoBehaviour183_66.Method05119((int)vector.y);
			}
		}
	}

	private void Method00930()
	{
		MonoBehaviour319.delegate074_1 = (MonoBehaviour319.Delegate074)Delegate.Combine(MonoBehaviour319.delegate074_1, new MonoBehaviour319.Delegate074(Method00674));
		MonoBehaviour319.delegate071_2 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_2, new MonoBehaviour319.Delegate071(Method02641));
	}

	private void Method02011()
	{
		TimerManager.In(0.1f, () =>
		{
			if (Class236.Method01282("Button_Pos_" + text235))
			{
				monoBehaviour183_66.Method00902().localPosition = Class236.Method04279("Button_Pos_" + text235);
				if (flag475 && Class236.Method01282("Button_Size_" + text235))
				{
					Vector2 vector = Class236.Method04710("Button_Size_" + text235);
					if (vector != Vector2.zero)
					{
						monoBehaviour183_66.Method03192((int)vector.x);
						monoBehaviour183_66.Method05119((int)vector.y);
					}
				}
			}
		});
	}

	private void Method05910()
	{
		Class236.Method04709("Button_Pos_" + text235, monoBehaviour183_66.Method00902().localPosition);
		if (flag475)
		{
			Class236.Method04711("Button_Size_" + text235, new Vector2(monoBehaviour183_66.Method03191(), monoBehaviour183_66.Method05116()));
		}
	}

	private void Start()
	{
		monoBehaviour183_66 = GetComponent<MonoBehaviour183>();
		vector3_138 = monoBehaviour183_66.transform.localPosition;
		vector2_44 = new Vector2(monoBehaviour183_66.Method03191(), monoBehaviour183_66.Method05116());
		MonoBehaviour005.Method00372("OnDefaultButton", Method05908);
		MonoBehaviour005.Method00372("OnSaveButton", Method05910);
		Method02011();
	}

	private void Method05911()
	{
		monoBehaviour183_66.transform.localPosition = vector3_138;
		if (flag475)
		{
			monoBehaviour183_66.Method03192((int)vector2_44.x);
			monoBehaviour183_66.Method05119((int)vector2_44.y);
		}
	}
}
