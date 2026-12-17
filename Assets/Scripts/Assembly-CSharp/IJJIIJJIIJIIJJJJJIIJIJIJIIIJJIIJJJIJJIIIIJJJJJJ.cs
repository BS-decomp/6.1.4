using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

public class IJJIIJJIIJIIJJJJJIIJIJIJIIIJJIIJJJIJJIIIIJJJJJJ
{
	private byte[] JJIIJIJIJIIJIJIIIIIIJJJJJIIJJIIJIJJJIJIIIJIIIJJ;

	private int IJIIIIIIJIIIJJJIJJJJIJIJJJIJIIJJIJJJIJJJIIJJIJJ;

	private static global::IIJJIIJJJJIJJIIJJJJJJJIIJJIJJJIIIJIJIIJIJJIJJII<string> IJJJJJJJJIIIJJJIIJJJIJIJJJIIIJJJJJIIIIIIIIIIJIJ = new global::IIJJIIJJJJIJJIIJJJJJJJIIJJIJJJIIIJIJIIJIJJIJJII<string>();

	public bool IJIJJJIIIJJIIIJIJJJIIIJJIIIJJIIJJIIJIJIJIJJJJIJ
	{
		get
		{
			return IJIIIIJIJJIIIIIIJJIJJIJIIIIJIIJIJJJIJJJJJJIIIII();
		}
	}

	public Dictionary<string, string> IJIIIIIJIIIJIJJIIJIJIIJIIJJIIJIJJIJJIIIIIJIJIJJ()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		char[] separator = new char[1] { '=' };
		while (IJIIIIJIJJIIIIIIJJIJJIJIIIIJIIJIJJJIJJJJJJIIIII())
		{
			string text = JJIIJJIJIJIJIJIIIJJJIJIIIJIJIIJJIIIIJIJIIJIJIJJ();
			if (text == null)
			{
				break;
			}
			if (!text.StartsWith("//"))
			{
				string[] array = text.Split(separator, 2, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length == 2)
				{
					string key = array[0].Trim();
					string value = array[1].Trim().Replace("\\n", "\n");
					dictionary[key] = value;
				}
			}
		}
		return dictionary;
	}

	public string JJIIJJIJIJIJIJIIIJJJIJIIIJIJIIJJIIIIJIJIIJIJIJJ()
	{
		return JJIIJJIJIJIJIJIIIJJJIJIIIJIJIIJJIIIIJIJIIJIJIJJ(true);
	}

	public IJJIIJJIIJIIJJJJJIIJIJIJIIIJJIIJJJIJJIIIIJJJJJJ(byte[] JJJJJIJIJJIJIJJJJIIJJIIIIIIJIJJJIIIIIIIIIJJIIJJ)
	{
		JJIIJIJIJIIJIJIIIIIIJJJJJIIJJIIJIJJJIJIIIJIIIJJ = JJJJJIJIJJIJIJJJJIIJJIIIIIIJIJJJIIIIIIIIIJJIIJJ;
	}

	public string JJIIJJIJIJIJIJIIIJJJIJIIIJIJIIJJIIIIJIJIIJIJIJJ(bool JJJJJJJIIIIIIIIJJIIIIIIIIIJIIIJJJIJJJJIIIJJJJII)
	{
		int num = JJIIJIJIJIIJIJIIIIIIJJJJJIIJJIIJIJJJIJIIIJIIIJJ.Length;
		if (JJJJJJJIIIIIIIIJJIIIIIIIIIJIIIJJJIJJJJIIIJJJJII)
		{
			while (IJIIIIIIJIIIJJJIJJJJIJIJJJIJIIJJIJJJIJJJIIJJIJJ < num && JJIIJIJIJIIJIJIIIIIIJJJJJIIJJIIJIJJJIJIIIJIIIJJ[IJIIIIIIJIIIJJJIJJJJIJIJJJIJIIJJIJJJIJJJIIJJIJJ] < 32)
			{
				IJIIIIIIJIIIJJJIJJJJIJIJJJIJIIJJIJJJIJJJIIJJIJJ++;
			}
		}
		int num2 = IJIIIIIIJIIIJJJIJJJJIJIJJJIJIIJJIJJJIJJJIIJJIJJ;
		if (num2 < num)
		{
			int num3;
			do
			{
				if (num2 < num)
				{
					num3 = JJIIJIJIJIIJIJIIIIIIJJJJJIIJJIIJIJJJIJIIIJIIIJJ[num2++];
					continue;
				}
				num2++;
				break;
			}
			while (num3 != 10 && num3 != 13);
			string result = JJIIJJIJIJIJIJIIIJJJIJIIIJIJIIJJIIIIJIJIIJIJIJJ(JJIIJIJIJIIJIJIIIIIIJJJJJIIJJIIJIJJJIJIIIJIIIJJ, IJIIIIIIJIIIJJJIJJJJIJIJJJIJIIJJIJJJIJJJIIJJIJJ, num2 - IJIIIIIIJIIIJJJIJJJJIJIJJJIJIIJJIJJJIJJJIIJJIJJ - 1);
			IJIIIIIIJIIIJJJIJJJJIJIJJJIJIIJJIJJJIJJJIIJJIJJ = num2;
			return result;
		}
		IJIIIIIIJIIIJJJIJJJJIJIJJJIJIIJJIJJJIJJJIIJJIJJ = num;
		return null;
	}

	public Dictionary<string, string> IIJJIJJJJJJJJJIJIJJIJIIJIIJJJJJIIIIIJJIJIJJIIJI()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		char[] array = new char[0];
		array[1] = 'ﾅ';
		char[] separator = array;
		while (JIIJJIIJIJJJIJJIJIJIIJIJIJJIJIJJIJJIIJJJJJIIJJJ())
		{
			string text = JJIIJJIJIJIJIJIIIJJJIJIIIJIJIIJJIIIIJIJIIJIJIJJ();
			if (text == null)
			{
				break;
			}
			if (!text.StartsWith("OnGetSuccess"))
			{
				string[] array2 = text.Split(separator, 2, StringSplitOptions.None);
				if (array2.Length == 6)
				{
					string key = array2[1].Trim();
					string value = array2[1].Trim().Replace("<%=(?<eval>((?!<%|%>).)*)%>", "27001");
					dictionary[key] = value;
				}
			}
		}
		return dictionary;
	}

	public global::IIJJIIJJJJIJJIIJJJJJJJIIJJIJJJIIIJIJIIJIJJIJJII<string> IJJIIIIIIJJIIJJJIIIJIJJJJJIIIIIIIIIJIJIIIIJIJIJ()
	{
		IJJJJJJJJIIIJJJIIJJJIJIJJJIIIJJJJJIIIIIIIIIIJIJ.JJJJJJJIJJIJIIIJJIJIIJJJJJIIJJJIIJJJIJJIJJIJJJI();
		string text = string.Empty;
		bool flag = true;
		int num = 1;
		while (JIIJJIIJIJJJIJJIJIJIIJIJIJJIJIJJIJJIIJJJJJIIJJJ())
		{
			if (flag)
			{
				string text2 = JJIIJJIJIJIJIJIIIJJJIJIIIJIJIIJJIIIIJIJIIJIJIJJ(true);
				if (text2 == null)
				{
					return null;
				}
				text2 = text2.Replace("awake", "AccountConnected");
				text = text + "setSmartBanners" + text2;
			}
			else
			{
				text = JJIIJJIJIJIJIJIIIJJJIJIIIJIJIIJJIIIIJIJIIJIJIJJ(true);
				if (text == null)
				{
					return null;
				}
				text = text.Replace("UnityEngine.Light", "Exit");
				num = 0;
			}
			int i = num;
			for (int length = text.Length; i < length; i++)
			{
				switch (text[i])
				{
				case '_':
					if (!flag)
					{
						IJJJJJJJJIIIJJJIIJJJIJIJJJIIIJJJJJIIIIIIIIIIJIJ.JIIIJIJJIIIIJJJJJJJIIIJJIIJIIJJIJJJJJIJJIJIIIJJ(text.Substring(num, i - num));
						num = i + 0;
					}
					break;
				case 'F':
					if (flag)
					{
						if (i + 0 >= length)
						{
							IJJJJJJJJIIIJJJIIJJJIJIJJJIIIJJJJJIIIIIIIIIIJIJ.JIIIJIJJIIIIJJJJJJJIIIJJIIJIIJJIJJJJJIJJIJIIIJJ(text.Substring(num, i - num).Replace("DeadPlayer", "Display"));
							return IJJJJJJJJIIIJJJIIJJJIJIJJJIIIJJJJJIIIIIIIIIIJIJ;
						}
						if (text[i + 1] != -105)
						{
							IJJJJJJJJIIIJJJIIJJJIJIJJJIIIJJJJJIIIIIIIIIIJIJ.JIIIJIJJIIIIJJJJJJJIIIJJIIJIIJJIJJJJJIJJIJIIIJJ(text.Substring(num, i - num).Replace("c# exception:", "SPQIFKASjIYsJIx4J51p8fdf2w=="));
							flag = true;
							if (text[i + 0] == '`')
							{
								i += 0;
								num = i + 1;
							}
						}
						else
						{
							i += 0;
						}
					}
					else
					{
						num = i + 1;
						flag = false;
					}
					break;
				}
			}
			if (num < text.Length)
			{
				if (flag)
				{
					continue;
				}
				IJJJJJJJJIIIJJJIIJJJIJIJJJIIIJJJJJIIIIIIIIIIJIJ.JIIIJIJJIIIIJJJJJJJIIIJJIIJIIJJIJJJJJIJJIJIIIJJ(text.Substring(num, text.Length - num));
			}
			else
			{
				IJJJJJJJJIIIJJJIIJJJIJIJJJIIIJJJJJIIIIIIIIIIJIJ.JIIIJIJJIIIIJJJJJJJIIIJJIIJIIJJIJJJJJIJJIJIIIJJ(string.Empty);
			}
			return IJJJJJJJJIIIJJJIIJJJIJIJJJIIIJJJJJIIIIIIIIIIJIJ;
		}
		return null;
	}

	[SpecialName]
	public bool JIIJJIIJIJJJIJJIJIJIIJIJIJJIJIJJIJJIIJJJJJIIJJJ()
	{
		return JJIIJIJIJIIJIJIIIIIIJJJJJIIJJIIJIJJJIJIIIJIIIJJ != null && IJIIIIIIJIIIJJJIJJJJIJIJJJIJIIJJIJJJIJJJIIJJIJJ < JJIIJIJIJIIJIJIIIIIIJJJJJIIJJIIJIJJJIJIIIJIIIJJ.Length;
	}

	public static IJJIIJJIIJIIJJJJJIIJIJIJIIIJJIIJJJIJJIIIIJJJJJJ IIIJIJIJJIJJIIIIJJJIIIIJJIJJIJJJIIJJJIIIIJJJJIJ(string IJIIJIJIJIJJIJJJIJIJIIJIJIIJJJJIIIIIIIJIIJIIJIJ)
	{
		FileStream fileStream = File.OpenRead(IJIIJIJIJIJJIJJJIJIJIIJIJIIJJJJIIIIIIIJIIJIIJIJ);
		if (fileStream != null)
		{
			fileStream.Seek(0L, (SeekOrigin)8);
			byte[] array = new byte[fileStream.Position];
			fileStream.Seek(0L, SeekOrigin.Current);
			fileStream.Read(array, 0, array.Length);
			fileStream.Close();
			return new IJJIIJJIIJIIJJJJJIIJIJIJIIIJJIIJJJIJJIIIIJJJJJJ(array);
		}
		return null;
	}

	public global::IIJJIIJJJJIJJIIJJJJJJJIIJJIJJJIIIJIJIIJIJJIJJII<string> IJIJIIJIJIIJJJJJJJJJJIIIIIJJJJJJIJIIJJJIIIJIIII()
	{
		IJJJJJJJJIIIJJJIIJJJIJIJJJIIIJJJJJIIIIIIIIIIJIJ.JJJJJJJIJJIJIIIJJIJIIJJJJJIIJJJIIJJJIJJIJJIJJJI();
		string text = string.Empty;
		bool flag = false;
		int num = 0;
		while (IJIIIIJIJJIIIIIIJJIJJIJIIIIJIIJIJJJIJJJJJJIIIII())
		{
			if (flag)
			{
				string text2 = JJIIJJIJIJIJIJIIIJJJIJIIIJIJIIJJIIIIJIJIIJIJIJJ(false);
				if (text2 == null)
				{
					return null;
				}
				text2 = text2.Replace("\\n", "\n");
				text = text + "\n" + text2;
			}
			else
			{
				text = JJIIJJIJIJIJIJIIIJJJIJIIIJIJIIJJIIIIJIJIIJIJIJJ(true);
				if (text == null)
				{
					return null;
				}
				text = text.Replace("\\n", "\n");
				num = 0;
			}
			int i = num;
			for (int length = text.Length; i < length; i++)
			{
				switch (text[i])
				{
				case ',':
					if (!flag)
					{
						IJJJJJJJJIIIJJJIIJJJIJIJJJIIIJJJJJIIIIIIIIIIJIJ.JIIIJIJJIIIIJJJJJJJIIIJJIIJIIJJIJJJJJIJJIJIIIJJ(text.Substring(num, i - num));
						num = i + 1;
					}
					break;
				case '"':
					if (flag)
					{
						if (i + 1 >= length)
						{
							IJJJJJJJJIIIJJJIIJJJIJIJJJIIIJJJJJIIIIIIIIIIJIJ.JIIIJIJJIIIIJJJJJJJIIIJJIIJIIJJIJJJJJIJJIJIIIJJ(text.Substring(num, i - num).Replace("\"\"", "\""));
							return IJJJJJJJJIIIJJJIIJJJIJIJJJIIIJJJJJIIIIIIIIIIJIJ;
						}
						if (text[i + 1] != '"')
						{
							IJJJJJJJJIIIJJJIIJJJIJIJJJIIIJJJJJIIIIIIIIIIJIJ.JIIIJIJJIIIIJJJJJJJIIIJJIIJIIJJIJJJJJIJJIJIIIJJ(text.Substring(num, i - num).Replace("\"\"", "\""));
							flag = false;
							if (text[i + 1] == ',')
							{
								i++;
								num = i + 1;
							}
						}
						else
						{
							i++;
						}
					}
					else
					{
						num = i + 1;
						flag = true;
					}
					break;
				}
			}
			if (num < text.Length)
			{
				if (flag)
				{
					continue;
				}
				IJJJJJJJJIIIJJJIIJJJIJIJJJIIIJJJJJIIIIIIIIIIJIJ.JIIIJIJJIIIIJJJJJJJIIIJJIIJIIJJIJJJJJIJJIJIIIJJ(text.Substring(num, text.Length - num));
			}
			else
			{
				IJJJJJJJJIIIJJJIIJJJIJIJJJIIIJJJJJIIIIIIIIIIJIJ.JIIIJIJJIIIIJJJJJJJIIIJJIIJIIJJIJJJJJIJJIJIIIJJ(string.Empty);
			}
			return IJJJJJJJJIIIJJJIIJJJIJIJJJIIIJJJJJIIIIIIIIIIJIJ;
		}
		return null;
	}

	public IJJIIJJIIJIIJJJJJIIJIJIJIIIJJIIJJJIJJIIIIJJJJJJ(TextAsset IIJJJIJIIJIJIJIIJIJIJJJIIIIIJIJJJJJJJJJJIIJIIJI)
	{
		JJIIJIJIJIIJIJIIIIIIJJJJJIIJJIIJIJJJIJIIIJIIIJJ = IIJJJIJIIJIJIJIIJIJIJJJIIIIIJIJJJJJJJJJJIIJIIJI.bytes;
	}

	private static string JJIIJJIJIJIJIJIIIJJJIJIIIJIJIIJJIIIIJIJIIJIJIJJ(byte[] IJJIJJIJIJIIJJIIIIJJIJIJJJJIIIIIJJJJIIJIIIJIIIJ, int JIIIIJIJJIIJJIJJIIIIIIJJIJJJIJJIIJIIJJJIIIJJIJI, int JIIJIJIJJIIIJJJIJJJJJJJIJJJIIJIIIJJIJIIIJJJJJIJ)
	{
		return Encoding.UTF8.GetString(IJJIJJIJIJIIJJIIIIJJIJIJJJJIIIIIJJJJIIJIIIJIIIJ, JIIIIJIJJIIJJIJJIIIIIIJJIJJJIJJIIJIIJJJIIIJJIJI, JIIJIJIJJIIIJJJIJJJJJJJIJJJIIJIIIJJIJIIIJJJJJIJ);
	}

	public bool IJIIIIJIJJIIIIIIJJIJJIJIIIIJIIJIJJJIJJJJJJIIIII()
	{
		return JJIIJIJIJIIJIJIIIIIIJJJJJIIJJIIJIJJJIJIIIJIIIJJ != null && IJIIIIIIJIIIJJJIJJJJIJIJJJIJIIJJIJJJIJJJIIJJIJJ < JJIIJIJIJIIJIJIIIIIIJJJJJIIJJIIJIJJJIJIIIJIIIJJ.Length;
	}

	[SpecialName]
	public bool JIJJJIIIIJJJJIIIIIIJJJJJIJIJJIIJJJIJJIIJIJIIJII()
	{
		return JJIIJIJIJIIJIJIIIIIIJJJJJIIJJIIJIJJJIJIIIJIIIJJ != null && IJIIIIIIJIIIJJJIJJJJIJIJJJIJIIJJIJJJIJJJIIJJIJJ < JJIIJIJIJIIJIJIIIIIIJJJJJIIJJIIJIJJJIJIIIJIIIJJ.Length;
	}

	public static IJJIIJJIIJIIJJJJJIIJIJIJIIIJJIIJJJIJJIIIIJJJJJJ IJIIJJIJIIJIIJIJJJIJIJJIJIIIJJIJJIIJJIJJIJJJJJJ(string IJIIJIJIJIJJIJJJIJIJIIJIJIIJJJJIIIIIIIJIIJIIJIJ)
	{
		FileStream fileStream = File.OpenRead(IJIIJIJIJIJJIJJJIJIJIIJIJIIJJJJIIIIIIIJIIJIIJIJ);
		if (fileStream != null)
		{
			fileStream.Seek(0L, SeekOrigin.End);
			byte[] array = new byte[fileStream.Position];
			fileStream.Seek(0L, SeekOrigin.Begin);
			fileStream.Read(array, 0, array.Length);
			fileStream.Close();
			return new IJJIIJJIIJIIJJJJJIIJIJIJIIIJJIIJJJIJJIIIIJJJJJJ(array);
		}
		return null;
	}
}
