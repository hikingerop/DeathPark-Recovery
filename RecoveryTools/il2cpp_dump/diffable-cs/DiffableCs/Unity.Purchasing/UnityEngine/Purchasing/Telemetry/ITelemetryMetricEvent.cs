namespace UnityEngine.Purchasing.Telemetry;

[Token(Token = "0x2000107")]
internal interface ITelemetryMetricEvent
{

	[Token(Token = "0x6000328")]
	public void StartMetric() { }

	[Token(Token = "0x6000329")]
	public void StopAndSendMetric() { }

}

