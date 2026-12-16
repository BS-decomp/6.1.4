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
		public double IIIJIJIJJJIJJIIJJJJJJJJJIIIJJIJIJJJJIJIIJIIJJII()
		{
			return Longitude;
		}

		[SpecialName]
		public void JIIJIJIIIIJJJIJJJJJIIIIJJJIJIIJIIJJIIIIJIIJJIIJ(double IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI)
		{
			Longitude = IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI;
		}

		[SpecialName]
		public void JJJJIIIIIIJIJIIIJJJJIJIIIJJJIIIIJJJJIJJJIIJJJII(double IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI)
		{
			Latitude = IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI;
		}

		[SpecialName]
		public void IIIJJIIJIIJIIIIJIIJJJJJIIIIIJJJJJJIJJIIIJJJJJIJ(double IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI)
		{
			Latitude = IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI;
		}

		[SpecialName]
		public void JIIJJIIIJJIIIIIJJIJJIIIIJJIJIIIJJIJJJIJJIIIJJJI(double IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI)
		{
			Latitude = IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI;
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
	public void IJJJIIIJIIJIIJJIIJJJIJJJIIIJIIIJIIJJJIIJJJIIJJJ(Coordinates? IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI)
	{
		Location = IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI;
	}

	public YandexAppMetricaConfig(string JJIJJIIIJIJJJIJIJJIJIIJIIJIIIIIIIIIJJIIJIIJIIIJ)
	{
		ApiKey = JJIJJIIIJIJJJIJIJJIJIIJIIJIIIIIIIIIJJIIJIIJIIIJ;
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
	public int? JIJJJIJJJIJJIIJJIJIIIIJJJJJJIJJIJJJIIJIIIIIIJJI()
	{
		return SessionTimeout;
	}

	[SpecialName]
	public Coordinates? JJJIJJIJJIIIJIIJJJJIJJJJIIJJIIIJJIJIIJJJIIJJIJI()
	{
		return Location;
	}

	[SpecialName]
	public bool? IJJJJIIJIJIJJJIIIJJJJJJJJIJJJJJIIIJJIJJIIJIJIJJ()
	{
		return TrackLocationEnabled;
	}

	[SpecialName]
	public void IJIJIIJJJJJIJJJJJIIIJIJJIIIJIIIJJIIJJJIIJJJJJIJ(int? IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI)
	{
		SessionTimeout = IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI;
	}
}
