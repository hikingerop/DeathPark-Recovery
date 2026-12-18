namespace UnityEngine.Purchasing.Telemetry;

[Token(Token = "0x2000109")]
internal interface ITelemetryMetricsService
{

	[Token(Token = "0x600032C")]
	public void ExecuteTimedAction(Action timedAction, TelemetryMetricDefinition metricDefinition) { }

}

