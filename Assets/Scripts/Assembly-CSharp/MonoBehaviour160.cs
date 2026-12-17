using UnityEngine;

public class MonoBehaviour160 : MonoBehaviour
{
	public GameObject gameObject71;

	public Vector3 vector3_67;

	private static MonoBehaviour160 monoBehaviour160_1;

	private void Method00648()
	{
		monoBehaviour160_1 = this;
	}

	private void Awake()
	{
		monoBehaviour160_1 = this;
	}

	public static void Method03591()
	{
		monoBehaviour160_1.gameObject71.SetActive(false);
		if (Class033.Method00622())
		{
			monoBehaviour160_1.gameObject71.GetComponent<Rigidbody>().velocity = Vector3.zero;
			monoBehaviour160_1.gameObject71.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
		}
		monoBehaviour160_1.gameObject71.transform.position = monoBehaviour160_1.vector3_67;
	}

	public static void Method02942()
	{
		monoBehaviour160_1.gameObject71.SetActive(true);
		if (Class033.Method00622())
		{
			monoBehaviour160_1.gameObject71.GetComponent<Rigidbody>().velocity = Vector3.zero;
			monoBehaviour160_1.gameObject71.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
		}
		monoBehaviour160_1.gameObject71.transform.position = monoBehaviour160_1.vector3_67;
	}

	private void Method01264()
	{
		monoBehaviour160_1 = this;
	}

	public static void Method03592()
	{
		monoBehaviour160_1.gameObject71.SetActive(true);
		if (Class033.Method00622())
		{
			monoBehaviour160_1.gameObject71.GetComponent<Rigidbody>().velocity = Vector3.zero;
			monoBehaviour160_1.gameObject71.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
		}
		monoBehaviour160_1.gameObject71.transform.position = monoBehaviour160_1.vector3_67;
	}

	public static void Method03593()
	{
		monoBehaviour160_1.gameObject71.SetActive(true);
		if (Class033.Method00622())
		{
			monoBehaviour160_1.gameObject71.GetComponent<Rigidbody>().velocity = Vector3.zero;
			monoBehaviour160_1.gameObject71.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
		}
		monoBehaviour160_1.gameObject71.transform.position = monoBehaviour160_1.vector3_67;
	}

	public static void Method01802()
	{
		monoBehaviour160_1.gameObject71.SetActive(true);
		if (Class033.Method00622())
		{
			monoBehaviour160_1.gameObject71.GetComponent<Rigidbody>().velocity = Vector3.zero;
			monoBehaviour160_1.gameObject71.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
		}
		monoBehaviour160_1.gameObject71.transform.position = monoBehaviour160_1.vector3_67;
	}

	public static void Method03594()
	{
		monoBehaviour160_1.gameObject71.SetActive(false);
		if (Class033.Method00622())
		{
			monoBehaviour160_1.gameObject71.GetComponent<Rigidbody>().velocity = Vector3.zero;
			monoBehaviour160_1.gameObject71.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
		}
		monoBehaviour160_1.gameObject71.transform.position = monoBehaviour160_1.vector3_67;
	}
}
