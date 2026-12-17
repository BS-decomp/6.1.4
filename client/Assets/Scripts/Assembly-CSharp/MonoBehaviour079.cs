using System;
using UnityEngine;

public class MonoBehaviour079 : MonoBehaviour109, Interface003
{
	public Rigidbody rigidbody3;

	private Transform transform33;

	public MonoBehaviour089 monoBehaviour089_1;

	private float number195;

	private Vector3 vector3_28;

	private Vector3 vector3_29;

	private bool flag144;

	private Class012 class012_4;

	private void Method01042()
	{
		if (!Method02699().Method06020() && monoBehaviour089_1.Method02319())
		{
			monoBehaviour089_1.Method02303(Time.deltaTime);
			transform33.position = monoBehaviour089_1.Method02316();
			transform33.rotation = monoBehaviour089_1.Method02311();
		}
	}

	private void OnPhotonPlayerConnected(Class012 class012_57)
	{
		flag144 = true;
	}

	public void Method02168(Vector3 vector3_251)
	{
		Class315 class315_20 = Method02695().Method03553();
		class315_20.Method05060(vector3_251);
		class315_20.Method05060(Class033.Method01085());
		Method02695().Method01184("PhotonForce", PhotonTargets.MasterClient, class315_20);
	}

	public void OnPhotonSerializeView(Class254 class254_6)
	{
		if (class254_6.Method05061())
		{
			if (flag144 || !(rigidbody3.velocity == vector3_28) || !(rigidbody3.position == vector3_29))
			{
				flag144 = false;
				class254_6.Method05060(number195);
				class254_6.Method05060(rigidbody3.position);
				class254_6.Method05060(rigidbody3.rotation);
				class254_6.Method05060(rigidbody3.velocity);
				vector3_28 = rigidbody3.velocity;
				vector3_29 = rigidbody3.position;
				number195 = 0f;
			}
		}
		else
		{
			float number3379 = Mathf.Max(class254_6.Method01673(), 0.001f);
			Vector3 vector3_495 = class254_6.Method01682();
			Quaternion rotation69 = class254_6.Method01675();
			Vector3 value = class254_6.Method01682();
			monoBehaviour089_1.Method02318(number3379, vector3_495, rotation69, value);
		}
	}

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Method00724()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Method00351(Class012 class012_58)
	{
		flag144 = true;
	}

	private void Update()
	{
		if (!Method02695().Method06020() && monoBehaviour089_1.Method02319())
		{
			monoBehaviour089_1.Method02303(Time.deltaTime);
			transform33.position = monoBehaviour089_1.Method02316();
			transform33.rotation = monoBehaviour089_1.Method02311();
		}
	}

	public void Method02168(Vector3 vector3_252, Class012 class012_59)
	{
		Class315 class315_21 = Method02695().Method03553();
		class315_21.Method05060(vector3_252);
		class315_21.Method05060(class012_59);
		Method02695().Method01184("PhotonForce", PhotonTargets.MasterClient, class315_21);
	}

	private void Awake()
	{
		Method02695().Method06029(this);
		transform33 = base.transform;
	}

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Method01224()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	private void Start()
	{
		Method02695().Method03784("PhotonForce", Method02172);
	}

	private void Method00394()
	{
		Method02699().Method03784("WaitPlayer", Method02172);
	}

	public Class012 Method02169()
	{
		return class012_4;
	}

	private void FixedUpdate()
	{
		if (Method02695().Method06020())
		{
			number195 += Time.deltaTime;
		}
	}

	public Class012 Method02170()
	{
		return class012_4;
	}

	private void Method02171()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	[Attribute012]
	private void Method02172(Class067 class067_27)
	{
		Vector3 force = class067_27.Method01682();
		Class012 class012_189 = Class012.Method00589(class067_27.Method01687());
		if (class067_27.Method01684() + 0.5 > Class033.Method01119())
		{
			class012_4 = class012_189;
			rigidbody3.AddForce(force);
		}
	}
}
