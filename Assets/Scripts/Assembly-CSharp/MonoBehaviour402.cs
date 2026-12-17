using UnityEngine;

public class MonoBehaviour402 : MonoBehaviour
{
	public Transform transform129;

	private Transform transform130;

	protected virtual void Method00883()
	{
		if (transform129 != null)
		{
			transform130.localEulerAngles = transform129.eulerAngles;
		}
		transform130.localEulerAngles = (Vector2)transform130.localEulerAngles;
	}

	protected virtual void Method00460()
	{
		if (transform129 != null)
		{
			transform130.localEulerAngles = transform129.eulerAngles;
		}
		transform130.localEulerAngles = (Vector2)transform130.localEulerAngles;
	}

	protected virtual void Start()
	{
		transform130 = base.transform;
		if (transform129 == null)
		{
			transform129 = Camera.main.transform;
		}
	}

	protected virtual void Method00399()
	{
		transform130 = base.transform;
		if (transform129 == null)
		{
			transform129 = Camera.main.transform;
		}
	}

	protected virtual void Update()
	{
		if (transform129 != null)
		{
			transform130.localEulerAngles = transform129.eulerAngles;
		}
		transform130.localEulerAngles = (Vector2)transform130.localEulerAngles;
	}

	protected virtual void Method00392()
	{
		transform130 = base.transform;
		if (transform129 == null)
		{
			transform129 = Camera.main.transform;
		}
	}

	protected virtual void Method00343()
	{
		transform130 = base.transform;
		if (transform129 == null)
		{
			transform129 = Camera.main.transform;
		}
	}
}
