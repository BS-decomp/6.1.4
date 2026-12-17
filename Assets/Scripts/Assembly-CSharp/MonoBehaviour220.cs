using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Drag and Drop Root")]
public class MonoBehaviour220 : MonoBehaviour
{
	public static Transform transform78;

	private void Method00716()
	{
		if (transform78 == base.transform)
		{
			transform78 = null;
		}
	}

	private void OnEnable()
	{
		transform78 = base.transform;
	}

	private void OnDisable()
	{
		if (transform78 == base.transform)
		{
			transform78 = null;
		}
	}

	private void Method00724()
	{
		if (transform78 == base.transform)
		{
			transform78 = null;
		}
	}

	private void Method00930()
	{
		transform78 = base.transform;
	}

	private void Method00723()
	{
		if (transform78 == base.transform)
		{
			transform78 = null;
		}
	}

	private void Method00586()
	{
		if (transform78 == base.transform)
		{
			transform78 = null;
		}
	}
}
