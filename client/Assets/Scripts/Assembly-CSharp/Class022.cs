using System;

public class Class022
{
	public CloudRegionCode cloudRegionCode1;

	public string text32;

	public string text33;

	public int number46;

	public static CloudRegionCode Method00729(string text521)
	{
		if (text521 == null)
		{
			return CloudRegionCode.none;
		}
		int num = text521.IndexOf('/');
		if (num > 0)
		{
			text521 = text521.Substring(0, num);
		}
		text521 = text521.ToLower();
		if (Enum.IsDefined(typeof(CloudRegionCode), text521))
		{
			return (CloudRegionCode)(int)Enum.Parse(typeof(CloudRegionCode), text521);
		}
		return CloudRegionCode.none;
	}

	internal static CloudRegionFlag Method00730(CloudRegionCode cloudRegionCode4)
	{
		if (Enum.IsDefined(typeof(CloudRegionFlag), cloudRegionCode4.ToString()))
		{
			return (CloudRegionFlag)(int)Enum.Parse(typeof(CloudRegionFlag), cloudRegionCode4.ToString());
		}
		return CloudRegionFlag.eu;
	}

	public Class022(CloudRegionCode cloudRegionCode5, string text522, string text523)
	{
		cloudRegionCode1 = cloudRegionCode5;
		text32 = text522;
		text33 = text523;
	}

	public Class022(CloudRegionCode cloudRegionCode6)
	{
		cloudRegionCode1 = cloudRegionCode6;
		text32 = cloudRegionCode6.ToString();
	}

	internal static CloudRegionFlag Method00731(string text524)
	{
		text524 = text524.ToLower();
		CloudRegionFlag result = (CloudRegionFlag)0;
		if (Enum.IsDefined(typeof(CloudRegionFlag), text524))
		{
			result = (CloudRegionFlag)(int)Enum.Parse(typeof(CloudRegionFlag), text524);
		}
		return result;
	}

	public virtual string Method00732()
	{
		return string.Format("af4OdaQKhc8oJJV0aIdKsOJVxYPl3NxTmlKs9Oirmzvd04207ic=", text32, number46, text33);
	}

	internal static CloudRegionFlag Method00733(CloudRegionCode cloudRegionCode7)
	{
		if (Enum.IsDefined(typeof(CloudRegionFlag), cloudRegionCode7.ToString()))
		{
			return (CloudRegionFlag)(int)Enum.Parse(typeof(CloudRegionFlag), cloudRegionCode7.ToString());
		}
		return (CloudRegionFlag)0;
	}

	internal static CloudRegionFlag Method00734(string text525)
	{
		text525 = text525.ToLower();
		CloudRegionFlag result = CloudRegionFlag.eu;
		if (Enum.IsDefined(typeof(CloudRegionFlag), text525))
		{
			result = (CloudRegionFlag)(int)Enum.Parse(typeof(CloudRegionFlag), text525);
		}
		return result;
	}

	internal static CloudRegionFlag Method00735(CloudRegionCode cloudRegionCode8)
	{
		if (Enum.IsDefined(typeof(CloudRegionFlag), cloudRegionCode8.ToString()))
		{
			return (CloudRegionFlag)(int)Enum.Parse(typeof(CloudRegionFlag), cloudRegionCode8.ToString());
		}
		return (CloudRegionFlag)0;
	}

	public override string ToString()
	{
		return string.Format("'{0}' \t{1}ms \t{2}", text32, number46, text33);
	}

	internal static CloudRegionFlag Method00736(string text526)
	{
		text526 = text526.ToLower();
		CloudRegionFlag result = (CloudRegionFlag)0;
		if (Enum.IsDefined(typeof(CloudRegionFlag), text526))
		{
			result = (CloudRegionFlag)(int)Enum.Parse(typeof(CloudRegionFlag), text526);
		}
		return result;
	}

	[Obsolete]
	internal static CloudRegionFlag Method00733(string text527)
	{
		text527 = text527.ToLower();
		CloudRegionFlag result = (CloudRegionFlag)0;
		if (Enum.IsDefined(typeof(CloudRegionFlag), text527))
		{
			result = (CloudRegionFlag)(int)Enum.Parse(typeof(CloudRegionFlag), text527);
		}
		return result;
	}

	public static CloudRegionCode Method00737(string text528)
	{
		if (text528 == null)
		{
			return CloudRegionCode.jp;
		}
		int num = text528.IndexOf('?');
		if (num > 0)
		{
			text528 = text528.Substring(0, num);
		}
		text528 = text528.ToLower();
		if (Enum.IsDefined(typeof(CloudRegionCode), text528))
		{
			return (CloudRegionCode)(int)Enum.Parse(typeof(CloudRegionCode), text528);
		}
		return CloudRegionCode.au;
	}
}
