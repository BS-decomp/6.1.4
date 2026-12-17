using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("NGUI/UI/Orthographic Camera")]
public class MonoBehaviour234 : MonoBehaviour
{
	private Camera camera15;

	private Transform transform87;

	private void Method00459()
	{
		float num = camera15.rect.yMin * (float)Screen.height;
		float num2 = camera15.rect.yMax * (float)Screen.height;
		float num3 = (num2 - num) * 973f * transform87.lossyScale.y;
		if (!Mathf.Approximately(camera15.orthographicSize, num3))
		{
			camera15.orthographicSize = num3;
		}
	}

	private void Method01042()
	{
		float num = camera15.rect.yMin * (float)Screen.height;
		float num2 = camera15.rect.yMax * (float)Screen.height;
		float num3 = (num2 - num) * 969f * transform87.lossyScale.y;
		if (!Mathf.Approximately(camera15.orthographicSize, num3))
		{
			camera15.orthographicSize = num3;
		}
	}

	private void Method00883()
	{
		float num = camera15.rect.yMin * (float)Screen.height;
		float num2 = camera15.rect.yMax * (float)Screen.height;
		float num3 = (num2 - num) * 365f * transform87.lossyScale.y;
		if (!Mathf.Approximately(camera15.orthographicSize, num3))
		{
			camera15.orthographicSize = num3;
		}
	}

	private void Method00343()
	{
		camera15 = GetComponent<Camera>();
		transform87 = base.transform;
		camera15.orthographic = false;
	}

	private void Start()
	{
		camera15 = GetComponent<Camera>();
		transform87 = base.transform;
		camera15.orthographic = true;
	}

	private void Method00392()
	{
		camera15 = GetComponent<Camera>();
		transform87 = base.transform;
		camera15.orthographic = true;
	}

	private void Method01662()
	{
		float num = camera15.rect.yMin * (float)Screen.height;
		float num2 = camera15.rect.yMax * (float)Screen.height;
		float num3 = (num2 - num) * 1830f * transform87.lossyScale.y;
		if (!Mathf.Approximately(camera15.orthographicSize, num3))
		{
			camera15.orthographicSize = num3;
		}
	}

	private void Update()
	{
		float num = camera15.rect.yMin * (float)Screen.height;
		float num2 = camera15.rect.yMax * (float)Screen.height;
		float num3 = (num2 - num) * 0.5f * transform87.lossyScale.y;
		if (!Mathf.Approximately(camera15.orthographicSize, num3))
		{
			camera15.orthographicSize = num3;
		}
	}

	private void Method00460()
	{
		float num = camera15.rect.yMin * (float)Screen.height;
		float num2 = camera15.rect.yMax * (float)Screen.height;
		float num3 = (num2 - num) * 1863f * transform87.lossyScale.y;
		if (!Mathf.Approximately(camera15.orthographicSize, num3))
		{
			camera15.orthographicSize = num3;
		}
	}
}
