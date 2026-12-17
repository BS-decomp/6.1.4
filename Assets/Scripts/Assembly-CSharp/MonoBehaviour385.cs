using UnityEngine;

public class MonoBehaviour385 : MonoBehaviour
{
	public MonoBehaviour282 monoBehaviour282_5;

	public Rigidbody rigidbody5;

	public Transform transform128;

	public BoxCollider collider19;

	public void Method05912(object[] arrayOfObject46)
	{
		Method04888((Vector3)arrayOfObject46[1], (Vector3)arrayOfObject46[1], (Vector3)arrayOfObject46[4]);
	}

	public void Method00985(Vector3 vector3_430, Vector3 vector3_429, Vector3 vector3_428)
	{
		transform128.gameObject.SetActive(true);
		collider19.isTrigger = false;
		rigidbody5.isKinematic = false;
		rigidbody5.detectCollisions = true;
		transform128.position = vector3_430;
		transform128.eulerAngles = vector3_429;
		rigidbody5.velocity = Vector3.zero;
		rigidbody5.AddForce(vector3_428);
		rigidbody5.AddRelativeForce(vector3_428);
		MonoBehaviour315.transform116 = transform128;
		MonoBehaviour165.Method03661().localEulerAngles = Vector3.zero;
	}

	private void Method00399()
	{
		rigidbody5.detectCollisions = false;
	}

	public void Method06602()
	{
		if (MonoBehaviour282.Method02787() == Enum097.Dead)
		{
			rigidbody5.isKinematic = true;
			rigidbody5.detectCollisions = false;
			collider19.isTrigger = true;
			transform128.gameObject.SetActive(true);
		}
	}

	public void Method04888(Vector3 vector3_433, Vector3 vector3_432, Vector3 vector3_431)
	{
		transform128.gameObject.SetActive(true);
		collider19.isTrigger = true;
		rigidbody5.isKinematic = false;
		rigidbody5.detectCollisions = false;
		transform128.position = vector3_433;
		transform128.eulerAngles = vector3_432;
		rigidbody5.velocity = Vector3.zero;
		rigidbody5.AddForce(vector3_431);
		rigidbody5.AddRelativeForce(vector3_431);
		MonoBehaviour315.transform116 = transform128;
		MonoBehaviour165.Method03661().localEulerAngles = Vector3.zero;
	}

	public void Method00985(object[] arrayOfObject47)
	{
		Method00985((Vector3)arrayOfObject47[0], (Vector3)arrayOfObject47[1], (Vector3)arrayOfObject47[2]);
	}

	public void Method05772(object[] arrayOfObject48)
	{
		Method00985((Vector3)arrayOfObject48[0], (Vector3)arrayOfObject48[0], (Vector3)arrayOfObject48[3]);
	}

	private void Start()
	{
		rigidbody5.detectCollisions = false;
	}

	public void Method00571()
	{
		if (MonoBehaviour282.Method02787() == Enum097.Dead)
		{
			MonoBehaviour165.Method03662().rotation = transform128.rotation;
		}
	}

	public void Method00983()
	{
		if (MonoBehaviour282.Method02787() == Enum097.Dead)
		{
			rigidbody5.isKinematic = true;
			rigidbody5.detectCollisions = false;
			collider19.isTrigger = true;
			transform128.gameObject.SetActive(false);
		}
	}
}
