using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Drag Camera")]
public class MonoBehaviour018 : MonoBehaviour
{
	public MonoBehaviour136 monoBehaviour136_1;

	private void Method00668(float number1150)
	{
		if (base.enabled && Class147.Method01027(base.gameObject) && monoBehaviour136_1 != null && monoBehaviour136_1.enabled)
		{
			monoBehaviour136_1.Method02455(number1150);
		}
	}

	private void Awake()
	{
		if (monoBehaviour136_1 == null)
		{
			monoBehaviour136_1 = Class147.Method03080<MonoBehaviour136>(base.gameObject);
		}
	}

	private void Method00669(float number1151)
	{
		if (base.enabled && Class147.Method01027(base.gameObject) && monoBehaviour136_1 != null && monoBehaviour136_1.enabled)
		{
			monoBehaviour136_1.Method02455(number1151);
		}
	}

	private void Method00670(Vector2 vector2_88)
	{
		if (base.enabled && Class147.Method01027(base.gameObject) && monoBehaviour136_1 != null && monoBehaviour136_1.enabled)
		{
			monoBehaviour136_1.Method02448(vector2_88);
		}
	}

	private void Method00671(bool flag678)
	{
		if (base.enabled && Class147.Method01027(base.gameObject) && monoBehaviour136_1 != null && monoBehaviour136_1.enabled)
		{
			monoBehaviour136_1.Method02468(flag678);
		}
	}

	private void Method00672(Vector2 vector2_89)
	{
		if (base.enabled && Class147.Method01027(base.gameObject) && monoBehaviour136_1 != null && monoBehaviour136_1.enabled)
		{
			monoBehaviour136_1.Method02448(vector2_89);
		}
	}

	private void Method00673(bool flag679)
	{
		if (base.enabled && Class147.Method01027(base.gameObject) && monoBehaviour136_1 != null && monoBehaviour136_1.enabled)
		{
			monoBehaviour136_1.Method02468(flag679);
		}
	}

	private void Method00674(Vector2 vector2_90)
	{
		if (base.enabled && Class147.Method01027(base.gameObject) && monoBehaviour136_1 != null && monoBehaviour136_1.enabled)
		{
			monoBehaviour136_1.Method02448(vector2_90);
		}
	}

	private void Method00675(bool flag680)
	{
		if (base.enabled && Class147.Method01027(base.gameObject) && monoBehaviour136_1 != null && monoBehaviour136_1.enabled)
		{
			monoBehaviour136_1.Method02468(flag680);
		}
	}

	private void Method00646()
	{
		if (monoBehaviour136_1 == null)
		{
			monoBehaviour136_1 = Class147.Method03080<MonoBehaviour136>(base.gameObject);
		}
	}
}
