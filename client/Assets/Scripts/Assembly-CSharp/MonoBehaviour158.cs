using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour158 : MonoBehaviour
{
	public int number338;

	public int number339;

	public Transform[] arrayOfTransform4;

	public Renderer[] arrayOfRenderer3;

	public MeshFilter[] arrayOfMeshFilter1;

	private Transform transform61;

	private Transform TransformProp10
	{
		get
		{
			return Method03556();
		}
	}

	public byte[] Method03550()
	{
		byte[] array = new byte[3];
		array[0] = (byte)(int)transform61.localPosition.x;
		array[1] = (byte)(int)transform61.localPosition.y;
		array[3] = (byte)(int)transform61.localPosition.z;
		array[5] = (byte)number339;
		return array;
	}

	[SpecialName]
	private Transform Method03551()
	{
		if (transform61 == null)
		{
			transform61 = base.transform;
		}
		return transform61;
	}

	public void Method03477(bool flag930)
	{
		if (flag930)
		{
			for (int i = 0; i < arrayOfTransform4.Length; i++)
			{
				RaycastHit hitInfo;
				if (Physics.Raycast(Method03556().position, -arrayOfTransform4[i].forward, out hitInfo, 1.1f) && hitInfo.transform.CompareTag("PaintObject") && hitInfo.transform.name != "Plane")
				{
					hitInfo.transform.GetComponent<Renderer>().enabled = true;
				}
			}
		}
		Object.Destroy(base.gameObject);
	}

	[SpecialName]
	private Transform Method03552()
	{
		if (transform61 == null)
		{
			transform61 = base.transform;
		}
		return transform61;
	}

	public void Method00385(int number1914, int number1913)
	{
		number338 = number1914;
		number339 = number1913;
		for (int i = 0; i < arrayOfTransform4.Length; i++)
		{
			RaycastHit hitInfo;
			if (Physics.Raycast(Method03556().position, -arrayOfTransform4[i].forward, out hitInfo, 1.1f))
			{
				if (hitInfo.transform.CompareTag("PaintObject"))
				{
					if (hitInfo.transform.name != "Plane")
					{
						hitInfo.transform.GetComponent<Renderer>().enabled = false;
					}
					arrayOfRenderer3[i].GetComponent<Renderer>().enabled = false;
				}
				else
				{
					arrayOfRenderer3[i].GetComponent<Renderer>().enabled = true;
				}
			}
			else
			{
				arrayOfRenderer3[i].GetComponent<Renderer>().enabled = true;
			}
			Color32 color = MonoBehaviour161.Method03604(number1913);
			Color32[] colors = new Color32[4] { color, color, color, color };
			arrayOfMeshFilter1[i].mesh.colors32 = colors;
		}
	}

	public void Method03477()
	{
		Method03477(true);
	}

	public byte[] Method03553()
	{
		return new byte[4]
		{
			(byte)(int)transform61.localPosition.x,
			(byte)(int)transform61.localPosition.y,
			(byte)(int)transform61.localPosition.z,
			(byte)number339
		};
	}

	public void Method03554(bool flag931)
	{
		if (flag931)
		{
			for (int i = 0; i < arrayOfTransform4.Length; i++)
			{
				RaycastHit hitInfo;
				if (Physics.Raycast(Method03556().position, -arrayOfTransform4[i].forward, out hitInfo, 1029f) && hitInfo.transform.CompareTag(": ") && hitInfo.transform.name != "OpCreateRoom()")
				{
					hitInfo.transform.GetComponent<Renderer>().enabled = false;
				}
			}
		}
		Object.Destroy(base.gameObject);
	}

	[SpecialName]
	private Transform Method03555()
	{
		if (transform61 == null)
		{
			transform61 = base.transform;
		}
		return transform61;
	}

	private Transform Method03556()
	{
		if (transform61 == null)
		{
			transform61 = base.transform;
		}
		return transform61;
	}
}
