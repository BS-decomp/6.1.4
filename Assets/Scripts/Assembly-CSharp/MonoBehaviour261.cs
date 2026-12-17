using UnityEngine;

public class MonoBehaviour261 : MonoBehaviour
{
	public Material material15;

	public Vector2 vector2_32;

	private bool flag388;

	private void Method00715()
	{
		flag388 = false;
	}

	private void Method00460()
	{
		if (flag388)
		{
			material15.mainTextureOffset = vector2_32 * Time.time;
		}
	}

	private void Reset()
	{
		if (material15 != null)
		{
			material15.mainTextureOffset = Vector2.zero;
		}
	}

	private void OnBecameVisible()
	{
		flag388 = true;
	}

	private void Update()
	{
		if (flag388)
		{
			material15.mainTextureOffset = vector2_32 * Time.time;
		}
	}

	private void OnDisable()
	{
		Reset();
	}

	private void Method01201()
	{
		if (material15 != null)
		{
			material15.mainTextureOffset = Vector2.zero;
		}
	}

	private void Method00724()
	{
		Method01201();
	}

	private void OnBecameInvisible()
	{
		flag388 = false;
	}

	private void Method00718()
	{
		Reset();
	}
}
