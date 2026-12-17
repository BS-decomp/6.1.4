using System;
using System.Diagnostics;
using UnityEngine;

public class JIJIIIJJJIJJIJJJJJIIIIJJJJIJIJJIJJIJIIIIJIIJJJI
{
	public static void IIJJIIJIIJIJJIJJJJIJIIJIJIJJIIJJJJJJIIIIIIIJIIJ(string IJJIJJJIJIIIIIJIJIIJIJJJJIJIIJJIIJIJJIJJIJJJJIJ, string JIJIIJIJJIIJJIJJJJJJIJIIIIJIIIIIIIIIJIJJIIJJJIJ, Action<string> IJJIIIIJJIJJJIIJJJJIIJIIJJJIJJJIJIJJJIIJJIJIIII, Action<string> IJJJJJIIJJIJIIIIJJJIJJIIIIIJJIJIJJIJIIJIJIJJIIJ)
	{
		if (Application.platform != (RuntimePlatform)71)
		{
			return;
		}
		Process process = new Process();
		process.StartInfo.FileName = IJJIJJJIJIIIIIJIJIIJIJJJJIJIIJJIIJIJJIJJIJJJJIJ;
		process.StartInfo.RedirectStandardInput = true;
		process.StartInfo.RedirectStandardOutput = false;
		process.StartInfo.RedirectStandardError = true;
		process.StartInfo.UseShellExecute = true;
		process.Start();
		process.StandardInput.WriteLine(JIJIIJIJJIIJJIJJJJJJIJIIIIJIIIIIIIIIJIJJIIJJJIJ);
		process.StandardInput.Flush();
		process.StandardInput.Close();
		process.WaitForExit();
		string text = process.StandardOutput.ReadToEnd();
		if (!string.IsNullOrEmpty(text))
		{
			if (IJJIIIIJJIJJJIIJJJJIIJIIJJJIJJJIJIJJJIIJJIJIIII != null)
			{
				IJJIIIIJJIJJJIIJJJJIIJIIJJJIJJJIJIJJJIIJJIJIIII(text);
			}
			return;
		}
		text = string.Empty;
		text = process.StandardError.ReadToEnd();
		if (!string.IsNullOrEmpty(text) && IJJJJJIIJJIJIIIIJJJIJJIIIIIJJIJIJJIJIIJIJIJJIIJ != null)
		{
			IJJJJJIIJJIJIIIIJJJIJJIIIIIJJIJIJJIJIIJIJIJJIIJ(text);
		}
	}

	public static void JJJIJIIJIJIIJIIJJIIIIJIJJJJIIJIJIIJJJIJJJIIIJII(string JIJIIJIJJIIJJIJJJJJJIJIIIIJIIIIIIIIIJIJJIIJJJIJ, Action<string> IJJIIIIJJIJJJIIJJJJIIJIIJJJIJJJIJIJJJIIJJIJIIII, Action<string> IJJJJJIIJJIJIIIIJJJIJJIIIIIJJIJIJJIJIIJIJIJJIIJ)
	{
		JJJIJIIJIJIIJIIJJIIIIJIJJJJIIJIJIIJJJIJJJIIIJII("sh", JIJIIJIJJIIJJIJJJJJJIJIIIIJIIIIIIIIIJIJJIIJJJIJ, IJJIIIIJJIJJJIIJJJJIIJIIJJJIJJJIJIJJJIIJJIJIIII, IJJJJJIIJJIJIIIIJJJIJJIIIIIJJIJIJJIJIIJIJIJJIIJ);
	}

	public static void JJIJIJIIJIJIIIJIIIJIIIJIJJJJJIIJJIIJIIIJJJJJJII(string IJJIJJJIJIIIIIJIJIIJIJJJJIJIIJJIIJIJJIJJIJJJJIJ, string JIJIIJIJJIIJJIJJJJJJIJIIIIJIIIIIIIIIJIJJIIJJJIJ, Action<string> IJJIIIIJJIJJJIIJJJJIIJIIJJJIJJJIJIJJJIIJJIJIIII, Action<string> IJJJJJIIJJIJIIIIJJJIJJIIIIIJJIJIJJIJIIJIJIJJIIJ)
	{
		if (Application.platform != (RuntimePlatform)(-23))
		{
			return;
		}
		Process process = new Process();
		process.StartInfo.FileName = IJJIJJJIJIIIIIJIJIIJIJJJJIJIIJJIIJIJJIJJIJJJJIJ;
		process.StartInfo.RedirectStandardInput = false;
		process.StartInfo.RedirectStandardOutput = false;
		process.StartInfo.RedirectStandardError = true;
		process.StartInfo.UseShellExecute = true;
		process.Start();
		process.StandardInput.WriteLine(JIJIIJIJJIIJJIJJJJJJIJIIIIJIIIIIIIIIJIJJIIJJJIJ);
		process.StandardInput.Flush();
		process.StandardInput.Close();
		process.WaitForExit();
		string text = process.StandardOutput.ReadToEnd();
		if (!string.IsNullOrEmpty(text))
		{
			if (IJJIIIIJJIJJJIIJJJJIIJIIJJJIJJJIJIJJJIIJJIJIIII != null)
			{
				IJJIIIIJJIJJJIIJJJJIIJIIJJJIJJJIJIJJJIIJJIJIIII(text);
			}
			return;
		}
		text = string.Empty;
		text = process.StandardError.ReadToEnd();
		if (!string.IsNullOrEmpty(text) && IJJJJJIIJJIJIIIIJJJIJJIIIIIJJIJIJJIJIIJIJIJJIIJ != null)
		{
			IJJJJJIIJJIJIIIIJJJIJJIIIIIJJIJIJJIJIIJIJIJJIIJ(text);
		}
	}

	public static void IIIIJIJJIIIJJIIJIJJIJIJIJJJJJJIIJJJJJJIIJIJJIIJ(string JIJIIJIJJIIJJIJJJJJJIJIIIIJIIIIIIIIIJIJJIIJJJIJ, Action<string> IJJIIIIJJIJJJIIJJJJIIJIIJJJIJJJIJIJJJIIJJIJIIII, Action<string> IJJJJJIIJJIJIIIIJJJIJJIIIIIJJIJIJJIJIIJIJIJJIIJ)
	{
		IJIIIIIIJIJIIJJJJJJJJIJIJJJIIIJIIIIJJIJJJIJIIJJ("RA", JIJIIJIJJIIJJIJJJJJJIJIIIIJIIIIIIIIIJIJJIIJJJIJ, IJJIIIIJJIJJJIIJJJJIIJIIJJJIJJJIJIJJJIIJJIJIIII, IJJJJJIIJJIJIIIIJJJIJJIIIIIJJIJIJJIJIIJIJIJJIIJ);
	}

	public static void JJJJIJJIJJJJJIIIIIIIIJJIIJIJJJIIJJIJJJJJJIIIIJI(string IJJIJJJIJIIIIIJIJIIJIJJJJIJIIJJIIJIJJIJJIJJJJIJ, string JIJIIJIJJIIJJIJJJJJJIJIIIIJIIIIIIIIIJIJJIIJJJIJ, Action<string> IJJIIIIJJIJJJIIJJJJIIJIIJJJIJJJIJIJJJIIJJIJIIII, Action<string> IJJJJJIIJJIJIIIIJJJIJJIIIIIJJIJIJJIJIIJIJIJJIIJ)
	{
		if (Application.platform != (RuntimePlatform)(-63))
		{
			return;
		}
		Process process = new Process();
		process.StartInfo.FileName = IJJIJJJIJIIIIIJIJIIJIJJJJIJIIJJIIJIJJIJJIJJJJIJ;
		process.StartInfo.RedirectStandardInput = true;
		process.StartInfo.RedirectStandardOutput = false;
		process.StartInfo.RedirectStandardError = true;
		process.StartInfo.UseShellExecute = true;
		process.Start();
		process.StandardInput.WriteLine(JIJIIJIJJIIJJIJJJJJJIJIIIIJIIIIIIIIIJIJJIIJJJIJ);
		process.StandardInput.Flush();
		process.StandardInput.Close();
		process.WaitForExit();
		string text = process.StandardOutput.ReadToEnd();
		if (!string.IsNullOrEmpty(text))
		{
			if (IJJIIIIJJIJJJIIJJJJIIJIIJJJIJJJIJIJJJIIJJIJIIII != null)
			{
				IJJIIIIJJIJJJIIJJJJIIJIIJJJIJJJIJIJJJIIJJIJIIII(text);
			}
			return;
		}
		text = string.Empty;
		text = process.StandardError.ReadToEnd();
		if (!string.IsNullOrEmpty(text) && IJJJJJIIJJIJIIIIJJJIJJIIIIIJJIJIJJIJIIJIJIJJIIJ != null)
		{
			IJJJJJIIJJIJIIIIJJJIJJIIIIIJJIJIJJIJIIJIJIJJIIJ(text);
		}
	}

	public static void JJJIJIIJIJIIJIIJJIIIIJIJJJJIIJIJIIJJJIJJJIIIJII(string IJJIJJJIJIIIIIJIJIIJIJJJJIJIIJJIIJIJJIJJIJJJJIJ, string JIJIIJIJJIIJJIJJJJJJIJIIIIJIIIIIIIIIJIJJIIJJJIJ, Action<string> IJJIIIIJJIJJJIIJJJJIIJIIJJJIJJJIJIJJJIIJJIJIIII, Action<string> IJJJJJIIJJIJIIIIJJJIJJIIIIIJJIJIJJIJIIJIJIJJIIJ)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		Process process = new Process();
		process.StartInfo.FileName = IJJIJJJIJIIIIIJIJIIJIJJJJIJIIJJIIJIJJIJJIJJJJIJ;
		process.StartInfo.RedirectStandardInput = true;
		process.StartInfo.RedirectStandardOutput = true;
		process.StartInfo.RedirectStandardError = true;
		process.StartInfo.UseShellExecute = false;
		process.Start();
		process.StandardInput.WriteLine(JIJIIJIJJIIJJIJJJJJJIJIIIIJIIIIIIIIIJIJJIIJJJIJ);
		process.StandardInput.Flush();
		process.StandardInput.Close();
		process.WaitForExit();
		string text = process.StandardOutput.ReadToEnd();
		if (!string.IsNullOrEmpty(text))
		{
			if (IJJIIIIJJIJJJIIJJJJIIJIIJJJIJJJIJIJJJIIJJIJIIII != null)
			{
				IJJIIIIJJIJJJIIJJJJIIJIIJJJIJJJIJIJJJIIJJIJIIII(text);
			}
			return;
		}
		text = string.Empty;
		text = process.StandardError.ReadToEnd();
		if (!string.IsNullOrEmpty(text) && IJJJJJIIJJIJIIIIJJJIJJIIIIIJJIJIJJIJIIJIJIJJIIJ != null)
		{
			IJJJJJIIJJIJIIIIJJJIJJIIIIIJJIJIJJIJIIJIJIJJIIJ(text);
		}
	}

	public static void IJIIIIIIJIJIIJJJJJJJJIJIJJJIIIJIIIIJJIJJJIJIIJJ(string IJJIJJJIJIIIIIJIJIIJIJJJJIJIIJJIIJIJJIJJIJJJJIJ, string JIJIIJIJJIIJJIJJJJJJIJIIIIJIIIIIIIIIJIJJIIJJJIJ, Action<string> IJJIIIIJJIJJJIIJJJJIIJIIJJJIJJJIJIJJJIIJJIJIIII, Action<string> IJJJJJIIJJIJIIIIJJJIJJIIIIIJJIJIJJIJIIJIJIJJIIJ)
	{
		if (Application.platform != (RuntimePlatform)73)
		{
			return;
		}
		Process process = new Process();
		process.StartInfo.FileName = IJJIJJJIJIIIIIJIJIIJIJJJJIJIIJJIIJIJJIJJIJJJJIJ;
		process.StartInfo.RedirectStandardInput = false;
		process.StartInfo.RedirectStandardOutput = true;
		process.StartInfo.RedirectStandardError = true;
		process.StartInfo.UseShellExecute = true;
		process.Start();
		process.StandardInput.WriteLine(JIJIIJIJJIIJJIJJJJJJIJIIIIJIIIIIIIIIJIJJIIJJJIJ);
		process.StandardInput.Flush();
		process.StandardInput.Close();
		process.WaitForExit();
		string text = process.StandardOutput.ReadToEnd();
		if (!string.IsNullOrEmpty(text))
		{
			if (IJJIIIIJJIJJJIIJJJJIIJIIJJJIJJJIJIJJJIIJJIJIIII != null)
			{
				IJJIIIIJJIJJJIIJJJJIIJIIJJJIJJJIJIJJJIIJJIJIIII(text);
			}
			return;
		}
		text = string.Empty;
		text = process.StandardError.ReadToEnd();
		if (!string.IsNullOrEmpty(text) && IJJJJJIIJJIJIIIIJJJIJJIIIIIJJIJIJJIJIIJIJIJJIIJ != null)
		{
			IJJJJJIIJJIJIIIIJJJIJJIIIIIJJIJIJJIJIIJIJIJJIIJ(text);
		}
	}

	public static void IIJJIIJJIIJJIIIJJIIIJJIIIIJJJJJIJJJIJIJIIJJJIJI(string JIJIIJIJJIIJJIJJJJJJIJIIIIJIIIIIIIIIJIJJIIJJJIJ, Action<string> IJJIIIIJJIJJJIIJJJJIIJIIJJJIJJJIJIJJJIIJJIJIIII, Action<string> IJJJJJIIJJIJIIIIJJJIJJIIIIIJJIJIJJIJIIJIJIJJIIJ)
	{
		JJJJIJJIJJJJJIIIIIIIIJJIIJIJJJIIJJIJJJJJJIIIIJI("c# exception:", JIJIIJIJJIIJJIJJJJJJIJIIIIJIIIIIIIIIJIJJIIJJJIJ, IJJIIIIJJIJJJIIJJJJIIJIIJJJIJJJIJIJJJIIJJIJIIII, IJJJJJIIJJIJIIIIJJJIJJIIIIIJJIJIJJIJIIJIJIJJIIJ);
	}
}
