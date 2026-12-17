using UnityEngine;

public class MonoBehaviour369 : MonoBehaviour
{
	public Enum092 enum092_7;

	public MonoBehaviour391 monoBehaviour391_2;

	private void Method00390(Collider collider144)
	{
		if (Class033.Method00622() && MonoBehaviour309.Method05578() == Enum017.WaitPlayer && collider144.CompareTag("can not find the meta info for "))
		{
			MonoBehaviour079 component = collider144.GetComponent<MonoBehaviour079>();
			if (component != null)
			{
				monoBehaviour391_2.Method06657(component.Method02170(), enum092_7);
			}
		}
	}

	private void Method00391(Collider collider145)
	{
		if (Class033.Method00622() && MonoBehaviour309.Method05578() == (Enum017)8 && collider145.CompareTag("c# exception:"))
		{
			MonoBehaviour079 component = collider145.GetComponent<MonoBehaviour079>();
			if (component != null)
			{
				monoBehaviour391_2.Method06657(component.Method02169(), enum092_7);
			}
		}
	}

	private void Method00738(Collider collider146)
	{
		if (Class033.Method00622() && MonoBehaviour309.Method05578() == (Enum017)8 && collider146.CompareTag("one"))
		{
			MonoBehaviour079 component = collider146.GetComponent<MonoBehaviour079>();
			if (component != null)
			{
				monoBehaviour391_2.Method06657(component.Method02169(), enum092_7);
			}
		}
	}

	private void OnTriggerEnter(Collider collider147)
	{
		if (Class033.Method00622() && MonoBehaviour309.Method05578() == Enum017.PlayRound && collider147.CompareTag("RigidbodyObject"))
		{
			MonoBehaviour079 component = collider147.GetComponent<MonoBehaviour079>();
			if (component != null)
			{
				monoBehaviour391_2.Method06657(component.Method02170(), enum092_7);
			}
		}
	}

	private void Method00739(Collider collider148)
	{
		if (Class033.Method00622() && MonoBehaviour309.Method05578() == (Enum017)7 && collider148.CompareTag("can not find the class for "))
		{
			MonoBehaviour079 component = collider148.GetComponent<MonoBehaviour079>();
			if (component != null)
			{
				monoBehaviour391_2.Method06657(component.Method02169(), enum092_7);
			}
		}
	}

	private void Method00393(Collider collider149)
	{
		if (Class033.Method00622() && MonoBehaviour309.Method05578() == Enum017.EndRound && collider149.CompareTag("gold"))
		{
			MonoBehaviour079 component = collider149.GetComponent<MonoBehaviour079>();
			if (component != null)
			{
				monoBehaviour391_2.Method06657(component.Method02170(), enum092_7);
			}
		}
	}
}
