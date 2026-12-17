using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

public class Class009<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, Interface008, INotifyPropertyChanged
{
	private const string text16 = "Count";

	private const string text17 = "Item[]";

	private const string text18 = "Keys";

	private const string text19 = "Values";

	private IDictionary<TKey, TValue> iDictionary1;

	private Delegate014 delegate014_1;

	private PropertyChangedEventHandler propertyChangedEventHandler1;

	public TValue this[TKey tKey1]
	{
		get
		{
			return Method00448()[tKey1];
		}
		set
		{
			Method00450(tKey1, value, false);
		}
	}

	protected IDictionary<TKey, TValue> IDictionaryProp1
	{
		get
		{
			return Method00448();
		}
	}
	public ICollection<TKey> Keys
	{
		get
		{
			return Method00448().Keys;
		}
	}
	public ICollection<TValue> Values
	{
		get
		{
			return Method00448().Values;
		}
	}
	public int Count
	{
		get
		{
			return Method00448().Count;
		}
	}
	public bool IsReadOnly
	{
		get
		{
			return Method00448().IsReadOnly;
		}
	}

	public event Delegate014 Event001
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			Method00444(value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			Method00452(value);
		}
	}
	public event PropertyChangedEventHandler PropertyChanged
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			propertyChangedEventHandler1 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler1, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			propertyChangedEventHandler1 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler1, value);
		}
	}

	public void Method00443(IDictionary<TKey, TValue> iDictionary2)
	{
		if (iDictionary2 == null)
		{
			throw new ArgumentNullException("items");
		}
		if (iDictionary2.Count <= 0)
		{
			return;
		}
		if (Method00448().Count > 0)
		{
			if (iDictionary2.Keys.Any((TKey tKey2) => Method00448().ContainsKey(tKey2)))
			{
				throw new ArgumentException("An item with the same key has already been added.");
			}
			foreach (KeyValuePair<TKey, TValue> item in iDictionary2)
			{
				Method00448().Add(item);
			}
		}
		else
		{
			iDictionary1 = new Dictionary<TKey, TValue>(iDictionary2);
		}
		Method00446(Enum035.Add, iDictionary2.ToArray());
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] arrayOfKeyValuePair1, int number1110)
	{
		Method00448().CopyTo(arrayOfKeyValuePair1, number1110);
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public void Method00444(Delegate014 delegate014_2)
	{
		this.delegate014_1 = (Delegate014)Delegate.Combine(this.delegate014_1, delegate014_2);
	}

	public bool ContainsKey(TKey tKey3)
	{
		return Method00448().ContainsKey(tKey3);
	}

	public Class009()
	{
		iDictionary1 = new Dictionary<TKey, TValue>();
	}

	[CompilerGenerated]
	private bool Method00445(TKey tKey4)
	{
		return Method00448().ContainsKey(tKey4);
	}

	private void Method00446()
	{
		Method00449();
		if (this.delegate014_1 != null)
		{
			this.delegate014_1(this, new Class374(Enum035.Reset));
		}
	}

	public void Add(KeyValuePair<TKey, TValue> keyValuePair1)
	{
		Method00450(keyValuePair1.Key, keyValuePair1.Value, true);
	}

	private void Method00446(Enum035 enum035_2, KeyValuePair<TKey, TValue> keyValuePair2)
	{
		Method00449();
		if (this.delegate014_1 != null)
		{
			this.delegate014_1(this, new Class374(enum035_2, keyValuePair2));
		}
	}

	[SpecialName]
	public int Method00447()
	{
		return Method00448().Count;
	}

	public Class009(int number1111, IEqualityComparer<TKey> iEqualityComparer1)
	{
		iDictionary1 = new Dictionary<TKey, TValue>(number1111, iEqualityComparer1);
	}

	public void Add(TKey tKey5, TValue tValue1)
	{
		Method00450(tKey5, tValue1, true);
	}

	public Class009(IDictionary<TKey, TValue> iDictionary3, IEqualityComparer<TKey> iEqualityComparer2)
	{
		iDictionary1 = new Dictionary<TKey, TValue>(iDictionary3, iEqualityComparer2);
	}

	protected IDictionary<TKey, TValue> Method00448()
	{
		return iDictionary1;
	}

	private void Method00446(Enum035 enum035_3, IList iList4)
	{
		Method00449();
		if (this.delegate014_1 != null)
		{
			this.delegate014_1(this, new Class374(enum035_3, iList4));
		}
	}

	public Class009(IDictionary<TKey, TValue> iDictionary4)
	{
		iDictionary1 = new Dictionary<TKey, TValue>(iDictionary4);
	}

	public bool TryGetValue(TKey tKey6, out TValue tValue2)
	{
		return Method00448().TryGetValue(tKey6, out tValue2);
	}

	public bool Remove(KeyValuePair<TKey, TValue> keyValuePair3)
	{
		return Remove(keyValuePair3.Key);
	}

	public Class009(IEqualityComparer<TKey> iEqualityComparer3)
	{
		iDictionary1 = new Dictionary<TKey, TValue>(iEqualityComparer3);
	}

	public void Clear()
	{
		if (Method00448().Count > 0)
		{
			Method00448().Clear();
			Method00446();
		}
	}

	private void Method00449()
	{
		Method00449("Count");
		Method00449("Item[]");
		Method00449("Keys");
		Method00449("Values");
	}

	private void Method00450(TKey tKey7, TValue tValue3, bool flag662)
	{
		if (tKey7 == null)
		{
			throw new ArgumentNullException("key");
		}
		TValue value;
		if (Method00448().TryGetValue(tKey7, out value))
		{
			if (flag662)
			{
				throw new ArgumentException("An item with the same key has already been added.");
			}
			if (!object.Equals(value, tValue3))
			{
				Method00448()[tKey7] = tValue3;
				Method00446(Enum035.Replace, new KeyValuePair<TKey, TValue>(tKey7, tValue3), new KeyValuePair<TKey, TValue>(tKey7, value));
			}
		}
		else
		{
			Method00448()[tKey7] = tValue3;
			Method00446(Enum035.Add, new KeyValuePair<TKey, TValue>(tKey7, tValue3));
		}
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return Method00448().GetEnumerator();
	}

	public bool Contains(KeyValuePair<TKey, TValue> keyValuePair4)
	{
		return Method00448().Contains(keyValuePair4);
	}

	private void Method00446(Enum035 enum035_4, KeyValuePair<TKey, TValue> keyValuePair6, KeyValuePair<TKey, TValue> keyValuePair5)
	{
		Method00449();
		if (this.delegate014_1 != null)
		{
			this.delegate014_1(this, new Class374(enum035_4, keyValuePair6, keyValuePair5));
		}
	}

	public Class009(int number1112)
	{
		iDictionary1 = new Dictionary<TKey, TValue>(number1112);
	}

	private void Method00451(Enum035 enum035_5, IList iList5)
	{
		Method00449();
		if (this.delegate014_1 != null)
		{
			this.delegate014_1(this, new Class374(enum035_5, iList5));
		}
	}

	protected virtual void Method00449(string text441)
	{
		if (this.propertyChangedEventHandler1 != null)
		{
			this.propertyChangedEventHandler1(this, new PropertyChangedEventArgs(text441));
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable)Method00448()).GetEnumerator();
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public void Method00452(Delegate014 delegate014_3)
	{
		this.delegate014_1 = (Delegate014)Delegate.Remove(this.delegate014_1, delegate014_3);
	}

	[SpecialName]
	public void Method00453(Delegate014 delegate014_4)
	{
		this.delegate014_1 = (Delegate014)Delegate.Remove(this.delegate014_1, delegate014_4);
	}

	public bool Remove(TKey tKey8)
	{
		if (tKey8 == null)
		{
			throw new ArgumentNullException("key");
		}
		TValue value;
		Method00448().TryGetValue(tKey8, out value);
		bool flag = Method00448().Remove(tKey8);
		if (flag)
		{
			Method00446();
		}
		return flag;
	}

	private void Method00454(Enum035 enum035_6, IList iList6)
	{
		Method00449();
		if (this.delegate014_1 != null)
		{
			this.delegate014_1(this, new Class374(enum035_6, iList6));
		}
	}

	[SpecialName]
	public void Method00455(Delegate014 delegate014_5)
	{
		this.delegate014_1 = (Delegate014)Delegate.Remove(this.delegate014_1, delegate014_5);
	}
}
