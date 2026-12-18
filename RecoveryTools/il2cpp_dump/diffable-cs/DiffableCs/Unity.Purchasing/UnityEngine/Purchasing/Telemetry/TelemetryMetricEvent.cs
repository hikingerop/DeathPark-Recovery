namespace UnityEngine.Purchasing.Telemetry;

[Token(Token = "0x200010C")]
internal class TelemetryMetricEvent : ITelemetryMetricEvent
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000260")]
	private readonly ITelemetryMetricsInstanceWrapper m_TelemetryMetricsInstanceWrapper; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000261")]
	private readonly TelemetryMetricTypes m_MetricType; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000262")]
	private readonly string m_MetricName; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000263")]
	private Stopwatch m_Stopwatch; //Field offset: 0x28

	[Address(RVA = "0x189BB0C", Offset = "0x189BB0C", Length = "0x8C")]
	[Token(Token = "0x6000332")]
	internal TelemetryMetricEvent(ITelemetryMetricsInstanceWrapper telemetryMetricsInstanceWrapper, TelemetryMetricTypes metricType, string metricName) { }

	[Address(RVA = "0x189BB98", Offset = "0x189BB98", Length = "0x84")]
	[Token(Token = "0x6000333")]
	public override void StartMetric() { }

	[Address(RVA = "0x189BC1C", Offset = "0x189BC1C", Length = "0x170")]
	[Token(Token = "0x6000334")]
	public override void StopAndSendMetric() { }

}

