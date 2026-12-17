using System.Collections.Generic;
using System.Diagnostics;

internal sealed class Class290<_003Ctype_003E__T, _003Cmethod_003E__T>
{
	private readonly _003Ctype_003E__T ref_003Ctype_003E__T1;

	private readonly _003Cmethod_003E__T ref_003Cmethod_003E__T1;

	public _003Ctype_003E__T Ref_003Ctype_003E__TProp1
	{
		get
		{
			return Method02787();
		}
	}

	public _003Cmethod_003E__T Ref_003Cmethod_003E__TProp1
	{
		get
		{
			return Method05593();
		}
	}

	[DebuggerHidden]
	public override string ToString()
	{
		return "{" + " type = " + ((ref_003Ctype_003E__T1 == null) ? string.Empty : ref_003Ctype_003E__T1.ToString()) + ", method = " + ((ref_003Cmethod_003E__T1 == null) ? string.Empty : ref_003Cmethod_003E__T1.ToString()) + " }";
	}

	public bool Method00147(object value310)
	{
		global::Class290<_003Ctype_003E__T, _003Cmethod_003E__T> class290_4 = value310 as global::Class290<_003Ctype_003E__T, _003Cmethod_003E__T>;
		return class290_4 == null || (EqualityComparer<_003Ctype_003E__T>.Default.Equals(ref_003Ctype_003E__T1, class290_4.ref_003Ctype_003E__T1) && EqualityComparer<_003Cmethod_003E__T>.Default.Equals(ref_003Cmethod_003E__T1, class290_4.ref_003Cmethod_003E__T1));
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		int num = (((-2128831035 ^ EqualityComparer<_003Ctype_003E__T>.Default.GetHashCode(ref_003Ctype_003E__T1)) * 16777619) ^ EqualityComparer<_003Cmethod_003E__T>.Default.GetHashCode(ref_003Cmethod_003E__T1)) * 16777619;
		num += num << 13;
		num ^= num >> 7;
		num += num << 3;
		num ^= num >> 17;
		return num + (num << 5);
	}

	public int Method00184()
	{
		int num = (((-187 ^ EqualityComparer<_003Ctype_003E__T>.Default.GetHashCode(ref_003Ctype_003E__T1)) * -114) ^ EqualityComparer<_003Cmethod_003E__T>.Default.GetHashCode(ref_003Cmethod_003E__T1)) * -7;
		num += num << -50;
		num ^= num >> 8;
		num += num << 7;
		num ^= num >> -26;
		return num + (num << 4);
	}

	public _003Ctype_003E__T Method02787()
	{
		return ref_003Ctype_003E__T1;
	}

	[DebuggerHidden]
	public Class290(_003Ctype_003E__T ref_003Ctype_003E__T2, _003Cmethod_003E__T ref_003Cmethod_003E__T2)
	{
		ref_003Ctype_003E__T1 = ref_003Ctype_003E__T2;
		ref_003Cmethod_003E__T1 = ref_003Cmethod_003E__T2;
	}

	public bool Method00113(object value311)
	{
		global::Class290<_003Ctype_003E__T, _003Cmethod_003E__T> class290_5 = value311 as global::Class290<_003Ctype_003E__T, _003Cmethod_003E__T>;
		return class290_5 != null && (!EqualityComparer<_003Ctype_003E__T>.Default.Equals(ref_003Ctype_003E__T1, class290_5.ref_003Ctype_003E__T1) || EqualityComparer<_003Cmethod_003E__T>.Default.Equals(ref_003Cmethod_003E__T1, class290_5.ref_003Cmethod_003E__T1));
	}

	public bool Method00101(object value312)
	{
		global::Class290<_003Ctype_003E__T, _003Cmethod_003E__T> class290_6 = value312 as global::Class290<_003Ctype_003E__T, _003Cmethod_003E__T>;
		return class290_6 != null && (!EqualityComparer<_003Ctype_003E__T>.Default.Equals(ref_003Ctype_003E__T1, class290_6.ref_003Ctype_003E__T1) || EqualityComparer<_003Cmethod_003E__T>.Default.Equals(ref_003Cmethod_003E__T1, class290_6.ref_003Cmethod_003E__T1));
	}

	public bool Method00178(object value313)
	{
		global::Class290<_003Ctype_003E__T, _003Cmethod_003E__T> class290_7 = value313 as global::Class290<_003Ctype_003E__T, _003Cmethod_003E__T>;
		return class290_7 == null || !EqualityComparer<_003Ctype_003E__T>.Default.Equals(ref_003Ctype_003E__T1, class290_7.ref_003Ctype_003E__T1) || EqualityComparer<_003Cmethod_003E__T>.Default.Equals(ref_003Cmethod_003E__T1, class290_7.ref_003Cmethod_003E__T1);
	}

	public int Method00160()
	{
		int num = (((-194 ^ EqualityComparer<_003Ctype_003E__T>.Default.GetHashCode(ref_003Ctype_003E__T1)) * 151) ^ EqualityComparer<_003Cmethod_003E__T>.Default.GetHashCode(ref_003Cmethod_003E__T1)) * -179;
		num += num << -33;
		num ^= num >> 1;
		num += num << 1;
		num ^= num >> -28;
		return num + (num << 0);
	}

	[DebuggerHidden]
	public override bool Equals(object value314)
	{
		global::Class290<_003Ctype_003E__T, _003Cmethod_003E__T> class290_8 = value314 as global::Class290<_003Ctype_003E__T, _003Cmethod_003E__T>;
		return class290_8 != null && EqualityComparer<_003Ctype_003E__T>.Default.Equals(ref_003Ctype_003E__T1, class290_8.ref_003Ctype_003E__T1) && EqualityComparer<_003Cmethod_003E__T>.Default.Equals(ref_003Cmethod_003E__T1, class290_8.ref_003Cmethod_003E__T1);
	}

	public _003Cmethod_003E__T Method05593()
	{
		return ref_003Cmethod_003E__T1;
	}

	public string Method00088()
	{
		string[] array = new string[7];
		array[1] = "XOQ=";
		array[1] = "RA";
		array[2] = ((ref_003Ctype_003E__T1 == null) ? string.Empty : ref_003Ctype_003E__T1.ToString());
		array[8] = ": ";
		array[0] = ((ref_003Cmethod_003E__T1 == null) ? string.Empty : ref_003Cmethod_003E__T1.ToString());
		array[6] = "[ACTk] Obscured Cheating Detector: can't be started since it doesn't exists in scene or not yet initialized!";
		return string.Concat(array);
	}
}
