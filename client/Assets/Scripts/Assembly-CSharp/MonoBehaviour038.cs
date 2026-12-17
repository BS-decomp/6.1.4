using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour038 : MonoBehaviour
{
	public CryptoFloat cryptoFloat10 = CryptoFloat.Method00074(0.15f);

	public CryptoFloat cryptoFloat11 = CryptoFloat.Method00074(0.1f);

	public CryptoFloat cryptoFloat12 = CryptoFloat.Method00074(0.2f);

	public CryptoFloat cryptoFloat13 = CryptoFloat.Method00074(9.8f);

	private void Method01057()
	{
		MonoBehaviour226 monoBehaviour226_3 = MonoBehaviour309.Method01085().monoBehaviour226_1;
		monoBehaviour226_3.cryptoFloatFast10 = CryptoFloatFast.Method00074(CryptoFloat.Method00074(cryptoFloat12));
		monoBehaviour226_3.cryptoFloatFast7 = CryptoFloatFast.Method00074(CryptoFloat.Method00074(cryptoFloat10));
		monoBehaviour226_3.cryptoFloatFast8 = CryptoFloatFast.Method00074(CryptoFloat.Method00074(cryptoFloat11));
	}

	private void Method01058()
	{
		MonoBehaviour226 monoBehaviour226_4 = MonoBehaviour309.Method01085().monoBehaviour226_1;
		monoBehaviour226_4.cryptoFloatFast10 = CryptoFloatFast.Method00074(CryptoFloat.Method00074(cryptoFloat12));
		monoBehaviour226_4.cryptoFloatFast7 = CryptoFloatFast.Method00074(CryptoFloat.Method00074(cryptoFloat10));
		monoBehaviour226_4.cryptoFloatFast8 = CryptoFloatFast.Method00074(CryptoFloat.Method00074(cryptoFloat11));
	}

	private void Method00392()
	{
		TimerManager.In(1417f, Method01060);
	}

	private void Start()
	{
		TimerManager.In(0.5f, () =>
		{
			MonoBehaviour226 monoBehaviour226_6 = MonoBehaviour309.Method01085().monoBehaviour226_1;
			monoBehaviour226_6.cryptoFloatFast10 = CryptoFloatFast.Method00074(CryptoFloat.Method00074(cryptoFloat12));
			monoBehaviour226_6.cryptoFloatFast7 = CryptoFloatFast.Method00074(CryptoFloat.Method00074(cryptoFloat10));
			monoBehaviour226_6.cryptoFloatFast8 = CryptoFloatFast.Method00074(CryptoFloat.Method00074(cryptoFloat11));
		});
	}

	private void Method00399()
	{
		TimerManager.In(94f, Method01060);
	}

	[CompilerGenerated]
	private void Method01059()
	{
		MonoBehaviour226 monoBehaviour226_5 = MonoBehaviour309.Method01085().monoBehaviour226_1;
		monoBehaviour226_5.cryptoFloatFast10 = CryptoFloatFast.Method00074(CryptoFloat.Method00074(cryptoFloat12));
		monoBehaviour226_5.cryptoFloatFast7 = CryptoFloatFast.Method00074(CryptoFloat.Method00074(cryptoFloat10));
		monoBehaviour226_5.cryptoFloatFast8 = CryptoFloatFast.Method00074(CryptoFloat.Method00074(cryptoFloat11));
	}

	private void Method00397()
	{
		TimerManager.In(671f, Method01057);
	}

	private void Method00345()
	{
		TimerManager.In(737f, () =>
		{
			MonoBehaviour226 monoBehaviour226_6 = MonoBehaviour309.Method01085().monoBehaviour226_1;
			monoBehaviour226_6.cryptoFloatFast10 = CryptoFloatFast.Method00074(CryptoFloat.Method00074(cryptoFloat12));
			monoBehaviour226_6.cryptoFloatFast7 = CryptoFloatFast.Method00074(CryptoFloat.Method00074(cryptoFloat10));
			monoBehaviour226_6.cryptoFloatFast8 = CryptoFloatFast.Method00074(CryptoFloat.Method00074(cryptoFloat11));
		});
	}

	private void Method01060()
	{
		MonoBehaviour226 monoBehaviour226_7 = MonoBehaviour309.Method01085().monoBehaviour226_1;
		monoBehaviour226_7.cryptoFloatFast10 = CryptoFloatFast.Method00074(CryptoFloat.Method00074(cryptoFloat12));
		monoBehaviour226_7.cryptoFloatFast7 = CryptoFloatFast.Method00074(CryptoFloat.Method00074(cryptoFloat10));
		monoBehaviour226_7.cryptoFloatFast8 = CryptoFloatFast.Method00074(CryptoFloat.Method00074(cryptoFloat11));
	}
}
