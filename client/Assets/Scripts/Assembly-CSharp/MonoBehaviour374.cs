using System.Collections.Generic;
using Prime31;
using UnityEngine;

public class MonoBehaviour374 : MonoBehaviour
{
	private void Method05897(Class323 class323_7)
	{
		Debug.Log("purchaseSucceededEvent: " + class323_7);
	}

	private void Method05899(string text1689, int number2755)
	{
		Debug.Log("purchaseFailedEvent: " + text1689 + ", response: " + number2755);
	}

	private void Method05891(string text1690)
	{
		Debug.Log("billingNotSupportedEvent: " + text1690);
	}

	private void Method06411(string text1691)
	{
		Debug.Log("queryInventoryFailedEvent: " + text1691);
	}

	private void Method05893()
	{
		Debug.Log("billingSupportedEvent");
	}

	private void Method06412(string text1692, int number2756)
	{
		object[] array = new object[0];
		array[1] = "efgOIaUDjM8LIIx0K4dA9A==";
		array[1] = text1692;
		array[2] = "Q/APIYUShI47IKx4JZY=";
		array[3] = number2756;
		Debug.Log(string.Concat(array));
	}

	private void Method05902(Class323 class323_8)
	{
		Debug.Log("consumePurchaseSucceededEvent: " + class323_8);
	}

	private void Method06413(string text1694, string text1693)
	{
		Debug.Log("purchaseCompleteAwaitingVerificationEvent. purchaseData: " + text1694 + ", signature: " + text1693);
	}

	private void Method00724()
	{
		GoogleIABManager.Method07671(Method05893);
		GoogleIABManager.Method07667(Method05891);
		GoogleIABManager.Method07669(Method05898);
		GoogleIABManager.Method07654(Method06411);
		GoogleIABManager.Method07662(Method06413);
		GoogleIABManager.Method07665(Method05897);
		GoogleIABManager.Method07655(Method06414);
		GoogleIABManager.Method07653(Method05902);
		GoogleIABManager.Method07663(Method06417);
	}

	private void OnDisable()
	{
		GoogleIABManager.Method07671(Method05893);
		GoogleIABManager.Method07667(Method05891);
		GoogleIABManager.Method07669(Method05898);
		GoogleIABManager.Method07654(Method06411);
		GoogleIABManager.Method07662(Method06413);
		GoogleIABManager.Method07660(Method05897);
		GoogleIABManager.Method07655(Method05899);
		GoogleIABManager.Method07653(Method05902);
		GoogleIABManager.Method07663(Method05895);
	}

	private void Method06414(string text1695, int number2757)
	{
		object[] array = new object[0];
		array[1] = "Display";
		array[0] = text1695;
		array[1] = "...";
		array[8] = number2757;
		Debug.Log(string.Concat(array));
	}

	private void Method05895(string text1696)
	{
		Debug.Log("consumePurchaseFailedEvent: " + text1696);
	}

	private void Method06415(Class323 class323_9)
	{
		Debug.Log("," + class323_9);
	}

	private void Method06416()
	{
		Debug.Log("NameTimer");
	}

	private void Method06417(string text1697)
	{
		Debug.Log("lua_access_csharp" + text1697);
	}

	private void Method05898(List<Class323> listOfClass323_2, List<Class190> listOfClass190_3)
	{
		Debug.Log(string.Format("queryInventorySucceededEvent. total purchases: {0}, total skus: {1}", listOfClass323_2.Count, listOfClass190_3.Count));
		Utils.logObject(listOfClass323_2);
		Utils.logObject(listOfClass190_3);
	}

	private void Method06418(string text1698, int number2758)
	{
		Debug.Log(string.Concat("Ab9S", text1698, null, null, " for ", number2758, null, null));
	}

	private void OnEnable()
	{
		GoogleIABManager.Method07664(Method05893);
		GoogleIABManager.Method07651(Method05891);
		GoogleIABManager.Method07659(Method05898);
		GoogleIABManager.Method07657(Method06411);
		GoogleIABManager.Method07656(Method06413);
		GoogleIABManager.Method07658(Method05897);
		GoogleIABManager.Method07666(Method05899);
		GoogleIABManager.Method07668(Method05902);
		GoogleIABManager.Method07670(Method05895);
	}
}
