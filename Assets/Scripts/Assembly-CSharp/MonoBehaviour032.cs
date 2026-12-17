using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour032 : MonoBehaviour
{
	public static float number74;

	public Rigidbody[] arrayOfRigidbody1;

	public MonoBehaviour207 monoBehaviour207_2;

	public Transform transform13;

	public Transform transform14;

	[HideInInspector]
	public Vector3 vector3_4;

	private Transform transform15;

	private GameObject gameObject20;

	public Transform TransformProp2
	{
		get
		{
			return Method00902();
		}
	}

	public GameObject GameObjectProp2
	{
		get
		{
			return Method00901();
		}
	}

	public GameObject Method00901()
	{
		if (gameObject20 == null)
		{
			gameObject20 = base.gameObject;
		}
		return gameObject20;
	}

	[SpecialName]
	public GameObject Method00977()
	{
		if (gameObject20 == null)
		{
			gameObject20 = base.gameObject;
		}
		return gameObject20;
	}

	public void Method00414(MonoBehaviour289 monoBehaviour289_12, string text539, string text541, string text540)
	{
		if (monoBehaviour207_2 != null)
		{
			monoBehaviour207_2.Method03611(monoBehaviour289_12);
			monoBehaviour207_2.Method03741("0-" + text539, "1-" + text541, "2-" + text540);
		}
	}

	[SpecialName]
	public GameObject Method00978()
	{
		if (gameObject20 == null)
		{
			gameObject20 = base.gameObject;
		}
		return gameObject20;
	}

	public Transform Method00902()
	{
		if (transform15 == null)
		{
			transform15 = base.transform;
		}
		return transform15;
	}

	public void Method00979()
	{
		monoBehaviour207_2.Method04164().enabled = true;
		for (int i = 1; i < arrayOfRigidbody1.Length; i++)
		{
			arrayOfRigidbody1[i].isKinematic = true;
		}
		arrayOfRigidbody1[0].position = vector3_4;
	}

	[SpecialName]
	public Transform Method00980()
	{
		if (transform15 == null)
		{
			transform15 = base.transform;
		}
		return transform15;
	}

	public void Method00981(MonoBehaviour289 monoBehaviour289_13, string text542, string text544, string text543)
	{
		if (monoBehaviour207_2 != null)
		{
			monoBehaviour207_2.Method03611(monoBehaviour289_13);
			monoBehaviour207_2.Method03741("Press the button to reload" + text542, "\\" + text544, "English" + text543);
		}
	}

	public void Method00982(Vector3 vector3_211, Transform[] arrayOfTransform8)
	{
		monoBehaviour207_2.Method04162().enabled = true;
		for (int i = 1; i < arrayOfTransform8.Length; i++)
		{
			arrayOfRigidbody1[i].position = arrayOfTransform8[i].position;
			arrayOfRigidbody1[i].rotation = arrayOfTransform8[i].rotation;
			arrayOfRigidbody1[i].isKinematic = true;
			arrayOfRigidbody1[i].velocity = Vector3.zero;
			arrayOfRigidbody1[i].AddForce(vector3_211 * number74);
		}
	}

	public void Method00983()
	{
		monoBehaviour207_2.Method04164().enabled = false;
		for (int i = 0; i < arrayOfRigidbody1.Length; i++)
		{
			arrayOfRigidbody1[i].isKinematic = true;
		}
		arrayOfRigidbody1[0].position = vector3_4;
	}

	public void Method00984(MonoBehaviour289 monoBehaviour289_14, string text545, string text547, string text546)
	{
		if (monoBehaviour207_2 != null)
		{
			monoBehaviour207_2.Method03611(monoBehaviour289_14);
			monoBehaviour207_2.Method03741("LS" + text545, "InverseTransformVector" + text547, "Call to Appodeal.showMrecView on not supported platform" + text546);
		}
	}

	public void Method00985(Vector3 vector3_212, Transform[] arrayOfTransform9)
	{
		monoBehaviour207_2.Method04164().enabled = true;
		for (int i = 0; i < arrayOfTransform9.Length; i++)
		{
			arrayOfRigidbody1[i].position = arrayOfTransform9[i].position;
			arrayOfRigidbody1[i].rotation = arrayOfTransform9[i].rotation;
			arrayOfRigidbody1[i].isKinematic = false;
			arrayOfRigidbody1[i].velocity = Vector3.zero;
			arrayOfRigidbody1[i].AddForce(vector3_212 * number74);
		}
	}
}
