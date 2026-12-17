using UnityEngine;

public class MonoBehaviour215 : MonoBehaviour
{
	public Vector3 vector3_84 = Vector3.forward;

	private Transform transform77;

	private Vector3 vector3_85;

	public bool flag337;

	public Vector3 vector3_86;

	private void Method00399()
	{
		if (flag337)
		{
			base.transform.localPosition = vector3_86;
		}
		transform77 = base.transform;
		vector3_85 = base.transform.localEulerAngles;
	}

	private void Start()
	{
		if (flag337)
		{
			base.transform.localPosition = vector3_86;
		}
		transform77 = base.transform;
		vector3_85 = base.transform.localEulerAngles;
	}

	private void Method04298()
	{
		vector3_86 = base.transform.localPosition;
	}

	private void Method00343()
	{
		if (flag337)
		{
			base.transform.localPosition = vector3_86;
		}
		transform77 = base.transform;
		vector3_85 = base.transform.localEulerAngles;
	}

	[ContextMenu("Get Position")]
	private void Method00170()
	{
		vector3_86 = base.transform.localPosition;
	}

	private void Method00397()
	{
		if (flag337)
		{
			base.transform.localPosition = vector3_86;
		}
		transform77 = base.transform;
		vector3_85 = base.transform.localEulerAngles;
	}

	private void FixedUpdate()
	{
		transform77.localEulerAngles = vector3_85 + vector3_84 * Time.time * 10f;
	}

	private void Method00183()
	{
		vector3_86 = base.transform.localPosition;
	}

	private void Method04299()
	{
		vector3_86 = base.transform.localPosition;
	}
}
