using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;

internal sealed class Class079 : IList, ICollection, IEnumerable
{
	private readonly IList iList1;

	public object this[int number1474]
	{
		get
		{
			return iList1[number1474];
		}
		set
		{
			throw new NotSupportedException();
		}
	}
	public int Count
	{
		get
		{
			return iList1.Count;
		}
	}
	public bool IsReadOnly
	{
		get
		{
			return true;
		}
	}
	public bool IsFixedSize
	{
		get
		{
			return true;
		}
	}
	public bool IsSynchronized
	{
		get
		{
			return iList1.IsSynchronized;
		}
	}
	public object SyncRoot
	{
		get
		{
			return iList1.SyncRoot;
		}
	}

	public void Insert(int number1475, object value184)
	{
		throw new NotSupportedException();
	}

	public int Add(object value185)
	{
		throw new NotSupportedException();
	}

	public IEnumerator GetEnumerator()
	{
		return iList1.GetEnumerator();
	}

	[SpecialName]
	public int Method01814()
	{
		return iList1.Count;
	}

	public int IndexOf(object value186)
	{
		return iList1.IndexOf(value186);
	}

	public bool Contains(object value187)
	{
		return iList1.Contains(value187);
	}

	public void RemoveAt(int number1476)
	{
		throw new NotSupportedException();
	}

	public void Clear()
	{
		throw new NotSupportedException();
	}

	[SpecialName]
	public bool Method01815()
	{
		return false;
	}

	public void Method01816(int number1477, object value188)
	{
		throw new NotSupportedException();
	}

	public int Method01817(object value189)
	{
		return iList1.IndexOf(value189);
	}

	[SpecialName]
	public object Method00166(int number1478)
	{
		return iList1[number1478];
	}

	public IEnumerator Method01818()
	{
		return iList1.GetEnumerator();
	}

	public void CopyTo(Array array16, int number1479)
	{
		iList1.CopyTo(array16, number1479);
	}

	internal Class079(IList iList8)
	{
		iList1 = iList8;
	}

	public void Remove(object value190)
	{
		throw new NotSupportedException();
	}
}
