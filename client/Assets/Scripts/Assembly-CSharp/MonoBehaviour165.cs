using UnityEngine;

[ExecuteInEditMode]
public class MonoBehaviour165 : MonoBehaviour
{
	[Range(0f, 1f)]
	public float number351;

	public bool flag238;

	public bool flag239;

	public bool flag240;

	public bool flag241;

	public Material material9;

	public Transform transform64;

	public Transform transform65;

	public GameObject gameObject74;

	public GameObject gameObject75;

	public GameObject gameObject76;

	public GameObject gameObject77;

	private static MonoBehaviour165 monoBehaviour165_1;

	private void Method00942()
	{
		monoBehaviour165_1 = this;
	}

	public static Transform Method03660()
	{
		return monoBehaviour165_1.transform64;
	}

	private void Reset()
	{
		material9.mainTextureOffset = new Vector2(number351, 0f);
	}

	public static Transform Method03661()
	{
		return monoBehaviour165_1.transform65;
	}

	private void Method01663()
	{
		material9.mainTextureOffset = new Vector2(number351, 955f);
	}

	private void Method01201()
	{
		material9.mainTextureOffset = new Vector2(number351, 265f);
	}

	private void Awake()
	{
		monoBehaviour165_1 = this;
	}

	private void Method00648()
	{
		monoBehaviour165_1 = this;
	}

	private void Method00827()
	{
		if (Class198.flag318)
		{
			if (flag241)
			{
				gameObject77.SetActive(true);
			}
		}
		else
		{
			gameObject77.SetActive(false);
		}
	}

	private void Start()
	{
		if (Application.isPlaying)
		{
			material9.mainTextureOffset = new Vector2(number351, 0f);
			gameObject74.SetActive(flag238);
			gameObject75.SetActive(flag239);
			gameObject76.SetActive(flag240);
			gameObject77.SetActive(flag241);
			MonoBehaviour005.Method00372("OnSettings", Method00827);
			Method00827();
		}
	}

	public static Transform Method03662()
	{
		return monoBehaviour165_1.transform64;
	}
}
