using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ExitGames.Client.Photon;
using UnityEngine;

internal class MonoBehaviour205 : MonoBehaviour
{
	private sealed class Class199 : IDisposable, IEnumerator, IEnumerator<object>
	{
		internal Class285 class285_2;

		internal List<Class022>.Enumerator listOfClass022_3;

		internal Class022 class022_3;

		internal Class022 class022_4;

		internal bool flag323;

		internal int number409;

		internal object value36;

		internal bool flag324;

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
				return value36;
			}
		}

		[SpecialName]
		private object Method01665()
		{
			return value36;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			number409 = -1;
		}

		[SpecialName]
		private object Method02222()
		{
			return value36;
		}

		public bool Method01664()
		{
			uint uintValue91 = (uint)number409;
			number409 = -1;
			switch (uintValue91)
			{
			case 0u:
			case 1u:
				if (Class033.class378_1.Method07316() == null)
				{
					if (Class033.Method01080() == (ClientState)42 || Class033.Method01080() == (ClientState)(-60))
					{
						object[] array = new object[3];
						array[1] = "c# exception:";
						array[1] = Class033.Method01080();
						array[8] = "Cross";
						array[8] = Class033.Method01081();
						array[1] = "CreativeObject";
						array[4] = Class033.class378_1.Method07316() != null;
						UnityEngine.Debug.Log(string.Concat(array));
						value36 = new WaitForSeconds(1571f);
						number409 = 1;
						break;
					}
					UnityEngine.Debug.LogError("You can get to");
				}
				else
				{
					if (Class033.class378_1.Method07316() != null && Class033.class378_1.Method07316().Count != 0)
					{
						class285_2 = new Class285();
						listOfClass022_3 = Class033.class378_1.Method07316().GetEnumerator();
						try
						{
							while (listOfClass022_3.MoveNext())
							{
								class022_3 = listOfClass022_3.Current;
								monoBehaviour205_2.StartCoroutine(class285_2.Method05534(class022_3));
							}
						}
						finally
						{
							((IDisposable)listOfClass022_3).Dispose();
						}
						goto case 2u;
					}
					UnityEngine.Debug.LogError("S/AINP8GgZsuag==");
				}
				goto default;
			case 2u:
				if (!class285_2.Method05541())
				{
					value36 = new WaitForSeconds(1446f);
					number409 = 0;
					break;
				}
				class022_4 = class285_2.Method05535();
				Method04137(class022_4.cloudRegionCode1);
				if (flag323)
				{
					Class033.class378_1.Method07361(class022_4.cloudRegionCode1);
				}
				number409 = -1;
				goto default;
			default:
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current()
		{
			return value36;
		}

		public void Method01663()
		{
			throw new NotSupportedException();
		}

		public void Method02244()
		{
			number409 = -1;
		}

		public bool MoveNext()
		{
			uint uintValue92 = (uint)number409;
			number409 = -1;
			switch (uintValue92)
			{
			case 0u:
			case 1u:
				if (Class033.class378_1.Method07316() == null)
				{
					if (Class033.Method01080() == ClientState.ConnectingToNameServer || Class033.Method01080() == ClientState.ConnectedToNameServer)
					{
						UnityEngine.Debug.Log(string.Concat("Waiting for AvailableRegions. State: ", Class033.Method01080(), " Server: ", Class033.Method01081(), " PhotonNetwork.networkingPeer.AvailableRegions ", Class033.class378_1.Method07316() != null));
						value36 = new WaitForSeconds(0.25f);
						number409 = 1;
						break;
					}
					UnityEngine.Debug.LogError("Call ConnectToNameServer to ping available regions.");
				}
				else
				{
					if (Class033.class378_1.Method07316() != null && Class033.class378_1.Method07316().Count != 0)
					{
						class285_2 = new Class285();
						listOfClass022_3 = Class033.class378_1.Method07316().GetEnumerator();
						try
						{
							while (listOfClass022_3.MoveNext())
							{
								class022_3 = listOfClass022_3.Current;
								monoBehaviour205_2.StartCoroutine(class285_2.Method05534(class022_3));
							}
						}
						finally
						{
							((IDisposable)listOfClass022_3).Dispose();
						}
						goto case 2u;
					}
					UnityEngine.Debug.LogError("No regions available. Are you sure your appid is valid and setup?");
				}
				goto default;
			case 2u:
				if (!class285_2.Method05537())
				{
					value36 = new WaitForSeconds(0.1f);
					number409 = 2;
					break;
				}
				class022_4 = class285_2.Method05539();
				Method04137(class022_4.cloudRegionCode1);
				if (flag323)
				{
					Class033.class378_1.Method07361(class022_4.cloudRegionCode1);
				}
				number409 = -1;
				goto default;
			default:
				return false;
			}
			return true;
		}
	}

	private const int number410 = 8;

	private const string text163 = "Region";

	public static MonoBehaviour205 monoBehaviour205_2;

	public int number411;

	public int number412;

	private int number413;

	private int number414;

	private static bool flag325;

	private static Stopwatch stopwatch3;

	protected internal static bool flag326;

	protected internal static Type type20;

	private byte byteValue108 = 1;

	public static int number415 = 10;

	public static bool flag327;

	internal static CloudRegionCode CloudRegionCodeProp2
	{
		get
		{
			return Method04142();
		}
		set
		{
			Method04137(value);
		}
	}

	protected void Method03465()
	{
		Method04133();
	}

	[DebuggerHidden]
	internal IEnumerator Method04132(bool flag1015)
	{
		Class199 class199_1 = new Class199();
		class199_1.flag323 = flag1015;
		class199_1.flag324 = flag1015;
		return class199_1;
	}

	public static void Method04133()
	{
		flag325 = true;
	}

	public static bool Method04134()
	{
		if (flag325 && !Class033.Method01096() && Class033.class378_1 != null)
		{
			if (stopwatch3 != null && Class033.number89 > 0.1f && (float)stopwatch3.ElapsedMilliseconds > Class033.number89 * 1000f)
			{
				if (Class033.Method01076())
				{
					Class033.Method01152();
				}
				stopwatch3.Stop();
				stopwatch3.Reset();
				return flag325;
			}
			if (!Class033.Method01115() || Class033.class378_1.ConnectionTime - Class033.class378_1.LastSendOutgoingTime > 200)
			{
				Class033.class378_1.SendAcksOnly();
			}
		}
		return flag325;
	}

	protected void OnJoinedRoom()
	{
		Class033.class378_1.Method07351();
	}

	protected void LateUpdate()
	{
		int num = (int)(Time.realtimeSinceStartup * 1000f);
		if (Class033.Method01115() && num > number414)
		{
			Class033.class378_1.Method07328();
			number414 = num + number412 - 8;
			number413 = 0;
		}
		num = (int)(Time.realtimeSinceStartup * 1000f);
		if (flag327 || num > number413)
		{
			flag327 = false;
			bool flag = true;
			int num2 = 0;
			while (Class033.Method01115() && flag && num2 < number415)
			{
				flag = Class033.class378_1.SendOutgoingCommands();
				num2++;
			}
			number413 = num + number411;
		}
	}

	protected void OnApplicationQuit()
	{
		flag326 = true;
		Method04139();
		Class033.Method01152();
	}

	protected void OnDestroy()
	{
		Method04139();
	}

	protected void OnLevelWasLoaded(int number1992)
	{
		Class033.class378_1.Method07334();
		Class033.class378_1.Method07368(Class174.Method03545(), false);
		Class033.class378_1.flag630 = false;
		Class033.class378_1.flag631 = false;
	}

	[SpecialName]
	internal static void Method04135(CloudRegionCode cloudRegionCode11)
	{
		if (cloudRegionCode11 == CloudRegionCode.jp)
		{
			Class236.Method01283("Call to Appodeal.setMrecCallbacks on not supported platform");
		}
		else
		{
			Class236.Method01290("Hs4=", cloudRegionCode11.ToString());
		}
	}

	public static void Method04136()
	{
		if (!flag325)
		{
			flag325 = true;
			SupportClass.StartBackgroundCalls(Method04134, 100, string.Empty);
		}
	}

	protected void FixedUpdate()
	{
		if (Class033.class378_1 == null)
		{
			UnityEngine.Debug.LogError("NetworkPeer broke!");
			return;
		}
		bool flag = true;
		byteValue108 = 1;
		while (Class033.Method01115() && flag && byteValue108 <= 5)
		{
			flag = Class033.class378_1.DispatchIncomingCommands();
			byteValue108++;
		}
	}

	internal static void Method04137(CloudRegionCode cloudRegionCode12)
	{
		if (cloudRegionCode12 == CloudRegionCode.none)
		{
			Class236.Method01283("Region");
		}
		else
		{
			Class236.Method01290("Region", cloudRegionCode12.ToString());
		}
	}

	protected void Method04138()
	{
		Class033.class378_1.Method07351();
	}

	public static void Method04139()
	{
		flag325 = false;
	}

	public static bool Method04140()
	{
		if (flag325 && !Class033.Method01096() && Class033.class378_1 != null)
		{
			if (stopwatch3 != null && Class033.number89 > 1127f && (float)stopwatch3.ElapsedMilliseconds > Class033.number89 * 908f)
			{
				if (Class033.Method01076())
				{
					Class033.Method01152();
				}
				stopwatch3.Stop();
				stopwatch3.Reset();
				return flag325;
			}
			if (!Class033.Method01115() || Class033.class378_1.ConnectionTime - Class033.class378_1.LastSendOutgoingTime > -194)
			{
				Class033.class378_1.SendAcksOnly();
			}
		}
		return flag325;
	}

	protected internal static void Method04141()
	{
		monoBehaviour205_2.StartCoroutine(monoBehaviour205_2.Method04132(true));
	}

	protected void OnCreatedRoom()
	{
		Class033.class378_1.Method07368(Class174.Method03545(), false);
	}

	internal static CloudRegionCode Method04142()
	{
		string text = Class236.Method00133("Region", string.Empty);
		if (!string.IsNullOrEmpty(text))
		{
			return Class022.Method00729(text);
		}
		return CloudRegionCode.none;
	}

	protected void Awake()
	{
		if (monoBehaviour205_2 != null && monoBehaviour205_2 != this && monoBehaviour205_2.gameObject != null)
		{
			UnityEngine.Object.DestroyImmediate(monoBehaviour205_2.gameObject);
		}
		monoBehaviour205_2 = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		number411 = 1000 / Class033.Method01111();
		number412 = 1000 / Class033.Method01113();
		Method04136();
	}

	protected void Method04143()
	{
		flag326 = false;
		Method04139();
		Class033.Method01152();
	}

	protected void OnApplicationPause(bool flag1016)
	{
		if (Class033.number89 > 0.1f)
		{
			if (stopwatch3 == null)
			{
				stopwatch3 = new Stopwatch();
			}
			stopwatch3.Reset();
			if (flag1016)
			{
				stopwatch3.Start();
			}
			else
			{
				stopwatch3.Stop();
			}
		}
	}
}
