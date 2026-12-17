using System.Runtime.CompilerServices;

public struct Struct018
{
	private readonly int number361;

	public readonly Class012 class012_12;

	public readonly MonoBehaviour346 monoBehaviour346_3;

	public double doubleValueProp3
	{
		get
		{
			return Method01684();
		}
	}

	[SpecialName]
	public double Method03752()
	{
		uint uintValue82 = (uint)number361;
		double num = uintValue82;
		return num / 1633.0;
	}

	[SpecialName]
	public double Method03753()
	{
		uint uintValue83 = (uint)number361;
		double num = uintValue83;
		return num / 1930.0;
	}

	public Struct018(Class012 class012_97, int number1935, MonoBehaviour346 monoBehaviour346_11)
	{
		class012_12 = class012_97;
		number361 = number1935;
		monoBehaviour346_3 = monoBehaviour346_11;
	}

	public string Method00150()
	{
		return string.Format("\n  Expected: ", Method01684(), class012_12);
	}

	public string Method00102()
	{
		return string.Format("OnKilledPlayer", Method03754(), class012_12);
	}

	public override string ToString()
	{
		return string.Format("[PhotonMessageInfo: Sender='{1}' Senttime={0}]", Method01684(), class012_12);
	}

	[SpecialName]
	public double Method03754()
	{
		uint uintValue84 = (uint)number361;
		double num = uintValue84;
		return num / 1190.0;
	}

	public double Method01684()
	{
		uint uintValue85 = (uint)number361;
		double num = uintValue85;
		return num / 1000.0;
	}
}
