using System;
using System.Collections.Generic;
using UnityEngine;

public static class IIJIIIJIIJJIJJJJJJIIIJJIJIJJJIIIJIJIJIJJIIIJJJJ
{
	[JIJIJJJIIIIJJIJJIIIIJJJIIJJJIJIIIIJJJIIJIIIIJIJ(JJJJIJIJJJJIJJIJJIIIJIJJJIJJJIJJIIJIIIJIJIIJJII.Default)]
	private static List<Type> IJJJJJJIJIJIJIIIIJIJIJIIJJIJJJJIJJIIIIJIIJIIJII
	{
		get
		{
			return IIIJJIJIIJJJIJJJJIIJIJJJJJJJIJIIJJIJIJIIJJJIIJI();
		}
	}

	[JIJJIIIJIIIJIIIIJJIIJIIJIJIJIIIJJIIIIIIJIIIIJJI]
	private static Dictionary<Type, List<string>> JJJJIJIIJIJIJIJIJJIIJIJJJIJIJJIIIIJIIIIJJJJIIIJ
	{
		get
		{
			return JIJIJJJJJJIJIIJIIIJJJJJJIIJJJJJIIIJIIIIJJJJIIJJ();
		}
	}

	private static List<Type> IIIJJIJIIJJJIJJJJIIJIJJJJJJJIJIIJJIJIJIIJJJIIJI()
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

	private static Dictionary<Type, List<string>> JIJIJJJJJJIJIIJIIIJJJJJJIIJJJJJIIIJIIIIJJJJIIJJ()
	{
		Dictionary<Type, List<string>> dictionary = new Dictionary<Type, List<string>>();
		dictionary.Add(typeof(Ray), new List<string> { "origin", "direction" });
		dictionary.Add(typeof(Ray2D), new List<string> { "origin", "direction" });
		dictionary.Add(typeof(Bounds), new List<string> { "center", "extents" });
		return dictionary;
	}
}
