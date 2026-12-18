namespace UnityEngine.Purchasing.Telemetry;

[Token(Token = "0x2000103")]
internal class TelemetryDiagnostics : ITelemetryDiagnostics
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000248")]
	private readonly ITelemetryDiagnosticsInstanceWrapper m_TelemetryDiagnosticsInstanceWrapper; //Field offset: 0x10

	[Address(RVA = "0x189B14C", Offset = "0x189B14C", Length = "0x28")]
	[Preserve]
	[Token(Token = "0x600031E")]
	internal TelemetryDiagnostics(ITelemetryDiagnosticsInstanceWrapper telemetryDiagnosticsInstanceWrapper) { }

	[Address(RVA = "0x189B174", Offset = "0x189B174", Length = "0x1C4")]
	[Token(Token = "0x600031F")]
	public override void SendDiagnostic(string diagnosticName, Exception e) { }

}

