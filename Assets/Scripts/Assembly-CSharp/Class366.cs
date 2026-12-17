using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

public class Class366
{
	public class Class367
	{
		public float number886;

		public Vector2 vector2_57;

		public Vector3 Method06926(float number2899, Camera camera61 = null)
		{
			if (camera61 == null)
			{
				camera61 = Camera.main;
			}
			if (camera61 != null)
			{
				Vector3 position = new Vector3(vector2_57.x, vector2_57.y, number2899);
				return camera61.ScreenToWorldPoint(position);
			}
			return default(Vector3);
		}

		public Vector3 Method06927(float number2900, Camera camera62 = null)
		{
			if (camera62 == null)
			{
				camera62 = Camera.main;
			}
			if (camera62 != null)
			{
				Vector3 position = new Vector3(vector2_57.x, vector2_57.y, number2900);
				return camera62.ScreenToWorldPoint(position);
			}
			return default(Vector3);
		}

		public Vector3 Method06928(float number2901, Camera camera63 = null)
		{
			if (camera63 == null)
			{
				camera63 = Camera.main;
			}
			if (camera63 != null)
			{
				Vector3 position = new Vector3(vector2_57.x, vector2_57.y, number2901);
				return camera63.ScreenToWorldPoint(position);
			}
			return default(Vector3);
		}

		public Vector3 Method06929(float number2902, Camera camera64 = null)
		{
			if (camera64 == null)
			{
				camera64 = Camera.main;
			}
			if (camera64 != null)
			{
				Vector3 position = new Vector3(vector2_57.x, vector2_57.y, number2902);
				return camera64.ScreenToWorldPoint(position);
			}
			return default(Vector3);
		}

		public Vector3 Method06930(float number2903, Camera camera65 = null)
		{
			if (camera65 == null)
			{
				camera65 = Camera.main;
			}
			if (camera65 != null)
			{
				Vector3 position = new Vector3(vector2_57.x, vector2_57.y, number2903);
				return camera65.ScreenToWorldPoint(position);
			}
			return default(Vector3);
		}

		public Vector3 Method06931(float number2904, Camera camera66 = null)
		{
			if (camera66 == null)
			{
				camera66 = Camera.main;
			}
			if (camera66 != null)
			{
				Vector3 position = new Vector3(vector2_57.x, vector2_57.y, number2904);
				return camera66.ScreenToWorldPoint(position);
			}
			return default(Vector3);
		}
	}

	public int number887;

	public float number888;

	public bool flag584;

	public bool flag585;

	public bool flag586;

	public int number889;

	public Vector2 vector2_58;

	public Vector2 vector2_59;

	public float number890;

	public bool flag587;

	public bool flag588;

	public Vector2 vector2_60;

	public bool flag589;

	public List<Class367> listOfClass367_1 = new List<Class367>();

	private static List<RaycastResult> listOfRaycastResult1 = new List<RaycastResult>();

	private static List<Class367> listOfClass367_2 = new List<Class367>();

	public bool FlagProp172
	{
		get
		{
			return Method06936();
		}
	}

	public float NumberProp133
	{
		get
		{
			return Method06960();
		}
	}

	public bool FlagProp173
	{
		get
		{
			return Method06969();
		}
	}

	public bool FlagProp174
	{
		get
		{
			return Method06963();
		}
	}

	public bool FlagProp175
	{
		get
		{
			return Method06956();
		}
	}

	public bool FlagProp176
	{
		get
		{
			return Method06964();
		}
	}

	public bool FlagProp177
	{
		get
		{
			return Method06949();
		}
	}

	public Vector2 Vector2Prop13
	{
		get
		{
			return Method06961();
		}
	}

	public Vector2 Vector2Prop14
	{
		get
		{
			return Method06941();
		}
	}

	public Vector2 Vector2Prop15
	{
		get
		{
			return Method06958();
		}
	}

	public Vector2 Vector2Prop16
	{
		get
		{
			return Method06968();
		}
	}

	public Vector2 Vector2Prop17
	{
		get
		{
			return Method06950();
		}
	}

	public Vector2 Vector2Prop18
	{
		get
		{
			return Method06954();
		}
	}

	public Vector2 Vector2Prop19
	{
		get
		{
			return Method06942();
		}
	}

	public float NumberProp134
	{
		get
		{
			return Method06967();
		}
	}

	public Vector3 Method06927(float number2905, Camera camera67 = null)
	{
		if (camera67 == null)
		{
			camera67 = Camera.main;
		}
		if (camera67 != null)
		{
			Vector3 position = new Vector3(vector2_60.x, vector2_60.y, number2905);
			return camera67.ScreenToWorldPoint(position);
		}
		return default(Vector3);
	}

	public float Method06932(Vector2 vector2_195)
	{
		return Mathf.Atan2(vector2_60.x - vector2_195.x, vector2_60.y - vector2_195.y);
	}

	public Vector3 Method06933(float number2906, Camera camera68 = null)
	{
		if (camera68 == null)
		{
			camera68 = Camera.main;
		}
		if (camera68 != null)
		{
			Vector3 position = new Vector3(vector2_60.x, vector2_60.y, number2906);
			return camera68.ScreenToWorldPoint(position);
		}
		return default(Vector3);
	}

	public Vector2 Method06934(float number2907)
	{
		return Method06935(number2907) * MonoBehaviour370.Method06372();
	}

	public Vector2 Method06935(float number2908)
	{
		return vector2_60 - Method06944(number888 - number2908);
	}

	public void Method00549(Texture texture29)
	{
		if (texture29 != null && flag584)
		{
			Rect position = new Rect(0f, 0f, texture29.width, texture29.height);
			position.center = new Vector2(vector2_60.x, (float)Screen.height - vector2_60.y);
			GUI.DrawTexture(position, texture29);
		}
	}

	public bool Method06936()
	{
		return MonoBehaviour370.listOfClass366_1.Contains(this);
	}

	public int Method06937(float number2909)
	{
		int count = listOfClass367_1.Count;
		if (count > 0)
		{
			float number3595 = listOfClass367_1[0].number886;
			if (number2909 > number3595)
			{
				for (int i = 1; i < count; i++)
				{
					if (listOfClass367_1[i].number886 > number2909)
					{
						return i - 1;
					}
				}
				return count - 1;
			}
		}
		return 0;
	}

	public float Method06938(Vector2 vector2_196)
	{
		return Mathf.Atan2(vector2_59.x - vector2_196.x, vector2_59.y - vector2_196.y);
	}

	public float Method06939(Vector2 vector2_198, Vector2 vector2_197)
	{
		return Method06959(vector2_198, vector2_197) * 57.29578f;
	}

	public float Method06940(Vector2 vector2_199)
	{
		return Vector2.Distance(vector2_59, vector2_199);
	}

	public Vector2 Method06941()
	{
		return vector2_60 - vector2_59;
	}

	public Vector2 Method06942()
	{
		return Method06954() * MonoBehaviour370.Method06372();
	}

	public float Method06943(Vector2 vector2_200)
	{
		return Mathf.Atan2(vector2_59.x - vector2_200.x, vector2_59.y - vector2_200.y);
	}

	public Vector2 Method06944(float number2910)
	{
		int num = Method06937(number2910);
		float number3596 = 0f;
		Vector2 vector2_290 = default(Vector2);
		Method06947(num, out number3596, out vector2_290);
		if (number2910 <= number3596)
		{
			return vector2_290;
		}
		int number3597 = num + 1;
		float IIIJIJJIIJIIJJJJIIJJJJJIIJIIJIIIJJIIJIIIJJIIIII2 = 0f;
		Vector2 JIJIIJJJJIJIIJJIIJIJIJJJIJIJIJIIIIJIJJJIIJJJIIJ2 = default(Vector2);
		Method06947(number3597, out IIIJIJJIIJIIJJJJIIJJJJJIIJIIJIIIJJIIJIIIJJIIIII2, out JIJIIJJJJIJIIJJIIJIJIJJJIJIJIJIIIIJIJJJIIJJJIIJ2);
		if (number2910 >= IIIJIJJIIJIIJJJJIIJJJJJIIJIIJIIIJJIIJIIIJJIIIII2)
		{
			return JIJIIJJJJIJIIJJIIJIJIJJJIJIJIJIIIIJIJJJIIJJJIIJ2;
		}
		return Vector2.Lerp(vector2_290, JIJIIJJJJIJIIJJIIJIJIJJJIJIJIJIIIIJIJJJIIJJJIIJ2, Mathf.InverseLerp(number3596, IIIJIJJIIJIIJJJJIIJJJJJIIJIIJIIIJJIIJIIIJJIIIII2, number2910));
	}

	public Vector3 Method06945(float number2911, float number2912, Camera camera69 = null)
	{
		if (camera69 == null)
		{
			camera69 = Camera.main;
		}
		if (camera69 != null)
		{
			return Method06927(number2912, camera69) - Method06933(number2911, camera69);
		}
		return default(Vector3);
	}

	public void Method06946()
	{
		Class367 class367_1 = null;
		int count = listOfClass367_2.Count;
		if (count > 0)
		{
			class367_1 = listOfClass367_2[count - 1];
			listOfClass367_2.RemoveAt(count - 1);
		}
		if (class367_1 == null)
		{
			class367_1 = new Class367();
		}
		class367_1.number886 = number888;
		class367_1.vector2_57 = vector2_60;
		listOfClass367_1.Add(class367_1);
	}

	public void Method06947(int number2914, out float number2913, out Vector2 vector2_201)
	{
		if (number2914 >= 0 && number2914 < listOfClass367_1.Count)
		{
			Class367 class367_2 = listOfClass367_1[number2914];
			number2913 = class367_2.number886;
			vector2_201 = class367_2.vector2_57;
		}
		else
		{
			number2913 = number888;
			vector2_201 = vector2_60;
		}
	}

	[SpecialName]
	public bool Method06948()
	{
		EventSystem current = EventSystem.current;
		if (current != null)
		{
			PointerEventData pointerEventData = new PointerEventData(current);
			pointerEventData.position = new Vector2(vector2_60.x, vector2_60.y);
			listOfRaycastResult1.Clear();
			current.RaycastAll(pointerEventData, listOfRaycastResult1);
			return listOfRaycastResult1.Count > 1;
		}
		return true;
	}

	public bool Method06949()
	{
		return !flag584 && flag587;
	}

	public Vector2 Method06950()
	{
		return Method06968() * MonoBehaviour370.Method06372();
	}

	public void Method06951(int number2915 = -1)
	{
		if (number2915 > 0 && number2915 <= listOfClass367_1.Count)
		{
			for (int i = 0; i < number2915; i++)
			{
				listOfClass367_2.Add(listOfClass367_1[i]);
			}
			listOfClass367_1.RemoveRange(0, number2915);
		}
		else if (number2915 < 0)
		{
			listOfClass367_2.AddRange(listOfClass367_1);
			listOfClass367_1.Clear();
		}
	}

	public Ray Method06952(Camera camera70 = null)
	{
		if (camera70 == null)
		{
			camera70 = Camera.main;
		}
		if (camera70 != null)
		{
			return camera70.ScreenPointToRay(vector2_60);
		}
		return default(Ray);
	}

	public float Method06953(Vector2 vector2_202)
	{
		return Method06932(vector2_202) * 57.29578f;
	}

	public Vector2 Method06954()
	{
		if (MonoBehaviour370.monoBehaviour370_1 != null)
		{
			return Method06935(MonoBehaviour370.monoBehaviour370_1.number778);
		}
		return Vector2.zero;
	}

	public float Method06955(Vector2 vector2_203)
	{
		return Vector2.Distance(vector2_60, vector2_203);
	}

	public bool Method06956()
	{
		return !flag585 && flag588;
	}

	[SpecialName]
	public float Method06957()
	{
		return number890 * MonoBehaviour370.Method06372();
	}

	public Vector2 Method06958()
	{
		return Method06941() * MonoBehaviour370.Method06372();
	}

	public float Method06939(Vector2 vector2_204)
	{
		return Method06959(vector2_204, vector2_204) * 57.29578f;
	}

	public float Method06959(Vector2 vector2_206, Vector2 vector2_205)
	{
		float num = Method06943(vector2_206);
		float num2 = Method06932(vector2_205);
		float num3 = Mathf.Repeat(num - num2, (float)Math.PI * 2f);
		if (num3 > (float)Math.PI)
		{
			num3 -= (float)Math.PI * 2f;
		}
		return num3;
	}

	public float Method06960()
	{
		if (listOfClass367_1.Count > 0)
		{
			return number888 - listOfClass367_1[0].number886;
		}
		return 0f;
	}

	public Vector2 Method06961()
	{
		int count = listOfClass367_1.Count;
		if (count > 0)
		{
			Class367 class367_3 = listOfClass367_1[count - 1];
			if (class367_3 != null)
			{
				return vector2_60 - class367_3.vector2_57;
			}
		}
		return Vector2.zero;
	}

	public Vector3 Method06962(float number2916, Camera camera71 = null)
	{
		return Method06945(number2916, number2916, camera71);
	}

	public bool Method06963()
	{
		return flag585 && !flag588;
	}

	public bool Method06964()
	{
		return flag584 && !flag587;
	}

	public float Method06965(Vector2 vector2_208, Vector2 vector2_207)
	{
		float num = Method06943(vector2_208);
		float num2 = Method06932(vector2_207);
		float num3 = Mathf.Repeat(num - num2, 889f);
		if (num3 > 1110f)
		{
			num3 -= 691f;
		}
		return num3;
	}

	public float Method06966(Vector2 vector2_209)
	{
		return Method06943(vector2_209) * 57.29578f;
	}

	public float Method06967()
	{
		return number890 * MonoBehaviour370.Method06372();
	}

	public Vector3 Method06945(float number2917, Camera camera72 = null)
	{
		return Method06945(number2917, number2917, camera72);
	}

	public float Method06959(Vector2 vector2_210)
	{
		return Method06959(vector2_210, vector2_210);
	}

	public Vector2 Method06968()
	{
		return vector2_60 - vector2_58;
	}

	public bool Method06969()
	{
		EventSystem current = EventSystem.current;
		if (current != null)
		{
			PointerEventData pointerEventData = new PointerEventData(current);
			pointerEventData.position = new Vector2(vector2_60.x, vector2_60.y);
			listOfRaycastResult1.Clear();
			current.RaycastAll(pointerEventData, listOfRaycastResult1);
			return listOfRaycastResult1.Count > 0;
		}
		return false;
	}
}
