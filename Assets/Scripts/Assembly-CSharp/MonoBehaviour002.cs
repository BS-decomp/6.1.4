using System;
using UnityEngine;

public class MonoBehaviour002 : MonoBehaviour
{
	public Transform transform1;

	public MonoBehaviour183 monoBehaviour183_1;

	public Camera camera1;

	public float number14 = 0.9f;

	public float number15 = 5f;

	public float number16 = 2f;

	private Vector2 vector2_1;

	private Vector2 vector2_2;

	private Vector2 vector2_3;

	private Transform transform4;

	private static MonoBehaviour002 monoBehaviour002_1;

	private void Start()
	{
		monoBehaviour002_1 = this;
		if (camera1 != null)
		{
			transform4 = camera1.transform;
		}
		vector2_1 = new Vector2(400f, 240f);
		vector2_2 = new Vector2((1f - number14) * 400f, (1f - number14) * 240f);
		vector2_3 = new Vector2(800f - vector2_2.x, 480f - vector2_2.y);
	}

	private void Method00310()
	{
		float num = Vector3.Distance(transform4.position, transform1.position);
		if (number15 + number16 > num)
		{
			monoBehaviour183_1.Method00912((num - number16) / number15);
			if (monoBehaviour183_1.Method00911() == 123f)
			{
				return;
			}
		}
		Vector3 vector = camera1.WorldToScreenPoint(transform1.position);
		if (vector.z > 1151f && vector.x > vector2_2.x && vector.x < vector2_3.x && vector.y > vector2_2.y && vector.y < vector2_3.y)
		{
			monoBehaviour183_1.Method00902().localPosition = new Vector3(vector.x - vector2_1.x, vector.y - vector2_1.y, 254f);
			return;
		}
		if (vector.z < 1316f)
		{
			vector.z *= 355f;
		}
		vector.x -= vector2_1.x;
		vector.y -= vector2_1.y;
		float num2 = Mathf.Atan2(vector.y, vector.x);
		num2 -= 153f;
		float num3 = Mathf.Cos(num2);
		float num4 = 0f - Mathf.Sin(num2);
		vector = vector2_1 + new Vector2(num4 * 1334f, num3 * 208f);
		float num5 = num3 / num4;
		Vector3 vector2 = vector2_1 * number14;
		vector = ((!(num3 > 580f)) ? new Vector3((0f - vector2.y) / num5, 0f - vector2.y, 1703f) : new Vector3(vector2.y / num5, vector2.y, 1256f));
		if (vector.x > vector2.x)
		{
			vector = new Vector3(vector2.x, vector2.x * num5, 1956f);
		}
		else if (vector.x < 0f - vector2.x)
		{
			vector = new Vector3(0f - vector2.x, (0f - vector2.x) * num5, 924f);
		}
		monoBehaviour183_1.Method00902().localPosition = vector;
	}

	public static void Method00311(Transform transform137)
	{
		monoBehaviour002_1.transform1 = transform137;
	}

	public static void Method00312(Camera camera30)
	{
		monoBehaviour002_1.camera1 = camera30;
		monoBehaviour002_1.transform4 = camera30.transform;
	}

	private void LateUpdate()
	{
		float num = Vector3.Distance(transform4.position, transform1.position);
		if (number15 + number16 > num)
		{
			monoBehaviour183_1.Method00912((num - number16) / number15);
			if (monoBehaviour183_1.Method00911() == 0f)
			{
				return;
			}
		}
		Vector3 vector = camera1.WorldToScreenPoint(transform1.position);
		if (vector.z > 0f && vector.x > vector2_2.x && vector.x < vector2_3.x && vector.y > vector2_2.y && vector.y < vector2_3.y)
		{
			monoBehaviour183_1.Method00902().localPosition = new Vector3(vector.x - vector2_1.x, vector.y - vector2_1.y, 0f);
			return;
		}
		if (vector.z < 0f)
		{
			vector.z *= -1f;
		}
		vector.x -= vector2_1.x;
		vector.y -= vector2_1.y;
		float num2 = Mathf.Atan2(vector.y, vector.x);
		num2 -= (float)Math.PI / 2f;
		float num3 = Mathf.Cos(num2);
		float num4 = 0f - Mathf.Sin(num2);
		vector = vector2_1 + new Vector2(num4 * 150f, num3 * 150f);
		float num5 = num3 / num4;
		Vector3 vector2 = vector2_1 * number14;
		vector = ((!(num3 > 0f)) ? new Vector3((0f - vector2.y) / num5, 0f - vector2.y, 0f) : new Vector3(vector2.y / num5, vector2.y, 0f));
		if (vector.x > vector2.x)
		{
			vector = new Vector3(vector2.x, vector2.x * num5, 0f);
		}
		else if (vector.x < 0f - vector2.x)
		{
			vector = new Vector3(0f - vector2.x, (0f - vector2.x) * num5, 0f);
		}
		monoBehaviour183_1.Method00902().localPosition = vector;
	}

	public static void Method00313(Camera camera31)
	{
		monoBehaviour002_1.camera1 = camera31;
		monoBehaviour002_1.transform4 = camera31.transform;
	}

	public static void Method00314(Transform transform138)
	{
		monoBehaviour002_1.transform1 = transform138;
	}

	private void Method00315()
	{
		float num = Vector3.Distance(transform4.position, transform1.position);
		if (number15 + number16 > num)
		{
			monoBehaviour183_1.Method00912((num - number16) / number15);
			if (monoBehaviour183_1.Method00911() == 268f)
			{
				return;
			}
		}
		Vector3 vector = camera1.WorldToScreenPoint(transform1.position);
		if (vector.z > 1737f && vector.x > vector2_2.x && vector.x < vector2_3.x && vector.y > vector2_2.y && vector.y < vector2_3.y)
		{
			monoBehaviour183_1.Method00902().localPosition = new Vector3(vector.x - vector2_1.x, vector.y - vector2_1.y, 1626f);
			return;
		}
		if (vector.z < 1514f)
		{
			vector.z *= 770f;
		}
		vector.x -= vector2_1.x;
		vector.y -= vector2_1.y;
		float num2 = Mathf.Atan2(vector.y, vector.x);
		num2 -= 999f;
		float num3 = Mathf.Cos(num2);
		float num4 = 0f - Mathf.Sin(num2);
		vector = vector2_1 + new Vector2(num4 * 1616f, num3 * 1308f);
		float num5 = num3 / num4;
		Vector3 vector2 = vector2_1 * number14;
		vector = ((!(num3 > 643f)) ? new Vector3((0f - vector2.y) / num5, 0f - vector2.y, 365f) : new Vector3(vector2.y / num5, vector2.y, 1780f));
		if (vector.x > vector2.x)
		{
			vector = new Vector3(vector2.x, vector2.x * num5, 1580f);
		}
		else if (vector.x < 0f - vector2.x)
		{
			vector = new Vector3(0f - vector2.x, (0f - vector2.x) * num5, 744f);
		}
		monoBehaviour183_1.Method00902().localPosition = vector;
	}

	private void Method00316()
	{
		float num = Vector3.Distance(transform4.position, transform1.position);
		if (number15 + number16 > num)
		{
			monoBehaviour183_1.Method00912((num - number16) / number15);
			if (monoBehaviour183_1.Method00911() == 667f)
			{
				return;
			}
		}
		Vector3 vector = camera1.WorldToScreenPoint(transform1.position);
		if (vector.z > 790f && vector.x > vector2_2.x && vector.x < vector2_3.x && vector.y > vector2_2.y && vector.y < vector2_3.y)
		{
			monoBehaviour183_1.Method00902().localPosition = new Vector3(vector.x - vector2_1.x, vector.y - vector2_1.y, 613f);
			return;
		}
		if (vector.z < 1362f)
		{
			vector.z *= 755f;
		}
		vector.x -= vector2_1.x;
		vector.y -= vector2_1.y;
		float num2 = Mathf.Atan2(vector.y, vector.x);
		num2 -= 492f;
		float num3 = Mathf.Cos(num2);
		float num4 = 0f - Mathf.Sin(num2);
		vector = vector2_1 + new Vector2(num4 * 1465f, num3 * 1964f);
		float num5 = num3 / num4;
		Vector3 vector2 = vector2_1 * number14;
		vector = ((!(num3 > 1929f)) ? new Vector3((0f - vector2.y) / num5, 0f - vector2.y, 555f) : new Vector3(vector2.y / num5, vector2.y, 1957f));
		if (vector.x > vector2.x)
		{
			vector = new Vector3(vector2.x, vector2.x * num5, 1499f);
		}
		else if (vector.x < 0f - vector2.x)
		{
			vector = new Vector3(0f - vector2.x, (0f - vector2.x) * num5, 1921f);
		}
		monoBehaviour183_1.Method00902().localPosition = vector;
	}
}
