using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour105 : MonoBehaviour
{
	private GameObject gameObject46;

	private Transform transform45;

	private MeshFilter meshFilter4;

	private MeshRenderer renderer3;

	public GameObject GameObjectProp3
	{
		get
		{
			return Method00901();
		}
	}

	public Transform TransformProp7
	{
		get
		{
			return Method00902();
		}
	}

	public MeshFilter MeshFilterProp1
	{
		get
		{
			return Method02655();
		}
	}

	public MeshRenderer RendererProp1
	{
		get
		{
			return Method02658();
		}
	}

	public MeshFilter Method02655()
	{
		if (meshFilter4 == null)
		{
			meshFilter4 = GetComponent<MeshFilter>();
		}
		return meshFilter4;
	}

	[SpecialName]
	public MeshRenderer Method02656()
	{
		if (renderer3 == null)
		{
			renderer3 = GetComponent<MeshRenderer>();
		}
		return renderer3;
	}

	public virtual void Method02657()
	{
	}

	public GameObject Method00901()
	{
		if (gameObject46 == null)
		{
			gameObject46 = base.gameObject;
		}
		return gameObject46;
	}

	public MeshRenderer Method02658()
	{
		if (renderer3 == null)
		{
			renderer3 = GetComponent<MeshRenderer>();
		}
		return renderer3;
	}

	public virtual void Method02659()
	{
	}

	[SpecialName]
	public GameObject Method02660()
	{
		if (gameObject46 == null)
		{
			gameObject46 = base.gameObject;
		}
		return gameObject46;
	}

	[SpecialName]
	public MeshFilter Method02661()
	{
		if (meshFilter4 == null)
		{
			meshFilter4 = GetComponent<MeshFilter>();
		}
		return meshFilter4;
	}

	public virtual void Method02662()
	{
	}

	public virtual void Method02663()
	{
	}

	public Transform Method00902()
	{
		if (transform45 == null)
		{
			transform45 = base.transform;
		}
		return transform45;
	}

	public virtual void Method00571()
	{
	}
}
