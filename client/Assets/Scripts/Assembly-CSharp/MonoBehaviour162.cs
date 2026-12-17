using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
[AddComponentMenu("NGUI/Atlas3D/MeshAtlas")]
[ExecuteInEditMode]
public class MonoBehaviour162 : MonoBehaviour
{
	public static MonoBehaviour289 monoBehaviour289_4;

	public static string text139;

	public Mesh mesh3;

	private Mesh mesh4;

	private MeshFilter meshFilter5;

	private MeshRenderer renderer5;

	public Vector3 vector3_68 = Vector3.one;

	public Vector3 vector3_69 = Vector3.zero;

	public Rect rect7 = new Rect(0f, 0f, 1f, 1f);

	public bool flag230;

	public bool flag231;

	public bool flag232;

	public bool flag233;

	public Color color17 = Color.white;

	public Material material7;

	public Material material8;

	public MonoBehaviour289 monoBehaviour289_5;

	public string text140;

	private GameObject gameObject73;

	private Transform transform63;

	public GameObject GameObjectProp4
	{
		get
		{
			return Method00901();
		}
	}

	public Transform TransformProp12
	{
		get
		{
			return Method00902();
		}
	}

	public Vector3 Vector3Prop10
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

	public Vector3 Vector3Prop11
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

	public Rect RectProp1
	{
		get
		{
			return Method03634();
		}
		set
		{
			Method03610(value);
		}
	}

	public bool FlagProp75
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

	public bool FlagProp76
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

	public bool FlagProp77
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

	public bool FlagProp78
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

	public Color ColorProp4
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

	public MeshFilter MeshFilterProp2
	{
		get
		{
			return Method03630();
		}
	}

	public MeshRenderer RendererProp2
	{
		get
		{
			return Method03608();
		}
	}

	public MonoBehaviour289 MonoBehaviour289Prop1
	{
		get
		{
			return Method03618();
		}
		set
		{
			Method03611(value);
		}
	}

	public string TextProp30
	{
		get
		{
			return Method03632();
		}
		set
		{
			Method03622(value);
		}
	}

	private void Reset()
	{
		Method03612();
		if (Application.isEditor)
		{
			Method03620();
		}
	}

	public void Method03607(bool flag941)
	{
		if (flag230 != flag941)
		{
			flag230 = flag941;
			Method03615();
		}
	}

	public MeshRenderer Method03608()
	{
		if (renderer5 == null)
		{
			renderer5 = GetComponent<MeshRenderer>();
		}
		return renderer5;
	}

	public GameObject Method00901()
	{
		if (gameObject73 == null)
		{
			gameObject73 = base.gameObject;
		}
		return gameObject73;
	}

	public void Method03609()
	{
		if (!(Method03618() == null) && !(mesh4 != null))
		{
			mesh4 = new Mesh();
			mesh4.name = mesh3.name + "_Atlas";
			Method03615();
			Method03627();
			mesh4.uv2 = mesh3.uv2;
			mesh4.normals = mesh3.normals;
			Method03624();
			mesh4.tangents = mesh3.tangents;
			Method03619();
			if (material8 == null)
			{
				material8 = Method03618().get_spriteMaterial();
			}
			((Renderer)Method03630().GetComponent<Renderer>()).sharedMaterial = material8;
			Method03630().mesh = mesh4;
		}
	}

	public Color Method02947()
	{
		return color17;
	}

	public void Method03610(Rect rect22)
	{
		if (rect7 != rect22)
		{
			rect7 = rect22;
			Method03619();
		}
	}

	public void Method03611(MonoBehaviour289 monoBehaviour289_15)
	{
		if (!(monoBehaviour289_5 != monoBehaviour289_15))
		{
			return;
		}
		monoBehaviour289_5 = monoBehaviour289_15;
		if (monoBehaviour289_5 != null)
		{
			monoBehaviour289_4 = monoBehaviour289_15;
			material8 = monoBehaviour289_5.get_spriteMaterial();
			Method03608().sharedMaterial = material8;
			if (string.IsNullOrEmpty(text140))
			{
				Method03622(text139);
			}
			else
			{
				Method03619();
			}
		}
	}

	public void Method03612()
	{
		if (mesh4 != null)
		{
			material8 = ((Renderer)Method03630().GetComponent<Renderer>()).sharedMaterial;
			Object.DestroyImmediate(mesh4);
			mesh4 = null;
		}
		if (mesh3 != null)
		{
			Method03630().mesh = mesh3;
		}
		if (material7 != null)
		{
			((Renderer)Method03630().GetComponent<Renderer>()).sharedMaterial = material7;
		}
	}

	[SpecialName]
	public void Method03613(bool flag942)
	{
		if (flag233 != flag942)
		{
			flag233 = flag942;
			Method03627();
		}
	}

	public void Method02790(bool flag943)
	{
		if (flag233 != flag943)
		{
			flag233 = flag943;
			Method03627();
		}
	}

	public void Method03614(Vector3 vector3_297)
	{
		if (vector3_69 != vector3_297)
		{
			vector3_69 = vector3_297;
			Method03615();
		}
	}

	private void Method03615()
	{
		if (!(mesh4 == null))
		{
			Vector3[] vertices = mesh3.vertices;
			for (int i = 0; i < vertices.Length; i++)
			{
				vertices[i].x = (vertices[i].x + vector3_69.x) * vector3_68.x * (float)((!flag230) ? 1 : (-1));
				vertices[i].y = (vertices[i].y + vector3_69.y) * vector3_68.y * (float)((!flag231) ? 1 : (-1));
				vertices[i].z = (vertices[i].z + vector3_69.z) * vector3_68.z * (float)((!flag232) ? 1 : (-1));
			}
			mesh4.vertices = vertices;
		}
	}

	public bool Method03616()
	{
		return flag230;
	}

	private void OnEnable()
	{
		Method03620();
	}

	public bool Method03617()
	{
		return flag231;
	}

	public MonoBehaviour289 Method03618()
	{
		return monoBehaviour289_5;
	}

	private void Method03619()
	{
		if (mesh4 == null || Method03618() == null || string.IsNullOrEmpty(Method03632()))
		{
			return;
		}
		UISpriteData uISpriteData = Method03618().Method00439(Method03632());
		if (uISpriteData != null && !(Method03618().get_texture() == null))
		{
			Rect rect38 = new Rect(uISpriteData.x, uISpriteData.y, uISpriteData.width, uISpriteData.height);
			Rect rect = Class155.Method03293(rect38, Method03618().get_texture().width, Method03618().get_texture().height);
			Vector2[] uv = mesh3.uv;
			for (int i = 0; i < uv.Length; i++)
			{
				uv[i].x = uv[i].x * rect.width * Method03634().width + rect.x + Method03634().x;
				uv[i].y = uv[i].y * rect.height * Method03634().height + rect.y + Method03634().y;
			}
			mesh4.uv = uv;
		}
	}

	public Vector3 Method02685()
	{
		return vector3_68;
	}

	public void Method03620()
	{
		if (mesh3 == null)
		{
			mesh3 = Method03630().mesh;
			material7 = ((Renderer)Method03630().GetComponent<Renderer>()).sharedMaterial;
			if (Method03618() == null && monoBehaviour289_4 != null)
			{
				Method03611(monoBehaviour289_4);
			}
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

	public void Method03621(bool flag944)
	{
		if (flag232 != flag944)
		{
			flag232 = flag944;
			Method03615();
		}
	}

	public void Method03622(string text925)
	{
		if (text140 != text925)
		{
			text140 = text925;
			text139 = text925;
			Method03619();
		}
	}

	[SpecialName]
	public MeshRenderer Method03623()
	{
		if (renderer5 == null)
		{
			renderer5 = GetComponent<MeshRenderer>();
		}
		return renderer5;
	}

	public void Method00423()
	{
		Method03615();
		Method03627();
		mesh4.uv2 = mesh3.uv2;
		mesh4.normals = mesh3.normals;
		Method03624();
		mesh4.tangents = mesh3.tangents;
		Method03619();
	}

	public Transform Method00902()
	{
		if (transform63 == null)
		{
			transform63 = base.transform;
		}
		return transform63;
	}

	[SpecialName]
	public Vector3 Method02690()
	{
		return vector3_68;
	}

	private void Method03624()
	{
		if (!(mesh4 == null))
		{
			Color[] array = new Color[mesh4.uv.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = color17;
			}
			mesh4.colors = array;
		}
	}

	public bool Method03625(string text926)
	{
		if (Method03618() != null)
		{
			return false;
		}
		return (Method03618().Method00439(text926) != null) ? true : false;
	}

	public void Method03626(bool flag945)
	{
		if (flag231 != flag945)
		{
			flag231 = flag945;
			Method03615();
		}
	}

	private void Method03627()
	{
		if (!(mesh4 == null))
		{
			if (Method02789())
			{
				mesh4.triangles = mesh3.triangles.Reverse().ToArray();
			}
			else
			{
				mesh4.triangles = mesh3.triangles;
			}
		}
	}

	[SpecialName]
	public Color Method03628()
	{
		return color17;
	}

	public Vector3 Method03629()
	{
		return vector3_69;
	}

	public void Method02687(Vector3 vector3_298)
	{
		if (vector3_68 != vector3_298)
		{
			vector3_68 = vector3_298;
			Method03615();
		}
	}

	public MeshFilter Method03630()
	{
		if (meshFilter5 == null)
		{
			meshFilter5 = GetComponent<MeshFilter>();
		}
		return meshFilter5;
	}

	[SpecialName]
	public void Method03631(Rect rect23)
	{
		if (rect7 != rect23)
		{
			rect7 = rect23;
			Method03619();
		}
	}

	public string Method03632()
	{
		return text140;
	}

	public bool Method02789()
	{
		return flag233;
	}

	public bool Method03633()
	{
		return flag232;
	}

	public Rect Method03634()
	{
		return rect7;
	}

	public void Method02946(Color color73)
	{
		if (color17 != color73)
		{
			color17 = color73;
			Method03624();
		}
	}
}
