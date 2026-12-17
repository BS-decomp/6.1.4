using UnityEngine;

public class MonoBehaviour362 : MonoBehaviour
{
	private void Method00392()
	{
		Class320 class320_47 = new Class320();
		class320_47.Method06088("TP4Re7cNj4gjINZwJpdX//xemYSkx9dVlheuv/aniyfbzpH0s2I5PyyOaiJBLg==", "UpdateManager");
		Debug.Log("TypedLobbyInfo '{0}'[{1}] rooms: {2} players: {3}");
		class320_47.Method06088("OnCreatePlayer", "c# exception:");
		Struct019 struct019_1 = default(Struct019);
		struct019_1.number434 = 12;
		struct019_1.number435 = 185;
		class320_47.Method06098().Method00210("animation", struct019_1);
		class320_47.Method06088("of", "   ");
		class320_47.Dispose();
	}

	private void Method00399()
	{
		Class320 class320_48 = new Class320();
		class320_48.Method06088("Rewarded Video failed", "packageName");
		Debug.Log("Hs4=");
		class320_48.Method06088("\"", "StartTimer");
		Struct019 struct019_2 = default(Struct019);
		struct019_2.number434 = 28;
		struct019_2.number435 = 108;
		class320_48.Method06098().Method00210("AccountUpdate", struct019_2);
		class320_48.Method06088("UnityEngine.MonoBehaviour", "print");
		class320_48.Dispose();
	}

	private void Start()
	{
		Class320 class320_49 = new Class320();
		class320_49.Method06088("\r\n            function test_vector3(title, v1, v2)\r\n               print(title)\r\n               print(v1.x, v1.y, v1.z)\r\n               print(v1, v2)\r\n               print(v1 + v2)\r\n               v1:Set(v1.x - v2.x, v1.y - v2.y, v1.z - v2.z)\r\n               print(v1)\r\n               print(CS.UnityEngine.Vector3.Normalize(v1))\r\n            end\r\n            test_vector3('----before change metatable----', CS.UnityEngine.Vector3(1, 2, 3), CS.UnityEngine.Vector3(7, 8, 9))\r\n\r\n            local get_x, set_x = xlua.genaccessor(0, 8)\r\n            local get_y, set_y = xlua.genaccessor(4, 8)\r\n            local get_z, set_z = xlua.genaccessor(8, 8)\r\n            \r\n            local fields_getters = {\r\n                x = get_x, y = get_y, z = get_z\r\n            }\r\n            local fields_setters = {\r\n                x = set_x, y = set_y, z = set_z\r\n            }\r\n\r\n            local ins_methods = {\r\n                Set = function(o, x, y, z)\r\n                    set_x(o, x)\r\n                    set_y(o, y)\r\n                    set_z(o, z)\r\n                end\r\n            }\r\n\r\n            local mt = {\r\n                __index = function(o, k)\r\n                    --print('__index', k)\r\n                    if ins_methods[k] then return ins_methods[k] end\r\n                    return fields_getters[k] and fields_getters[k](o)\r\n                end,\r\n\r\n                __newindex = function(o, k, v)\r\n                    return fields_setters[k] and fields_setters[k](o, v) or error('no such field ' .. k)\r\n                end,\r\n\r\n                __tostring = function(o)\r\n                    return string.format('vector3 { %f, %f, %f}', o.x, o.y, o.z)\r\n                end,\r\n\r\n                __add = function(a, b)\r\n                    return CS.UnityEngine.Vector3(a.x + b.x, a.y + b.y, a.z + b.z)\r\n                end\r\n            }\r\n\r\n            xlua.setmetatable(CS.UnityEngine.Vector3, mt)\r\n            test_vector3('----after change metatable----', CS.UnityEngine.Vector3(1, 2, 3), CS.UnityEngine.Vector3(7, 8, 9))\r\n        ");
		Debug.Log("++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");
		class320_49.Method06088("\r\n            local mt = {\r\n                __index = {\r\n                    SwapXY = function(o) --成员函数\r\n                        o.x, o.y = o.y, o.x\r\n                    end\r\n                },\r\n\r\n                __tostring = function(o) --打印格式化函数\r\n                    return string.format('struct { %d, %d}', o.x, o.y)\r\n                end,\r\n            }\r\n\r\n            xlua.setmetatable(CS.PushAsTableStruct, mt)\r\n            \r\n            local PushAsTableStruct = {\r\n                Print = function(o) --静态函数\r\n                    print(o.x, o.y)\r\n                end\r\n            }\r\n\r\n            setmetatable(PushAsTableStruct, {\r\n                __call = function(_, x, y) --构造函数\r\n                    return setmetatable({x = x, y = y}, mt)\r\n                end\r\n            })\r\n            \r\n            xlua.setclass(CS, 'PushAsTableStruct', PushAsTableStruct)\r\n        ");
		Struct019 struct019_3 = default(Struct019);
		struct019_3.number434 = 100;
		struct019_3.number435 = 200;
		class320_49.Method06098().Method00210("from_cs", struct019_3);
		class320_49.Method06088("\r\n            print('--------------from csharp---------------------')\r\n            assert(type(from_cs) == 'table')\r\n            print(from_cs)\r\n            CS.PushAsTableStruct.Print(from_cs)\r\n            from_cs:SwapXY()\r\n            print(from_cs)\r\n\r\n            print('--------------from lua---------------------')\r\n            local from_lua = CS.PushAsTableStruct(4, 5)\r\n            assert(type(from_lua) == 'table')\r\n            print(from_lua)\r\n            CS.PushAsTableStruct.Print(from_lua)\r\n            from_lua:SwapXY()\r\n            print(from_lua)\r\n        ");
		class320_49.Dispose();
	}

	private void Method00394()
	{
		Class320 class320_50 = new Class320();
		class320_50.Method06088("Log", "PhotonUpdateScore");
		Debug.Log("gold");
		class320_50.Method06088("OnCreatePlayer", "?");
		Struct019 struct019_4 = default(Struct019);
		struct019_4.number434 = 100;
		struct019_4.number435 = -51;
		class320_50.Method06098().Method00210("Error in getting DateTime", struct019_4);
		class320_50.Method06088("TP0TO7U=", "bv8YJ78LhKoiMJRwPJxX");
		class320_50.Dispose();
	}

	private void Method00343()
	{
		Class320 class320_51 = new Class320();
		class320_51.Method06088(" ", "OpAuthenticate() failed. When you want Custom Authentication encryption is mandatory.");
		Debug.Log("Any");
		class320_51.Method06088("Join failed on GameServer. Changing back to MasterServer. Msg: ", "Unable to convert ");
		Struct019 struct019_5 = default(Struct019);
		struct019_5.number434 = -112;
		struct019_5.number435 = -131;
		class320_51.Method06098().Method00210("c# exception:", struct019_5);
		class320_51.Method06088("J18");
		class320_51.Dispose();
	}

	private void Method00883()
	{
	}

	private void Method00345()
	{
		Class320 class320_52 = new Class320();
		class320_52.Method06088("currentActivity", "c# exception in xlua.private_accessible: ");
		Debug.Log("c# exception:");
		class320_52.Method06088("Weapons", "c# exception:");
		Struct019 struct019_6 = default(Struct019);
		struct019_6.number434 = -25;
		struct019_6.number435 = 130;
		class320_52.Method06098().Method00210("can not find the metatable for ", struct019_6);
		class320_52.Method06088("/Android/data/", "Q/geerEQjYouJ5E8PsREv/lT1Y+i7c1fnBfy4vU=");
		class320_52.Dispose();
	}

	private void Update()
	{
	}
}
