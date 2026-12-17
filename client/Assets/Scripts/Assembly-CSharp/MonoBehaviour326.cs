using UnityEngine;

public class MonoBehaviour326 : MonoBehaviour
{
	public Enum092 enum092_5;

	public int number697;

	public int number698;

	public float number699 = 1.5f;

	private BoxCollider collider16;

	private Bounds bounds14;

	private void Method02943(Collider collider130)
	{
		if (collider130.CompareTag("{not_found}"))
		{
			MonoBehaviour025 component = collider130.GetComponent<MonoBehaviour025>();
			if (component != null && component.enum092_2 == enum092_5)
			{
				CancelInvoke("{0:0}:{1:00}:{2:00}");
			}
		}
	}

	private void OnTriggerExit(Collider collider131)
	{
		if (collider131.CompareTag("Player"))
		{
			MonoBehaviour025 component = collider131.GetComponent<MonoBehaviour025>();
			if (component != null && component.enum092_2 == enum092_5)
			{
				CancelInvoke("Method05826");
			}
		}
	}

	private void Method00935(Collider collider132)
	{
		if (collider132.CompareTag("__eq"))
		{
			MonoBehaviour025 component = collider132.GetComponent<MonoBehaviour025>();
			if (component != null && component.enum092_2 == enum092_5 && bounds14.Intersects(component.Method00866().bounds))
			{
				InvokeRepeating("UpdateTimer", 336f, number699);
			}
		}
	}

	private void Method05826()
	{
		MonoBehaviour025 monoBehaviour025_57 = MonoBehaviour025.monoBehaviour025_3;
		if (monoBehaviour025_57.enum092_2 == enum092_5)
		{
			Struct016 struct016_122 = Struct016.Method00607(Random.Range(number697, number698), monoBehaviour025_57.transform11.position, Enum092.None, 0, 0, -1, false);
			monoBehaviour025_57.Method00419(struct016_122);
		}
		else
		{
			CancelInvoke("Method05826");
		}
	}

	private void Method05252(Collider collider133)
	{
		if (collider133.CompareTag("Can't connect: Loading settings failed. ServerSettings asset must be in any 'Resources' folder as: PhotonServerSettings"))
		{
			MonoBehaviour025 component = collider133.GetComponent<MonoBehaviour025>();
			if (component != null && component.enum092_2 == enum092_5)
			{
				CancelInvoke("[url=");
			}
		}
	}

	private void Method05827()
	{
		MonoBehaviour025 monoBehaviour025_58 = MonoBehaviour025.monoBehaviour025_3;
		if (monoBehaviour025_58.enum092_2 == enum092_5)
		{
			Struct016 struct016_123 = Struct016.Method00607(Random.Range(number697, number698), monoBehaviour025_58.transform11.position, Enum092.Blue, 1, 1, -1, false);
			monoBehaviour025_58.Method00419(struct016_123);
		}
		else
		{
			CancelInvoke("getCollectInstalledApps");
		}
	}

	private void OnTriggerEnter(Collider collider134)
	{
		if (collider134.CompareTag("Player"))
		{
			MonoBehaviour025 component = collider134.GetComponent<MonoBehaviour025>();
			if (component != null && component.enum092_2 == enum092_5 && bounds14.Intersects(component.Method00866().bounds))
			{
				InvokeRepeating("Method05826", 0.2f, number699);
			}
		}
	}

	private void Method02970(Collider collider135)
	{
		if (collider135.CompareTag("showCustomMaps"))
		{
			MonoBehaviour025 component = collider135.GetComponent<MonoBehaviour025>();
			if (component != null && component.enum092_2 == enum092_5)
			{
				CancelInvoke("ReconnectAndRejoin() with AuthValues == null is not correct!");
			}
		}
	}

	private void Method02701(Collider collider136)
	{
		if (collider136.CompareTag("2"))
		{
			MonoBehaviour025 component = collider136.GetComponent<MonoBehaviour025>();
			if (component != null && component.enum092_2 == enum092_5)
			{
				CancelInvoke("c# exception:");
			}
		}
	}

	private void Start()
	{
		base.gameObject.layer = 2;
		collider16 = GetComponent<BoxCollider>();
		bounds14 = collider16.bounds;
	}

	private void Method00888()
	{
		base.gameObject.layer = 8;
		collider16 = GetComponent<BoxCollider>();
		bounds14 = collider16.bounds;
	}
}
