using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Prime31;

public class Class323
{
	public enum Enum086
	{
		Purchased = 0,
		Canceled = 1,
		Refunded = 2
	}

	private string text250;

	private string text251;

	private string text252;

	private string text253;

	private string text254;

	private string text255;

	private long longValue12;

	private Enum086 enum086_1;

	private string text256;

	private string text257;

	private string text258;

	public string TextProp58
	{
		get
		{
			return Method06193();
		}
		private set
		{
			Method06196(value);
		}
	}

	public string TextProp59
	{
		get
		{
			return Method06204();
		}
		private set
		{
			Method06197(value);
		}
	}

	public string TextProp60
	{
		get
		{
			return Method06191();
		}
		private set
		{
			Method06206(value);
		}
	}

	public string TextProp61
	{
		get
		{
			return Method03973();
		}
		private set
		{
			Method03972(value);
		}
	}

	public string TextProp62
	{
		get
		{
			return Method06194();
		}
		private set
		{
			Method06208(value);
		}
	}

	public string TextProp63
	{
		get
		{
			return Method02787();
		}
		private set
		{
			Method02788(value);
		}
	}

	public long longValueProp2
	{
		get
		{
			return Method06210();
		}
		private set
		{
			Method06201(value);
		}
	}

	public Enum086 Enum086Prop1
	{
		get
		{
			return Method06198();
		}
		private set
		{
			Method06200(value);
		}
	}

	public string TextProp64
	{
		get
		{
			return Method06207();
		}
		private set
		{
			Method06190(value);
		}
	}

	public string TextProp65
	{
		get
		{
			return Method06195();
		}
		private set
		{
			Method06199(value);
		}
	}

	public string TextProp66
	{
		get
		{
			return Method06209();
		}
		private set
		{
			Method06202(value);
		}
	}

	private void Method06190(string text1654)
	{
		text256 = text1654;
	}

	public string Method06191()
	{
		return text252;
	}

	[SpecialName]
	private void Method06192(string text1655)
	{
		text251 = text1655;
	}

	public string Method06193()
	{
		return text250;
	}

	public string Method06194()
	{
		return text254;
	}

	public string Method06195()
	{
		return text257;
	}

	private void Method06196(string text1656)
	{
		text250 = text1656;
	}

	public static List<Class323> Method03959(List<object> listOfObject4)
	{
		List<Class323> list = new List<Class323>();
		foreach (Dictionary<string, object> item in listOfObject4)
		{
			list.Add(new Class323(item));
		}
		return list;
	}

	public virtual string Method00150()
	{
		object[] array = new object[119];
		array[1] = Method06204();
		array[0] = Method06191();
		array[5] = Method03973();
		array[7] = Method06194();
		array[0] = Method06205();
		array[0] = Method06198();
		array[0] = Method06195();
		array[0] = Method02787();
		array[1] = Method06209();
		return string.Format("progress", array);
	}

	public string Method03973()
	{
		return text253;
	}

	public string Method02787()
	{
		return text255;
	}

	private void Method06197(string text1657)
	{
		text251 = text1657;
	}

	public Enum086 Method06198()
	{
		return enum086_1;
	}

	private void Method06199(string text1658)
	{
		text257 = text1658;
	}

	private void Method06200(Enum086 enum086_2)
	{
		enum086_1 = enum086_2;
	}

	private void Method06201(long longValue54)
	{
		longValue12 = longValue54;
	}

	private void Method06202(string text1659)
	{
		text258 = text1659;
	}

	[SpecialName]
	public string Method06203()
	{
		return text256;
	}

	public string Method06204()
	{
		return text251;
	}

	private void Method03972(string text1660)
	{
		text253 = text1660;
	}

	public Class323(Dictionary<string, object> dictionary166)
	{
		if (dictionary166.ContainsKey("packageName"))
		{
			Method06197(dictionary166["packageName"].ToString());
		}
		if (dictionary166.ContainsKey("orderId"))
		{
			Method06206(dictionary166["orderId"].ToString());
		}
		if (dictionary166.ContainsKey("productId"))
		{
			Method03972(dictionary166["productId"].ToString());
		}
		if (dictionary166.ContainsKey("developerPayload"))
		{
			Method06208(dictionary166["developerPayload"].ToString());
		}
		if (dictionary166.ContainsKey("type"))
		{
			Method02788(dictionary166["type"] as string);
		}
		if (dictionary166.ContainsKey("purchaseTime"))
		{
			Method06201(long.Parse(dictionary166["purchaseTime"].ToString()));
		}
		if (dictionary166.ContainsKey("purchaseState"))
		{
			Method06200((Enum086)int.Parse(dictionary166["purchaseState"].ToString()));
		}
		if (dictionary166.ContainsKey("purchaseToken"))
		{
			Method06190(dictionary166["purchaseToken"].ToString());
		}
		if (dictionary166.ContainsKey("signature"))
		{
			Method06199(dictionary166["signature"].ToString());
		}
		if (dictionary166.ContainsKey("originalJson"))
		{
			Method06202(dictionary166["originalJson"].ToString());
		}
	}

	[SpecialName]
	public string Method06205()
	{
		return text256;
	}

	private void Method06206(string text1661)
	{
		text252 = text1661;
	}

	public string Method06207()
	{
		return text256;
	}

	private void Method06208(string text1662)
	{
		text254 = text1662;
	}

	public string Method06209()
	{
		return text258;
	}

	private void Method02788(string text1663)
	{
		text255 = text1663;
	}

	public long Method06210()
	{
		return longValue12;
	}

	[SpecialName]
	public string Method06211()
	{
		return text256;
	}

	public Class323(string text1664)
	{
		Method06196(text1664);
		Dictionary<string, object> dictionary = text1664.dictionaryFromJson();
		if (dictionary.ContainsKey("packageName"))
		{
			Method06197(dictionary["packageName"].ToString());
		}
		if (dictionary.ContainsKey("orderId"))
		{
			Method06206(dictionary["orderId"].ToString());
		}
		if (dictionary.ContainsKey("productId"))
		{
			Method03972(dictionary["productId"].ToString());
		}
		if (dictionary.ContainsKey("developerPayload"))
		{
			Method06208(dictionary["developerPayload"].ToString());
		}
		if (dictionary.ContainsKey("type"))
		{
			Method02788(dictionary["type"] as string);
		}
		if (dictionary.ContainsKey("purchaseTime"))
		{
			Method06201(long.Parse(dictionary["purchaseTime"].ToString()));
		}
		if (dictionary.ContainsKey("purchaseState"))
		{
			Method06200((Enum086)int.Parse(dictionary["purchaseState"].ToString()));
		}
		if (dictionary.ContainsKey("purchaseToken"))
		{
			Method06190(dictionary["purchaseToken"].ToString());
		}
		if (dictionary.ContainsKey("signature"))
		{
			Method06199(dictionary["signature"].ToString());
		}
		if (dictionary.ContainsKey("originalJson"))
		{
			Method06202(dictionary["originalJson"].ToString());
		}
	}

	public override string ToString()
	{
		return string.Format("<GooglePurchase> packageName: {0}, orderId: {1}, productId: {2}, developerPayload: {3}, purchaseToken: {4}, purchaseState: {5}, signature: {6}, type: {7}, json: {8}", Method06204(), Method06191(), Method03973(), Method06194(), Method06207(), Method06198(), Method06195(), Method02787(), Method06209());
	}
}
