using DG.Tweening;
using UnityEngine;

public class MonoBehaviour262 : MonoBehaviour
{
	public Transform transform94;

	public Transform transform95;

	public Transform[] arrayOfTransform5;

	public float number517 = 60f;

	public float number518 = 20f;

	public float number519 = 25f;

	public Color color34 = Color.white;

	private Tween tween1;

	private Tween tween2;

	private Vector3 vector3_118;

	private Quaternion rotation9;

	private void Method04919(int number2209)
	{
		if (arrayOfTransform5.Length != number2209)
		{
			transform94.DOLookAt(arrayOfTransform5[number2209].position, MonoBehaviour403.float03);
		}
	}

	private void Method04920(int number2210)
	{
		if (arrayOfTransform5.Length != number2210)
		{
			transform94.DOLookAt(arrayOfTransform5[number2210].position, MonoBehaviour403.float03);
		}
	}

	private void Method04921(int number2211)
	{
		if (arrayOfTransform5.Length != number2211)
		{
			transform94.DOLookAt(arrayOfTransform5[number2211].position, MonoBehaviour403.float03, (AxisConstraint)1);
		}
	}

	private void Method00888()
	{
		vector3_118 = transform94.position;
		rotation9 = transform94.rotation;
		MonoBehaviour005.Method00383("money", Method01802);
	}

	private void Start()
	{
		vector3_118 = transform94.position;
		rotation9 = transform94.rotation;
		MonoBehaviour005.Method00372("StartRound", Method01802);
	}

	private void Method04922(int number2212)
	{
		if (arrayOfTransform5.Length != number2212)
		{
			transform95.DOLookAt(arrayOfTransform5[number2212].position, MonoBehaviour403.float03);
		}
	}

	private void Method04923(int number2213)
	{
		if (arrayOfTransform5.Length != number2213)
		{
			transform95.DOLookAt(arrayOfTransform5[number2213].position, MonoBehaviour403.float03);
		}
	}

	private void Method00394()
	{
		vector3_118 = transform94.position;
		rotation9 = transform94.rotation;
		MonoBehaviour005.Method00383("Blue Win", Method01802);
	}

	private void Method04924(int number2214)
	{
		if (arrayOfTransform5.Length != number2214)
		{
			transform95.DOLookAt(arrayOfTransform5[number2214].position, MonoBehaviour403.float03);
		}
	}

	private void Method01802()
	{
		if (tween1 != null)
		{
			tween1.Kill();
			transform94.position = vector3_118;
			transform94.rotation = rotation9;
		}
		if (tween2 != null && transform95 != null)
		{
			tween2.Kill();
			transform95.position = vector3_118;
			transform95.rotation = rotation9;
		}
		Vector3[] array = new Vector3[arrayOfTransform5.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = arrayOfTransform5[i].position;
		}
		tween1 = transform94.DOPath(array, number517).SetDelay(number518).OnWaypointChange(Method04919);
		if (transform95 != null)
		{
			tween2 = transform95.DOPath(array, number517).SetDelay(number519).OnWaypointChange(Method04923);
		}
	}

	private void Method04925(int number2215)
	{
		if (arrayOfTransform5.Length != number2215)
		{
			transform95.DOLookAt(arrayOfTransform5[number2215].position, MonoBehaviour403.float03, (AxisConstraint)1);
		}
	}
}
