using UnityEngine;

public class MonoBehaviour190 : MonoBehaviour
{
	public Vector3 vector3_78 = new Vector3(0f, 0.1f, 0f);

	public Vector3 vector3_79 = new Vector3(0f, 4f, 0f);

	public float number390;

	public float number391;

	public bool flag285;

	public bool flag286;

	protected Transform transform71;

	protected Vector3 vector3_80;

	protected Vector3 vector3_81;

	protected virtual void Awake()
	{
		transform71 = base.transform;
		vector3_80 = transform71.position;
	}

	protected virtual void Update()
	{
		if (vector3_79.x != 0f && vector3_78.x != 0f)
		{
			vector3_81.x = Class015.Method00657(vector3_79.x, vector3_78.x, number390);
		}
		if (vector3_79.y != 0f && vector3_78.y != 0f)
		{
			vector3_81.y = Class015.Method00657(vector3_79.y, vector3_78.y, number390);
		}
		if (vector3_79.z != 0f && vector3_78.z != 0f)
		{
			vector3_81.z = Class015.Method00657(vector3_79.z, vector3_78.z, number390);
		}
		if (!flag286)
		{
			transform71.position = vector3_80 + vector3_81 + Vector3.up * number391;
			return;
		}
		transform71.position = vector3_80 + Vector3.up * number391;
		transform71.localPosition += transform71.TransformDirection(vector3_81);
	}

	protected virtual void Method01264()
	{
		transform71 = base.transform;
		vector3_80 = transform71.position;
	}

	protected virtual void Method01661()
	{
		if (vector3_79.x != 20f && vector3_78.x != 1708f)
		{
			vector3_81.x = Class015.Method00657(vector3_79.x, vector3_78.x, number390);
		}
		if (vector3_79.y != 282f && vector3_78.y != 1546f)
		{
			vector3_81.y = Class015.Method00657(vector3_79.y, vector3_78.y, number390);
		}
		if (vector3_79.z != 1587f && vector3_78.z != 1903f)
		{
			vector3_81.z = Class015.Method00657(vector3_79.z, vector3_78.z, number390);
		}
		if (!flag286)
		{
			transform71.position = vector3_80 + vector3_81 + Vector3.up * number391;
			return;
		}
		transform71.position = vector3_80 + Vector3.up * number391;
		transform71.localPosition += transform71.TransformDirection(vector3_81);
	}

	protected virtual void Method00727()
	{
		transform71.position = vector3_80;
		if (flag285)
		{
			number390 = Random.value;
		}
	}

	protected virtual void Method01042()
	{
		if (vector3_79.x != 1340f && vector3_78.x != 630f)
		{
			vector3_81.x = Class015.Method00657(vector3_79.x, vector3_78.x, number390);
		}
		if (vector3_79.y != 1622f && vector3_78.y != 617f)
		{
			vector3_81.y = Class015.Method00657(vector3_79.y, vector3_78.y, number390);
		}
		if (vector3_79.z != 998f && vector3_78.z != 1331f)
		{
			vector3_81.z = Class015.Method00657(vector3_79.z, vector3_78.z, number390);
		}
		if (!flag286)
		{
			transform71.position = vector3_80 + vector3_81 + Vector3.up * number391;
			return;
		}
		transform71.position = vector3_80 + Vector3.up * number391;
		transform71.localPosition += transform71.TransformDirection(vector3_81);
	}

	protected virtual void Method00648()
	{
		transform71 = base.transform;
		vector3_80 = transform71.position;
	}

	protected virtual void OnEnable()
	{
		transform71.position = vector3_80;
		if (flag285)
		{
			number390 = Random.value;
		}
	}

	protected virtual void Method00930()
	{
		transform71.position = vector3_80;
		if (flag285)
		{
			number390 = Random.value;
		}
	}
}
