using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(CapsuleCollider))]
[ExecuteInEditMode]
public class MonoBehaviour054 : MonoBehaviour
{
	public CryptoVector3 cryptoVector3_2;

	public CryptoFloat cryptoFloat28;

	public CryptoFloat cryptoFloat29;

	private CapsuleCollider collider4;

	public CapsuleCollider ColliderProp1
	{
		get
		{
			return Method01692();
		}
	}

	private void Method00723()
	{
		Method01577();
	}

	[SpecialName]
	public CapsuleCollider Method01689()
	{
		if (collider4 == null)
		{
			collider4 = GetComponent<CapsuleCollider>();
		}
		return collider4;
	}

	private void Method01690()
	{
		if (CryptoVector3.Method00196(Method01689().center, cryptoVector3_2) || Method01689().radius != CryptoFloat.Method00074(cryptoFloat28) || Method01692().height != CryptoFloat.Method00074(cryptoFloat29))
		{
			MonoBehaviour178.Method00934();
		}
	}

	private void Method01575()
	{
		if (CryptoVector3.Method00196(Method01689().center, cryptoVector3_2) || Method01689().radius != CryptoFloat.Method00074(cryptoFloat28) || Method01692().height != CryptoFloat.Method00074(cryptoFloat29))
		{
			MonoBehaviour178.Method00934();
		}
	}

	private void OnApplicationFocus(bool flag767)
	{
		Method01577();
	}

	private void Method01691()
	{
		if (CryptoVector3.Method00196(Method01689().center, cryptoVector3_2) || Method01689().radius != CryptoFloat.Method00074(cryptoFloat28) || Method01692().height != CryptoFloat.Method00074(cryptoFloat29))
		{
			MonoBehaviour178.Method00934();
		}
	}

	public CapsuleCollider Method01692()
	{
		if (collider4 == null)
		{
			collider4 = GetComponent<CapsuleCollider>();
		}
		return collider4;
	}

	private void Method01577()
	{
		if (CryptoVector3.Method00140(Method01692().center, cryptoVector3_2) || Method01692().radius != CryptoFloat.Method00074(cryptoFloat28) || Method01692().height != CryptoFloat.Method00074(cryptoFloat29))
		{
			MonoBehaviour178.Method00934();
		}
	}

	private void Method01693(bool flag768)
	{
		Method01577();
	}

	private void OnDisable()
	{
		Method01577();
	}
}
