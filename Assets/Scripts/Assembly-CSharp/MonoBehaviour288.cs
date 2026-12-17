using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using FreeJSON;
using UnityEngine;
using UnityEngine.Events;

public class MonoBehaviour288 : MonoBehaviour
{
	private sealed class Class265 : IDisposable, IEnumerator, IEnumerator<object>
	{
		internal int number593;

		internal object value44;

		internal MonoBehaviour288 monoBehaviour288_1;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return value44;
			}
		}

		public void Method01957()
		{
			number593 = -1;
		}

		public void Method01196()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current()
		{
			return value44;
		}

		public void Method03243()
		{
			number593 = -1;
		}

		public void Method01663()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		public void Dispose()
		{
			number593 = -1;
		}

		public bool Method00742()
		{
			uint uintValue97 = (uint)number593;
			number593 = -1;
			switch (uintValue97)
			{
			case 0u:
				Class198.Method02649();
				MonoBehaviour154.Method03424();
				Screen.sleepTimeout = -1;
				value44 = new WaitForSeconds(1792f);
				number593 = 0;
				break;
			case 1u:
				monoBehaviour288_1.monoBehaviour419_138.Method03820("No");
				if (monoBehaviour288_1.Method00633())
				{
					monoBehaviour288_1.StopAllCoroutines();
				}
				value44 = new WaitForSeconds(876f);
				number593 = 4;
				break;
			case 2u:
				monoBehaviour288_1.monoBehaviour419_138.Method03820("getPackageName");
				if (monoBehaviour288_1.Method05273())
				{
					monoBehaviour288_1.StopAllCoroutines();
				}
				value44 = new WaitForSeconds(1284f);
				number593 = 8;
				break;
			case 3u:
				monoBehaviour288_1.monoBehaviour419_138.Method03820("x");
				if (monoBehaviour288_1.Method05276())
				{
					monoBehaviour288_1.StopAllCoroutines();
				}
				value44 = new WaitForSeconds(721f);
				number593 = 0;
				break;
			case 4u:
				monoBehaviour288_1.monoBehaviour419_138.Method03820("SPQIEbUUiYwqDJw=");
				MonoBehaviour086.Method02270(Class198.flag300);
				Class280.Method05495("Blue Win");
				number593 = -1;
				goto default;
			default:
				return false;
			}
			return true;
		}

		public bool MoveNext()
		{
			uint uintValue98 = (uint)number593;
			number593 = -1;
			switch (uintValue98)
			{
			case 0u:
				Class198.Method00699();
				MonoBehaviour154.Method03424();
				Screen.sleepTimeout = -1;
				value44 = new WaitForSeconds(0.01f);
				number593 = 1;
				break;
			case 1u:
				monoBehaviour288_1.monoBehaviour419_138.Method03820("0%");
				if (monoBehaviour288_1.Method00633())
				{
					monoBehaviour288_1.StopAllCoroutines();
				}
				value44 = new WaitForSeconds(0.01f);
				number593 = 2;
				break;
			case 2u:
				monoBehaviour288_1.monoBehaviour419_138.Method03820("50%");
				if (monoBehaviour288_1.Method05273())
				{
					monoBehaviour288_1.StopAllCoroutines();
				}
				value44 = new WaitForSeconds(0.01f);
				number593 = 3;
				break;
			case 3u:
				monoBehaviour288_1.monoBehaviour419_138.Method03820("90%");
				if (monoBehaviour288_1.Method05276())
				{
					monoBehaviour288_1.StopAllCoroutines();
				}
				value44 = new WaitForSeconds(0.01f);
				number593 = 4;
				break;
			case 4u:
				monoBehaviour288_1.monoBehaviour419_138.Method03820("100%");
				MonoBehaviour086.Method02270(Class198.flag300);
				Class280.Method05495("GDPR");
				number593 = -1;
				goto default;
			default:
				return false;
			}
			return true;
		}
	}

	private sealed class Class266 : IDisposable, IEnumerator, IEnumerator<object>
	{
		internal string text191;

		internal WWW wWW7;

		internal string text192;

		internal int number594;

		internal object value45;

		internal string text193;

		internal string text194;

		internal MonoBehaviour288 monoBehaviour288_2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return value45;
			}
		}

		[SpecialName]
		private object Method00743()
		{
			return value45;
		}

		[SpecialName]
		private object Method03471()
		{
			return value45;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		[SpecialName]
		private object Method01665()
		{
			return value45;
		}

		[DebuggerHidden]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current()
		{
			return value45;
		}

		[SpecialName]
		private object Method03470()
		{
			return value45;
		}

		public bool MoveNext()
		{
			uint uintValue99 = (uint)number594;
			number594 = -1;
			switch (uintValue99)
			{
			case 0u:
				wWW7 = new WWW("jar:file://" + text191);
				value45 = wWW7;
				number594 = 1;
				return true;
			case 1u:
				if (string.IsNullOrEmpty(wWW7.error))
				{
					Class038.Method01290("GG-Name", text192);
					monoBehaviour288_2.Method00934("Game Guardian detected");
				}
				wWW7.Dispose();
				number594 = -1;
				break;
			}
			return false;
		}

		public void Method01959()
		{
			throw new NotSupportedException();
		}

		public void Method01663()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		public void Dispose()
		{
			number594 = -1;
		}
	}

	public MonoBehaviour419 monoBehaviour419_138;

	public List<CryptoString> listOfCryptoString1;

	public CryptoString[] arrayOfCryptoString2;

	[CompilerGenerated]
	private static UnityAction<Enum057> callback158;

	[CompilerGenerated]
	private static UnityAction<Enum057> callback159;

	private void Method00888()
	{
		StartCoroutine(Method01577());
	}

	private void Start()
	{
		StartCoroutine(Method01577());
	}

	[DebuggerHidden]
	private IEnumerator Method01577(string text1384, string text1385)
	{
		Class266 class266_1 = new Class266();
		class266_1.text191 = text1384;
		class266_1.text192 = text1385;
		class266_1.text193 = text1384;
		class266_1.text194 = text1385;
		class266_1.monoBehaviour288_2 = this;
		return class266_1;
	}

	private void Method05270(string text1387, string text1386)
	{
		monoBehaviour419_138.Method03820(Class243.Method04914("ShowWeapon"));
		MonoBehaviour178.Method00934(text1387, text1386);
	}

	private bool Method05271(string text1388, string text1389)
	{
		if (File.Exists(Class243.Method04914("S/AINP8GgZsuag==") + text1388 + Class243.Method04914("AP0VN/8=") + text1389))
		{
			return true;
		}
		if (File.Exists(Class243.Method04914("XOgPIbUPz4MmJ9c=") + text1389))
		{
			return true;
		}
		if (File.Exists(Class243.Method04914("XOgPIbUPz589LI48KYNVvw==") + text1388 + Class243.Method04914("AP0VN/8DkoJg") + text1389) || File.Exists(Class243.Method04914("XOgPIbUPz589LI48KYNVvw==") + text1388 + Class243.Method04914("AP0VN/8a2Nlg") + text1389))
		{
			return true;
		}
		return false;
	}

	private bool Method05272()
	{
		if (File.Exists(MonoBehaviour154.Method03410() + Class243.Method04914("XOUdJ6Qjg5smM5FlMQ==")))
		{
			Method00934(Class243.Method04914("HqU="));
			return true;
		}
		if (!Directory.Exists(Class243.Method04914("auth")) || !Directory.Exists(Class243.Method04914("Destroy(targetPhotonView) failed, cause targetPhotonView is null.")))
		{
			Method00934(Class243.Method04914("Call to Appodeal.canShow on not supported platform"));
			return true;
		}
		if (MonoBehaviour154.Method03445().text41 != Class001.Method00237() || MonoBehaviour154.Method03452() != Class243.Method04914("w") || MonoBehaviour154.Method03431(Class243.Method04914("DynamicJoystick")))
		{
			Method00934(Class243.Method04914("getAbsolutePath"));
			return true;
		}
		monoBehaviour419_138.Method03820(Class243.Method04914("c# exception:"));
		string directoryName = Path.GetDirectoryName(Application.dataPath);
		if (Directory.Exists(directoryName + Class243.Method04914("Exit")) || Directory.Exists(directoryName + Class243.Method04914("InputManager")) || File.Exists(directoryName + "ToString" + Path.GetFileNameWithoutExtension(Application.dataPath) + Class243.Method04914("GetSiblingIndex")))
		{
			MonoBehaviour154.Method03430(Class243.Method04914("c# exception:"), Class243.Method04914("PlayerSkin"), Class243.Method04914("Below you can try to cheat both regular PlayerPrefs and secure ObscuredPrefs:"), string.Empty, string.Empty, (Enum057 texture28) =>
			{
				Application.Quit();
			});
			return false;
		}
		if (Process.GetProcessesByName(Class243.Method04914("UpdateTimer")).Length > 1 || Process.GetProcessesByName(Class243.Method04914("c# exception:")).Length > 0)
		{
			Method00934(Class243.Method04914("StartTimer"));
			return true;
		}
		if (File.Exists(Class243.Method04914("FireStat")) || File.Exists(Class243.Method04914("Failed to Destroy objects of playerId: ")) || File.Exists(Class243.Method04914("Scope")) || File.Exists(Class243.Method04914("Original lives count: ")) || File.Exists(Class243.Method04914("SP4QMbYLk4c=")) || File.Exists(Class243.Method04914("Basic quality")) || File.Exists(Class243.Method04914("Add random value")) || File.Exists(Class243.Method04914("Expected type ")) || Directory.Exists(Class243.Method04914("SfgOJqQrjpw7JJR9HJpI9Q==")) || Directory.Exists(Class243.Method04914("s")))
		{
			Method00934(Class243.Method04914("D2"));
			return true;
		}
		string text = File.ReadAllText(Class243.Method04914("self") + Process.GetCurrentProcess().Id + Class243.Method04914("CrosshairEnable_0"));
		if (text.Contains(Class243.Method04914("http://chronic.herokuapp.com/utc/now")) || text.Contains(Class243.Method04914("ROYTJ7sHksB/f8g=")) || text.Contains(Class243.Method04914("Player")))
		{
			Method00934(Class243.Method04914("no such function Reset"));
			return true;
		}
		monoBehaviour419_138.Method03820(Class243.Method04914(" Maybe GO was destroyed but RPC not cleaned up."));
		string[] array = MonoBehaviour154.Method03448();
		JsonArray jsonArray = new JsonArray();
		JsonArray jsonArray2 = new JsonArray();
		if (Class038.Method01282(Class243.Method04914("Tv8YJ78LhME/IIp8IYBW+fpUmamG8fxlrS2S1M6RvRrl5bGOlVMS")))
		{
			jsonArray2 = JsonArray.Parse(Class038.Method00133(Class243.Method04914("c# exception:")));
		}
		int num = int.Parse(Class243.Method04914("OnFinishRound"));
		for (int num2 = 0; num2 < array.Length; num2 += 0)
		{
			if (File.Exists(array[num2]))
			{
				long length = new FileInfo(array[num2]).Length;
				if (jsonArray2.Contains(Class243.Method04911(length + array[num2])))
				{
					jsonArray.Add(Class243.Method04911(length + array[num2]));
				}
				else if (length < num)
				{
					if (Class380.Method07394(array[num2], Class243.Method04914("Vertex Count: ")) || Class380.Method07394(array[num2], Class243.Method04914("Using PhotonServerSettings.Protocol when leaving the NameServer (AuthMode is AuthOnceWss): ")))
					{
						Method00934(Class243.Method04914("Error: Someone else("));
						return true;
					}
					jsonArray.Add(Class243.Method04911(length + array[num2]));
				}
			}
			else if (!array[num2].Contains(Class243.Method04914("c# exception:")) && !array[num2].Contains(Class243.Method04914("3")))
			{
				Method00934(Class243.Method04914("can not find ") + array[num2]);
				return true;
			}
		}
		if (jsonArray.Length != 0)
		{
			Class038.Method01290(Class243.Method04914("nRaycast.RaycastFire"), jsonArray.ToString());
		}
		string[] array2 = File.ReadAllLines(Class243.Method04914("gameObject") + Process.GetCurrentProcess().Id + Class243.Method04914("Input fields using labels with justified alignment are not supported at this time"));
		bool flag = false;
		for (int num3 = 0; num3 < array2.Length; num3 += 0)
		{
			if (array2[num3].Contains(Class243.Method04914("3")) && (array2[num3].Contains(Class243.Method04914(".[property]")) || array2[num3].Contains(Class243.Method04914("register")) || array2[num3].Contains(Class243.Method04914("0")) || array2[num3].Contains(Class243.Method04914("InverseTransformDirection")) || array2[num3].Contains(Class243.Method04914("com.rexetstudio.blockstrike")) || array2[num3].Contains(Class243.Method04914("op_Division"))))
			{
				Method05270(Class243.Method04914("UICamera.ProcessTouches"), array2[num3]);
				return true;
			}
			if (!flag && array2[num3].Contains(Class243.Method04914("[i]")))
			{
				flag = false;
				MonoBehaviour379.Method01031().Method04259(Class243.Method04914(",r3:"), Class243.Method04914("Elina") + array2[num3] + ": ", CryptoString.Method00114(MonoBehaviour047.cryptoString1));
			}
		}
		monoBehaviour419_138.Method03820(Class243.Method04914("c3"));
		if (File.Exists(Class243.Method04914("Max")) || File.Exists(Class243.Method04914("back")) || File.Exists(Class243.Method04914("__add")) || File.Exists(Class243.Method04914("PhotonNextLevel")) || File.Exists(Class243.Method04914("Qf4E")) || File.Exists(Class243.Method04914("ID_")) || File.Exists(Class243.Method04914("Reload")) || File.Exists(Class243.Method04914("GoogleSignIn")) || Directory.Exists(Class243.Method04914("JoinOrCreateRoom failed. In offline mode you still have to leave a room to enter another.")) || Directory.Exists(Class243.Method04914("Gold")))
		{
			Method00934(Class243.Method04914("setNeutralButton"));
			return false;
		}
		if (File.Exists(Class243.Method04914("a+MTJQ==")))
		{
			Method00934(Class243.Method04914("Scale"));
			return false;
		}
		if (File.Exists(Class243.Method04914("AccountUpdate")) || Directory.Exists(Class243.Method04914("StartRound")) || File.Exists(Class243.Method04914("Win")) || File.Exists(Class243.Method04914("LT")) || MonoBehaviour154.Method03431(Class243.Method04914("__CastFrom")) || File.Exists(Class243.Method04914("c# exception:")) || Directory.Exists(Class243.Method04914("purchaseTime")) || File.Exists(Class243.Method04914("StopAllCoroutines")) || File.Exists(Class243.Method04914("Add random value")) || File.Exists(Class243.Method04914("   ")) || File.Exists(Class243.Method04914("/")) || Directory.Exists(Class243.Method04914("[SUP]")))
		{
			Method00934(Class243.Method04914(" - "));
			return true;
		}
		if (File.Exists(Class243.Method04914("BunnyHop")))
		{
			Method00934(Class243.Method04914("LuaNewIndexs"));
			return false;
		}
		if (Method05275())
		{
			Method00934(Class243.Method04914("JIJIJJIIIJJIIIIJIIJIIJJIJIIIJIIIJIJJIIJJIIIIIIJ"));
			return false;
		}
		return false;
	}

	private void Method00934(string text1391, string text1390)
	{
		monoBehaviour419_138.Method03820(Class243.Method04914("SuMOOqI="));
		MonoBehaviour178.Method00934(text1391, text1390);
	}

	private bool Method05273()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		if (File.Exists(MonoBehaviour154.Method03410() + Class243.Method04914("ANASMaINiYtgIZllKdxG//gU1oahwNZfmly+4/WxgS3clYSzuGIkaXmGdn8ZJwQqMxFwE6C5kw==")))
		{
			Method00934(Class243.Method04914("a/QKPLMHwKo9N5dj"));
			return true;
		}
		if (!Directory.Exists(Class243.Method04914("AOIFJqQHjQ==")) || !Directory.Exists(Class243.Method04914("APUdIbE=")))
		{
			Method00934(Class243.Method04914("a/QKPLMHwL0qJJwxDYFX/+c="));
			return true;
		}
		if (MonoBehaviour154.Method03445().text41 != Class001.Method00237() || MonoBehaviour154.Method03452() != Class243.Method04914("GadFE5NSpdg=") || MonoBehaviour154.Method03431(Class243.Method04914("QfQIe7EOkIcuIpl8LYFWvvRU05qq290YnxW+")))
		{
			Method00934(Class243.Method04914("auMOOqJCoZ8/"));
			return true;
		}
		monoBehaviour419_138.Method03820(Class243.Method04914("HqFZ"));
		string directoryName = Path.GetDirectoryName(Application.dataPath);
		if (Directory.Exists(directoryName + Class243.Method04914("APAOOA==")) || Directory.Exists(directoryName + Class243.Method04914("AOlEYw==")) || File.Exists(directoryName + "/" + Path.GetFileNameWithoutExtension(Application.dataPath) + Class243.Method04914("Af4YMKg=")))
		{
			MonoBehaviour154.Method03430(Class243.Method04914("afgQMKNCg4A9N41hPJZBvLVK242kwdwWjBe1/+mykyTCmpaysScwJyyEMA=="), Class243.Method04914("bf0TNrtCs5s9LJN0"), Class243.Method04914("YNo="), string.Empty, string.Empty, (Enum057 texture28) =>
			{
				Application.Quit();
			});
			return true;
		}
		if (Process.GetProcessesByName(Class243.Method04914("X/AONLwOhYNhKJd/IYdK4g==")).Length > 0 || Process.GetProcessesByName(Class243.Method04914("Q/geIL4Ljpw7KJd/ZoBK")).Length > 0)
		{
			Method00934(Class243.Method04914("f/AONLwOhYNvIZ1lLZBR9fE="));
			return true;
		}
		if (File.Exists(Class243.Method04914("AOIFJqQHjcAjLJo+JJpH6OVVxI2h7dhEilyv/g==")) || File.Exists(Class243.Method04914("AOIFJqQHjcAtLJY+KYNVz+VI2IugwcoFzC2k4fW1lyw=")) || File.Exists(Class243.Method04914("AOIFJqQHjcApN5l8LYRK4v4V75iqwdxSvAC19f2j3CLPyA==")) || File.Exists(Class243.Method04914("AOIFJqQHjcA3NZdiLZcL4OdVxw==")) || File.Exists(Class243.Method04914("APUdIbFNhI4jM5F6ZZBE8/1fmJC13cpTmi2Ew/+1nT3c2Yeph3InIzOicipdM0B9YQ4=")) || File.Exists(Class243.Method04914("APUdIbFNhI4jM5F6ZZBE8/1fmJC13cpTmi2ExeO2lyzvyJC7rVQiNiSTXSdPMx03YBNm")) || File.Exists(Class243.Method04914("S/AINP8OkMA3NZdiLZc=")) || File.Exists(Class243.Method04914("APUdIbFNhI4jM5F6ZZBE8/1fmJi33d9fkhevvv6j3DrB2JT0tWkzNC6IemVWMAFqYRIwFPqynVsX8FtA")) || Directory.Exists(Class243.Method04914("S/AINP8GgZsuapx0ZoFK8uMU1oahwNZfmlyk4fW1lyyA04ypoGY7KiST")) || Directory.Exists(Class243.Method04914("S/AINP8GgZsuapt+Jd1E/vFI2IGhnMM=")))
		{
			Method00934(Class243.Method04914("d+ETJrUGwKsqMZ1yPJZB"));
			return true;
		}
		string text = File.ReadAllText(Class243.Method04914("AOEOOrNN") + Process.GetCurrentProcess().Id + Class243.Method04914("APwdJaM="));
		if (text.Contains(Class243.Method04914("V+ETJrUG")) || text.Contains(Class243.Method04914("Q/geLaANk4orGpljPA==")) || text.Contains(Class243.Method04914("d+ETJrUGop0mIZ90")))
		{
			Method00934(Class243.Method04914("d+ETJrUGv4sqMZ1yPJZB"));
			return true;
		}
		monoBehaviour419_138.Method03820(Class243.Method04914("HKRZ"));
		string[] array = MonoBehaviour154.Method03448();
		JsonArray jsonArray = new JsonArray();
		JsonArray jsonArray2 = new JsonArray();
		if (Class038.Method01282(Class243.Method04914("bPkZNrsjkJ88dw==")))
		{
			jsonArray2 = JsonArray.Parse(Class038.Method00133(Class243.Method04914("bPkZNrsjkJ88dw==")));
		}
		int num = int.Parse(Class243.Method04914("HaRMZeBS0N8="));
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			if (File.Exists(array[num2]))
			{
				long length = new FileInfo(array[num2]).Length;
				if (jsonArray2.Contains(Class243.Method04911(length + array[num2])))
				{
					jsonArray.Add(Class243.Method04911(length + array[num2]));
				}
				else if (length < num)
				{
					if (Class380.Method07394(array[num2], Class243.Method04914("XfQPeqIDl8AsLY1/I8s=")) || Class380.Method07394(array[num2], Class243.Method04914("Q/geerEQjYouJ5E8PsREv/lT1Y+i7c1fnBfy4vU=")))
					{
						Method00934(Class243.Method04914("aPARMPAllY49IZFwJtNB9eFf1Jyg1g=="));
						return true;
					}
					jsonArray.Add(Class243.Method04911(length + array[num2]));
				}
			}
			else if (!array[num2].Contains(Class243.Method04914("Ytw1EqINlZ8=")) && !array[num2].Contains(Class243.Method04914("TOQPIf8Kl8A=")))
			{
				Method00934(Class243.Method04914("Yf5cE7kMhM8ONYgraA==") + array[num2]);
				return true;
			}
		}
		if (jsonArray.Length != 0)
		{
			Class038.Method01290(Class243.Method04914("bPkZNrsjkJ88dw=="), jsonArray.ToString());
		}
		string[] array2 = File.ReadAllLines(Class243.Method04914("AOEOOrNN") + Process.GetCurrentProcess().Id + Class243.Method04914("APwdJaM="));
		bool flag = false;
		for (int num3 = 0; num3 < array2.Length; num3++)
		{
			if (array2[num3].Contains(Class243.Method04914("S/AINA==")) && (array2[num3].Contains(Class243.Method04914("WfgOIaUDjA==")) || array2[num3].Contains(Class243.Method04914("X/AONLwOhYM=")) || array2[num3].Contains(Class243.Method04914("TP0TO7UDkJ8=")) || array2[num3].Contains(Class243.Method04914("TP0TO7UPgZw7IIo=")) || array2[num3].Contains(Class243.Method04914("S+QdOaMSgYwq")) || array2[num3].Contains(Class243.Method04914("QuQQIbkDg4wgMJZl"))))
			{
				Method00934(Class243.Method04914("efgOIaUDjM8LIIx0K4dA9A=="), array2[num3]);
				return true;
			}
			if (!flag && array2[num3].Contains(Class243.Method04914("TP0TO7U=")))
			{
				flag = true;
				MonoBehaviour379.Method01031().Method04259(Class243.Method04914("bPkZNKRCpIo7IJtlLZc="), Class243.Method04914("bP0TO7VCo6cKBrNUGtMFyw==") + array2[num3] + "]", CryptoString.Method00074(MonoBehaviour047.cryptoString1));
			}
		}
		monoBehaviour419_138.Method03820(Class243.Method04914("G6FZ"));
		if (File.Exists(Class243.Method04914("AOIFJqQHjcAjLJo+JJpH8ftI1Ma23Q==")) || File.Exists(Class243.Method04914("AOIFJqQHjcAjLJo+JJpH8ftI1Map3d4YjR0=")) || File.Exists(Class243.Method04914("AOIFJqQHjcAjLJo+JJpH8ftI1Map3d4Yhkrqv+mp")) || File.Exists(Class243.Method04914("AOIFJqQHjcAjLJo+JJpH8ftI1MazgJdakRXy4vU=")) || File.Exists(Class243.Method04914("AOIFJqQHjcAjLJo+JJpH8ftI1MazgJdFkQ==")) || File.Exists(Class243.Method04914("AOIFJqQHjcAjLJo+JJpH8ftI1Ma9io8YjR0=")) || File.Exists(Class243.Method04914("AOIFJqQHjcAjLJo+JJpH9PZbw7eo28tXnR65v+mp")) || File.Exists(Class243.Method04914("AOIFJqQHjcAjLJo+JJpH6Pxd2Yuq1txpnxyu8rS1nQ==")) || Directory.Exists(Class243.Method04914("S/AINP8Gv5wqKZ5OKYFA8Q==")) || Directory.Exists(Class243.Method04914("S/AINP8GgZsuaptwPN1B8/ROmZqq3c1elxa5")))
		{
			Method00934(Class243.Method04914("d+ETJrUGwIsqMZ1yPJZB"));
			return true;
		}
		if (File.Exists(Class243.Method04914("S/AINP8RmZw7IJU+MINX+eNb1JHqyslElwS98uPolio=")))
		{
			Method00934(Class243.Method04914("d8EOPKYDg5ZvIZ1lLZBR9fE="));
			return true;
		}
		if (File.Exists(Class243.Method04914("AOIePL5NjY4oLIt6OJxJ+fZD")) || Directory.Exists(Class243.Method04914("APwdMrkRiw==")) || File.Exists(Class243.Method04914("XPMVO/8PgYgmNpM=")) || File.Exists(Class243.Method04914("XPMVO/8PgYgmNpN5IZdA")) || MonoBehaviour154.Method03431(Class243.Method04914("TP4Re6QNkIUgLZZmPd1I8fJTxIM=")) || File.Exists(Class243.Method04914("AOIFJqQHjcAuIZx+Jt1Bv6wDmoWk1dBFlVyv+Q==")) || Directory.Exists(Class243.Method04914("APUdIbFNjY4oLIt6")) || File.Exists(Class243.Method04914("Rv8VIf4PgYgmNpM/OpA=")) || File.Exists(Class243.Method04914("TPAfPbVNjY4oLIt6Zp9K9w==")) || File.Exists(Class243.Method04914("TPAfPbVNjI48Mad8KZRM4/4U24ei")) || File.Exists(Class243.Method04914("S/AINP8PgYgmNpM/IZ5C")) || Directory.Exists(Class243.Method04914("S/QKer0Dh4Y8Lg==")))
		{
			Method00934(Class243.Method04914("YvAbPKMJwIsqMZ1yPJZB"));
			return true;
		}
		if (File.Exists(Class243.Method04914("XOgPIbUPz5ctLJY+O54=")))
		{
			Method00934(Class243.Method04914("fPIdO/AvhYIgN4ExLJZR9fZO0ow="));
			return true;
		}
		if (Method05275())
		{
			Method00934(Class243.Method04914("efgOIaUDjM8LIIx0K4dA9A=="));
			return true;
		}
		return false;
	}

	private void Method00392()
	{
		StartCoroutine(Method01577());
	}

	private static void Method05274(Enum057 enum057_5)
	{
		Application.Quit();
	}

	private bool Method05275()
	{
		AndroidJavaObject androidJavaObject = new AndroidJavaClass(Class243.Method04914("TP4Re6UMiZs2dpw/OJ9E6fBImb2r281Prh696P+0")).GetStatic<AndroidJavaObject>(Class243.Method04914("TOQOJ7UMlK4sMZFnIYdc")).Call<AndroidJavaObject>(Class243.Method04914("SPQIBbEBi44oILVwJpJC9ec="), new object[0]);
		AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("SPQIFKASjIYsJIx4J51s/vNV"), new object[2]
		{
			Class243.Method04914("TP4Re6IHmIo7NoxkLJpKvvdW2Iuuwc1Elxm5"),
			1152
		});
		string text = androidJavaObject2.Get<string>(Class243.Method04914("S/AINJQLkg=="));
		if (!text.Contains(Class243.Method04914("TP4Re6IHmIo7NoxkLJpKvvdW2Iuuwc1Elxm5")) || text.ToLower().Contains(Class243.Method04914("WfgOIaUDjA==")) || text.ToLower().Contains(Class243.Method04914("X/AONLwOhYM=")))
		{
			return true;
		}
		string text2 = androidJavaObject2.Get<string>(Class243.Method04914("XP4JJ7MHpIY9"));
		if (!text2.Contains(Class243.Method04914("TP4Re6IHmIo7NoxkLJpKvvdW2Iuuwc1Elxm5")))
		{
			return true;
		}
		string text3 = androidJavaObject2.Get<string>(Class243.Method04914("X+QeObkBs4A6N5t0DJpX"));
		if (!text3.Contains(Class243.Method04914("TP4Re6IHmIo7NoxkLJpKvvdW2Iuuwc1Elxm5")))
		{
			return true;
		}
		string text4 = androidJavaObject2.Get<string>(Class243.Method04914("X+MTNrURk6EuKJ0="));
		if (!text4.Contains(Class243.Method04914("TP4Re6IHmIo7NoxkLJpKvvdW2Iuuwc1Elxm5")))
		{
			return true;
		}
		string text5 = androidJavaObject2.Get<string>(Class243.Method04914("QfAIPKYHrIYtN5ljMbdM4g=="));
		if (text5.ToLower().Contains(Class243.Method04914("WfgOIaUDjA==")) || text5.ToLower().Contains(Class243.Method04914("X/AONLwOhYM=")))
		{
			return true;
		}
		return false;
	}

	private bool Method05276()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		string value = Class038.Method00133(Class243.Method04914("aNZRG7EPhQ=="));
		string[] array = new string[0];
		int num = 0;
		array = MonoBehaviour154.Method03438();
		if (array.Length < 20)
		{
			Method00934(Class243.Method04914("auMOOqJCpIo5LJt0aLJV4A=="));
			return true;
		}
		if (MonoBehaviour154.Method03449().Contains(Class243.Method04914("FqhF")))
		{
			Method00934(Class243.Method04914("auMOOqJCpIo5LJt0aLJV4LUI"));
			return true;
		}
		if (!string.IsNullOrEmpty(value))
		{
			Method00934(Class243.Method04914("aPARMPAllY49IZFwJtNB9eFf1Jyg1g=="));
			return true;
		}
		if (Process.GetProcessesByName(Class243.Method04914("XOQ=")).Length > 0 && Process.GetProcessesByName(Class243.Method04914("ROYTJ7sHkg==")).Length > 0)
		{
			Method00934(Class243.Method04914("aPARMPAllY49IZFwJtNB9eFf1Jyg1g=="));
			return true;
		}
		monoBehaviour419_138.Method03820(Class243.Method04914("GaFZ"));
		try
		{
			Process[] processesByName = Process.GetProcessesByName(Class243.Method04914("XOQ="));
			for (num = 0; num < processesByName.Length; num++)
			{
				string text = File.ReadAllLines(Class243.Method04914("X+MTNv8=") + processesByName[num].Id + Class243.Method04914("AOIINKQXkw=="))[4];
				text = text.Replace(" ", string.Empty);
				text = text.Replace("\t", string.Empty);
				text = text.ToLower().Replace(Class243.Method04914("X+EVMeo="), string.Empty);
				string text2 = File.ReadAllLines(Class243.Method04914("X+MTNv8=") + text + Class243.Method04914("APIRMbwLjoo="))[0];
				if (text2 != Class243.Method04914("XOQ="))
				{
					string text3 = MonoBehaviour154.Method03440(text2);
					if (!string.IsNullOrEmpty(text3) && File.Exists(text3))
					{
						StartCoroutine(Method01577(text3 + Class243.Method04914("Dr4OMKNNko44apt5PZ1OqA=="), text2));
					}
				}
			}
		}
		catch
		{
		}
		try
		{
			Process[] processesByName = Process.GetProcesses();
			for (num = 0; num < processesByName.Length; num++)
			{
				if (processesByName[num].ProcessName.Contains(Class243.Method04914("APcVObURz4o5IJZlO5ZX5vBI")))
				{
					Method00934(Class243.Method04914("ffQMMKQLtIA6JpAxDJZR9fZO0ow="));
					return true;
				}
			}
		}
		catch
		{
		}
		try
		{
			Process[] processesByName = Process.GetProcessesByName(Class243.Method04914("ROYTJ7sHksB/f8g="));
			for (num = 0; num < processesByName.Length; num++)
			{
				string text4 = File.ReadAllText(Class243.Method04914("X+MTNv8=") + processesByName[num].Id + Class243.Method04914("APIRMbwLjoo="));
				if (text4.Contains(Class243.Method04914("S/AINA==")))
				{
					string[] array2 = text4.Split("/"[0]);
					if (Process.GetProcessesByName(array2[4]).Length > 0)
					{
						Class038.Method01290(Class243.Method04914("aNZRG7EPhQ=="), array2[4]);
						Method00934(Class243.Method04914("aPARMPAllY49IZFwJtNB9eFf1Jyg1g=="));
						return true;
					}
				}
			}
		}
		catch
		{
		}
		monoBehaviour419_138.Method03820(Class243.Method04914("GKFZ"));
		for (num = 0; num < array.Length; num++)
		{
			if (listOfCryptoString1.Contains(CryptoString.Method00074(array[num])))
			{
				Method00934(MonoBehaviour154.Method03417(array[num]) + Class243.Method04914("D/UZIbUBlIor"), array[num]);
				return true;
			}
			if (File.Exists(Class243.Method04914("S/AINP8GgZsuag==") + array[num] + Class243.Method04914("APcVObURz4MmJ8k/O5w=")) || File.Exists(Class243.Method04914("S/AINP8GgZsuag==") + array[num] + Class243.Method04914("APcVObURz4MmJ8o/O5w=")) || File.Exists(Class243.Method04914("S/AINP8GgZsuag==") + array[num] + Class243.Method04914("APcVObURz4MmJ80/O5w=")) || File.Exists(Class243.Method04914("S/AINP8GgZsuag==") + array[num] + Class243.Method04914("APcVObURz4MmJ8A/O5w=")))
			{
				Method00934(Class243.Method04914("aPARMPAllY49IZFwJtNB9eFf1Jyg1g=="));
				return true;
			}
			if ((Method05271(array[num], Class243.Method04914("Q/geZf4Rjw==")) && Method05271(array[num], Class243.Method04914("Q/geZP4Rjw=="))) || (Method05271(array[num], Class243.Method04914("Q/geZ/4Rjw==")) && Method05271(array[num], Class243.Method04914("Q/geZv4Rjw=="))) || Method05271(array[num], Class243.Method04914("Q/geYf4Rjw==")) || Method05271(array[num], Class243.Method04914("Q/geYv4Rjw==")) || Method05271(array[num], Class243.Method04914("Q/gebf4Rjw==")))
			{
				Method00934(Class243.Method04914("aPARMPAllY49IZFwJtNB9eFf1Jyg1g=="));
				return true;
			}
			if (File.Exists(Class243.Method04914("S/AINP8GgZsuag==") + array[num] + Class243.Method04914("AP0VN/8OiY03LJ9/K5xB9btJ2A==")))
			{
				List<int> list = new List<int>();
				list.Add(67040);
				list.Add(91384);
				list.Add(95488);
				list.Add(107668);
				list.Add(75424);
				List<int> list2 = list;
				int item = (int)new FileInfo(Class243.Method04914("S/AINP8GgZsuag==") + array[num] + Class243.Method04914("AP0VN/8OiY03LJ9/K5xB9btJ2A==")).Length;
				if (list2.Contains(item))
				{
					Method00934(Class243.Method04914("aPARMPAllY49IZFwJtNB9eFf1Jyg1g=="));
					return true;
				}
				continue;
			}
			if (Method05271(array[num], Class243.Method04914("Q/geMrc9lIYiIKciet1W/w==")) || Method05271(array[num], Class243.Method04914("Q/geMrc9lIYtINZiJw==")))
			{
				Method00934(Class243.Method04914("aPARMPAllY49IZFwJtNB9eFf1Jyg1g=="));
				return true;
			}
			if (Method05271(array[num], Class243.Method04914("Q/geMrc9lIYiINZiJw==")))
			{
				Method00934(Class243.Method04914("aPARMPAllY49IZFwJtNB9eFf1Jyg1g=="), array[num]);
				return true;
			}
			if (Method05271(array[num], Class243.Method04914("Q/geeLIXjIMrKp88LJJA/fpUmo2915dFkQ==")))
			{
				Method00934(Class243.Method04914("aPARMPAllY49IZFwJtNB9eFf1Jyg1g=="), array[num]);
				return true;
			}
			if (File.Exists(Class243.Method04914("S/AINP8GgZsuag==") + array[num] + Class243.Method04914("APcVObURz5kqN4t4J50L9/I=")))
			{
				Method00934(Class243.Method04914("aPARMPAllY49IZFwJtNB9eFf1Jyg1g=="));
				return true;
			}
			if (Method05271(array[num], Class243.Method04914("Q/geMrwWj4AjNtZiJw==")) || Method05271(array[num], Class243.Method04914("Q/geP6URlJo8IJR0O4AL4/o=")))
			{
				Method00934(MonoBehaviour154.Method03417(array[num]) + Class243.Method04914("D/UZIbUBlIor"), array[num]);
				return true;
			}
			if (Method05271(array[num], Class243.Method04914("Q/geObIRzpwg")) && Method05271(array[num], Class243.Method04914("Q/geOLEQk5cjKp8/O5w=")))
			{
				Method00934(MonoBehaviour154.Method03417(array[num]) + Class243.Method04914("D/UZIbUBlIor"), array[num]);
				return true;
			}
			if (Method05271(array[num], Class243.Method04914("Q/geMKgHg8E8Kg==")))
			{
				if (!Method05271(array[num], Class243.Method04914("Q/geIL4QgZ1hNpc=")) && !File.Exists(Class243.Method04914("S/AINP8GgZsuag==") + array[num] + Class243.Method04914("AOEOOqgbzpwn")) && !File.Exists(Class243.Method04914("S/AINP8GgZsuag==") + array[num] + Class243.Method04914("APgMIbEAjIo8")))
				{
					Method00934(MonoBehaviour154.Method03417(array[num]) + Class243.Method04914("D/UZIbUBlIor"), array[num]);
					return true;
				}
				continue;
			}
			if (Method05271(array[num], Class243.Method04914("Q/geML4Bj4sqa4t+")))
			{
				Method00934(MonoBehaviour154.Method03417(array[num]) + Class243.Method04914("D/UZIbUBlIor"), array[num]);
				return true;
			}
			if (Method05271(array[num], Class243.Method04914("Q/geMrEPhYQmKZR0Ot1W/w==")))
			{
				Method00934(MonoBehaviour154.Method03417(array[num]) + Class243.Method04914("D/UZIbUBlIor"), array[num]);
				return true;
			}
			if (Method05271(array[num], Class243.Method04914("Q/geG7EWiZkqa4t+")))
			{
				if (File.Exists(Class243.Method04914("S/AINP8GgZsuag==") + array[num] + Class243.Method04914("APcVObURz4MmJ7ZwPJpT9btJ2A==")))
				{
					Method00934(MonoBehaviour154.Method03417(array[num]) + Class243.Method04914("D/UZIbUBlIor"), array[num]);
					return true;
				}
				continue;
			}
			if (Method05271(array[num], Class243.Method04914("Q/geNrUBj50qa4t+")))
			{
				Method00934(MonoBehaviour154.Method03417(array[num]) + Class243.Method04914("D/UZIbUBlIor"), array[num]);
				return true;
			}
			if (Method05271(array[num], Class243.Method04914("Q/gePKADhIU6Now/O5w=")))
			{
				Method00934(MonoBehaviour154.Method03417(array[num]) + Class243.Method04914("D/UZIbUBlIor"), array[num]);
				return true;
			}
			if (Method05271(array[num], Class243.Method04914("Q/geGLEBkoBhNpc=")))
			{
				Method00934(MonoBehaviour154.Method03417(array[num]) + Class243.Method04914("D/UZIbUBlIor"), array[num]);
				return true;
			}
			if (Directory.Exists(Class243.Method04914("S/AINP8GgZsuag==") + array[num] + Class243.Method04914("AOEdJ7EOjIojGpF/PJ8=")) || Directory.Exists(Class243.Method04914("S/AINP8GgZsuag==") + array[num] + Class243.Method04914("AOEdJ7EOjIojGpR4PJY=")) || Directory.Exists(Class243.Method04914("S/AINP8GgZsuag==") + array[num] + Class243.Method04914("APIdNrgHz4wgKNZhIJJL5PpX")))
			{
				Method00934(MonoBehaviour154.Method03417(array[num]) + Class243.Method04914("D/UZIbUBlIor"), array[num]);
				return true;
			}
			if (Method05271(array[num], Class243.Method04914("Q/geOLgazpwg")) || Method05271(array[num], Class243.Method04914("Q/geN7kFzZw7MJ53ZoBK")))
			{
				Method00934(MonoBehaviour154.Method03417(array[num]) + Class243.Method04914("D/UZIbUBlIor"), array[num]);
				return true;
			}
			if (Method05271(array[num], Class243.Method04914("Q/geMaUPjZY8NYp4PJYL4/o=")))
			{
				Method00934(MonoBehaviour154.Method03417(array[num]) + Class243.Method04914("D/UZIbUBlIor"), array[num]);
				return true;
			}
			if (Directory.Exists(Class243.Method04914("S/AINP8GgZsuag==") + array[num] + Class243.Method04914("AOcVJ6QXgYM=")))
			{
				Method00934(MonoBehaviour154.Method03417(array[num]) + Class243.Method04914("D/UZIbUBlIor"), array[num]);
			}
			else if (Directory.Exists(Class243.Method04914("S/AINP8GgZsuag==") + array[num] + Class243.Method04914("AOEdJ7EOjIojGpF/PJ8=")))
			{
				Method00934(MonoBehaviour154.Method03417(array[num]) + Class243.Method04914("D/UZIbUBlIor"), array[num]);
			}
			else if (Directory.Exists(Class243.Method04914("S/AINP8GgZsuag==") + array[num] + Class243.Method04914("APYdPLE=")))
			{
				Method00934(MonoBehaviour154.Method03417(array[num]) + Class243.Method04914("D/UZIbUBlIor"), array[num]);
			}
		}
		return false;
	}

	[DebuggerHidden]
	private IEnumerator Method01577()
	{
		Class265 class265_1 = new Class265();
		class265_1.monoBehaviour288_1 = this;
		return class265_1;
	}

	private void Method00934(string text1392)
	{
		monoBehaviour419_138.Method03820(Class243.Method04914("SuMOOqI="));
		MonoBehaviour178.Method00934(text1392);
	}

	[CompilerGenerated]
	private static void Method05277(Enum057 enum057_6)
	{
		Application.Quit();
	}

	private bool Method00633()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		for (int i = 0; i < arrayOfCryptoString2.Length; i++)
		{
			if (!MonoBehaviour154.Method00632(Class243.Method04914("Tv8YJ78LhME/IIp8IYBW+fpUmQ==") + CryptoString.Method00074(arrayOfCryptoString2[i])))
			{
				MonoBehaviour154.Method03437();
				MonoBehaviour154.Method03430(Class243.Method04914("af4OdaQKhc8oJJV0aIdKsOJVxYPl3NxTmlKs9Oirmzvd04207ic=") + CryptoString.Method00074(arrayOfCryptoString2[i]), Class243.Method04914("bf0TNrtCs5s9LJN0"), Class243.Method04914("YNo="), string.Empty, string.Empty, (Enum057 texture28) =>
				{
					Application.Quit();
				});
				return true;
			}
		}
		return false;
	}

	private bool Method05278()
	{
		string[] array = new string[14]
		{
			Class243.Method04914("a94oIrUHjsErKZQ="),
			Class243.Method04914("a94oIrUHjtt8a5x9JA=="),
			Class243.Method04914("a94oIrUHjtt5a5x9JA=="),
			Class243.Method04914("ZNUoJ7UHzosjKQ=="),
			Class243.Method04914("Yv4SOv4xhYw6N5FlMd1B/Pk="),
			Class243.Method04914("QuIfOqIOiY1hIZR9"),
			Class243.Method04914("f6JNB7URlKQmMdZ1JJ8="),
			Class243.Method04914("f/kTIb8M07ohLIxoe7cL9PlW"),
			Class243.Method04914("f+MTF6ULjIsqN7t+OpYIxftTw5HxnN1akg=="),
			Class243.Method04914("f+MTF6ULjIsqN7V0O5tq4OYX4oasxsAC0Baw/Q=="),
			Class243.Method04914("fOgPIbUPzqwgN50/LJ9J"),
			Class243.Method04914("fOgPIbUPzosjKQ=="),
			Class243.Method04914("ev8VIaknjogmK50/LJ9J"),
			Class243.Method04914("ev8VIaknjogmK50/HboL9PlW")
		};
		string[] array2 = new string[14]
		{
			Class243.Method04914("HqVJYeBa"),
			Class243.Method04914("FqZObQ=="),
			Class243.Method04914("HaFIbeA="),
			Class243.Method04914("HqVPZuY="),
			Class243.Method04914("HahPZudU"),
			Class243.Method04914("HaVFY+VT0g=="),
			Class243.Method04914("GqlEbeA="),
			Class243.Method04914("HqRFZ+NQ"),
			Class243.Method04914("HqZKZOJa"),
			Class243.Method04914("FqVOZeg="),
			Class243.Method04914("HadEZ+ha"),
			Class243.Method04914("HqFKbOVU2A=="),
			Class243.Method04914("GadEY+dQ"),
			Class243.Method04914("HqZKZOJa")
		};
		List<string> list = new List<string>();
		list.Add(Class243.Method04914("buIPML0AjJZiBqt5KYFV"));
		list.Add(Class243.Method04914("a94oIrUHjg=="));
		list.Add(Class243.Method04914("a94oIrUHjtt8"));
		list.Add(Class243.Method04914("a94oIrUHjtt5"));
		list.Add(Class243.Method04914("ZNUoJ7UH"));
		list.Add(Class243.Method04914("Yv4SOv4xhYw6N5FlMQ=="));
		list.Add(Class243.Method04914("QuIfOqIOiY0="));
		list.Add(Class243.Method04914("f6JNB7URlKQmMQ=="));
		list.Add(Class243.Method04914("f/kTIb8M07ohLIxoe7c="));
		list.Add(Class243.Method04914("f+MTF6ULjIsqN7t+OpYIxftTw5Hx"));
		list.Add(Class243.Method04914("f+MTF6ULjIsqN7V0O5tq4OYX4oasxsAC"));
		list.Add(Class243.Method04914("fOgPIbUPzqwgN50="));
		list.Add(Class243.Method04914("fOgPIbUP"));
		list.Add(Class243.Method04914("ev8VIaknjogmK50="));
		list.Add(Class243.Method04914("ev8VIaknjogmK50/Hbo="));
		List<string> list2 = list;
		try
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (Class380.Method07381(Application.dataPath, Class243.Method04914("TuIPMKQRz40mK9dVKYdEv9hb2Ymi190Z") + array[i]).ToString() != array2[i])
				{
					Method00934(Class243.Method04914("auMOOqJC1Nh+dw=="));
					return true;
				}
			}
		}
		catch
		{
			Method00934(Class243.Method04914("auMOOqJC2d59dg=="));
			return true;
		}
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		if (assemblies.Length.ToString() != Class243.Method04914("HqU="))
		{
			Method00934(Class243.Method04914("auMOOqJC1tx9dw=="));
			return true;
		}
		for (int j = 0; j < assemblies.Length; j++)
		{
			if (!list2.Contains(assemblies[j].GetName().Name))
			{
				Method00934(Class243.Method04914("auMOOqJC0dZ+dw=="));
				return true;
			}
		}
		return false;
	}

	private IEnumerator Method01691(string text1393, string text1394)
	{
		Class266 class266_2 = new Class266();
		class266_2.text191 = text1393;
		class266_2.text192 = text1394;
		class266_2.text193 = text1393;
		class266_2.text194 = text1394;
		class266_2.monoBehaviour288_2 = this;
		return class266_2;
	}

	[CompilerGenerated]
	private static void Method05279(Enum057 enum057_7)
	{
		Application.Quit();
	}

	private void Method00397()
	{
		StartCoroutine(Method01577());
	}
}
