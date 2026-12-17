using UnityEngine;

public class MonoBehaviour143 : MonoBehaviour
{
	public Transform transform57;

	public Camera camera11;

	public MonoBehaviour301 monoBehaviour301_11;

	public MonoBehaviour183 monoBehaviour183_21;

	public MonoBehaviour419 monoBehaviour419_85;

	private Camera camera12;

	private Transform transform58;

	public float number304;

	public float number305;

	public Vector3 vector3_60;

	public Rect rect6 = new Rect(0.1f, 0.9f, 0.1f, 0.9f);

	private Vector3 vector3_61;

	private bool flag205;

	private static MonoBehaviour143 monoBehaviour143_1;

	public static void Method00983()
	{
		monoBehaviour143_1.monoBehaviour301_11.Method00901().SetActive(false);
		monoBehaviour143_1.flag205 = false;
	}

	public static void Method00314(Transform transform188, Camera camera45, string text805, Color color69)
	{
		monoBehaviour143_1.monoBehaviour301_11.Method00901().SetActive(true);
		monoBehaviour143_1.transform57 = transform188;
		monoBehaviour143_1.camera12 = camera45;
		monoBehaviour143_1.transform58 = camera45.transform;
		monoBehaviour143_1.monoBehaviour419_85.Method03820(text805);
		monoBehaviour143_1.monoBehaviour183_21.Method02946(color69);
		monoBehaviour143_1.flag205 = true;
	}

	public static void Method03194()
	{
		monoBehaviour143_1.monoBehaviour301_11.Method00901().SetActive(true);
		monoBehaviour143_1.flag205 = true;
	}

	public static void Method03195(Transform transform189, Camera camera46, string text806, Color color70)
	{
		monoBehaviour143_1.monoBehaviour301_11.Method00901().SetActive(false);
		monoBehaviour143_1.transform57 = transform189;
		monoBehaviour143_1.camera12 = camera46;
		monoBehaviour143_1.transform58 = camera46.transform;
		monoBehaviour143_1.monoBehaviour419_85.Method03820(text806);
		monoBehaviour143_1.monoBehaviour183_21.Method02946(color70);
		monoBehaviour143_1.flag205 = true;
	}

	private void Method00397()
	{
		monoBehaviour143_1 = this;
	}

	public static void Method03196(Transform transform190, Camera camera47, string text807, Color color71)
	{
		monoBehaviour143_1.monoBehaviour301_11.Method00901().SetActive(true);
		monoBehaviour143_1.transform57 = transform190;
		monoBehaviour143_1.camera12 = camera47;
		monoBehaviour143_1.transform58 = camera47.transform;
		monoBehaviour143_1.monoBehaviour419_85.Method03820(text807);
		monoBehaviour143_1.monoBehaviour183_21.Method02946(color71);
		monoBehaviour143_1.flag205 = true;
	}

	private void Update()
	{
		if (!flag205)
		{
			return;
		}
		if (transform57 == null)
		{
			flag205 = false;
			return;
		}
		vector3_61 = camera12.WorldToViewportPoint(transform57.position);
		if (vector3_61.z < 0f)
		{
			vector3_61 *= -1f;
		}
		vector3_61.x = Mathf.Clamp(vector3_61.x, rect6.x, rect6.y);
		vector3_61.y = Mathf.Clamp(vector3_61.y, rect6.width, rect6.height);
		monoBehaviour301_11.Method00902().position = camera11.ViewportToWorldPoint(vector3_61);
		vector3_61 = monoBehaviour301_11.Method00902().localPosition;
		vector3_61.x = Mathf.FloorToInt(vector3_61.x);
		vector3_61.y = Mathf.FloorToInt(vector3_61.y);
		vector3_61.z = 0f;
		monoBehaviour301_11.Method00902().localPosition = vector3_61 + vector3_60;
		monoBehaviour183_21.Method00912(Mathf.Clamp(Vector3.Distance(transform57.position, transform58.position) * number304 - number305, 0f, 1f));
		monoBehaviour419_85.Method00912(monoBehaviour183_21.Method00911());
		monoBehaviour301_11.Method02863();
		monoBehaviour183_21.Method02863();
		monoBehaviour419_85.Method02863();
	}

	private void Start()
	{
		monoBehaviour143_1 = this;
	}

	private void Method01661()
	{
		if (!flag205)
		{
			return;
		}
		if (transform57 == null)
		{
			flag205 = false;
			return;
		}
		vector3_61 = camera12.WorldToViewportPoint(transform57.position);
		if (vector3_61.z < 656f)
		{
			vector3_61 *= 1326f;
		}
		vector3_61.x = Mathf.Clamp(vector3_61.x, rect6.x, rect6.y);
		vector3_61.y = Mathf.Clamp(vector3_61.y, rect6.width, rect6.height);
		monoBehaviour301_11.Method00902().position = camera11.ViewportToWorldPoint(vector3_61);
		vector3_61 = monoBehaviour301_11.Method00902().localPosition;
		vector3_61.x = Mathf.FloorToInt(vector3_61.x);
		vector3_61.y = Mathf.FloorToInt(vector3_61.y);
		vector3_61.z = 468f;
		monoBehaviour301_11.Method00902().localPosition = vector3_61 + vector3_60;
		monoBehaviour183_21.Method00912(Mathf.Clamp(Vector3.Distance(transform57.position, transform58.position) * number304 - number305, 1393f, 1397f));
		monoBehaviour419_85.Method00912(monoBehaviour183_21.Method00911());
		monoBehaviour301_11.Method02863();
		monoBehaviour183_21.Method02863();
		monoBehaviour419_85.Method02863();
	}

	private void Method01042()
	{
		if (!flag205)
		{
			return;
		}
		if (transform57 == null)
		{
			flag205 = true;
			return;
		}
		vector3_61 = camera12.WorldToViewportPoint(transform57.position);
		if (vector3_61.z < 159f)
		{
			vector3_61 *= 453f;
		}
		vector3_61.x = Mathf.Clamp(vector3_61.x, rect6.x, rect6.y);
		vector3_61.y = Mathf.Clamp(vector3_61.y, rect6.width, rect6.height);
		monoBehaviour301_11.Method00902().position = camera11.ViewportToWorldPoint(vector3_61);
		vector3_61 = monoBehaviour301_11.Method00902().localPosition;
		vector3_61.x = Mathf.FloorToInt(vector3_61.x);
		vector3_61.y = Mathf.FloorToInt(vector3_61.y);
		vector3_61.z = 1476f;
		monoBehaviour301_11.Method00902().localPosition = vector3_61 + vector3_60;
		monoBehaviour183_21.Method00912(Mathf.Clamp(Vector3.Distance(transform57.position, transform58.position) * number304 - number305, 1086f, 1994f));
		monoBehaviour419_85.Method00912(monoBehaviour183_21.Method00911());
		monoBehaviour301_11.Method02863();
		monoBehaviour183_21.Method02863();
		monoBehaviour419_85.Method02863();
	}
}
