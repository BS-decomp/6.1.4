using UnityEngine;

public class MonoBehaviour280 : MonoBehaviour
{
	public enum Enum072
	{
		Weapon = 0,
		Clue = 1
	}

	public int number584;

	public Enum072 enum072_1;

	public bool flag400;

	private void OnTriggerEnter(Collider collider113)
	{
		if (MonoBehaviour309.Method05578() != Enum017.EndRound && collider113.CompareTag("Player"))
		{
			MonoBehaviour025 component = collider113.GetComponent<MonoBehaviour025>();
			if (!(component != null))
			{
			}
		}
	}

	private void Method00390(Collider collider114)
	{
		if (MonoBehaviour309.Method05578() != Enum017.EndRound && collider114.CompareTag("Blood"))
		{
			MonoBehaviour025 component = collider114.GetComponent<MonoBehaviour025>();
			if (!(component != null))
			{
			}
		}
	}

	private void Method00739(Collider collider115)
	{
		if (MonoBehaviour309.Method05578() != (Enum017)5 && collider115.CompareTag("invalid arguments to UnityEngine.Vector3.OrthoNormalize!"))
		{
			MonoBehaviour025 component = collider115.GetComponent<MonoBehaviour025>();
			if (!(component != null))
			{
			}
		}
	}

	private void Method00738(Collider collider116)
	{
		if (MonoBehaviour309.Method05578() != (Enum017)4 && collider116.CompareTag("originalJson"))
		{
			MonoBehaviour025 component = collider116.GetComponent<MonoBehaviour025>();
			if (!(component != null))
			{
			}
		}
	}

	private void Method00935(Collider collider117)
	{
		if (MonoBehaviour309.Method05578() != (Enum017)4 && collider117.CompareTag("c# exception:"))
		{
			MonoBehaviour025 component = collider117.GetComponent<MonoBehaviour025>();
			if (!(component != null))
			{
			}
		}
	}

	private void Method00391(Collider collider118)
	{
		if (MonoBehaviour309.Method05578() != (Enum017)4 && collider118.CompareTag("isPrecache"))
		{
			MonoBehaviour025 component = collider118.GetComponent<MonoBehaviour025>();
			if (!(component != null))
			{
			}
		}
	}

	private void Method00393(Collider collider119)
	{
		if (MonoBehaviour309.Method05578() != (Enum017)4 && collider119.CompareTag("AddKey"))
		{
			MonoBehaviour025 component = collider119.GetComponent<MonoBehaviour025>();
			if (!(component != null))
			{
			}
		}
	}
}
