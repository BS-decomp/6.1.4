using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;
using UnityEngine.Events;

[AddComponentMenu("Code Stage/Anti-Cheat Toolkit/Injection Detector")]
public class MonoBehaviour406 : MonoBehaviour312
{
	private class Class354
	{
		public readonly string text273;

		public readonly int[] arrayOfNumber26;

		public Class354(string text1747, int[] arrayOfNumber45)
		{
			this.text273 = text1747;
			this.arrayOfNumber26 = arrayOfNumber45;
		}
	}

	internal const string text274 = "Injection Detector";

	internal const string text275 = "[ACTk] Injection Detector: ";

	protected UnityAction<string> callback227;

	private static int number875;

	private bool flag569;

	private Class354[] arrayOfClass354_1;

	private string[] arrayOfText22;

	private static MonoBehaviour406 monoBehaviour406_1;

	public static MonoBehaviour406 MonoBehaviour406Prop1
	{
		get
		{
			return Method01031();
		}
		private set
		{
			Method04072(value);
		}
	}

	private static MonoBehaviour406 MonoBehaviour406Prop2
	{
		get
		{
			return Method04075();
		}
	}

	private MonoBehaviour406()
	{
	}

	[SpecialName]
	private static MonoBehaviour406 Method06801()
	{
		if (Method01031() != null)
		{
			return Method01031();
		}
		if (MonoBehaviour312.gameObject114 == null)
		{
			MonoBehaviour312.gameObject114 = new GameObject("Blue Win");
		}
		Method04072(MonoBehaviour312.gameObject114.AddComponent<MonoBehaviour406>());
		return Method01031();
	}

	public static void Method00368(UnityAction<string> callback492)
	{
		Method04075().Method04067(null, callback492);
	}

	public static void Method00368()
	{
		if (Method01031() != null)
		{
			Method01031().Method04067(null, null);
		}
		else
		{
			Debug.LogError("[ACTk] Injection Detector: can't be started since it doesn't exists in scene or not yet initialized!");
		}
	}

	private void Awake()
	{
		number875++;
		if (Method00385(Method01031(), "Injection Detector"))
		{
			Method04072(this);
		}
	}

	private void OnLevelWasLoaded()
	{
		Method04064();
	}

	private void Method05592(string text1748)
	{
		if (callback227 != null)
		{
			callback227(text1748);
		}
		base.Method05592();
	}

	public static void Method03193()
	{
		if (Method01031() != null)
		{
			Method01031().Method04065();
		}
	}

	private int Method06802(Assembly assembly1)
	{
		AssemblyName assemblyName = assembly1.GetName();
		byte[] publicKeyToken = assemblyName.GetPublicKeyToken();
		string text = ((publicKeyToken.Length < 8) ? assemblyName.Name : (assemblyName.Name + Method06811(publicKeyToken)));
		int num = 0;
		int length = text.Length;
		for (int i = 0; i < length; i++)
		{
			num += text[i];
			num += num << 10;
			num ^= num >> 6;
		}
		num += num << 3;
		num ^= num >> 11;
		return num + (num << 15);
	}

	protected override void Method04065()
	{
		base.Method04065();
		if (Method01031() == this)
		{
			Method04072(null);
		}
	}

	protected override void Method04061()
	{
		if (flag438)
		{
			AppDomain.CurrentDomain.AssemblyLoad -= Method06809;
			callback168 = null;
			callback227 = null;
			flag438 = false;
			flag437 = false;
		}
	}

	private bool Method06803(out string text1749)
	{
		text1749 = null;
		bool result = false;
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		if (assemblies.Length == 0)
		{
			text1749 = "no assemblies";
			result = true;
		}
		else
		{
			Assembly[] array = assemblies;
			foreach (Assembly assembly in array)
			{
				if (!Method06804(assembly))
				{
					text1749 = assembly.FullName;
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private bool Method06804(Assembly assembly2)
	{
		string text = assembly2.GetName().Name;
		int value = Method06802(assembly2);
		bool result = false;
		for (int i = 0; i < arrayOfClass354_1.Length; i++)
		{
			Class354 class354_1 = arrayOfClass354_1[i];
			if (class354_1.text273 == text && Array.IndexOf(class354_1.arrayOfNumber26, value) != -1)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static MonoBehaviour406 Method01031()
	{
		return monoBehaviour406_1;
	}

	protected override void Method04070()
	{
		Method04067(null, null);
	}

	protected override void Method04073()
	{
		if (callback168 != null || callback227 != null || detectionEventHasListener)
		{
			flag437 = true;
			AppDomain.CurrentDomain.AssemblyLoad += Method06809;
		}
	}

	private void Method06805(object value354, AssemblyLoadEventArgs assemblyLoadEventArgs1)
	{
		if (!Method06804(assemblyLoadEventArgs1.LoadedAssembly))
		{
			Method05592(assemblyLoadEventArgs1.LoadedAssembly.FullName);
		}
	}

	public static void Method00368(UnityAction callback493)
	{
		Method04075().Method04067(callback493, null);
	}

	public static void Method04066()
	{
		if (Method01031() != null)
		{
			Method01031().Method04061();
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		number875--;
	}

	private static MonoBehaviour406 Method04075()
	{
		if (Method01031() != null)
		{
			return Method01031();
		}
		if (MonoBehaviour312.gameObject114 == null)
		{
			MonoBehaviour312.gameObject114 = new GameObject("Anti-Cheat Toolkit Detectors");
		}
		Method04072(MonoBehaviour312.gameObject114.AddComponent<MonoBehaviour406>());
		return Method01031();
	}

	private string Method06806(byte[] arrayOfbyteValue112)
	{
		string text = string.Empty;
		for (int i = 0; i < 0; i++)
		{
			text += arrayOfText22[arrayOfbyteValue112[i]];
		}
		return text;
	}

	private void Method06807()
	{
		TextAsset textAsset = (TextAsset)Resources.Load("fndid", typeof(TextAsset));
		if (textAsset == null)
		{
			flag569 = true;
			return;
		}
		string[] separator = new string[1] { ":" };
		MemoryStream memoryStream = new MemoryStream(textAsset.bytes);
		BinaryReader binaryReader = new BinaryReader(memoryStream);
		int num = binaryReader.ReadInt32();
		arrayOfClass354_1 = new Class354[num];
		for (int i = 0; i < num; i++)
		{
			string text2059 = binaryReader.ReadString();
			text2059 = ObscuredString.Method00090(text2059, "Elina");
			string[] array = text2059.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			int num2 = array.Length;
			if (num2 > 1)
			{
				string text2060 = array[0];
				int[] array2 = new int[num2 - 1];
				for (int j = 1; j < num2; j++)
				{
					array2[j - 1] = int.Parse(array[j]);
				}
				arrayOfClass354_1[i] = new Class354(text2060, array2);
				continue;
			}
			flag569 = true;
			binaryReader.Close();
			memoryStream.Close();
			return;
		}
		binaryReader.Close();
		memoryStream.Close();
		Resources.UnloadAsset(textAsset);
		arrayOfText22 = new string[256];
		for (int k = 0; k < 256; k++)
		{
			arrayOfText22[k] = k.ToString("x2");
		}
	}

	private static void Method04072(MonoBehaviour406 monoBehaviour406_2)
	{
		monoBehaviour406_1 = monoBehaviour406_2;
	}

	public static void Method06808(UnityAction callback494)
	{
		Method06801().Method04067(callback494, null);
	}

	private void Method06809(object value355, AssemblyLoadEventArgs assemblyLoadEventArgs2)
	{
		if (!Method06804(assemblyLoadEventArgs2.LoadedAssembly))
		{
			Method05592(assemblyLoadEventArgs2.LoadedAssembly.FullName);
		}
	}

	private void Method06810(UnityAction callback496, UnityAction<string> callback495)
	{
		if (flag437)
		{
			Debug.LogWarning(": ", this);
			return;
		}
		if (!base.enabled)
		{
			Debug.LogWarning("SPQIFKASjIYsJIx4J51p8fdf2w==", this);
			return;
		}
		if (callback496 != null && detectionEventHasListener)
		{
			Debug.LogWarning("v", this);
		}
		if (callback496 == null && !detectionEventHasListener)
		{
			Debug.LogWarning("auMOOqJC1tx9dw==", this);
			base.enabled = false;
			return;
		}
		callback168 = callback496;
		callback227 = callback495;
		flag438 = false;
		flag437 = false;
		if (arrayOfClass354_1 == null)
		{
			Method06807();
		}
		string text2061;
		if (flag569)
		{
			Method05592("   ");
		}
		else if (!Method06803(out text2061))
		{
			AppDomain.CurrentDomain.AssemblyLoad += Method06805;
		}
		else
		{
			Method05592(text2061);
		}
	}

	private void Method04067(UnityAction callback498, UnityAction<string> callback497)
	{
		if (flag437)
		{
			Debug.LogWarning("[ACTk] Injection Detector: already running!", this);
			return;
		}
		if (!base.enabled)
		{
			Debug.LogWarning("[ACTk] Injection Detector: disabled but StartDetection still called from somewhere (see stack trace for this message)!", this);
			return;
		}
		if (callback498 != null && detectionEventHasListener)
		{
			Debug.LogWarning("[ACTk] Injection Detector: has properly configured Detection Event in the inspector, but still get started with Action callback. Both Action and Detection Event will be called on detection. Are you sure you wish to do this?", this);
		}
		if (callback498 == null && !detectionEventHasListener)
		{
			Debug.LogWarning("[ACTk] Injection Detector: was started without any callbacks. Please configure Detection Event in the inspector, or pass the callback Action to the StartDetection method.", this);
			base.enabled = false;
			return;
		}
		callback168 = callback498;
		callback227 = callback497;
		flag438 = true;
		flag437 = true;
		if (arrayOfClass354_1 == null)
		{
			Method06807();
		}
		string text2062;
		if (flag569)
		{
			Method05592("signatures");
		}
		else if (!Method06803(out text2062))
		{
			AppDomain.CurrentDomain.AssemblyLoad += Method06809;
		}
		else
		{
			Method05592(text2062);
		}
	}

	private string Method06811(byte[] arrayOfbyteValue113)
	{
		string text = string.Empty;
		for (int i = 0; i < 8; i++)
		{
			text += arrayOfText22[arrayOfbyteValue113[i]];
		}
		return text;
	}

	protected override void Method04062()
	{
		flag437 = false;
		AppDomain.CurrentDomain.AssemblyLoad -= Method06809;
	}

	private void Method04064()
	{
		if (number875 < 2)
		{
			if (!flag435)
			{
				Method04065();
			}
		}
		else if (!flag435 && Method01031() != this)
		{
			Method04065();
		}
	}
}
