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
		public object JIIJIIIJIIIJJJIIIIIJIIJJIIJIJJIJJIJIJJIJJIJJIJJ()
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
		public void IJJIJIJIIJIIJJJJJIJJJIJIIIJIJIJIIJJJJJJIIJIIJII(object IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI)
		{
			mValue = IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI;
		}

		[SpecialName]
		public void IIJJJJJIJIJIIJJIJIIIIJJJJIIIIIIIIJIIIIJIIIJJJII(object IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI)
		{
			mValue = IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI;
		}

		[SpecialName]
		public void IJJIIJIIIJJIJIJIIIIIJIIJJIJJIIJIJIIIIJIJJJJIIII(object IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI)
		{
			mValue = IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI;
		}

		public Parameter(object IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII)
		{
			mValue = IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII;
		}

		public Parameter(UnityEngine.Object JJJJJIJJIIJJJJIIIIJJIJJJJJJIIJJIIIIIIIIJJIIJIII, string JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII)
		{
			obj = JJJJJIJJIIJJJJIIIIJJIJJJJJJIIJJIIIIIIIIJJIIJIII;
			field = JIJIJIJIIIJIJIJIIJIIJJIIIJJJJIIJIIJIJIJJIIJIIII;
		}

		[SpecialName]
		public void JJIJJIJIJJIJJIJJIIJIIIIJIIIIIJIJIIIJIJIIIJIJJJJ(object IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI)
		{
			mValue = IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI;
		}

		[SpecialName]
		public Type IJJJJIIIIJJIJIJJJIIIIIIJIIJJIJIJJJJJIJIJJIIIIII()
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

	public delegate void IIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ();

	[SerializeField]
	private MonoBehaviour mTarget;

	[SerializeField]
	private string mMethodName;

	[SerializeField]
	private Parameter[] mParameters;

	public bool oneShot;

	[NonSerialized]
	private IIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ mCachedCallback;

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
				IJIIIIIIJJIIIJIJJIJIJJIJIIJJJIIIIJJIIJIJJIJIIIJ();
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
				IJIIIIIIJJIIIJIJJIJIJJIJIIJJJIIIIJJIIJIJJIJIIIJ();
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
				IJIIIIIIJJIIIJIJJIJIJJIJIIJJJIIIIJJIIJIJJIJIIIJ();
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

	public void JJIJIIIIJJJIIIJJIJJJIJJJJJJIJJJJIJIIJIIJJJJIJII()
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

	public static void IJIJJJJJIJIJJJJJIIIIJIIJJIJJIJIIIIJIJIIJJJJIJJI(List<EventDelegate> JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII, EventDelegate JJIJJIIJIIIIIIJJIJJJIIJJJIIJJIIIJIIIJIJIJIIJIJI)
	{
		if (JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII != null)
		{
			JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII.Clear();
			JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII.Add(JJIJJIIJIIIIIIJJIJJJIIJJJIIJJIIIJIIIJIJIJIIJIJI);
		}
	}

	public override bool Equals(object JJJJJIJJIIJJJJIIIIJJIJJJJJJIIJJIIIIIIIIJJIIJIII)
	{
		if (JJJJJIJJIIJJJJIIIIJJIJJJJJJIIJJIIIIIIIIJJIIJIII == null)
		{
			return !isValid;
		}
		if (JJJJJIJJIIJJJJIIIIJJIJJJJJJIIJJIIIIIIIIJJIIJIII is IIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ)
		{
			IIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ iIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ = JJJJJIJJIIJJJJIIIIJJIJJJJJJIIJJIIIIIIIIJJIIJIII as IIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ;
			if (iIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ.Equals(mCachedCallback))
			{
				return true;
			}
			MonoBehaviour monoBehaviour = iIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ.Target as MonoBehaviour;
			return mTarget == monoBehaviour && string.Equals(mMethodName, IIIJIIJIIJIJJIIJIIIJIIJJIJIJIIJJJIIJJIJIIJIJJJJ(iIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ));
		}
		if (JJJJJIJJIIJJJJIIIIJJIJJJJJJIIJJIIIIIIIIJJIIJIII is EventDelegate)
		{
			EventDelegate eventDelegate = JJJJJIJJIIJJJJIIIIJJIJJJJJJIIJJIIIIIIIIJJIIJIII as EventDelegate;
			return mTarget == eventDelegate.mTarget && string.Equals(mMethodName, eventDelegate.mMethodName);
		}
		return false;
	}

	public void JJIIIIJIJIJIIJJIIJJIIJIIJJIJJIJIIJIJJIJJIJIJJJI()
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

	public static void JIIIJIJJIIIIJJJJJJJIIIJJIIJIIJJIJJJJJIJJIJIIIJJ(List<EventDelegate> JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII, EventDelegate JIIJIJIIJIJIIJIJJIIIJJIJIIJIJJJJIJIIIIJIIJJJJJJ)
	{
		JIIIJIJJIIIIJJJJJJJIIIJJIIJIIJJIJJJJJIJJIJIIIJJ(JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII, JIIJIJIIJIJIIJIJJIIIJJIJIIJIJJJJIJIIIIJIIJJJJJJ, JIIJIJIIJIJIIJIJJIIIJJIJIIJIJJJJIJIIIIJIIJJJJJJ.oneShot);
	}

	private void IJIIIIIIJJIIIJIJJIJIJJIJIIJJJIIIIJJIIJIJJIJIIIJ()
	{
		mCached = true;
		if (mRawDelegate || (mCachedCallback != null && !(mCachedCallback.Target as MonoBehaviour != mTarget) && !(IIIJIIJIIJIJJIIJIIIJIIJJIJIJIIJJJIIJJIJIIJIJJJJ(mCachedCallback) != mMethodName)) || !(mTarget != null) || string.IsNullOrEmpty(mMethodName))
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
			mCachedCallback = (IIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ)Delegate.CreateDelegate(typeof(IIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ), mTarget, mMethodName);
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

	public void JJJJJJJIJJIJIIIJJIJIIJJJJJIIJJJIIJJJIJJIJJIJJJI()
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

	public static void JIJJJIJJIJJJIJIJJJIJJIJJJJJJJIIIJIIJIJIJIJIIJII(List<EventDelegate> JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII)
	{
		if (JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII == null)
		{
			return;
		}
		int num = 0;
		while (num < JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII.Count)
		{
			EventDelegate eventDelegate = JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII[num];
			if (eventDelegate != null)
			{
				try
				{
					eventDelegate.JIJJJIJJIJJJIJIJJJIJJIJJJJJJJIIIJIIJIJIJIJIIJII();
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
				if (num >= JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII.Count)
				{
					break;
				}
				if (JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII[num] != eventDelegate)
				{
					continue;
				}
				if (eventDelegate.oneShot)
				{
					JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII.RemoveAt(num);
					continue;
				}
			}
			num++;
		}
	}

	public void IJIJJJJJIJIJJJJJIIIIJIIJJIJJIJIIIIJIJIIJJJJIJJI(MonoBehaviour JIJIIJJJIIIJJIIIIIJIIJJJJIJJIJJJJJJIIJIIJIIJJJJ, string JIJJIIIJJJJIJJJIIIJIIJIIJJIIIJIJJJIIJIIJIIIJJII)
	{
		JJJJJJJIJJIJIIIJJIJIIJJJJJIIJJJIIJJJIJJIJJIJJJI();
		mTarget = JIJIIJJJIIIJJIIIIIJIIJJJJIJJIJJJJJJIIJIIJIIJJJJ;
		mMethodName = JIJJIIIJJJJIJJJIIIJIIJIIJJIIIJIJJJIIJIIJIIIJJII;
	}

	private static string IIIJIIJIIJIJJIIJIIIJIIJJIJIJIIJJJIIJJIJIIJIJJJJ(IIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ JIIIJJIJJJJJJIIIJJJJJJJIIIJIJIJJIIJIJJJIIIJIJJJ)
	{
		return JIIIJJIJJJJJJIIIJJJJJJJIIIJIJIJJIIJIJJJIIIJIJJJ.Method.Name;
	}

	public static EventDelegate IJIJJJJJIJIJJJJJIIIIJIIJJIJJIJIIIIJIJIIJJJJIJJI(List<EventDelegate> JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII, IIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ JIIIJJIJJJJJJIIIJJJJJJJIIIJIJIJJIIJIJJJIIIJIJJJ)
	{
		if (JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII != null)
		{
			EventDelegate eventDelegate = new EventDelegate(JIIIJJIJJJJJJIIIJJJJJJJIIIJIJIJJIIJIJJJIIIJIJJJ);
			JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII.Clear();
			JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII.Add(eventDelegate);
			return eventDelegate;
		}
		return null;
	}

	public static void JIIIJIJJIIIIJJJJJJJIIIJJIIJIIJJIJJJJJIJJIJIIIJJ(List<EventDelegate> JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII, EventDelegate JIIJIJIIJIJIIJIJJIIIJJIJIIJIJJJJIJIIIIJIIJJJJJJ, bool IIIJJIIIIJJIIJJJJIIJJJJIJJIJIJJIJJJJJJIJJIJIIJI)
	{
		if (JIIJIJIIJIJIIJIJJIIIJJIJIIJIJJJJIJIIIIJIIJJJJJJ.mRawDelegate || JIIJIJIIJIJIIJIJJIIIJJIJIIJIJJJJIJIIIIJIIJJJJJJ.target == null || string.IsNullOrEmpty(JIIJIJIIJIJIIJIJJIIIJJIJIIJIJJJJIJIIIIJIIJJJJJJ.methodName))
		{
			JIIIJIJJIIIIJJJJJJJIIIJJIIJIIJJIJJJJJIJJIJIIIJJ(JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII, JIIJIJIIJIJIIJIJJIIIJJIJIIJIJJJJIJIIIIJIIJJJJJJ.mCachedCallback, IIIJJIIIIJJIIJJJJIIJJJJIJJIJIJJIJJJJJJIJJIJIIJI);
		}
		else if (JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII != null)
		{
			int i = 0;
			for (int count = JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII.Count; i < count; i++)
			{
				EventDelegate eventDelegate = JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII[i];
				if (eventDelegate != null && eventDelegate.Equals(JIIJIJIIJIJIIJIJJIIIJJIJIIJIJJJJIJIIIIJIIJJJJJJ))
				{
					return;
				}
			}
			EventDelegate eventDelegate2 = new EventDelegate(JIIJIJIIJIJIIJIJJIIIJJIJIIJIJJJJIJIIIIJIIJJJJJJ.target, JIIJIJIIJIJIIJIJJIIIJJIJIIJIJJJJIJIIIIJIIJJJJJJ.methodName);
			eventDelegate2.oneShot = IIIJJIIIIJJIIJJJJIIJJJJIJJIJIJJIJJJJJJIJJIJIIJI;
			if (JIIJIJIIJIJIIJIJJIIIJJIJIIJIJJJJIJIIIIJIIJJJJJJ.mParameters != null && JIIJIJIIJIJIIJIJJIIIJJIJIIJIJJJJIJIIIIJIIJJJJJJ.mParameters.Length > 0)
			{
				eventDelegate2.mParameters = new Parameter[JIIJIJIIJIJIIJIJJIIIJJIJIIJIJJJJIJIIIIJIIJJJJJJ.mParameters.Length];
				for (int j = 0; j < JIIJIJIIJIJIIJIJJIIIJJIJIIJIJJJJIJIIIIJIIJJJJJJ.mParameters.Length; j++)
				{
					eventDelegate2.mParameters[j] = JIIJIJIIJIJIIJIJJIIIJJIJIIJIJJJJIJIIIIJIIJJJJJJ.mParameters[j];
				}
			}
			JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII.Add(eventDelegate2);
		}
		else
		{
			Debug.LogWarning("Attempting to add a callback to a list that's null");
		}
	}

	private static bool IJIJIJIIJJIIJIJIIIIJJJIJIIJIIJJJJIIJJIJIJIJIJJI(IIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ JIIIJJIJJJJJJIIIJJJJJJJIIIJIJIJJIIJIJJJIIIJIJJJ)
	{
		return JIIIJJIJJJJJJIIIJJJJJJJIIIJIJIJJIIJIJJJIIIJIJJJ != null && JIIIJJIJJJJJJIIIJJJJJJJIIIJIJIJJIIJIJJJIIIJIJJJ.Method != null;
	}

	public static EventDelegate JIIIJIJJIIIIJJJJJJJIIIJJIIJIIJJIJJJJJIJJIJIIIJJ(List<EventDelegate> JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII, IIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ JIIIJJIJJJJJJIIIJJJJJJJIIIJIJIJJIIJIJJJIIIJIJJJ, bool IIIJJIIIIJJIIJJJJIIJJJJIJJIJIJJIJJJJJJIJJIJIIJI)
	{
		if (JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII != null)
		{
			int i = 0;
			for (int count = JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII.Count; i < count; i++)
			{
				EventDelegate eventDelegate = JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII[i];
				if (eventDelegate != null && eventDelegate.Equals(JIIIJJIJJJJJJIIIJJJJJJJIIIJIJIJJIIJIJJJIIIJIJJJ))
				{
					return eventDelegate;
				}
			}
			EventDelegate eventDelegate2 = new EventDelegate(JIIIJJIJJJJJJIIIJJJJJJJIIIJIJIJJIIJIJJJIIIJIJJJ);
			eventDelegate2.oneShot = IIIJJIIIIJJIIJJJJIIJJJJIJJIJIJJIJJJJJJIJJIJIIJI;
			JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII.Add(eventDelegate2);
			return eventDelegate2;
		}
		Debug.LogWarning("Attempting to add a callback to a list that's null");
		return null;
	}

	public static EventDelegate IJIIJJJJIJIJIIJIIIJIJJIIIIJJJIJIJJJJIIIIIJIIJJI(List<EventDelegate> JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII, IIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ JIIIJJIJJJJJJIIIJJJJJJJIIIJIJIJJIIJIJJJIIIJIJJJ)
	{
		if (JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII != null)
		{
			EventDelegate eventDelegate = new EventDelegate(JIIIJJIJJJJJJIIIJJJJJJJIIIJIJIJJIIJIJJJIIIJIJJJ);
			JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII.Clear();
			JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII.Add(eventDelegate);
			return eventDelegate;
		}
		return null;
	}

	public static EventDelegate JIIIJIJJIIIIJJJJJJJIIIJJIIJIIJJIJJJJJIJJIJIIIJJ(List<EventDelegate> JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII, IIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ JIIIJJIJJJJJJIIIJJJJJJJIIIJIJIJJIIJIJJJIIIJIJJJ)
	{
		return JIIIJIJJIIIIJJJJJJJIIIJJIIJIIJJIJJJJJIJJIJIIIJJ(JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII, JIIIJJIJJJJJJIIIJJJJJJJIIIJIJIJJIIJIJJJIIIJIJJJ, false);
	}

	private void IJIJJJJJIJIJJJJJIIIIJIIJJIJJIJIIIIJIJIIJJJJIJJI(IIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ JIJIIJJIJIIJIJIJIJJJJJIIJIIJIIIIIIIJJIJIIIIIJIJ)
	{
		JJJJJJJIJJIJIIIJJIJIIJJJJJIIJJJIIJJJIJJIJJIJJJI();
		if (JIJIIJJIJIIJIJIJIJJJJJIIJIIJIIIIIIIJJIJIIIIIJIJ != null && IJIJIJIIJJIIJIJIIIIJJJIJIIJIIJJJJIIJJIJIJIJIJJI(JIJIIJJIJIIJIJIJIJJJJJIIJIIJIIIIIIIJJIJIIIIIJIJ))
		{
			mTarget = JIJIIJJIJIIJIJIJIJJJJJIIJIIJIIIIIIIJJIJIIIIIJIJ.Target as MonoBehaviour;
			if (mTarget == null)
			{
				mRawDelegate = true;
				mCachedCallback = JIJIIJJIJIIJIJIJIJJJJJIIJIIJIIIIIIIJJIJIIIIIJIJ;
				mMethodName = null;
			}
			else
			{
				mMethodName = IIIJIIJIIJIJJIIJIIIJIIJJIJIJIIJJJIIJJIJIIJIJJJJ(JIJIIJJIJIIJIJIJIJJJJJIIJIIJIIIIIIIJJIJIIIIIJIJ);
				mRawDelegate = false;
			}
		}
	}

	public static bool IJIJIJIIJJIIJIJIIIIJJJIJIIJIIJJJJIIJJIJIJIJIJJI(List<EventDelegate> JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII)
	{
		if (JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII != null)
		{
			int i = 0;
			for (int count = JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII.Count; i < count; i++)
			{
				EventDelegate eventDelegate = JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII[i];
				if (eventDelegate != null && eventDelegate.isValid)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool IJIIJJIIJJJJIIIJJIIJIJIJJJIIJJIJIJIJJJIJIIJIJII(IIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ JIIIJJIJJJJJJIIIJJJJJJJIIIJIJIJJIIJIJJJIIIJIJJJ)
	{
		return JIIIJJIJJJJJJIIIJJJJJJJIIIJIJIJJIIJIJJJIIIJIJJJ != null && JIIIJJIJJJJJJIIIJJJJJJJIIIJIJIJJIIJIJJJIIIJIJJJ.Method == null;
	}

	public override int GetHashCode()
	{
		return s_Hash;
	}

	private void JJJIJJIJIIIJIJIJJIJJIIJJJJIJJIJJJJJIIIJIIJIIIII(IIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ JIJIIJJIJIIJIJIJIJJJJJIIJIIJIIIIIIIJJIJIIIIIJIJ)
	{
		JJIJIIIIJJJIIIJJIJJJIJJJJJJIJJJJIJIIJIIJJJJIJII();
		if (JIJIIJJIJIIJIJIJIJJJJJIIJIIJIIIIIIIJJIJIIIIIJIJ != null && IJIIJJIIJJJJIIIJJIIJIJIJJJIIJJIJIJIJJJIJIIJIJII(JIJIIJJIJIIJIJIJIJJJJJIIJIIJIIIIIIIJJIJIIIIIJIJ))
		{
			mTarget = JIJIIJJIJIIJIJIJIJJJJJIIJIIJIIIIIIIJJIJIIIIIJIJ.Target as MonoBehaviour;
			if (mTarget == null)
			{
				mRawDelegate = true;
				mCachedCallback = JIJIIJJIJIIJIJIJIJJJJJIIJIIJIIIIIIIJJIJIIIIIJIJ;
				mMethodName = null;
			}
			else
			{
				mMethodName = IIIJIIJIIJIJJIIJIIIJIIJJIJIJIIJJJIIJJIJIIJIJJJJ(JIJIIJJIJIIJIJIJIJJJJJIIJIIJIIIIIIIJJIJIIIIIJIJ);
				mRawDelegate = true;
			}
		}
	}

	public virtual int JJIIJJIIJIJIIIJIJJJIIIJIJIIIJJIIJIIJIJIIJJJJIJJ()
	{
		return s_Hash;
	}

	public static bool JJJIJJJIIIIJJJJJIIJJIJJIJJJJJJJIIJIJJJJJJIIIJIJ(List<EventDelegate> JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII, EventDelegate JIIJIJIIJIJIIJIJJIIIJJIJIIJIJJJJIJIIIIJIIJJJJJJ)
	{
		if (JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII != null)
		{
			int i = 0;
			for (int count = JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII.Count; i < count; i++)
			{
				EventDelegate eventDelegate = JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII[i];
				if (eventDelegate != null && eventDelegate.Equals(JIIJIJIIJIJIIJIJJIIIJJIJIIJIJJJJIJIIIIJIIJJJJJJ))
				{
					JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII.RemoveAt(i);
					return true;
				}
			}
		}
		return false;
	}

	public static bool JJJIJJJIIIIJJJJJIIJJIJJIJJJJJJJIIJIJJJJJJIIIJIJ(List<EventDelegate> JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII, IIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ JIIIJJIJJJJJJIIIJJJJJJJIIIJIJIJJIIJIJJJIIIJIJJJ)
	{
		if (JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII != null)
		{
			int i = 0;
			for (int count = JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII.Count; i < count; i++)
			{
				EventDelegate eventDelegate = JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII[i];
				if (eventDelegate != null && eventDelegate.Equals(JIIIJJIJJJJJJIIIJJJJJJJIIIJIJIJJIIJIJJJIIIJIJJJ))
				{
					JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII.RemoveAt(i);
					return true;
				}
			}
		}
		return false;
	}

	public static void IJJIJJIJIJJJJJIIIJJIIIIIJJIJIJJIIIJJIIJIJIIIIIJ(List<EventDelegate> JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII)
	{
		if (JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII == null)
		{
			return;
		}
		int num = 1;
		while (num < JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII.Count)
		{
			EventDelegate eventDelegate = JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII[num];
			if (eventDelegate != null)
			{
				try
				{
					eventDelegate.JIJJJIJJIJJJIJIJJJIJJIJJJJJJJIIIJIIJIJIJIJIIJII();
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
				if (num >= JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII.Count)
				{
					break;
				}
				if (JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII[num] != eventDelegate)
				{
					continue;
				}
				if (eventDelegate.oneShot)
				{
					JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII.RemoveAt(num);
					continue;
				}
			}
			num += 0;
		}
	}

	public EventDelegate(MonoBehaviour JIJIIJJJIIIJJIIIIIJIIJJJJIJJIJJJJJJIIJIIJIIJJJJ, string JIJJIIIJJJJIJJJIIIJIIJIIJJIIIJIJJJIIJIIJIIIJJII)
	{
		IJIJJJJJIJIJJJJJIIIIJIIJJIJJIJIIIIJIJIIJJJJIJJI(JIJIIJJJIIIJJIIIIIJIIJJJJIJJIJJJJJJIIJIIJIIJJJJ, JIJJIIIJJJJIJJJIIIJIIJIIJJIIIJIJJJIIJIIJIIIJJII);
	}

	public bool JIJJJIJJIJJJIJIJJJIJJIJJJJJJJIIIJIIJIJIJIJIIJII()
	{
		if (!mCached)
		{
			IJIIIIIIJJIIIJIJJIJIJJIJIIJJJIIIIJJIIJIJJIJIIIJ();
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

	public EventDelegate(IIIJIJIJIJJJIIJJJJJJJIJJIJJIJJJJIJIIJJIJJJIJIJJ JIJIIJJIJIIJIJIJIJJJJJIIJIIJIIIIIIIJJIJIIIIIJIJ)
	{
		IJIJJJJJIJIJJJJJIIIIJIIJJIJJIJIIIIJIJIIJJJJIJJI(JIJIIJJIJIIJIJIJIJJJJJIIJIIJIIIIIIIJJIJIIIIIJIJ);
	}
}
