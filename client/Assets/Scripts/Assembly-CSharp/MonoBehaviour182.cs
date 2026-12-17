using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

public class MonoBehaviour182 : MonoBehaviour
{
	public GameObject gameObject81;

	public MonoBehaviour183 monoBehaviour183_28;

	public MonoBehaviour183 monoBehaviour183_29;

	public MonoBehaviour183 monoBehaviour183_30;

	public MonoBehaviour183 monoBehaviour183_31;

	public MonoBehaviour183 monoBehaviour183_32;

	public CryptoFloat cryptoFloat30;

	public CryptoFloat cryptoFloat31;

	private Vector2 vector2_21;

	public CryptoInt cryptoInt15 = CryptoInt.Method00074(1600);

	public CryptoInt cryptoInt16 = CryptoInt.Method00074(960);

	private Tweener tweener5;

	[Header("Hit Settings")]
	public MonoBehaviour183 monoBehaviour183_33;

	public MonoBehaviour183 monoBehaviour183_34;

	public MonoBehaviour183 monoBehaviour183_35;

	public MonoBehaviour183 monoBehaviour183_36;

	public float number374;

	private Tweener tweener6;

	private float number375;

	private bool flag271 = true;

	[Header("Scope")]
	public GameObject gameObject82;

	private bool flag272 = true;

	public int number376;

	private bool flag273;

	private static MonoBehaviour182 monoBehaviour182_1;

	[CompilerGenerated]
	private float Method03844()
	{
		return CryptoFloat.Method00074(cryptoFloat31);
	}

	private void Method00718()
	{
		flag273 = true;
	}

	private void OnEnable()
	{
		flag273 = true;
	}

	public static Vector2 Method00417(float number1946)
	{
		Class078.Method01810("UICrosshair.Fire");
		if (monoBehaviour182_1 == null || !monoBehaviour182_1.flag273)
		{
			return new Vector2(Random.Range(0f - number1946, number1946), Random.Range(0f - number1946, number1946));
		}
		monoBehaviour182_1.vector2_21 = Vector3.zero;
		if (number1946 != (float)MonoBehaviour403.int0)
		{
			monoBehaviour182_1.vector2_21 = new Vector2(CryptoFloat.Method00074(monoBehaviour182_1.cryptoFloat31) / (float)CryptoInt.Method00074(monoBehaviour182_1.cryptoInt15), CryptoFloat.Method00074(monoBehaviour182_1.cryptoFloat31) / (float)CryptoInt.Method00074(monoBehaviour182_1.cryptoInt16));
			MonoBehaviour182 monoBehaviour182_2 = monoBehaviour182_1;
			monoBehaviour182_2.cryptoFloat31 = CryptoFloat.Method00074(CryptoFloat.Method00074(monoBehaviour182_2.cryptoFloat31) + number1946 * MonoBehaviour403.float15);
			monoBehaviour182_1.cryptoFloat31 = CryptoFloat.Method00074(Mathf.Min(CryptoFloat.Method00074(monoBehaviour182_1.cryptoFloat31), CryptoFloat.Method00074(monoBehaviour182_1.cryptoFloat30)));
			monoBehaviour182_1.Method03853();
		}
		Class078.Method01811();
		return monoBehaviour182_1.vector2_21;
	}

	[CompilerGenerated]
	private void Method03845()
	{
		if (flag271)
		{
			monoBehaviour183_33.Method00912(number375);
			monoBehaviour183_34.Method00912(number375);
			monoBehaviour183_35.Method00912(number375);
			monoBehaviour183_36.Method00912(number375);
		}
	}

	public static void Method03846(bool flag990)
	{
		try
		{
			monoBehaviour182_1.gameObject81.SetActive(flag990);
		}
		catch
		{
		}
	}

	private void Method03847()
	{
		Class078.Method01810("F6");
		tweener5.ChangeStartValue(CryptoFloat.Method00074(cryptoFloat31), 1409f).Restart(false, 1363f);
		Class078.Method01811();
	}

	private void Method00399()
	{
		MonoBehaviour005.Method00372("ns", Method00423);
		Method00423();
		tweener5 = DOTween.To(() => CryptoFloat.Method00074(cryptoFloat31), Method03854, MonoBehaviour403.int5, MonoBehaviour403.float12).SetAutoKill(true).SetEase((Ease)(-109));
		tweener5.OnUpdate(() =>
		{
			if (flag272)
			{
				monoBehaviour183_28.Method00902().localPosition = Vector3.left * (CryptoFloat.Method00074(cryptoFloat31) + (float)number376);
				monoBehaviour183_29.Method00902().localPosition = Vector3.right * (CryptoFloat.Method00074(cryptoFloat31) + (float)number376);
				monoBehaviour183_30.Method00902().localPosition = Vector3.up * (CryptoFloat.Method00074(cryptoFloat31) + (float)number376);
				monoBehaviour183_31.Method00902().localPosition = Vector3.down * (CryptoFloat.Method00074(cryptoFloat31) + (float)number376);
				monoBehaviour183_28.Method02863();
				monoBehaviour183_29.Method02863();
				monoBehaviour183_30.Method02863();
				monoBehaviour183_31.Method02863();
			}
		});
		tweener6 = DOTween.To(() => number375, (float number2658) =>
		{
			number375 = number2658;
		}, MonoBehaviour403.int0, number374).SetAutoKill(true);
		tweener6.OnUpdate(() =>
		{
			if (flag271)
			{
				monoBehaviour183_33.Method00912(number375);
				monoBehaviour183_34.Method00912(number375);
				monoBehaviour183_35.Method00912(number375);
				monoBehaviour183_36.Method00912(number375);
			}
		});
	}

	[CompilerGenerated]
	private void Method03848(float number1947)
	{
		cryptoFloat31 = CryptoFloat.Method00074(number1947);
	}

	public static void Method03849()
	{
		if (monoBehaviour182_1.flag271)
		{
			monoBehaviour182_1.number375 = MonoBehaviour403.int1;
			monoBehaviour182_1.tweener6.ChangeStartValue(monoBehaviour182_1.number375).Restart();
		}
	}

	public static void Method00473(float number1948)
	{
		if (!(monoBehaviour182_1 == null) && monoBehaviour182_1.flag273)
		{
			float num = number1948 * MonoBehaviour403.float15;
			if (monoBehaviour182_1.tweener5 != null)
			{
				monoBehaviour182_1.tweener5.ChangeEndValue(num, true);
			}
			monoBehaviour182_1.cryptoFloat31 = CryptoFloat.Method00074(num);
			monoBehaviour182_1.Method03853();
			if (!monoBehaviour182_1.flag272)
			{
				monoBehaviour182_1.monoBehaviour183_28.Method00902().localPosition = Vector3.left * (num + (float)monoBehaviour182_1.number376);
				monoBehaviour182_1.monoBehaviour183_29.Method00902().localPosition = Vector3.right * (num + (float)monoBehaviour182_1.number376);
				monoBehaviour182_1.monoBehaviour183_30.Method00902().localPosition = Vector3.up * (num + (float)monoBehaviour182_1.number376);
				monoBehaviour182_1.monoBehaviour183_31.Method00902().localPosition = Vector3.down * (num + (float)monoBehaviour182_1.number376);
			}
		}
	}

	private void Awake()
	{
		monoBehaviour182_1 = this;
	}

	private void Method00423()
	{
		flag271 = Class198.flag305;
		int number3451 = Mathf.FloorToInt(Class236.Method01287("CrosshairSize", 0.2f) * 40f + 4f);
		monoBehaviour183_28.Method03192(number3451);
		monoBehaviour183_29.Method03192(number3451);
		monoBehaviour183_30.Method05119(number3451);
		monoBehaviour183_31.Method05119(number3451);
		int iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = Mathf.FloorToInt(Class236.Method01287("CrosshairThickness", 0.1f) * 20f + 2f);
		monoBehaviour183_28.Method05119(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
		monoBehaviour183_29.Method05119(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
		monoBehaviour183_30.Method03192(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
		monoBehaviour183_31.Method03192(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
		monoBehaviour183_32.Method03192(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
		monoBehaviour183_32.Method05119(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
		number376 = Mathf.FloorToInt(Class236.Method01287("CrosshairGap", 0f) * 20f);
		monoBehaviour183_28.Method00902().localPosition = Vector3.left * (CryptoFloat.Method00074(cryptoFloat31) + (float)number376);
		monoBehaviour183_29.Method00902().localPosition = Vector3.right * (CryptoFloat.Method00074(cryptoFloat31) + (float)number376);
		monoBehaviour183_30.Method00902().localPosition = Vector3.up * (CryptoFloat.Method00074(cryptoFloat31) + (float)number376);
		monoBehaviour183_31.Method00902().localPosition = Vector3.down * (CryptoFloat.Method00074(cryptoFloat31) + (float)number376);
		string[] array = Class236.Method00133("CrosshairColor", "1|1|1|1").Split("|"[0]);
		Color iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3 = new Color(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]), float.Parse(array[3]));
		monoBehaviour183_28.Method02946(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3);
		monoBehaviour183_29.Method02946(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3);
		monoBehaviour183_30.Method02946(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3);
		monoBehaviour183_31.Method02946(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3);
		monoBehaviour183_32.Method02946(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3);
		float iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI4 = Class236.Method01287("CrosshairAlpha", 1f);
		monoBehaviour183_28.Method00912(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI4);
		monoBehaviour183_29.Method00912(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI4);
		monoBehaviour183_30.Method00912(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI4);
		monoBehaviour183_31.Method00912(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI4);
		monoBehaviour183_32.Method00912(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI4);
		monoBehaviour183_32.Method00901().SetActive(Class236.Method01285("CrosshairPoint", 0) == 1);
		monoBehaviour183_28.Method00901().SetActive(Class236.Method01285("CrosshairEnable_0", 1) == 1);
		monoBehaviour183_29.Method00901().SetActive(Class236.Method01285("CrosshairEnable_1", 1) == 1);
		monoBehaviour183_30.Method00901().SetActive(Class236.Method01285("CrosshairEnable_2", 1) == 1);
		monoBehaviour183_31.Method00901().SetActive(Class236.Method01285("CrosshairEnable_3", 1) == 1);
		flag272 = Class236.Method01285("CrosshairDynamics", 1) == 1;
	}

	[CompilerGenerated]
	private float Method03850()
	{
		return number375;
	}

	private void Method03851(float number1949)
	{
		number375 = number1949;
	}

	private void Start()
	{
		MonoBehaviour005.Method00372("OnSettings", Method00423);
		Method00423();
		tweener5 = DOTween.To(() => CryptoFloat.Method00074(cryptoFloat31), (float number2658) =>
		{
			cryptoFloat31 = CryptoFloat.Method00074(number2658);
		}, MonoBehaviour403.int5, MonoBehaviour403.float12).SetAutoKill(false).SetEase(Ease.OutQuart);
		tweener5.OnUpdate(() =>
		{
			if (flag272)
			{
				monoBehaviour183_28.Method00902().localPosition = Vector3.left * (CryptoFloat.Method00074(cryptoFloat31) + (float)number376);
				monoBehaviour183_29.Method00902().localPosition = Vector3.right * (CryptoFloat.Method00074(cryptoFloat31) + (float)number376);
				monoBehaviour183_30.Method00902().localPosition = Vector3.up * (CryptoFloat.Method00074(cryptoFloat31) + (float)number376);
				monoBehaviour183_31.Method00902().localPosition = Vector3.down * (CryptoFloat.Method00074(cryptoFloat31) + (float)number376);
				monoBehaviour183_28.Method02863();
				monoBehaviour183_29.Method02863();
				monoBehaviour183_30.Method02863();
				monoBehaviour183_31.Method02863();
			}
		});
		tweener6 = DOTween.To(() => number375, (float number2658) =>
		{
			number375 = number2658;
		}, MonoBehaviour403.int0, number374).SetAutoKill(false);
		tweener6.OnUpdate(() =>
		{
			if (flag271)
			{
				monoBehaviour183_33.Method00912(number375);
				monoBehaviour183_34.Method00912(number375);
				monoBehaviour183_35.Method00912(number375);
				monoBehaviour183_36.Method00912(number375);
			}
		});
	}

	[CompilerGenerated]
	private void Method03852(float number1950)
	{
		number375 = number1950;
	}

	private void Method03853()
	{
		Class078.Method01810("UICrosshair.UpdateCrosshair");
		tweener5.ChangeStartValue(CryptoFloat.Method00074(cryptoFloat31)).Restart();
		Class078.Method01811();
	}

	private void Method03854(float number1951)
	{
		cryptoFloat31 = CryptoFloat.Method00074(number1951);
	}

	private void Method03855(float number1952)
	{
		cryptoFloat31 = CryptoFloat.Method00074(number1952);
	}

	public static void Method03856(bool flag991)
	{
		monoBehaviour182_1.gameObject82.SetActive(flag991);
		Method03846(!flag991);
	}

	private void OnDisable()
	{
		flag273 = false;
	}

	[CompilerGenerated]
	private void Method03857()
	{
		if (flag272)
		{
			monoBehaviour183_28.Method00902().localPosition = Vector3.left * (CryptoFloat.Method00074(cryptoFloat31) + (float)number376);
			monoBehaviour183_29.Method00902().localPosition = Vector3.right * (CryptoFloat.Method00074(cryptoFloat31) + (float)number376);
			monoBehaviour183_30.Method00902().localPosition = Vector3.up * (CryptoFloat.Method00074(cryptoFloat31) + (float)number376);
			monoBehaviour183_31.Method00902().localPosition = Vector3.down * (CryptoFloat.Method00074(cryptoFloat31) + (float)number376);
			monoBehaviour183_28.Method02863();
			monoBehaviour183_29.Method02863();
			monoBehaviour183_30.Method02863();
			monoBehaviour183_31.Method02863();
		}
	}

	public static void Method00415(float number1953)
	{
		if (number1953 != (float)MonoBehaviour403.int0)
		{
			MonoBehaviour182 monoBehaviour182_3 = monoBehaviour182_1;
			monoBehaviour182_3.cryptoFloat31 = CryptoFloat.Method00074(CryptoFloat.Method00074(monoBehaviour182_3.cryptoFloat31) + number1953);
			monoBehaviour182_1.cryptoFloat31 = CryptoFloat.Method00074(Mathf.Min(CryptoFloat.Method00074(monoBehaviour182_1.cryptoFloat31), CryptoFloat.Method00074(monoBehaviour182_1.cryptoFloat30)));
			monoBehaviour182_1.Method03853();
		}
	}
}
