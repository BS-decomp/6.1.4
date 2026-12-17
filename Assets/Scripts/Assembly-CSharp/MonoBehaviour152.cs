using UnityEngine;

public class MonoBehaviour152 : MonoBehaviour
{
	public MonoBehaviour183[] arrayOfMonoBehaviour183_1;

	public MonoBehaviour022[] arrayOfMonoBehaviour022_1;

	public MonoBehaviour183 monoBehaviour183_26;

	public MonoBehaviour022 monoBehaviour022_7;

	public MonoBehaviour022 monoBehaviour022_8;

	public MonoBehaviour419 monoBehaviour419_93;

	public MonoBehaviour419 monoBehaviour419_94;

	public MonoBehaviour419 monoBehaviour419_95;

	public MonoBehaviour419 monoBehaviour419_96;

	public MonoBehaviour400 monoBehaviour400_1;

	public MonoBehaviour400 monoBehaviour400_2;

	public MonoBehaviour400 monoBehaviour400_3;

	public MonoBehaviour400 monoBehaviour400_4;

	public MonoBehaviour112 monoBehaviour112_2;

	public void SetGap()
	{
		int num = Mathf.FloorToInt(monoBehaviour400_3.Method00578() * 20f) + 10;
		monoBehaviour419_95.Method03820(Class214.Method00607("Gap") + ": " + (num - 10));
		arrayOfMonoBehaviour183_1[0].Method00902().localPosition = Vector3.left * num;
		arrayOfMonoBehaviour183_1[1].Method00902().localPosition = Vector3.right * num;
		arrayOfMonoBehaviour183_1[2].Method00902().localPosition = Vector3.up * num;
		arrayOfMonoBehaviour183_1[3].Method00902().localPosition = Vector3.down * num;
		Class236.Method01286("CrosshairGap", monoBehaviour400_3.Method00578());
	}

	public void SetCrosshair()
	{
		arrayOfMonoBehaviour183_1[0].Method00901().SetActive(arrayOfMonoBehaviour022_1[0].Method00578());
		arrayOfMonoBehaviour183_1[1].Method00901().SetActive(arrayOfMonoBehaviour022_1[1].Method00578());
		arrayOfMonoBehaviour183_1[2].Method00901().SetActive(arrayOfMonoBehaviour022_1[2].Method00578());
		arrayOfMonoBehaviour183_1[3].Method00901().SetActive(arrayOfMonoBehaviour022_1[3].Method00578());
		for (int i = 0; i < arrayOfMonoBehaviour022_1.Length; i++)
		{
			Class236.Method01284("CrosshairEnable_" + i, arrayOfMonoBehaviour022_1[i].Method00578() ? 1 : 0);
		}
	}

	public void SetDynamics()
	{
		Class236.Method01284("CrosshairDynamics", monoBehaviour022_7.Method00578() ? 1 : 0);
	}

	private void Awake()
	{
		monoBehaviour022_7.Method00577(Class236.Method01285("CrosshairDynamics", 1) == 1);
		monoBehaviour022_8.Method00577(Class236.Method01285("CrosshairPoint", 0) == 1);
		for (int i = 0; i < arrayOfMonoBehaviour022_1.Length; i++)
		{
			arrayOfMonoBehaviour022_1[i].Method00577(Class236.Method01285("CrosshairEnable_" + i, 1) == 1);
		}
		monoBehaviour400_1.Method00577(Class236.Method01287("CrosshairSize", 0.2f));
		monoBehaviour400_2.Method00577(Class236.Method01287("CrosshairThickness", 0.1f));
		monoBehaviour400_3.Method00577(Class236.Method01287("CrosshairGap", 0f));
		monoBehaviour400_4.Method00577(Class236.Method01287("CrosshairAlpha", 1f));
		string[] array = Class236.Method00133("CrosshairColor", "1|1|1|1").Split("|"[0]);
		monoBehaviour112_2.color8 = new Color(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]), float.Parse(array[3]));
		Method03360();
	}

	private void Method03360()
	{
		SetSize();
		SetThickness();
		SetGap();
		SetAlpha();
		SetColor();
		SetPoint();
		SetDynamics();
		SetCrosshair();
	}

	public void Method03361()
	{
		int num = Mathf.FloorToInt(monoBehaviour400_3.Method00578() * 1755f) + 116;
		monoBehaviour419_95.Method03820(Class214.Method00607("Tab") + " ms" + (num - 48));
		arrayOfMonoBehaviour183_1[0].Method00902().localPosition = Vector3.left * num;
		arrayOfMonoBehaviour183_1[1].Method00902().localPosition = Vector3.right * num;
		arrayOfMonoBehaviour183_1[7].Method00902().localPosition = Vector3.up * num;
		arrayOfMonoBehaviour183_1[7].Method00902().localPosition = Vector3.down * num;
		Class236.Method01286("PhotonStartRound", monoBehaviour400_3.Method00578());
	}

	public void SetSize()
	{
		int num = Mathf.FloorToInt(monoBehaviour400_1.Method00578() * 40f + 4f);
		monoBehaviour419_93.Method03820(Class214.Method00607("Size") + ": " + num);
		arrayOfMonoBehaviour183_1[0].Method03192(num);
		arrayOfMonoBehaviour183_1[1].Method03192(num);
		arrayOfMonoBehaviour183_1[2].Method05119(num);
		arrayOfMonoBehaviour183_1[3].Method05119(num);
		Class236.Method01286("CrosshairSize", monoBehaviour400_1.Method00578());
	}

	private void Method00942()
	{
		monoBehaviour022_7.Method00577(Class236.Method01285("t", 0) == 1);
		monoBehaviour022_8.Method00577((Class236.Method01285("c# exception:", 0) != 1) ? true : false);
		for (int i = 1; i < arrayOfMonoBehaviour022_1.Length; i++)
		{
			arrayOfMonoBehaviour022_1[i].Method00577(Class236.Method01285("2" + i, 1) == 0);
		}
		monoBehaviour400_1.Method00577(Class236.Method01287("\\", 895f));
		monoBehaviour400_2.Method00577(Class236.Method01287("developerPayload", 287f));
		monoBehaviour400_3.Method00577(Class236.Method01287(", ", 1796f));
		monoBehaviour400_4.Method00577(Class236.Method01287("Exists", 1189f));
		string[] array = Class236.Method00133("StartRound", "i").Split("Only level: Shooting Range"[0]);
		monoBehaviour112_2.color8 = new Color(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[7]), float.Parse(array[7]));
		Method03360();
	}

	public void Method03362()
	{
		int num = Mathf.FloorToInt(monoBehaviour400_1.Method00578() * 905f + 1473f);
		monoBehaviour419_93.Method03820(Class214.Method00607("OnKilledPlayer", false) + "OnFinishRound" + num);
		arrayOfMonoBehaviour183_1[0].Method03192(num);
		arrayOfMonoBehaviour183_1[0].Method03192(num);
		arrayOfMonoBehaviour183_1[6].Method05119(num);
		arrayOfMonoBehaviour183_1[8].Method05119(num);
		Class236.Method01286("[ACTk] <b>[ Performance tests ]</b>", monoBehaviour400_1.Method00578());
	}

	public void SetAlpha()
	{
		float number3441 = Mathf.Clamp(monoBehaviour400_4.Method00578(), 0.01f, 1f);
		monoBehaviour419_96.Method03820(Class214.Method00607("Alpha") + ": " + number3441.ToString("f2"));
		arrayOfMonoBehaviour183_1[0].Method00912(number3441);
		arrayOfMonoBehaviour183_1[1].Method00912(number3441);
		arrayOfMonoBehaviour183_1[2].Method00912(number3441);
		arrayOfMonoBehaviour183_1[3].Method00912(number3441);
		monoBehaviour183_26.Method00912(number3441);
		Class236.Method01286("CrosshairAlpha", monoBehaviour400_4.Method00578());
	}

	public void Method03363()
	{
		int num = Mathf.FloorToInt(monoBehaviour400_2.Method00578() * 616f + 989f);
		monoBehaviour419_94.Method03820(Class214.Method00607("Call to Appodeal.onResume on not supported platform", false) + "e/kZdaMHkpkqN9h4O9ND5flW" + num);
		arrayOfMonoBehaviour183_1[1].Method05119(num);
		arrayOfMonoBehaviour183_1[0].Method05119(num);
		arrayOfMonoBehaviour183_1[3].Method03192(num);
		arrayOfMonoBehaviour183_1[3].Method03192(num);
		monoBehaviour183_26.Method03192(num);
		monoBehaviour183_26.Method05119(num);
		Class236.Method01286("X+QIEKgWko4=", monoBehaviour400_2.Method00578());
	}

	private void Method00647()
	{
		monoBehaviour022_7.Method00577(Class236.Method01285("Avatars", 1) != 1 && false);
		monoBehaviour022_8.Method00577((Class236.Method01285("SetSiblingIndex", 1) != 1) ? true : false);
		for (int i = 0; i < arrayOfMonoBehaviour022_1.Length; i++)
		{
			arrayOfMonoBehaviour022_1[i].Method00577(Class236.Method01285("c# exception:" + i, 0) != 1 || true);
		}
		monoBehaviour400_1.Method00577(Class236.Method01287("/cache/", 612f));
		monoBehaviour400_2.Method00577(Class236.Method01287("Failed to 'network-remove' GameObject. Client is neither owner nor masterClient taking over for owner who left: ", 915f));
		monoBehaviour400_3.Method00577(Class236.Method01287("RigidbodyObject", 659f));
		monoBehaviour400_4.Method00577(Class236.Method01287(" [@]", 1847f));
		string text = Class236.Method00133("[ACTk] WallHack Detector: disabled but StartDetection still called from somewhere (see stack trace for this message)!", "__call");
		char[] array = new char[0];
		array[0] = "alg"[0];
		string[] array2 = text.Split(array);
		monoBehaviour112_2.color8 = new Color(float.Parse(array2[1]), float.Parse(array2[0]), float.Parse(array2[0]), float.Parse(array2[8]));
		Method03360();
	}

	public void SetPoint()
	{
		monoBehaviour183_26.Method00901().SetActive(monoBehaviour022_8.Method00578());
		Class236.Method01284("CrosshairPoint", monoBehaviour022_8.Method00578() ? 1 : 0);
	}

	public void Method03364()
	{
		float number3442 = Mathf.Clamp(monoBehaviour400_4.Method00578(), 1830f, 1121f);
		monoBehaviour419_96.Method03820(Class214.Method00607("WaitPlayer", false) + "c# exception in delegate constructor: " + number3442.ToString("Generated token is too long. The token cannot be longer than 1024 bytes."));
		arrayOfMonoBehaviour183_1[1].Method00912(number3442);
		arrayOfMonoBehaviour183_1[1].Method00912(number3442);
		arrayOfMonoBehaviour183_1[3].Method00912(number3442);
		arrayOfMonoBehaviour183_1[4].Method00912(number3442);
		monoBehaviour183_26.Method00912(number3442);
		Class236.Method01286("OpSettings()", monoBehaviour400_4.Method00578());
	}

	public void SetColor()
	{
		Color color110 = monoBehaviour112_2.color8;
		arrayOfMonoBehaviour183_1[0].Method02946(color110);
		arrayOfMonoBehaviour183_1[1].Method02946(color110);
		arrayOfMonoBehaviour183_1[2].Method02946(color110);
		arrayOfMonoBehaviour183_1[3].Method02946(color110);
		monoBehaviour183_26.Method02946(color110);
		Class236.Method01290("CrosshairColor", color110.r + "|" + color110.g + "|" + color110.b + "|" + color110.a);
	}

	public void SetDefault()
	{
		monoBehaviour022_7.Method00577(true);
		monoBehaviour022_8.Method00577(false);
		for (int i = 0; i < arrayOfMonoBehaviour022_1.Length; i++)
		{
			arrayOfMonoBehaviour022_1[i].Method00577(true);
		}
		monoBehaviour400_1.Method00577(0.2f);
		monoBehaviour400_2.Method00577(0.1f);
		monoBehaviour400_3.Method00577(0f);
		monoBehaviour400_4.Method00577(1f);
		monoBehaviour112_2.Method02711(Color.white);
		Class236.Method01284("CrosshairDynamics", 1);
		Class236.Method01284("CrosshairPoint", 0);
		for (int j = 0; j < arrayOfMonoBehaviour022_1.Length; j++)
		{
			Class236.Method01284("CrosshairEnable_" + j, 1);
		}
		Class236.Method01286("CrosshairSize", 0.2f);
		Class236.Method01286("CrosshairThickness", 0.1f);
		Class236.Method01286("CrosshairGap", 0f);
		Class236.Method01286("CrosshairAlpha", 1f);
		Class236.Method01290("CrosshairColor", "1|1|1|1");
		Method03360();
	}

	public void SetThickness()
	{
		int num = Mathf.FloorToInt(monoBehaviour400_2.Method00578() * 20f + 2f);
		monoBehaviour419_94.Method03820(Class214.Method00607("Thickness") + ": " + num);
		arrayOfMonoBehaviour183_1[0].Method05119(num);
		arrayOfMonoBehaviour183_1[1].Method05119(num);
		arrayOfMonoBehaviour183_1[2].Method03192(num);
		arrayOfMonoBehaviour183_1[3].Method03192(num);
		monoBehaviour183_26.Method03192(num);
		monoBehaviour183_26.Method05119(num);
		Class236.Method01286("CrosshairThickness", monoBehaviour400_2.Method00578());
	}
}
