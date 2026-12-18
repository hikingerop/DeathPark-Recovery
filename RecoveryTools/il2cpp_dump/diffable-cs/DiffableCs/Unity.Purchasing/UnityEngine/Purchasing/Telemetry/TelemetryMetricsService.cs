namespace UnityEngine.Purchasing.Telemetry;

[Token(Token = "0x2000110")]
internal class TelemetryMetricsService : ITelemetryMetricsService
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400026D")]
	private readonly ITelemetryMetricsInstanceWrapper m_TelemetryMetricsInstanceWrapper; //Field offset: 0x10

	[Address(RVA = "0x189C3E4", Offset = "0x189C3E4", Length = "0x28")]
	[Token(Token = "0x600033E")]
	public TelemetryMetricsService(ITelemetryMetricsInstanceWrapper telemetryMetricsInstanceWrapper) { }

	[Address(RVA = "0x189C5D0", Offset = "0x189C5D0", Length = "0x1C4")]
	[Token(Token = "0x6000340")]
	public override ITelemetryMetricEvent CreateAndStartMetricEvent(TelemetryMetricDefinition metricDefinition) { }

	[Address(RVA = "0x189C40C", Offset = "0x189C40C", Length = "0x1C4")]
	[Token(Token = "0x600033F")]
	public override void ExecuteTimedAction(Action timedAction, TelemetryMetricDefinition metricDefinition) { }

}

