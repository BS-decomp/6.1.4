using UnityEngine;

public class MonoBehaviour322 : MonoBehaviour
{
	public MonoBehaviour282 monoBehaviour282_4;

	private Transform transform117;

	public void Method05769()
	{
		if (MonoBehaviour282.Method02787() == Enum097.FirstPerson)
		{
			transform117 = monoBehaviour282_4.transform104;
			transform117.gameObject.SetActive(true);
		}
	}

	public void Method05770()
	{
		transform117 = monoBehaviour282_4.transform104;
		transform117.gameObject.SetActive(true);
		transform117.position = monoBehaviour282_4.transform105.position;
		transform117.rotation = monoBehaviour282_4.transform105.rotation;
		MonoBehaviour315.transform116 = transform117;
		MonoBehaviour165.Method03661().localEulerAngles = Vector3.zero;
		MonoBehaviour165.Method03660().rotation = transform117.rotation;
	}

	public void Method00983()
	{
		if (MonoBehaviour282.Method02787() == Enum097.Static)
		{
			transform117 = monoBehaviour282_4.transform104;
			transform117.gameObject.SetActive(false);
		}
	}

	public void Method04888()
	{
		transform117 = monoBehaviour282_4.transform104;
		transform117.gameObject.SetActive(false);
		transform117.position = monoBehaviour282_4.transform105.position;
		transform117.rotation = monoBehaviour282_4.transform105.rotation;
		MonoBehaviour315.transform116 = transform117;
		MonoBehaviour165.Method03661().localEulerAngles = Vector3.zero;
		MonoBehaviour165.Method03662().rotation = transform117.rotation;
	}

	public void Method04443()
	{
		transform117 = monoBehaviour282_4.transform104;
		transform117.gameObject.SetActive(false);
		transform117.position = monoBehaviour282_4.transform105.position;
		transform117.rotation = monoBehaviour282_4.transform105.rotation;
		MonoBehaviour315.transform116 = transform117;
		MonoBehaviour165.Method03661().localEulerAngles = Vector3.zero;
		MonoBehaviour165.Method03660().rotation = transform117.rotation;
	}

	public void Method00985()
	{
		transform117 = monoBehaviour282_4.transform104;
		transform117.gameObject.SetActive(true);
		transform117.position = monoBehaviour282_4.transform105.position;
		transform117.rotation = monoBehaviour282_4.transform105.rotation;
		MonoBehaviour315.transform116 = transform117;
		MonoBehaviour165.Method03661().localEulerAngles = Vector3.zero;
		MonoBehaviour165.Method03662().rotation = transform117.rotation;
	}

	public void Method05771()
	{
		if (MonoBehaviour282.Method02787() == Enum097.None)
		{
			transform117 = monoBehaviour282_4.transform104;
			transform117.gameObject.SetActive(false);
		}
	}

	public void Method00979()
	{
		if (MonoBehaviour282.Method02787() == Enum097.Static)
		{
			transform117 = monoBehaviour282_4.transform104;
			transform117.gameObject.SetActive(true);
		}
	}

	public void Method05772()
	{
		transform117 = monoBehaviour282_4.transform104;
		transform117.gameObject.SetActive(true);
		transform117.position = monoBehaviour282_4.transform105.position;
		transform117.rotation = monoBehaviour282_4.transform105.rotation;
		MonoBehaviour315.transform116 = transform117;
		MonoBehaviour165.Method03661().localEulerAngles = Vector3.zero;
		MonoBehaviour165.Method03662().rotation = transform117.rotation;
	}
}
