using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class EventDelegate
{
	[Serializable]
	public class Parameter
	{
		public UnityEngine.Object obj;

		public string field;

		[NonSerialized]
		private object mValue;

		[NonSerialized]
		public Type expectedType = typeof(void);

		[NonSerialized]
		public bool cached;

		[NonSerialized]
		public PropertyInfo propInfo;

		[NonSerialized]
		public FieldInfo fieldInfo;

		public object value
		{
			get
			{
				if (mValue != null)
				{
					return mValue;
				}
				if (!cached)
				{
					cached = true;
					fieldInfo = null;
					propInfo = null;
					if (obj != null && !string.IsNullOrEmpty(field))
					{
						Type type = obj.GetType();
						propInfo = type.GetProperty(field);
						if (propInfo == null)
						{
							fieldInfo = type.GetField(field);
						}
					}
				}
				if (propInfo != null)
				{
					return propInfo.GetValue(obj, null);
				}
				if (fieldInfo != null)
				{
					return fieldInfo.GetValue(obj);
				}
				if (obj != null)
				{
					return obj;
				}
				if (expectedType != null && expectedType.IsValueType)
				{
					return null;
				}
				return Convert.ChangeType(null, expectedType);
			}
			set
			{
				mValue = value;
			}
		}

		public Type type
		{
			get
			{
				if (mValue != null)
				{
					return mValue.GetType();
				}
				if (obj == null)
				{
					return typeof(void);
				}
				return obj.GetType();
			}
		}

		[SpecialName]
		public object Method00203()
		{
			if (mValue != null)
			{
				return mValue;
			}
			if (!cached)
			{
				cached = false;
				fieldInfo = null;
				propInfo = null;
				if (obj != null && !string.IsNullOrEmpty(field))
				{
					Type type = obj.GetType();
					propInfo = type.GetProperty(field);
					if (propInfo == null)
					{
						fieldInfo = type.GetField(field);
					}
				}
			}
			if (propInfo != null)
			{
				return propInfo.GetValue(obj, null);
			}
			if (fieldInfo != null)
			{
				return fieldInfo.GetValue(obj);
			}
			if (obj != null)
			{
				return obj;
			}
			if (expectedType != null && expectedType.IsValueType)
			{
				return null;
			}
			return Convert.ChangeType(null, expectedType);
		}

		public Parameter()
		{
		}

		[SpecialName]
		public void Method00204(object value107)
		{
			mValue = value107;
		}

		[SpecialName]
		public void Method00205(object value108)
		{
			mValue = value108;
		}

		[SpecialName]
		public void Method00206(object value109)
		{
			mValue = value109;
		}

		public Parameter(object value110)
		{
			mValue = value110;
		}

		public Parameter(UnityEngine.Object value111, string text373)
		{
			obj = value111;
			field = text373;
		}

		[SpecialName]
		public void Method00207(object value112)
		{
			mValue = value112;
		}

		[SpecialName]
		public Type Method00208()
		{
			if (mValue != null)
			{
				return mValue.GetType();
			}
			if (obj == null)
			{
				return typeof(void);
			}
			return obj.GetType();
		}
	}

	public delegate void Delegate001();

	[SerializeField]
	private MonoBehaviour mTarget;

	[SerializeField]
	private string mMethodName;

	[SerializeField]
	private Parameter[] mParameters;

	public bool oneShot;

	[NonSerialized]
	private Delegate001 mCachedCallback;

	[NonSerialized]
	private bool mRawDelegate;

	[NonSerialized]
	private bool mCached;

	[NonSerialized]
	private MethodInfo mMethod;

	[NonSerialized]
	private ParameterInfo[] mParameterInfos;

	[NonSerialized]
	private object[] mArgs;

	private static int s_Hash = "EventDelegate".GetHashCode();

	public MonoBehaviour target
	{
		get
		{
			return mTarget;
		}
		set
		{
			mTarget = value;
			mCachedCallback = null;
			mRawDelegate = false;
			mCached = false;
			mMethod = null;
			mParameterInfos = null;
			mParameters = null;
		}
	}

	public string methodName
	{
		get
		{
			return mMethodName;
		}
		set
		{
			mMethodName = value;
			mCachedCallback = null;
			mRawDelegate = false;
			mCached = false;
			mMethod = null;
			mParameterInfos = null;
			mParameters = null;
		}
	}

	public Parameter[] parameters
	{
		get
		{
			if (!mCached)
			{
				Method00213();
			}
			return mParameters;
		}
	}

	public bool isValid
	{
		get
		{
			if (!mCached)
			{
				Method00213();
			}
			return (mRawDelegate && mCachedCallback != null) || (mTarget != null && !string.IsNullOrEmpty(mMethodName));
		}
	}

	public bool isEnabled
	{
		get
		{
			if (!mCached)
			{
				Method00213();
			}
			if (mRawDelegate && mCachedCallback != null)
			{
				return true;
			}
			if (mTarget == null)
			{
				return false;
			}
			MonoBehaviour monoBehaviour = mTarget;
			return monoBehaviour == null || monoBehaviour.enabled;
		}
	}

	public void Method00209()
	{
		mTarget = null;
		mMethodName = null;
		mRawDelegate = true;
		mCachedCallback = null;
		mParameters = null;
		mCached = true;
		mMethod = null;
		mParameterInfos = null;
		mArgs = null;
	}

	public static void Method00210(List<EventDelegate> listOfEventDelegate27, EventDelegate eventDelegate1)
	{
		if (listOfEventDelegate27 != null)
		{
			listOfEventDelegate27.Clear();
			listOfEventDelegate27.Add(eventDelegate1);
		}
	}

	public override bool Equals(object value113)
	{
		if (value113 == null)
		{
			return !isValid;
		}
		if (value113 is Delegate001)
		{
			Delegate001 delegate001_15 = value113 as Delegate001;
			if (delegate001_15.Equals(mCachedCallback))
			{
				return true;
			}
			MonoBehaviour monoBehaviour = delegate001_15.Target as MonoBehaviour;
			return mTarget == monoBehaviour && string.Equals(mMethodName, Method00215(delegate001_15));
		}
		if (value113 is EventDelegate)
		{
			EventDelegate eventDelegate = value113 as EventDelegate;
			return mTarget == eventDelegate.mTarget && string.Equals(mMethodName, eventDelegate.mMethodName);
		}
		return false;
	}

	public void Method00211()
	{
		mTarget = null;
		mMethodName = null;
		mRawDelegate = true;
		mCachedCallback = null;
		mParameters = null;
		mCached = true;
		mMethod = null;
		mParameterInfos = null;
		mArgs = null;
	}

	public override string ToString()
	{
		if (mTarget != null)
		{
			string text = mTarget.GetType().ToString();
			int num = text.LastIndexOf('.');
			if (num > 0)
			{
				text = text.Substring(num + 1);
			}
			if (!string.IsNullOrEmpty(methodName))
			{
				return text + "/" + methodName;
			}
			return text + "/[delegate]";
		}
		return (!mRawDelegate) ? null : "[delegate]";
	}

	public EventDelegate()
	{
	}

	public static void Method00212(List<EventDelegate> listOfEventDelegate28, EventDelegate eventDelegate3)
	{
		Method00212(listOfEventDelegate28, eventDelegate3, eventDelegate3.oneShot);
	}

	private void Method00213()
	{
		mCached = true;
		if (mRawDelegate || (mCachedCallback != null && !(mCachedCallback.Target as MonoBehaviour != mTarget) && !(Method00215(mCachedCallback) != mMethodName)) || !(mTarget != null) || string.IsNullOrEmpty(mMethodName))
		{
			return;
		}
		Type type = mTarget.GetType();
		mMethod = null;
		while (type != null)
		{
			try
			{
				mMethod = type.GetMethod(mMethodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (mMethod != null)
				{
					break;
				}
			}
			catch (Exception)
			{
			}
			type = type.BaseType;
		}
		if (mMethod == null)
		{
			Debug.LogError("Could not find method '" + mMethodName + "' on " + mTarget.GetType(), mTarget);
			return;
		}
		if (mMethod.ReturnType != typeof(void))
		{
			Debug.LogError(string.Concat(mTarget.GetType(), ".", mMethodName, " must have a 'void' return type."), mTarget);
			return;
		}
		mParameterInfos = mMethod.GetParameters();
		if (mParameterInfos.Length == 0)
		{
			mCachedCallback = (Delegate001)Delegate.CreateDelegate(typeof(Delegate001), mTarget, mMethodName);
			mArgs = null;
			mParameters = null;
			return;
		}
		mCachedCallback = null;
		if (mParameters == null || mParameters.Length != mParameterInfos.Length)
		{
			mParameters = new Parameter[mParameterInfos.Length];
			int i = 0;
			for (int num = mParameters.Length; i < num; i++)
			{
				mParameters[i] = new Parameter();
			}
		}
		int j = 0;
		for (int num2 = mParameters.Length; j < num2; j++)
		{
			mParameters[j].expectedType = mParameterInfos[j].ParameterType;
		}
	}

	public void Method00040()
	{
		mTarget = null;
		mMethodName = null;
		mRawDelegate = false;
		mCachedCallback = null;
		mParameters = null;
		mCached = false;
		mMethod = null;
		mParameterInfos = null;
		mArgs = null;
	}

	public static void Method00214(List<EventDelegate> listOfEventDelegate29)
	{
		if (listOfEventDelegate29 == null)
		{
			return;
		}
		int num = 0;
		while (num < listOfEventDelegate29.Count)
		{
			EventDelegate eventDelegate = listOfEventDelegate29[num];
			if (eventDelegate != null)
			{
				try
				{
					eventDelegate.Method00214();
				}
				catch (Exception ex)
				{
					if (ex.InnerException != null)
					{
						Debug.LogException(ex.InnerException);
					}
					else
					{
						Debug.LogException(ex);
					}
				}
				if (num >= listOfEventDelegate29.Count)
				{
					break;
				}
				if (listOfEventDelegate29[num] != eventDelegate)
				{
					continue;
				}
				if (eventDelegate.oneShot)
				{
					listOfEventDelegate29.RemoveAt(num);
					continue;
				}
			}
			num++;
		}
	}

	public void Method00210(MonoBehaviour monoBehaviour1, string text374)
	{
		Method00040();
		mTarget = monoBehaviour1;
		mMethodName = text374;
	}

	private static string Method00215(Delegate001 delegate001_2)
	{
		return delegate001_2.Method.Name;
	}

	public static EventDelegate Method00210(List<EventDelegate> listOfEventDelegate30, Delegate001 delegate001_3)
	{
		if (listOfEventDelegate30 != null)
		{
			EventDelegate eventDelegate = new EventDelegate(delegate001_3);
			listOfEventDelegate30.Clear();
			listOfEventDelegate30.Add(eventDelegate);
			return eventDelegate;
		}
		return null;
	}

	public static void Method00212(List<EventDelegate> listOfEventDelegate31, EventDelegate eventDelegate4, bool flag648)
	{
		if (eventDelegate4.mRawDelegate || eventDelegate4.target == null || string.IsNullOrEmpty(eventDelegate4.methodName))
		{
			Method00212(listOfEventDelegate31, eventDelegate4.mCachedCallback, flag648);
		}
		else if (listOfEventDelegate31 != null)
		{
			int i = 0;
			for (int count = listOfEventDelegate31.Count; i < count; i++)
			{
				EventDelegate eventDelegate = listOfEventDelegate31[i];
				if (eventDelegate != null && eventDelegate.Equals(eventDelegate4))
				{
					return;
				}
			}
			EventDelegate eventDelegate2 = new EventDelegate(eventDelegate4.target, eventDelegate4.methodName);
			eventDelegate2.oneShot = flag648;
			if (eventDelegate4.mParameters != null && eventDelegate4.mParameters.Length > 0)
			{
				eventDelegate2.mParameters = new Parameter[eventDelegate4.mParameters.Length];
				for (int j = 0; j < eventDelegate4.mParameters.Length; j++)
				{
					eventDelegate2.mParameters[j] = eventDelegate4.mParameters[j];
				}
			}
			listOfEventDelegate31.Add(eventDelegate2);
		}
		else
		{
			Debug.LogWarning("Attempting to add a callback to a list that's null");
		}
	}

	private static bool Method00216(Delegate001 delegate001_4)
	{
		return delegate001_4 != null && delegate001_4.Method != null;
	}

	public static EventDelegate Method00212(List<EventDelegate> listOfEventDelegate32, Delegate001 delegate001_5, bool flag649)
	{
		if (listOfEventDelegate32 != null)
		{
			int i = 0;
			for (int count = listOfEventDelegate32.Count; i < count; i++)
			{
				EventDelegate eventDelegate = listOfEventDelegate32[i];
				if (eventDelegate != null && eventDelegate.Equals(delegate001_5))
				{
					return eventDelegate;
				}
			}
			EventDelegate eventDelegate2 = new EventDelegate(delegate001_5);
			eventDelegate2.oneShot = flag649;
			listOfEventDelegate32.Add(eventDelegate2);
			return eventDelegate2;
		}
		Debug.LogWarning("Attempting to add a callback to a list that's null");
		return null;
	}

	public static EventDelegate Method00217(List<EventDelegate> listOfEventDelegate33, Delegate001 delegate001_6)
	{
		if (listOfEventDelegate33 != null)
		{
			EventDelegate eventDelegate = new EventDelegate(delegate001_6);
			listOfEventDelegate33.Clear();
			listOfEventDelegate33.Add(eventDelegate);
			return eventDelegate;
		}
		return null;
	}

	public static EventDelegate Method00212(List<EventDelegate> listOfEventDelegate34, Delegate001 delegate001_7)
	{
		return Method00212(listOfEventDelegate34, delegate001_7, false);
	}

	private void Method00210(Delegate001 delegate001_8)
	{
		Method00040();
		if (delegate001_8 != null && Method00216(delegate001_8))
		{
			mTarget = delegate001_8.Target as MonoBehaviour;
			if (mTarget == null)
			{
				mRawDelegate = true;
				mCachedCallback = delegate001_8;
				mMethodName = null;
			}
			else
			{
				mMethodName = Method00215(delegate001_8);
				mRawDelegate = false;
			}
		}
	}

	public static bool Method00216(List<EventDelegate> listOfEventDelegate35)
	{
		if (listOfEventDelegate35 != null)
		{
			int i = 0;
			for (int count = listOfEventDelegate35.Count; i < count; i++)
			{
				EventDelegate eventDelegate = listOfEventDelegate35[i];
				if (eventDelegate != null && eventDelegate.isValid)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool Method00218(Delegate001 delegate001_9)
	{
		return delegate001_9 != null && delegate001_9.Method == null;
	}

	public override int GetHashCode()
	{
		return s_Hash;
	}

	private void Method00219(Delegate001 delegate001_10)
	{
		Method00209();
		if (delegate001_10 != null && Method00218(delegate001_10))
		{
			mTarget = delegate001_10.Target as MonoBehaviour;
			if (mTarget == null)
			{
				mRawDelegate = true;
				mCachedCallback = delegate001_10;
				mMethodName = null;
			}
			else
			{
				mMethodName = Method00215(delegate001_10);
				mRawDelegate = true;
			}
		}
	}

	public virtual int Method00124()
	{
		return s_Hash;
	}

	public static bool Method00220(List<EventDelegate> listOfEventDelegate36, EventDelegate eventDelegate5)
	{
		if (listOfEventDelegate36 != null)
		{
			int i = 0;
			for (int count = listOfEventDelegate36.Count; i < count; i++)
			{
				EventDelegate eventDelegate = listOfEventDelegate36[i];
				if (eventDelegate != null && eventDelegate.Equals(eventDelegate5))
				{
					listOfEventDelegate36.RemoveAt(i);
					return true;
				}
			}
		}
		return false;
	}

	public static bool Method00220(List<EventDelegate> listOfEventDelegate37, Delegate001 delegate001_11)
	{
		if (listOfEventDelegate37 != null)
		{
			int i = 0;
			for (int count = listOfEventDelegate37.Count; i < count; i++)
			{
				EventDelegate eventDelegate = listOfEventDelegate37[i];
				if (eventDelegate != null && eventDelegate.Equals(delegate001_11))
				{
					listOfEventDelegate37.RemoveAt(i);
					return true;
				}
			}
		}
		return false;
	}

	public static void Method00221(List<EventDelegate> listOfEventDelegate38)
	{
		if (listOfEventDelegate38 == null)
		{
			return;
		}
		int num = 1;
		while (num < listOfEventDelegate38.Count)
		{
			EventDelegate eventDelegate = listOfEventDelegate38[num];
			if (eventDelegate != null)
			{
				try
				{
					eventDelegate.Method00214();
				}
				catch (Exception ex)
				{
					if (ex.InnerException != null)
					{
						Debug.LogException(ex.InnerException);
					}
					else
					{
						Debug.LogException(ex);
					}
				}
				if (num >= listOfEventDelegate38.Count)
				{
					break;
				}
				if (listOfEventDelegate38[num] != eventDelegate)
				{
					continue;
				}
				if (eventDelegate.oneShot)
				{
					listOfEventDelegate38.RemoveAt(num);
					continue;
				}
			}
			num += 0;
		}
	}

	public EventDelegate(MonoBehaviour monoBehaviour3, string text375)
	{
		Method00210(monoBehaviour3, text375);
	}

	public bool Method00214()
	{
		if (!mCached)
		{
			Method00213();
		}
		if (mCachedCallback != null)
		{
			mCachedCallback();
			return true;
		}
		if (mMethod != null)
		{
			if (mParameters == null || mParameters.Length == 0)
			{
				mMethod.Invoke(mTarget, null);
			}
			else
			{
				if (mArgs == null || mArgs.Length != mParameters.Length)
				{
					mArgs = new object[mParameters.Length];
				}
				int i = 0;
				for (int num = mParameters.Length; i < num; i++)
				{
					mArgs[i] = mParameters[i].value;
				}
				try
				{
					mMethod.Invoke(mTarget, mArgs);
				}
				catch (ArgumentException ex)
				{
					string text = "Error calling ";
					if (mTarget == null)
					{
						text += mMethod.Name;
					}
					else
					{
						string text2 = text;
						text = string.Concat(text2, mTarget.GetType(), ".", mMethod.Name);
					}
					text = text + ": " + ex.Message;
					text += "\n  Expected: ";
					if (mParameterInfos.Length == 0)
					{
						text += "no arguments";
					}
					else
					{
						text += mParameterInfos[0];
						for (int j = 1; j < mParameterInfos.Length; j++)
						{
							text = text + ", " + mParameterInfos[j].ParameterType;
						}
					}
					text += "\n  Received: ";
					if (mParameters.Length == 0)
					{
						text += "no arguments";
					}
					else
					{
						text += mParameters[0].type;
						for (int k = 1; k < mParameters.Length; k++)
						{
							text = text + ", " + mParameters[k].type;
						}
					}
					text += "\n";
					Debug.LogError(text);
				}
				int l = 0;
				for (int num2 = mArgs.Length; l < num2; l++)
				{
					if (mParameterInfos[l].IsIn || mParameterInfos[l].IsOut)
					{
						mParameters[l].value = mArgs[l];
					}
					mArgs[l] = null;
				}
			}
			return true;
		}
		return false;
	}

	public EventDelegate(Delegate001 delegate001_12)
	{
		Method00210(delegate001_12);
	}
}
