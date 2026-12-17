using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("NGUI/Atlas3D/SkinnedMeshAtlas")]
[ExecuteInEditMode]
[RequireComponent(typeof(SkinnedMeshRenderer))]
public class MonoBehaviour235 : MonoBehaviour
{
	public static MonoBehaviour289 monoBehaviour289_8;

	public Mesh mesh9;

	private SkinnedMeshRenderer renderer8;

	private Mesh mesh10;

	public Material material13;

	public Material material14;

	public MonoBehaviour289 monoBehaviour289_9;

	public string text176;

	public UISpriteData uISpriteData3;

	private bool flag351;

	public SkinnedMeshRenderer RendererProp5
	{
		get
		{
			return Method04524();
		}
	}

	[SerializeField]
	public MonoBehaviour289 atlas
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

	[SerializeField]
	public string spriteName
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

	public bool FlagProp102
	{
		get
		{
			return Method03232();
		}
	}

	public string Method03632()
	{
		return text176;
	}

	public void Method03612()
	{
		if (mesh10 != null)
		{
			material14 = ((Renderer)Method04524().GetComponent<Renderer>()).sharedMaterial;
			Object.DestroyImmediate(mesh10);
			mesh10 = null;
		}
		if (mesh9 != null)
		{
			Method04524().sharedMesh = mesh9;
		}
		if (material13 != null)
		{
			((Renderer)Method04524().GetComponent<Renderer>()).sharedMaterial = material13;
		}
	}

	public void Method04159()
	{
	}

	public void Method04161()
	{
		MonoBehaviour162[] array = Class147.Method03059<MonoBehaviour162>();
		int i = 0;
		for (int num = array.Length; i < num; i++)
		{
			MonoBehaviour162 monoBehaviour162_3 = array[i];
			if (monoBehaviour162_3.enabled && mesh9 == monoBehaviour162_3.mesh3)
			{
				monoBehaviour162_3.Method03620();
			}
		}
	}

	private void Method04520(UISpriteData uISpriteData8)
	{
		flag351 = false;
		if (uISpriteData8 != null)
		{
			uISpriteData3 = uISpriteData8;
			text176 = uISpriteData3.name;
		}
		else
		{
			text176 = ((uISpriteData3 == null) ? string.Empty : uISpriteData3.name);
			uISpriteData3 = uISpriteData8;
		}
	}

	public void Method03609()
	{
		if (mesh10 == null)
		{
			mesh10 = (Mesh)Object.Instantiate(mesh9);
			mesh10.name = mesh9.name + "_Atlas";
			Method03619();
			if (material14 != null)
			{
				((Renderer)Method04524().GetComponent<Renderer>()).sharedMaterial = material14;
			}
			Method04524().sharedMesh = mesh10;
		}
	}

	public bool Method03232()
	{
		return Method03861() != null;
	}

	public void Method03619()
	{
		if (mesh10 == null || Method03618() == null || string.IsNullOrEmpty(Method03632()))
		{
			return;
		}
		UISpriteData uISpriteData = Method03618().Method00439(Method03632());
		if (uISpriteData != null && !(Method03618().get_texture() == null))
		{
			uISpriteData3 = uISpriteData;
			Rect rect42 = new Rect(uISpriteData3.x, uISpriteData3.y, uISpriteData3.width, uISpriteData3.height);
			Rect rect = Class155.Method03293(rect42, Method03618().get_texture().width, Method03618().get_texture().height);
			Vector2[] uv = mesh9.uv;
			for (int i = 0; i < uv.Length; i++)
			{
				uv[i].x = uv[i].x * rect.width + rect.x;
				uv[i].y = uv[i].y * rect.height + rect.y;
			}
			mesh10.uv = uv;
		}
	}

	private void OnEnable()
	{
		Method03620();
	}

	[SpecialName]
	public string Method03876()
	{
		return text176;
	}

	private void Reset()
	{
		Method03612();
		if (Application.isEditor)
		{
			Method03620();
		}
	}

	private void Method04521(UISpriteData uISpriteData9)
	{
		flag351 = false;
		if (uISpriteData9 != null)
		{
			uISpriteData3 = uISpriteData9;
			text176 = uISpriteData3.name;
		}
		else
		{
			text176 = ((uISpriteData3 == null) ? string.Empty : uISpriteData3.name);
			uISpriteData3 = uISpriteData9;
		}
	}

	public UISpriteData Method03861()
	{
		if (!flag351)
		{
			uISpriteData3 = null;
		}
		if (uISpriteData3 == null && monoBehaviour289_9 != null)
		{
			if (!string.IsNullOrEmpty(text176))
			{
				UISpriteData uISpriteData = monoBehaviour289_9.Method00439(text176);
				if (uISpriteData == null)
				{
					return null;
				}
				Method03871(uISpriteData);
			}
			if (uISpriteData3 == null && monoBehaviour289_9.get_spriteList().Count > 0)
			{
				UISpriteData uISpriteData2 = monoBehaviour289_9.get_spriteList()[0];
				if (uISpriteData2 == null)
				{
					return null;
				}
				Method03871(uISpriteData2);
				if (uISpriteData3 == null)
				{
					Debug.LogError(monoBehaviour289_9.name + " seems to have a null sprite!");
					return null;
				}
				text176 = uISpriteData3.name;
			}
		}
		return uISpriteData3;
	}

	public void Method03622(string text1100)
	{
		if (string.IsNullOrEmpty(text1100))
		{
			if (!string.IsNullOrEmpty(text176))
			{
				text176 = string.Empty;
				uISpriteData3 = null;
				flag351 = false;
			}
		}
		else if (text176 != text1100)
		{
			text176 = text1100;
			uISpriteData3 = null;
			flag351 = false;
			Method03619();
		}
	}

	public void Method03620()
	{
		if (mesh9 == null)
		{
			mesh9 = base.gameObject.GetComponent<SkinnedMeshRenderer>().sharedMesh;
			material13 = ((Renderer)Method04524().GetComponent<Renderer>()).sharedMaterial;
			if (Method03618() == null && monoBehaviour289_8 != null)
			{
				Method03611(monoBehaviour289_8);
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

	public void Method04522()
	{
		if (mesh9 == null)
		{
			mesh9 = base.gameObject.GetComponent<SkinnedMeshRenderer>().sharedMesh;
			material13 = ((Renderer)Method04524().GetComponent<Renderer>()).sharedMaterial;
			if (Method03618() == null && monoBehaviour289_8 != null)
			{
				Method03611(monoBehaviour289_8);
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

	[SpecialName]
	public MonoBehaviour289 Method04523()
	{
		return monoBehaviour289_9;
	}

	public MonoBehaviour289 Method03618()
	{
		return monoBehaviour289_9;
	}

	public void Method03611(MonoBehaviour289 monoBehaviour289_17)
	{
		if (!(monoBehaviour289_9 != monoBehaviour289_17))
		{
			return;
		}
		monoBehaviour289_9 = monoBehaviour289_17;
		flag351 = false;
		uISpriteData3 = null;
		if (!(monoBehaviour289_9 != null))
		{
			return;
		}
		monoBehaviour289_8 = monoBehaviour289_17;
		material14 = monoBehaviour289_9.get_spriteMaterial();
		((Renderer)Method04524().GetComponent<Renderer>()).sharedMaterial = material14;
		if (material13 != null && !string.IsNullOrEmpty(material13.name))
		{
			for (int i = 0; i < monoBehaviour289_9.get_spriteList().Count; i++)
			{
				if (monoBehaviour289_9.get_spriteList()[i].name == material13.name)
				{
					Method03871(monoBehaviour289_9.get_spriteList()[i]);
					text176 = uISpriteData3.name;
					break;
				}
			}
		}
		if (string.IsNullOrEmpty(text176) && monoBehaviour289_9 != null && monoBehaviour289_9.get_spriteList().Count > 0)
		{
			Method03871(monoBehaviour289_9.get_spriteList()[0]);
			text176 = uISpriteData3.name;
		}
		if (!string.IsNullOrEmpty(text176))
		{
			string text2044 = text176;
			text176 = string.Empty;
			Method03622(text2044);
		}
	}

	public SkinnedMeshRenderer Method04524()
	{
		if (renderer8 == null)
		{
			renderer8 = base.gameObject.GetComponent<SkinnedMeshRenderer>();
		}
		return renderer8;
	}

	private void Method03871(UISpriteData uISpriteData10)
	{
		flag351 = true;
		if (uISpriteData10 != null)
		{
			uISpriteData3 = uISpriteData10;
			text176 = uISpriteData3.name;
		}
		else
		{
			text176 = ((uISpriteData3 == null) ? string.Empty : uISpriteData3.name);
			uISpriteData3 = uISpriteData10;
		}
	}
}
