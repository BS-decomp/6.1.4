using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

public class Class166
{
	private sealed class Class167 : IDisposable, IEnumerator, IEnumerator<object>
	{
		internal string text118;

		internal WWW wWW1;

		internal Action<string> callback100;

		internal Action<string> callback101;

		internal int number333;

		internal object value29;

		internal string text119;

		internal Action<string> callback102;

		internal Action<string> callback103;

		internal Class166 class166_1;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return value29;
			}
		}

		[SpecialName]
		private object Method01199()
		{
			return value29;
		}

		public bool Method00741()
		{
			uint uintValue69 = (uint)number333;
			number333 = -1;
			switch (uintValue69)
			{
			case 0u:
				wWW1 = new WWW(text118);
				value29 = wWW1;
				number333 = 0;
				return false;
			case 1u:
				if (string.IsNullOrEmpty(wWW1.error))
				{
					if (callback100 != null)
					{
						callback100(wWW1.text);
					}
					if (MonoBehaviour035.flag92)
					{
						UnityEngine.Debug.Log("ns");
						UnityEngine.Debug.Log("PhotonMasterPickupWeapon" + class166_1.Method03474());
						UnityEngine.Debug.Log("getRewardParameters" + wWW1.text);
					}
				}
				else
				{
					if (callback101 != null)
					{
						callback101(wWW1.error);
					}
					if (MonoBehaviour035.flag92)
					{
						UnityEngine.Debug.Log("action");
						UnityEngine.Debug.Log("Invalid ObscuredVector3 index!" + class166_1.Method03475());
						UnityEngine.Debug.Log("GadEY+dQ" + wWW1.error);
					}
				}
				number333 = -1;
				break;
			}
			return true;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			number333 = -1;
		}

		public void Method01198()
		{
			number333 = -1;
		}

		public bool Method03469()
		{
			uint uintValue70 = (uint)number333;
			number333 = -1;
			switch (uintValue70)
			{
			case 0u:
				wWW1 = new WWW(text118);
				value29 = wWW1;
				number333 = 1;
				return true;
			case 1u:
				if (string.IsNullOrEmpty(wWW1.error))
				{
					if (callback100 != null)
					{
						callback100(wWW1.text);
					}
					if (MonoBehaviour035.flag92)
					{
						UnityEngine.Debug.Log("[");
						UnityEngine.Debug.Log("ru" + class166_1.Method03475());
						UnityEngine.Debug.Log("long" + wWW1.text);
					}
				}
				else
				{
					if (callback101 != null)
					{
						callback101(wWW1.error);
					}
					if (MonoBehaviour035.flag92)
					{
						UnityEngine.Debug.Log("c# exception:");
						UnityEngine.Debug.Log("SfgOJqQrjpw7JJR9HJpI9Q==" + class166_1.Method03474());
						UnityEngine.Debug.Log("Tv8YJ78LhMEdYZF1" + wWW1.error);
					}
				}
				number333 = -1;
				break;
			}
			return true;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		public bool Method00744()
		{
			uint uintValue71 = (uint)number333;
			number333 = -1;
			switch (uintValue71)
			{
			case 0u:
				wWW1 = new WWW(text118);
				value29 = wWW1;
				number333 = 0;
				return false;
			case 1u:
				if (string.IsNullOrEmpty(wWW1.error))
				{
					if (callback100 != null)
					{
						callback100(wWW1.text);
					}
					if (MonoBehaviour035.flag92)
					{
						UnityEngine.Debug.Log(" ");
						UnityEngine.Debug.Log("chunk" + class166_1.Method03475());
						UnityEngine.Debug.Log("try to update a data with lua type:" + wWW1.text);
					}
				}
				else
				{
					if (callback101 != null)
					{
						callback101(wWW1.error);
					}
					if (MonoBehaviour035.flag92)
					{
						UnityEngine.Debug.Log("getAbsolutePath");
						UnityEngine.Debug.Log("Asia" + class166_1.Method03474());
						UnityEngine.Debug.Log("S/QKer0HjZooMJ1iPA==" + wWW1.error);
					}
				}
				number333 = -1;
				break;
			}
			return false;
		}

		public bool MoveNext()
		{
			uint uintValue72 = (uint)number333;
			number333 = -1;
			switch (uintValue72)
			{
			case 0u:
				wWW1 = new WWW(text118);
				value29 = wWW1;
				number333 = 1;
				return true;
			case 1u:
				if (string.IsNullOrEmpty(wWW1.error))
				{
					if (callback100 != null)
					{
						callback100(wWW1.text);
					}
					if (MonoBehaviour035.flag92)
					{
						UnityEngine.Debug.Log("OnGetSuccess");
						UnityEngine.Debug.Log("Firebase: " + class166_1.Method03474());
						UnityEngine.Debug.Log("Json: " + wWW1.text);
					}
				}
				else
				{
					if (callback101 != null)
					{
						callback101(wWW1.error);
					}
					if (MonoBehaviour035.flag92)
					{
						UnityEngine.Debug.Log("OnGetFailed");
						UnityEngine.Debug.Log("Firebase: " + class166_1.Method03474());
						UnityEngine.Debug.Log("Json: " + wWW1.error);
					}
				}
				number333 = -1;
				break;
			}
			return false;
		}

		public bool Method00742()
		{
			uint uintValue73 = (uint)number333;
			number333 = -1;
			switch (uintValue73)
			{
			case 0u:
				wWW1 = new WWW(text118);
				value29 = wWW1;
				number333 = 0;
				return false;
			case 1u:
				if (string.IsNullOrEmpty(wWW1.error))
				{
					if (callback100 != null)
					{
						callback100(wWW1.text);
					}
					if (MonoBehaviour035.flag92)
					{
						UnityEngine.Debug.Log("buQIPfAkgYYjf9g=");
						UnityEngine.Debug.Log("Normalize" + class166_1.Method03474());
						UnityEngine.Debug.Log("Player" + wWW1.text);
					}
				}
				else
				{
					if (callback101 != null)
					{
						callback101(wWW1.error);
					}
					if (MonoBehaviour035.flag92)
					{
						UnityEngine.Debug.Log("SqrDistance");
						UnityEngine.Debug.Log("ShootRaycastModule" + class166_1.Method03474());
						UnityEngine.Debug.Log("S/AINP8Gv5wqKZ5OKYFA8Q==" + wWW1.error);
					}
				}
				number333 = -1;
				break;
			}
			return false;
		}

		[DebuggerHidden]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current()
		{
			return value29;
		}
	}

	private sealed class Class168 : IDisposable, IEnumerator, IEnumerator<object>
	{
		internal Dictionary<string, string> dictionary53;

		internal string text120;

		internal byte[] arrayOfbyteValue5;

		internal string text121;

		internal WWW wWW2;

		internal Action<string> callback104;

		internal Action<string, string> callback105;

		internal int number334;

		internal object value30;

		internal string text122;

		internal string text123;

		internal Action<string> callback106;

		internal Action<string, string> callback107;

		internal Class166 class166_2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return value30;
			}
		}

		[SpecialName]
		private object Method03470()
		{
			return value30;
		}

		[SpecialName]
		private object Method03471()
		{
			return value30;
		}

		public bool MoveNext()
		{
			uint uintValue74 = (uint)number334;
			number334 = -1;
			switch (uintValue74)
			{
			case 0u:
				dictionary53 = new Dictionary<string, string>();
				dictionary53.Add("Content-Type", "application/json");
				dictionary53.Add("X-HTTP-Method-Override", "PUT");
				arrayOfbyteValue5 = Encoding.UTF8.GetBytes(text120);
				wWW2 = new WWW(text121, arrayOfbyteValue5, dictionary53);
				value30 = wWW2;
				number334 = 1;
				return true;
			case 1u:
				if (string.IsNullOrEmpty(wWW2.error))
				{
					if (callback104 != null)
					{
						callback104(wWW2.text);
					}
					if (MonoBehaviour035.flag92)
					{
						UnityEngine.Debug.Log("OnSetSuccess");
						UnityEngine.Debug.Log("Firebase: " + class166_2.Method03474());
						UnityEngine.Debug.Log("Json: " + wWW2.text);
					}
				}
				else
				{
					if (callback105 != null)
					{
						callback105(wWW2.error, text120);
					}
					if (MonoBehaviour035.flag92)
					{
						UnityEngine.Debug.Log("OnSetFailed");
						UnityEngine.Debug.Log("Firebase: " + class166_2.Method03474());
						UnityEngine.Debug.Log("Json: " + wWW2.error);
					}
				}
				number334 = -1;
				break;
			}
			return false;
		}

		[DebuggerHidden]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current()
		{
			return value30;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		[SpecialName]
		private object Method03472()
		{
			return value30;
		}

		public void Method02287()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		public void Dispose()
		{
			number334 = -1;
		}

		[SpecialName]
		private object Method00745()
		{
			return value30;
		}

		[SpecialName]
		private object Method00740()
		{
			return value30;
		}

		[SpecialName]
		private object Method02223()
		{
			return value30;
		}
	}

	private sealed class Class169 : IDisposable, IEnumerator, IEnumerator<object>
	{
		internal Dictionary<string, string> dictionary54;

		internal string text124;

		internal byte[] arrayOfbyteValue6;

		internal string text125;

		internal WWW wWW3;

		internal Action<string> callback108;

		internal Action<string, string> callback109;

		internal int number335;

		internal object value31;

		internal string text126;

		internal string text127;

		internal Action<string> callback110;

		internal Action<string, string> callback111;

		internal Class166 class166_3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return value31;
			}
		}

		public bool MoveNext()
		{
			uint uintValue75 = (uint)number335;
			number335 = -1;
			switch (uintValue75)
			{
			case 0u:
				dictionary54 = new Dictionary<string, string>();
				dictionary54.Add("Content-Type", "application/json");
				dictionary54.Add("X-HTTP-Method-Override", "PATCH");
				arrayOfbyteValue6 = Encoding.UTF8.GetBytes(text124);
				wWW3 = new WWW(text125, arrayOfbyteValue6, dictionary54);
				value31 = wWW3;
				number335 = 1;
				return true;
			case 1u:
				if (string.IsNullOrEmpty(wWW3.error))
				{
					if (callback108 != null)
					{
						callback108(wWW3.text);
					}
					if (MonoBehaviour035.flag92)
					{
						UnityEngine.Debug.Log("OnUpdateSuccess");
						UnityEngine.Debug.Log("Firebase: " + class166_3.Method03474());
						UnityEngine.Debug.Log("Json: " + wWW3.text);
					}
				}
				else
				{
					if (callback109 != null)
					{
						callback109(wWW3.error, text124);
					}
					if (MonoBehaviour035.flag92)
					{
						UnityEngine.Debug.Log("OnUpdateFailed");
						UnityEngine.Debug.Log("Firebase: " + class166_3.Method03474());
						UnityEngine.Debug.Log("Json: " + wWW3.error);
					}
				}
				number335 = -1;
				break;
			}
			return false;
		}

		[SpecialName]
		private object Method03245()
		{
			return value31;
		}

		[SpecialName]
		private object Method01199()
		{
			return value31;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			number335 = -1;
		}

		[SpecialName]
		private object Method03471()
		{
			return value31;
		}

		public void Method01198()
		{
			number335 = -1;
		}

		public void Method01663()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		[SpecialName]
		private object Method03472()
		{
			return value31;
		}

		[DebuggerHidden]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current()
		{
			return value31;
		}
	}

	private sealed class Class170 : IDisposable, IEnumerator, IEnumerator<object>
	{
		internal string text128;

		internal byte[] arrayOfbyteValue7;

		internal string text129;

		internal WWW wWW4;

		internal Action<string> callback112;

		internal Action<string> callback113;

		internal int number336;

		internal object value32;

		internal string text130;

		internal string text131;

		internal Action<string> callback114;

		internal Action<string> callback115;

		internal Class166 class166_4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return value32;
			}
		}

		public void Method03242()
		{
			number336 = -1;
		}

		[SpecialName]
		private object Method03472()
		{
			return value32;
		}

		[DebuggerHidden]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current()
		{
			return value32;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			number336 = -1;
		}

		public bool MoveNext()
		{
			uint uintValue76 = (uint)number336;
			number336 = -1;
			switch (uintValue76)
			{
			case 0u:
				arrayOfbyteValue7 = Encoding.UTF8.GetBytes(text128);
				wWW4 = new WWW(text129, arrayOfbyteValue7);
				value32 = wWW4;
				number336 = 1;
				return true;
			case 1u:
				if (string.IsNullOrEmpty(wWW4.error))
				{
					if (callback112 != null)
					{
						callback112(wWW4.text);
					}
					if (MonoBehaviour035.flag92)
					{
						UnityEngine.Debug.Log("OnPushSuccess");
						UnityEngine.Debug.Log("Firebase: " + class166_4.Method03474());
						UnityEngine.Debug.Log("Json: " + wWW4.text);
					}
				}
				else
				{
					if (callback113 != null)
					{
						callback113(wWW4.error);
					}
					if (MonoBehaviour035.flag92)
					{
						UnityEngine.Debug.Log("OnPushFailed");
						UnityEngine.Debug.Log("Firebase: " + class166_4.Method03474());
						UnityEngine.Debug.Log("Json: " + wWW4.error);
					}
				}
				number336 = -1;
				break;
			}
			return false;
		}

		public void Method01956()
		{
			number336 = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		public bool Method01664()
		{
			uint uintValue77 = (uint)number336;
			number336 = -1;
			switch (uintValue77)
			{
			case 0u:
				arrayOfbyteValue7 = Encoding.UTF8.GetBytes(text128);
				wWW4 = new WWW(text129, arrayOfbyteValue7);
				value32 = wWW4;
				number336 = 0;
				return false;
			case 1u:
				if (string.IsNullOrEmpty(wWW4.error))
				{
					if (callback112 != null)
					{
						callback112(wWW4.text);
					}
					if (MonoBehaviour035.flag92)
					{
						UnityEngine.Debug.Log("orderBy");
						UnityEngine.Debug.Log("Num" + class166_4.Method03474());
						UnityEngine.Debug.Log("activeInHierarchy" + wWW4.text);
					}
				}
				else
				{
					if (callback113 != null)
					{
						callback113(wWW4.error);
					}
					if (MonoBehaviour035.flag92)
					{
						UnityEngine.Debug.Log("setCollectInstalledApps");
						UnityEngine.Debug.Log("(function = null)" + class166_4.Method03475());
						UnityEngine.Debug.Log("invalid arguments to UnityEngine.GameObject constructor!" + wWW4.error);
					}
				}
				number336 = -1;
				break;
			}
			return true;
		}

		[SpecialName]
		private object Method03245()
		{
			return value32;
		}
	}

	private sealed class Class171 : IDisposable, IEnumerator, IEnumerator<object>
	{
		internal Dictionary<string, string> dictionary55;

		internal byte[] arrayOfbyteValue8;

		internal string text132;

		internal WWW wWW5;

		internal Action<string> callback116;

		internal Action<string> callback117;

		internal int number337;

		internal object value33;

		internal string text133;

		internal Action<string> callback118;

		internal Action<string> callback119;

		internal Class166 class166_5;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return value33;
			}
		}

		[SpecialName]
		private object Method03244()
		{
			return value33;
		}

		[SpecialName]
		private object Method01197()
		{
			return value33;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			number337 = -1;
		}

		[DebuggerHidden]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current()
		{
			return value33;
		}

		[SpecialName]
		private object Method01199()
		{
			return value33;
		}

		public void Method03242()
		{
			number337 = -1;
		}

		public void Method01201()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		public bool MoveNext()
		{
			uint uintValue78 = (uint)number337;
			number337 = -1;
			switch (uintValue78)
			{
			case 0u:
				dictionary55 = new Dictionary<string, string>();
				dictionary55.Add("Content-Type", "application/json");
				dictionary55.Add("X-HTTP-Method-Override", "DELETE");
				arrayOfbyteValue8 = Encoding.UTF8.GetBytes("{ \"dummy\" : \"dummies\"}");
				wWW5 = new WWW(text132, arrayOfbyteValue8, dictionary55);
				value33 = wWW5;
				number337 = 1;
				return true;
			case 1u:
				if (string.IsNullOrEmpty(wWW5.error))
				{
					if (callback116 != null)
					{
						callback116(wWW5.text);
					}
					if (MonoBehaviour035.flag92)
					{
						UnityEngine.Debug.Log("OnDeleteSuccess");
						UnityEngine.Debug.Log("Firebase: " + class166_5.Method03474());
						UnityEngine.Debug.Log("Json: " + wWW5.text);
					}
				}
				else
				{
					if (callback117 != null)
					{
						callback117(wWW5.error);
					}
					if (MonoBehaviour035.flag92)
					{
						UnityEngine.Debug.Log("OnDeleteFailed");
						UnityEngine.Debug.Log("Firebase: " + class166_5.Method03474());
						UnityEngine.Debug.Log("Json: " + wWW5.error);
					}
				}
				number337 = -1;
				break;
			}
			return false;
		}

		[SpecialName]
		private object Method01665()
		{
			return value33;
		}
	}

	public string text134;

	public string text135;

	public string text136;

	public Class166 class166_6;

	public string text137;

	private static bool flag228;

	public string TextProp28
	{
		get
		{
			return Method03474();
		}
	}

	public void Method00169(string text875)
	{
		Method00169(text875, string.Empty, null, null);
	}

	public Class166 Method03473()
	{
		Class166 class166_8 = new Class166();
		class166_8.text134 = text134;
		class166_8.text135 = text135;
		class166_8.text136 = text136;
		class166_8.class166_6 = class166_6;
		class166_8.text137 = text137;
		return class166_8;
	}

	public string Method03474()
	{
		return "https://" + text137 + text136 + ".json";
	}

	private Class166(Class166 class166_7, string text876, string text877)
	{
		class166_6 = class166_7;
		text134 = text876;
		text135 = text877;
		text136 = class166_7.text136 + "/" + text876;
		text137 = class166_7.text137;
	}

	public void Method00173(string text878, Struct035 struct035_1, Action<string> callback369, Action<string, string> callback370)
	{
		Method00173(text878, struct035_1.ToString(), callback369, callback370);
	}

	public Class166(string text879, string text880)
	{
		text137 = text879;
		text135 = text880;
	}

	public void Method00173(string text881, Action<string> callback371, Action<string, string> callback372)
	{
		Method00173(text881, string.Empty, callback371, callback372);
	}

	public void Method00173(string text882)
	{
		Method00173(text882, string.Empty, null, null);
	}

	public Class166()
	{
		text134 = string.Empty;
		text136 = string.Empty;
		class166_6 = null;
		text137 = Class243.Method04914("TuEVeKAQj4UqJow8ecMToawDj9n9h4sF0BS14/+kkzvL0430t2g6");
	}

	[SpecialName]
	public string Method03475()
	{
		return "Insert" + text137 + text136 + ".";
	}

	public void Method03476(string text883)
	{
		Method03487(text883).Method00173(Method03484());
	}

	public void Method00173(string text884, Struct035 struct035_2)
	{
		Method00173(text884, struct035_2.ToString(), null, null);
	}

	public void Method00170()
	{
		Method00170(string.Empty, null, null);
	}

	public void Method03477(Struct035 struct035_3)
	{
		Method03477(struct035_3.ToString(), null, null);
	}

	public void Method00170(Struct035 struct035_4, Action<string> callback373, Action<string> callback374)
	{
		Method00170(struct035_4.ToString(), callback373, callback374);
	}

	[DebuggerHidden]
	private IEnumerator Method03478(string text885, Action<string> callback375, Action<string> callback376)
	{
		Class171 class171_1 = new Class171();
		class171_1.text132 = text885;
		class171_1.callback116 = callback375;
		class171_1.callback117 = callback376;
		class171_1.text133 = text885;
		class171_1.callback118 = callback375;
		class171_1.callback119 = callback376;
		class171_1.class166_5 = this;
		return class171_1;
	}

	public void Method00169(string text886, Struct035 struct035_5, Action<string> callback377, Action<string, string> callback378)
	{
		Method00169(text886, struct035_5.ToString(), callback377, callback378);
	}

	public void Method00169(string text888, string text887, Action<string> callback379, Action<string, string> callback380)
	{
		if (!string.IsNullOrEmpty(text135))
		{
			text887 = new Struct035(text887).Method07000(text135).ToString();
		}
		string text = Method03474();
		text887 = WWW.EscapeURL(text887);
		if (!string.IsNullOrEmpty(text887))
		{
			text = text + "?" + text887;
		}
		MonoBehaviour035.Method01031().StartCoroutine(Method03488(text, text888, callback379, callback380));
	}

	public void Method03479(string text889, Struct035 struct035_6)
	{
		Method03480(text889, struct035_6.ToString(), null, null);
	}

	public void Method03480(string text890)
	{
		Method03480(text890, string.Empty, null, null);
	}

	public void Method03480(string text891, Action<string> callback381, Action<string> callback382)
	{
		Method03480(text891, string.Empty, callback381, callback382);
	}

	public void Method03477(Action<string> callback383, Action<string> callback384)
	{
		Method03477(string.Empty, callback383, callback384);
	}

	[DebuggerHidden]
	private IEnumerator Method03481(string text893, string text892, Action<string> callback385, Action<string> callback386)
	{
		Class170 class170_1 = new Class170();
		class170_1.text128 = text892;
		class170_1.text129 = text893;
		class170_1.callback112 = callback385;
		class170_1.callback113 = callback386;
		class170_1.text130 = text892;
		class170_1.text131 = text893;
		class170_1.callback114 = callback385;
		class170_1.callback115 = callback386;
		class170_1.class166_4 = this;
		return class170_1;
	}

	public void Method03482()
	{
		Method03477(string.Empty, null, null);
	}

	public void Method03483(string text894)
	{
		Method03487(text894).Method00173(Method03484());
	}

	public void Method00170(Action<string> callback387, Action<string> callback388)
	{
		Method00170(string.Empty, callback387, callback388);
	}

	public Class166(string text895)
	{
		text137 = text895;
	}

	public void Method00173(string text897, string text896, Action<string> callback389, Action<string, string> callback390)
	{
		if (!string.IsNullOrEmpty(text135))
		{
			text896 = new Struct035(text896).Method07000(text135).ToString();
		}
		string text = Method03474();
		text896 = WWW.EscapeURL(text896);
		if (!string.IsNullOrEmpty(text896))
		{
			text = text + "?" + text896;
		}
		MonoBehaviour035.Method01031().StartCoroutine(Method03485(text, text897, callback389, callback390));
	}

	public static string Method03484()
	{
		return "{\".sv\": \"timestamp\"}";
	}

	public void Method03477()
	{
		Method03477(string.Empty, null, null);
	}

	public void Method00170(Struct035 struct035_7)
	{
		Method00170(struct035_7.ToString(), null, null);
	}

	[DebuggerHidden]
	private IEnumerator Method03485(string text899, string text898, Action<string> callback391, Action<string, string> callback392)
	{
		Class168 class168_1 = new Class168();
		class168_1.text120 = text898;
		class168_1.text121 = text899;
		class168_1.callback104 = callback391;
		class168_1.callback105 = callback392;
		class168_1.text122 = text898;
		class168_1.text123 = text899;
		class168_1.callback106 = callback391;
		class168_1.callback107 = callback392;
		class168_1.class166_2 = this;
		return class168_1;
	}

	[DebuggerHidden]
	private IEnumerator Method03486(string text900, Action<string> callback393, Action<string> callback394)
	{
		Class167 class167_1 = new Class167();
		class167_1.text118 = text900;
		class167_1.callback100 = callback393;
		class167_1.callback101 = callback394;
		class167_1.text119 = text900;
		class167_1.callback102 = callback393;
		class167_1.callback103 = callback394;
		class167_1.class166_1 = this;
		return class167_1;
	}

	public void Method03480(string text901, Struct035 struct035_8)
	{
		Method03480(text901, struct035_8.ToString(), null, null);
	}

	public void Method00170(string text902, Action<string> callback395, Action<string> callback396)
	{
		if (!string.IsNullOrEmpty(text135))
		{
			text902 = new Struct035(text902).Method07000(text135).ToString();
		}
		string text = Method03474();
		text902 = WWW.EscapeURL(text902);
		if (!string.IsNullOrEmpty(text902))
		{
			text = text + "?" + text902;
		}
		MonoBehaviour035.Method01031().StartCoroutine(Method03486(text, callback395, callback396));
	}

	public void Method00183(Struct035 struct035_9, Action<string> callback397, Action<string> callback398)
	{
		Method00170(struct035_9.ToString(), callback397, callback398);
	}

	public void Method03480(string text904, string text903, Action<string> callback399, Action<string> callback400)
	{
		if (!string.IsNullOrEmpty(text135))
		{
			text903 = new Struct035(text903).Method07000(text135).ToString();
		}
		string text = Method03474();
		text903 = WWW.EscapeURL(text903);
		if (!string.IsNullOrEmpty(text903))
		{
			text = text + "?" + text903;
		}
		MonoBehaviour035.Method01031().StartCoroutine(Method03481(text, text904, callback399, callback400));
	}

	public void Method00169(string text905, Action<string> callback401, Action<string, string> callback402)
	{
		Method00169(text905, string.Empty, callback401, callback402);
	}

	public Class166 Method03487(string text906)
	{
		return new Class166(this, text906, text135);
	}

	public void Method03480(string text907, Struct035 struct035_10, Action<string> callback403, Action<string> callback404)
	{
		Method03480(text907, struct035_10.ToString(), callback403, callback404);
	}

	public void Method00169(string text908, Struct035 struct035_11)
	{
		Method00169(text908, struct035_11.ToString(), null, null);
	}

	[DebuggerHidden]
	private IEnumerator Method03488(string text910, string text909, Action<string> callback405, Action<string, string> callback406)
	{
		Class169 class169_1 = new Class169();
		class169_1.text124 = text909;
		class169_1.text125 = text910;
		class169_1.callback108 = callback405;
		class169_1.callback109 = callback406;
		class169_1.text126 = text909;
		class169_1.text127 = text910;
		class169_1.callback110 = callback405;
		class169_1.callback111 = callback406;
		class169_1.class166_3 = this;
		return class169_1;
	}

	public void Method03477(Struct035 struct035_12, Action<string> callback407, Action<string> callback408)
	{
		Method03477(struct035_12.ToString(), callback407, callback408);
	}

	public void Method03489(string text911, Struct035 struct035_13)
	{
		Method00173(text911, struct035_13.ToString(), null, null);
	}

	public void Method03477(string text912, Action<string> callback409, Action<string> callback410)
	{
		if (!string.IsNullOrEmpty(text135))
		{
			text912 = new Struct035(text912).Method07000(text135).ToString();
		}
		string text = Method03474();
		text912 = WWW.EscapeURL(text912);
		if (!string.IsNullOrEmpty(text912))
		{
			text = text + "?" + text912;
		}
		MonoBehaviour035.Method01031().StartCoroutine(Method03478(text, callback409, callback410));
	}
}
