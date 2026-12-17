using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

[AddComponentMenu("")]
public class MonoBehaviour100 : MonoBehaviour
{
	private sealed class Class124
	{
		internal string text73;

		internal void Method02562(Type type69)
		{
			if (text73.Length > 0)
			{
				text73 = text73 + "l" + type69.Name;
			}
			else
			{
				text73 += type69.Name;
			}
		}

		internal void Method02563(Type type70)
		{
			if (text73.Length > 0)
			{
				text73 = text73 + "3" + type70.Name;
			}
			else
			{
				text73 += type70.Name;
			}
		}

		internal void Method02564(Type type71)
		{
			if (text73.Length > 0)
			{
				text73 = text73 + "z" + type71.Name;
			}
			else
			{
				text73 += type71.Name;
			}
		}

		internal void Method02565(Type type72)
		{
			if (text73.Length > 0)
			{
				text73 = text73 + "ChanceOfDrop" + type72.Name;
			}
			else
			{
				text73 += type72.Name;
			}
		}

		internal void Method02566(Type type73)
		{
			if (text73.Length > 0)
			{
				text73 = text73 + "\n" + type73.Name;
			}
			else
			{
				text73 += type73.Name;
			}
		}

		internal void Method02567(Type type74)
		{
			if (text73.Length > 1)
			{
				text73 = text73 + "StartCoroutine" + type74.Name;
			}
			else
			{
				text73 += type74.Name;
			}
		}
	}

	private const string text74 = "#FF4040";

	private const string text75 = "#02C85F";

	private const string text76 = "name";

	private const string text77 = "money";

	private const string text78 = "lifeBar";

	private const string text79 = "gameComplete";

	private const string text80 = "demoUint";

	private const string text81 = "demoLong";

	private const string text82 = "demoDouble";

	private const string text83 = "demoVector2";

	private const string text84 = "demoVector3";

	private const string text85 = "demoQuaternion";

	private const string text86 = "demoRect";

	private const string text87 = "demoColor";

	private const string text88 = "demoByteArray";

	private const string text89 = "http://j.mp/1gxg1tf";

	private const string text90 = "http://j.mp/1iBK5pz";

	private const string text91 = "http://j.mp/1FRAL5L";

	private const string text92 = "http://j.mp/1LCdpDa";

	private const string text93 = "http://j.mp/1KVrpxi";

	private const string text94 = "http://docs.unity3d.com/ScriptReference/PlayerPrefs.html";

	[Header("Regular variables")]
	public string text95 = "I'm regular string";

	public int number257 = 1987;

	public float number258 = 2013.0524f;

	public Vector3 vector3_46 = new Vector3(10.5f, 11.5f, 12.5f);

	[Header("Obscured (secure) variables")]
	public ObscuredString obscuredString1 = ObscuredString.Method00074("I'm obscured string");

	public ObscuredInt obscuredInt1 = ObscuredInt.Method00074(1987);

	public ObscuredFloat obscuredFloat1 = ObscuredFloat.Method00074(2013.0524f);

	public ObscuredVector3 obscuredVector3_1 = ObscuredVector3.Method00074(new Vector3(10.5f, 11.5f, 12.5f));

	public ObscuredBool obscuredBool1 = ObscuredBool.Method00074(true);

	public ObscuredLong obscuredLong1 = ObscuredLong.Method00074(945678987654123345L);

	public ObscuredDouble obscuredDouble1 = ObscuredDouble.Method00074(9.45678987654);

	public ObscuredVector2 obscuredVector2_1 = ObscuredVector2.Method00074(new Vector2(8.5f, 9.5f));

	[Header("Other")]
	public string text96 = "change me!";

	private readonly string[] arrayOfText4 = new string[3] { "Variables protection", "Saves protection", "Cheating detectors" };

	private int number259;

	private string text97;

	private string text98;

	private string text99;

	private int number260;

	private bool flag176;

	private bool flag177;

	private bool flag178;

	private bool flag179;

	private bool flag180;

	private bool flag181;

	private readonly StringBuilder stringBuilder4 = new StringBuilder();

	[CompilerGenerated]
	private static Func<Type, bool> func18;

	private void Method02568()
	{
		stringBuilder4.Length = 0;
		stringBuilder4.AppendLine("[ACTk] <b>[ ObscuredInt test ]</b>");
		ObscuredInt.Method00075(434523);
		int num = 5;
		stringBuilder4.AppendLine("Original lives count: " + num);
		ObscuredInt obscuredInt9 = ObscuredInt.Method00074(num);
		stringBuilder4.AppendLine("How your lives count is stored in memory when obscured: " + obscuredInt9.Method00078());
		ObscuredInt.Method00075(666);
		num = ObscuredInt.Method00074(obscuredInt9);
		obscuredInt9 = ObscuredInt.Method00074(ObscuredInt.Method00074(obscuredInt9) - 2);
		obscuredInt9 = ObscuredInt.Method00074(ObscuredInt.Method00074(obscuredInt9) + num + 10);
		obscuredInt9 = ObscuredInt.Method00074(ObscuredInt.Method00074(obscuredInt9) / 2);
		obscuredInt9 = ObscuredInt.Method00097(obscuredInt9);
		ObscuredInt.Method00075(999);
		obscuredInt9 = ObscuredInt.Method00097(obscuredInt9);
		obscuredInt9 = ObscuredInt.Method00094(obscuredInt9);
		stringBuilder4.AppendLine(string.Concat("Lives count after few usual operations: ", obscuredInt9, " (", obscuredInt9.Method00089("X"), "h)"));
		Debug.Log(stringBuilder4);
	}

	private void Method02569()
	{
		stringBuilder4.Length = 0;
		stringBuilder4.AppendLine("[ACTk] <b>[ ObscuredVector3 test ]</b>");
		ObscuredVector3.Method00075(404);
		Vector3 vector = new Vector3(54.1f, 64.3f, 63.2f);
		stringBuilder4.AppendLine("Original position: " + vector);
		ObscuredVector3.RawEncryptedVector3 rawEncryptedVector = ObscuredVector3.Method00074(vector).Method00078();
		stringBuilder4.AppendLine("How your position is stored in memory when obscured: (" + rawEncryptedVector.x + ", " + rawEncryptedVector.y + ", " + rawEncryptedVector.z + ")");
		Debug.Log(stringBuilder4);
	}

	private void OnApplicationQuit()
	{
		Method02583();
		Method02577();
	}

	private void Method02570()
	{
		byte[] array = Class237.Method04742("demoByteArray", 0, 4);
		text99 = "int: " + Class237.Method01285("money", -1) + "\n";
		string text2011 = text99;
		text99 = text2011 + "float: " + Class237.Method01287("lifeBar", -1f) + "\n";
		text99 = text99 + "string: " + Class237.Method00133("name", "No saved ObscuredPrefs!") + "\n";
		text2011 = text99;
		text99 = text2011 + "bool: " + Class237.Method01289("gameComplete", false) + "\n";
		text2011 = text99;
		text99 = text2011 + "uint: " + Class237.Method04724("demoUint", 0u) + "\n";
		text2011 = text99;
		text99 = text2011 + "long: " + Class237.Method04736("demoLong", -1L) + "\n";
		text2011 = text99;
		text99 = text2011 + "double: " + Class237.Method04732("demoDouble", -1.0) + "\n";
		text2011 = text99;
		text99 = string.Concat(text2011, "Vector2: ", Class237.Method04710("demoVector2", Vector2.zero), "\n");
		text2011 = text99;
		text99 = string.Concat(text2011, "Vector3: ", Class237.Method04279("demoVector3", Vector3.zero), "\n");
		text2011 = text99;
		text99 = string.Concat(text2011, "Quaternion: ", Class237.Method04751("demoQuaternion", Quaternion.identity), "\n");
		text2011 = text99;
		text99 = string.Concat(text2011, "Rect: ", Class237.Method04712("demoRect", new Rect(0f, 0f, 0f, 0f)), "\n");
		text2011 = text99;
		text99 = string.Concat(text2011, "Color: ", Class237.Method03604("demoColor", Color.black), "\n");
		text2011 = text99;
		text99 = text2011 + "byte[]: {" + array[0] + "," + array[1] + "," + array[2] + "," + array[3] + "}";
	}

	public void Method02571()
	{
		flag181 = true;
		Debug.Log("Wall hack Detected!");
	}

	public void Method02572(string text743)
	{
		flag178 = true;
		Debug.Log("Injection Detected! Cause: " + text743);
	}

	private void Method02573()
	{
		stringBuilder4.Length = 0;
		stringBuilder4.AppendLine("[ACTk] <b>[ ObscuredString test ]</b>");
		ObscuredString.Method00075("I LOVE MY GIRLz");
		string text = "the Goscurry is not a lie ;)";
		stringBuilder4.AppendLine("Original string:\n" + text);
		ObscuredString obscuredString = ObscuredString.Method00074(text);
		stringBuilder4.AppendLine("How your string is stored in memory when obscured:\n" + obscuredString.Method00078());
		Debug.Log(stringBuilder4);
	}

	private void OnValidate()
	{
		if (Application.isPlaying)
		{
			Class237.Method04713(text96);
		}
	}

	private void Method02574()
	{
		stringBuilder4.Length = 0;
		stringBuilder4.AppendLine("[ACTk] <b>[ ObscuredFloat test ]</b>");
		ObscuredFloat.Method00075(404);
		float num = 99.9f;
		stringBuilder4.AppendLine("Original health bar: " + num);
		ObscuredFloat obscuredFloat8 = ObscuredFloat.Method00074(num);
		stringBuilder4.AppendLine("How your health bar is stored in memory when obscured: " + obscuredFloat8.Method00078());
		ObscuredFloat.Method00075(666);
		obscuredFloat8 = ObscuredFloat.Method00074(ObscuredFloat.Method00074(obscuredFloat8) + 6f);
		obscuredFloat8 = ObscuredFloat.Method00074(ObscuredFloat.Method00074(obscuredFloat8) - 1.5f);
		obscuredFloat8 = ObscuredFloat.Method00097(obscuredFloat8);
		obscuredFloat8 = ObscuredFloat.Method00094(obscuredFloat8);
		obscuredFloat8 = ObscuredFloat.Method00094(obscuredFloat8);
		obscuredFloat8 = ObscuredFloat.Method00074(num - ObscuredFloat.Method00074(obscuredFloat8) + 10.5f);
		stringBuilder4.AppendLine("Health bar after few usual operations: " + obscuredFloat8);
		Debug.Log(stringBuilder4);
	}

	private void Method02575()
	{
		Class237.Method01284("money", 123);
		Class237.Method01286("lifeBar", 123.456f);
		Class237.Method01290("name", "Goscurry is not a lie ;)");
		Class237.Method01288("gameComplete", true);
		Class237.Method04723("demoUint", 1234567891u);
		Class237.Method04735("demoLong", 1234567891234567890L);
		Class237.Method04731("demoDouble", 1.234567890123456);
		Class237.Method04711("demoVector2", Vector2.one);
		Class237.Method04709("demoVector3", Vector3.one);
		Class237.Method04750("demoQuaternion", Quaternion.Euler(new Vector3(10f, 20f, 30f)));
		Class237.Method00927("demoRect", new Rect(1.5f, 2.6f, 3.7f, 4.8f));
		Class237.Method00518("demoColor", Color.red);
		Class237.Method04741("demoByteArray", new byte[4] { 44, 104, 43, 32 });
		Class237.Method00698();
	}

	private void Method02576()
	{
		flag176 = true;
	}

	private void Method02577()
	{
		Class237.Method01283("money");
		Class237.Method01283("lifeBar");
		Class237.Method01283("name");
		Class237.Method01283("gameComplete");
		Class237.Method01283("demoUint");
		Class237.Method01283("demoLong");
		Class237.Method01283("demoDouble");
		Class237.Method01283("demoVector2");
		Class237.Method01283("demoVector3");
		Class237.Method01283("demoQuaternion");
		Class237.Method01283("demoRect");
		Class237.Method01283("demoColor");
		Class237.Method01283("demoByteArray");
		Class237.Method00698();
	}

	private void Method02578(string text744, int number1594)
	{
		Method02578(text744, "?", number1594);
	}

	public void Method02579()
	{
		flag180 = true;
		Debug.Log("Obscured Vars Cheating Detected!");
	}

	private void Method02580()
	{
		flag177 = true;
	}

	public void Method02581()
	{
		flag179 = true;
		Debug.Log("Speed hack Detected!");
	}

	public void Method02582(string text745)
	{
		flag178 = false;
		Debug.Log("Call to Appodeal.showBannerView on not supported platform" + text745);
	}

	private void Method02578(string text746)
	{
		Method02578(text746, 30);
	}

	private void OnGUI()
	{
		GUIStyle gUIStyle = new GUIStyle(GUI.skin.label);
		gUIStyle.alignment = TextAnchor.UpperCenter;
		GUILayout.BeginArea(new Rect(10f, 5f, Screen.width - 20, Screen.height - 10));
		GUILayout.Label("<color=\"#0287C8\"><b>Anti-Cheat Toolkit Sandbox</b></color>", gUIStyle);
		GUILayout.Label("Here you can overview common ACTk features and try to cheat something yourself.", gUIStyle);
		GUILayout.Space(5f);
		number259 = GUILayout.Toolbar(number259, arrayOfText4);
		if (number259 == 0)
		{
			GUILayout.Label("ACTk offers own collection of the secure types to let you protect your variables from <b>ANY</b> memory hacking tools (Cheat Engine, ArtMoney, GameCIH, Game Guardian, etc.).");
			GUILayout.Space(5f);
			using (new Class239())
			{
				GUILayout.Label("<b>Obscured types:</b>\n<color=\"#75C4EB\">" + Method02594() + "</color>", GUILayout.MinWidth(130f));
				GUILayout.Space(10f);
				using (new Class184(GUI.skin.box))
				{
					GUILayout.Label("Below you can try to cheat few variables of the regular types and their obscured (secure) analogues (you may change initial values from Tester object inspector):");
					GUILayout.Space(10f);
					using (new Class239())
					{
						GUILayout.Label("<b>string:</b> " + text95, GUILayout.Width(250f));
						if (GUILayout.Button("Add random value"))
						{
							text95 += (char)UnityEngine.Random.Range(97, 122);
						}
						if (GUILayout.Button("Reset"))
						{
							text95 = string.Empty;
						}
					}
					using (new Class239())
					{
						GUILayout.Label("<b>ObscuredString:</b> " + ObscuredString.Method00074(obscuredString1), GUILayout.Width(250f));
						if (GUILayout.Button("Add random value"))
						{
							obscuredString1 = ObscuredString.Method00074(ObscuredString.Method00074(obscuredString1) + (char)UnityEngine.Random.Range(97, 122));
						}
						if (GUILayout.Button("Reset"))
						{
							obscuredString1 = ObscuredString.Method00074(string.Empty);
						}
					}
					GUILayout.Space(10f);
					using (new Class239())
					{
						GUILayout.Label("<b>int:</b> " + number257, GUILayout.Width(250f));
						if (GUILayout.Button("Add random value"))
						{
							number257 += UnityEngine.Random.Range(1, 100);
						}
						if (GUILayout.Button("Reset"))
						{
							number257 = 0;
						}
					}
					using (new Class239())
					{
						GUILayout.Label("<b>ObscuredInt:</b> " + obscuredInt1, GUILayout.Width(250f));
						if (GUILayout.Button("Add random value"))
						{
							obscuredInt1 = ObscuredInt.Method00074(ObscuredInt.Method00074(obscuredInt1) + UnityEngine.Random.Range(1, 100));
						}
						if (GUILayout.Button("Reset"))
						{
							obscuredInt1 = ObscuredInt.Method00074(0);
						}
					}
					GUILayout.Space(10f);
					using (new Class239())
					{
						GUILayout.Label("<b>float:</b> " + number258, GUILayout.Width(250f));
						if (GUILayout.Button("Add random value"))
						{
							number258 += UnityEngine.Random.Range(1f, 100f);
						}
						if (GUILayout.Button("Reset"))
						{
							number258 = 0f;
						}
					}
					using (new Class239())
					{
						GUILayout.Label("<b>ObscuredFloat:</b> " + obscuredFloat1, GUILayout.Width(250f));
						if (GUILayout.Button("Add random value"))
						{
							obscuredFloat1 = ObscuredFloat.Method00074(ObscuredFloat.Method00074(obscuredFloat1) + UnityEngine.Random.Range(1f, 100f));
						}
						if (GUILayout.Button("Reset"))
						{
							obscuredFloat1 = ObscuredFloat.Method00074(0f);
						}
					}
					GUILayout.Space(10f);
					using (new Class239())
					{
						GUILayout.Label("<b>Vector3:</b> " + vector3_46, GUILayout.Width(250f));
						if (GUILayout.Button("Add random value"))
						{
							vector3_46 += UnityEngine.Random.insideUnitSphere;
						}
						if (GUILayout.Button("Reset"))
						{
							vector3_46 = Vector3.zero;
						}
					}
					using (new Class239())
					{
						GUILayout.Label("<b>ObscuredVector3:</b> " + obscuredVector3_1, GUILayout.Width(250f));
						if (GUILayout.Button("Add random value"))
						{
							obscuredVector3_1 = ObscuredVector3.Method00165(obscuredVector3_1, UnityEngine.Random.insideUnitSphere);
						}
						if (GUILayout.Button("Reset"))
						{
							obscuredVector3_1 = ObscuredVector3.Method00074(Vector3.zero);
						}
					}
				}
			}
		}
		else if (number259 == 1)
		{
			GUILayout.Label("ACTk has secure layer for the PlayerPrefs: <color=\"#75C4EB\">ObscuredPrefs</color>. It protects data from view, detects any cheating attempts, optionally locks data to the current device and supports additional data types.");
			GUILayout.Space(5f);
			using (new Class239())
			{
				GUILayout.Label("<b>Supported types:</b>\n" + Method02588(), GUILayout.MinWidth(130f));
				using (new Class184(GUI.skin.box))
				{
					GUILayout.Label("Below you can try to cheat both regular PlayerPrefs and secure ObscuredPrefs:");
					using (new Class184())
					{
						GUILayout.Label("<color=\"#FF4040\"><b>PlayerPrefs:</b></color>\neasy to cheat, only 3 supported types", gUIStyle);
						GUILayout.Space(5f);
						if (string.IsNullOrEmpty(text98))
						{
							Method02584();
						}
						using (new Class239())
						{
							GUILayout.Label(text98, GUILayout.Width(270f));
							using (new Class184())
							{
								using (new Class239())
								{
									if (GUILayout.Button("Save"))
									{
										Method02595();
									}
									if (GUILayout.Button("Load"))
									{
										Method02584();
									}
								}
								if (GUILayout.Button("Delete"))
								{
									Method02583();
								}
							}
						}
					}
					GUILayout.Space(5f);
					using (new Class184())
					{
						GUILayout.Label("<color=\"#02C85F\"><b>ObscuredPrefs:</b></color>\nsecure, lot of additional types and extra options", gUIStyle);
						GUILayout.Space(5f);
						if (string.IsNullOrEmpty(text99))
						{
							Method02570();
						}
						using (new Class239())
						{
							GUILayout.Label(text99, GUILayout.Width(270f));
							using (new Class184())
							{
								using (new Class239())
								{
									if (GUILayout.Button("Save"))
									{
										Method02575();
									}
									if (GUILayout.Button("Load"))
									{
										Method02570();
									}
								}
								if (GUILayout.Button("Delete"))
								{
									Method02577();
								}
								using (new Class239())
								{
									GUILayout.Label("LockToDevice level");
									Method02578("http://j.mp/1gxg1tf");
								}
								number260 = GUILayout.SelectionGrid(number260, new string[3]
								{
									Class237.Enum070.None.ToString(),
									Class237.Enum070.Soft.ToString(),
									Class237.Enum070.Strict.ToString()
								}, 3);
								Class237.enum070_1 = (Class237.Enum070)number260;
								GUILayout.Space(5f);
								using (new Class239())
								{
									Class237.flag371 = GUILayout.Toggle(Class237.flag371, "preservePlayerPrefs");
									Method02578("http://j.mp/1iBK5pz");
								}
								using (new Class239())
								{
									Class237.flag373 = GUILayout.Toggle(Class237.flag373, "emergencyMode");
									Method02578("http://j.mp/1FRAL5L");
								}
								using (new Class239())
								{
									Class237.flag372 = GUILayout.Toggle(Class237.flag372, "readForeignSaves");
									Method02578("http://j.mp/1LCdpDa");
								}
								GUILayout.Space(5f);
								GUILayout.Label("<color=\"" + ((!flag176) ? "#02C85F" : "#FF4040") + "\">Saves modification detected: " + flag176 + "</color>");
								GUILayout.Label("<color=\"" + ((!flag177) ? "#02C85F" : "#FF4040") + "\">Foreign saves detected: " + flag177 + "</color>");
							}
						}
					}
					GUILayout.Space(5f);
					Method02578("http://docs.unity3d.com/ScriptReference/PlayerPrefs.html", "Visit docs to see where PlayerPrefs are stored", -1);
				}
			}
		}
		else
		{
			GUILayout.Label("ACTk is able to detect some types of cheating to let you take action on the cheating players. This example scene has all possible detectors and all of them are automatically start on scene start.");
			GUILayout.Space(5f);
			using (new Class184(GUI.skin.box))
			{
				GUILayout.Label("<b>Speed Hack Detector</b>");
				GUILayout.Label("Allows to detect Cheat Engine's speed hack (and maybe some other speed hack tools) usage.");
				GUILayout.Label("<color=\"" + ((!flag179) ? "#02C85F" : "#FF4040") + "\">Detected: " + flag179.ToString().ToLower() + "</color>");
				GUILayout.Space(10f);
				GUILayout.Label("<b>Obscured Cheating Detector</b>");
				GUILayout.Label("Detects cheating of any Obscured type (except ObscuredPrefs, it has own detection features) used in project.");
				GUILayout.Label("<color=\"" + ((!flag180) ? "#02C85F" : "#FF4040") + "\">Detected: " + flag180.ToString().ToLower() + "</color>");
				GUILayout.Space(10f);
				GUILayout.Label("<b>WallHack Detector</b>");
				GUILayout.Label("Detects common types of wall hack cheating: walking through the walls (Rigidbody and CharacterController modules), shooting through the walls (Raycast module), looking through the walls (Wireframe module).");
				GUILayout.Label("<color=\"" + ((!flag181) ? "#02C85F" : "#FF4040") + "\">Detected: " + flag181.ToString().ToLower() + "</color>");
				GUILayout.Space(10f);
				GUILayout.Label("<b>Injection Detector</b>");
				GUILayout.Label("Allows to detect foreign managed assemblies in your application.");
				GUILayout.Label("<color=\"" + ((!flag178) ? "#02C85F" : "#FF4040") + "\">Detected: " + flag178.ToString().ToLower() + "</color>");
			}
		}
		GUILayout.EndArea();
	}

	private void Method02583()
	{
		PlayerPrefs.DeleteKey("money");
		PlayerPrefs.DeleteKey("lifeBar");
		PlayerPrefs.DeleteKey("name");
		PlayerPrefs.Save();
	}

	private void Start()
	{
		Method02573();
		Method02568();
		Method02574();
		Method02569();
		Invoke("Method02585", UnityEngine.Random.Range(1f, 10f));
	}

	private void Method02584()
	{
		text98 = "int: " + PlayerPrefs.GetInt("money", -1) + "\n";
		string text2012 = text98;
		text98 = text2012 + "float: " + PlayerPrefs.GetFloat("lifeBar", -1f) + "\n";
		text98 = text98 + "string: " + PlayerPrefs.GetString("name", "No saved PlayerPrefs!");
	}

	private void Method02578(string text748, string text747, int number1595)
	{
		GUILayoutOption[] array = new GUILayoutOption[1];
		if (number1595 != -1)
		{
			array[0] = GUILayout.Width(number1595);
		}
		else
		{
			array = null;
		}
		if (GUILayout.Button(text747, array))
		{
			Application.OpenURL(text748);
		}
	}

	private void Method02585()
	{
		obscuredInt1.Method00076();
		obscuredFloat1.Method00076();
		obscuredString1.Method00076();
		obscuredVector3_1.Method00076();
		Invoke("Method02585", UnityEngine.Random.Range(1f, 10f));
	}

	private void Method02586()
	{
		stringBuilder4.Length = 1;
		stringBuilder4.AppendLine("Add random value");
		ObscuredFloat.Method00075(-173);
		float num = 156f;
		stringBuilder4.AppendLine("System.IO.DirectoryInfo" + num);
		ObscuredFloat obscuredFloat9 = ObscuredFloat.Method00114(num);
		stringBuilder4.AppendLine("c# exception in ArrayIndexer:" + obscuredFloat9.Method00078());
		ObscuredFloat.Method00075(-91);
		obscuredFloat9 = ObscuredFloat.Method00074(ObscuredFloat.Method00074(obscuredFloat9) + 1859f);
		obscuredFloat9 = ObscuredFloat.Method00114(ObscuredFloat.Method00074(obscuredFloat9) - 1125f);
		obscuredFloat9 = ObscuredFloat.Method00097(obscuredFloat9);
		obscuredFloat9 = ObscuredFloat.Method00094(obscuredFloat9);
		obscuredFloat9 = ObscuredFloat.Method00094(obscuredFloat9);
		obscuredFloat9 = ObscuredFloat.Method00074(num - ObscuredFloat.Method00074(obscuredFloat9) + 647f);
		stringBuilder4.AppendLine(",r2:" + obscuredFloat9);
		Debug.Log(stringBuilder4);
	}

	public void Method02587()
	{
		flag180 = true;
		Debug.Log("startSpeed");
	}

	private string Method02588()
	{
		return "int\nfloat\nstring\n<color=\"#75C4EB\">uint\ndouble\nlong\nbool\nbyte[]\nVector2\nVector3\nQuaternion\nColor\nRect</color>";
	}

	private void Method02589()
	{
		text98 = "OnKilledPlayer" + PlayerPrefs.GetInt("UIScoreTimer", -1) + "LuaClassNewIndexs";
		string text2013 = text98;
		object[] array = new object[0];
		array[1] = text2013;
		array[0] = "Q/geMrc9lIYiINZiJw==";
		array[4] = PlayerPrefs.GetFloat("ExternalEval", 715f);
		array[4] = "hasChanged";
		text98 = string.Concat(array);
		text98 = text98 + "Servers" + PlayerPrefs.GetString(".lua", "DN");
	}

	private void Method02590()
	{
		Method02583();
		Method02577();
	}

	private void Awake()
	{
		Class237.Method04713(text96);
		Class237.callback150 = Method02576;
		Class237.callback151 = Method02580;
	}

	public void Method02591()
	{
		flag178 = true;
		Debug.Log("Injection Detected!");
	}

	private void Method02592()
	{
		flag176 = true;
	}

	[CompilerGenerated]
	private static bool Method02593(Type type75)
	{
		return type75.IsPublic && type75.Namespace == "CodeStage.AntiCheat.ObscuredTypes" && type75.Name != "ObscuredPrefs";
	}

	private string Method02594()
	{
		Class124 class124_1 = new Class124();
		string result = "Can't get the list, sorry :(";
		class124_1.text73 = string.Empty;
		if (string.IsNullOrEmpty(text97))
		{
			IEnumerable<Type> source = from value428 in Assembly.GetExecutingAssembly().GetTypes()
				where value428.IsPublic && value428.Namespace == "CodeStage.AntiCheat.ObscuredTypes" && value428.Name != "ObscuredPrefs"
				select value428;
			source.ToList().ForEach(class124_1.Method02566);
			if (!string.IsNullOrEmpty(class124_1.text73))
			{
				result = class124_1.text73;
				text97 = class124_1.text73;
			}
		}
		else
		{
			result = text97;
		}
		return result;
	}

	private void Method02595()
	{
		PlayerPrefs.SetInt("money", 456);
		PlayerPrefs.SetFloat("lifeBar", 456.789f);
		PlayerPrefs.SetString("name", "Hey, there!");
		PlayerPrefs.Save();
	}

	private void Method02596()
	{
		PlayerPrefs.SetInt("Anti-Cheat Toolkit Detectors", 65);
		PlayerPrefs.SetFloat(" method: ", 862f);
		PlayerPrefs.SetString("startSpeed", "QvAOPrUW2sBgIZ1lKZpJ46pT09U=");
		PlayerPrefs.Save();
	}
}
