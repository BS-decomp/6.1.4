using DG.Tweening;
using UnityEngine;

public class MonoBehaviour084 : MonoBehaviour
{
	public GameObject gameObject41;

	public MonoBehaviour162 monoBehaviour162_1;

	public MonoBehaviour162[] arrayOfMonoBehaviour162_10;

	public MonoBehaviour162[] arrayOfMonoBehaviour162_11;

	public Transform transform36;

	public float number204 = 200f;

	private Camera camera9;

	private static MonoBehaviour084 monoBehaviour084_1;

	private void Awake()
	{
		monoBehaviour084_1 = this;
		camera9 = GetComponent<Camera>();
		number204 = Mathf.Sqrt(number204) / Mathf.Sqrt(Screen.dpi);
	}

	public static void Method00465()
	{
		monoBehaviour084_1.camera9.enabled = false;
		monoBehaviour084_1.gameObject41.SetActive(false);
	}

	public static void Method00538()
	{
		monoBehaviour084_1.camera9.enabled = false;
		monoBehaviour084_1.gameObject41.SetActive(true);
	}

	public static void Method02218(Vector2 vector2_96)
	{
		monoBehaviour084_1.transform36.Rotate(new Vector2(0f, (0f - vector2_96.x) * monoBehaviour084_1.number204));
	}

	public static void Method00242()
	{
		monoBehaviour084_1.camera9.enabled = true;
		monoBehaviour084_1.gameObject41.SetActive(false);
	}

	public static void Method02219()
	{
		monoBehaviour084_1.transform36.DOLocalRotate(Vector3.zero, 0.2f);
	}

	public static void Method02220()
	{
		monoBehaviour084_1.camera9.enabled = false;
		monoBehaviour084_1.gameObject41.SetActive(true);
	}

	public static void Method00549()
	{
		monoBehaviour084_1.camera9.enabled = true;
		monoBehaviour084_1.gameObject41.SetActive(true);
	}

	private void Method01264()
	{
		monoBehaviour084_1 = this;
		camera9 = GetComponent<Camera>();
		number204 = Mathf.Sqrt(number204) / Mathf.Sqrt(Screen.dpi);
	}

	public static void Method00414(Enum092 enum092_22, string text695, string text696, string text697)
	{
		MonoBehaviour289 monoBehaviour289_19 = ((enum092_22 != Enum092.Blue) ? Class328.Method06274() : Class328.Method06267());
		monoBehaviour084_1.monoBehaviour162_1.Method03611(monoBehaviour289_19);
		monoBehaviour084_1.monoBehaviour162_1.Method03622("0-" + text695);
		for (int i = 0; i < monoBehaviour084_1.arrayOfMonoBehaviour162_10.Length; i++)
		{
			monoBehaviour084_1.arrayOfMonoBehaviour162_10[i].Method03611(monoBehaviour289_19);
			monoBehaviour084_1.arrayOfMonoBehaviour162_10[i].Method03622("1-" + text696);
		}
		for (int j = 0; j < monoBehaviour084_1.arrayOfMonoBehaviour162_11.Length; j++)
		{
			monoBehaviour084_1.arrayOfMonoBehaviour162_11[j].Method03611(monoBehaviour289_19);
			monoBehaviour084_1.arrayOfMonoBehaviour162_11[j].Method03622("2-" + text697);
		}
	}

	public static void Method02221()
	{
		monoBehaviour084_1.camera9.enabled = true;
		monoBehaviour084_1.gameObject41.SetActive(true);
	}

	public static void Method00711()
	{
		monoBehaviour084_1.camera9.enabled = true;
		monoBehaviour084_1.gameObject41.SetActive(true);
	}
}
