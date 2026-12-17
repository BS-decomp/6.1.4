using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Drag Object")]
public class MonoBehaviour131 : MonoBehaviour
{
	[Attribute007]
	public enum Enum032
	{
		None = 0,
		Momentum = 1,
		MomentumAndSpring = 2
	}

	public Transform transform53;

	public MonoBehaviour416 monoBehaviour416_13;

	public Vector3 vector3_54 = Vector3.zero;

	public bool flag187;

	public MonoBehaviour028 monoBehaviour028_2;

	public Enum032 enum032_1 = Enum032.MomentumAndSpring;

	public float number283 = 35f;

	[SerializeField]
	protected Vector3 scale = new Vector3(1f, 1f, 0f);

	[HideInInspector]
	[SerializeField]
	private float scrollWheelFactor;

	private Plane plane2;

	private Vector3 vector3_55;

	private Vector3 vector3_56;

	private Vector3 vector3_57 = Vector3.zero;

	private Vector3 vector3_58 = Vector3.zero;

	private Bounds bounds9;

	private int number284;

	private bool flag188;

	private bool flag189;

	public Vector3 Vector3Prop9
	{
		get
		{
			return Method02933();
		}
		set
		{
			Method02931(value);
		}
	}

	public void Method02927()
	{
		if (transform53 != null)
		{
			Vector3 localPosition = transform53.localPosition;
			localPosition.x = Mathf.RoundToInt(localPosition.x);
			localPosition.y = Mathf.RoundToInt(localPosition.y);
			localPosition.z = Mathf.RoundToInt(localPosition.z);
			transform53.localPosition = localPosition;
		}
		vector3_55 = ((!(transform53 != null)) ? Vector3.zero : transform53.position);
		vector3_57 = Vector3.zero;
		vector3_58 = Vector3.zero;
	}

	private void LateUpdate()
	{
		if (transform53 == null)
		{
			return;
		}
		float number3407 = MonoBehaviour366.Method05680();
		vector3_57 -= vector3_58;
		vector3_58 = Class155.Method03299(vector3_58, Vector3.zero, 20f, number3407);
		if (vector3_57.magnitude < 0.0001f)
		{
			return;
		}
		if (!flag189)
		{
			if (monoBehaviour416_13 == null)
			{
				Method02935();
			}
			Method01729(Class155.Method03298(ref vector3_57, 9f, number3407));
			if (flag187 && monoBehaviour416_13 != null)
			{
				Method02930();
				if (monoBehaviour416_13.Method07037(transform53, ref bounds9, enum032_1 == Enum032.None))
				{
					Method02927();
				}
				else
				{
					Method02932();
				}
			}
			Class155.Method03298(ref vector3_57, 9f, number3407);
			if (vector3_57.magnitude < 0.0001f)
			{
				Method02927();
			}
		}
		else
		{
			Class155.Method03298(ref vector3_57, 9f, number3407);
		}
	}

	[SpecialName]
	public void Method02928(Vector3 vector3_272)
	{
		scale = vector3_272;
	}

	private void Method02929(Vector3 vector3_273)
	{
		if (monoBehaviour416_13 != null)
		{
			vector3_55 += vector3_273;
			Transform parent = transform53.parent;
			Rigidbody component = transform53.GetComponent<Rigidbody>();
			if (parent != null)
			{
				Vector3 vector = parent.worldToLocalMatrix.MultiplyPoint3x4(vector3_55);
				vector.x = Mathf.Round(vector.x);
				vector.y = Mathf.Round(vector.y);
				if (component != null)
				{
					vector = parent.localToWorldMatrix.MultiplyPoint3x4(vector);
					component.position = vector;
				}
				else
				{
					transform53.localPosition = vector;
				}
			}
			else if (component != null)
			{
				component.position = vector3_55;
			}
			else
			{
				transform53.position = vector3_55;
			}
			MonoBehaviour095 component2 = monoBehaviour416_13.GetComponent<MonoBehaviour095>();
			if (component2 != null)
			{
				component2.Method02459(true);
			}
		}
		else
		{
			transform53.position += vector3_273;
		}
	}

	private void Method01729(Vector3 vector3_274)
	{
		if (monoBehaviour416_13 != null)
		{
			vector3_55 += vector3_274;
			Transform parent = transform53.parent;
			Rigidbody component = transform53.GetComponent<Rigidbody>();
			if (parent != null)
			{
				Vector3 vector = parent.worldToLocalMatrix.MultiplyPoint3x4(vector3_55);
				vector.x = Mathf.Round(vector.x);
				vector.y = Mathf.Round(vector.y);
				if (component != null)
				{
					vector = parent.localToWorldMatrix.MultiplyPoint3x4(vector);
					component.position = vector;
				}
				else
				{
					transform53.localPosition = vector;
				}
			}
			else if (component != null)
			{
				component.position = vector3_55;
			}
			else
			{
				transform53.position = vector3_55;
			}
			MonoBehaviour095 component2 = monoBehaviour416_13.GetComponent<MonoBehaviour095>();
			if (component2 != null)
			{
				component2.Method02459(true);
			}
		}
		else
		{
			transform53.position += vector3_274;
		}
	}

	private void OnEnable()
	{
		if (scrollWheelFactor != 0f)
		{
			vector3_54 = scale * scrollWheelFactor;
			scrollWheelFactor = 0f;
		}
		if (monoBehaviour028_2 == null && transform53 != null && Application.isPlaying)
		{
			MonoBehaviour301 component = transform53.GetComponent<MonoBehaviour301>();
			if (component != null)
			{
				monoBehaviour028_2 = component;
			}
		}
		vector3_55 = ((!(transform53 != null)) ? Vector3.zero : transform53.position);
	}

	private void Method00586()
	{
		flag188 = true;
	}

	private void Method01877()
	{
		if (transform53 == null)
		{
			return;
		}
		float number3408 = MonoBehaviour366.Method05681();
		vector3_57 -= vector3_58;
		vector3_58 = Class155.Method03299(vector3_58, Vector3.zero, 264f, number3408);
		if (vector3_57.magnitude < 293f)
		{
			return;
		}
		if (!flag189)
		{
			if (monoBehaviour416_13 == null)
			{
				Method02935();
			}
			Method02929(Class155.Method03298(ref vector3_57, 1118f, number3408));
			if (flag187 && monoBehaviour416_13 != null)
			{
				Method02930();
				if (monoBehaviour416_13.Method07037(transform53, ref bounds9, enum032_1 == Enum032.Momentum))
				{
					Method02927();
				}
				else
				{
					Method02932();
				}
			}
			Class155.Method03298(ref vector3_57, 1028f, number3408);
			if (vector3_57.magnitude < 1132f)
			{
				Method02927();
			}
		}
		else
		{
			Class155.Method03298(ref vector3_57, 807f, number3408);
		}
	}

	private void Method02930()
	{
		if ((bool)monoBehaviour028_2)
		{
			Transform transform = monoBehaviour416_13.Method00902();
			Matrix4x4 worldToLocalMatrix = transform.worldToLocalMatrix;
			Vector3[] array = monoBehaviour028_2.Method00915();
			for (int i = 0; i < 4; i++)
			{
				array[i] = worldToLocalMatrix.MultiplyPoint3x4(array[i]);
			}
			bounds9 = new Bounds(array[0], Vector3.zero);
			for (int j = 1; j < 4; j++)
			{
				bounds9.Encapsulate(array[j]);
			}
		}
		else
		{
			bounds9 = Class155.Method03297(monoBehaviour416_13.Method00902(), transform53);
		}
	}

	public void Method02931(Vector3 vector3_275)
	{
		scale = vector3_275;
	}

	private void Method00674(Vector2 vector2_106)
	{
		if (!flag189 || number284 != MonoBehaviour319.number682 || !base.enabled || !Class147.Method01027(base.gameObject) || !(transform53 != null))
		{
			return;
		}
		MonoBehaviour319.class299_2.enum079_1 = MonoBehaviour319.Enum079.BasedOnDelta;
		Ray ray = MonoBehaviour319.camera23.ScreenPointToRay(MonoBehaviour319.class299_2.vector2_37);
		float enter = 0f;
		if (!plane2.Raycast(ray, out enter))
		{
			return;
		}
		Vector3 point = ray.GetPoint(enter);
		Vector3 vector = point - vector3_56;
		vector3_56 = point;
		if (!flag188)
		{
			flag188 = true;
			vector = Vector3.zero;
		}
		if (vector.x != 0f || vector.y != 0f)
		{
			vector = transform53.InverseTransformDirection(vector);
			vector.Scale(scale);
			vector = transform53.TransformDirection(vector);
		}
		if (enum032_1 != Enum032.None)
		{
			vector3_57 = Vector3.Lerp(vector3_57, vector3_57 + vector * (0.01f * number283), 0.67f);
		}
		Vector3 localPosition = transform53.localPosition;
		Method01729(vector);
		if (flag187)
		{
			bounds9.center += transform53.localPosition - localPosition;
			if (enum032_1 != Enum032.MomentumAndSpring && monoBehaviour416_13.Method07037(transform53, ref bounds9, true))
			{
				Method02927();
			}
		}
	}

	public void Method02932()
	{
		MonoBehaviour430 component = transform53.GetComponent<MonoBehaviour430>();
		if (component != null)
		{
			component.enabled = false;
		}
	}

	private void Method00675(bool flag866)
	{
		if (MonoBehaviour319.number682 == -2 || MonoBehaviour319.number682 == -3)
		{
			return;
		}
		float timeScale = Time.timeScale;
		if ((timeScale < 0.01f && timeScale != 0f) || !base.enabled || !Class147.Method01027(base.gameObject) || !(transform53 != null))
		{
			return;
		}
		if (flag866)
		{
			if (!flag189)
			{
				number284 = MonoBehaviour319.number682;
				flag189 = true;
				flag188 = false;
				Method02927();
				if (flag187 && monoBehaviour416_13 == null)
				{
					Method02935();
				}
				if (flag187)
				{
					Method02930();
				}
				Method02932();
				Transform transform = MonoBehaviour319.camera23.transform;
				plane2 = new Plane(((!(monoBehaviour416_13 != null)) ? transform.rotation : monoBehaviour416_13.Method00902().rotation) * Vector3.back, MonoBehaviour319.vector3_137);
			}
		}
		else if (flag189 && number284 == MonoBehaviour319.number682)
		{
			flag189 = false;
			if (flag187 && enum032_1 == Enum032.MomentumAndSpring && monoBehaviour416_13.Method07037(transform53, ref bounds9, false))
			{
				Method02927();
			}
		}
	}

	public Vector3 Method02933()
	{
		return scale;
	}

	private void OnDisable()
	{
		flag188 = false;
	}

	private void Method02934(Vector3 vector3_276)
	{
		if (monoBehaviour416_13 != null)
		{
			vector3_55 += vector3_276;
			Transform parent = transform53.parent;
			Rigidbody component = transform53.GetComponent<Rigidbody>();
			if (parent != null)
			{
				Vector3 vector = parent.worldToLocalMatrix.MultiplyPoint3x4(vector3_55);
				vector.x = Mathf.Round(vector.x);
				vector.y = Mathf.Round(vector.y);
				if (component != null)
				{
					vector = parent.localToWorldMatrix.MultiplyPoint3x4(vector);
					component.position = vector;
				}
				else
				{
					transform53.localPosition = vector;
				}
			}
			else if (component != null)
			{
				component.position = vector3_55;
			}
			else
			{
				transform53.position = vector3_55;
			}
			MonoBehaviour095 component2 = monoBehaviour416_13.GetComponent<MonoBehaviour095>();
			if (component2 != null)
			{
				component2.Method02459(false);
			}
		}
		else
		{
			transform53.position += vector3_276;
		}
	}

	private void Method00668(float number1679)
	{
		if (base.enabled && Class147.Method01027(base.gameObject))
		{
			vector3_58 -= vector3_54 * (number1679 * 0.05f);
		}
	}

	private void Method01876()
	{
		if (transform53 == null)
		{
			return;
		}
		float number3409 = MonoBehaviour366.Method05683();
		vector3_57 -= vector3_58;
		vector3_58 = Class155.Method03299(vector3_58, Vector3.zero, 233f, number3409);
		if (vector3_57.magnitude < 468f)
		{
			return;
		}
		if (!flag189)
		{
			if (monoBehaviour416_13 == null)
			{
				Method02935();
			}
			Method02934(Class155.Method03298(ref vector3_57, 1097f, number3409));
			if (flag187 && monoBehaviour416_13 != null)
			{
				Method02930();
				if (monoBehaviour416_13.Method07037(transform53, ref bounds9, enum032_1 == Enum032.None))
				{
					Method02927();
				}
				else
				{
					Method02932();
				}
			}
			Class155.Method03298(ref vector3_57, 399f, number3409);
			if (vector3_57.magnitude < 1288f)
			{
				Method02927();
			}
		}
		else
		{
			Class155.Method03298(ref vector3_57, 1358f, number3409);
		}
	}

	private void Method02935()
	{
		monoBehaviour416_13 = ((!(transform53 != null)) ? null : MonoBehaviour416.Method00589(transform53.transform.parent));
		if (monoBehaviour416_13 == null)
		{
			flag187 = false;
		}
	}
}
