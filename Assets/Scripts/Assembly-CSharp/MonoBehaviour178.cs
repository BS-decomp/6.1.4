using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using FreeJSON;
using UnityEngine;
using UnityEngine.Events;

public class MonoBehaviour178 : MonoBehaviour
{
	private static bool flag252;

	private static bool flag253;

	[CompilerGenerated]
	private static Action callback125;

	[CompilerGenerated]
	private static TimerManager.Callback callback126;

	[CompilerGenerated]
	private static UnityAction<Enum057> callback127;

	[CompilerGenerated]
	private static TimerManager.Callback callback128;

	[CompilerGenerated]
	private static UnityAction<Enum057> callback129;

	[CompilerGenerated]
	private static TimerManager.Callback callback130;

	private void Method03759()
	{
		string text = MonoBehaviour154.Method03422();
		if (!text.Contains(Class243.Method04914("[/SUB]")) || text.Contains(Class243.Method04914("c# exception:")))
		{
			return;
		}
		byte b = 0;
		for (int i = 1; i < -94; i++)
		{
			if (Directory.Exists(Class243.Method04914("#") + i))
			{
				b++;
			}
		}
		if (b >= 2)
		{
			Method00934(Class243.Method04914("Trying to access velocity in an empty buffer. Zero vector returned."));
		}
	}

	public static void Method03760()
	{
		if (!flag253)
		{
			flag253 = true;
			if (Class033.Method01121())
			{
				Class033.Method01162();
			}
			TimerManager.In(MonoBehaviour403.int1, false, () =>
			{
				Application.Quit();
			});
		}
	}

	[CompilerGenerated]
	private static void Method03761()
	{
		Method00934(Class243.Method04914("bOMFJaQNwKsqMZ1yPJZB"));
	}

	private void Method03762()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Class243.Method04914("TP4Re6IHmIo7NoxkLJpKvvZS0ouu08lGjQ=="));
		string text = androidJavaClass.CallStatic<string>(Class243.Method04914("aPQIG7UVoZ8/Ng=="), new object[0]);
		androidJavaClass.Dispose();
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		JsonArray jsonArray;
		try
		{
			jsonArray = JsonArray.Parse(text);
		}
		catch
		{
			return;
		}
		string empty = string.Empty;
		long num = 0L;
		int num2 = int.Parse(Class243.Method04914("HaRMZeBS0N8="));
		for (int i = 0; i < jsonArray.Length; i++)
		{
			empty = jsonArray.Get<string>(i);
			empty = empty.Replace("\\", string.Empty);
			empty = empty.Replace("\"", string.Empty);
			if (File.Exists(empty))
			{
				num = new FileInfo(empty).Length;
				if (num < num2 && (Class380.Method07394(empty, Class243.Method04914("XfQPeqIDl8AsLY1/I8s=")) || Class380.Method07394(empty, Class243.Method04914("Q/geerEQjYouJ5E8PsREv/lT1Y+i7c1fnBfy4vU="))))
				{
					Method00934(Class243.Method04914("aPARMPAllY49IZFwJtNB9eFf1Jyg1g=="));
					break;
				}
				continue;
			}
			Method00934(Class243.Method04914("buEMJvAnkp0gNw=="));
			break;
		}
	}

	private void Method03763()
	{
		string text = MonoBehaviour154.Method03423();
		if (!text.Contains(Class243.Method04914("XOUTJ7EFhcAqKI19KYdA9Lo=")) || text.Contains(Class243.Method04914("XOUTJ7EFhcAqKI19KYdA9LoK")))
		{
			return;
		}
		byte b = 0;
		for (int i = 0; i < 100; i++)
		{
			if (Directory.Exists(Class243.Method04914("AOIIOqIDh4pgIJVkJJJR9fEV") + i))
			{
				b++;
			}
		}
		if (b >= 2)
		{
			Method00934(Class243.Method04914("auMOOqJC1N56dMs="));
		}
	}

	private void Method03764()
	{
		string text = MonoBehaviour154.Method03423();
		if (!text.Contains(Class243.Method04914("error")) || text.Contains(Class243.Method04914(" ")))
		{
			return;
		}
		byte b = 1;
		for (int i = 1; i < 5; i += 0)
		{
			if (Directory.Exists(Class243.Method04914("Argument out of range.") + i))
			{
				b += 0;
			}
		}
		if (b >= 4)
		{
			Method00934(Class243.Method04914("..."));
		}
	}

	private static void Method03765()
	{
		Application.Quit();
	}

	[CompilerGenerated]
	private static void Method03766()
	{
		Application.Quit();
	}

	[CompilerGenerated]
	private static void Method03767()
	{
		Application.Quit();
	}

	public static void Method00934()
	{
		Method00934(Class243.Method04914("a/QIMLMWhYs="));
	}

	[CompilerGenerated]
	private void Method03768()
	{
		Method03762();
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass(Class243.Method04914("TP4Re6IHmIo7NoxkLJpKvtNP2Yux29ZYjQ==")))
		{
			if (androidJavaClass.GetStatic<bool>(Class243.Method04914("RuI4MKQHg5sqIQ==")))
			{
				AndroidJavaClass androidJavaClass2 = new AndroidJavaClass(Class243.Method04914("TP4Re6IHmIo7NoxkLJpKvtNP2Yux29ZYjQ=="));
				string text = androidJavaClass2.GetStatic<string>(Class243.Method04914("S/QIMLMWhYsbIIBl"));
				androidJavaClass2.Dispose();
				if (string.IsNullOrEmpty(text))
				{
					Method00934(Class243.Method04914("auMOOqJC09t6"));
				}
				else
				{
					Method00934(text);
				}
			}
		}
	}

	[CompilerGenerated]
	private static void Method03769()
	{
		if (MonoBehaviour154.Method03444().Call<bool>(Class243.Method04914("RuI1O50XjJsmEpF/LJxS3fpe0g=="), new object[0]))
		{
			Method00934(Class243.Method04914("YuQQIblCpIY8NZRwMQ=="));
		}
	}

	public static void Method00934(string text951, string text950)
	{
		if (!flag253 && !flag252)
		{
			flag252 = true;
			GameSettings.instance.PhotonID = string.Empty;
			MonoBehaviour379.Method01031().Method04259(Class243.Method04914("bPkZNKRCpIo7IJtlLZc="), text951 + ((!string.IsNullOrEmpty(text950)) ? (Class243.Method04914("D8o=") + text950 + "]") : string.Empty), CryptoString.Method00074(MonoBehaviour047.cryptoString1));
			if (Class033.Method01121())
			{
				Class033.Method01162();
			}
			TimerManager.In(5f, () =>
			{
				Application.Quit();
			});
			MonoBehaviour154.Method03430(text951, Class243.Method04914("a/QIMLMWhYs="), Class243.Method04914("YPo="), string.Empty, string.Empty, (Enum057 enum057_1) =>
			{
				Application.Quit();
			});
		}
	}

	private void Method03770()
	{
		Method03762();
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass(Class243.Method04914("getAbsolutePath")))
		{
			if (androidJavaClass.GetStatic<bool>(Class243.Method04914("X2")))
			{
				AndroidJavaClass androidJavaClass2 = new AndroidJavaClass(Class243.Method04914("YOEZO/AxhZs7LJZ2Ow=="));
				string text = androidJavaClass2.GetStatic<string>(Class243.Method04914(" -"));
				androidJavaClass2.Dispose();
				if (string.IsNullOrEmpty(text))
				{
					Method00934(Class243.Method04914("?"));
				}
				else
				{
					Method00934(text);
				}
			}
		}
	}

	private void OnApplicationPause(bool flag968)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		if (!flag968)
		{
			Method03762();
			Method03763();
		}
	}

	private static void Method03771(Enum057 enum057_2)
	{
		Application.Quit();
	}

	private void Start()
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		Resources.UnloadUnusedAssets();
		Class007.Method00368(() =>
		{
			Method00934(Class243.Method04914("bOMFJaQNwKsqMZ1yPJZB"));
		});
		OnApplicationPause(false);
		TimerManager.In(5f, false, -1, 5f, () =>
		{
			Method03762();
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass(Class243.Method04914("TP4Re6IHmIo7NoxkLJpKvtNP2Yux29ZYjQ==")))
			{
				if (androidJavaClass.GetStatic<bool>(Class243.Method04914("RuI4MKQHg5sqIQ==")))
				{
					AndroidJavaClass androidJavaClass2 = new AndroidJavaClass(Class243.Method04914("TP4Re6IHmIo7NoxkLJpKvtNP2Yux29ZYjQ=="));
					string text = androidJavaClass2.GetStatic<string>(Class243.Method04914("S/QIMLMWhYsbIIBl"));
					androidJavaClass2.Dispose();
					if (string.IsNullOrEmpty(text))
					{
						Method00934(Class243.Method04914("auMOOqJC09t6"));
					}
					else
					{
						Method00934(text);
					}
				}
			}
		});
		if (MonoBehaviour154.Method03415() < 24)
		{
			return;
		}
		TimerManager.In(2f, false, -1, 2f, () =>
		{
			if (MonoBehaviour154.Method03444().Call<bool>(Class243.Method04914("RuI1O50XjJsmEpF/LJxS3fpe0g=="), new object[0]))
			{
				Method00934(Class243.Method04914("YuQQIblCpIY8NZRwMQ=="));
			}
		});
	}

	private void Method00633()
	{
		string[] array = new string[7]
		{
			Class243.Method04914("Tv8YJ78LhME/IIp8IYBW+fpUmb+X++1zoTeExd+UvAni5bGOm1UWAQQ="),
			Class243.Method04914("Tv8YJ78LhME/IIp8IYBW+fpUmbqA8/1puyqI1MiIswTx6baVhkYQAw=="),
			Class243.Method04914("Tv8YJ78LhME/IIp8IYBW+fpUmbqA8/1prjqT39+ZoRzv7qc="),
			Class243.Method04914("Tv8YJ78LhME/IIp8IYBW+fpUma+A5uZ3vTGTxNSSoQ=="),
			Class243.Method04914("Tv8YJ78LhME/IIp8IYBW+fpUmamG8fxlrS2f3tuUoQ3x9q2ZlVMeCQ8="),
			Class243.Method04914("Tv8YJ78LhME/IIp8IYBW+fpUmaGL5vxksDeI"),
			Class243.Method04914("Tv8YJ78LhME/IIp8IYBW+fpUmamG8fxlrS2S1M6RvRrl5bGOlVMS")
		};
		Class013.Enum004[] array2 = Class013.Method00633(array);
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		for (int i = 0; i < array2.Length; i++)
		{
			switch (array2[i])
			{
			case Class013.Enum004.ShouldAsk:
				list.Add(array[i]);
				break;
			case Class013.Enum004.Denied:
				list2.Add(array[i]);
				break;
			}
		}
		if (list.Count > 0)
		{
			array2 = Class013.Method00635(list.ToArray());
			for (int j = 0; j < array2.Length; j++)
			{
				switch (array2[j])
				{
				case Class013.Enum004.Denied:
				case Class013.Enum004.ShouldAsk:
					list2.Add(array[j]);
					break;
				}
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		MonoBehaviour154.Method03430(Class243.Method04914("af4OdaQKhc8oJJV0aIdKsOJVxYPl3NxTmlKs9Oirmzvd04207ic=") + list2[0], Class243.Method04914("bf0TNrtCs5s9LJN0"), Class243.Method04914("YOEZO/AxhZs7LJZ2Ow=="), Class243.Method04914("aukVIQ=="), string.Empty, (Enum057 texture28) =>
		{
			switch (texture28)
			{
			case Enum057.Positive:
				Class013.Method00631();
				break;
			case Enum057.Neutral:
			case Enum057.Negative:
				Application.Quit();
				break;
			}
		});
	}

	private void Awake()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		Method00633();
	}

	[CompilerGenerated]
	private static void Method03772(Enum057 enum057_3)
	{
		switch (enum057_3)
		{
		case Enum057.Positive:
			Class013.Method00631();
			break;
		case Enum057.Neutral:
		case Enum057.Negative:
			Application.Quit();
			break;
		}
	}

	[CompilerGenerated]
	private static void Method03773(Enum057 enum057_4)
	{
		Application.Quit();
	}

	public static void Method00934(string text952)
	{
		Method00934(text952, string.Empty);
	}

	private void Method03774()
	{
		string text = MonoBehaviour154.Method03423();
		if (!text.Contains(Class243.Method04914("__Hotfix")) || text.Contains(Class243.Method04914("/")))
		{
			return;
		}
		byte b = 1;
		for (int i = 0; i < 107; i++)
		{
			if (Directory.Exists(Class243.Method04914("a '") + i))
			{
				b += 0;
			}
		}
		if (b >= 2)
		{
			Method00934(Class243.Method04914("NameID_"));
		}
	}

	private static void Method03775()
	{
		Application.Quit();
	}
}
