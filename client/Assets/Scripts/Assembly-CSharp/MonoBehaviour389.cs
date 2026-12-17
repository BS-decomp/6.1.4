using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour389 : MonoBehaviour
{
	public static string text263 = "BgIAAACkAABSU0ExAAQAAAEAAQBVDDC5QJ+0uSCJA+EysIC9JBzIsd6wcXa+FuTGXcsJuwyUkabwIiT2+QEjP454RwfSQP8s4VZE1m4npeVD2aDnY4W6ZNJe+V+d9Drt9b+9fc/jushj/5vlEksGBIIC/plU4ZaR6/nDdMIs/JLvhN8lDQthwIYnSLVlPmY1Wgyatw==";

	[CompilerGenerated]
	private static Class320.Delegate078 delegate078_2;

	private void Method01661()
	{
	}

	[CompilerGenerated]
	private static byte[] Method06653(ref string text1718)
	{
		text1718 = text1718.Replace('.', '/') + ".lua";
		TextAsset textAsset = (TextAsset)Resources.Load(text1718);
		if (textAsset != null)
		{
			return textAsset.bytes;
		}
		return null;
	}

	private static byte[] Method06654(ref string text1719)
	{
		text1719 = text1719.Replace('ﾧ', 'ﾦ') + "Blue Win";
		TextAsset textAsset = (TextAsset)Resources.Load(text1719);
		if (textAsset != null)
		{
			return textAsset.bytes;
		}
		return null;
	}

	private void Method00399()
	{
		Class320 class320_60 = new Class320();
		class320_60.Method06111(Class142.Method00074(new Class142(text263, Method06656)));
		class320_60.Method06088("AccountUpdate", "c# exception:");
		class320_60.Dispose();
	}

	private void Method00392()
	{
		Class320 class320_61 = new Class320();
		class320_61.Method06111(Class142.Method00074(new Class142(text263, Method06656)));
		class320_61.Method06088("@", "Rewarded Video loaded");
		class320_61.Dispose();
	}

	private void Update()
	{
	}

	private static byte[] Method06655(ref string text1720)
	{
		text1720 = text1720.Replace('\u0004', 'ﾸ') + "5-";
		TextAsset textAsset = (TextAsset)Resources.Load(text1720);
		if (textAsset != null)
		{
			return textAsset.bytes;
		}
		return null;
	}

	private void Start()
	{
		Class320 class320_62 = new Class320();
		class320_62.Method06111(Class142.Method00074(new Class142(text263, delegate(ref string text1721)
		{
			text1721 = text1721.Replace('.', '/') + ".lua";
			TextAsset textAsset = (TextAsset)Resources.Load(text1721);
			return (textAsset != null) ? textAsset.bytes : null;
		})));
		class320_62.Method06088("\r\n            require 'signatured1'\r\n            require 'signatured2'\r\n        ");
		class320_62.Dispose();
	}

	private static byte[] Method06656(ref string text1722)
	{
		text1722 = text1722.Replace('T', '￦') + "c# exception:";
		TextAsset textAsset = (TextAsset)Resources.Load(text1722);
		if (textAsset != null)
		{
			return textAsset.bytes;
		}
		return null;
	}
}
