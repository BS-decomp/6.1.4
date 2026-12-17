using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Prime31
{
	public class GoogleIABManager : AbstractManager
	{
		private static Action callback247;

		private static Action<string> callback248;

		private static Action<List<Class323>, List<Class190>> callback249;

		private static Action<string> callback250;

		private static Action<string, string> callback251;

		private static Action<Class323> callback252;

		private static Action<string, int> callback253;

		private static Action<Class323> callback254;

		private static Action<string> callback255;

		public static event Action Event018
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				Method07664(value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				Method07671(value);
			}
		}

		public static event Action<string> Event019
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				Method07651(value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				Method07667(value);
			}
		}

		public static event Action<List<Class323>, List<Class190>> Event020
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				Method07659(value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				Method07669(value);
			}
		}

		public static event Action<string> Event021
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				Method07657(value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				Method07654(value);
			}
		}

		public static event Action<string, string> Event022
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				Method07656(value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				Method07662(value);
			}
		}

		public static event Action<Class323> Event023
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				Method07658(value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				Method07660(value);
			}
		}

		public static event Action<string, int> Event024
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				Method07666(value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				Method07655(value);
			}
		}

		public static event Action<Class323> Event025
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				Method07668(value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				Method07653(value);
			}
		}

		public static event Action<string> Event026
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				Method07670(value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				Method07663(value);
			}
		}

		public void purchaseSucceeded(string json)
		{
			GoogleIABManager.callback252.fire(new Class323(json));
		}

		public void queryInventoryFailed(string error)
		{
			GoogleIABManager.callback250.fire(error);
		}

		public void consumePurchaseSucceeded(string json)
		{
			if (GoogleIABManager.callback254 != null)
			{
				GoogleIABManager.callback254.fire(new Class323(json));
			}
		}

		public void billingSupported(string empty)
		{
			GoogleIABManager.callback247.fire();
		}

		[SpecialName]
		public static void Method07650(Action<string, int> callback533)
		{
			GoogleIABManager.callback253 = (Action<string, int>)Delegate.Combine(GoogleIABManager.callback253, callback533);
		}

		static GoogleIABManager()
		{
			AbstractManager.initialize(typeof(GoogleIABManager));
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public static void Method07651(Action<string> callback534)
		{
			GoogleIABManager.callback248 = (Action<string>)Delegate.Combine(GoogleIABManager.callback248, callback534);
		}

		[SpecialName]
		public static void Method07652(Action<Class323> callback535)
		{
			GoogleIABManager.callback252 = (Action<Class323>)Delegate.Remove(GoogleIABManager.callback252, callback535);
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public static void Method07653(Action<Class323> callback536)
		{
			GoogleIABManager.callback254 = (Action<Class323>)Delegate.Remove(GoogleIABManager.callback254, callback536);
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public static void Method07654(Action<string> callback537)
		{
			GoogleIABManager.callback250 = (Action<string>)Delegate.Remove(GoogleIABManager.callback250, callback537);
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public static void Method07655(Action<string, int> callback538)
		{
			GoogleIABManager.callback253 = (Action<string, int>)Delegate.Remove(GoogleIABManager.callback253, callback538);
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public static void Method07656(Action<string, string> callback539)
		{
			GoogleIABManager.callback251 = (Action<string, string>)Delegate.Combine(GoogleIABManager.callback251, callback539);
		}

		public void queryInventorySucceeded(string json)
		{
			if (GoogleIABManager.callback249 != null)
			{
				Dictionary<string, object> dictionary = json.dictionaryFromJson();
				GoogleIABManager.callback249(Class323.Method03959(dictionary["purchases"] as List<object>), Class190.Method03959(dictionary["skus"] as List<object>));
			}
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public static void Method07657(Action<string> callback540)
		{
			GoogleIABManager.callback250 = (Action<string>)Delegate.Combine(GoogleIABManager.callback250, callback540);
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public static void Method07658(Action<Class323> callback541)
		{
			GoogleIABManager.callback252 = (Action<Class323>)Delegate.Combine(GoogleIABManager.callback252, callback541);
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public static void Method07659(Action<List<Class323>, List<Class190>> callback542)
		{
			GoogleIABManager.callback249 = (Action<List<Class323>, List<Class190>>)Delegate.Combine(GoogleIABManager.callback249, callback542);
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public static void Method07660(Action<Class323> callback543)
		{
			GoogleIABManager.callback252 = (Action<Class323>)Delegate.Remove(GoogleIABManager.callback252, callback543);
		}

		public void purchaseFailed(string json)
		{
			if (GoogleIABManager.callback253 != null)
			{
				Dictionary<string, object> dictionary = Json.decode<Dictionary<string, object>>(json);
				GoogleIABManager.callback253(dictionary["result"].ToString(), int.Parse(dictionary["response"].ToString()));
			}
		}

		public void Method07661(string json)
		{
			if (GoogleIABManager.callback253 != null)
			{
				Dictionary<string, object> dictionary = Json.decode<Dictionary<string, object>>(json);
				GoogleIABManager.callback253(dictionary["uint"].ToString(), int.Parse(dictionary["setLocation"].ToString()));
			}
		}

		public void purchaseCompleteAwaitingVerification(string json)
		{
			if (GoogleIABManager.callback251 != null)
			{
				Dictionary<string, object> dictionary = json.dictionaryFromJson();
				string arg = dictionary["purchaseData"].ToString();
				string arg2 = dictionary["signature"].ToString();
				GoogleIABManager.callback251(arg, arg2);
			}
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public static void Method07662(Action<string, string> callback544)
		{
			GoogleIABManager.callback251 = (Action<string, string>)Delegate.Remove(GoogleIABManager.callback251, callback544);
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public static void Method07663(Action<string> callback545)
		{
			GoogleIABManager.callback255 = (Action<string>)Delegate.Remove(GoogleIABManager.callback255, callback545);
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public static void Method07664(Action callback546)
		{
			GoogleIABManager.callback247 = (Action)Delegate.Combine(GoogleIABManager.callback247, callback546);
		}

		public void consumePurchaseFailed(string error)
		{
			GoogleIABManager.callback255.fire(error);
		}

		[SpecialName]
		public static void Method07665(Action<Class323> callback547)
		{
			GoogleIABManager.callback252 = (Action<Class323>)Delegate.Remove(GoogleIABManager.callback252, callback547);
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public static void Method07666(Action<string, int> callback548)
		{
			GoogleIABManager.callback253 = (Action<string, int>)Delegate.Combine(GoogleIABManager.callback253, callback548);
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public static void Method07667(Action<string> callback549)
		{
			GoogleIABManager.callback248 = (Action<string>)Delegate.Remove(GoogleIABManager.callback248, callback549);
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public static void Method07668(Action<Class323> callback550)
		{
			GoogleIABManager.callback254 = (Action<Class323>)Delegate.Combine(GoogleIABManager.callback254, callback550);
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public static void Method07669(Action<List<Class323>, List<Class190>> callback551)
		{
			GoogleIABManager.callback249 = (Action<List<Class323>, List<Class190>>)Delegate.Remove(GoogleIABManager.callback249, callback551);
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public static void Method07670(Action<string> callback552)
		{
			GoogleIABManager.callback255 = (Action<string>)Delegate.Combine(GoogleIABManager.callback255, callback552);
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public static void Method07671(Action callback553)
		{
			GoogleIABManager.callback247 = (Action)Delegate.Remove(GoogleIABManager.callback247, callback553);
		}

		[SpecialName]
		public static void Method07672(Action<string> callback554)
		{
			GoogleIABManager.callback255 = (Action<string>)Delegate.Remove(GoogleIABManager.callback255, callback554);
		}

		public void billingNotSupported(string error)
		{
			GoogleIABManager.callback248.fire(error);
		}
	}
}
