namespace Unity.Services.Core.Telemetry.Internal;

[Token(Token = "0x2000008")]
public interface IMetrics
{

	[Token(Token = "0x6000003")]
	public void SendGaugeMetric(string name, double value = 0, IDictionary<String, String> tags = null) { }

	[Token(Token = "0x6000004")]
	public void SendHistogramMetric(string name, double time, IDictionary<String, String> tags = null) { }

	[Token(Token = "0x6000005")]
	public void SendSumMetric(string name, double value = 1, IDictionary<String, String> tags = null) { }

}

