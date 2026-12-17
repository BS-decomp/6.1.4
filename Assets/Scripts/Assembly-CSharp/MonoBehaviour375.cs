using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/Internal/Property Binding")]
public class MonoBehaviour375 : MonoBehaviour
{
	[Attribute007]
	public enum Enum088
	{
		OnStart = 0,
		OnUpdate = 1,
		OnLateUpdate = 2,
		OnFixedUpdate = 3
	}

	[Attribute007]
	public enum Enum089
	{
		SourceUpdatesTarget = 0,
		TargetUpdatesSource = 1,
		BiDirectional = 2
	}

	public PropertyReference propertyReference1;

	public PropertyReference propertyReference2;

	public Enum089 enum089_1;

	public Enum088 enum088_1 = Enum088.OnUpdate;

	public bool flag536 = true;

	private object value50;

	private void FixedUpdate()
	{
		if (enum088_1 == Enum088.OnFixedUpdate)
		{
			Method06420();
		}
	}

	private void LateUpdate()
	{
		if (enum088_1 == Enum088.OnLateUpdate)
		{
			Method06420();
		}
	}

	public void Method06419()
	{
		if (propertyReference1 == null || propertyReference2 == null || !propertyReference1.isValid || !propertyReference2.isValid)
		{
			return;
		}
		if (enum089_1 == Enum089.SourceUpdatesTarget)
		{
			propertyReference2.Method00210(propertyReference1.Method00607());
		}
		else if (enum089_1 == Enum089.SourceUpdatesTarget)
		{
			propertyReference1.Method00210(propertyReference2.Method00607());
		}
		else
		{
			if (propertyReference1.Method07673() != propertyReference2.Method07673())
			{
				return;
			}
			object obj = propertyReference1.Method00607();
			if (value50 == null || !value50.Equals(obj))
			{
				value50 = obj;
				propertyReference2.Method00210(obj);
				return;
			}
			obj = propertyReference2.Method00607();
			if (!value50.Equals(obj))
			{
				value50 = obj;
				propertyReference1.Method00210(obj);
			}
		}
	}

	private void OnValidate()
	{
		if (propertyReference1 != null)
		{
			propertyReference1.Method01714();
		}
		if (propertyReference2 != null)
		{
			propertyReference2.Method01714();
		}
	}

	[ContextMenu("Update Now")]
	public void Method06420()
	{
		if (propertyReference1 == null || propertyReference2 == null || !propertyReference1.isValid || !propertyReference2.isValid)
		{
			return;
		}
		if (enum089_1 == Enum089.SourceUpdatesTarget)
		{
			propertyReference2.Method00210(propertyReference1.Method00607());
		}
		else if (enum089_1 == Enum089.TargetUpdatesSource)
		{
			propertyReference1.Method00210(propertyReference2.Method00607());
		}
		else
		{
			if (propertyReference1.Method07673() != propertyReference2.Method07673())
			{
				return;
			}
			object obj = propertyReference1.Method00607();
			if (value50 == null || !value50.Equals(obj))
			{
				value50 = obj;
				propertyReference2.Method00210(obj);
				return;
			}
			obj = propertyReference2.Method00607();
			if (!value50.Equals(obj))
			{
				value50 = obj;
				propertyReference1.Method00210(obj);
			}
		}
	}

	private void Method06421()
	{
		if (propertyReference1 != null)
		{
			propertyReference1.Method01714();
		}
		if (propertyReference2 != null)
		{
			propertyReference2.Method01714();
		}
	}

	private void Update()
	{
		if (enum088_1 == Enum088.OnUpdate)
		{
			Method06420();
		}
	}

	private void Method00890()
	{
		if (enum088_1 == Enum088.OnStart)
		{
			Method06420();
		}
	}

	private void Method01878()
	{
		if (enum088_1 == (Enum088)6)
		{
			Method06420();
		}
	}

	private void Start()
	{
		Method06420();
		if (enum088_1 == Enum088.OnStart)
		{
			base.enabled = false;
		}
	}

	private void Method06422()
	{
		if (enum088_1 == (Enum088)7)
		{
			Method06420();
		}
	}

	private void Method00316()
	{
		if (enum088_1 == (Enum088)7)
		{
			Method06420();
		}
	}

	public void Method06423()
	{
		if (propertyReference1 == null || propertyReference2 == null || !propertyReference1.isValid || !propertyReference2.isValid)
		{
			return;
		}
		if (enum089_1 == Enum089.SourceUpdatesTarget)
		{
			propertyReference2.Method00210(propertyReference1.Method00607());
		}
		else if (enum089_1 == Enum089.TargetUpdatesSource)
		{
			propertyReference1.Method00210(propertyReference2.Method00607());
		}
		else
		{
			if (propertyReference1.Method07673() != propertyReference2.Method07673())
			{
				return;
			}
			object obj = propertyReference1.Method00607();
			if (value50 == null || !value50.Equals(obj))
			{
				value50 = obj;
				propertyReference2.Method00210(obj);
				return;
			}
			obj = propertyReference2.Method00607();
			if (!value50.Equals(obj))
			{
				value50 = obj;
				propertyReference1.Method00210(obj);
			}
		}
	}
}
