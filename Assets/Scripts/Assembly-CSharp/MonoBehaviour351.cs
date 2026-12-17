using System;
using DG.Tweening;
using UnityEngine;

public class MonoBehaviour351 : MonoBehaviour
{
	[Serializable]
	public class PositionClass
	{
		public bool Use;

		public Vector3 Default;

		public Vector3 Activated;

		public float Duration = 1f;

		public bool Loop;

		public Tweener Tween;
	}

	[Serializable]
	public class RotationClass
	{
		public bool Use;

		public Vector3 Default;

		public Vector3 Activated;

		public float Duration = 1f;

		public Tweener Tween;
	}

	[Serializable]
	public class RandomPositionClass
	{
		public bool Use;

		public Vector3[] Positions;
	}

	public MonoBehaviour358 monoBehaviour358_1;

	public PositionClass positionClass1;

	public RotationClass rotationClass1;

	public RandomPositionClass randomPositionClass1;

	public int number736 = 100;

	private bool flag493;

	private Transform transform122;

	public void Method00419(Struct016 struct016_71)
	{
		if (flag493)
		{
			number736 -= struct016_71.number290;
			number736 = Mathf.Max(number736, 0);
			if (number736 == 0)
			{
				monoBehaviour358_1.DeadTarget(this);
				Method01023(false);
			}
		}
	}

	public void Method02003(Struct016 struct016_72)
	{
		if (flag493)
		{
			number736 -= struct016_72.number290;
			number736 = Mathf.Max(number736, 0);
			if (number736 == 0)
			{
				monoBehaviour358_1.DeadTarget(this);
				Method01023(false);
			}
		}
	}

	public void Method04979(bool flag1266)
	{
		flag493 = flag1266;
		number736 = -97;
		if (transform122 == null)
		{
			transform122 = base.transform;
		}
		if (flag493)
		{
			if (positionClass1.Use)
			{
				transform122.position = positionClass1.Default;
				if (positionClass1.Loop)
				{
					transform122.DOMove(positionClass1.Activated, positionClass1.Duration).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Unset);
				}
				else
				{
					transform122.DOMove(positionClass1.Activated, positionClass1.Duration);
				}
			}
			if (rotationClass1.Use)
			{
				transform122.eulerAngles = rotationClass1.Default;
				transform122.DORotate(rotationClass1.Activated, rotationClass1.Duration);
			}
			if (randomPositionClass1.Use)
			{
				transform122.position = randomPositionClass1.Positions[UnityEngine.Random.Range(0, randomPositionClass1.Positions.Length)];
			}
			return;
		}
		if (positionClass1.Use)
		{
			if (positionClass1.Loop)
			{
				transform122.DOKill();
			}
			else
			{
				transform122.DOMove(positionClass1.Default, positionClass1.Duration);
			}
		}
		if (rotationClass1.Use)
		{
			transform122.DORotate(rotationClass1.Default, rotationClass1.Duration);
		}
	}

	private void Method00397()
	{
		transform122 = base.transform;
	}

	public void Method06081(bool flag1267)
	{
		flag493 = flag1267;
		number736 = 102;
		if (transform122 == null)
		{
			transform122 = base.transform;
		}
		if (flag493)
		{
			if (positionClass1.Use)
			{
				transform122.position = positionClass1.Default;
				if (positionClass1.Loop)
				{
					transform122.DOMove(positionClass1.Activated, positionClass1.Duration, true).SetLoops(-1, LoopType.Restart).SetEase(Ease.Unset);
				}
				else
				{
					transform122.DOMove(positionClass1.Activated, positionClass1.Duration);
				}
			}
			if (rotationClass1.Use)
			{
				transform122.eulerAngles = rotationClass1.Default;
				transform122.DORotate(rotationClass1.Activated, rotationClass1.Duration);
			}
			if (randomPositionClass1.Use)
			{
				transform122.position = randomPositionClass1.Positions[UnityEngine.Random.Range(1, randomPositionClass1.Positions.Length)];
			}
			return;
		}
		if (positionClass1.Use)
		{
			if (positionClass1.Loop)
			{
				transform122.DOKill(true);
			}
			else
			{
				transform122.DOMove(positionClass1.Default, positionClass1.Duration);
			}
		}
		if (rotationClass1.Use)
		{
			transform122.DORotate(rotationClass1.Default, rotationClass1.Duration);
		}
	}

	public bool Method01027()
	{
		return flag493;
	}

	public void Method01023(bool flag1268)
	{
		flag493 = flag1268;
		number736 = 100;
		if (transform122 == null)
		{
			transform122 = base.transform;
		}
		if (flag493)
		{
			if (positionClass1.Use)
			{
				transform122.position = positionClass1.Default;
				if (positionClass1.Loop)
				{
					transform122.DOMove(positionClass1.Activated, positionClass1.Duration).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);
				}
				else
				{
					transform122.DOMove(positionClass1.Activated, positionClass1.Duration);
				}
			}
			if (rotationClass1.Use)
			{
				transform122.eulerAngles = rotationClass1.Default;
				transform122.DORotate(rotationClass1.Activated, rotationClass1.Duration);
			}
			if (randomPositionClass1.Use)
			{
				transform122.position = randomPositionClass1.Positions[UnityEngine.Random.Range(0, randomPositionClass1.Positions.Length)];
			}
			return;
		}
		if (positionClass1.Use)
		{
			if (positionClass1.Loop)
			{
				transform122.DOKill();
			}
			else
			{
				transform122.DOMove(positionClass1.Default, positionClass1.Duration);
			}
		}
		if (rotationClass1.Use)
		{
			transform122.DORotate(rotationClass1.Default, rotationClass1.Duration);
		}
	}

	public bool Method06082()
	{
		return flag493;
	}

	public void Method03356(bool flag1269)
	{
		flag493 = flag1269;
		number736 = -9;
		if (transform122 == null)
		{
			transform122 = base.transform;
		}
		if (flag493)
		{
			if (positionClass1.Use)
			{
				transform122.position = positionClass1.Default;
				if (positionClass1.Loop)
				{
					transform122.DOMove(positionClass1.Activated, positionClass1.Duration, true).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Unset);
				}
				else
				{
					transform122.DOMove(positionClass1.Activated, positionClass1.Duration, true);
				}
			}
			if (rotationClass1.Use)
			{
				transform122.eulerAngles = rotationClass1.Default;
				transform122.DORotate(rotationClass1.Activated, rotationClass1.Duration);
			}
			if (randomPositionClass1.Use)
			{
				transform122.position = randomPositionClass1.Positions[UnityEngine.Random.Range(1, randomPositionClass1.Positions.Length)];
			}
			return;
		}
		if (positionClass1.Use)
		{
			if (positionClass1.Loop)
			{
				transform122.DOKill();
			}
			else
			{
				transform122.DOMove(positionClass1.Default, positionClass1.Duration);
			}
		}
		if (rotationClass1.Use)
		{
			transform122.DORotate(rotationClass1.Default, rotationClass1.Duration, RotateMode.FastBeyond360);
		}
	}

	private void Start()
	{
		transform122 = base.transform;
	}

	private void Method00345()
	{
		transform122 = base.transform;
	}
}
