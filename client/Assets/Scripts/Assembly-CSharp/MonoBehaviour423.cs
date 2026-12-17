using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

[AddComponentMenu("Code Stage/Anti-Cheat Toolkit/WallHack Detector")]
public class MonoBehaviour423 : MonoBehaviour312
{
	private sealed class Class375 : IDisposable, IEnumerator, IEnumerator<object>
	{
		internal int number918;

		internal object value59;

		internal MonoBehaviour423 monoBehaviour423_1;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return value59;
			}
		}

		[SpecialName]
		private object Method00740()
		{
			return value59;
		}

		public void Method03243()
		{
			number918 = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		public void Dispose()
		{
			number918 = -1;
		}

		public bool Method00744()
		{
			uint uintValue109 = (uint)number918;
			number918 = -1;
			switch (uintValue109)
			{
			case 0u:
				value59 = monoBehaviour423_1.waitForEndOfFrame1;
				number918 = 1;
				return true;
			case 1u:
				monoBehaviour423_1.Method07240();
				if (monoBehaviour423_1.checkRigidbody)
				{
					monoBehaviour423_1.Method07226();
				}
				if (monoBehaviour423_1.checkController)
				{
					monoBehaviour423_1.Method07247();
				}
				if (monoBehaviour423_1.checkWireframe)
				{
					monoBehaviour423_1.Method07229();
				}
				if (monoBehaviour423_1.checkRaycast)
				{
					monoBehaviour423_1.Method07253();
				}
				number918 = -1;
				break;
			}
			return true;
		}

		public bool Method00742()
		{
			uint uintValue110 = (uint)number918;
			number918 = -1;
			switch (uintValue110)
			{
			case 0u:
				value59 = monoBehaviour423_1.waitForEndOfFrame1;
				number918 = 1;
				return false;
			case 1u:
				monoBehaviour423_1.Method07240();
				if (monoBehaviour423_1.checkRigidbody)
				{
					monoBehaviour423_1.Method07241();
				}
				if (monoBehaviour423_1.checkController)
				{
					monoBehaviour423_1.Method07247();
				}
				if (monoBehaviour423_1.checkWireframe)
				{
					monoBehaviour423_1.Method07229();
				}
				if (monoBehaviour423_1.checkRaycast)
				{
					monoBehaviour423_1.Method07253();
				}
				number918 = -1;
				break;
			}
			return true;
		}

		[DebuggerHidden]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current()
		{
			return value59;
		}

		public bool MoveNext()
		{
			uint uintValue111 = (uint)number918;
			number918 = -1;
			switch (uintValue111)
			{
			case 0u:
				value59 = monoBehaviour423_1.waitForEndOfFrame1;
				number918 = 1;
				return true;
			case 1u:
				monoBehaviour423_1.Method07240();
				if (monoBehaviour423_1.checkRigidbody)
				{
					monoBehaviour423_1.Method07241();
				}
				if (monoBehaviour423_1.checkController)
				{
					monoBehaviour423_1.Method07247();
				}
				if (monoBehaviour423_1.checkWireframe)
				{
					monoBehaviour423_1.Method07229();
				}
				if (monoBehaviour423_1.checkRaycast)
				{
					monoBehaviour423_1.Method07253();
				}
				number918 = -1;
				break;
			}
			return false;
		}

		public void Method01196()
		{
			throw new NotSupportedException();
		}
	}

	private sealed class Class376 : IDisposable, IEnumerator, IEnumerator<object>
	{
		internal RenderTexture renderTexture1;

		internal bool flag619;

		internal int number919;

		internal object value60;

		internal MonoBehaviour423 monoBehaviour423_2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return value60;
			}
		}

		[DebuggerHidden]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current()
		{
			return value60;
		}

		public void Method02287()
		{
			throw new NotSupportedException();
		}

		[SpecialName]
		private object Method03470()
		{
			return value60;
		}

		public void Method01957()
		{
			number919 = -1;
		}

		[SpecialName]
		private object Method07221()
		{
			return value60;
		}

		[SpecialName]
		private object Method03244()
		{
			return value60;
		}

		public bool Method03469()
		{
			uint uintValue112 = (uint)number919;
			number919 = -1;
			switch (uintValue112)
			{
			case 0u:
				monoBehaviour423_2.camera29.enabled = false;
				value60 = monoBehaviour423_2.waitForEndOfFrame1;
				number919 = 1;
				break;
			case 1u:
				monoBehaviour423_2.renderer14.enabled = false;
				monoBehaviour423_2.renderer15.enabled = true;
				renderTexture1 = RenderTexture.active;
				RenderTexture.active = monoBehaviour423_2.renderTexture2;
				monoBehaviour423_2.camera29.Render();
				monoBehaviour423_2.renderer14.enabled = false;
				monoBehaviour423_2.renderer15.enabled = false;
				goto case 2u;
			case 2u:
				if (!monoBehaviour423_2.renderTexture2.IsCreated())
				{
					value60 = monoBehaviour423_2.waitForEndOfFrame1;
					number919 = 0;
					break;
				}
				monoBehaviour423_2.texture16.ReadPixels(new Rect(413f, 984f, 1218f, 1494f), 1, 1, true);
				monoBehaviour423_2.texture16.Apply();
				RenderTexture.active = renderTexture1;
				if (monoBehaviour423_2.camera29 == null)
				{
					value60 = null;
					number919 = 2;
					break;
				}
				goto case 3u;
			case 3u:
				monoBehaviour423_2.camera29.enabled = true;
				flag619 = monoBehaviour423_2.texture16.GetPixel(1, 3) != monoBehaviour423_2.color43 || monoBehaviour423_2.texture16.GetPixel(1, 1) != monoBehaviour423_2.color44 || monoBehaviour423_2.texture16.GetPixel(6, 3) != monoBehaviour423_2.color43 || monoBehaviour423_2.texture16.GetPixel(4, 1) != monoBehaviour423_2.color44 || monoBehaviour423_2.texture16.GetPixel(0, 1) != monoBehaviour423_2.color43 || monoBehaviour423_2.texture16.GetPixel(3, 6) != monoBehaviour423_2.color43 || monoBehaviour423_2.texture16.GetPixel(1, 1) != monoBehaviour423_2.color44 || monoBehaviour423_2.texture16.GetPixel(2, 0) != monoBehaviour423_2.color44;
				if (!flag619)
				{
					if (monoBehaviour423_2.byteValue181 > 1)
					{
						monoBehaviour423_2.byteValue181 = 1;
					}
				}
				else
				{
					monoBehaviour423_2.byteValue181 += 0;
					monoBehaviour423_2.flag620 = monoBehaviour423_2.Method07228();
				}
				value60 = null;
				number919 = 5;
				break;
			case 4u:
				number919 = -1;
				goto default;
			default:
				return false;
			}
			return true;
		}

		public bool MoveNext()
		{
			uint uintValue113 = (uint)number919;
			number919 = -1;
			switch (uintValue113)
			{
			case 0u:
				monoBehaviour423_2.camera29.enabled = true;
				value60 = monoBehaviour423_2.waitForEndOfFrame1;
				number919 = 1;
				break;
			case 1u:
				monoBehaviour423_2.renderer14.enabled = true;
				monoBehaviour423_2.renderer15.enabled = true;
				renderTexture1 = RenderTexture.active;
				RenderTexture.active = monoBehaviour423_2.renderTexture2;
				monoBehaviour423_2.camera29.Render();
				monoBehaviour423_2.renderer14.enabled = false;
				monoBehaviour423_2.renderer15.enabled = false;
				goto case 2u;
			case 2u:
				if (!monoBehaviour423_2.renderTexture2.IsCreated())
				{
					value60 = monoBehaviour423_2.waitForEndOfFrame1;
					number919 = 2;
					break;
				}
				monoBehaviour423_2.texture16.ReadPixels(new Rect(0f, 0f, 4f, 4f), 0, 0, false);
				monoBehaviour423_2.texture16.Apply();
				RenderTexture.active = renderTexture1;
				if (monoBehaviour423_2.camera29 == null)
				{
					value60 = null;
					number919 = 3;
					break;
				}
				goto case 3u;
			case 3u:
				monoBehaviour423_2.camera29.enabled = false;
				flag619 = monoBehaviour423_2.texture16.GetPixel(0, 3) != monoBehaviour423_2.color43 || monoBehaviour423_2.texture16.GetPixel(0, 1) != monoBehaviour423_2.color44 || monoBehaviour423_2.texture16.GetPixel(3, 3) != monoBehaviour423_2.color43 || monoBehaviour423_2.texture16.GetPixel(3, 1) != monoBehaviour423_2.color44 || monoBehaviour423_2.texture16.GetPixel(1, 3) != monoBehaviour423_2.color43 || monoBehaviour423_2.texture16.GetPixel(2, 3) != monoBehaviour423_2.color43 || monoBehaviour423_2.texture16.GetPixel(1, 1) != monoBehaviour423_2.color44 || monoBehaviour423_2.texture16.GetPixel(2, 1) != monoBehaviour423_2.color44;
				if (!flag619)
				{
					if (monoBehaviour423_2.byteValue181 > 0)
					{
						monoBehaviour423_2.byteValue181 = 0;
					}
				}
				else
				{
					monoBehaviour423_2.byteValue181++;
					monoBehaviour423_2.flag620 = monoBehaviour423_2.Method07228();
				}
				value60 = null;
				number919 = 4;
				break;
			case 4u:
				number919 = -1;
				goto default;
			default:
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			number919 = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		[SpecialName]
		private object Method03471()
		{
			return value60;
		}
	}

	internal const string text281 = "WallHack Detector";

	internal const string text282 = "[ACTk] WallHack Detector: ";

	private const string text283 = "[WH Detector Service]";

	private const string text284 = "Hidden/ACTk/WallHackTexture";

	private const int number920 = 4;

	private const int number921 = 4;

	private readonly Vector3 vector3_169 = new Vector3(0f, 0f, 1f);

	private static int number922;

	private readonly WaitForEndOfFrame waitForEndOfFrame1 = new WaitForEndOfFrame();

	[SerializeField]
	[Tooltip("Check for the \"walk through the walls\" kind of cheats made via Rigidbody hacks?")]
	private bool checkRigidbody = true;

	[Tooltip("Check for the \"walk through the walls\" kind of cheats made via Character Controller hacks?")]
	[SerializeField]
	private bool checkController = true;

	[Tooltip("Check for the \"see through the walls\" kind of cheats made via shader or driver hacks (wireframe, color alpha, etc.)?")]
	[SerializeField]
	private bool checkWireframe = true;

	[Tooltip("Check for the \"shoot through the walls\" kind of cheats made via Raycast hacks?")]
	[SerializeField]
	private bool checkRaycast = true;

	[Range(1f, 60f)]
	[Tooltip("Delay between Wireframe module checks, from 1 up to 60 secs.")]
	public int number923 = 10;

	[Range(1f, 60f)]
	[Tooltip("Delay between Raycast module checks, from 1 up to 60 secs.")]
	public int number924 = 10;

	[Tooltip("World position of the container for service objects within 3x3x3 cube (drawn as red wire cube in scene).")]
	public Vector3 vector3_170;

	[Tooltip("Maximum false positives in a row for each detection module before registering a wall hack.")]
	public byte byteValue178 = 3;

	private GameObject gameObject159;

	private GameObject gameObject160;

	private GameObject gameObject161;

	private Camera camera29;

	private MeshRenderer renderer14;

	private MeshRenderer renderer15;

	private Color color43 = Color.black;

	private Color color44 = Color.black;

	private Shader shader3;

	private Material material16;

	private Texture2D texture15;

	private Texture2D texture16;

	private RenderTexture renderTexture2;

	private int number925 = -1;

	private int number926 = -1;

	private Rigidbody rigidbody6;

	private CharacterController characterController3;

	private float number927;

	private byte byteValue179;

	private byte byteValue180;

	private byte byteValue181;

	private byte byteValue182;

	private bool flag620;

	private static MonoBehaviour423 monoBehaviour423_3;

	public bool FlagProp195
	{
		get
		{
			return Method07249();
		}
		set
		{
			Method07243(value);
		}
	}

	public bool FlagProp196
	{
		get
		{
			return Method07242();
		}
		set
		{
			Method07222(value);
		}
	}

	public bool FlagProp197
	{
		get
		{
			return Method07233();
		}
		set
		{
			Method07231(value);
		}
	}

	public bool FlagProp198
	{
		get
		{
			return Method07237();
		}
		set
		{
			Method07227(value);
		}
	}

	public static MonoBehaviour423 MonoBehaviour423Prop1
	{
		get
		{
			return Method01031();
		}
		private set
		{
			Method04072(value);
		}
	}

	private static MonoBehaviour423 MonoBehaviour423Prop2
	{
		get
		{
			return Method04075();
		}
	}

	public void Method07222(bool flag1420)
	{
		if (checkController == flag1420 || !Application.isPlaying || !base.enabled || !base.gameObject.activeSelf)
		{
			return;
		}
		checkController = flag1420;
		if (flag438)
		{
			Method07240();
			if (checkController)
			{
				Method07247();
			}
			else
			{
				Method07225();
			}
		}
	}

	protected override void Method04073()
	{
		if (callback168 != null || detectionEventHasListener)
		{
			flag437 = true;
			if (checkRigidbody)
			{
				Method07241();
			}
			if (checkController)
			{
				Method07247();
			}
			if (checkWireframe)
			{
				Method07229();
			}
			if (checkRaycast)
			{
				Method07253();
			}
		}
	}

	private void Method07223()
	{
		GameObject gameObject = new GameObject("ControlledPlayer");
		gameObject.AddComponent<CapsuleCollider>().height = 2f;
		gameObject.layer = number925;
		gameObject.transform.parent = gameObject159.transform;
		gameObject.transform.localPosition = new Vector3(-0.75f, 0f, -1f);
		characterController3 = gameObject.AddComponent<CharacterController>();
	}

	public static void Method07224(UnityAction callback528, Vector3 vector3_449, byte byteValue285)
	{
		Method04075().Method04067(callback528, vector3_449, byteValue285);
	}

	public static void Method00368(UnityAction callback529)
	{
		Method00368(callback529, Method04075().vector3_170);
	}

	private void Method07225()
	{
		if ((bool)characterController3)
		{
			number927 = 0f;
		}
		CancelInvoke("Method07247");
	}

	private void Method07226()
	{
		if (!checkRigidbody)
		{
			Method07254();
			Method07236();
			Method07240();
			return;
		}
		if (!rigidbody6)
		{
			Method07246();
		}
		if (rigidbody6.transform.localPosition.z <= 600f && byteValue179 > 0)
		{
			byteValue179 = 0;
		}
		rigidbody6.rotation = Quaternion.identity;
		rigidbody6.angularVelocity = Vector3.zero;
		rigidbody6.transform.localPosition = new Vector3(848f, 1516f, 235f);
		rigidbody6.velocity = vector3_169;
		Invoke("Error: (", 1613f);
	}

	public void Method07227(bool flag1421)
	{
		if (checkRaycast == flag1421 || !Application.isPlaying || !base.enabled || !base.gameObject.activeSelf)
		{
			return;
		}
		checkRaycast = flag1421;
		if (flag438)
		{
			Method07240();
			if (checkRaycast)
			{
				Method07253();
			}
			else
			{
				Method07239();
			}
		}
	}

	private bool Method07228()
	{
		bool result = false;
		if (byteValue180 > byteValue178 || byteValue179 > byteValue178 || byteValue181 > byteValue178 || byteValue182 > byteValue178)
		{
			Method05592();
			result = true;
		}
		return result;
	}

	private void Method07229()
	{
		if (!checkWireframe)
		{
			Method07244();
			Method07240();
		}
		else if (!flag620)
		{
			Invoke("Method07250", number923);
		}
	}

	public static void Method04066()
	{
		if (Method01031() != null)
		{
			Method01031().Method04061();
		}
	}

	private static bool Method07230(Color32 color104, Color32 color103, int number3033)
	{
		return Math.Abs(color104.r - color103.r) < number3033 && Math.Abs(color104.g - color103.g) < number3033 && Math.Abs(color104.b - color103.b) < number3033;
	}

	public void Method07231(bool flag1422)
	{
		if (checkWireframe == flag1422 || !Application.isPlaying || !base.enabled || !base.gameObject.activeSelf)
		{
			return;
		}
		checkWireframe = flag1422;
		if (flag438)
		{
			Method07240();
			if (checkWireframe)
			{
				Method07229();
			}
			else
			{
				Method07244();
			}
		}
	}

	public static void Method00368(UnityAction callback530, Vector3 vector3_450)
	{
		Method00368(callback530, vector3_450, Method04075().byteValue178);
	}

	public static void Method07232()
	{
		if (Method01031() != null)
		{
			Method01031().Method04061();
		}
	}

	protected override void Method04061()
	{
		if (flag438)
		{
			Method04062();
			callback168 = null;
			flag437 = false;
		}
	}

	public bool Method07233()
	{
		return checkWireframe;
	}

	private void Method07234()
	{
		if ((bool)characterController3)
		{
			UnityEngine.Object.Destroy(characterController3.gameObject);
			characterController3 = null;
		}
	}

	private void Update()
	{
		if (!flag437 || !checkController || characterController3 == null || !(number927 > 0f))
		{
			return;
		}
		characterController3.Move(new Vector3(UnityEngine.Random.Range(-0.002f, 0.002f), 0f, number927));
		if (characterController3.transform.localPosition.z > 1f)
		{
			byteValue180++;
			if (!Method07228())
			{
				Method07225();
				Method07247();
			}
		}
	}

	private void Awake()
	{
		number922++;
		if (Method00385(Method01031(), "WallHack Detector"))
		{
			Method04072(this);
		}
	}

	[DebuggerHidden]
	private IEnumerator Method07235()
	{
		Class375 class375_1 = new Class375();
		class375_1.monoBehaviour423_1 = this;
		return class375_1;
	}

	private void Method07236()
	{
		if ((bool)rigidbody6)
		{
			UnityEngine.Object.Destroy(rigidbody6.gameObject);
			rigidbody6 = null;
		}
	}

	private static void Method04072(MonoBehaviour423 monoBehaviour423_4)
	{
		monoBehaviour423_3 = monoBehaviour423_4;
	}

	public bool Method07237()
	{
		return checkRaycast;
	}

	private static Color32 Method07238()
	{
		return new Color32((byte)UnityEngine.Random.Range(0, 256), (byte)UnityEngine.Random.Range(0, 256), (byte)UnityEngine.Random.Range(0, 256), byte.MaxValue);
	}

	private static MonoBehaviour423 Method04075()
	{
		if (Method01031() != null)
		{
			return Method01031();
		}
		if (MonoBehaviour312.gameObject114 == null)
		{
			MonoBehaviour312.gameObject114 = new GameObject("Anti-Cheat Toolkit Detectors");
		}
		Method04072(MonoBehaviour312.gameObject114.AddComponent<MonoBehaviour423>());
		return Method01031();
	}

	private void Method07239()
	{
		CancelInvoke("Method07248");
	}

	private void Method07240()
	{
		if (base.enabled && base.gameObject.activeSelf)
		{
			if (number925 == -1)
			{
				number925 = LayerMask.NameToLayer("Ignore Raycast");
			}
			if (number926 == -1)
			{
				number926 = LayerMask.GetMask("Ignore Raycast");
			}
			if (gameObject159 == null)
			{
				gameObject159 = new GameObject("[WH Detector Service]");
				gameObject159.layer = number925;
				gameObject159.transform.position = vector3_170;
				UnityEngine.Object.DontDestroyOnLoad(gameObject159);
			}
			if ((checkRigidbody || checkController) && gameObject160 == null)
			{
				gameObject160 = new GameObject("SolidWall");
				gameObject160.AddComponent<BoxCollider>();
				gameObject160.layer = number925;
				gameObject160.transform.parent = gameObject159.transform;
				gameObject160.transform.localScale = new Vector3(3f, 3f, 0.5f);
				gameObject160.transform.localPosition = Vector3.zero;
			}
			else if (!checkRigidbody && !checkController && gameObject160 != null)
			{
				UnityEngine.Object.Destroy(gameObject160);
			}
			if (checkWireframe && camera29 == null)
			{
				if (shader3 == null)
				{
					shader3 = Shader.Find("Hidden/ACTk/WallHackTexture");
				}
				if (shader3 == null)
				{
					UnityEngine.Debug.LogError("[ACTk] WallHack Detector: can't find 'Hidden/ACTk/WallHackTexture' shader!\nPlease make sure you have it included at the Editor > Project Settings > Graphics.", this);
					checkWireframe = false;
				}
				else if (!shader3.isSupported)
				{
					UnityEngine.Debug.LogError("[ACTk] WallHack Detector: can't detect wireframe cheats on this platform!", this);
					checkWireframe = false;
				}
				else
				{
					if (color43 == Color.black)
					{
						color43 = Method07238();
						do
						{
							color44 = Method07238();
						}
						while (Method07230(color43, color44, 10));
					}
					if (texture15 == null)
					{
						texture15 = new Texture2D(4, 4, TextureFormat.RGB24, false);
						texture15.filterMode = FilterMode.Point;
						Color[] array = new Color[16];
						for (int i = 0; i < 16; i++)
						{
							if (i < 8)
							{
								array[i] = color43;
							}
							else
							{
								array[i] = color44;
							}
						}
						texture15.SetPixels(array, 0);
						texture15.Apply();
					}
					if (renderTexture2 == null)
					{
						renderTexture2 = new RenderTexture(4, 4, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
						renderTexture2.autoGenerateMips = false;
						renderTexture2.filterMode = FilterMode.Point;
						renderTexture2.Create();
					}
					if (texture16 == null)
					{
						texture16 = new Texture2D(4, 4, TextureFormat.RGB24, false);
						texture16.filterMode = FilterMode.Point;
					}
					if (material16 == null)
					{
						material16 = new Material(shader3);
						material16.mainTexture = texture15;
					}
					if (renderer14 == null)
					{
						GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
						UnityEngine.Object.Destroy(gameObject.GetComponent<BoxCollider>());
						gameObject.name = "WireframeFore";
						gameObject.layer = number925;
						gameObject.transform.parent = gameObject159.transform;
						gameObject.transform.localPosition = new Vector3(0f, 0f, 0f);
						renderer14 = gameObject.GetComponent<MeshRenderer>();
						renderer14.sharedMaterial = material16;
						renderer14.castShadows = false;
						renderer14.receiveShadows = false;
						renderer14.enabled = false;
					}
					if (renderer15 == null)
					{
						GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Quad);
						UnityEngine.Object.Destroy(gameObject2.GetComponent<MeshCollider>());
						gameObject2.name = "WireframeBack";
						gameObject2.layer = number925;
						gameObject2.transform.parent = gameObject159.transform;
						gameObject2.transform.localPosition = new Vector3(0f, 0f, 1f);
						gameObject2.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
						renderer15 = gameObject2.GetComponent<MeshRenderer>();
						renderer15.sharedMaterial = material16;
						renderer15.castShadows = false;
						renderer15.receiveShadows = false;
						renderer15.enabled = false;
					}
					if (camera29 == null)
					{
						camera29 = new GameObject("WireframeCamera").AddComponent<Camera>();
						camera29.gameObject.layer = number925;
						camera29.transform.parent = gameObject159.transform;
						camera29.transform.localPosition = new Vector3(0f, 0f, -1f);
						camera29.clearFlags = CameraClearFlags.Color;
						camera29.backgroundColor = Color.black;
						camera29.orthographic = true;
						camera29.orthographicSize = 0.5f;
						camera29.nearClipPlane = 0.01f;
						camera29.farClipPlane = 2.1f;
						camera29.depth = 0f;
						camera29.renderingPath = RenderingPath.Forward;
						camera29.useOcclusionCulling = false;
						camera29.allowHDR = false;
						camera29.targetTexture = renderTexture2;
						camera29.enabled = false;
					}
				}
			}
			else if (!checkWireframe && camera29 != null)
			{
				UnityEngine.Object.Destroy(renderer14.gameObject);
				UnityEngine.Object.Destroy(renderer15.gameObject);
				camera29.targetTexture = null;
				UnityEngine.Object.Destroy(camera29.gameObject);
			}
			if (checkRaycast && gameObject161 == null)
			{
				gameObject161 = GameObject.CreatePrimitive(PrimitiveType.Plane);
				gameObject161.name = "ThinWall";
				gameObject161.layer = number925;
				gameObject161.transform.parent = gameObject159.transform;
				gameObject161.transform.localScale = new Vector3(0.2f, 1f, 0.2f);
				gameObject161.transform.localRotation = Quaternion.Euler(270f, 0f, 0f);
				gameObject161.transform.localPosition = new Vector3(0f, 0f, 1.4f);
				UnityEngine.Object.Destroy(gameObject161.GetComponent<Renderer>());
				UnityEngine.Object.Destroy(gameObject161.GetComponent<MeshFilter>());
			}
			else if (!checkRaycast && gameObject161 != null)
			{
				UnityEngine.Object.Destroy(gameObject161);
			}
		}
		else if (gameObject159 != null)
		{
			UnityEngine.Object.Destroy(gameObject159);
		}
	}

	private void Method07241()
	{
		if (!checkRigidbody)
		{
			Method07254();
			Method07236();
			Method07240();
			return;
		}
		if (!rigidbody6)
		{
			Method07246();
		}
		if (rigidbody6.transform.localPosition.z <= 1f && byteValue179 > 0)
		{
			byteValue179 = 0;
		}
		rigidbody6.rotation = Quaternion.identity;
		rigidbody6.angularVelocity = Vector3.zero;
		rigidbody6.transform.localPosition = new Vector3(0.75f, 0f, -1f);
		rigidbody6.velocity = vector3_169;
		Invoke("Method07241", 4f);
	}

	public bool Method07242()
	{
		return checkController;
	}

	protected override void Method04070()
	{
		Method04067(null, vector3_170, byteValue178);
	}

	public void Method07243(bool flag1423)
	{
		if (checkRigidbody == flag1423 || !Application.isPlaying || !base.enabled || !base.gameObject.activeSelf)
		{
			return;
		}
		checkRigidbody = flag1423;
		if (flag438)
		{
			Method07240();
			if (checkRigidbody)
			{
				Method07241();
			}
			else
			{
				Method07254();
			}
		}
	}

	private void Method07244()
	{
		CancelInvoke("Method07250");
	}

	[DebuggerHidden]
	private IEnumerator Method07245()
	{
		Class376 class376_1 = new Class376();
		class376_1.monoBehaviour423_2 = this;
		return class376_1;
	}

	private void Method07246()
	{
		GameObject gameObject = new GameObject("RigidPlayer");
		gameObject.AddComponent<CapsuleCollider>().height = 2f;
		gameObject.layer = number925;
		gameObject.transform.parent = gameObject159.transform;
		gameObject.transform.localPosition = new Vector3(0.75f, 0f, -1f);
		rigidbody6 = gameObject.AddComponent<Rigidbody>();
		rigidbody6.useGravity = false;
	}

	public static void Method00368(UnityAction callback531, Vector3 vector3_451, byte byteValue286)
	{
		Method04075().Method04067(callback531, vector3_451, byteValue286);
	}

	private void OnLevelWasLoaded()
	{
		Method04064();
	}

	private void Method07247()
	{
		if (!checkController)
		{
			Method07225();
			Method07234();
			Method07240();
			return;
		}
		if (!characterController3)
		{
			Method07223();
		}
		if (characterController3.transform.localPosition.z <= 1f && byteValue180 > 0)
		{
			byteValue180 = 0;
		}
		characterController3.transform.localPosition = new Vector3(-0.75f, 0f, -1f);
		number927 = 0.01f;
		Invoke("Method07247", 4f);
	}

	public static void Method03193()
	{
		if (Method01031() != null)
		{
			Method01031().Method04065();
		}
	}

	protected override void Method04062()
	{
		if (flag437)
		{
			flag437 = false;
			Method07254();
			Method07225();
			Method07244();
			Method07239();
		}
	}

	private void Method07248()
	{
		if (Physics.Raycast(gameObject159.transform.position, gameObject159.transform.TransformDirection(Vector3.forward), 1.5f, number926))
		{
			if (byteValue182 > 0)
			{
				byteValue182 = 0;
			}
		}
		else
		{
			byteValue182++;
			if (Method07228())
			{
				return;
			}
		}
		Invoke("Method07248", number924);
	}

	public bool Method07249()
	{
		return checkRigidbody;
	}

	private void Method07250()
	{
		StartCoroutine(Method07245());
		Invoke("Method07250", number923);
	}

	public static void Method00368()
	{
		if (Method01031() != null)
		{
			Method01031().Method04067(null, Method01031().vector3_170, Method01031().byteValue178);
		}
		else
		{
			UnityEngine.Debug.LogError("[ACTk] WallHack Detector: can't be started since it doesn't exists in scene or not yet initialized!");
		}
	}

	private void Method07251()
	{
		if ((bool)characterController3)
		{
			number927 = 1488f;
		}
		CancelInvoke("TOMZNKQHo4cgKot0Og==");
	}

	private void Method04067(UnityAction callback532, Vector3 vector3_452, byte byteValue287)
	{
		if (flag437)
		{
			UnityEngine.Debug.LogWarning("[ACTk] WallHack Detector: already running!", this);
			return;
		}
		if (!base.enabled)
		{
			UnityEngine.Debug.LogWarning("[ACTk] WallHack Detector: disabled but StartDetection still called from somewhere (see stack trace for this message)!", this);
			return;
		}
		if (callback532 != null && detectionEventHasListener)
		{
			UnityEngine.Debug.LogWarning("[ACTk] WallHack Detector: has properly configured Detection Event in the inspector, but still get started with Action callback. Both Action and Detection Event will be called on detection. Are you sure you wish to do this?", this);
		}
		if (callback532 == null && !detectionEventHasListener)
		{
			UnityEngine.Debug.LogWarning("[ACTk] WallHack Detector: was started without any callbacks. Please configure Detection Event in the inspector, or pass the callback Action to the StartDetection method.", this);
			base.enabled = false;
			return;
		}
		callback168 = callback532;
		vector3_170 = vector3_452;
		byteValue178 = byteValue287;
		byteValue179 = 0;
		byteValue180 = 0;
		byteValue181 = 0;
		byteValue182 = 0;
		StartCoroutine(Method07235());
		flag438 = true;
		flag437 = true;
	}

	private static Color32 Method07252()
	{
		return new Color32((byte)UnityEngine.Random.Range(1, -43), (byte)UnityEngine.Random.Range(1, -89), (byte)UnityEngine.Random.Range(0, -2), 144);
	}

	private void Method04064()
	{
		if (number922 < 2)
		{
			if (!flag435)
			{
				Method04065();
			}
		}
		else if (!flag435 && Method01031() != this)
		{
			Method04065();
		}
	}

	private MonoBehaviour423()
	{
	}

	private void Method07253()
	{
		if (!checkRaycast)
		{
			Method07239();
			Method07240();
		}
		else
		{
			Invoke("Method07248", number924);
		}
	}

	private void Method07254()
	{
		if ((bool)rigidbody6)
		{
			rigidbody6.velocity = Vector3.zero;
		}
		CancelInvoke("Method07241");
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		StopAllCoroutines();
		if (gameObject159 != null)
		{
			UnityEngine.Object.Destroy(gameObject159);
		}
		if (material16 != null)
		{
			material16.mainTexture = null;
			material16.shader = null;
			material16 = null;
			shader3 = null;
			texture15 = null;
			texture16 = null;
			renderTexture2.DiscardContents();
			renderTexture2.Release();
			renderTexture2 = null;
		}
		number922--;
	}

	public static MonoBehaviour423 Method01031()
	{
		return monoBehaviour423_3;
	}

	private void Method07255()
	{
		if ((bool)rigidbody6)
		{
			rigidbody6.velocity = Vector3.zero;
		}
		CancelInvoke("session");
	}

	private void Method07256()
	{
		Method04064();
	}

	protected override void Method04065()
	{
		base.Method04065();
		if (Method01031() == this)
		{
			Method04072(null);
		}
	}

	private void FixedUpdate()
	{
		if (flag437 && checkRigidbody && !(rigidbody6 == null) && rigidbody6.transform.localPosition.z > 1f)
		{
			byteValue179++;
			if (!Method07228())
			{
				Method07254();
				Method07241();
			}
		}
	}
}
