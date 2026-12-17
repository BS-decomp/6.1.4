using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using XLua;

public class Class320 : IDisposable
{
	internal struct Struct027
	{
		public int number737;

		public bool flag494;
	}

	public delegate byte[] Delegate078(ref string text1623);

	private const int number738 = 103;

	internal IntPtr intPtr4;

	private Class105 class105_4;

	internal Class334 class334_8;

	internal int number739 = -1;

	private static List<Action<Class320, Class334>> listOfCallback4;

	private int number740;

	private int number741 = 20;

	private Func<object, bool> func19 = Method06112;

	private bool flag495;

	private Queue<Struct027> queue1 = new Queue<Struct027>();

	private string text241 = " \r\n            local metatable = {}\r\n            local rawget = rawget\r\n            local setmetatable = setmetatable\r\n            local import_type = xlua.import_type\r\n            local load_assembly = xlua.load_assembly\r\n\r\n            function metatable:__index(key) \r\n                local fqn = rawget(self,'.fqn')\r\n                fqn = ((fqn and fqn .. '.') or '') .. key\r\n\r\n                local obj = import_type(fqn)\r\n\r\n                if obj == nil then\r\n                    -- It might be an assembly, so we load it too.\r\n                    obj = { ['.fqn'] = fqn }\r\n                    setmetatable(obj, metatable)\r\n                elseif obj == true then\r\n                    return rawget(self, key)\r\n                end\r\n\r\n                -- Cache this lookup\r\n                rawset(self, key, obj)\r\n                return obj\r\n            end\r\n\r\n            -- A non-type has been called; e.g. foo = System.Foo()\r\n            function metatable:__call(...)\r\n                error('No such type: ' .. rawget(self,'.fqn'), 2)\r\n            end\r\n\r\n            CS = CS or {}\r\n            setmetatable(CS, metatable)\r\n\r\n            typeof = function(t) return t.UnderlyingSystemType end\r\n            cast = xlua.cast\r\n            if not setfenv or not getfenv then\r\n                local function getfunction(level)\r\n                    local info = debug.getinfo(level + 1, 'f')\r\n                    return info and info.func\r\n                end\r\n\r\n                function setfenv(fn, env)\r\n                  if type(fn) == 'number' then fn = getfunction(fn + 1) end\r\n                  local i = 1\r\n                  while true do\r\n                    local name = debug.getupvalue(fn, i)\r\n                    if name == '_ENV' then\r\n                      debug.upvaluejoin(fn, i, (function()\r\n                        return env\r\n                      end), 1)\r\n                      break\r\n                    elseif not name then\r\n                      break\r\n                    end\r\n\r\n                    i = i + 1\r\n                  end\r\n\r\n                  return fn\r\n                end\r\n\r\n                function getfenv(fn)\r\n                  if type(fn) == 'number' then fn = getfunction(fn + 1) end\r\n                  local i = 1\r\n                  while true do\r\n                    local name, val = debug.getupvalue(fn, i)\r\n                    if name == '_ENV' then\r\n                      return val\r\n                    elseif not name then\r\n                      break\r\n                    end\r\n                    i = i + 1\r\n                  end\r\n                end\r\n            end\r\n\r\n            xlua.hotfix = function(cs, field, func)\r\n                if func == nil then func = false end\r\n                local tbl = (type(field) == 'table') and field or {[field] = func}\r\n                for k, v in pairs(tbl) do\r\n                    local cflag = ''\r\n                    if k == '.ctor' then\r\n                        cflag = '_c'\r\n                        k = 'ctor'\r\n                    end\r\n                    local f = type(v) == 'function' and v or nil\r\n                    xlua.access(cs, cflag .. '__Hotfix0_'..k, f) -- at least one\r\n                    pcall(function()\r\n                        for i = 1, 99 do\r\n                            xlua.access(cs, cflag .. '__Hotfix'..i..'_'..k, f)\r\n                        end\r\n                    end)\r\n                end\r\n            end\r\n            xlua.getmetatable = function(cs)\r\n                return xlua.metatable_operation(cs)\r\n            end\r\n            xlua.setmetatable = function(cs, mt)\r\n                return xlua.metatable_operation(cs, mt)\r\n            end\r\n            xlua.setclass = function(parent, name, impl)\r\n                impl.UnderlyingSystemType = parent[name].UnderlyingSystemType\r\n                rawset(parent, name, impl)\r\n            end\r\n            ";

	internal List<Delegate078> listOfDelegate078_1 = new List<Delegate078>();

	internal Dictionary<string, Delegate029> dictionary93 = new Dictionary<string, Delegate029>();

	internal IntPtr IntPtrProp1
	{
		get
		{
			return Method06091();
		}
	}

	public Class105 Class105Prop1
	{
		get
		{
			return Method06098();
		}
	}

	public int NumberProp104
	{
		get
		{
			return Method06083();
		}
		set
		{
			Method06094(value);
		}
	}

	public int NumberProp105
	{
		get
		{
			return Method06096();
		}
		set
		{
			Method06087(value);
		}
	}

	public int NumberProp106
	{
		get
		{
			return Method06106();
		}
	}

	public Class320()
	{
		if (Class383.Method07581() != 103 && Class383.Method07581() != 102)
		{
			throw new InvalidProgramException("wrong lib version expect:" + 103 + " but got:" + Class383.Method07581());
		}
		Class298.Method05674(Class383.Method07513());
		intPtr4 = Class383.Method07615();
		Class383.Method07520(intPtr4);
		Class383.Method07588(intPtr4);
		Class383.Method07622(intPtr4);
		class334_8 = new Class334(this, intPtr4);
		class334_8.Method06519(intPtr4);
		class334_8.Method06497(intPtr4);
		Class314.Method01031().Method00212(intPtr4, class334_8);
		Class383.Method07537(intPtr4, Class172.Method03493);
		Class383.Method07566(intPtr4, Class172.Method03505);
		if (Class383.Method07564(intPtr4, "print") != 0)
		{
			throw new Exception("call xlua_setglobal fail!");
		}
		Class347.Method06497(intPtr4);
		Method06105(Class172.Method03499, 2);
		Method06105(Class172.Method03500, 3);
		Method06105(Class172.Method03524, 4);
		Method06105(Class172.Method03501, -1);
		Method06088(text241, "Init");
		text241 = null;
		Method06084("socket.core", Class172.Method03523);
		Method06084("socket", Class172.Method03523);
		Class383.Method07552(intPtr4);
		Class383.Method07558(intPtr4, "__index");
		Class383.Method07566(intPtr4, Class172.Method03507);
		Class383.Method07599(intPtr4, -3);
		Class383.Method07558(intPtr4, "LuaIndexs");
		Class383.Method07552(intPtr4);
		Class383.Method07587(intPtr4, -3);
		Class383.Method07518(intPtr4, -2);
		Class383.Method07599(intPtr4, Class298.Method05676());
		Class383.Method07558(intPtr4, "LuaNewIndexs");
		Class383.Method07552(intPtr4);
		Class383.Method07587(intPtr4, -3);
		Class383.Method07518(intPtr4, -2);
		Class383.Method07599(intPtr4, Class298.Method05676());
		Class383.Method07558(intPtr4, "LuaClassIndexs");
		Class383.Method07552(intPtr4);
		Class383.Method07587(intPtr4, -3);
		Class383.Method07518(intPtr4, -2);
		Class383.Method07599(intPtr4, Class298.Method05676());
		Class383.Method07558(intPtr4, "LuaClassNewIndexs");
		Class383.Method07552(intPtr4);
		Class383.Method07587(intPtr4, -3);
		Class383.Method07518(intPtr4, -2);
		Class383.Method07599(intPtr4, Class298.Method05676());
		Class383.Method07634(intPtr4, 1);
		Class383.Method07558(intPtr4, "xlua_main_thread");
		Class383.Method07542(intPtr4);
		Class383.Method07599(intPtr4, Class298.Method05676());
		class334_8.Method06099(typeof(Type), "System.MonoType");
		if (Class383.Method07580(intPtr4, "_G") != 0)
		{
			throw new Exception("call xlua_getglobal fail!");
		}
		class334_8.Method00607(intPtr4, -1, out class105_4);
		Class383.Method07634(intPtr4, 1);
		number739 = Class383.Method07585(intPtr4);
		if (listOfCallback4 != null)
		{
			for (int i = 0; i < listOfCallback4.Count; i++)
			{
				listOfCallback4[i](this, class334_8);
			}
		}
		class334_8.Method06488(intPtr4);
		class334_8.Method06544(intPtr4);
	}

	public int Method06083()
	{
		int num = Class383.Method07628(Method06091(), Enum033.LUA_GCSETPAUSE, 200);
		Class383.Method07628(Method06091(), Enum033.LUA_GCSETPAUSE, num);
		return num;
	}

	public void Method06084(string text1624, Delegate029 delegate029_24)
	{
		if (!Class089.Method02113(delegate029_24))
		{
			throw new Exception("initer must be static and has MonoPInvokeCallback Attribute!");
		}
		dictionary93.Add(text1624, delegate029_24);
	}

	internal void Method06085(Struct027 struct027_1)
	{
		lock (queue1)
		{
			queue1.Enqueue(struct027_1);
		}
	}

	public void Method06086()
	{
		IntPtr intPtr1435 = Method06091();
		lock (queue1)
		{
			while (queue1.Count > 0)
			{
				Struct027 struct027_3 = queue1.Dequeue();
				class334_8.Method06481(intPtr1435, struct027_3.number737, struct027_3.flag494);
			}
		}
		number740 = class334_8.class110_1.Method01577(number740, number741, func19, class334_8.dictionary96);
	}

	public void Method06087(int number2668)
	{
		Class383.Method07628(Method06091(), Enum033.LUA_GCSETSTEPMUL, number2668);
	}

	public void Dispose()
	{
		Method06110();
		GC.Collect();
		GC.WaitForPendingFinalizers();
		Method03193(true);
		GC.Collect();
		GC.WaitForPendingFinalizers();
	}

	public object[] Method06088(byte[] arrayOfbyteValue100, string text1625 = "chunk", Class105 class105_9 = null)
	{
		IntPtr intPtr1436 = Method06091();
		int number3581 = Class383.Method07605(intPtr1436);
		int num = Class383.Method07547(intPtr1436, number739);
		if (Class383.Method07575(intPtr1436, arrayOfbyteValue100, arrayOfbyteValue100.Length, text1625) == 0)
		{
			if (class105_9 != null)
			{
				class105_9.Method01052(intPtr1436);
				Class383.Method07627(intPtr1436, -2);
			}
			if (Class383.Method07613(intPtr1436, 0, -1, num) == 0)
			{
				Class383.Method07505(intPtr1436, num);
				return class334_8.Method06535(intPtr1436, number3581);
			}
			Method06104(number3581);
		}
		else
		{
			Method06104(number3581);
		}
		return null;
	}

	public T Method06089<T>(string text1626, string text1627 = "chunk", Class105 class105_10 = null)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(text1626);
		return Method06089<T>(bytes, text1627, class105_10);
	}

	public void Method06090()
	{
		Class383.Method07628(Method06091(), Enum033.LUA_GCRESTART, 1);
	}

	public object[] Method06088(string text1628, string text1629 = "chunk", Class105 class105_11 = null)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(text1628);
		return Method06088(bytes, text1629, class105_11);
	}

	internal IntPtr Method06091()
	{
		if (intPtr4 == IntPtr.Zero)
		{
			throw new InvalidOperationException("this lua env had disposed!");
		}
		return intPtr4;
	}

	public void Method06092()
	{
		Class383.Method07628(Method06091(), Enum033.LUA_GCRESTART, 0);
	}

	public static void Method06093(Action<Class320, Class334> callback458)
	{
		if (listOfCallback4 == null)
		{
			listOfCallback4 = new List<Action<Class320, Class334>>();
		}
		listOfCallback4.Add(callback458);
	}

	public void Method06094(int number2669)
	{
		Class383.Method07628(Method06091(), Enum033.LUA_GCSETPAUSE, number2669);
	}

	public Class031 Method06095(string text1630, string text1631 = "chunk", Class105 class105_12 = null)
	{
		return Method06089<Class031>(text1630, text1631, class105_12);
	}

	public int Method06096()
	{
		int num = Class383.Method07628(Method06091(), Enum033.LUA_GCSETSTEPMUL, 200);
		Class383.Method07628(Method06091(), Enum033.LUA_GCSETSTEPMUL, num);
		return num;
	}

	[SpecialName]
	public int Method06097()
	{
		int num = Class383.Method07628(Method06091(), Enum033.LUA_GCCOLLECT, 7);
		Class383.Method07628(Method06091(), Enum033.LUA_GCCOUNT, num);
		return num;
	}

	public virtual void Method01198(bool flag1270)
	{
		if (!flag495)
		{
			Method06086();
			if (!class334_8.Method06486())
			{
				throw new InvalidOperationException("Rewarded Video shown");
			}
			Class383.Method07499(Method06091());
			Class314.Method01031().Method05761(Method06091());
			class334_8 = null;
			intPtr4 = IntPtr.Zero;
			flag495 = true;
		}
	}

	public Class105 Method06098()
	{
		return class105_4;
	}

	public void Method06099(Type type116, string text1632)
	{
		class334_8.Method06099(type116, text1632);
	}

	public void Method06100()
	{
		Class383.Method07628(Method06091(), Enum033.LUA_GCSETPAUSE, 0);
	}

	public Class031 Method06089(string text1633, string text1634 = "chunk", Class105 class105_13 = null)
	{
		return Method06089<Class031>(text1633, text1634, class105_13);
	}

	public void Method06101()
	{
		Method06086();
	}

	public Class105 Method06102()
	{
		IntPtr intPtr1437 = Method06091();
		int number3582 = Class383.Method07605(intPtr1437);
		Class383.Method07552(intPtr1437);
		Class105 result = (Class105)class334_8.Method02215(intPtr1437, -1, typeof(Class105));
		Class383.Method07625(intPtr1437, number3582);
		return result;
	}

	internal void Method06103(Struct027 struct027_2)
	{
		lock (queue1)
		{
			queue1.Enqueue(struct027_2);
		}
	}

	public void Method06104(int number2670)
	{
		object obj = class334_8.Method02215(Method06091(), -1);
		Class383.Method07625(Method06091(), number2670);
		Exception ex = obj as Exception;
		if (ex != null)
		{
			throw ex;
		}
		if (obj == null)
		{
			obj = "Unknown Lua Error";
		}
		throw new LuaException(obj.ToString());
	}

	private void Method06105(Delegate029 delegate029_25, int number2671)
	{
		IntPtr intPtr1438 = Method06091();
		Class383.Method07551(intPtr1438);
		if (!Class383.Method07596(intPtr1438, -1))
		{
			throw new Exception("Can not set searcher!");
		}
		uint num = Class383.Method07567(intPtr1438, -1);
		number2671 = (int)((number2671 >= 0) ? number2671 : (num + number2671 + 2));
		for (int num2 = (int)(num + 1); num2 > number2671; num2--)
		{
			Class383.Method07590(intPtr1438, -1, num2 - 1);
			Class383.Method07519(intPtr1438, -2, num2);
		}
		Class383.Method07566(intPtr1438, delegate029_25);
		Class383.Method07519(intPtr1438, -2, number2671);
		Class383.Method07634(intPtr1438, 1);
	}

	public int Method06106()
	{
		return Class383.Method07628(Method06091(), Enum033.LUA_GCCOUNT, 0);
	}

	public static void Method06107(Action<Class320, Class334> callback459)
	{
		if (listOfCallback4 == null)
		{
			listOfCallback4 = new List<Action<Class320, Class334>>();
		}
		listOfCallback4.Add(callback459);
	}

	public void Method06108()
	{
		Class383.Method07628(Method06091(), Enum033.LUA_GCSTOP, 0);
	}

	public bool Method06109(int number2672)
	{
		return Class383.Method07628(Method06091(), Enum033.LUA_GCSTEP, number2672) != 0;
	}

	public void Method06110()
	{
		Class383.Method07628(Method06091(), Enum033.LUA_GCCOLLECT, 0);
	}

	public void Method06111(Delegate078 delegate078_4)
	{
		listOfDelegate078_1.Add(delegate078_4);
	}

	private static bool Method06112(object value319)
	{
		return !(value319 is UnityEngine.Object) || value319 as UnityEngine.Object != null;
	}

	public virtual void Method03193(bool flag1271)
	{
		if (!flag495)
		{
			Method06086();
			if (!class334_8.Method06486())
			{
				throw new InvalidOperationException("try to dispose a LuaEnv with C# callback!");
			}
			Class383.Method07499(Method06091());
			Class314.Method01031().Method00220(Method06091());
			class334_8 = null;
			intPtr4 = IntPtr.Zero;
			flag495 = true;
		}
	}

	public T Method06089<T>(byte[] arrayOfbyteValue101, string text1635 = "chunk", Class105 class105_14 = null)
	{
		if (typeof(T) != typeof(Class031) && !typeof(T).IsSubclassOf(typeof(Delegate)))
		{
			throw new InvalidOperationException(typeof(T).Name + " is not a delegate type nor LuaFunction");
		}
		IntPtr intPtr1439 = Method06091();
		int num = Class383.Method07605(intPtr1439);
		if (Class383.Method07575(intPtr1439, arrayOfbyteValue101, arrayOfbyteValue101.Length, text1635) != 0)
		{
			Method06104(num);
		}
		if (class105_14 != null)
		{
			class105_14.Method01052(intPtr1439);
			Class383.Method07627(intPtr1439, -2);
		}
		T result = (T)class334_8.Method02215(intPtr1439, -1, typeof(T));
		Class383.Method07625(intPtr1439, num);
		return result;
	}
}
