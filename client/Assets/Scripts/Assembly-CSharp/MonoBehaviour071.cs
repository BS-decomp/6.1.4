using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour071 : MonoBehaviour
{
	public Enum001 enum001_1;

	public MonoBehaviour008 monoBehaviour008_2;

	private Transform transform29;

	public Transform TransformProp4
	{
		get
		{
			return Method00902();
		}
	}

	public Transform Method00902()
	{
		if (transform29 == null)
		{
			transform29 = base.transform;
		}
		return transform29;
	}

	public void Method02001(Struct016 struct016_10)
	{
		if (enum001_1 == Enum001.Face)
		{
			struct016_10.flag197 = false;
		}
		struct016_10.number290 = MonoBehaviour096.Method02514(enum001_1, struct016_10.number291);
		monoBehaviour008_2.Method00419(struct016_10);
	}

	[SpecialName]
	public Transform Method00980()
	{
		if (transform29 == null)
		{
			transform29 = base.transform;
		}
		return transform29;
	}

	[SpecialName]
	public Transform Method02002()
	{
		if (transform29 == null)
		{
			transform29 = base.transform;
		}
		return transform29;
	}

	public void Method02003(Struct016 struct016_11)
	{
		if (enum001_1 == Enum001.Face)
		{
			struct016_11.flag197 = false;
		}
		struct016_11.number290 = MonoBehaviour096.Method02514(enum001_1, struct016_11.number291);
		monoBehaviour008_2.Method00419(struct016_11);
	}

	public void Method00419(Struct016 struct016_12)
	{
		if (enum001_1 == Enum001.Face)
		{
			struct016_12.flag197 = true;
		}
		struct016_12.number290 = MonoBehaviour096.Method02514(enum001_1, struct016_12.number291);
		monoBehaviour008_2.Method00419(struct016_12);
	}

	[SpecialName]
	public Transform Method02004()
	{
		if (transform29 == null)
		{
			transform29 = base.transform;
		}
		return transform29;
	}
}
