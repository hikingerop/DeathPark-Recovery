namespace UnityEngine.Purchasing.Telemetry;

[Token(Token = "0x200010D")]
internal struct TelemetryMetricParams
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000264")]
	internal TelemetryMetricTypes type; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000265")]
	internal string name; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000266")]
	internal double timeSeconds; //Field offset: 0x10

	[Address(RVA = "0x189BD8C", Offset = "0x189BD8C", Length = "0x10")]
	[Token(Token = "0x6000335")]
	internal TelemetryMetricParams(TelemetryMetricTypes metricType, string metricName, double metricTimeSeconds) { }

}

