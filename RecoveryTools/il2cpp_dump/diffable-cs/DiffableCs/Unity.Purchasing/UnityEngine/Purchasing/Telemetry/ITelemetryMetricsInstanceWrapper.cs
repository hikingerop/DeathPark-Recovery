namespace UnityEngine.Purchasing.Telemetry;

[Token(Token = "0x2000108")]
internal interface ITelemetryMetricsInstanceWrapper
{

	[Token(Token = "0x600032B")]
	public void SendMetric(TelemetryMetricTypes telemetryMetricTypes, string metricName, double metricTimeSeconds) { }

	[Token(Token = "0x600032A")]
	public void SetMetricsInstance(IMetrics metricsInstance) { }

}

