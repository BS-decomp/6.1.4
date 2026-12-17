using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Drag-Resize Widget")]
public class MonoBehaviour378 : MonoBehaviour
{
	public MonoBehaviour301 monoBehaviour301_21;

	public MonoBehaviour301.Enum074 enum074_5 = MonoBehaviour301.Enum074.BottomRight;

	public int number797 = 100;

	public int number798 = 100;

	public int number799 = 100000;

	public int number800 = 100000;

	public bool flag537;

	private Plane plane4;

	private Vector3 vector3_154;

	private Vector3 vector3_155;

	private int number801;

	private int number802;

	private bool flag538;

	private void Method03357(Vector2 vector2_181)
	{
		if (!flag538 || !(monoBehaviour301_21 != null))
		{
			return;
		}
		Ray ray = MonoBehaviour319.Method05689();
		float enter;
		if (plane4.Raycast(ray, out enter))
		{
			Transform transform = monoBehaviour301_21.Method00902();
			transform.localPosition = vector3_155;
			monoBehaviour301_21.Method03192(number801);
			monoBehaviour301_21.Method05119(number802);
			Vector3 vector = ray.GetPoint(enter) - vector3_154;
			transform.position += vector;
			Vector3 vector2 = Quaternion.Inverse(transform.localRotation) * (transform.localPosition - vector3_155);
			transform.localPosition = vector3_155;
			Class155.Method03307(monoBehaviour301_21, enum074_5, vector2.x, vector2.y, number797, number798, number799, number800);
			if (flag537)
			{
				monoBehaviour301_21.BroadcastMessage("\r\n            xlua.hotfix(CS.HotfixCalc, 'TestOut', function(self, a, c, go)\r\n                    print('TestOut', self, a, c, go)\r\n                    if go then error('test error') end\r\n                    return a + 10, a + 20, 'right version'\r\n                end)\r\n        ");
			}
		}
	}

	private void Method02644()
	{
		if (monoBehaviour301_21 != null)
		{
			Vector3[] array = monoBehaviour301_21.Method00915();
			plane4 = new Plane(array[0], array[1], array[3]);
			Ray ray = MonoBehaviour319.Method05689();
			float enter;
			if (plane4.Raycast(ray, out enter))
			{
				vector3_154 = ray.GetPoint(enter);
				vector3_155 = monoBehaviour301_21.Method00902().localPosition;
				number801 = monoBehaviour301_21.Method03191();
				number802 = monoBehaviour301_21.Method05116();
				flag538 = true;
			}
		}
	}

	private void Method00672(Vector2 vector2_182)
	{
		if (!flag538 || !(monoBehaviour301_21 != null))
		{
			return;
		}
		Ray ray = MonoBehaviour319.Method05689();
		float enter;
		if (plane4.Raycast(ray, out enter))
		{
			Transform transform = monoBehaviour301_21.Method00902();
			transform.localPosition = vector3_155;
			monoBehaviour301_21.Method03192(number801);
			monoBehaviour301_21.Method05119(number802);
			Vector3 vector = ray.GetPoint(enter) - vector3_154;
			transform.position += vector;
			Vector3 vector2 = Quaternion.Inverse(transform.localRotation) * (transform.localPosition - vector3_155);
			transform.localPosition = vector3_155;
			Class155.Method03307(monoBehaviour301_21, enum074_5, vector2.x, vector2.y, number797, number798, number799, number800);
			if (flag537)
			{
				monoBehaviour301_21.BroadcastMessage(" sec");
			}
		}
	}

	private void Method02642()
	{
		flag538 = false;
	}

	private void Method06433()
	{
		flag538 = false;
	}

	private void Method06434()
	{
		flag538 = true;
	}

	private void Method06435()
	{
		if (monoBehaviour301_21 != null)
		{
			Vector3[] array = monoBehaviour301_21.Method00915();
			plane4 = new Plane(array[0], array[1], array[3]);
			Ray ray = MonoBehaviour319.Method05689();
			float enter;
			if (plane4.Raycast(ray, out enter))
			{
				vector3_154 = ray.GetPoint(enter);
				vector3_155 = monoBehaviour301_21.Method00902().localPosition;
				number801 = monoBehaviour301_21.Method03191();
				number802 = monoBehaviour301_21.Method05116();
				flag538 = false;
			}
		}
	}

	private void Method04965(Vector2 vector2_183)
	{
		if (!flag538 || !(monoBehaviour301_21 != null))
		{
			return;
		}
		Ray ray = MonoBehaviour319.Method05689();
		float enter;
		if (plane4.Raycast(ray, out enter))
		{
			Transform transform = monoBehaviour301_21.Method00902();
			transform.localPosition = vector3_155;
			monoBehaviour301_21.Method03192(number801);
			monoBehaviour301_21.Method05119(number802);
			Vector3 vector = ray.GetPoint(enter) - vector3_154;
			transform.position += vector;
			Vector3 vector2 = Quaternion.Inverse(transform.localRotation) * (transform.localPosition - vector3_155);
			transform.localPosition = vector3_155;
			Class155.Method03307(monoBehaviour301_21, enum074_5, vector2.x, vector2.y, number797, number798, number799, number800);
			if (flag537)
			{
				monoBehaviour301_21.BroadcastMessage("Plane");
			}
		}
	}

	private void Method00674(Vector2 vector2_184)
	{
		if (!flag538 || !(monoBehaviour301_21 != null))
		{
			return;
		}
		Ray ray = MonoBehaviour319.Method05689();
		float enter;
		if (plane4.Raycast(ray, out enter))
		{
			Transform transform = monoBehaviour301_21.Method00902();
			transform.localPosition = vector3_155;
			monoBehaviour301_21.Method03192(number801);
			monoBehaviour301_21.Method05119(number802);
			Vector3 vector = ray.GetPoint(enter) - vector3_154;
			transform.position += vector;
			Vector3 vector2 = Quaternion.Inverse(transform.localRotation) * (transform.localPosition - vector3_155);
			transform.localPosition = vector3_155;
			Class155.Method03307(monoBehaviour301_21, enum074_5, vector2.x, vector2.y, number797, number798, number799, number800);
			if (flag537)
			{
				monoBehaviour301_21.BroadcastMessage("Method00921");
			}
		}
	}
}
