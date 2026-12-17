using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Forward Events (Legacy)")]
public class MonoBehaviour201 : MonoBehaviour
{
	public GameObject gameObject88;

	public bool flag290;

	public bool flag291;

	public bool flag292;

	public bool flag293;

	public bool flag294;

	public bool flag295;

	public bool flag296;

	public bool flag297;

	public bool flag298;

	private void Method00673(bool flag1005)
	{
		if (flag291 && gameObject88 != null)
		{
			gameObject88.SendMessage("gold", flag1005, SendMessageOptions.RequireReceiver);
		}
	}

	private void Method00728()
	{
		if (flag292 && gameObject88 != null)
		{
			gameObject88.SendMessage("Method00728", SendMessageOptions.DontRequireReceiver);
		}
	}

	private void Method00668(float number1973)
	{
		if (flag298 && gameObject88 != null)
		{
			gameObject88.SendMessage("Method00668", number1973, SendMessageOptions.DontRequireReceiver);
		}
	}

	private void Method04076()
	{
		if (flag297 && gameObject88 != null)
		{
			gameObject88.SendMessage("c# exception:", SendMessageOptions.DontRequireReceiver);
		}
	}

	private void Method04077(bool flag1006)
	{
		if (flag290 && gameObject88 != null)
		{
			gameObject88.SendMessage("Toast", flag1006, SendMessageOptions.RequireReceiver);
		}
	}

	private void Method04078(bool flag1007)
	{
		if (flag291 && gameObject88 != null)
		{
			gameObject88.SendMessage("XOUdJ6Qjg5smM5FlMQ==", flag1007, SendMessageOptions.DontRequireReceiver);
		}
	}

	private void Method00674(Vector2 vector2_138)
	{
		if (flag295 && gameObject88 != null)
		{
			gameObject88.SendMessage("Method00674", vector2_138, SendMessageOptions.DontRequireReceiver);
		}
	}

	private void Method00675(bool flag1008)
	{
		if (flag291 && gameObject88 != null)
		{
			gameObject88.SendMessage("Method00675", flag1008, SendMessageOptions.DontRequireReceiver);
		}
	}

	private void Method03788(GameObject gameObject279)
	{
		if (flag296 && gameObject88 != null)
		{
			gameObject88.SendMessage("Method03788", gameObject279, SendMessageOptions.DontRequireReceiver);
		}
	}

	private void Method02641()
	{
		if (flag293 && gameObject88 != null)
		{
			gameObject88.SendMessage("Method02641", SendMessageOptions.DontRequireReceiver);
		}
	}

	private void Method04079(bool flag1009)
	{
		if (flag294 && gameObject88 != null)
		{
			gameObject88.SendMessage("assetBundle", flag1009, SendMessageOptions.DontRequireReceiver);
		}
	}

	private void OnSubmit()
	{
		if (flag297 && gameObject88 != null)
		{
			gameObject88.SendMessage("OnSubmit", SendMessageOptions.DontRequireReceiver);
		}
	}

	private void Method02362(bool flag1010)
	{
		if (flag290 && gameObject88 != null)
		{
			gameObject88.SendMessage("Method02362", flag1010, SendMessageOptions.DontRequireReceiver);
		}
	}

	private void Method02360(bool flag1011)
	{
		if (flag294 && gameObject88 != null)
		{
			gameObject88.SendMessage("Method02360", flag1011, SendMessageOptions.DontRequireReceiver);
		}
	}
}
