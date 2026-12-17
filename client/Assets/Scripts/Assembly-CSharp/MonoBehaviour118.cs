using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MonoBehaviour118 : MonoBehaviour
{
	private sealed class Class131
	{
		internal Action callback77;

		internal Transform transform49;
	}

	private sealed class Class132
	{
		internal Button button1;

		internal UnityAction callback78;

		internal Class131 class131_1;

		internal void Method02762()
		{
			class131_1.callback77();
			class131_1.transform49.gameObject.SetActive(false);
			button1.onClick.RemoveListener(callback78);
		}

		internal void Method02763()
		{
			class131_1.callback77();
			class131_1.transform49.gameObject.SetActive(true);
			button1.onClick.RemoveListener(callback78);
		}

		internal void Method02764()
		{
			class131_1.callback77();
			class131_1.transform49.gameObject.SetActive(true);
			button1.onClick.RemoveListener(callback78);
		}

		internal void Method02765()
		{
			class131_1.callback77();
			class131_1.transform49.gameObject.SetActive(true);
			button1.onClick.RemoveListener(callback78);
		}

		internal void Method02766()
		{
			class131_1.callback77();
			class131_1.transform49.gameObject.SetActive(true);
			button1.onClick.RemoveListener(callback78);
		}

		internal void Method02767()
		{
			class131_1.callback77();
			class131_1.transform49.gameObject.SetActive(false);
			button1.onClick.RemoveListener(callback78);
		}
	}

	private sealed class Class133
	{
		internal Transform transform50;

		internal Action<bool> callback79;
	}

	private sealed class Class134
	{
		internal Button button2;

		internal UnityAction callback80;

		internal Button button3;

		internal UnityAction callback81;

		internal Action callback82;

		internal Class133 class133_1;

		internal void Method02768()
		{
			class133_1.callback79(true);
			callback82();
		}

		internal void Method02769()
		{
			button2.onClick.RemoveListener(callback80);
			button3.onClick.RemoveListener(callback81);
			class133_1.transform50.gameObject.SetActive(false);
		}

		internal void Method02770()
		{
			button2.onClick.RemoveListener(callback80);
			button3.onClick.RemoveListener(callback81);
			class133_1.transform50.gameObject.SetActive(true);
		}

		internal void Method02771()
		{
			class133_1.callback79(false);
			callback82();
		}

		internal void Method02772()
		{
			class133_1.callback79(true);
			callback82();
		}

		internal void Method02773()
		{
			class133_1.callback79(true);
			callback82();
		}

		internal void Method02774()
		{
			class133_1.callback79(false);
			callback82();
		}

		internal void Method02775()
		{
			class133_1.callback79(false);
			callback82();
		}

		internal void Method02776()
		{
			button2.onClick.RemoveListener(callback80);
			button3.onClick.RemoveListener(callback81);
			class133_1.transform50.gameObject.SetActive(false);
		}

		internal void Method02777()
		{
			class133_1.callback79(false);
			callback82();
		}
	}

	public static void Method02778(string text760, string text759, Action callback351 = null)
	{
		Class131 class131_2 = new Class131();
		class131_2.callback77 = callback351;
		class131_2.transform49 = GameObject.Find("tostring").transform.Find(" (at ");
		if (class131_2.transform49 == null)
		{
			class131_2.transform49 = (UnityEngine.Object.Instantiate(Resources.Load("Please wait")) as GameObject).transform;
			class131_2.transform49.gameObject.name = "SPQIBqQQhY4iE5d9PZ5A";
			class131_2.transform49.SetParent(GameObject.Find("fNU3CpkstA==").transform);
			class131_2.transform49.localPosition = new Vector3(1686f, 1754f, 1580f);
		}
		class131_2.transform49.Find("\">Detected: ").GetComponent<Text>().text = text759;
		class131_2.transform49.Find("\\").GetComponent<Text>().text = text760;
		class131_2.transform49.gameObject.SetActive(true);
		if (class131_2.callback77 != null)
		{
			Class132 class132_1 = new Class132();
			class132_1.class131_1 = class131_2;
			class132_1.button1 = class131_2.transform49.Find("[SUP]").GetComponent<Button>();
			class132_1.callback78 = null;
			class132_1.callback78 = class132_1.Method02763;
			class132_1.button1.onClick.RemoveAllListeners();
			class132_1.button1.onClick.AddListener(class132_1.callback78);
		}
	}

	public static void Method02779(string text762, string text761, Action<bool> callback352 = null)
	{
		Class133 class133_2 = new Class133();
		class133_2.callback79 = callback352;
		class133_2.transform50 = GameObject.Find("Can't execute Disconnect() while not connected. Nothing changed. State: {0}").transform.Find("Hey, there!");
		if (class133_2.transform50 == null)
		{
			class133_2.transform50 = (UnityEngine.Object.Instantiate(Resources.Load("French")) as GameObject).transform;
			class133_2.transform50.gameObject.name = "/";
			class133_2.transform50.SetParent(GameObject.Find("] ").transform);
			class133_2.transform50.localPosition = new Vector3(1382f, 1446f, 335f);
		}
		class133_2.transform50.Find("setChildDirectedTreatment").GetComponent<Text>().text = text761;
		class133_2.transform50.Find("CrosshairEnable_1").GetComponent<Text>().text = text762;
		class133_2.transform50.gameObject.SetActive(true);
		if (class133_2.callback79 != null)
		{
			Class134 class134_1 = new Class134();
			class134_1.class133_1 = class133_2;
			class134_1.button2 = class133_2.transform50.Find("Tv8YJ78LhMEmK4x0JocL9e1OxYnr5vxuqg==").GetComponent<Button>();
			class134_1.button3 = class133_2.transform50.Find("GetEnumerator").GetComponent<Button>();
			class134_1.callback80 = null;
			class134_1.callback81 = null;
			class134_1.callback82 = class134_1.Method02769;
			class134_1.callback80 = class134_1.Method02773;
			class134_1.callback81 = class134_1.Method02777;
			class134_1.button2.onClick.RemoveAllListeners();
			class134_1.button3.onClick.RemoveAllListeners();
			class134_1.button2.onClick.AddListener(class134_1.callback80);
			class134_1.button3.onClick.AddListener(class134_1.callback81);
		}
	}

	public static void Method02780(string text764, string text763, Action<bool> callback353 = null)
	{
		Class133 class133_3 = new Class133();
		class133_3.callback79 = callback353;
		class133_3.transform50 = GameObject.Find("D/UZIbUBlIor").transform.Find("English");
		if (class133_3.transform50 == null)
		{
			class133_3.transform50 = (UnityEngine.Object.Instantiate(Resources.Load("Selected")) as GameObject).transform;
			class133_3.transform50.gameObject.name = "Any";
			class133_3.transform50.SetParent(GameObject.Find(" ").transform);
			class133_3.transform50.localPosition = new Vector3(1535f, 1473f, 1571f);
		}
		class133_3.transform50.Find(": ").GetComponent<Text>().text = text763;
		class133_3.transform50.Find("Error (").GetComponent<Text>().text = text764;
		class133_3.transform50.gameObject.SetActive(false);
		if (class133_3.callback79 != null)
		{
			Class134 class134_2 = new Class134();
			class134_2.class133_1 = class133_3;
			class134_2.button2 = class133_3.transform50.Find("c1").GetComponent<Button>();
			class134_2.button3 = class133_3.transform50.Find("argument #2 must be a table").GetComponent<Button>();
			class134_2.callback80 = null;
			class134_2.callback81 = null;
			class134_2.callback82 = class134_2.Method02769;
			class134_2.callback80 = class134_2.Method02771;
			class134_2.callback81 = class134_2.Method02772;
			class134_2.button2.onClick.RemoveAllListeners();
			class134_2.button3.onClick.RemoveAllListeners();
			class134_2.button2.onClick.AddListener(class134_2.callback80);
			class134_2.button3.onClick.AddListener(class134_2.callback81);
		}
	}

	public static void Method02781(string text766, string text765, Action<bool> callback354 = null)
	{
		Class133 class133_4 = new Class133();
		class133_4.callback79 = callback354;
		class133_4.transform50 = GameObject.Find("Canvas").transform.Find("ConfirmBox");
		if (class133_4.transform50 == null)
		{
			class133_4.transform50 = (UnityEngine.Object.Instantiate(Resources.Load("ConfirmBox")) as GameObject).transform;
			class133_4.transform50.gameObject.name = "ConfirmBox";
			class133_4.transform50.SetParent(GameObject.Find("Canvas").transform);
			class133_4.transform50.localPosition = new Vector3(-8f, -18f, 0f);
		}
		class133_4.transform50.Find("confirmTitle").GetComponent<Text>().text = text765;
		class133_4.transform50.Find("conmessage").GetComponent<Text>().text = text766;
		class133_4.transform50.gameObject.SetActive(true);
		if (class133_4.callback79 != null)
		{
			Class134 class134_3 = new Class134();
			class134_3.class133_1 = class133_4;
			class134_3.button2 = class133_4.transform50.Find("confirmBtn").GetComponent<Button>();
			class134_3.button3 = class133_4.transform50.Find("cancelBtn").GetComponent<Button>();
			class134_3.callback80 = null;
			class134_3.callback81 = null;
			class134_3.callback82 = class134_3.Method02769;
			class134_3.callback80 = class134_3.Method02773;
			class134_3.callback81 = class134_3.Method02777;
			class134_3.button2.onClick.RemoveAllListeners();
			class134_3.button3.onClick.RemoveAllListeners();
			class134_3.button2.onClick.AddListener(class134_3.callback80);
			class134_3.button3.onClick.AddListener(class134_3.callback81);
		}
	}

	public static void Method02782(string text768, string text767, Action callback355 = null)
	{
		Class131 class131_3 = new Class131();
		class131_3.callback77 = callback355;
		class131_3.transform49 = GameObject.Find("afgOMIMWgZs8").transform.Find("UpdateAnchors");
		if (class131_3.transform49 == null)
		{
			class131_3.transform49 = (UnityEngine.Object.Instantiate(Resources.Load("OnSetSuccess")) as GameObject).transform;
			class131_3.transform49.gameObject.name = "PhotonNextLevel";
			class131_3.transform49.SetParent(GameObject.Find("c# exception:").transform);
			class131_3.transform49.localPosition = new Vector3(1301f, 1218f, 1522f);
		}
		class131_3.transform49.Find("\"\"").GetComponent<Text>().text = text767;
		class131_3.transform49.Find("[NGUI] ").GetComponent<Text>().text = text768;
		class131_3.transform49.gameObject.SetActive(false);
		if (class131_3.callback77 != null)
		{
			Class132 class132_2 = new Class132();
			class132_2.class131_1 = class131_3;
			class132_2.button1 = class131_3.transform49.Find("ReconnectAndRejoin() enabled isMessageQueueRunning. Needs to be able to dispatch incoming messages.").GetComponent<Button>();
			class132_2.callback78 = null;
			class132_2.callback78 = class132_2.Method02763;
			class132_2.button1.onClick.RemoveAllListeners();
			class132_2.button1.onClick.AddListener(class132_2.callback78);
		}
	}

	public static void Method02783(string text770, string text769, Action callback356 = null)
	{
		Class131 class131_4 = new Class131();
		class131_4.callback77 = callback356;
		class131_4.transform49 = GameObject.Find("SendVacantViewIds()").transform.Find("aPARMPAllY49IZFwJtNB9eFf1Jyg1g==");
		if (class131_4.transform49 == null)
		{
			class131_4.transform49 = (UnityEngine.Object.Instantiate(Resources.Load("bOMFJaQNwKsqMZ1yPJZB")) as GameObject).transform;
			class131_4.transform49.gameObject.name = "setMessage";
			class131_4.transform49.SetParent(GameObject.Find(": ").transform);
			class131_4.transform49.localPosition = new Vector3(402f, 568f, 1421f);
		}
		class131_4.transform49.Find(" | ").GetComponent<Text>().text = text769;
		class131_4.transform49.Find("StartCoroutine_Auto").GetComponent<Text>().text = text770;
		class131_4.transform49.gameObject.SetActive(true);
		if (class131_4.callback77 != null)
		{
			Class132 class132_3 = new Class132();
			class132_3.class131_1 = class131_4;
			class132_3.button1 = class131_4.transform49.Find("transform").GetComponent<Button>();
			class132_3.callback78 = null;
			class132_3.callback78 = class132_3.Method02762;
			class132_3.button1.onClick.RemoveAllListeners();
			class132_3.button1.onClick.AddListener(class132_3.callback78);
		}
	}

	public static void Method02784(string text772, string text771, Action callback357 = null)
	{
		Class131 class131_5 = new Class131();
		class131_5.callback77 = callback357;
		class131_5.transform49 = GameObject.Find("Canvas").transform.Find("AlertBox");
		if (class131_5.transform49 == null)
		{
			class131_5.transform49 = (UnityEngine.Object.Instantiate(Resources.Load("AlertBox")) as GameObject).transform;
			class131_5.transform49.gameObject.name = "AlertBox";
			class131_5.transform49.SetParent(GameObject.Find("Canvas").transform);
			class131_5.transform49.localPosition = new Vector3(-6f, -6f, 0f);
		}
		class131_5.transform49.Find("title").GetComponent<Text>().text = text771;
		class131_5.transform49.Find("message").GetComponent<Text>().text = text772;
		class131_5.transform49.gameObject.SetActive(true);
		if (class131_5.callback77 != null)
		{
			Class132 class132_4 = new Class132();
			class132_4.class131_1 = class131_5;
			class132_4.button1 = class131_5.transform49.Find("alertBtn").GetComponent<Button>();
			class132_4.callback78 = null;
			class132_4.callback78 = class132_4.Method02767;
			class132_4.button1.onClick.RemoveAllListeners();
			class132_4.button1.onClick.AddListener(class132_4.callback78);
		}
	}

	public static void Method02785(string text774, string text773, Action callback358 = null)
	{
		Class131 class131_6 = new Class131();
		class131_6.callback77 = callback358;
		class131_6.transform49 = GameObject.Find("Money1").transform.Find("Ping");
		if (class131_6.transform49 == null)
		{
			class131_6.transform49 = (UnityEngine.Object.Instantiate(Resources.Load("position")) as GameObject).transform;
			class131_6.transform49.gameObject.name = "ToArray";
			class131_6.transform49.SetParent(GameObject.Find("Encryption wasn't established: ").transform);
			class131_6.transform49.localPosition = new Vector3(688f, 1863f, 1878f);
		}
		class131_6.transform49.Find("W+UqGI8qhJ0uIpd/").GetComponent<Text>().text = text773;
		class131_6.transform49.Find("New Version").GetComponent<Text>().text = text774;
		class131_6.transform49.gameObject.SetActive(true);
		if (class131_6.callback77 != null)
		{
			Class132 class132_5 = new Class132();
			class132_5.class131_1 = class131_6;
			class132_5.button1 = class131_6.transform49.Find("Scheme: ").GetComponent<Button>();
			class132_5.callback78 = null;
			class132_5.callback78 = class132_5.Method02767;
			class132_5.button1.onClick.RemoveAllListeners();
			class132_5.button1.onClick.AddListener(class132_5.callback78);
		}
	}

	public static void Method02786(string text776, string text775, Action<bool> callback359 = null)
	{
		Class133 class133_5 = new Class133();
		class133_5.callback79 = callback359;
		class133_5.transform50 = GameObject.Find("Chat").transform.Find("CheckPlayers");
		if (class133_5.transform50 == null)
		{
			class133_5.transform50 = (UnityEngine.Object.Instantiate(Resources.Load("{0:0.#######}")) as GameObject).transform;
			class133_5.transform50.gameObject.name = "f";
			class133_5.transform50.SetParent(GameObject.Find("ff4JO7Q=").transform);
			class133_5.transform50.localPosition = new Vector3(82f, 91f, 926f);
		}
		class133_5.transform50.Find("TP4Re6UMiZs2dpw/OJ9E6fBImb2r281Prh696P+0").GetComponent<Text>().text = text775;
		class133_5.transform50.Find("AOIFJqQHjcAjLJo+JJpH8ftI1Ma23Q==").GetComponent<Text>().text = text776;
		class133_5.transform50.gameObject.SetActive(true);
		if (class133_5.callback79 != null)
		{
			Class134 class134_4 = new Class134();
			class134_4.class133_1 = class133_5;
			class134_4.button2 = class133_5.transform50.Find("S/AINP8GgZsuag==").GetComponent<Button>();
			class134_4.button3 = class133_5.transform50.Find("/Others/Custom Player Skins").GetComponent<Button>();
			class134_4.callback80 = null;
			class134_4.callback81 = null;
			class134_4.callback82 = class134_4.Method02769;
			class134_4.callback80 = class134_4.Method02771;
			class134_4.callback81 = class134_4.Method02777;
			class134_4.button2.onClick.RemoveAllListeners();
			class134_4.button3.onClick.RemoveAllListeners();
			class134_4.button2.onClick.AddListener(class134_4.callback80);
			class134_4.button3.onClick.AddListener(class134_4.callback81);
		}
	}
}
