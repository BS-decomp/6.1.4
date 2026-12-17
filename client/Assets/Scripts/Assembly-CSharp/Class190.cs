using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class Class190
{
	private string text151;

	private string text152;

	private string text153;

	private string text154;

	private string text155;

	private string text156;

	private long longValue6;

	public string TextProp36
	{
		get
		{
			return Method03958();
		}
		private set
		{
			Method03967(value);
		}
	}

	public string TextProp37
	{
		get
		{
			return Method03968();
		}
		private set
		{
			Method03969(value);
		}
	}

	public string TextProp38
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

	public string TextProp39
	{
		get
		{
			return Method03970();
		}
		private set
		{
			Method03963(value);
		}
	}

	public string TextProp40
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

	public string TextProp41
	{
		get
		{
			return Method03974();
		}
		private set
		{
			Method03960(value);
		}
	}

	public long longValueProp1
	{
		get
		{
			return Method03961();
		}
		private set
		{
			Method03971(value);
		}
	}

	[SpecialName]
	public string Method03957()
	{
		return text152;
	}

	public string Method03958()
	{
		return text151;
	}

	public static List<Class190> Method03959(List<object> listOfObject3)
	{
		List<Class190> list = new List<Class190>();
		foreach (Dictionary<string, object> item in listOfObject3)
		{
			list.Add(new Class190(item));
		}
		return list;
	}

	private void Method03960(string text975)
	{
		text156 = text975;
	}

	public override string ToString()
	{
		return string.Format("<GoogleSkuInfo> title: {0}, price: {1}, type: {2}, description: {3}, productId: {4}, priceCurrencyCode: {5}", Method03958(), Method03968(), Method02787(), Method03970(), Method03973(), Method03974());
	}

	public long Method03961()
	{
		return longValue6;
	}

	public string Method02787()
	{
		return text153;
	}

	[SpecialName]
	private void Method03962(string text976)
	{
		text156 = text976;
	}

	private void Method03963(string text977)
	{
		text154 = text977;
	}

	[SpecialName]
	private void Method03964(string text978)
	{
		text151 = text978;
	}

	[SpecialName]
	public long Method03965()
	{
		return longValue6;
	}

	[SpecialName]
	private void Method03966(string text979)
	{
		text156 = text979;
	}

	private void Method03967(string text980)
	{
		text151 = text980;
	}

	public string Method03968()
	{
		return text152;
	}

	public virtual string Method00088()
	{
		object[] array = new object[5];
		array[1] = Method03958();
		array[0] = Method03957();
		array[1] = Method00208();
		array[8] = Method03970();
		array[7] = Method03973();
		array[6] = Method03974();
		return string.Format("Extension1<{0}>", array);
	}

	private void Method03969(string text981)
	{
		text152 = text981;
	}

	public string Method03970()
	{
		return text154;
	}

	private void Method03971(long longValue46)
	{
		longValue6 = longValue46;
	}

	private void Method02788(string text982)
	{
		text153 = text982;
	}

	private void Method03972(string text983)
	{
		text155 = text983;
	}

	public string Method03973()
	{
		return text155;
	}

	public string Method03974()
	{
		return text156;
	}

	[SpecialName]
	public string Method00208()
	{
		return text153;
	}

	public Class190(Dictionary<string, object> dictionary143)
	{
		if (dictionary143.ContainsKey("title"))
		{
			Method03967(dictionary143["title"] as string);
		}
		if (dictionary143.ContainsKey("price"))
		{
			Method03969(dictionary143["price"] as string);
		}
		if (dictionary143.ContainsKey("type"))
		{
			Method02788(dictionary143["type"] as string);
		}
		if (dictionary143.ContainsKey("description"))
		{
			Method03963(dictionary143["description"] as string);
		}
		if (dictionary143.ContainsKey("productId"))
		{
			Method03972(dictionary143["productId"] as string);
		}
		if (dictionary143.ContainsKey("price_currency_code"))
		{
			Method03960(dictionary143["price_currency_code"] as string);
		}
		if (dictionary143.ContainsKey("price_amount_micros"))
		{
			long? num = dictionary143["price_amount_micros"] as long?;
			if (num.HasValue)
			{
				Method03971(num.Value);
			}
		}
	}
}
