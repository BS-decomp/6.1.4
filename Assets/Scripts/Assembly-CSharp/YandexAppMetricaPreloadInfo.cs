using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

[Serializable]
public struct YandexAppMetricaPreloadInfo
{
	public string TrackingId { get; private set; }

	public Dictionary<string, string> AdditionalInfo { get; private set; }

	public YandexAppMetricaPreloadInfo(string text1962)
	{
		TrackingId = text1962;
		AdditionalInfo = new Dictionary<string, string>();
	}

	[SpecialName]
	public string Method07716()
	{
		return TrackingId;
	}

	[SpecialName]
	private void Method07717(string text1963)
	{
		TrackingId = text1963;
	}

	[SpecialName]
	public string Method07718()
	{
		return TrackingId;
	}

	[SpecialName]
	private void Method07719(string text1964)
	{
		TrackingId = text1964;
	}

	[SpecialName]
	private void Method07720(Dictionary<string, string> dictionary168)
	{
		AdditionalInfo = dictionary168;
	}

	[SpecialName]
	public Dictionary<string, string> Method07721()
	{
		return AdditionalInfo;
	}
}
