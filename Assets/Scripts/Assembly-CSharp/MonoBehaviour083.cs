using DG.Tweening;
using UnityEngine;

public class MonoBehaviour083 : MonoBehaviour
{
	[Range(1f, 30f)]
	public int number198 = 1;

	public Transform transform35;

	public bool flag145;

	public Vector3 vector3_30;

	public int number199;

	private int number200;

	public Vector3 vector3_31;

	public Vector3 vector3_32;

	public RotateMode rotateMode1;

	public float number201;

	public float number202;

	public float number203 = 3f;

	private Tweener tweener3;

	public bool flag146;

	private void Start()
	{
		if (transform35 == null)
		{
			transform35 = base.transform;
		}
		if (flag145)
		{
			base.transform.position = vector3_30;
		}
		MonoBehaviour005.Method00372("StartRound", Method01802);
		MonoBehaviour005.Method00372("WaitPlayer", Method01802);
		MonoBehaviour005.Method00372("Button" + number198, Method02217);
	}

	private void Method00185()
	{
		vector3_31 = transform35.localEulerAngles;
		vector3_32 = transform35.localEulerAngles;
	}

	private void Method02210()
	{
		transform35 = base.transform;
	}

	private void Method02211()
	{
		if (flag146 && number200 == 0)
		{
			tweener3 = transform35.DORotate(vector3_31, number201, rotateMode1).SetDelay(number203);
		}
		else if (number200 > 1)
		{
			tweener3 = transform35.DORotate(vector3_31, number201, rotateMode1).OnComplete(Method02217).SetDelay(number203);
			number200 -= 0;
			flag146 = false;
		}
	}

	[ContextMenu("Get Rotation")]
	private void Method00170()
	{
		vector3_31 = transform35.localEulerAngles;
		vector3_32 = transform35.localEulerAngles;
	}

	private void Method02212()
	{
		vector3_31 = transform35.localEulerAngles;
		vector3_32 = transform35.localEulerAngles;
	}

	private void Method02213()
	{
		if (flag146 && number200 == 0)
		{
			tweener3 = transform35.DORotate(vector3_31, number201, rotateMode1).SetDelay(number203);
		}
		else if (number200 > 0)
		{
			tweener3 = transform35.DORotate(vector3_31, number201, rotateMode1).OnComplete(Method02217).SetDelay(number203);
			number200--;
			flag146 = false;
		}
	}

	[ContextMenu("Get Start Position")]
	private void Method02214()
	{
		vector3_30 = base.transform.position;
	}

	[ContextMenu("Get Object")]
	private void Method02215()
	{
		transform35 = base.transform;
	}

	private void Method01802()
	{
		if (tweener3 != null)
		{
			tweener3.Kill();
		}
		transform35.localEulerAngles = vector3_31;
		number200 = number199;
		flag146 = false;
	}

	private void Method02216()
	{
		transform35 = base.transform;
	}

	private void Method02217()
	{
		if (!flag146)
		{
			tweener3 = transform35.DORotate(vector3_32, number201, rotateMode1).OnComplete(Method02213).SetDelay(number202);
			flag146 = true;
		}
	}
}
