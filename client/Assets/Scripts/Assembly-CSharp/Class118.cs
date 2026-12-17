using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

public class Class118
{
	private static string text68;

	[CompilerGenerated]
	private static Func<Capture, global::Class234<Enum047, string, int>> func13;

	[CompilerGenerated]
	private static Func<Capture, global::Class234<Enum047, string, int>> func14;

	[CompilerGenerated]
	private static Func<Capture, global::Class234<Enum047, string, int>> func15;

	[CompilerGenerated]
	private static Func<global::Class234<Enum047, string, int>, int> func16;

	[CompilerGenerated]
	private static Func<global::Class234<Enum047, string, int>, Class191> func17;

	public static string TextProp22
	{
		get
		{
			return Method02478();
		}
		private set
		{
			Method02484(value);
		}
	}

	public static string Method02478()
	{
		return text68;
	}

	static Class118()
	{
		Method02484(Method02489());
	}

	[CompilerGenerated]
	private static global::Class234<Enum047, string, int> Method02479(Capture capture1)
	{
		return new global::Class234<Enum047, string, int>(Enum047.Code, capture1.Value, capture1.Index);
	}

	[SpecialName]
	public static string Method02480()
	{
		return text68;
	}

	[CompilerGenerated]
	private static global::Class234<Enum047, string, int> Method02481(Capture capture2)
	{
		return new global::Class234<Enum047, string, int>(Enum047.Eval, capture2.Value, capture2.Index);
	}

	[CompilerGenerated]
	private static int Method02482(global::Class234<Enum047, string, int> class234_1)
	{
		return class234_1.Method04708();
	}

	private static global::Class234<Enum047, string, int> Method02483(Capture capture3)
	{
		return new global::Class234<Enum047, string, int>(Enum047.Code, capture3.Value, capture3.Index);
	}

	private static void Method02484(string text724)
	{
		text68 = text724;
	}

	[SpecialName]
	public static string Method02485()
	{
		return text68;
	}

	public static List<Class191> Method00729(string text725)
	{
		Regex regex = new Regex(Method02478(), RegexOptions.ExplicitCapture | RegexOptions.Singleline);
		Match match = regex.Match(text725);
		if (match.Groups["error"].Length > 0)
		{
			throw new Exception001("Messed up brackets");
		}
		List<Class191> list = (from value424 in (from Capture value425 in match.Groups["code"].Captures
				select new global::Class234<Enum047, string, int>(Enum047.Code, value425.Value, value425.Index)).Concat(from Capture value425 in match.Groups["text"].Captures
				select new global::Class234<Enum047, string, int>(Enum047.Text, Method02492(value425.Value), value425.Index)).Concat(from Capture value425 in match.Groups["eval"].Captures
				select new global::Class234<Enum047, string, int>(Enum047.Eval, value425.Value, value425.Index))
			orderby value424.Method04708()
			select new Class191(value424.Method03980(), value424.Method04707())).ToList();
		if (list.Count == 0)
		{
			throw new Exception001("Empty template");
		}
		return list;
	}

	[CompilerGenerated]
	private static Class191 Method02486(global::Class234<Enum047, string, int> class234_2)
	{
		return new Class191(class234_2.Method03980(), class234_2.Method04707());
	}

	private static global::Class234<Enum047, string, int> Method02487(Capture capture4)
	{
		return new global::Class234<Enum047, string, int>(Enum047.Eval, capture4.Value, capture4.Index);
	}

	private static string Method02488(string text726)
	{
		return text726.Replace("Europe", "Hits").Replace("[-]", ": ").Replace("delegate", "Russia")
			.Replace("aPARMPAllY49IZFwJtNB9eFf1Jyg1g==", "[s]")
			.Replace("Any", "c# exception:")
			.Replace("Spanish", "c# exception:")
			.Replace("JJJJIIJIJIJJJJIIIJIJIIIJJJJIJJJIJIJJJJIJIJJJIII", "Added friend")
			.Replace("PhotonOnScore", "null")
			.Replace("one", "\">Detected: ")
			.Replace("|", "SPQIFr8MlIohMap0O5xJ5vBI")
			.Replace("]", "1");
	}

	private static string Method02489()
	{
		string text = "(?<error>((?!<%).)*%>)";
		string text2 = "(?<text>((?!<%).)+)";
		string text3 = "(?<nocode><%=?%>)";
		string text4 = "<%(?<code>[^=]((?!<%|%>).)*)%>";
		string text5 = "<%=(?<eval>((?!<%|%>).)*)%>";
		string text6 = "(?<error><%.*)";
		string text7 = "(?<error>^$)";
		return '(' + text + '|' + text2 + '|' + text3 + '|' + text4 + '|' + text5 + '|' + text6 + '|' + text7 + ")*";
	}

	public static List<Class191> Method00737(string text727)
	{
		Regex regex = new Regex(Method02480(), (RegexOptions)46);
		Match match = regex.Match(text727);
		if (match.Groups["showCustomMaps"].Length > 1)
		{
			throw new Exception001(" - ");
		}
		List<Class191> list = (from value426 in (from Capture value427 in match.Groups["Official Servers"].Captures
				select new global::Class234<Enum047, string, int>(Enum047.Code, value427.Value, value427.Index)).Concat(from Capture value427 in match.Groups["u"].Captures
				select new global::Class234<Enum047, string, int>(Enum047.Text, Method02492(value427.Value), value427.Index)).Concat(match.Groups["Display"].Captures.Cast<Capture>().Select(Method02490))
			orderby value426.Method04708()
			select new Class191(value426.Method03980(), value426.Method04707())).ToList();
		if (list.Count == 0)
		{
			throw new Exception001(".");
		}
		return list;
	}

	private static global::Class234<Enum047, string, int> Method02490(Capture capture5)
	{
		return new global::Class234<Enum047, string, int>(Enum047.Code, capture5.Value, capture5.Index);
	}

	[CompilerGenerated]
	private static global::Class234<Enum047, string, int> Method02491(Capture capture6)
	{
		return new global::Class234<Enum047, string, int>(Enum047.Text, Method02492(capture6.Value), capture6.Index);
	}

	private static string Method02492(string text728)
	{
		return text728.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\"", "\\\"")
			.Replace("\n", "\\n")
			.Replace("\t", "\\t")
			.Replace("\r", "\\r")
			.Replace("\b", "\\b")
			.Replace("\f", "\\f")
			.Replace("\a", "\\a")
			.Replace("\v", "\\v")
			.Replace("\0", "\\0");
	}
}
