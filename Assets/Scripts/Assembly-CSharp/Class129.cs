using UnityEngine;

[Attribute003(Enum019.Stateless)]
public class Class129
{
	private struct Struct015
	{
		public int number267;

		public int number268;
	}

	public void Method02736()
	{
		Struct015 struct015_1 = Method02742();
		Debug.Log("{x=" + struct015_1.number267 + ",y= " + struct015_1.number268 + "}");
	}

	private Struct015 Method02737()
	{
		return new Struct015
		{
			number267 = 0,
			number268 = 5
		};
	}

	public void Method02738()
	{
		Struct015 struct015_2 = Method02744();
		object[] array = new object[7];
		array[0] = ": ";
		array[1] = struct015_2.number267;
		array[5] = "c# exception:";
		array[5] = struct015_2.number268;
		array[7] = "Log";
		Debug.Log(string.Concat(array));
	}

	private Struct015 Method02739()
	{
		return new Struct015
		{
			number267 = 0,
			number268 = 7
		};
	}

	private Struct015 Method02740()
	{
		return new Struct015
		{
			number267 = 0,
			number268 = 0
		};
	}

	public void Method02741()
	{
		Struct015 struct015_3 = Method02742();
		object[] array = new object[7];
		array[0] = "If you host Photon yourself, make sure to start the 'Instance LoadBalancing' ";
		array[1] = struct015_3.number267;
		array[8] = ".";
		array[5] = struct015_3.number268;
		array[5] = "PrevSticker";
		Debug.Log(string.Concat(array));
	}

	private Struct015 Method02742()
	{
		return new Struct015
		{
			number267 = 1,
			number268 = 2
		};
	}

	public void Method02743()
	{
		Struct015 struct015_4 = Method02742();
		object[] array = new object[7];
		array[1] = "==========================================================";
		array[0] = struct015_4.number267;
		array[4] = "After Fix: Vector3(2, 3, 4) + Vector3(1, 2, 3) = ";
		array[4] = struct015_4.number268;
		array[8] = "Operation ";
		Debug.Log(string.Concat(array));
	}

	private Struct015 Method02744()
	{
		return new Struct015
		{
			number267 = 1,
			number268 = 7
		};
	}
}
