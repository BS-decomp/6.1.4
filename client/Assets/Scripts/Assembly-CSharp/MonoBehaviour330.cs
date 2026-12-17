using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(BoxCollider))]
public class MonoBehaviour330 : MonoBehaviour
{
	public CryptoVector3 cryptoVector3_9;

	public CryptoVector3 cryptoVector3_10;

	private BoxCollider collider17;

	public BoxCollider ColliderProp3
	{
		get
		{
			return Method05861();
		}
	}

	private void Method00723()
	{
		Method01577();
	}

	private void Method05859(bool flag1213)
	{
		if (flag1213)
		{
			Method01577();
		}
	}

	private void OnDisable()
	{
		Method01577();
	}

	private void Method00585()
	{
		Method01577();
	}

	private void Method01693(bool flag1214)
	{
		if (flag1214)
		{
			Method01577();
		}
	}

	[SpecialName]
	public BoxCollider Method05860()
	{
		if (collider17 == null)
		{
			collider17 = GetComponent<BoxCollider>();
		}
		return collider17;
	}

	private void Method02171()
	{
		Method01577();
	}

	public BoxCollider Method05861()
	{
		if (collider17 == null)
		{
			collider17 = GetComponent<BoxCollider>();
		}
		return collider17;
	}

	private void OnEnable()
	{
		Method01577();
	}

	private void OnApplicationFocus(bool flag1215)
	{
		if (flag1215)
		{
			Method01577();
		}
	}

	private void Method00716()
	{
		Method01577();
	}

	private void Method01577()
	{
		if (CryptoVector3.Method00140(Method05861().size, cryptoVector3_10))
		{
			MonoBehaviour178.Method00934();
		}
		if (CryptoVector3.Method00140(Method05861().center, cryptoVector3_9))
		{
			MonoBehaviour178.Method00934();
		}
	}
}
