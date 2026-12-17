using System.Collections.Generic;
using UnityEngine;

public static class Class311
{
	public static AndroidJavaObject Method05928(this YandexAppMetricaConfig yandexAppMetricaConfig10, AndroidJavaClass androidJavaClass7)
	{
		AndroidJavaObject androidJavaObject = null;
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.yandex.metrica.YandexMetricaConfig"))
		{
			AndroidJavaObject androidJavaObject2 = androidJavaClass.CallStatic<AndroidJavaObject>("newConfigBuilder", new object[1] { yandexAppMetricaConfig10.ApiKey });
			if (yandexAppMetricaConfig10.Location.HasValue)
			{
				YandexAppMetricaConfig.Coordinates value = yandexAppMetricaConfig10.Location.Value;
				androidJavaObject2.Call<AndroidJavaObject>("setLocation", new object[1] { value.Method05929() });
			}
			if (yandexAppMetricaConfig10.AppVersion != null)
			{
				androidJavaObject2.Call<AndroidJavaObject>("setAppVersion", new object[1] { yandexAppMetricaConfig10.AppVersion });
			}
			if (yandexAppMetricaConfig10.TrackLocationEnabled.HasValue)
			{
				androidJavaObject2.Call<AndroidJavaObject>("setTrackLocationEnabled", new object[1] { yandexAppMetricaConfig10.TrackLocationEnabled.Value });
			}
			if (yandexAppMetricaConfig10.SessionTimeout.HasValue)
			{
				androidJavaObject2.Call<AndroidJavaObject>("setSessionTimeout", new object[1] { yandexAppMetricaConfig10.SessionTimeout.Value });
			}
			if (yandexAppMetricaConfig10.ReportCrashesEnabled.HasValue)
			{
				androidJavaObject2.Call<AndroidJavaObject>("setReportCrashesEnabled", new object[1] { yandexAppMetricaConfig10.ReportCrashesEnabled.Value });
			}
			bool? loggingEnabled = yandexAppMetricaConfig10.LoggingEnabled;
			if (loggingEnabled.HasValue && loggingEnabled.Value)
			{
				androidJavaObject2.Call<AndroidJavaObject>("setLogEnabled", new object[0]);
			}
			if (yandexAppMetricaConfig10.CollectInstalledApps.HasValue)
			{
				androidJavaObject2.Call<AndroidJavaObject>("setCollectInstalledApps", new object[1] { yandexAppMetricaConfig10.CollectInstalledApps.Value });
			}
			if (yandexAppMetricaConfig10.HandleFirstActivationAsUpdateEnabled.HasValue)
			{
				androidJavaObject2.Call<AndroidJavaObject>("handleFirstActivationAsUpdate", new object[1] { yandexAppMetricaConfig10.HandleFirstActivationAsUpdateEnabled.Value });
			}
			if (yandexAppMetricaConfig10.PreloadInfo.HasValue)
			{
				YandexAppMetricaPreloadInfo value2 = yandexAppMetricaConfig10.PreloadInfo.Value;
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

	public static AndroidJavaObject Method05929(this YandexAppMetricaConfig.Coordinates coordinates4)
	{
		AndroidJavaObject androidJavaObject = new AndroidJavaObject("android.location.Location", string.Empty);
		androidJavaObject.Call("setLatitude", coordinates4.Latitude);
		androidJavaObject.Call("setLongitude", coordinates4.Longitude);
		return androidJavaObject;
	}
}
