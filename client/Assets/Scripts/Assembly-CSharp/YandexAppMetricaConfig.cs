using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[Serializable]
public struct YandexAppMetricaConfig
{
	[Serializable]
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct Coordinates
	{
		public double Latitude { get; set; }

		public double Longitude { get; set; }

		[SpecialName]
		public double Method07706()
		{
			return Longitude;
		}

		[SpecialName]
		public void Method07707(double doubleValue55)
		{
			Longitude = doubleValue55;
		}

		[SpecialName]
		public void Method07708(double doubleValue56)
		{
			Latitude = doubleValue56;
		}

		[SpecialName]
		public void Method07709(double doubleValue57)
		{
			Latitude = doubleValue57;
		}

		[SpecialName]
		public void Method07710(double doubleValue58)
		{
			Latitude = doubleValue58;
		}
	}

	public string ApiKey { get; private set; }

	public string AppVersion { get; set; }

	public Coordinates? Location { get; set; }

	public int? SessionTimeout { get; set; }

	public bool? ReportCrashesEnabled { get; set; }

	public bool? TrackLocationEnabled { get; set; }

	public bool? LoggingEnabled { get; set; }

	public bool? CollectInstalledApps { get; set; }

	public bool? HandleFirstActivationAsUpdateEnabled { get; set; }

	public YandexAppMetricaPreloadInfo? PreloadInfo { get; set; }

	[SpecialName]
	public void Method07711(Coordinates? coordinates6)
	{
		Location = coordinates6;
	}

	public YandexAppMetricaConfig(string text1961)
	{
		ApiKey = text1961;
		AppVersion = null;
		Location = null;
		SessionTimeout = null;
		ReportCrashesEnabled = null;
		TrackLocationEnabled = null;
		LoggingEnabled = null;
		CollectInstalledApps = null;
		HandleFirstActivationAsUpdateEnabled = null;
		PreloadInfo = null;
	}

	[SpecialName]
	public int? Method07712()
	{
		return SessionTimeout;
	}

	[SpecialName]
	public Coordinates? Method07713()
	{
		return Location;
	}

	[SpecialName]
	public bool? Method07714()
	{
		return TrackLocationEnabled;
	}

	[SpecialName]
	public void Method07715(int? number3321)
	{
		SessionTimeout = number3321;
	}
}
