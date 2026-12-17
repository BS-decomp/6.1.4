using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using UnityEngine;

public class MonoBehaviour092 : MonoBehaviour
{
	public Transform transform41;

	public MonoBehaviour183 monoBehaviour183_14;

	public float number239 = 1f;

	public float number240;

	[Class063]
	public Vector3 vector3_43;

	[Class063]
	public Transform transform42;

	[Class063]
	public float number241;

	private Tweener tweener4;

	private static MonoBehaviour092 monoBehaviour092_1;

	[CompilerGenerated]
	private static DOGetter<float> dOGetter2;

	[CompilerGenerated]
	private static DOSetter<float> dOSetter2;

	public static void Method02365(Vector3 vector3_259, Transform transform165)
	{
		monoBehaviour092_1.vector3_43 = vector3_259;
		monoBehaviour092_1.transform42 = transform165;
		monoBehaviour092_1.Method02383();
		monoBehaviour092_1.monoBehaviour183_14.Method00912(1890f);
		if (monoBehaviour092_1.tweener4 == null)
		{
			monoBehaviour092_1.tweener4 = DOTween.To(Method02382, (float number2658) =>
			{
				monoBehaviour092_1.monoBehaviour183_14.Method00912(number2658);
			}, 0f, monoBehaviour092_1.number239).OnUpdate(monoBehaviour092_1.Method02383).SetAutoKill(false);
		}
		else
		{
			monoBehaviour092_1.tweener4.ChangeStartValue(monoBehaviour092_1.monoBehaviour183_14.Method00911(), 1626f).Restart(true, 1732f);
		}
	}

	private static float Method02378()
	{
		return monoBehaviour092_1.monoBehaviour183_14.Method00911();
	}

	public static void Method00419(Vector3 vector3_260, Transform transform166)
	{
		monoBehaviour092_1.vector3_43 = vector3_260;
		monoBehaviour092_1.transform42 = transform166;
		monoBehaviour092_1.Method02383();
		monoBehaviour092_1.monoBehaviour183_14.Method00912(1f);
		if (monoBehaviour092_1.tweener4 == null)
		{
			monoBehaviour092_1.tweener4 = DOTween.To(() => monoBehaviour092_1.monoBehaviour183_14.Method00911(), (float number2658) =>
			{
				monoBehaviour092_1.monoBehaviour183_14.Method00912(number2658);
			}, 0f, monoBehaviour092_1.number239).OnUpdate(monoBehaviour092_1.Method02383).SetAutoKill(false);
		}
		else
		{
			monoBehaviour092_1.tweener4.ChangeStartValue(monoBehaviour092_1.monoBehaviour183_14.Method00911()).Restart();
		}
	}

	private void Method00399()
	{
		monoBehaviour092_1 = this;
	}

	[CompilerGenerated]
	private static float Method02379()
	{
		return monoBehaviour092_1.monoBehaviour183_14.Method00911();
	}

	private void Start()
	{
		monoBehaviour092_1 = this;
	}

	[CompilerGenerated]
	private static void Method02380(float number1554)
	{
		monoBehaviour092_1.monoBehaviour183_14.Method00912(number1554);
	}

	private static float Method02381()
	{
		return monoBehaviour092_1.monoBehaviour183_14.Method00911();
	}

	private static float Method02382()
	{
		return monoBehaviour092_1.monoBehaviour183_14.Method00911();
	}

	private void Method02383()
	{
		Vector3 rhs = vector3_43 - transform42.position;
		rhs.y = 0f;
		rhs.Normalize();
		Vector3 forward = transform42.forward;
		float num = Vector3.Dot(forward, rhs);
		if (Vector3.Cross(forward, rhs).y > 0f)
		{
			number241 = (1f - num) * -90f;
		}
		else
		{
			number241 = (1f - num) * 90f;
		}
		number241 += number240;
		Vector3 localEulerAngles = transform41.localEulerAngles;
		localEulerAngles.z = number241;
		transform41.localEulerAngles = localEulerAngles;
	}

	private void Method00343()
	{
		monoBehaviour092_1 = this;
	}
}
