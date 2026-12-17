using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class Class314
{
	private Dictionary<IntPtr, WeakReference> dictionary91 = new Dictionary<IntPtr, WeakReference>();

	private IntPtr intPtr3 = default(IntPtr);

	private Class334 class334_7;

	public static Class314 Class314Prop1
	{
		get
		{
			return Method01031();
		}
	}

	public void Method05991(IntPtr intPtr1047)
	{
		if (!dictionary91.ContainsKey(intPtr1047))
		{
			return;
		}
		if (intPtr3 == intPtr1047)
		{
			intPtr3 = default(IntPtr);
			class334_7 = null;
		}
		Class334 class334_881 = dictionary91[intPtr1047].Target as Class334;
		List<IntPtr> list = new List<IntPtr>();
		foreach (KeyValuePair<IntPtr, WeakReference> item in dictionary91)
		{
			if (item.Value.Target as Class334 == class334_881)
			{
				list.Add(item.Key);
			}
		}
		foreach (IntPtr item2 in list)
		{
			dictionary91.Remove(item2);
		}
	}

	public Class334 Method05992(IntPtr intPtr1048)
	{
		if (intPtr3 == intPtr1048)
		{
			return class334_7;
		}
		if (dictionary91.ContainsKey(intPtr1048))
		{
			intPtr3 = intPtr1048;
			class334_7 = dictionary91[intPtr1048].Target as Class334;
			return class334_7;
		}
		IntPtr key = Class089.Method02085(intPtr1048);
		if (dictionary91.ContainsKey(key))
		{
			intPtr3 = intPtr1048;
			class334_7 = dictionary91[key].Target as Class334;
			dictionary91[intPtr1048] = new WeakReference(class334_7);
			return class334_7;
		}
		return null;
	}

	public void Method00212(IntPtr intPtr1049, Class334 class334_38)
	{
		dictionary91.Add(intPtr1049, new WeakReference(class334_38));
	}

	public void Method00220(IntPtr intPtr1050)
	{
		if (!dictionary91.ContainsKey(intPtr1050))
		{
			return;
		}
		if (intPtr3 == intPtr1050)
		{
			intPtr3 = default(IntPtr);
			class334_7 = null;
		}
		Class334 class334_882 = dictionary91[intPtr1050].Target as Class334;
		List<IntPtr> list = new List<IntPtr>();
		foreach (KeyValuePair<IntPtr, WeakReference> item in dictionary91)
		{
			if (item.Value.Target as Class334 == class334_882)
			{
				list.Add(item.Key);
			}
		}
		foreach (IntPtr item2 in list)
		{
			dictionary91.Remove(item2);
		}
	}

	public static Class314 Method01031()
	{
		return Class263.class314_1;
	}

	[SpecialName]
	public static Class314 Method01033()
	{
		return Class263.class314_1;
	}

	public Class334 Method05993(IntPtr intPtr1051)
	{
		if (intPtr3 == intPtr1051)
		{
			return class334_7;
		}
		if (dictionary91.ContainsKey(intPtr1051))
		{
			intPtr3 = intPtr1051;
			class334_7 = dictionary91[intPtr1051].Target as Class334;
			return class334_7;
		}
		IntPtr key = Class089.Method02085(intPtr1051);
		if (dictionary91.ContainsKey(key))
		{
			intPtr3 = intPtr1051;
			class334_7 = dictionary91[key].Target as Class334;
			dictionary91[intPtr1051] = new WeakReference(class334_7);
			return class334_7;
		}
		return null;
	}

	public Class334 Method00589(IntPtr intPtr1052)
	{
		if (intPtr3 == intPtr1052)
		{
			return class334_7;
		}
		if (dictionary91.ContainsKey(intPtr1052))
		{
			intPtr3 = intPtr1052;
			class334_7 = dictionary91[intPtr1052].Target as Class334;
			return class334_7;
		}
		IntPtr key = Class089.Method02085(intPtr1052);
		if (dictionary91.ContainsKey(key))
		{
			intPtr3 = intPtr1052;
			class334_7 = dictionary91[key].Target as Class334;
			dictionary91[intPtr1052] = new WeakReference(class334_7);
			return class334_7;
		}
		return null;
	}

	public void Method05761(IntPtr intPtr1053)
	{
		if (!dictionary91.ContainsKey(intPtr1053))
		{
			return;
		}
		if (intPtr3 == intPtr1053)
		{
			intPtr3 = default(IntPtr);
			class334_7 = null;
		}
		Class334 class334_883 = dictionary91[intPtr1053].Target as Class334;
		List<IntPtr> list = new List<IntPtr>();
		foreach (KeyValuePair<IntPtr, WeakReference> item in dictionary91)
		{
			if (item.Value.Target as Class334 == class334_883)
			{
				list.Add(item.Key);
			}
		}
		foreach (IntPtr item2 in list)
		{
			dictionary91.Remove(item2);
		}
	}

	public void Method05994(IntPtr intPtr1054)
	{
		if (!dictionary91.ContainsKey(intPtr1054))
		{
			return;
		}
		if (intPtr3 == intPtr1054)
		{
			intPtr3 = default(IntPtr);
			class334_7 = null;
		}
		Class334 class334_884 = dictionary91[intPtr1054].Target as Class334;
		List<IntPtr> list = new List<IntPtr>();
		foreach (KeyValuePair<IntPtr, WeakReference> item in dictionary91)
		{
			if (item.Value.Target as Class334 == class334_884)
			{
				list.Add(item.Key);
			}
		}
		foreach (IntPtr item2 in list)
		{
			dictionary91.Remove(item2);
		}
	}

	public void Method05995(IntPtr intPtr1055)
	{
		if (!dictionary91.ContainsKey(intPtr1055))
		{
			return;
		}
		if (intPtr3 == intPtr1055)
		{
			intPtr3 = default(IntPtr);
			class334_7 = null;
		}
		Class334 class334_885 = dictionary91[intPtr1055].Target as Class334;
		List<IntPtr> list = new List<IntPtr>();
		foreach (KeyValuePair<IntPtr, WeakReference> item in dictionary91)
		{
			if (item.Value.Target as Class334 == class334_885)
			{
				list.Add(item.Key);
			}
		}
		foreach (IntPtr item2 in list)
		{
			dictionary91.Remove(item2);
		}
	}
}
