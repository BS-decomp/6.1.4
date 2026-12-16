using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

[Serializable]
public struct YandexAppMetricaPreloadInfo
{
	public string TrackingId { get; private set; }

	public Dictionary<string, string> AdditionalInfo { get; private set; }

	public YandexAppMetricaPreloadInfo(string JJIJIIJIJIIJIIIIJJJIJJIJJIJJIIJJIJJIJJIIIIIJJJI)
	{
		TrackingId = JJIJIIJIJIIJIIIIJJJIJJIJJIJJIIJJIJJIJJIIIIIJJJI;
		AdditionalInfo = new Dictionary<string, string>();
	}

	[SpecialName]
	public string JJJIJJIIJJIIJJIJJIIJIIIIJIJIJJJJJJIJIIJIIJIJJIJ()
	{
		return TrackingId;
	}

	[SpecialName]
	private void IIJJJJIIIJJIJIJIIIIIIIIJIJJJIIIIJIIJJIIIJJIJJII(string IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI)
	{
		TrackingId = IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI;
	}

	[SpecialName]
	public string IIJIIIIIIJJJJJIJJIJJJIJIJJJIIIJJJJIIJIIIIIJJJIJ()
	{
		return TrackingId;
	}

	[SpecialName]
	private void JJIIIIJJIIIJIIJJJJJJJIIJIIIIIIIJIIJIJJJJIIIJJJI(string IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI)
	{
		TrackingId = IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI;
	}

	[SpecialName]
	private void JIJIIJJIJIJIIIJJIIJIJIJIJIIJIIJJIIIJJJIIJIJJJII(Dictionary<string, string> IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI)
	{
		AdditionalInfo = IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI;
	}

	[SpecialName]
	public Dictionary<string, string> JJJIJIIIJIIIIIIIJIIJIJJIJIIIJJIIJJIIIJJJJJJJJJJ()
	{
		return AdditionalInfo;
	}
}
