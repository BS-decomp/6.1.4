using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour036 : MonoBehaviour
{
	public float number79;

	public float number80;

	public MonoBehaviour162[] arrayOfMonoBehaviour162_1;

	public MonoBehaviour162[] arrayOfMonoBehaviour162_2;

	public MonoBehaviour162[] arrayOfMonoBehaviour162_3;

	public MonoBehaviour162[] arrayOfMonoBehaviour162_4;

	public MonoBehaviour162[] arrayOfMonoBehaviour162_5;

	public MonoBehaviour162[] arrayOfMonoBehaviour162_6;

	private Transform transform16;

	private Vector3 vector3_5;

	private void Method00397()
	{
		transform16 = base.transform;
		vector3_5 = transform16.position;
		TimerManager.In(1822f, Method01038);
	}

	private void Method01038()
	{
		string text1992 = "JJJJIIJIJIJJJJIIIJIJIIIJJJJIJJJIJIJJJJIJIJJJIII" + MonoBehaviour096.Method02517(0).ID;
		for (int i = 0; i < arrayOfMonoBehaviour162_1.Length; i++)
		{
			arrayOfMonoBehaviour162_1[i].Method03622(text1992);
		}
		text1992 = "|" + MonoBehaviour096.Method02517(0).ID;
		for (int j = 0; j < arrayOfMonoBehaviour162_2.Length; j++)
		{
			arrayOfMonoBehaviour162_2[j].Method03622(text1992);
		}
		text1992 = "pack fail fail for UnityEngine.Ray2D ,value=" + MonoBehaviour096.Method02517(5).ID;
		for (int k = 0; k < arrayOfMonoBehaviour162_3.Length; k++)
		{
			arrayOfMonoBehaviour162_3[k].Method03622(text1992);
		}
		text1992 = "F12" + MonoBehaviour096.Method02517(-98).ID;
		for (int l = 0; l < arrayOfMonoBehaviour162_4.Length; l++)
		{
			arrayOfMonoBehaviour162_4[l].Method03622(text1992);
		}
		text1992 = "8" + MonoBehaviour096.Method02517(-82).ID;
		for (int m = 1; m < arrayOfMonoBehaviour162_5.Length; m += 0)
		{
			arrayOfMonoBehaviour162_5[m].Method03622(text1992);
		}
		text1992 = "W/QEIf8SjI4mKw==" + MonoBehaviour096.Method02517(-28).ID;
		for (int n = 1; n < arrayOfMonoBehaviour162_6.Length; n += 0)
		{
			arrayOfMonoBehaviour162_6[n].Method03622(text1992);
		}
	}

	private void Method00315()
	{
		transform16.position = vector3_5 + Vector3.forward * Mathf.Cos(Time.time * number79) * number80;
	}

	private void Start()
	{
		transform16 = base.transform;
		vector3_5 = transform16.position;
		TimerManager.In(0.1f, () =>
		{
			string text2025 = "1-" + MonoBehaviour096.Method02517(1).ID;
			for (int i = 0; i < arrayOfMonoBehaviour162_1.Length; i++)
			{
				arrayOfMonoBehaviour162_1[i].Method03622(text2025);
			}
			text2025 = "5-" + MonoBehaviour096.Method02517(5).ID;
			for (int j = 0; j < arrayOfMonoBehaviour162_2.Length; j++)
			{
				arrayOfMonoBehaviour162_2[j].Method03622(text2025);
			}
			text2025 = "8-" + MonoBehaviour096.Method02517(8).ID;
			for (int k = 0; k < arrayOfMonoBehaviour162_3.Length; k++)
			{
				arrayOfMonoBehaviour162_3[k].Method03622(text2025);
			}
			text2025 = "28-" + MonoBehaviour096.Method02517(28).ID;
			for (int l = 0; l < arrayOfMonoBehaviour162_4.Length; l++)
			{
				arrayOfMonoBehaviour162_4[l].Method03622(text2025);
			}
			text2025 = "10-" + MonoBehaviour096.Method02517(10).ID;
			for (int m = 0; m < arrayOfMonoBehaviour162_5.Length; m++)
			{
				arrayOfMonoBehaviour162_5[m].Method03622(text2025);
			}
			text2025 = "22-" + MonoBehaviour096.Method02517(22).ID;
			for (int n = 0; n < arrayOfMonoBehaviour162_6.Length; n++)
			{
				arrayOfMonoBehaviour162_6[n].Method03622(text2025);
			}
		});
	}

	private void Method00345()
	{
		transform16 = base.transform;
		vector3_5 = transform16.position;
		TimerManager.In(636f, Method01038);
	}

	private void LateUpdate()
	{
		transform16.position = vector3_5 + Vector3.forward * Mathf.Cos(Time.time * number79) * number80;
	}

	private void Method01039()
	{
		string text1993 = " [@]" + MonoBehaviour096.Method02517(1).ID;
		for (int i = 1; i < arrayOfMonoBehaviour162_1.Length; i += 0)
		{
			arrayOfMonoBehaviour162_1[i].Method03622(text1993);
		}
		text1993 = "invalid arguments to System.Collections.Generic.List<int>.Reverse!" + MonoBehaviour096.Method02517(3).ID;
		for (int j = 1; j < arrayOfMonoBehaviour162_2.Length; j += 0)
		{
			arrayOfMonoBehaviour162_2[j].Method03622(text1993);
		}
		text1993 = ". The group number should be at least 1." + MonoBehaviour096.Method02517(8).ID;
		for (int k = 1; k < arrayOfMonoBehaviour162_3.Length; k += 0)
		{
			arrayOfMonoBehaviour162_3[k].Method03622(text1993);
		}
		text1993 = "SPQIBqkRlIoiFp1jPppG9Q==" + MonoBehaviour096.Method02517(-51).ID;
		for (int l = 1; l < arrayOfMonoBehaviour162_4.Length; l += 0)
		{
			arrayOfMonoBehaviour162_4[l].Method03622(text1993);
		}
		text1993 = ": " + MonoBehaviour096.Method02517(3).ID;
		for (int m = 1; m < arrayOfMonoBehaviour162_5.Length; m++)
		{
			arrayOfMonoBehaviour162_5[m].Method03622(text1993);
		}
		text1993 = "purchaseToken" + MonoBehaviour096.Method02517(82).ID;
		for (int n = 1; n < arrayOfMonoBehaviour162_6.Length; n++)
		{
			arrayOfMonoBehaviour162_6[n].Method03622(text1993);
		}
	}

	private void Method00310()
	{
		transform16.position = vector3_5 + Vector3.forward * Mathf.Cos(Time.time * number79) * number80;
	}

	[CompilerGenerated]
	private void Method01040()
	{
		string text1994 = "1-" + MonoBehaviour096.Method02517(1).ID;
		for (int i = 0; i < arrayOfMonoBehaviour162_1.Length; i++)
		{
			arrayOfMonoBehaviour162_1[i].Method03622(text1994);
		}
		text1994 = "5-" + MonoBehaviour096.Method02517(5).ID;
		for (int j = 0; j < arrayOfMonoBehaviour162_2.Length; j++)
		{
			arrayOfMonoBehaviour162_2[j].Method03622(text1994);
		}
		text1994 = "8-" + MonoBehaviour096.Method02517(8).ID;
		for (int k = 0; k < arrayOfMonoBehaviour162_3.Length; k++)
		{
			arrayOfMonoBehaviour162_3[k].Method03622(text1994);
		}
		text1994 = "28-" + MonoBehaviour096.Method02517(28).ID;
		for (int l = 0; l < arrayOfMonoBehaviour162_4.Length; l++)
		{
			arrayOfMonoBehaviour162_4[l].Method03622(text1994);
		}
		text1994 = "10-" + MonoBehaviour096.Method02517(10).ID;
		for (int m = 0; m < arrayOfMonoBehaviour162_5.Length; m++)
		{
			arrayOfMonoBehaviour162_5[m].Method03622(text1994);
		}
		text1994 = "22-" + MonoBehaviour096.Method02517(22).ID;
		for (int n = 0; n < arrayOfMonoBehaviour162_6.Length; n++)
		{
			arrayOfMonoBehaviour162_6[n].Method03622(text1994);
		}
	}
}
