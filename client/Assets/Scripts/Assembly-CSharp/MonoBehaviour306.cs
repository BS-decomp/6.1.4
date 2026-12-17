using System;
using UnityEngine;

[Attribute009(Enum008.No)]
public class MonoBehaviour306 : MonoBehaviour
{
	private Class320 class320_6 = new Class320();

	private Delegate010 delegate010_1;

	private Delegate026 delegate026_1;

	private Delegate012 delegate012_1;

	private Delegate057 delegate057_1;

	private Delegate023 delegate023_1;

	private Delegate042 delegate042_1;

	private Action callback165;

	private Interface002 interface002_1;

	[NonSerialized]
	public double[] arrayOfdoubleValue1 = new double[2] { 1.0, 2.0 };

	[NonSerialized]
	public Vector3[] arrayOfVector3_14 = new Vector3[2]
	{
		new Vector3(1f, 2f, 3f),
		new Vector3(4f, 5f, 6f)
	};

	[NonSerialized]
	public Struct010[] arrayOfStruct010_1 = new Struct010[2]
	{
		new Struct010(1, 2),
		new Struct010(3, 4)
	};

	[NonSerialized]
	public Enum011[] arrayOfEnum011_1 = new Enum011[2]
	{
		Enum011.E1,
		Enum011.E2
	};

	[NonSerialized]
	public decimal[] arrayOfdecimalValue1 = new decimal[2] { 1.00001m, 2.00002m };

	public Vector3 Method05508(Vector3 vector3_365)
	{
		return vector3_365;
	}

	public Enum011 Method05509(Enum011 enum011_2)
	{
		return enum011_2;
	}

	private void Start()
	{
		class320_6.Method06088("\n                function id(...)\n                    return ...\n                end\n\n                function add(a, b) return a + b end\n            \n                function array_exchange(arr)\n                    arr[0], arr[1] = arr[1], arr[0]\n                end\n\n                local v3 = CS.UnityEngine.Vector3(7, 8, 9)\n                local vt = CS.XLuaTest.MyStruct(5, 6)\n\n                function lua_access_csharp()\n                    monoBehaviour:FloatParamMethod(123) --primitive\n                    monoBehaviour:Vector3ParamMethod(v3) --vector3\n                    local rnd = math.random(1, 100)\n                    local r = monoBehaviour:Vector3ParamMethod({x = 1, y = 2, z = rnd}) --vector3\n                    assert(r.x == 1 and r.y == 2 and r.z == rnd)\n                    monoBehaviour:StructParamMethod(vt) --custom struct\n                    r = monoBehaviour:StructParamMethod({a = 1, b = rnd, e = {c = rnd}})\n                    assert(r.b == rnd and r.e.c == rnd)\n                    monoBehaviour:EnumParamMethod(CS.XLuaTest.MyEnum.E2) --enum\n                    monoBehaviour:DecimalParamMethod(monoBehaviour.a5[0])\n                    monoBehaviour.a1[0], monoBehaviour.a1[1] = monoBehaviour.a1[1], monoBehaviour.a1[0] -- field\n                end\n\n                exchanger = {\n                    exchange = function(self, arr)\n                        array_exchange(arr)\n                    end\n                }\n\n                A = { B = { C = 789}}\n                GDATA = 1234;\n            ");
		class320_6.Method06098().Method00210("monoBehaviour", this);
		class320_6.Method06098().Method00607<string, Delegate010>("id", out delegate010_1);
		class320_6.Method06098().Method00607<string, Delegate026>("id", out delegate026_1);
		class320_6.Method06098().Method00607<string, Delegate012>("id", out delegate012_1);
		class320_6.Method06098().Method00607<string, Delegate057>("id", out delegate057_1);
		class320_6.Method06098().Method00607<string, Delegate023>("id", out delegate023_1);
		class320_6.Method06098().Method00607<string, Delegate042>("array_exchange", out delegate042_1);
		class320_6.Method06098().Method00607<string, Action>("lua_access_csharp", out callback165);
		class320_6.Method06098().Method00607<string, Interface002>("exchanger", out interface002_1);
		class320_6.Method06098().Method00210("g_int", 123);
		class320_6.Method06098().Method00210(123, 456);
		int number3519;
		class320_6.Method06098().Method00607<string, int>("g_int", out number3519);
		Debug.Log("g_int:" + number3519);
		class320_6.Method06098().Method00607<int, int>(123, out number3519);
		Debug.Log("123:" + number3519);
	}

	public decimal Method05510(decimal decimalValue16)
	{
		return decimalValue16;
	}

	public decimal Method05511(decimal decimalValue17)
	{
		return decimalValue17;
	}

	public Struct010 Method05512(Struct010 struct010_2)
	{
		return struct010_2;
	}

	public Vector3 Method05513(Vector3 vector3_366)
	{
		return vector3_366;
	}

	public Struct010 Method05514(Struct010 struct010_3)
	{
		return struct010_3;
	}

	public Struct010 Method05515(Struct010 struct010_4)
	{
		return struct010_4;
	}

	public float Method05516(float number2414)
	{
		return number2414;
	}

	private void Update()
	{
		delegate010_1(1);
		Vector3 vector3_580 = new Vector3(1f, 2f, 3f);
		delegate026_1(vector3_580);
		Struct010 struct010_5 = new Struct010(5, 6);
		delegate012_1(struct010_5);
		delegate057_1(Enum011.E1);
		decimal num = -32132143143100109.00010001010m;
		decimal num2 = delegate023_1(num);
		delegate042_1(arrayOfdoubleValue1);
		delegate042_1(arrayOfVector3_14);
		delegate042_1(arrayOfStruct010_1);
		delegate042_1(arrayOfEnum011_1);
		delegate042_1(arrayOfdecimalValue1);
		callback165();
		interface002_1.Method00469(arrayOfVector3_14);
		class320_6.Method06098().Method00210("g_int", 456);
		int number3520;
		class320_6.Method06098().Method00607<string, int>("g_int", out number3520);
		class320_6.Method06098().Method00210(123.0001, struct010_5);
		Struct010 IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2;
		class320_6.Method06098().Method00607<double, Struct010>(123.0001, out IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
		decimal IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3 = 0.0000001m;
		class320_6.Method06098().Method00210((byte)12, num);
		class320_6.Method06098().Method00607<byte, decimal>(12, out IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3);
		int num3 = class320_6.Method06098().Method00607<int>("GDATA");
		class320_6.Method06098().Method02246("GDATA", num3 + 1);
		int num4 = class320_6.Method06098().Method02248<int>("A.B.C");
		class320_6.Method06098().Method02246("A.B.C", num4 + 1);
		class320_6.Method06086();
	}

	public float Method05517(float number2415)
	{
		return number2415;
	}

	private void OnDestroy()
	{
		delegate010_1 = null;
		delegate026_1 = null;
		delegate012_1 = null;
		delegate057_1 = null;
		delegate023_1 = null;
		delegate042_1 = null;
		callback165 = null;
		interface002_1 = null;
		class320_6.Dispose();
	}
}
