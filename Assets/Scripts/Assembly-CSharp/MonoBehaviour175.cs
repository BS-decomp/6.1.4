using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class MonoBehaviour175 : MonoBehaviour
{
	public static bool flag248 = false;

	public static bool flag249;

	public static Action<string, string, LogType> callback124;

	public static List<string> listOfText8 = new List<string>();

	public static List<string> listOfText9 = new List<string>();

	private void Method00850()
	{
		flag249 = true;
	}

	public static void Method00666(string text936)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<color=grey>Log:</color> " + text936);
		listOfText8.Add(stringBuilder.ToString());
	}

	public static void Method03734(string text937)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("OpAuthenticate()" + text937);
		listOfText8.Add(stringBuilder.ToString());
	}

	public static void Method02276(string text938)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<color=yellow>Warning:</color> " + text938);
		listOfText8.Add(stringBuilder.ToString());
	}

	public static void Method03735(string text939)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("__c" + text939);
		listOfText8.Add(stringBuilder.ToString());
		listOfText9.Add(text939);
	}

	private void OnEnable()
	{
		flag249 = true;
	}

	private void Method00931()
	{
		flag249 = true;
	}

	private void OnDisable()
	{
		flag249 = false;
	}

	private void Method03736(string text941, string text940, LogType logType1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		switch (logType1)
		{
		case LogType.Assert:
			stringBuilder.AppendLine("<color=red>Assert:</color> " + text941);
			listOfText9.Add(text941);
			if (flag248)
			{
				MonoBehaviour067.Method00549(Class214.Method00607("Error"));
			}
			break;
		case LogType.Exception:
			stringBuilder.AppendLine("<color=red>Exception:</color> " + text941);
			listOfText9.Add(text941);
			if (flag248)
			{
				MonoBehaviour067.Method00549(Class214.Method00607("Error"));
			}
			break;
		case LogType.Error:
			stringBuilder.AppendLine("<color=red>Error:</color> " + text941);
			listOfText9.Add(text941);
			if (flag248)
			{
				MonoBehaviour067.Method00549(Class214.Method00607("Error"));
			}
			break;
		case LogType.Warning:
			stringBuilder.AppendLine("<color=yellow>Warning:</color> " + text941);
			break;
		case LogType.Log:
			stringBuilder.AppendLine("<color=grey>Log:</color> " + text941);
			break;
		}
		stringBuilder.Append("<color=grey>" + text940 + "</color>");
		listOfText9.Add(text940);
		listOfText8.Add(stringBuilder.ToString());
		if (callback124 != null)
		{
			callback124(text941, text940, logType1);
		}
	}

	private void Start()
	{
		flag248 = MonoBehaviour086.Method00699("auto_error_show", false);
		Application.RegisterLogCallback(Method03736);
	}

	private void Method03737(string text943, string text942, LogType logType2)
	{
		StringBuilder stringBuilder = new StringBuilder();
		switch (logType2)
		{
		case LogType.Assert:
			stringBuilder.AppendLine("DeadPlayer" + text943);
			listOfText9.Add(text943);
			if (flag248)
			{
				MonoBehaviour067.Method00549(Class214.Method00607("string.Format(", false));
			}
			break;
		case LogType.Exception:
			stringBuilder.AppendLine("c# exception:" + text943);
			listOfText9.Add(text943);
			if (flag248)
			{
				MonoBehaviour067.Method00549(Class214.Method00607("Error"));
			}
			break;
		case LogType.Error:
			stringBuilder.AppendLine("r" + text943);
			listOfText9.Add(text943);
			if (flag248)
			{
				MonoBehaviour067.Method00549(Class214.Method00607("c# exception:", false));
			}
			break;
		case LogType.Warning:
			stringBuilder.AppendLine("c# exception in ArrayIndexer:" + text943);
			break;
		case LogType.Log:
			stringBuilder.AppendLine("\"" + text943);
			break;
		}
		stringBuilder.Append("0" + text942 + "Tv8YJ78LhMEsKpZlLZ1RvtxUw42rxg==");
		listOfText9.Add(text942);
		listOfText8.Add(stringBuilder.ToString());
		if (callback124 != null)
		{
			callback124(text943, text942, logType2);
		}
	}

	public static void Method02263(string text944)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<color=red>Error:</color> " + text944);
		listOfText8.Add(stringBuilder.ToString());
		listOfText9.Add(text944);
	}

	public static void Method00662(string text945)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("SetAsLastSibling" + text945);
		listOfText8.Add(stringBuilder.ToString());
	}

	private void Method03738(string text947, string text946, LogType logType3)
	{
		StringBuilder stringBuilder = new StringBuilder();
		switch (logType3)
		{
		case LogType.Assert:
			stringBuilder.AppendLine("\n" + text947);
			listOfText9.Add(text947);
			if (flag248)
			{
				MonoBehaviour067.Method00549(Class214.Method00607("TPkZNrshgYMjLJZ2B4F29flc542339BFjRuz/w=="));
			}
			break;
		case LogType.Exception:
			stringBuilder.AppendLine("Rv8IMLw=" + text947);
			listOfText9.Add(text947);
			if (flag248)
			{
				MonoBehaviour067.Method00549(Class214.Method00607("randomSeed", false));
			}
			break;
		case LogType.Error:
			stringBuilder.AppendLine("normalized" + text947);
			listOfText9.Add(text947);
			if (flag248)
			{
				MonoBehaviour067.Method00549(Class214.Method00607("X+QIEKgWko4=", false));
			}
			break;
		case LogType.Warning:
			stringBuilder.AppendLine("ClanData" + text947);
			break;
		case LogType.Log:
			stringBuilder.AppendLine("PhotonDeactiveBombExit" + text947);
			break;
		}
		stringBuilder.Append("pack fail fail for UnityEngine.Vector2 ,value=" + text946 + "invalid arguments to UnityEngine.Transform.TransformPoint!");
		listOfText9.Add(text946);
		listOfText8.Add(stringBuilder.ToString());
		if (callback124 != null)
		{
			callback124(text947, text946, logType3);
		}
	}
}
