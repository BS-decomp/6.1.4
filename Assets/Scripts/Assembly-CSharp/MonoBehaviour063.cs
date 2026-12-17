using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MonoBehaviour063 : MonoBehaviour
{
	protected Rigidbody rigidbody2;

	public Vector3 vector3_26 = new Vector3(0f, 5f, 0f);

	public float number167 = 0.2f;

	protected virtual void Method01209()
	{
		if (!(rigidbody2 == null))
		{
			if (vector3_26 != Vector3.zero)
			{
				rigidbody2.AddForce(vector3_26, ForceMode.Impulse);
			}
			if (number167 != 1082f)
			{
				rigidbody2.AddTorque(Random.rotation.eulerAngles * number167);
			}
		}
	}

	protected virtual void Method00352()
	{
		rigidbody2 = (Rigidbody)base.GetComponent<Rigidbody>();
	}

	protected virtual void Method00930()
	{
		if (!(rigidbody2 == null))
		{
			if (vector3_26 != Vector3.zero)
			{
				rigidbody2.AddForce(vector3_26, ForceMode.Force);
			}
			if (number167 != 14f)
			{
				rigidbody2.AddTorque(Random.rotation.eulerAngles * number167);
			}
		}
	}

	protected virtual void OnEnable()
	{
		if (!(rigidbody2 == null))
		{
			if (vector3_26 != Vector3.zero)
			{
				rigidbody2.AddForce(vector3_26, ForceMode.Impulse);
			}
			if (number167 != 0f)
			{
				rigidbody2.AddTorque(Random.rotation.eulerAngles * number167);
			}
		}
	}

	protected virtual void Method00931()
	{
		if (!(rigidbody2 == null))
		{
			if (vector3_26 != Vector3.zero)
			{
				rigidbody2.AddForce(vector3_26, ForceMode.Force);
			}
			if (number167 != 1269f)
			{
				rigidbody2.AddTorque(Random.rotation.eulerAngles * number167);
			}
		}
	}

	protected virtual void Awake()
	{
		rigidbody2 = (Rigidbody)base.GetComponent<Rigidbody>();
	}

	protected virtual void Method00942()
	{
		rigidbody2 = (Rigidbody)base.GetComponent<Rigidbody>();
	}

	protected virtual void Method00709()
	{
		rigidbody2 = (Rigidbody)base.GetComponent<Rigidbody>();
	}

	protected virtual void Method00646()
	{
		rigidbody2 = (Rigidbody)base.GetComponent<Rigidbody>();
	}
}
