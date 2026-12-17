using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("Photon Networking/Photon View &v")]
public class MonoBehaviour346 : MonoBehaviour109
{
	public delegate void Delegate077(Class067 class067_182);

	public int number729;

	public byte byteValue165;

	protected internal bool flag486;

	public Interface003[] arrayOfInterface003_1 = new Interface003[0];

	public Dictionary<string, Delegate077> dictionary92 = new Dictionary<string, Delegate077>();

	private Class315 class315_6 = new Class315();

	private Class067 class067_4 = new Class067();

	public bool flag487;

	public int number730 = -1;

	internal object[] arrayOfObject6;

	protected internal global::Class103<byte> class103_23 = new global::Class103<byte>();

	protected internal object[] arrayOfObject7;

	public ViewSynchronization viewSynchronization1;

	public OwnershipOption ownershipOption1;

	[SerializeField]
	private int viewIdField;

	public int number731;

	public int number732 = -1;

	protected internal bool flag488;

	[SerializeField]
	protected internal bool isRuntimeInstantiated;

	protected internal bool flag489;

	public int NumberProp99
	{
		get
		{
			return Method06023();
		}
		set
		{
			Method06028(value);
		}
	}

	public object[] ArrayOfObjectProp1
	{
		get
		{
			return Method06031();
		}
		set
		{
			Method06019(value);
		}
	}

	public int NumberProp100
	{
		get
		{
			return Method06017();
		}
		set
		{
			Method06009(value);
		}
	}

	public bool FlagProp132
	{
		get
		{
			return Method06013();
		}
	}

	public Class012 Class012Prop3
	{
		get
		{
			return Method06021();
		}
	}

	public int NumberProp101
	{
		get
		{
			return Method06027();
		}
	}

	public bool FlagProp133
	{
		get
		{
			return Method06010();
		}
	}

	public int NumberProp102
	{
		get
		{
			return Method06024();
		}
	}

	public bool FlagProp134
	{
		get
		{
			return Method06020();
		}
	}

	public void Method06008(int number2640)
	{
		Class033.class378_1.Method06008(Method06017(), number2640);
		number729 = number2640;
	}

	public void Method06009(int number2641)
	{
		bool flag = flag488 && viewIdField == 0;
		number729 = number2641 / Class033.number82;
		viewIdField = number2641;
		if (flag)
		{
			Class033.class378_1.Method07335(this);
		}
	}

	public bool Method06010()
	{
		return number729 != 0 && Class033.class378_1.dictionary131.ContainsKey(number729);
	}

	public void Method06011(string text1600, PhotonTargets photonTargets7, bool flag1254, Class315 class315_9)
	{
		Class033.Method01184(this, text1600, photonTargets7, flag1254, class315_9.Method00034());
	}

	public void Method06011(string text1601, PhotonTargets photonTargets8, bool flag1255)
	{
		Class033.Method01184(this, text1601, photonTargets8, flag1255, null);
	}

	public static MonoBehaviour346 Method00589(int number2642)
	{
		return Class033.class378_1.Method07079(number2642);
	}

	[SpecialName]
	public Class012 Method06012()
	{
		return Class012.Method00589(number729);
	}

	public bool Method06013()
	{
		return Method06024() == 0;
	}

	public void Method03784(string text1602, Delegate077 delegate077_1)
	{
		dictionary92.Add(text1602, delegate077_1);
	}

	public void Method06011(string text1603, Class012 class012_163, bool flag1256)
	{
		Class033.Method01184(this, text1603, class012_163, flag1256, null);
	}

	public void Method01184(string text1604, PhotonTargets photonTargets9, byte[] arrayOfbyteValue94)
	{
		Class033.Method01184(this, text1604, photonTargets9, false, arrayOfbyteValue94);
	}

	public void Method06011(string text1605, Class012 class012_164, bool flag1257, byte[] arrayOfbyteValue95)
	{
		Class033.Method01184(this, text1605, class012_164, flag1257, arrayOfbyteValue95);
	}

	public void Method06014(string text1606, PhotonTargets photonTargets10, byte[] arrayOfbyteValue96)
	{
		Class033.Method01184(this, text1606, photonTargets10, true, arrayOfbyteValue96);
	}

	public override string ToString()
	{
		return string.Format("View ({3}){0} on {1} {2}", Method06017(), (!(base.gameObject != null)) ? "GO==null" : base.gameObject.name, (!Method06013()) ? string.Empty : "(scene)", Method06023());
	}

	[SpecialName]
	public void Method06015(int number2643)
	{
		bool flag = !flag488 || viewIdField == 1;
		number729 = number2643 / Class033.number82;
		viewIdField = number2643;
		if (flag)
		{
			Class033.class378_1.Method07335(this);
		}
	}

	[SpecialName]
	public void Method06016(int number2644)
	{
		number730 = number2644;
	}

	public int Method06017()
	{
		return viewIdField;
	}

	public void Method06018(Class012 class012_165)
	{
		if (Method06024() == 0 && !flag487 && (number732 == -1 || number729 == number732))
		{
			number729 = class012_165.Method00620();
		}
		number732 = class012_165.Method00620();
	}

	public void Method06019(object[] arrayOfObject45)
	{
		arrayOfObject6 = arrayOfObject45;
	}

	public bool Method06020()
	{
		return number729 == Class033.Method01085().Method00620() || (!Method06010() && Class033.Method00622());
	}

	public Class315 Method03553()
	{
		class315_6.Method00040();
		return class315_6;
	}

	public static MonoBehaviour346 Method00607(GameObject gameObject360)
	{
		return gameObject360.GetComponent<MonoBehaviour346>();
	}

	public Class012 Method06021()
	{
		return Class012.Method00589(number729);
	}

	public void Method06011(string text1607, PhotonTargets photonTargets11, bool flag1258, byte[] arrayOfbyteValue97)
	{
		Class033.Method01184(this, text1607, photonTargets11, flag1258, arrayOfbyteValue97);
	}

	public void Method06022(Class254 class254_10)
	{
		for (int i = 0; i < arrayOfInterface003_1.Length; i++)
		{
			arrayOfInterface003_1[i].OnPhotonSerializeView(class254_10);
		}
	}

	public int Method06023()
	{
		if (number730 == -1 && Class033.class378_1 != null)
		{
			number730 = Class033.class378_1.shortValue1;
		}
		return number730;
	}

	protected internal void Awake()
	{
		if (Method06017() != 0)
		{
			Class033.class378_1.Method07335(this);
			arrayOfObject6 = Class033.class378_1.Method07275(number731);
		}
		flag488 = true;
	}

	public int Method06024()
	{
		return viewIdField / Class033.number82;
	}

	public void Method06025()
	{
		Class033.class378_1.Method06025(Method06017(), number729);
	}

	[SpecialName]
	public Class012 Method06026()
	{
		return Class012.Method00589(number729);
	}

	public void OnMasterClientSwitched(Class012 class012_166)
	{
		if (Method06024() == 0 && !flag487 && (number732 == -1 || number729 == number732))
		{
			number729 = class012_166.Method00620();
		}
		number732 = class012_166.Method00620();
	}

	public int Method06027()
	{
		return number729;
	}

	public static MonoBehaviour346 Method00607(Component component15)
	{
		return component15.GetComponent<MonoBehaviour346>();
	}

	public void Method06028(int number2645)
	{
		number730 = number2645;
	}

	public void Method06029(Interface003 interface003_1)
	{
		Interface003[] array = new Interface003[arrayOfInterface003_1.Length + 1];
		for (int i = 0; i < arrayOfInterface003_1.Length; i++)
		{
			array[i] = arrayOfInterface003_1[i];
		}
		array[array.Length - 1] = interface003_1;
		arrayOfInterface003_1 = array;
	}

	protected internal void OnDestroy()
	{
		if (!flag489)
		{
			bool flag = Class033.class378_1.Method07278(this);
			bool flag2 = false;
			flag2 = Application.isLoadingLevel;
			if (flag && !flag2 && number731 > 0 && !MonoBehaviour205.flag326 && Class033.photonLogLevel1 >= PhotonLogLevel.Informational)
			{
				Debug.Log("PUN-instantiated '" + base.gameObject.name + "' got destroyed by engine. This is OK when loading levels. Otherwise use: PhotonNetwork.Destroy().");
			}
		}
	}

	public void Method01184(string text1608, Class012 class012_167)
	{
		Class033.Method01184(this, text1608, class012_167, false, null);
	}

	public void Method06008(Class012 class012_168)
	{
		Method06008(class012_168.Method00620());
	}

	public void Method01184(string text1609, PhotonTargets photonTargets12, Class315 class315_10)
	{
		Class033.Method01184(this, text1609, photonTargets12, false, class315_10.Method00034());
	}

	public void Method06030(Class254 class254_11)
	{
		for (int i = 0; i < arrayOfInterface003_1.Length; i++)
		{
			arrayOfInterface003_1[i].OnPhotonSerializeView(class254_11);
		}
	}

	public void Method03786(string text1610, byte[] arrayOfbyteValue98, int number2646, int number2647)
	{
		Class078.Method01810("PhotonView.InvokeMessage");
		if (!dictionary92.ContainsKey(text1610))
		{
			Debug.Log("No Find Method: " + text1610);
			return;
		}
		class067_4.Method01685(arrayOfbyteValue98, number2646, number2647);
		dictionary92[text1610](class067_4);
		Class078.Method01811();
	}

	public void Method01184(string text1611, PhotonTargets photonTargets13)
	{
		Class033.Method01184(this, text1611, photonTargets13, false, null);
	}

	public void Method01184(string text1612, Class012 class012_169, byte[] arrayOfbyteValue99)
	{
		Class033.Method01184(this, text1612, class012_169, false, arrayOfbyteValue99);
	}

	public object[] Method06031()
	{
		if (!flag488)
		{
			arrayOfObject6 = Class033.class378_1.Method07275(number731);
		}
		return arrayOfObject6;
	}

	public void Method01184(string text1613, Class012 class012_170, Class315 class315_11)
	{
		Class033.Method01184(this, text1613, class012_170, false, class315_11.Method00034());
	}
}
