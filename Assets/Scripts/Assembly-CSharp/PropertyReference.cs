using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class PropertyReference
{
	[SerializeField]
	private Component mTarget;

	[SerializeField]
	private string mName;

	private FieldInfo mField;

	private PropertyInfo mProperty;

	private static int s_Hash = "PropertyBinding".GetHashCode();

	public Component target
	{
		get
		{
			return mTarget;
		}
		set
		{
			mTarget = value;
			mProperty = null;
			mField = null;
		}
	}

	public string name
	{
		get
		{
			return mName;
		}
		set
		{
			mName = value;
			mProperty = null;
			mField = null;
		}
	}

	public bool isValid
	{
		get
		{
			return mTarget != null && !string.IsNullOrEmpty(mName);
		}
	}

	public bool isEnabled
	{
		get
		{
			if (mTarget == null)
			{
				return false;
			}
			MonoBehaviour monoBehaviour = mTarget as MonoBehaviour;
			return monoBehaviour == null || monoBehaviour.enabled;
		}
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	private bool Method00213()
	{
		if (mTarget != null && !string.IsNullOrEmpty(mName))
		{
			Type type = mTarget.GetType();
			mField = type.GetField(mName);
			mProperty = type.GetProperty(mName);
		}
		else
		{
			mField = null;
			mProperty = null;
		}
		return mField != null || mProperty != null;
	}

	public PropertyReference()
	{
	}

	public void Method00210(Component component16, string text1946)
	{
		mTarget = component16;
		mName = text1946;
	}

	public static bool Method05836(ref object value385, Type type137, Type type138)
	{
		if (type138.IsAssignableFrom(type137))
		{
			return true;
		}
		if (type138 == typeof(string))
		{
			value385 = ((value385 == null) ? "null" : value385.ToString());
			return true;
		}
		if (value385 == null)
		{
			return false;
		}
		if (type138 == typeof(int))
		{
			if (type137 == typeof(string))
			{
				int result;
				if (int.TryParse((string)value385, out result))
				{
					value385 = result;
					return true;
				}
			}
			else
			{
				if (type137 == typeof(float))
				{
					value385 = Mathf.RoundToInt((float)value385);
					return true;
				}
				if (type137 == typeof(double))
				{
					value385 = (int)Math.Round((double)value385);
				}
			}
		}
		else if (type138 == typeof(float))
		{
			if (type137 == typeof(string))
			{
				float result2;
				if (float.TryParse((string)value385, out result2))
				{
					value385 = result2;
					return true;
				}
			}
			else if (type137 == typeof(double))
			{
				value385 = (float)(double)value385;
			}
			else if (type137 == typeof(int))
			{
				value385 = (float)(int)value385;
			}
		}
		else if (type138 == typeof(double))
		{
			if (type137 == typeof(string))
			{
				double result3;
				if (double.TryParse((string)value385, out result3))
				{
					value385 = result3;
					return true;
				}
			}
			else if (type137 == typeof(float))
			{
				value385 = (double)(float)value385;
			}
			else if (type137 == typeof(int))
			{
				value385 = (double)(int)value385;
			}
		}
		return false;
	}

	public void Method00040()
	{
		mTarget = null;
		mName = null;
	}

	public static bool Method05836(object value386, Type type139)
	{
		if (value386 == null)
		{
			value386 = null;
			return Method05836(ref value386, type139, type139);
		}
		return Method05836(ref value386, value386.GetType(), type139);
	}

	public void Method00659()
	{
		mTarget = null;
		mName = null;
	}

	public PropertyReference(Component component17, string text1947)
	{
		mTarget = component17;
		mName = text1947;
	}

	private bool Method05836(ref object value387)
	{
		if (mTarget == null)
		{
			return false;
		}
		Type type = Method07673();
		Type type148;
		if (value387 == null)
		{
			if (!type.IsClass)
			{
				return false;
			}
			type148 = type;
		}
		else
		{
			type148 = value387.GetType();
		}
		return Method05836(ref value387, type148, type);
	}

	public Type Method07673()
	{
		if (mProperty == null && mField == null && isValid)
		{
			Method00213();
		}
		if (mProperty != null)
		{
			return mProperty.PropertyType;
		}
		if (mField != null)
		{
			return mField.FieldType;
		}
		return typeof(void);
	}

	public void Method01714()
	{
		mField = null;
		mProperty = null;
	}

	public static bool Method05840(object value388, Type type140)
	{
		if (value388 == null)
		{
			value388 = null;
			return Method05836(ref value388, type140, type140);
		}
		return Method05836(ref value388, value388.GetType(), type140);
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public object Method00607()
	{
		if (mProperty == null && mField == null && isValid)
		{
			Method00213();
		}
		if (mProperty != null)
		{
			if (mProperty.CanRead)
			{
				return mProperty.GetValue(mTarget, null);
			}
		}
		else if (mField != null)
		{
			return mField.GetValue(mTarget);
		}
		return null;
	}

	public override string ToString()
	{
		return Method00089(mTarget, name);
	}

	public void Method00211()
	{
		mTarget = null;
		mName = null;
	}

	public override bool Equals(object value389)
	{
		if (value389 == null)
		{
			return !isValid;
		}
		if (value389 is PropertyReference)
		{
			PropertyReference propertyReference = value389 as PropertyReference;
			return mTarget == propertyReference.mTarget && string.Equals(mName, propertyReference.mName);
		}
		return false;
	}

	public static string Method00089(Component component18, string text1948)
	{
		if (component18 != null)
		{
			string text = component18.GetType().ToString();
			int num = text.LastIndexOf('.');
			if (num > 0)
			{
				text = text.Substring(num + 1);
			}
			if (!string.IsNullOrEmpty(text1948))
			{
				return text + "." + text1948;
			}
			return text + ".[property]";
		}
		return null;
	}

	public void Method01364()
	{
		mTarget = null;
		mName = null;
	}

	public override int GetHashCode()
	{
		return s_Hash;
	}

	public static bool Method05836(Type type141, Type type142)
	{
		object value420 = null;
		return Method05836(ref value420, type141, type142);
	}

	[SpecialName]
	public Component Method07674()
	{
		return mTarget;
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public bool Method00210(object value390)
	{
		if (mProperty == null && mField == null && isValid)
		{
			Method00213();
		}
		if (mProperty == null && mField == null)
		{
			return false;
		}
		if (value390 == null)
		{
			try
			{
				if (mProperty == null)
				{
					mField.SetValue(mTarget, null);
					return true;
				}
				if (mProperty.CanWrite)
				{
					mProperty.SetValue(mTarget, null, null);
					return true;
				}
			}
			catch (Exception)
			{
				return false;
			}
		}
		if (!Method05836(ref value390))
		{
			if (Application.isPlaying)
			{
				UnityEngine.Debug.LogError(string.Concat("Unable to convert ", value390.GetType(), " to ", Method07673()));
			}
		}
		else
		{
			if (mField != null)
			{
				mField.SetValue(mTarget, value390);
				return true;
			}
			if (mProperty.CanWrite)
			{
				mProperty.SetValue(mTarget, value390, null);
				return true;
			}
		}
		return false;
	}
}
