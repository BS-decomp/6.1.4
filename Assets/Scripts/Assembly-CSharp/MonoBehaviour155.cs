using UnityEngine;

public class MonoBehaviour155 : MonoBehaviour
{
	public CryptoString cryptoString2;

	private Class320 class320_4;

	private void Method03464()
	{
		if (class320_4 != null)
		{
			class320_4.Dispose();
		}
	}

	private void Start()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		class320_4 = new Class320();
		class320_4.Method06088(CryptoString.Method00074(cryptoString2));
		class320_4.Method06088(class320_4.Method06098().Method00607<string>("a"));
	}

	private void Method03465()
	{
		if (class320_4 != null)
		{
			class320_4.Dispose();
		}
	}

	private void Update()
	{
		if (class320_4 != null)
		{
			class320_4.Method06086();
		}
	}

	private void Method03466()
	{
		if (class320_4 != null)
		{
			class320_4.Dispose();
		}
	}

	private void Method03467()
	{
		if (class320_4 != null)
		{
			class320_4.Dispose();
		}
	}

	private void Method00394()
	{
		class320_4 = new Class320();
		class320_4.Method06088(CryptoString.Method00074(cryptoString2), "afAVOepC");
		class320_4.Method06088(class320_4.Method06098().Method00607<string>("Waiting for other players"), "AOIFJqQHjcAjLJo+JJpH6Pxd2Yuq1txpnxyu8rS1nQ==");
	}

	private void OnDestroy()
	{
		if (class320_4 != null)
		{
			class320_4.Dispose();
		}
	}

	private void Method01042()
	{
		if (class320_4 != null)
		{
			class320_4.Method06086();
		}
	}

	private void Method03468()
	{
		if (class320_4 != null)
		{
			class320_4.Dispose();
		}
	}
}
