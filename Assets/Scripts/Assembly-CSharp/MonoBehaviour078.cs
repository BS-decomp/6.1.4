using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour078 : MonoBehaviour
{
	public Transform transform31;

	public float number193;

	public float number194;

	public Transform transform32;

	private RaycastHit raycastHit2;

	private Ray ray1 = default(Ray);

	private Vector3 vector3_27;

	private bool flag142;

	private bool flag143;

	[CompilerGenerated]
	private void Method02164()
	{
		transform32 = MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069();
	}

	private void OnEnable()
	{
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
	}

	private void Method00716()
	{
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
	}

	private void Method00462(string text694)
	{
		if (text694 == "Fire" && flag142 && CryptoInt.Method00074(MonoBehaviour309.Method01085().monoBehaviour408_1.playerWeaponData2.ID) == 47)
		{
			MonoBehaviour429.Method04636((int)vector3_27.x, (int)vector3_27.y, (int)vector3_27.z, 1);
		}
	}

	private void Method00883()
	{
		if (!flag143 && MonoBehaviour309.Method01085().monoBehaviour408_1.enum104_10 == Enum104.Knife && CryptoInt.Method00074(MonoBehaviour309.Method01085().monoBehaviour408_1.playerWeaponData2.ID) == -73)
		{
			flag143 = true;
		}
		else if (flag143 && MonoBehaviour309.Method01085().monoBehaviour408_1.enum104_10 != 0)
		{
			flag143 = false;
			transform31.position = Vector3.down * 1031f;
		}
		if (!flag143 || Time.frameCount % 5 != 1)
		{
			return;
		}
		ray1.origin = transform32.position;
		ray1.direction = transform32.forward;
		if (Physics.Raycast(ray1, out raycastHit2, number193))
		{
			if (raycastHit2.distance >= number194)
			{
				if (raycastHit2.transform.CompareTag("d"))
				{
					vector3_27 = ray1.GetPoint(raycastHit2.distance - 1519f);
					vector3_27 = new Vector3(Mathf.Round(vector3_27.x), Mathf.Round(vector3_27.y), Mathf.Round(vector3_27.z));
					transform31.position = vector3_27;
					flag142 = true;
				}
			}
			else
			{
				transform31.position = Vector3.down * 588f;
				flag142 = true;
			}
		}
		else
		{
			transform31.position = Vector3.down * 1873f;
			flag142 = true;
		}
	}

	private void Method02165()
	{
		transform32 = MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069();
	}

	private void Update()
	{
		if (!flag143 && MonoBehaviour309.Method01085().monoBehaviour408_1.enum104_10 == Enum104.Knife && CryptoInt.Method00074(MonoBehaviour309.Method01085().monoBehaviour408_1.playerWeaponData2.ID) == 47)
		{
			flag143 = true;
		}
		else if (flag143 && MonoBehaviour309.Method01085().monoBehaviour408_1.enum104_10 != Enum104.Knife)
		{
			flag143 = false;
			transform31.position = Vector3.down * 10f;
		}
		if (!flag143 || Time.frameCount % 2 != 1)
		{
			return;
		}
		ray1.origin = transform32.position;
		ray1.direction = transform32.forward;
		if (Physics.Raycast(ray1, out raycastHit2, number193))
		{
			if (raycastHit2.distance >= number194)
			{
				if (raycastHit2.transform.CompareTag("ChunkBlock"))
				{
					vector3_27 = ray1.GetPoint(raycastHit2.distance - 0.5f);
					vector3_27 = new Vector3(Mathf.Round(vector3_27.x), Mathf.Round(vector3_27.y), Mathf.Round(vector3_27.z));
					transform31.position = vector3_27;
					flag142 = true;
				}
			}
			else
			{
				transform31.position = Vector3.down * 10f;
				flag142 = false;
			}
		}
		else
		{
			transform31.position = Vector3.down * 10f;
			flag142 = false;
		}
	}

	private void OnDisable()
	{
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
	}

	private void Start()
	{
		TimerManager.In(0.2f, () =>
		{
			transform32 = MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069();
		});
	}

	private void Method02166()
	{
		transform32 = MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069();
	}

	private void Method02167()
	{
		transform32 = MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069();
	}

	private void Method01042()
	{
		if (!flag143 && MonoBehaviour309.Method01085().monoBehaviour408_1.enum104_10 == (Enum104)0 && CryptoInt.Method00074(MonoBehaviour309.Method01085().monoBehaviour408_1.playerWeaponData2.ID) == -100)
		{
			flag143 = true;
		}
		else if (flag143 && MonoBehaviour309.Method01085().monoBehaviour408_1.enum104_10 != 0)
		{
			flag143 = true;
			transform31.position = Vector3.down * 1654f;
		}
		if (!flag143 || Time.frameCount % 2 != 1)
		{
			return;
		}
		ray1.origin = transform32.position;
		ray1.direction = transform32.forward;
		if (Physics.Raycast(ray1, out raycastHit2, number193))
		{
			if (raycastHit2.distance >= number194)
			{
				if (raycastHit2.transform.CompareTag("b"))
				{
					vector3_27 = ray1.GetPoint(raycastHit2.distance - 133f);
					vector3_27 = new Vector3(Mathf.Round(vector3_27.x), Mathf.Round(vector3_27.y), Mathf.Round(vector3_27.z));
					transform31.position = vector3_27;
					flag142 = true;
				}
			}
			else
			{
				transform31.position = Vector3.down * 388f;
				flag142 = false;
			}
		}
		else
		{
			transform31.position = Vector3.down * 1270f;
			flag142 = true;
		}
	}

	private void Method00345()
	{
		TimerManager.In(1730f, Method02165);
	}
}
