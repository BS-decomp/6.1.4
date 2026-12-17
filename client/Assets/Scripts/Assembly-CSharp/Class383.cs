using System;
using System.Runtime.InteropServices;
using System.Text;

public class Class383
{
	private const string text303 = "xlua";

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_pgettable_bypath")]
	public static extern int Method07498(IntPtr intPtr1264, int number3136, string text1915);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_close")]
	public static extern void Method07499(IntPtr intPtr1265);

	public static byte[] Method07500(IntPtr intPtr1266, int number3137)
	{
		if (Method07632(intPtr1266, number3137) == Enum082.LUA_TSTRING)
		{
			IntPtr intPtr1467;
			IntPtr intPtr = Method07509(intPtr1266, number3137, out intPtr1467);
			if (intPtr != IntPtr.Zero)
			{
				int num = intPtr1467.ToInt32();
				byte[] array = new byte[num];
				Marshal.Copy(intPtr, array, 0, num);
				return array;
			}
		}
		return null;
	}

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_touserdata")]
	public static extern IntPtr Method07501(IntPtr intPtr1267, int number3138);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_unpack_float5")]
	public static extern bool Method07502(IntPtr intPtr1268, int number3141, out float number3140, out float number3142, out float number3139, out float number3144, out float number3143);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_pack_float2")]
	public static extern bool Method07503(IntPtr intPtr1269, int number3146, float number3145, float number3147);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_pushint64")]
	public static extern void Method07504(IntPtr intPtr1270, long longValue67);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_remove")]
	public static extern void Method07505(IntPtr intPtr1271, int number3148);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "gen_cls_newindexer")]
	public static extern int Method07506(IntPtr intPtr1272);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_upvalueindex")]
	public static extern int Method07507(int number3149);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_pushlstring")]
	public static extern void Method07508(IntPtr intPtr1273, byte[] arrayOfbyteValue168, int number3150);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_tolstring")]
	public static extern IntPtr Method07509(IntPtr intPtr1274, int number3151, out IntPtr intPtr1275);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_isuint64")]
	public static extern bool Method07510(IntPtr intPtr1276, int number3152);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_tag")]
	public static extern IntPtr Method07511();

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_pushnumber")]
	public static extern void Method07512(IntPtr intPtr1277, double doubleValue52);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_get_registry_index")]
	public static extern int Method07513();

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "luaL_ref")]
	public static extern int Method07514(IntPtr intPtr1278, int number3153);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_tointeger")]
	public static extern int Method07515(IntPtr intPtr1279, int number3154);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_unpack_float6")]
	public static extern bool Method07516(IntPtr intPtr1280, int number3157, out float number3156, out float number3158, out float number3155, out float number3161, out float number3159, out float number3160);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_unpack_float4")]
	public static extern bool Method07517(IntPtr intPtr1281, int number3164, out float number3163, out float number3165, out float number3162, out float number3166);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_setmetatable")]
	public static extern void Method07518(IntPtr intPtr1282, int number3167);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_rawseti")]
	public static extern void Method07519(IntPtr intPtr1283, int number3168, long longValue68);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "luaopen_xlua")]
	public static extern void Method07520(IntPtr intPtr1284);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_unpack_int8_t")]
	public static extern bool Method07521(IntPtr intPtr1285, int number3169, out byte byteValue293);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_isnumber")]
	public static extern bool Method07522(IntPtr intPtr1286, int number3170);

	public static bool Method07523(IntPtr intPtr1287, int number3171)
	{
		return Method07632(intPtr1287, number3171) == Enum082.LUA_TLIGHTUSERDATA;
	}

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_pack_float3")]
	public static extern bool Method07524(IntPtr intPtr1288, int number3174, float number3173, float number3175, float number3172);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_pack_int16_t")]
	public static extern bool Method07525(IntPtr intPtr1289, int number3176, short shortValue32);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_gettypeid")]
	public static extern int Method07526(IntPtr intPtr1290, int number3177);

	public static bool Method07527(IntPtr intPtr1291, int number3178)
	{
		return Method07632(intPtr1291, number3178) == Enum082.LUA_TTHREAD;
	}

	public static int Method07514(IntPtr intPtr1292)
	{
		return Method07514(intPtr1292, Class298.Method05676());
	}

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_pushuint64")]
	public static extern void Method07528(IntPtr intPtr1293, ulong ulongValue17);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_isinteger")]
	public static extern bool Method07529(IntPtr intPtr1294, int number3179);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_pushlightuserdata")]
	public static extern void Method07530(IntPtr intPtr1295, IntPtr intPtr1296);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_pushnil")]
	public static extern void Method07531(IntPtr intPtr1297);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_insert")]
	public static extern void Method07532(IntPtr intPtr1298, int number3180);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_pack_float")]
	public static extern bool Method07533(IntPtr intPtr1299, int number3181, float number3182);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_rawget")]
	public static extern void Method07534(IntPtr intPtr1300, int number3183);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "gen_cls_indexer")]
	public static extern int Method07535(IntPtr intPtr1301);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_unpack_int16_t")]
	public static extern bool Method07536(IntPtr intPtr1302, int number3184, out short shortValue33);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_atpanic")]
	public static extern void Method07537(IntPtr intPtr1303, Delegate029 delegate029_28);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_pack_float6")]
	public static extern bool Method07538(IntPtr intPtr1304, int number3187, float number3186, float number3188, float number3185, float number3191, float number3189, float number3190);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_toboolean")]
	public static extern bool Method07539(IntPtr intPtr1305, int number3192);

	public static int Method07540(IntPtr intPtr1306, string text1917, string text1916)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(text1917);
		return Method07575(intPtr1306, bytes, bytes.Length, text1916);
	}

	public static bool Method07541(IntPtr intPtr1307, int number3193)
	{
		return Method07632(intPtr1307, number3193) == Enum082.LUA_TTHREAD;
	}

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_pushthread")]
	public static extern int Method07542(IntPtr intPtr1308);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_touint64")]
	public static extern ulong Method07543(IntPtr intPtr1309, int number3194);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_pack_int8_t")]
	public static extern bool Method07544(IntPtr intPtr1310, int number3195, byte byteValue294);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_unpack_double")]
	public static extern bool Method07545(IntPtr intPtr1311, int number3196, out double doubleValue53);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_unpack_float2")]
	public static extern bool Method07546(IntPtr intPtr1312, int number3198, out float number3197, out float number3199);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "load_error_func")]
	public static extern int Method07547(IntPtr intPtr1313, int number3200);

	public static void Method07548(IntPtr intPtr1314, int number3201)
	{
		Method07590(intPtr1314, Class298.Method05676(), number3201);
	}

	public static int Method07549(IntPtr intPtr1315, string text1918)
	{
		Method07602(intPtr1315, text1918);
		return 0;
	}

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_rawequal")]
	public static extern int Method07550(IntPtr intPtr1316, int number3203, int number3202);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_getloaders")]
	public static extern void Method07551(IntPtr intPtr1317);

	public static void Method07552(IntPtr intPtr1318)
	{
		Method07576(intPtr1318, 0, 0);
	}

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_pack_int32_t")]
	public static extern bool Method07553(IntPtr intPtr1319, int number3204, int number3205);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_pack_decimal")]
	public static extern bool Method07554(IntPtr intPtr1320, int number3206, ref decimal decimalValue20);

	public static void Method07555(IntPtr intPtr1321, byte[] arrayOfbyteValue169)
	{
		if (arrayOfbyteValue169 == null)
		{
			Method07531(intPtr1321);
		}
		else
		{
			Method07508(intPtr1321, arrayOfbyteValue169, arrayOfbyteValue169.Length);
		}
	}

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_isint64")]
	public static extern bool Method07556(IntPtr intPtr1322, int number3207);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_setupvalue")]
	public static extern IntPtr Method07557(IntPtr intPtr1323, int number3208, int number3209);

	public static void Method07558(IntPtr intPtr1324, string text1919)
	{
		if (text1919 == null)
		{
			Method07531(intPtr1324);
			return;
		}
		int length = text1919.Length;
		if (Class263.arrayOfbyteValue19.Length < length)
		{
			Class263.arrayOfbyteValue19 = new byte[length];
		}
		int bytes = Encoding.UTF8.GetBytes(text1919, 0, length, Class263.arrayOfbyteValue19, 0);
		Method07508(intPtr1324, Class263.arrayOfbyteValue19, bytes);
	}

	public static int Method07559(IntPtr intPtr1325)
	{
		Method07609(intPtr1325);
		return 0;
	}

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_pack_float5")]
	public static extern bool Method07560(IntPtr intPtr1326, int number3212, float number3211, float number3213, float number3210, float number3215, float number3214);

	public static void Method07561(IntPtr intPtr1327, int number3216)
	{
		Method07590(intPtr1327, Class298.Method05678(), number3216);
	}

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_tocsobj_fast")]
	public static extern int Method07562(IntPtr intPtr1328, int number3217);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_tothread")]
	public static extern IntPtr Method07563(IntPtr intPtr1329, int number3218);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_setglobal")]
	public static extern int Method07564(IntPtr intPtr1330, string text1920);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_tryget_cachedud")]
	public static extern int Method07565(IntPtr intPtr1331, int number3219, int number3220);

	public static void Method07566(IntPtr intPtr1332, Delegate029 delegate029_29, int number3221 = 0)
	{
		IntPtr functionPointerForDelegate = Marshal.GetFunctionPointerForDelegate(delegate029_29);
		Method07600(intPtr1332, functionPointerForDelegate, number3221);
	}

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_objlen")]
	public static extern uint Method07567(IntPtr intPtr1333, int number3222);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_tocsobj_safe")]
	public static extern int Method07568(IntPtr intPtr1334, int number3223);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "luaL_where")]
	public static extern void Method07569(IntPtr intPtr1335, int number3224);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_getupvalue")]
	public static extern IntPtr Method07570(IntPtr intPtr1336, int number3225, int number3226);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_replace")]
	public static extern void Method07571(IntPtr intPtr1337, int number3227);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_pack_float4")]
	public static extern bool Method07572(IntPtr intPtr1338, int number3230, float number3229, float number3231, float number3228, float number3232);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_pushcclosure")]
	public static extern void Method07573(IntPtr intPtr1340, IntPtr intPtr1339, int number3233);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_unpack_decimal")]
	public static extern bool Method07574(IntPtr intPtr1341, int number3234, out byte byteValue295, out byte byteValue296, out int number3235, out ulong ulongValue18);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xluaL_loadbuffer")]
	public static extern int Method07575(IntPtr intPtr1342, byte[] arrayOfbyteValue170, int number3236, string text1921);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_createtable")]
	public static extern void Method07576(IntPtr intPtr1343, int number3238, int number3237);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "luaL_unref")]
	public static extern void Method07577(IntPtr intPtr1344, int number3239, int number3240);

	public static bool Method07578(IntPtr intPtr1345, int number3241)
	{
		return Method07632(intPtr1345, number3241) == Enum082.LUA_TTHREAD;
	}

	public static bool Method07579(IntPtr intPtr1346, int number3242)
	{
		return Method07632(intPtr1346, number3242) == Enum082.LUA_TNIL;
	}

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_getglobal")]
	public static extern int Method07580(IntPtr intPtr1347, string text1922);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_get_lib_version")]
	public static extern int Method07581();

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_unpack_float")]
	public static extern bool Method07582(IntPtr intPtr1348, int number3243, out float number3244);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "luaL_openlibs")]
	public static extern void Method07583(IntPtr intPtr1349);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "luaL_newmetatable")]
	public static extern int Method07584(IntPtr intPtr1350, string text1923);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "get_error_func_ref")]
	public static extern int Method07585(IntPtr intPtr1351);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_pack_int64_t")]
	public static extern bool Method07586(IntPtr intPtr1352, int number3245, long longValue69);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_pushvalue")]
	public static extern void Method07587(IntPtr intPtr1353, int number3246);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "luaopen_i64lib")]
	public static extern int Method07588(IntPtr intPtr1354);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "gen_obj_indexer")]
	public static extern int Method07589(IntPtr intPtr1355);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_rawgeti")]
	public static extern void Method07590(IntPtr intPtr1356, int number3247, long longValue70);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "gen_obj_newindexer")]
	public static extern int Method07591(IntPtr intPtr1357);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_psettable_bypath")]
	public static extern int Method07592(IntPtr intPtr1358, int number3248, string text1924);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_isstring")]
	public static extern bool Method07593(IntPtr intPtr1359, int number3249);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_tonumber")]
	public static extern double Method07594(IntPtr intPtr1360, int number3250);

	public static void Method07595(IntPtr intPtr1361, int number3251)
	{
		Method07577(intPtr1361, Class298.Method05676(), number3251);
	}

	public static bool Method07596(IntPtr intPtr1362, int number3252)
	{
		return Method07632(intPtr1362, number3252) == Enum082.LUA_TTABLE;
	}

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_pushcstable")]
	public static extern void Method07597(IntPtr intPtr1363, uint uintValue39, int number3253);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_pack_double")]
	public static extern bool Method07598(IntPtr intPtr1364, int number3254, double doubleValue54);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_rawset")]
	public static extern void Method07599(IntPtr intPtr1365, int number3255);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_push_csharp_function")]
	public static extern void Method07600(IntPtr intPtr1367, IntPtr intPtr1366, int number3256);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_checkstack")]
	public static extern bool Method07601(IntPtr intPtr1368, int number3257);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_csharp_str_error")]
	public static extern int Method07602(IntPtr intPtr1369, string text1925);

	public static bool Method07603(IntPtr intPtr1370, int number3258)
	{
		return Method07632(intPtr1370, number3258) == Enum082.LUA_TFUNCTION;
	}

	public static void Method07604(IntPtr intPtr1371, Delegate029 delegate029_30, int number3259 = 0)
	{
		IntPtr functionPointerForDelegate = Marshal.GetFunctionPointerForDelegate(delegate029_30);
		Method07600(intPtr1371, functionPointerForDelegate, number3259);
	}

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_gettop")]
	public static extern int Method07605(IntPtr intPtr1372);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_pushboolean")]
	public static extern void Method07606(IntPtr intPtr1373, bool flag1462);

	public static string Method07607(IntPtr intPtr1374, int number3260)
	{
		IntPtr intPtr1468;
		IntPtr intPtr = Method07509(intPtr1374, number3260, out intPtr1468);
		if (intPtr != IntPtr.Zero)
		{
			string text = Marshal.PtrToStringAnsi(intPtr, intPtr1468.ToInt32());
			if (text == null)
			{
				int num = intPtr1468.ToInt32();
				byte[] array = new byte[num];
				Marshal.Copy(intPtr, array, 0, num);
				return Encoding.UTF8.GetString(array);
			}
			return text;
		}
		return null;
	}

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_touint")]
	public static extern uint Method07608(IntPtr intPtr1375, int number3261);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_csharp_error")]
	public static extern int Method07609(IntPtr intPtr1376);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_next")]
	public static extern int Method07610(IntPtr intPtr1377, int number3262);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_pgettable")]
	public static extern int Method07611(IntPtr intPtr1378, int number3263);

	public static bool Method07612(IntPtr intPtr1379, int number3264, string text1926)
	{
		return Method07612(intPtr1379, number3264, text1926, text1926.Length);
	}

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_pcall")]
	public static extern int Method07613(IntPtr intPtr1380, int number3266, int number3267, int number3265);

	public static bool Method07614(IntPtr intPtr1381, int number3268)
	{
		return Method07632(intPtr1381, number3268) == Enum082.LUA_TBOOLEAN;
	}

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "luaL_newstate")]
	public static extern IntPtr Method07615();

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_pushinteger")]
	public static extern void Method07616(IntPtr intPtr1382, int number3269);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_unpack_int32_t")]
	public static extern bool Method07617(IntPtr intPtr1383, int number3270, out int number3271);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_is_eq_str")]
	public static extern bool Method07612(IntPtr intPtr1384, int number3273, string text1927, int number3272);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_pushcsobj")]
	public static extern void Method07618(IntPtr intPtr1385, int number3274, int number3275, bool flag1463, int number3276);

	public static void Method07619(IntPtr intPtr1386, string text1928)
	{
		Method07558(intPtr1386, text1928);
		Method07534(intPtr1386, Class298.Method05676());
	}

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_pushuint")]
	public static extern void Method07620(IntPtr intPtr1387, uint uintValue40);

	public static void Method07555(IntPtr intPtr1388, string text1929)
	{
		if (text1929 == null)
		{
			Method07531(intPtr1388);
		}
		else if (Encoding.UTF8.GetByteCount(text1929) > Class263.arrayOfbyteValue19.Length)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(text1929);
			Method07508(intPtr1388, bytes, bytes.Length);
		}
		else
		{
			int bytes2 = Encoding.UTF8.GetBytes(text1929, 0, text1929.Length, Class263.arrayOfbyteValue19, 0);
			Method07508(intPtr1388, Class263.arrayOfbyteValue19, bytes2);
		}
	}

	public static void Method07621(IntPtr intPtr1389, string text1930)
	{
		Method07558(intPtr1389, text1930);
		Method07534(intPtr1389, Class298.Method05678());
	}

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "luaopen_perflib")]
	public static extern int Method07622(IntPtr intPtr1390);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "luaopen_socket_core")]
	public static extern int Method07623(IntPtr intPtr1391);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_pushstruct")]
	public static extern IntPtr Method07624(IntPtr intPtr1392, uint uintValue41, int number3277);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_settop")]
	public static extern void Method07625(IntPtr intPtr1393, int number3278);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_unpack_int64_t")]
	public static extern bool Method07626(IntPtr intPtr1394, int number3279, out long longValue71);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_setfenv")]
	public static extern int Method07627(IntPtr intPtr1395, int number3280);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_gc")]
	public static extern int Method07628(IntPtr intPtr1396, Enum033 enum033_1, int number3281);

	public static bool Method07629(IntPtr intPtr1397, int number3282)
	{
		return Method07632(intPtr1397, number3282) == Enum082.LUA_TNIL;
	}

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_toint64")]
	public static extern long Method07630(IntPtr intPtr1398, int number3283);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_psettable")]
	public static extern int Method07631(IntPtr intPtr1399, int number3284);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "lua_type")]
	public static extern Enum082 Method07632(IntPtr intPtr1400, int number3285);

	[DllImport("xlua", CallingConvention = CallingConvention.Cdecl, EntryPoint = "xlua_unpack_float3")]
	public static extern bool Method07633(IntPtr intPtr1401, int number3288, out float number3287, out float number3289, out float number3286);

	public static void Method07634(IntPtr intPtr1402, int number3290)
	{
		Method07625(intPtr1402, -number3290 - 1);
	}
}
