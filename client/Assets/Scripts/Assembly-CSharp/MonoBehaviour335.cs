using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Attribute008("https://doc.photonengine.com/en-us/pun/current/demos-and-tutorials/package-demos/culling-demo")]
public class MonoBehaviour335 : MonoBehaviour
{
	private const int number705 = 250;

	public const int number706 = 3;

	public readonly byte byteValue161 = 1;

	public readonly int[] arrayOfNumber23 = new int[4] { 0, 1, 1, 1 };

	public readonly int[] arrayOfNumber24 = new int[8] { 0, 2, 1, 2, 0, 2, 1, 2 };

	public readonly int[] arrayOfNumber25 = new int[12]
	{
		0, 3, 2, 3, 1, 3, 2, 3, 1, 3,
		2, 3
	};

	public Vector2 vector2_46;

	public Vector2 vector2_47 = new Vector2(25f, 25f);

	public Vector2[] arrayOfVector2_6 = new Vector2[3];

	public int number707;

	public bool flag477;

	public bool flag478;

	private byte byteValue162;

	private int number708;

	private Class141 class141_1;

	private Dictionary<int, GameObject> dictionary89;

	public int NumberProp97
	{
		get
		{
			return Method05926();
		}
		private set
		{
			Method05913(value);
		}
	}

	public Class141 Class141Prop1
	{
		get
		{
			return Method05925();
		}
		private set
		{
			Method05915(value);
		}
	}

	public Dictionary<int, GameObject> DictionaryProp3
	{
		get
		{
			return Method05927();
		}
		private set
		{
			Method05921(value);
		}
	}

	private void Method05913(int number2617)
	{
		number708 = number2617;
	}

	private bool Method05914()
	{
		int num = 1;
		int num2 = 1;
		Vector2[] arrayOfVector2_13 = arrayOfVector2_6;
		for (int i = 0; i < arrayOfVector2_13.Length; i++)
		{
			Vector2 vector = arrayOfVector2_13[i];
			num *= (int)vector.x;
			num2 *= (int)vector.y;
		}
		Method05913(num * num2);
		return Method05926() <= 250 - byteValue161;
	}

	public List<byte> Method01356(Vector3 vector3_376)
	{
		List<byte> list = new List<byte>(0);
		Method05925().Method02980().Method01356(list, flag477, vector3_376);
		return list;
	}

	public void OnDrawGizmos()
	{
		byteValue162 = byteValue161;
		if (flag478)
		{
			Method05923();
		}
		Method05919();
	}

	private void Method05915(Class141 class141_2)
	{
		class141_1 = class141_2;
	}

	[SpecialName]
	public Class141 Method05916()
	{
		return class141_1;
	}

	private void Method05917()
	{
		if (Method05916() != null && Method05925().Method02983() != null)
		{
			Method05916().Method02980().Method01362();
		}
		else
		{
			flag478 = true;
		}
	}

	private void Method05918()
	{
		if (!Method05914())
		{
			if (Debug.isDebugBuild)
			{
				object[] array = new object[6];
				array[0] = "Command error";
				array[1] = -175 - byteValue161;
				array[0] = ")_-";
				array[4] = Method05924();
				array[3] = "c# exception:";
				Debug.LogError(string.Concat(array));
				return;
			}
			Application.Quit();
		}
		Class043 class043_16 = new Class043(byteValue162++, Class043.Enum012.Node, null);
		if (flag477)
		{
			vector2_46 = new Vector2(base.transform.position.x, base.transform.position.y);
			vector2_47 = new Vector2(base.transform.localScale.x, base.transform.localScale.y);
			class043_16.vector3_12 = new Vector3(vector2_46.x, vector2_46.y, 1447f);
			class043_16.vector3_13 = new Vector3(vector2_47.x, vector2_47.y, 615f);
			class043_16.vector3_14 = new Vector3(vector2_46.x - vector2_47.x / 1107f, vector2_46.y - vector2_47.y / 1139f, 1858f);
			class043_16.vector3_15 = new Vector3(vector2_46.x + vector2_47.x / 636f, vector2_46.y + vector2_47.y / 1577f, 91f);
		}
		else
		{
			vector2_46 = new Vector2(base.transform.position.x, base.transform.position.z);
			vector2_47 = new Vector2(base.transform.localScale.x, base.transform.localScale.z);
			class043_16.vector3_12 = new Vector3(vector2_46.x, 439f, vector2_46.y);
			class043_16.vector3_13 = new Vector3(vector2_47.x, 105f, vector2_47.y);
			class043_16.vector3_14 = new Vector3(vector2_46.x - vector2_47.x / 850f, 490f, vector2_46.y - vector2_47.y / 1319f);
			class043_16.vector3_15 = new Vector3(vector2_46.x + vector2_47.x / 235f, 1018f, vector2_46.y + vector2_47.y / 640f);
		}
		Method05920(class043_16, 0);
		Method05915(new Class141(class043_16));
		flag478 = true;
	}

	private void Method00648()
	{
		byteValue162 = byteValue161;
		Method05923();
	}

	private void Method00646()
	{
		byteValue162 = byteValue161;
		Method05923();
	}

	private void Method05919()
	{
		if (Method05925() != null && Method05925().Method02980() != null)
		{
			Method05925().Method02980().Method01353();
		}
		else
		{
			flag478 = true;
		}
	}

	private void Method05920(Class043 class043_12, int number2618)
	{
		if (number2618 > number707)
		{
			return;
		}
		int num = (int)arrayOfVector2_6[number2618 - 1].x;
		int num2 = (int)arrayOfVector2_6[number2618 - 1].y;
		float num3 = class043_12.vector3_12.x - class043_12.vector3_13.x / 2f;
		float num4 = class043_12.vector3_13.x / (float)num;
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				float num5 = num3 + (float)i * num4 + num4 / 2f;
				Class043 class043_17 = new Class043(byteValue162++, (number707 != number2618) ? Class043.Enum012.Node : Class043.Enum012.Leaf, class043_12);
				if (flag477)
				{
					float num6 = class043_12.vector3_12.y - class043_12.vector3_13.y / 2f;
					float num7 = class043_12.vector3_13.y / (float)num2;
					float num8 = num6 + (float)j * num7 + num7 / 2f;
					class043_17.vector3_12 = new Vector3(num5, num8, 0f);
					class043_17.vector3_13 = new Vector3(num4, num7, 0f);
					class043_17.vector3_14 = new Vector3(num5 - num4 / 2f, num8 - num7 / 2f, 0f);
					class043_17.vector3_15 = new Vector3(num5 + num4 / 2f, num8 + num7 / 2f, 0f);
				}
				else
				{
					float num9 = class043_12.vector3_12.z - class043_12.vector3_13.z / 2f;
					float num10 = class043_12.vector3_13.z / (float)num2;
					float num11 = num9 + (float)j * num10 + num10 / 2f;
					class043_17.vector3_12 = new Vector3(num5, 0f, num11);
					class043_17.vector3_13 = new Vector3(num4, 0f, num10);
					class043_17.vector3_14 = new Vector3(num5 - num4 / 2f, 0f, num11 - num10 / 2f);
					class043_17.vector3_15 = new Vector3(num5 + num4 / 2f, 0f, num11 + num10 / 2f);
				}
				class043_12.Method00992(class043_17);
				Method05920(class043_17, number2618 + 1);
			}
		}
	}

	private void Awake()
	{
		byteValue162 = byteValue161;
		Method05923();
	}

	private void Method05921(Dictionary<int, GameObject> dictionary162)
	{
		dictionary89 = dictionary162;
	}

	private void Method05922()
	{
		if (Method05925() != null && Method05916().Method02982() != null)
		{
			Method05925().Method02980().Method01360();
		}
		else
		{
			flag478 = false;
		}
	}

	private void Method05923()
	{
		if (!Method05914())
		{
			if (Debug.isDebugBuild)
			{
				Debug.LogError("There are too many cells created by your subdivision options. Maximum allowed number of cells is " + (250 - byteValue161) + ". Current number of cells is " + Method05926() + ".");
				return;
			}
			Application.Quit();
		}
		Class043 class043_18 = new Class043(byteValue162++, Class043.Enum012.Root, null);
		if (flag477)
		{
			vector2_46 = new Vector2(base.transform.position.x, base.transform.position.y);
			vector2_47 = new Vector2(base.transform.localScale.x, base.transform.localScale.y);
			class043_18.vector3_12 = new Vector3(vector2_46.x, vector2_46.y, 0f);
			class043_18.vector3_13 = new Vector3(vector2_47.x, vector2_47.y, 0f);
			class043_18.vector3_14 = new Vector3(vector2_46.x - vector2_47.x / 2f, vector2_46.y - vector2_47.y / 2f, 0f);
			class043_18.vector3_15 = new Vector3(vector2_46.x + vector2_47.x / 2f, vector2_46.y + vector2_47.y / 2f, 0f);
		}
		else
		{
			vector2_46 = new Vector2(base.transform.position.x, base.transform.position.z);
			vector2_47 = new Vector2(base.transform.localScale.x, base.transform.localScale.z);
			class043_18.vector3_12 = new Vector3(vector2_46.x, 0f, vector2_46.y);
			class043_18.vector3_13 = new Vector3(vector2_47.x, 0f, vector2_47.y);
			class043_18.vector3_14 = new Vector3(vector2_46.x - vector2_47.x / 2f, 0f, vector2_46.y - vector2_47.y / 2f);
			class043_18.vector3_15 = new Vector3(vector2_46.x + vector2_47.x / 2f, 0f, vector2_46.y + vector2_47.y / 2f);
		}
		Method05920(class043_18, 1);
		Method05915(new Class141(class043_18));
		flag478 = false;
	}

	[SpecialName]
	public int Method05924()
	{
		return number708;
	}

	public Class141 Method05925()
	{
		return class141_1;
	}

	public int Method05926()
	{
		return number708;
	}

	public Dictionary<int, GameObject> Method05927()
	{
		return dictionary89;
	}
}
