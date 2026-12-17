using System;
using System.Collections.Generic;
using System.Reflection;

internal class Class263
{
	internal delegate bool Delegate055(Type type100, IntPtr intPtr1027, Class334 class334_36, object value290, int number2317);

	internal delegate bool Delegate056(Type type101, IntPtr intPtr1028, Class334 class334_37, object value291, int number2319, int number2318);

	internal static byte[] arrayOfbyteValue19;

	internal static Delegate055 delegate055_1;

	internal static Delegate056 delegate056_1;

	internal static volatile Class314 class314_1;

	internal static int number585;

	internal static Dictionary<string, string> dictionary85;

	internal static Dictionary<Type, IEnumerable<MethodInfo>> dictionary86;

	internal static Delegate029 delegate029_9;

	static Class263()
	{
		arrayOfbyteValue19 = new byte[256];
		delegate055_1 = null;
		delegate056_1 = null;
		class314_1 = new Class314();
		number585 = -10000;
		dictionary85 = new Dictionary<string, string>
		{
			{ "op_Addition", "__add" },
			{ "op_Subtraction", "__sub" },
			{ "op_Multiply", "__mul" },
			{ "op_Division", "__div" },
			{ "op_Equality", "__eq" },
			{ "op_UnaryNegation", "__unm" },
			{ "op_LessThan", "__lt" },
			{ "op_LessThanOrEqual", "__le" },
			{ "op_Modulus", "__mod" },
			{ "op_BitwiseAnd", "__band" },
			{ "op_BitwiseOr", "__bor" },
			{ "op_ExclusiveOr", "__bxor" },
			{ "op_OnesComplement", "__bnot" },
			{ "op_LeftShift", "__shl" },
			{ "op_RightShift", "__shr" }
		};
		dictionary86 = null;
		delegate029_9 = Class089.Method02096;
		dictionary86 = new Dictionary<Type, IEnumerable<MethodInfo>>();
		delegate055_1 = Class172.Method03497;
		delegate056_1 = Class172.Method03521;
	}
}
