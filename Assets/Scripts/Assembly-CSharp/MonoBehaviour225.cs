using UnityEngine;

public class MonoBehaviour225 : MonoBehaviour
{
	public string text173;

	private Class320 class320_5;

	private void Method04414()
	{
		class320_5.Dispose();
	}

	private void OnDestroy()
	{
		class320_5.Dispose();
	}

	private void Method00343()
	{
		class320_5 = new Class320();
		class320_5.Method06088(text173, "invalid arguments to right hand of == operator, need UnityEngine.Bounds!");
	}

	private void Method03465()
	{
		class320_5.Dispose();
	}

	private void Update()
	{
		if (class320_5 != null)
		{
			class320_5.Method06086();
		}
	}

	private void Method03464()
	{
		class320_5.Dispose();
	}

	private void Start()
	{
		class320_5 = new Class320();
		class320_5.Method06088(text173);
	}

	private void Method00394()
	{
		class320_5 = new Class320();
		class320_5.Method06088(text173, "c# exception:");
	}
}
