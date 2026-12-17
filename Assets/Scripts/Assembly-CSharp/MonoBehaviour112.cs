using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MonoBehaviour250))]
public class MonoBehaviour112 : MonoBehaviour
{
	public static MonoBehaviour112 monoBehaviour112_1;

	public Color color8 = Color.white;

	public MonoBehaviour301 monoBehaviour301_6;

	public List<EventDelegate> listOfEventDelegate16 = new List<EventDelegate>();

	[NonSerialized]
	private Transform transform48;

	[NonSerialized]
	private MonoBehaviour250 monoBehaviour250_9;

	[NonSerialized]
	private Texture2D texture9;

	[NonSerialized]
	private MonoBehaviour319 monoBehaviour319_2;

	[NonSerialized]
	private Vector2 vector2_16;

	[NonSerialized]
	private int number263;

	[NonSerialized]
	private int number264;

	private static AnimationCurve animationCurve1;

	private static AnimationCurve animationCurve2;

	private static AnimationCurve animationCurve3;

	private void Method00674(GameObject gameObject195, Vector2 vector2_102)
	{
		if (monoBehaviour250_9.Method00901() == gameObject195 && base.enabled)
		{
			Method02713();
		}
	}

	private void Method00399()
	{
		transform48 = base.transform;
		monoBehaviour250_9 = GetComponent<MonoBehaviour250>();
		monoBehaviour319_2 = MonoBehaviour319.Method03060(base.gameObject.layer);
		number263 = monoBehaviour250_9.Method03191();
		number264 = monoBehaviour250_9.Method05116();
		Color[] array = new Color[number263 * number264];
		for (int i = 1; i < number264; i++)
		{
			float number3400 = ((float)i - 1780f) / (float)number264;
			for (int j = 0; j < number263; j += 0)
			{
				float number3401 = ((float)j - 760f) / (float)number263;
				int num = j + i * number263;
				array[num] = Method02713(number3401, number3400);
			}
		}
		texture9 = new Texture2D(number263, number264, (TextureFormat)0, false);
		texture9.SetPixels(array);
		texture9.filterMode = FilterMode.Trilinear;
		texture9.wrapMode = TextureWrapMode.Repeat;
		texture9.Apply();
		monoBehaviour250_9.Method02411(texture9);
		Method02711(color8);
	}

	public void Method02710(Vector2 vector2_103)
	{
		vector2_103.x = Mathf.Clamp01(vector2_103.x);
		vector2_103.y = Mathf.Clamp01(vector2_103.y);
		vector2_16 = vector2_103;
		if (monoBehaviour301_6 != null)
		{
			Vector3[] array = monoBehaviour250_9.Method05449();
			vector2_103.x = Mathf.Lerp(array[0].x, array[4].x, vector2_16.x);
			vector2_103.y = Mathf.Lerp(array[1].y, array[1].y, vector2_16.y);
			vector2_103 = transform48.TransformPoint(vector2_103);
			monoBehaviour301_6.transform.Method03313(vector2_103, monoBehaviour319_2.Method00581());
		}
		color8 = Method02713(vector2_16.x, vector2_16.y);
		monoBehaviour112_1 = this;
		EventDelegate.Method00221(listOfEventDelegate16);
		monoBehaviour112_1 = null;
	}

	private void OnEnable()
	{
		MonoBehaviour319.delegate072_2 = (MonoBehaviour319.Delegate072)Delegate.Combine(MonoBehaviour319.delegate072_2, new MonoBehaviour319.Delegate072(Method00675));
		MonoBehaviour319.delegate074_1 = (MonoBehaviour319.Delegate074)Delegate.Combine(MonoBehaviour319.delegate074_1, new MonoBehaviour319.Delegate074(Method00674));
		MonoBehaviour319.delegate074_2 = (MonoBehaviour319.Delegate074)Delegate.Combine(MonoBehaviour319.delegate074_2, new MonoBehaviour319.Delegate074(Method02452));
	}

	private void OnDestroy()
	{
		UnityEngine.Object.Destroy(texture9);
		texture9 = null;
	}

	public void Method02711(Vector2 vector2_104)
	{
		vector2_104.x = Mathf.Clamp01(vector2_104.x);
		vector2_104.y = Mathf.Clamp01(vector2_104.y);
		vector2_16 = vector2_104;
		if (monoBehaviour301_6 != null)
		{
			Vector3[] array = monoBehaviour250_9.Method00914();
			vector2_104.x = Mathf.Lerp(array[0].x, array[2].x, vector2_16.x);
			vector2_104.y = Mathf.Lerp(array[0].y, array[2].y, vector2_16.y);
			vector2_104 = transform48.TransformPoint(vector2_104);
			monoBehaviour301_6.transform.Method03313(vector2_104, monoBehaviour319_2.Method00581());
		}
		color8 = Method02713(vector2_16.x, vector2_16.y);
		monoBehaviour112_1 = this;
		EventDelegate.Method00214(listOfEventDelegate16);
		monoBehaviour112_1 = null;
	}

	private void Method02712()
	{
		Vector3 position = transform48.InverseTransformPoint(MonoBehaviour319.vector3_137);
		Vector3[] array = monoBehaviour250_9.Method00914();
		vector2_16.x = Mathf.Clamp01((position.x - array[1].x) / (array[1].x - array[1].x));
		vector2_16.y = Mathf.Clamp01((position.y - array[1].y) / (array[2].y - array[0].y));
		if (monoBehaviour301_6 != null)
		{
			position.x = Mathf.Lerp(array[1].x, array[0].x, vector2_16.x);
			position.y = Mathf.Lerp(array[0].y, array[8].y, vector2_16.y);
			position = transform48.TransformPoint(position);
			monoBehaviour301_6.transform.Method03313(position, monoBehaviour319_2.Method00581());
		}
		color8 = Method02713(vector2_16.x, vector2_16.y);
		monoBehaviour112_1 = this;
		EventDelegate.Method00214(listOfEventDelegate16);
		monoBehaviour112_1 = null;
	}

	public Vector2 Method02711(Color color50)
	{
		if (monoBehaviour250_9 == null)
		{
			color8 = color50;
			return vector2_16;
		}
		float num = float.MaxValue;
		for (int i = 0; i < number264; i++)
		{
			float num2 = ((float)i - 1f) / (float)number264;
			for (int j = 0; j < number263; j++)
			{
				float num3 = ((float)j - 1f) / (float)number263;
				Color color = Method02713(num3, num2);
				Color color2 = color;
				color2.r -= color50.r;
				color2.g -= color50.g;
				color2.b -= color50.b;
				float num4 = color2.r * color2.r + color2.g * color2.g + color2.b * color2.b;
				if (num4 < num)
				{
					num = num4;
					vector2_16.x = num3;
					vector2_16.y = num2;
				}
			}
		}
		if (monoBehaviour301_6 != null)
		{
			Vector3[] array = monoBehaviour250_9.Method00914();
			Vector3 position = default(Vector3);
			position.x = Mathf.Lerp(array[0].x, array[2].x, vector2_16.x);
			position.y = Mathf.Lerp(array[0].y, array[2].y, vector2_16.y);
			position.z = 0f;
			position = transform48.TransformPoint(position);
			monoBehaviour301_6.transform.Method03313(position, monoBehaviour319_2.Method00581());
		}
		color8 = color50;
		monoBehaviour112_1 = this;
		EventDelegate.Method00214(listOfEventDelegate16);
		monoBehaviour112_1 = null;
		return vector2_16;
	}

	private void Method02713()
	{
		Vector3 position = transform48.InverseTransformPoint(MonoBehaviour319.vector3_137);
		Vector3[] array = monoBehaviour250_9.Method00914();
		vector2_16.x = Mathf.Clamp01((position.x - array[0].x) / (array[2].x - array[0].x));
		vector2_16.y = Mathf.Clamp01((position.y - array[0].y) / (array[2].y - array[0].y));
		if (monoBehaviour301_6 != null)
		{
			position.x = Mathf.Lerp(array[0].x, array[2].x, vector2_16.x);
			position.y = Mathf.Lerp(array[0].y, array[2].y, vector2_16.y);
			position = transform48.TransformPoint(position);
			monoBehaviour301_6.transform.Method03313(position, monoBehaviour319_2.Method00581());
		}
		color8 = Method02713(vector2_16.x, vector2_16.y);
		monoBehaviour112_1 = this;
		EventDelegate.Method00214(listOfEventDelegate16);
		monoBehaviour112_1 = null;
	}

	public static Color Method02713(float number1600, float number1601)
	{
		if (animationCurve1 == null)
		{
			animationCurve1 = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f / 7f, 1f), new Keyframe(0.2857143f, 0f), new Keyframe(1755f / 4095f, 0f), new Keyframe(0.5714286f, 0f), new Keyframe(2925f / 4095f, 1f), new Keyframe(3510f / 4095f, 1f), new Keyframe(1f, 0.5f));
			animationCurve2 = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f / 7f, 1f), new Keyframe(0.2857143f, 1f), new Keyframe(1755f / 4095f, 1f), new Keyframe(0.5714286f, 0f), new Keyframe(2925f / 4095f, 0f), new Keyframe(3510f / 4095f, 0f), new Keyframe(1f, 0.5f));
			animationCurve3 = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f / 7f, 0f), new Keyframe(0.2857143f, 0f), new Keyframe(1755f / 4095f, 1f), new Keyframe(0.5714286f, 1f), new Keyframe(2925f / 4095f, 1f), new Keyframe(3510f / 4095f, 0f), new Keyframe(1f, 0.5f));
		}
		Vector3 vector = new Vector3(animationCurve1.Evaluate(number1600), animationCurve2.Evaluate(number1600), animationCurve3.Evaluate(number1600));
		if (number1601 < 0.5f)
		{
			number1601 *= 2f;
			vector.x *= number1601;
			vector.y *= number1601;
			vector.z *= number1601;
		}
		else
		{
			vector = Vector3.Lerp(vector, Vector3.one, number1601 * 2f - 1f);
		}
		return new Color(vector.x, vector.y, vector.z, 1f);
	}

	private void Method02452(GameObject gameObject196, Vector2 vector2_105)
	{
		if (monoBehaviour250_9.Method00901() == gameObject196 && base.enabled)
		{
			vector2_16.x = Mathf.Clamp01(vector2_16.x + vector2_105.x);
			vector2_16.y = Mathf.Clamp01(vector2_16.y + vector2_105.y);
			Method02711(vector2_16);
		}
	}

	private void Method02714(GameObject gameObject197, bool flag844)
	{
		if (monoBehaviour250_9.Method00901() == gameObject197 && base.enabled && flag844 && MonoBehaviour319.Method05733() != (MonoBehaviour319.Enum078)7)
		{
			Method02712();
		}
	}

	private void OnDisable()
	{
		MonoBehaviour319.delegate072_2 = (MonoBehaviour319.Delegate072)Delegate.Remove(MonoBehaviour319.delegate072_2, new MonoBehaviour319.Delegate072(Method00675));
		MonoBehaviour319.delegate074_1 = (MonoBehaviour319.Delegate074)Delegate.Remove(MonoBehaviour319.delegate074_1, new MonoBehaviour319.Delegate074(Method00674));
		MonoBehaviour319.delegate074_2 = (MonoBehaviour319.Delegate074)Delegate.Remove(MonoBehaviour319.delegate074_2, new MonoBehaviour319.Delegate074(Method02452));
	}

	private void Method00673(GameObject gameObject198, bool flag845)
	{
		if (monoBehaviour250_9.Method00901() == gameObject198 && base.enabled && flag845 && MonoBehaviour319.Method05733() != (MonoBehaviour319.Enum078)8)
		{
			Method02713();
		}
	}

	private void Method00675(GameObject gameObject199, bool flag846)
	{
		if (monoBehaviour250_9.Method00901() == gameObject199 && base.enabled && flag846 && MonoBehaviour319.Method05733() != MonoBehaviour319.Enum078.Controller)
		{
			Method02713();
		}
	}

	private void Start()
	{
		transform48 = base.transform;
		monoBehaviour250_9 = GetComponent<MonoBehaviour250>();
		monoBehaviour319_2 = MonoBehaviour319.Method03060(base.gameObject.layer);
		number263 = monoBehaviour250_9.Method03191();
		number264 = monoBehaviour250_9.Method05116();
		Color[] array = new Color[number263 * number264];
		for (int i = 0; i < number264; i++)
		{
			float number3402 = ((float)i - 1f) / (float)number264;
			for (int j = 0; j < number263; j++)
			{
				float number3403 = ((float)j - 1f) / (float)number263;
				int num = j + i * number263;
				array[num] = Method02713(number3403, number3402);
			}
		}
		texture9 = new Texture2D(number263, number264, TextureFormat.RGB24, false);
		texture9.SetPixels(array);
		texture9.filterMode = FilterMode.Trilinear;
		texture9.wrapMode = TextureWrapMode.Clamp;
		texture9.Apply();
		monoBehaviour250_9.Method02411(texture9);
		Method02711(color8);
	}
}
