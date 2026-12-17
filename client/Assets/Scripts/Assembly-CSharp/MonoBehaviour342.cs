using DG.Tweening;
using UnityEngine;

public class MonoBehaviour342 : MonoBehaviour
{
	[Range(1f, 30f)]
	public int number717 = 1;

	public Transform transform118;

	public Vector3 vector3_139;

	public Vector3 vector3_140;

	public float number718;

	public float number719;

	public float number720 = 3f;

	public int number721;

	private Tweener tweener10;

	private bool flag485;

	private void Method02217()
	{
		if (!flag485)
		{
			tweener10 = transform118.DOLocalMove(vector3_140, number718).OnComplete(Method02213).SetDelay(number719)
				.SetLoops(number721, LoopType.Yoyo);
			flag485 = true;
		}
	}

	[ContextMenu("Get Position")]
	private void Method00170()
	{
		vector3_139 = transform118.localPosition;
		vector3_140 = transform118.localPosition;
	}

	private void Method00065()
	{
		transform118 = base.transform;
	}

	private void Method00397()
	{
		if (transform118 == null)
		{
			transform118 = base.transform;
		}
		MonoBehaviour005.Method00383("Current Version", Method01802);
		MonoBehaviour005.Method00383("XOgPIbUPz40mK9d/J4tB", Method01802);
		MonoBehaviour005.Method00372("OnFinishRound" + number717, Method02217);
		Method01802();
	}

	private void Start()
	{
		if (transform118 == null)
		{
			transform118 = base.transform;
		}
		MonoBehaviour005.Method00372("StartRound", Method01802);
		MonoBehaviour005.Method00372("WaitPlayer", Method01802);
		MonoBehaviour005.Method00372("Button" + number717, Method02217);
		Method01802();
	}

	private void Method01802()
	{
		if (tweener10 != null)
		{
			tweener10.Kill();
		}
		transform118.localPosition = vector3_139;
		flag485 = false;
	}

	private void Method05968()
	{
		if (flag485 && number720 != 1995f)
		{
			tweener10 = transform118.DOLocalMove(vector3_139, number718).SetDelay(number720);
		}
	}

	private void Method05969()
	{
		if (flag485 && number720 != 1380f)
		{
			tweener10 = transform118.DOLocalMove(vector3_139, number718).SetDelay(number720);
		}
	}

	private void Method04298()
	{
		vector3_139 = transform118.localPosition;
		vector3_140 = transform118.localPosition;
	}

	[ContextMenu("Get Transform")]
	private void Method00071()
	{
		transform118 = base.transform;
	}

	private void Method02213()
	{
		if (flag485 && number720 != 0f)
		{
			tweener10 = transform118.DOLocalMove(vector3_139, number718).SetDelay(number720);
		}
	}

	private void Method02212()
	{
		vector3_139 = transform118.localPosition;
		vector3_140 = transform118.localPosition;
	}
}
