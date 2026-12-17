using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
[ExecuteInEditMode]
public class MonoBehaviour181 : MonoBehaviour
{
	public Mesh mesh5;

	private Mesh mesh6;

	private MeshFilter meshFilter6;

	public Vector3 vector3_75 = Vector3.one;

	public Vector3 vector3_76 = Vector3.zero;

	public bool flag267;

	public bool flag268;

	public bool flag269;

	public bool flag270;

	public Rect rect8 = new Rect(0f, 0f, 1f, 1f);

	public Color color22 = Color.white;

	private GameObject gameObject80;

	private Transform transform68;

	private MeshRenderer renderer6;

	public GameObject GameObjectProp5
	{
		get
		{
			return Method00901();
		}
	}

	public Transform TransformProp13
	{
		get
		{
			return Method00902();
		}
	}

	public Vector3 Vector3Prop12
	{
		get
		{
			return Method02685();
		}
		set
		{
			Method02687(value);
		}
	}

	public Vector3 Vector3Prop13
	{
		get
		{
			return Method03629();
		}
		set
		{
			Method03614(value);
		}
	}

	public bool FlagProp87
	{
		get
		{
			return Method03616();
		}
		set
		{
			Method03607(value);
		}
	}

	public bool FlagProp88
	{
		get
		{
			return Method03617();
		}
		set
		{
			Method03626(value);
		}
	}

	public bool FlagProp89
	{
		get
		{
			return Method03633();
		}
		set
		{
			Method03621(value);
		}
	}

	public bool FlagProp90
	{
		get
		{
			return Method02789();
		}
		set
		{
			Method02790(value);
		}
	}

	public Color ColorProp6
	{
		get
		{
			return Method02947();
		}
		set
		{
			Method02946(value);
		}
	}

	public Rect RectProp2
	{
		get
		{
			return Method03839();
		}
		set
		{
			Method03842(value);
		}
	}

	public MeshFilter MeshFilterProp3
	{
		get
		{
			return Method03630();
		}
	}

	public MeshRenderer RendererProp3
	{
		get
		{
			return Method03608();
		}
	}

	public Transform Method00902()
	{
		if (transform68 == null)
		{
			transform68 = base.transform;
		}
		return transform68;
	}

	private void Reset()
	{
		Method03612();
		if (Application.isEditor)
		{
			Method03620();
		}
	}

	public MeshFilter Method03630()
	{
		if (meshFilter6 == null)
		{
			meshFilter6 = GetComponent<MeshFilter>();
		}
		return meshFilter6;
	}

	public void Method03609()
	{
		mesh6 = new Mesh();
		mesh6.name = mesh5.name + "_Editor";
		Method03615();
		Method03627();
		mesh6.uv = mesh5.uv;
		mesh6.uv2 = mesh5.uv2;
		mesh6.normals = mesh5.normals;
		mesh6.tangents = mesh5.tangents;
		Method03838();
		Method03624();
		Method03630().mesh = mesh6;
	}

	private void Method03624()
	{
		if (!(mesh6 == null))
		{
			Color[] array = new Color[mesh5.uv.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = color22;
			}
			mesh6.colors = array;
		}
	}

	public void Method02790(bool flag986)
	{
		if (flag270 != flag986)
		{
			flag270 = flag986;
			Method03627();
		}
	}

	[SpecialName]
	public bool Method03835()
	{
		return flag268;
	}

	[SpecialName]
	public void Method03836(Color color76)
	{
		if (color22 != color76)
		{
			color22 = color76;
			Method03624();
		}
	}

	public void Method03607(bool flag987)
	{
		if (flag267 != flag987)
		{
			flag267 = flag987;
			Method03615();
		}
	}

	public bool Method03633()
	{
		return flag269;
	}

	public void Method03620()
	{
		if (mesh5 == null)
		{
			mesh5 = Method03630().mesh;
		}
		if (base.enabled)
		{
			Method03609();
		}
		else
		{
			Method03612();
		}
	}

	public void Method02946(Color color77)
	{
		if (color22 != color77)
		{
			color22 = color77;
			Method03624();
		}
	}

	public bool Method02789()
	{
		return flag270;
	}

	public Vector3 Method02685()
	{
		return vector3_75;
	}

	private void Method03627()
	{
		if (!(mesh6 == null))
		{
			if (Method02789())
			{
				mesh6.triangles = mesh5.triangles.Reverse().ToArray();
			}
			else
			{
				mesh6.triangles = mesh5.triangles;
			}
		}
	}

	public void Method03626(bool flag988)
	{
		if (flag268 != flag988)
		{
			flag268 = flag988;
			Method03615();
		}
	}

	public Vector3 Method03629()
	{
		return vector3_76;
	}

	public void Method02687(Vector3 vector3_300)
	{
		if (vector3_75 != vector3_300)
		{
			vector3_75 = vector3_300;
			Method03615();
		}
	}

	public bool Method03617()
	{
		return flag268;
	}

	public MeshRenderer Method03608()
	{
		if (renderer6 == null)
		{
			renderer6 = GetComponent<MeshRenderer>();
		}
		return renderer6;
	}

	public void Method03614(Vector3 vector3_301)
	{
		if (vector3_76 != vector3_301)
		{
			vector3_76 = vector3_301;
			Method03615();
		}
	}

	public void Method00423()
	{
		Method03615();
		Method03627();
		Method03838();
		Method03624();
	}

	public bool Method03616()
	{
		return flag267;
	}

	private void Method03615()
	{
		if (!(mesh6 == null))
		{
			Vector3[] vertices = mesh5.vertices;
			for (int i = 0; i < vertices.Length; i++)
			{
				vertices[i].x = (vertices[i].x + vector3_76.x) * vector3_75.x * (float)((!flag267) ? 1 : (-1));
				vertices[i].y = (vertices[i].y + vector3_76.y) * vector3_75.y * (float)((!flag268) ? 1 : (-1));
				vertices[i].z = (vertices[i].z + vector3_76.z) * vector3_75.z * (float)((!flag269) ? 1 : (-1));
			}
			mesh6.vertices = vertices;
		}
	}

	public Color Method02947()
	{
		return color22;
	}

	[SpecialName]
	public bool Method03837()
	{
		return flag268;
	}

	private void OnEnable()
	{
		Method03620();
	}

	public GameObject Method00901()
	{
		if (gameObject80 == null)
		{
			gameObject80 = base.gameObject;
		}
		return gameObject80;
	}

	private void Method03838()
	{
		if (!(mesh6 == null))
		{
			Vector2[] uv = mesh5.uv;
			for (int i = 0; i < uv.Length; i++)
			{
				uv[i].x = uv[i].x * Method03839().width + Method03839().x;
				uv[i].y = uv[i].y * Method03839().height + Method03839().y;
			}
			mesh6.uv = uv;
		}
	}

	public void Method03612()
	{
		if (mesh6 != null)
		{
			Object.DestroyImmediate(mesh6);
			mesh6 = null;
		}
		if (mesh5 != null)
		{
			Method03630().mesh = mesh5;
		}
	}

	public Rect Method03839()
	{
		return rect8;
	}

	private void Method03840()
	{
		if (!(mesh6 == null))
		{
			Vector2[] uv = mesh5.uv;
			for (int i = 0; i < uv.Length; i += 0)
			{
				uv[i].x = uv[i].x * Method03841().width + Method03839().x;
				uv[i].y = uv[i].y * Method03841().height + Method03841().y;
			}
			mesh6.uv = uv;
		}
	}

	public void Method03621(bool flag989)
	{
		if (flag269 != flag989)
		{
			flag269 = flag989;
			Method03615();
		}
	}

	[SpecialName]
	public Rect Method03841()
	{
		return rect8;
	}

	public void Method03842(Rect rect24)
	{
		if (rect8 != rect24)
		{
			rect8 = rect24;
			Method03838();
		}
	}
}
