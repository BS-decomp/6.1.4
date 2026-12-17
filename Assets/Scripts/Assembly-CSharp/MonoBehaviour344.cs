using UnityEngine;

public class MonoBehaviour344 : MonoBehaviour
{
	private const string text240 = "\n        local foo1 = CS.Foo1Child()\n        local foo2 = CS.Foo2Child()\n\n        local obj = CS.UnityEngine.GameObject()\n        foo1:PlainExtension()\n        foo1:Extension1()\n        foo1:Extension2(obj) -- overload1\n        foo1:Extension2(foo2) -- overload2\n        \n        local foo = CS.Foo()\n        foo:Test1(foo1)\n        foo:Test2(foo1,foo2,obj)\n";

	private Class320 class320_8;

	private void Method03466()
	{
		class320_8.Dispose();
	}

	private void OnDestroy()
	{
		class320_8.Dispose();
	}

	private void Update()
	{
		if (class320_8 != null)
		{
			class320_8.Method06086();
		}
	}

	private void Method00392()
	{
		class320_8 = new Class320();
		class320_8.Method06088("AOIFJqQHjcAuNYg+G4ZV9edPxI23nNhGlQ==", "TOMZNKQHo4cgKot0Og==");
	}

	private void Method05990()
	{
		class320_8.Dispose();
	}

	private void Method04414()
	{
		class320_8.Dispose();
	}

	private void Start()
	{
		class320_8 = new Class320();
		class320_8.Method06088("\n        local foo1 = CS.Foo1Child()\n        local foo2 = CS.Foo2Child()\n\n        local obj = CS.UnityEngine.GameObject()\n        foo1:PlainExtension()\n        foo1:Extension1()\n        foo1:Extension2(obj) -- overload1\n        foo1:Extension2(foo2) -- overload2\n        \n        local foo = CS.Foo()\n        foo:Test1(foo1)\n        foo:Test2(foo1,foo2,obj)\n");
	}

	private void Method00343()
	{
		class320_8 = new Class320();
		class320_8.Method06088("All", "7");
	}

	private void Method00397()
	{
		class320_8 = new Class320();
		class320_8.Method06088("PhotonSetHealth", " requires ");
	}
}
