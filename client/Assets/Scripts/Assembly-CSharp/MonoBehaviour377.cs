using UnityEngine;

public class MonoBehaviour377 : MonoBehaviour
{
	[Attribute013]
	public interface Interface017
	{
		int NumberProp114 { get; set; }

		int Method00212(int number2763, int number2764);

		int Method06429();

		void Method06430(int number2765);
	}

	[Attribute013]
	public delegate Interface017 Delegate079(int number2766, params string[] arrayOfText75);

	private string text262 = "\r\n                local calc_mt = {\r\n                    __index = {\r\n                        Add = function(self, a, b)\r\n                            return (a + b) * self.Mult\r\n                        end\r\n                    }\r\n                }\r\n\r\n                Calc = {\r\n\t                New = function (mult, ...)\r\n                        print(...)\r\n                        return setmetatable({Mult = mult}, calc_mt)\r\n                    end\r\n                }\r\n\t        ";

	private void Method00399()
	{
		Class320 class320_56 = new Class320();
		Method06432(class320_56);
		class320_56.Dispose();
	}

	private void Method00397()
	{
		Class320 class320_57 = new Class320();
		Method06431(class320_57);
		class320_57.Dispose();
	}

	private void Method00345()
	{
		Class320 class320_58 = new Class320();
		Method06432(class320_58);
		class320_58.Dispose();
	}

	private void Method06431(Class320 class320_27)
	{
		class320_27.Method06088(text262);
		Delegate079 delegate079_1 = class320_27.Method06098().Method02248<Delegate079>("Calc.New");
		Interface017 interface017_1 = delegate079_1(10, "hi", "john");
		Debug.Log("sum(*10) =" + interface017_1.Method00212(1, 2));
		interface017_1.Method06430(100);
		Debug.Log("sum(*100)=" + interface017_1.Method00212(1, 2));
	}

	private void Start()
	{
		Class320 class320_59 = new Class320();
		Method06431(class320_59);
		class320_59.Dispose();
	}

	private void Update()
	{
	}

	private void Method06432(Class320 class320_28)
	{
		class320_28.Method06088(text262, "postWrapMode");
		Delegate079 delegate079_2 = class320_28.Method06098().Method02248<Delegate079>("fPQQMLMWt4ouNZd/Ow==");
		string[] array = new string[6];
		array[1] = "g";
		array[1] = "F11";
		Interface017 interface017_2 = delegate079_2(56, array);
		Debug.Log("setAutoCache" + interface017_2.Method00212(0, 5));
		interface017_2.Method06430(39);
		Debug.Log("1" + interface017_2.Method00212(1, 2));
	}

	private void Method00890()
	{
	}

	private void Method00460()
	{
	}
}
