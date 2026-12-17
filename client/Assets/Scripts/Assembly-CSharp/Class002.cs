using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

public class Class002
{
	[Attribute002(typeof(Delegate029))]
	private static int Method00252(IntPtr intPtr5)
	{
		try
		{
			Class334 class334_46 = Class314.Method01031().Method00589(intPtr5);
			List<int> list = (List<int>)class334_46.Method06511(intPtr5, 1);
			int num = Class383.Method07605(intPtr5);
			if (num == 2 && class334_46.Method06490<int[]>(intPtr5, 2))
			{
				int[] array = (int[])class334_46.Method02215(intPtr5, 2, typeof(int[]));
				list.CopyTo(array);
				return 0;
			}
			if (num == 3 && class334_46.Method06490<int[]>(intPtr5, 2) && Class383.Method07632(intPtr5, 3) == Enum082.LUA_TNUMBER)
			{
				int[] array2 = (int[])class334_46.Method02215(intPtr5, 2, typeof(int[]));
				int arrayIndex = Class383.Method07515(intPtr5, 3);
				list.CopyTo(array2, arrayIndex);
				return 0;
			}
			if (num == 5 && Class383.Method07632(intPtr5, 2) == Enum082.LUA_TNUMBER && class334_46.Method06490<int[]>(intPtr5, 3) && Class383.Method07632(intPtr5, 4) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr5, 5) == Enum082.LUA_TNUMBER)
			{
				int index = Class383.Method07515(intPtr5, 2);
				int[] array3 = (int[])class334_46.Method02215(intPtr5, 3, typeof(int[]));
				int arrayIndex2 = Class383.Method07515(intPtr5, 4);
				int count = Class383.Method07515(intPtr5, 5);
				list.CopyTo(index, array3, arrayIndex2, count);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr5, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr5, "invalid arguments to System.Collections.Generic.List<int>.CopyTo!");
	}

	private static int Method00253(IntPtr intPtr6)
	{
		try
		{
			Class334 class334_47 = Class314.Method01033().Method00589(intPtr6);
			List<int> list = (List<int>)class334_47.Method06494(intPtr6, 0);
			int item = Class383.Method07515(intPtr6, 3);
			bool flag1468 = list.Remove(item);
			Class383.Method07606(intPtr6, flag1468);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr6, "invalid arguments to UnityEngine.MonoBehaviour.CancelInvoke!" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00254(IntPtr intPtr7)
	{
		try
		{
			Class334 class334_48 = Class314.Method01031().Method00589(intPtr7);
			List<int> list = (List<int>)class334_48.Method06511(intPtr7, 1);
			int index = Class383.Method07515(intPtr7, 2);
			list.RemoveAt(index);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr7, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00255(IntPtr intPtr8)
	{
		try
		{
			Class334 class334_49 = Class314.Method01031().Method00589(intPtr8);
			List<int> list = (List<int>)class334_49.Method06511(intPtr8, 1);
			Action<int> action = class334_49.Method06528<Action<int>>(intPtr8, 2);
			list.ForEach(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr8, "c# exception:" + ex);
		}
	}

	private static int Method00256(IntPtr intPtr9)
	{
		try
		{
			Class334 class334_50 = Class314.Method01031().Method00589(intPtr9);
			List<int> list = (List<int>)class334_50.Method06511(intPtr9, 1);
			Predicate<int> match = class334_50.Method06528<Predicate<int>>(intPtr9, 0);
			bool flag1469 = list.Exists(match);
			Class383.Method07606(intPtr9, flag1469);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr9, "Error (" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00257(IntPtr intPtr10)
	{
		try
		{
			Class334 class334_51 = Class314.Method01031().Method00589(intPtr10);
			List<int> list = (List<int>)class334_51.Method06511(intPtr10, 1);
			switch (Class383.Method07605(intPtr10))
			{
			case 1:
				list.Reverse();
				return 0;
			case 3:
				if (Class383.Method07632(intPtr10, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr10, 3) == Enum082.LUA_TNUMBER)
				{
					int index = Class383.Method07515(intPtr10, 2);
					int count = Class383.Method07515(intPtr10, 3);
					list.Reverse(index, count);
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr10, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr10, "invalid arguments to System.Collections.Generic.List<int>.Reverse!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00258(IntPtr intPtr11)
	{
		try
		{
			Class334 class334_52 = Class314.Method01031().Method00589(intPtr11);
			List<int> list = (List<int>)class334_52.Method06511(intPtr11, 1);
			int num = Class383.Method07605(intPtr11);
			if (num == 2 && Class383.Method07632(intPtr11, 2) == Enum082.LUA_TNUMBER)
			{
				int item = Class383.Method07515(intPtr11, 2);
				int number3337 = list.BinarySearch(item);
				Class383.Method07616(intPtr11, number3337);
				return 1;
			}
			if (num == 3 && Class383.Method07632(intPtr11, 2) == Enum082.LUA_TNUMBER && class334_52.Method06490<IComparer<int>>(intPtr11, 3))
			{
				int item2 = Class383.Method07515(intPtr11, 2);
				IComparer<int> comparer = (IComparer<int>)class334_52.Method02215(intPtr11, 3, typeof(IComparer<int>));
				int iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = list.BinarySearch(item2, comparer);
				Class383.Method07616(intPtr11, iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
				return 1;
			}
			if (num == 5 && Class383.Method07632(intPtr11, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr11, 3) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr11, 4) == Enum082.LUA_TNUMBER && class334_52.Method06490<IComparer<int>>(intPtr11, 5))
			{
				int index = Class383.Method07515(intPtr11, 2);
				int count = Class383.Method07515(intPtr11, 3);
				int item3 = Class383.Method07515(intPtr11, 4);
				IComparer<int> comparer2 = (IComparer<int>)class334_52.Method02215(intPtr11, 5, typeof(IComparer<int>));
				int iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3 = list.BinarySearch(index, count, item3, comparer2);
				Class383.Method07616(intPtr11, iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr11, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr11, "invalid arguments to System.Collections.Generic.List<int>.BinarySearch!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00259(IntPtr intPtr12)
	{
		try
		{
			Class334 class334_53 = Class314.Method01031().Method00589(intPtr12);
			List<int> list = (List<int>)class334_53.Method06511(intPtr12, 1);
			int index = Class383.Method07515(intPtr12, 2);
			int count = Class383.Method07515(intPtr12, 3);
			list.RemoveRange(index, count);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr12, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00260(IntPtr intPtr13)
	{
		try
		{
			Class334 class334_54 = Class314.Method01031().Method00589(intPtr13);
			List<int> list = (List<int>)class334_54.Method06511(intPtr13, 1);
			Class383.Method07616(intPtr13, list.Capacity);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr13, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00261(IntPtr intPtr14)
	{
		try
		{
			Class334 class334_55 = Class314.Method01031().Method00589(intPtr14);
			List<int> list = (List<int>)class334_55.Method06511(intPtr14, 1);
			Predicate<int> match = class334_55.Method06528<Predicate<int>>(intPtr14, 2);
			List<int> listOfNumber22 = list.FindAll(match);
			class334_55.Method03480(intPtr14, listOfNumber22);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr14, "c# exception:" + ex);
		}
	}

	public static void Method00262(IntPtr intPtr15)
	{
		Class334 class334_56 = Class314.Method01031().Method00589(intPtr15);
		Type typeFromHandle = typeof(List<int>);
		Class089.Method02098(typeFromHandle, intPtr15, class334_56, 0, 29, 2, 1);
		Class089.Method02101(intPtr15, -3, "Add", Method00277);
		Class089.Method02101(intPtr15, -3, "AddRange", Method00276);
		Class089.Method02101(intPtr15, -3, "AsReadOnly", Method00272);
		Class089.Method02101(intPtr15, -3, "BinarySearch", Method00258);
		Class089.Method02101(intPtr15, -3, "Clear", Method00281);
		Class089.Method02101(intPtr15, -3, "Contains", Method00273);
		Class089.Method02101(intPtr15, -3, "CopyTo", Method00252);
		Class089.Method02101(intPtr15, -3, "Exists", Method00290);
		Class089.Method02101(intPtr15, -3, "Find", Method00282);
		Class089.Method02101(intPtr15, -3, "FindAll", Method00261);
		Class089.Method02101(intPtr15, -3, "FindIndex", Method00291);
		Class089.Method02101(intPtr15, -3, "FindLast", Method00280);
		Class089.Method02101(intPtr15, -3, "FindLastIndex", Method00267);
		Class089.Method02101(intPtr15, -3, "ForEach", Method00255);
		Class089.Method02101(intPtr15, -3, "GetEnumerator", Method00283);
		Class089.Method02101(intPtr15, -3, "GetRange", Method00279);
		Class089.Method02101(intPtr15, -3, "IndexOf", Method00284);
		Class089.Method02101(intPtr15, -3, "Insert", Method00264);
		Class089.Method02101(intPtr15, -3, "InsertRange", Method00268);
		Class089.Method02101(intPtr15, -3, "LastIndexOf", Method00263);
		Class089.Method02101(intPtr15, -3, "Remove", Method00269);
		Class089.Method02101(intPtr15, -3, "RemoveAll", Method00285);
		Class089.Method02101(intPtr15, -3, "RemoveAt", Method00254);
		Class089.Method02101(intPtr15, -3, "RemoveRange", Method00259);
		Class089.Method02101(intPtr15, -3, "Reverse", Method00257);
		Class089.Method02101(intPtr15, -3, "Sort", Method00287);
		Class089.Method02101(intPtr15, -3, "ToArray", Method00288);
		Class089.Method02101(intPtr15, -3, "TrimExcess", Method00292);
		Class089.Method02101(intPtr15, -3, "TrueForAll", Method00270);
		Class089.Method02101(intPtr15, -2, "Capacity", Method00260);
		Class089.Method02101(intPtr15, -2, "Count", Method00286);
		Class089.Method02101(intPtr15, -1, "Capacity", Method00278);
		Class089.Method02100(typeFromHandle, intPtr15, class334_56, Method00275, Method00266, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr15, Method00271, 1, 0, 0);
		Class089.Method02105(typeFromHandle, intPtr15, class334_56);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00263(IntPtr intPtr16)
	{
		try
		{
			Class334 class334_57 = Class314.Method01031().Method00589(intPtr16);
			List<int> list = (List<int>)class334_57.Method06511(intPtr16, 1);
			int num = Class383.Method07605(intPtr16);
			if (num == 2 && Class383.Method07632(intPtr16, 2) == Enum082.LUA_TNUMBER)
			{
				int item = Class383.Method07515(intPtr16, 2);
				int number3338 = list.LastIndexOf(item);
				Class383.Method07616(intPtr16, number3338);
				return 1;
			}
			if (num == 3 && Class383.Method07632(intPtr16, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr16, 3) == Enum082.LUA_TNUMBER)
			{
				int item2 = Class383.Method07515(intPtr16, 2);
				int index = Class383.Method07515(intPtr16, 3);
				int iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = list.LastIndexOf(item2, index);
				Class383.Method07616(intPtr16, iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
				return 1;
			}
			if (num == 4 && Class383.Method07632(intPtr16, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr16, 3) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr16, 4) == Enum082.LUA_TNUMBER)
			{
				int item3 = Class383.Method07515(intPtr16, 2);
				int index2 = Class383.Method07515(intPtr16, 3);
				int count = Class383.Method07515(intPtr16, 4);
				int iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3 = list.LastIndexOf(item3, index2, count);
				Class383.Method07616(intPtr16, iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr16, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr16, "invalid arguments to System.Collections.Generic.List<int>.LastIndexOf!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00264(IntPtr intPtr17)
	{
		try
		{
			Class334 class334_58 = Class314.Method01031().Method00589(intPtr17);
			List<int> list = (List<int>)class334_58.Method06511(intPtr17, 1);
			int index = Class383.Method07515(intPtr17, 2);
			int item = Class383.Method07515(intPtr17, 3);
			list.Insert(index, item);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr17, "c# exception:" + ex);
		}
	}

	private static int Method00265(IntPtr intPtr18)
	{
		try
		{
			Class334 class334_59 = Class314.Method01033().Method05992(intPtr18);
			List<int> list = (List<int>)class334_59.Method06494(intPtr18, 1);
			Action<int> action = class334_59.Method06528<Action<int>>(intPtr18, 0);
			list.ForEach(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr18, "__c" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	public static int Method00266(IntPtr intPtr19)
	{
		Class334 class334_60 = Class314.Method01031().Method00589(intPtr19);
		try
		{
			if (class334_60.Method06490<List<int>>(intPtr19, 1) && Class383.Method07632(intPtr19, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr19, 3) == Enum082.LUA_TNUMBER)
			{
				List<int> list = (List<int>)class334_60.Method06511(intPtr19, 1);
				int index = Class383.Method07515(intPtr19, 2);
				list[index] = Class383.Method07515(intPtr19, 3);
				Class383.Method07606(intPtr19, true);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr19, "c# exception:" + ex);
		}
		Class383.Method07606(intPtr19, false);
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00267(IntPtr intPtr20)
	{
		try
		{
			Class334 class334_61 = Class314.Method01031().Method00589(intPtr20);
			List<int> list = (List<int>)class334_61.Method06511(intPtr20, 1);
			int num = Class383.Method07605(intPtr20);
			if (num == 2 && class334_61.Method06490<Predicate<int>>(intPtr20, 2))
			{
				Predicate<int> match = class334_61.Method06528<Predicate<int>>(intPtr20, 2);
				int number3339 = list.FindLastIndex(match);
				Class383.Method07616(intPtr20, number3339);
				return 1;
			}
			if (num == 3 && Class383.Method07632(intPtr20, 2) == Enum082.LUA_TNUMBER && class334_61.Method06490<Predicate<int>>(intPtr20, 3))
			{
				int startIndex = Class383.Method07515(intPtr20, 2);
				Predicate<int> match2 = class334_61.Method06528<Predicate<int>>(intPtr20, 3);
				int iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = list.FindLastIndex(startIndex, match2);
				Class383.Method07616(intPtr20, iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
				return 1;
			}
			if (num == 4 && Class383.Method07632(intPtr20, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr20, 3) == Enum082.LUA_TNUMBER && class334_61.Method06490<Predicate<int>>(intPtr20, 4))
			{
				int startIndex2 = Class383.Method07515(intPtr20, 2);
				int count = Class383.Method07515(intPtr20, 3);
				Predicate<int> match3 = class334_61.Method06528<Predicate<int>>(intPtr20, 4);
				int iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3 = list.FindLastIndex(startIndex2, count, match3);
				Class383.Method07616(intPtr20, iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr20, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr20, "invalid arguments to System.Collections.Generic.List<int>.FindLastIndex!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00268(IntPtr intPtr21)
	{
		try
		{
			Class334 class334_62 = Class314.Method01031().Method00589(intPtr21);
			List<int> list = (List<int>)class334_62.Method06511(intPtr21, 1);
			int index = Class383.Method07515(intPtr21, 2);
			IEnumerable<int> collection = (IEnumerable<int>)class334_62.Method02215(intPtr21, 3, typeof(IEnumerable<int>));
			list.InsertRange(index, collection);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr21, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00269(IntPtr intPtr22)
	{
		try
		{
			Class334 class334_63 = Class314.Method01031().Method00589(intPtr22);
			List<int> list = (List<int>)class334_63.Method06511(intPtr22, 1);
			int item = Class383.Method07515(intPtr22, 2);
			bool flag1470 = list.Remove(item);
			Class383.Method07606(intPtr22, flag1470);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr22, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00270(IntPtr intPtr23)
	{
		try
		{
			Class334 class334_64 = Class314.Method01031().Method00589(intPtr23);
			List<int> list = (List<int>)class334_64.Method06511(intPtr23, 1);
			Predicate<int> match = class334_64.Method06528<Predicate<int>>(intPtr23, 2);
			bool flag1471 = list.TrueForAll(match);
			Class383.Method07606(intPtr23, flag1471);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr23, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr24)
	{
		try
		{
			Class334 class334_65 = Class314.Method01031().Method00589(intPtr24);
			if (Class383.Method07605(intPtr24) == 1)
			{
				List<int> listOfNumber23 = new List<int>();
				class334_65.Method03480(intPtr24, listOfNumber23);
				return 1;
			}
			if (Class383.Method07605(intPtr24) == 2 && class334_65.Method06490<IEnumerable<int>>(intPtr24, 2))
			{
				IEnumerable<int> collection = (IEnumerable<int>)class334_65.Method02215(intPtr24, 2, typeof(IEnumerable<int>));
				List<int> iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2 = new List<int>(collection);
				class334_65.Method03480(intPtr24, iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII2);
				return 1;
			}
			if (Class383.Method07605(intPtr24) == 2 && Class383.Method07632(intPtr24, 2) == Enum082.LUA_TNUMBER)
			{
				int capacity = Class383.Method07515(intPtr24, 2);
				List<int> iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII3 = new List<int>(capacity);
				class334_65.Method03480(intPtr24, iJIIIJJIJIIJJIJJIJIJJJIIIJJJJIJIIJJIIJIJIIIIIII3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr24, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr24, "invalid arguments to System.Collections.Generic.List<int> constructor!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00272(IntPtr intPtr25)
	{
		try
		{
			Class334 class334_66 = Class314.Method01031().Method00589(intPtr25);
			List<int> list = (List<int>)class334_66.Method06511(intPtr25, 1);
			ReadOnlyCollection<int> readOnlyCollection1 = list.AsReadOnly();
			class334_66.Method03480(intPtr25, readOnlyCollection1);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr25, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00273(IntPtr intPtr26)
	{
		try
		{
			Class334 class334_67 = Class314.Method01031().Method00589(intPtr26);
			List<int> list = (List<int>)class334_67.Method06511(intPtr26, 1);
			int item = Class383.Method07515(intPtr26, 2);
			bool flag1472 = list.Contains(item);
			Class383.Method07606(intPtr26, flag1472);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr26, "c# exception:" + ex);
		}
	}

	private static int Method00274(IntPtr intPtr27)
	{
		try
		{
			Class334 class334_68 = Class314.Method01031().Method00589(intPtr27);
			List<int> list = (List<int>)class334_68.Method06494(intPtr27, 1);
			int index = Class383.Method07515(intPtr27, 5);
			int count = Class383.Method07515(intPtr27, 2);
			List<int> range = list.GetRange(index, count);
			class334_68.Method03480(intPtr27, range);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr27, "RewardedMoney" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	public static int Method00275(IntPtr intPtr28)
	{
		try
		{
			Class334 class334_69 = Class314.Method01031().Method00589(intPtr28);
			if (class334_69.Method06490<List<int>>(intPtr28, 1) && Class383.Method07632(intPtr28, 2) == Enum082.LUA_TNUMBER)
			{
				List<int> list = (List<int>)class334_69.Method06511(intPtr28, 1);
				int index = Class383.Method07515(intPtr28, 2);
				Class383.Method07606(intPtr28, true);
				Class383.Method07616(intPtr28, list[index]);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr28, "c# exception:" + ex);
		}
		Class383.Method07606(intPtr28, false);
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00276(IntPtr intPtr29)
	{
		try
		{
			Class334 class334_70 = Class314.Method01031().Method00589(intPtr29);
			List<int> list = (List<int>)class334_70.Method06511(intPtr29, 1);
			IEnumerable<int> collection = (IEnumerable<int>)class334_70.Method02215(intPtr29, 2, typeof(IEnumerable<int>));
			list.AddRange(collection);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr29, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00277(IntPtr intPtr30)
	{
		try
		{
			Class334 class334_71 = Class314.Method01031().Method00589(intPtr30);
			List<int> list = (List<int>)class334_71.Method06511(intPtr30, 1);
			int item = Class383.Method07515(intPtr30, 2);
			list.Add(item);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr30, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00278(IntPtr intPtr31)
	{
		try
		{
			Class334 class334_72 = Class314.Method01031().Method00589(intPtr31);
			List<int> list = (List<int>)class334_72.Method06511(intPtr31, 1);
			list.Capacity = Class383.Method07515(intPtr31, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr31, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00279(IntPtr intPtr32)
	{
		try
		{
			Class334 class334_73 = Class314.Method01031().Method00589(intPtr32);
			List<int> list = (List<int>)class334_73.Method06511(intPtr32, 1);
			int index = Class383.Method07515(intPtr32, 2);
			int count = Class383.Method07515(intPtr32, 3);
			List<int> range = list.GetRange(index, count);
			class334_73.Method03480(intPtr32, range);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr32, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00280(IntPtr intPtr33)
	{
		try
		{
			Class334 class334_74 = Class314.Method01031().Method00589(intPtr33);
			List<int> list = (List<int>)class334_74.Method06511(intPtr33, 1);
			Predicate<int> match = class334_74.Method06528<Predicate<int>>(intPtr33, 2);
			int number3340 = list.FindLast(match);
			Class383.Method07616(intPtr33, number3340);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr33, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00281(IntPtr intPtr34)
	{
		try
		{
			Class334 class334_75 = Class314.Method01031().Method00589(intPtr34);
			List<int> list = (List<int>)class334_75.Method06511(intPtr34, 1);
			list.Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr34, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00282(IntPtr intPtr35)
	{
		try
		{
			Class334 class334_76 = Class314.Method01031().Method00589(intPtr35);
			List<int> list = (List<int>)class334_76.Method06511(intPtr35, 1);
			Predicate<int> match = class334_76.Method06528<Predicate<int>>(intPtr35, 2);
			int number3341 = list.Find(match);
			Class383.Method07616(intPtr35, number3341);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr35, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00283(IntPtr intPtr36)
	{
		try
		{
			Class334 class334_77 = Class314.Method01031().Method00589(intPtr36);
			List<int> list = (List<int>)class334_77.Method06511(intPtr36, 1);
			List<int>.Enumerator enumerator = list.GetEnumerator();
			class334_77.Method03480(intPtr36, enumerator);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr36, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00284(IntPtr intPtr37)
	{
		try
		{
			Class334 class334_78 = Class314.Method01031().Method00589(intPtr37);
			List<int> list = (List<int>)class334_78.Method06511(intPtr37, 1);
			int num = Class383.Method07605(intPtr37);
			if (num == 2 && Class383.Method07632(intPtr37, 2) == Enum082.LUA_TNUMBER)
			{
				int item = Class383.Method07515(intPtr37, 2);
				int number3342 = list.IndexOf(item);
				Class383.Method07616(intPtr37, number3342);
				return 1;
			}
			if (num == 3 && Class383.Method07632(intPtr37, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr37, 3) == Enum082.LUA_TNUMBER)
			{
				int item2 = Class383.Method07515(intPtr37, 2);
				int index = Class383.Method07515(intPtr37, 3);
				int iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = list.IndexOf(item2, index);
				Class383.Method07616(intPtr37, iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
				return 1;
			}
			if (num == 4 && Class383.Method07632(intPtr37, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr37, 3) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr37, 4) == Enum082.LUA_TNUMBER)
			{
				int item3 = Class383.Method07515(intPtr37, 2);
				int index2 = Class383.Method07515(intPtr37, 3);
				int count = Class383.Method07515(intPtr37, 4);
				int iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3 = list.IndexOf(item3, index2, count);
				Class383.Method07616(intPtr37, iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr37, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr37, "invalid arguments to System.Collections.Generic.List<int>.IndexOf!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00285(IntPtr intPtr38)
	{
		try
		{
			Class334 class334_79 = Class314.Method01031().Method00589(intPtr38);
			List<int> list = (List<int>)class334_79.Method06511(intPtr38, 1);
			Predicate<int> match = class334_79.Method06528<Predicate<int>>(intPtr38, 2);
			int number3343 = list.RemoveAll(match);
			Class383.Method07616(intPtr38, number3343);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr38, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00286(IntPtr intPtr39)
	{
		try
		{
			Class334 class334_80 = Class314.Method01031().Method00589(intPtr39);
			List<int> list = (List<int>)class334_80.Method06511(intPtr39, 1);
			Class383.Method07616(intPtr39, list.Count);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr39, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00287(IntPtr intPtr40)
	{
		try
		{
			Class334 class334_81 = Class314.Method01031().Method00589(intPtr40);
			List<int> list = (List<int>)class334_81.Method06511(intPtr40, 1);
			int num = Class383.Method07605(intPtr40);
			switch (num)
			{
			case 1:
				list.Sort();
				return 0;
			case 2:
				if (class334_81.Method06490<IComparer<int>>(intPtr40, 2))
				{
					IComparer<int> comparer = (IComparer<int>)class334_81.Method02215(intPtr40, 2, typeof(IComparer<int>));
					list.Sort(comparer);
					return 0;
				}
				break;
			}
			if (num == 2 && class334_81.Method06490<Comparison<int>>(intPtr40, 2))
			{
				Comparison<int> comparison = class334_81.Method06528<Comparison<int>>(intPtr40, 2);
				list.Sort(comparison);
				return 0;
			}
			if (num == 4 && Class383.Method07632(intPtr40, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr40, 3) == Enum082.LUA_TNUMBER && class334_81.Method06490<IComparer<int>>(intPtr40, 4))
			{
				int index = Class383.Method07515(intPtr40, 2);
				int count = Class383.Method07515(intPtr40, 3);
				IComparer<int> comparer2 = (IComparer<int>)class334_81.Method02215(intPtr40, 4, typeof(IComparer<int>));
				list.Sort(index, count, comparer2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr40, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr40, "invalid arguments to System.Collections.Generic.List<int>.Sort!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00288(IntPtr intPtr41)
	{
		try
		{
			Class334 class334_82 = Class314.Method01031().Method00589(intPtr41);
			List<int> list = (List<int>)class334_82.Method06511(intPtr41, 1);
			int[] arrayOfNumber58 = list.ToArray();
			class334_82.Method03480(intPtr41, arrayOfNumber58);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr41, "c# exception:" + ex);
		}
	}

	private static int Method00289(IntPtr intPtr42)
	{
		try
		{
			Class334 class334_83 = Class314.Method01031().Method00589(intPtr42);
			List<int> list = (List<int>)class334_83.Method06494(intPtr42, 0);
			int num = Class383.Method07605(intPtr42);
			switch (num)
			{
			case 1:
				list.Sort();
				return 0;
			case 2:
				if (class334_83.Method06490<IComparer<int>>(intPtr42, 8))
				{
					IComparer<int> comparer = (IComparer<int>)class334_83.Method02215(intPtr42, 3, typeof(IComparer<int>));
					list.Sort(comparer);
					return 0;
				}
				break;
			}
			if (num == 4 && class334_83.Method06490<Comparison<int>>(intPtr42, 8))
			{
				Comparison<int> comparison = class334_83.Method06528<Comparison<int>>(intPtr42, 4);
				list.Sort(comparison);
				return 0;
			}
			if (num == 3 && Class383.Method07632(intPtr42, 1) == Enum082.LUA_TNIL && Class383.Method07632(intPtr42, 0) == Enum082.LUA_TBOOLEAN && class334_83.Method06490<IComparer<int>>(intPtr42, 8))
			{
				int index = Class383.Method07515(intPtr42, 3);
				int count = Class383.Method07515(intPtr42, 3);
				IComparer<int> comparer2 = (IComparer<int>)class334_83.Method02215(intPtr42, 5, typeof(IComparer<int>));
				list.Sort(index, count, comparer2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr42, " [@]" + ex);
		}
		return Class383.Method07549(intPtr42, "6");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00290(IntPtr intPtr43)
	{
		try
		{
			Class334 class334_84 = Class314.Method01031().Method00589(intPtr43);
			List<int> list = (List<int>)class334_84.Method06511(intPtr43, 1);
			Predicate<int> match = class334_84.Method06528<Predicate<int>>(intPtr43, 2);
			bool flag1473 = list.Exists(match);
			Class383.Method07606(intPtr43, flag1473);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr43, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00291(IntPtr intPtr44)
	{
		try
		{
			Class334 class334_85 = Class314.Method01031().Method00589(intPtr44);
			List<int> list = (List<int>)class334_85.Method06511(intPtr44, 1);
			int num = Class383.Method07605(intPtr44);
			if (num == 2 && class334_85.Method06490<Predicate<int>>(intPtr44, 2))
			{
				Predicate<int> match = class334_85.Method06528<Predicate<int>>(intPtr44, 2);
				int number3344 = list.FindIndex(match);
				Class383.Method07616(intPtr44, number3344);
				return 1;
			}
			if (num == 3 && Class383.Method07632(intPtr44, 2) == Enum082.LUA_TNUMBER && class334_85.Method06490<Predicate<int>>(intPtr44, 3))
			{
				int startIndex = Class383.Method07515(intPtr44, 2);
				Predicate<int> match2 = class334_85.Method06528<Predicate<int>>(intPtr44, 3);
				int iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = list.FindIndex(startIndex, match2);
				Class383.Method07616(intPtr44, iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
				return 1;
			}
			if (num == 4 && Class383.Method07632(intPtr44, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr44, 3) == Enum082.LUA_TNUMBER && class334_85.Method06490<Predicate<int>>(intPtr44, 4))
			{
				int startIndex2 = Class383.Method07515(intPtr44, 2);
				int count = Class383.Method07515(intPtr44, 3);
				Predicate<int> match3 = class334_85.Method06528<Predicate<int>>(intPtr44, 4);
				int iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3 = list.FindIndex(startIndex2, count, match3);
				Class383.Method07616(intPtr44, iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr44, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr44, "invalid arguments to System.Collections.Generic.List<int>.FindIndex!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00292(IntPtr intPtr45)
	{
		try
		{
			Class334 class334_86 = Class314.Method01031().Method00589(intPtr45);
			List<int> list = (List<int>)class334_86.Method06511(intPtr45, 1);
			list.TrimExcess();
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr45, "c# exception:" + ex);
		}
	}
}
