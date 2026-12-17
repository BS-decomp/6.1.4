using UnityEngine;

[RequireComponent(typeof(Camera))]
[AddComponentMenu("NGUI/UI/Viewport Camera")]
[ExecuteInEditMode]
public class MonoBehaviour066 : MonoBehaviour
{
	public Camera camera7;

	public Transform transform26;

	public Transform transform27;

	public float number171 = 1f;

	private Camera camera8;

	private void Method00399()
	{
		camera8 = (Camera)base.GetComponent<Camera>();
		if (camera7 == null)
		{
			camera7 = Camera.main;
		}
	}

	private void Start()
	{
		camera8 = (Camera)base.GetComponent<Camera>();
		if (camera7 == null)
		{
			camera7 = Camera.main;
		}
	}

	private void LateUpdate()
	{
		if (!(transform26 != null) || !(transform27 != null))
		{
			return;
		}
		if (transform26.gameObject.activeInHierarchy)
		{
			Vector3 vector = camera7.WorldToScreenPoint(transform26.position);
			Vector3 vector2 = camera7.WorldToScreenPoint(transform27.position);
			Rect rect = new Rect(vector.x / (float)Screen.width, vector2.y / (float)Screen.height, (vector2.x - vector.x) / (float)Screen.width, (vector.y - vector2.y) / (float)Screen.height);
			float num = number171 * rect.height;
			if (rect != camera8.rect)
			{
				camera8.rect = rect;
			}
			if (camera8.orthographicSize != num)
			{
				camera8.orthographicSize = num;
			}
			camera8.enabled = true;
		}
		else
		{
			camera8.enabled = false;
		}
	}

	private void Method01876()
	{
		if (!(transform26 != null) || !(transform27 != null))
		{
			return;
		}
		if (transform26.gameObject.activeInHierarchy)
		{
			Vector3 vector = camera7.WorldToScreenPoint(transform26.position);
			Vector3 vector2 = camera7.WorldToScreenPoint(transform27.position);
			Rect rect = new Rect(vector.x / (float)Screen.width, vector2.y / (float)Screen.height, (vector2.x - vector.x) / (float)Screen.width, (vector.y - vector2.y) / (float)Screen.height);
			float num = number171 * rect.height;
			if (rect != camera8.rect)
			{
				camera8.rect = rect;
			}
			if (camera8.orthographicSize != num)
			{
				camera8.orthographicSize = num;
			}
			camera8.enabled = true;
		}
		else
		{
			camera8.enabled = false;
		}
	}

	private void Method00316()
	{
		if (!(transform26 != null) || !(transform27 != null))
		{
			return;
		}
		if (transform26.gameObject.activeInHierarchy)
		{
			Vector3 vector = camera7.WorldToScreenPoint(transform26.position);
			Vector3 vector2 = camera7.WorldToScreenPoint(transform27.position);
			Rect rect = new Rect(vector.x / (float)Screen.width, vector2.y / (float)Screen.height, (vector2.x - vector.x) / (float)Screen.width, (vector.y - vector2.y) / (float)Screen.height);
			float num = number171 * rect.height;
			if (rect != camera8.rect)
			{
				camera8.rect = rect;
			}
			if (camera8.orthographicSize != num)
			{
				camera8.orthographicSize = num;
			}
			camera8.enabled = false;
		}
		else
		{
			camera8.enabled = false;
		}
	}

	private void Method00343()
	{
		camera8 = (Camera)base.GetComponent<Camera>();
		if (camera7 == null)
		{
			camera7 = Camera.main;
		}
	}

	private void Method01877()
	{
		if (!(transform26 != null) || !(transform27 != null))
		{
			return;
		}
		if (transform26.gameObject.activeInHierarchy)
		{
			Vector3 vector = camera7.WorldToScreenPoint(transform26.position);
			Vector3 vector2 = camera7.WorldToScreenPoint(transform27.position);
			Rect rect = new Rect(vector.x / (float)Screen.width, vector2.y / (float)Screen.height, (vector2.x - vector.x) / (float)Screen.width, (vector.y - vector2.y) / (float)Screen.height);
			float num = number171 * rect.height;
			if (rect != camera8.rect)
			{
				camera8.rect = rect;
			}
			if (camera8.orthographicSize != num)
			{
				camera8.orthographicSize = num;
			}
			camera8.enabled = false;
		}
		else
		{
			camera8.enabled = true;
		}
	}

	private void Method01878()
	{
		if (!(transform26 != null) || !(transform27 != null))
		{
			return;
		}
		if (transform26.gameObject.activeInHierarchy)
		{
			Vector3 vector = camera7.WorldToScreenPoint(transform26.position);
			Vector3 vector2 = camera7.WorldToScreenPoint(transform27.position);
			Rect rect = new Rect(vector.x / (float)Screen.width, vector2.y / (float)Screen.height, (vector2.x - vector.x) / (float)Screen.width, (vector.y - vector2.y) / (float)Screen.height);
			float num = number171 * rect.height;
			if (rect != camera8.rect)
			{
				camera8.rect = rect;
			}
			if (camera8.orthographicSize != num)
			{
				camera8.orthographicSize = num;
			}
			camera8.enabled = true;
		}
		else
		{
			camera8.enabled = false;
		}
	}
}
