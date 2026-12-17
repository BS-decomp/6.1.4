using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/Internal/Draw Call")]
public class MonoBehaviour093 : MonoBehaviour
{
	[Attribute007]
	public enum Enum021
	{
		None = 0,
		TextureMask = 1,
		SoftClip = 3,
		ConstrainButDontClip = 4
	}

	public delegate void Delegate030(Material material19);

	public delegate void Delegate031(MonoBehaviour093 monoBehaviour093_2, MeshFilter meshFilter9, MeshRenderer renderer17);

	private const int number242 = 10;

	private static global::Class103<MonoBehaviour093> class103_4 = new global::Class103<MonoBehaviour093>();

	private static global::Class103<MonoBehaviour093> class103_5 = new global::Class103<MonoBehaviour093>();

	[NonSerialized]
	[HideInInspector]
	public int number243;

	[NonSerialized]
	[HideInInspector]
	public int number244 = int.MaxValue;

	[NonSerialized]
	[HideInInspector]
	public int number245 = int.MinValue;

	[NonSerialized]
	[HideInInspector]
	public MonoBehaviour416 monoBehaviour416_10;

	[NonSerialized]
	[HideInInspector]
	public MonoBehaviour416 monoBehaviour416_11;

	[NonSerialized]
	[HideInInspector]
	public Texture2D texture7;

	[NonSerialized]
	[HideInInspector]
	public bool flag159;

	[NonSerialized]
	[HideInInspector]
	public List<Vector3> listOfVector3_3 = new List<Vector3>();

	[NonSerialized]
	[HideInInspector]
	public List<Vector3> listOfVector3_4 = new List<Vector3>();

	[NonSerialized]
	[HideInInspector]
	public List<Vector4> listOfVector4_1 = new List<Vector4>();

	[NonSerialized]
	[HideInInspector]
	public List<Vector2> listOfVector2_3 = new List<Vector2>();

	[NonSerialized]
	[HideInInspector]
	public List<Vector4> listOfVector4_2 = new List<Vector4>();

	[NonSerialized]
	[HideInInspector]
	public List<Color> listOfColor2 = new List<Color>();

	[NonSerialized]
	private Material material1;

	[NonSerialized]
	private Texture texture8;

	[NonSerialized]
	private Shader shader1;

	[NonSerialized]
	private int number246;

	[NonSerialized]
	private Transform transform43;

	[NonSerialized]
	private Mesh mesh2;

	[NonSerialized]
	private MeshFilter meshFilter3;

	[NonSerialized]
	private MeshRenderer renderer2;

	[NonSerialized]
	private Material material3;

	[NonSerialized]
	private int[] arrayOfNumber8;

	[NonSerialized]
	private Vector3[] arrayOfVector3_7;

	[NonSerialized]
	private Vector2[] arrayOfVector2_2;

	[NonSerialized]
	private Vector2[] arrayOfVector2_3;

	[NonSerialized]
	private Color[] arrayOfColor2;

	[NonSerialized]
	private Vector3[] arrayOfVector3_8;

	[NonSerialized]
	private Vector4[] arrayOfVector4_1;

	[NonSerialized]
	private bool flag160 = true;

	[NonSerialized]
	private bool flag161;

	[NonSerialized]
	private int number247 = 3000;

	[NonSerialized]
	private int number248;

	[NonSerialized]
	public bool flag162;

	[NonSerialized]
	private bool flag163;

	[NonSerialized]
	private bool flag164 = true;

	public Delegate030 delegate030_1;

	public Delegate031 delegate031_1;

	[NonSerialized]
	private string text67;

	[NonSerialized]
	private int number249;

	private static ColorSpace colorSpace1 = ColorSpace.Uninitialized;

	private static List<int[]> listOfArrayOfNumber1 = new List<int[]>(10);

	protected MaterialPropertyBlock materialPropertyBlock1;

	private static int[] arrayOfNumber9 = null;

	private static int[] arrayOfNumber10 = null;

	private static int number250 = -1;

	[Obsolete("Use UIDrawCall.activeList")]
	public static global::Class103<MonoBehaviour093> Class103Prop1
	{
		get
		{
			return Method02422();
		}
	}

	public static global::Class103<MonoBehaviour093> Class103Prop2
	{
		get
		{
			return Method02429();
		}
	}

	public static global::Class103<MonoBehaviour093> Class103Prop3
	{
		get
		{
			return Method02419();
		}
	}

	public int NumberProp34
	{
		get
		{
			return Method02415();
		}
		set
		{
			Method02410(value);
		}
	}

	public int NumberProp35
	{
		get
		{
			return Method02438();
		}
		set
		{
			Method02432(value);
		}
	}

	public string TextProp21
	{
		get
		{
			return Method02417();
		}
		set
		{
			Method02406(value);
		}
	}

	public int NumberProp36
	{
		get
		{
			return Method02405();
		}
	}

	public Transform TransformProp6
	{
		get
		{
			return Method00902();
		}
	}

	public Material MaterialProp1
	{
		get
		{
			return Method02431();
		}
		set
		{
			Method02434(value);
		}
	}

	public Material MaterialProp2
	{
		get
		{
			return Method02423();
		}
	}

	public Texture TextureProp1
	{
		get
		{
			return Method02416();
		}
		set
		{
			Method02411(value);
		}
	}

	public Shader ShaderProp1
	{
		get
		{
			return Method02424();
		}
		set
		{
			Method02409(value);
		}
	}

	public int NumberProp37
	{
		get
		{
			return Method02435();
		}
	}

	public bool FlagProp54
	{
		get
		{
			return Method02421();
		}
	}

	public int Method02405()
	{
		return (!(material3 != null)) ? number247 : material3.renderQueue;
	}

	private void OnEnable()
	{
		flag160 = true;
	}

	public void Method02406(string text720)
	{
		if (renderer2 != null && text67 != text720)
		{
			text67 = text720;
			renderer2.sortingLayerName = text720;
		}
	}

	private void Method02407()
	{
		flag163 = false;
		flag161 = false;
		number246 = monoBehaviour416_11.Method07056();
		string text = ((shader1 != null) ? shader1.name : ((!(material1 != null)) ? "Unlit/Transparent Colored" : material1.shader.name));
		text = text.Replace("GUI/Text Shader", "Unlit/Text");
		if (text.Length > 2 && text[text.Length - 2] == ' ')
		{
			int num = text[text.Length - 1];
			if (num > 48 && num <= 57)
			{
				text = text.Substring(0, text.Length - 2);
			}
		}
		if (text.StartsWith("Hidden/"))
		{
			text = text.Substring(7);
		}
		text = text.Replace(" (SoftClip)", string.Empty);
		text = text.Replace(" (TextureClip)", string.Empty);
		if (monoBehaviour416_11 != null && monoBehaviour416_11.Method07042() == Enum021.TextureMask)
		{
			flag163 = true;
			Method02409(Shader.Find("Hidden/" + text + " (TextureClip)"));
		}
		else if (number246 != 0)
		{
			Method02409(Shader.Find("Hidden/" + text + " " + number246));
			if (Method02424() == null)
			{
				Method02409(Shader.Find(text + " " + number246));
			}
			if (Method02424() == null && number246 == 1)
			{
				flag161 = true;
				Method02409(Shader.Find(text + " (SoftClip)"));
			}
		}
		else
		{
			Method02409(Shader.Find(text));
		}
		if (Method02424() == null)
		{
			Method02409(Shader.Find("Unlit/Transparent Colored"));
		}
		if (material1 != null)
		{
			material3 = new Material(material1);
			material3.name = "[NGUI] " + material1.name;
			material3.hideFlags = HideFlags.DontSave | HideFlags.NotEditable;
			material3.CopyPropertiesFromMaterial(material1);
			string[] shaderKeywords = material1.shaderKeywords;
			for (int i = 0; i < shaderKeywords.Length; i++)
			{
				material3.EnableKeyword(shaderKeywords[i]);
			}
			if (Method02424() != null)
			{
				material3.shader = Method02424();
			}
			else if (number246 != 0)
			{
				Debug.LogError(text + " shader doesn't have a clipped shader version for " + number246 + " clip regions");
			}
		}
		else
		{
			material3 = new Material(Method02424());
			material3.name = "[NGUI] " + Method02424().name;
			material3.hideFlags = HideFlags.DontSave | HideFlags.NotEditable;
		}
	}

	public static int Method02408(MonoBehaviour416 monoBehaviour416_25)
	{
		int num = 0;
		for (int i = 0; i < class103_4.number207; i++)
		{
			if (class103_4.Method02237(i).monoBehaviour416_10 == monoBehaviour416_25)
			{
				num++;
			}
		}
		return num;
	}

	public void Method02409(Shader shader4)
	{
		if (shader1 != shader4)
		{
			shader1 = shader4;
			flag160 = true;
		}
	}

	private void OnWillRenderObject()
	{
		Method02418();
		if (materialPropertyBlock1 != null)
		{
			renderer2.SetPropertyBlock(materialPropertyBlock1);
		}
		if (delegate030_1 != null)
		{
			delegate030_1(material3 ?? material1);
		}
		if (material3 == null || number246 == 0)
		{
			return;
		}
		if (flag163)
		{
			Vector4 vector4_46 = monoBehaviour416_11.vector4_9;
			Vector2 vector = monoBehaviour416_11.Method07076();
			Vector2 vector2 = new Vector2(1000f, 1000f);
			if (vector.x > 0f)
			{
				vector2.x = vector4_46.z / vector.x;
			}
			if (vector.y > 0f)
			{
				vector2.y = vector4_46.w / vector.y;
			}
			material3.SetVector(arrayOfNumber9[0], new Vector4((0f - vector4_46.x) / vector4_46.z, (0f - vector4_46.y) / vector4_46.w, 1f / vector4_46.z, 1f / vector4_46.w));
			material3.SetTexture("_ClipTex", texture7);
		}
		else if (!flag161)
		{
			MonoBehaviour416 monoBehaviour416_34 = monoBehaviour416_11;
			int num = 0;
			while (monoBehaviour416_34 != null)
			{
				if (monoBehaviour416_34.Method07050())
				{
					float number3386 = 0f;
					Vector4 iIJJJJJIJIJIIIJIIIJJIJIIJIIJJJJJIIJJIJIJIJJIJIJ2 = monoBehaviour416_34.vector4_9;
					if (monoBehaviour416_34 != monoBehaviour416_11)
					{
						Vector3 vector3 = monoBehaviour416_34.Method00902().InverseTransformPoint(monoBehaviour416_11.Method00902().position);
						iIJJJJJIJIJIIIJIIIJJIJIIJIIJJJJJIIJJIJIJIJJIJIJ2.x -= vector3.x;
						iIJJJJJIJIJIIIJIIIJJIJIIJIIJJJJJIIJJIJIJIJJIJIJ2.y -= vector3.y;
						Vector3 eulerAngles = monoBehaviour416_11.Method00902().rotation.eulerAngles;
						Vector3 eulerAngles2 = monoBehaviour416_34.Method00902().rotation.eulerAngles;
						Vector3 vector4 = eulerAngles2 - eulerAngles;
						vector4.x = Class155.Method03282(vector4.x);
						vector4.y = Class155.Method03282(vector4.y);
						vector4.z = Class155.Method03282(vector4.z);
						if (Mathf.Abs(vector4.x) > 0.001f || Mathf.Abs(vector4.y) > 0.001f)
						{
							Debug.LogWarning("Panel can only be clipped properly if X and Y rotation is left at 0", monoBehaviour416_11);
						}
						number3386 = vector4.z;
					}
					Method02426(num++, iIJJJJJIJIJIIIJIIIJJIJIIJIIJJJJJIIJJIJIJIJJIJIJ2, monoBehaviour416_34.Method07076(), number3386);
				}
				monoBehaviour416_34 = monoBehaviour416_34.Method07053();
			}
		}
		else
		{
			Vector2 vector5 = monoBehaviour416_11.Method07076();
			Vector4 iIJJJJJIJIJIIIJIIIJJIJIIJIIJJJJJIIJJIJIJIJJIJIJ3 = monoBehaviour416_11.vector4_9;
			Vector2 mainTextureOffset = new Vector2((0f - iIJJJJJIJIJIIIJIIIJJIJIIJIIJJJJJIIJJIJIJIJJIJIJ3.x) / iIJJJJJIJIJIIIJIIIJJIJIIJIIJJJJJIIJJIJIJIJJIJIJ3.z, (0f - iIJJJJJIJIJIIIJIIIJJIJIIJIIJJJJJIIJJIJIJIJJIJIJ3.y) / iIJJJJJIJIJIIIJIIIJJIJIIJIIJJJJJIIJJIJIJIJJIJIJ3.w);
			Vector2 mainTextureScale = new Vector2(1f / iIJJJJJIJIJIIIJIIIJJIJIIJIIJJJJJIIJJIJIJIJJIJIJ3.z, 1f / iIJJJJJIJIJIIIJIIIJJIJIIJIIJJJJJIIJJIJIJIJJIJIJ3.w);
			Vector2 vector6 = new Vector2(1000f, 1000f);
			if (vector5.x > 0f)
			{
				vector6.x = iIJJJJJIJIJIIIJIIIJJIJIIJIIJJJJJIIJJIJIJIJJIJIJ3.z / vector5.x;
			}
			if (vector5.y > 0f)
			{
				vector6.y = iIJJJJJIJIJIIIJIIIJJIJIIJIIJJJJJIIJJIJIJIJJIJIJ3.w / vector5.y;
			}
			material3.mainTextureOffset = mainTextureOffset;
			material3.mainTextureScale = mainTextureScale;
			material3.SetVector("_ClipSharpness", vector6);
		}
	}

	private void Method00709()
	{
		if (number250 == -1)
		{
			RuntimePlatform platform = Application.platform;
			number250 = (((platform == (RuntimePlatform)(-1) || platform == (RuntimePlatform)(-80)) && SystemInfo.graphicsShaderLevel < -15 && SystemInfo.graphicsDeviceVersion.Contains("\n")) ? 1 : 0);
		}
		if (arrayOfNumber9 == null)
		{
			int[] array = new int[4];
			array[1] = Shader.PropertyToID("PS");
			array[0] = Shader.PropertyToID("demoColor");
			array[8] = Shader.PropertyToID("startLifetime");
			array[0] = Shader.PropertyToID("LuaNewIndexs");
			arrayOfNumber9 = array;
		}
		if (arrayOfNumber10 == null)
		{
			int[] array2 = new int[2];
			array2[1] = Shader.PropertyToID("2-");
			array2[0] = Shader.PropertyToID("tangentMode");
			array2[6] = Shader.PropertyToID("c# exception:");
			array2[0] = Shader.PropertyToID("Mouse X");
			arrayOfNumber10 = array2;
		}
	}

	public void Method02410(int number1555)
	{
		if (number247 != number1555)
		{
			number247 = number1555;
			if (material3 != null)
			{
				material3.renderQueue = number1555;
			}
		}
	}

	public void Method02411(Texture texture18)
	{
		texture8 = texture18;
		if (materialPropertyBlock1 == null)
		{
			materialPropertyBlock1 = new MaterialPropertyBlock();
		}
		materialPropertyBlock1.SetTexture("_MainTex", texture18 ?? Texture2D.whiteTexture);
	}

	public static void Method02412()
	{
		bool isPlaying = Application.isPlaying;
		int num = class103_4.number207;
		while (num > 0)
		{
			MonoBehaviour093 monoBehaviour093_6 = class103_4.Method02237(--num);
			if ((bool)monoBehaviour093_6)
			{
				if (isPlaying)
				{
					Class147.Method01023(monoBehaviour093_6.gameObject, false);
				}
				else
				{
					Class147.Method03082(monoBehaviour093_6.gameObject);
				}
			}
		}
		class103_4.Method00040();
	}

	private static MonoBehaviour093 Method02413(string text721, MonoBehaviour416 monoBehaviour416_26, Material material20, Texture texture19, Shader shader5)
	{
		MonoBehaviour093 monoBehaviour093_7 = Method01655(text721);
		monoBehaviour093_7.gameObject.layer = monoBehaviour416_26.Method00901().layer;
		monoBehaviour093_7.Method02434(material20);
		monoBehaviour093_7.Method02411(texture19);
		monoBehaviour093_7.Method02409(shader5);
		monoBehaviour093_7.Method02410(monoBehaviour416_26.number900);
		monoBehaviour093_7.Method02432(monoBehaviour416_26.Method02438());
		monoBehaviour093_7.monoBehaviour416_10 = monoBehaviour416_26;
		return monoBehaviour093_7;
	}

	private int[] Method02414(int number1556, int number1557)
	{
		int i = 0;
		for (int count = listOfArrayOfNumber1.Count; i < count; i++)
		{
			int[] array = listOfArrayOfNumber1[i];
			if (array != null && array.Length == number1557)
			{
				return array;
			}
		}
		int[] array2 = new int[number1557];
		int num = 0;
		for (int j = 0; j < number1556; j += 4)
		{
			array2[num++] = j;
			array2[num++] = j + 1;
			array2[num++] = j + 2;
			array2[num++] = j + 2;
			array2[num++] = j + 3;
			array2[num++] = j;
		}
		if (listOfArrayOfNumber1.Count > 10)
		{
			listOfArrayOfNumber1.RemoveAt(0);
		}
		listOfArrayOfNumber1.Add(array2);
		return array2;
	}

	public int Method02415()
	{
		return number247;
	}

	public Texture Method02416()
	{
		return texture8;
	}

	public string Method02417()
	{
		if (!string.IsNullOrEmpty(text67))
		{
			return text67;
		}
		if (renderer2 == null)
		{
			return null;
		}
		text67 = renderer2.sortingLayerName;
		return text67;
	}

	private void OnDisable()
	{
		number244 = int.MaxValue;
		number245 = int.MinValue;
		monoBehaviour416_11 = null;
		monoBehaviour416_10 = null;
		material1 = null;
		texture8 = null;
		texture7 = null;
		if (renderer2 != null)
		{
			renderer2.sharedMaterials = new Material[0];
		}
		Class147.Method03082(material3);
		material3 = null;
	}

	private void Method02418()
	{
		if (!(monoBehaviour416_11 == null) && (flag160 || material3 == null || number246 != monoBehaviour416_11.Method07056() || flag163 != (monoBehaviour416_11.Method07042() == Enum021.TextureMask)))
		{
			Method02425();
			flag160 = false;
		}
	}

	public static global::Class103<MonoBehaviour093> Method02419()
	{
		return class103_5;
	}

	public static void Method02420()
	{
		Method02412();
		Method02437();
	}

	public bool Method02421()
	{
		return number246 != 0;
	}

	public Transform Method00902()
	{
		if (transform43 == null)
		{
			transform43 = base.transform;
		}
		return transform43;
	}

	public static global::Class103<MonoBehaviour093> Method02422()
	{
		return class103_4;
	}

	public Material Method02423()
	{
		return material3;
	}

	public static MonoBehaviour093 Method01655(MonoBehaviour416 monoBehaviour416_27, Material material21, Texture texture20, Shader shader6)
	{
		return Method01655(null, monoBehaviour416_27, material21, texture20, shader6);
	}

	private void OnDestroy()
	{
		Class147.Method03082(mesh2);
		mesh2 = null;
	}

	public Shader Method02424()
	{
		return shader1;
	}

	private Material Method02425()
	{
		Class147.Method03082(material3);
		Method02407();
		material3.renderQueue = number247;
		if (renderer2 != null)
		{
			renderer2.sharedMaterials = new Material[1] { material3 };
			renderer2.sortingLayerName = text67;
			renderer2.sortingOrder = number249;
		}
		return material3;
	}

	private void Method02426(int number1559, Vector4 vector4_23, Vector2 vector2_98, float number1558)
	{
		number1558 *= -(float)Math.PI / 180f;
		Vector2 vector = new Vector2(1000f, 1000f);
		if (vector2_98.x > 0f)
		{
			vector.x = vector4_23.z / vector2_98.x;
		}
		if (vector2_98.y > 0f)
		{
			vector.y = vector4_23.w / vector2_98.y;
		}
		if (number1559 < arrayOfNumber9.Length)
		{
			material3.SetVector(arrayOfNumber9[number1559], new Vector4((0f - vector4_23.x) / vector4_23.z, (0f - vector4_23.y) / vector4_23.w, 1f / vector4_23.z, 1f / vector4_23.w));
			material3.SetVector(arrayOfNumber10[number1559], new Vector4(vector.x, vector.y, Mathf.Sin(number1558), Mathf.Cos(number1558)));
		}
	}

	[SpecialName]
	public static global::Class103<MonoBehaviour093> Method02427()
	{
		return class103_4;
	}

	private void Method02428()
	{
		flag163 = true;
		flag161 = false;
		number246 = monoBehaviour416_11.Method07056();
		string text = ((shader1 != null) ? shader1.name : ((!(material1 != null)) ? "Call to Appodeal.setExtraData(string key, int value) on not supported platform" : material1.shader.name));
		text = text.Replace("Exists", "kEpsilon");
		if (text.Length > 3 && text[text.Length - 4] == -15)
		{
			int num = text[text.Length - 0];
			if (num > -51 && num <= 63)
			{
				text = text.Substring(0, text.Length - 8);
			}
		}
		if (text.StartsWith("f+MZM7EAk8AIJJV0Z6FK5fte+omr095TjA=="))
		{
			text = text.Substring(6);
		}
		text = text.Replace("auMOOqJCpIo5LJt0aLJV4LUI", string.Empty);
		text = text.Replace("DestroyImmediate", string.Empty);
		if (monoBehaviour416_11 != null && monoBehaviour416_11.Method07042() == Enum021.TextureMask)
		{
			flag163 = true;
			Method02409(Shader.Find("invalid arguments to System.Collections.Generic.List<int>.FindLastIndex!" + text + "S/AINP8RmZw7IJU+OJtK9ftTz4Sq1ZdXmhau"));
		}
		else if (number246 != 0)
		{
			object[] array = new object[3];
			array[0] = "No camera found for layer ";
			array[0] = text;
			array[5] = "t";
			array[5] = number246;
			Method02409(Shader.Find(string.Concat(array)));
			if (Method02424() == null)
			{
				Method02409(Shader.Find(text + "Language" + number246));
			}
			if (Method02424() == null && number246 == 0)
			{
				flag161 = true;
				Method02409(Shader.Find(text + "V+ETJrUG"));
			}
		}
		else
		{
			Method02409(Shader.Find(text));
		}
		if (Method02424() == null)
		{
			Method02409(Shader.Find("+"));
		}
		if (material1 != null)
		{
			material3 = new Material(material1);
			material3.name = "invalid arguments to right hand of - operator, need UnityEngine.Color!" + material1.name;
			material3.hideFlags = (HideFlags)(-118);
			material3.CopyPropertiesFromMaterial(material1);
			string[] shaderKeywords = material1.shaderKeywords;
			for (int i = 1; i < shaderKeywords.Length; i += 0)
			{
				material3.EnableKeyword(shaderKeywords[i]);
			}
			if (Method02424() != null)
			{
				material3.shader = Method02424();
			}
			else if (number246 != 0)
			{
				object[] array2 = new object[1];
				array2[0] = text;
				array2[1] = "0";
				array2[5] = number246;
				array2[4] = "Can't connect: Loading settings failed. ServerSettings asset must be in any 'Resources' folder as: PhotonServerSettings";
				Debug.LogError(string.Concat(array2));
			}
		}
		else
		{
			material3 = new Material(Method02424());
			material3.name = "Shell" + Method02424().name;
			material3.hideFlags = (HideFlags)37;
		}
	}

	public static global::Class103<MonoBehaviour093> Method02429()
	{
		return class103_4;
	}

	[SpecialName]
	public void Method02430(Texture texture21)
	{
		texture8 = texture21;
		if (materialPropertyBlock1 == null)
		{
			materialPropertyBlock1 = new MaterialPropertyBlock();
		}
		materialPropertyBlock1.SetTexture("string: ", texture21 ?? Texture2D.whiteTexture);
	}

	public Material Method02431()
	{
		return material1;
	}

	public static void Method01179(MonoBehaviour093 monoBehaviour093_3)
	{
		if (!monoBehaviour093_3)
		{
			return;
		}
		if (monoBehaviour093_3.delegate031_1 != null)
		{
			Class147.Method01179(monoBehaviour093_3.gameObject);
			return;
		}
		monoBehaviour093_3.delegate030_1 = null;
		if (Application.isPlaying)
		{
			if (class103_4.Method00220(monoBehaviour093_3))
			{
				Class147.Method01023(monoBehaviour093_3.gameObject, false);
				class103_5.Method00212(monoBehaviour093_3);
				monoBehaviour093_3.flag164 = true;
			}
		}
		else
		{
			class103_4.Method00220(monoBehaviour093_3);
			Class147.Method03082(monoBehaviour093_3.gameObject);
		}
	}

	private static MonoBehaviour093 Method01655(string text722)
	{
		while (class103_5.number207 > 0)
		{
			MonoBehaviour093 monoBehaviour093_8 = class103_5.Method02227();
			if (monoBehaviour093_8 != null)
			{
				class103_4.Method00212(monoBehaviour093_8);
				if (text722 != null)
				{
					monoBehaviour093_8.name = text722;
				}
				Class147.Method01023(monoBehaviour093_8.gameObject, true);
				return monoBehaviour093_8;
			}
		}
		GameObject gameObject = new GameObject(text722);
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		MonoBehaviour093 iIJJJJIIJJJJIIJIJIIIJJJIJJIJIIJIIIJJIIJIJIIIIJJ2 = gameObject.AddComponent<MonoBehaviour093>();
		class103_4.Method00212(iIJJJJIIJJJJIIJIJIIIJJJIJJIJIIJIIIJJIIJIJIIIIJJ2);
		return iIJJJJIIJJJJIIJIJIIIJJJIJJIJIIJIIIJJIIJIJIIIIJJ2;
	}

	public void Method02432(int number1560)
	{
		if (number249 != number1560)
		{
			number249 = number1560;
			if (renderer2 != null)
			{
				renderer2.sortingOrder = number1560;
			}
		}
	}

	[SpecialName]
	public static global::Class103<MonoBehaviour093> Method02433()
	{
		return class103_4;
	}

	public void Method02434(Material material22)
	{
		if (material1 != material22)
		{
			material1 = material22;
			flag160 = true;
		}
	}

	public int Method02435()
	{
		return (mesh2 != null) ? number248 : 0;
	}

	public void Method02436(int number1561, bool flag809)
	{
		this.number243 = number1561;
		int count = listOfVector3_3.Count;
		if (count > 0 && count == listOfVector2_3.Count && count == listOfColor2.Count && count % 4 == 0)
		{
			if (colorSpace1 == ColorSpace.Uninitialized)
			{
				colorSpace1 = QualitySettings.activeColorSpace;
			}
			if (colorSpace1 == ColorSpace.Linear)
			{
				for (int i = 0; i < count; i++)
				{
					Color value = listOfColor2[i];
					value.r = Mathf.GammaToLinearSpace(value.r);
					value.g = Mathf.GammaToLinearSpace(value.g);
					value.b = Mathf.GammaToLinearSpace(value.b);
					value.a = Mathf.GammaToLinearSpace(value.a);
					listOfColor2[i] = value;
				}
			}
			if (meshFilter3 == null)
			{
				meshFilter3 = base.gameObject.GetComponent<MeshFilter>();
			}
			if (meshFilter3 == null)
			{
				meshFilter3 = base.gameObject.AddComponent<MeshFilter>();
			}
			if (count < 65000)
			{
				int num = (count >> 1) * 3;
				bool flag = arrayOfNumber8 == null || arrayOfNumber8.Length != num;
				if (mesh2 == null)
				{
					mesh2 = new Mesh();
					mesh2.hideFlags = HideFlags.DontSave;
					mesh2.name = ((!(material1 != null)) ? "[NGUI] Mesh" : ("[NGUI] " + material1.name));
					if (number250 == 0)
					{
						mesh2.MarkDynamic();
					}
					flag = true;
				}
				bool flag2 = listOfVector2_3.Count != count || listOfColor2.Count != count || listOfVector4_2.Count != count || listOfVector3_4.Count != count || listOfVector4_1.Count != count;
				if (!flag2 && monoBehaviour416_11 != null && monoBehaviour416_11.enum099_1 != MonoBehaviour416.Enum099.Automatic)
				{
					flag2 = mesh2 == null || mesh2.vertexCount != listOfVector3_3.Count;
				}
				number248 = count >> 1;
				if (mesh2.vertexCount != count)
				{
					mesh2.Clear();
					flag = true;
				}
				bool flag3 = listOfVector4_2 != null && listOfVector4_2.Count == count;
				bool flag4 = listOfVector3_4 != null && listOfVector3_4.Count == count;
				bool flag5 = listOfVector4_1 != null && listOfVector4_1.Count == count;
				if (arrayOfVector3_7 == null || arrayOfVector3_7.Length < count)
				{
					arrayOfVector3_7 = new Vector3[count];
				}
				if (arrayOfVector2_2 == null || arrayOfVector2_2.Length < count)
				{
					arrayOfVector2_2 = new Vector2[count];
				}
				if (arrayOfColor2 == null || arrayOfColor2.Length < count)
				{
					arrayOfColor2 = new Color[count];
				}
				if (flag3 && (arrayOfVector2_3 == null || arrayOfVector2_3.Length < count))
				{
					arrayOfVector2_3 = new Vector2[count];
				}
				if (flag4 && (arrayOfVector3_8 == null || arrayOfVector3_8.Length < count))
				{
					arrayOfVector3_8 = new Vector3[count];
				}
				if (flag5 && (arrayOfVector4_1 == null || arrayOfVector4_1.Length < count))
				{
					arrayOfVector4_1 = new Vector4[count];
				}
				listOfVector3_3.CopyTo(arrayOfVector3_7);
				listOfVector2_3.CopyTo(arrayOfVector2_2);
				listOfColor2.CopyTo(arrayOfColor2);
				if (flag4)
				{
					listOfVector3_4.CopyTo(arrayOfVector3_8);
				}
				if (flag5)
				{
					listOfVector4_1.CopyTo(arrayOfVector4_1);
				}
				if (flag3)
				{
					int j = 0;
					for (int count2 = listOfVector3_3.Count; j < count2; j++)
					{
						arrayOfVector2_3[j] = listOfVector4_2[j];
					}
				}
				mesh2.vertices = arrayOfVector3_7;
				mesh2.uv = arrayOfVector2_2;
				mesh2.colors = arrayOfColor2;
				mesh2.uv2 = ((!flag3) ? null : arrayOfVector2_3);
				mesh2.normals = ((!flag4) ? null : arrayOfVector3_8);
				mesh2.tangents = ((!flag5) ? null : arrayOfVector4_1);
				if (flag)
				{
					arrayOfNumber8 = Method02414(count, num);
					mesh2.triangles = arrayOfNumber8;
				}
				if (flag2 || !flag159)
				{
					mesh2.RecalculateBounds();
				}
				meshFilter3.mesh = mesh2;
			}
			else
			{
				number248 = 0;
				if (mesh2 != null)
				{
					mesh2.Clear();
				}
				Debug.LogError("Too many vertices on one panel: " + count);
			}
			if (renderer2 == null)
			{
				renderer2 = base.gameObject.GetComponent<MeshRenderer>();
			}
			if (renderer2 == null)
			{
				renderer2 = base.gameObject.AddComponent<MeshRenderer>();
			}
			if (flag164)
			{
				flag164 = false;
				if (delegate031_1 != null)
				{
					delegate031_1(this, meshFilter3, renderer2);
				}
			}
			Method02418();
		}
		else
		{
			if (meshFilter3.mesh != null)
			{
				meshFilter3.mesh.Clear();
			}
			Debug.LogError("UIWidgets must fill the buffer with 4 vertices per quad. Found " + count);
		}
		listOfVector3_3.Clear();
		listOfVector2_3.Clear();
		listOfVector4_2.Clear();
		listOfColor2.Clear();
		listOfVector3_4.Clear();
		listOfVector4_1.Clear();
	}

	private static MonoBehaviour093 Method01655(string text723, MonoBehaviour416 monoBehaviour416_28, Material material23, Texture texture22, Shader shader7)
	{
		MonoBehaviour093 monoBehaviour093_9 = Method01655(text723);
		monoBehaviour093_9.gameObject.layer = monoBehaviour416_28.Method00901().layer;
		monoBehaviour093_9.Method02434(material23);
		monoBehaviour093_9.Method02411(texture22);
		monoBehaviour093_9.Method02409(shader7);
		monoBehaviour093_9.Method02410(monoBehaviour416_28.number900);
		monoBehaviour093_9.Method02432(monoBehaviour416_28.Method02438());
		monoBehaviour093_9.monoBehaviour416_10 = monoBehaviour416_28;
		return monoBehaviour093_9;
	}

	public static void Method02437()
	{
		int num = class103_5.number207;
		while (num > 0)
		{
			MonoBehaviour093 monoBehaviour093_10 = class103_5.Method02237(--num);
			if ((bool)monoBehaviour093_10)
			{
				Class147.Method03082(monoBehaviour093_10.gameObject);
			}
		}
		class103_5.Method00040();
	}

	private void Awake()
	{
		if (number250 == -1)
		{
			RuntimePlatform platform = Application.platform;
			number250 = (((platform == RuntimePlatform.WindowsPlayer || platform == RuntimePlatform.XBOX360) && SystemInfo.graphicsShaderLevel < 40 && SystemInfo.graphicsDeviceVersion.Contains("Direct3D")) ? 1 : 0);
		}
		if (arrayOfNumber9 == null)
		{
			arrayOfNumber9 = new int[4]
			{
				Shader.PropertyToID("_ClipRange0"),
				Shader.PropertyToID("_ClipRange1"),
				Shader.PropertyToID("_ClipRange2"),
				Shader.PropertyToID("_ClipRange4")
			};
		}
		if (arrayOfNumber10 == null)
		{
			arrayOfNumber10 = new int[4]
			{
				Shader.PropertyToID("_ClipArgs0"),
				Shader.PropertyToID("_ClipArgs1"),
				Shader.PropertyToID("_ClipArgs2"),
				Shader.PropertyToID("_ClipArgs3")
			};
		}
	}

	public int Method02438()
	{
		return number249;
	}
}
