using System.Collections.Generic;
using UnityEngine;

public static class JJIIJIJJIIIJJIJIIJIIJIIJJIIIJJJJIJIIIIIJJIIIJII
{
	public static AndroidJavaObject JJJJJIJIIJJJJJJJIIJJJIIIJJJIIJIJIIIIJIIJIIIJIIJ(this YandexAppMetricaConfig JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII, AndroidJavaClass JIJIIIIIIIJJIJJJIJIJJIJJJIJIJJIJIJIIJJJIIJIIIJI)
	{
		AndroidJavaObject androidJavaObject = null;
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.yandex.metrica.YandexMetricaConfig"))
		{
			AndroidJavaObject androidJavaObject2 = androidJavaClass.CallStatic<AndroidJavaObject>("newConfigBuilder", new object[1] { JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII.ApiKey });
			if (JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII.Location.HasValue)
			{
				YandexAppMetricaConfig.Coordinates value = JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII.Location.Value;
				androidJavaObject2.Call<AndroidJavaObject>("setLocation", new object[1] { value.JIIJJJIJJJIIIIJJJIIIJJIJJIIIIIJJIIIIIIJIJJJIIJI() });
			}
			if (JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII.AppVersion != null)
			{
				androidJavaObject2.Call<AndroidJavaObject>("setAppVersion", new object[1] { JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII.AppVersion });
			}
			if (JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII.TrackLocationEnabled.HasValue)
			{
				androidJavaObject2.Call<AndroidJavaObject>("setTrackLocationEnabled", new object[1] { JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII.TrackLocationEnabled.Value });
			}
			if (JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII.SessionTimeout.HasValue)
			{
				androidJavaObject2.Call<AndroidJavaObject>("setSessionTimeout", new object[1] { JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII.SessionTimeout.Value });
			}
			if (JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII.ReportCrashesEnabled.HasValue)
			{
				androidJavaObject2.Call<AndroidJavaObject>("setReportCrashesEnabled", new object[1] { JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII.ReportCrashesEnabled.Value });
			}
			bool? loggingEnabled = JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII.LoggingEnabled;
			if (loggingEnabled.HasValue && loggingEnabled.Value)
			{
				androidJavaObject2.Call<AndroidJavaObject>("setLogEnabled", new object[0]);
			}
			if (JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII.CollectInstalledApps.HasValue)
			{
				androidJavaObject2.Call<AndroidJavaObject>("setCollectInstalledApps", new object[1] { JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII.CollectInstalledApps.Value });
			}
			if (JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII.HandleFirstActivationAsUpdateEnabled.HasValue)
			{
				androidJavaObject2.Call<AndroidJavaObject>("handleFirstActivationAsUpdate", new object[1] { JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII.HandleFirstActivationAsUpdateEnabled.Value });
			}
			if (JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII.PreloadInfo.HasValue)
			{
				YandexAppMetricaPreloadInfo value2 = JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII.PreloadInfo.Value;
				AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.yandex.metrica.PreloadInfo");
				AndroidJavaObject androidJavaObject3 = androidJavaClass2.CallStatic<AndroidJavaObject>("newBuilder", new object[1] { value2.TrackingId });
				foreach (KeyValuePair<string, string> item in value2.AdditionalInfo)
				{
					androidJavaObject3.Call<AndroidJavaObject>("setAdditionalParams", new object[2] { item.Key, item.Value });
				}
				androidJavaObject2.Call<AndroidJavaObject>("setPreloadInfo", new object[1] { androidJavaObject3.Call<AndroidJavaObject>("build", new object[0]) });
			}
			androidJavaObject2.Call<AndroidJavaObject>("setReportNativeCrashesEnabled", new object[1] { false });
			return androidJavaObject2.Call<AndroidJavaObject>("build", new object[0]);
		}
	}

	public static AndroidJavaObject JIIJJJIJJJIIIIJJJIIIJJIJJIIIIIJJIIIIIIJIJJJIIJI(this YandexAppMetricaConfig.Coordinates JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII)
	{
		AndroidJavaObject androidJavaObject = new AndroidJavaObject("android.location.Location", string.Empty);
		androidJavaObject.Call("setLatitude", JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII.Latitude);
		androidJavaObject.Call("setLongitude", JJIJIIJIIJIIIJJIJJIIJIIJJJIIIJIIJJIIJIJJJIJJJII.Longitude);
		return androidJavaObject;
	}
}
