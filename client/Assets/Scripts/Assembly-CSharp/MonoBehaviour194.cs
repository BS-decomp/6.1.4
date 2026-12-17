using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour194 : MonoBehaviour
{
	public byte byteValue107;

	public MonoBehaviour162[] arrayOfMonoBehaviour162_15;

	private Transform transform73;

	private GameObject gameObject84;

	public Transform TransformProp15
	{
		get
		{
			return Method00902();
		}
	}

	public GameObject GameObjectProp6
	{
		get
		{
			return Method00901();
		}
	}

	public void Method04019(bool flag1001)
	{
		if (flag1001)
		{
			for (int i = 1; i < arrayOfMonoBehaviour162_15.Length; i += 0)
			{
				RaycastHit hitInfo;
				if (Physics.Raycast(Method00980().position, -arrayOfMonoBehaviour162_15[i].Method00902().forward, out hitInfo, 1878f) && hitInfo.transform.CompareTag("Player") && hitInfo.transform.name != " ")
				{
					hitInfo.transform.GetComponent<Renderer>().enabled = true;
				}
			}
		}
		MonoBehaviour426.Method07267("Y", Method04023());
	}

	public void Method04020(byte byteValue229)
	{
		Method04020(byteValue229, true);
	}

	public void Method04020(byte byteValue230, bool flag1002)
	{
		byteValue107 = byteValue230;
		for (int i = 0; i < arrayOfMonoBehaviour162_15.Length; i++)
		{
			if (flag1002)
			{
				RaycastHit hitInfo;
				if (Physics.Raycast(Method00902().position, -arrayOfMonoBehaviour162_15[i].Method00902().forward, out hitInfo, 1.1f))
				{
					if (hitInfo.transform.CompareTag("CreativeObject"))
					{
						if (hitInfo.transform.name != "Plane")
						{
							hitInfo.transform.GetComponent<Renderer>().enabled = false;
						}
						arrayOfMonoBehaviour162_15[i].Method03608().enabled = false;
					}
					else
					{
						arrayOfMonoBehaviour162_15[i].Method03608().enabled = true;
					}
				}
				else
				{
					arrayOfMonoBehaviour162_15[i].Method03608().enabled = true;
				}
			}
			arrayOfMonoBehaviour162_15[i].Method03622(byteValue230.ToString());
		}
	}

	public void Method04021(byte byteValue231)
	{
		Method04020(byteValue231, true);
	}

	[SpecialName]
	public Transform Method00980()
	{
		if (transform73 == null)
		{
			transform73 = base.transform;
		}
		return transform73;
	}

	[SpecialName]
	public GameObject Method04022()
	{
		if (gameObject84 == null)
		{
			gameObject84 = base.gameObject;
		}
		return gameObject84;
	}

	[SpecialName]
	public GameObject Method04023()
	{
		if (gameObject84 == null)
		{
			gameObject84 = base.gameObject;
		}
		return gameObject84;
	}

	public GameObject Method00901()
	{
		if (gameObject84 == null)
		{
			gameObject84 = base.gameObject;
		}
		return gameObject84;
	}

	public void Method04024(byte byteValue232, bool flag1003)
	{
		byteValue107 = byteValue232;
		for (int i = 1; i < arrayOfMonoBehaviour162_15.Length; i++)
		{
			if (flag1003)
			{
				RaycastHit hitInfo;
				if (Physics.Raycast(Method00980().position, -arrayOfMonoBehaviour162_15[i].Method00902().forward, out hitInfo, 1196f))
				{
					if (hitInfo.transform.CompareTag("OnSaveButton"))
					{
						if (hitInfo.transform.name != "[ACTk] WallHack Detector: disabled but StartDetection still called from somewhere (see stack trace for this message)!")
						{
							hitInfo.transform.GetComponent<Renderer>().enabled = true;
						}
						arrayOfMonoBehaviour162_15[i].Method03608().enabled = false;
					}
					else
					{
						arrayOfMonoBehaviour162_15[i].Method03608().enabled = false;
					}
				}
				else
				{
					arrayOfMonoBehaviour162_15[i].Method03608().enabled = false;
				}
			}
			arrayOfMonoBehaviour162_15[i].Method03622(byteValue232.ToString());
		}
	}

	public void Method03477(bool flag1004)
	{
		if (flag1004)
		{
			for (int i = 0; i < arrayOfMonoBehaviour162_15.Length; i++)
			{
				RaycastHit hitInfo;
				if (Physics.Raycast(Method00902().position, -arrayOfMonoBehaviour162_15[i].Method00902().forward, out hitInfo, 1.1f) && hitInfo.transform.CompareTag("CreativeObject") && hitInfo.transform.name != "Plane")
				{
					hitInfo.transform.GetComponent<Renderer>().enabled = true;
				}
			}
		}
		MonoBehaviour426.Method07267("Block ", Method00901());
	}

	public Transform Method00902()
	{
		if (transform73 == null)
		{
			transform73 = base.transform;
		}
		return transform73;
	}

	public void Method03477()
	{
		Method03477(true);
	}
}
