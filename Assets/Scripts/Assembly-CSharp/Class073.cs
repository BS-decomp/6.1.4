using System;
using System.Collections.Generic;
using UnityEngine;

public static class Class073
{
	[Attribute010(Enum098.Default)]
	private static List<Type> ListOfTypeProp1
	{
		get
		{
			return Method01759();
		}
	}

	[Attribute011]
	private static Dictionary<Type, List<string>> DictionaryProp1
	{
		get
		{
			return Method01760();
		}
	}

	private static List<Type> Method01759()
	{
		List<Type> list = new List<Type>();
		list.Add(typeof(Vector2));
		list.Add(typeof(Vector3));
		list.Add(typeof(Vector4));
		list.Add(typeof(Color));
		list.Add(typeof(Quaternion));
		list.Add(typeof(Ray));
		list.Add(typeof(Bounds));
		list.Add(typeof(Ray2D));
		return list;
	}

	private static Dictionary<Type, List<string>> Method01760()
	{
		Dictionary<Type, List<string>> dictionary = new Dictionary<Type, List<string>>();
		dictionary.Add(typeof(Ray), new List<string> { "origin", "direction" });
		dictionary.Add(typeof(Ray2D), new List<string> { "origin", "direction" });
		dictionary.Add(typeof(Bounds), new List<string> { "center", "extents" });
		return dictionary;
	}
}
