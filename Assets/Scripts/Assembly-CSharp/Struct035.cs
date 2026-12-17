public struct Struct035
{
	private string text278;

	public static Struct035 Struct035Prop1
	{
		get
		{
			return Method06999();
		}
	}

	public Struct035 Method06987()
	{
		return Method00212("orderBy", "$key");
	}

	public Struct035 Method06988(float number2928)
	{
		return Method00212("equalTo", number2928);
	}

	public Struct035 Method00212(string text1756, bool flag1377)
	{
		return Method00212(text1756 + "=" + flag1377);
	}

	public Struct035 Method00212(string text1757, int number2929)
	{
		return Method00212(text1757 + "=" + number2929);
	}

	public Struct035 Method00212(string text1759, string text1758)
	{
		return Method00212(text1759, text1758, true);
	}

	public Struct035 Method06989(string text1760)
	{
		return Method00212("endAt", text1760);
	}

	public Struct035 Method06990(string text1761)
	{
		return Method00212("Parameter levelId must be int or string!", text1761);
	}

	public Struct035 Method06988(long longValue62)
	{
		return Method00212("equalTo", longValue62);
	}

	public Struct035 Method06989(long longValue63)
	{
		return Method00212("endAt", longValue63);
	}

	public Struct035 Method06991(bool flag1378)
	{
		return Method00212("can not find the meta info for ", flag1378);
	}

	public Struct035 Method06992(int number2930)
	{
		return Method00212("\t", number2930);
	}

	public Struct035 Method06993(int number2931)
	{
		return Method00212("startAt", number2931);
	}

	public Struct035 Method06994()
	{
		return Method00212("print=silent");
	}

	public Struct035 Method05829(string text1762, long longValue64)
	{
		return Method00212(text1762 + "invalid arguments to UnityEngine.GameObject.AddComponent!" + longValue64);
	}

	public Struct035 Method06995()
	{
		return Method00212("orderBy", "$priority");
	}

	public Struct035 Method06993(string text1763)
	{
		return Method00212("startAt", text1763);
	}

	public Struct035 Method06996()
	{
		return Method00212("print=pretty");
	}

	public Struct035 Method06989(bool flag1379)
	{
		return Method00212("endAt", flag1379);
	}

	public Struct035 Method00212(string text1764)
	{
		if (!string.IsNullOrEmpty(text278))
		{
			text278 += "&";
		}
		text278 += text1764;
		return this;
	}

	public Struct035 Method06997(string text1765)
	{
		return Method00212(" ms", text1765);
	}

	public Struct035 Method06998(string text1766)
	{
		return Method00212("orderBy", text1766);
	}

	public static Struct035 Method06999()
	{
		return default(Struct035);
	}

	public Struct035 Method06988(string text1767)
	{
		return Method00212("equalTo", text1767);
	}

	public Struct035 Method07000(string text1768)
	{
		return Method00212("auth", text1768, false);
	}

	public override string ToString()
	{
		return text278;
	}

	public Struct035 Method06993(float number2932)
	{
		return Method00212("startAt", number2932);
	}

	public Struct035 Method07001()
	{
		return Method00212("shallow=true");
	}

	public Struct035 Method06988(bool flag1380)
	{
		return Method00212("equalTo", flag1380);
	}

	public Struct035 Method06993(bool flag1381)
	{
		return Method00212("startAt", flag1381);
	}

	public Struct035 Method07002(float number2933)
	{
		return Method00212("c# exception:", number2933);
	}

	public Struct035 Method06989(int number2934)
	{
		return Method00212("endAt", number2934);
	}

	public Struct035(string text1769)
	{
		text278 = text1769;
	}

	public Struct035 Method00212(string text1771, string text1770, bool flag1382)
	{
		if (flag1382)
		{
			return Method00212(text1771 + "=\"" + text1770 + "\"");
		}
		return Method00212(text1771 + "=" + text1770);
	}

	public Struct035 Method06989(float number2935)
	{
		return Method00212("endAt", number2935);
	}

	public Struct035 Method06988(int number2936)
	{
		return Method00212("equalTo", number2936);
	}

	public Struct035 Method07003(int number2937)
	{
		return Method00212("limitToFirst", number2937);
	}

	public Struct035 Method07004(int number2938)
	{
		return Method00212("limitToLast", number2938);
	}

	public Struct035 Method06993(long longValue65)
	{
		return Method00212("startAt", longValue65);
	}

	public Struct035 Method00212(string text1772, long longValue66)
	{
		return Method00212(text1772 + "=" + longValue66);
	}

	public Struct035 Method05828(string text1774, string text1773, bool flag1383)
	{
		if (flag1383)
		{
			return Method00212(text1774 + ") " + text1773 + "Error");
		}
		return Method00212(text1774 + "[vector3]" + text1773);
	}

	public Struct035 Method00212(string text1775, float number2939)
	{
		return Method00212(text1775 + "=" + number2939);
	}

	public Struct035 Method07005()
	{
		return Method00212("orderBy", "$value");
	}
}
