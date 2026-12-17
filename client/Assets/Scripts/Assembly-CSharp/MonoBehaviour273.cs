using UnityEngine;

public class MonoBehaviour273 : MonoBehaviour
{
	public float number569 = 0.01f;

	public float number570 = 0.25f;

	public float number571 = 0.01f;

	public float number572 = 0.25f;

	public float number573 = 0.01f;

	public float number574 = 0.25f;

	public float number575 = 0.01f;

	public float number576 = 0.25f;

	public float number577 = 0.95f;

	public float number578 = 0.25f;

	public float number579 = 0.95f;

	public float number580 = 0.25f;

	public Vector3 vector3_119 = new Vector3(0.15f, -0.15f, -0.15f);

	public Vector3 vector3_120 = Vector3.zero;

	public Vector3 vector3_121 = Vector3.zero;

	public Vector3 vector3_122 = Vector3.zero;

	public CryptoInt cryptoInt20 = CryptoInt.Method00074(50);

	public CryptoVector3 cryptoVector3_3;

	public CryptoVector3 cryptoVector3_4;

	public CryptoInt cryptoInt21 = CryptoInt.Method00074(50);

	public CryptoVector3 cryptoVector3_5;

	public CryptoVector3 cryptoVector3_6;

	private Class070 class070_1;

	private Class070 class070_2;

	private Class070 class070_3;

	private Class070 class070_4;

	private Class070 class070_5;

	private Class070 class070_6;

	private Transform transform100;

	public virtual void Method05191(Vector3 vector3_354, Vector3 vector3_353)
	{
		class070_2.Method01262(vector3_354);
		class070_6.Method01262(vector3_353);
	}

	public void Method05192()
	{
		Method01258();
	}

	public void Method01728(Vector3 vector3_356, Vector3 vector3_355, int number2309)
	{
		class070_1.Method01728(vector3_356, number2309);
		class070_5.Method01728(vector3_355, number2309);
	}

	public void Method05193()
	{
		class070_1.Method01728(CryptoVector3.Method00074(cryptoVector3_5), CryptoInt.Method00074(cryptoInt21));
		class070_5.Method01721(CryptoVector3.Method00074(cryptoVector3_6), CryptoInt.Method00074(cryptoInt21));
	}

	private void Method01261()
	{
		class070_1.Method01727();
		class070_5.Method01727();
		class070_3.Method01727();
		class070_4.Method01727();
		class070_2.Method01727();
		class070_6.Method01727();
	}

	public virtual void Method01249(Vector3 vector3_358, Vector3 vector3_357)
	{
		class070_2.Method01262(vector3_358);
		class070_6.Method01262(vector3_357);
	}

	public void Method05194()
	{
		Method01258();
	}

	public void Method01721(Vector3 vector3_360, Vector3 vector3_359, int number2310)
	{
		class070_1.Method01728(vector3_360, number2310);
		class070_5.Method01721(vector3_359, number2310);
	}

	private void Method05195()
	{
		Method01261();
	}

	public void Method05196()
	{
		class070_1.Method01728(CryptoVector3.Method00074(cryptoVector3_5), CryptoInt.Method00074(cryptoInt21));
		class070_5.Method01728(CryptoVector3.Method00074(cryptoVector3_6), CryptoInt.Method00074(cryptoInt21));
	}

	public void Method01267()
	{
		if (class070_1 != null)
		{
			class070_1.Method01279(true);
		}
		if (class070_3 != null)
		{
			class070_3.Method01279(true);
		}
		if (class070_5 != null)
		{
			class070_5.Method01279(true);
		}
		if (class070_4 != null)
		{
			class070_4.Method01279(true);
		}
		if (class070_2 != null)
		{
			class070_2.Method01279(true);
		}
		if (class070_6 != null)
		{
			class070_6.Method01279(true);
		}
	}

	public void Method05197()
	{
		class070_1.Method01728(CryptoVector3.Method00074(cryptoVector3_3), CryptoInt.Method00074(cryptoInt20));
		class070_5.Method01728(CryptoVector3.Method00074(cryptoVector3_4), CryptoInt.Method00074(cryptoInt20));
	}

	private void Start()
	{
		transform100 = base.transform;
		class070_1 = new Class070(transform100.parent, Class070.Enum015.Position);
		class070_1.vector3_20 = vector3_119;
		class070_3 = new Class070(transform100, Class070.Enum015.Position);
		class070_3.vector3_20 = vector3_121;
		class070_2 = new Class070(transform100, Class070.Enum015.PositionAdditive);
		class070_2.number156 = 1E-05f;
		class070_5 = new Class070(transform100.parent, Class070.Enum015.Rotation);
		class070_5.vector3_20 = vector3_120;
		class070_4 = new Class070(transform100, Class070.Enum015.Rotation);
		class070_4.vector3_20 = vector3_122;
		class070_6 = new Class070(transform100.parent, Class070.Enum015.RotationAdditive);
		class070_6.number156 = 1E-05f;
		Method01272();
		Method01258();
	}

	public void Method01272()
	{
		if (class070_1 != null)
		{
			class070_1.vector3_20 = vector3_119 - vector3_121;
			class070_1.vector3_18 = vector3_119 - vector3_121;
			class070_1.Method01279(true);
		}
		if (class070_2 != null)
		{
			class070_2.vector3_20 = Vector3.zero;
			class070_2.vector3_18 = Vector3.zero;
			class070_2.Method01279(true);
		}
		if (class070_5 != null)
		{
			class070_5.vector3_20 = vector3_120;
			class070_5.vector3_18 = vector3_120;
			class070_5.Method01279(true);
		}
		if (class070_6 != null)
		{
			class070_6.vector3_20 = Vector3.zero;
			class070_6.vector3_18 = Vector3.zero;
			class070_6.Method01279(true);
		}
		if (class070_3 != null)
		{
			class070_3.vector3_20 = vector3_121;
			class070_3.vector3_18 = vector3_121;
			class070_3.Method01279(true);
		}
		transform100.localPosition = vector3_121;
		if (class070_4 != null)
		{
			class070_4.vector3_20 = vector3_122;
			class070_4.vector3_18 = vector3_122;
			class070_4.Method01279(true);
		}
		transform100.localEulerAngles = vector3_122;
	}

	private void FixedUpdate()
	{
		Method01261();
	}

	public virtual void Method05198(Vector3 vector3_362, Vector3 vector3_361)
	{
		class070_2.Method01262(vector3_362);
		class070_6.Method01262(vector3_361);
	}

	[ContextMenu("Refresh")]
	public void Method01258()
	{
		if (class070_1 != null)
		{
			class070_1.vector3_21 = new Vector3(number569, number569, number569);
			class070_1.vector3_22 = Vector3.one - new Vector3(number570, number570, number570);
			class070_1.vector3_20 = vector3_119 - vector3_121;
		}
		if (class070_3 != null)
		{
			class070_3.vector3_21 = new Vector3(number571, number571, number571);
			class070_3.vector3_22 = Vector3.one - new Vector3(number572, number572, number572);
			class070_3.vector3_20 = vector3_121;
		}
		if (class070_4 != null)
		{
			class070_4.vector3_21 = new Vector3(number573, number573, number573);
			class070_4.vector3_22 = Vector3.one - new Vector3(number574, number574, number574);
			class070_4.vector3_20 = vector3_122;
		}
		if (class070_2 != null)
		{
			class070_2.vector3_21 = new Vector3(number577, number577, number577);
			class070_2.vector3_22 = Vector3.one - new Vector3(number578, number578, number578);
			class070_2.vector3_20 = Vector3.zero;
		}
		if (class070_5 != null)
		{
			class070_5.vector3_21 = new Vector3(number575, number575, number575);
			class070_5.vector3_22 = Vector3.one - new Vector3(number576, number576, number576);
			class070_5.vector3_20 = vector3_120;
		}
		if (class070_6 != null)
		{
			class070_6.vector3_21 = new Vector3(number579, number579, number579);
			class070_6.vector3_22 = Vector3.one - new Vector3(number580, number580, number580);
			class070_6.vector3_20 = Vector3.zero;
		}
	}
}
