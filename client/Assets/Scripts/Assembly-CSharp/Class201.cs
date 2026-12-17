using System;
using System.Collections.Generic;
using UnityEngine;

public static class Class201
{
	[Attribute009(Enum008.No)]
	public static List<Type> ListOfTypeProp2
	{
		get
		{
			return Method04156();
		}
	}

	public static List<Type> Method04156()
	{
		List<Type> list = new List<Type>();
		list.Add(typeof(WaitForSeconds));
		list.Add(typeof(WWW));
		return list;
	}
}
