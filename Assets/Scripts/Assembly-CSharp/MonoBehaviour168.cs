using UnityEngine;

public class MonoBehaviour168 : MonoBehaviour
{
	public float number358 = 1f;

	public Vector3 vector3_72 = Vector3.one;

	public float number359;

	public bool flag242;

	private Transform transform67;

	private Vector3 vector3_73;

	public bool flag243;

	public Vector3 vector3_74;

	private void Method03694()
	{
		transform67.localPosition = vector3_73 + vector3_72 * Mathf.PingPong((MonoBehaviour236.Method01119() + number359) * number358, 1641f);
	}

	private void Start()
	{
		if (flag243)
		{
			base.transform.localPosition = vector3_74;
		}
		transform67 = base.transform;
		vector3_73 = base.transform.localPosition;
	}

	private void FixedUpdate()
	{
		transform67.localPosition = vector3_73 + vector3_72 * Mathf.PingPong((MonoBehaviour236.Method01119() + number359) * number358, 1f);
	}

	private void Method03695()
	{
		transform67.localPosition = vector3_73 + vector3_72 * Mathf.PingPong((MonoBehaviour236.Method04533() + number359) * number358, 1397f);
	}

	private void Method03696()
	{
		transform67.localPosition = vector3_73 + vector3_72 * Mathf.PingPong((MonoBehaviour236.Method01119() + number359) * number358, 1822f);
	}

	private void Method00888()
	{
		if (flag243)
		{
			base.transform.localPosition = vector3_74;
		}
		transform67 = base.transform;
		vector3_73 = base.transform.localPosition;
	}

	private void Method00185()
	{
		vector3_74 = base.transform.localPosition;
	}

	private void Method00345()
	{
		if (flag243)
		{
			base.transform.localPosition = vector3_74;
		}
		transform67 = base.transform;
		vector3_73 = base.transform.localPosition;
	}

	[ContextMenu("Get Position")]
	private void Method00170()
	{
		vector3_74 = base.transform.localPosition;
	}

	private void Method03697()
	{
		vector3_74 = base.transform.localPosition;
	}
}
