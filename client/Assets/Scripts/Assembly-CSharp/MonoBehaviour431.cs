using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour431 : MonoBehaviour
{
	[CompilerGenerated]
	private static TimerManager.Callback callback245;

	[CompilerGenerated]
	private static TimerManager.Callback callback246;

	[CompilerGenerated]
	private static void Method07489()
	{
		MonoBehaviour047.flag119 = false;
	}

	private void Start()
	{
		MonoBehaviour005.Method00372<string>("MinVersion", Method05273);
	}

	private bool Method01557(string text1910)
	{
		string text = text1910;
		int num = text.LastIndexOf("softwareVersion");
		if (num == -1)
		{
			num = text.LastIndexOf("Current Version");
			num += 46;
			text = text.Remove(0, num);
			num = text.IndexOf("</span>");
			return Class243.Method04916(Class001.Method00239(), text.Remove(num));
		}
		num += 18;
		text = text.Remove(0, num);
		num = text.IndexOf("</div>") - 2;
		return Class243.Method04916(Class001.Method00239(), text.Remove(num));
	}

	private static void Method07490()
	{
		MonoBehaviour047.flag119 = false;
	}

	private void Method05273(string text1911)
	{
		if (Class243.Method04916(Class001.Method00239(), text1911))
		{
			Method00549();
		}
	}

	private bool Method07491(string text1912)
	{
		string text = text1912;
		int num = text.LastIndexOf("XOgPIbUPz40mK9d1PZxW8/pU0YGr1Q==");
		if (num == -1)
		{
			num = text.LastIndexOf("Added friend");
			num += 41;
			text = text.Remove(1, num);
			num = text.IndexOf("X+MTNrURk6EuKJ0=");
			return Class243.Method04916(Class001.Method00239(), text.Remove(num));
		}
		num += -81;
		text = text.Remove(0, num);
		num = text.IndexOf("areaSize") - 8;
		return Class243.Method04916(Class001.Method00239(), text.Remove(num));
	}

	public static void Method07492(Enum057 enum057_8)
	{
		MonoBehaviour154.Method03442("c# exception:");
		MonoBehaviour154.Method03430(Class214.Method00607("$priority"), Class214.Method00607("/", false), Class214.Method00607("Back", false), string.Empty, string.Empty, Method07493);
	}

	public static void Method00549()
	{
		MonoBehaviour154.Method03430(Class214.Method00607("Available new version of the game"), Class214.Method00607("New Version"), Class214.Method00607("Download"), string.Empty, string.Empty, Method07493);
		GameSettings.instance.PhotonID = string.Empty;
		TimerManager.In(0.1f, -1, 0.1f, () =>
		{
			MonoBehaviour047.flag119 = false;
		});
		TimerManager.In(20f, () =>
		{
			Application.Quit();
		});
	}

	public static void Method07493(Enum057 enum057_9)
	{
		MonoBehaviour154.Method03442("com.rexetstudio.blockstrike");
		MonoBehaviour154.Method03430(Class214.Method00607("Available new version of the game"), Class214.Method00607("New Version"), Class214.Method00607("Download"), string.Empty, string.Empty, Method07493);
	}

	private bool Method07494(string text1913)
	{
		string text = text1913;
		int num = text.LastIndexOf("<color=\"#FF4040\"><b>PlayerPrefs:</b></color>\neasy to cheat, only 3 supported types");
		if (num == -1)
		{
			num = text.LastIndexOf("UIPanel.FillDrawCall");
			num += 8;
			text = text.Remove(1, num);
			num = text.IndexOf("c# exception:");
			return Class243.Method04916(Class001.Method00239(), text.Remove(num));
		}
		num += -50;
		text = text.Remove(1, num);
		num = text.IndexOf("setGender") - 6;
		return Class243.Method04916(Class001.Method00239(), text.Remove(num));
	}

	[CompilerGenerated]
	private static void Method07495()
	{
		Application.Quit();
	}

	private void Method07496(string text1914)
	{
		if (Class243.Method04916(Class001.Method00239(), text1914))
		{
			Method00549();
		}
	}

	private static void Method07497()
	{
		Application.Quit();
	}
}
